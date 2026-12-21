using MudSharp.GameItems.Inventory;

namespace MudSharp.Effects.Concrete;

#nullable enable annotations

public class LockDoor : Effect, IEffectSubtype
{
    public override IEnumerable<string> Blocks => new[] { "movement" };

    public override string BlockingDescription(string blockingType, IPerceiver voyeur)
    {
        return
            $"locking a door behind {(Actor.IsSelf(voyeur) ? "yourself" : Actor.ApparentGender(voyeur).Reflexive())}";
    }

    public override bool IsBlockingEffect(string blockingType)
    {
        return blockingType.EqualTo("movement");
    }

    public ICharacter Actor { get; set; }
    public IDoor Door { get; set; }
    public Queue<Tuple<IKey, IInventoryPlan>> Plans { get; set; }

	private readonly ILock? _builtIn;

	public LockDoor(ICharacter actor, IDoor door, IEnumerable<Tuple<IKey, IInventoryPlan>> plans, ILock? builtIn = null) : base(actor)
    {
        Actor = actor;
        Door = door;
		_builtIn = builtIn;
        Plans = new Queue<Tuple<IKey, IInventoryPlan>>(plans);
    }

    protected override string SpecificEffectType => "LockDoor";

    public override string Describe(IPerceiver voyeur)
    {
        return $"Locking door: {Door.Parent.HowSeen(voyeur)}.";
    }

    public override void RemovalEffect()
    {
        if (!Plans.Any())
        {
            return;
        }

        Tuple<IKey, IInventoryPlan> next = Plans.Dequeue();
        if (next.Item2.PlanIsFeasible() == InventoryPlanFeasibility.Feasible)
        {
            next.Item2.ExecuteWholePlan();
			foreach (var theLock in FollowingPath.LocksToSecure(Door, _builtIn))
			{
				if (!theLock.IsLocked && theLock.CanLock(Actor, next.Item1))
				{
					theLock.Lock(Actor, next.Item1, ReferenceEquals(theLock, Door) ? null : Door.Parent, null);
                }
            }

            next.Item2.FinalisePlan();
        }

        if (Plans.Any())
        {
            Actor.AddEffect(this, TimeSpan.FromSeconds(0.5));
        }
    }
}
