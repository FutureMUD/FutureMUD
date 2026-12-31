using MudSharp.Events;
using MudSharp.Form.Material;
using MudSharp.Framework.Revision;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;
using MudSharp.Work.Crafts.Inputs;

namespace MudSharp.Work.Crafts.Products;

public class SimpleProduct : BaseProduct, ICountedItemCraftProduct
{
	private CounterfeitFinish _finish;
	internal bool PreserveFood { get; private set; }

	internal void ApplyFinish(ICharacter actor, IEnumerable<IGameItem> products)
	{
		if (_finish is null) return;
		foreach (var item in products) _finish.Apply(item, actor, Craft);
	}

    protected SimpleProduct(CraftProduct product, ICraft craft, IFuturemud gameworld) : base(product, craft, gameworld)
    {
        XElement root = XElement.Parse(product.Definition);
		if (GetType() == typeof(SimpleProduct))
		{
			_finish = CounterfeitFinish.Read(root.Element("Counterfeit"));
			PreserveFood = (bool?)root.Element("PreserveFood") ?? false;
		}
        Quantity = int.Parse(root.Element("Quantity")?.Value ?? "1");
        ProductProducedId = long.Parse(root.Element("ProductProducedId").Value);
        Skin = gameworld.ItemSkins.Get(long.Parse(root.Element("Skin")?.Value ?? "0"));
    }

    protected SimpleProduct(ICraft craft, IFuturemud gameworld, bool failproduct) : base(craft, gameworld, failproduct)
    {
        Quantity = 1;
    }

    public long ProductProducedId { get; set; }
    public int Quantity { get; set; }
    public IGameItemSkin Skin { get; set; }

    /// <inheritdoc />
    public override bool IsItem(IGameItem item)
    {
        return ProductProducedId == item.Prototype.Id && Skin?.Id == item.Skin?.Id;
    }

    // Derived variable/prog products must opt in with their own output constraints.
    public override bool MatchesForAnalysis(IGameItem item) =>
        GetType() == typeof(SimpleProduct) && _finish is null && !MaterialDefiningInputIndex.HasValue &&
        IsItem(item) && item.Material == Gameworld.ItemProtos.Get(ProductProducedId)?.Material;

    /// <inheritdoc />
    public override bool RefersToItemProto(long id)
    {
        return ProductProducedId == id;
    }

    #region Overrides of BaseProduct

    public override ICraftProductData ProduceProduct(IActiveCraftGameItemComponent component,
        ItemQuality referenceQuality)
    {
        IGameItemProto proto = Gameworld.ItemProtos.Get(ProductProducedId);
        if (proto == null)
        {
            throw new ApplicationException("Couldn't find a valid proto for craft product to load.");
        }

        ISolid material = DetermineOverrideMaterial(component);
		DateTime? packedAt = null;
		PreparedFoodGameItemComponent serving = null;
		if (PreserveFood)
		{
			var input = (SimpleItemInput)Craft.Inputs.Single();
			var source = (BaseInput.SimpleItemInputData)component.ConsumedInputs[input].Data;
			if (input.RequireWholeFood)
			{
				serving = source.ConsumedItems.Single().GetItemType<PreparedFoodGameItemComponent>() ??
				          throw new InvalidOperationException("The serving to repack is missing.");
			}
			else
			{
				var life = proto.GetItemType<PreparedFoodGameItemComponentProto>().Profile.SpoilAfter!.Value;
				packedAt = PackedAt(DateTime.UtcNow, source.UseBy, life);
			}
			referenceQuality = source.InputQuality;
		}

        if (Quantity > 1 && proto.IsItemType<StackableGameItemComponentProto>())
        {
            IGameItem newItem = proto.CreateNew();
            newItem.Skin = Skin;
            newItem.RoomLayer = component.Parent.RoomLayer;
            Gameworld.Add(newItem);

            if (!Gameworld.GetStaticBool("DisableCraftQualityCalculation"))
            {
                newItem.Quality = referenceQuality;
            }

            if (material != null)
            {
                newItem.Material = material;
            }

            newItem.GetItemType<IStackable>().Quantity = Quantity;
            return new SimpleProductData(new[] { newItem });
        }

        List<IGameItem> items = new();
        for (int i = 0; i < Quantity; i++)
        {
            IGameItem item = proto.CreateNew();
            item.Skin = Skin;
            item.RoomLayer = component.Parent.RoomLayer;
			if (serving is not null)
			{
				item.GetItemType<PreparedFoodGameItemComponent>().Repack(serving);
			}
			else if (packedAt.HasValue)
			{
				item.GetItemType<IPreparedFood>().CreatedAt = packedAt.Value;
			}
            Gameworld.Add(item);

            if (PreserveFood || !Gameworld.GetStaticBool("DisableCraftQualityCalculation"))
            {
                item.Quality = referenceQuality;
            }

            if (material != null)
            {
                item.Material = material;
            }
            items.Add(item);
        }

        return new SimpleProductData(items);
    }

