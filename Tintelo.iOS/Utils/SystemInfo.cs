using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace Tintelo.iOS.Utils;

public partial class SystemInfo
{
	// ReSharper disable once InconsistentNaming
	[LibraryImport("libc", StringMarshalling = StringMarshalling.Utf8)]
	private static partial int sysctlbyname(
		string name,
		[Out] byte[] oldp,
		ref nuint oldlen,
		IntPtr newp,
		nuint newlen);


	public static string GetAppVersion() =>
		Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "0.0.0";

	public static string GetDeviceModel()
	{
		byte[] modelIdentifierBytes = new byte[256];
		nuint size = (nuint)modelIdentifierBytes.Length;

		string identifier = sysctlbyname("hw.machine", modelIdentifierBytes, ref size, IntPtr.Zero, 0) == 0 ? Encoding.ASCII.GetString(modelIdentifierBytes, 0, (int)size).TrimEnd('\0') : "N/A";
		return $"{UIDevice.CurrentDevice.Model} ({identifier})";
	}

	public static string GetOperatingSystem() =>
		$"{UIDevice.CurrentDevice.SystemName} ({UIDevice.CurrentDevice.SystemVersion})";

	public static int GetBatteryLevel()
	{
		UIDevice.CurrentDevice.BatteryMonitoringEnabled = true;
		float level = UIDevice.CurrentDevice.BatteryLevel;
		UIDevice.CurrentDevice.BatteryMonitoringEnabled = false;

		return (int)(level * 100);
	}
}
