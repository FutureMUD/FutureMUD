using MudSharp.Body;
using MudSharp.Character.Heritage;
using MudSharp.Effects.Concrete;
using MudSharp.RPG.Checks;
using MudSharp.Vehicles;

namespace MudSharp.Combat.Moves;

public class InitiateGrappleMove : NaturalAttackMove
{
	private readonly IBody _targetBody;
	private readonly IBody _assailantBody;
	private ICombat _combat;
	protected override bool IncludeCurrentCombatTarget => false;
    public ICharacter CharacterTarget { get; }
    public override CheckType Check => CheckType.InitiateGrapple;

    public InitiateGrappleMove(ICharacter owner, INaturalAttack attack, ICharacter target) : base(owner, attack, target)
    {
        CharacterTarget = target;
		_assailantBody = owner.Body;
		_targetBody = target.Body;
    }

	internal override bool CanResolveInCombat(ICombat combat) => TargetIsCurrent(combat);

	private bool TargetIsCurrent(ICombat combat) => ReferenceEquals(Assailant.Body, _assailantBody) &&
		ReferenceEquals(CharacterTarget.Body, _targetBody) &&
		ClinchCombat.TargetIsPresent(Assailant, CharacterTarget, combat) &&
		(ClinchCombat.HasClinch(Assailant, CharacterTarget) || AuxiliaryMove.CanReachTarget(Assailant, CharacterTarget));

	public override bool UsesStaminaWithResult(CombatMoveResult result) =>
		!ReferenceEquals(result, CombatMoveResult.Irrelevant) && base.UsesStaminaWithResult(result);

    public override string Description => "Attempting to initiate a grapple";

    public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
    {
		using var commandExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterMove(this);
		_combat = Assailant.Combat;
		bool IsCurrent() => CanContinueCommand() && CanResolveInCombat(_combat);
		bool FromTarget(ICombatMove response) => response is null || ReferenceEquals(response.Assailant, CharacterTarget);
		if (!IsCurrent() || !FromTarget(defenderMove)) return CombatMoveResult.Irrelevant;
		defenderMove = MagicDefenseMove.Revalidate(defenderMove, this);
		if (!IsCurrent() || !FromTarget(defenderMove)) return CombatMoveResult.Irrelevant;
        if (!VehicleCombatService.Instance.CanCrossVehicleBoundary(Assailant, CharacterTarget, false, false, out _))
		{
			return CombatMoveResult.Irrelevant;
		}
        if (defenderMove == null)
        {
            defenderMove = new HelplessDefenseMove { Assailant = CharacterTarget };
        }
		if (defenderMove is not (HelplessDefenseMove or DodgeMove or CounterGrappleMove or MagicDefenseMove))
			return CombatMoveResult.Irrelevant;

        GameItems.SizeCategory attackerSize = Assailant.CurrentContextualSize(SizeContext.GrappleAttack);
        GameItems.SizeCategory defenderSize = Assailant.CurrentContextualSize(SizeContext.GrappleDefense);

        double offset = (attackerSize - defenderSize) *
                     Gameworld.GetStaticDouble("InitiateGrappleOffsetPerSizeDifference");
        Difficulty attackerDifficulty = CheckDifficulty.ApplyBonus(offset);
        Dictionary<Difficulty, CheckOutcome> attackRoll = CombatCheck.For(Gameworld, Check)
                                  .CheckAgainstAllDifficulties(Assailant, attackerDifficulty, null, CharacterTarget,
                                      Assailant.OffensiveAdvantage);
        string attackEmote =
            string.Format(
                      Gameworld.CombatMessageManager.GetMessageFor(Assailant, CharacterTarget, null, Attack,
                          BuiltInCombatMoveType.InitiateGrapple, attackRoll[attackerDifficulty], null),
                      Bodypart.FullDescription())
                  .Replace("@hand", Bodypart.Alignment.LeftRightOnly().Describe().ToLowerInvariant());
		if (!IsCurrent()) return CombatMoveResult.Irrelevant;

        if (defenderMove is MagicDefenseMove magicalDefense)
        {
			if (magicalDefense.TryDefend(this, attackRoll[attackerDifficulty], out var magicResult,
				    () => TargetIsCurrent(_combat)))
			{
				if (IsCurrent()) WorsenCombatPosition(CharacterTarget, Assailant);
				return magicResult;
			}
			if (!IsCurrent()) return CombatMoveResult.Irrelevant;
			defenderMove = new HelplessDefenseMove { Assailant = magicalDefense.Assailant };
        }

        if (defenderMove is HelplessDefenseMove)
        {
            return ResolveMoveHelpless(defenderMove, attackRoll, attackEmote, attackerDifficulty, IsCurrent);
        }

        if (defenderMove is DodgeMove)
        {
            return ResolveMoveDodge(defenderMove, attackRoll, attackEmote, offset, attackerDifficulty, IsCurrent);
        }

        if (defenderMove is CounterGrappleMove)
        {
            return ResolveMoveCounter(defenderMove, attackRoll, attackEmote, offset, attackerDifficulty, IsCurrent);
        }

		return CombatMoveResult.Irrelevant;
    }

