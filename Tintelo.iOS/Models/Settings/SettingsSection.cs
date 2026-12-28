using SkeleKit;

namespace Tintelo.iOS.Models.Settings;

public sealed record SettingsSection(
	string? Title,
	IReadOnlyList<SettingsRow> Items,
	Bindable<string?>? Footer = null) : ISection<SettingsRow>;