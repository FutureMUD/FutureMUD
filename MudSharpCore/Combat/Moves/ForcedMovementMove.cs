using MudSharp.Body;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.RPG.Checks;

namespace MudSharp.Combat.Moves;

public class ForcedMovementMove : CombatMoveBase
{
	private bool _releasedInsteadOfCarrying;
	public ForcedMovementMove(
		ICharacter assailant,
		ICharacter target,
		IForcedMovementAttack attack,
		ForcedMovementVerbs verb,
		IRoomExit exit)
	{
		Assailant = assailant;
		CharacterTarget = target;
		Attack = attack;
		Verb = verb;
		Exit = exit;
		MovementType = ForcedMovementTypes.Exit;
		_characterTargets.Add(target);
	}

	public ForcedMovementMove(
		ICharacter assailant,
		ICharacter target,
		IForcedMovementAttack attack,
		ForcedMovementVerbs verb,
		RoomLayer layer)
	{
		Assailant = assailant;
		CharacterTarget = target;
		Attack = attack;
		Verb = verb;
		Layer = layer;
		MovementType = ForcedMovementTypes.Layer;
		_characterTargets.Add(target);
	}

	public ICharacter CharacterTarget { get; }
	public IForcedMovementAttack Attack { get; }
	public ForcedMovementVerbs Verb { get; }
	public ForcedMovementTypes MovementType { get; }
	public IRoomExit Exit { get; }
	public RoomLayer? Layer { get; }
	public IMeleeWeapon Weapon { get; init; }
	public INaturalAttack NaturalAttack { get; init; }
	public bool RequiresFlight { get; init; }

	public BuiltInCombatMoveType MoveType => Attack.MoveType;
	public override string Description => $"{VerbPresentParticiple()} an opponent {(MovementType == ForcedMovementTypes.Exit ? "through an exit" : "to another layer")}";
	public override double BaseDelay => Attack.BaseDelay;
	public override ExertionLevel AssociatedExertion => Attack.ExertionLevel;
	public override Difficulty RecoveryDifficultyFailure => Attack.RecoveryDifficultyFailure;
	public override Difficulty RecoveryDifficultySuccess => Attack.RecoveryDifficultySuccess;
	public override Difficulty CheckDifficulty => Weapon is not null
		? Assailant.GetDifficultyForTool(Weapon.Parent, Attack.Profile.BaseAttackerDifficulty)
		: Attack.Profile.BaseAttackerDifficulty;
	public override CheckType Check => NaturalAttack is null ? CheckType.MeleeWeaponCheck : CheckType.NaturalWeaponAttack;
	public override double StaminaCost => NaturalAttack is null
		? MeleeWeaponAttack.MoveStaminaCost(Assailant, Attack)
		: NaturalAttackMove.MoveStaminaCost(Assailant, NaturalAttack.Attack);
	public override bool UsesStaminaWithResult(CombatMoveResult result) =>
		!_releasedInsteadOfCarrying && base.UsesStaminaWithResult(result);

