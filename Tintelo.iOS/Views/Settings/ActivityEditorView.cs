using System.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SkeleKit;
using Tintelo.iOS.Elements;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Utils;
using Tintelo.iOS.Utils.Extensions;
using Tintelo.iOS.ViewModels.Settings;

namespace Tintelo.iOS.Views.Settings;

[Page]
public class ActivityEditorView : ContentView<ActivityEditorViewModel>
{
	static double SelectedColorPillOffset(
		Color? preset)
	{
		const double circle = 36;
		const double pill = 14;
		const double divider = 2;
		const double spacing = 12;
		
		return preset.HasValue
			? circle + spacing + divider + spacing + ActivityEditorViewModel.Presets.IndexOf(preset.Value) * (circle + spacing) + (circle - pill) / 2.0
			: (circle - pill) / 2.0;
	}

	static AccessibilityTrait ColorTraits(
		bool isSelected) =>
		isSelected ? AccessibilityTrait.Button | AccessibilityTrait.Selected : AccessibilityTrait.Button;

	static Color[] SaturationColors(
		double hue)
	{
		return [Color.FromHsb(hue, 0.2, 0.8), Color.FromHsb(hue, 0.75, 0.8)];
	}

	
	readonly Image icon;
	readonly TextField nameField;
	readonly Border selectedColorPill;
	readonly StackPanel sliders;
	readonly ColorSlider hueSlider;
	readonly ColorSlider saturationSlider;

	public ActivityEditorView(ActivityEditorViewModel viewModel) : base(viewModel)
	{
		RelayCommand<Color?> selectColorCommand = new(Select);
		
		
		Title = viewModel.IsNew ? Texts.Activities_NewActivity : Texts.Activities_EditActivity;
		Background = Colors.GroupedBackground;
		
		MinimumContentInsets = new Thickness(0, 0, 0, 34); // since also visible in entry flow sheet
		Padding = new Thickness(0, 0, 0, 16);

		if (viewModel.IsEmbeddedAsModal)
			ToolbarItems.Add(new ToolbarGroup
			{
				Side = ToolbarSide.Leading,
				Items =
				{
					new ToolbarButton
					{
						Command = viewModel.PreviousCommand,

						Icon = ImageSource.Symbol("chevron.backward", weight: FontWeight.Semibold),
						Text = Texts.Entry_Previous,
					},
					new ToolbarButton
					{
						IsVisible = viewModel.CanClose,

						Command = viewModel.CloseCommand,

						Icon = ImageSource.Symbol("xmark", weight: FontWeight.Semibold),
						Text = Texts.Entry_Close,
					}
				}
			});
		
		ToolbarItems.Add(new ToolbarButton
		{
			IsEnabled = true,
			
			Command = viewModel.SaveCommand,

			Text = Texts.Activities_Save,
			Icon = OperatingSystem.IsIOSVersionAtLeast(26)
				? Bind(vm => vm.Color)
					.ConvertTo(color => ImageSource.Symbol("checkmark", colors: color.ContrastingForeground()))
				: ImageSource.Symbol("checkmark"),
			
			IsPrimary = true,
			Tint = OperatingSystem.IsIOSVersionAtLeast(26)
				? Bind<Color?>(vm => vm.Color)
				: (Color?)null
		});
		
		Content = new ScrollView
		{
			SystemInsetEdges = LayoutEdges.All,
			
			Content = new Grid
			{
				Columns =
				{
					48,
					GridLength.Star
				},
				ColumnSpacing = 12,
				
				Rows =
				{
					48,
					GridLength.Auto
				},
				RowSpacing = 16,
				
				Children =
				{
					new Border
					{
						CornerRadius = double.PositiveInfinity,
						Background = Bind(vm => vm.Color)
							.ConvertTo(color => color.WithAlpha(0.2)),

						TapCommand = viewModel.PickIconCommand,

						IsAccessibilityElement = true,
						AccessibilityLabel = Texts.Activities_Icon,
						AccessibilityTraits = AccessibilityTrait.Button,

						Child = icon = new Image
						{
							Width = 28,
							Height = 28,
							HorizontalAlignment = HorizontalAlignment.Center,
							VerticalAlignment = VerticalAlignment.Center,
							
							Source = Bind(vm => vm.Icon)
								.ConvertTo(icon => ImageSource.Symbol(icon.ToSymbol())),
							Tint = Bind<Color?>(vm => vm.Color)
						}
					},
					new Border
					{
						CornerRadius = OperatingSystem.IsIOSVersionAtLeast(26) ? double.PositiveInfinity : 10,
						Background = Colors.SecondaryGroupedBackground,
						
						Child = nameField = new TextField
						{
							Margin = new(20, 0),
							VerticalAlignment = VerticalAlignment.Center,
							
							FontWeight = FontWeight.Semibold,
							Capitalization = Capitalization.Words,
							ClearButton = ClearButton.WhileEditing,
							MaxLength = 20,
							Kind = TextFieldStyle.Plain,
							
							Text = Bind(vm => vm.Name)
								.TwoWay((vm, val) => vm.Name = val),
							Placeholder = $"{Texts.Activities_Name}...",

							ReturnKey = ReturnKeyType.Done,
							SubmitCommand = viewModel.SaveCommand,
							
							Tint = Bind<Color?>(vm => vm.Color)
						}
					}.Column(1),
					
					new Border
					{
						CornerRadius = OperatingSystem.IsIOSVersionAtLeast(26) ? 26 : 10,
						Background = Colors.SecondaryGroupedBackground,
						
						Child = new StackPanel
						{
							Margin = 16,

							Children =
							{
								new ScrollView
								{
									Margin = new(-16, 0),
									Padding = new(16, 0),
									
									Orientation = Orientation.Horizontal,
									ShowsIndicator = false,
							
									Content = new Overlay
									{
										Children =
										{
											new StackPanel
											{
												Orientation = Orientation.Horizontal,
												Spacing = 12,
			
												Children =
												{
													new ColorCircle
													{
														Height = 36,
														Width = 36,
														
														LineWidth = 7,

														IsAccessibilityElement = true,
														AccessibilityLabel = Texts.Activities_Color,
														AccessibilityTraits = Bind(vm => vm.SelectedPreset)
															.ConvertTo(selected => ColorTraits(selected is null)),
					
														TapCommand = selectColorCommand
													},
													
													new Divider
													{
														Width = 2,
														Margin = new(0, 6),
													},
													
													ActivityEditorViewModel.Presets.Select((preset, index) => new Border
													{
														Height = 36,
														Width = 36,
														CornerRadius = double.PositiveInfinity,
				
														Background = preset,

														IsAccessibilityElement = true,
														AccessibilityLabel = $"{Texts.Activities_Color} {index + 1}",
														AccessibilityTraits = Bind(vm => vm.SelectedPreset)
															.ConvertTo(selected => ColorTraits(selected == preset)),
				
														TapCommand = selectColorCommand,
														TapCommandParameter = preset
													})
												}
											},
											
											(selectedColorPill = new Border
											{
												Width = 14,
												Height = 14,
												HorizontalAlignment = HorizontalAlignment.Start,
												VerticalAlignment = VerticalAlignment.Center,
												Margin = new(SelectedColorPillOffset(viewModel.SelectedPreset), 0, 0, 0),

												CornerRadius = double.PositiveInfinity,
												Background = viewModel.SelectedPreset?.ContrastingForeground() ?? Colors.Black
											})
										}
									}
								},

								(sliders = new StackPanel
								{
									Opacity = viewModel.SelectedPreset is null ? 1 : 0,
									
									Height = viewModel.SelectedPreset is null ? double.NaN : 0,
									Padding = new(0, 24, 0, 0),
									
									Spacing = 12,
									Children =
									{
										(hueSlider = new ColorSlider
										{
											Gradient = Enumerable.Range(0, 7)
												.Select(index => Color.FromHsb(index / 6.0, 0.8, 0.8))
												.ToArray(),
											Value = viewModel.Hue,
											ValueChanged = value => viewModel.Hue = value
										}),
										(saturationSlider = new ColorSlider
										{
											Gradient = SaturationColors(viewModel.Hue),
											Value = (viewModel.Saturation - 0.2) / 0.45,
											ValueChanged = value => viewModel.Saturation = 0.2 + value * 0.45
										})
									}
								})
							}
						}
					}.Row(1).ColumnSpan(2)
				}
			}
		};

		viewModel.PropertyChanged += OnViewModelPropertyChanged;
	}

