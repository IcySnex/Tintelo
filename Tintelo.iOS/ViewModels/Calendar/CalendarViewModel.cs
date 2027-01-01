using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Calendar;
using Tintelo.iOS.Services;
using Tintelo.iOS.ViewModels.Settings;

namespace Tintelo.iOS.ViewModels.Calendar;

public partial class CalendarViewModel(
	INavigator navigator,
	ISplitView split,
	CurrentDay currentDay,
	CalendarProvider calendar,
	CalendarDetailsViewModel details,
	EntryFlow flow) : ObservableObject
{
	bool IsOpening =>
		OpenSettingsCommand.IsRunning || OpenDayCommand.IsRunning || OpenCurrentDayCommand.IsRunning;


	async Task ShowDetailsAsync(
		DateOnly date)
	{
		if (!await details.EnsureLoadedAsync(date))
		{
			await navigator.AlertAsync(Texts.Error, Texts.Entry_Load_Failed, Texts.Error_Confirm_Okay);
			return;
		}

		if (split.IsCollapsed)
		{
			await navigator.PresentAsync<CalendarDetailsViewModel>(ModalStyle.Sheet(Detent.Content));
			return;
		}

		await navigator.SelectTabAsync(Texts.Calendar);
		split.Show(SplitViewColumn.Primary);
	}


	public CalendarProvider Calendar { get; } = calendar;


	public async Task EnsureLoadedAsync()
	{
		if (!await Calendar.EnsureLoadedAsync() || !await details.EnsureLoadedAsync(details.Date))
			await navigator.AlertAsync(Texts.Error, Texts.Calendar_Load_Failed, Texts.Error_Confirm_Okay);
	}


	[RelayCommand]
	Task OpenSettingsAsync() =>
		IsOpening ? Task.CompletedTask : navigator.PresentAsync<SettingsViewModel>(ModalStyle.FormSheet);


	[RelayCommand]
	async Task OpenDayAsync(
		CalendarDaySummary summary)
	{
		if (IsOpening || summary.Key > currentDay.Value)
			return;

		if (!summary.HasEntry && split.IsCollapsed)
		{
			await flow.ShowAsync(details, summary.Key);
			return;
		}

		await ShowDetailsAsync(summary.Key);
	}

	[RelayCommand]
	async Task OpenCurrentDayAsync()
	{
		if (IsOpening)
			return;

		DateOnly today = currentDay.Value;

		if (await details.EnsureLoadedAsync(today) && details.Entry is null)
		{
			await flow.ShowAsync(details, today);
			return;
		}

		await ShowDetailsAsync(today);
	}
}
