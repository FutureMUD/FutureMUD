#nullable enable

using MudSharp.Combat;
using MudSharp.Combat.Moves;
using MudSharp.Combat.Strategies;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Models;
using MudSharp.RPG.Law;

namespace MudSharp.Economy.Employment;

internal sealed partial class FacilitySecurity
{
	private readonly Dictionary<ICharacter, (ICombat Combat, ICharacter Opponent)> _withdrawals = [];

	// Only authored rooms and the one agreed public boundary. Never route a guest through a
	// private storeroom, a locked door, a fall, a climb, or an unrelated outdoor shortcut.
	private IRoomExit? RouteTo(SecuritySite site, ICharacter mover, long? destination)
	{
		if (destination is not > 0 || mover.Location is not { } start || start.Id == destination) return null;
		var rooms = Rooms(site).ToHashSet();
		if (destination != site.StreetId && !rooms.Contains(destination.Value)) return null;
		var seen = new HashSet<long> { start.Id };
		var queue = new Queue<(IRoom Room, IRoomExit? First)>();
		queue.Enqueue((start, null));
		while (queue.TryDequeue(out var step))
		{
			foreach (var exit in step.Room.ExitsFor(mover))
			{
				if (exit.IsFallExit || exit.IsClimbExit || exit.Exit.Door?.IsOpen == false ||
				    RoomPolicyRules.Restricts(exit.Destination, RoomRestrictions.Lethal) ||
				    RoomPolicyRules.ExitDenial(mover, exit) is not null) continue;
				var next = exit.Destination.Id;
				if (next == site.StreetId && (step.Room.Id != site.EntranceId || destination != next)) continue;
				if (!rooms.Contains(next) && next != site.StreetId || !seen.Add(next)) continue;
				if (next == destination) return step.First ?? exit;
				queue.Enqueue((exit.Destination, step.First ?? exit));
			}
		}
		return null;
	}

	private bool Willing(Watch guard, ICharacter guest, FacilityResponse response)
	{
		if (guard.Worker.IsPlayerCharacter) return true;
		var prog = guard.Site.ConsentProgId;
		if (prog is null) return response is not (FacilityResponse.Injure or FacilityResponse.Kill);
		return world.FutureProgs.Get(prog.Value)?.ExecuteBool(guard.Worker, guest, response.ToString()) == true;
	}

	private bool SafeToContinue(Watch watch, Intervention call)
	{
		var guard = watch.Worker;
		var guest = call.Target;
		if (call.Until <= RuntimeClock.UtcNow || !Valid(watch) || !OnFloor(watch.Site, guest) ||
		    !OnFloor(watch.Site, guard) || !Able(guest) || guest.IsAdministrator() ||
		    !Together(guard, guest) || !guard.CanSee(guest) || guard.Combat?.Friendly == true ||
		    guest.Combat?.Friendly == true || !Willing(watch, guest, call.Response)) return false;
		switch (call.Incident)
		{
			case FacilityIncident.Refusal:
				return !AtRisk(guest) && RouteTo(watch.Site, guest, watch.Site.StreetId) is not null;
			case FacilityIncident.ObservedHandling:
				return !AtRisk(guest) && !guest.IsHelpless && Able(call.Caller) && Together(call.Caller, guest) &&
				       CanManage(watch.Site, call.Caller) && Identified(guard, guest) && Identified(call.Caller, guest);
			case FacilityIncident.Assault:
			case FacilityIncident.ArmedAssault:
				return !guest.IsHelpless && guest.Combat is not null && guest.CombatTarget is not null &&
				       guest.CombatStrategyMode != CombatStrategyMode.Flee;
			default:
				return false;
		}
	}

