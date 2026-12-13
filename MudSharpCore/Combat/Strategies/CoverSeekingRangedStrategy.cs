using MudSharp.Body.Position;
using MudSharp.Combat.Moves;

namespace MudSharp.Combat.Strategies;

public abstract class CoverSeekingRangedStrategy : RangeBaseStrategy
{
    protected virtual bool PreferBeingAbleToFireWeaponOverCover => true;
    protected virtual bool RequireMovingCover => false;

    protected virtual bool RequireUprightCover => true;

    protected CombatantCover ScoutCover(ICharacter ch)
    {
        IPositionState minimum = null;
        if (PreferBeingAbleToFireWeaponOverCover)
        {
            foreach (var weapon in GetReadyRangedWeapons(ch).Concat(GetNotReadyButLoadableWeapons(ch)))
            {
                var position = weapon.WeaponType.MinimumFiringPosition;
                if (position is not null && (minimum is null || position.CompareTo(minimum) == PositionHeightComparison.Higher))
                {
                    minimum = position;
                }
            }
        }

        return TakeCover.GetCoverFor(ch, RequireMovingCover, minimum, RequireUprightCover);
    }

    protected override ICombatMove HandleCombatMovement(IPerceiver combatant)
    {
        ICombatMove move;
        if ((move = base.HandleCombatMovement(combatant)) != null)
        {
            return move;
        }

        if (combatant.CombatSettings.MovementManagement == AutomaticMovementSettings.FullyManual)
        {
            return null;
        }

        if (combatant is ICharacter ch)
        {
            if (ch.Cover == null && TakeCover.WhyCannotSeekCover(ch) is null)
            {
                CombatantCover cover = ScoutCover(ch);
                if (cover != null)
                {
                    var takeCover = new TakeCover(ch, cover) { RequireMovingCover = RequireMovingCover };
                    return ch.CanSpendStamina(takeCover.StaminaCost) ? takeCover : null;
                }
            }
        }

        return null;
    }
}
