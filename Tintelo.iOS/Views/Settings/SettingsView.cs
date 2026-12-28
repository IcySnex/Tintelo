using System.ComponentModel;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Settings;
using Tintelo.iOS.ViewModels.Settings;
using Tintelo.iOS.Views.Settings.Cells;

namespace Tintelo.iOS.Views.Settings;

[Page(Singleton = true)]
public class SettingsView : ContentView<SettingsViewModel>
{
	public SettingsView(SettingsViewModel viewModel) : base(viewModel)
	{
		viewModel.ActivateCommand.PropertyChanged += OnActivateCommandPropertyChanged;
		
		Title = Texts.Settings;
		Background = Colors.GroupedBackground;
		
		Content = new CollectionView<SettingsRow, SettingsSection>
		{
			Layout = CollectionLayout.List(true),
			SeparatorInsets = new(56, 0, 12, 0),
			RetainsHighlight = false,
			
			Header = new AboutHeader()
			{
				Margin = new(0, 0, 0, 20),
				
				TapCommand = viewModel.ShowAboutCommand,
				IsEnabled = Bind(vm => vm.ActivateCommand)
					.Path(command => command.IsRunning)
					.ConvertTo(isRunning => !isRunning)
			},
			
			SectionHeaderTemplate = static () => new SettingsSectionHeaderCell(),
			SectionFooterTemplate = static () => new SettingsSectionFooterCell(),
			ItemTemplateSelector = new ItemTemplateSelector<SettingsRow>()
				.Add(static () => new SettingsActionRowCell())
				.Add(static () => new SettingsDisplayRowCell())
				.Add(static () => new SettingsNavigationRowCell())
				.Add(static () => new SettingsToggleRowCell())
				.Add(static () => new SettingsPickerRowCell())
				.Add(static () => new SettingsTimeRowCell()),
			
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