	private void Attend(Watch watch)
	{
		var guard = watch.Worker;
		if (guard.IsPlayerCharacter || guard.Movement is not null) return;
		if (watch.Response is not { } call)
		{
			if (guard.Combat is not null) return;
			if (watch.Duty == FacilityDuty.Patrol && watch.OnStation)
			{
				if (watch.NextPatrol > RuntimeClock.UtcNow) return;
				var circuit = Route(watch.Post).Append(watch.Station.Id).ToList();
				watch.Waypoint %= circuit.Count;
				if (At(guard, circuit[watch.Waypoint])) watch.Waypoint = (watch.Waypoint + 1) % circuit.Count;
				if (RouteTo(watch.Site, guard, circuit[watch.Waypoint]) is { } step) guard.Move(step);
				watch.NextPatrol = RuntimeClock.UtcNow.AddSeconds(30);
				return;
			}
			if (guard.Location != watch.Station && RouteTo(watch.Site, guard, watch.Station.Id) is { } home)
				guard.Move(home);
			return;
		}

		var guest = call.Target;
		if (call.Until <= RuntimeClock.UtcNow || !OnFloor(watch.Site, guest) || !OnFloor(watch.Site, guard))
		{
			StandDown(watch);
			return;
		}
		if (!call.Arrived && guard.Location != call.Origin)
		{
			if (guard.Combat is null && RouteTo(watch.Site, guard, call.Origin.Id) is { } step && guard.Move(step)) return;
			StandDown(watch);
			return;
		}
		if (!call.Arrived)
		{
			// A shout supplied a destination, never continuous tracking or a remote identification.
			if (!Together(guard, guest) || !guard.CanSee(guest) ||
			    !(guard == call.Caller || Together(guard, call.Caller) && guard.CanSee(call.Caller) &&
				    call.Caller.CanSee(guest)))
			{
				StandDown(watch);
				return;
			}
			call.Arrived = true;
		}
		if (call.Response is FacilityResponse.Observe or FacilityResponse.Warn)
		{
			Announce(guard, guest, call.Response == FacilityResponse.Warn
				? "@ ask|asks $1 to leave in peace." : "@ look|looks over to $1 and listen|listens to the complaint.");
			StandDown(watch);
			return;
		}
		if (!SafeToContinue(watch, call))
		{
			StandDown(watch);
			return;
		}

		if (call.Response == FacilityResponse.Escort && call.Engaged &&
		    (call.UsingDrag || CombatForcedMovementUtilities.HasControlledGrapple(guard, guest)))
		{
			if (guard.IsEngagedInMelee) return;
			if (!call.UsingDrag)
			{
				if (guard.CombinedEffectsOfType<IGrappling>().FirstOrDefault()?.Target != guest ||
				    guard.EffectsOfType<Dragging>().Any()) { StandDown(watch); return; }
				guard.ConvertGrapplesToDrags();
				call.UsingDrag = guard.EffectsOfType<Dragging>().Any(x => x.Target == guest);
			}
			if (!call.UsingDrag || !guard.EffectsOfType<Dragging>().Any(x => x.Target == guest) ||
			    RouteTo(watch.Site, guard, watch.Site.StreetId) is not { } exit ||
			    !guest.CanCross(exit).Success || !guard.Move(exit)) StandDown(watch);
			return;
		}

		if (call.Engaged)
		{
			if (guard.Combat is null || guard.CombatTarget != guest) StandDown(watch);
			return;
		}

		if (guard.CombatTarget is not null && guard.CombatTarget != guest ||
		    guard.Account?.ActLawfully == true && AutomaticCrimeExtensions.CheckWouldBeACrime(world, guard,
			    call.Response == FacilityResponse.Kill ? CrimeTypes.AttemptedMurder : CrimeTypes.Assault, guest, null))
		{
			StandDown(watch);
			return;
		}
		call.PriorStrategy = guard.CombatStrategyMode;
		call.Engaged = true;
		if (guard.CombatTarget != guest && (!guard.CanEngage(guest) || !guard.Engage(guest, false)))
		{
			StandDown(watch);
			return;
		}

		Record(watch.Site, guard, guest, "Intervention", $"Began {call.Response.DescribeEnum()}.");
		if (call.Response == FacilityResponse.Kill)
			CrimeExtensions.CheckPossibleCrimeAllAuthorities(guard, CrimeTypes.AttemptedMurder, guest, null, "");
		if (call.Response is FacilityResponse.Escort or FacilityResponse.Defend)
			guard.CombatStrategyMode = CombatStrategyMode.GrappleForControl;
	}

