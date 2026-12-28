using SkeleKit;
using Tintelo.iOS.Models.Settings;

namespace Tintelo.iOS.Views.Settings.Cells;

public sealed class SettingsDisplayRowCell : SettingsRowCell<SettingsDisplayRow>
{
	readonly LabelAccessory labelAccessory;
	
	public SettingsDisplayRowCell()
	{
		HighlightBackground = null;
		
		Accessories.Add(labelAccessory = new LabelAccessory());
	}


	protected override void OnItemChanged(
		SettingsDisplayRow item)
	{
		labelAccessory.Text = item.Text;
	}
}