using SkeleKit;
using Tintelo.iOS.Models.Settings;

namespace Tintelo.iOS.Views.Settings.Cells;

public sealed class SettingsToggleRowCell : SettingsRowCell<SettingsToggleRow>
{
	readonly Switch toggle;


	public SettingsToggleRowCell()
	{
		HighlightBackground = null;

		ContainerView.Columns.Add(GridLength.Auto);
		ContainerView.Children.Add((toggle = new Switch
		{
			VerticalAlignment = VerticalAlignment.Center
		}).Column(2));
	}


	protected override void OnItemChanged(
		SettingsToggleRow row)
	{
		toggle.IsOn = row.IsOn;
	}
}
