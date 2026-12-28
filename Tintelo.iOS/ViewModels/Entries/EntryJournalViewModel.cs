using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Tintelo.iOS.Services;

namespace Tintelo.iOS.ViewModels.Entries;

public partial class EntryJournalViewModel(
	EntryFlow flow) : ObservableObject
{
    [ObservableProperty]
    public partial string Journal { get; set; } = flow.Draft!.Journal;

    partial void OnJournalChanged(
		string value) =>
		flow.Draft!.Journal = value;


	[RelayCommand]
	Task CloseAsync() =>
		flow.CloseAsync();

	[RelayCommand]
	Task PreviousAsync() =>
		flow.PreviousAsync();

	[RelayCommand]
	Task SaveAsync() =>
		flow.SaveAsync();
}
