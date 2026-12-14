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
	internal long DiscretionaryMuster { get; private set; }
	internal int RecruitLimit { get; private set; }
	internal bool DiscretionaryPatrol => DiscretionaryMuster > 0;
	internal long PatrolMuster => DiscretionaryPatrol ? DiscretionaryMuster : CircuitMuster;
	private long CircuitMuster => _patrolRoutes.Values.FirstOrDefault()?[0] ?? 0;
	internal bool PatrolConfigured => PatrolSetupProblem is null;
	internal string? PatrolSetupProblem
	{
		get
		{
			if (PatrolAssignment == Guid.Empty) return "Choose a standing order or a single assignment with ai set patrol.";
			if (PatrolRoster.Count == 0) return "Add a recruit with ai set patrol roster add <NPC character ID>.";
			if (DiscretionaryPatrol)
			{
				if (!AllowedRoomIds.Contains(DiscretionaryMuster))
					return "Include the rally point in the permitted area or choose another with ai set patrol discretionary.";
				if (RecruitLimit is < 1 or > PatrolRosterLimit)
					return $"Choose a maximum of 1 to {PatrolRosterLimit} recruits with ai set patrol discretionary.";
				return null;
			}

			if (_patrolRoutes.Count == 0) return "Add a circuit with ai set patrol route add <name> <room IDs>.";
			return _patrolRoutes.Values.All(route => route.All(AllowedRoomIds.Contains))
				? null : "Every room on the circuit must be in the permitted area.";
		}
	}

	private XElement SavePatrol() => new("Patrol",
		new XAttribute("assignment", PatrolAssignment),
		new XAttribute("minutes", PatrolMinutes),
		DiscretionaryPatrol ? new XElement("Discretionary", new XAttribute("muster", DiscretionaryMuster),
			new XAttribute("limit", RecruitLimit)) : null,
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
		if (data.Element("Discretionary") is { } settings)
		{
			if (!long.TryParse((string?)settings.Attribute("muster"), out var muster) || muster <= 0 ||
			    !int.TryParse((string?)settings.Attribute("limit"), out var limit) || limit is < 1 or > PatrolRosterLimit)
				return;
			DiscretionaryMuster = muster;
			RecruitLimit = limit;
		}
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
			if (PatrolRouteName(name) && ValidPatrolRoute(rooms, CircuitMuster)) _patrolRoutes.TryAdd(name, rooms);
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
			case "discretionary":
				var room = command.PopSpeech();
				var muster = room.EqualTo("here") ? actor.Location?.Id ?? 0 :
					long.TryParse(room, NumberStyles.None, CultureInfo.InvariantCulture, out var id) ? id : 0;
				if (muster <= 0 || !AllowedRoomIds.Contains(muster))
					return Error(actor, "Choose a rally point in the permitted area. Use ai set area add here first.");
				if (!int.TryParse(command.PopSpeech(), out var limit) || limit is < 1 or > PatrolRosterLimit ||
				    !int.TryParse(command.PopSpeech(), out var duration) || duration is < 5 or > 120 ||
				    command.SafeRemainingArgument.Length is 0 or > 240)
					return Error(actor, "Use patrol discretionary <here|room id> <1-6 recruits> <5-120 minutes per outing> <standing order up to 240 characters>.");
				DiscretionaryMuster = muster;
				RecruitLimit = limit;
				PatrolObjective = command.SafeRemainingArgument;
				PatrolMinutes = duration;
				PatrolAssignment = Guid.NewGuid();
				break;
			case "assignment":
				if (!int.TryParse(command.PopSpeech(), NumberStyles.None, CultureInfo.InvariantCulture, out var minutes) ||
				    minutes is < 5 or > 120 || command.SafeRemainingArgument.Length is 0 or > 240)
					return Error(actor, "Use patrol assignment <5–120 minutes> <objective up to 240 characters>.");
				PatrolObjective = command.SafeRemainingArgument;
				PatrolAssignment = Guid.NewGuid();
				PatrolMinutes = minutes;
				DiscretionaryMuster = 0;
				RecruitLimit = 0;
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
				if (DiscretionaryPatrol)
					return Error(actor, "This leader chooses each passage. Switch to patrol assignment before editing prescribed routes.");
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
				if (!ValidPatrolRoute(rooms, CircuitMuster) || rooms.Any(x => !AllowedRoomIds.Contains(x)))
					return Error(actor, "All routes must share a muster room, return to it, and use 3–12 allowed room IDs in travel order.");
				if (_patrolRoutes.Count >= PatrolRouteLimit && !_patrolRoutes.ContainsKey(name))
					return Error(actor, "A patrol supports up to four routes.");
				_patrolRoutes[name] = rooms;
				break;
			default:
				return Error(actor, "Use patrol discretionary for repeatable orders, patrol assignment for one circuit or patrol roster to choose eligible NPCs. See ai agent help patrol.");
		}

		return ChangedSetting(actor, "Patrol order", PatrolSetupProblem is { } problem
			? $"{"saved".ColourValue()}. {problem.ColourCommand()}"
			: $"{"configured".ColourValue()}. Check the grants with {"ai agent check".ColourCommand()} and muster with {"ai agent simulate <leader> <event>".ColourCommand()}", true);
	}

	private void ShowPatrol(StringBuilder sb, IPerceiver viewer)
	{
		if (PatrolAssignment == Guid.Empty && _patrolRoutes.Count == 0 && _patrolRoster.Count == 0) return;
		sb.AppendLine();
		sb.AppendLine("Patrol".GetLineWithTitleInner(viewer, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine($"Mode: {(DiscretionaryPatrol ? "Standing order" : "One assigned circuit").ColourName()}");
		sb.AppendLine($"Order configured: {PatrolConfigured.ToColouredString()}");
		if (PatrolSetupProblem is { } problem) sb.AppendLine(problem.ColourError().Wrap(viewer.InnerLineFormatLength));
		sb.AppendLine(PatrolObjective.Wrap(viewer.InnerLineFormatLength).ColourValue());
		if (PatrolMuster > 0)
			sb.AppendLine($"Muster: {Gameworld.Rooms.Get(PatrolMuster)?.HowSeen(viewer) ?? "missing room".ColourError()} [#{PatrolMuster.ToStringN0Colour(viewer)}]");
		sb.AppendLine($"Time per outing: {TimeSpan.FromMinutes(PatrolMinutes).Describe(viewer).ColourValue()}");
		sb.AppendLine($"Recruits: {(DiscretionaryPatrol ? $"choose up to {RecruitLimit.ToStringN0Colour(viewer)}" : "all listed NPCs")}");
		foreach (var id in _patrolRoster.Order())
			sb.AppendLine($"  {Gameworld.NPCs.Get(id)?.HowSeen(viewer) ?? "not loaded".ColourError()} [#{id.ToStringN0Colour(viewer)}]");
		sb.AppendLine($"May invite one player: {_embodiedTools.Contains("patrol_invite").ToColouredString()}");
		if (!DiscretionaryPatrol)
			foreach (var route in _patrolRoutes)
				sb.AppendLine($"Route {route.Key.ColourName()}: {string.Join(" \u2192 ", route.Value.Select(x => x.ToStringN0Colour(viewer)))}");
	}
}
