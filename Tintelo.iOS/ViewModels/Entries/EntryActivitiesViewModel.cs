using CommunityToolkit.Mvvm.Input;
using SkeleKit;
using Tintelo.iOS.Localization;
using Tintelo.iOS.Models.Config;
using Tintelo.iOS.Models.Entries;
using Tintelo.iOS.Models.Journal;
using Tintelo.iOS.Services;
using Tintelo.iOS.Utils;
using Tintelo.iOS.Utils.Extensions;
using Tintelo.iOS.ViewModels.Calendar;
using Tintelo.iOS.ViewModels.Settings;

namespace Tintelo.iOS.ViewModels.Entries;

public partial class EntryActivitiesViewModel(
	INavigator navigator,
	EntryFlow flow,
	EntryDraft draft,
	AppConfig config,
	ActivityRepository activities,
	CalendarDetailsViewModel details,
	IReadOnlyList<Activity> loaded) : EntryStepViewModel(navigator, flow, draft, EntryStep.Activities)
{
	IReadOnlyList<Activity> loaded = loaded;
	
	
	public CountMode CountMode { get; } = config.Entries.ActivitiesCountMode;

	public ObservableRangeCollection<Activity> Activities { get; } = [.. loaded.Where(activity =>
		!activity.IsArchived
		|| draft.ActivityCounts.ContainsKey(activity.Id))]; // archived are shown when selected
	
	public IReadOnlyList<Activity> ArchivedActivities => [.. loaded.Where(activity =>
		activity.IsArchived
		&& !Activities.Contains(activity)
		&& (config.Entries.ActivitiesShowArchived || Draft.Existing?.Activities.Any(item => item.Activity.Id == activity.Id) is true))];

	
	public int GetCount(
		Activity activity) =>
		Draft.ActivityCounts.GetValueOrDefault(activity.Id);

	public void SetCount(
		Activity activity,
		int? count) // null when the activity itself is deleted
	{
		if (count > 0)
		{
			Draft.ActivityCounts[activity.Id] = count.Value;

			if (!Activities.Contains(activity))
				Activities.Add(activity);
		}
		else
		{
			Draft.ActivityCounts.Remove(activity.Id);

			if (count is null)
			{
				loaded = [.. loaded.Where(item => item.Id != activity.Id)];

				if (Draft.Existing is Entry existing)
					Draft.Existing = existing with { Activities = [.. existing.Activities.Where(item => item.Activity.Id != activity.Id)] };
			}

			if (count is null || activity.IsArchived)
				Activities.Remove(activity);
		}

		OnDraftChanged();
	}


	[RelayCommand]
	Task AddAsync() =>
		Navigator.PushAsync(new ActivityEditorViewModel(Navigator, activities, null, activity => SetCount(activity, 1), true, Draft.IsEmbeddedAsPush ? null : CloseAsync));

	[RelayCommand]
	Task EditAsync(
		Activity activity) =>
		Navigator.PushAsync(new ActivityEditorViewModel(Navigator, activities, activity, updated =>
		{
			loaded = [.. loaded.Select(item => item.Id == updated.Id ? updated : item)];
			Activities[Activities.IndexOf(activity)] = updated;

			_ = details.LoadAsync(details.Date);
		}, true, Draft.IsEmbeddedAsPush ? null : CloseAsync));

	[RelayCommand]
	async Task DeleteAsync(
		Activity activity)
	{
		if (!await Navigator.ConfirmAsync(
			Texts.Question,
			Texts.Activities_Delete_Description,
			Texts.Question_Confirm_Delete,
			Texts.Question_Confirm_Keep,
			true))
			return;

		if (await activities.DeleteAsync(activity.Id).OrShowAlertWhenFailsAsync(Navigator, Texts.Activities_Delete_Failed) is null)
			return;

		SetCount(activity, null);
		await details.LoadAsync(details.Date);
	}
}
