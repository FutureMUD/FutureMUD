#nullable enable
using MudSharp.Body.Needs;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	private sealed record ResourceObservation(long Room, string Place, string Kind, string Source);

	internal static object? LearnedResourceView(AIControlledAI ai, ICharacter npc)
	{
		if (ai.ResourceMemoryLimit == 0 || npc.Location is not { } room ||
		    NpcEmbodiedIntentEffect.For(npc, ai.Id) is not { } intent) return null;
		var now = DateTime.UtcNow;
		var status = npc.NeedsModel?.Status ?? 0;
		bool Needed(string kind) => NpcResourceRecollections.Purpose(kind) == "food"
			? (status & (NeedsResult.Hungry | NeedsResult.Starving)) != 0
			: (status & (NeedsResult.Thirsty | NeedsResult.Parched)) != 0;
		return intent.Resources.Recall(ai.AllowedRoomIds, ai.ResourceMemoryLimit, now)
			.OrderByDescending(x => Needed(x.Kind)).ThenBy(x => x.Missing).ThenByDescending(x => x.Uses > 0)
			.ThenByDescending(x => x.Seen).Take(4)
			.Select(x => new { purpose = NpcResourceRecollections.Purpose(x.Kind), source = x.Source, place = x.Place,
				kind = x.Kind, experience = x.Uses == 0 ? "seen" : x.Uses == 1 ? "used once" : "used repeatedly",
				last_seen_hours_ago = (int)(now - x.Seen).TotalHours, not_seen_on_recent_check = x.Missing,
				here = room.Id == x.Room, remembered_way = intent.Resources.NextDirection(room.Id, x.Room, ai.AllowedRoomIds) }).ToArray();
	}

	private ResourceObservation? SourceAt(Target target, string? action = null)
	{
		if (_ai.ResourceMemoryLimit == 0 || !CanControlHere()) return null;
		string? kind = null;
		if (target.Entity is LocalYield yield && CanUseYield(target.Kind, yield))
			kind = target.Kind == "graze" ? "pasture" : "forage";
		if (target.Entity is IGameItem item && CanConsumeHere(item) &&
		    (item.Location == _npc.Location || item.ContainedIn?.Location == _npc.Location))
		{
			if (action != "eat" && item.GetItemType<ILiquidContainer>() is { } vessel && CanConsumePortion("drink", item) &&
			    vessel.LiquidMixture?.GetNeedFulfiller().ThirstPoints > 0)
				kind = vessel is WaterSourceGameItemComponent ? "water source" : "drinking vessel";
			else if (action != "drink" && CanConsumePortion("eat", item))
				kind = item.IsItemType<ICorpse>() ? "carcass" : "food";
		}
		return kind is null ? null : new(_npc.Location.Id, _npc.Location.HowSeen(_npc, colour: false), kind, target.Name);
	}

	private void LearnSource(ResourceObservation? source, bool confirmed)
	{
		if (source is null || _ai.ResourceMemoryLimit == 0 || _npc.Location?.Id != source.Room) return;
		var intent = NpcAgentRuntime.Intent(_npc, _ai);
		intent.Resources.Observe(source.Room, source.Place, source.Kind, source.Source, confirmed, _ai.ResourceMemoryLimit, DateTime.UtcNow);
		intent.Changed = true;
	}

	private NpcToolOutcome RememberSeenSource(Target target)
	{
		var source = SourceAt(target);
		if (source is null) return NpcToolOutcome.Refused("You cannot identify a source here.");
		LearnSource(source, false);
		return NpcToolOutcome.Success("You remember seeing it here.");
	}

	private NpcToolOutcome InspectAndReviewSite(Target target)
	{
		var description = Inspect(target);
		if (_ai.ResourceMemoryLimit == 0 || target.Kind != "room" || !CanGatherHere() ||
		    NpcEmbodiedIntentEffect.For(_npc, _ai.Id) is not { } intent) return NpcToolOutcome.Success(description);
		var visibleKinds = _targets.Values.Select(x => SourceAt(x)?.Kind).Where(x => x is not null).ToHashSet();
		foreach (var site in intent.Resources.Recall(_ai.AllowedRoomIds, _ai.ResourceMemoryLimit, DateTime.UtcNow)
			         .Where(x => x.Room == _npc.Location.Id && !visibleKinds.Contains(x.Kind)).ToArray())
			if (intent.Resources.Miss(site.Room, site.Kind)) intent.Changed = true;
		return NpcToolOutcome.Success(description);
	}
}
