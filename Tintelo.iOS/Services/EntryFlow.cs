using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Config;
using Tintelo.iOS.Models.Entries;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Utils.Extensions;
using Tintelo.iOS.ViewModels.Entries;

namespace Tintelo.iOS.Services;

public partial class EntryFlow(
	INavigator navigator,
	AppConfig config,
	CurrentDay currentDay,
	CalendarProvider calendar,
	ActivityRepository activities,
	EntryRepository entries) : ObservableObject
{
	async Task<EntryStepViewModel?> CreateStepAsync(
		EntryDraft draft,
		EntryStep step) =>
		step switch
		{
			EntryStep.Mood => new EntryMoodViewModel(navigator, this, draft),
			
			EntryStep.Activities => await activities.GetAsync(includeArchived: true).OrShowAlertWhenFailsAsync(navigator, Texts.Activities_Load_Failed) is IReadOnlyList<Activity> all 
				? new EntryActivitiesViewModel(navigator, this, draft, config, activities, all)
				: null,
			
			EntryStep.Journal => new EntryJournalViewModel(navigator, this, draft),
			
			_ => throw new ArgumentOutOfRangeException(nameof(step))
		};


	public event Action<DateOnly>? Saved;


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
			await navigator.AlertAsync(Texts.Error, Texts.Entry_Load_Failed, Texts.Error_Confirm_Okay);
			return;
		}

		EntryDraft draft = new(date, existing, config.Entries);
		if (await CreateStepAsync(draft, draft.FirstStep) is EntryStepViewModel first)
			await navigator.PresentAsync(first, ModalStyle.Sheet(Detent.Content));
	}

	public async Task ContinueAsync(
		EntryDraft draft,
		EntryStep step)
	{
		if (draft.GetNextStep(step) is not EntryStep next)
		{
			// save
			if (draft.Existing is Entry existing
				? await entries.UpdateAsync(existing.Id, draft.Date, draft.Mood, draft.Journal, draft.ActivityCounts).OrShowAlertWhenFailsAsync(navigator, Texts.Entry_Save_Failed) is null
				: await entries.CreateAsync(draft.Date, draft.Mood, draft.Journal, draft.ActivityCounts).OrShowAlertWhenFailsAsync(navigator, Texts.Entry_Save_Failed) is null)
				return;

			calendar.SetDay(draft.Date, draft.Mood, draft.HasValue(EntryStep.Journal));
			Saved?.Invoke(draft.Date);

			await navigator.DismissAsync();
		}
		else if (await CreateStepAsync(draft, next) is EntryStepViewModel viewModel)
		{
			// continue
			await navigator.PushAsync(viewModel);
		}
	}


	[RelayCommand]
	Task ShowCurrentDayAsync() =>
		ShowAsync(currentDay.Value);
}
