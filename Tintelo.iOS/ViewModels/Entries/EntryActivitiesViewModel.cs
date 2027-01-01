using CommunityToolkit.Mvvm.Input;
using SkeleKit;
using Tintelo.iOS.Models.Config;
using Tintelo.iOS.Models.Entries;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Services;
using Tintelo.iOS.Utils;
using Tintelo.iOS.ViewModels.Settings;

namespace Tintelo.iOS.ViewModels.Entries;

public partial class EntryActivitiesViewModel(
	INavigator navigator,
	EntryFlow flow,
	EntryDraft draft,
	AppConfig config,
	ActivityRepository activities,
	IReadOnlyList<Activity> loaded) : EntryStepViewModel(navigator, flow, draft, EntryStep.Activities)
{
	public CountMode CountMode { get; } = config.Entries.ActivitiesCountMode;

	public ObservableRangeCollection<Activity> Activities { get; } = [.. loaded.Where(activity =>
		!activity.IsArchived
		|| draft.ActivityCounts.ContainsKey(activity.Id))]; // archived are shown when selected
	
	public IReadOnlyList<Activity> ArchivedActivities => [.. loaded.Where(activity =>
		activity.IsArchived
		&& !Activities.Contains(activity)
		&& (config.Entries.ActivitiesShowArchived || Draft.Existing?.Activities.Any(item => item.Activity.Id == activity.Id) is true))];

	
	public int GetCount(
		Activity activity) =>
		Draft.ActivityCounts.GetValueOrDefault(activity.Id);

	public void SetCount(
		Activity activity,
		int count)
	{
		if (count > 0)
		{
			Draft.ActivityCounts[activity.Id] = count;

			if (!Activities.Contains(activity))
				Activities.Add(activity);
		}
		else
		{
			Draft.ActivityCounts.Remove(activity.Id);

			if (activity.IsArchived)
				Activities.Remove(activity);
		}

		OnDraftChanged();
	}


	[RelayCommand]
	Task AddAsync() =>
		Navigator.PushAsync(new ActivityEditorViewModel(Navigator, activities, null, activity => SetCount(activity, 1), true, Draft.IsEmbeddedAsPush ? null : CloseAsync));
}
