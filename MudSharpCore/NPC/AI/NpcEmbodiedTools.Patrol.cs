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
		var progress = saved.Reconcile(_npc.Location?.Id, _npc.Movement is not null,
			(saved.Crossing || saved.NeedsArrivalView) && saved.Discretionary ? _npc.Location?.HowSeen(_npc, colour: false) : null);
		if (progress.Running && progress.Deadline <= DateTime.UtcNow)
			progress = progress.Close("Expired");
		if (progress.Running && !Approved(progress))
			progress = progress.Close("Assignment configuration changed");
		if (!_preview && progress != saved)
		{
			intent.SavePatrol(progress);
			if (!progress.Running) EndPatrolParty(intent);
		}
		_seenPatrol = progress;
	}

	private bool Approved(NpcPatrolProgress progress) =>
		progress.Discretionary == _ai.DiscretionaryPatrol && (progress.Discretionary
			? progress.Waypoints[0] == _ai.PatrolMuster && progress.Waypoints.All(_ai.AllowedRoomIds.Contains) &&
			  progress.Roster.Length <= _ai.RecruitLimit && progress.Roster.All(_ai.PatrolRoster.Contains)
			: _ai.PatrolRoster.SetEquals(progress.Roster) &&
			  _ai.PatrolRoutes.TryGetValue(progress.Route, out var route) && route.SequenceEqual(progress.Waypoints));

	private bool NearbyAndReady(ICharacter member) =>
		member.Location == _npc.Location && member.RoomLayer == _npc.RoomLayer && _npc.CanSee(member) &&
		member.State.IsAble() && member.Movement is null && member.Combat is null && IndependentBody(member) &&
		member.ColocatedWith(_npc) && !member.State.HasFlag(CharacterState.Stasis);

	private bool RecruitEligible(ICharacter member) => !ReferenceEquals(member, _npc) &&
		_ai.PatrolRoster.Contains(member.Id) && NpcAgentRuntime.OrdinaryRecruit(member) && NearbyAndReady(member);

	private ICharacter[] NearbyRecruits(NpcPatrolProgress? state = null) => _npc.Location!.LayerCharacters(_npc.RoomLayer)
		.Where(x => (state is null || state.Roster.Contains(x.Id)) && RecruitEligible(x)).ToArray();

	private IEnumerable<Target> RecruitChoices() => _targets.Values.Where(x =>
		x.Kind == "character" && x.Entity is ICharacter { Party: null } recruit && RecruitEligible(recruit) &&
		(_seenPatrol is not { Running: true } current || !current.Roster.Contains(recruit.Id)));

	private IEnumerable<Target> PatrolExits() =>
		_targets.Values.Where(x => x.Kind == "exit" && StillPerceivable(x));

	private string? MusterBlock()
	{
		if (_npc.Location?.Id != _ai.PatrolMuster) return "The leader is away from the rally point.";
		if (_npc.Party is not null) return "The leader already belongs to a party.";
		if (_npc.Movement is not null || !IndependentBody(_npc)) return "The leader must be free to move independently.";
		if (ActiveEmbodiedHunt() is not null) return "The leader already has a hunt underway.";
		return null;
	}

	private bool CanMuster() => !_ai.DiscretionaryPatrol && _seenPatrol is null && MusterBlock() is null &&
		NearbyRecruits().Count(x => x.Party is null) == _ai.PatrolRoster.Count;

	// Explain the observed offer without listing absent, hidden or ineligible people.
	internal string? MusterAdvice()
	{
		var start = _ai.DiscretionaryPatrol ? "patrol_begin" : "patrol_muster";
		if (!Grants(start) || Offered.Contains(start) || _seenPatrol is { Running: true }) return null;
		if (_ai.PatrolSetupProblem is { } problem) return problem;
		if (!Grants("patrol_status")) return "Grant patrol_status to let this leader review the order.";
		if (_npc is not INPC { IsPrimaryInstance: true }) return "Only a primary NPC body can lead a patrol.";
		if (_journey is not null) return "The leader is already travelling with someone.";
		if (_fight is not null) return "The leader is in combat.";
		if (!_ai.DiscretionaryPatrol && _seenPatrol is not null) return "This single assignment has already ended.";
		if (MusterBlock() is { } reason) return reason;
		if (!_ai.DiscretionaryPatrol) return "A fixed circuit requires every listed recruit here, visible and free to join.";
		if (!Grants("patrol_cross") || !Grants("patrol_finish")) return "Grant both patrol_cross and patrol_finish.";
		return "The leader needs at least one visible, available recruit from the roster here. Check location, party and other AI control.";
	}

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
		var recruits = NearbyRecruits(progress);
		var orderChanged = intent?.Patrol is { } prior && prior.Assignment != _ai.PatrolAssignment;
		if (_ai.DiscretionaryPatrol)
		{
			return new
			{
				standing_order = _ai.PatrolObjective,
				previous_order_superseded = orderChanged,
				minutes_per_outing = _ai.PatrolMinutes,
				maximum_recruits = _ai.RecruitLimit,
				at_muster = _npc.Location?.Id == _ai.PatrolMuster,
				may_start_another = AvailableNow(NpcCapabilityRegistry.Get("patrol_begin")),
				available_to_enlist = _routine ? null : RecruitChoices().Select(x => x.Handle).ToArray(),
				status = progress?.Result is { Length: > 0 } ? "Closed" : progress is null ? "Awaiting your decision" : "Underway",
				purpose = progress?.Purpose, return_when = progress?.ReturnWhen, deadline_utc = progress?.Deadline,
				selected = progress?.Roster.Length ?? 0,
				recruits_here = progress is not { Running: true } ? [] : recruits.Select(CharacterHandle).OfType<string>().ToArray(),
				party_needs_restoring = progress is { Running: true } && activeParty is null,
				volunteers_present = activeParty?.CharacterMembers.Count(x => x.IsPlayerCharacter && NearbyAndReady(x)) ?? 0,
				volunteer_invitation_used = progress?.VolunteerInvited ?? false,
				legs_travelled = progress?.Legs,
				observed_this_outing = progress?.Passages.Take(progress.Step).ToArray(),
				earlier_crossings_omitted = progress?.EarlierLegs,
				evidence = "These are the passages you actually crossed on this outing. Personal plans and previous accounts can concern earlier outings or different exits.",
				back_at_muster = progress?.Returned == true && _npc.Location?.Id == _ai.PatrolMuster,
				may_finish = progress is { Running: true, Returned: true } && _npc.Location?.Id == _ai.PatrolMuster &&
					recruits.Length == progress.Roster.Length,
				previous_account = progress is { Running: false } ? progress.Result : null
			};
		}
		var next = progress is { Running: true, Returned: false } && _npc.Location?.Id == progress.Waypoints[progress.Step]
			? PatrolExit(progress) : null;
		return new
		{
			objective = _ai.PatrolObjective,
			previous_order_superseded = orderChanged,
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
		if (tool == "patrol_begin") return _ai.DiscretionaryPatrol && _seenPatrol is not { Running: true } &&
			MusterBlock() is null && Grants("patrol_finish") && Grants("patrol_cross");
		if (_seenPatrol is not { Running: true } state) return false;
		return tool switch
		{
			"patrol_enlist" => state.Discretionary && state.Legs == 0 && state.Roster.Length < _ai.RecruitLimit &&
				!state.VolunteerInvited && _npc.Location?.Id == _ai.PatrolMuster && PatrolIntent is { } owner &&
				OwnsPatrolParty(_npc, owner),
			"patrol_cross" => state.Discretionary && !state.Crossing && _npc.Location?.Id == state.Waypoints[state.Step],
			"patrol_invite" => !state.VolunteerInvited && state.Step == 0 &&
				_npc.Location?.Id == _ai.PatrolMuster && PatrolIntent is { } intent &&
				OwnsPatrolParty(_npc, intent) && PatrolInviteChoices().Any(),
			"patrol_route" => !state.Discretionary && _npc.Location?.Id == state.Waypoints[state.Step] && PatrolRouteChoices().Any(),
			"patrol_step" => !state.Discretionary && !state.Returned,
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
		if (tool == "patrol_begin")
		{
			if (!NpcPatrolProgress.ValidStatement(reason) || !NpcPatrolProgress.ValidStatement(argument))
				return NpcToolOutcome.Refused("Give this outing a purpose and a return condition, each 1-140 characters.");
			if (RecruitChoices().FirstOrDefault(x => x.Handle == target)?.Entity is not ICharacter recruit)
				return NpcToolOutcome.Refused("That recruit is unavailable.");
			var start = NpcPatrolProgress.Begin(_ai.PatrolAssignment, DateTime.UtcNow.AddMinutes(_ai.PatrolMinutes),
				_ai.PatrolMuster, recruit.Id, reason, argument);
			intent.SavePatrol(start);
			FormPatrolParty(intent, start, [recruit]);
			return NpcToolOutcome.Success("You opened a new patrol with your first recruit. Select any others before inviting a visitor or departing.");
		}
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
			case "patrol_enlist":
				if (RecruitChoices().FirstOrDefault(x => x.Handle == target)?.Entity is not ICharacter recruit)
					return NpcToolOutcome.Refused("That recruit is unavailable.");
				intent.SavePatrol(state with { Roster = [.. state.Roster, recruit.Id] });
				recruit.JoinParty(intent.PatrolParty!);
				return NpcToolOutcome.Success("Your selected recruit joined the patrol.");
			case "patrol_cross":
				return TakePatrolStep(intent, state, target);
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
				    NearbyRecruits(state).Length != state.Roster.Length))
					return NpcToolOutcome.Refused("Completion requires a real outing and your selected recruits back at muster.");
				if (argument is not ("complete" or "abort") || reason.Trim().Length is 0 or > 140 || reason.Any(char.IsControl))
					return NpcToolOutcome.Refused("Give a short reason for closing the assignment.");
				var result = argument == "complete" ? "Completed" : "Aborted";
				intent.SavePatrol(state.Close($"{result}. {reason.Trim()}"));
				EndPatrolParty(intent);
				return NpcToolOutcome.Success($"Patrol {result.ToLowerInvariant()} and dismissed. Your account is recorded privately.") with { EndsTurn = true };
			default:
				return NpcToolOutcome.Refused("Unknown patrol action.");
		}
	}

	private NpcToolOutcome TakePatrolStep(NpcEmbodiedIntentEffect intent, NpcPatrolProgress state, string? selected = null)
	{
		var exit = state.Discretionary
			? PatrolExits().FirstOrDefault(x => x.Handle == selected)?.Entity as IRoomExit
			: PatrolExit(state);
		if (_npc.Location?.Id != state.Waypoints[state.Step] || exit is null || !IndependentBody(_npc) || ActiveEmbodiedHunt() is not null)
			return NpcToolOutcome.Refused("The party cannot take that passage from here.");
		var recruits = NearbyRecruits(state);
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
		    (x.IsPlayerCharacter ? !ReferenceEquals(x, intent.PatrolVolunteer) : !recruits.Contains(x)) || !x.CanMove(exit).Result)))
			return NpcToolOutcome.Refused("A party member is absent or cannot cross. Regroup or ask a volunteer to leave if they wish.");
		var pending = state.Depart(exit.Destination.Id, exit.DescribeFor(_npc, false),
			state.Discretionary ? _npc.Location?.HowSeen(_npc, colour: false) : null);
		intent.SavePatrol(pending);
		if (StartCrossing(_npc, _ai, _routine, exit, intent, pending))
			return NpcToolOutcome.Success(NpcEmbodiedIntentEffect.MovementStarted);
		if (ReferenceEquals(intent.Patrol, pending)) intent.SavePatrol(state);
		return NpcToolOutcome.Refused("Native party movement refused the crossing.");
	}

	private void FormPatrolParty(NpcEmbodiedIntentEffect intent, NpcPatrolProgress state, ICharacter[] recruits)
	{
		var party = new Party(_npc) { LeaveNoneBehind = true };
		NpcAgentRuntime.RegisterPatrol(_npc, intent, party);
		_npc.JoinParty(party);
		foreach (var recruit in recruits) recruit.JoinParty(party);
		var remaining = state.Deadline - DateTime.UtcNow;
		_npc.AddEffect(new DelayedAction(_npc, _ => EndPatrolParty(intent, party), "Release expired patrol party"),
			remaining > TimeSpan.Zero ? remaining : TimeSpan.FromSeconds(1));
	}

	private static void EndPatrolParty(NpcEmbodiedIntentEffect intent, IParty? expected = null)
	{
		NpcAgentRuntime.ReleasePatrol(intent, expected);
	}

	private NpcToolOutcome InvitePatrolVolunteer(NpcEmbodiedIntentEffect intent, NpcPatrolProgress state, string target)
	{
		if (PatrolInviteChoices().FirstOrDefault(x => x.Handle == target)?.Entity is not ICharacter volunteer ||
		    _npc.Party is not { } party)
			return NpcToolOutcome.Refused("That visitor is no longer available.");
		var invited = state with { VolunteerInvited = true };
		intent.SavePatrol(invited);
		volunteer.AddEffect(new Accept(volunteer, new PatrolInvite(_npc, volunteer, _ai, intent, invited, party)),
			TimeSpan.FromSeconds(60));
		volunteer.OutputHandler.Send($"{_npc.HowSeen(volunteer, true)} invites you to join a reconnaissance patrol. Use {"accept party".ColourCommand()} or {"decline party".ColourCommand()} to respond.");
		return NpcToolOutcome.Pending("Invitation offered. This visitor joins only if they accept.");
	}

	// Keep only the original authorisation and assignment, never a scene or the rest of the turn.
	internal sealed class PatrolInvite(ICharacter leader, ICharacter volunteer, AIControlledAI mind,
		NpcEmbodiedIntentEffect intent, NpcPatrolProgress issued, IParty party) : PartyInviteProposal(leader, volunteer)
	{
		private readonly NpcActionPermit _permit = new(leader, mind, false, volunteer);
		private bool _answered;

		private bool Valid() =>
			_permit.Allows("patrol_invite") && mind.EmbodiedTools.Contains("patrol_status") &&
			mind.PatrolAssignment == issued.Assignment && mind.PatrolConfigured &&
			ReferenceEquals(intent, NpcEmbodiedIntentEffect.For(Applicant, mind.Id)) &&
			ReferenceEquals(intent.Patrol, issued) && issued is { Running: true, Step: 0, Crossing: false, VolunteerInvited: true } &&
			issued.Deadline > DateTime.UtcNow && OwnsPatrolParty(Applicant, intent) && ReferenceEquals(Applicant.Party, party) &&
			Applicant.Location?.Id == mind.PatrolMuster && Applicant.Movement is null &&
			Supplicant.IsPlayerCharacter && Supplicant.Party is null && Supplicant.Movement is null &&
			Supplicant.State.IsAble() && Supplicant.Combat is null && Supplicant.RidingMount is null &&
			Applicant.ColocatedWith(Supplicant) && Applicant.CanSee(Supplicant);

		public override void Accept(string message = "")
		{
			if (_answered || !Valid())
			{
				Supplicant.OutputHandler.Send("That patrol invitation is no longer available.");
				return;
			}
			_answered = true;
			base.Accept(message);
			if (ReferenceEquals(Supplicant.Party, party)) intent.PatrolVolunteer = Supplicant;
		}

		public override void Reject(string message = "")
		{
			if (_answered) return;
			_answered = true;
			base.Reject(message);
		}

		public override void Expire()
		{
			if (_answered) return;
			_answered = true;
			base.Expire();
		}
	}
}
