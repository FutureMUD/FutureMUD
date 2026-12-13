using MudSharp.RPG.Checks;

namespace MudSharp.Combat.Moves;

public class MoveToMeleeMove : MeleeApproachMove
{
    public override string Description => "Moving into melee range";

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
        return gameworld.GetStaticDouble("MoveToMeleeStaminaCost");
    }

    public static double MoveStaminaCost(ICharacter assailant)
    {
        return BaseStaminaCost(assailant.Gameworld) * CombatBase.GraceMoveStaminaMultiplier(assailant);
    }

    public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
    {
		using var commandExecution = MudSharp.NPC.AI.CommandExecutionScope.EnterMove(this);
		if (!TryBeginApproach(out var target)) return CombatMoveResult.Irrelevant;

        ICombatMove response = defenderMove;
		if (response is not null && !ReferenceEquals(response.Assailant, target))
		{
			return RefuseApproach("You cannot find an opening to move into melee.");
		}
		if (response is (SkirmishAndFire or StandAndFireMove) &&
		    !ReferenceEquals(((CombatMoveBase)response).PrimaryTarget, Assailant))
		{
			return RefuseApproach("You cannot find an opening to move into melee.");
		}

        if (response is SkirmishResponseMove skirmish)
        {
            return HandleSkirmish(target, skirmish);
        }

        if (response is SkirmishAndFire skirmishAndFire)
        {
			skirmishAndFire.BeginApproachShot();
			CombatMoveResult approachResult = HandleSkirmish(target, skirmishAndFire);
			if (ReferenceEquals(approachResult, CombatMoveResult.Irrelevant)) return approachResult;
			if (approachResult.MoveWasSuccessful) MudSharp.NPC.AI.CommandExecutionScope.MarkCommitted();
			ResolveReactionShot(skirmishAndFire, false);
			return approachResult.MoveWasSuccessful
				? new CombatMoveResult { MoveWasSuccessful = ApproachIsCurrent(target) && Assailant.MeleeRange }
				: approachResult;
        }

        if (response is StandAndFireMove standAndFire)
        {
			standAndFire.BeginApproachShot();
            if (!ApproachIsCurrent(target)) return RefuseApproach("Your target is no longer available to approach.");
			string message = Gameworld.CombatMessageManager.GetMessageFor(Assailant, target, null, null,
				BuiltInCombatMoveType.MoveToMelee, Outcome.NotTested, null);
			if (!ApproachIsCurrent(target)) return RefuseApproach("Your target is no longer available to approach.");
			if (!TryEnterMeleeRange(target)) return RefuseApproach("You can no longer reach your target.");
			MudSharp.NPC.AI.CommandExecutionScope.MarkCommitted();
			Assailant.OutputHandler.Handle(new EmoteOutput(new Emote(message, Assailant, Assailant, target),
				style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
			if (!ApproachIsCurrent(target)) return RefuseApproach("Your target is no longer available to approach.");
			ResolveReactionShot(standAndFire, false);
			return new CombatMoveResult { MoveWasSuccessful = ApproachIsCurrent(target) && Assailant.MeleeRange };
        }

        if (response == null || response is HelplessDefenseMove)
        {
            // Unopposed - they may already be engaged in melee or just be ambivalent
            return EnterMeleeAndReport(target, Outcome.NotTested);
        }

		return RefuseApproach("You cannot find an opening to move into melee.");
    }

	private CombatMoveResult EnterMeleeAndReport(ICharacter target, Outcome outcome)
	{
		string message = Gameworld.CombatMessageManager.GetMessageFor(Assailant, target, null, null,
			BuiltInCombatMoveType.MoveToMelee, outcome, null);
		if (!ApproachIsCurrent(target)) return RefuseApproach("Your target is no longer available to approach.");
		if (!TryEnterMeleeRange(target)) return RefuseApproach("You can no longer reach your target.");
		Assailant.OutputHandler.Handle(new EmoteOutput(new Emote(message, Assailant, Assailant, target),
			style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
		if (!ApproachIsCurrent(target)) return RefuseApproach("Your target is no longer available to approach.");
		return new CombatMoveResult { MoveWasSuccessful = true };
	}

    private CombatMoveResult HandleSkirmish(ICharacter target, ICombatMove response)
    {
        if (response == null || response is HelplessDefenseMove || target.CurrentSpeed == null)
        {
			return EnterMeleeAndReport(target, Outcome.MajorPass);
        }

		if (response is SkirmishAndFire reaction)
		{
			if (!reaction.TryCommitApproachSkirmish()) return EnterMeleeAndReport(target, Outcome.MajorPass);
			MudSharp.NPC.AI.CommandExecutionScope.MarkCommitted();
		}

		if (ContestSkirmish(target) is not { } pursuit) return RefuseApproach("Your target is no longer available to approach.");
		if (pursuit.Caught) return EnterMeleeAndReport(target, Outcome.MajorPass);

		string failureMessage = Gameworld.CombatMessageManager.GetFailMessageFor(Assailant, target, null, null,
			BuiltInCombatMoveType.MoveToMelee, Outcome.MajorFail, null);
		if (!ApproachIsCurrent(target)) return RefuseApproach("Your target is no longer available to approach.");
		Assailant.OutputHandler.Handle(new EmoteOutput(new Emote(failureMessage, Assailant, Assailant, target),
			style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
		if (!ApproachIsCurrent(target)) return RefuseApproach("Your target is no longer available to approach.");
		if (pursuit.CanWithdraw) WithdrawFromSkirmish(target);

        return new CombatMoveResult
        {
            MoveWasSuccessful = false,
            RecoveryDifficulty = Difficulty.Normal
        };
    }
}
