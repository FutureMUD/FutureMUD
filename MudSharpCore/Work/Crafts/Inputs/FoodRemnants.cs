#nullable enable

using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.PerceptionEngine.Lists;
using MudSharp.RPG.Merits.CharacterMerits;
using MudSharp.Work.Crafts.Products;
using static MudSharp.RPG.Merits.CharacterMerits.CraftSpecialisationMerit;

namespace MudSharp.Work.Crafts.Inputs;

/// <summary>
/// A proposed set of cuts, specific to this worker. Scouting never detaches an item or starts
/// a freshness clock. A group lets the regular clash solver and employer see every source.
/// </summary>
internal sealed class FoodRemnants : PerceivableGroup
{
	private readonly CommodityInput _input;
	private readonly ICraft _craft;
	private readonly CraftEmploymentSelection? _selection;
	private readonly (GameItem Item, double Mass)[] _cuts;

	private FoodRemnants(CommodityInput input, ICraft craft, CraftEmploymentSelection? selection,
		(GameItem Item, double Mass)[] cuts) : base(cuts.Select(x => x.Item))
	{
		_input = input;
		_craft = craft;
		_selection = selection;
		_cuts = cuts;
	}

	private static bool Matches(long primary, long actual, Kitchen rule) =>
		primary == actual || rule.Substitutes.Contains((primary, actual));

	private static bool Accessible(ICharacter worker, CommodityInput input, GameItem item,
		CraftEmploymentSelection? selection) =>
		worker.CanReachItem(item).Truth && Craft.CanTakeIngredient(item, selection?.Task.Id) &&
		CraftEmploymentSelection.PermitsInput(worker, input, item, selection);

	internal static double Available(GameItem item)
	{
		if (item.GetItemType<PreparedFoodGameItemComponent>() is not { Unbitten: true, RemainingServings: > 0 and < 1 } food)
			return 0;
		var mass = food.RemainingServings * item.Prototype.Weight;
		return FoodPortion.CanCut(item, mass) ? mass : 0;
	}

	// For a small collection choose the most disjoint servings possible. Pairing greedily
	// can strand a usable second serving when the first needs a particular combination.
	internal static IEnumerable<(int Index, double Mass)[]> Groups(IReadOnlyList<double> weights, double required)
	{
		if (weights.Count is >= 4 and <= 10 && weights.Sum() >= 2 * required * (1 - 1e-12))
		{
			foreach (var group in BestGroups(weights, required)) yield return group;
			yield break;
		}

		// Keep large stores bounded. Pair the smallest piece with the closest sufficient
		// cut, otherwise use the largest remaining piece.
		var available = new SortedSet<(double Mass, int Index)>(weights.Select((mass, i) => (mass, i)));
		while (available.Count > 1 && available.Min.Mass < required * (1 - 1e-12))
		{
			var cuts = new List<(int Index, double Mass)>();
			var left = required;
			while (available.Count > 0 && left > required * 1e-12)
			{
				var next = available.Min;
				if (cuts.Count > 0)
				{
					var fits = available.GetViewBetween((left, int.MinValue), (double.MaxValue, int.MaxValue));
					using var it = fits.GetEnumerator();
					next = it.MoveNext() ? it.Current : available.Max;
				}
				available.Remove(next);
				var take = Math.Min(next.Mass, left);
				cuts.Add((next.Index, take));
				left -= take;
			}
			if (left <= required * 1e-12) yield return cuts.ToArray();
		}
	}

	private static IEnumerable<(int Index, double Mass)[]> BestGroups(IReadOnlyList<double> weights, double required)
	{
		// Each bit represents one item. A complete group must use at least two items.
		// Only the last (largest) piece may be cut. A redundant smaller piece can
		// always be left for another group, except when pairing with one large cut.
		var order = Enumerable.Range(0, weights.Count).OrderBy(i => weights[i]).ToArray();
		var limit = 1 << weights.Count;
		var valid = new bool[limit];
		var best = new (int Count, int Group)[limit];
		var target = required * (1 - 1e-12);
		for (var set = 1; set < limit; set++)
		{
			var pieces = order.Where(i => (set & (1 << i)) != 0).ToArray();
			if (pieces.Length < 2) continue;
			var total = pieces.Sum(i => weights[i]);
			valid[set] = total >= target && weights[pieces[0]] < target &&
			             (pieces.Length == 2 || total - weights[pieces[0]] < target);
			// At most 3^10 subproblems across all sets. Smaller complements are already solved.
			for (var group = set; group != 0; group = (group - 1) & set)
			{
				if (!valid[group]) continue;
				var count = 1 + best[set ^ group].Count;
				if (count > best[set].Count) best[set] = (count, group);
				if (count == pieces.Length / 2) break;
			}
		}

		for (var set = limit - 1; best[set].Group != 0; set ^= best[set].Group)
		{
			var cuts = new List<(int Index, double Mass)>();
			var left = required;
			foreach (var i in order)
			{
				if ((best[set].Group & (1 << i)) == 0) continue;
				var take = Math.Min(weights[i], left);
				cuts.Add((i, take));
				left -= take;
			}
			yield return cuts.ToArray();
		}
	}

	internal static IEnumerable<FoodRemnants> Scout(CommodityInput input, ICraft craft, ICharacter worker,
		IEnumerable<IGameItem> inventory, CraftEmploymentSelection? selection)
	{
		// A vessel fill or a plain item cannot carry all of a mixture's individual doses.
		if (input.PortionItem <= 0 || craft.Products.ToList() is not [CookedFoodProduct { RemoveDrugsAndFoodEffects: false } food] ||
		    !food.CanUsePortion(input.Id)) yield break;

		foreach (var rule in CraftSpecialisationMerit.For(worker, craft).OfType<Kitchen>())
		{
			var sources = inventory.OfType<GameItem>()
				.Where(x => Matches(input.PortionItem, x.Prototype.Id, rule))
				.DistinctBy(x => x.Id)
				.Select(x => (Item: x, Mass: Available(x)))
				.Where(x => x.Mass > 0 && Accessible(worker, input, x.Item, selection))
				.OrderBy(x => x.Item.Id).ToArray();
			foreach (var group in Groups(sources.Select(x => x.Mass).ToArray(), input.Weight))
				yield return new FoodRemnants(input, craft, selection,
					group.Select(x => (sources[x.Index].Item, x.Mass)).ToArray());
		}
	}

	internal bool CanReserve(ICharacter worker, CommodityInput input, Guid? task) =>
		ReferenceEquals(_input, input) && task == _selection?.Task.Id &&
		CraftSpecialisationMerit.For(worker, _craft).OfType<Kitchen>()
			.Any(rule => _cuts.All(x => Matches(input.PortionItem, x.Item.Prototype.Id, rule))) &&
		_cuts.All(x => Accessible(worker, input, x.Item, _selection) && Available(x.Item) > 0 &&
		               FoodPortion.CanCut(x.Item, x.Mass));

	internal FoodPortion Reserve(ICharacter worker, CommodityInput input, Guid? task)
	{
		if (!CanReserve(worker, input, task))
			throw new InvalidOperationException("The selected food remnants are no longer available.");
		return new FoodPortion(_cuts, input.Weight);
	}
}
