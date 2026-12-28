using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Entries;
using Tintelo.iOS.Services;

namespace Tintelo.iOS.ViewModels.Entries;

public abstract partial class EntryStepViewModel(
	INavigator navigator,
	EntryFlow flow,
	EntryDraft draft,
	EntryStep step) : ObservableObject
{
	protected INavigator Navigator => navigator;

	protected EntryDraft Draft => draft;

	protected bool IsRequired => draft.IsRequired(step);


	public bool IsFirst => draft.FirstStep == step;

	public bool IsLast => draft.GetNextStep(step) is null;

	public bool CanContinue => draft.CanContinue(step);


	protected void OnDraftChanged() =>
		OnPropertyChanged(nameof(CanContinue));


	public async Task<bool> ConfirmCloseAsync() =>
		!draft.HasChanges || await navigator.ConfirmAsync(
			Texts.Question,
			draft.Existing is null ? Texts.Entry_Close_Description : Texts.Entry_Close_Changes_Description,
			Texts.Question_Confirm_Discard,
			Texts.Question_Confirm_Stay,
			true);

	[RelayCommand]
	protected async Task CloseAsync()
	{
		if (await ConfirmCloseAsync())
			await navigator.DismissAsync();
	}

	[RelayCommand]
	Task PreviousAsync() =>
		navigator.PopAsync();

	[RelayCommand]
	Task ContinueAsync() =>
		flow.ContinueAsync(draft, step);
}
