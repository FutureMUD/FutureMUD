#nullable enable annotations

using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Models;

namespace MudSharp.NPC.AI;

public class PathToLocationAI : PathingAIWithProgTargetsBase
{
	protected PathToLocationAI(ArtificialIntelligence ai, IFuturemud gameworld) : base(ai, gameworld)
	{
	}

	private PathToLocationAI()
	{

	}

	private PathToLocationAI(IFuturemud gameworld, string name) : base(gameworld, name, "PathToLocation")
	{
		PathingEnabledProg = Gameworld.AlwaysFalseProg;
		DatabaseInitialise();
	}

	protected override string SaveToXml()
	{
		return new XElement("Definition",
			new XElement("PathRoomProg", _pathRoomProgId),
			new XElement("SearchDistance", _distance),
			new XElement("PathingEnabledProg", PathingEnabledProg?.Id ?? 0L),
			new XElement("OnStartToPathProg", OnStartToPathProg?.Id ?? 0L),
			new XElement("TargetLocationProg", TargetLocationProg?.Id ?? 0L),
			new XElement("FallbackLocationProg", FallbackLocationProg?.Id ?? 0L),
			new XElement("WayPointsProg", WayPointsProg?.Id ?? 0L),
			new XElement("OpenDoors", OpenDoors),
			new XElement("UseKeys", UseKeys),
			new XElement("SmashLockedDoors", SmashLockedDoors),
			new XElement("CloseDoorsBehind", CloseDoorsBehind),
			new XElement("UseDoorguards", UseDoorguards),
			new XElement("MoveEvenIfObstructionInWay", MoveEvenIfObstructionInWay)
		).ToString();
	}

	public static void RegisterLoader()
	{
		RegisterAIType("PathToLocation", (ai, gameworld) => new PathToLocationAI(ai, gameworld));
		RegisterAIBuilderInformation("pathtolocation", (gameworld, name) => new PathToLocationAI(gameworld, name), new PathToLocationAI().HelpText);
	}

	private const uint DefaultDistance = 12;
	private const uint MaximumDistance = 50;
	private long _pathRoomProgId;
	private uint _distance = DefaultDistance;

	protected override void LoadFromXML(XElement root)
	{
		base.LoadFromXML(root);
		_distance = uint.TryParse(root.Element("SearchDistance")?.Value, out var distance) &&
		            distance is > 0 and <= MaximumDistance ? distance : DefaultDistance;
		// Retain a missing reference. A deleted room rule should never open up a route.
		_pathRoomProgId = long.TryParse(root.Element("PathRoomProg")?.Value ?? "0", out var id) ? id : -1;
	}

	protected override string TypeHelpText => $@"{base.TypeHelpText}
	#3distance <1-{MaximumDistance}>#0 - sets the search range in rooms (default {DefaultDistance})
	#3pathroom <prog>#0 - restricts planned travel to rooms approved by a Boolean prog taking a character and a location
	#3pathroom clear#0 - removes the room restriction";

	public override string Show(ICharacter actor)
	{
		var rule = _pathRoomProgId == 0 ? "Unrestricted".ColourValue() :
			Gameworld.FutureProgs.Get(_pathRoomProgId)?.MXPClickableFunctionName() ??
			$"Missing #{_pathRoomProgId.ToString("N0", actor)} (travel disabled)".ColourError();
		return base.Show(actor) + $"Search Distance: {_distance.ToString("N0", actor).ColourValue()}\nPath Room: {rule}\n";
	}

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		switch (command.PopForSwitch())
		{
			case "distance":
				if (!uint.TryParse(command.SafeRemainingArgument, out var distance) || distance is 0 or > MaximumDistance)
				{
					actor.OutputHandler.Send($"Specify a search range from {1.ToString("N0", actor).ColourValue()} to {MaximumDistance.ToString("N0", actor).ColourValue()} rooms.");
					return false;
				}

				_distance = distance;
				actor.OutputHandler.Send($"This AI will search up to {distance.ToString("N0", actor).ColourValue()} rooms away.");
				break;
			case "pathroom":
				if (command.SafeRemainingArgument.EqualTo("clear"))
				{
					_pathRoomProgId = 0;
					actor.OutputHandler.Send("This AI no longer restricts which rooms it considers when planning a path.");
					break;
				}

				var prog = new ProgLookupFromBuilderInput(Gameworld, actor, command.SafeRemainingArgument,
					ProgVariableTypes.Boolean, new[] { ProgVariableTypes.Character, ProgVariableTypes.Location }).LookupProg();
				if (prog is null) return false;
				_pathRoomProgId = prog.Id;
				actor.OutputHandler.Send($"This AI will only plan paths through rooms approved by {prog.MXPClickableFunctionName()}.");
				break;
			default:
				return base.BuildingCommand(actor, command.GetUndo());
		}

