#nullable enable

using MudSharp.Combat.Moves;
using MudSharp.Effects.Concrete;
using MudSharp.Movement;
using MudSharp.Vehicles;

namespace MudSharp.Combat;

internal static class ClinchCombat
{
	internal const string TargetLost = "Your clinch target is no longer within reach.";
	internal static CombatStrategyMode StanceAfterClinch(ICharacter actor) =>
		actor.CombatSettings.PreferredMeleeMode == CombatStrategyMode.FullDefense
			? CombatStrategyMode.FullDefense
			: CombatStrategyMode.StandardMelee;

	internal static bool HasClinch(ICharacter actor, ICharacter target) =>
		actor.EffectsOfType<ClinchEffect>().Any(x => ReferenceEquals(x.Target, target)) ||
		target.EffectsOfType<ClinchEffect>().Any(x => ReferenceEquals(x.Target, actor));

	internal static bool TargetIsPresent(ICharacter actor, ICharacter target, ICombat? combat) =>
		combat is not null && ReferenceEquals(actor.Combat, combat) && ReferenceEquals(target.Combat, combat) &&
		!target.State.HasFlag(CharacterState.Dead) && actor.ColocatedWith(target) && actor.RoomLayer == target.RoomLayer &&
		combat.Combatants.Any(x => ReferenceEquals(x, actor)) && combat.Combatants.Any(x => ReferenceEquals(x, target));

	internal static bool CanReachToStart(ICharacter actor, ICharacter target, ICombat? combat) =>
		TargetIsPresent(actor, target, combat) && ReferenceEquals(actor.CombatTarget, target) && actor.MeleeRange;

	internal static string? WhyCannotStart(ICharacter actor, ICharacter target)
	{
		if (!CanReachToStart(actor, target, actor.Combat)) return TargetLost;
		if (!actor.PositionState.Upright) return "You must stand up before you can start a clinch.";
		if (HasClinch(actor, target)) return "You are already in a clinch with that opponent.";
		if (actor.EffectsOfType<ClinchEffect>().Any()) return "You must break your current clinch first.";
		if (actor.EffectsOfType<ClinchCooldown>().Any()) return "You need a moment before you can clinch again.";
		if (!StartClinchMove.CanClinchWhileMounted(actor, target)) return "You cannot reach your opponent to clinch while mounted.";
		if (!VehicleCombatService.Instance.CanCrossVehicleBoundary(actor, target, false, false, out var reason)) return reason;
		return actor.CanSpendStamina(StartClinchMove.MoveStaminaCost(actor)) ? null : "You are too exhausted to start a clinch.";
	}

	internal static string? WhyCannotBreak(ICharacter actor, ICharacter target)
	{
		if (!TargetIsPresent(actor, target, actor.Combat)) return TargetLost;
		if (!HasClinch(actor, target)) return "You are no longer in that clinch.";
		var canMove = actor.CanMove(CanMoveFlags.IgnoreCancellableActionBlockers);
		if (!canMove) return $"You cannot break the clinch. {canMove.ErrorMessage}";
		return actor.CanSpendStamina(BreakClinchMove.MoveStaminaCost(actor)) ? null : "You are too exhausted to break the clinch.";
	}
}
