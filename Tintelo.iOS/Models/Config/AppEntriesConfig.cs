using CommunityToolkit.Mvvm.ComponentModel;
using Tintelo.iOS.Services;

namespace Tintelo.iOS.Models.Config;

public partial class AppEntriesConfig : ObservableObject
{
	public AppEntriesConfig(
		SimpleStorage storage)
	{
		InitializeStoredProperties(storage);
	}
	
	
	[ObservableProperty]
	[StoreAs("configuration.entries.activitycountmode", CountMode.HoldToChoose)]
	public partial CountMode CountMode { get; set; }

	[ObservableProperty]
	[StoreAs("configuration.entries.showarchivedactivities", true)]
	public partial bool ShowArchivedActivities { get; set; }
}
