#nullable enable
using System.Globalization;

namespace MudSharp.NPC.AI;

public sealed partial class AIControlledAI
{
	internal const int PatrolRosterLimit = 6;
	internal const int PatrolRouteLimit = 4;
	internal const int PatrolWaypointLimit = 12;

	private readonly HashSet<long> _patrolRoster = [];
	private readonly Dictionary<string, long[]> _patrolRoutes = new(StringComparer.OrdinalIgnoreCase);
	internal IReadOnlySet<long> PatrolRoster => _patrolRoster;
	internal IReadOnlyDictionary<string, long[]> PatrolRoutes => _patrolRoutes;
	internal string PatrolObjective { get; private set; } = "";
	internal Guid PatrolAssignment { get; private set; }
	internal int PatrolMinutes { get; private set; }
	internal long PatrolMuster => _patrolRoutes.Values.FirstOrDefault()?[0] ?? 0;
	internal bool PatrolConfigured => PatrolAssignment != Guid.Empty && PatrolRoster.Count > 0 &&
		_patrolRoutes.Count > 0 && _patrolRoutes.Values.All(route => route.All(AllowedRoomIds.Contains));

	private XElement SavePatrol() => new("Patrol",
		new XAttribute("assignment", PatrolAssignment),
		new XAttribute("minutes", PatrolMinutes),
		new XElement("Objective", PatrolObjective),
		new XElement("Roster", PatrolRoster.Order().Select(x => new XElement("Npc", x))),
		_patrolRoutes.Select(x => new XElement("Route", new XAttribute("name", x.Key),
			x.Value.Select(id => new XElement("Room", id)))));

	private void LoadPatrol(XElement? data)
	{
		if (data is null ||
		    !Guid.TryParse((string?)data.Attribute("assignment"), out var assignment) ||
		    !int.TryParse((string?)data.Attribute("minutes"), out var minutes) || minutes is < 5 or > 120)
			return;
		var objective = data.Element("Objective")?.Value.Trim() ?? "";
		if (objective.Length is 0 or > 240) return;
		PatrolObjective = objective;
		PatrolAssignment = assignment;
		PatrolMinutes = minutes;
		foreach (var npc in data.Element("Roster")?.Elements("Npc").Take(PatrolRosterLimit) ?? [])
			if (long.TryParse(npc.Value, out var id) && id > 0) _patrolRoster.Add(id);
		foreach (var entry in data.Elements("Route").Take(PatrolRouteLimit))
		{
			var name = (string?)entry.Attribute("name") ?? "";
			var rooms = entry.Elements("Room").Take(PatrolWaypointLimit + 1)
				.Select(x => long.TryParse(x.Value, out var id) ? id : 0).ToArray();
			if (PatrolRouteName(name) && ValidPatrolRoute(rooms, PatrolMuster)) _patrolRoutes.TryAdd(name, rooms);
		}
	}

	internal static bool ValidPatrolRoute(long[] rooms, long muster) =>
		rooms.Length is >= 3 and <= PatrolWaypointLimit && rooms[0] == rooms[^1] &&
		(muster == 0 || rooms[0] == muster) && rooms.All(x => x > 0) &&
		!rooms.Zip(rooms.Skip(1)).Any(x => x.First == x.Second);

	private static bool PatrolRouteName(string name) => name.Length is >= 1 and <= 24 &&
		name.All(x => char.IsAsciiLetterOrDigit(x) || x is '-' or '_');

	private bool SetPatrol(ICharacter actor, StringStack command)
	{
		switch (command.PopSpeech().ToLowerInvariant())
		{
			case "assignment":
				if (!int.TryParse(command.PopSpeech(), NumberStyles.None, CultureInfo.InvariantCulture, out var minutes) ||
				    minutes is < 5 or > 120 || command.SafeRemainingArgument.Length is 0 or > 240)
					return Error(actor, "Use patrol assignment <5–120 minutes> <objective up to 240 characters>.");
				PatrolObjective = command.SafeRemainingArgument;
				PatrolAssignment = Guid.NewGuid();
				PatrolMinutes = minutes;
				break;
			case "roster":
				var rosterAction = command.PopSpeech().ToLowerInvariant();
				if (!long.TryParse(command.SafeRemainingArgument, out var npc) || npc <= 0 ||
				    rosterAction is not ("add" or "remove"))
					return Error(actor, "Use patrol roster add|remove <loaded NPC character id>.");
				if (rosterAction == "remove")
				{
					if (!_patrolRoster.Remove(npc)) return Error(actor, "That NPC is not on the roster.");
					break;
				}
				if (_patrolRoster.Count >= PatrolRosterLimit || Gameworld.NPCs.Get(npc) is not INPC { IsPrimaryInstance: true } ||
				    !_patrolRoster.Add(npc))
					return Error(actor, "Choose a loaded, primary NPC not already on the roster. The roster holds six.");
				break;
			case "route":
				var routeAction = command.PopSpeech().ToLowerInvariant();
				var name = command.PopSpeech().ToLowerInvariant();
				if (!PatrolRouteName(name) || routeAction is not ("add" or "remove"))
					return Error(actor, "Use patrol route add <name> <muster room id> <waypoint id> ... <muster room id> or patrol route remove <name>.");
				if (routeAction == "remove")
				{
					if (!_patrolRoutes.Remove(name)) return Error(actor, "There is no such patrol route.");
					break;
				}
				var rooms = command.SafeRemainingArgument.Split(' ', StringSplitOptions.RemoveEmptyEntries)
					.Take(PatrolWaypointLimit + 1).Select(x => long.TryParse(x, out var id) ? id : 0).ToArray();
				if (!ValidPatrolRoute(rooms, PatrolMuster) || rooms.Any(x => !AllowedRoomIds.Contains(x)))
					return Error(actor, "All routes must share a muster room, return to it, and use 3–12 allowed room IDs in travel order.");
				if (_patrolRoutes.Count >= PatrolRouteLimit && !_patrolRoutes.ContainsKey(name))
					return Error(actor, "A patrol supports up to four routes.");
				_patrolRoutes[name] = rooms;
				break;
			default:
				return Error(actor, "Use patrol assignment, patrol roster, or patrol route. See AI SHOW for the current assignment.");
		}

		return ChangedSetting(actor, "Patrol configuration", "updated".ColourValue());
	}

	private void ShowPatrol(StringBuilder sb)
	{
		if (PatrolAssignment == Guid.Empty && _patrolRoutes.Count == 0 && _patrolRoster.Count == 0) return;
		sb.AppendLine($"Patrol objective: {PatrolObjective.ColourValue()}");
		sb.AppendLine($"Patrol time limit: {PatrolMinutes.ToString().ColourValue()} minutes");
		sb.AppendLine($"Patrol NPC roster: {_patrolRoster.Order().Select(x => x.ToString()).ListToString()}");
		foreach (var route in _patrolRoutes)
			sb.AppendLine($"Patrol route {route.Key.ColourName()}: {string.Join(" → ", route.Value)}");
	}
}
