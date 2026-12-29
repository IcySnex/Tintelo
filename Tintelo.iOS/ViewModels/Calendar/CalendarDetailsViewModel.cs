using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Tintelo.iOS.Models.Journal;

namespace Tintelo.iOS.ViewModels.Calendar;

public partial class CalendarDetailsViewModel : ObservableObject
{
	// null until a day is picked, a split view shows the page before that
	[ObservableProperty]
	public partial Entry? Entry { get; set; }
	

	[RelayCommand]
	void Edit()
	{ }

	[RelayCommand]
	void Delete()
	{ }
}
