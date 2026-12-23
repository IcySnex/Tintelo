using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.AddEntry;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Services;
using Tintelo.iOS.Utils;

namespace Tintelo.iOS.ViewModels.AddEntry;

public partial class AddMoodViewModel(
	AddEntryFlow addEntry) : ObservableObject
{
	public DateOnly Date => addEntry.Draft!.Date;
	
	public string Title => Date.ToString(Texts.DateTime_Format_yMMMMd, CultureInfo.CurrentCulture);

	public ObservableRangeCollection<MoodOption> Moods { get; } = new()
	{
		new(Mood.ExtremelyBad, addEntry.Draft!.Mood is Mood.ExtremelyBad),
		new(Mood.VeryBad, addEntry.Draft!.Mood is Mood.VeryBad),
		new(Mood.Bad, addEntry.Draft!.Mood is Mood.Bad),
		new(Mood.Neutral, addEntry.Draft!.Mood is Mood.Neutral),
		new(Mood.Good, addEntry.Draft!.Mood is Mood.Good),
		new(Mood.VeryGood, addEntry.Draft!.Mood is Mood.VeryGood),
		new(Mood.ExtremelyGood, addEntry.Draft!.Mood is Mood.ExtremelyGood)
	};

	public Mood? SelectedMood => Moods.FirstOrDefault(o => o.IsSelected)?.Mood;


	public Task<bool> ConfirmCloseAsync() =>
		addEntry.ConfirmCloseAsync();
	
	[RelayCommand]
	Task CloseAsync() =>
		addEntry.CloseAsync();

	[RelayCommand]
	Task ContinueAsync() =>
		addEntry.ContinueWithActivitiesAsync();
	
	[RelayCommand]
	void SelectMood(
		MoodOption option)
	{
		for (int index = 0; index < Moods.Count; index++)
		{
			MoodOption current = Moods[index];
			bool selected = current.Mood == option.Mood;

			if (current.IsSelected != selected)
				Moods[index] = current with { IsSelected = selected };
		}

		addEntry.Draft!.Mood = option.Mood;
		OnPropertyChanged(nameof(SelectedMood));
	}
}
