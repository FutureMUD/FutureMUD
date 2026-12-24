#nullable enable

using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.NPC;

namespace MudSharp.Arenas;

/// <summary>A local, fee-free, unscheduled challenge, using the normal arena lifecycle and signups.</summary>
internal static class ArenaExhibition
{
	internal static long TryStart(IEnumerable<ICombatArena> venues, IArenaEventType type, ICombatantClass division,
		ICharacter challenger, INPC opponent, DateTime now)
	{
		var arena = type.Arena;
		if (!challenger.IsPlayerCharacter || opponent.IsPlayerCharacter ||
		    !arena.ObservationRooms.Contains(challenger.Location) || !arena.NpcStablesRooms.Contains(opponent.Location) ||
		    !Available(challenger) || !Available(opponent) || !arena.IsReadyToHost(type).Truth ||
		    division.Arena != arena || !SuitableType(type, division))
		{
			return 0;
		}

		var start = now + type.RegistrationDuration + type.PreparationDuration;
		// Leave time for resolution and cleanup before another registration opens.
		var clearBy = start + type.TimeLimit!.Value + TimeSpan.FromMinutes(1);
		var challengerId = CharacterInstanceIdentityComparer.IdentityId(challenger);
		var opponentId = CharacterInstanceIdentityComparer.IdentityId(opponent);
		if (challengerId == opponentId ||
		    venues.SelectMany(x => x.ActiveEvents).SelectMany(x => x.Participants)
			    .Any(x => x.CharacterId == challengerId || x.CharacterId == opponentId) ||
		    arena.ActiveEvents.Any(x => x.State != ArenaEventState.Scheduled ||
		                               (x.RegistrationOpensAt ?? x.ScheduledAt - x.RegistrationDuration - x.PreparationDuration) <= clearBy) ||
		    arena.EventTypes.Any(x => ArenaScheduler.NextOccurrence(x, now) is { } next && next.OpensAt <= clearBy))
		{
			return 0;
		}

		var bout = type.CreateInstance(start);
		try
		{
			// Check both before staging either. SignUp rechecks against the actual
			// registration at each step and advances a full pair to preparation.
			if (!bout.CanSignUp(challenger, 0, division).Truth || !bout.CanSignUp(opponent, 1, division).Truth)
			{
				arena.AbortEvent(bout, "An exhibition entrant was ineligible.");
				return 0;
			}

			bout.SignUp(challenger, 0, division);
			bout.SignUp(opponent, 1, division);
			return bout.Id;
		}
		catch (InvalidOperationException)
		{
			arena.AbortEvent(bout, "Exhibition registration could not be completed.");
			return 0;
		}
	}

	private static bool Available(ICharacter actor)
	{
		return actor.Location is not null && actor.State.IsAble() && !actor.State.IsInStatis() && !actor.IsHelpless &&
		       actor.Combat is null && actor.Movement is null && !actor.AffectedBy<IPauseAIEffect>() &&
		       !actor.AffectedBy<Dragging>() && !actor.AffectedBy<Dragging.DragTarget>() &&
		       !actor.AffectedBy<Dragging.DragHelper>();
	}

	private static bool SuitableType(IArenaEventType type, ICombatantClass division)
	{
		if (type.AutoScheduleEnabled || type.GameSchedule is not null || !type.BringYourOwn ||
		    type.RegistrationDuration <= TimeSpan.Zero || type.PreparationDuration < TimeSpan.Zero ||
		    type.TimeLimit is null || type.TimeLimit <= TimeSpan.Zero || !type.AllowSurrender ||
		    type.EliminationMode == ArenaEliminationMode.Death || type.AppearanceFee != 0 || type.VictoryFee != 0)
		{
			return false;
		}

		var sides = type.Sides.OrderBy(x => x.Index).ToArray();
		return sides.Length == 2 && sides[0].Index == 0 && sides[1].Index == 1 && sides[1].AllowNpcSignup &&
		       sides.All(x => x.Capacity == 1 && x.Policy == ArenaSidePolicy.Open && x.EligibleClasses.Contains(division));
	}
}
