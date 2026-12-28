using SkeleKit;
using Tintelo.iOS.Models.Config;
using Tintelo.iOS.Models.Entries;

namespace Tintelo.iOS.ViewModels.Settings;

public sealed class SettingsMoodViewModel(
	AppConfig config,
	INavigator navigator) : SettingsEntryStepViewModel(
		navigator,
		config.Entries,
		EntryStep.Mood,
		
		enabledIsOn: null,
		requiredIsOn: BindingFactory.Bind(config, config => config.Entries)
				.Path(entries => entries.MoodRequired)
				.TwoWay((entries, value) => entries.MoodRequired = value));
