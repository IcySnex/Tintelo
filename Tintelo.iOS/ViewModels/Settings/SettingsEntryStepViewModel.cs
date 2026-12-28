using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Config;
using Tintelo.iOS.Models.Entries;
using Tintelo.iOS.Models.Settings;
using Tintelo.iOS.Utils;

namespace Tintelo.iOS.ViewModels.Settings;

public abstract partial class SettingsEntryStepViewModel : ObservableObject
{
	readonly INavigator navigator;
	readonly AppEntriesConfig config;
	readonly EntryStep step;
	readonly SettingsRow requiredRow;
	readonly SettingsSection? optionsSection;

	readonly ObservableRangeCollection<SettingsRow> stepRows = [];

	protected SettingsEntryStepViewModel(
		INavigator navigator,
		AppEntriesConfig config,
		EntryStep step,
		Bindable<bool>? enabledIsOn,
		Bindable<bool> requiredIsOn,
		SettingsSection? optionsSection = null,
		SettingsSection? relatedSection = null)
	{
		this.navigator = navigator;
		this.config = config;
		this.step = step;
		this.optionsSection = optionsSection;

		
		stepRows.Add(enabledIsOn is null
			? new SettingsForcedToggleRow(Texts.Settings_Entries_Enabled, "checkmark.circle", true)
			: new SettingsToggleRow(Texts.Settings_Entries_Enabled, "checkmark.circle", enabledIsOn.Value));

		requiredRow = new SettingsToggleRow(Texts.Settings_Entries_Required, "lock", requiredIsOn);

		Sections = [new(null, stepRows, BindingFactory.Bind(this, vm => vm.Description))];
		if (relatedSection is not null)
			Sections.Add(relatedSection);

		ApplyEnabled();
		config.PropertyChanged += OnConfigChanged;
	}


	void OnConfigChanged(
		object? _,
		PropertyChangedEventArgs e)
	{
		OnPropertyChanged(nameof(Status));
		OnPropertyChanged(nameof(Description));

		ApplyEnabled();
	}

	void ApplyEnabled()
	{
		bool isEnabled = config.IsEnabled(step);
		if (isEnabled == stepRows.Contains(requiredRow))
			return;

		if (isEnabled)
		{
			stepRows.Add(requiredRow);
			if (optionsSection is not null)
				Sections.Insert(1, optionsSection);
		}
		else
		{
			stepRows.Remove(requiredRow);
			if (optionsSection is not null)
				Sections.Remove(optionsSection);
		}
	}


	public ObservableRangeCollection<SettingsSection> Sections { get; }

	public string Status =>
		!config.IsEnabled(step) ? Texts.Settings_Entries_Off
		: config.IsRequired(step) ? Texts.Settings_Entries_Required
		: Texts.Settings_Entries_Optional;

	public string Description =>
		!config.IsEnabled(step) ? Texts.Settings_Entries_Off_Description
		: config.IsRequired(step) ? Texts.Settings_Entries_Required_Description
		: Texts.Settings_Entries_Optional_Description;


	[RelayCommand]
	Task ActivateAsync(
		SettingsRow row) =>
		row switch
		{
			SettingsActionRow action when action.Command.CanExecute(null) =>
				action.Command.ExecuteAsync(null),
			
			SettingsNavigationRow navigation =>
				navigator.PushAsync(navigation.ViewModelType),
			
			_ => Task.CompletedTask
		};
}
