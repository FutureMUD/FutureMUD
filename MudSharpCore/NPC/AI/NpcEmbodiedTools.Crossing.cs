#nullable enable

using MudSharp.Character;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.Movement;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	// Register before Move. An instantaneous crossing can finish before Move returns.
	// Capture only the participants, passage and grant, never the whole model observation.
	internal static bool StartCrossing(ICharacter leader, AIControlledAI ai, bool routine, IRoomExit exit,
		NpcEmbodiedIntentEffect? patrol = null, NpcPatrolProgress? pending = null)
	{
		var party = leader.Party;
		if (pending is null ? party is not null : patrol is null || !OwnsPatrolParty(leader, patrol)) return false;
		var tool = pending is null ? "move" : pending.Discretionary ? "patrol_cross" : "patrol_step";
		var permit = new NpcActionPermit(leader, ai, routine);
		var origin = exit.Origin;
		var destination = exit.Destination;
		var layer = leader.RoomLayer;
		var company = party?.CharacterMembers.Where(x => !ReferenceEquals(x, leader))
			.Select(x => (Actor: x, Permit: new NpcActionPermit(leader, ai, routine, x))).ToArray() ?? [];

		bool Authorised(IMovement crossing)
		{
			if (!permit.Allows(tool) || !ReferenceEquals(leader.Movement, crossing) ||
			    !ReferenceEquals(leader.Location, origin) || !ReferenceEquals(exit.Origin, origin) ||
			    !ReferenceEquals(crossing.Exit, exit) || !ReferenceEquals(exit.Destination, destination) ||
			    !ReferenceEquals(leader.Party, party) || !ReferenceEquals(crossing.Party, party) ||
			    leader.RoomLayer != layer || !IndependentBody(leader) || !ai.AllowedRoomIds.Contains(destination.Id) ||
			    !origin.ExitsFor(leader).Contains(exit) || !leader.CanSee(origin, exit)) return false;

			var moving = crossing.CharacterMovers.ToHashSet(ReferenceEqualityComparer.Instance);
			if (moving.Count != company.Length + 1 || !moving.Contains(leader)) return false;
			if (pending is null) return true;
			if (patrol is null || !ReferenceEquals(patrol.Patrol, pending) || pending.Assignment != ai.PatrolAssignment ||
			    !pending.Running || !pending.Crossing || pending.Deadline <= DateTime.UtcNow ||
			    !OwnsPatrolParty(leader, patrol) || !ReferenceEquals(party, patrol.PatrolParty) ||
			    pending.Waypoints[pending.Step + 1] != destination.Id) return false;
			var recruits = 0;
			foreach (var (member, right) in company)
			{
				if (!right.Current || !moving.Contains(member) || !ReferenceEquals(member.Movement, crossing) ||
				    !ReferenceEquals(member.Party, party) || !ReferenceEquals(member.Location, origin) ||
				    !member.State.IsAble() || member.RoomLayer != layer || member.Combat is not null ||
				    !IndependentBody(member) || !member.ColocatedWith(leader) || !leader.CanSee(member)) return false;
				if (member.IsPlayerCharacter)
				{
					if (!ReferenceEquals(member, patrol.PatrolVolunteer)) return false;
					continue;
				}
				if (!pending.Roster.Contains(member.Id) || !ai.PatrolRoster.Contains(member.Id) ||
				    !NpcAgentRuntime.OrdinaryRecruit(member)) return false;
				recruits++;
			}
			return recruits == pending.Roster.Length;
		}

		void Started(object? sender, MoveEventArgs args)
		{
			if (ReferenceEquals(args.Mover, leader) && args.Movement is MudSharp.Movement.Movement crossing)
				crossing.RequireContinuedConsent(() => Authorised(crossing));
		}

		leader.OnStartMove += Started;
		try { return leader.Move(exit); }
		finally { leader.OnStartMove -= Started; }
	}
}
