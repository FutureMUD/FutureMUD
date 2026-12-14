#nullable enable
using System.Globalization;

namespace MudSharp.NPC.AI;

/// <summary>A single outing on one body. Assignment identifies the order. Mission identifies a discretionary outing.
/// A submitted crossing counts only when the leader actually reaches its destination.</summary>
internal sealed record NpcPatrolProgress(Guid Assignment, DateTime Deadline, string Route, long[] Waypoints,
	int Step, bool Crossing, long[] Roster, bool VolunteerInvited, string Result)
{
	internal Guid Mission { get; init; }
	internal string Purpose { get; init; } = "";
	internal string ReturnWhen { get; init; } = "";
	internal string[] Passages { get; init; } = [];
	internal int EarlierLegs { get; init; }
	internal bool NeedsArrivalView { get; init; }
	internal bool Discretionary => Mission != Guid.Empty;
	internal bool Running => Result.Length == 0;
	internal bool Returned => Discretionary
		? Legs > 0 && Waypoints[Step] == Waypoints[0] && !Crossing
		: Step == Waypoints.Length - 1;
	internal int Legs => Step + EarlierLegs;

	internal static bool ValidStatement(string text) =>
		text.Trim().Length is > 0 and <= 140 && !text.Any(char.IsControl);

	internal static NpcPatrolProgress Begin(Guid assignment, DateTime deadline, long muster, long recruit,
		string purpose, string returnWhen) =>
		new(assignment, deadline, "free", [muster], 0, false, [recruit], false, "")
		{
			Mission = Guid.NewGuid(), Purpose = purpose.Trim(), ReturnWhen = returnWhen.Trim()
		};

	internal bool CanSwitchTo(long[] route) => !Discretionary && Step < route.Length - 1 &&
		Waypoints.Take(Step + 1).SequenceEqual(route.Take(Step + 1));

	// Store what the leader could perceive at each end, never a remote room lookup.
	// Identical bearings at different forks are not evidence about the same exit.
	private static string Label(string value, int maximum)
	{
		var plain = new string(value.RawText().Select(c => char.IsControl(c) ? ' ' : c).ToArray()).Trim();
		return plain.Length <= maximum ? plain : plain[..(char.IsHighSurrogate(plain[maximum - 1]) ? maximum - 1 : maximum)];
	}

	internal NpcPatrolProgress Depart(long destination, string passage, string? observedOrigin = null)
	{
		if (!Discretionary) return this with { Crossing = true };
		// Keep muster and a small observed trail. A full trail never prevents the party returning.
		var trim = Waypoints.Length == AIControlledAI.PatrolWaypointLimit;
		passage = Label(passage, 42);
		if (passage.Length == 0) passage = "passage";
		if (observedOrigin is not null && Label(observedOrigin, 54) is { Length: > 0 } start)
			passage += $" from {start}";
		return this with
		{
			Crossing = true,
			NeedsArrivalView = false,
			Waypoints = [Waypoints[0], .. Waypoints.Skip(trim ? 2 : 1), destination],
			Passages = [.. Passages.Skip(trim ? 1 : 0), passage],
			EarlierLegs = EarlierLegs + (trim ? 1 : 0),
			Step = Step - (trim ? 1 : 0)
		};
	}

	internal NpcPatrolProgress Reconcile(long? room, bool moving, string? observedArrival = null)
	{
		if (!Running || moving || !room.HasValue) return this;
		// OnMoved can run before the body has entered the destination. Count the
		// leg once, then let a fresh observation supply the perceived landmark.
		if (!Crossing) return ObserveArrival(room.Value, observedArrival);
		if (room == Waypoints[Step + 1])
		{
			var arrived = this with { Crossing = false, Step = Step + 1, NeedsArrivalView = Discretionary };
			return arrived.ObserveArrival(room.Value, observedArrival);
		}
		return CancelLeg();
	}

	private NpcPatrolProgress CancelLeg() => Crossing && Discretionary
		? this with { Crossing = false, Waypoints = Waypoints[..^1], Passages = Passages[..^1] }
		: this with { Crossing = false };

	internal NpcPatrolProgress Close(string account) => CancelLeg() with { Result = account };

	private NpcPatrolProgress ObserveArrival(long room, string? observation)
	{
		if (!NeedsArrivalView || room != Waypoints[Step] || observation is null ||
		    Label(observation, 54) is not { Length: > 0 } end) return this;
		return this with
		{
			NeedsArrivalView = false,
			Passages = [.. Passages[..^1], $"{Label(Passages[^1], 102)} to {end}"]
		};
	}

	internal XElement Save() => new("Patrol",
		new XAttribute("assignment", Assignment), new XAttribute("deadline", Deadline.ToString("O")),
		new XAttribute("route", Route), new XAttribute("step", Step), new XAttribute("crossing", Crossing),
		new XAttribute("invited", VolunteerInvited), new XElement("Result", Result),
		Discretionary ? new XElement("Outing", new XAttribute("id", Mission), new XAttribute("earlier", EarlierLegs),
			NeedsArrivalView ? new XAttribute("arrivalPending", true) : null,
			new XElement("Purpose", Purpose), new XElement("Return", ReturnWhen),
			Passages.Select(x => new XElement("Passage", x))) : null,
		new XElement("Waypoints", Waypoints.Select(x => new XElement("Room", x))),
		new XElement("Roster", Roster.Select(x => new XElement("Npc", x))));

	internal static NpcPatrolProgress? Load(XElement? data)
	{
		if (data is null || !Guid.TryParse((string?)data.Attribute("assignment"), out var assignment) ||
		    assignment == Guid.Empty ||
		    !DateTime.TryParse((string?)data.Attribute("deadline"), CultureInfo.InvariantCulture,
			    DateTimeStyles.RoundtripKind, out var deadline) ||
		    !int.TryParse((string?)data.Attribute("step"), out var step) ||
		    (string?)data.Attribute("route") is not { Length: > 0 and <= 24 } route)
			return null;
		var rooms = ReadIds(data.Element("Waypoints"), "Room", AIControlledAI.PatrolWaypointLimit);
		var roster = ReadIds(data.Element("Roster"), "Npc", AIControlledAI.PatrolRosterLimit);
		var result = data.Element("Result")?.Value ?? "";
		if (roster.Length == 0 || roster.Any(x => x <= 0) ||
		    roster.Distinct().Count() != roster.Length || step < 0 || step >= rooms.Length || result.Length > 180)
			return null;
		var crossing = step < rooms.Length - 1 && bool.TryParse((string?)data.Attribute("crossing"), out var crossingFlag) && crossingFlag;
		var invited = bool.TryParse((string?)data.Attribute("invited"), out var invitedFlag) && invitedFlag;
		var state = new NpcPatrolProgress(assignment, deadline.ToUniversalTime(), route, rooms, step, crossing, roster, invited, result);
		if (data.Element("Outing") is not { } outing)
			return AIControlledAI.ValidPatrolRoute(rooms, 0) ? state : null;
		var purpose = outing.Element("Purpose")?.Value ?? "";
		var condition = outing.Element("Return")?.Value ?? "";
		var passages = outing.Elements("Passage").Take(AIControlledAI.PatrolWaypointLimit).Select(x => x.Value).ToArray();
		if (!Guid.TryParse((string?)outing.Attribute("id"), out var mission) || mission == Guid.Empty ||
		    !int.TryParse((string?)outing.Attribute("earlier"), out var earlier) || earlier is < 0 or > 100000 ||
		    !ValidStatement(purpose) || !ValidStatement(condition) ||
		    rooms.Length > AIControlledAI.PatrolWaypointLimit || rooms.Any(x => x <= 0) ||
		    rooms.Length != step + (crossing ? 2 : 1) || passages.Length != rooms.Length - 1 ||
		    passages.Any(x => x.Length is < 1 or > 160 || x.Any(char.IsControl))) return null;
		return state with { Mission = mission, Purpose = purpose, ReturnWhen = condition, Passages = passages, EarlierLegs = earlier,
			NeedsArrivalView = step > 0 && !crossing && bool.TryParse((string?)outing.Attribute("arrivalPending"), out var pending) && pending };
	}

	private static long[] ReadIds(XElement? data, string tag, int limit) =>
		data?.Elements(tag).Take(limit + 1).Select(x => long.TryParse(x.Value, out var id) ? id : 0).ToArray() ?? [];
}
