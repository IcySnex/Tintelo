using SkeleKit;

namespace Tintelo.iOS.Elements;

public class TitleValuePanel : Panel
{
	public double Spacing { get; set; }


	bool isStacked;


	protected override Size MeasureOverride(
		Size availableSize)
	{
		View title = Children[0];
		View? value = Children.ElementAtOrDefault(1);

		title.Measure(Size.Infinity);
		value?.Measure(Size.Infinity);

		double valueWidth = value is { DesiredSize.Width: > 0 } ? value.DesiredSize.Width + Spacing : 0;
		isStacked = valueWidth > 0 && title.DesiredSize.Width + valueWidth > availableSize.Width;

		if (!isStacked)
		{
			title.Measure(new(Math.Max(0, availableSize.Width - valueWidth), availableSize.Height));
			return new(title.DesiredSize.Width + valueWidth, Math.Max(title.DesiredSize.Height, value?.DesiredSize.Height ?? 0));
		}

		title.Measure(availableSize);
		value!.Measure(availableSize);
		return new(
			Math.Max(title.DesiredSize.Width, value.DesiredSize.Width),
			title.DesiredSize.Height + value.DesiredSize.Height);
	}

	protected override Size ArrangeOverride(
		Size finalSize)
	{
		View title = Children[0];
		View? value = Children.ElementAtOrDefault(1);

		if (isStacked)
		{
			title.Arrange(new(0, 0, finalSize.Width, title.DesiredSize.Height));
			value!.Arrange(new(0, title.DesiredSize.Height, finalSize.Width, value.DesiredSize.Height));
			return finalSize;
		}

		double valueWidth = value?.DesiredSize.Width ?? 0;
		title.Arrange(new(0, 0, finalSize.Width - valueWidth, finalSize.Height));
		value?.Arrange(new(finalSize.Width - valueWidth, 0, valueWidth, finalSize.Height));
		return finalSize;
	}
}
