using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Utils;
using Tintelo.iOS.Utils.Extensions;

namespace Tintelo.iOS.Services;

public sealed class ActivityRepository(
	Database database,
	ILogger<ActivityRepository> logger)
{
	const string SelectAll = "SELECT Id, Name, Icon, Color, IsArchived, SortOrder FROM Activity ORDER BY IsArchived, SortOrder, Name, Id;";
	const string SelectActive = "SELECT Id, Name, Icon, Color, IsArchived, SortOrder FROM Activity WHERE IsArchived = 0 ORDER BY SortOrder, Name, Id;";

	
	static string SerializeIds(
		IReadOnlyCollection<Guid> ids) =>
		$"[{string.Join(",", ids.Select(id => $"\"{id:D}\""))}]";

	static string? ReadSortOrder(
		SqliteConnection connection,
		SqliteTransaction transaction,
		Guid id)
	{
		using SqliteCommand command = connection.CreateCommand(
			transaction,
			"SELECT SortOrder FROM Activity WHERE Id = $id;",
			("$id", id.ToString("D")));

		return command.ExecuteScalar() as string;
	}

	static string? ReadLastSortOrder(
		SqliteConnection connection,
		SqliteTransaction transaction)
	{
		using SqliteCommand command = connection.CreateCommand(
			transaction,
			"SELECT SortOrder FROM Activity ORDER BY SortOrder DESC LIMIT 1;");

		return command.ExecuteScalar() as string;
	}


	internal static Activity ReadActivity(
		SqliteDataReader reader) =>
		new(
			reader.GetGuid(0),
			reader.GetString(1),
			reader.IsDBNull(2) ? null : reader.GetString(2).ToActivityIcon(),
			reader.GetString(3),
			reader.GetBoolean(4),
			reader.GetString(5));


	// actions
	public Task<IReadOnlyList<Activity>> GetAsync(
		bool includeArchived = false,
		CancellationToken cancellationToken = default) =>
		database.ReadAsync<IReadOnlyList<Activity>>((connection, transaction) =>
		{
			using SqliteCommand command = connection.CreateCommand(
				transaction,
				includeArchived ? SelectAll : SelectActive);

			using SqliteDataReader reader = command.ExecuteReader();

			List<Activity> activities = [];
			while (reader.Read())
				activities.Add(ReadActivity(reader));

			return activities;
		}, cancellationToken);

	
	public async Task<Activity> CreateAsync(
		string name,
		ActivityIcon? icon,
		string color,
		CancellationToken cancellationToken = default)
	{
		Activity activity = await database.WriteAsync((connection, transaction) =>
		{
			Guid id = Guid.CreateVersion7();
			string trimmedName = name.Trim();
			string trimmedColor = color.Trim();
			string sortOrder = FractionalIndex.Between(ReadLastSortOrder(connection, transaction), null);

			using SqliteCommand command = connection.CreateCommand(
				transaction,
				"""
				INSERT INTO Activity (Id, Name, Icon, Color, IsArchived, SortOrder)
				VALUES ($id, $name, $icon, $color, 0, $sortOrder);
				""",
				("$id", id.ToString("D")),
				("$name", trimmedName),
				("$icon", icon?.ToString()),
				("$color", trimmedColor),
				("$sortOrder", sortOrder));

			command.ExecuteNonQuery();

			return new Activity(id, trimmedName, icon, trimmedColor, false, sortOrder);
		}, cancellationToken).ConfigureAwait(false);

		logger.LogInformation("Created activity {Id}.", activity.Id);
		return activity;
	}


	public async Task<bool> UpdateAsync(
		Guid id,
		string name,
		ActivityIcon? icon,
		string color,
		bool isArchived,
		CancellationToken cancellationToken = default)
	{
		bool updated = await database.WriteAsync((connection, transaction) =>
		{
			using SqliteCommand command = connection.CreateCommand(
				transaction,
				"""
				UPDATE Activity
				SET Name = $name, Icon = $icon, Color = $color, IsArchived = $isArchived
				WHERE Id = $id;
				""",
				("$id", id.ToString("D")),
				("$name", name.Trim()),
				("$icon", icon?.ToString()),
				("$color", color.Trim()),
				("$isArchived", isArchived ? 1 : 0));

			return command.ExecuteNonQuery() == 1;
		}, cancellationToken).ConfigureAwait(false);

		if (updated)
			logger.LogInformation("Updated activity {Id}.", id);
		else
			logger.LogWarning("Could not update activity {Id} because it does not exist.", id);

		return updated;
	}


	public async Task<string> MoveAsync(
		Guid id,
		Guid? previousId,
		Guid? nextId,
		bool isArchived,
		CancellationToken cancellationToken = default)
	{
		string sortOrder = await database.WriteAsync((connection, transaction) =>
		{
			string? previous = previousId is Guid previousKey
				? ReadSortOrder(connection, transaction, previousKey)
				: null;

			string? next = nextId is Guid nextKey
				? ReadSortOrder(connection, transaction, nextKey)
				: null;

			if (previousId is not null && previous is null)
				throw new InvalidOperationException("The previous activity no longer exists.");

			if (nextId is not null && next is null)
				throw new InvalidOperationException("The next activity no longer exists.");

			string sortOrder = previous is null && next is null
				? FractionalIndex.Between(ReadLastSortOrder(connection, transaction), null)
				: FractionalIndex.Between(previous, next);

			using SqliteCommand command = connection.CreateCommand(
				transaction,
				"""
				UPDATE Activity
				SET IsArchived = $isArchived, SortOrder = $sortOrder
				WHERE Id = $id;
				""",
				("$id", id.ToString("D")),
				("$isArchived", isArchived ? 1 : 0),
				("$sortOrder", sortOrder));

			if (command.ExecuteNonQuery() != 1)
				throw new InvalidOperationException("The activity could not be moved.");

			return sortOrder;
		}, cancellationToken).ConfigureAwait(false);

		logger.LogInformation("Moved activity {Id} to sort order '{SortOrder}'; archived: {IsArchived}.", id, sortOrder, isArchived);
		return sortOrder;
	}


	public async Task<int> SetArchivedAsync(
		IReadOnlyCollection<Guid> ids,
		bool isArchived,
		CancellationToken cancellationToken = default)
	{
		int count = await database.WriteAsync((connection, transaction) =>
		{
			using SqliteCommand command = connection.CreateCommand(
				transaction,
				"""
				UPDATE Activity
				SET IsArchived = $isArchived
				WHERE Id IN (SELECT value FROM json_each($ids));
				""",
				("$isArchived", isArchived ? 1 : 0),
				("$ids", SerializeIds(ids)));

			return command.ExecuteNonQuery();
		}, cancellationToken).ConfigureAwait(false);

		logger.LogInformation("{Action} {Count} of {Requested} activities.", isArchived ? "Archived" : "Unarchived", count, ids.Count);
		return count;
	}

	public async Task<bool> SetArchivedAsync(
		Guid id,
		bool isArchived,
		CancellationToken cancellationToken = default) =>
		await SetArchivedAsync([id], isArchived, cancellationToken).ConfigureAwait(false) == 1;
	
	
	public async Task<int> DeleteAsync(
		IReadOnlyCollection<Guid> ids,
		CancellationToken cancellationToken = default)
	{
		int count = await database.WriteAsync((connection, transaction) =>
		{
			using SqliteCommand command = connection.CreateCommand(
				transaction,
				"DELETE FROM Activity WHERE Id IN (SELECT value FROM json_each($ids));",
				("$ids", SerializeIds(ids)));

			return command.ExecuteNonQuery();
		}, cancellationToken).ConfigureAwait(false);

		logger.LogInformation("Deleted {Count} of {Requested} activities.", count, ids.Count);
		return count;
	}

	public async Task<bool> DeleteAsync(
		Guid id,
		CancellationToken cancellationToken = default) =>
		await DeleteAsync([id], cancellationToken).ConfigureAwait(false) == 1;
}
