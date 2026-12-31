using System.ComponentModel;
using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using SkeleKit;
using Tintelo.iOS.Elements;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Models.Palette;
using Tintelo.iOS.Services;
using Tintelo.iOS.Utils.Extensions;
using Tintelo.iOS.ViewModels.Calendar;

namespace Tintelo.iOS.Views.Calendar;

[Page]
public class CalendarDetailsView : ContentView<CalendarDetailsViewModel>
{
	static readonly MoodPaletteCatalog MoodPaletteCatalog = SkeleApplication.Current!.Services.GetRequiredService<MoodPaletteCatalog>();

	static readonly Color BaseColor = OperatingSystem.IsIOSVersionAtLeast(26)
		? Color.Dynamic(Colors.Background.WithAlpha(0.5), Colors.Background.WithAlpha(0))
		: Colors.Background;

	static Grid Row(
		string symbol,
		string title,
		Func<Entry, bool> isVisible,
		View content) =>
		new()
		{
			IsVisible = Bind(vm => vm.Entry)
				.ConvertTo(entry => entry is not null && isVisible(entry)),

			ColumnSpacing = 12,
			Columns =
			{
				24,
				GridLength.Star
			},

			Children =
			{
				new Image
				{
					Width = 24,
					Height = 24,
					Margin = new(0, 4, 0, 0),
					VerticalAlignment = VerticalAlignment.Start,

					AccessibilityLabel = title,

					Appearance = Appearance.Light,
					Tint = Colors.SecondaryLabel,

					Source = ImageSource.Symbol(symbol, scale: SymbolScale.Small)
				},
				content.Column(1)
			}
		};


	readonly MoodTrack moodTrack;
	readonly WrapPanel activitiesPanel;

	public CalendarDetailsView(CalendarDetailsViewModel viewModel) : base(viewModel)
	{
		Title = Bind(vm => vm.Date)
			.ConvertTo(date => date.ToString(Texts.DateTime_Format_MMMMd, CultureInfo.CurrentCulture));
		TitleView = new StackPanel
		{
			HorizontalAlignment = HorizontalAlignment.Start,

			Children =
			{
				new StackPanel
				{
					Orientation = Orientation.Horizontal,
					Spacing = 5,

					Children =
					{
						new Label
						{
							Text = Bind(vm => vm.Date)
								.ConvertTo(date => date.ToString(Texts.DateTime_Format_MMMMd, CultureInfo.CurrentCulture)),
							TextStyle = TextStyle.Headline,
							MaxLines = 1
						},
						new Label
						{
							VerticalAlignment = VerticalAlignment.End,

							Text = Bind(vm => vm.Date)
								.ConvertTo(date => date.ToString(Texts.DateTime_Format_y, CultureInfo.CurrentCulture)),
							TextStyle = TextStyle.Footnote,
							FontWeight = FontWeight.Semibold,
							TextColor = Colors.Label.WithAlpha(0.7),
							MaxLines = 1
						}
					}
				},
				
				new Label
				{
					Text = Bind(vm => vm.Date)
						.ConvertTo(date => date.ToString(Texts.DateTime_Format_d, CultureInfo.CurrentCulture)),
					TextStyle = TextStyle.Caption1,
					TextColor = Colors.Label.WithAlpha(0.7),
					MaxLines = 1
				}
			}
		};

		BackButtonStyle = BackButtonStyle.None;

		MinimumContentInsets = new Thickness(0, 0, 0, 34);

		ToolbarItems.Add(new ToolbarGroup
		{
			IsVisible = Bind(vm => vm.Entry)
				.ConvertTo(entry => entry is not null),
			Items =
			{
				new ToolbarButton
				{
					Command = viewModel.EditCommand,

					Text = Texts.Entry_Edit,
					Icon = ImageSource.Symbol("pencil")
				},
				
				new ToolbarButton
				{
					Command = viewModel.DeleteCommand,

					Text = Texts.Entry_Delete,
					Icon = ImageSource.Symbol("trash")
				}
			}
		});

		Content = new Overlay
		{
			Children =
			{
				new ScrollView
				{
					IgnoresSafeArea = SafeAreaEdges.Top | SafeAreaEdges.Bottom,

					IsVisible = Bind(vm => vm.Entry)
						.ConvertTo(entry =>  entry is not null && (entry.Mood is not null || entry.Activities.Count != 0 || !string.IsNullOrEmpty(entry.Journal))),

					Content = new StackPanel
					{
						Padding = new(0, 10, 0, 0),
						SystemInsetEdges = LayoutEdges.Horizontal,

						Spacing = 20,

						Children =
						{
							Row("face.smiling", Texts.Entry_Mood, entry => entry.Mood is not null,
								moodTrack = new MoodTrack()),

							Row("tag", Texts.Entry_Activities, entry => entry.Activities.Count != 0,
								activitiesPanel = new WrapPanel
								{
									Spacing = 6,
									LineSpacing = 6
								}),

							Row("book", Texts.Entry_Journal, entry => !string.IsNullOrEmpty(entry.Journal),
								new TextView
								{
									Margin = new(0, 5, 0, 0),

									Spans = Bind(vm => vm.Entry)
										.ConvertTo<Span[]?>(entry => entry?.Journal is null ? null : [new Span(entry.Journal)]),
									TextStyle = TextStyle.Body,
									LineSpacing = 2,
									IsSelectable = true
								})
						}
					}
				},
				
				new Label
				{
					IsVisible = Bind(vm => vm.Entry)
						.ConvertTo(entry => entry is not null && entry.Mood is null && entry.Activities.Count == 0 && string.IsNullOrEmpty(entry.Journal)),
					
					Margin = 16,
					VerticalAlignment = VerticalAlignment.Center,
						
					Text = Texts.Calendar_Details_Empty,
					TextColor = Colors.SecondaryLabel,
					TextAlignment = TextAlignment.Center
				},

				new CallToActionNotice(
					text: Texts.Calendar_Details_Unfilled,
					callToAction: Texts.Entry_Add,
					icon: ImageSource.Symbol("plus"),
					command: viewModel.AddCommand)
				{
					IsVisible = Bind(vm => vm.Entry)
						.ConvertTo(entry => entry is null),
						
					Margin = 16
				}
			}
		};
	}
	
