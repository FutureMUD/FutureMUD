using MudSharp.Body;
using MudSharp.Effects.Concrete;
using MudSharp.NPC.AI;
using MudSharp.RPG.Checks;
using MudSharp.Vehicles;

namespace MudSharp.Combat.Moves;

public class StartClinchMove : WeaponAttackMove
{
    public StartClinchMove(ICharacter target) : base(null)
    {
        CharacterTarget = target;
		TargetBody = target.Body;
		PrimaryTarget = target;
    }

    public static bool CanClinchWhileMounted(ICharacter assailant, ICharacter target)
    {
        if (assailant.RidingMount is null)
        {
            return true;
        }

        if (target.RidingMount is not null)
        {
            return true;
        }

        return target.SizeStanding > assailant.SizeStanding;
    }

    public override BuiltInCombatMoveType MoveType => BuiltInCombatMoveType.StartClinch;

    public override string Description => "Attempting to begin a clinch";

    public override CheckType Check => CheckType.StartClinch;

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
        return gameworld.GetStaticDouble("StartClinchMoveStaminaCost");
    }

    public static double MoveStaminaCost(ICharacter assailant)
    {
        return BaseStaminaCost(assailant.Gameworld) * CombatBase.GraceMoveStaminaMultiplier(assailant);
    }

    public ICharacter CharacterTarget { get; }
	private IBody TargetBody { get; }
	internal bool IsManual { get; init; }
	protected override bool IncludeCurrentCombatTarget => false;

	internal override bool CanResolveInCombat(ICombat combat)
	{
		if (TargetIsCurrent(combat)) return true;
		if (IsManual) Assailant.Send(ClinchCombat.TargetLost);
		return false;
	}

	private bool TargetIsCurrent(ICombat combat) => ReferenceEquals(CharacterTarget.Body, TargetBody) &&
		ClinchCombat.CanReachToStart(Assailant, CharacterTarget, combat);

	public override bool UsesStaminaWithResult(CombatMoveResult result) =>
		!ReferenceEquals(result, CombatMoveResult.Irrelevant) && base.UsesStaminaWithResult(result);

    #region Overrides of WeaponAttackMove

    public override int Reach => 0;

    #endregion

    public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
    {
		using var commandExecution = CommandExecutionScope.EnterMove(this);
		var combat = Assailant.Combat;
		bool IsCurrent() => CanContinueCommand() && CanResolveInCombat(combat);
		bool FromTarget(ICombatMove response) => response is null || ReferenceEquals(response.Assailant, CharacterTarget);
		CombatMoveResult NoOpening()
		{
			if (IsManual) Assailant.Send("You cannot find an opening to clinch.");
			return CombatMoveResult.Irrelevant;
		}
		if (!IsCurrent()) return CombatMoveResult.Irrelevant;
		if (IsManual && ClinchCombat.WhyCannotStart(Assailant, CharacterTarget) is { } blocker)
		{
			Assailant.Send(blocker);
			return CombatMoveResult.Irrelevant;
		}
		if (!FromTarget(defenderMove)) return NoOpening();
		defenderMove = MagicDefenseMove.Revalidate(defenderMove, this);
		if (!IsCurrent()) return CombatMoveResult.Irrelevant;
		if (!FromTarget(defenderMove) || defenderMove is not (null or HelplessDefenseMove or DodgeMove or WardDefenseMove or MagicDefenseMove))
		{
			return NoOpening();
		}
		if (!VehicleCombatService.Instance.CanCrossVehicleBoundary(Assailant, CharacterTarget, false, false,
			    out var boundaryReason))
		{
			if (IsManual) Assailant.Send(boundaryReason);
			return CombatMoveResult.Irrelevant;
		}
        if (!CanClinchWhileMounted(Assailant, CharacterTarget))
        {
            return CombatMoveResult.Irrelevant;
        }

        defenderMove = defenderMove ?? new HelplessDefenseMove() { Assailant = CharacterTarget };
        Dictionary<Difficulty, CheckOutcome> attackRoll = CombatCheck.For(Gameworld, Check)
                                  .CheckAgainstAllDifficulties(Assailant, CheckDifficulty, null, defenderMove.Assailant,
                                      Assailant.OffensiveAdvantage);
        string attackEmote = Gameworld.CombatMessageManager.GetMessageFor(Assailant, defenderMove.Assailant, null, null,
            BuiltInCombatMoveType.StartClinch, attackRoll[CheckDifficulty], null);
		if (!IsCurrent()) return CombatMoveResult.Irrelevant;
		WorsenCombatPosition(CharacterTarget, Assailant);
		Assailant.OffensiveAdvantage = 0;

        WardDefenseMove ward = defenderMove as WardDefenseMove;
        WardResult wardResult = null;
        if (ward != null)
        {
            wardResult = ResolveWard(ward);
			if (!IsCurrent()) return CombatMoveResult.Irrelevant;
            if (wardResult.WardSucceeded)
            {
                Assailant.OutputHandler.Handle(
                    new EmoteOutput(
                        new Emote($"{attackEmote}{wardResult.WardEmotes}".Fullstop(), Assailant, Assailant,
                            CharacterTarget, null, null, wardResult.WardWeapon?.Parent),
                        style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
                return new CombatMoveResult
                {
                    RecoveryDifficulty = RecoveryDifficultyFailure
                };
            }

			WardBeaten newEffect = new(CharacterTarget, combat);
			CharacterTarget.AddEffect(newEffect);
			try
			{
				defenderMove = CharacterTarget.ResponseToMove(this, Assailant);
			}
			finally
			{
				CharacterTarget.RemoveEffect(newEffect);
			}
			if (!IsCurrent()) return CombatMoveResult.Irrelevant;
			if (!FromTarget(defenderMove) || defenderMove is not (null or HelplessDefenseMove or DodgeMove or MagicDefenseMove))
			{
				return NoOpening();
			}

			// Beating the ward also beats the follow-up mundane defense.
			if (defenderMove is not MagicDefenseMove) defenderMove = new HelplessDefenseMove { Assailant = CharacterTarget };
        }

        if (defenderMove is MagicDefenseMove magicalDefense)
        {
			var defended = magicalDefense.TryDefend(this, attackRoll[CheckDifficulty], out var magicResult,
				() => TargetIsCurrent(combat));
			if (!IsCurrent()) return CombatMoveResult.Irrelevant;
			if (defended)
			{
				if (IsManual && !magicalDefense.Committed) Assailant.Send("You fail to start the clinch.");
				return magicResult;
			}
			defenderMove = new HelplessDefenseMove { Assailant = magicalDefense.Assailant };
        }

        if (defenderMove is HelplessDefenseMove)
        {
            return ResolveHelplessDefense(attackEmote, wardResult, IsCurrent);
        }

        if (defenderMove is DodgeMove dodge)
        {
            return ResolveDodgeMove(dodge, attackRoll, attackEmote, wardResult, IsCurrent);
        }

		return NoOpening();
    }

    private CombatMoveResult ResolveDodgeMove(DodgeMove dodge, IReadOnlyDictionary<Difficulty, CheckOutcome> attackRoll,
        string attackEmote,
        WardResult wardResult, Func<bool> isCurrent)
    {
        Difficulty dodgeDifficulty = Difficulty.Normal;
        if (CharacterTarget.CombatStrategyMode == CombatStrategyMode.Ward)
        {
            dodgeDifficulty = CharacterTarget.CombatTarget == Assailant ? Difficulty.VeryEasy : Difficulty.Easy;
        }
        else if (CharacterTarget.CombatTarget != Assailant)
        {
            dodgeDifficulty = Difficulty.VeryHard;
        }

        Dictionary<Difficulty, CheckOutcome> dodgeCheck = CombatCheck.For(Gameworld, CheckType.ResistClinch)
                                  .CheckAgainstAllDifficulties(CharacterTarget, dodgeDifficulty, null, Assailant,
                                      dodge.Assailant.DefensiveAdvantage -
                                      GetPositionPenalty(Assailant.GetFacingFor(CharacterTarget)));
        OpposedOutcome result = new(attackRoll, dodgeCheck, CheckDifficulty, dodgeDifficulty);
#if DEBUG
        Console.WriteLine($"StartClinchMove Dodge Outcome: {result.Degree.Describe()} to {result.Outcome.Describe()}");
#endif

        if (result.Outcome == OpposedOutcomeDirection.Proponent)
        {
            string dodgeEmote = Gameworld.CombatMessageManager.GetFailMessageFor(CharacterTarget, Assailant, null, null,
                BuiltInCombatMoveType.ResistClinch, dodgeCheck[dodgeDifficulty], null);
			if (!isCurrent()) return CombatMoveResult.Irrelevant;
			CharacterTarget.DefensiveAdvantage = 0;
            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote(
                        $"{attackEmote}{wardResult?.WardEmotes ?? ""}{dodgeEmote}"
                            .Fullstop(), Assailant, Assailant, CharacterTarget, null, null,
                        wardResult?.WardWeapon?.Parent), style: OutputStyle.CombatMessage,
                    flags: OutputFlags.InnerWrap));
            ProcessWardFreeAttack(Assailant, CharacterTarget, wardResult);
			if (!isCurrent()) return CombatMoveResult.Irrelevant;
			ApplyClinch();
            return new CombatMoveResult
            {
                MoveWasSuccessful = true,
                AttackerOutcome = attackRoll[CheckDifficulty],
                DefenderOutcome = dodgeCheck[dodgeDifficulty],
                RecoveryDifficulty = RecoveryDifficultySuccess
            };
        }
        else
        {
            string dodgeEmote = Gameworld.CombatMessageManager.GetMessageFor(CharacterTarget, Assailant, null, null,
                BuiltInCombatMoveType.ResistClinch, dodgeCheck[dodgeDifficulty], null);
			if (!isCurrent()) return CombatMoveResult.Irrelevant;
			CharacterTarget.DefensiveAdvantage = 0;
            Assailant.OutputHandler.Handle(
                new EmoteOutput(
                    new Emote(
                        $"{attackEmote}{wardResult?.WardEmotes ?? ""}{string.Format(dodgeEmote, "", TargetBodypart?.FullDescription() ?? "")}"
                            .Fullstop(), Assailant, Assailant, CharacterTarget, null, null,
                        wardResult?.WardWeapon?.Parent), style: OutputStyle.CombatMessage,
                    flags: OutputFlags.InnerWrap));
            ProcessWardFreeAttack(Assailant, CharacterTarget, wardResult);
            return new CombatMoveResult
            {
                AttackerOutcome = attackRoll[CheckDifficulty],
                DefenderOutcome = dodgeCheck[dodgeDifficulty],
                RecoveryDifficulty = RecoveryDifficultyFailure
            };
        }
    }

    private CombatMoveResult ResolveHelplessDefense(string attackEmote, WardResult wardResult, Func<bool> isCurrent)
    {
        Assailant.OutputHandler.Handle(
            new EmoteOutput(
                new Emote($"{attackEmote}{wardResult?.WardEmotes ?? ""}, and $1 $1|are|is unable to stop &0.",
                    Assailant, Assailant,
                    CharacterTarget, null, null, wardResult?.WardWeapon?.Parent), style: OutputStyle.CombatMessage,
                flags: OutputFlags.InnerWrap));
        ProcessWardFreeAttack(Assailant, CharacterTarget, wardResult);
		if (!isCurrent()) return CombatMoveResult.Irrelevant;
		ApplyClinch();
        return new CombatMoveResult
        {
            MoveWasSuccessful = true
        };
    }

	private void ApplyClinch()
	{
		Assailant.AddEffect(new ClinchEffect(Assailant, CharacterTarget));
		CharacterTarget.AddEffect(new ClinchEffect(CharacterTarget, Assailant));
		if (IsManual) Assailant.CombatStrategyMode = CombatStrategyMode.Clinch;
	}
}
