using Microsoft.Extensions.DependencyInjection;
using SkeleKit;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Models.Palette;
using Tintelo.iOS.Services;
using Tintelo.iOS.Utils.Extensions;

namespace Tintelo.iOS.Views.Calendar;

public class MoodTrack : Overlay
{
	static readonly Mood[] Moods =
	[
		Mood.ExtremelyBad,
		Mood.VeryBad,
		Mood.Bad,
		Mood.Neutral,
		Mood.Good,
		Mood.VeryGood,
		Mood.ExtremelyGood
	];

	static readonly MoodPaletteCatalog MoodPaletteCatalog = SkeleApplication.Current!.Services.GetRequiredService<MoodPaletteCatalog>();


	readonly Grid knobs = new();

	public MoodTrack()
	{
		Grid track = new();

		for (int index = 0; index < Moods.Length; index++)
		{
			Mood mood = Moods[index];

			track.Columns.Add(GridLength.Star);
			track.Children.Add(new Border
			{
				Background = BindingFactory.Bind(MoodPaletteCatalog, catalog => catalog.Current)
					.ConvertTo<Color?>(current => MoodPalette.Get(current, mood).Background)
			}.Column(index));

			knobs.Columns.Add(GridLength.Star);
			knobs.Children.Add(new Border
			{
				IsVisible = false,

				Width = 32,
				Height = 32,
				HorizontalAlignment = HorizontalAlignment.Center,

				CornerRadius = double.PositiveInfinity,
				Background = BindingFactory.Bind(MoodPaletteCatalog, catalog => catalog.Current)
					.ConvertTo<Color?>(current => MoodPalette.Get(current, mood).Background),

				Child = new Image
				{
					HorizontalAlignment = HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center,

					Source = ImageSource.Symbol("checkmark", size: 15, weight: FontWeight.Bold),
					Tint = BindingFactory.Bind(MoodPaletteCatalog, catalog => catalog.Current)
						.ConvertTo<Color?>(current => MoodPalette.Get(current, mood).Foreground)
				}
			}.Column(index));
		}

		Height = 32;

		IsAccessibilityElement = true;

		Children.Add(new Border
		{
			Height = 12,
			VerticalAlignment = VerticalAlignment.Center,

			CornerRadius = 6,
			ClipsToBounds = true,

			Child = track
		});
		Children.Add(knobs);
	}


	public Mood? Value
	{
		get;
		set
		{
			field = value;

			AccessibilityLabel = value?.ToAccessibilityLabel();

			for (int index = 0; index < Moods.Length; index++)
				knobs.Children[index].IsVisible = Moods[index] == value;
		}
	}
}