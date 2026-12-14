#nullable enable

using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.Movement;
using MudSharp.Planes;

namespace MudSharp.NPC.AI;

/// <summary>
/// A single voluntary walk. The player owns their native follow or leads independently.
/// No itinerary, saved consent, queued directions or remote knowledge of a guide's route.
/// </summary>
internal sealed class NpcCompanionJourney
{
	private const int StepLimit = 12;
	private readonly NpcAgentRuntime _runtime;
	private readonly IBody _body;
	private readonly IBody _partnerBody;
	private readonly SpatialLocation _offeredAt;
	private readonly bool _routine;
	private readonly string _purpose;
	private Accept? _offer;
	private int _steps;
	private int _notices;
	private bool _closed;
	private bool _accepted;
	private bool _together;
	private DateTime _validateAt;
	private IRoomExit? _authorisedExit;
	private IRoomExit? _lastCrossing;
	private bool _stepRoutine;
	private IMovement? _departure;
	private sealed record Sighting(IRoomExit Exit, IRoom Destination);
	private Sighting? _observedExit;
	private Sighting? _followExit;
	private DateTime _followUntil;
	private DateTime _checkAt;
	private DateTime _expires;
	private string _event = "Offer awaiting their answer.";

	internal AIControlledAI Definition { get; }
	internal ICharacter Actor { get; }
	internal ICharacter Partner { get; }
	internal bool Leading { get; }
	internal string Tool => Leading ? "offer_to_guide" : "join_as_follower";
	internal long Revision { get; private set; }
	private DateTime Now => _runtime.JourneyTime;

	internal NpcCompanionJourney(NpcAgentRuntime runtime, AIControlledAI ai, ICharacter actor, ICharacter partner,
		bool leading, string purpose, bool routine)
	{
		_runtime = runtime;
		Definition = ai;
		Actor = actor;
		Partner = partner;
		Leading = leading;
		_purpose = purpose;
		_routine = routine;
		_body = actor.Body;
		_partnerBody = partner.Body;
		_offeredAt = RouteSpatialService.Instance.GetEffectiveLocation(actor);
		_expires = Now.AddMinutes(1);
		_checkAt = _expires;
	}

	internal static bool Enabled(AIControlledAI ai) => ai.ThinkingEnabled && ai.Thinking.Route("companion") != "off";

	private static bool Together(ICharacter actor, ICharacter other) =>
		actor.Location is not null && ReferenceEquals(actor.Location, other.Location) && actor.RoomLayer == other.RoomLayer &&
		actor.ColocatedWith(other) && actor.CanInteractPlanar(other, PlanarInteractionKind.Physical) &&
		actor.CanSee(other) && other.CanSee(actor);

	internal static bool CanOffer(ICharacter actor, ICharacter partner) =>
		partner.IsPlayerCharacter && !partner.AffectedBy<LinkdeadLogout>() &&
		actor.Following is null && partner.Following is null && actor.Movement is null && partner.Movement is null &&
		NpcEmbodiedTools.CanWalkAlone(actor) && NpcEmbodiedTools.CanWalkAlone(partner) &&
		NpcAgentRuntime.JourneyFor(partner) is null && Together(actor, partner);

	private bool Permitted(bool routine) =>
		NpcAgentRuntime.MayUseEmbodiedTool(Actor, Definition, Tool, routine) &&
		NpcAgentRuntime.HasToolGrant(Actor, Definition, "move", routine) &&
		NpcAgentRuntime.HasToolGrant(Actor, Definition, "end_travel", routine) &&
		(Leading || NpcAgentRuntime.HasToolGrant(Actor, Definition, "follow", routine));

	private bool Current() =>
		!_closed && Now < _expires && Enabled(Definition) && Permitted(_routine) &&
		ReferenceEquals(Actor.Body, _body) && ReferenceEquals(Partner.Body, _partnerBody) &&
		Partner.IsPlayerCharacter && !Partner.AffectedBy<LinkdeadLogout>() && Actor.Following is null &&
		ReferenceEquals(Partner.Following, _accepted && Leading ? Actor : null) &&
		NpcEmbodiedTools.CanWalkAlone(Actor) && NpcEmbodiedTools.CanWalkAlone(Partner, leadingIndependently: _accepted && !Leading) &&
		CommandExecutionAuthority.IsCurrent(Actor, false) && CommandExecutionAuthority.IsCurrent(Partner, false);

