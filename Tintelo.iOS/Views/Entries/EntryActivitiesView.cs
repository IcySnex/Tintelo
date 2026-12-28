using System.Collections.Specialized;
using CommunityToolkit.Mvvm.Input;
using SkeleKit;
using Tintelo.iOS.Elements;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Utils;
using Tintelo.iOS.Utils.Extensions;
using Tintelo.iOS.ViewModels.Entries;

namespace Tintelo.iOS.Views.Entries;

[Page]
public class EntryActivitiesView : ContentView<EntryActivitiesViewModel>
{
	readonly WrapPanel wrapperPanel;
	readonly Button archivedButton;

	public EntryActivitiesView(EntryActivitiesViewModel viewModel) : base(viewModel)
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

		Content = new ScrollView
		{
			Content = new Overlay
			{
				Children =
				{
					(wrapperPanel = new WrapPanel
					{
						IsVisible = Bind(vm => vm.Activities)
							.Path(activities => activities.Count)
							.ConvertTo(count => count != 0 || ViewModel.ArchivedActivities.Count != 0),
						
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
								CountChanged = count => ViewModel.SetCount(activity, count),
								TapCommandParameter = activity
							}),
							new StackPanel
							{
								Orientation = Orientation.Horizontal,
								Spacing = 8,

								Children =
								{
									new Button
									{
										CornerRadius = double.PositiveInfinity,
						
										HorizontalAlignment = HorizontalAlignment.Center,

										Command = ViewModel.AddCommand,

										Text = Texts.Settings_Entries_Activities_Empty_CallToAction,
										Icon = ImageSource.Symbol("plus"),
										Kind = ButtonStyle.Tinted,
										Size = ButtonSize.Medium,
									},
									(archivedButton = new Button
									{
										IsVisible = ViewModel.ArchivedActivities.Count != 0,

										CornerRadius = double.PositiveInfinity,

										AccessibilityLabel = Texts.Settings_Entries_Activities_Archived,

										Icon = ImageSource.Symbol("ellipsis"),
										Kind = ButtonStyle.Tinted,
										Size = ButtonSize.Medium,

										Menu = new Menu
										{
											Title = Texts.Settings_Entries_Activities_Archived,
											Items = [.. ViewModel.ArchivedActivities.Select(activity => new MenuAction
											{
												Text = activity.Name,
												Icon = activity.Icon is null ? null : ImageSource.Symbol(activity.Icon.ToSymbol(), colors: activity.Color.ToColor()),
												Command = new RelayCommand<Activity>(activity =>
												{
													Haptics.Selection();
													ViewModel.SetCount(activity!, 1);
												}),
												CommandParameter = activity
											})]
										}
									})
								}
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
							.ConvertTo(count => count == 0 && ViewModel.ArchivedActivities.Count == 0),
						Padding = new(0, 16, 0, 0)
					}
				}
			}
		};

		viewModel.Activities.CollectionChanged += OnViewModelActivitiesCollectionChanged;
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


	void OnViewModelActivitiesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs args)
	{
		Animate(Animation.Spring(0.35), () =>
		{
			if (args.OldItems is not null)
				foreach (Activity activity in args.OldItems.Cast<Activity>())
				{
					if (wrapperPanel.Children.FirstOrDefault(child => child.TapCommandParameter as Activity == activity) is View child)
						wrapperPanel.Children.Remove(child);

					if (activity.IsArchived)
						archivedButton.Menu!.Items.Insert(ViewModel.ArchivedActivities.TakeWhile(archived => archived != activity).Count(), new MenuAction
						{
							Text = activity.Name,
							Icon = activity.Icon is null ? null : ImageSource.Symbol(activity.Icon.ToSymbol(), colors: activity.Color.ToColor()),
							Command = new RelayCommand<Activity>(activity =>
							{
								Haptics.Selection();
								ViewModel.SetCount(activity!, 1);
							}),
							CommandParameter = activity
						});
				}

			if (args.NewItems is not null)
				foreach (Activity activity in args.NewItems.Cast<Activity>())
				{
					wrapperPanel.Children.Insert(wrapperPanel.Children.Count - 1, new CountingPill
					{
						Text = activity.Name,
						SymbolName = activity.Icon is null ? null : activity.Icon.ToSymbol(),
						Color = activity.Color.ToColor(),
						Mode = ViewModel.CountMode,
						Count = ViewModel.GetCount(activity),
						CountChanged = count => ViewModel.SetCount(activity, count),
						TapCommandParameter = activity
					});
					
					if (activity.IsArchived && archivedButton.Menu!.Items.FirstOrDefault(item => item.CommandParameter as Activity == activity) is MenuAction action)
						archivedButton.Menu!.Items.Remove(action);
				}

			archivedButton.IsVisible = archivedButton.Menu!.Items.Count != 0;
		});
	}
}
