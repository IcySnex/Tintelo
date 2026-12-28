namespace Tintelo.iOS.Models.Journal;

public sealed record Entry(
	Guid Id,
	DateOnly Date,
	Mood? Mood,
	string? Journal,
	IReadOnlyList<(Activity Activity, int Count)> Activities,
	DateTime CreatedUtc,
	DateTime UpdatedUtc);
