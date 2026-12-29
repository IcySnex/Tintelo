using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Calendar;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Services;
using Tintelo.iOS.Utils.Extensions;
using Tintelo.iOS.ViewModels.Settings;

namespace Tintelo.iOS.ViewModels.Calendar;

public partial class CalendarViewModel(
	INavigator navigator,
	ISplitView split,
	CurrentDay currentDay,
	CalendarProvider calendar,
	EntryRepository entries,
	CalendarDetailsViewModel details,
	EntryFlow flow) : ObservableObject
{
	public CalendarProvider Calendar { get; } = calendar;


	public async Task EnsureLoadedAsync()
	{
		if (!await Calendar.EnsureLoadedAsync())
			await navigator.AlertAsync(Texts.Error, Texts.Calendar_Load_Failed, Texts.Error_Confirm_Okay);
	}


	[RelayCommand]
	Task OpenSettingsAsync() =>
		navigator.PresentAsync<SettingsViewModel>(ModalStyle.FormSheet);


	[RelayCommand]
	async Task OpenDayAsync(
		CalendarDaySummary summary)
	{
		if (summary.Key > currentDay.Value)
			return;

		if (!summary.HasEntry)
		{
			await flow.ShowAsync(summary.Key);
			return;
		}

		if (await entries.GetByDateAsync(summary.Key).OrShowAlertWhenFailsAsync(navigator, Texts.Entry_Load_Failed) is not Entry entry)
			return;

		details.Entry = entry;

		if (split.IsCollapsed)
			await navigator.PresentAsync<CalendarDetailsViewModel>(ModalStyle.Sheet(Detent.Content));
		else
			split.Show(SplitViewColumn.Primary);
	}
}
