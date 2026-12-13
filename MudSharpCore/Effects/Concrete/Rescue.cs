#nullable enable

using MudSharp.Combat;
using MudSharp.Construction;

namespace MudSharp.Effects.Concrete;

public class Rescue : CombatEffectBase, IRescueEffect, IRemoveOnCombatEnd, IAffectProximity
{
    private bool _stopped;

    public Rescue(ICharacter owner, ICharacter target, bool manual = false, IGuardCharacterEffect? guard = null)
        : base(owner, owner.Combat)
    {
        RescueTarget = target;
        IsManual = manual;
        Guard = guard;
    }

    protected override string SpecificEffectType => "Rescue";

    public ICharacter RescueTarget { get; }
    internal bool IsManual { get; }
    internal IGuardCharacterEffect? Guard { get; }
    internal ICombat? Fight => Combat;

    internal void Stop(string? reason = null)
    {
        if (_stopped) return;
        _stopped = true;
        Owner.RemoveEffect(this, true);
        if (IsManual && reason is not null) Owner.Send(reason);
    }

    public override void RemovalEffect()
    {
        base.RemovalEffect();
        if (_stopped) return;
        _stopped = true;
        if (IsManual) Owner.Send(RescueCombat.FightEnded);
    }

    public override string Describe(IPerceiver voyeur)
    {
        return $"Attempting to rescue {RescueTarget.HowSeen(voyeur)}.";
    }

    public (bool Affects, Proximity Proximity) GetProximityFor(IPerceivable thing)
    {
        if (RescueTarget == thing)
        {
            return (true, Proximity.Immediate);
        }

        return (false, Proximity.Unapproximable);
    }
}