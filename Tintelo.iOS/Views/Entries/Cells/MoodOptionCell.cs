using System.Runtime.InteropServices;
using Microsoft.Extensions.DependencyInjection;
using SkeleKit;
using Tintelo.iOS.Models.Entries;
using Tintelo.iOS.Models.Palette;
using Tintelo.iOS.Services;
using Tintelo.iOS.Utils.Extensions;

namespace Tintelo.iOS.Views.Entries.Cells;

public class MoodOptionCell : ItemView<MoodOption>
{
	static readonly MoodPaletteCatalog MoodPaletteCatalog = SkeleApplication.Current!.Services.GetRequiredService<MoodPaletteCatalog>();


	readonly Image checkmark;
	
	public MoodOptionCell()
	{
		Background = BindingFactory.Bind(MoodPaletteCatalog, catalog => catalog.Current)
			.ConvertTo<Color?>(current => Item is null
				? null
				: MoodPalette.Get(current, Item.Mood).Background);
		HighlightBackground = OperatingSystem.IsIOSVersionAtLeast(26)
			? null
			: (BindableBrush)BindingFactory.Bind(MoodPaletteCatalog, catalog => catalog.Current)
				.ConvertTo<Color?>(current => Item is null
					? null
					: MoodPalette.Get(current, Item.Mood).Background.Map(
						light => light with
						{
							Red = Math.Clamp(light.Red * 0.95, 0, 1),
							Green = Math.Clamp(light.Green * 0.95, 0, 1),
							Blue = Math.Clamp(light.Blue * 0.95, 0, 1)
						},
						dark => dark with
						{
							Red = Math.Clamp(dark.Red * 0.85, 0, 1),
							Green = Math.Clamp(dark.Green * 0.85, 0, 1),
							Blue = Math.Clamp(dark.Blue * 0.85, 0, 1)
						}));

		CornerRadius = double.PositiveInfinity;

		IsAccessibilityElement = true;

		Content = checkmark = new Image
		{
			Source = ImageSource.Symbol("checkmark", size: 22, weight: FontWeight.Bold),
			Tint = BindingFactory.Bind(MoodPaletteCatalog, catalog => catalog.Current)
				.ConvertTo<Color?>(current => Item is null
					? null
					: MoodPalette.Get(current, Item.Mood).Foreground),

			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
	}
	

	protected override void OnItemChanged(
		MoodOption item)
	{
		checkmark.IsVisible = item.IsSelected;

		AccessibilityLabel = item.Mood.ToAccessibilityLabel();
		AccessibilityTraits = item.IsSelected ? AccessibilityTrait.Button | AccessibilityTrait.Selected : AccessibilityTrait.Button;
	}
}
