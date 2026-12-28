using System.ComponentModel;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Utils;
using Tintelo.iOS.Utils.Extensions;
using Tintelo.iOS.ViewModels.Entries;

namespace Tintelo.iOS.Views.Entries;

public abstract class EntryStepView<TViewModel> : ContentView<TViewModel> where TViewModel : EntryStepViewModel
{
	protected EntryStepView(TViewModel viewModel) : base(viewModel)
	{
		BackButtonStyle = BackButtonStyle.None;

		ToolbarItems.Add(viewModel.IsFirst
			? new ToolbarButton
			{
				Side = ToolbarSide.Leading,

				Command = viewModel.CloseCommand,

				Icon = ImageSource.Symbol("xmark", weight: FontWeight.Semibold),
				Text = Texts.Entry_Close,
			}
			: new ToolbarGroup
			{
				Side = ToolbarSide.Leading,
				Items =
				{
					new ToolbarButton
					{
						Command = viewModel.PreviousCommand,

						Icon = ImageSource.Symbol("chevron.backward", weight: FontWeight.Semibold),
						Text = Texts.Entry_Previous,
					},
					new ToolbarButton
					{
						Command = viewModel.CloseCommand,

						Icon = ImageSource.Symbol("xmark", weight: FontWeight.Semibold),
						Text = Texts.Entry_Close,
					}
				}
			});
		ToolbarItems.Add(new ToolbarButton
		{
			IsVisible = Bind(vm => vm.CanContinue),

			Command = viewModel.ContinueCommand,

			Icon = ImageSource.Symbol(viewModel.IsLast ? "checkmark" : "chevron.forward", weight: FontWeight.Semibold),
			Text = viewModel.IsLast ? Texts.Entry_Save : Texts.Entry_Continue,
			IsPrimary = true
		});

		MinimumContentInsets = new Thickness(0, 0, 0, 34);

		if (viewModel.IsFirst)
		{
			ApplyConfirmLeave();
			viewModel.PropertyChanged += OnViewModelCanContinueChanged;
		}
	}

	protected override void OnAppeared()
	{
		base.OnAppeared();

		UIResponder responder = Native;
		while (responder is not UINavigationController)
			responder = responder.NextResponder;

		if (responder is UINavigationController stack)
			SwipeBackSupport.Attach(stack);
	}


	// every guarded page in the sheet asks, so only the first one does
	void ApplyConfirmLeave() =>
		ConfirmLeave = ViewModel.CanContinue ? ViewModel.ConfirmCloseAsync : null;

	void OnViewModelCanContinueChanged(object? _, PropertyChangedEventArgs e)
	{
		if (e.PropertyName is nameof(EntryStepViewModel.CanContinue))
			ApplyConfirmLeave();
	}
}