    public override string ProductType => "SimpleProduct";

    protected override string SaveDefinition()
    {
        return new XElement("Definition",
            new XElement("ProductProducedId", ProductProducedId),
            new XElement("Quantity", Quantity),
            new XElement("Skin", Skin?.Id ?? 0),
			PreserveFood ? new XElement("PreserveFood", true) : null,
			_finish?.Save()
        ).ToString();
    }

    #endregion

    public static void RegisterCraftProduct()
    {
        CraftProductFactory.RegisterCraftProductType("SimpleProduct",
            (product, craft, game) => new SimpleProduct(product, craft, game));
        CraftProductFactory.RegisterCraftProductTypeForBuilders("simple",
            (craft, game, fail) => new SimpleProduct(craft, game, fail));
    }

    public override string Name =>
        $"{Quantity}x {Skin?.ShortDescription ?? Gameworld.ItemProtos.Get(ProductProducedId)?.ShortDescription ?? "an unspecified item".Colour(Telnet.Red)}" +
			(PreserveFood ? " (keep remaining shelf life and grade)" : "");

    public override string HowSeen(IPerceiver voyeur)
    {
		if (_finish is not null && voyeur is ICharacter admin && admin.IsAdministrator())
			return $"{Name}, {_finish.Describe(voyeur)}";

        if (Skin is not null && voyeur is ICharacter ch && ch.IsAdministrator())
        {
            return
                $"{Quantity}x {(Skin?.ShortDescription ?? Gameworld.ItemProtos.Get(ProductProducedId)?.ShortDescription).ConcatIfNotEmpty($" [re-skinned: #{Skin.Id.ToString("N0", voyeur)}]") ?? "an unspecified item".Colour(Telnet.Red)}" +
			(PreserveFood ? " (keep remaining shelf life and grade)" : "");
        }

        return
            $"{Quantity}x {Gameworld.ItemProtos.Get(ProductProducedId)?.ShortDescription ?? "an unspecified item".Colour(Telnet.Red)}" +
			(PreserveFood ? " (keep remaining shelf life and grade)" : "");
    }

    protected override string BuildingHelpText => $@"{base.BuildingHelpText}
	#3item <id|name>#0 - sets the item prototype to be loaded
	#3skin <id|name>#0 - sets a skin to go with the item prototype
	#3skin clear#0 - clears the skin
	#3counterfeit <quality> <difficulty> [<outward skin id> [<revealed skin id>]]#0 - dresses a simple product
	#3counterfeit clear#0 - clears the finish
	#3preservefood#0 - keep grade and shelf life when unpacking a timed item or rewrapping whole prepared food
	#3quantity <amount>#0 - sets the quantity of that item to be loaded";

    public override bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
			case "preservefood" when GetType() == typeof(SimpleProduct):
				PreserveFood = !PreserveFood;
				ProductChanged = true;
				actor.Send(PreserveFood
					? "This product will keep the grade and remaining shelf life of the original food."
					: "This product will start with its normal shelf life and grade.");
				return true;
			case "counterfeit" when GetType() == typeof(SimpleProduct):
				if (command.PeekSpeech().EqualTo("clear"))
				{
					_finish = null;
					ProductChanged = true;
					actor.OutputHandler.Send("This product no longer has a counterfeit finish.");
					return true;
				}

				var finish = CounterfeitFinish.Parse(actor, command, ProductProducedId);
				if (finish is null) return false;
				_finish = finish;
				ProductChanged = true;
				return true;
            case "item":
                return BuildingCommandItem(actor, command);
            case "quantity":
            case "amount":
            case "number":
            case "num":
                return BuildingCommandQuantity(actor, command);
            case "skin":
                return BuildingCommandSkin(actor, command);
            default:
                return base.BuildingCommand(actor, command);
        }
    }

    private bool BuildingCommandSkin(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"You must specify a skin to go with this product or use {"clear".ColourCommand()} to clear an existing one.");
            return false;
        }

        if (ProductProducedId == 0)
        {
            actor.OutputHandler.Send("You must first set an item prototype before you can set any skins.");
            return false;
        }

        if (command.PeekSpeech().EqualToAny("clear", "delete", "remove", "none"))
        {
            Skin = null;
            ProductChanged = true;
            actor.OutputHandler.Send("This product will no longer apply any skin to the loaded item.");
            return true;
        }

        IGameItemSkin skin;
        if (long.TryParse(command.SafeRemainingArgument, out long value))
        {
            skin = Gameworld.ItemSkins.Get(value);
        }
        else
        {
            skin = Gameworld.ItemSkins.Where(x => x.ItemProto.Id == ProductProducedId)
                            .GetByNameOrAbbreviation(command.SafeRemainingArgument);
        }

        if (skin is null)
        {
            actor.OutputHandler.Send("There is no such item skin.");
            return false;
        }

        if (skin.ItemProto.Id != ProductProducedId)
        {
            actor.OutputHandler.Send(
                $"{skin.EditHeader().ColourName()} is not designed to work with {Gameworld.ItemProtos.Get(ProductProducedId).EditHeader().ColourObject()}.");
            return false;
        }

        if (skin.Status != RevisionStatus.Current)
        {
            actor.OutputHandler.Send($"{skin.EditHeader().ColourName()} is not approved for use.");
            return false;
        }

        Skin = skin;
        ProductChanged = true;
        actor.OutputHandler.Send($"This product will now apply {skin.EditHeader().ColourName()} to the loaded item.");
        return true;
    }

    private bool BuildingCommandQuantity(ICharacter actor, StringStack command)
    {
        if (command.IsFinished || !int.TryParse(command.PopSpeech(), out int value) || value <= 0)
        {
            actor.OutputHandler.Send("You must enter a valid amount of this item to be loaded.");
            return false;
        }

        Quantity = value;
        ProductChanged = true;
        actor.OutputHandler.Send($"This product will now produce {Quantity} of the target item.");
        return true;
    }

    private bool BuildingCommandItem(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What item prototype should this item input load?");
            return false;
        }

        IGameItemProto proto = Gameworld.ItemProtos.GetByIdOrUniqueNameOrName(command.SafeRemainingArgument);
        if (proto == null)
        {
            actor.OutputHandler.Send("There is no such item prototype.");
            return false;
        }

        ProductProducedId = proto.Id;
		_finish = null;
        Skin = null;
        ProductChanged = true;
        actor.OutputHandler.Send(
            $"This product will now target item prototype #{ProductProducedId.ToString("N0", actor)} ({proto.ShortDescription.ColourObject()}).");
        return true;
    }

    public override bool IsValid()
    {
        return ProductProducedId != 0 && (_finish?.Valid(Gameworld, ProductProducedId) ?? true) &&
		       (!PreserveFood || CanPreserveFood());
    }

	internal static DateTime PackedAt(DateTime now, DateTime? useBy, TimeSpan shelfLife)
	{
		// A missing deadline on an old reservation is no evidence of freshness.
		if (shelfLife <= TimeSpan.Zero || !useBy.HasValue) throw new InvalidOperationException("Missing shelf life.");
		var remaining = useBy.Value - now;
		if (remaining >= shelfLife) return now;
		return useBy.Value.Ticks < shelfLife.Ticks ? DateTime.MinValue : useBy.Value - shelfLife;
	}

	internal bool CanPreserve(IGameItem item)
	{
		// Older live items can keep a different revision of the same prototype.
		if (item.Prototype != Gameworld.ItemProtos.Get(item.Prototype.Id) || !CanPreserveFood()) return false;
		if (item.GetItemType<IPreparedFood>() is { } serving)
		{
			return serving is PreparedFoodGameItemComponent && item.Components.All(x =>
				       x is IHoldable or IDestroyable or IPreparedFood) &&
			       serving.Prototype == Gameworld.ItemProtos.Get(ProductProducedId)
				       ?.GetItemType<PreparedFoodGameItemComponentProto>();
		}

		return item.Components.All(x => x is IHoldable or IDestroyable or IStackable) &&
		       (item.CachedMorphTime ?? item.MorphTime - DateTime.UtcNow) > TimeSpan.Zero;
	}

	private bool CanPreserveFood()
	{
		if (_failproduct || _finish is not null || Skin is not null || MaterialDefiningInputIndex.HasValue ||
		    Quantity != 1 || Craft.Products.Count() != 1 || Craft.FailProducts.Any() ||
		    Craft.Inputs.ToList() is not [SimpleItemInput { Quantity: 1 } source])
			return false;

		var packed = Gameworld.ItemProtos.Get(source.TargetItemId);
		var loose = Gameworld.ItemProtos.Get(ProductProducedId);
		if (packed is not { Weight: > 0 } || !FoodPortion.Suitable(loose, packed.Weight) ||
		    loose.Weight != packed.Weight || loose.Morphs) return false;
		var food = loose.GetItemType<PreparedFoodGameItemComponentProto>();
		if (source.RequireWholeFood)
			return !packed.Morphs && FoodPortion.Suitable(packed, packed.Weight) &&
			       packed.GetItemType<PreparedFoodGameItemComponentProto>() == food;

		return source.MinimumCondition == 1 && packed.Morphs && packed.MorphTimeSpan > TimeSpan.Zero &&
		       packed.Components.All(x => x is IHoldablePrototype or IDestroyablePrototype or IStackablePrototype) &&
		       food.Profile.SpoilAfter > TimeSpan.Zero;
	}

    public override string WhyNotValid()
    {
		if (PreserveFood && !CanPreserveFood())
			return "Use one undamaged timed package or one whole serving with the same prepared food profile. Leave a single, plain, equal-weight food product.";
		return ProductProducedId == 0 ? "You must first set an item prototype for this product to load." :
			"Select current counterfeit skins compatible with the product.";
    }
}
