using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Config;
using Tintelo.iOS.Models.Entries;
using Tintelo.iOS.Models.Settings;
using Tintelo.iOS.Utils;

namespace Tintelo.iOS.ViewModels.Settings;

public sealed class SettingsActivitiesViewModel(
	AppConfig config,
	INavigator navigator,
	ActivitiesViewModel activities) : SettingsEntryStepViewModel(
	navigator,
	config.Entries,
	EntryStep.Activities,

	enabledIsOn: BindingFactory.Bind(config, config => config.Entries)
		.Path(entries => entries.ActivitiesEnabled)
		.TwoWay((entries, value) => entries.ActivitiesEnabled = value),
	requiredIsOn: BindingFactory.Bind(config, config => config.Entries)
		.Path(entries => entries.ActivitiesRequired)
		.TwoWay((entries, value) => entries.ActivitiesRequired = value),

	optionsSection: new(null,
	[
		new SettingsToggleRow(
			Texts.Settings_Entries_Activities_ShowArchived,
			"archivebox",
			BindingFactory.Bind(config, config => config.Entries)
				.Path(entries => entries.ActivitiesShowArchived)
				.TwoWay((entries, value) => entries.ActivitiesShowArchived = value)),

		new SettingsPickerRow(
			Texts.Settings_Entries_Activities_CountMode,
			"number",
			SettingsDisplays.ActivitiesCountModes.Titles,
			BindingFactory.Bind(config, config => config.Entries)
				.Path(entries => entries.ActivitiesCountMode)
				.ConvertTo(SettingsDisplays.ActivitiesCountModes.GetTitle)
				.ConvertFrom(SettingsDisplays.ActivitiesCountModes.GetValue)
				.TwoWay((entries, value) => entries.ActivitiesCountMode = value),
			Colors.SecondaryLabel)
	], 
	BindingFactory.Bind(config, config => config.Entries)
		.Path(entries => entries.ActivitiesCountMode)
		.ConvertTo(SettingsDisplays.ActivitiesCountModes.GetDescription)),
		
	relatedSection: new(null,
	[
		new SettingsNavigationRow(
			Texts.Settings_Entries_Activities_Manage,
			"list.bullet",
			typeof(ActivitiesViewModel),
			BindingFactory.Bind(activities.ActiveSection.Items, items => items.Count)
				.ConvertTo(count => count.ToString()))
	]))
{
	public Task LoadAsync() =>
		activities.LoadAsync();
}
