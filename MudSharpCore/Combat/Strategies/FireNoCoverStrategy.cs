using MudSharp.Combat.Moves;

namespace MudSharp.Combat.Strategies;

public class FireNoCoverStrategy : RangeBaseStrategy
{
    protected FireNoCoverStrategy()
    {
    }

    public static FireNoCoverStrategy Instance { get; } = new();

    #region Overrides of StandardRangedStrategy

    public override CombatStrategyMode Mode => CombatStrategyMode.FireNoCover;

    protected override ICombatMove ResponseToChargeToMelee(ChargeToMeleeMove move, ICharacter defender,
        IPerceiver assailant)
    {
        var weapon = GetReadyRangedWeapons(defender).FirstOrDefault(x => x.CanFireFromPosition(defender.PositionState));
        if (!defender.IsEngagedInMelee && weapon is not null)
        {
            return new StandAndFireMove(defender, assailant as ICharacter, weapon);
        }

        return base.ResponseToChargeToMelee(move, defender, assailant);
    }

    protected override ICombatMove CheckWeaponryLoadout(ICharacter ch)
    {
        if (ch.CombatSettings.WeaponUsePercentage > 0.0 && ch.Race.CombatSettings.CanUseWeapons)
        {
            return ch.Body.WieldedItems.IncludingFirearmAttachments().Any(x =>
                x.GetItemType<IRangedWeapon>() is IRangedWeapon rw &&
                ch.CombatSettings.ClassificationsAllowed.Contains(rw.Classification) &&
                (rw.ReadyToFire || (!rw.IsLoaded && rw.CanLoad(ch, true)) || (!rw.IsReadied && rw.CanReady(ch))))
                ? null
                : AttemptGetRangedWeapon(ch) ?? base.CheckWeaponryLoadout(ch);
        }

        return base.CheckWeaponryLoadout(ch);
    }

    #endregion
}
