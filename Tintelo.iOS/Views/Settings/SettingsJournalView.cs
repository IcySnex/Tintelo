using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.ViewModels.Settings;

namespace Tintelo.iOS.Views.Settings;

[Page(Singleton = true)]
public class SettingsJournalView(
	SettingsJournalViewModel viewModel) : SettingsEntryStepView<SettingsJournalViewModel>(viewModel, Texts.Entry_Journal);
