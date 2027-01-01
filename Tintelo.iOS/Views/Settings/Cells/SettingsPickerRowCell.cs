using SkeleKit;
using Tintelo.iOS.Models.Settings;

namespace Tintelo.iOS.Views.Settings.Cells;

public sealed class SettingsPickerRowCell : SettingsRowCell<SettingsPickerRow>
{
	readonly Picker<string> picker;
	
	public SettingsPickerRowCell()
	{
		HighlightBackground = null;

		TitleValueView.Children.Add(picker = new Picker<string>
		{
			HorizontalAlignment = HorizontalAlignment.Start,
			VerticalAlignment = VerticalAlignment.Center,
			Padding = OperatingSystem.IsIOSVersionAtLeast(26) ? null : Thickness.Zero,
			
			Tint = Bind(item => item.Color),
			Kind = OperatingSystem.IsIOSVersionAtLeast(26) ? ButtonStyle.Tinted : ButtonStyle.Plain,
			
			ItemsSource = Bind(item => item.Options)
		});
	}


	protected override void OnItemChanged(
		SettingsPickerRow item)
	{
		picker.SelectedItem = item.SelectedOption;
	}
}
