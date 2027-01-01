// dotnet publish Tintelo.iOS/Tintelo.iOS.csproj -f net10.0-ios27.1 -c Release -p:RuntimeIdentifier=ios-arm64 -p:BuildIpa=true

using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Logging;
using Tintelo.iOS.Models.Config;
using Tintelo.iOS.Services;
using Tintelo.iOS.Utils;
using Tintelo.iOS.Utils.Extensions;
using Tintelo.iOS.ViewModels;
using Tintelo.iOS.ViewModels.About;
using Tintelo.iOS.ViewModels.Calendar;
using Tintelo.iOS.ViewModels.Settings;
using Tintelo.iOS.Views;
using Tintelo.iOS.Views.Calendar;

CultureInfo.SetCurrentCalendar<GregorianCalendar>();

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
		services.AddSingleton<MoodPaletteCatalog>();
		services.AddSingleton<CalendarProvider>();
		services.AddSingleton<CurrentDay>();
		
		// ViewModels
		services.AddSingleton<CalendarViewModel>();
		services.AddSingleton<CalendarDetailsViewModel>();
		
		services.AddSingleton<AnalyticsViewModel>();
		
		services.AddSingleton<EntryFlow>();
		
		services.AddSingleton<SettingsViewModel>();
		services.AddSingleton<MoodPalettePickerViewModel>();
		services.AddSingleton<SettingsMoodViewModel>();
		services.AddSingleton<SettingsActivitiesViewModel>();
		services.AddSingleton<SettingsJournalViewModel>();
		services.AddSingleton<ActivitiesViewModel>();
		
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
				.Primary<CalendarDetailsView>(weight: 2, minWidth: 324)
				.Secondary<CalendarView>(weight: 3)
				.Compact<CalendarView>()
				.PrimaryEdge(SplitViewEdge.Trailing)
				.Behavior(SplitViewBehavior.SideBySide)
				.Display(SplitViewDisplay.TwoColumns)
				.CollapseBelow(810)
				.NavigationColumn(SplitViewColumn.Secondary),
			TabPlacement.Fixed)
		.Tab<AnalyticsView>(Texts.Analytics, ImageSource.Symbol("chart.bar.xaxis"), TabPlacement.Fixed)
		.Bubble<CalendarViewModel>(Texts.Entry_Add, ImageSource.Symbol("plus"), vm => vm.OpenCurrentDayCommand))
	.Build()
	.Run(args);
