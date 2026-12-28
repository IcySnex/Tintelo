using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Entries;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Services;
using Tintelo.iOS.Utils;

namespace Tintelo.iOS.ViewModels.Entries;

public partial class EntryMoodViewModel(
	EntryFlow flow) : ObservableObject
{
	public DateOnly Date => flow.Draft!.Date;
	
	public string Title => Date.ToString(Texts.DateTime_Format_yMMMMd, CultureInfo.CurrentCulture);

	public ObservableRangeCollection<MoodOption> Moods { get; } = new()
	{
		new(Mood.ExtremelyBad, flow.Draft!.Mood is Mood.ExtremelyBad),
		new(Mood.VeryBad, flow.Draft!.Mood is Mood.VeryBad),
		new(Mood.Bad, flow.Draft!.Mood is Mood.Bad),
		new(Mood.Neutral, flow.Draft!.Mood is Mood.Neutral),
		new(Mood.Good, flow.Draft!.Mood is Mood.Good),
		new(Mood.VeryGood, flow.Draft!.Mood is Mood.VeryGood),
		new(Mood.ExtremelyGood, flow.Draft!.Mood is Mood.ExtremelyGood)
	};

	public Mood? SelectedMood => Moods.FirstOrDefault(o => o.IsSelected)?.Mood;


	public Task<bool> ConfirmCloseAsync() =>
		flow.ConfirmCloseAsync();
	
	[RelayCommand]
	Task CloseAsync() =>
		flow.CloseAsync();

	[RelayCommand]
	Task ContinueAsync() =>
		flow.ContinueWithActivitiesAsync();
	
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

		flow.Draft!.Mood = option.Mood;
		OnPropertyChanged(nameof(SelectedMood));
	}
}
