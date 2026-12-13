using MudSharp.Body;
using MudSharp.Body.Traits;
using MudSharp.Character.Heritage;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.NPC.AI;
using MudSharp.RPG.Checks;
using System.Text.RegularExpressions;

namespace MudSharp.Combat.Moves;

public class BreakoutMove : CombatMoveBase
{
	private static readonly Regex LegacyAttackerFormula = new(@"\A\(\(2\*\w+:[0-9]+\)-\(3\*limbs\)\z", RegexOptions.CultureInvariant);
	private TraitExpression _attackerStrengthExpression;
	private TraitExpression _defenderStrengthExpression;
	private readonly IBeingGrappled[] _holds;

    public TraitExpression AttackerStrengthExpression => _attackerStrengthExpression ??= new TraitExpression(
        RepairStockFormula(Gameworld.GetStaticConfiguration("BreakoutAttackerStrengthExpression")),
        Gameworld);

    public TraitExpression DefenderStrengthExpression => _defenderStrengthExpression ??= new TraitExpression(
        Gameworld.GetStaticConfiguration("BreakoutDefenderStrengthExpression") ?? string.Empty,
        Gameworld);

	private static string RepairStockFormula(string formula)
	{
		formula ??= string.Empty;
		return LegacyAttackerFormula.IsMatch(formula) ? formula + ")" : formula;
	}


    public BreakoutMove(ICharacter assailant) : this(assailant, assailant.CombinedEffectsOfType<IBeingGrappled>().ToArray())
    {
    }

    internal BreakoutMove(ICharacter assailant, IBeingGrappled[] holds)
    {
        Assailant = assailant;
		_holds = holds;
    }

    public override string Description => "Attempting to break out of a grapple by pure strength";
	protected override bool IncludeCurrentCombatTarget => false;
	public override bool UsesStaminaWithResult(CombatMoveResult result) => false; // Charged once by the resolver.

    private (Difficulty Breakout, Difficulty Oppose) GetBreakoutDifficulty(ICharacter grappler)
    {
        double attackerStrength =
            AttackerStrengthExpression.EvaluateWith(Assailant, null, TraitBonusContext.BreakoutFromGrapple,
                ("weight", Assailant.Weight),
                ("height", Assailant.Height),
                ("limbs", Assailant.CombinedEffectsOfType<ILimbIneffectiveEffect>()
                    .Count(x => x.Reason == LimbIneffectiveReason.Grappling)));
        double defenderStrength =
            DefenderStrengthExpression.EvaluateWith(grappler, null, TraitBonusContext.OpposeBreakoutFromGrapple,
                ("weight", grappler.Weight),
                ("height", grappler.Height),
                ("limbs", Assailant.CombinedEffectsOfType<ILimbIneffectiveEffect>()
                    .Count(x => x.Reason == LimbIneffectiveReason.Grappling)));

        SizeCategory attackerSize = Assailant.CurrentContextualSize(SizeContext.GrappleAttack);
        SizeCategory defenderSize = Assailant.CurrentContextualSize(SizeContext.GrappleDefense);

        double offset =
            (attackerStrength - defenderStrength) * Gameworld.GetStaticDouble("BreakoutOffsetPerStrengthDifference") +
            (attackerSize - defenderSize) * Gameworld.GetStaticDouble("BreakoutOffsetPerSizeDifference");
        return (Difficulty.Normal.ApplyBonus(offset), Difficulty.Normal.ApplyBonus(-1 * offset));
    }

