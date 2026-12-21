using SkeleKit;
using Tintelo.iOS.Models.Settings;
using Tintelo.iOS.ViewModels.Settings;
using Tintelo.iOS.Views.Settings.Cells;

namespace Tintelo.iOS.Views.Settings;

[Page]
public class SettingsActivityIconView : ContentView<SettingsActivityIconViewModel>
{
	public SettingsActivityIconView(SettingsActivityIconViewModel viewModel) : base(viewModel)
	{
		Background = Colors.GroupedBackground;
		HidesNavigationBar = true;

		Content = new CollectionView<ActivityIconOption>
		{
			Layout = CollectionLayout.AdaptiveGrid(
				minimumItemWidth: 48,
				spacing: 12,
				itemAspectRatio: 1,
				outerSpacing: new Thickness(16, 32, 16, 16)),

			RetainsHighlight = false,

			ItemTemplate = static () => new ActivityIconCell(),

			ItemsSource = viewModel.Icons,
			ItemCommand = viewModel.SelectCommand
		};
	}
}
