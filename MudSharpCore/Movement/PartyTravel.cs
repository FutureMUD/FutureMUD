#nullable enable

using MudSharp.Body.Position.PositionStates;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Merits.Interfaces;

namespace MudSharp.Movement;

/// <summary>One leader's applicable values. Never consult ActiveCharacterMembers from a cost check.</summary>
internal sealed record PartyTravel(double Walking, double Climb, double Footing, double Warning)
{
	private static readonly PartyTravel Neutral = new(1, 0, 0, 0);

	private static PartyTravel Values(ICharacter leader)
	{
		var values = Neutral;
		foreach (var merit in leader.Merits.OfType<IPartyTravelMerit>()
			         .DistinctBy(x => x.Id)
			         .Where(x => x.Applies(leader)))
		{
			values = new PartyTravel(Math.Min(values.Walking, merit.WalkingMultiplier),
				Math.Max(values.Climb, merit.ClimbBonus), Math.Max(values.Footing, merit.FootingBonus),
				Math.Max(values.Warning, merit.WarningChance));
		}

		return values;
	}

	private static bool Capable(ICharacter actor) =>
		actor.State.HasFlag(CharacterState.Awake) && actor.State.IsAble() && !actor.State.HasFlag(CharacterState.Stasis) &&
		actor.Combat is null && actor.RidingMount is null && !actor.Riders.Any() &&
		!actor.AffectedBy<IDragParticipant>() && !actor.AffectedBy<AIFleeing>() &&
		!actor.AffectedBy<IImmwalkEffect>() && !actor.AffectedBy<CharacterHitch>() &&
		actor.Gameworld?.Vehicles?.Any(x => x.IsOccupant(actor)) != true;

	// Character.GetProximity gives party members a blanket Proximate band even on a long route.
	internal static bool Together(ICharacter leader, ICharacter member) =>
		leader.Location is not null && ReferenceEquals(leader.Location, member.Location) &&
		leader.RoomLayer == member.RoomLayer &&
		(leader.Location.RouteDefinition is null ||
		 RouteSpatialService.Instance.GetProximity(leader, member) <= Proximity.Immediate);

	private static bool WalkingOnFoot(ICharacter actor, IRoomExit? exit) =>
		(actor.PositionState?.TransitionOnMovement ?? actor.PositionState) is PositionStanding &&
		Capable(actor) && !ZeroGravityMovementHelper.IsZeroGravity(actor.Location, actor.RoomLayer, actor) &&
		(exit is null
			? !TerrainImmersionHelper.RequiresSwimming(actor)
			: !exit.IsClimbExit && !exit.IsFlyExit && !exit.IsFallExit &&
			  exit.MovementTransition(actor).TransitionType == RoomMovementTransition.GroundToGround);

	internal static Walk? Prepare(ICharacter initiator, IEnumerable<ICharacter> candidates, IRoomExit? exit)
	{
		var party = initiator.Party;
		if (party is null || !CharacterInstanceIdentityComparer.SamePhysicalInstance(initiator, party.Leader) ||
		    exit is not null && (exit.Origin is null || exit.Destination is null))
			return null;

		var values = Values(initiator);
		if (values.Walking == 1 && values.Warning == 0) return null;
		if (exit is not null && initiator.Gameworld?.SpellOwnedGates is { } gates &&
		    (gates.OwnsRoom(exit.Origin.Id) || gates.OwnsRoom(exit.Destination.Id))) return null;

		var walkers = new HashSet<ICharacter>(party.CharacterMembers, CharacterPhysicalInstanceEqualityComparer.Instance);
		walkers.IntersectWith(candidates);
		walkers.RemoveWhere(x => !Together(initiator, x) || !WalkingOnFoot(x, exit));
		return walkers.Count > 1 && walkers.Contains(initiator) ? new Walk(initiator, values, walkers) : null;
	}

	internal static CanMoveResponse CanMove(ICharacter actor, IRoomExit? exit, CanMoveFlags flags, double multiplier)
	{
		if (actor is MudSharp.Character.Character character && multiplier < 1)
			return character.CanMoveForTravel(exit, flags, multiplier);
		return exit is null ? actor.CanMove(flags) : actor.CanMove(exit, flags);
	}

	internal static Walk? Preview(ICharacter actor, IRoomExit? exit) =>
		actor.Party is { } party && actor.Movement is null
			? Prepare(actor, party.CharacterMembers.Where(x => x.Movement is null), exit)
			: null;

	internal sealed class Walk(ICharacter leader, PartyTravel values, HashSet<ICharacter> walkers)
	{
		internal double Multiplier(ICharacter actor) => walkers.Contains(actor) ? values.Walking : 1.0;

