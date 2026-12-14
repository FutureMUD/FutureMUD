#nullable enable

using MudSharp.Character;
using MudSharp.Effects.Concrete;
using MudSharp.Movement;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcAgentRuntime
{
	private sealed record CompanionNotice(NpcCompanionJourney Journey, long Revision, string Text, DateTime Due);
	private readonly Dictionary<ICharacter, NpcCompanionJourney> _journeys = new(ReferenceEqualityComparer.Instance);
	private readonly Dictionary<ICharacter, NpcCompanionJourney> _travellers = new(ReferenceEqualityComparer.Instance);
	private readonly Dictionary<ICharacter, CompanionNotice> _companionNotices = new(ReferenceEqualityComparer.Instance);
	internal DateTime JourneyTime => Now;

	internal static NpcCompanionJourney? JourneyFor(ICharacter actor)
	{
		if (actor.Gameworld is not { } world || !Worlds.TryGetValue(world, out var runtime)) return null;
		return runtime._journeys.GetValueOrDefault(actor) ?? runtime._travellers.GetValueOrDefault(actor);
	}

	internal NpcToolOutcome OfferJourney(AIControlledAI ai, ICharacter npc, ICharacter partner,
		bool leading, string purpose, bool routine)
	{
		var trip = new NpcCompanionJourney(this, ai, npc, partner, leading, purpose, routine);
		if (!trip.MayInvite() || JourneyFor(npc) is not null || JourneyFor(partner) is not null ||
		    _journeys.Count >= 128 || !ReferenceEquals(npc.Gameworld, partner.Gameworld))
			return NpcToolOutcome.Refused("You cannot start travelling together right now.");
		_journeys.Add(npc, trip);
		_travellers.Add(partner, trip);
		_companionNotices.Remove(npc);
		try
		{
			NpcEmbodiedIntentEffect.For(npc, ai.Id)?.TravelChanged(true);
			trip.Offer();
		}
		catch
		{
			trip.Close("Invitation failed.", notify: false, quiet: true);
			throw;
		}
		return NpcToolOutcome.Pending(NpcEmbodiedIntentEffect.TravelOffered) with { EndsTurn = true };
	}

	internal void DetachJourney(NpcCompanionJourney trip)
	{
		_journeys.Remove(trip.Actor);
		_travellers.Remove(trip.Partner);
		_companionNotices.Remove(trip.Actor);
	}

	internal static bool StopTravel(ICharacter player)
	{
		if (JourneyFor(player) is not { } trip || !ReferenceEquals(trip.Partner, player)) return false;
		trip.PlayerStopped();
		return true;
	}

	internal static bool IsGuidedFollower(ICharacter actor, IMove leader) =>
		JourneyFor(actor) is { Leading: true } trip && ReferenceEquals(trip.Partner, actor) &&
		ReferenceEquals(trip.Actor, leader);

	internal static bool PermitFollow(ICharacter actor, IMove leader, IMovement movement) =>
		JourneyFor(actor) is not { Leading: true } trip || !ReferenceEquals(trip.Partner, actor) ||
		ReferenceEquals(trip.Actor, leader) && trip.CanFollowGuide(movement);

	internal static void StoppedFollowing(ICharacter follower, IMove previous)
	{
		if (IsGuidedFollower(follower, previous)) StopTravel(follower);
	}

	internal void QueueCompanion(NpcCompanionJourney trip, string text)
	{
		var ai = trip.Definition;
		if (!NpcCompanionJourney.Enabled(ai) || !Policy.IsActive || _companionNotices.Count >= 128) return;
		// Leave a real opportunity to pause between legs. A newer signal supersedes this one.
		var pause = TimeSpan.FromSeconds(trip.Leading && JourneyFor(trip.Actor) is not null ? 6 : 2);
		var due = Now + (ai.DebounceWindow > pause ? ai.DebounceWindow : pause);
		_companionNotices[trip.Actor] = new(trip, trip.Revision, text, due);
		Journal(trip.Actor, ai).Add(Now, 0, "Companion", text);
	}

	// A quick model reply would be discarded while a native arrival is still
	// finishing. Keep the conversation queued under its original deadline.
	internal bool ReadyForConversation(ICharacter npc, ICharacter? speaker) =>
		speaker is null || !_journeys.TryGetValue(npc, out var trip) ||
		!ReferenceEquals(trip.Partner, speaker) || trip.Settled;

	// A closed journey is detached immediately, but its partner may still be talking.
	// Keep the notice until a request containing it is actually submitted.
	internal string? CompanionUpdateFor(ICharacter npc, ICharacter speaker) =>
		_companionNotices.TryGetValue(npc, out var notice) && ReferenceEquals(notice.Journey.Partner, speaker) &&
		notice.Revision == notice.Journey.Revision && Now < notice.Due + notice.Journey.Definition.DecisionDeadline
			? notice.Text : null;

	internal bool IncludeCompanionInConversation(ICharacter npc, ICharacter speaker)
	{
		if (_journeys.TryGetValue(npc, out var trip) && !trip.ObserveTogether(speaker)) return false;
		return CompanionUpdateFor(npc, speaker) is not null && _companionNotices.Remove(npc);
	}

	private void CheckJourneys()
	{
		if (_journeys.Count == 0 && _companionNotices.Count == 0) return;
		var now = Now;
		foreach (var trip in _journeys.Values.ToArray())
		{
			try { trip.Check(now); }
			catch (Exception ex)
			{
				trip.Close("Travel interrupted.", notify: false, quiet: true);
				Journal(trip.Actor, trip.Definition).Add(now, 0, "Companion interrupted", ex.GetType().Name);
			}
		}
		if (_companionNotices.Count == 0) return;
		foreach (var (npc, notice) in _companionNotices.ToArray())
		{
			if (now < notice.Due) continue;
			var ai = notice.Journey.Definition;
			if (notice.Revision != notice.Journey.Revision || now >= notice.Due + ai.DecisionDeadline ||
			    !NpcCompanionJourney.Enabled(ai) || !Policy.IsActive || now < _backoffUntil ||
			    !ReferenceEquals(Definition(npc), ai) || !Present(npc, null, ai))
			{
				_companionNotices.Remove(npc);
				continue;
			}

			if (npc.Movement is not null || _queue.Count >= 128 ||
			    _queue.Any(x => ReferenceEquals(x.Npc, npc)) || _running.Any(x => ReferenceEquals(x.Turn.Npc, npc)))
				continue;
			_companionNotices.Remove(npc);
			var turn = new Turn(ai, npc, null, false, notice.Text, now, now + ai.DecisionDeadline, null,
				"companion", ++_nextTurn) { Companion = notice };
			// A declined or expired offer must not start an autonomous re-invitation cycle.
			turn.SpentTools.UnionWith(["offer_to_guide", "join_as_follower"]);
			EnqueueTurn(turn);
			Trace(turn, "Queued", $"companion to {turn.Level}");
		}
	}

	private void ReleaseJourneys(AIControlledAI? ai = null)
	{
		foreach (var trip in _journeys.Values.Where(x => ai is null || x.Definition.Id == ai.Id).ToArray())
			trip.Close("Travel interrupted.", notify: false);
		foreach (var pair in _companionNotices.Where(x => ai is null || x.Value.Journey.Definition.Id == ai.Id).ToArray())
			_companionNotices.Remove(pair.Key);
	}
}
