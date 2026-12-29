using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Components;

public class StackableGameItemComponent : GameItemComponent, IStackable
{
    private StackableGameItemComponentProto _prototype;

    public StackableGameItemComponent(StackableGameItemComponentProto proto, IGameItem parent,
        bool temporary = false)
        : base(parent, proto, temporary)
    {
        _prototype = proto;
    }

    public StackableGameItemComponent(MudSharp.Models.GameItemComponent component,
        StackableGameItemComponentProto proto,
        IGameItem parent) : base(component, parent)
    {
        _prototype = proto;
        _noSave = true;
        LoadFromXml(XElement.Parse(component.Definition));
        _noSave = false;
    }

    public StackableGameItemComponent(StackableGameItemComponent rhs, IGameItem newParent, bool temporary = false) :
        base(rhs, newParent, temporary)
    {
        _prototype = rhs._prototype;
        _quantity = rhs._quantity;
    }

    public override IGameItemComponentProto Prototype => _prototype;

    public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false)
    {
        return new StackableGameItemComponent(this, newParent, temporary);
    }

    public override string Decorate(IPerceiver voyeur, string name, string description, DescriptionType type,
        bool colour, PerceiveIgnoreFlags flags)
    {
        return type == DescriptionType.Short
            ? _prototype.DescriptionDecorator.Describe(name, description, Quantity)
            : description;
    }

    public override int DecorationPriority => 0;

    public override bool DescriptionDecorator(DescriptionType type)
    {
        return type == DescriptionType.Short;
    }

    public override double ComponentWeightMultiplier => Math.Max(0, Quantity);

    public override bool HandleDieOrMorph(IGameItem newItem, IRoom location)
    {
        StackableGameItemComponent newItemStackable = newItem?.GetItemType<StackableGameItemComponent>();
        if (newItemStackable == null)
        {
            return false;
        }

        newItemStackable.Quantity = Quantity;
        return false;
    }

    protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto)
    {
        _prototype = (StackableGameItemComponentProto)newProto;
    }

    protected void LoadFromXml(XElement root)
    {
        XAttribute attribute = root.Attribute("Quantity");
        if (attribute != null)
        {
            _quantity = Convert.ToInt32(attribute.Value);
        }
    }

    protected override string SaveToXml()
    {
        return "<Definition Quantity=\"" + Quantity + "\"/>";
    }

    #region IStackable Members

    private int _quantity = 1;

	// Stack transfers write both participants before publishing either change.
	internal void SetTransferredQuantity(int quantity) => _quantity = quantity;
	internal void MarkQuantityChanged() => Changed = true;
	internal void NotifyQuantityChanged() => HandleDescriptionUpdate();

    public int Quantity
    {
        get => _quantity;
        set
        {
			ForeignCustodyTransferContext.EnsureItem(Parent, destructive: true);
            var item = Parent as GameItem;
            if (value < _quantity) item?.SettleStackSurface();
            var removedSurface = item is not null && _quantity > 0 && value < _quantity &&
                                 item.TransferStackSurfaceTo(null, (double)(_quantity - Math.Max(0, value)) / _quantity);
            _quantity = value;
            Changed = true;
            if (removedSurface) item.SurfaceLiquidChanged();
            HandleDescriptionUpdate();
        }
    }

    public ItemGetResponse CanGet(int quantity)
    {
        if (!DropsWhole(quantity) && Economy.Commerce.CommercialBoard.InCustody(Parent)) return ItemGetResponse.NoGetEffect;
        return DropsWhole(quantity) ? ItemGetResponse.CanGet : ItemGetResponse.CanGetStack;
    }

    public IGameItem Get(int quantity)
    {
        return DropsWhole(quantity) ? Parent : Split(quantity);
    }

    public bool DropsWhole(int quantity)
    {
        return quantity == 0 || quantity >= Quantity;
    }

    public IGameItem Split(int quantity)
    {
        return SplitCore(quantity);
    }

	// Only the declared quiescent native ammunition leaf uses this prepared copy path.
	// Bind the exact copy and debit both raw quantities before any copy observer can throw.
	internal GameItem SplitPrepared(int quantity, Func<bool> factsUnchanged, Action<GameItem> capture)
		=> SplitCore(quantity, factsUnchanged, capture);

	private GameItem SplitCore(int quantity, Func<bool> factsUnchanged = null, Action<GameItem> capture = null)
	{
		var source = (GameItem)Parent;
		if (Economy.Commerce.CommercialBoard.InCustody(source))
			throw new InvalidOperationException(Economy.Commerce.CommercialBoard.KeepLot);
		ForeignCustodyTransferContext.EnsureItem(source, destructive: true);
		source.SettleStackSurface();
		var originalQuantity = Quantity;
		bool IsValidSplit() => Quantity == originalQuantity && quantity > 0 && quantity <= originalQuantity &&
			(factsUnchanged is null || quantity < originalQuantity && source.IsQuiescentNativeAmmoStack && factsUnchanged());
		if (!IsValidSplit()) throw new InvalidOperationException("Invalid stack split quantity or changed participant.");
		var newItem = new GameItem(source, false, true, copy =>
		{
			if (!IsValidSplit()) throw new InvalidOperationException("Stack changed before split.");
			var copyStack = copy.GetItemType<StackableGameItemComponent>();
			source.TransferStackSurfaceTo(copy, (double)quantity / originalQuantity);
			SetTransferredQuantity(originalQuantity - quantity);
			copyStack.SetTransferredQuantity(quantity);
			capture?.Invoke(copy);
			MarkQuantityChanged();
			copyStack.MarkQuantityChanged();
		}, preparedSplit: factsUnchanged is not null);
		source.CopyStockDisplayToSplit(newItem);
		TransferWeaponPoisonCoatingToSplit(newItem, quantity, originalQuantity);
		NotifyQuantityChanged();
		newItem.GetItemType<StackableGameItemComponent>().NotifyQuantityChanged();
		return newItem;
	}

    private void TransferWeaponPoisonCoatingToSplit(GameItem newItem, int quantity, int capturedQuantity)
    {
        var originalQuantity = Math.Max(1, capturedQuantity);
        var proportion = Math.Clamp((double)quantity / originalQuantity, 0.0, 1.0);
        if (proportion <= 0.0)
        {
            return;
        }

        foreach (var copiedCoating in newItem.EffectsOfType<IWeaponPoisonCoatingEffect>().ToList())
        {
            newItem.RemoveEffect(copiedCoating, true);
        }

        foreach (var coating in Parent.EffectsOfType<IWeaponPoisonCoatingEffect>().ToList())
        {
			if (coating.DeliveryProg is not null)
			{
				// A scripted single-use policy is one charge, not a divisible liquid volume.
				var splitPolicy = new WeaponPoisonCoating(newItem, coating.ContaminatingLiquid.Clone(), null, coating.DeliveryProg, coating.SingleUseOnWound);
				newItem.AddEffect(splitPolicy);
				Parent.RemoveEffect(coating, true);
				continue;
			}
            var amount = coating.ContaminatingLiquid.TotalVolume * proportion;
            if (amount <= 0.0)
            {
                continue;
            }

            var splitMixture = coating.RemovePoisonVolume(amount);
            if (splitMixture is null || splitMixture.IsEmpty)
            {
                continue;
            }

            var splitCoating = new WeaponPoisonCoating(newItem, splitMixture);
            var duration = Parent.ScheduledDuration(coating);
            newItem.AddEffect(splitCoating,
                duration > TimeSpan.Zero ? duration : WeaponPoisonCoating.EffectDuration(splitMixture));

            if (coating.ContaminatingLiquid.IsEmpty)
            {
                Parent.RemoveEffect(coating, true);
            }
        }
    }

    public IGameItem PeekSplit(int quantity)
    {
        var source = (GameItem)Parent;
        var count = Math.Clamp(quantity, 0, Math.Max(0, Quantity));
        return new GameItem(source, true, false, copy =>
        {
            copy.GetItemType<StackableGameItemComponent>().SetTransferredQuantity(count);
            if (count > 0) source.TransferStackSurfaceTo(copy, (double)count / Quantity, preview: true);
        });
    }

    #endregion
}
