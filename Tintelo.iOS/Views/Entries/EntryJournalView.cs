using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.ViewModels.Entries;

namespace Tintelo.iOS.Views.Entries;

[Page]
public class EntryJournalView : EntryStepView<EntryJournalViewModel>
{
	readonly TextEditor editor;

	public EntryJournalView(EntryJournalViewModel viewModel) : base(viewModel)
	{
		Title = Texts.Entry_Journal;

		Content = new ScrollView
		{
			Padding = new Thickness(0, 0, 0, 16),
			SystemInsetEdges = LayoutEdges.All,
			
			Content = new Overlay
			{
				Children =
				{
					new Label
					{
						Margin = new(0, 8, 0, 0),
						VerticalAlignment = VerticalAlignment.Start,
						
						IsVisible = Bind(vm => vm.Journal)
							.ConvertTo(string.IsNullOrEmpty),
						
						Text = Texts.Entry_Journal_Placeholder,
						TextStyle = TextStyle.Body,
						TextColor = Colors.PlaceholderText
					},
					(editor = new TextEditor
					{
						Margin = new(-5, 0),
						
						Background = Colors.Transparent,
						ClipsToBounds = true,
						
						Text = Bind(vm => vm.Journal)
							.TwoWay((vm, val) => vm.Journal = val)
					})
				}
			}
		};
	}

	protected override void OnAppeared()
	{
		base.OnAppeared();

		if (ViewModel.Draft.Existing is null && string.IsNullOrEmpty(ViewModel.Journal))
			editor.Focus();
	}
}
