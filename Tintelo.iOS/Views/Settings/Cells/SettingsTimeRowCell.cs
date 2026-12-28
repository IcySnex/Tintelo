using SkeleKit;
using Tintelo.iOS.Models.Settings;

namespace Tintelo.iOS.Views.Settings.Cells;

public sealed class SettingsTimeRowCell : SettingsRowCell<SettingsTimeRow>
{
	readonly DatePicker picker;

	public SettingsTimeRowCell()
	{
		HighlightBackground = null;

		ContainerView.Columns.Add(GridLength.Auto);
		ContainerView.Children.Add((picker = new DatePicker
		{
			Width = 100,
			VerticalAlignment = VerticalAlignment.Center,
			
			Mode = DatePickerMode.Time,
			Minimum = Bind(item => item.Minimum),
			Maximum = Bind(item => item.Maximum),
			
			Tint = Colors.SecondaryLabel
		}).Column(2));
	}


	protected override void OnItemChanged(
		SettingsTimeRow item)
	{
		picker.Date = item.Date;
	}
}
