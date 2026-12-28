using SkeleKit;
using Tintelo.iOS.Models.Settings;
using Tintelo.iOS.Views.Settings.Cells;

namespace Tintelo.iOS.Views.Settings;

public class SettingsList : CollectionView<SettingsRow, SettingsSection>
{
	public SettingsList()
	{
		Layout = CollectionLayout.List(true);
		SeparatorInsets = new(56, 0, 12, 0);
		RetainsHighlight = false;

		SectionHeaderTemplate = static () => new SettingsSectionHeaderCell();
		SectionFooterTemplate = static () => new SettingsSectionFooterCell();
		ItemTemplateSelector = new ItemTemplateSelector<SettingsRow>()
			.Add(static () => new SettingsActionRowCell())
			.Add(static () => new SettingsDisplayRowCell())
			.Add(static () => new SettingsNavigationRowCell())
			.Add(static () => new SettingsToggleRowCell())
			.Add(static () => new SettingsForcedToggleRowCell())
			.Add(static () => new SettingsPickerRowCell())
			.Add(static () => new SettingsTimeRowCell());
	}
}
