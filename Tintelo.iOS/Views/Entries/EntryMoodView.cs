using System.ComponentModel;
using SkeleKit;
using Tintelo.iOS.Models.Entries;
using Tintelo.iOS.ViewModels.Entries;
using Tintelo.iOS.Views.Entries.Cells;

namespace Tintelo.iOS.Views.Entries;

[Page]
public class EntryMoodView : EntryStepView<EntryMoodViewModel>
{
	public EntryMoodView(EntryMoodViewModel viewModel) : base(viewModel)
	{
		viewModel.PropertyChanged += OnViewModelPropertyChanged;

		Title = Bind(vm => vm.Title);

		Content = new CollectionView<MoodOption>
		{
			MaxWidth = 500,
			SizesToContent = true,

			Layout = CollectionLayout.Grid(
				columns: 7,
				spacing: 12,
				itemAspectRatio: 0.5,
				outerSpacing: new Thickness(12, 0)),

			ShowsIndicator = false,
			Bounces = false,
			RetainsHighlight = false,

			ItemTemplate = static () => new MoodOptionCell(),

			ItemsSource = viewModel.Moods,
			ItemCommand = viewModel.SelectMoodCommand
		};
		
	}

	
	void OnViewModelPropertyChanged(object? _, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
			case nameof(EntryMoodViewModel.SelectedMood):
				Haptics.Selection();
				break;
		}
	}
		
}
