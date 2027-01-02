#nullable enable

using MudSharp.Body;
using MudSharp.GameItems;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.Health.Wounds;
using MudSharp.Magic;
using MudSharp.RPG.Checks;

namespace MudSharp.Health;

internal static class BedsideSupplies
{
	// Older catalogue items may contain more than one pool. A second treatment
	// can support a different action. Never merge their balances.
	internal static IEnumerable<ITreatment> Components(IGameItem item)
	{
		var any = false;
		foreach (var component in item.GetItemTypes<ITreatment>())
		{
			any = true;
			yield return component;
		}

		if (!any && item.GetItemType<ITreatment>() is { } single) yield return single;
	}

	internal static IEnumerable<ITreatment> Automatic(IGameItem item) =>
		item.Deleted || item.Destroyed ? [] : Components(item).Where(x => !x.RequiresExplicitSelection && !item.IsInProtectedCustody);

	internal static bool Supports(IGameItem item, TreatmentType type) =>
		Automatic(item).Any(x => x.IsTreatmentType(type));

	internal static bool CanReceiveMedication(IBody body, IWound wound) =>
		wound is SimpleOrganicWound { Internal: false, Bodypart: { } site } && body.Bodyparts.Contains(site) &&
		!body.Actor.EffectsOfType<ISpellProjectionBoundary>().Any();

	internal static bool CanReachSite(IBody body, IWound wound, IGameItem? selected) =>
		(wound.Bodypart is not { } part || !body.WornItemsProfilesFor(part)
			.Any(x => x.Item2.PreventsRemoval && !x.Item2.NoArmour)) &&
		(selected is null || !Components(selected).Any(x => x.RequiresExplicitSelection) ||
		 CanReceiveMedication(body, wound));

	internal static IInventoryPlanTemplate Template(IFuturemud world, params TreatmentType[] types)
	{
		// The initial plan is only a preview/collection aid. The wound-specific
		// ranking belongs to the delayed step, once its actual difficulty is known.
		return new InventoryPlanTemplate(world, new InventoryPlanActionHold(world, 0, 0,
			item => types.Any(type => Supports(item, type)), null)
		{
			PrimaryItemFitnessScorer = item => Supports(item, types[0]) ? 2.0 : 1.0,
			OriginalReference = "treatment"
		});
	}
}

internal readonly record struct TreatmentChoice(ITreatment Supply, Difficulty RawDifficulty, Difficulty Difficulty);

/// <summary>Cache each candidate's adjustment only for the current wound and action.</summary>
internal sealed class TreatmentSelection(TreatmentType type, Difficulty raw, bool legacy, IGameItem? selected)
{
	private readonly Dictionary<ITreatment, Difficulty> _adjusted = new(ReferenceEqualityComparer.Instance);

	internal TreatmentChoice? Best(IEnumerable<IGameItem> items)
	{
		if (raw == Difficulty.Impossible) return null;
		TreatmentChoice? best = null;
		foreach (var item in items)
		{
			if (item.Deleted || item.Destroyed || selected is not null && !ReferenceEquals(selected, item)) continue;
			foreach (var supply in BedsideSupplies.Components(item))
			{
				if (supply.RequiresExplicitSelection && selected is null || !supply.IsTreatmentType(type) ||
				    supply.UsesRemaining == 0 || item.IsInProtectedCustody) continue;
				if (!_adjusted.TryGetValue(supply, out var difficulty))
					_adjusted[supply] = difficulty = supply.GetTreatmentDifficulty(raw);
				if (difficulty == Difficulty.Impossible && !legacy) continue;
				if (best is null || difficulty < _adjusted[best.Value.Supply])
					best = new(supply, raw, legacy ? raw : difficulty);
			}
		}

		return best;
	}

	internal double Fitness(IGameItem item) => Best([item]) is { } best
		? 1 + (int)Difficulty.Impossible - (int)_adjusted[best.Supply] : 0.0;
}
