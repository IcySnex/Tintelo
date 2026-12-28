using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Tintelo.iOS.Models.Config;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Services;
using Tintelo.iOS.Utils;

namespace Tintelo.iOS.ViewModels.Entries;

public partial class EntryActivitiesViewModel(
	EntryFlow flow,
	AppConfig config,
	IReadOnlyList<Activity> activities) : ObservableObject
{
	public CountMode CountMode { get; } = config.Entries.CountMode;

	public ObservableRangeCollection<Activity> Activities { get; } = [.. activities.Where(activity =>
		!activity.IsArchived
		|| flow.Draft!.ActivityCounts.ContainsKey(activity.Id))]; // archived are shown when selected
	
	public IReadOnlyList<Activity> ArchivedActivities => [.. activities.Where(activity =>
		activity.IsArchived
		&& !Activities.Contains(activity)
		&& (config.Entries.ShowArchivedActivities || flow.Draft!.Existing?.Activities.Any(item => item.Activity.Id == activity.Id) is true))];

	
	public int GetCount(
		Activity activity) =>
		flow.Draft!.ActivityCounts.GetValueOrDefault(activity.Id);

	public void SetCount(
		Activity activity,
		int count)
	{
		if (count > 0)
		{
			flow.Draft!.ActivityCounts[activity.Id] = count;

			if (!Activities.Contains(activity))
				Activities.Add(activity);
		}
		else
		{
			flow.Draft!.ActivityCounts.Remove(activity.Id);

			if (activity.IsArchived)
				Activities.Remove(activity);
		}
	}


	[RelayCommand]
	Task CloseAsync() =>
		flow.CloseAsync();

	[RelayCommand]
	Task PreviousAsync() =>
		flow.PreviousAsync();

	[RelayCommand]
	Task ContinueAsync() =>
		flow.ContinueWithJournalAsync();


	[RelayCommand]
	Task AddAsync() =>
		flow.AddActivityAsync(activity => SetCount(activity, 1));
}
