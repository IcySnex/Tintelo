using SkeleKit;
using Tintelo.iOS.Models.Settings;

namespace Tintelo.iOS.Views.Settings.Cells;

public sealed class SettingsNavigationRowCell : SettingsRowCell<SettingsNavigationRow>
{
	readonly Label valueView;

	public SettingsNavigationRowCell()
	{
		ContainerView.Margin = new(16, 4, 8, 4);

		TitleValueView.Children.Add(valueView = new Label
		{
			VerticalAlignment = VerticalAlignment.Center,
			
			TextColor = Colors.SecondaryLabel
		});
		Accessories.Add(new DisclosureAccessory());
	}
	
	
	protected override void OnItemChanged(
		SettingsNavigationRow item)
	{
		valueView.Text = item.Text ?? default;
	}
}