using System.Windows.Input;
using SkeleKit;
using Tintelo.iOS.Localization;

namespace Tintelo.iOS.Utils.Extensions;

public static class ToolbarGroupExtensions
{
	extension(ToolbarGroup)
	{
		public static ToolbarGroup Leading(
			ICommand close) =>
			new()
			{
				Side = ToolbarSide.Leading,
				Items =
				{
					new ToolbarButton
					{
						Command = close,

						Icon = ImageSource.Symbol("xmark", weight: FontWeight.Semibold),
						Text = Texts.AddEntry_Close,
					}
				}
			};
		
		public static ToolbarGroup Leading(
			ICommand previous,
			ICommand close) =>
			new()
			{
				Side = ToolbarSide.Leading,
				Items =
				{
					new ToolbarButton
					{
						Command = previous,

						Icon = ImageSource.Symbol("chevron.backward", weight: FontWeight.Semibold),
						Text = Texts.AddEntry_Previous,
					},
					new ToolbarButton
					{
						Command = close,

						Icon = ImageSource.Symbol("xmark", weight: FontWeight.Semibold),
						Text = Texts.AddEntry_Close,
					}
				}
			};
	}
}