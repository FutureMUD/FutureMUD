#nullable enable

using MudSharp.Accounts;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Movement;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcAgentRuntime
{
	// Only parties this service actually created can be released. Party membership and
	// a player's acceptance are never recovered from a saved mission or a name match.
	private readonly Dictionary<ICharacter, NpcEmbodiedIntentEffect> _patrols = new(ReferenceEqualityComparer.Instance);

	internal static bool OrdinaryRecruit(ICharacter candidate) =>
		candidate is INPC { IsPrimaryInstance: true, GroupAI: null } npc && !npc.IsPlayerCharacter &&
		npc.PermissionLevel == PermissionLevel.NPC && !npc.AIs.OfType<AIControlledAI>().Any() &&
		!npc.AffectedBy<IPauseAIEffect>() && !npc.AffectedBy<IPossessedBodyEffect>() &&
		!npc.AffectedBy<ILiveBodyPossessionEffect>() && !npc.EffectsOfType<PerformanceClaimEffect>().Any() &&
		!npc.CombinedEffectsOfType<PatrolMemberEffect>().Any() && CommandExecutionAuthority.IsCurrent(npc, false);

	internal static void RegisterPatrol(ICharacter npc, NpcEmbodiedIntentEffect intent, IParty party)
	{
		var runtime = For(npc.Gameworld);
		if (runtime._patrols.TryGetValue(npc, out var old)) ReleasePatrol(old);
		intent.PatrolParty = party;
		intent.PatrolVolunteer = null;
		runtime._patrols[npc] = intent;
	}

	internal static void ReleasePatrol(NpcEmbodiedIntentEffect intent, IParty? expected = null)
	{
		if (intent.PatrolParty is not { } party || expected is not null && !ReferenceEquals(expected, party)) return;
		intent.PatrolParty = null;
		intent.PatrolVolunteer = null;
		if (intent.Owner is not ICharacter leader) return;
		if (leader.Gameworld is { } world && Worlds.TryGetValue(world, out var r) &&
		    ReferenceEquals(r._patrols.GetValueOrDefault(leader), intent)) r._patrols.Remove(leader);
		if (ReferenceEquals(leader.Party, party) && ReferenceEquals(party.Leader, leader))
			party.Disband();
	}

	private void ReleasePatrols(AIControlledAI? definition = null)
	{
		foreach (var intent in _patrols.Values.Where(x => definition is null || x.AiId == definition.Id).ToArray())
			ReleasePatrol(intent);
	}

	private object? PatrolCue(Turn turn, NpcEmbodiedIntentEffect intent)
	{
		if (!turn.AI.PatrolConfigured || !turn.AI.EmbodiedTools.Contains("patrol_status") ||
		    intent.Patrol is not { } state) return null;
		if (state.Assignment != turn.AI.PatrolAssignment) return new { previous_order_superseded = true };
		if (!state.Running) return null;
		return new
		{
			at_muster = turn.Npc.Location?.Id == turn.AI.PatrolMuster,
			party_together = intent.PatrolParty is { } party && ReferenceEquals(turn.Npc.Party, party) &&
				state.Roster.All(id => party.CharacterMembers.Any(x => x is INPC && x.Id == id &&
					x.ColocatedWith(turn.Npc) && turn.Npc.CanSee(x))),
			volunteer_with_you = intent.PatrolVolunteer is { } pc && ReferenceEquals(pc.Party, intent.PatrolParty) &&
				pc.ColocatedWith(turn.Npc) && turn.Npc.CanSee(pc),
			expired = state.Deadline <= Now
		};
	}
}
