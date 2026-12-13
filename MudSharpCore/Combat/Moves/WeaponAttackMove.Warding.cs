#nullable enable

using MudSharp.Body;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.NPC.AI;
using MudSharp.RPG.Checks;
using MudSharp.Vehicles;

namespace MudSharp.Combat.Moves;

public abstract partial class WeaponAttackMove
{
	private sealed record WardExchange(WardDefenseMove Ward, ICharacter? Target, ICombat? Combat, IBody AttackerBody);
	private WardExchange? _wardExchange;
	private ICombatMove? _wardFallback;
	private bool _reportedWardInterruption;
	protected bool WardWasAttempted => _wardExchange?.Ward is { } ward && ReferenceEquals(ward.UsedResponse, ward);
	protected bool WardExchangeCommitted => _wardExchange?.Ward.UsedResponse is not null;

	protected bool BeginWardExchange(ICombatMove? response)
	{
		if (response is not WardDefenseMove ward) return true;
		ward.BeginResolution();
		_wardExchange = new WardExchange(ward, PrimaryCharacterTarget, Assailant.Combat, Assailant.Body);
		return CanContinueWardExchange();
	}

	protected bool CanContinueWardExchange()
	{
		if (_wardExchange is not { } exchange) return true;
		var target = exchange.Target;
		if (target is not null && ReferenceEquals(exchange.Ward.Assailant, target) &&
		    ResponseTargetsAttacker(exchange.Ward) && exchange.Combat is { } combat &&
		    ReferenceEquals(Assailant.Combat, combat) && ReferenceEquals(target.Combat, combat) &&
		    ReferenceEquals(Assailant.Body, exchange.AttackerBody) && ReferenceEquals(target.Body, exchange.Ward.DefenderBody) &&
		    Assailant.State.IsAble() && !target.State.IsDead() && Assailant.Location is not null &&
		    RouteCombatMovementUtilities.ArePhysicallyImmediate(Assailant, target) &&
		    VehicleCombatService.Instance.CanCrossVehicleBoundary(Assailant, target, false, false, out _))
		{
			if (_wardFallback is null || DefenceEquipmentReady(_wardFallback)) return true;
			return InterruptWardExchange("The defence is no longer available.");
		}

		return InterruptWardExchange("Your target is no longer within reach.");
	}

	private bool InterruptWardExchange(string message)
	{
		if (!_reportedWardInterruption)
		{
			_reportedWardInterruption = true;
			Assailant.Send(message);
		}
		return false;
	}

	private bool ResponseTargetsAttacker(ICombatMove response) => response is not CombatMoveBase move ||
		!move.Targets.Any() || ReferenceEquals(move.PrimaryTarget, Assailant);

	private static bool WeaponIsWielded(ICharacter defender, IGameItem? item) =>
		item is { Destroyed: false, Deleted: false } && defender.Body.WieldedItems.Any(x => ReferenceEquals(x, item));

	private static bool DefenceEquipmentReady(ICombatMove response) => response switch
	{
		BlockMove block => WeaponIsWielded(block.Assailant, block.Shield?.Parent),
		ParryMove parry => WeaponIsWielded(parry.Assailant, parry.Weapon?.Parent),
		_ => true
	};

	private bool WardIsReady(WardDefenseMove ward) => CanContinueCommand() && CanContinueWardExchange() &&
		(_wardExchange is null || ward.Assailant.State.IsAble() &&
		 (ward.WardWeapon is null || WeaponIsWielded(ward.Assailant, ward.WardWeapon.Parent)));

	private bool WardCounterIsCurrent(ICharacter defender, IGameItem? weapon, IBodypart? bodypart = null) =>
		CanContinueWardExchange() && (_wardExchange is null || defender.State.IsAble() &&
		 (weapon is null || WeaponIsWielded(defender, weapon)) &&
		 (bodypart is null || defender.Body.CanUseBodypart(bodypart) == CanUseBodypartResult.CanUse));

	protected ICombatMove? SelectWardFallback(WardDefenseMove ward)
	{
		if (!CanContinueCommand() || !CanContinueWardExchange()) return null;
		var defender = ward.Assailant;
		if (ward.WardWeapon is { } weapon && !WeaponIsWielded(defender, weapon.Parent))
			Assailant.Send("The ward drops.");
		if (!CanContinueCommand() || !CanContinueWardExchange()) return null;
		var effect = new WardBeaten(defender, defender.Combat);
		ICombatMove? fallback;
		defender.AddEffect(effect);
		try
		{
			if (!CanContinueCommand() || !CanContinueWardExchange()) return null;
			fallback = defender.ResponseToMove(this, Assailant);
		}
		finally
		{
			defender.RemoveEffect(effect, true);
		}
		if (!CanContinueCommand() || !CanContinueWardExchange()) return null;
		if (fallback is null) return new HelplessDefenseMove { Assailant = defender };
		if (!ReferenceEquals(fallback.Assailant, defender) || !ResponseTargetsAttacker(fallback) ||
		    fallback is not (BlockMove or ParryMove or DodgeMove or MagicDefenseMove or HelplessDefenseMove or TooExhaustedMove))
		{
			InterruptWardExchange("The defence is no longer available.");
			return null;
		}
		return DefenceEquipmentReady(fallback) ? fallback : new HelplessDefenseMove { Assailant = defender };
	}

	protected void RecordWardFallback(ICombatMove fallback)
	{
		_wardFallback = fallback;
		_wardExchange?.Ward.RecordResponse(fallback);
		CommandExecutionScope.MarkCommitted();
	}

	protected void ReportWardPassed(WardResult? result, ICombatMove fallback)
	{
		if (result is not null && fallback is not (BlockMove or DodgeMove)) Assailant.Send("You get past the ward.");
	}

	protected CombatMoveResult WardInterruptionResult() => WardExchangeCommitted
		? new CombatMoveResult { RecoveryDifficulty = RecoveryDifficultyFailure }
		: CombatMoveResult.Irrelevant;
}
