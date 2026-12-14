using MudSharp.Construction;
using MudSharp.RPG.Checks;

namespace MudSharp.Effects.Concrete;

public class WatchMaster : Effect, IEffectSubtype, ICheckBonusEffect
{
    public List<IRoom> SpiedRooms { get; } = new();
    public List<Watch> WatchEffects { get; } = new();
    public ICharacter CharacterOwner { get; }

    public WatchMaster(ICharacter owner, IFutureProg applicabilityProg = null) : base(owner, applicabilityProg)
    {
        CharacterOwner = owner;
    }

    protected override string SpecificEffectType => "WatchMaster";

    public void RemoveSpiedRoom(IRoom room)
    {
        var effects = WatchEffects.Where(x => ReferenceEquals(x.Owner, room)).ToArray();
        SpiedRooms.RemoveAll(x => ReferenceEquals(x, room));
        foreach (var effect in effects)
        {
            room.RemoveEffect(effect, true);
            DetachWatch(effect);
        }

        if (!SpiedRooms.Any())
        {
            CharacterOwner.RemoveEffect(this, true);
        }
    }

    internal void DetachWatch(Watch effect)
    {
        WatchEffects.Remove(effect);
        if (!WatchEffects.Any(x => ReferenceEquals(x.Owner, effect.Owner)))
        {
            SpiedRooms.RemoveAll(x => ReferenceEquals(x, effect.Owner));
        }
    }

    public void AddSpiedRoom(IRoom room)
    {
        if (SpiedRooms.Contains(room))
        {
            return;
        }

        SpiedRooms.Add(room);
        Watch effect = new(room, CharacterOwner);
        room.AddEffect(effect);
        WatchEffects.Add(effect);
    }

    public override void RemovalEffect()
    {
        foreach (var effect in WatchEffects.ToArray())
        {
            if (effect.Owner is IRoom room)
            {
                room.RemoveEffect(effect, true);
            }

            DetachWatch(effect);
        }

        SpiedRooms.Clear();
    }

    public override string Describe(IPerceiver voyeur)
    {
        return $"Watching {WatchEffects.Count} locations";
    }

    public bool AppliesToCheck(CheckType type)
    {
        return (type.IsPerceptionCheck() && type != CheckType.WatchLocation) || type.IsGeneralActivityCheck() ||
               type.IsTargettedFriendlyCheck() || type.IsTargettedHostileCheck();
    }

    public double CheckBonus => Gameworld.GetStaticDouble("WatchLocationPerceptionBonus");
}
