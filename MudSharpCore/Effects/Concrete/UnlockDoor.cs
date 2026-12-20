using MudSharp.Construction.Boundary;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;

namespace MudSharp.Effects.Concrete;

public class UnlockDoor : Effect, IEffectSubtype
{
    public IDoor Door { get; set; }
    public IRoomExit Exit { get; set; }

    public ICharacter Character { get; set; }

    public UnlockDoor(ICharacter actor, IDoor door, IRoomExit exit) : base(actor)
    {
        Character = actor;
        Door = door;
        Exit = exit;
    }

    protected override string SpecificEffectType => "Unlock Door";

    public override string Describe(IPerceiver voyeur)
    {
        return $"Unlocking door: {Door.Parent.HowSeen(voyeur)}.";
    }

    public override void RemovalEffect()
    {
		var locks = Door.LocksIncludingBuiltIn().Where(x => x.IsLocked).ToList();
		var key = FollowingPath.AccessibleKeys(Character)
			.FirstOrDefault(x => locks.Any(y => y.CanUnlock(Character, x)));

        if (key != null)
        {
            InventoryPlanTemplate template = new(Character.Gameworld, new[]
            {
                new InventoryPlanPhaseTemplate(1, new[]
                {
                    new InventoryPlanActionHold(Character.Gameworld, 0, 0, item => item == key.Parent, null)
                })
            });
            IInventoryPlan plan = template.CreatePlan(Character);
            if (plan.PlanIsFeasible() == InventoryPlanFeasibility.Feasible)
            {
                plan.ExecuteWholePlan();
				var path = Character.EffectsOfType<FollowingPath>()
					.FirstOrDefault(x => x.Exits.Any(y => ReferenceEquals(y.Exit, Exit.Exit)));
				foreach (var doorLock in locks)
				{
					if (doorLock.IsLocked && doorLock.CanUnlock(Character, key) &&
					    doorLock.Unlock(Character, key, ReferenceEquals(doorLock, Door) ? null : Door.Parent, null))
					{
						path?.RecordUnlockedExit(Exit, doorLock);
					}
				}

				plan.FinalisePlan();
            }

            if (Door.CanOpen(Character.Body))
            {
                Character.Body.Open(Door, null, null);
                return;
            }

            Character.AddEffect(this, TimeSpan.FromSeconds(1.5));
        }
    }
}
