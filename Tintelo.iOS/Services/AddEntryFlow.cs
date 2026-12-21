using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.AddEntry;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Utils.Extensions;
using Tintelo.iOS.ViewModels.AddEntry;
using Tintelo.iOS.ViewModels.Settings;

namespace Tintelo.iOS.Services;

public partial class AddEntryFlow(
	INavigator navigator,
	CurrentDay currentDay,
	ActivityRepository activities) : ObservableObject
{
	public EntryDraft? Draft { get; private set; }


	public Task ShowAsync(
		DateOnly date)
	{
		Draft = new(date);
		
		AddMoodViewModel vm = new(this);
		return navigator.PresentAsync(vm, ModalStyle.Sheet(Detent.Content));
	}

	public async Task CloseAsync(
		bool showWarning)
	{
		if (showWarning && !await navigator.ConfirmAsync(
			Texts.Question,
			Texts.AddEntry_Close_Description,
			Texts.Question_Confirm_Discard,
			Texts.Question_Confirm_Stay,
			true))
			return;
		
		await navigator.DismissAsync();
	}

	public Task PreviousAsync() =>
		navigator.PopAsync();
	
	public async Task ContinueWithActivitiesAsync()
	{
		if (Draft is null)
			throw new InvalidOperationException("Start the add flow before pushing its steps.");

		if (await activities.GetAsync().OrShowAlertWhenFailsAsync(navigator, Texts.Settings_Entries_Activities_Load_Failed) is not IReadOnlyList<Activity> active)
			return;

		AddActivityViewModel vm = new(this, active);
		await navigator.PushAsync(vm);
	}


	public Task AddActivityAsync(
		Action<Activity> created) =>
		navigator.PushAsync(new SettingsNewActivityViewModel(navigator, activities, created, () => CloseAsync(true)));


	[RelayCommand]
	Task ShowCurrentDayAsync() =>
		ShowAsync(currentDay.Value);
}
