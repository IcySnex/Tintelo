using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Tintelo.iOS.Services;

namespace Tintelo.iOS.ViewModels.AddEntry;

public partial class AddJournalViewModel(
	AddEntryFlow addEntry) : ObservableObject
{
    [ObservableProperty]
    public partial string Journal { get; set; } = addEntry.Draft!.Journal;

    partial void OnJournalChanged(
		string value) =>
		addEntry.Draft!.Journal = value;


	[RelayCommand]
	Task CloseAsync() =>
		addEntry.CloseAsync(true);

	[RelayCommand]
	Task PreviousAsync() =>
		addEntry.PreviousAsync();

	[RelayCommand]
	Task SaveAsync() =>
		addEntry.CloseAsync(false);
}