	protected override void OnLoaded()
	{
		ViewModel.PropertyChanged += OnViewModelPropertyChanged;

		Apply();
	}

	protected override void OnUnloaded()
	{
		ViewModel.PropertyChanged -= OnViewModelPropertyChanged;
	}
	
	void OnViewModelPropertyChanged(object? _, PropertyChangedEventArgs e) 
	{
		switch (e.PropertyName)
		{
			case nameof(CalendarDetailsViewModel.Entry):
				Transition(TransitionStyle.CrossDissolve, 0.2, Apply);
				break;
		}
	}


	protected override void OnAppeared() =>
		_ = ViewModel.DockAsync();


	void Apply()
	{
		// Background fade
		Background = ViewModel.Entry?.Mood is Mood mood
			? BindingFactory.Bind(MoodPaletteCatalog, catalog => catalog.Current)
				.ConvertTo<Brush?>(current => new LinearGradient
				{
					Underlay = BaseColor,
					Stops =
					[
						new(Color.Dynamic(
							MoodPalette.Get(current, mood).Background.WithAlpha(0.2),
							MoodPalette.Get(current, mood).Background.WithAlpha(0.3)), 0),
						new(MoodPalette.Get(current, mood).Background.WithAlpha(0), 1)
					]
				})
			: BaseColor;

		// Mood
		moodTrack.Value = ViewModel.Entry?.Mood;

		// Activities
		activitiesPanel.Children.Clear();
		foreach ((Activity activity, int count) in ViewModel.Entry?.Activities ?? [])
			activitiesPanel.Children.Add(new CountingPill
			{
				IsEnabled = false,
						
				Padding = new(9, 5),

				Text = activity.Name,
				SymbolName = activity.Icon is null ? null : activity.Icon.ToSymbol(),
				Color = activity.Color.ToColor(),
				Count = count
			});
	}
}
