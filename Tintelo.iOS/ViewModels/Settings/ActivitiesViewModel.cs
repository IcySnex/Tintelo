using System.Collections.Specialized;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Models.Settings;
using Tintelo.iOS.Services;
using Tintelo.iOS.Utils;
using Tintelo.iOS.Utils.Extensions;
using Tintelo.iOS.ViewModels.Calendar;

namespace Tintelo.iOS.ViewModels.Settings;

public partial class ActivitiesViewModel : ObservableObject
{
	readonly INavigator navigator;
	readonly ActivityRepository repository;
	readonly CalendarDetailsViewModel details;

	public ActivitiesViewModel(
		INavigator navigator,
		ActivityRepository repository,
		CalendarDetailsViewModel details)
	{
		this.navigator = navigator;
		this.repository = repository;
		this.details = details;

		ActiveSection = new([]);
		ArchivedSection = new([]);
		Sections = [ActiveSection];

		ArchivedSection.Items.CollectionChanged += OnArchivedItemsChanged;
		SelectedActivities.CollectionChanged += OnSelectedActivitiesChanged;
	}

	
	void OnArchivedItemsChanged(
		object? _,
		NotifyCollectionChangedEventArgs e)
	{
		bool hasItems = ArchivedSection.Items.Count > 0;
		if (hasItems == Sections.Contains(ArchivedSection))
			return;

		if (hasItems)
		{
			Sections.Add(ArchivedSection);
		}
		else
		{
			Sections.Remove(ArchivedSection);
			ArchivedSection.IsExpanded = false;
		}
	}
	
	void OnSelectedActivitiesChanged(
		object? _,
		NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged(nameof(HasSelection));
		OnPropertyChanged(nameof(SelectionIsArchived));
		ToggleArchiveSelectedCommand.NotifyCanExecuteChanged();
	}

	
	public ObservableRangeCollection<ActivitySection> Sections { get; }
	public ActivitySection ActiveSection { get; }
	public ActivityArchiveSection ArchivedSection { get; }

	public ObservableRangeCollection<Activity> SelectedActivities { get; } = [];
	public bool HasSelection => SelectedActivities.Count > 0;
	public bool SelectionIsArchived => SelectedActivities.Count > 0 && SelectedActivities.All(activity => activity.IsArchived);
	
	[ObservableProperty]
	public partial bool IsEditing { get; set; }

	partial void OnIsEditingChanged(
		bool value)
	{
		if (!value)
			SelectedActivities.Clear();
	}
	
	
	void Move(
		Activity activity,
		bool isArchived)
	{
		static int Compare(
			Activity left,
			Activity right)
		{
			int result = string.CompareOrdinal(left.SortOrder, right.SortOrder);
			if (result != 0)
				return result;

			result = string.CompareOrdinal(left.Name, right.Name);
			return result != 0 ? result : left.Id.CompareTo(right.Id);
		}

		
		Remove(activity);

		Activity updated = activity with { IsArchived = isArchived };
		ActivitySection destination = isArchived ? ArchivedSection : ActiveSection;

		int index = 0;
		while (index < destination.Items.Count && Compare(destination.Items[index], updated) <= 0)
			index++;

		destination.Items.Insert(index, updated);
	}

	void Remove(
		Activity activity)
	{
		ActiveSection.Items.Remove(activity);
		ArchivedSection.Items.Remove(activity);
	}


	public async Task LoadAsync()
	{
		if (await repository.GetAsync(includeArchived: true).OrShowAlertWhenFailsAsync(navigator, Texts.Activities_Load_Failed) is not IReadOnlyList<Activity> activities)
			return;

		ActiveSection.Items.ReplaceAll(activities.Where(activity => !activity.IsArchived));
		ArchivedSection.Items.ReplaceAll(activities.Where(activity => activity.IsArchived));
	}
	
	
	// Commands
	bool CanRunActions() =>
		!DeleteCommand.IsRunning
		&& !DeleteSelectedCommand.IsRunning
		&& !ToggleArchiveCommand.IsRunning
		&& !ToggleArchiveSelectedCommand.IsRunning;

