using MudSharp.Body;
using MudSharp.Effects.Concrete;
using MudSharp.Framework.Scheduling;
using MudSharp.NPC.AI;
using MudSharp.RPG.Checks;

namespace MudSharp.Combat.Moves;

public class BreakClinchMove : CombatMoveBase
{
    public BreakClinchMove(ICharacter assailant, ICharacter target)
    {
        Assailant = assailant;
        CharacterTarget = target;
		TargetBody = target.Body;
		PrimaryTarget = target;
    }

    public override string Description => "Attempting to break free of a clinch";

    public ICharacter CharacterTarget { get; }
	private IBody TargetBody { get; }
	internal bool IsManual { get; init; }
	protected override bool IncludeCurrentCombatTarget => false;

	internal override bool CanResolveInCombat(ICombat combat)
	{
		var present = TargetIsPresent(combat);
		if (present && ClinchCombat.HasClinch(Assailant, CharacterTarget)) return true;
		if (IsManual) Assailant.Send(present ? "You are no longer in that clinch." : ClinchCombat.TargetLost);
		return false;
	}

	private bool TargetIsPresent(ICombat combat) => ReferenceEquals(CharacterTarget.Body, TargetBody) &&
		ClinchCombat.TargetIsPresent(Assailant, CharacterTarget, combat);

	public override bool UsesStaminaWithResult(CombatMoveResult result) =>
		!ReferenceEquals(result, CombatMoveResult.Irrelevant) && base.UsesStaminaWithResult(result);

    public override Difficulty RecoveryDifficultySuccess => Difficulty.Easy;

    public override Difficulty RecoveryDifficultyFailure => Difficulty.Normal;

    public override ExertionLevel AssociatedExertion => ExertionLevel.Heavy;

    public override double BaseDelay => 0.5; // TODO - programmatically loaded

    private bool _calculatedStamina = false;
    private double _staminaCost = 0.0;

    public override double StaminaCost
    {
        get
        {
            if (!_calculatedStamina)
            {
                _staminaCost = MoveStaminaCost(Assailant);
                _calculatedStamina = true;
            }

            return _staminaCost;
        }
    }

    public static double BaseStaminaCost(IFuturemud gameworld)
    {
        return gameworld.GetStaticDouble("BreakClinchMoveStaminaCost");
    }

    public static double MoveStaminaCost(ICharacter assailant)
    {
        return BaseStaminaCost(assailant.Gameworld) * CombatBase.GraceMoveStaminaMultiplier(assailant);
    }

    public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
    {
		using var commandExecution = CommandExecutionScope.EnterMove(this);
		var combat = Assailant.Combat;
		bool IsCurrent() => CanContinueCommand() && CanResolveInCombat(combat);
		bool FromTarget(ICombatMove response) => response is null || ReferenceEquals(response.Assailant, CharacterTarget);
		CombatMoveResult NoOpening()
		{
			if (IsManual) Assailant.Send("You cannot find an opening to break the clinch.");
			return CombatMoveResult.Irrelevant;
		}
		if (!IsCurrent()) return CombatMoveResult.Irrelevant;
		if (IsManual && ClinchCombat.WhyCannotBreak(Assailant, CharacterTarget) is { } blocker)
		{
			Assailant.Send(blocker);
			return CombatMoveResult.Irrelevant;
		}
		if (!FromTarget(defenderMove)) return NoOpening();
		defenderMove = MagicDefenseMove.Revalidate(defenderMove, this);
		if (!IsCurrent()) return CombatMoveResult.Irrelevant;
		if (!FromTarget(defenderMove) || defenderMove is not (null or HelplessDefenseMove or StartClinchMove or MagicDefenseMove) ||
		    defenderMove is StartClinchMove contest && !ReferenceEquals(contest.CharacterTarget, Assailant))
		{
			return NoOpening();
		}
        if (defenderMove == null)
        {
            defenderMove = new HelplessDefenseMove { Assailant = CharacterTarget };
        }

        Dictionary<Difficulty, CheckOutcome> attackRoll = Gameworld.GetCheck(CheckType.BreakClinch)
                                  .CheckAgainstAllDifficulties(Assailant, CheckDifficulty, null, defenderMove.Assailant,
                                      Assailant.OffensiveAdvantage);
        string attackEmote = Gameworld.CombatMessageManager.GetMessageFor(Assailant, defenderMove.Assailant, null, null,
            BuiltInCombatMoveType.BreakClinch, attackRoll[CheckDifficulty], null);
		if (!IsCurrent()) return CombatMoveResult.Irrelevant;
		WorsenCombatPosition(CharacterTarget, Assailant);
		Assailant.OffensiveAdvantage = 0;

        if (defenderMove is MagicDefenseMove magicalDefense)
        {
			var defended = magicalDefense.TryDefend(this, attackRoll[CheckDifficulty], out var magicResult,
				() => TargetIsPresent(combat) && ClinchCombat.HasClinch(Assailant, CharacterTarget));
			if (!IsCurrent()) return CombatMoveResult.Irrelevant;
			if (defended)
			{
				if (IsManual && !magicalDefense.Committed) Assailant.Send("You fail to break the clinch.");
				return magicResult;
			}
			defenderMove = new HelplessDefenseMove { Assailant = magicalDefense.Assailant };
        }

		return defenderMove is StartClinchMove
			? ResolveClinchMove(attackRoll, attackEmote, IsCurrent)
			: ResolveHelplessDefense(attackEmote);
    }

