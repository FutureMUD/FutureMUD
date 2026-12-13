using MudSharp.Body;
using MudSharp.Effects.Concrete;
using MudSharp.NPC.AI;
using MudSharp.RPG.Checks;
using static MudSharp.Effects.Concrete.Dragging;

namespace MudSharp.Combat.Moves;

public class StruggleMove : CombatMoveBase
{
    public override string Description => "Struggling to break free.";
	internal IBeingGrappled CapturedHold { get; init; }
	protected override bool IncludeCurrentCombatTarget => false;

    public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
    {
		using var commandExecution = CommandExecutionScope.EnterMove(this);
		if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;
        IBeingGrappled grapple = CapturedHold ?? Assailant.CombinedEffectsOfType<IBeingGrappled>().FirstOrDefault();
        if (grapple != null)
        {
            return StruggleFreeFromGrapple(grapple);
        }

        IDragging drag = Assailant.CombinedEffectsOfType<DragTarget>().FirstOrDefault()?.Drag;
        if (drag != null)
        {
            return StruggleFreeFromDrag(drag);
        }

        return CombatMoveResult.Irrelevant;
    }

    private Difficulty GetOpposeStruggleDifficulty(ICharacter struggler)
    {
        Difficulty baseDifficulty = Difficulty.Normal;
        // TODO - effects
        // TODO - merits
        return baseDifficulty;
    }

