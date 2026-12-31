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

	internal FoodPortion(GameItem source, double weight)
	{
		_weight = weight;
		if (!CanCut(source, weight)) throw new InvalidOperationException("That portion is no longer available.");
		ForeignCustodyTransferContext.EnsureItem(source, destructive: true);
		var original = source.GetItemType<PreparedFoodGameItemComponent>();
		var before = original.BitesRemaining;
		var quality = source.Quality;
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

		_piece = new BaseInput.SimpleItemInputData([piece], 1, quality: quality);
	}

	internal FoodPortion(XElement xml, IFuturemud gameworld)
	{
		_weight = (double)xml.Element("FoodPortion")!;
		_piece = new BaseInput.SimpleItemInputData(xml, gameworld);
	}

	internal bool Usable(CommodityInput input) => _piece.ConsumedItems is [var item] &&
		item.Prototype.Id == input.PortionItem && _weight == input.Weight && CanCut(item, _weight) &&
		item.GetItemType<IPreparedFood>().RemainingServings * item.Prototype.Weight <= _weight * (1.0 + 1e-12);

	public XElement SaveToXml()
	{
		var xml = _piece.SaveToXml();
		xml.Add(new XElement("FoodPortion", _weight));
		return xml;
	}

	public IEnumerable<IGameItem> ConsumedItems => _piece.ConsumedItems;
	public IPerceivable Perceivable => _piece.ConsumedItems.Count > 0 ? _piece.ConsumedItems[0] : _piece.Perceivable;
	public ItemQuality InputQuality => _piece.InputQuality;
	public void FinaliseLoadTimeTasks() => _piece.FinaliseLoadTimeTasks();
	public void Delete() => _piece.Delete();
	public void Quit() => _piece.Quit();
}
