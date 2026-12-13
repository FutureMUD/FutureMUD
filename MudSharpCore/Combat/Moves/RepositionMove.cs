using MudSharp.Body.Position;
using MudSharp.Effects.Interfaces;
using MudSharp.NPC.AI;
using MudSharp.RPG.Checks;

namespace MudSharp.Combat.Moves;

public class RepositionMove : CombatMoveBase
{
    public override string Description { get; } = "Attempting to change position.";
    public override double BaseDelay => 0.1;
    public override double StaminaCost => StandStaminaCost(Gameworld);
    public IPositionState TargetState { get; init; }
    public PositionModifier TargetModifier { get; init; } = PositionModifier.None;
    public IPerceivable TargetTarget { get; init; }
    public IEmote TargetEmote { get; init; }
    public IEmote Emote { get; init; }
	protected override bool IncludeCurrentCombatTarget => false;
	protected virtual bool ReportBlocker => true;
	protected virtual Difficulty RecoveryAfterReposition => Difficulty.Hard;

    public static double StandStaminaCost(IFuturemud gameworld)
    {
        return gameworld.GetStaticDouble("StandMoveStaminaCost");
    }

    public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
    {
		using var commandExecution = CommandExecutionScope.EnterMove(this);
		if (!CanContinueCommand()) return CombatMoveResult.Irrelevant;
		var combat = Assailant.Combat;
		if (combat is null) return Refuse("The fight ended before you could change position.");
		var opposed = InternalResponses(combat).Any(x => x is not (HelplessDefenseMove or TooExhaustedMove));
		if (!CanContinueAfterInternalResponse(combat))
		{
			return ReferenceEquals(Assailant.Combat, combat)
				? CombatMoveResult.Irrelevant
				: Refuse("The fight ended before you could change position.");
		}
		if (opposed)
		{
			return Refuse(TargetState.Upright
				? "Your opponent prevents you from standing up."
				: "Your opponent prevents you from changing position.");
		}
		var positionBlocker = Assailant.EffectsOfType<IPreventPositionChange>().FirstOrDefault(x =>
			x.Applies(Assailant) && x.PreventsChange(Assailant.PositionState, TargetState));
		if (positionBlocker is not null)
		{
			return Refuse(positionBlocker.WhyPreventsChange(Assailant.PositionState, TargetState));
		}
		if (!Assailant.CanMovePosition(TargetState, TargetModifier, TargetTarget, true))
		{
			return Refuse(Assailant.WhyCannotMovePosition(TargetState, TargetModifier, TargetTarget, true));
		}
		if (!Assailant.CanSpendStamina(StaminaCost))
		{
			return Refuse(TargetState.Upright
				? "You are too exhausted to stand up."
				: "You are too exhausted to change position.");
		}
		if (!CanContinueAfterInternalResponse(combat)) return CombatMoveResult.Irrelevant;

		var recovery = RecoveryAfterReposition;
		Assailant.MovePosition(TargetState, TargetModifier, TargetTarget, Emote, TargetEmote, true);
		return new CombatMoveResult
		{
			MoveWasSuccessful = Assailant.PositionState == TargetState &&
			                    Assailant.PositionModifier == TargetModifier && Assailant.PositionTarget == TargetTarget,
			RecoveryDifficulty = recovery
		};
    }

	public override bool UsesStaminaWithResult(CombatMoveResult result) =>
		result.MoveWasSuccessful && base.UsesStaminaWithResult(result);

	private CombatMoveResult Refuse(string reason)
	{
		if (ReportBlocker) Assailant.Send(reason);
		return CombatMoveResult.Irrelevant;
	}
}
