using CommunityToolkit.Mvvm.Input;
using SkeleKit;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Models.Settings;
using Tintelo.iOS.Utils;

namespace Tintelo.iOS.ViewModels.Settings;

public partial class SettingsActivityIconViewModel(
	INavigator navigator,
	ActivityIcon? selected,
	Color color,
	Action<ActivityIcon?> picked)
{
	public ObservableRangeCollection<ActivityIconOption> Icons { get; } = new(
		new ActivityIcon?[] { null }
			.Concat(Enum.GetValues<ActivityIcon>().Cast<ActivityIcon?>())
			.Select(icon => new ActivityIconOption(icon, color, icon == selected)));


	[RelayCommand]
	Task SelectAsync(
		ActivityIconOption option)
	{
		for (int index = 0; index < Icons.Count; index++)
		{
			ActivityIconOption current = Icons[index];
			bool isSelected = current.Icon == option.Icon;

			if (current.IsSelected != isSelected)
				Icons[index] = current with { IsSelected = isSelected };
		}

		picked(option.Icon);
		return navigator.DismissAsync();
	}
}