	protected override void OnAppeared()
	{
		base.OnAppeared();

		if (ViewModel.IsEmbeddedAsModal)
			SwipeBackSupport.Attach(Native);

		if (ViewModel.IsNew)
			nameField.Focus();
	}

	
	void OnViewModelPropertyChanged(
		object? _,
		PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
			case nameof(ActivityEditorViewModel.Hue):
				hueSlider.Value = ViewModel.Hue;
				saturationSlider.Gradient = SaturationColors(ViewModel.Hue);
				break;

			case nameof(ActivityEditorViewModel.Saturation):
				saturationSlider.Value = (ViewModel.Saturation - 0.2) / 0.45;
				break;
		}
	}

	
	void Select(
		Color? preset)
	{
		Haptics.Selection();
		
		icon.Transition(TransitionStyle.CrossDissolve, 0.2, () =>
		{
			ViewModel.SelectedPreset = preset;
		});

		Animate(Animation.Spring(0.4), () =>
		{
			sliders.Opacity = preset is null ? 1 : 0;
			sliders.Height = preset is null ? double.NaN : 0;
		});

		Animate(Animation.Ease(0.15, Easing.EaseIn), () =>
		{
			selectedColorPill.Opacity = 0;
			selectedColorPill.Scale = 0.3;
		}, layout: false, completed: _ =>
		{
			selectedColorPill.Margin = new(SelectedColorPillOffset(ViewModel.SelectedPreset), 0, 0, 0);
			selectedColorPill.Background = preset?.ContrastingForeground() ?? Colors.Label;
			LayoutNow();
			
			Animate(Animation.Spring(0.4, 0.6), () =>
			{
				selectedColorPill.Opacity = 1;
				selectedColorPill.Scale = 1;
			}, layout: false);
		});
	}
}
