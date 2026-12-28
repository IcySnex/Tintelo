using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.ViewModels.Settings;
using Tintelo.iOS.Views.Settings.Cells;

namespace Tintelo.iOS.Views.Settings;

[Page]
public class MoodPalettePickerView : ContentView<MoodPalettePickerViewModel>
{
	public MoodPalettePickerView(MoodPalettePickerViewModel viewModel) : base(viewModel)
	{
		Title = Texts.Settings_Theme_MoodPalette;
		Background = Colors.GroupedBackground;

		Content = new CollectionView<MoodPalettePickerViewModel.MoodPaletteContainer>
		{
			Layout = CollectionLayout.List(true),
			ShowsSelectionCheckmark = true,
			RetainsHighlight = false,
			
			ItemTemplate = static () => new MoodPaletteCell(),

			ItemsSource = viewModel.Palettes,
			SelectedItem = Bind(vm => vm.SelectedPalette)
				.TwoWay((vm, val) => vm.SelectedPalette = val)
		};
	}
}