	// Enter through the normal combat turn. This spends normal stamina, permits a defence and
	// never chooses an unrelated strike when there is no legal way to grapple.
	internal static bool Choose(ICharacter guard, out ICombatMove? move)
	{
		move = null;
		if (guard.IsPlayerCharacter || guard.Gameworld is not { } game || !Worlds.TryGetValue(game, out var service))
			return false;
		if (service._withdrawals.TryGetValue(guard, out var cease) && guard.Combat == cease.Combat &&
		    guard.CombatTarget == cease.Opponent) return true;
		if (service.DutyOf(guard) is not { Response: { } call } watch || !call.Engaged) return false;
		if (guard.CombatTarget != call.Target || !service.SafeToContinue(watch, call) ||
		    StrategyBase.CheckCoreCombatStoppers(guard)) return true;
		if (call.Response == FacilityResponse.Kill)
		{
			guard.CombatStrategyMode = CombatStrategyMode.StandardMelee;
			var attack = CombatStrategyFactory.GetStrategy(guard.CombatStrategyMode).ChooseMove(guard);
			move = AgainstOnly(attack, call.Target);
			return true;
		}
		if (GrappleForControlStrategy.Instance.ShouldRecoverPosition(guard))
		{
			move = new StandMove { Assailant = guard };
			return true;
		}
		if (!guard.MeleeRange)
		{
			move = guard.CanSpendStamina(MoveToMeleeMove.MoveStaminaCost(guard))
				? new MoveToMeleeMove { Assailant = guard }
				: new TooExhaustedMove { Assailant = guard };
			return true;
		}
		if (call.Response == FacilityResponse.Injure)
		{
			guard.CombatStrategyMode = CombatStrategyMode.GrappleForIncapacitation;
			move = AgainstOnly(GrappleForIncapacitationStrategy.Instance.ChooseMove(guard), call.Target);
			return true;
		}

		guard.CombatStrategyMode = CombatStrategyMode.GrappleForControl;
		if (call.Response == FacilityResponse.Escort && !call.Shoved && guard.Location.Id == watch.Site.EntranceId &&
		    !CombatForcedMovementUtilities.HasAnyGrapple(guard, call.Target) &&
		    service.RouteTo(watch.Site, guard, watch.Site.StreetId) is { } exit &&
		    exit.Destination.Id == watch.Site.StreetId &&
		    CombatForcedMovementUtilities.FindBestForcedMovementAttack(guard, call.Target, ForcedMovementVerbs.Shove,
			    ForcedMovementTypes.Exit) is { } choice)
		{
			call.Shoved = true;
			move = new ForcedMovementMove(guard, call.Target, choice.Attack, ForcedMovementVerbs.Shove, exit)
				{ NaturalAttack = choice.NaturalAttack, Weapon = choice.Weapon };
			return true;
		}

		move = GrappleForControlStrategy.Instance.AttemptGrappleForControlOnly(guard);
		return true;
	}

	internal static ICombatMove? AgainstOnly(ICombatMove? move, ICharacter target)
	{
		if (move is MultiTargetCombatMove multiple) move = multiple.PrimaryMove;
		return move?.CharacterTargets.Any(x => x != target && x != move.Assailant) == true ? null : move;
	}

	private void FinishWithdrawals()
	{
		foreach (var (guard, cease) in _withdrawals.ToArray())
		{
			if (guard.Combat != cease.Combat || cease.Opponent.Combat != cease.Combat)
			{
				_withdrawals.Remove(guard);
				continue;
			}
			if (cease.Combat.CanFreelyLeaveCombat(guard)) cease.Combat.LeaveCombat(guard);
		}
	}

	private void StandDown(Watch watch, bool yielded = false)
	{
		if (watch.Response is not { } call) return;
		watch.Response = null;
		var worker = watch.Worker;
		if (!call.Engaged) return;
		if (call.UsingDrag) worker.RemoveAllEffects<Dragging>(x => x.Target == call.Target, true);
		worker.RemoveAllEffects<Grappling>(x => x.Target == call.Target, true);
		if (worker.CombatTarget == call.Target)
		{
			// An opponent can keep fighting after a withdrawal. Suppress re-acquisition of that
			// target in this encounter even if the post disappears or the worker goes off shift.
			if (worker.Combat is { } current)
			{
				_withdrawals[worker] = (current, call.Target);
				if (yielded && call.Target.Combat == current && call.Target.CombatTarget == worker)
					call.Target.CombatTarget = null;
			}
			if (worker.Combat is { } combat)
			{
				if (combat.CanFreelyLeaveCombat(worker)) combat.LeaveCombat(worker);
				else if (worker.CanTruce()) combat.TruceRequested(worker);
			}
			if (worker.CombatTarget == call.Target) worker.CombatTarget = null;
		}
		if (call.PriorStrategy is { } prior && worker.Combat is null) worker.CombatStrategyMode = prior;
		_notices.RemoveAll(x => x.Site.Id == watch.Site.Id && x.Guest == call.Target);
		Record(watch.Site, worker, call.Target, "Stopped", "The intervention ended.");
	}

	internal static bool Yield(ICharacter guest, ICharacter? target)
	{
		if (guest.Gameworld is not { } game || !Worlds.TryGetValue(game, out var service)) return false;
		var responders = service._watch.Values.Where(x => x.Response?.Target == guest &&
			(target is null || x.Worker == target) && Together(guest, x.Worker)).ToList();
		if (responders.Count == 0) return false;
		foreach (var watch in responders)
		{
			Announce(guest, watch.Worker, "@ yield|yields to $1.");
			service._notices.RemoveAll(x => x.Site.Id == watch.Site.Id && x.Guest == guest);
			service.StandDown(watch, yielded: true);
		}
		return true;
	}
}
