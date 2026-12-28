using CoreAnimation;
using ObjCRuntime;
using SkeleKit;
using Tintelo.iOS.Utils.Extensions;

namespace Tintelo.iOS.Elements;

public class ColorCircle() : NativeView(static () => new WheelView())
{
	sealed class WheelView : UIView
	{
		[Export("layerClass")]
		public static Class LayerClass() =>
			new(typeof(CAGradientLayer));


		readonly CAShapeLayer ring = new()
		{
			FillColor = null,
			StrokeColor = UIColor.Black.CGColor,
		};

		public WheelView()
		{
			CAGradientLayer gradient = (CAGradientLayer)Layer;
			gradient.LayerType = CAGradientLayerType.Conic;
			gradient.StartPoint = new(0.5, 0.5);
			gradient.EndPoint = new(0.5, 0);
			gradient.Colors = Enumerable.Range(0, 5 + 1)
				.Select(index => Color.FromHsb((double)index / 5, 0.8, 1))
				.Select(color => new CGColor((nfloat)color.Red, (nfloat)color.Green, (nfloat)color.Blue, (nfloat)color.Alpha))
				.ToArray();
			gradient.Mask = ring;
		}


		public float LineWidth
		{
			get => (float)ring.LineWidth;
			set
			{
				ring.LineWidth = value;
				LayoutSubviews();
			}
		}


		public override void LayoutSubviews()
		{
			base.LayoutSubviews();

			CATransaction.Begin();
			CATransaction.DisableActions = true;

			ring.Frame = Bounds;
			ring.Path = CGPath.EllipseFromRect(Bounds.Inset(LineWidth / 2, LineWidth / 2));

			CATransaction.Commit();
		}
	}
	
	
	public float LineWidth
	{
		get => ((WheelView)Native).LineWidth;
		set => ((WheelView)Native).LineWidth = value;
	}
}
