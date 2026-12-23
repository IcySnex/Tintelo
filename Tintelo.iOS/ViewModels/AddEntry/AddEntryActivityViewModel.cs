using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Tintelo.iOS.Models.Config;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Services;
using Tintelo.iOS.Utils;

namespace Tintelo.iOS.ViewModels.AddEntry;

public partial class AddActivityViewModel(
	AddEntryFlow addEntry,
	AppConfig config,
	IReadOnlyList<Activity> activities) : ObservableObject
{
	public CountMode CountMode { get; } = config.Entries.CountMode;

	public ObservableRangeCollection<Activity> Activities { get; } = [.. activities.Where(activity =>
		!activity.IsArchived
		|| addEntry.Draft!.ActivityCounts.ContainsKey(activity.Id))]; // archived are shown when selected
	
	public IReadOnlyList<Activity> ArchivedActivities => [.. activities.Where(activity =>
		activity.IsArchived
		&& !Activities.Contains(activity)
		&& (config.Entries.ShowArchivedActivities || addEntry.Draft!.Existing?.Activities.Any(item => item.Activity.Id == activity.Id) is true))];

	
	public int GetCount(
		Activity activity) =>
		addEntry.Draft!.ActivityCounts.GetValueOrDefault(activity.Id);

	public void SetCount(
		Activity activity,
		int count)
	{
		if (count > 0)
		{
			addEntry.Draft!.ActivityCounts[activity.Id] = count;

			if (!Activities.Contains(activity))
				Activities.Add(activity);
		}
		else
		{
			addEntry.Draft!.ActivityCounts.Remove(activity.Id);

			if (activity.IsArchived)
				Activities.Remove(activity);
		}
	}


	[RelayCommand]
	Task CloseAsync() =>
		addEntry.CloseAsync();

	[RelayCommand]
	Task PreviousAsync() =>
		addEntry.PreviousAsync();

	[RelayCommand]
	Task ContinueAsync() =>
		addEntry.ContinueWithJournalAsync();


	[RelayCommand]
	Task AddAsync() =>
		addEntry.AddActivityAsync(activity => SetCount(activity, 1));
}
