using SkeleKit;
using Tintelo.iOS.Models.Settings;

namespace Tintelo.iOS.Views.Settings.Cells;

public sealed class SettingsSectionFooterCell : ItemView<SettingsSection>
{
	readonly Label label;

	public SettingsSectionFooterCell()
	{
		HighlightBackground = null;

		Content = new Border
		{
			Padding = new(0, 0, 0, 16),

			Child = label = new Label
			{
				Margin = new(16, 8, 16, 0),

				TextStyle = TextStyle.Footnote,
				TextColor = Colors.SecondaryLabel
			}
		};
	}


	protected override void OnItemChanged(
		SettingsSection item)
	{
		label.Text = item.Footer ?? default;
		label.IsVisible = item.Footer is not null;
	}
}
