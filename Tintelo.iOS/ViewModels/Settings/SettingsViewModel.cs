using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Config;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Models.Settings;
using Tintelo.iOS.Services;
using Tintelo.iOS.Utils;
using Tintelo.iOS.Utils.Extensions;
using Tintelo.iOS.ViewModels.About;

namespace Tintelo.iOS.ViewModels.Settings;

public partial class SettingsViewModel : ObservableObject
{
	readonly ILogger<SettingsViewModel> logger;
	readonly INavigator navigator;
	readonly Database database;
	readonly CalendarProvider calendar;

	public SettingsViewModel(
		ILogger<SettingsViewModel> logger,
		AppConfig config,
		INavigator navigator,
		Database database,
		CalendarProvider calendar)
	{
		this.logger = logger;
		this.navigator = navigator;
		this.database = database;
		this.calendar = calendar;
		
		Sections  =
		[
			new(Texts.Settings_Entries,
			[
				new SettingsNavigationRow(
					Texts.Activities,
					"tag",
					typeof(ActivitiesViewModel)),
				
				new SettingsToggleRow(
					Texts.Settings_Entries_ShowArchivedActivities,
					"archivebox",
					BindingFactory.Bind(config, config => config.Entries)
						.Path(entries => entries.ActivitiesShowArchived)
						.TwoWay((entries, value) => entries.ActivitiesShowArchived = value)),
				
				new SettingsPickerRow(
					Texts.Settings_Entries_ActivityCount,
					"number",
					SettingsDisplays.ActivityCountModes.Titles,
					BindingFactory.Bind(config, config => config.Entries)
						.Path(entries => entries.ActivitiesCountMode)
						.ConvertTo(SettingsDisplays.ActivityCountModes.GetTitle)
						.ConvertFrom(SettingsDisplays.ActivityCountModes.GetValue)
						.TwoWay((entries, value) => entries.ActivitiesCountMode = value),
					Colors.SecondaryLabel)
			],
			BindingFactory.Bind(config, config => config.Entries)
				.Path(entries => entries.ActivitiesCountMode)
				.ConvertTo(SettingsDisplays.ActivityCountModes.GetDescription)),
			
			new(Texts.Settings_Theme,
			[
				new SettingsNavigationRow(
					Texts.Settings_Theme_MoodPalette,
					"paintpalette",
					typeof(MoodPalettePickerViewModel),
					BindingFactory.Bind(config, config => config.Theme)
						.Path(theme => theme.MoodPalette)
						.ConvertTo(SettingsDisplays.MoodPalettes.GetTitle)),
				
				new SettingsPickerRow(
					Texts.Settings_Theme_Appearance,
					"moon",
					SettingsDisplays.Appearances.Titles,
					BindingFactory.Bind(config, config => config.Theme)
						.Path(theme => theme.Appearance)
						.ConvertTo(SettingsDisplays.Appearances.GetTitle)
						.ConvertFrom(SettingsDisplays.Appearances.GetValue)
						.TwoWay((theme, value) => theme.Appearance = value),
					Colors.SecondaryLabel),
				
				new SettingsPickerRow(
					Texts.Settings_Theme_Accent,
					"paintbrush",
					SettingsDisplays.Accents.Titles,
					BindingFactory.Bind(config, config => config.Theme)
						.Path(theme => theme.Accent)
						.ConvertTo(SettingsDisplays.Accents.GetTitle)
						.ConvertFrom(SettingsDisplays.Accents.GetValue)
						.TwoWay((theme, value) => theme.Accent = value)),
		
				..OnIOSVersionAtLeast(27, new SettingsToggleRow(
					Texts.Settings_Theme_SoftScrollEdge,
					"water.waves.and.arrow.trianglehead.down",
					BindingFactory.Bind(config, config => config.Theme)
						.Path(theme => theme.SoftScrollEdge)
						.TwoWay((theme, value) => theme.SoftScrollEdge = value)))
			]),
			
			new(Texts.Settings_Calendar,
			[
				new SettingsPickerRow(
					Texts.Settings_Calendar_FirstDayOfWeek,
					OperatingSystem.IsIOSVersionAtLeast(26) ? "1.calendar" : "calendar",
					SettingsDisplays.FirstDayOfWeeks.Titles,
					BindingFactory.Bind(config, config => config.Calendar)
						.Path(calendar => calendar.FirstDayOfWeek)
						.ConvertTo(SettingsDisplays.FirstDayOfWeeks.GetTitle)
						.ConvertFrom(SettingsDisplays.FirstDayOfWeeks.GetValue)
						.TwoWay((calendar, value) => calendar.FirstDayOfWeek = value),
					Colors.SecondaryLabel),
	
				new SettingsTimeRow(
					Texts.Settings_Calendar_StartOfDay,
					"moon.stars",
					BindingFactory.Bind(config, config => config.Calendar)
						.Path(calendar => calendar.StartOfDay)
						.ConvertTo(value => value.HasValue
							? TimePickerAnchor.Add(value.Value.ToTimeSpan())
							: TimePickerAnchor)
						.ConvertFrom(value => TimeOnly.FromDateTime(value))
						.TwoWay((calendar, value) => calendar.StartOfDay = value),
					TimePickerAnchor,
					TimePickerAnchor.AddHours(6).AddMinutes(-1))
			]),

			new("Debug",
			[
				new SettingsActionRow("Load Sample Data", "ladybug", LoadSampleDataCommand)
			])
		];
	}