    private CombatMoveResult StruggleFreeFromGrapple(IBeingGrappled grapple)
    {
		if (!GrappleCombat.HoldIsCurrent(grapple, Assailant))
		{
			Assailant.Send(GrappleCombat.HoldEndedMessage);
			return CombatMoveResult.Irrelevant;
		}
		var staminaCost = Gameworld.GetStaticDouble("StruggleFreeFromGrappleStaminaCost");
		const string exhausted = "You are too exhausted to struggle free of the grapple.";
		if (!Assailant.CanSpendStamina(staminaCost))
		{
			Assailant.Send(exhausted);
			return CombatMoveResult.Irrelevant;
		}
		if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;
		ICheck check = Gameworld.GetCheck(CheckType.StruggleFreeFromGrapple);
		CheckOutcome result = check.Check(Assailant, grapple.StruggleDifficulty, grapple.Grappling.Owner);
		if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;
		if (!GrappleCombat.HoldIsCurrent(grapple, Assailant))
		{
			Assailant.Send(GrappleCombat.HoldEndedMessage);
			return CombatMoveResult.Irrelevant;
		}
		if (!Assailant.CanSpendStamina(staminaCost))
		{
			Assailant.Send(exhausted);
			return CombatMoveResult.Irrelevant;
		}
		CommandExecutionScope.MarkCommitted();
        Assailant.SpendStamina(staminaCost);
		if (!CanContinueCommand()) return RefusedContinuationResult();
		if (!GrappleCombat.HoldIsCurrent(grapple, Assailant)) return ReportInterruptedStruggle();
        grapple.Grappling.CharacterOwner.SpendStamina(
            Assailant.Gameworld.GetStaticDouble("OpposeStruggleFreeFromGrappleStaminaCost"));

        ICheck opponentCheck = Assailant.Gameworld.GetCheck(CheckType.OpposeStruggleFreeFromGrapple);
        CheckOutcome opponentResult = grapple.Grappling.CharacterOwner.CurrentStamina <= 0.0
            ? CheckOutcome.NotTested(CheckType.OpposeStruggleFreeFromGrapple)
            : opponentCheck.Check(grapple.Grappling.CharacterOwner, GetOpposeStruggleDifficulty(Assailant));
		if (!CanContinueCommand()) return RefusedContinuationResult();
		if (!GrappleCombat.HoldIsCurrent(grapple, Assailant)) return ReportInterruptedStruggle();

        OpposedOutcome opposed = new(result, opponentResult);
        if (opposed.Outcome == OpposedOutcomeDirection.Proponent ||
            opposed.Outcome == OpposedOutcomeDirection.Stalemate)
        {
            (bool StillGrappled, IEnumerable<ILimb> FreedLimbs) struggleResult = grapple.Grappling.StruggleResult(opposed.Degree);
            if (!struggleResult.StillGrappled)
            {
                Assailant.OutputHandler.Handle(new EmoteOutput(
                    new Emote($"@ struggle|struggles to break free from $1's grapple and get|gets completely free!",
                        Assailant, Assailant, grapple.Grappling.Owner), style: OutputStyle.CombatMessage,
                    flags: OutputFlags.InnerWrap));
                grapple.Grappling.CharacterOwner.RemoveEffect(grapple.Grappling, true);
            }
            else
            {
                Assailant.OutputHandler.Handle(new EmoteOutput(
                    new Emote(
                        $"@ struggle|struggles to break free from $1's grapple and manage|manages to get &0's {struggleResult.Item2.Select(x => x.Name.ToLowerInvariant()).ListToString()} free!",
                        Assailant, Assailant, grapple.Grappling.Owner), style: OutputStyle.CombatMessage,
                    flags: OutputFlags.InnerWrap));
            }

            return new CombatMoveResult
            {
                AttackerOutcome = result.Outcome,
                DefenderOutcome = opponentResult.Outcome,
                MoveWasSuccessful = true,
                RecoveryDifficulty = Difficulty.Easy
            };
        }

        Assailant.OutputHandler.Handle(new EmoteOutput(
            new Emote($"@ struggle|struggles to break free from $1's grapple, but cannot get free!", Assailant,
                Assailant, grapple.Grappling.Owner), style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
        if (Assailant.Combat == null)
        {
            Assailant.AddEffect(
                new CommandDelay(Assailant, "Struggle",
                    onExpireAction: () =>
                    {
                        Assailant.Send("You feel as if you could try to struggle free of your captors again.");
                    }), TimeSpan.FromSeconds(10));
        }

        return new CombatMoveResult
        {
            AttackerOutcome = result.Outcome,
            DefenderOutcome = opponentResult.Outcome,
            MoveWasSuccessful = false,
            RecoveryDifficulty = Difficulty.Hard
        };
    }

	private CombatMoveResult ReportInterruptedStruggle()
	{
		Assailant.Send("The hold ends as you try to struggle free.");
		return RefusedContinuationResult();
	}

    private CombatMoveResult StruggleFreeFromDrag(IDragging drag)
    {
        Assailant.SpendStamina(Assailant.Gameworld.GetStaticDouble("StruggleFreeFromDragStaminaCost"));

        ICheck struggleCheck = Assailant.Gameworld.GetCheck(CheckType.StruggleFreeFromDrag);
        CheckOutcome result = struggleCheck.Check(Assailant, Difficulty.Normal);
        Outcome opponentResult = Outcome.MajorFail;
        ICheck opponentCheck = Assailant.Gameworld.GetCheck(CheckType.OpposeStruggleFreeFromDrag);
        foreach (Dragger dragger in drag.Draggers)
        {
            if (!dragger.Character.CanSpendStamina(
                    Assailant.Gameworld.GetStaticDouble("OpposeStruggleFreeFromDragStaminaCost")))
            {
                continue;
            }

            dragger.Character.SpendStamina(
                Assailant.Gameworld.GetStaticDouble("OpposeStruggleFreeFromDragStaminaCost"));

            CheckOutcome dResult =
                opponentCheck.Check(dragger.Character, dragger.Aid == null ? Difficulty.Hard : Difficulty.Easy);
            if (dResult.Outcome.CheckDegrees() > opponentResult.CheckDegrees())
            {
                opponentResult = dResult.Outcome;
            }
        }

        OpposedOutcome opposed = new(result.Outcome, opponentResult);
        if (opposed.Outcome == OpposedOutcomeDirection.Proponent)
        {
            Assailant.OutputHandler.Handle(new EmoteOutput(
                new Emote(
                    $"@ struggle|struggles to break free from $1{(drag.Helpers.Any() ? " and &1's helpers" : "")}, and is successful!",
                    Assailant, Assailant, drag.Owner), flags: OutputFlags.InnerWrap));
            drag.RemovalEffect();
            return new CombatMoveResult
            {
                AttackerOutcome = result.Outcome,
                DefenderOutcome = opponentResult,
                MoveWasSuccessful = true,
                RecoveryDifficulty = Difficulty.Normal
            };
        }

        Assailant.OutputHandler.Handle(new EmoteOutput(
            new Emote(
                $"@ struggle|struggles to break free from $1{(drag.Helpers.Any() ? " and &1's helpers" : "")}, but is not successful!",
                Assailant, Assailant, drag.Owner), flags: OutputFlags.InnerWrap));
        if (Assailant.Combat == null)
        {
            Assailant.AddEffect(
                new CommandDelay(Assailant, "Struggle",
                    onExpireAction: () =>
                    {
                        Assailant.Send("You feel as if you could try to struggle free of your captors again.");
                    }), TimeSpan.FromSeconds(10));
        }

        return new CombatMoveResult
        {
            AttackerOutcome = result.Outcome,
            DefenderOutcome = opponentResult,
            MoveWasSuccessful = false,
            RecoveryDifficulty = Difficulty.Normal
        };
    }
}
