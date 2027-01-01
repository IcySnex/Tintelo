using SkeleKit;
using Tintelo.iOS.Models.Settings;

namespace Tintelo.iOS.Views.Settings.Cells;

public sealed class SettingsDisplayRowCell : SettingsRowCell<SettingsDisplayRow>
{
	readonly Label valueView;
	
	public SettingsDisplayRowCell()
	{
		HighlightBackground = null;
		
		TitleValueView.Children.Add(valueView = new Label
		{
			VerticalAlignment = VerticalAlignment.Center,
			
			TextColor = Colors.SecondaryLabel
		});
	}


	protected override void OnItemChanged(
		SettingsDisplayRow item)
	{
		valueView.Text = item.Text;
	}
}