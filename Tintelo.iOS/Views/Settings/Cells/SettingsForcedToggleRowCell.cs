using SkeleKit;
using Tintelo.iOS.Models.Settings;

namespace Tintelo.iOS.Views.Settings.Cells;

public sealed class SettingsForcedToggleRowCell : SettingsRowCell<SettingsForcedToggleRow>
{
	public SettingsForcedToggleRowCell()
	{
		HighlightBackground = null;

		ContainerView.Columns.Add(GridLength.Auto);
		ContainerView.Children.Add(new Switch
		{
			IsEnabled = false,
			Opacity = 0.5,
			
			VerticalAlignment = VerticalAlignment.Center,
			
			IsOn = Bind(item => item.IsOn),
		}.Column(2));
	}
}