		Changed = true;
		return true;
	}

	protected override Func<IRoomExit, bool> GetSuitabilityFunction(ICharacter ch, bool requireSuccess = true)
		=> FilterExits(ch, requireSuccess, RoomFilter(ch));

	private Func<IRoomExit, bool> FilterExits(ICharacter ch, bool requireSuccess, Func<IRoom, bool>? permits)
	{
		var standard = base.GetSuitabilityFunction(ch, requireSuccess);
		return permits is null ? standard : exit => permits(exit.Destination) && standard(exit);
	}

	private Func<IRoom, bool>? RoomFilter(ICharacter ch)
	{
		if (_pathRoomProgId == 0) return null;
		var rule = Gameworld.FutureProgs.Get(_pathRoomProgId);
		if (rule is null || !string.IsNullOrEmpty(rule.CompileError) ||
		    !rule.MatchesParameters([ProgVariableTypes.Character, ProgVariableTypes.Location]))
			return _ => false;

		// A search may approach the same room along many exits. Cache only the
		// room decision for this search. Door and physical checks still run per exit.
		var permitted = new Dictionary<IRoom, bool>();
		return room =>
		{
			if (!permitted.TryGetValue(room, out var allowed))
			{
				permitted[room] = allowed = rule.ExecuteBool(false, ch, room);
			}

			return allowed;
		};
	}

	protected override (IRoom? Target, IEnumerable<IRoomExit>) GetPath(ICharacter ch)
	{
		var (target, exits, spatial) = SelectPath(ch);
		return (target, spatial?.TraversedExits ?? exits);
	}

	protected override (IRoom? Target, IReadOnlyList<IRoomExit> Exits, ISpatialPath? Spatial) SelectPath(ICharacter ch)
	{
		var primary = TargetLocationProg?.Execute<IRoom>(ch);
		if (primary is null || Equals(primary, ch.Location) && primary.RouteDefinition is null)
		{
			return (null, [], null);
		}

		var permits = RoomFilter(ch);
		var normal = FilterExits(ch, true, permits);
		var relaxed = MoveEvenIfObstructionInWay ? FilterExits(ch, false, permits) : null;

		ISpatialPath? SpatialRoute(IRoom room)
		{
			// Movement along a route within one room need not traverse an exit.
			if (permits is not null && !permits(room)) return null;

			bool TryRoute(Func<IRoomExit, bool> suitable, out ISpatialPath? route) =>
				TryFindSpatialPath(ch, room, _distance, suitable, out route) &&
				route is { Steps.Count: > 0 } && RequiresSpatialFollowing(route);

			return TryRoute(normal, out var path) || relaxed is not null && TryRoute(relaxed, out path)
				? path : null;
		}

		(IReadOnlyList<IRoomExit> Exits, ISpatialPath? Spatial) Route(IRoom room)
		{
			if (permits is not null && !permits(room)) return ([], null);
			if (room.RouteDefinition is null)
			{
				var path = ch.PathBetween(room, _distance, normal).ToList();
				if (path.Count == 0 && relaxed is not null)
				{
					path = ch.PathBetween(room, _distance, relaxed).ToList();
				}

				if (path.Count > 0) return (path, null);
			}

			return ([], SpatialRoute(room));
		}

		var (path, spatial) = Route(primary);
		if (path.Count > 0 || spatial is not null) return (primary, path, spatial);
		if (Equals(primary, ch.Location)) return (null, [], null);

		var fallback = FallbackLocationProg?.Execute<IRoom>(ch);
		if (fallback is not null)
		{
			if (Equals(fallback, ch.Location) && fallback.RouteDefinition is null) return (null, [], null);
			(path, spatial) = Route(fallback);
			if (path.Count > 0 || spatial is not null) return (fallback, path, spatial);
			if (Equals(fallback, ch.Location)) return (null, [], null);
		}

		if (WayPointsProg is null) return (null, [], null);
		var waypoints = WayPointsProg.ExecuteCollection<IRoom>(ch)
			.Where(x => x is not null && (permits is null || permits(x)))
			.Distinct()
			.ToList();
		if (waypoints.Any(x => Equals(x, ch.Location) && x.RouteDefinition is null)) return (null, [], null);
		path = ch.PathBetween(waypoints.Where(x => x.RouteDefinition is null), _distance, normal).ToList();
		var ordinaryTarget = path.LastOrDefault()?.Destination;
		// A shortcut through a route room may lead to the same ordinary waypoint.
		var best = waypoints
			.Select(SpatialRoute)
			.Where(x => x is not null)
			.MinBy(x => x!.RoomEquivalentCost);
		if (ordinaryTarget is not null && (best is null || path.Count <= best.RoomEquivalentCost))
		{
			return (ordinaryTarget, path, null);
		}

		return (best?.Destination.Room, [], best);
	}
}
