using System.ComponentModel;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.ViewModels.Settings;

namespace Tintelo.iOS.Views.Settings;

[Page(Singleton = true)]
public class SettingsView : ContentView<SettingsViewModel>
{
	public SettingsView(SettingsViewModel viewModel) : base(viewModel)
	{
		viewModel.ActivateCommand.PropertyChanged += OnActivateCommandPropertyChanged;
		
		Title = Texts.Settings;
		Background = Colors.GroupedBackground;
		
		Content = new SettingsList
		{
			Header = new AboutHeader()
			{
				Margin = new(0, 0, 0, 20),
				
				TapCommand = viewModel.ShowAboutCommand,
				IsEnabled = Bind(vm => vm.ActivateCommand)
					.Path(command => command.IsRunning)
					.ConvertTo(isRunning => !isRunning)
			},
			
			GroupedItemsSource = Bind(vm => vm.Sections),
			ItemCommand = viewModel.ActivateCommand
		};
	}

	
	void OnActivateCommandPropertyChanged(object? _, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
			case nameof(SettingsViewModel.ActivateCommand.IsRunning):
				ConfirmLeave = ViewModel.ActivateCommand.IsRunning ? () => Task.FromResult(false) : null;
				break;
		}
	}
}
