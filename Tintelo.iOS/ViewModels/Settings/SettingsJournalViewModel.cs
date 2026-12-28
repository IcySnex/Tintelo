using SkeleKit;
using Tintelo.iOS.Models.Config;
using Tintelo.iOS.Models.Entries;

namespace Tintelo.iOS.ViewModels.Settings;

public sealed class SettingsJournalViewModel(
	AppConfig config,
	INavigator navigator) : SettingsEntryStepViewModel(
		navigator,
		config.Entries,
		EntryStep.Journal,
		
		enabledIsOn: BindingFactory.Bind(config, config => config.Entries)
			.Path(entries => entries.JournalEnabled)
			.TwoWay((entries, value) => entries.JournalEnabled = value),
		requiredIsOn: BindingFactory.Bind(config, config => config.Entries)
			.Path(entries => entries.JournalRequired)
			.TwoWay((entries, value) => entries.JournalRequired = value));
