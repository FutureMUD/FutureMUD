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
	internal static object? KnownResourceView(AIControlledAI ai, ICharacter npc) =>
		ai.KnownResources.Count == 0 ? null : ai.KnownResources.Where(x => ai.AllowedRoomIds.Contains(x.RoomId))
			.Select(x => new { purpose = x.Purpose, landmark = x.Landmark, here = x.RoomId == npc.Location?.Id }).ToArray();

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
			return success ? NpcToolOutcome.Success("Grazed a portion.") : NpcToolOutcome.Refused(reason.RawText());
		}
		bool StillAllowed() => NpcAgentRuntime.MayUseEmbodiedTool(_npc, _ai, "forage", _routine) &&
			CommandExecutionAuthority.IsCurrent(_npc, false) && CanUseYield("forage", yield);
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

	internal static object? PerceivedNeeds(ICharacter npc)
	{
		if (npc.NeedsModel is not { NeedsSave: true } needs) return null;
		var status = needs.Status;
		return new
		{
			hunger = (status & NeedsResult.HungerOnly).Describe(),
			thirst = needs.ModelName == ActiveNoThirstNeedsModel.ModelNameValue ? null : (status & NeedsResult.ThirstOnly).Describe()
		};
	}

	private bool CanConsumeHere(IGameItem item) => NpcCanReachItem(item) && _npc.Movement is null &&
		!_npc.Effects.Any(x => x.IsBlockingEffect("general"));

	private bool CanConsumePortion(string tool, IGameItem item)
	{
		if (tool == "drink")
		{
			if (item.GetItemType<ILiquidContainer>() is not { IsOpen: true } vessel) return false;
			var sip = Sip(vessel);
			return double.IsFinite(sip) && sip > 0 && _npc.CanDrink(vessel, null, sip);
		}
		if (item.GetItemType<IEdible>() is { } food)
		{
			var bites = Math.Min(1.0, food.BitesRemaining);
			return double.IsFinite(bites) && bites > 0 &&
				_npc.CanEat(food, item.ContainedIn?.GetItemType<IContainer>(), null, bites);
		}
		return item.GetItemType<ICorpse>() is { RemainingEdibleWeight: > 0 } corpse &&
			_npc.Race.BiteWeight > 0 && _npc.CanEat(corpse, 1.0).Success;
	}

	private double Sip(ILiquidContainer vessel) =>
		Math.Min(NpcSurvivalAIHelpers.DrinkAmount(_npc), vessel.LiquidMixture?.TotalVolume ?? 0.0);

	private NpcToolOutcome ConsumePortion(string tool, Target target)
	{
		if (target.Entity is not IGameItem item || !CanConsumeHere(item) || !CanConsumePortion(tool, item))
			return NpcToolOutcome.Refused("You cannot consume that target here.");
		var source = SourceAt(target, tool);
		if (tool == "drink")
		{
			var vessel = item.GetItemType<ILiquidContainer>()!;
			if (!_npc.Drink(vessel, null, Sip(vessel), null)) return NpcToolOutcome.Refused("Unable to drink from that source.");
			LearnSource(source, true);
			return NpcToolOutcome.Success("Took a drink.");
		}
		var ate = item.GetItemType<IEdible>() is { } food
			? _npc.Eat(food, item.ContainedIn?.GetItemType<IContainer>(), null, Math.Min(1.0, food.BitesRemaining), null)
			: _npc.Eat(item.GetItemType<ICorpse>()!, 1.0, null).Success;
		if (ate) LearnSource(source, true);
		return ate ? NpcToolOutcome.Success("Ate one portion.") : NpcToolOutcome.Refused("Unable to take a bite.");
	}
}
