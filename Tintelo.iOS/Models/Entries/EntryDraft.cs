using Tintelo.iOS.Models.Journal;

namespace Tintelo.iOS.Models.Entries;

public class EntryDraft(
	DateOnly date,
	Entry? existing = null)
{
	public Entry? Existing { get; } = existing;

	public DateOnly Date { get; } = date;

	public Mood? Mood { get; set; } = existing?.Mood;

	public Dictionary<Guid, int> ActivityCounts { get; } = existing?.Activities.ToDictionary(item => item.Activity.Id, item => item.Count) ?? [];

	public string Journal { get; set; } = existing?.Journal ?? string.Empty;


	public bool HasChanges =>
		Mood != Existing?.Mood
		|| Journal != (Existing?.Journal ?? string.Empty)
		|| ActivityCounts.Count != (Existing?.Activities.Count ?? 0)
		|| Existing?.Activities.Any(item => ActivityCounts.GetValueOrDefault(item.Activity.Id) != item.Count) is true;
}