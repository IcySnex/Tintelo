using CommunityToolkit.Mvvm.ComponentModel;
using SkeleKit;
using Tintelo.iOS.Models.Entries;
using Tintelo.iOS.Services;

namespace Tintelo.iOS.ViewModels.Entries;

public partial class EntryJournalViewModel(
	INavigator navigator,
	EntryFlow flow,
	EntryDraft draft) : EntryStepViewModel(navigator, flow, draft, EntryStep.Journal)
{
	[ObservableProperty]
	public partial string Journal { get; set; } = draft.Journal;

	partial void OnJournalChanged(
		string value)
	{
		Draft.Journal = value;
		OnDraftChanged();
	}
}
