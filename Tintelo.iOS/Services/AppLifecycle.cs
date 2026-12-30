using Microsoft.Extensions.Logging;
using SkeleKit;
using Tintelo.iOS.Models.Config;
using Tintelo.iOS.Utils;
using Tintelo.iOS.ViewModels.Calendar;

namespace Tintelo.iOS.Services;

internal sealed class AppLifecycle(
	ILogger<AppLifecycle> logger,
	INavigator navigator,
	ISplitView split,
	AppConfig config,
	CalendarDetailsViewModel details,
	CurrentDay currentDay,
	CalendarProvider calendar) : IApplicationLifecycle
{
	public Task StartAsync()
	{
		AppDomain.CurrentDomain.UnhandledException += (_, e) =>
			logger.LogCritical(e.ExceptionObject as Exception, "Unhandled exception; terminating: {IsTerminating}.", e.IsTerminating);
		TaskScheduler.UnobservedTaskException += (_, e) =>
			logger.LogError(e.Exception, "Unobserved task exception.");

		logger.LogInformation(
			"App has started; version: {Version}, device: {Device}, OS: {OperatingSystem}.",
			SystemInfo.GetAppVersion(),
			SystemInfo.GetDeviceModel(),
			SystemInfo.GetOperatingSystem());

		config.Theme.Apply();

		split.CollapsedChanged += collapsed =>
		{
			async Task DockDetailsAsync()
			{
				if (await navigator.TryDismissAsync(details))
					split.Show(SplitViewColumn.Primary);
			}

			if (!collapsed)
				_ = DockDetailsAsync();
		};

		_ = details.LoadAsync(currentDay.Value);
		_ = calendar.LoadAsync();

		return Task.CompletedTask;
	}

	public Task StopAsync()
	{
		logger.LogInformation("App is stopping.");

		return Task.CompletedTask;
	}
	
	
	public Task EnterForegroundAsync()
	{
		logger.LogInformation("App has entered foreground.");

		currentDay.Refresh();

		return Task.CompletedTask;
	}

	public Task EnterBackgroundAsync()
	{
		logger.LogInformation("App has entered background.");

		return Task.CompletedTask;
	}
}
