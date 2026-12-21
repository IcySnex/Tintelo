using CoreAnimation;
using CoreGraphics;
using ObjCRuntime;
using System.Runtime.Versioning;
using SkeleKit;
using Tintelo.iOS.Utils.Extensions;

namespace Tintelo.iOS.Views;

public class ColorSlider : NativeView
{
	readonly SliderView slider;

	public ColorSlider() : this(new SliderView())
	{ }

	ColorSlider(SliderView slider) : base(slider)
	{
		this.slider = slider;
		slider.ValueChanged += (_, _) => ValueChanged?.Invoke(slider.Value);
	}


	public double Value
	{
		get => slider.Value;
		set => slider.Value = value;
	}

	public IEnumerable<Color> Gradient
	{
		get => slider.Gradient;
		set => slider.Gradient = value;
	}

	public Action<double>? ValueChanged { get; set; }


	sealed class SliderView : UIControl
	{
		[Export("layerClass")]
		public static Class LayerClass() =>
			new(typeof(CAGradientLayer));


		readonly UIVisualEffectView thumb = new()
		{
			UserInteractionEnabled = false
		};
		readonly UIView ring = new();

		public SliderView()
		{
			CAGradientLayer gradient = (CAGradientLayer)Layer;
			gradient.StartPoint = new(0, 0.5);
			gradient.EndPoint = new(1, 0.5);

			ring.Layer.BorderColor = UIColor.White.CGColor;
			ring.Layer.BorderWidth = 4;

			if (OperatingSystem.IsIOSVersionAtLeast(26))
				thumb.CornerConfiguration = UICornerConfiguration.CreateCapsule();

			thumb.ContentView.AddSubview(ring);
			AddSubview(thumb);

			if (OperatingSystem.IsIOSVersionAtLeast(17))
				RegisterForTraitChanges([typeof(UITraitUserInterfaceStyle)], (_, _) => SetNeedsLayout());
		}

		// trait registration only exists from iOS 17; earlier versions report appearance changes here
		[ObsoletedOSPlatform("ios17.0")]
		public override void TraitCollectionDidChange(
			UITraitCollection? previousTraitCollection)
		{
			base.TraitCollectionDidChange(previousTraitCollection);

			if (!OperatingSystem.IsIOSVersionAtLeast(17)
				&& previousTraitCollection?.UserInterfaceStyle != TraitCollection.UserInterfaceStyle)
				SetNeedsLayout();
		}


		public double Value
		{
			get;
			set
			{
				field = Math.Clamp(value, 0, 1);
				SetNeedsLayout();
			}
		}

		public IEnumerable<Color> Gradient
		{
			get;
			set
			{
				field = value;
				((CAGradientLayer)Layer).Colors = value
					.Select(color => new CGColor((nfloat)color.Red, (nfloat)color.Green, (nfloat)color.Blue, (nfloat)color.Alpha))
					.ToArray();
			}
		} = [];


		public override CGSize SizeThatFits(
			CGSize size) =>
			new(size.Width, 32);

		public override void LayoutSubviews()
		{
			base.LayoutSubviews();

			nfloat size = Bounds.Height;
			Layer.CornerRadius = size / 2;

			thumb.Bounds = new(0, 0, size, size);
			thumb.Center = new(size / 2 + (Bounds.Width - size) * (nfloat)Value, size / 2);

			ring.Frame = thumb.Bounds;
			ring.Layer.CornerRadius = size / 2;
		}


		public override bool GestureRecognizerShouldBegin(
			UIGestureRecognizer gestureRecognizer)
		{
			if (gestureRecognizer is not UIPanGestureRecognizer pan)
				return true;

			CGPoint velocity = pan.VelocityInView(this);
			return !Tracking && NMath.Abs(velocity.Y) > NMath.Abs(velocity.X);
		}

		public override bool BeginTracking(
			UITouch touch,
			UIEvent? uiEvent)
		{
			Grab(true);
			return ContinueTracking(touch, uiEvent);
		}

		public override bool ContinueTracking(
			UITouch touch,
			UIEvent? uiEvent)
		{
			nfloat size = Bounds.Height;
			Value = (touch.LocationInView(this).X - size / 2) / NMath.Max(Bounds.Width - size, 1);
			SendActionForControlEvents(UIControlEvent.ValueChanged);

			return true;
		}

		public override void EndTracking(
			UITouch? touch,
			UIEvent? uiEvent) =>
			Grab(false);

		public override void CancelTracking(
			UIEvent? uiEvent) =>
			Grab(false);


		void Grab(
			bool grabbed)
		{
			if (!OperatingSystem.IsIOSVersionAtLeast(26))
				return;

			AnimateNotify(0.4, 0, 0.6f, 0, UIViewAnimationOptions.BeginFromCurrentState, () =>
			{
#pragma warning disable CA1416
				thumb.Transform = grabbed ? CGAffineTransform.MakeScale(1.75f, 1.75f) : CGAffineTransform.MakeIdentity();
				ring.Alpha = grabbed ? 0 : 1;
				thumb.Effect = grabbed ? UIGlassEffect.Create(UIGlassEffectStyle.Clear) : null;
#pragma warning restore CA1416
			}, null);
		}
	}
}
