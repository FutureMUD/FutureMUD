#nullable enable

using MudSharp.Body;
using MudSharp.NPC.AI;
using MudSharp.RPG.Checks;

namespace MudSharp.Combat.Moves;

public class FireAndAdvanceToMeleeMove : MeleeApproachMove
{
	private double? _movementCost;
	private RangedWeaponAttackMove? _shot;
	protected override bool IncludeCurrentCombatTarget => false;

	public FireAndAdvanceToMeleeMove(ICharacter assailant, ICharacter target, IRangedWeapon weapon)
	{
		Assailant = assailant;
		_characterTargets.Add(target);
		Weapon = weapon;
	}

	public IRangedWeapon Weapon { get; }
	internal IBody? MovementBody { get; private set; }
	internal IBody? SkirmisherBody { get; private set; }
	internal (ICombatMove Response, IBody Body, CombatMoveResult Result)? ShotDefence { get; private set; }
	internal CombatMoveResult? ShotResult => _shot?.ApproachShotResult;
	public override double StaminaCost => (_movementCost ??= MoveStaminaCost(Assailant)) + (_shot?.StaminaCost ?? 0.0);
	public override double BaseDelay => 0.5;
	public override string Description =>
		$"Advancing to Melee and firing {Weapon.Parent.HowSeen(Assailant)} at {CharacterTargets.First().HowSeen(Assailant)}.";

	public static double BaseStaminaCost(IFuturemud gameworld) => gameworld.GetStaticDouble("FireAndAdvanceToMeleeStaminaCost");

	public static double MoveStaminaCost(ICharacter assailant) =>
		BaseStaminaCost(assailant.Gameworld) * CombatBase.GraceMoveStaminaMultiplier(assailant);

	public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
	{
		using var execution = CommandExecutionScope.EnterMove(this);
		if (!TryBeginApproach(out var target)) return CombatMoveResult.Irrelevant;
		if (defenderMove is not null &&
		    (!ReferenceEquals(defenderMove.Assailant, target) || defenderMove is not (SkirmishResponseMove or HelplessDefenseMove)))
		{
			return RefuseApproach("You cannot find an opening to advance into melee.");
		}

		var movementBody = Assailant.Body;
		var targetBody = target.Body;
		var skirmish = defenderMove as SkirmishResponseMove;
		var skirmishCost = skirmish?.StaminaCost ?? 0.0;
		var skirmishUsed = skirmish is not null && target.CurrentSpeed is not null && target.CanSpendStamina(skirmishCost);
		var pursuit = skirmishUsed ? ContestSkirmish(target) : (Caught: true, CanWithdraw: false);
		if (pursuit is not { } movement || !ApproachIsCurrent(target))
			return RefuseApproach("Your target is no longer available to approach.");
		if (movement.Caught && !TryEnterMeleeRange(target))
			return RefuseApproach("You can no longer reach your target.");

		MovementBody = movementBody;
		if (skirmishUsed) SkirmisherBody = targetBody;
		CommandExecutionScope.MarkCommitted();
		if (!movement.Caught && movement.CanWithdraw) WithdrawFromSkirmish(target);

		ResolveShot(target, movement.Caught, skirmishUsed ? skirmishCost : 0.0);
		return new CombatMoveResult
		{
			MoveWasSuccessful = movement.Caught,
			AttackerOutcome = movement.Caught ? Outcome.MajorPass : Outcome.MajorFail,
			DefenderResponseWasUsed = skirmishUsed,
			RecoveryDifficulty = _shot?.ApproachShotCommitted == true
				? ShotResult!.RecoveryDifficulty
				: movement.Caught ? Difficulty.Automatic : Difficulty.Normal
		};
	}

	private void ResolveShot(ICharacter target, bool caught, double skirmishCost)
	{
		var shot = new RangedWeaponAttackMove(Assailant, target, Weapon);
		_shot = shot;
		shot.BeginApproachShot();
		ICombatMove? defence = null;
		string? message = null;
		var targetBody = target.Body;
		var admission = CaptureApproachShotAdmission(shot, target);
		shot.ResolveApproachShot(() =>
		{
			message = caught
				? Gameworld.CombatMessageManager.GetMessageFor(Assailant, target, Weapon.Parent, null,
					BuiltInCombatMoveType.AdvanceAndFire, Outcome.MajorPass, null)
				: Gameworld.CombatMessageManager.GetFailMessageFor(Assailant, target, Weapon.Parent, null,
					BuiltInCombatMoveType.AdvanceAndFire, Outcome.MajorFail, null);
			if (!CanContinueCommand()) return null;
			var response = target.ResponseToMove(shot, Assailant);
			if (response is null || !ReferenceEquals(response.Assailant, target)) return null;
			if (!target.CanSpendStamina(skirmishCost + response.StaminaCost))
				return new HelplessDefenseMove { Assailant = target };
			return defence = response;
		}, admission, this, _movementCost!.Value);

		if (shot.ApproachShotResult is { } result && defence is not null &&
		    (defence is MagicDefenseMove { Committed: true } ||
		     shot.ApproachShotCommitted && result.DefenderResponseWasUsed && result.DefenderOutcome != Outcome.NotTested))
		{
			ShotDefence = (defence, targetBody, result);
		}

		if (shot.ApproachShotCommitted)
		{
			if (message is not null) Report(string.Format(message, Weapon.FireVerbForEchoes), target);
			return;
		}

		if (!caught || Assailant.MeleeRange && ApproachIsCurrent(target))
		{
			Report(caught ? "@ advance|advances into melee range with $1." :
				"@ attempt|attempts to advance into melee range with $1, but fall|falls short.", target);
		}
		Assailant.Send("You lose the shot.");
	}

	private void Report(string message, ICharacter target) => Assailant.OutputHandler.Handle(new EmoteOutput(
		new Emote(message, Assailant, Assailant, target, Weapon.Parent), style: OutputStyle.CombatMessage,
		flags: OutputFlags.InnerWrap));
}