	static readonly DateTime TimePickerAnchor = new(2001, 1, 1);
	
	static SettingsRow[] OnIOSVersionAtLeast(
		int major,
		SettingsRow row) =>
		OperatingSystem.IsIOSVersionAtLeast(major)
			? [row]
			: Array.Empty<SettingsRow>();
	
	
	public IReadOnlyList<SettingsSection> Sections { get; }
	
	
	[RelayCommand]
	async Task ActivateAsync(
		SettingsRow row)
	{
		switch (row)
		{
			case SettingsActionRow action when action.Command.CanExecute(null):
				await action.Command.ExecuteAsync(null);
				break;

			case SettingsNavigationRow navigation:
				await navigator.PushAsync(navigation.ViewModelType);
				break;
		}
	}

	[RelayCommand]
	Task ShowAboutAsync() =>
		navigator.PushAsync<AboutViewModel>();
	
	[RelayCommand]
	async Task LoadSampleDataAsync()
	{
		if (!await navigator.ConfirmAsync("Are you sure?", "This will erase all existing content in the database.", "Yes", "No", true))
			return;
		
		
		const int years = 1000;
		const int entryChance = 98;
		const int moodChance = 95;
		const int journalChance = 38;

		(string Name, ActivityIcon Icon, string Color)[] sampleActivities =
		[
			("Work", ActivityIcon.Work, "#3B82F6"),
			("Family", ActivityIcon.Family, "#F97316"),
			("Sport", ActivityIcon.Sport, "#22C55E"),
			("Friends", ActivityIcon.Friends, "#A855F7"),
			("Health", ActivityIcon.Health, "#EF4444"),
			("Travel", ActivityIcon.Travel, "#06B6D4"),
			("Creative", ActivityIcon.Creative, "#EC4899"),
			("Food", ActivityIcon.Food, "#EAB308")
		];

		string[] sampleJournals =
		[
			"Long walk by the lake.",
			"Coffee with Anna ☕",
			"Guter Tag im Büro.",
			"Finished the book I started in spring.",
			"Rain all day, stayed inside.",
			"Bouldering session after work.",
			"Family dinner at grandma's.",
			"Tired but happy.",
			"Planned the summer trip.",
			"Erste Tomaten aus dem Garten.",
			"Movie night with the kids 🍿",
			"Ran 10k without stopping!"
		];
		
		
		await database.WriteAsync((connection, transaction) =>
		{
			using (SqliteCommand clearEntries = connection.CreateCommand(transaction, "DELETE FROM Entry;"))
				clearEntries.ExecuteNonQuery();

			using (SqliteCommand clearActivities = connection.CreateCommand(transaction, "DELETE FROM Activity;"))
				clearActivities.ExecuteNonQuery();

			List<Guid> activityIds = [];
			using (SqliteCommand insertActivity = connection.CreateCommand(
				transaction,
				"INSERT INTO Activity (Id, Name, Icon, Color, IsArchived, SortOrder) VALUES ($id, $name, $icon, $color, 0, $sortOrder);"))
			{
				SqliteParameter id = insertActivity.Parameters.Add("$id", SqliteType.Text);
				SqliteParameter name = insertActivity.Parameters.Add("$name", SqliteType.Text);
				SqliteParameter icon = insertActivity.Parameters.Add("$icon", SqliteType.Text);
				SqliteParameter color = insertActivity.Parameters.Add("$color", SqliteType.Text);
				SqliteParameter sortOrder = insertActivity.Parameters.Add("$sortOrder", SqliteType.Text);

				string? previousSortOrder = null;
				foreach ((string activityName, ActivityIcon activityIcon, string activityColor) in sampleActivities.OrderBy(activity => activity.Name, StringComparer.Ordinal))
				{
					Guid activityId = Guid.CreateVersion7();
					previousSortOrder = FractionalIndex.Between(previousSortOrder, null);

					id.Value = activityId.ToString("D");
					name.Value = activityName;
					icon.Value = activityIcon.ToString();
					color.Value = activityColor;
					sortOrder.Value = previousSortOrder;
					insertActivity.ExecuteNonQuery();

					activityIds.Add(activityId);
				}
			}

			DateOnly today = DateOnly.FromDateTime(DateTime.Now);
			DateOnly first = today.AddYears(-years);
			int entryCount = 0;

			using SqliteCommand insertEntry = connection.CreateCommand(
				transaction,
				"""
				INSERT INTO Entry (Id, Date, Mood, Journal, CreatedUtc, UpdatedUtc)
				VALUES ($id, $date, $mood, $journal, $created, $updated);
				""");
			SqliteParameter entryId = insertEntry.Parameters.Add("$id", SqliteType.Text);
			SqliteParameter entryDate = insertEntry.Parameters.Add("$date", SqliteType.Text);
			SqliteParameter entryMood = insertEntry.Parameters.Add("$mood", SqliteType.Integer);
			SqliteParameter entryJournal = insertEntry.Parameters.Add("$journal", SqliteType.Text);
			SqliteParameter created = insertEntry.Parameters.Add("$created", SqliteType.Text);
			SqliteParameter updated = insertEntry.Parameters.Add("$updated", SqliteType.Text);

			using SqliteCommand insertLink = connection.CreateCommand(
				transaction,
				"INSERT INTO EntryActivity (EntryId, ActivityId, Count) VALUES ($entryId, $activityId, 1);");
			SqliteParameter linkEntry = insertLink.Parameters.Add("$entryId", SqliteType.Text);
			SqliteParameter linkActivity = insertLink.Parameters.Add("$activityId", SqliteType.Text);

			Guid[] activityPool = [.. activityIds];

			for (DateOnly date = first; date <= today; date = date.AddDays(1))
			{
				if (Random.Shared.Next(100) >= entryChance)
					continue;

				Guid id = Guid.CreateVersion7();
				string? journal = Random.Shared.Next(100) < journalChance
					? sampleJournals[Random.Shared.Next(sampleJournals.Length)]
					: null;
				DateTime timestamp = new DateTime(
					date.Year, date.Month, date.Day,
					Random.Shared.Next(7, 23), Random.Shared.Next(60), 0,
					DateTimeKind.Local).ToUniversalTime();
				string timestampText = SqliteValues.ToUtcText(timestamp);

				entryId.Value = id.ToString("D");
				entryDate.Value = SqliteValues.ToText(date);
				entryMood.Value = Random.Shared.Next(100) < moodChance ? Random.Shared.Next(-3, 4) : DBNull.Value;
				entryJournal.Value = (object?)journal ?? DBNull.Value;
				created.Value = timestampText;
				updated.Value = timestampText;
				insertEntry.ExecuteNonQuery();

				Random.Shared.Shuffle(activityPool);
				int linkCount = Random.Shared.Next(4);
				linkEntry.Value = id.ToString("D");

				for (int index = 0; index < linkCount; index++)
				{
					linkActivity.Value = activityPool[index].ToString("D");
					insertLink.ExecuteNonQuery();
				}

				entryCount++;
			}

			logger.LogInformation("Loaded {Entries} sample entries in {Activities} activities.", entryCount, activityIds.Count);
			return true;
		});
		
		if (!await calendar.ReloadAsync())
			await navigator.AlertAsync(Texts.Error, Texts.Calendar_Load_Failed, Texts.Error_Confirm_Okay);
	}
}