	internal bool MayInvite() => Current() && CanOffer(Actor, Partner);

	internal void Offer()
	{
		var guide = Actor.HowSeen(Partner, true);
		var offer = Leading ? $"{guide} offers to guide you." : $"{guide} asks to walk with you, following your lead.";
		var consent = Leading ? "Accepting starts ordinary following. You may follow into danger." :
			"Accepting lets them follow your visible departures.";
		_offer = new Accept(Partner, new GenericProposal(_ => Answer(true), _ => Answer(false),
			() => Close("The invitation expired unanswered."), offer, "travel", Leading ? "escort" : "accompany"));
		foreach (var person in new[] { Actor, Partner })
		{
			person.OnStartMove += Started;
			person.OnMoved += Crossed;
			person.OnStopMove += Stopped;
			person.OnQuit += Quit;
		}

		Partner.AddEffect(_offer, TimeSpan.FromMinutes(1));
		Partner.OutputHandler.Send($"{offer} {consent} Use {"accept travel".ColourCommand()} or {"decline travel".ColourCommand()} within a minute. Either of you can end the walk at any time with {"stop travel".ColourCommand()}.");
	}

	private void Answer(bool accept)
	{
		if (_closed || _accepted) return;
		var proposalCurrent = _offer is not null && Partner.Effects.Contains(_offer);
		_offer = null;
		if (!proposalCurrent || !Current() || Actor.Movement is not null || Partner.Movement is not null ||
		    _offeredAt != RouteSpatialService.Instance.GetEffectiveLocation(Actor) || !Together(Actor, Partner))
		{
			Close("The travel offer is no longer available.");
			return;
		}
		if (!accept)
		{
			Close("They declined your invitation. Leave the choice with them.");
			return;
		}

		_accepted = true;
		_expires = Now.AddMinutes(10);
		if (Leading) Partner.Follow(Actor);
		if (!Current())
		{
			Close("The walk could not start.");
			return;
		}

		_together = true;
		NpcEmbodiedIntentEffect.For(Actor, Definition.Id)?.ResolveTravelOffer(true);
		Partner.OutputHandler.Send(Leading
			? $"You agree to follow {Actor.HowSeen(Partner)}. Use {"follow self".ColourCommand()} or {"stop travel".ColourCommand()} to stop."
			: $"You agree to lead {Actor.HowSeen(Partner)}. Use {"stop travel".ColourCommand()} to part ways.");
		Notify(Leading ? "They accepted. You are leading." : "They accepted. They will lead.");
	}

	private void Quit(IPerceivable who) => Close("You are no longer travelling together.", notify: false);

	internal void Close(string reason, bool notify = true, bool quiet = false, bool byChoice = false)
	{
		if (_closed) return;
		_closed = true;
		Revision++;
		_runtime.DetachJourney(this);
		foreach (var person in new[] { Actor, Partner })
		{
			person.OnStartMove -= Started;
			person.OnMoved -= Crossed;
			person.OnStopMove -= Stopped;
			person.OnQuit -= Quit;
		}
		if (_offer is not null && Partner.Effects.Contains(_offer)) Partner.RemoveEffect(_offer);
		if (_accepted && Leading && ReferenceEquals(Partner.Following, Actor)) Partner.CeaseFollowing();
		if (!quiet)
			Partner.OutputHandler.Send(_accepted ? "You are no longer travelling together." : "The travel invitation has ended.");
		if (NpcEmbodiedIntentEffect.For(Actor, Definition.Id) is { } intent)
		{
			intent.TravelChanged(false);
			if (Definition.UsesPlanning && !byChoice)
				intent.RecordExperience(Now, Tool, "interrupted", reason);
			intent.ResolveTravelOffer(false);
		}
		if (notify) _runtime.QueueCompanion(this, $"{reason} The arrangement has ended. No one will follow automatically. Your purpose was: {_purpose}");
	}

	internal void PlayerStopped() => Close(_accepted && Together(Actor, Partner)
		? "Your companion chose to stop here." : "You are no longer travelling together.");

	internal bool Settled => Actor.Movement is null && Partner.Movement is null;

	internal bool WithPartner(ICharacter speaker) =>
		_accepted && !_closed && ReferenceEquals(Partner, speaker) && Together(Actor, Partner);

