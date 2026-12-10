#nullable enable

using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Effects.Concrete;
using MudSharp.NPC.AI;
using MudSharp.Vehicles;

namespace MudSharp.Combat;

internal static class RescueCombat
{
	internal const string FightEnded = "That fight has ended.";
	internal const string NoAttacker = "There is no nearby melee attacker to draw away.";

	internal static bool IsStanding(ICharacter rescuer) =>
		rescuer.PositionState.CompareTo(PositionStanding.Instance) == PositionHeightComparison.Equivalent;

	internal static string? WhyCannotReachAlly(ICharacter rescuer, ICharacter ally, ICombat? fight,
		bool allowHostileCombatMerge = false)
	{
		if (ReferenceEquals(rescuer, ally)) return "You cannot rescue yourself.";
		if (rescuer.State.IsDead() || !CharacterState.Able.HasFlag(rescuer.State)) return "You cannot act to rescue them.";
		if (ReferenceEquals(rescuer.CombatTarget, ally)) return "You are attacking that person.";
		if (!rescuer.ColocatedWith(ally)) return "The person you are trying to rescue is out of reach.";
		if (fight is null || ally.State.IsDead() || !ReferenceEquals(ally.Combat, fight) ||
		    !fight.Combatants.Any(x => ReferenceEquals(x, ally)))
		{
			return "That person is no longer in that fight.";
		}

		if (rescuer.Combat is { } ownFight && !ReferenceEquals(ownFight, fight) &&
		    (!allowHostileCombatMerge || ownFight.Friendly || fight.Friendly))
		{
			return "You must leave your own fight before you can rescue them.";
		}

		return null;
	}

	internal static bool IsAttackingAlly(ICharacter rescuer, ICharacter ally, ICharacter attacker, ICombat fight) =>
		!ReferenceEquals(attacker, rescuer) && !ReferenceEquals(attacker, ally) &&
		ReferenceEquals(attacker.Combat, fight) && ReferenceEquals(attacker.CombatTarget, ally) && attacker.MeleeRange &&
		!attacker.State.IsDead() && attacker.ColocatedWith(ally) && attacker.ColocatedWith(rescuer) &&
		VehicleCombatService.Instance.CanCrossVehicleBoundary(rescuer, attacker, false, false, out _);

	internal static IEnumerable<ICharacter> Attackers(ICharacter rescuer, ICharacter ally, ICombat fight) =>
		fight.Combatants.OfType<ICharacter>().ToArray().Where(x => IsAttackingAlly(rescuer, ally, x, fight));

	internal static string? WhyCannotContinue(ICharacter rescuer, Rescue attempt)
	{
		var fight = attempt.Fight;
		if (fight is null || !ReferenceEquals(rescuer.Combat, fight) ||
		    !fight.Combatants.Any(x => ReferenceEquals(x, rescuer))) return FightEnded;
		if (attempt.Guard is { } guard &&
		    (!rescuer.EffectsOfType<IGuardCharacterEffect>().Contains(guard) ||
		     !guard.Targets.Contains(attempt.RescueTarget) || !guard.Applies())) return FightEnded;
		return WhyCannotReachAlly(rescuer, attempt.RescueTarget, fight) ??
		       (IsStanding(rescuer) ? null : "You need to be standing to rescue someone.");
	}

	internal static string? TryBegin(ICharacter rescuer, ICharacter ally, bool manual, bool allowHostileCombatMerge = false)
	{
		var fight = ally.Combat;
		if (WhyCannotReachAlly(rescuer, ally, fight, allowHostileCombatMerge) is { } reason) return reason;
		var prior = rescuer.EffectsOfType<Rescue>().FirstOrDefault();
		if (prior is not null && ReferenceEquals(prior.RescueTarget, ally) && (prior.IsManual || !manual))
		{
			return "You are already trying to rescue that person.";
		}

		var attacker = Attackers(rescuer, ally, fight!)
			.Where(x => ReferenceEquals(rescuer.Combat, fight) || rescuer.CanEngage(x))
			.GetRandomElement();
		if (!CommandExecutionScope.TryContinue(rescuer)) return FightEnded;
		if (WhyCannotReachAlly(rescuer, ally, fight, allowHostileCombatMerge) is { } changed) return changed;
		if (attacker is null || !IsAttackingAlly(rescuer, ally, attacker, fight!)) return NoAttacker;
		if (rescuer.Combat is null)
		{
			// Join first so assisting a sparring participant does not turn the spar into a hostile fight.
			fight!.JoinCombat(rescuer);
			if (!CommandExecutionScope.TryContinue(rescuer) || !ReferenceEquals(rescuer.Combat, fight)) return FightEnded;
			if (WhyCannotReachAlly(rescuer, ally, fight) is { } joined) return joined;
			if (!IsAttackingAlly(rescuer, ally, attacker, fight)) return NoAttacker;
			if (!ReferenceEquals(rescuer.CombatTarget, attacker) && !rescuer.Engage(attacker)) return NoAttacker;
		}
		else if (!ReferenceEquals(rescuer.Combat, fight))
		{
			// RescuerAI can come to a friend's aid from another hostile fight in the same space.
			if (!rescuer.Engage(attacker)) return NoAttacker;
			fight = ally.Combat;
		}

		if (!CommandExecutionScope.TryContinue(rescuer) || !ReferenceEquals(rescuer.Combat, fight)) return FightEnded;
		if (WhyCannotReachAlly(rescuer, ally, fight) is { } finalReason) return finalReason;
		if (!Attackers(rescuer, ally, fight!).Any()) return NoAttacker;
		if (rescuer.EffectsOfType<Rescue>().FirstOrDefault() is { } current) current.Stop();
		rescuer.AddEffect(new Rescue(rescuer, ally, manual));
		return null;
	}
}