    private CombatMoveResult ResolveClinchMove(IReadOnlyDictionary<Difficulty, CheckOutcome> attackRoll,
        string attackEmote, Func<bool> isCurrent)
    {
        Dictionary<Difficulty, CheckOutcome> dodgeCheck = Gameworld.GetCheck(CheckType.ResistBreakClinch)
                                  .CheckAgainstAllDifficulties(CharacterTarget, Difficulty.Normal, null, Assailant,
                                      CharacterTarget.DefensiveAdvantage -
                                      GetPositionPenalty(Assailant.GetFacingFor(CharacterTarget)));
        OpposedOutcome result = new(attackRoll, dodgeCheck, CheckDifficulty, Difficulty.Normal);
#if DEBUG
        Console.WriteLine($"BreakClinchMove Clinch Outcome: {result.Degree.Describe()} to {result.Outcome.Describe()}");
#endif
        if (result.Outcome == OpposedOutcomeDirection.Proponent)
        {
            string dodgeEmote = Gameworld.CombatMessageManager.GetFailMessageFor(CharacterTarget, Assailant, null, null,
                BuiltInCombatMoveType.ResistBreakClinch, dodgeCheck[Difficulty.Normal], null);
			if (!isCurrent()) return CombatMoveResult.Irrelevant;
			CharacterTarget.DefensiveAdvantage = 0;
            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote($"{attackEmote}{dodgeEmote}".Fullstop(), Assailant, Assailant, CharacterTarget),
                    style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
			ApplyEscape();
            return new CombatMoveResult
            {
                RecoveryDifficulty = RecoveryDifficultySuccess,
                AttackerOutcome = attackRoll[CheckDifficulty],
                DefenderOutcome = dodgeCheck[Difficulty.Normal],
                MoveWasSuccessful = true
            };
        }
        else
        {
            string dodgeEmote = Gameworld.CombatMessageManager.GetMessageFor(CharacterTarget, Assailant, null, null,
                BuiltInCombatMoveType.ResistBreakClinch, dodgeCheck[Difficulty.Normal], null);
			if (!isCurrent()) return CombatMoveResult.Irrelevant;
			CharacterTarget.DefensiveAdvantage = 0;
            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote($"{attackEmote}{dodgeEmote}".Fullstop(), Assailant, Assailant, CharacterTarget),
                    style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
            if (attackRoll[CheckDifficulty].IsPass())
            {
                Gameworld.Scheduler.DelayScheduleType(CharacterTarget, ScheduleType.Combat,
                    TimeSpan.FromSeconds(Gameworld.GetStaticDouble("BreakClinchMoveOnGoodFailDelay") *
                                         attackRoll[CheckDifficulty].SuccessDegrees()));
            }

            return new CombatMoveResult
            {
                RecoveryDifficulty = RecoveryDifficultyFailure,
                AttackerOutcome = attackRoll[CheckDifficulty],
                DefenderOutcome = dodgeCheck[Difficulty.Normal]
            };
        }
    }

    private CombatMoveResult ResolveHelplessDefense(string attackEmote)
    {
        Assailant.OutputHandler.Handle(
            new EmoteOutput(
                new Emote($"{attackEmote}, and $1 $1|are|is unable to stop &0.", Assailant, Assailant,
                    CharacterTarget), style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
		ApplyEscape();
        return new CombatMoveResult { MoveWasSuccessful = true, RecoveryDifficulty = Difficulty.Automatic };
    }

	private void ApplyEscape()
	{
		Assailant.RemoveAllEffects(x => x.GetSubtype<ClinchEffect>()?.Target == CharacterTarget, true);
		CharacterTarget.RemoveAllEffects(x => x.GetSubtype<ClinchEffect>()?.Target == Assailant, true);
		CharacterTarget.AddEffect(new ClinchCooldown(CharacterTarget, CharacterTarget.Combat),
			TimeSpan.FromSeconds(30 * CombatBase.CombatSpeedMultiplier));
		if (IsManual && Assailant.CombatStrategyMode == CombatStrategyMode.Clinch)
		{
			Assailant.CombatStrategyMode = ClinchCombat.StanceAfterClinch(Assailant);
		}
	}
}
