using SkeleKit;
using Tintelo.iOS.Models.Settings;

namespace Tintelo.iOS.Views.Settings.Cells;

public sealed class SettingsSectionHeaderCell : ItemView<SettingsSection>
{
	public SettingsSectionHeaderCell()
	{
		HighlightBackground = null;

		Content = new Label
		{
			Margin = new(16, 12, 16, 8),

			IsVisible = Bind(section => section.Title)
				.ConvertTo(title => title is not null),
			Text = Bind(section => section.Title),
			TextColor = Colors.SecondaryLabel,
			FontWeight = FontWeight.Semibold,
			
			MaxLines = 1
		};
	}
}