	bool CanToggleArchiveSelection() =>
		SelectedActivities.Count > 0
		&& (SelectedActivities.All(activity => activity.IsArchived) || SelectedActivities.All(activity => !activity.IsArchived))
		&& CanRunActions();

	
	[RelayCommand]
	Task AddAsync() =>
		navigator.PushAsync(new ActivityEditorViewModel(navigator, repository, null, ActiveSection.Items.Add));

	[RelayCommand]
	Task EditAsync(
		Activity activity) =>
		navigator.PushAsync(new ActivityEditorViewModel(navigator, repository, activity, updated =>
		{
			ActivitySection section = updated.IsArchived ? ArchivedSection : ActiveSection;
			section.Items[section.Items.IndexOf(activity)] = updated;

			_ = details.LoadAsync(details.Date);
		}));


	[RelayCommand(AllowConcurrentExecutions = true)]
	async Task ReorderAsync(
		ItemMove<Activity> move)
	{
		ActivitySection destination = move.ToSection == 0
			? ActiveSection
			: ArchivedSection;

		Guid? previousId = move.ToIndex > 0
			? destination.Items[move.ToIndex - 1].Id
			: null;
		Guid? nextId = move.ToIndex < destination.Items.Count - 1
			? destination.Items[move.ToIndex + 1].Id
			: null;

		bool isArchived = destination is ActivityArchiveSection;
		if (await repository.MoveAsync(move.Item.Id, previousId, nextId, isArchived).OrShowAlertWhenFailsAsync(navigator, Texts.Activities_Move_Failed) is not string sortOrder)
		{
			SelectedActivities.Clear();
			await LoadAsync();
			
			return;
		}

		_ = details.LoadAsync(details.Date);
		
		for (int i = 0; i < destination.Items.Count; i++)
		{
			if (destination.Items[i].Id != move.Item.Id)
				continue;

			destination.Items[i] = destination.Items[i] with { IsArchived = isArchived, SortOrder = sortOrder };
			return;
		}
	}


	[RelayCommand(CanExecute = nameof(CanRunActions))]
	async Task DeleteSelectedAsync()
	{
		Activity[] selected = [.. SelectedActivities];
		if (selected.Length == 0 || !await navigator.ConfirmAsync(
			Texts.Question,
			Texts.Activities_DeleteSelection_Description,
			Texts.Question_Confirm_Delete,
			Texts.Question_Confirm_Keep,
			true))
			return;

		Guid[] ids = selected
			.Select(activity => activity.Id)
			.ToArray();
		if (await repository.DeleteAsync(ids).OrShowAlertWhenFailsAsync(navigator, Texts.Activities_Delete_Failed) is null)
			return;

		SelectedActivities.Clear();
		foreach (Activity activity in selected)
			Remove(activity);

		await details.LoadAsync(details.Date);
	}

	[RelayCommand(CanExecute = nameof(CanRunActions))]
	async Task DeleteAsync(
		Activity activity)
	{
		if (await repository.DeleteAsync(activity.Id).OrShowAlertWhenFailsAsync(navigator, Texts.Activities_Delete_Failed) is null)
			return;
		
		SelectedActivities.Clear();
		Remove(activity);

		await details.LoadAsync(details.Date);
	}


	[RelayCommand(CanExecute = nameof(CanToggleArchiveSelection))]
	async Task ToggleArchiveSelectedAsync()
	{
		Activity[] selected = [.. SelectedActivities];
		if (selected.Length == 0)
			return;

		bool isArchived = !selected[0].IsArchived;
		Guid[] ids = selected
			.Select(activity => activity.Id)
			.ToArray();

		if (await repository.SetArchivedAsync(ids, isArchived).OrShowAlertWhenFailsAsync(navigator, Texts.Activities_Archive_Failed) is null)
			return;

		SelectedActivities.Clear();
		foreach (Activity activity in selected)
			Move(activity, isArchived);
	}
	
	[RelayCommand(CanExecute = nameof(CanRunActions))]
	async Task ToggleArchiveAsync(
		Activity activity)
	{
		bool isArchived = !activity.IsArchived;
		if (await repository.SetArchivedAsync(activity.Id, isArchived).OrShowAlertWhenFailsAsync(navigator, Texts.Activities_Archive_Failed) is null)
			return;

		SelectedActivities.Clear();
		Move(activity, isArchived);
	}
}