	// A conversation can arrive before the one-second movement settling check.
	// Both people can already see this arrival. Do not generate another turn for it.
	internal bool ObserveTogether(ICharacter speaker)
	{
		if (!Settled || !WithPartner(speaker) || _steps >= StepLimit || Now >= _expires) return false;
		if (_checkAt < _expires)
		{
			// Publish the same receipt as Check. A rejected admission must leave
			// it available, and a submitted conversation consumes this revision.
			PublishArrival();
		}
		return !_closed;
	}

	internal string Status => !_accepted ? "offered" : _together && Together(Actor, Partner) ? "together" :
		_followExit is not null && Now < _followUntil ? "saw departure" : "separated";

	internal bool IsWayBack(IRoomExit exit) => _lastCrossing is { } previous &&
		ReferenceEquals(previous.Exit, exit.Exit) && ReferenceEquals(previous.Origin, exit.Destination) &&
		ReferenceEquals(previous.Destination, exit.Origin);

	internal object View(string? handle, string? here)
	{
		var state = Status;
		return new
		{
			your_role = Leading ? "guide" : "follower", state, last_event = _event,
			companion = Together(Actor, Partner) ? handle : null, crossings_left = StepLimit - _steps,
			destination_or_stopping_point = _purpose, you_are_now_at = here, next = NextChoice(state)
		};
	}

	private string NextChoice(string state)
	{
		if (!_accepted) return "They choose whether to accept. Wait for the answer.";
		if (Leading)
			return "Compare your present surroundings with the destination. Already there? Use end_travel now, before speaking or returning. " +
			       "Every move takes your companion along. Only lead another step if the journey still needs it. Speaking or waiting keeps the agreement.";
		return state switch
		{
			"saw departure" => "Your guide just went ahead. Use follow for that step if you intend to stay with them. The walk is still active.",
			"together" => "Have you reached your stopping point? Use end_travel if finished. Otherwise wait here for your guide's next step.",
			_ => "You've lost sight of your guide. Decide whether to wait or end_travel."
		};
	}

	internal bool ReadyToStep(bool following, bool routine)
	{
		if (!_accepted || following == Leading || _steps >= StepLimit || Actor.Movement is not null ||
		    !Current() || !Permitted(routine)) return false;
		return Leading
			? Partner.Movement is null && _together && Together(Actor, Partner)
			: _followExit is not null && Now < _followUntil && !Together(Actor, Partner);
	}

	internal bool Permits(IRoomExit exit) => Leading || _followExit is { } seen && Now < _followUntil &&
		ReferenceEquals(seen.Exit, exit) && ReferenceEquals(seen.Destination, exit.Destination);

	// Only this invocation of the ordinary move tool can start a guided step.
	// A second movement from a different source never acquires the player's consent.
	internal bool Step(IRoomExit exit, bool routine)
	{
		if (!ReadyToStep(!Leading, routine) || !Permits(exit) || !VisibleExit(exit)) return false;
		_stepRoutine = routine;
		_authorisedExit = exit;
		try { return Actor.Move(exit); }
		finally { _authorisedExit = null; }
	}

	private bool VisibleExit(IRoomExit exit) =>
		ReferenceEquals(Actor.Location, exit.Origin) && Definition.AllowedRoomIds.Contains(exit.Destination.Id) &&
		Actor.Location.ExitsFor(Actor).Any(candidate => ReferenceEquals(candidate, exit)) && Actor.CanSee(Actor.Location, exit);

	internal bool CanFollowGuide(IMovement movement) =>
		_accepted && Leading && _authorisedExit is not null && ReferenceEquals(_authorisedExit, movement.Exit) &&
		ReferenceEquals(Actor.Movement, movement) && Current() && Together(Actor, Partner) &&
		Partner.Movement is null && Permitted(_stepRoutine);

