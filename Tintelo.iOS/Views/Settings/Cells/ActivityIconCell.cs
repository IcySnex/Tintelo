using SkeleKit;
using Tintelo.iOS.Models.Settings;
using Tintelo.iOS.Utils.Extensions;

namespace Tintelo.iOS.Views.Settings.Cells;

public class ActivityIconCell : ItemView<ActivityIconOption>
{
	readonly Image icon;

	public ActivityIconCell()
	{
		CornerRadius = double.PositiveInfinity;

		Content = icon = new Image
		{
			Width = 26,
			Height = 26,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
	}


	protected override void OnItemChanged(
		ActivityIconOption item)
	{
		Background = item.IsSelected
			? item.Color.WithAlpha(0.2)
			: Colors.SecondaryGroupedBackground;

		icon.Source = ImageSource.Symbol(item.Icon.ToSymbol(), size: 26, weight: FontWeight.Semibold);
		icon.Tint = item.IsSelected
			? item.Color
			: Colors.SecondaryLabel;
		icon.Opacity = item.Icon.HasValue || item.IsSelected ? 1 : 0.5;
	}
}
