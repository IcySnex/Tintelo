using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Config;

namespace Tintelo.iOS.Elements;

public class CountingPill : Border
{
	readonly Label nameLabel;
	readonly Label countLabel;
	readonly Image iconImage;

	public CountingPill()
	{
		Padding = new(12, 6);

		CornerRadius = double.PositiveInfinity;
		StrokeThickness = 1.5;

		ContextMenu = new();

		Child = new StackPanel
		{
			HorizontalAlignment = HorizontalAlignment.Center,

			Orientation = Orientation.Horizontal,
			Spacing = 6,

			Children =
			{
				(iconImage = new Image
				{
					Width = 20,
					Height = 20,
					VerticalAlignment = VerticalAlignment.Center
				}),
				(nameLabel = new()
				{
					VerticalAlignment = VerticalAlignment.Center,

					TextStyle = TextStyle.Body,
					MaxLines = 1,
					
					TextColor = Colors.Label
				}),
				(countLabel = new()
				{
					VerticalAlignment = VerticalAlignment.Center,

					TextStyle = TextStyle.Body,
					FontWeight = FontWeight.Semibold,
					TextColor = Colors.SecondaryLabel,

					MaxLines = 1
				})
			}
		};

		TapCommand = new RelayCommand(() =>
		{
			int next = Mode == CountMode.TapToCount ? Math.Min(Count + 1, 99) : Count > 0 ? 0 : 1;
			if (next == Count)
				return;

			Haptics.Selection();
			ChangeCount(next);
		});
		
		Apply();
	}


	public string? Text
	{
		get => nameLabel.Text.Value;
		set => nameLabel.Text = value;
	}

	public string? SymbolName
	{
		get => iconImage.Source.Value?.Value;
		set
		{
			iconImage.Source = value is null ? null : ImageSource.Symbol(value, size: 16, weight: FontWeight.Bold);
			iconImage.IsVisible = value is not null;
		}
	}

	public required Color Color
	{
		get;
		set
		{
			field = value;
			
			bool selected = Count > 0;
			
			Background = selected ? field.WithAlpha(0.25) : Colors.Label.WithAlpha(0.05);
			Stroke = selected ? field : Colors.Label.WithAlpha(0.15);
			
			iconImage.Tint = Color;
		}
	}

	public CountMode Mode { get; set; } = CountMode.HoldToChoose;

	public int Count
	{
		get;
		set
		{
			field = value;
			
			Apply();
		}
	} = 0;

	public Action<int>? CountChanged { get; set; }

	public ICommand? EditCommand
	{
		get;
		set
		{
			field = value;

			Apply();
		}
	}

	public ICommand? DeleteCommand
	{
		get;
		set
		{
			field = value;

			Apply();
		}
	}


	void ChangeCount(
		int value)
	{
		Animate(Animation.Spring(0.35), () => Count = value);
		CountChanged?.Invoke(value);
	}

	void Apply()
	{
		bool selected = Count > 0;
		
		Background = selected ? Color.WithAlpha(0.25) : Colors.Label.WithAlpha(0.05);
		Stroke = selected ? Color : Colors.Label.WithAlpha(0.15);
		
		countLabel.Text = $"×{Count}";
		countLabel.IsVisible = Count > 1;
		countLabel.Opacity = Count > 1 ? 1 : 0;

		ContextMenu!.Items.Clear();
		switch (Mode)
		{
			case CountMode.HoldToChoose:
				for (int option = 1; option <= 5; option++)
				{
					int value = option;
					ContextMenu.Items.Add(new MenuAction
					{
						Text = $"{value}×",
						IsChecked = value == Count,
						Command = new RelayCommand(() => ChangeCount(value))
					});
				}
				break;

			case CountMode.TapToCount when selected:
				if (Count > 1)
					ContextMenu.Items.Add(new MenuAction
					{
						Text = Texts.Entry_Activities_OneLess,
						Icon = ImageSource.Symbol("minus"),
						Command = new RelayCommand(() => ChangeCount(Count - 1))
					});

				ContextMenu.Items.Add(new MenuAction
				{
					Text = Texts.Entry_Activities_Remove,
					Icon = ImageSource.Symbol("xmark"),
					Command = new RelayCommand(() => ChangeCount(0))
				});
				break;
		}

		MenuGroup group = new();
		if (EditCommand is not null)
			group.Items.Add(new MenuAction
			{
				Text = Texts.Activities_Edit,
				Icon = ImageSource.Symbol("pencil"),
				Command = new RelayCommand(() => EditCommand.Execute(TapCommandParameter))
			});
		if (DeleteCommand is not null)
			group.Items.Add(new MenuAction
			{
				Text = Texts.Activities_Delete,
				Icon = ImageSource.Symbol("trash"),
				IsDestructive = true,
				Command = new RelayCommand(() => DeleteCommand.Execute(TapCommandParameter))
			});

		if (group.Items.Count > 0)
			ContextMenu.Items.Add(group);
	}
}