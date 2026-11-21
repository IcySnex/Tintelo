using SkeleKit;
using Tintelo.iOS.Localization;

namespace Tintelo.iOS.Utils.Extensions;

public static class TaskExtensions
{
	extension<T>(Task<T> task) where T : class
	{
		public async Task<T?> OrShowAlertWhenFailsAsync(
			INavigator navigator,
			string message)
		{
			try
			{
				return await task;
			}
			catch
			{
				await navigator.AlertAsync(Texts.Error, message, Texts.Error_Confirm_Okay);
				return null;
			}
		}
	}
}

public static class ValueTypeTaskExtensions
{
	extension<T>(Task<T> task) where T : struct
	{
		public async Task<T?> OrShowAlertWhenFailsAsync(
			INavigator navigator,
			string message)
		{
			try
			{
				return await task;
			}
			catch
			{
				await navigator.AlertAsync(Texts.Error, message, Texts.Error_Confirm_Okay);
				return null;
			}
		}
	}
}
