#nullable enable
using MudSharp.Effects.Concrete;
using MudSharp.Framework;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	private AnimalAI? EmbodiedHuntingAI() => _npc is INPC npc
		? npc.AIs.OfType<AnimalAI>().FirstOrDefault(x => x.Hunting.Enabled && x.Hunting.EmbodiedControl)
		: null;

	private AnimalHuntEffect? ActiveEmbodiedHunt()
	{
		if (EmbodiedHuntingAI() is not { } ai) return null;
		return _npc.EffectsOfType<AnimalHuntEffect>().FirstOrDefault(x =>
			x.AiId == ai.Id && x.EmbodiedControllerId == _ai.Id);
	}

	private bool IsHuntTarget(Target target) => _journey is null && target.Kind == "character" && target.Entity is ICharacter prey &&
		EmbodiedHuntingAI() is { } ai && ActiveEmbodiedHunt() is null &&
		StillPerceivable(target) && EligibleFor("Hunting eligibility", () => ai.CanEmbodiedHuntTarget(_npc, prey, _ai, _preview));

	private object? HuntView()
	{
		if (!Grants("hunt") || EmbodiedHuntingAI() is not { } ai) return null;
		var hunt = ActiveEmbodiedHunt();
		if (hunt is null) return new { configured = true, active = false };
		var target = _targets.Values.FirstOrDefault(x => x.Entity is ICharacter character && character.Id == hunt.TargetId);
		return new
		{
			configured = true,
			active = true,
			phase = hunt.Phase.DescribeEnum(),
			target = target?.Name,
			last_seen = target is null ? "elsewhere" : "here",
			range = ai.Hunting.PursuitRange,
			allowed_rooms = hunt.EmbodiedAllowedRooms?.Count ?? 0
		};
	}

	private NpcToolOutcome ExecuteHunting(string tool, string targetHandle)
	{
		if (tool == "abandon_hunt")
		{
			var ai = EmbodiedHuntingAI();
			return ai is not null && ai.AbandonEmbodiedHunt(_npc, _ai)
				? NpcToolOutcome.Success("Abandoned the pursuit. If combat is under way, the native animal tactic will attempt to withdraw.")
				: NpcToolOutcome.Refused("There is no active hunt for this embodied controller to abandon.");
		}
		if (!_targets.TryGetValue(targetHandle, out var target) || !IsHuntTarget(target) || target.Entity is not ICharacter prey)
			return NpcToolOutcome.Refused("That prey is no longer currently visible and eligible.");
		var hunter = EmbodiedHuntingAI();
		return hunter is not null && hunter.BeginEmbodiedHunt(_npc, prey, _ai)
			? NpcToolOutcome.Success("Started the native pursuit. Check the current scene and hunt status after movement or combat changes.")
			: NpcToolOutcome.Refused("The native hunting rules or allowed territory prevent starting this pursuit.");
	}
}
