using System.Collections.Specialized;
using CommunityToolkit.Mvvm.Input;
using SkeleKit;
using Tintelo.iOS.Elements;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Utils.Extensions;
using Tintelo.iOS.ViewModels.Entries;

namespace Tintelo.iOS.Views.Entries;

[Page]
public class EntryActivitiesView : EntryStepView<EntryActivitiesViewModel>
{
	readonly WrapPanel wrapperPanel;
	readonly Button archivedButton;

	public EntryActivitiesView(EntryActivitiesViewModel viewModel) : base(viewModel)
	{
		Title = Texts.Entry_Activities;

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
							ViewModel.Activities.Select(CreatePill),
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

										Text = Texts.Activities_Empty_CallToAction,
										Icon = ImageSource.Symbol("plus"),
										Kind = ButtonStyle.Tinted,
										Size = ButtonSize.Medium,
									},
									(archivedButton = new Button
									{
										IsVisible = ViewModel.ArchivedActivities.Count != 0,

										CornerRadius = double.PositiveInfinity,

										AccessibilityLabel = Texts.Activities_Archived,

										Icon = ImageSource.Symbol("ellipsis"),
										Kind = ButtonStyle.Tinted,
										Size = ButtonSize.Medium,

										Menu = new Menu
										{
											Title = Texts.Activities_Archived,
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
						text: Texts.Activities_Empty,
						callToAction: Texts.Activities_Empty_CallToAction,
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


	CountingPill CreatePill(
		Activity activity) =>
		new()
		{
			Text = activity.Name,
			SymbolName = activity.Icon is null ? null : activity.Icon.ToSymbol(),
			Color = activity.Color.ToColor(),
			Mode = ViewModel.CountMode,
			Count = ViewModel.GetCount(activity),
			CountChanged = count => ViewModel.SetCount(activity, count),
			EditCommand = ViewModel.EditCommand,
			DeleteCommand = ViewModel.DeleteCommand,
			TapCommandParameter = activity
		};


	void OnViewModelActivitiesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs args)
	{
		if (args.Action == NotifyCollectionChangedAction.Replace)
		{
			wrapperPanel.Children.Remove(wrapperPanel.Children[args.NewStartingIndex]);
			wrapperPanel.Children.Insert(args.NewStartingIndex, CreatePill((Activity)args.NewItems![0]!));
			return;
		}

		Animate(Animation.Spring(0.35), () =>
		{
			if (args.OldItems is not null)
				foreach (Activity activity in args.OldItems.Cast<Activity>())
				{
					if (wrapperPanel.Children.FirstOrDefault(child => child.TapCommandParameter as Activity == activity) is View child)
						wrapperPanel.Children.Remove(child);

					if (ViewModel.ArchivedActivities.Contains(activity))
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
					wrapperPanel.Children.Insert(wrapperPanel.Children.Count - 1, CreatePill(activity));
					
					if (activity.IsArchived && archivedButton.Menu!.Items.OfType<MenuAction>().FirstOrDefault(item => item.CommandParameter as Activity == activity) is MenuAction action)
						archivedButton.Menu!.Items.Remove(action);
				}

			archivedButton.IsVisible = archivedButton.Menu!.Items.Count != 0;
		});
	}
}
