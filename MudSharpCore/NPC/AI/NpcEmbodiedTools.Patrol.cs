#nullable enable
using MudSharp.Character;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.Movement;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	private NpcPatrolProgress? _seenPatrol;

	private NpcEmbodiedIntentEffect? PatrolIntent => NpcEmbodiedIntentEffect.For(_npc, _ai.Id);

	// Authority is a property of the body, independent of whether this layer sees a patrol card.
	private bool PatrolInProgress => _ai.PatrolAssignment != Guid.Empty &&
		PatrolIntent?.Patrol is { Running: true } state && state.Assignment == _ai.PatrolAssignment &&
		state.Deadline > DateTime.UtcNow;

	private bool PatrolGranted => _journey is null && _ai.EmbodiedEnabled && _npc is INPC { IsPrimaryInstance: true } &&
		_ai.PatrolConfigured && Grants("patrol_status");

	private static bool OwnsPatrolParty(ICharacter leader, NpcEmbodiedIntentEffect intent) =>
		intent.PatrolParty is { } party && ReferenceEquals(leader.Party, party) &&
		ReferenceEquals(party.Leader, leader);

	private void ObservePatrol()
	{
		if (!PatrolGranted || PatrolIntent is not { } intent || intent.Patrol is not { } saved ||
		    saved.Assignment != _ai.PatrolAssignment) return;
		var progress = saved.Reconcile(_npc.Location?.Id, _npc.Movement is not null);
		if (progress.Running && progress.Deadline <= DateTime.UtcNow)
			progress = progress with { Result = "Expired", Crossing = false };
		if (progress.Running && !Approved(progress))
			progress = progress with { Result = "Assignment configuration changed", Crossing = false };
		if (progress != saved)
		{
			intent.SavePatrol(progress);
			if (!progress.Running) EndPatrolParty(intent);
		}
		_seenPatrol = progress;
	}

	private bool Approved(NpcPatrolProgress progress) =>
		_ai.PatrolRoster.SetEquals(progress.Roster) &&
		_ai.PatrolRoutes.TryGetValue(progress.Route, out var route) && route.SequenceEqual(progress.Waypoints);

	private bool NearbyAndReady(ICharacter member) =>
		member.Location == _npc.Location && member.RoomLayer == _npc.RoomLayer && _npc.CanSee(member) &&
		member.State.IsAble() && member.Movement is null && member.Combat is null && member.RidingMount is null;

	private ICharacter[] NearbyRecruits() => _npc.Location!.LayerCharacters(_npc.RoomLayer)
		.Where(x => !ReferenceEquals(x, _npc) && x is INPC { IsPrimaryInstance: true } &&
			_ai.PatrolRoster.Contains(x.Id) && NearbyAndReady(x)).ToArray();

	private bool CanMuster() => _seenPatrol is null && _npc.Location?.Id == _ai.PatrolMuster &&
		_npc.Party is null && NearbyRecruits().Length == _ai.PatrolRoster.Count &&
		NearbyRecruits().All(x => x.Party is null);

	private IEnumerable<string> PatrolRouteChoices() =>
		_ai.PatrolRoutes.Where(x => _seenPatrol is null ||
			(x.Key != _seenPatrol.Route && _seenPatrol.CanSwitchTo(x.Value))).Select(x => x.Key);

	private IEnumerable<Target> PatrolInviteChoices() => _targets.Values.Where(x =>
		x.Kind == "character" && x.Entity is ICharacter { IsPlayerCharacter: true, Party: null } player &&
		NearbyAndReady(player));

	private IRoomExit? PatrolExit(NpcPatrolProgress progress) => _targets.Values
		.Where(StillPerceivable).Select(x => x.Entity).OfType<IRoomExit>()
		.FirstOrDefault(x => x.Destination.Id == progress.Waypoints[progress.Step + 1]);

	private object? PatrolView()
	{
		if (!PatrolGranted) return null;
		var progress = _seenPatrol;
		var intent = PatrolIntent;
		var activeParty = intent is not null && OwnsPatrolParty(_npc, intent) ? _npc.Party : null;
		var recruits = NearbyRecruits();
		var next = progress is { Running: true, Returned: false } && _npc.Location?.Id == progress.Waypoints[progress.Step]
			? PatrolExit(progress) : null;
		return new
		{
			objective = _ai.PatrolObjective,
			at_muster = _npc.Location?.Id == _ai.PatrolMuster,
			required_recruits = _ai.PatrolRoster.Count,
			ready_recruits = recruits.Count(x => x.Party is null || ReferenceEquals(x.Party, activeParty)),
			volunteers_present = activeParty?.CharacterMembers.Count(x => x.IsPlayerCharacter && NearbyAndReady(x)) ?? 0,
			volunteer_invitation_used = progress?.VolunteerInvited ?? false,
			party_needs_restoring = progress is { Running: true } && intent?.PatrolParty is null,
			status = progress?.Result is { Length: > 0 } result ? result : progress is null ? "Awaiting muster" : "Underway",
			route = progress?.Route,
			legs_travelled = progress?.Step,
			legs_total = progress?.Waypoints.Length - 1,
			returned = progress?.Returned ?? false,
			deadline_utc = progress?.Deadline,
			route_choices = progress is null || progress.Running ? PatrolRouteChoices().ToArray() : [],
			next_passage = next?.DescribeFor(_npc, false),
			next_passage_visible = next is not null,
			next_door_closed = next?.Exit.Door is { IsOpen: false } door && _npc.CanSee(door.Parent)
		};
	}

	private bool PatrolAvailable(string tool)
	{
		if (!PatrolGranted) return false;
		if (tool == "patrol_status") return true;
		if (tool == "patrol_muster") return CanMuster();
		if (_seenPatrol is not { Running: true } state) return false;
		return tool switch
		{
			"patrol_invite" => !state.VolunteerInvited && state.Step == 0 &&
				_npc.Location?.Id == _ai.PatrolMuster && PatrolIntent is { } intent &&
				OwnsPatrolParty(_npc, intent) && PatrolInviteChoices().Any(),
			"patrol_route" => _npc.Location?.Id == state.Waypoints[state.Step] && PatrolRouteChoices().Any(),
			"patrol_step" => !state.Returned,
			"patrol_finish" => true,
			_ => false
		};
	}

	private NpcToolOutcome PatrolAction(string tool, string target, string argument, string reason)
	{
		if (tool == "patrol_status") return NpcToolOutcome.Success(System.Text.Json.JsonSerializer.Serialize(PatrolView()));
		if (PatrolIntent is not { } intent || _npc.Movement is not null || _npc.RidingMount is not null ||
		    _npc.Combat is not null || (intent.Patrol?.Assignment == _ai.PatrolAssignment ? intent.Patrol : null) != _seenPatrol)
			return NpcToolOutcome.Refused("The patrol changed. Check its current status.");
		if (tool == "patrol_muster")
		{
			if (!CanMuster() || !_ai.PatrolRoutes.TryGetValue(target, out var route))
				return NpcToolOutcome.Refused("Muster requires the full available roster at the rally point and an approved route.");
			var start = new NpcPatrolProgress(_ai.PatrolAssignment, DateTime.UtcNow.AddMinutes(_ai.PatrolMinutes),
				target, route, 0, false, _ai.PatrolRoster.ToArray(), false, "");
			intent.SavePatrol(start);
			FormPatrolParty(intent, start, NearbyRecruits());
			return NpcToolOutcome.Success("The roster has mustered. The patrol party is ready.");
		}
		if (_seenPatrol is not { Running: true } state || state.Deadline <= DateTime.UtcNow || !Approved(state))
			return NpcToolOutcome.Refused("The assignment is no longer current.");
		switch (tool)
		{
			case "patrol_invite":
				return InvitePatrolVolunteer(intent, state, target);
			case "patrol_route":
				if (!PatrolRouteChoices().Contains(target, StringComparer.Ordinal) ||
				    !_ai.PatrolRoutes.TryGetValue(target, out var replacement))
					return NpcToolOutcome.Refused("That route does not share the part of the circuit already travelled.");
				intent.SavePatrol(state with { Route = target, Waypoints = replacement });
				return NpcToolOutcome.Success("The patrol has an approved alternative route from here.");
			case "patrol_step":
				return TakePatrolStep(intent, state);
			case "patrol_finish":
				if (argument == "complete" && (!state.Returned || _npc.Location?.Id != _ai.PatrolMuster ||
				    NearbyRecruits().Length != state.Roster.Length))
					return NpcToolOutcome.Refused("Completion requires the whole roster back at muster after the approved circuit.");
				if (argument is not ("complete" or "abort") || reason.Trim().Length is 0 or > 140 || reason.Any(char.IsControl))
					return NpcToolOutcome.Refused("Give a short reason for closing the assignment.");
				var result = argument == "complete" ? "Completed" : "Aborted";
				intent.SavePatrol(state with { Result = $"{result}. {reason.Trim()}", Crossing = false });
				EndPatrolParty(intent);
				return NpcToolOutcome.Success($"Patrol {result.ToLowerInvariant()} and dismissed.");
			default:
				return NpcToolOutcome.Refused("Unknown patrol action.");
		}
	}

	private NpcToolOutcome TakePatrolStep(NpcEmbodiedIntentEffect intent, NpcPatrolProgress state)
	{
		if (_npc.Location?.Id != state.Waypoints[state.Step] || PatrolExit(state) is not { } exit)
			return NpcToolOutcome.Refused("The next approved passage cannot be seen from here.");
		var recruits = NearbyRecruits();
		if (recruits.Length != state.Roster.Length)
			return NpcToolOutcome.Refused("Some assigned recruits are missing or unable to travel. Regroup before crossing.");
		var permission = _npc.CanMove(exit);
		if (!permission) return NpcToolOutcome.Refused($"Patrol passage blocked: {Bound(permission.ErrorMessage ?? "Cannot cross.")}");
		if (intent.PatrolParty is null && _npc.Party is null && recruits.All(x => x.Party is null))
			FormPatrolParty(intent, state, recruits);
		if (!OwnsPatrolParty(_npc, intent) || _npc.Party is not { } party ||
		    recruits.Any(x => !ReferenceEquals(x.Party, party)))
			return NpcToolOutcome.Refused("The assignment no longer controls the full patrol party.");
		if (party.CharacterMembers.Any(x => !ReferenceEquals(x, _npc) && (!NearbyAndReady(x) ||
		    (!x.IsPlayerCharacter && !recruits.Contains(x)) || !x.CanMove(exit).Result)))
			return NpcToolOutcome.Refused("A party member is absent or cannot cross. Regroup or ask a volunteer to leave if they wish.");
		intent.SavePatrol(state with { Crossing = true });
		if (_npc.Move(exit)) return NpcToolOutcome.Success(NpcEmbodiedIntentEffect.MovementStarted);
		intent.SavePatrol(state);
		return NpcToolOutcome.Refused("Native party movement refused the crossing.");
	}

	private void FormPatrolParty(NpcEmbodiedIntentEffect intent, NpcPatrolProgress state, ICharacter[] recruits)
	{
		var party = new Party(_npc) { LeaveNoneBehind = true };
		intent.PatrolParty = party;
		_npc.JoinParty(party);
		foreach (var recruit in recruits) recruit.JoinParty(party);
		var remaining = state.Deadline - DateTime.UtcNow;
		_npc.AddEffect(new DelayedAction(_npc, _ => EndPatrolParty(intent, party), "Release expired patrol party"),
			remaining > TimeSpan.Zero ? remaining : TimeSpan.FromSeconds(1));
	}

	private static void EndPatrolParty(NpcEmbodiedIntentEffect intent, IParty? expected = null)
	{
		if (intent.PatrolParty is not { } party || expected is not null && !ReferenceEquals(party, expected)) return;
		party.Disband();
	}

	private NpcToolOutcome InvitePatrolVolunteer(NpcEmbodiedIntentEffect intent, NpcPatrolProgress state, string target)
	{
		if (PatrolInviteChoices().FirstOrDefault(x => x.Handle == target)?.Entity is not ICharacter volunteer ||
		    _npc.Party is not { } party)
			return NpcToolOutcome.Refused("That visitor is no longer available.");
		intent.SavePatrol(state with { VolunteerInvited = true });
		volunteer.AddEffect(new Accept(volunteer, new PatrolInvite(_npc, volunteer, () =>
			OwnsPatrolParty(_npc, intent) && ReferenceEquals(_npc.Party, party) && _ai.PatrolAssignment == state.Assignment &&
			_ai.IsActive && _ai.EmbodiedEnabled && _ai.PatrolConfigured && _ai.EmbodiedTools.Contains("patrol_invite") &&
			intent.Patrol is { Running: true, Step: 0, Crossing: false } current && Approved(current) &&
			current.Deadline > DateTime.UtcNow && _npc.Location?.Id == _ai.PatrolMuster && _npc.Movement is null &&
			_npc.State.IsAble() && _npc.Combat is null && volunteer.Party is null && NearbyAndReady(volunteer))),
			TimeSpan.FromSeconds(60));
		volunteer.OutputHandler.Send($"{_npc.HowSeen(volunteer, true)} invites you to join a reconnaissance patrol. Use ACCEPT or DECLINE to respond.");
		return NpcToolOutcome.Success("Invitation offered. This visitor joins only if they accept.");
	}

	private sealed class PatrolInvite(ICharacter leader, ICharacter volunteer, Func<bool> valid)
		: PartyInviteProposal(leader, volunteer)
	{
		public override void Accept(string message = "")
		{
			if (valid()) base.Accept(message);
			else Supplicant.OutputHandler.Send("That patrol invitation is no longer available.");
		}
	}
}
