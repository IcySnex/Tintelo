using SkeleKit;
using Tintelo.iOS.Elements;
using Tintelo.iOS.Models.Settings;

namespace Tintelo.iOS.Views.Settings.Cells;

public abstract class SettingsRowCell<TRow> : ItemView<TRow>
	where TRow : SettingsRow
{
	protected Grid ContainerView { get; }
	protected Image IconView { get; }
	protected TitleValuePanel TitleValueView { get; }
	protected Label TextView { get; }
	
	protected SettingsRowCell()
	{
		Background = Colors.SecondaryGroupedBackground;

		Content = ContainerView = new()
		{
			Margin = new(16, 4),
			ColumnSpacing = 16,
			Columns =
			{
				24,
				GridLength.Star
			},
			Children =
			{
				(IconView = new()
				{
					VerticalAlignment = VerticalAlignment.Center,
					Height = 24,
					Width = 24,
					
					Appearance = Appearance.Light,
					Tint = Colors.Label,
					
					Source = Bind(row => row.Icon)
						.ConvertTo(icon => ImageSource.Symbol(icon, scale: SymbolScale.Small))
				}),
				(TitleValueView = new()
				{
					VerticalAlignment = VerticalAlignment.Center,
					Spacing = 16,
					
					Children =
					{
						(TextView = new()
						{
							VerticalAlignment = VerticalAlignment.Center,
							Margin = new(0, 4),
							
							Text = Bind(row => row.Title),
							MaxLines = 2
						})
					}
				}).Column(1)
			}
		};
	}
}
