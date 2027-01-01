using Tintelo.iOS.Models.Config;
using Tintelo.iOS.Models.Journal;

namespace Tintelo.iOS.Models.Entries;

public class EntryDraft
{
	readonly EntryStep[] steps;
	readonly EntryStep[] requiredSteps;

	public EntryDraft(
		DateOnly date,
		Entry? existing,
		AppEntriesConfig config,
		bool isEmbeddedAsPush)
	{
		Date = date;
		Existing = existing;
		IsEmbeddedAsPush = isEmbeddedAsPush;
 
		Mood = existing?.Mood;
		ActivityCounts = existing?.Activities.ToDictionary(item => item.Activity.Id, item => item.Count) ?? [];
		Journal = existing?.Journal ?? string.Empty;

		steps = [.. AppEntriesConfig.StepOrder.Where(step => config.IsEnabled(step) || HasValue(step))];
		requiredSteps = [.. steps.Where(step => config.IsRequired(step) && (existing is null || HasValue(step)))];
	}


	public event Action? Changed;


	public DateOnly Date { get; }

	public Entry? Existing { get; set; }

	public bool IsEmbeddedAsPush { get; }

	
	public Mood? Mood { get; set; }

	public Dictionary<Guid, int> ActivityCounts { get; }

	public string Journal { get; set; }


	public EntryStep FirstStep => steps[0];
	
	public bool HasChanges() =>
		Mood != Existing?.Mood
			|| Journal != (Existing?.Journal ?? string.Empty)
			|| ActivityCounts.Count != (Existing?.Activities.Count ?? 0)
			|| Existing?.Activities.Any(item => ActivityCounts.GetValueOrDefault(item.Activity.Id) != item.Count) is true;

	
	public EntryStep? GetNextStep(
		EntryStep step) =>
		step == steps[^1] ? null : steps[Array.IndexOf(steps, step) + 1];

	public bool IsRequired(
		EntryStep step) =>
		requiredSteps.Contains(step);

	public bool HasValue(
		EntryStep step) => step switch
	{
		EntryStep.Mood => Mood is not null,
		EntryStep.Activities => ActivityCounts.Count != 0,
		EntryStep.Journal => !string.IsNullOrWhiteSpace(Journal),
		_ => throw new ArgumentOutOfRangeException(nameof(step))
	};

	public bool CanContinue(
		EntryStep step) =>
		!IsRequired(step) || HasValue(step);


	public void OnChanged() =>
		Changed?.Invoke();
}
