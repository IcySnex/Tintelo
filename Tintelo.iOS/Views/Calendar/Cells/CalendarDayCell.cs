using System.ComponentModel;
using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Calendar;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Models.Palette;
using Tintelo.iOS.Services;
using Tintelo.iOS.Utils.Extensions;

namespace Tintelo.iOS.Views.Calendar.Cells;

public class CalendarDayCell: ItemView<CalendarDaySummary>
{
	static readonly Color EmptyBackgroundColor = Color.Dynamic(Color.FromHex(0xf5f5f5), Color.FromHex(0x262626));
	static readonly Color EmptyStrokeColor = Color.Dynamic(Color.FromHex(0xdbdbdb), Color.FromHex(0x636363));
	static readonly Color EmptyTextColor = Color.Dynamic(Color.FromHex(0x646464), Color.FromHex(0xdadada));

	static readonly double[] EmptyStrokeDashPattern = [1, 5];
	static readonly double[] StrokeDashPattern = [];

	static readonly string[] DayNumbers = Enumerable.Range(0, 32)
		.Select(day => day.ToString(CultureInfo.CurrentCulture))
		.ToArray();
	
	static readonly MoodPaletteCatalog MoodPaletteCatalog = SkeleApplication.Current!.Services.GetRequiredService<MoodPaletteCatalog>();
	static readonly CurrentDay CurrentDay = SkeleApplication.Current.Services.GetRequiredService<CurrentDay>();
	
	
	readonly Border contentBorder;
	readonly Label numberLabel;
	readonly Border dotBorder;
	
	public CalendarDayCell()
	{
		MaxHeight = CalendarView.CellWideRowHeight;
		MaxWidth = CalendarView.CellWideRowHeight;
		HighlightBackground = null;

		AccessibilityTraits = AccessibilityTrait.Button;

		Content = contentBorder = new Border
		{
			MaxWidth = CalendarView.CellMaxVisualSize,
			MaxHeight = CalendarView.CellMaxVisualSize,
			Margin = 2,
			
			CornerRadius = double.PositiveInfinity,
			StrokeLineCap = StrokeLineCap.Round,

			Child = new Overlay
			{
				Children =
				{
					(numberLabel = new Label
					{
						HorizontalAlignment = HorizontalAlignment.Stretch,

						MaxLines = 1,

						TextStyle = TextStyle.Callout,
						FontWeight = FontWeight.Semibold,
						TextAlignment = TextAlignment.Center,

						MaxFontSize = 24,
						AutoShrink = 0.7
					}),

					(dotBorder = new Border
					{
						Width = 4,
						Height = 4,
						HorizontalAlignment = HorizontalAlignment.Center,
						VerticalAlignment = VerticalAlignment.End,

						CornerRadius = 2
					})
				}
			}
		};

		BindColors();

		CurrentDay.PropertyChanged += OnCurrentDayChanged;
	}
	
	
	Color? ResolveBackground() =>
		Item is not CalendarDaySummary day ? null
		: day.Key > CurrentDay.Value ? Colors.Transparent
		: day.Mood is Mood mood ? MoodPalette.Get(MoodPaletteCatalog.Current, mood).Background
		: day.HasEntry ? EmptyBackgroundColor
		: Colors.Transparent;
	
	Color? ResolveForeground() =>
		Item is not CalendarDaySummary day ? null
		: day.Key > CurrentDay.Value ? Colors.SecondaryLabel.WithAlpha(0.6)
		: day.Mood is Mood mood ? MoodPalette.Get(MoodPaletteCatalog.Current, mood).Foreground
		: EmptyTextColor;
	
	Color ResolveDot() =>
		Item is CalendarDaySummary day && day.Mood is Mood mood
			? MoodPalette.Get(MoodPaletteCatalog.Current, mood).Foreground
			: EmptyTextColor;
	
	
	protected override Size MeasureOverride(
		Size availableSize)
	{
		Size measured = base.MeasureOverride(availableSize);

		return new(measured.Width, CalendarView.CellRowHeight(availableSize.Width));
	}

	protected override Size ArrangeOverride(
		Size finalSize)
	{
		double size = Math.Max(0, Math.Min(CalendarView.CellMaxVisualSize, Math.Min(finalSize.Width, finalSize.Height) - contentBorder.Margin.Horizontal));

		contentBorder.Width = size;
		contentBorder.Height = size;
		contentBorder.CornerRadius = size / 2;
		dotBorder.Margin = new Thickness(0, 0, 0, Math.Clamp(size / 4 - 5, 0, 6)); // halfway between the number and the edge

		return base.ArrangeOverride(finalSize);
	}

	protected override void OnItemChanged(
		CalendarDaySummary item) =>
		ApplyItem();

	void OnCurrentDayChanged(
		object? sender,
		PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
			case nameof(CurrentDay.Value):
				ApplyItem();
				BindColors();
				break;
		}
	}

	
	void ApplyItem()
	{
		if (Item is not CalendarDaySummary day)
			return;

		DateOnly today = CurrentDay.Value;
		bool isFuture = day.Key > today;
		bool isToday = day.Key == today;
		bool isOutlined = !isFuture && day.Mood is null && !isToday;
		bool isEmpty = isOutlined && !day.HasEntry;

		contentBorder.Stroke = isToday ? Colors.Label.WithAlpha(0.72) : isOutlined ? EmptyStrokeColor : default;
		contentBorder.StrokeThickness = isToday || isOutlined ? 2 : 0;
		contentBorder.StrokeDashPattern = isEmpty ? EmptyStrokeDashPattern : StrokeDashPattern;
		
		numberLabel.Text = DayNumbers[day.Key.Day];

		dotBorder.IsVisible = day.HasJournal;

		bool isVoiceOver = UIAccessibility.IsVoiceOverRunning;
		IsAccessibilityElement = isVoiceOver ? true : null;
		AccessibilityLabel = isVoiceOver
			? string.Join(", ", new[]
			{
				day.Key.ToString(Texts.DateTime_Format_yMMMMd, CultureInfo.CurrentCulture),
				day.Mood?.ToAccessibilityLabel(),
				day.HasJournal ? Texts.Entry_Journal : null
			}.OfType<string>())
			: null;
	}

	void BindColors()
	{
		contentBorder.Background = BindingFactory.Bind(MoodPaletteCatalog, _ => ResolveBackground(), "palette => palette.Current");
		numberLabel.TextColor = BindingFactory.Bind(MoodPaletteCatalog, _ => ResolveForeground(), "palette => palette.Current");
		dotBorder.Background = BindingFactory.Bind(MoodPaletteCatalog, _ => ResolveDot(), "palette => palette.Current");
	}
}
