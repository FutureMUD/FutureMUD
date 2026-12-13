using MudSharp.Combat.Moves;
using MudSharp.Effects.Concrete;
using MudSharp.Movement;

namespace MudSharp.Combat.Strategies;

public class FleeStrategy : StandardMeleeStrategy
{
    protected FleeStrategy()
    {
    }

    public new static FleeStrategy Instance { get; } = new();

    protected override ICombatMove HandleCombatMovement(IPerceiver combatant)
    {
        ICombatMove move;
        if ((move = base.HandleCombatMovement(combatant)) != null)
        {
            return move;
        }

        return combatant is ICharacter ch && CanAttemptFlee(ch) ? new FleeMove { Assailant = ch } : null;
    }

    internal static bool CanAttemptFlee(ICharacter actor) =>
        !actor.EffectsOfType<IRageEffect>().Any(effect => effect.Applies(actor) && effect.IsRaging) &&
        !actor.CombinedEffectsOfType<IBeingGrappled>().Any() &&
        !actor.CombinedEffectsOfType<Dragging.DragTarget>().Any() &&
        actor.CanMove(CanMoveFlags.IgnoreCancellableActionBlockers);

    protected override ICombatMove ResponseToChargeToMelee(ChargeToMeleeMove move, ICharacter defender,
        IPerceiver assailant)
    {
        if (defender.CanSpendStamina(SkirmishResponseMove.MoveStaminaCost(defender)) && !defender.MeleeRange &&
            defender.EffectsOfType<IRageEffect>().All(x => !x.IsSuperRaging))
        {
            return new SkirmishResponseMove { Assailant = defender };
        }

        return base.ResponseToChargeToMelee(move, defender, assailant);
    }

    protected override ICombatMove ResponseToMoveToMelee(MoveToMeleeMove move, ICharacter defender,
        IPerceiver assailant)
    {
        if (defender.CanSpendStamina(SkirmishResponseMove.MoveStaminaCost(defender)) && !defender.MeleeRange &&
            defender.EffectsOfType<IRageEffect>().All(x => !x.IsSuperRaging))
        {
            return new SkirmishResponseMove { Assailant = defender };
        }

        return base.ResponseToMoveToMelee(move, defender, assailant);
    }
}
