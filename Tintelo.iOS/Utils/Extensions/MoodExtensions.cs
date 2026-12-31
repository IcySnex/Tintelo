using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Journal;

namespace Tintelo.iOS.Utils.Extensions;

public static class MoodExtensions
{
	extension(Mood mood)
	{
		public string ToAccessibilityLabel() =>
			$"{Texts.Entry_Mood} {mood - Mood.ExtremelyBad + 1}/7";
	}
}
