using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Services;
using Tintelo.iOS.Utils;

namespace Tintelo.iOS.ViewModels.AddEntry;

public partial class AddActivityViewModel(
	AddEntryFlow addEntry,
	IReadOnlyList<Activity> activities) : ObservableObject
{
	public ObservableRangeCollection<Activity> Activities { get; } = new(activities);

	public bool IsSelected(
		Activity activity) =>
		addEntry.Draft!.ActivityIds.Contains(activity.Id);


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
	void Toggle(
		Activity activity)
	{
		HashSet<Guid> selected = addEntry.Draft!.ActivityIds;

		if (!selected.Remove(activity.Id))
			selected.Add(activity.Id);
	}
	
	[RelayCommand]
	Task AddAsync() =>
		addEntry.AddActivityAsync(activity =>
		{
			addEntry.Draft!.ActivityIds.Add(activity.Id);
			Activities.Add(activity);
		});
}
