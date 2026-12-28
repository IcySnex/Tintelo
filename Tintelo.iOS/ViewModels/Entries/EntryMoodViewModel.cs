using System.Globalization;
using CommunityToolkit.Mvvm.Input;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Entries;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Services;
using Tintelo.iOS.Utils;

namespace Tintelo.iOS.ViewModels.Entries;

public partial class EntryMoodViewModel(
	INavigator navigator,
	EntryFlow flow,
	EntryDraft draft) : EntryStepViewModel(navigator, flow, draft, EntryStep.Mood)
{
	public DateOnly Date => Draft.Date;
	
	public string Title => Date.ToString(Texts.DateTime_Format_yMMMMd, CultureInfo.CurrentCulture);

	public ObservableRangeCollection<MoodOption> Moods { get; } = new()
	{
		new(Mood.ExtremelyBad, draft.Mood is Mood.ExtremelyBad),
		new(Mood.VeryBad, draft.Mood is Mood.VeryBad),
		new(Mood.Bad, draft.Mood is Mood.Bad),
		new(Mood.Neutral, draft.Mood is Mood.Neutral),
		new(Mood.Good, draft.Mood is Mood.Good),
		new(Mood.VeryGood, draft.Mood is Mood.VeryGood),
		new(Mood.ExtremelyGood, draft.Mood is Mood.ExtremelyGood)
	};

	public Mood? SelectedMood => Moods.FirstOrDefault(o => o.IsSelected)?.Mood;


	[RelayCommand]
	void SelectMood(
		MoodOption option)
	{
		// reselecting = cleaaaaring
		Mood? mood = option.Mood == SelectedMood && !IsRequired ? null : option.Mood;

		for (int index = 0; index < Moods.Count; index++)
		{
			MoodOption current = Moods[index];
			bool selected = current.Mood == mood;

			if (current.IsSelected != selected)
				Moods[index] = current with { IsSelected = selected };
		}

		Draft.Mood = mood;
		OnPropertyChanged(nameof(SelectedMood));
		OnDraftChanged();
	}
}
