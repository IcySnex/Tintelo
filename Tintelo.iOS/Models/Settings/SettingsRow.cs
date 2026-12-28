using CommunityToolkit.Mvvm.Input;
using SkeleKit;

namespace Tintelo.iOS.Models.Settings;

public abstract record SettingsRow(
	string Title,
	string Icon);

public sealed record SettingsActionRow(
	string Title,
	string Icon,
	IAsyncRelayCommand Command,
	Color? Color = null) : SettingsRow(Title, Icon);

public sealed record SettingsDisplayRow(
	string Title,
	string Icon,
	Bindable<string?> Text) : SettingsRow(Title, Icon);

public sealed record SettingsNavigationRow(
	string Title,
	string Icon,
	Type ViewModelType,
	Bindable<string?>? Text = null) : SettingsRow(Title, Icon);

public sealed record SettingsToggleRow(
	string Title,
	string Icon,
	Bindable<bool> IsOn) : SettingsRow(Title, Icon);

public sealed record SettingsForcedToggleRow(
	string Title,
	string Icon,
	bool IsOn) : SettingsRow(Title, Icon);

public sealed record SettingsPickerRow(
	string Title,
	string Icon,
	IReadOnlyList<string> Options,
	Bindable<string?> SelectedOption,
	Color? Color = null) : SettingsRow(Title, Icon);

public sealed record SettingsTimeRow(
	string Title,
	string Icon,
	Bindable<DateTime> Date,
	DateTime? Minimum,
	DateTime? Maximum) : SettingsRow(Title, Icon);