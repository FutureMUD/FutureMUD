#nullable enable

using MudSharp.Economy.Commerce;
using MudSharp.Economy.Shops;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.Work.Crafts.Inputs;

/// <summary>
/// An alternative to a weighed pile. Only simple prepared foods can be divided.
/// No new commodity, freshness clock or whole serving is created.
/// </summary>
internal sealed class FoodPortion : ICraftInputDataWithItems
{
	private readonly BaseInput.SimpleItemInputData _piece;
	private readonly double _weight;
	private readonly long[]? _remnants;

	internal static bool Suitable(IGameItemProto? prototype, double required) =>
		prototype is { Weight: > 0 } && double.IsFinite(prototype.Weight) && prototype.Weight >= required &&
		prototype.GetItemType<IPreparedFoodPrototype>() is PreparedFoodGameItemComponentProto
			{ Profile.ServingScope: FoodServingScope.WholeItem } &&
		prototype.Components.All(x => x is IHoldablePrototype or IDestroyablePrototype or IPreparedFoodPrototype);

	internal static bool CanCut(IGameItem item, double weight) =>
		item is GameItem { Deleted: false, Destroyed: false, Quantity: 1, IsInProtectedCustody: false } && Suitable(item.Prototype, weight) &&
		item.Components.All(x => x is IHoldable or IDestroyable or IPreparedFood) &&
		item.GetItemType<PreparedFoodGameItemComponent>() is
			{ Unbitten: true, ServingScope: FoodServingScope.WholeItem, Freshness: not FoodFreshness.Spoiled } food &&
		CanMeasure(food.RemainingServings * item.Prototype.Weight, weight) && !CommercialBoard.InCustody(item) &&
		!SpellOwnedItemValuePolicy.ContainsTemporaryValue(item);

	// Only the rounding error of an exact final cut is free.
	private static bool CanMeasure(double left, double weight) => double.IsFinite(left) && weight > 0 &&
		double.IsFinite(weight) && left > 0 && weight <= left * (1.0 + 1e-12);

	internal static double MeasuredBites(double left, double bites, double weight)
	{
		if (!CanMeasure(left, weight) || !(bites > 0) || !double.IsFinite(bites))
			throw new InvalidOperationException("There is not enough wholesome food left for that portion.");
		if (weight >= left * (1.0 - 1e-12)) return bites;
		var result = bites * (weight / left);
		if (!(result > 0 && result < bites && bites - result < bites))
			throw new InvalidOperationException("The portion is too small to measure.");
		return result;
	}

	internal static ItemQuality PortionGrade(IEnumerable<(ItemQuality Grade, double Mass)> pieces)
	{
		var total = 0.0;
		var weighted = 0.0;
		foreach (var (grade, mass) in pieces)
		{
			total += mass;
			weighted += (int)grade * mass;
		}
		// Match the engine's floor rule, allowing for an exact integer one rounding error below it.
		return (ItemQuality)Math.Clamp((int)Math.Floor(weighted / total + 1e-12), 0, (int)ItemQuality.Legendary);
	}

	internal FoodPortion(GameItem source, double weight) : this([(source, weight)], weight) { }

	internal FoodPortion((GameItem Item, double Mass)[] cuts, double weight)
	{
		_weight = weight;
		if (cuts.Length == 0 || !double.IsFinite(weight) || weight <= 0 ||
		    cuts.DistinctBy(x => x.Item.Id).Count() != cuts.Length ||
		    Math.Abs(cuts.Sum(x => x.Mass) - weight) > weight * 1e-12)
			throw new InvalidOperationException("The food portions do not match the recipe.");
		foreach (var (source, mass) in cuts)
		{
			if (!CanCut(source, mass)) throw new InvalidOperationException("That portion is no longer available.");
			ForeignCustodyTransferContext.EnsureItem(source, destructive: true);
		}

		if (cuts.Length > 1) _remnants = cuts.Select(x => x.Item.Prototype.Id).ToArray();
		var quality = cuts.Length == 1 ? cuts[0].Item.Quality : PortionGrade(cuts.Select(x => (x.Item.Quality, x.Mass)));
		var pieces = cuts.Select(x => Cut(x.Item, x.Mass)).ToArray();
		_piece = new BaseInput.SimpleItemInputData(pieces, pieces.Length, quality: quality);
	}

	private static IGameItem Cut(GameItem source, double weight)
	{
		var original = source.GetItemType<PreparedFoodGameItemComponent>();
		var before = original.BitesRemaining;
		var cut = MeasuredBites(original.RemainingServings * source.Prototype.Weight, before, weight);
		IGameItem piece = source;
		if (cut < before)
		{
			// A remainder is no longer an intact shop unit. Withdraw it before splitting.
			ShopIngredientStock.WithdrawForCraft(source);
			source.SettleStackSurface();
			piece = new GameItem(source, false, true, copy =>
			{
				if (!CanCut(source, weight) || original.BitesRemaining != before)
					throw new InvalidOperationException("The food changed while the portion was being cut.");
				source.TransferStackSurfaceTo(copy, cut / before);
				copy.GetItemType<PreparedFoodGameItemComponent>().RecordCut(cut);
				original.RecordCut(before - cut);
			}, preparedSplit: true);
		}

		return piece;
	}

	internal FoodPortion(XElement xml, IFuturemud gameworld)
	{
		_weight = (double)xml.Element("FoodPortion")!;
		_remnants = xml.Element("Remnants")?.Elements("Prototype").Select(x => (long)x).ToArray();
		_piece = new BaseInput.SimpleItemInputData(xml, gameworld);
	}

	internal bool Usable(CommodityInput input)
	{
		var items = _piece.ConsumedItems;
		if (_weight != input.Weight) return false;
		if (_remnants is null)
			return items is [var item] && item.Prototype.Id == input.PortionItem && CanCut(item, _weight) &&
			       item.GetItemType<IPreparedFood>().RemainingServings * item.Prototype.Weight <= _weight * (1.0 + 1e-12);

		if (_remnants.Length < 2 || !_remnants.SequenceEqual(items.Select(x => x.Prototype.Id)) ||
		    items.DistinctBy(x => x.Id).Count() != items.Count) return false;
		var total = 0.0;
		foreach (var part in items)
		{
			if (part is not GameItem source) return false;
			var mass = FoodRemnants.Available(source);
			if (mass <= 0) return false;
			total += mass;
		}
		return Math.Abs(total - _weight) <= _weight * 1e-12;
	}

	public XElement SaveToXml()
	{
		var xml = _piece.SaveToXml();
		xml.Add(new XElement("FoodPortion", _weight));
		if (_remnants is not null)
			xml.Add(new XElement("Remnants", _remnants.Select(id => new XElement("Prototype", id))));
		return xml;
	}

	public IEnumerable<IGameItem> ConsumedItems => _piece.ConsumedItems;
	public IPerceivable Perceivable => _piece.ConsumedItems.Count == 1 ? _piece.ConsumedItems[0] : _piece.Perceivable;
	public ItemQuality InputQuality => _piece.InputQuality;
	public void FinaliseLoadTimeTasks() => _piece.FinaliseLoadTimeTasks();
	public void Delete() => _piece.Delete();
	public void Quit() => _piece.Quit();
}
