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

	public ObservableRangeCollection<Activity> Activities { get; } = new(activities);

	
	public int GetCount(
		Activity activity) =>
		addEntry.Draft!.ActivityCounts.GetValueOrDefault(activity.Id);

	public void SetCount(
		Activity activity,
		int count)
	{
		if (count > 0)
			addEntry.Draft!.ActivityCounts[activity.Id] = count;
		else
			addEntry.Draft!.ActivityCounts.Remove(activity.Id);
	}


	[RelayCommand]
	Task CloseAsync() =>
		addEntry.CloseAsync(true);

	[RelayCommand]
	Task PreviousAsync() =>
		addEntry.PreviousAsync();

	[RelayCommand]
	Task ContinueAsync() =>
		addEntry.ContinueWithJournalAsync();


	[RelayCommand]
	Task AddAsync() =>
		addEntry.AddActivityAsync(activity =>
		{
			SetCount(activity, 1);
			Activities.Add(activity);
		});
}
