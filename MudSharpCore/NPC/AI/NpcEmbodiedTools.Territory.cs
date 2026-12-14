#nullable enable
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	private bool IsWatching() => _npc.EffectsOfType<WatchMaster>().Any(x => x.WatchEffects.Count > 0);

	private static readonly (string Name, IPositionState State)[] Postures =
	[
		("stand", PositionStanding.Instance), ("sit", PositionSitting.Instance),
		("lie", PositionLyingDown.Instance), ("lounge", PositionLounging.Instance),
		("kneel", PositionKneeling.Instance), ("squat", PositionSquatting.Instance),
		("prone", PositionProne.Instance), ("prostrate", PositionProstrate.Instance),
		("sprawl", PositionSprawled.Instance), ("slump", PositionSlumped.Instance)
	];

	private string[] _postures = [];

	private bool CanPositionNow() => CanControlHere() && FreeToAct("position") && IndependentBody(_npc) &&
		_travelPosition != PositionFlying.Instance && ReferenceEquals(_travelPosition, _npc.PositionState);

	private void ObservePostures()
	{
		if (!Grants("position") || !CanPositionNow()) return;
		var valid = _npc.ValidPositions.ToHashSet();
		_postures = Postures.Where(x => valid.Contains(x.State) &&
				_npc.CanMovePosition(x.State, PositionModifier.None, null!))
			.Select(x => x.Name).ToArray();
	}

	private bool CanWatch(Target entry)
	{
		if (!CanControlHere() || _npc.Combat is not null || _npc.Movement is not null ||
		    !_npc.State.IsAble() || _npc.State.HasFlag(CharacterState.Stasis) ||
		    entry.Entity is not IRoomExit exit || !StillPerceivable(entry) ||
		    exit.Origin != _npc.Location || !_npc.CanSee(exit.Origin, exit) || !_ai.AllowedRoomIds.Contains(exit.Destination.Id) ||
		    exit.Exit.Door is { IsOpen: false } door && !door.CanSeeThrough(_npc.Body)) return false;

		// Watch stores a destination room, then resolves the exit back from that room.
		// Multiple exits to one destination cannot be represented as distinct watch targets.
		var matchingExits = _npc.Location!.ExitsFor(_npc)
			.Where(x => ReferenceEquals(x.Destination, exit.Destination)).ToArray();
		return matchingExits.Length == 1 && ReferenceEquals(matchingExits[0], exit) &&
			ReferenceEquals(_npc.Location.GetExitTo(exit.Destination, _npc), exit);
	}

	private object TerritoryView()
	{
		var watchEnabled = Grants("watch");
		var stopWatchingEnabled = Grants("stop_watching");
		var watched = watchEnabled || stopWatchingEnabled ? _npc.EffectsOfType<WatchMaster>()
			.SelectMany(x => x.WatchEffects)
			.Select(x => Bound(x.ExitDescription))
			.Distinct(StringComparer.OrdinalIgnoreCase).ToArray() : Array.Empty<string>();
		object[] watchTargets = watchEnabled
			? _targets.Values.Where(x => x.Kind == "exit" && CanWatch(x))
				.Select(x => (object)new { x.Handle, direction = Bound(x.Name) }).ToArray()
			: Array.Empty<object>();
		return new
		{
			position = Bound(_npc.PositionState.DefaultDescription()),
			position_target = _npc.PositionTarget is IGameItem item && _npc.CanSee(item) ? Bound(item.HowSeen(_npc, colour: false)) : null,
			postures = _postures,
			watching = watched,
			can_watch = watchTargets,
			can_stop_watching = stopWatchingEnabled && IsWatching()
		};
	}

	private NpcToolOutcome Position(Target entry, string posture)
	{
		if (!CanPositionNow()) return NpcToolOutcome.Refused("Position changes are unavailable right now.");
		var desired = Postures.FirstOrDefault(p => p.Name == posture).State;
		if (desired is null || !_npc.ValidPositions.Contains(desired))
			return NpcToolOutcome.Refused("Choose an offered posture that this body can use.");

		IPerceivable? landmark = entry.Entity switch
		{
			IRoom room when ReferenceEquals(room, _npc.Location) => null,
			IGameItem item when item.Location == _npc.Location && item.ContainedIn is null &&
				!_npc.Body.AllItems.Contains(item) && _npc.CanSee(item) && _npc.CanReachItem(item).Truth => item,
			_ => null
		};
		if (entry.Entity is IRoom roomTarget
				? !ReferenceEquals(roomTarget, _npc.Location)
				: landmark is null)
			return NpcToolOutcome.Refused("Choose the current room or a visible loose item as the landmark.");

		var modifier = PositionModifier.None;
		if (_npc.PositionState == desired && ReferenceEquals(_npc.PositionTarget, landmark) &&
		    (landmark is null || _npc.PositionModifier == modifier))
			return NpcToolOutcome.Refused($"You are already {desired.DefaultDescription()} in that spot. Nothing changed.");
		if (!_npc.CanMovePosition(desired, modifier, landmark!))
			return NpcToolOutcome.Refused(_npc.WhyCannotMovePosition(desired, modifier, landmark!) ?? "The native posture check refused that change.");

		if (!CanPositionNow() || !Grants("position") || !StillPerceivable(entry))
			return NpcToolOutcome.Refused("Your circumstances have changed.");
		_npc.MovePosition(desired, modifier, landmark, null, null);
		return _npc.PositionState == desired && ReferenceEquals(_npc.PositionTarget, landmark)
			? NpcToolOutcome.Success($"Now {desired.DefaultDescription()}{(landmark is IGameItem target ? $" by {target.HowSeen(_npc, colour: false)}" : string.Empty)}.")
			: NpcToolOutcome.Refused("The native position change was attempted but did not take effect.");
	}

	private NpcToolOutcome Watch(Target entry)
	{
		if (!CanWatch(entry) || entry.Entity is not IRoomExit exit)
			return NpcToolOutcome.Refused("That exit cannot currently be watched.");
		var master = _npc.EffectsOfType<WatchMaster>().FirstOrDefault();
		if (master?.SpiedRooms.Contains(exit.Destination) == true)
			return NpcToolOutcome.Success($"Already watching {exit.OutboundDirectionDescription}.");
		if (master is null)
		{
			master = new WatchMaster(_npc);
			_npc.AddEffect(master);
		}
		master.AddSpiedRoom(exit.Destination);
		return NpcToolOutcome.Success($"Watching {exit.OutboundDirectionDescription}.");
	}

	private NpcToolOutcome StopWatching()
	{
		var masters = _npc.EffectsOfType<WatchMaster>().ToArray();
		if (masters.Length == 0) return NpcToolOutcome.Refused("You are not watching any exits.");
		foreach (var master in masters) _npc.RemoveEffect(master, true);
		return NpcToolOutcome.Success("Stopped watching the exits.");
	}
}
