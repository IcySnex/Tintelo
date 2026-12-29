using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Calendar;
using Tintelo.iOS.Utils.Extensions;
using Tintelo.iOS.ViewModels.Calendar;
using Tintelo.iOS.Views.Calendar.Cells;

namespace Tintelo.iOS.Views.Calendar;

[Page(Singleton = true)]
public class CalendarView : ContentView<CalendarViewModel>
{
	public const double CellMaxVisualSize = 52;
	public const double CellWideRowHeight = 60;
	
	public static double CellRowHeight(
		double columnWidth) =>
		columnWidth >= CellMaxVisualSize ? CellWideRowHeight : Math.Max(0, columnWidth);
	
	
	public CalendarView(CalendarViewModel viewModel) : base(viewModel)
	{
		Title = Texts.Calendar;
		Background = Colors.Background;
		
		NavigationAccessory = new WeekdaysHeader(viewModel.Calendar);

		ToolbarItems.Add(new ToolbarButton
		{
			Command = viewModel.OpenSettingsCommand.SilentCanExecute(),
			
			Icon = ImageSource.Symbol("switch.2"),
			Text = Texts.Settings,
			Tint = BindingFactory.Bind(SkeleApplication.Current!.Theme, theme => theme.Tint)
		});

		Content = new CollectionView<ICalendarDaySummary, CalendarMonthSummary>
		{
			DefaultScrollPosition = ScrollPosition.Bottom,
			
			Padding = new(10, 0, 10, 16),
			
			Layout = CollectionLayout.FixedGrid(
				columns: 7,
				spacing: 6),
			ShowsSeparators = false,
			ShowsIndicator = false,
			RetainsHighlight = false,
			
			SectionHeaderTemplate = static () => new CalendarMonthHeaderCell(),
			ItemTemplateSelector = new ItemTemplateSelector<ICalendarDaySummary>()
				.Add(static () => new EmptyCalendarDayCell())
				.Add(static () => new CalendarDayCell()),
			
			GroupedItemsSource = Bind(vm => vm.Calendar.Months),
			ItemCommand = viewModel.OpenDayCommand
		};
	}


	protected override void OnAppeared()
	{
		_ = ViewModel.EnsureLoadedAsync();
	}
}
