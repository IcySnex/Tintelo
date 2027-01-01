using SkeleKit;
using Tintelo.iOS.Models.Settings;

namespace Tintelo.iOS.Views.Settings.Cells;

public sealed class SettingsTimeRowCell : SettingsRowCell<SettingsTimeRow>
{
	readonly DatePicker picker;

	public SettingsTimeRowCell()
	{
		HighlightBackground = null;

		TitleValueView.Children.Add(picker = new DatePicker
		{
			Width = 100,
			HorizontalAlignment = HorizontalAlignment.Start,
			VerticalAlignment = VerticalAlignment.Center,
			
			Mode = DatePickerMode.Time,
			Minimum = Bind(item => item.Minimum),
			Maximum = Bind(item => item.Maximum),
			
			Tint = Colors.SecondaryLabel
		});
	}


	protected override void OnItemChanged(
		SettingsTimeRow item)
	{
		picker.Date = item.Date;
	}
}