	private void Started(object? sender, MoveEventArgs args)
	{
		if (_closed) return;
		// The first departure can still be acted on even if the leader is already
		// moving again elsewhere. A remote event is neither a sighting nor a veto.
		if (_accepted && !Leading && ReferenceEquals(args.Mover, Partner) && !Together(Actor, Partner)) return;
		Revision++;
		if (!_accepted)
		{
			Close("You parted before they accepted.", notify: false);
			return;
		}
		var movement = args.Movement;
		if (ReferenceEquals(args.Mover, Partner) && !Leading)
		{
			// Observe at departure, not by looking up a distant player's new location.
			_departure = movement;
			_observedExit = movement.ExitFor(Actor) is { } seen && VisibleExit(seen)
				? new Sighting(seen, seen.Destination) : null;
			_followExit = null;
			return;
		}

		if (_authorisedExit is not { } exit || !ReferenceEquals(movement.Exit, exit))
		{
			Close("The two of you set off separately.");
			return;
		}

		var who = (ICharacter)args.Mover;
		var layer = who.RoomLayer;
		var destination = exit.Destination;
		var routine = _stepRoutine;
		if (movement is MudSharp.Movement.Movement crossing)
			crossing.RequireContinuedConsent(() =>
				Current() && Permitted(routine) && ReferenceEquals(who.Movement, movement) &&
				movement.CharacterMovers.Count() == 1 && who.RoomLayer == layer &&
				ReferenceEquals(who.Location, exit.Origin) && ReferenceEquals(exit.Destination, destination) &&
				Definition.AllowedRoomIds.Contains(destination.Id) &&
				who.Location.ExitsFor(who).Any(candidate => ReferenceEquals(candidate, exit)) &&
				who.CanSee(who.Location, exit) &&
				(!Leading || CompanionOnStep(who, exit)));
	}

	private bool CompanionOnStep(ICharacter who, IRoomExit exit)
	{
		var other = ReferenceEquals(who, Actor) ? Partner : Actor;
		return ReferenceEquals(other.Location, exit.Destination) || Together(Actor, Partner) &&
			ReferenceEquals(other.Movement?.Exit, exit);
	}

	private void Crossed(object? sender, MoveEventArgs args) => MovementResult(args, true);
	private void Stopped(object? sender, MoveEventArgs args)
	{
		if (args.Movement.Phase == MovementPhase.OriginalRoom) MovementResult(args, false);
	}

	private void MovementResult(MoveEventArgs args, bool crossed)
	{
		if (_closed || !_accepted) return;
		var mine = ReferenceEquals(args.Mover, Actor);
		if (mine && crossed)
		{
			_steps++;
			_lastCrossing = args.Movement.ExitFor(Actor);
			_followExit = null;
		}
		if (!mine && !Leading)
		{
			if (!ReferenceEquals(args.Movement, _departure)) return;
			_departure = null;
			_followExit = crossed ? _observedExit : null;
			_observedExit = null;
			_followUntil = Now.AddSeconds(45);
		}
		Revision++;
		_together = false;
		// A fast walker can finish before the other has even left the room.
		// Wait for native movement and a brief pause before reporting the result.
		_checkAt = Now.AddSeconds(1);
		_event = crossed ? "A crossing finished." : mine ? "You stopped before crossing." : "The other walker stopped.";
	}

	internal void Check(DateTime now)
	{
		if (_closed) return;
		if (now >= _expires)
		{
			Close(_accepted ? "Your travel arrangement expired." : "Your invitation expired unanswered.");
			return;
		}
		if (!_accepted)
		{
			if (_offer is null || !Partner.Effects.Contains(_offer)) Close("The invitation lapsed.");
			return;
		}
		if (now >= _validateAt)
		{
			_validateAt = now.AddSeconds(2);
			if (Partner.AffectedBy<LinkdeadLogout>() || !Partner.State.IsAble() || !Actor.State.IsAble() ||
			    !ReferenceEquals(Partner.Following, Leading ? Actor : null) || Partner.Party is not null ||
			    Actor.Party is not null || Actor.Combat is not null || Partner.Combat is not null)
			{
				Close("You can no longer travel together.");
				return;
			}
		}
		if (now < _checkAt) return;
		if (Actor.Movement is not null || Leading && Partner.Movement is not null)
		{
			_checkAt = now.AddSeconds(1);
			return;
		}
		if (!Current() || _steps >= StepLimit)
		{
			Close("The travel arrangement reached its limit or is no longer possible.");
			return;
		}
		PublishArrival();
	}

	private void PublishArrival()
	{
		_checkAt = _expires;
		_together = Together(Actor, Partner);
		if (_together) _followExit = null;
		Notify(_together ? $"{_event} You can see your companion with you here." :
			_followExit is not null && Now < _followUntil ? "You saw your guide take the next step of your shared walk." :
			"Your companion is no longer in sight. You cannot tell where they are now.");
	}

	private void Notify(string message)
	{
		if (++_notices > 24)
		{
			Close("You reached the limit for this walk.");
			return;
		}
		Revision++;
		_event = message;
		_runtime.QueueCompanion(this, message);
	}
}
