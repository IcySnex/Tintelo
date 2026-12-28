using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.ViewModels.Settings;

namespace Tintelo.iOS.Views.Settings;

[Page(Singleton = true)]
public class SettingsActivitiesView(
	SettingsActivitiesViewModel viewModel) : SettingsEntryStepView<SettingsActivitiesViewModel>(viewModel, Texts.Entry_Activities)
{
	protected override void OnAppearing()
	{
		base.OnAppearing();

		_ = ViewModel.LoadAsync();
	}
}