	public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
	{
		using var commandExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterMove(this);
		if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;
		if (RequiresFlight && (!CombatForcedMovementUtilities.HasControlledGrapple(Assailant, CharacterTarget) ||
		    !CombatForcedMovementUtilities.CanCarryFlying(Assailant, CharacterTarget) || !Assailant.CanSpendStamina(StaminaCost)))
		{
			_releasedInsteadOfCarrying = true;
			var child = new DropGrappledTargetMove(Assailant, CharacterTarget);
			var released = MudSharp.NPC.AI.CommandExecutionScope.ResolveOwned(this, child, () => null);
			released.DefenderResponseWasUsed = false;
			return released;
		}
		defenderMove = MagicDefenseMove.Revalidate(defenderMove, this);
		if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;
		if (defenderMove is null)
		{
			defenderMove = new HelplessDefenseMove { Assailant = CharacterTarget, PrimaryTarget = Assailant };
		}

		if (!Attack.ForcedMovementVerbs.HasFlag(Verb) || !Attack.ForcedMovementTypes.HasFlag(MovementType))
		{
			return FailWithMessage("That attack is not configured for this kind of forced movement.");
		}

		if (!CombatForcedMovementUtilities.IsInRange(Assailant, CharacterTarget, Attack.RequiredRange))
		{
			return FailWithMessage($"You are not at the required {Attack.RequiredRange.DescribeEnum().ColourValue()} range.");
		}

		WorsenCombatPosition(defenderMove.Assailant, Assailant);
		var attackRoll = Gameworld.GetCheck(CheckType.ForcedMovementCheck)
		                          .CheckAgainstAllDifficulties(Assailant, CheckDifficulty,
			                          Weapon?.WeaponType.AttackTrait, defenderMove.Assailant,
			                          Assailant.OffensiveAdvantage);
		Assailant.OffensiveAdvantage = 0;
        if (defenderMove is MagicDefenseMove magicalDefense)
        {
			if (magicalDefense.TryDefend(this, attackRoll[CheckDifficulty], out var magicResult)) return magicResult;
			defenderMove = new HelplessDefenseMove { Assailant = magicalDefense.Assailant };
        }
		var displacementSuccessDegrees = Math.Max(1, attackRoll[CheckDifficulty].Outcome.SuccessDegrees());

		var attackEmote = GetAttackEmote(attackRoll[CheckDifficulty]);
		if (defenderMove is not HelplessDefenseMove and not TooExhaustedMove)
		{
			var defenseRoll = Gameworld.GetCheck(CheckType.OpposeForcedMovementCheck)
			                           .CheckAgainstAllDifficulties(CharacterTarget, Attack.SecondaryDifficulty, null,
				                           Assailant,
				                           CharacterTarget.DefensiveAdvantage -
				                           GetPositionPenalty(Assailant.GetFacingFor(CharacterTarget)));
			CharacterTarget.DefensiveAdvantage = 0;
			var opposed = new OpposedOutcome(attackRoll, defenseRoll, CheckDifficulty, Attack.SecondaryDifficulty);
			if (opposed.Outcome != OpposedOutcomeDirection.Proponent)
			{
				Assailant.OutputHandler.Handle(new EmoteOutput(new Emote(
						$"{attackEmote}, but $1 resist|resists being moved.",
						Assailant, Assailant, CharacterTarget),
					style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
				UseWeaponCondition(attackRoll[CheckDifficulty], opposed);
				return new CombatMoveResult
				{
					RecoveryDifficulty = RecoveryDifficultyFailure,
					AttackerOutcome = attackRoll[CheckDifficulty],
					DefenderOutcome = defenseRoll[Attack.SecondaryDifficulty]
				};
			}

			displacementSuccessDegrees = Math.Max(1, (int)opposed.Degree);
		}

		if (!TryApplyMovement(displacementSuccessDegrees, out var why))
		{
			Assailant.OutputHandler.Handle(new EmoteOutput(new Emote(
					$"{attackEmote}, but {why}",
					Assailant, Assailant, CharacterTarget),
				style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
			UseWeaponCondition(attackRoll[CheckDifficulty]);
			return new CombatMoveResult
			{
				RecoveryDifficulty = RecoveryDifficultyFailure,
				AttackerOutcome = attackRoll[CheckDifficulty]
			};
		}

		Assailant.OutputHandler.Handle(new EmoteOutput(new Emote(
				$"{attackEmote}, and $1 $1|are|is forced away.",
				Assailant, Assailant, CharacterTarget),
			style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
		// The target has already left the room receiving the combat emote.
		if (Verb == ForcedMovementVerbs.Shove && MovementType == ForcedMovementTypes.Exit &&
		    CharacterTarget.Location == Exit.Destination && Assailant.Location != CharacterTarget.Location)
		{
			CharacterTarget.OutputHandler.Send($"You are shoved through the exit to {Exit.OutboundDirectionDescription}.");
		}
		UseWeaponCondition(attackRoll[CheckDifficulty]);
		return new CombatMoveResult
		{
			RecoveryDifficulty = RecoveryDifficultySuccess,
			MoveWasSuccessful = true,
			AttackerOutcome = attackRoll[CheckDifficulty]
		};
	}

	private string GetAttackEmote(CheckOutcome outcome)
	{
		return NaturalAttack is not null
			? string.Format(
				Gameworld.CombatMessageManager.GetMessageFor(Assailant, CharacterTarget, null, Attack, MoveType, outcome, NaturalAttack.Bodypart),
				NaturalAttack.Bodypart.FullDescription(), "")
			: string.Format(
				Gameworld.CombatMessageManager.GetMessageFor(Assailant, CharacterTarget, Weapon?.Parent, Attack, MoveType, outcome, null),
				"", "");
	}

	private CombatMoveResult FailWithMessage(string message)
	{
		Assailant.OutputHandler.Handle(new EmoteOutput(new Emote(message, Assailant, Assailant, CharacterTarget),
			style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
		return new CombatMoveResult { RecoveryDifficulty = RecoveryDifficultyFailure };
	}

	private void UseWeaponCondition(CheckOutcome outcome, OpposedOutcome opposed = null)
	{
		(Weapon as IConditionDegradingComponent)?.UseCondition(
			new ItemConditionUseContext(ItemConditionUseKind.MeleeAttack, outcome,
				opposed is null ? 0.0 : (int)opposed.Degree));
	}

	private bool TryApplyMovement(int successDegrees, out string why)
	{
		return MovementType == ForcedMovementTypes.Exit
			? CombatForcedMovementUtilities.TryForceExitMovement(Assailant, CharacterTarget, Exit, Verb,
				successDegrees, out why)
			: CombatForcedMovementUtilities.TryForceLayerMovement(Assailant, CharacterTarget, Layer!.Value, Verb,
				successDegrees, out why, RequiresFlight);
	}

	private string VerbPresentParticiple()
	{
		return Verb == ForcedMovementVerbs.Pull ? "Pulling" : "Shoving";
	}
}
