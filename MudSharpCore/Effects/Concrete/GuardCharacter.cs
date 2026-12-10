using MudSharp.Construction;

namespace MudSharp.Effects.Concrete;

public class GuardCharacter : Effect, IGuardCharacterEffect, IAffectProximity
{
    private readonly List<ICharacter> _targets = new();

    public GuardCharacter(ICharacter owner, params ICharacter[] targets) : base(owner)
    {
        foreach (var target in targets)
        {
            AddTarget(target);
        }
    }

    public (bool Affects, Proximity Proximity) GetProximityFor(IPerceivable thing)
    {
        if (_targets.Contains(thing))
        {
            return (true, Proximity.Immediate);
        }

        return (false, Proximity.Unapproximable);
    }

    public bool Interdicting { get; set; }

    protected override string SpecificEffectType => "Guard Character";
    public IEnumerable<ICharacter> Targets => _targets;

    public void AddTarget(ICharacter target)
    {
        if (!_targets.Contains(target))
        {
            _targets.Add(target);
            target.OnQuit += Target_OnQuit;
            target.OnDeath += Target_OnDeath;
            target.OnDeleted += Target_OnDeleted;
        }
    }

    public void RemoveTarget(ICharacter target)
    {
        if (!_targets.Remove(target)) return;
        ReleaseEvents(target);
        if (_targets.Count == 0) Owner.RemoveEffect(this, true);
    }

    public override void RemovalEffect()
    {
        foreach (var target in Targets.ToArray())
        {
            ReleaseEvents(target);
        }

        _targets.Clear();
    }

    public override string Describe(IPerceiver voyeur)
    {
        return
            $"Guarding {Targets.Select(x => x.HowSeen(voyeur)).ListToString()}{(Interdicting ? " and interposing" : "")}.";
    }

    private void ReleaseEvents(ICharacter target)
    {
        target.OnQuit -= Target_OnQuit;
        target.OnDeleted -= Target_OnDeleted;
        target.OnDeath -= Target_OnDeath;
        Owner.RemoveAllEffects(x => x is PassiveInterdiction.PassivelyInterceding protection &&
                                    ReferenceEquals(protection.GuardSource, this) && protection.Target == target, true);
        foreach (var rescue in Owner.EffectsOfType<Rescue>()
                     .Where(x => ReferenceEquals(x.Guard, this) && ReferenceEquals(x.RescueTarget, target)).ToArray())
        {
            rescue.Stop();
        }
    }

    private void Target_OnDeleted(IPerceivable owner)
    {
        RemoveTarget((ICharacter)owner);
    }

    private void Target_OnDeath(IPerceivable owner)
    {
        RemoveTarget((ICharacter)owner);
    }

    private void Target_OnQuit(IPerceivable owner)
    {
        RemoveTarget((ICharacter)owner);
    }

    public bool ShouldRemove(IAffectedByChangeInGuarding newEffect)
    {
        if (newEffect == this)
        {
            return false;
        }

        return true;
    }
}
