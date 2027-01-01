using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Services;
using Tintelo.iOS.Utils.Extensions;

namespace Tintelo.iOS.ViewModels.Settings;

public partial class ActivityEditorViewModel(
	INavigator navigator,
	ActivityRepository repository,
	Activity? existing,
	Action<Activity> saved,
	bool isEmbeddedAsModal = false,
	Func<Task>? close = null) : ObservableObject
{
	public static Color[] Presets { get; } =
	[
		Color.FromHex(0x8AB17D),
		Color.FromHex(0xE9C46A),
		Color.FromHex(0xF4A261),
		Color.FromHex(0xE76F51),
		Color.FromHex(0xD17A9E),
		Color.FromHex(0x8A7AA5),
		Color.FromHex(0x6C7BD9),
		Color.FromHex(0x457B9D),
		Color.FromHex(0x2A9D8F),
		Color.FromHex(0x636366),
		Color.FromHex(0xFFFFFF)
	];
	
	
	public bool IsNew => existing is null;
	
	public bool IsEmbeddedAsModal => isEmbeddedAsModal;

	public bool CanClose => close is not null;

	
	[ObservableProperty]
	public partial ActivityIcon? Icon { get; set; } = existing?.Icon;

	[ObservableProperty]
	[NotifyCanExecuteChangedFor(nameof(SaveCommand))]
	public partial string Name { get; set; } = existing?.Name ?? string.Empty;
	

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(Color))]
	public partial Color? SelectedPreset { get; set; } = existing is null
		? Presets[0]
		: Presets.Cast<Color?>().FirstOrDefault(preset => preset == existing.Color.ToColor());

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(Color))]
	public partial double Hue { get; set; } = existing?.Color.ToColor().ToHsb().Hue ?? 0.2052;

	[ObservableProperty]
	[NotifyPropertyChangedFor(nameof(Color))]
	public partial double Saturation { get; set; } = Math.Max(0.2, existing?.Color.ToColor().ToHsb().Saturation ?? 0.4020);

	public Color Color => SelectedPreset ?? Color.FromHsb(Hue, Saturation, 0.8);

	
	[RelayCommand]
	Task PickIconAsync() =>
		navigator.PresentAsync(
			new ActivityIconPickerViewModel(navigator, Icon, Color, icon => Icon = icon),
			ModalStyle.Sheet(SheetGrabber.Visible));

	[RelayCommand]
	Task PreviousAsync() =>
		navigator.PopAsync();

	[RelayCommand]
	Task CloseAsync() =>
		close?.Invoke() ?? Task.CompletedTask;

	[RelayCommand(CanExecute = nameof(CanSave))]
	async Task SaveAsync()
	{
		Activity? activity;
		if (existing is null)
		{
			activity = await repository.CreateAsync(Name, Icon, Color.ToHex()).OrShowAlertWhenFailsAsync(navigator, Texts.Activities_Save_Failed);
			if (activity is null)
				return;
		}
		else
		{
			activity = existing with { Name = Name.Trim(), Icon = Icon, Color = Color.ToHex() };
			if (await repository.UpdateAsync(activity.Id, activity.Name, activity.Icon, activity.Color, activity.IsArchived).OrShowAlertWhenFailsAsync(navigator, Texts.Activities_Save_Failed) is null)
				return;
		}

		saved(activity);
		await navigator.PopAsync();
	}
	
	public bool CanSave() =>
		!string.IsNullOrWhiteSpace(Name);
	
}