using System.Globalization;

namespace Tintelo.iOS.Utils.Extensions;

public static class CultureInfoExtensions
{
	extension(CultureInfo)
	{
		public static void SetCurrentCalendar<T>() where T : Calendar, new()
		{
			CultureInfo culture = (CultureInfo)CultureInfo.CurrentCulture.Clone();
			culture.DateTimeFormat.Calendar = new T();

			CultureInfo.CurrentCulture = culture;
			CultureInfo.DefaultThreadCurrentCulture = culture;
		}
	}
}