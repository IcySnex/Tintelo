// dotnet publish Tintelo.iOS/Tintelo.iOS.csproj -f net10.0-ios27.1 -c Release -p:RuntimeIdentifier=ios-arm64 -p:BuildIpa=true

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Logging;
using Tintelo.iOS.Models.Config;
using Tintelo.iOS.Services;
using Tintelo.iOS.Utils;
using Tintelo.iOS.ViewModels;
using Tintelo.iOS.ViewModels.About;
using Tintelo.iOS.ViewModels.Calendar;
using Tintelo.iOS.ViewModels.Settings;
using Tintelo.iOS.Views;
using Tintelo.iOS.Views.Calendar;

SkeleApplication.CreateBuilder()
	.ConfigureLogging(logging =>
	{
		logging.SetMinimumLevel(LogLevel.Information);

		logging.AddConsole();
		logging.AddFile(Paths.Logs);
	})
	.UseServices(services =>
	{
		// Config
		services.AddSingleton<AppConfig>();

		// Services
		services.AddSingleton<SimpleStorage>();
		services.AddSingleton<Database>();
		services.AddSingleton<BackupHandler>();
		services.AddSingleton<ActivityRepository>();
		services.AddSingleton<EntryRepository>();
		services.AddSingleton<SystemInfo>();
		services.AddSingleton<MoodPaletteCatalog>();
		services.AddSingleton<CalendarProvider>();
		services.AddSingleton<CurrentDay>();
		
		// ViewModels
		services.AddSingleton<CalendarViewModel>();
		services.AddSingleton<CalendarDetailsViewModel>();
		
		services.AddSingleton<AnalyticsViewModel>();
		
		services.AddSingleton<AddEntryFlow>();
		
		services.AddSingleton<SettingsViewModel>();
		services.AddSingleton<SettingsMoodPaletteViewModel>();
		services.AddSingleton<SettingsActivitiesViewModel>();
		services.AddTransient<SettingsNewActivityViewModel>();
		
		services.AddSingleton<AboutViewModel>();
		services.AddSingleton<AboutTermsViewModel>();
		services.AddSingleton<AboutDependenciesViewModel>();
	})
	.UseLifecycle<AppLifecycle>()
	.Tabs(configure => configure
		.Split(
			Texts.Calendar,
			ImageSource.Symbol(OperatingSystem.IsIOSVersionAtLeast(26) ? $"{DateTime.Now.Day}.calendar" : "calendar"),
			split => split
				.Primary<CalendarDetailsView>(weight: 1)
				.Secondary<CalendarView>(weight: 2)
				.Compact<CalendarView>()
				.PrimaryEdge(SplitViewEdge.Trailing)
				.Behavior(SplitViewBehavior.SideBySide)
				.Display(SplitViewDisplay.TwoColumns)
				.CollapseBelow(720)
				.NavigationColumn(SplitViewColumn.Secondary))
		.Tab<AnalyticsView>(Texts.Analytics, ImageSource.Symbol("chart.bar.xaxis"))
		.Bubble<AddEntryFlow>(Texts.AddEntry, ImageSource.Symbol("plus"), vm => vm.ShowCurrentDayCommand))
	.Build()
	.Run(args);
