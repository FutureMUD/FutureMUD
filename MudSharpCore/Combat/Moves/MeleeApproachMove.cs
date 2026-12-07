#nullable enable

using MudSharp.Body;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Interfaces;
using MudSharp.GameItems.Interfaces;
using MudSharp.Movement;
using MudSharp.NPC.AI;
using MudSharp.Vehicles;

namespace MudSharp.Combat.Moves;

internal sealed class MeleeApproachSelection(ICharacter actor, ICharacter target)
{
	internal const string TargetLost = "Your target is no longer within reach.";
	internal const string FightEnded = "The fight ended before you could close to melee.";
	private readonly ICombat? _combat = actor.Combat;
	private readonly IBody _actorBody = actor.Body;
	private readonly IBody _targetBody = target.Body;
	private readonly Conveyance _actorConveyance = Conveyance.Capture(actor);
	private readonly Conveyance _targetConveyance = Conveyance.Capture(target);
	internal ICharacter Target { get; } = target;

	private readonly record struct Conveyance(ICharacter? Mount, IVehicle? Vehicle, ICharacter? Controller, bool PrimaryRider)
	{
		internal bool Matches(Conveyance other) => ReferenceEquals(Mount, other.Mount) &&
			ReferenceEquals(Vehicle, other.Vehicle) && ReferenceEquals(Controller, other.Controller) &&
			PrimaryRider == other.PrimaryRider;

		internal static Conveyance Capture(ICharacter character)
		{
			var mount = character.RidingMount;
			var vehicle = VehicleCombatService.Instance.VehicleFor(character);
			return new Conveyance(mount, vehicle, vehicle?.Controller, mount?.IsPrimaryRider(character) == true);
		}
	}

	internal string? WhyCannotContinue(ICharacter assailant, ICombat? combat)
	{
		if (combat is null || assailant.Combat is null) return FightEnded;
		if (!ReferenceEquals(combat, _combat) || !ReferenceEquals(assailant.Combat, combat))
			return "Your fight changed before you could close to melee.";
		if (!ReferenceEquals(assailant.Body, _actorBody) || !assailant.State.IsAble())
			return "You can no longer move into melee.";
		if (!ReferenceEquals(Target.Body, _targetBody) || !ReferenceEquals(Target.Combat, combat) || Target.State.IsDead() ||
		    !combat.Combatants.Any(x => ReferenceEquals(x, Target)) || !combat.Combatants.Any(x => ReferenceEquals(x, assailant)))
			return TargetLost;
		if (!VehicleCombatService.Instance.CanCrossVehicleBoundary(assailant, Target, false, false, out var boundaryReason))
			return boundaryReason;
		if (assailant.Location is null || !RouteCombatMovementUtilities.ArePhysicallyImmediate(assailant, Target))
			return TargetLost;
		if (!_actorConveyance.Matches(Conveyance.Capture(assailant)))
			return "Your mount or vehicle control has changed since you chose to close to melee.";
		if (!_targetConveyance.Matches(Conveyance.Capture(Target))) return TargetLost;
		if (_actorConveyance.Mount is { State: var mountState } && !mountState.IsAble())
			return "Your mount can no longer close to melee.";
		if (_actorConveyance.Vehicle is { } vehicle && !vehicle.IsOccupant(Target) &&
		    MountedCombatService.Instance.ResolveContext(assailant)?.Vehicle != vehicle)
			return "You must control an operational vehicle to close with an opponent outside it.";
		return WhyCannotMoveNow(assailant);
	}

	internal bool ParticipantsCanExchangeFire(ICharacter assailant) =>
		_combat is not null && ReferenceEquals(assailant.Combat, _combat) && ReferenceEquals(Target.Combat, _combat) &&
		ReferenceEquals(assailant.Body, _actorBody) && ReferenceEquals(Target.Body, _targetBody) &&
		assailant.State.IsAble() && Target.State.IsAble() &&
		_combat.Combatants.Any(x => ReferenceEquals(x, assailant)) && _combat.Combatants.Any(x => ReferenceEquals(x, Target));

	internal string? WhyCannotBegin(ICharacter assailant, double staminaCost, bool charging)
	{
		if (WhyCannotContinue(assailant, assailant.Combat) is { } invalid) return invalid;
		if (assailant.MeleeRange) return "You are already in melee.";
		if (WhyCannotMove(assailant) is { } blocked) return blocked;
		return assailant.CanSpendStamina(staminaCost) ? null : charging
			? "You lack the stamina to charge into melee right now."
			: "You lack the stamina to engage in melee right now.";
	}

	private string? WhyCannotMove(ICharacter assailant)
	{
		var mount = _actorConveyance.Mount;
		if (_actorConveyance.Vehicle is not null) return null;
		if (mount is not null && !_actorConveyance.PrimaryRider)
			return "You must be the primary rider to close to melee on this mount.";
		var movement = (mount ?? assailant).CanMove(CanMoveFlags.IgnoreCancellableActionBlockers);
		return movement?.Result == true ? null : movement?.ErrorMessage ?? "You cannot move into melee right now.";
	}

