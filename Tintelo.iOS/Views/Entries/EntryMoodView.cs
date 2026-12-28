using System.ComponentModel;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Entries;
using Tintelo.iOS.Utils.Extensions;
using Tintelo.iOS.ViewModels.Entries;
using Tintelo.iOS.Views.Entries.Cells;

namespace Tintelo.iOS.Views.Entries;

[Page]
public class EntryMoodView : ContentView<EntryMoodViewModel>
{
	readonly ToolbarGroup closeButton;
	readonly ToolbarButton continueButton;
	
	public EntryMoodView(EntryMoodViewModel viewModel) : base(viewModel)
	{
		viewModel.PropertyChanged += OnViewModelPropertyChanged;

		if (viewModel.SelectedMood.HasValue)
			ConfirmLeave = viewModel.ConfirmCloseAsync;

		Title = Bind(vm => vm.Title);
		
		BackButtonStyle = BackButtonStyle.None;

		ToolbarItems.Add(closeButton = ToolbarGroup.Leading(viewModel.CloseCommand));
		ToolbarItems.Add(continueButton = new ToolbarButton
		{
			IsVisible = viewModel.SelectedMood.HasValue,

			Command = viewModel.ContinueCommand,

			Icon = ImageSource.Symbol("chevron.forward", weight: FontWeight.Semibold),
			Text = Texts.AddEntry_Continue,
			IsPrimary = true
		});

		MinimumContentInsets = new Thickness(0, 0, 0, 34);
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
				
				if (ViewModel.SelectedMood.HasValue)
				{
					closeButton.IsVisible = true;
					continueButton.IsVisible = true;
					ConfirmLeave = ViewModel.ConfirmCloseAsync;
				}
				else
				{
					closeButton.IsVisible = false;
					continueButton.IsVisible = false;
					ConfirmLeave = null;
				}
				break;
		}
	}
		
}
