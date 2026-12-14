#nullable enable

using MudSharp.Character;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	private static IEnumerable<NpcCapability> CompanionCapabilities()
	{
		yield return Native("offer_to_guide", "movement",
			"Offer to show someone the way. You choose the route and lead. They follow you. Name your destination (1-120 characters). After acceptance choose each exit with move and use end_travel on arrival.",
			NpcToolEffect.World, (v, a) => v.OfferTravel(a, true), targets: v => v.TravelCandidates(true),
			argument: "destination", oncePerTurn: true);
		yield return Native("join_as_follower", "movement",
			"Ask someone to lead you. They choose the route. You follow them. Record the agreed destination or when you intend to stop (1-120 characters) so you can recognise arrival. After acceptance use follow for each witnessed departure.",
			NpcToolEffect.World, (v, a) => v.OfferTravel(a, false), targets: v => v.TravelCandidates(false),
			argument: "destination_or_stopping_point", oncePerTurn: true);
		yield return Native("follow", "movement",
			"Take the visible exit you just saw your agreed guide use. You make one ordinary crossing. If you lose sight of them you don't know where they are.",
			NpcToolEffect.World, (v, a) => v.OnTarget(a.Target, t => v.Move(t, true)),
			targets: v => v.TravelExits(true), movement: true);
		yield return Native("end_travel", "movement",
			"End a walk at your destination or if you part. Use before saying goodbye. Withdraw a pending offer. This moves nobody.",
			NpcToolEffect.World, (v, _) => v.EndTravel(), when: v => v._journey is not null && v.JourneyCurrent(),
			oncePerTurn: true) with { Immediate = true };
	}

	private readonly NpcCompanionJourney? _journey;
	private readonly long _journeyRevision;

	private bool JourneyCurrent() => ReferenceEquals(_journey,
		NpcCompanionJourney.Enabled(_ai) ? NpcAgentRuntime.JourneyFor(_npc) : null) &&
		(_journey is null || _journeyRevision == _journey.Revision);

	private object? JourneyView() => _journey?.View(CharacterHandle(_journey.Partner),
		_targets.Values.FirstOrDefault(x => x.Kind == "room") is { } here ? Bound(here.Name) : null);

	private IEnumerable<string> TravelCandidates(bool leading)
	{
		if (!JourneyCurrent() || _journey is not null || PatrolInProgress || ActiveEmbodiedHunt() is not null || !Grants("move") ||
		    !Grants("end_travel") || !leading && !Grants("follow") ||
		    !FreeToAct("follow", blocker: "movement") ||
		    !NpcCompanionJourney.Enabled(_ai) || _npc is not INPC) return [];

		return Handles(t => t is { Kind: "character", Entity: ICharacter other } &&
			NpcCompanionJourney.CanOffer(_npc, other));
	}

	private NpcToolOutcome OfferTravel(NpcActionInput input, bool leading)
	{
		var purpose = input.Argument.Trim();
		if (purpose.Length is 0 or > 120 || purpose.Any(char.IsControl))
			return NpcToolOutcome.Refused("Describe the purpose briefly on one line.");
		if (_targets[input.Target].Entity is not ICharacter partner || !JourneyCurrent() || !CanControlHere())
			return NpcToolOutcome.Refused("That person is no longer available.");
		return NpcAgentRuntime.For(_npc.Gameworld).OfferJourney(_ai, _npc, partner, leading, purpose, _routine);
	}

	private NpcToolOutcome EndTravel()
	{
		if (_journey is null || !JourneyCurrent() ||
		    !NpcAgentRuntime.MayUseEmbodiedTool(_npc, _ai, "end_travel", _routine))
			return NpcToolOutcome.Refused("That arrangement is no longer current.");
		_journey.Close("You ended the travel arrangement.", notify: false, byChoice: true);
		return NpcToolOutcome.Success("You released the travel arrangement here. Nobody moved.");
	}

	private IEnumerable<string> TravelExits(bool following)
	{
		if (_npc.Party is not null || !JourneyCurrent() || PatrolInProgress || !Grants("move") || !IndependentBody(_npc) ||
		    MovementBlockedByActivity()) return [];
		if (_journey is null)
			return following ? [] : Handles(t => t.Kind == "exit");
		if (!Grants("end_travel") || !Grants(_journey.Tool) ||
		    !_journey.ReadyToStep(following, _routine)) return [];
		return Handles(t => t is { Kind: "exit", Entity: IRoomExit exit } && _journey.Permits(exit) && StillPerceivable(t));
	}

	internal static bool CanWalkAlone(ICharacter actor, bool leadingIndependently = false) =>
		actor.State.IsAble() && actor.Combat is null && actor.Party is null &&
		(leadingIndependently || actor.QueuedMoveCommands.Count == 0) && IndependentBody(actor);
}
