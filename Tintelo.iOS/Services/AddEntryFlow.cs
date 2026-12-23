using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.AddEntry;
using Tintelo.iOS.Models.Config;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Utils.Extensions;
using Tintelo.iOS.ViewModels.AddEntry;
using Tintelo.iOS.ViewModels.Settings;

namespace Tintelo.iOS.Services;

public partial class AddEntryFlow(
	INavigator navigator,
	AppConfig config,
	CurrentDay currentDay,
	CalendarProvider calendar,
	ActivityRepository activities,
	EntryRepository entries) : ObservableObject
{
	public EntryDraft? Draft { get; private set; }


	public async Task ShowAsync(
		DateOnly date)
	{
		Entry? existing;
		try
		{
			existing = await entries.GetByDateAsync(date);
		}
		catch
		{
			await navigator.AlertAsync(Texts.Error, Texts.AddEntry_Load_Failed, Texts.Error_Confirm_Okay);
			return;
		}

		Draft = new(date, existing);
		
		AddMoodViewModel vm = new(this);
		await navigator.PresentAsync(vm, ModalStyle.Sheet(Detent.Content));
	}

	public async Task<bool> ConfirmCloseAsync() =>
		!Draft!.HasChanges || await navigator.ConfirmAsync(
			Texts.Question,
			Draft.Existing is null ? Texts.AddEntry_Close_Description : Texts.AddEntry_Close_Changes_Description,
			Texts.Question_Confirm_Discard,
			Texts.Question_Confirm_Stay,
			true);
	public async Task CloseAsync()
	{
		if (await ConfirmCloseAsync())
			await navigator.DismissAsync();
	}

	public Task PreviousAsync() =>
		navigator.PopAsync();
	
	public async Task ContinueWithActivitiesAsync()
	{
		if (await activities.GetAsync(includeArchived: true).OrShowAlertWhenFailsAsync(navigator, Texts.Settings_Entries_Activities_Load_Failed) is not IReadOnlyList<Activity> all)
			return;

		await navigator.PushAsync(new AddActivityViewModel(this, config, all));
	}
	public Task AddActivityAsync(
		Action<Activity> created) =>
		navigator.PushAsync(new SettingsNewActivityViewModel(navigator, activities, created, CloseAsync));

	public Task ContinueWithJournalAsync() =>
		navigator.PushAsync(new AddJournalViewModel(this));

	public async Task SaveAsync()
	{
		if (Draft is not EntryDraft draft || draft.Mood is null)
			return;

		if (draft.Existing is Entry existing
			? await entries.UpdateAsync(existing.Id, draft.Date, draft.Mood.Value, draft.Journal, draft.ActivityCounts).OrShowAlertWhenFailsAsync(navigator, Texts.AddEntry_Save_Failed) is null
			: await entries.CreateAsync(draft.Date, draft.Mood.Value, draft.Journal, draft.ActivityCounts).OrShowAlertWhenFailsAsync(navigator, Texts.AddEntry_Save_Failed) is null)
			return;

		calendar.SetDay(draft.Date, draft.Mood.Value, !string.IsNullOrWhiteSpace(draft.Journal));
		await navigator.DismissAsync();
	}
	

	[RelayCommand]
	Task ShowCurrentDayAsync() =>
		ShowAsync(currentDay.Value);
}