    public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
    {
		using var commandExecution = CommandExecutionScope.EnterMove(this);
		if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;
		bool HoldIsCurrent(IBeingGrappled hold) => GrappleCombat.HoldIsCurrent(hold, Assailant);
		if (!_holds.Any(HoldIsCurrent)) return Refuse(GrappleCombat.HoldEndedMessage);
		var staminaCost = Gameworld.GetStaticDouble("BreakoutFromGrappleStaminaCost");
		const string exhausted = "You are too exhausted to break free of the grapple.";
		if (!Assailant.CanSpendStamina(staminaCost)) return Refuse(exhausted);
		if (AttackerStrengthExpression.HasErrors() || DefenderStrengthExpression.HasErrors())
		{
			return Refuse("Breakout is unavailable because its strength check is misconfigured.");
		}

        ICheck check = Assailant.Gameworld.GetCheck(CheckType.BreakoutCheck);
        Dictionary<Difficulty, CheckOutcome> result = check.CheckAgainstAllDifficulties(Assailant, Difficulty.Normal, null);
        if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;
        string emote = Gameworld.CombatMessageManager.GetMessageFor(Assailant, null, null, null,
            BuiltInCombatMoveType.Breakout, result[Difficulty.Normal], null);
		if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;

		bool attempted = false;
		bool contested = false;
        bool successes = false;
        foreach (IBeingGrappled grapple in _holds)
        {
			if (!CanContinueCommand()) break;
			if (!HoldIsCurrent(grapple)) continue;
			if (!attempted)
			{
				if (!Assailant.CanSpendStamina(staminaCost)) return Refuse(exhausted);
				CommandExecutionScope.MarkCommitted();
				Assailant.SpendStamina(staminaCost);
				Assailant.OutputHandler.Handle(new EmoteOutput(new Emote(emote, Assailant, Assailant)));
				attempted = true;
			}
			if (!CanContinueCommand()) break;
			if (!HoldIsCurrent(grapple)) continue;
			var holder = grapple.Grappling.CharacterOwner;
            holder.SpendStamina(
                Assailant.Gameworld.GetStaticDouble("OpposeBreakoutFromGrappleStaminaCost"));
            ICheck opponentCheck = Assailant.Gameworld.GetCheck(CheckType.OpposeBreakoutCheck);
            (Difficulty breakoutDifficulty, Difficulty opposeDifficulty) = GetBreakoutDifficulty(holder);
            Dictionary<Difficulty, CheckOutcome> opponentResult = holder.CurrentStamina <= 0.0
                ? CheckOutcome.NotTestedAllDifficulties(CheckType.OpposeBreakoutCheck)
                : opponentCheck.CheckAgainstAllDifficulties(holder, opposeDifficulty, null);

            OpposedOutcome opposed = new(result, opponentResult, breakoutDifficulty, opposeDifficulty);
			if (!CanContinueCommand()) break;
			if (!HoldIsCurrent(grapple)) continue;
			contested = true;
            if (opposed.Outcome == OpposedOutcomeDirection.Proponent ||
                opposed.Outcome == OpposedOutcomeDirection.Stalemate)
            {
                (bool StillGrappled, IEnumerable<ILimb> FreedLimbs) struggleResult = grapple.Grappling.StruggleResult(opposed.Degree);
                if (!struggleResult.StillGrappled)
                {
                    Assailant.OutputHandler.Handle(new EmoteOutput(
                        new Emote($"@ get|gets completely free from $1's grapple!", Assailant, Assailant,
                            grapple.Grappling.Owner), style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
					holder.RemoveEffect(grapple.Grappling, true);
                }
                else
                {
                    Assailant.OutputHandler.Handle(new EmoteOutput(
                        new Emote(
                            $"@ manage|manages to get &0's {struggleResult.FreedLimbs.Select(x => x.Name.ToLowerInvariant()).ListToString()} free from $1's grapple!",
                            Assailant, Assailant, grapple.Grappling.Owner), style: OutputStyle.CombatMessage,
                        flags: OutputFlags.InnerWrap));
                }

                successes = true;
                continue;
            }

            Assailant.OutputHandler.Handle(new EmoteOutput(
                new Emote($"@ don't|doesn't manage to get any limbs free from $1's grapple!", Assailant, Assailant,
                    grapple.Grappling.Owner), style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
        }
		if (!attempted)
		{
			return CanContinueCommand() ? Refuse(GrappleCombat.HoldEndedMessage) : CombatMoveResult.Irrelevant;
		}
		if (!contested && CanContinueCommand()) Assailant.Send("The hold ends as you try to break free.");

        if (CanContinueCommand() && Assailant.Combat == null)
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
            AttackerOutcome = result[Difficulty.Normal],
            DefenderOutcome = Outcome.NotTested,
            MoveWasSuccessful = successes,
            RecoveryDifficulty = Difficulty.Hard
        };
    }

	private CombatMoveResult Refuse(string reason)
	{
		Assailant.Send(reason);
		return CombatMoveResult.Irrelevant;
	}
}
