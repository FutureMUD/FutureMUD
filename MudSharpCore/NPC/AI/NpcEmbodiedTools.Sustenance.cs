#nullable enable
using MudSharp.Body;
using MudSharp.Body.Needs;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems.Prototypes;
using MudSharp.Movement;
using MudSharp.Work.Foraging;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	// These are builder-authored directions, never a live inventory of a distant room.
	internal static object? KnownResourceView(AIControlledAI ai, ICharacter npc)
	{
		if (ai.KnownResources.Count == 0) return null;
		var memory = ai.ResourceMemoryLimit > 0 ? NpcEmbodiedIntentEffect.For(npc, ai.Id)?.Resources : null;
		var now = DateTime.UtcNow;
		return ai.KnownResources.Where(x => ai.AllowedRoomIds.Contains(x.RoomId))
			.Select(x => new
			{
				purpose = x.Purpose, landmark = x.Landmark, here = x.RoomId == npc.Location?.Id,
				last_check = memory?.LastLook(x.RoomId, x.Purpose, now)
			}).ToArray();
	}

	private sealed record LocalYield(SpatialLocation Site, IForagableProfile Profile, string Type);
	private sealed class ForageFinding(ICharacter actor, AIControlledAI mind, bool found) : Effect(actor)
	{
		protected override string SpecificEffectType => "NpcForageFinding";
		internal AIControlledAI Mind { get; } = mind;
		internal string Result { get; } = found ? "You found something while foraging." : "Your forage search turned up nothing.";
		public override string Describe(IPerceiver voyeur) => Result;
	}

	private bool CanGatherHere() => _npc.Combat is null && _npc.Movement is null && _npc.RoomLayer == RoomLayer.GroundLevel &&
		!_npc.CombinedEffectsOfType<IEffect>().Any(x => x.IsBlockingEffect("general"));

	private void ObserveLocalYields()
	{
		if ((!Grants("graze") && !Grants("forage")) || !CanControlHere() || !CanGatherHere() ||
		    _npc.Location.ForagableProfile is not { } profile) return;
		var site = RouteSpatialService.Instance.GetEffectiveLocation(_npc);
		void Offer(string tool, IEnumerable<string> types)
		{
			foreach (var type in types.Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase).Take(_routine ? 4 : 8))
				Add(tool, type, new LocalYield(site, profile, type), "local yield");
		}
		if (Grants("graze")) Offer("graze", _npc.Race.EdibleForagableYields.Select(x => x.YieldType).Where(CanBrowse));
		if (Grants("forage") && CanSearch()) Offer("forage", FoodForageTypes(profile));
	}

	// Yield names are public through the native forage command. Selection progs run only for a real search.
	private IEnumerable<string> FoodForageTypes(IForagableProfile profile) =>
		profile.Foragables.Where(x => x.ItemProto is { } proto && proto.IsItemType<IEdiblePrototype>() &&
			_npc.Race.CanEatFoodMaterial(proto.Material))
			.SelectMany(x => x.ForagableTypes).Where(x => !string.IsNullOrWhiteSpace(x))
			.Select(x => x.ToLowerInvariant()).Where(profile.MaximumYieldPoints.ContainsKey);

	private bool CanSearch() => !_npc.AffectedBy<IHideEffect>() && _npc.CanPerformManualAction(out _);

	private bool CanBrowse(string type)
	{
		if (!_npc.Race.CanEatForagableYield(type) || !_npc.Location.TryPeekForagableYield(type, out double stock) || stock <= 0) return false;
		var bite = _npc.Race.BiteYield(type);
		return double.IsFinite(bite) && bite > 0;
	}

	private bool CanUseYield(string tool, LocalYield yield)
	{
		if (!CanGatherHere() || !ReferenceEquals(_npc.Location.ForagableProfile, yield.Profile) ||
		    RouteSpatialService.Instance.GetEffectiveLocation(_npc) != yield.Site) return false;
		return tool switch
		{
			"graze" => CanBrowse(yield.Type),
			"forage" => CanSearch() && FoodForageTypes(yield.Profile).Contains(yield.Type, StringComparer.OrdinalIgnoreCase),
			_ => false
		};
	}

	private NpcToolOutcome UseYield(string tool, Target target)
	{
		if (target.Kind != tool || target.Entity is not LocalYield yield || !CanUseYield(tool, yield))
			return NpcToolOutcome.Refused("That yield is no longer available here.");
		var source = SourceAt(target);
		if (tool == "graze")
		{
			var (success, reason) = _npc.Eat(yield.Type, 1.0, null);
			if (success) LearnSource(source, true);
			return success ? ConsumptionResult("Grazed a portion.") : NpcToolOutcome.Refused(reason.RawText());
		}
		var permit = new NpcActionPermit(_npc, _ai, _routine);
		bool StillAllowed() => permit.Allows("forage") && CanUseYield("forage", yield);
		CharacterAction? search = null;
		void Completed(bool found)
		{
			if (search is not null) FinishActivity(search, found ? "Found something while foraging." : "Found nothing while foraging.");
			if (found) LearnSource(source, true);
			else if (source is not null && MudSharp.Effects.Concrete.NpcEmbodiedIntentEffect.For(_npc, _ai.Id) is { } intent &&
			         intent.Resources.Miss(source.Room, source.Kind)) intent.RefreshSavedEffect();
			_npc.RemoveAllEffects<ForageFinding>();
			_npc.AddEffect(new ForageFinding(_npc, _ai, found), TimeSpan.FromMinutes(3));
		}
		return GameModule.BeginForage(_npc, yield.Type, null, null, StillAllowed, Completed, action =>
		{
			search = action;
			TrackActivity("forage", action);
		})
			? NpcToolOutcome.Success("Started foraging. Check the result and your surroundings after the search finishes.")
			: NpcToolOutcome.Refused("You could not begin foraging here.");
	}

	private static (string Hunger, string? Thirst)? CurrentNeeds(ICharacter npc)
	{
		if (npc.NeedsModel is not { NeedsSave: true } needs) return null;
		var status = needs.Status;
		return ((status & NeedsResult.HungerOnly).Describe(),
			needs.ModelName == ActiveNoThirstNeedsModel.ModelNameValue ? null : (status & NeedsResult.ThirstOnly).Describe());
	}

	internal static object? PerceivedNeeds(ICharacter npc) => CurrentNeeds(npc) is { } state
		? new { hunger = state.Hunger, thirst = state.Thirst }
		: null;

	// A place can still be described or remembered as plentiful after its
	// supplies have gone. Absence here refers only to this bounded observation.
	private object ImmediateSupplies() => new
	{
		food = Grants("eat") || Grants("graze")
			? Offered.Contains("eat") || Offered.Contains("graze")
				? "You can take a bite now."
				: "No bite you can take now among the things in view."
			: null,
		drink = Grants("drink")
			? Offered.Contains("drink")
				? "You can take a drink now."
				: "No drink you can take now among the things in view."
			: null
	};

	private NpcToolOutcome ConsumptionResult(string action)
	{
		if (CurrentNeeds(_npc) is not { } state) return NpcToolOutcome.Success(action);
		var thirst = state.Thirst is null ? "" : $" Thirst: {state.Thirst}.";
		return NpcToolOutcome.Success($"{action} Hunger: {state.Hunger}.{thirst}");
	}

	private bool CanConsumeHere(IGameItem item) => NpcCanReachItem(item) && _npc.Movement is null &&
		!_npc.Effects.Any(x => x.IsBlockingEffect("general"));

	private bool CanConsumePortion(string tool, IGameItem item) => PortionRefusal(tool, item) is null;

	private string? PortionRefusal(string tool, IGameItem item)
	{
		if (tool == "drink")
		{
			if (item.GetItemType<ILiquidContainer>() is not { IsOpen: true } vessel) return "No open drinking source.";
			var sip = Sip(vessel);
			if (!double.IsFinite(sip) || sip <= 0) return "No drinkable portion remaining.";
			return _npc.CanDrink(vessel, null, sip) ? null : "The body cannot drink from this source now.";
		}
		if (item.GetItemType<IEdible>() is { } food)
		{
			var bites = Math.Min(1.0, food.BitesRemaining);
			if (!double.IsFinite(bites) || bites <= 0) return "No edible portion remaining.";
			return _npc.CanEat(food, item.ContainedIn?.GetItemType<IContainer>(), null, bites)
				? null : "The body cannot eat this item now. Check diet, access and free hands.";
		}
		if (item.GetItemType<ICorpse>() is not { RemainingEdibleWeight: > 0 } corpse) return "No edible portion remaining.";
		if (!(_npc.Race.BiteWeight > 0)) return "This race has no bite weight.";
		var (allowed, reason) = _npc.CanEat(corpse, 1.0);
		return allowed ? null : string.IsNullOrWhiteSpace(reason) ? "The body cannot eat these remains now." : reason;
	}

	// Keep individual explanations in the senior builder's local preview.
	// A character only sees the short list of portions actually offered.
	internal IEnumerable<string> ConsumptionExclusions()
	{
		if (!_preview) yield break;
		foreach (var entry in _targets.Values.Where(t => t.Kind == "item"))
		{
			var item = (IGameItem)entry.Entity;
			if (Grants("eat") && (item.GetItemType<IEdible>() is not null || item.GetItemType<ICorpse>() is not null) &&
			    Reason("eat", item) is { } food)
				yield return $"eat {entry.Name}: {Bound(food)}";
			if (Grants("drink") && item.GetItemType<ILiquidContainer>() is not null && Reason("drink", item) is { } drink)
				yield return $"drink {entry.Name}: {Bound(drink)}";
		}

		string? Reason(string tool, IGameItem item) => CanConsumeHere(item)
			? PortionRefusal(tool, item)
			: "Out of reach, moving or occupied.";
	}

	private double Sip(ILiquidContainer vessel) =>
		Math.Min(NpcSurvivalAIHelpers.DrinkAmount(_npc), vessel.LiquidMixture?.TotalVolume ?? 0.0);

	private NpcToolOutcome ConsumePortion(string tool, Target target)
	{
		if (target.Entity is not IGameItem item || !CanConsumeHere(item))
			return NpcToolOutcome.Refused("You cannot consume that target here.");
		if (PortionRefusal(tool, item) is { } refusal) return NpcToolOutcome.Refused(Bound(refusal));
		var source = SourceAt(target, tool);
		if (tool == "drink")
		{
			var vessel = item.GetItemType<ILiquidContainer>()!;
			if (!_npc.Drink(vessel, null, Sip(vessel), null)) return NpcToolOutcome.Refused("Unable to drink from that source.");
			LearnSource(source, true);
			return ConsumptionResult("Took a drink.");
		}
		var ate = item.GetItemType<IEdible>() is { } food
			? _npc.Eat(food, item.ContainedIn?.GetItemType<IContainer>(), null, Math.Min(1.0, food.BitesRemaining), null)
			: _npc.Eat(item.GetItemType<ICorpse>()!, 1.0, null).Success;
		if (ate) LearnSource(source, true);
		return ate ? ConsumptionResult("Ate one portion.") : NpcToolOutcome.Refused("Unable to take a bite.");
	}
}