	private string? WhyCannotMoveNow(ICharacter assailant)
	{
		if (assailant.Movement is not null || _actorConveyance.Mount?.Movement is not null)
			return "You must stop moving before you can close to melee.";
		if (assailant.CombinedEffectsOfType<IBeingGrappled>().Any())
			return "You must break free of the grapple before you can close to melee.";
		return _actorConveyance.Vehicle?.MovementState?.MovementStatus == VehicleMovementStatus.Moving
			? "You must wait for the vehicle to stop before you can close to melee." : null;
	}
}

public abstract class MeleeApproachMove : CombatMoveBase
{
	private MeleeApproachSelection? _automaticSelection;
	private bool _reportedBlocker;
	internal MeleeApproachSelection? Selection { get; init; }
	protected ICharacter? ApproachTarget => Selection?.Target ?? base.CharacterTargets.FirstOrDefault();
	public override IEnumerable<ICharacter> CharacterTargets => ApproachTarget is { } target ? [target] : [];
	public override IPerceiver PrimaryTarget
	{
		get => ApproachTarget ?? base.PrimaryTarget;
		set => base.PrimaryTarget = value;
	}

	private MeleeApproachSelection? GetSelection() => Selection ??
		(_automaticSelection ??= ApproachTarget is { } target ? new MeleeApproachSelection(Assailant, target) : null);

	internal override bool CanResolveInCombat(ICombat combat)
	{
		if (!ValidateApproach(combat)) return false;
		if (!Assailant.MeleeRange) return true;
		RefuseApproach("You are already in melee.");
		return false;
	}

	protected bool TryBeginApproach(out ICharacter target)
	{
		target = null!;
		if (!CanContinueCommand()) return false;
		target = ApproachTarget!;
		if (!CanResolveInCombat(Assailant.Combat)) return false;
		if (GetSelection()!.WhyCannotBegin(Assailant, StaminaCost, this is ChargeToMeleeMove) is { } blocked)
		{
			RefuseApproach(blocked);
			return false;
		}
		return ApproachIsCurrent(target);
	}

	protected bool ApproachIsCurrent(ICharacter target) =>
		CanContinueCommand() && ReferenceEquals(target, ApproachTarget) && ValidateApproach(Assailant.Combat);

	private bool ValidateApproach(ICombat? combat)
	{
		var selection = GetSelection();
		if (selection is null || (Selection is null && !ReferenceEquals(Assailant.CombatTarget, selection.Target))) return false;
		var blocker = selection.WhyCannotContinue(Assailant, combat);
		if (blocker is null) return true;
		RefuseApproach(blocker);
		return false;
	}

	protected bool TryEnterMeleeRange(ICharacter target)
	{
		if (!ApproachIsCurrent(target)) return false;
		var combat = Assailant.Combat;
		var previous = Assailant.CombatTarget;
		if (!ReferenceEquals(previous, target)) Assailant.CombatTarget = target;
		if (ApproachIsCurrent(target) && ReferenceEquals(Assailant.CombatTarget, target) &&
		    RouteCombatMovementUtilities.TryEnterMelee(Assailant, target, () => ApproachIsCurrent(target))) return true;
		if (!ReferenceEquals(previous, target) && ReferenceEquals(Assailant.Combat, combat) &&
		    ReferenceEquals(Assailant.CombatTarget, target))
		{
			using var cleanup = CommandExecutionScope.EnterIndependent();
			Assailant.CombatTarget = ReferenceEquals(previous?.Combat, combat) ? previous : null;
		}
		return false;
	}

	protected void ResolveReactionShot(RangedWeaponAttackBase reaction, bool charge)
	{
		var shooter = reaction.Assailant;
		reaction.ResolveApproachShot(() => charge ? new HelplessDefenseMove { Assailant = Assailant } :
			Assailant.ResponseToMove(reaction, shooter), CaptureApproachShotAdmission(reaction, Assailant));
	}

