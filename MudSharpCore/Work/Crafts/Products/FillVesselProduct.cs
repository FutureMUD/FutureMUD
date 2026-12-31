#nullable enable

using MudSharp.Construction;
using MudSharp.Economy.Commerce;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Material;
using MudSharp.GameItems;
using MudSharp.GameItems.Prototypes;
using MudSharp.PerceptionEngine.Lists;
using MudSharp.Work.Crafts.Inputs;

namespace MudSharp.Work.Crafts.Products;

/// <summary>Fills an existing empty vessel, without manufacturing or grading a replacement.</summary>
public sealed class FillVesselProduct : LiquidProduct, ICraftProductOnSuccessfulCompletion
{
	internal FillVesselProduct(Models.CraftProduct product, ICraft craft, IFuturemud world) : base(product, craft, world) { }
	private FillVesselProduct(ICraft craft, IFuturemud world, bool fail) : base(craft, world, fail) { }

	public new static void RegisterCraftProduct()
	{
		CraftProductFactory.RegisterCraftProductType("FillVessel", (row, craft, world) => new FillVesselProduct(row, craft, world));
		CraftProductFactory.RegisterCraftProductTypeForBuilders("fillvessel", (craft, world, fail) => new FillVesselProduct(craft, world, fail));
	}

	public override string ProductType => "FillVessel";
	public override string Name => $"{base.Name} (returned vessel)";
	public override string HowSeen(IPerceiver voyeur) => $"{base.HowSeen(voyeur)} (returned vessel)";

	internal SimpleItemInput? VesselInput
	{
		get
		{
			var inputs = Craft.Inputs.OfType<SimpleItemInput>().Where(x => x.TargetItemId == ProductProducedId).ToList();
			return inputs is [{ RequireEmptyLiquidContainer: true, Quantity: 1 }] ? inputs[0] : null;
		}
	}

	public override bool IsValid() => base.IsValid() && ValidConfiguration() &&
		Gameworld.ItemProtos.Get(ProductProducedId) is { } vessel &&
		vessel.IsItemType<IHoldablePrototype>() && !vessel.IsItemType<IStackablePrototype>() &&
		vessel.GetItemType<ILiquidContainerPrototype>() is LiquidContainerGameItemComponentProto proto &&
		Fits(proto, proto.LiquidCapacity);

	private bool ValidConfiguration() => !_failproduct && Quantity == 1 && Skin is null &&
		MaterialDefiningInputIndex is null && VesselInput is not null && Craft.Products.Count() == 1 &&
		!Craft.FailProducts.Any() && double.IsFinite(LiquidVolume);

	public override string WhyNotValid() => !base.IsValid() ? base.WhyNotValid()
		: !ValidConfiguration()
			? "Use one matching simple empty vessel as input, one fill, no skin or material override, and no other products."
			: "Choose a portable, non-stackable vessel that can hold the full volume and weight.";

	private bool Fits(LiquidContainerGameItemComponentProto proto, double capacity) =>
		Liquid is not null && LiquidVolume > 0 && capacity >= LiquidVolume &&
		(proto.WeightLimit <= 0 || new LiquidMixture(Liquid, LiquidVolume, Gameworld).TotalWeight <= proto.WeightLimit);

	public override bool IsItem(IGameItem item) => item.Prototype.Id == ProductProducedId &&
		Liquid is not null && item.GetItemType<ILiquidContainer>() is { LiquidMixture: { } mix } container &&
		container.LiquidVolume >= LiquidVolume && mix.CountsAs(Liquid).Truth;

	internal bool CanFill(IGameItem item) =>
		item.Prototype.Id == ProductProducedId && !item.Deleted && !item.Destroyed &&
		!item.IsInProtectedCustody && !CommercialBoard.InCustody(item) &&
		!SpellOwnedItemValuePolicy.ContainsTemporaryValue(item) &&
		item is not GameItem { HasSupersedingInstance: true } &&
		item.Quantity == 1 && !item.IsItemType<IStackable>() &&
		item.GetItemType<IContainer>()?.Contents.Any() != true &&
		item.GetItemType<ILiquidContainer>() is IPreparedLiquidContainer
		{
			IsOpen: true, OwnsLiquidMixture: true, LiquidMixture: null or { IsEmpty: true }, LiquidVolume: 0,
			Prototype: LiquidContainerGameItemComponentProto proto
		} container && Fits(proto, container.LiquidCapacity);

	public override ICraftProductData ProduceProduct(IActiveCraftGameItemComponent component, ItemQuality referenceQuality)
	{
		var reservation = (ReservedVessel)component.ConsumedInputs[VesselInput!].Data;
		return new FillData(reservation.Vessel!.Id, false) { Vessel = reservation.Vessel };
	}

	public override ICraftProductData LoadDataFromXml(XElement data, IFuturemud gameworld) =>
		new FillData((long)data.Element("Vessel")!, (bool?)data.Element("Filled") ?? false);

	public bool CompleteProduct(ICharacter actor, IActiveCraftGameItemComponent component, ICraftProductData data, out string reason)
	{
		reason = "The original open, empty vessel is no longer available for this fill.";
		if (component.HasFailed || data is not FillData fill || VesselInput is not { } input ||
		    !component.ConsumedInputs.TryGetValue(input, out var entry) ||
		    entry.Data is not ReservedVessel { Vessel: { } item } || item.Id != fill.Id ||
		    !ReferenceEquals(fill.Vessel, item)) return false;

		if (!fill.Filled)
		{
			if (!input.IsInput(item)) return false;
			// Only the input has custody. Record the fill before a quantity hook can re-enter
			// completion, and never assign the worker ownership of an existing vessel.
			var container = item.GetItemType<IPreparedLiquidContainer>();
			container.CommitPreparedLiquidMixture(new LiquidMixture(Liquid!, LiquidVolume, Gameworld));
			fill.Filled = true;
			container.FinishPreparedLiquidMixture();
		}

		reason = string.Empty;
		return true;
	}

	// A receipt, not a second copy of the item. The input handles all lifecycle operations.
	internal sealed class FillData(long id, bool filled) : ICraftProductDataWithItems
	{
		internal long Id => id;
		internal bool Filled { get; set; } = filled;
		internal IGameItem? Vessel { get; set; }
		internal void NotifyReturned(ICharacter actor)
		{
			if (Filled && Vessel is { Deleted: false, Destroyed: false } item &&
			    item.GetItemType<ILiquidContainer>() is { Prototype: LiquidContainerGameItemComponentProto proto } container)
			{
				proto.AdjustQuantityProg?.Execute(item, container.LiquidVolume, container.LiquidVolume, actor, "craft");
			}
		}
		public IPerceivable Perceivable => Vessel is { } item ? item : new PerceivableGroup([]);
		public IEnumerable<IGameItem> Products => Filled && Vessel is { } item ? [item] : [];
		public XElement SaveToXml() => new("Data", new XElement("Vessel", Id), new XElement("Filled", Filled));
		public void FinaliseLoadTimeTasks() { }
		public void ReleaseProducts(IRoom location, RoomLayer layer) { }
		public void Delete() { }
		public void Quit() { }
	}
}
