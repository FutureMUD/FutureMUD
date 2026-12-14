#nullable enable
using MudSharp.Body.Needs;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	private sealed record ResourceObservation(long Room, string Place, string Kind, string Source, long SourceId);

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
			.OrderByDescending(x => Needed(x.Kind)).ThenBy(x => x.Missing || x.Dry).ThenByDescending(x => x.Uses > 0)
			.ThenByDescending(x => x.Seen).Take(4)
			.Select(x => new { purpose = NpcResourceRecollections.Purpose(x.Kind),
				source = x.RememberedSource, place = x.Place,
				kind = x.Kind, experience = x.Uses == 0 ? "seen" : x.Uses == 1 ? "used once" : "used repeatedly",
				last_seen_hours_ago = (int)(now - x.Seen).TotalHours, not_seen_on_recent_check = x.Missing,
				last_seen_empty = x.Dry, lasting_memory = x.Lasting,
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
		return kind is null ? null : new(_npc.Location.Id, _npc.Location.HowSeen(_npc, colour: false), kind, target.Name, (target.Entity as IGameItem)?.Id ?? 0);
	}

	private void LearnSource(ResourceObservation? source, bool confirmed)
	{
		if (source is null || _ai.ResourceMemoryLimit == 0 || _npc.Location?.Id != source.Room) return;
		var intent = NpcAgentRuntime.Intent(_npc, _ai);
		intent.Resources.Observe(source.Room, source.Place, source.Kind, source.Source, confirmed, _ai.ResourceMemoryLimit, DateTime.UtcNow, source.SourceId);
		intent.RefreshSavedEffect();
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
		var result = InspectAndRefreshSources(target);
		if (target.Kind != "room" || !CanGatherHere() || !_npc.CanSee(_npc.Location)) return result;
		var facts = new List<string>(2);
		bool Usable(string tool) => Grants(tool) && AvailableNow(NpcCapabilityRegistry.Get(tool));
		bool? bite = Grants("eat") || Grants("graze") ? Usable("eat") || Usable("graze") : null;
		bool? drink = Grants("drink") ? Usable("drink") : null;
		if (bite is not null) facts.Add(bite.Value ? "a bite within reach" : "no ready food within reach");
		if (drink is not null) facts.Add(drink.Value ? "a drink within reach" : "no ready drink within reach");
		if (facts.Count == 0) return result;
		if (_ai.ResourceMemoryLimit > 0 && NpcEmbodiedIntentEffect.For(_npc, _ai.Id) is { } intent &&
		    intent.Resources.RecordLook(_npc.Location.Id, bite, drink, DateTime.UtcNow))
			intent.RefreshSavedEffect();
		var fact = $"You looked around and saw {facts.ListToString()}.";
		return result with { InspectionFact = fact, Message = $"{fact} Description of the place: {result.Message}" };
	}

	private NpcToolOutcome InspectAndRefreshSources(Target target)
	{
		var description = Inspect(target);
		if (target.Entity is IGameItem item && CheckVisibleWater(item) is { } water)
			description += " " + water;
		if (_ai.ResourceMemoryLimit == 0 || target.Kind != "room" || !CanGatherHere() ||
		    NpcEmbodiedIntentEffect.For(_npc, _ai.Id) is not { } intent) return NpcToolOutcome.Success(description);
		var remembered = intent.Resources.Recall(_ai.AllowedRoomIds, _ai.ResourceMemoryLimit, DateTime.UtcNow)
			.Where(x => x.Room == _npc.Location.Id && !x.Missing).ToArray();
		if (remembered.Length == 0 || !_npc.CanSee(_npc.Location)) return NpcToolOutcome.Success(description);

		// An inspection can take place after the model's snapshot, and the prompt deliberately omits
		// excess items. Only revise a recollection following a fresh, sufficiently complete local look.
		const int limit = 32;
		var floor = _npc.Location.GameItems.Where(x => x.RoomLayer == _npc.RoomLayer).Take(limit + 1).ToList();
		if (floor.Count > limit) return NpcToolOutcome.Success(description);
		var visible = floor.Where(x => _npc.CanSee(x)).ToList();
		foreach (var parent in visible.ToArray())
		{
			if (parent.GetItemType<IContainer>() is not { } container ||
			    parent.GetItemType<IOpenable>() is { IsOpen: false }) continue;
			visible.AddRange(container.Contents.Take(limit + 1).Where(x => _npc.CanSee(x)));
			if (visible.Count > limit || container.Contents.Skip(limit).Any()) return NpcToolOutcome.Success(description);
		}
		foreach (var site in remembered)
		{
			// Foraged items are revealed by searching. A failed native search records that outcome.
			if (site.Kind == "forage") continue;
			var candidates = visible.Where(x => site.SourceId == 0 || site.SourceId == x.Id);
			if (site.Kind == "water source" && candidates.FirstOrDefault(x => x.Id == site.SourceId) is { } source &&
			    CheckVisibleWater(source) is { } state)
				description += $" {source.HowSeen(_npc, colour: false)}: {state}";
			var seen = site.Kind switch
			{
				"pasture" => CanBrowse(site.Source),
				"water source" => candidates.Any(x => x.GetItemType<ILiquidContainer>() is WaterSourceGameItemComponent),
				"drinking vessel" => candidates.Any(x => x.GetItemType<ILiquidContainer>() is not null),
				"carcass" => candidates.Any(x => x.GetItemType<ICorpse>() is not null),
				_ => candidates.Any(x => x.GetItemType<IEdible>() is not null)
			};
			if (!seen && intent.Resources.Miss(site.Room, site.Kind)) intent.RefreshSavedEffect();
		}
		return NpcToolOutcome.Success(description);
	}

	private string? CheckVisibleWater(IGameItem item)
	{
		if (item.GetItemType<ILiquidContainer>() is not WaterSourceGameItemComponent { IsOpen: true } water ||
		    !NpcCanReachItem(item)) return null;
		var empty = water.LiquidVolume <= 0;
		if (_ai.ResourceMemoryLimit > 0 && NpcEmbodiedIntentEffect.For(_npc, _ai.Id) is { } intent &&
		    intent.Resources.CheckWater(_npc.Location.Id, item.Id, empty, DateTime.UtcNow))
			intent.RefreshSavedEffect();
		return empty ? "You can see that it is empty." : "You can see liquid in it.";
	}
}