	protected Func<bool> CaptureApproachShotAdmission(RangedWeaponAttackBase shot, ICharacter target)
	{
		var selection = GetSelection()!;
		var shooter = shot.Assailant;
		var weapon = shot.ApproachReactionWeapon;
		var shooterRoom = shooter.Location;
		var targetRoom = target.Location;
		var shooterLayer = shooter.RoomLayer;
		var targetLayer = target.RoomLayer;
		bool ParticipantsAreCurrent() => ReferenceEquals(shot.PrimaryTarget, target) &&
			(!ReferenceEquals(shooter, Assailant) || ReferenceEquals(shooter.CombatTarget, target)) &&
			selection.ParticipantsCanExchangeFire(Assailant) &&
			ReferenceEquals(shooter.Location, shooterRoom) && ReferenceEquals(target.Location, targetRoom) &&
			shooter.RoomLayer == shooterLayer && target.RoomLayer == targetLayer;
		bool WeaponIsReady() => ReferenceEquals(weapon, shot.Weapon) && weapon.ReadyToFire &&
			weapon.Parent is { Deleted: false, Destroyed: false } item &&
			shooter.Body.WieldedItems.IncludingFirearmAttachments().Any(x => ReferenceEquals(x, item));
		bool ClearShot()
		{
			if (shooterRoom is null || targetRoom is null || !ParticipantsAreCurrent() || !WeaponIsReady() ||
			    !shooter.CanSee(target, PerceiveIgnoreFlags.IgnoreSpotting)) return false;
			var range = weapon is IFirearm firearm ? (uint)Math.Max(0, firearm.EffectiveRangeInRooms) :
				weapon.WeaponType.DefaultRangeInRooms;
			if (!ReferenceEquals(shooterRoom, targetRoom) &&
			    !shooter.PathBetween(target, Math.Min(range, 10u), false, false, true).Any()) return false;
			if (shooterRoom.RouteDefinition is not null || targetRoom.RouteDefinition is not null)
			{
				var distance = shooter.RoomEquivalentDistanceBetween(target);
				if (distance < 0 || distance > range) return false;
			}
			return ParticipantsAreCurrent() && WeaponIsReady();
		}

		return ClearShot;
	}

	protected (bool Caught, bool CanWithdraw)? ContestSkirmish(ICharacter target)
	{
		var speed = FastestPursuitTime(Assailant, false);
		if (!ApproachIsCurrent(target)) return null;
		var allowsWithdrawal = CanSkirmishToAnotherRoom(target);
		var targetMultiplier = target.CombatSettings.PreferredMeleeMode switch
		{
			CombatStrategyMode.Skirmish or CombatStrategyMode.Swooper => 1.25,
			CombatStrategyMode.FullSkirmish or CombatStrategyMode.Flee => 1.0,
			_ => 1.5
		};
		var targetSpeed = FastestPursuitTime(target, true) * targetMultiplier * (allowsWithdrawal ? 1.0 : 1.25);
		if (!ApproachIsCurrent(target)) return null;
		return (speed <= targetSpeed, allowsWithdrawal && speed <= targetSpeed * 1.25);
	}

	private static double FastestPursuitTime(ICharacter character, bool evading)
	{
		var mover = character.GetCombatMover();
		var position = mover.PositionState;
		var fastest = mover.Speeds.Where(x => x.Position == position).FirstMin(x => x.Multiplier);
		if (fastest is null) return character.ApplyMovementSpeedCheck(mover.MoveSpeed(null!), evading);
		var hadPrevious = mover.CurrentSpeeds.TryGetValue(position, out var previous);
		mover.CurrentSpeeds[position] = fastest;
		try
		{
			return character.ApplyMovementSpeedCheck(mover.MoveSpeed(null!), evading);
		}
		finally
		{
			if (hadPrevious) mover.CurrentSpeeds[position] = previous!;
			else mover.CurrentSpeeds.Remove(position);
		}
	}

	private static bool CanSkirmishToAnotherRoom(ICharacter target) => target.CombatSettings.SkirmishToOtherLocations &&
		target.Movement is null && target.GetCombatMover().Movement is null;

	protected void WithdrawFromSkirmish(ICharacter target)
	{
		if (!ApproachIsCurrent(target) || !CanSkirmishToAnotherRoom(target)) return;
		var exit = target.Location.ExitsFor(target).ToArray()
			.Where(x => target.CanCross(x).Success && ApproachIsCurrent(target)).GetRandomElement();
		if (exit is null || !ApproachIsCurrent(target)) return;
		var combat = target.Combat;
		target.Move(exit, new Emote("fleeing from $0", target, Assailant));
		foreach (var pursuer in combat.Combatants.OfType<ICharacter>()
			         .Where(x => ReferenceEquals(target.Combat, combat) && ReferenceEquals(x.Combat, combat) &&
			                     x.ColocatedWith(target) && x.CombatTarget == target &&
			                     x.CombatSettings.PursuitMode == PursuitMode.AlwaysPursue && x.Movement is null).ToList())
		{
			if (!ReferenceEquals(target.Combat, combat) || !CanContinueCommand()) break;
			pursuer.Move(exit, new Emote("pursuing $0", pursuer, target));
		}
	}

	protected MountedCombatContext? ChargeContextFor(ICharacter opponent)
	{
		var context = MountedCombatService.Instance.ResolveContext(Assailant);
		return context?.Vehicle?.IsOccupant(opponent) == true ? null : context;
	}

	protected CombatMoveResult RefuseApproach(string reason)
	{
		if (Selection is not null && !_reportedBlocker)
		{
			_reportedBlocker = true;
			Assailant.Send(reason);
		}
		return RefusedContinuationResult();
	}

	public override bool UsesStaminaWithResult(CombatMoveResult result) =>
		!ReferenceEquals(result, CombatMoveResult.Irrelevant) && base.UsesStaminaWithResult(result);
}
