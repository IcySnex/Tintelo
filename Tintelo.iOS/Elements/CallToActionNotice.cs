using System.Windows.Input;
using SkeleKit;

namespace Tintelo.iOS.Elements;

public class CallToActionNotice : StackPanel
{
	public CallToActionNotice(
		string text,
		string callToAction,
		ImageSource? icon,
		ICommand command,
		object? commandParameter = null)
	{
		SystemInsetEdges = LayoutEdges.All;
		VerticalAlignment = VerticalAlignment.Center;

		Spacing = 12;

		Children.Add(new Label
		{
			Text = text,
			TextColor = Colors.SecondaryLabel,
			TextAlignment = TextAlignment.Center
		});
		Children.Add(new Button
		{
			HorizontalAlignment = HorizontalAlignment.Center,

			Command = command,
			CommandParameter = commandParameter,

			Text = callToAction,
			Icon = icon,
			Kind = ButtonStyle.Tinted,
			Size = ButtonSize.Small,
		});
	}
}