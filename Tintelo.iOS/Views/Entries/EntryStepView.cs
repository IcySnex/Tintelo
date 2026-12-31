using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Utils;
using Tintelo.iOS.ViewModels.Entries;

namespace Tintelo.iOS.Views.Entries;

public abstract class EntryStepView<TViewModel> : ContentView<TViewModel> where TViewModel : EntryStepViewModel
{
	protected EntryStepView(TViewModel viewModel) : base(viewModel)
	{
		BackButtonStyle = BackButtonStyle.None;

		ToolbarButton previous = new()
		{
			Side = ToolbarSide.Leading,

			Command = viewModel.PreviousCommand,

			Icon = ImageSource.Symbol("chevron.backward", weight: FontWeight.Semibold),
			Text = Texts.Entry_Previous
		};
		ToolbarButton close = new()
		{
			Side = ToolbarSide.Leading,

			Command = viewModel.CloseCommand,

			Icon = ImageSource.Symbol("xmark", weight: FontWeight.Semibold),
			Text = Texts.Entry_Close
		};

		ToolbarItems.Add((viewModel.IsFirst, viewModel.Draft.IsEmbeddedAsPush) switch
		{
			(_, true) => previous,
			
			(true, false) => close,
			
			_ => new ToolbarGroup
			{
				Side = ToolbarSide.Leading,
				Items =
				{
					previous,
					close
				}
			}
		});
		ToolbarItems.Add(new ToolbarButton
		{
			IsVisible = Bind(vm => vm.CanContinue),

			Command = viewModel.ContinueCommand,

			Icon = ImageSource.Symbol(viewModel.IsLast ? "checkmark" : "chevron.forward", weight: FontWeight.Semibold),
			Text = viewModel.IsLast ? Texts.Entry_Save : Texts.Entry_Continue,
			IsPrimary = true,
			VisibilityPriority = ToolbarVisibilityPriority.High
		});

		MinimumContentInsets = new Thickness(0, 0, 0, 34);

		if (viewModel.IsFirst)
			viewModel.Draft.Changed += () =>
			{
				ConfirmLeave = ViewModel.Draft.HasChanges() ? ViewModel.ConfirmCloseAsync : null;

				SwipeBackSupport.Reassert(Native);
			};
	}

	protected override void OnAppeared()
	{
		base.OnAppeared();

		SwipeBackSupport.Attach(Native, ViewModel.IsFirst ? CanSwipeBack : null);
	}


	bool CanSwipeBack()
	{
		if (!ViewModel.Draft.HasChanges())
			return true;

		if (ViewModel.PreviousCommand.CanExecute(null))
			ViewModel.PreviousCommand.Execute(null);

		return false;
	}
}
