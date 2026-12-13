#nullable enable
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems.Interfaces;
using MudSharp.Movement;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	private static IEnumerable<NpcCapability> TravelCapabilities()
	{
		yield return Native("pace", "movement",
			"Change pace for the indicated posture only if a change is needed. A slower pace takes longer to cross. Does not move you.",
			NpcToolEffect.World, (v, a) => v.SetPace(a.Target),
			targets: v => v._paces.Where(p => v.CanSetPace(p.Value)).Select(p => p.Key));

		foreach (var (tool, description) in LayerActions)
			yield return Native(tool, "movement", description, NpcToolEffect.World,
				(v, _) => v.ChangeLayer(tool), when: v => v.CanChangeLayer(tool));
	}

	private static readonly (string Name, string Description)[] LayerActions =
	[
		("fly", "Take flight here. Ascending to a higher layer is a separate action."),
		("land", "End flight here when low enough to land without a forced fall."),
		("swim", "Adopt a swimming posture in sufficiently deep water."),
		("ascend", "Swim or fly one layer higher within this room."),
		("descend", "Swim or fly one layer lower within this room."),
		("climb_up", "Try to climb to the next higher layer here. The climb can fail."),
		("climb_down", "Try to climb down one layer here. The climb can fail.")
	];

	private sealed record Pace(IMoveSpeed Speed, IMoveSpeed? Previous);
	private readonly Dictionary<string, Pace> _paces = new(StringComparer.Ordinal);
	private readonly IPositionState? _travelPosition;
	private bool TravelGranted => Grants("pace") || Grants("scan_layers") || LayerActions.Any(x => Grants(x.Name)) ||
	                                Grants("position") && _npc.Location.IsSwimmingLayer(_npc.RoomLayer);

	private bool CanScanLayers() => FreeToAct("quickscan", blocker: null) &&
		_npc.Location.Terrain(_npc).TerrainLayers.Any(x => x != _npc.RoomLayer);

	private NpcToolOutcome ScanLayers()
	{
		bool Current() => CanControlHere() && CanScanLayers() &&
			NpcAgentRuntime.MayUseEmbodiedTool(_npc, _ai, "scan_layers", _routine) &&
			CommandExecutionAuthority.IsCurrent(_npc, false);
		if (!Current()) return NpcToolOutcome.Refused("You cannot scan from here now.");
		var (_, people, items) = PerceptionModule.QuickScanHere(_npc);
		if (!Current()) return NpcToolOutcome.Refused("The view changed during your scan.");

		// Never add these sightings to the selectable targets or a ranged target list.
		var sightings = people.Where(x => ReferenceEquals(x.Location, _npc.Location) && x.RoomLayer != _npc.RoomLayer &&
				!x.State.IsInStatis() && (x.Movement is null || x.Movement.SeenBy(_npc)))
			.Select(x => $"{x.RoomLayer.DescribeEnum()}: {Bound(x.HowSeen(_npc, colour: false))}")
			.Concat(items.Where(x => ReferenceEquals(x.Location, _npc.Location) && x.RoomLayer != _npc.RoomLayer &&
					!x.Deleted && !x.Destroyed && x.Permits(ItemInteractionRestriction.RoomListing))
				.Select(x => $"{x.RoomLayer.DescribeEnum()}: {Bound(x.HowSeen(_npc, colour: false))}"))
			.Take(_routine ? 4 : 8)
			.ToArray();
		if (!Current()) return NpcToolOutcome.Refused("The view changed during your scan.");
		return NpcToolOutcome.Success(sightings.Length == 0
			? "You spotted nothing else on a quick scan. You may have missed something."
			: $"Other layers in this room (sample, outside reach): {string.Join("; ", sightings)}");
	}

	private void ObserveTravel()
	{
		if (!Grants("pace") || !FreeToAct("speed")) return;
		foreach (var speed in _npc.Speeds.OrderByDescending(x => x.Position == _travelPosition)
			         .ThenByDescending(x => x.Multiplier).Take(_routine ? 6 : 16))
		{
			var current = _npc.CurrentSpeeds.GetValueOrDefault(speed.Position);
			if (ReferenceEquals(speed, current)) continue;
			_paces.Add($"{_scope}-{++_nextHandle}", new Pace(speed, current));
		}
	}

	// Report only the actor's own sensations. Immersion alone says nothing
	// about whether this particular body can breathe in its surroundings.
	private static string? PerceivedBreathing(ICharacter actor)
	{
		var inWater = actor.Location?.IsSwimmingLayer(actor.RoomLayer) is true;
		if (!inWater && actor.HeldBreathTime <= TimeSpan.Zero) return null;
		if (!actor.NeedsToBreathe) return inWater ? "You do not need to breathe." : null;
		if (actor.CanBreathe)
			return actor.HeldBreathTime > TimeSpan.Zero ? "Catching your breath." : "Breathing normally.";
		return actor.HeldBreathPercentage switch
		{
			<= 0.0 => "You cannot breathe here and have run out of breath.",
			< 0.25 => "You cannot breathe here and are almost out of breath.",
			_ => "You cannot breathe here."
		};
	}

	private string? Flotation()
	{
		if (!_npc.Location.IsSwimmingLayer(_npc.RoomLayer) ||
		    !_npc.Location.Terrain(_npc).TerrainLayers.Any(x => x.IsLowerThan(_npc.RoomLayer))) return null;
		return _travelPosition == PositionSwimming.Instance
			? "Changing to a resting posture stops you swimming. Without support you may sink."
			: "You are not swimming. Without support you may sink.";
	}

	private object TravelView() => new
	{
		layer = _npc.RoomLayer.DescribeEnum(),
		water = _npc.Location.IsUnderwaterLayer(_npc.RoomLayer) ? "underwater" :
			_npc.Location.IsSwimmingLayer(_npc.RoomLayer) ? "at the surface" : null,
		flotation = Flotation(),
		recovery = _npc.AffectedBy<BlockLayerChange>() ? "You need a short rest before changing layers again." : null,
		scope = Grants("scan_layers") && CanScanLayers()
			? "Targets are on your layer. Check other layers before assuming someone has left." : null,
		posture = _travelPosition?.DefaultDescription(),
		current_pace = Grants("pace") && _travelPosition is not null && _npc.CurrentSpeeds.GetValueOrDefault(_travelPosition) is { } pace
			? Bound(pace.Name) : null,
		other_paces_slow_to_fast = _paces.Count == 0 ? null : _paces.Select(x => new
		{
			handle = x.Key, name = Bound(x.Value.Speed.Name),
			when = Bound(x.Value.Speed.Position.DescribeLocationMovementParticiple),
			change = x.Value.Previous is not { } current ? null :
				x.Value.Speed.Multiplier > current.Multiplier ? "slower" :
				x.Value.Speed.Multiplier < current.Multiplier ? "faster" : "same speed"
		}).ToArray()
	};

	private bool CanSetPace(Pace pace) => FreeToAct("speed") &&
		ReferenceEquals(_travelPosition, _npc.PositionState) &&
		_npc.Speeds.Any(x => ReferenceEquals(x, pace.Speed)) &&
		ReferenceEquals(_npc.CurrentSpeeds.GetValueOrDefault(pace.Speed.Position), pace.Previous);

	private NpcToolOutcome SetPace(string handle)
	{
		if (!_paces.TryGetValue(handle, out var choice) || !CanSetPace(choice) || !CanControlHere() ||
		    !NpcAgentRuntime.MayUseEmbodiedTool(_npc, _ai, "pace", _routine) ||
		    !CommandExecutionAuthority.IsCurrent(_npc, false))
			return NpcToolOutcome.Refused("That pace is no longer available.");
		MovementModule.SetPace(_npc, choice.Speed);
		return ReferenceEquals(_npc.CurrentSpeeds.GetValueOrDefault(choice.Speed.Position), choice.Speed)
			? NpcToolOutcome.Success($"Your pace when {choice.Speed.Position.DescribeLocationMovementParticiple} is now {Bound(choice.Speed.Name)}.")
			: NpcToolOutcome.Refused("The change of pace did not take effect.");
	}

	// Native movement and posture commands can redirect to a mount or
	// move an attached character. No solo tool authorises that second body.
	private static bool IndependentBody(ICharacter actor) =>
		actor.RidingMount is null && !actor.Riders.Any() &&
		!actor.CombinedEffectsOfType<IEffect>().Any(effect => effect is IDragParticipant or IGrappling or IBeingGrappled);

	private bool CanChangeLayer(string tool)
	{
		var command = tool switch { "climb_up" or "climb_down" => "climb", "descend" => "dive", _ => tool };
		if (!ReferenceEquals(_npc.PositionState, _travelPosition) || PatrolInProgress || _journey is not null ||
		    !FreeToAct(command, blocker: "movement") || !IndependentBody(_npc)) return false;

		// At a boundary the native layer verbs can fall through to a directional
		// move. Crossing rooms always requires a separately authorised exit handle.
		bool Higher() => _npc.Location.Terrain(_npc).TerrainLayers.Any(x => x.IsHigherThan(_npc.RoomLayer));
		bool Lower() => _npc.Location.Terrain(_npc).TerrainLayers.Any(x => x.IsLowerThan(_npc.RoomLayer));
		var flying = _travelPosition == PositionFlying.Instance;
		var swimming = _travelPosition == PositionSwimming.Instance;
		return tool switch
		{
			"fly" => !flying && _npc.CanFly().Truth,
			"land" => flying && !_npc.RoomLayer.IsHigherThan(RoomLayer.HighInTrees) && _npc.CanLand().Truth,
			"swim" => !flying && !swimming && PositionModule.DeepEnoughToSwim(_npc) &&
			          _npc.CanMovePosition(PositionSwimming.Instance, PositionModifier.None, null!),
			// IFly.CanAscend rolls the flight skill to price stamina. Only the
			// selected native ascent may make that check, never a scene refresh.
			"ascend" => Higher() && (flying || swimming && ((ISwim)_npc).CanAscend().Truth),
			"descend" => Lower() && (flying && ((IFly)_npc).CanDive().Truth || swimming && ((ISwim)_npc).CanDive().Truth),
			"climb_up" => !flying && Higher() && _npc.CanClimbUp().Truth,
			"climb_down" => !flying && _npc.RoomLayer.IsHigherThan(RoomLayer.GroundLevel) && Lower() && _npc.CanClimbDown().Truth,
			_ => false
		};
	}

	private NpcToolOutcome ChangeLayer(string tool)
	{
		if (!CanChangeLayer(tool) || !CanControlHere() || !NpcAgentRuntime.MayUseEmbodiedTool(_npc, _ai, tool, _routine) ||
		    !CommandExecutionAuthority.IsCurrent(_npc, false))
			return NpcToolOutcome.Refused("You cannot do that here now.");
		var before = _npc.RoomLayer;
		var swimming = _travelPosition == PositionSwimming.Instance;
		switch (tool)
		{
			case "fly": _npc.Fly(); break;
			case "land": _npc.Land(); break;
			case "swim": _npc.MovePosition(PositionSwimming.Instance, PositionModifier.None, null, null, null); break;
			case "ascend" when swimming: ((ISwim)_npc).Ascend(); break;
			case "ascend": ((IFly)_npc).Ascend(); break;
			case "descend" when swimming: ((ISwim)_npc).Dive(); break;
			case "descend": ((IFly)_npc).Dive(); break;
			case "climb_up": _npc.ClimbUp(); break;
			case "climb_down": _npc.ClimbDown(); break;
		}
		var changed = tool switch
		{
			"fly" => _npc.PositionState == PositionFlying.Instance,
			"land" => _npc.PositionState != PositionFlying.Instance,
			"swim" => _npc.PositionState == PositionSwimming.Instance,
			"ascend" or "climb_up" => _npc.RoomLayer.IsHigherThan(before),
			_ => _npc.RoomLayer.IsLowerThan(before)
		};
		var result = $"You are now {_npc.PositionState.DefaultDescription()} at {_npc.RoomLayer.DescribeEnum()}.";
		var outcome = changed ? NpcToolOutcome.Success(result) : NpcToolOutcome.Refused($"You did not make the intended change. {result}");
		// Even an unsuccessful native attempt can impose a recovery period.
		return outcome with { Recovery = _npc.EffectsOfType<BlockLayerChange>().FirstOrDefault() };
	}
}
