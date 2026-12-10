using MudSharp.Effects.Concrete;
using MudSharp.NPC.AI;
using MudSharp.RPG.Checks;

namespace MudSharp.Combat.Moves;

public class InterposeMove : CombatMoveBase
{
    public override string Description => "Attempting to interpose between ranged attacks.";

    public override double BaseDelay => 0.1;
    protected override bool IncludeCurrentCombatTarget => false;

    public IPerceivable Target { get; }
    public IGuardCharacterEffect GuardSource { get; }

    public InterposeMove(ICharacter assailant, IPerceivable target, IGuardCharacterEffect guardSource = null)
    {
        Assailant = assailant;
        Target = target;
        GuardSource = guardSource;
    }

    public override CombatMoveResult ResolveMove(ICombatMove defenderMove)
    {
        using var commandExecution = CommandExecutionScope.EnterMove(this);
        if (!CanContinueCommand() || !PassiveInterdiction.PassivelyInterceding.HasValidGuard(Assailant, Target, GuardSource) ||
            PassiveInterdiction.PassivelyInterceding.WhyCannotInterpose(Assailant, Target) != null ||
            (GuardSource is not null && !HasIncomingThreat(Assailant, Target)) || !CanContinueCommand())
        {
            return CombatMoveResult.Irrelevant;
        }

        CommandExecutionScope.MarkCommitted();
        Assailant.AddEffect(new PassiveInterdiction.PassivelyInterceding(Assailant, Target, GuardSource));
        Assailant.OutputHandler.Handle(new EmoteOutput(
            new Emote(Gameworld.GetStaticString("PassiveInterdictionEmote"), Assailant, Assailant, Target),
            style: OutputStyle.CombatMessage, flags: OutputFlags.InnerWrap));
        return new CombatMoveResult { MoveWasSuccessful = true, RecoveryDifficulty = Difficulty.Automatic };
    }

    internal static bool HasIncomingThreat(ICharacter guard, IPerceivable ally) =>
        guard.Combat?.Combatants.ToArray().Any(x => x != guard && x.Aim?.Target == ally && guard.CanSee(x)) == true;
}