    private CombatMoveResult ResolveMoveCounter(ICombatMove defenderMove,
        IReadOnlyDictionary<Difficulty, CheckOutcome> attackRoll, string attackEmote, double offset,
        Difficulty attackerDifficulty, Func<bool> isCurrent)
    {
        Difficulty defenderDifficulty = Attack.Profile.BaseParryDifficulty.ApplyBonus(-1 * offset);
        Dictionary<Difficulty, CheckOutcome> counterCheck = CombatCheck.For(Gameworld, defenderMove.Check)
                                    .CheckAgainstAllDifficulties(CharacterTarget, defenderDifficulty, null, Assailant,
                                        CharacterTarget.DefensiveAdvantage -
                                        GetPositionPenalty(Assailant.GetFacingFor(CharacterTarget)));
        OpposedOutcome result = new(attackRoll, counterCheck, attackerDifficulty, defenderDifficulty);

        if (result.Outcome == OpposedOutcomeDirection.Proponent || result.Outcome == OpposedOutcomeDirection.Stalemate)
        {
            string counterEmote = Gameworld.CombatMessageManager.GetFailMessageFor(CharacterTarget, Assailant,
                null, Attack,
                BuiltInCombatMoveType.CounterGrapple, counterCheck[defenderDifficulty], Bodypart);
			if (!isCurrent()) return CombatMoveResult.Irrelevant;
            Assailant.OutputHandler.Handle(new EmoteOutput(
                new Emote($"{attackEmote}{counterEmote}", Assailant, Assailant, CharacterTarget),
                style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
            if (!isCurrent()) return CombatMoveResult.Irrelevant;
            WorsenCombatPosition(CharacterTarget, Assailant);
            if (!isCurrent()) return CombatMoveResult.Irrelevant;
            CharacterTarget.DefensiveAdvantage = 0;
            MudSharp.NPC.AI.CommandExecutionScope.MarkCommitted();
            Grappling effect = new(Assailant, CharacterTarget);
            Assailant.AddEffect(effect);
            return new CombatMoveResult
            {
                AttackerOutcome = attackRoll[attackerDifficulty],
                DefenderOutcome = counterCheck[defenderDifficulty],
                MoveWasSuccessful = true,
                RecoveryDifficulty = RecoveryDifficultySuccess
            };
        }
        else
        {
            string counterEmote = Gameworld.CombatMessageManager.GetMessageFor(CharacterTarget, Assailant,
                null, Attack,
                BuiltInCombatMoveType.CounterGrapple, counterCheck[defenderDifficulty], Bodypart);
			if (!isCurrent()) return CombatMoveResult.Irrelevant;
            Assailant.OutputHandler.Handle(new EmoteOutput(
                new Emote($"{attackEmote}{counterEmote}", Assailant, Assailant, CharacterTarget),
                style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
            if (!isCurrent()) return CombatMoveResult.Irrelevant;
            WorsenCombatPosition(CharacterTarget, Assailant);
            if (!isCurrent()) return CombatMoveResult.Irrelevant;
            CharacterTarget.DefensiveAdvantage = 0;
            MudSharp.NPC.AI.CommandExecutionScope.MarkCommitted();
            Grappling effect = new(CharacterTarget, Assailant);
            CharacterTarget.AddEffect(effect);
            return new CombatMoveResult
            {
                AttackerOutcome = attackRoll[attackerDifficulty],
                DefenderOutcome = counterCheck[defenderDifficulty],
                MoveWasSuccessful = false,
                RecoveryDifficulty = RecoveryDifficultyFailure
            };
        }
    }

    private CombatMoveResult ResolveMoveDodge(ICombatMove defenderMove,
        IReadOnlyDictionary<Difficulty, CheckOutcome> attackRoll, string attackEmote, double offset,
        Difficulty attackerDifficulty, Func<bool> isCurrent)
    {
        Difficulty defenderDifficulty = Attack.Profile.BaseDodgeDifficulty.ApplyBonus(-1 * offset);
        Dictionary<Difficulty, CheckOutcome> dodgeCheck = CombatCheck.For(Gameworld, defenderMove.Check)
                                  .CheckAgainstAllDifficulties(CharacterTarget, defenderDifficulty, null, Assailant,
                                      CharacterTarget.DefensiveAdvantage -
                                      GetPositionPenalty(Assailant.GetFacingFor(CharacterTarget)));
        OpposedOutcome result = new(attackRoll, dodgeCheck, attackerDifficulty, defenderDifficulty);

        if (result.Outcome == OpposedOutcomeDirection.Proponent)
        {
            string dodgeEmote = Gameworld.CombatMessageManager.GetFailMessageFor(CharacterTarget, Assailant,
                null, Attack,
                BuiltInCombatMoveType.DodgeGrapple, dodgeCheck[defenderDifficulty], Bodypart);
			if (!isCurrent()) return CombatMoveResult.Irrelevant;
            Assailant.OutputHandler.Handle(new EmoteOutput(
                new Emote($"{attackEmote}{dodgeEmote}", Assailant, Assailant, CharacterTarget),
                style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
            if (!isCurrent()) return CombatMoveResult.Irrelevant;
            WorsenCombatPosition(CharacterTarget, Assailant);
            if (!isCurrent()) return CombatMoveResult.Irrelevant;
            CharacterTarget.DefensiveAdvantage = 0;
            MudSharp.NPC.AI.CommandExecutionScope.MarkCommitted();
            Grappling effect = new(Assailant, CharacterTarget);
            Assailant.AddEffect(effect);
            return new CombatMoveResult
            {
                AttackerOutcome = attackRoll[attackerDifficulty],
                DefenderOutcome = dodgeCheck[defenderDifficulty],
                MoveWasSuccessful = true,
                RecoveryDifficulty = RecoveryDifficultySuccess
            };
        }
        else
        {
            string dodgeEmote = Gameworld.CombatMessageManager.GetMessageFor(CharacterTarget, Assailant,
                null, Attack,
                BuiltInCombatMoveType.DodgeGrapple, dodgeCheck[defenderDifficulty], Bodypart);
			if (!isCurrent()) return CombatMoveResult.Irrelevant;
            Assailant.OutputHandler.Handle(new EmoteOutput(
                new Emote($"{attackEmote}{dodgeEmote}", Assailant, Assailant, CharacterTarget),
                style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
            if (!isCurrent()) return CombatMoveResult.Irrelevant;
            WorsenCombatPosition(CharacterTarget, Assailant);
            if (!isCurrent()) return CombatMoveResult.Irrelevant;
            CharacterTarget.DefensiveAdvantage = 0;
            return new CombatMoveResult
            {
                AttackerOutcome = attackRoll[attackerDifficulty],
                DefenderOutcome = dodgeCheck[defenderDifficulty],
                MoveWasSuccessful = false,
                RecoveryDifficulty = RecoveryDifficultyFailure
            };
        }
    }

    private CombatMoveResult ResolveMoveHelpless(ICombatMove defenderMove,
        IReadOnlyDictionary<Difficulty, CheckOutcome> attackRoll, string attackEmote, Difficulty attackerDifficulty,
        Func<bool> isCurrent)
    {
        OpposedOutcome result = new(attackRoll[attackerDifficulty], Outcome.NotTested);
        Assailant.OutputHandler.Handle(
            new EmoteOutput(
                new Emote($"{attackEmote}, and #1 %1|are|is successfully engaged in a grapple!",
                    Assailant, Assailant, CharacterTarget, null), style: OutputStyle.CombatMessage,
                flags: OutputFlags.InnerWrap));
        if (!isCurrent()) return CombatMoveResult.Irrelevant;
        WorsenCombatPosition(CharacterTarget, Assailant);
        if (!isCurrent()) return CombatMoveResult.Irrelevant;
        MudSharp.NPC.AI.CommandExecutionScope.MarkCommitted();
        Grappling effect = new(Assailant, CharacterTarget);
        Assailant.AddEffect(effect);
        return new CombatMoveResult
        {
            AttackerOutcome = attackRoll[attackerDifficulty],
            DefenderOutcome = Outcome.NotTested,
            MoveWasSuccessful = true,
            RecoveryDifficulty = RecoveryDifficultySuccess
        };
    }
}
