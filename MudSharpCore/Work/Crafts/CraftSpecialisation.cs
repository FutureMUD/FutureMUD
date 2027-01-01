#nullable enable

using MudSharp.GameItems;
using MudSharp.RPG.Merits.CharacterMerits;
using MudSharp.Work.Crafts.Inputs;
using MudSharp.Work.Crafts.Products;
using static MudSharp.RPG.Merits.CharacterMerits.CraftSpecialisationMerit;

namespace MudSharp.Work.Crafts;

internal static class CraftSpecialisation
{
	// Only an actual success product is passed here. The workpiece's ProducedProducts
	// dictionary is the sole record of release, even when a craft is resumed.
	internal static ICraftProductData Produce(ICharacter worker, IActiveCraftGameItemComponent work,
		ICraftProduct product, ItemQuality grade)
	{
		if (work.HasFailed || work.Phase != work.Craft.LastPhase)
			return product.ProduceProduct(work, grade);

		if (product is CookedFoodProduct food && product.GetType() == typeof(CookedFoodProduct))
		{
			var penalty = food.HasStaleInput(work) ? worker.Gameworld.GetStaticInt("StaleIngredientQualityPenalty") : 0;
			grade = AdjustGrade(grade, product.Id, penalty, CraftSpecialisationMerit.For(worker, work.Craft));
		}
		else if (product is CommodityProduct { YieldInput: 1 } commodity)
		{
			var rule = CraftSpecialisationMerit.For(worker, work.Craft).OfType<Recovery>()
				.OrderByDescending(x => x.Mass).ThenBy(x => x.Product).FirstOrDefault();
			if (rule?.Product == product.Id)
				return commodity.ProduceMeasured(work, grade, RecoverableMass(work, rule.Mass));
		}

		return product.ProduceProduct(work, grade);
	}

	internal static ItemQuality AdjustGrade(ItemQuality grade, long productId, int penalty, IEnumerable<Technique> rules)
	{
		var ceiling = grade;
		var recover = false;
		foreach (var rule in rules)
		{
			if (rule is Finish finish && finish.Product == productId && finish.Ceiling > ceiling)
				ceiling = finish.Ceiling;
			if (rule is Kitchen) recover = true;
		}

		// Neither duplicates nor a lower cap can improve or degrade the result twice.
		var fresh = (int)grade + (ceiling > grade ? 1 : 0);
		var loss = Math.Clamp(penalty, 0, (int)ItemQuality.Legendary);
		return (ItemQuality)Math.Max(0, fresh - Math.Max(0, loss - (recover ? 1 : 0)));
	}

	// Measure actual loss against the original condition, including every joint and by-product.
	// Unknown output types or missing source data cannot be costed, so give no extra yield.
	internal static double RecoverableMass(IActiveCraftGameItemComponent work, double requested)
	{
		if (work.Craft.Inputs.Count() != 1 || work.ConsumedInputs.Count != 1 ||
		    work.ConsumedInputs.Values.Single().Data is not BaseInput.SimpleItemInputData
			    { SourceCondition: > 0 and <= 1, ConsumedItems: [{ Quantity: 1 } source] } data)
			return 0.0;
		if (source.GetItemType<IEdible>() is { } food && food.BitesRemaining != food.TotalBites)
			return 0.0;
		var condition = data.SourceCondition.Value;
		var remaining = source.Prototype.Weight * condition;
		foreach (var output in work.Craft.Products)
		{
			var cost = output switch
			{
				CommodityProduct { YieldInput: 1 } pile => pile.Weight * condition,
				SimpleProduct item when item.GetType() == typeof(SimpleProduct) =>
					work.Gameworld.ItemProtos.Get(item.ProductProducedId)?.Weight * item.Quantity ?? 0.0,
				_ => 0.0
			};
			if (!double.IsFinite(cost) || cost <= 0.0) return 0.0;
			remaining -= cost;
		}
		return double.IsFinite(remaining) && double.IsFinite(requested)
			? Math.Max(0, Math.Min(remaining, requested * condition))
			: 0.0;
	}
}
