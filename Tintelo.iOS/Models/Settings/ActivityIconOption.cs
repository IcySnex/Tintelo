using SkeleKit;
using Tintelo.iOS.Models.Journal;

namespace Tintelo.iOS.Models.Settings;

public record ActivityIconOption(
	ActivityIcon? Icon,
	Color Color,
	bool IsSelected);
