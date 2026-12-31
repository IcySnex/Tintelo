using System.Runtime.CompilerServices;

namespace Tintelo.iOS.Utils;

public static class SwipeBackSupport
{
	sealed class Hook : UIGestureRecognizerDelegate
	{
		public Func<bool>? CanPop { get; set; }

		public Hook(
			UINavigationController stack)
		{
			foreach (UIGestureRecognizer swipe in GetSwipes(stack))
			{
				swipe.AddTarget(Reassert);
				Claim(swipe);
			}
		}

		
		public override bool ShouldBegin(
			UIGestureRecognizer recognizer) =>
			FindStack(recognizer.View) is { ViewControllers.Length: > 1 } stack
			&& stack.GetTransitionCoordinator() is null
			&& CanPop?.Invoke() is not false;

		
		void Reassert(
			NSObject sender)
		{
			if (FindStack((sender as UIGestureRecognizer)?.View) is UINavigationController stack)
				Reassert(stack);
		}

		public void Reassert(
			UINavigationController stack)
		{
			if (stack.TopViewController?.NavigationItem.HidesBackButton is not true)
				return;

			foreach (UIGestureRecognizer swipe in GetSwipes(stack))
				Claim(swipe);
		}

		void Claim(
			UIGestureRecognizer recognizer)
		{
			recognizer.Delegate = this;
			recognizer.Enabled = true;
		}
	}
	
	
	static readonly ConditionalWeakTable<UIGestureRecognizer, Hook> Hooks = new();


	static IEnumerable<UIGestureRecognizer> GetSwipes(
		UINavigationController stack)
	{
		if (stack.InteractivePopGestureRecognizer is UIGestureRecognizer swipe)
			yield return swipe;

		if (OperatingSystem.IsIOSVersionAtLeast(26)
			&& stack.InteractiveContentPopGestureRecognizer is UIGestureRecognizer contentSwipe)
			yield return contentSwipe;
	}

	static UINavigationController? FindStack(
		UIResponder? responder)
	{
		while (responder is not null and not UINavigationController)
		{
			if (responder is UIViewController { NavigationController: UINavigationController stack })
				return stack;

			responder = responder.NextResponder;
		}

		return responder as UINavigationController;
	}


	public static void Attach(
		UIView page,
		Func<bool>? canPop = null)
	{
		if (FindStack(page) is not { InteractivePopGestureRecognizer: UIGestureRecognizer swipe } stack)
			return;

		Hook hook = Hooks.GetValue(swipe, _ => new Hook(stack));
		hook.CanPop = canPop;
		hook.Reassert(stack);
	}

	public static void Reassert(
		UIView page)
	{
		if (FindStack(page) is { InteractivePopGestureRecognizer: UIGestureRecognizer swipe } stack
			&& Hooks.TryGetValue(swipe, out Hook? hook))
			hook.Reassert(stack);
	}
}
