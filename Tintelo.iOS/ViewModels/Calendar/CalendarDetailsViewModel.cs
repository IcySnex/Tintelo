using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Services;
using Tintelo.iOS.Utils.Extensions;

namespace Tintelo.iOS.ViewModels.Calendar;

public partial class CalendarDetailsViewModel : ObservableObject
{
	readonly ILogger<CalendarDetailsViewModel> logger;
	readonly INavigator navigator;
	readonly ISplitView split;
	readonly CalendarProvider calendar;
	readonly EntryRepository entries;
	readonly EntryFlow flow;

	bool isLoaded;

	public CalendarDetailsViewModel(
		ILogger<CalendarDetailsViewModel> logger,
		INavigator navigator,
		ISplitView split,
		CurrentDay currentDay,
		CalendarProvider calendar,
		EntryRepository entries,
		EntryFlow flow)
	{
		this.logger = logger;
		this.navigator = navigator;
		this.split = split;
		this.calendar = calendar;
		this.entries = entries;
		this.flow = flow;

		Date = currentDay.Value;

		flow.Saved += date => date == Date ? LoadAsync(date) : Task.CompletedTask;
	}


	[ObservableProperty]
	public partial DateOnly Date { get; private set; }
	
	[ObservableProperty]
	public partial Entry? Entry { get; private set; } // null when the day has none


	public async Task LoadAsync(
		DateOnly date)
	{
		try
		{
			Entry? entry = await entries.GetByDateAsync(date);

			Date = date;
			Entry = entry;

			isLoaded = true;
		}
		catch (Exception ex)
		{
			logger.LogError(ex, "Loading entry failed for day: {date}", date);
			isLoaded = false;
		}
	}

	public async Task<bool> EnsureLoadedAsync(
		DateOnly date)
	{
		if (!isLoaded || Date != date)
			await LoadAsync(date);

		return isLoaded;
	}

	public async Task DockAsync()
	{
		if (split.IsCollapsed || !await navigator.TryDismissAsync(this))
			return;

		await navigator.SelectTabAsync(Texts.Calendar);
		split.Show(SplitViewColumn.Primary);
	}


	[RelayCommand]
	Task AddAsync() =>
		flow.ShowAsync(Date);

	[RelayCommand]
	Task EditAsync() =>
		flow.ShowAsync(Date, split.IsCollapsed);

	[RelayCommand]
	async Task DeleteAsync()
	{
		if (Entry is not Entry entry || !await navigator.ConfirmAsync(
			Texts.Question,
			Texts.Entry_Delete_Description,
			Texts.Question_Confirm_Delete,
			Texts.Question_Confirm_Keep,
			true))
			return;

		if (await entries.DeleteAsync(entry.Id).OrShowAlertWhenFailsAsync(navigator, Texts.Entry_Delete_Failed) is null)
			return;

		calendar.RemoveDay(entry.Date);

		await navigator.TryDismissAsync(this);
		if (Date == entry.Date)
			Entry = null;
	}
}
