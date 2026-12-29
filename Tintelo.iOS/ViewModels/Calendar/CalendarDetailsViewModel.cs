using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Services;

namespace Tintelo.iOS.ViewModels.Calendar;

public partial class CalendarDetailsViewModel : ObservableObject
{
	readonly INavigator navigator;
	readonly EntryRepository entries;
	readonly EntryFlow flow;

	public CalendarDetailsViewModel(
		INavigator navigator,
		CurrentDay currentDay,
		EntryRepository entries,
		EntryFlow flow)
	{
		this.navigator = navigator;
		this.entries = entries;
		this.flow = flow;

		Date = currentDay.Value;

		flow.Saved += date =>
		{
			if (date == Date)
				_ = LoadAsync(date);
		};

		currentDay.PropertyChanged += (_, _) =>
		{
			// without an entry nothing was picked, so keep showing today
			if (Entry is null)
				_ = LoadAsync(currentDay.Value);
		};
	}


	[ObservableProperty]
	public partial DateOnly Date { get; private set; }

	// null until loaded or when the day has none
	[ObservableProperty]
	public partial Entry? Entry { get; private set; }

	// only true once loaded, so the notice doesn't flash before
	[ObservableProperty]
	public partial bool IsUnfilled { get; private set; }


	public async Task<bool> LoadAsync(
		DateOnly date)
	{
		Entry? entry;
		try
		{
			entry = await entries.GetByDateAsync(date);
		}
		catch
		{
			await navigator.AlertAsync(Texts.Error, Texts.Entry_Load_Failed, Texts.Error_Confirm_Okay);
			return false;
		}

		Date = date;
		Entry = entry;
		IsUnfilled = entry is null;

		return true;
	}


	[RelayCommand]
	Task AddAsync() =>
		flow.ShowAsync(Date);

	[RelayCommand]
	void Edit()
	{ }

	[RelayCommand]
	void Delete()
	{ }
}
