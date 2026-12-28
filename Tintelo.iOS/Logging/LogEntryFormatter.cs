using System.Globalization;
using Microsoft.Extensions.Logging;

namespace Tintelo.iOS.Logging;

internal static class LogEntryFormatter
{
	public static string Format(
		DateTimeOffset? timestamp,
		LogLevel level,
		string category,
		string message,
		Exception? exception)
	{
		string time = timestamp?.ToString("yyyy-MM-dd HH:mm:ss ", CultureInfo.InvariantCulture) ?? "";
		string entry = $"[{time}{GetLevelName(level)}-{GetClassName(category)}] {message}";

		return exception is null
			? entry
			: $"{entry}{Environment.NewLine}{exception}";
	}

	static string GetClassName(
		string category)
	{
		int separatorIndex = Math.Max(category.LastIndexOf('.'), category.LastIndexOf('+'));
		return category[(separatorIndex + 1)..];
	}

	static string GetLevelName(
		LogLevel level) => level switch
	{
		LogLevel.Trace => "TRC",
		LogLevel.Debug => "DBG",
		LogLevel.Information => "INF",
		LogLevel.Warning => "WRN",
		LogLevel.Error => "ERR",
		LogLevel.Critical => "CRT",
		_ => "NON"
	};
}
