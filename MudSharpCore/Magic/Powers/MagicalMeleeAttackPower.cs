
namespace MudSharp.Magic.Powers;

public abstract class MagicalMeleeAttackPower : MagicPowerBase
{
    public override string PowerType => "Magical Melee Attack";
    public MagicalMeleeAttackPower(Models.MagicPower power, IFuturemud gameworld) : base(power, gameworld)
    {
    }

    public override IEnumerable<string> Verbs => Enumerable.Empty<string>();
}
