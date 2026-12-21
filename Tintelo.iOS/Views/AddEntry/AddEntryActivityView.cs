using CommunityToolkit.Mvvm.Input;
using HomeKit;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Utils;
using Tintelo.iOS.Utils.Extensions;
using Tintelo.iOS.ViewModels.AddEntry;

namespace Tintelo.iOS.Views.AddEntry;

[Page]
public class AddActivityView : ContentView<AddActivityViewModel>
{
	public AddActivityView(AddActivityViewModel viewModel) : base(viewModel)
	{
		Title = Texts.AddEntry_Activities;
		
		BackButtonStyle = BackButtonStyle.None;

		ToolbarItems.Add(ToolbarGroup.Leading(viewModel.PreviousCommand, viewModel.CloseCommand));
		ToolbarItems.Add(new ToolbarButton
		{
			Command = viewModel.ContinueCommand,

			Icon = ImageSource.Symbol("chevron.forward", weight: FontWeight.Semibold),
			Text = Texts.AddEntry_Continue,
			IsPrimary = true
		});
		
		MinimumContentInsets = new Thickness(0, 0, 0, 34);

		WrapPanel wrapper;
		Content = new ScrollView
		{
			Content = new Overlay
			{
				Children =
				{
					(wrapper = new WrapPanel
					{
						IsVisible = Bind(vm => vm.Activities)
							.Path(activities => activities.Count)
							.ConvertTo(count => count != 0),
						
						Padding = new(0, 16, 0, 0),
						SystemInsetEdges = LayoutEdges.Horizontal,
				
						Spacing = 8,
						LineSpacing = 8,
						LineAlignment = HorizontalAlignment.Center,
				
						Children =
						{
							ViewModel.Activities.Select(Pill),
							new Button
							{
								CornerRadius = double.PositiveInfinity,
						
								HorizontalAlignment = HorizontalAlignment.Center,

								Command = ViewModel.AddCommand,

								Text = Texts.Settings_Entries_Activities_Empty_CallToAction,
								Icon = ImageSource.Symbol("plus"),
								Kind = ButtonStyle.Tinted,
								Size = ButtonSize.Medium,
							}
						}
					}),
					
					new CallToActionNotice(
						text: Texts.Settings_Entries_Activities_Empty,
						callToAction: Texts.Settings_Entries_Activities_Empty_CallToAction,
						icon: ImageSource.Symbol("plus"),
						command: ViewModel.AddCommand)
					{
						IsVisible = Bind(vm => vm.Activities)
							.Path(activities => activities.Count)
							.ConvertTo(count => count == 0),
						Padding = new(0, 16, 0, 0)
					}
				}
			}
		};

		viewModel.Activities.CollectionChanged += (_, args) =>
		{
			if (args.NewItems is null)
				return;
			
			foreach (Activity activity in args.NewItems.Cast<Activity>())
				wrapper.Children.Insert(wrapper.Children.Count - 1, Pill(activity));
		};
	}
	
	protected override void OnAppeared()
	{
		base.OnAppeared();

		UIResponder responder = Native;
		while (responder is not UINavigationController)
			responder = responder.NextResponder;

		if (responder is UINavigationController stack)
			SwipeBackSupport.Attach(stack);
	}

	
	Border Pill(
		Activity activity)
	{
		Color activityColor = activity.Color.ToColor();
		
		Label nameLabel;
		Image? iconImage = null;
		
		Border pill = new()
		{
			Padding = new(12, 6),
			
			CornerRadius = double.PositiveInfinity,
			StrokeThickness = 1.5,
			
			Child = new StackPanel
			{
				HorizontalAlignment = HorizontalAlignment.Center,
				
				Orientation = Orientation.Horizontal,
				Spacing = 6,
				
				Children =
				{
					activity.Icon is null ? [] : [iconImage = new Image
					{
						Width = 20,
						Height = 20,
						VerticalAlignment = VerticalAlignment.Center,
						
						Source = ImageSource.Symbol(activity.Icon.ToSymbol(), size: 16, weight: FontWeight.Bold)
					}],
					(nameLabel = new()
					{
						VerticalAlignment = VerticalAlignment.Center,

						Text = activity.Name,
						TextStyle = TextStyle.Body,

						MaxLines = 1
					})
				}
			}
		};

		void Apply()
		{
			bool selected = ViewModel.IsSelected(activity);

			pill.Background = selected ? activityColor.WithAlpha(0.25) : Colors.Label.WithAlpha(0.05);
			pill.Stroke = selected ? activityColor : Colors.Label.WithAlpha(0.15);
			
			nameLabel.TextColor = Colors.Label;
			iconImage?.Tint = activityColor;
		}
		
		pill.TapCommand = new RelayCommand(() =>
		{
			Haptics.Selection();
			ViewModel.ToggleCommand.Execute(activity);

			pill.Transition(TransitionStyle.CrossDissolve, 0.15, Apply);
		});

		Apply();
		return pill;
	}
}
