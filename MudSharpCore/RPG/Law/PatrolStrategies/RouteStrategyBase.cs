using MudSharp.Character.Name;
using MudSharp.Combat;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.Movement;
using MudSharp.NPC;
using MudSharp.NPC.AI;

namespace MudSharp.RPG.Law.PatrolStrategies;

public abstract class RouteStrategyBase : PatrolStrategyBase
{
    protected RouteStrategyBase(IFuturemud gameworld) : base(gameworld)
    {
    }

	public override void HandlePatrolTick(IPatrol patrol)
	{
		// Finish a warning or escort before standing down. A returning patrol should
		// reach muster even if the next watch starts before it arrives.
		if (patrol.ActiveEnforcementTarget is not null)
		{
			PatrolTickActiveEnforcement(patrol);
			return;
		}

		var leader = patrol.PatrolLeader;
		if (patrol.PatrolPhase == PatrolPhase.Return)
		{
			if (leader.Movement is null && (leader.Location != patrol.OriginLocation || RegroupAtMuster(patrol)))
			{
				PatrolTickReturnPhase(patrol);
			}

			return;
		}

		// Use the dispatch clock, including for a circuit that crosses zones.
		var zone = patrol.LegalAuthority.EnforcementZones.FirstOrDefault();
		if (!patrol.PatrolRoute.IsReady || zone is null || !patrol.PatrolRoute.TimeOfDays.Contains(zone.CurrentTimeOfDay))
		{
			foreach (var member in patrol.PatrolMembers)
			{
				member.RemoveAllEffects<FollowingPath>(fireRemovalAction: true);
			}

			patrol.CompletePatrol();
			patrol.LastArrivedTime = RuntimeClock.UtcNow;
			patrol.Changed = true;
			return;
		}

		var phase = patrol.PatrolPhase;
		var next = patrol.NextMajorNode;
		base.HandlePatrolTick(patrol);
		if (patrol.PatrolPhase != phase || patrol.NextMajorNode != next)
		{
			patrol.Changed = true;
		}
	}

	// A shift can end before the party is formed, or the officers can be
	// separated on reload. Reaching muster with just the leader is not enough.
	private static bool RegroupAtMuster(IPatrol patrol)
	{
		var assembled = true;
		foreach (var member in patrol.PatrolMembers)
		{
			if (member.Location == patrol.OriginLocation && member.Movement is null)
			{
				continue;
			}

			assembled = false;
			if (member.Movement is not null || member.AffectedBy<FollowingPath>())
			{
				continue;
			}

			if (member.Location is not null && member.State.IsAble() && !member.State.IsInStatis() &&
			    member.Combat is null && TryBeginPatrolPath(member, patrol.OriginLocation, 50.0,
				    PathSearch.PathIncludeUnlockableDoors(member)))
			{
				continue;
			}

			if (RuntimeClock.UtcNow - patrol.LastArrivedTime > TimeSpan.FromMinutes(3))
			{
				patrol.AbortPatrol();
				return false;
			}
		}

		return assembled;
	}

    protected override void PatrolTickPatrolPhase(IPatrol patrol)
    {
        if (patrol.ActiveEnforcementTarget != null)
        {
            return;
        }

        if (patrol.PatrolLeader.Location == patrol.NextMajorNode)
        {
            patrol.LastMajorNode = patrol.NextMajorNode;
            patrol.LastArrivedTime = RuntimeClock.UtcNow;
            if (patrol.NextMajorNode == patrol.PatrolRoute.PatrolNodes.Last())
            {
                patrol.NextMajorNode = patrol.PatrolRoute.PatrolNodes.First();
            }
            else
            {
                patrol.NextMajorNode = patrol.PatrolRoute.PatrolNodes.SkipWhile(x => x != patrol.LastMajorNode).Skip(1)
                                             .First();
            }
        }

        if (patrol.NextMajorNode is null &&
            RuntimeClock.UtcNow - patrol.LastArrivedTime >= patrol.PatrolRoute.LingerTimeMajorNode)
        {
            patrol.CompletePatrol();
            return;
        }

        if (RuntimeClock.UtcNow - patrol.LastArrivedTime >= patrol.PatrolRoute.LingerTimeMajorNode)
        {
            FollowingPath effect = patrol.PatrolLeader.CombinedEffectsOfType<FollowingPath>().FirstOrDefault();
            if (effect != null)
            {
                return;
            }

			if (TryBeginPatrolPath(
					patrol.PatrolLeader,
					patrol.NextMajorNode,
					20.0,
					PathSearch.PathIncludeUnlockableDoors(patrol.PatrolLeader)) ||
				TryBeginPatrolPath(
					patrol.PatrolLeader,
					patrol.NextMajorNode,
					50.0,
					PathSearch.IgnorePresenceOfDoors))
			{
				return;
			}

			if (RuntimeClock.UtcNow - patrol.LastArrivedTime > TimeSpan.FromMinutes(3))
			{
				patrol.AbortPatrol();
			}

			return;
        }
    }
}
