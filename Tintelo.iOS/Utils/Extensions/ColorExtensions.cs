using CoreGraphics;
using SkeleKit;

namespace Tintelo.iOS.Utils.Extensions;

public static class ColorExtensions
{
	extension(Color)
	{
		public static Color FromHsb(
			double hue,
			double saturation,
			double brightness)
		{
			double sector = (hue - Math.Floor(hue)) * 6;
			int index = (int)Math.Floor(sector);
			double fraction = sector - index;

			double p = brightness * (1 - saturation);
			double q = brightness * (1 - saturation * fraction);
			double t = brightness * (1 - saturation * (1 - fraction));

			return index switch
			{
				0 => new(brightness, t, p),
				1 => new(q, brightness, p),
				2 => new(p, brightness, t),
				3 => new(p, q, brightness),
				4 => new(t, p, brightness),
				_ => new(brightness, p, q)
			};
		}
	}

	extension(Color color)
	{
		public string ToHex() =>
			$"#{(int)Math.Round(color.Red * 255):X2}{(int)Math.Round(color.Green * 255):X2}{(int)Math.Round(color.Blue * 255):X2}";

		public Color ContrastingForeground() =>
			0.299 * color.Red + 0.587 * color.Green + 0.114 * color.Blue > 0.72 ? Colors.Black : Colors.White;

		public (double Hue, double Saturation, double Brightness) ToHsb()
		{
			double max = Math.Max(color.Red, Math.Max(color.Green, color.Blue));
			double min = Math.Min(color.Red, Math.Min(color.Green, color.Blue));
			double delta = max - min;

			double hue = 0;
			if (delta > 0)
			{
				if (max == color.Red)
					hue = (color.Green - color.Blue) / delta;
				else if (max == color.Green)
					hue = (color.Blue - color.Red) / delta + 2;
				else
					hue = (color.Red - color.Green) / delta + 4;

				hue /= 6;
				if (hue < 0)
					hue += 1;
			}

			double saturation = max == 0 ? 0 : delta / max;
			return (hue, saturation, max);
		}
	}
}
