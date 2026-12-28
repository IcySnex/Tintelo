using CommunityToolkit.Mvvm.ComponentModel;
using Tintelo.iOS.Models.Entries;
using Tintelo.iOS.Services;

namespace Tintelo.iOS.Models.Config;

public partial class AppEntriesConfig : ObservableObject
{
	public static IReadOnlyList<EntryStep> StepOrder { get; } =
	[
		EntryStep.Mood,
		EntryStep.Activities,
		EntryStep.Journal
	];


	public AppEntriesConfig(
		SimpleStorage storage)
	{
		InitializeStoredProperties(storage);
	}

	
#pragma warning disable CA1822
	public bool MoodEnabled => true;
#pragma warning restore CA1822

	[ObservableProperty]
	[StoreAs("configuration.entries.moodrequired", true)]
	public partial bool MoodRequired { get; set; }


	[ObservableProperty]
	[StoreAs("configuration.entries.activitiesenabled", true)]
	public partial bool ActivitiesEnabled { get; set; }

	[ObservableProperty]
	[StoreAs("configuration.entries.activitiesrequired", false)]
	public partial bool ActivitiesRequired { get; set; }

	[ObservableProperty]
	[StoreAs("configuration.entries.activitiescountmode", CountMode.HoldToChoose)]
	public partial CountMode ActivitiesCountMode { get; set; }

	[ObservableProperty]
	[StoreAs("configuration.entries.activitiesshowarchived", true)]
	public partial bool ActivitiesShowArchived { get; set; }


	[ObservableProperty]
	[StoreAs("configuration.entries.journalenabled", true)]
	public partial bool JournalEnabled { get; set; }

	[ObservableProperty]
	[StoreAs("configuration.entries.journalrequired", false)]
	public partial bool JournalRequired { get; set; }


	public bool IsEnabled(
		EntryStep step) => step switch
	{
		EntryStep.Mood => MoodEnabled,
		EntryStep.Activities => ActivitiesEnabled,
		EntryStep.Journal => JournalEnabled,
		_ => throw new ArgumentOutOfRangeException(nameof(step))
	};

	public bool IsRequired(
		EntryStep step) => IsEnabled(step) && step switch
	{
		EntryStep.Mood => MoodRequired,
		EntryStep.Activities => ActivitiesRequired,
		EntryStep.Journal => JournalRequired,
		_ => throw new ArgumentOutOfRangeException(nameof(step))
	};
}
