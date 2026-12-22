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
							ViewModel.Activities.Select(activity => new CountingPill
							{
								Text = activity.Name,
								SymbolName = activity.Icon is null ? null : activity.Icon.ToSymbol(),
								Color = activity.Color.ToColor(),
								Mode = ViewModel.CountMode,
								Count = ViewModel.GetCount(activity),
								CountChanged = count => ViewModel.SetCount(activity, count)
							}),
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
				wrapper.Children.Insert(wrapper.Children.Count - 1, new CountingPill
				{
					Text = activity.Name,
					SymbolName = activity.Icon is null ? null : activity.Icon.ToSymbol(),
					Color = activity.Color.ToColor(),
					Mode = ViewModel.CountMode,
					Count = ViewModel.GetCount(activity),
					CountChanged = count => ViewModel.SetCount(activity, count)
				});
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
}