		internal bool Retain(IEnumerable<ICharacter> participants)
		{
			walkers.IntersectWith(participants);
			return walkers.Count > 1 && walkers.Contains(leader);
		}

		private Dictionary<Guid, bool>? _decisions;

		internal bool Warn(ICharacter actor, Guid trap, Func<double>? roll)
		{
			if (values.Warning <= 0 || !walkers.Contains(actor)) return false;
			_decisions ??= new Dictionary<Guid, bool>();
			if (_decisions.TryGetValue(trap, out var previous)) return previous;
			var success = (roll?.Invoke() ?? Random.Shared.NextDouble()) < values.Warning;
			_decisions.Add(trap, success);
			if (success)
			{
				foreach (var walker in walkers.ToArray())
				{
					walker.OutputHandler.Send(CharacterInstanceIdentityComparer.SamePhysicalInstance(leader, walker)
						? "You warn your companions in time to avoid a trap."
						: "Your guide warns you in time to avoid a trap.");
				}
			}
			return success;
		}
	}

	private static IParty? OuterParty(ICharacter actor)
	{
		var party = actor.Party;
		if (party?.Party is null) return party;
		var seen = new HashSet<IParty>(ReferenceEqualityComparer.Instance);
		while (party.Party is { } outer)
		{
			if (!seen.Add(party)) return null;
			party = outer;
		}
		return party;
	}

	private static bool InReach(ICharacter leader, ICharacter member) =>
		!CharacterInstanceIdentityComparer.SamePhysicalInstance(leader, member) &&
		Together(leader, member) && Capable(member) &&
		(leader.Location.RouteDefinition is not null || leader.InVicinity(member) ||
		 leader.GetProximity(member) <= Proximity.Immediate) &&
		leader.CanSee(member) && member.CanSee(leader);

	internal static PartyTravel Support(ICharacter actor)
	{
		var party = OuterParty(actor);
		if (party?.Leader is not { } leader) return Neutral;
		var values = Values(leader);
		if (values == Neutral || !Capable(leader) || !party.CharacterMembers.ContainsPhysicalInstance(leader)) return Neutral;
		var supported = CharacterInstanceIdentityComparer.SamePhysicalInstance(leader, actor)
			? party.CharacterMembers.Any(x => InReach(leader, x))
			: party.CharacterMembers.ContainsPhysicalInstance(actor) && InReach(leader, actor);
		return supported ? values : Neutral;
	}

	internal static CheckOutcome CheckFooting(ICheck check, ICharacter actor, Difficulty difficulty)
	{
		var bonus = Support(actor).Footing;
		return bonus > 0
			? check.Check(actor, difficulty, customParameters: [(CheckEvaluationContext.FlatBonusParameterName, bonus)])
			: check.Check(actor, difficulty);
	}

	internal static string Describe(ICharacter actor)
	{
		var party = OuterParty(actor);
		if (party?.Leader is not { } leader || !Together(leader, actor) ||
			!CharacterInstanceIdentityComparer.SamePhysicalInstance(leader, actor) && !actor.CanSee(leader))
			return "Travel assistance is unavailable. Stay with your guide.";
		if (!Capable(leader) || !Capable(actor))
			return "Travel assistance is unavailable while you or your guide cannot participate.";
		var values = Values(leader);
		if (values == Neutral) return "Your leader offers no travel assistance here.";

		var visible = party.CharacterMembers.Where(x => Together(leader, x) &&
			(CharacterInstanceIdentityComparer.SamePhysicalInstance(actor, x) || actor.CanSee(x))).ToArray();
		var walking = visible.Count(x => WalkingOnFoot(x, null) && x.Movement is null) >= 2 &&
			WalkingOnFoot(leader, null) && WalkingOnFoot(actor, null) && leader.Movement is null && actor.Movement is null;
		var close = CharacterInstanceIdentityComparer.SamePhysicalInstance(actor, leader)
			? visible.Any(x => InReach(leader, x)) : InReach(leader, actor);
		var step = walking
			? $"On your next shared walk: {values.Walking.ToString("P2", actor)} stamina cost, {values.Warning.ToString("P2", actor)} trap warning chance."
			: "Walking assistance requires the leader and a companion ready to walk together.";
		var help = close
			? $"Nearby assistance: climbing +{values.Climb.ToString("N2", actor)}, footing +{values.Footing.ToString("N2", actor)} points."
			: "Climbing and footing assistance requires mutual sight and immediate proximity.";
		return $"{step} {help}";
	}
}
