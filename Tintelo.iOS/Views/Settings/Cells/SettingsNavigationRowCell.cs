using SkeleKit;
using Tintelo.iOS.Models.Settings;

namespace Tintelo.iOS.Views.Settings.Cells;

public sealed class SettingsNavigationRowCell : SettingsRowCell<SettingsNavigationRow>
{
	readonly LabelAccessory labelAccessory;

	public SettingsNavigationRowCell()
	{
		Accessories.Add(labelAccessory = new LabelAccessory());
		Accessories.Add(new DisclosureAccessory());
	}
	
	
	protected override void OnItemChanged(
		SettingsNavigationRow item)
	{
		labelAccessory.Text = item.Text ?? default;
	}
}