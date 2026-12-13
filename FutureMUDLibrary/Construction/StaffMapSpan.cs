#nullable enable

namespace MudSharp.Construction;

/// <summary>Extra room-grid columns and rows applied only to map placement.</summary>
public readonly record struct StaffMapSpan(int ExtraColumns, int ExtraRows)
{
	public const int MaximumExtra = 2;
	public bool IsStretched => ExtraColumns != 0 || ExtraRows != 0;

	public bool IsStretchedIn(CardinalDirection direction) => IsStretched && IsValidFor(direction);

	public bool IsValidFor(CardinalDirection direction) =>
		direction is >= CardinalDirection.North and <= CardinalDirection.NorthWest &&
		ExtraColumns is >= 0 and <= MaximumExtra && ExtraRows is >= 0 and <= MaximumExtra &&
		(ExtraColumns == 0 || direction.Eastness() != direction.Westness()) &&
		(ExtraRows == 0 || direction.Northness() != direction.Southness());

	internal (int X, int Y) Destination((int X, int Y) origin, CardinalDirection direction)
	{
		var span = IsValidFor(direction) ? this : default;
		return (origin.X + (direction.Eastness() - direction.Westness()) * (1 + span.ExtraColumns),
			origin.Y + (direction.Southness() - direction.Northness()) * (1 + span.ExtraRows));
	}
}
