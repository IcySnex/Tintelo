using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Utils;
using Tintelo.iOS.Utils.Extensions;
using Tintelo.iOS.ViewModels.Entries;

namespace Tintelo.iOS.Views.Entries;

[Page]
public class EntryJournalView : ContentView<EntryJournalViewModel>
{
	readonly TextEditor editor;

	public EntryJournalView(EntryJournalViewModel viewModel) : base(viewModel)
	{
		Title = Texts.AddEntry_Journal;
		
		BackButtonStyle = BackButtonStyle.None;

		ToolbarItems.Add(ToolbarGroup.Leading(viewModel.PreviousCommand, viewModel.CloseCommand));
		ToolbarItems.Add(new ToolbarButton
		{
			Command = viewModel.SaveCommand,

			Icon = ImageSource.Symbol("checkmark", weight: FontWeight.Semibold),
			Text = Texts.AddEntry_Save,
			IsPrimary = true
		});
		
		MinimumContentInsets = new Thickness(0, 0, 0, 34);
		Padding = new Thickness(0, 0, 0, 16);
		
		Content = new ScrollView
		{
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
						
						Text = Texts.AddEntry_Journal_Placeholder,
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

		UIResponder responder = Native;
		while (responder is not UINavigationController)
			responder = responder.NextResponder;

		if (responder is UINavigationController stack)
			SwipeBackSupport.Attach(stack);
		
		if (string.IsNullOrEmpty(ViewModel.Journal))
			editor.Focus();
	}
}
