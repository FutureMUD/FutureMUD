#nullable enable
using System.Globalization;

namespace MudSharp.NPC.AI;

/// <summary>One per-body assignment. A pending leg counts only after observing its destination.</summary>
internal sealed record NpcPatrolProgress(Guid Assignment, DateTime Deadline, string Route, long[] Waypoints,
	int Step, bool Crossing, long[] Roster, bool VolunteerInvited, string Result)
{
	internal bool Running => Result.Length == 0;
	internal bool Returned => Step == Waypoints.Length - 1;

	internal bool CanSwitchTo(long[] route) => Step < route.Length - 1 &&
		Waypoints.Take(Step + 1).SequenceEqual(route.Take(Step + 1));

	internal NpcPatrolProgress Reconcile(long? room, bool moving)
	{
		if (!Running || !Crossing || moving || !room.HasValue) return this;
		return this with { Crossing = false, Step = room == Waypoints[Step + 1] ? Step + 1 : Step };
	}

	internal XElement Save() => new("Patrol",
		new XAttribute("assignment", Assignment), new XAttribute("deadline", Deadline.ToString("O")),
		new XAttribute("route", Route), new XAttribute("step", Step), new XAttribute("crossing", Crossing),
		new XAttribute("invited", VolunteerInvited), new XElement("Result", Result),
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
		if (!AIControlledAI.ValidPatrolRoute(rooms, 0) || roster.Length == 0 || roster.Any(x => x <= 0) ||
		    roster.Distinct().Count() != roster.Length || step < 0 || step >= rooms.Length || result.Length > 180)
			return null;
		var crossing = step < rooms.Length - 1 && bool.TryParse((string?)data.Attribute("crossing"), out var crossingFlag) && crossingFlag;
		var invited = bool.TryParse((string?)data.Attribute("invited"), out var invitedFlag) && invitedFlag;
		return new NpcPatrolProgress(assignment, deadline.ToUniversalTime(), route, rooms, step, crossing, roster, invited, result);
	}

	private static long[] ReadIds(XElement? data, string tag, int limit) =>
		data?.Elements(tag).Take(limit + 1).Select(x => long.TryParse(x.Value, out var id) ? id : 0).ToArray() ?? [];
}
