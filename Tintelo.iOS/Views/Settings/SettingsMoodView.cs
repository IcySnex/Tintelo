using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.ViewModels.Settings;

namespace Tintelo.iOS.Views.Settings;

[Page(Singleton = true)]
public class SettingsMoodView(
	SettingsMoodViewModel viewModel) : SettingsEntryStepView<SettingsMoodViewModel>(viewModel, Texts.Entry_Mood);
