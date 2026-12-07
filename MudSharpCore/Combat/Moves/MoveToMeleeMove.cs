using MudSharp.Body.Position;
using MudSharp.Construction.Boundary;
using MudSharp.Movement;
using MudSharp.RPG.Checks;
using MudSharp.Vehicles;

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
			skirmishAndFire.BeginApproachReaction();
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
			standAndFire.BeginApproachReaction();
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

        ICharacter assailantMover = Assailant.GetCombatMover();
        IPositionState assailantPosition = assailantMover.PositionState;
        bool assailantHadSpeed = assailantMover.CurrentSpeeds.TryGetValue(assailantPosition, out IMoveSpeed oldAssailantSpeed);
        IMoveSpeed assailantTempSpeed =
                    assailantMover.Speeds.Where(x => x.Position == assailantPosition).FirstMin(x => x.Multiplier);
        if (assailantTempSpeed != null)
        {
            assailantMover.CurrentSpeeds[assailantPosition] = assailantTempSpeed;
        }

        double speed = Assailant.ApplyMovementSpeedCheck(assailantMover.MoveSpeed(null), false);

        if (assailantTempSpeed != null)
        {
            if (assailantHadSpeed)
            {
                assailantMover.CurrentSpeeds[assailantPosition] = oldAssailantSpeed;
            }
            else
            {
                assailantMover.CurrentSpeeds.Remove(assailantPosition);
            }
        }
		if (!ApproachIsCurrent(target)) return RefuseApproach("Your target is no longer available to approach.");

        ICharacter targetMover = target.GetCombatMover();
        IPositionState targetPosition = targetMover.PositionState;
        bool targetHadSpeed = targetMover.CurrentSpeeds.TryGetValue(targetPosition, out IMoveSpeed oldTargetSpeed);
        IMoveSpeed targetTempSpeed =
                    targetMover.Speeds.Where(x => x.Position == targetPosition).FirstMin(x => x.Multiplier);
        if (targetTempSpeed != null)
        {
            targetMover.CurrentSpeeds[targetPosition] = targetTempSpeed;
        }
        double moveTypeMultiplier;
        double locationMultiplier = target.CombatSettings.SkirmishToOtherLocations && target.Movement == null &&
                targetMover.Movement == null
                ? 1.0
                : 1.25;
        switch (target.CombatSettings.PreferredMeleeMode)
        {
            case CombatStrategyMode.Skirmish:
            case CombatStrategyMode.Swooper:
                moveTypeMultiplier = 1.25;
                break;
            case CombatStrategyMode.FullSkirmish:
                moveTypeMultiplier = 1.0;
                break;
            case CombatStrategyMode.Flee:
                moveTypeMultiplier = 1.0;
                break;
            default:
                moveTypeMultiplier = 1.5;
                break;
        }

        double targetBaseSpeed = target.ApplyMovementSpeedCheck(targetMover.MoveSpeed(null), true);
        double targetspeed = targetBaseSpeed * moveTypeMultiplier * locationMultiplier;

        if (targetTempSpeed != null)
        {
            if (targetHadSpeed)
            {
                targetMover.CurrentSpeeds[targetPosition] = oldTargetSpeed;
            }
            else
            {
                targetMover.CurrentSpeeds.Remove(targetPosition);
            }
        }
		if (!ApproachIsCurrent(target)) return RefuseApproach("Your target is no longer available to approach.");

        if (speed <= targetspeed)
        {
			return EnterMeleeAndReport(target, Outcome.MajorPass);
        }

		string failureMessage = Gameworld.CombatMessageManager.GetFailMessageFor(Assailant, target, null, null,
			BuiltInCombatMoveType.MoveToMelee, Outcome.MajorFail, null);
		if (!ApproachIsCurrent(target)) return RefuseApproach("Your target is no longer available to approach.");
		Assailant.OutputHandler.Handle(new EmoteOutput(new Emote(failureMessage, Assailant, Assailant, target),
			style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
		if (!ApproachIsCurrent(target)) return RefuseApproach("Your target is no longer available to approach.");
        if (target.CombatSettings.SkirmishToOtherLocations && target.Movement == null && targetMover.Movement == null &&
            speed <= targetspeed * 1.25)
        {
			var exits = target.Location.ExitsFor(target).ToArray();
			IRoomExit exit = exits.Where(x => target.CanCross(x).Success && ApproachIsCurrent(target)).GetRandomElement();
            if (exit != null)
            {
				if (!ApproachIsCurrent(target)) return RefuseApproach("Your target is no longer available to approach.");
				var combat = target.Combat;
                target.Move(exit, new Emote("fleeing from $0", target, Assailant));
                foreach (
                    ICharacter other in
                    combat.Combatants.OfType<ICharacter>()
                          .Where(
                              x =>
                                  ReferenceEquals(target.Combat, combat) && ReferenceEquals(x.Combat, combat) &&
                                  x.ColocatedWith(target) && x.CombatTarget == target &&
                                  x.CombatSettings.PursuitMode == PursuitMode.AlwaysPursue && x.Movement == null)
                          .ToList())
                {
					if (!ReferenceEquals(target.Combat, combat) || !CanContinueCommand()) break;
                    other.Move(exit, new Emote("pursuing $0", other, target));
                }
            }
        }

        return new CombatMoveResult
        {
            MoveWasSuccessful = false,
            RecoveryDifficulty = Difficulty.Normal
        };
    }
}
