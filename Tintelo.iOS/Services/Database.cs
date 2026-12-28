using System.Diagnostics;
using System.Globalization;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using Tintelo.iOS.Utils;

namespace Tintelo.iOS.Services;

public sealed class Database(
	ILogger<Database> logger) : IAsyncDisposable
{
	static class Migrations
	{
		public const int CurrentVersion = 1;
	
	
		static int ReadVersion(
			SqliteConnection connection,
			SqliteTransaction transaction)
		{
			using SqliteCommand command = connection.CreateCommand();
			command.Transaction = transaction;
			command.CommandText = "PRAGMA user_version;";
			
			return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
		}
	
		static void ApplyVersion1(
			SqliteConnection connection,
			SqliteTransaction transaction)
		{
			using SqliteCommand command = connection.CreateCommand();
			command.Transaction = transaction;
			command.CommandText =
				"""
				PRAGMA application_id = 0x54494E54;
	
				CREATE TABLE Entry (
					Id TEXT NOT NULL PRIMARY KEY,
					Date TEXT NOT NULL CHECK (date(Date) IS Date),
					Mood INTEGER NULL CHECK (Mood BETWEEN -3 AND 3),
					Journal TEXT NULL,
					CreatedUtc TEXT NOT NULL,
					UpdatedUtc TEXT NOT NULL
				) STRICT;
	
				CREATE UNIQUE INDEX UX_Entry_Date
				ON Entry (Date);
	
				CREATE TABLE Activity (
					Id TEXT NOT NULL PRIMARY KEY,
					Name TEXT NOT NULL CHECK (length(trim(Name)) > 0),
					Icon TEXT NULL,
					Color TEXT NOT NULL CHECK (
						length(Color) = 7
						AND Color GLOB '#[0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f][0-9A-Fa-f]'
					),
					IsArchived INTEGER NOT NULL DEFAULT 0 CHECK (IsArchived IN (0, 1)),
					SortOrder TEXT NOT NULL
				) STRICT;

				CREATE INDEX IX_Activity_IsArchived_SortOrder
				ON Activity (IsArchived, SortOrder);

				CREATE INDEX IX_Activity_SortOrder
				ON Activity (SortOrder);

				CREATE TABLE EntryActivity (
					EntryId TEXT NOT NULL REFERENCES Entry(Id) ON DELETE CASCADE,
					ActivityId TEXT NOT NULL REFERENCES Activity(Id) ON DELETE CASCADE,
					Count INTEGER NOT NULL CHECK (Count BETWEEN 1 AND 99),
					PRIMARY KEY (EntryId, ActivityId)
				) STRICT, WITHOUT ROWID;
	
				CREATE INDEX IX_EntryActivity_ActivityId_EntryId
				ON EntryActivity (ActivityId, EntryId);
	
				CREATE TABLE Library (
					Id TEXT NOT NULL PRIMARY KEY,
					Revision INTEGER NOT NULL DEFAULT 0 CHECK (Revision >= 0)
				) STRICT;
	
				INSERT INTO Library (Id, Revision)
				VALUES ($libraryId, 0);
	
				PRAGMA user_version = 1;
				""";
			command.Parameters.AddWithValue("$libraryId", Guid.CreateVersion7().ToString("D"));
			command.ExecuteNonQuery();
		}
	
		public static int Apply(
			SqliteConnection connection,
			CancellationToken cancellationToken = default)
		{
			cancellationToken.ThrowIfCancellationRequested();
			
			using SqliteTransaction transaction = connection.BeginTransaction(false);
			
			int version = ReadVersion(connection, transaction);
			switch (version)
			{
				case < 0:
				case > CurrentVersion:
					throw new InvalidOperationException($"Database schema version {version} is not supported; current version: {CurrentVersion}.");
				
				case < 1:
					ApplyVersion1(connection, transaction);
					break;
			}
			
			cancellationToken.ThrowIfCancellationRequested();
			transaction.Commit();

			return version;
		}
	}
	
	
	readonly SemaphoreSlim gate = new(1, 1);
	
	SqliteConnection? connection;
	bool disposed;

	
	static string ConnectionString(
		string path,
		SqliteOpenMode mode = SqliteOpenMode.ReadWriteCreate) =>
		new SqliteConnectionStringBuilder
		{
			DataSource = path,
			Mode = mode,
			ForeignKeys = true,
			Pooling = false,
			DefaultTimeout = 5
		}.ToString();

	
	SqliteConnection GetConnection(
		CancellationToken cancellationToken)
	{
		ObjectDisposedException.ThrowIf(disposed, this);
		if (connection is not null)
			return connection;

		Directory.CreateDirectory(Path.GetDirectoryName(Paths.Database)!);
		SqliteConnection opened = new(ConnectionString(Paths.Database));
		try
		{
			Stopwatch stopwatch = Stopwatch.StartNew();

			opened.Open();
			
			using SqliteCommand command = opened.CreateCommand();
			command.CommandText =
				"""
				PRAGMA journal_mode = WAL;
				PRAGMA synchronous = NORMAL;
				""";
			command.ExecuteNonQuery();
			
			int version = Migrations.Apply(opened, cancellationToken);
			stopwatch.Stop();
			
			if (version != Migrations.CurrentVersion)
				logger.LogInformation("Migrated database schema from version {From} to {To}.", version, Migrations.CurrentVersion);

			logger.LogInformation("Opened database at '{DatabasePath}' in {Elapsed} ms.", Paths.Database, stopwatch.ElapsedMilliseconds);
			return connection = opened;
		}
		catch
		{
			opened.Dispose();
			throw;
		}
	}

	async Task<TResult> ExecuteAsync<TResult>(
		Func<TResult> operation,
		CancellationToken cancellationToken)
	{
		await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
		try
		{
			return await Task.Run(operation, cancellationToken).ConfigureAwait(false);
		}
		catch (Exception ex) when (ex is not OperationCanceledException)
		{
			logger.LogError(ex, "Database operation failed.");
			throw;
		}
		finally
		{
			gate.Release();
		}
	}

	Task<TResult> TransactionAsync<TResult>(
		Func<SqliteConnection, SqliteTransaction, TResult> operation,
		bool write,
		CancellationToken cancellationToken) =>
		ExecuteAsync(() =>
		{
			SqliteConnection database = GetConnection(cancellationToken);
			
			using SqliteTransaction transaction = database.BeginTransaction(deferred: !write);
			cancellationToken.ThrowIfCancellationRequested();
			
			TResult result = operation(database, transaction);
			if (write)
			{
				using SqliteCommand command = database.CreateCommand();
				command.Transaction = transaction;
				command.CommandText = "UPDATE Library SET Revision = Revision + 1;";
				if (command.ExecuteNonQuery() != 1)
					throw new InvalidOperationException("The library row is missing or duplicated; the revision could not be updated.");
			}
			
			cancellationToken.ThrowIfCancellationRequested();
			transaction.Commit();
			
			return result;
		}, cancellationToken);

	
	public ValueTask DisposeAsync() =>
		new(ExecuteAsync(() =>
		{
			disposed = true;
			connection?.Dispose();
			connection = null;
			return true;
		}, CancellationToken.None));

	
	public Task<TResult> ReadAsync<TResult>(
		Func<SqliteConnection, SqliteTransaction, TResult> read,
		CancellationToken cancellationToken = default) =>
		TransactionAsync(read, false, cancellationToken);

	public Task<TResult> WriteAsync<TResult>(
		Func<SqliteConnection, SqliteTransaction, TResult> write,
		CancellationToken cancellationToken = default) =>
		TransactionAsync(write, true, cancellationToken);

	
	public Task<TResult> ReadSnapshotAsync<TResult>(
		string snapshotPath,
		Func<SqliteConnection, TResult> read,
		CancellationToken cancellationToken = default) =>
		ExecuteAsync(() =>
		{
			ObjectDisposedException.ThrowIf(disposed, this);
			
			using SqliteConnection snapshot = new(ConnectionString(Path.GetFullPath(snapshotPath), SqliteOpenMode.ReadOnly));
			snapshot.Open();
			
			cancellationToken.ThrowIfCancellationRequested();
			TResult result = read(snapshot);
			
			return result;
		}, cancellationToken);

	public Task CreateSnapshotAsync(
		string destinationPath,
		CancellationToken cancellationToken = default) =>
		ExecuteAsync(() =>
		{
			SqliteConnection database = GetConnection(cancellationToken);
			
			string destination = Path.GetFullPath(destinationPath);
			if (File.Exists(destination))
				throw new IOException($"The snapshot destination '{destination}' already exists.");

			Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
			string stagingPath = destination + $".{Guid.NewGuid():N}.tmp";
			try
			{
				using (SqliteConnection snapshot = new(ConnectionString(stagingPath)))
				{
					snapshot.Open();
					database.BackupDatabase(snapshot);
				}
				
				cancellationToken.ThrowIfCancellationRequested();
				File.Move(stagingPath, destination);

				logger.LogInformation("Created database snapshot at '{SnapshotPath}'.", destination);
				return true;
			}
			finally
			{
				File.Delete(stagingPath);
			}
		}, cancellationToken);
}
