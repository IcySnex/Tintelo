using SkeleKit;
using Tintelo.iOS.ViewModels.Settings;

namespace Tintelo.iOS.Views.Settings;

public abstract class SettingsEntryStepView<TViewModel> : ContentView<TViewModel> where TViewModel : SettingsEntryStepViewModel
{
	protected SettingsEntryStepView(
		TViewModel viewModel,
		string title) : base(viewModel)
	{
		Title = title;
		Background = Colors.GroupedBackground;

		Content = new SettingsList
		{
			GroupedItemsSource = viewModel.Sections,
			ItemCommand = viewModel.ActivateCommand
		};
	}
}
