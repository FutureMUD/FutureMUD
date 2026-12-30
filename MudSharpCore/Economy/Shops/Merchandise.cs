using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Characteristics;
using MudSharp.Form.Material;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Save;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;
using System.Text.Json;

namespace MudSharp.Economy.Shops;

public class Merchandise : LateInitialisingItem, IMerchandise
{
    public override string FrameworkItemType => "Merchandise";

    public Merchandise(Merchandise rhs, string newName)
    {
        Gameworld = rhs.Gameworld;
        Gameworld.SaveManager.AddInitialisation(this);
        _name = newName;
        Shop = rhs.Shop;
        _itemId = rhs.Item.Id;
		_skinId = rhs._skinId;
        MerchandiseType = rhs.MerchandiseType;
        _commodityMaterialId = rhs._commodityMaterialId;
        _commodityTagId = rhs._commodityTagId;
        _commodityCharacteristics.LoadFromXml(rhs._commodityCharacteristics.SaveToXml(), Gameworld);
        CommodityPricingWeight = rhs.CommodityPricingWeight;
        BasePrice = rhs.BasePrice;
        DefaultMerchandiseForItem = false;
        PreferredDisplayContainer = rhs.PreferredDisplayContainer;
        _listDescription = rhs._listDescription;
        AutoReorderPrice = rhs.AutoReorderPrice;
        AutoReordering = rhs.AutoReordering;
		MinimumStockLevels = rhs.MinimumStockLevels;
		MinimumStockLevelsByWeight = rhs.MinimumStockLevelsByWeight;
        PreserveVariablesOnReorder = rhs.PreserveVariablesOnReorder;
        LoadArguments = rhs.LoadArguments;
        WillBuy = rhs.WillBuy;
        WillSell = rhs.WillSell;
        MinimumConditionToBuy = rhs.MinimumConditionToBuy;
        BaseBuyModifier = rhs.BaseBuyModifier;
        MaximumStockLevelsToBuy = rhs.MaximumStockLevelsToBuy;
        IgnoreMarketPricing = rhs.IgnoreMarketPricing;
        PermitItemDecayOnStockedItems = rhs.PermitItemDecayOnStockedItems;
		FreshnessPolicy = rhs.FreshnessPolicy;
        SalesMarkupMultiplier = rhs.SalesMarkupMultiplier;
    }

    public Merchandise(IShop shop, string name, IGameItemProto proto, decimal price, bool isDefault,
        IGameItem preferredContainer, string customListDescription)
    {
        Gameworld = shop.Gameworld;
        Gameworld.SaveManager.AddInitialisation(this);
        _name = name;
        Shop = shop;
        _itemId = proto.Id;
        MerchandiseType = MerchandiseType.Item;
        CommodityPricingWeight = 1.0;
        BasePrice = price;
        AutoReorderPrice = price;
        DefaultMerchandiseForItem = isDefault;
        PreferredDisplayContainer = preferredContainer;
        PreserveVariablesOnReorder = true;
        LoadArguments = string.Empty;
        _listDescription = customListDescription;
        WillBuy = false;
        WillSell = true;
        MinimumConditionToBuy = 1.0;
        BaseBuyModifier = 0.3M;
        MaximumStockLevelsToBuy = 1;
        SalesMarkupMultiplier = 1.0M;
        PermitItemDecayOnStockedItems = Gameworld.GetStaticBool("MerchandisePermitsItemDecayByDefault");
    }

    public Merchandise(IShop shop, string name, IGameItemProto commodityProto, ISolid material, ITag tag,
        decimal price, double pricingWeight, bool isDefault, IGameItem preferredContainer, string customListDescription)
        : this(shop, name, commodityProto, price, isDefault, preferredContainer, customListDescription)
    {
        MerchandiseType = MerchandiseType.Commodity;
        _commodityMaterialId = material.Id;
        _commodityTagId = tag?.Id;
        CommodityPricingWeight = pricingWeight <= 0.0 ? 1.0 : pricingWeight;
    }

    public Merchandise(Models.Merchandise merch, IShop shop, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        Shop = shop;
        _id = merch.Id;
        IdInitialised = true;
        _name = merch.Name;
        DefaultMerchandiseForItem = merch.DefaultMerchandiseForItem;
        BasePrice = merch.BasePrice;
        AutoReordering = merch.AutoReordering;
        AutoReorderPrice = merch.AutoReorderPrice;
        _listDescription = merch.ListDescription;
        _preferredDisplayContainerId = merch.PreferredDisplayContainerId;
        _itemId = merch.ItemProtoId;
		_skinId = merch.SkinId;
        MerchandiseType = (MerchandiseType)merch.MerchandiseType;
        _commodityMaterialId = merch.CommodityMaterialId;
        _commodityTagId = merch.CommodityTagId;
        _commodityCharacteristics.LoadFromXml(
            string.IsNullOrWhiteSpace(merch.CommodityCharacteristics)
                ? null
                : System.Xml.Linq.XElement.Parse(merch.CommodityCharacteristics),
            Gameworld);
        CommodityPricingWeight = merch.CommodityPricingWeight <= 0.0 ? 1.0 : merch.CommodityPricingWeight;
        MinimumStockLevels = merch.MinimumStockLevels;
        MinimumStockLevelsByWeight = merch.MinimumStockLevelsByWeight;
        PreserveVariablesOnReorder = merch.PreserveVariablesOnReorder;
        LoadArguments = merch.LoadArguments ?? string.Empty;
        WillBuy = merch.WillBuy;
        WillSell = merch.WillSell;
        MinimumConditionToBuy = merch.MinimumConditionToBuy;
        BaseBuyModifier = merch.BaseBuyModifier;
        MaximumStockLevelsToBuy = merch.MaximumStockLevelsToBuy;
        IgnoreMarketPricing = merch.IgnoreMarketPricing;
        PermitItemDecayOnStockedItems = merch.PermitItemDecayOnStockedItems;
		FreshnessPolicy = merch.FreshnessPolicy is null ? null :
			JsonSerializer.Deserialize<MerchandiseFreshnessPolicy>(merch.FreshnessPolicy);
        SalesMarkupMultiplier = merch.SalesMarkupMultiplier ?? 1.0M;
    }

    public override void Save()
    {
        Models.Merchandise dbitem = FMDB.Context.Merchandises.Find(Id);
        dbitem.AutoReorderPrice = AutoReorderPrice;
        dbitem.AutoReordering = AutoReordering;
        dbitem.BasePrice = BasePrice;
        dbitem.MerchandiseType = (int)MerchandiseType;
        dbitem.CommodityMaterialId = _commodityMaterialId;
        dbitem.CommodityTagId = _commodityTagId;
        dbitem.CommodityCharacteristics = _commodityCharacteristics.SaveToXml().ToString();
        dbitem.CommodityPricingWeight = CommodityPricingWeight;
        dbitem.DefaultMerchandiseForItem = DefaultMerchandiseForItem;
        dbitem.ItemProtoId = _itemId;
        dbitem.ListDescription = _listDescription;
        dbitem.MinimumStockLevels = MinimumStockLevels;
        dbitem.MinimumStockLevelsByWeight = MinimumStockLevelsByWeight;
        dbitem.PreferredDisplayContainerId = PreferredDisplayContainer?.Id;
        dbitem.PreserveVariablesOnReorder = PreserveVariablesOnReorder;
        dbitem.LoadArguments = LoadArguments;
        dbitem.Name = Name;
        dbitem.SkinId = _skinId;
        dbitem.ShopId = Shop.Id;
        dbitem.WillBuy = WillBuy;
        dbitem.WillSell = WillSell;
        dbitem.BaseBuyModifier = BaseBuyModifier;
        dbitem.MinimumConditionToBuy = MinimumConditionToBuy;
        dbitem.MaximumStockLevelsToBuy = MaximumStockLevelsToBuy;
        dbitem.IgnoreMarketPricing = IgnoreMarketPricing;
        dbitem.PermitItemDecayOnStockedItems = PermitItemDecayOnStockedItems;
		dbitem.FreshnessPolicy = FreshnessPolicy is null ? null : JsonSerializer.Serialize(FreshnessPolicy);
        dbitem.SalesMarkupMultiplier = SalesMarkupMultiplier;
        Changed = false;
    }

    public override object DatabaseInsert()
    {
        Models.Merchandise dbitem = new();
        FMDB.Context.Merchandises.Add(dbitem);
        dbitem.Name = Name;
        dbitem.ShopId = Shop.Id;
        dbitem.BasePrice = BasePrice;
        dbitem.MerchandiseType = (int)MerchandiseType;
        dbitem.CommodityMaterialId = _commodityMaterialId;
        dbitem.CommodityTagId = _commodityTagId;
        dbitem.CommodityCharacteristics = _commodityCharacteristics.SaveToXml().ToString();
        dbitem.CommodityPricingWeight = CommodityPricingWeight;
        dbitem.AutoReordering = AutoReordering;
        dbitem.AutoReorderPrice = AutoReorderPrice;
        dbitem.PreserveVariablesOnReorder = PreserveVariablesOnReorder;
        dbitem.LoadArguments = LoadArguments;
        dbitem.PreferredDisplayContainerId = PreferredDisplayContainer?.Id;
        dbitem.DefaultMerchandiseForItem = DefaultMerchandiseForItem;
        dbitem.ItemProtoId = _itemId;
        dbitem.MinimumStockLevels = MinimumStockLevels;
        dbitem.MinimumStockLevelsByWeight = MinimumStockLevelsByWeight;
        dbitem.ListDescription = _listDescription;
        dbitem.SkinId = _skinId;
        dbitem.WillBuy = WillBuy;
        dbitem.WillSell = WillSell;
        dbitem.BaseBuyModifier = BaseBuyModifier;
        dbitem.MinimumConditionToBuy = MinimumConditionToBuy;
        dbitem.MaximumStockLevelsToBuy = MaximumStockLevelsToBuy;
        dbitem.PermitItemDecayOnStockedItems = PermitItemDecayOnStockedItems;
		dbitem.FreshnessPolicy = FreshnessPolicy is null ? null : JsonSerializer.Serialize(FreshnessPolicy);
        dbitem.IgnoreMarketPricing = IgnoreMarketPricing;
        dbitem.SalesMarkupMultiplier = SalesMarkupMultiplier;
        return dbitem;
    }

    public override void SetIDFromDatabase(object dbitem)
    {
        _id = ((Models.Merchandise)dbitem).Id;
    }

    public void Delete()
    {
        Gameworld.SaveManager.Abort(this);
        if (_id != 0)
        {
            Gameworld.SaveManager.Flush();
            using (new FMDB())
            {
                Models.Merchandise dbitem = FMDB.Context.Merchandises.Find(Id);
                if (dbitem != null)
                {
                    FMDB.Context.Merchandises.Remove(dbitem);
                    FMDB.Context.SaveChanges();
                }
            }
        }
        OnDelete?.Invoke(this, EventArgs.Empty);
    }

    public bool BuildingCommand(ICharacter actor, StringStack command)
    {
        void SendHelpText()
        {
			actor.OutputHandler.Send(PerishableStock.Help.ColourCommand());
            if (actor.IsAdministrator())
            {
                actor.OutputHandler.Send(@"You can use the following subcommands:

	#3shop merch set name <name>#0 - sets the name of this merchandise
	#3shop merch set proto <id>|<target>#0 - sets the item prototype associated with this merchandise
	#3shop merch set type item|commodity#0 - switches whether this sells items or commodities by weight
	#3shop merch set commodity <material> [tag <tag>]#0 - configures commodity material and optional tag
	#3shop merch set char any|none|<definition> any|<definition> <value>|<definition> remove#0 - configures commodity characteristics
	#3shop merch set per <weight>#0 - sets the commodity weight that the price buys
	#3shop merch set skin <id>|<name>#0 - sets the skin associated with this merchandise
	#3shop merch set skin clear#0 - clears a skin from this merchandise
	#3shop merch set default#0 - toggles whether this is the default for items of its prototype
	#3shop merch set price <price>#0 - sets the pre-tax price
	#3shop merch set price default#0 - sets the merchandise price to the item default
	#3shop merch set willsell#0 - toggles whether the merchandise is for sale
	#3shop merch set willbuy#0 - toggles whether the merchandise will be bought
	#3shop merch set markdown <%>#0 - sets the percentage of the listed price paid to sellers
	#3shop merch set mincond <%>#0 - sets the minimum condition for buying an item
	#3shop merch set maxamount <##>#0 - sets the maximum amount to buy (use 0 for unlimited)
	#3shop merch set desc clear#0 - clears a custom list description
	#3shop merch set desc <description>#0 - sets a custom list description
	#3shop merch set marketprice#0 - toggles ignoring market pricing multipliers
	#3shop merch set container clear#0 - clears a preferred display container
	#3shop merch set container <target>#0 - sets a preferred display container
	#3shop merch set reorder off#0 - turns auto-reordering off
	#3shop merch set reorder <price>|<percentage> <quantity> [<weight>]#0 - sets reorder cost and count. A weight target takes precedence for commodities
	#3shop merch set preserve#0 - toggles preservation of item variables when reordering
	#3shop merch set loadargs <arguments|clear>#0 - sets item load arguments for new or restocked items
	#3shop merch set decay#0 - toggles morph timers in stock. Prepared food ages independently".SubstituteANSIColour());
            }
            else
            {
                actor.OutputHandler.Send($@"You can use the following subcommands:

	#3shop merch set name <name>#0 - sets the name of this merchandise
	#3shop merch set proto <target>#0 - sets the item type associated with this merchandise
	#3shop merch set type item|commodity#0 - switches whether this sells items or commodities by weight
	#3shop merch set commodity <material> [tag <tag>]#0 - configures commodity material and optional tag
	#3shop merch set char any|none|<definition> any|<definition> <value>|<definition> remove#0 - configures commodity characteristics
	#3shop merch set per <weight>#0 - sets the commodity weight that the price buys
	#3shop merch set default#0 - toggles whether this is the default for similar items
	#3shop merch set price <price>#0 - sets the pre-tax price
	#3shop merch set price default#0 - sets the merchandise price to the item default
	#3shop merch set willsell#0 - toggles whether the merchandise is for sale
	#3shop merch set willbuy#0 - toggles whether the merchandise will be bought
	#3shop merch set markdown <%>#0 - sets the percentage of the listed price paid to sellers
	#3shop merch set markup <%>#0 - sets a markup on selling relative to the base price
	#3shop merch set mincond <%>#0 - sets the minimum condition for buying an item
	#3shop merch set maxamount <##>#0 - sets the maximum amount to buy (use 0 for unlimited)
	#3shop merch set desc clear#0 - clears a custom list description
	#3shop merch set desc <description>#0 - sets a custom list description
	#3shop merch set marketprice#0 - toggles ignoring market pricing multipliers
	#3shop merch set container clear#0 - clears a preferred display container
	#3shop merch set container <target>#0 - sets a preferred display container".SubstituteANSIColour());
            }
        }

        if (command.IsFinished)
        {
            SendHelpText();
            return false;
        }

        switch (command.PopSpeech().ToLowerInvariant())
        {
			case "freshness":
				if (!PerishableStock.TryConfigure(actor, command, FreshnessPolicy, out var policy))
				{
					actor.OutputHandler.Send(PerishableStock.Help.ColourCommand());
					return false;
				}
				FreshnessPolicy = policy;
				Changed = true;
				actor.OutputHandler.Send(PerishableStock.Describe(FreshnessPolicy, actor));
				return true;
            case "name":
                return BuildingCommandName(actor, command);
            case "proto":
                return BuildingCommandProto(actor, command);
            case "type":
                return BuildingCommandType(actor, command);
            case "commodity":
            case "material":
                return BuildingCommandCommodity(actor, command);
            case "char":
            case "chars":
            case "characteristic":
            case "characteristics":
                return BuildingCommandCommodityCharacteristics(actor, command);
            case "per":
            case "priceweight":
            case "pricingweight":
                return BuildingCommandCommodityPricingWeight(actor, command);
            case "default":
                return BuildingCommandDefault(actor, command);
            case "price":
                return BuildingCommandPrice(actor, command);
            case "desc":
            case "description":
                return BuildingCommandDescription(actor, command);
            case "container":
            case "display":
                return BuildingCommandContainer(actor, command);
            case "willbuy":
                return BuildingCommandWillBuy(actor);
            case "willsell":
                return BuildingCommandWillSell(actor);
            case "markdown":
            case "buymarkdown":
                return BuildingCommandBuyMarkdown(actor, command);
            case "mincond":
                return BuildingCommandMinimumCondition(actor, command);
            case "maxamount":
            case "maximumamount":
                return BuildingCommandMaximumAmount(actor, command);
            case "marketpricing":
            case "marketprice":
            case "market":
                return BuildingCommandMarket(actor);
            case "markup":
                return BuildingCommandMarkup(actor, command);
        }

        if (actor.IsAdministrator())
        {
            switch (command.Last.ToLowerInvariant())
            {
                case "auto":
                case "reorder":
                    return BuildingCommandReorder(actor, command);
                case "preserve":
                    return BuildingCommandPreserve(actor, command);
                case "loadargs":
                case "loadarguments":
                    return BuildingCommandLoadArguments(actor, command);
                case "skin":
                    return BuildingCommandSkin(actor, command);
                case "decay":
                    return BuildingCommandDecay(actor);
            }
        }

        SendHelpText();
        return false;
    }

    #region Building Sub Commands

    private bool BuildingCommandMarkup(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What percentage markup should this merchandise put on the base price?");
            return false;
        }

        if (!decimal.TryParse(command.SafeRemainingArgument, out decimal value) || value < 0.0M)
        {
            actor.OutputHandler.Send("");
            return false;
        }

        SalesMarkupMultiplier = (1.0M + value);
        Changed = true;
        actor.OutputHandler.Send($"This merchandise now has a {value.ToStringP2Colour(actor)} markup compared to base price.");
        return true;
    }
    private bool BuildingCommandName(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What new name do you want to give to this merchandise entry?");
            return false;
        }

        string name = command.PopSpeech();
        if (Shop.Merchandises.Except(this).Any(x => x.Name.EqualTo(name)))
        {
            actor.OutputHandler.Send(
                "There is already a merchandise for this shop with that name. Names must be unique.");
            return false;
        }

        _name = name;
        Changed = true;
        actor.OutputHandler.Send($"You rename the merchandise entry to {Name.TitleCase().Colour(Telnet.Cyan)}.");
        return true;
    }

    private bool BuildingCommandProto(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which item should this merchandise entry be based off of?");
            return false;
        }

        IGameItemProto proto;
        string text = command.PopSpeech();
        if (actor.IsAdministrator() && Gameworld.ItemProtos.GetByIdOrUniqueNameOrName(text) is { } itemProto)
        {
            proto = itemProto;
        }
        else
        {
            IGameItem target = actor.TargetLocalOrHeldItem(text);
            if (target == null)
            {
                actor.OutputHandler.Send("You don't see anything like that.");
                return false;
            }

            proto = target.Prototype;
        }

        _itemId = proto.Id;
        _skinId = null;
        Changed = true;
        actor.OutputHandler.Send(
            $"This merchandise record will now be based on the item {Item.ShortDescription.ColourObject()}{(actor.IsAdministrator() ? $" ({Item.Id.ToString("N0", actor)}r{Item.RevisionNumber.ToString("N0", actor)})" : "")}");
        return true;
    }

    private bool BuildingCommandType(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"Do you want this merchandise to be {"item".ColourCommand()} or {"commodity".ColourCommand()} merchandise?");
            return false;
        }

        var typeText = command.PopSpeech();
        if (typeText.EqualTo("item"))
        {
            MerchandiseType = MerchandiseType.Item;
            Changed = true;
            actor.OutputHandler.Send("This merchandise record will now sell ordinary items by count.");
            return true;
        }

        if (!typeText.EqualTo("commodity"))
        {
            actor.OutputHandler.Send($"The merchandise type must be either {"item".ColourCommand()} or {"commodity".ColourCommand()}.");
            return false;
        }

        if (CommodityGameItemComponentProto.ItemPrototype is null)
        {
            CommodityGameItemComponentProto.InitialiseItemType(Gameworld);
        }

        if (CommodityGameItemComponentProto.ItemPrototype is not null)
        {
            _itemId = CommodityGameItemComponentProto.ItemPrototype.Id;
            _skinId = null;
        }

        MerchandiseType = MerchandiseType.Commodity;
        CommodityPricingWeight = CommodityPricingWeight <= 0.0 ? 1.0 : CommodityPricingWeight;
        Changed = true;
        actor.OutputHandler.Send("This merchandise record will now sell commodities by weight.");
        return true;
    }

    private bool BuildingCommandCommodity(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which commodity material should this merchandise sell?");
            return false;
        }

        var materialText = command.PopSpeech();
        var material = Gameworld.Materials.GetByIdOrNames(materialText);
        if (material is null)
        {
            actor.OutputHandler.Send($"There is no solid material identified by {materialText.ColourCommand()}.");
            return false;
        }

        ITag tag = null;
        while (!command.IsFinished)
        {
            var option = command.PopSpeech();
            if (!option.EqualTo("tag"))
            {
                actor.OutputHandler.Send($"The only extra option for commodity merchandise is {"tag <tag>".ColourCommand()}.");
                return false;
            }

            if (command.IsFinished)
            {
                actor.OutputHandler.Send("Which tag should the commodity require?");
                return false;
            }

            var tagText = command.PopSpeech().TrimStart('&');
            tag = long.TryParse(tagText, out var tagId)
                ? Gameworld.Tags.Get(tagId)
                : Gameworld.Tags.GetByIdOrName(tagText);
            if (tag is null)
            {
                actor.OutputHandler.Send($"There is no tag identified by {tagText.ColourCommand()}.");
                return false;
            }
        }

        BuildingCommandType(actor, new StringStack("commodity"));
        _commodityMaterialId = material.Id;
        _commodityTagId = tag?.Id;
        Changed = true;
        actor.OutputHandler.Send($"This merchandise will now sell {material.Name.ColourName()}{(tag is null ? string.Empty : $" tagged {tag.FullName.ColourName()}")} by weight.");
        return true;
    }

    private bool BuildingCommandCommodityCharacteristics(ICharacter actor, StringStack command)
    {
        if (MerchandiseType != MerchandiseType.Commodity)
        {
            actor.OutputHandler.Send("Only commodity merchandise can have commodity characteristic requirements.");
            return false;
        }

        return _commodityCharacteristics.BuildingCommand(actor, command, "commodity merchandise", () => Changed = true);
    }

    private bool BuildingCommandCommodityPricingWeight(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What commodity weight should the listed price buy?");
            return false;
        }

        var weight = Gameworld.UnitManager.GetBaseUnits(command.SafeRemainingArgument, Framework.Units.UnitType.Mass,
            out var success);
        if (!success || weight <= 0.0)
        {
            actor.OutputHandler.Send("That is not a valid positive weight.");
            return false;
        }

        CommodityPricingWeight = weight;
        Changed = true;
        actor.OutputHandler.Send($"The listed price now buys {Gameworld.UnitManager.DescribeExact(CommodityPricingWeight, Framework.Units.UnitType.Mass, actor).ColourValue()} of this commodity.");
        return true;
    }

    private bool BuildingCommandDefault(ICharacter actor, StringStack command)
    {
        DefaultMerchandiseForItem = !DefaultMerchandiseForItem;
        Changed = true;
        actor.OutputHandler.Send(
            $"This merchandise record will {(DefaultMerchandiseForItem ? "now" : "no longer")} be used as the default for identical items.");
        return true;
    }

    private bool BuildingCommandPrice(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What should the pre-tax price for this merchandise be?");
            return false;
        }

        if (command.SafeRemainingArgument.EqualTo("default"))
        {
            BasePrice = -1.0M;
            Changed = true;
            actor.OutputHandler.Send($"This merchandise will now use the default price of its base item (currently {Shop.Currency.Describe(Item.CostInBaseCurrency / Shop.Currency.BaseCurrencyToGlobalBaseCurrencyConversion, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()})");
            return true;
        }

        var amountText = command.SafeRemainingArgument;
        string perText = null;
        var perIndex = amountText.IndexOf(" per ", StringComparison.InvariantCultureIgnoreCase);
        if (perIndex >= 0)
        {
            perText = amountText[(perIndex + " per ".Length)..].Trim();
            amountText = amountText[..perIndex].Trim();
        }

        decimal amount = Shop.Currency.GetBaseCurrency(amountText, out bool success);
        if (!success)
        {
            actor.OutputHandler.Send("That is not a valid price.");
            return false;
        }

        if (!string.IsNullOrWhiteSpace(perText))
        {
            var weight = Gameworld.UnitManager.GetBaseUnits(perText, Framework.Units.UnitType.Mass, out var weightSuccess);
            if (!weightSuccess || weight <= 0.0)
            {
                actor.OutputHandler.Send("That is not a valid positive commodity pricing weight.");
                return false;
            }

            MerchandiseType = MerchandiseType.Commodity;
            CommodityPricingWeight = weight;
        }

        SetBasePrice(amount, actor);
        actor.OutputHandler.Send(
            $"This merchandise will now have a pre-tax price of {Shop.Currency.Describe(BasePrice, CurrencyDescriptionPatternType.Short)}{(MerchandiseType == MerchandiseType.Commodity ? $" per {Gameworld.UnitManager.DescribeExact(CommodityPricingWeight, Framework.Units.UnitType.Mass, actor)}" : string.Empty)}.");
        return true;
    }

    private bool BuildingCommandDescription(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "What description do you want to give this merchandise for the LIST command? You can use CLEAR to reset it to the item prototype's description.");
            return false;
        }

        if (command.Peek().EqualToAny("clear", "reset", "delete", "default"))
        {
            _listDescription = string.Empty;
            actor.OutputHandler.Send(
                $"You reset the description to be tied to the item prototype's description, which is {ListDescription.ColourObject()}.");
            Changed = true;
            return true;
        }

        _listDescription = command.SafeRemainingArgument;
        Changed = true;
        actor.OutputHandler.Send(
            $"This merchandise will now appear in the LIST command as {ListDescription.ColourObject()}.");
        return true;
    }

    private bool BuildingCommandContainer(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "You must either supply a target container to set as the preferred display container, or use CLEAR to clear an existing entry.");
            return false;
        }

        if (command.Peek().EqualToAny("clear", "reset", "delete"))
        {
            PreferredDisplayContainer = null;
            actor.OutputHandler.Send($"This merchandise will no longer have a preferred display container.");
            Changed = true;
            return true;
        }

        IGameItem targetItem = actor.TargetLocalItem(command.PopSpeech());
        if (targetItem == null)
        {
            actor.OutputHandler.Send("You don't see anything like that here.");
            return false;
        }

        if (!targetItem.IsItemType<IContainer>())
        {
            actor.OutputHandler.Send($"{targetItem.HowSeen(actor, true)} is not a container.");
            return false;
        }

        PreferredDisplayContainer = targetItem;
        Changed = true;
        actor.OutputHandler.Send($"This merchandise will now prefer to be displayed in {targetItem.HowSeen(actor)}.");
        return true;
    }

    private bool BuildingCommandPreserve(ICharacter actor, StringStack command)
    {
        PreserveVariablesOnReorder = !PreserveVariablesOnReorder;
        Changed = true;
        actor.OutputHandler.Send(
            $"This merchandise will {(PreserveVariablesOnReorder ? "now" : "no longer")} preserve its previous variables on reorder.");
        return true;
    }

    private bool BuildingCommandLoadArguments(ICharacter actor, StringStack command)
    {
        if (MerchandiseType != MerchandiseType.Item)
        {
            actor.OutputHandler.Send("Load arguments can only be configured for item merchandise.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send(LoadArguments.Length == 0
                ? "No load arguments are configured for this merchandise."
                : $"Current load arguments: {LoadArguments.ColourCommand()}");
            return true;
        }

        var arguments = command.RemainingArgument;
        if (arguments.EqualToAny("clear", "reset", "delete"))
        {
            LoadArguments = string.Empty;
            Changed = true;
            actor.OutputHandler.Send("This merchandise will no longer apply load arguments to newly stocked items.");
            return true;
        }

        try
        {
            LoadArguments = MudSharp.GameItems.WearableSizing.NormaliseLoadArguments(arguments, actor, Gameworld, Item);
        }
        catch (ArgumentException ex)
        {
            actor.OutputHandler.Send(ex.Message.ColourError());
            return false;
        }

        Changed = true;
        actor.OutputHandler.Send($"This merchandise will apply the load arguments {LoadArguments.ColourCommand()} to newly stocked items.");
        return true;
    }

	private string DescribeReorderTarget(ICharacter actor) =>
		MerchandiseType == MerchandiseType.Commodity && MinimumStockLevelsByWeight > 0.0
			? Gameworld.UnitManager.DescribeExact(MinimumStockLevelsByWeight, Framework.Units.UnitType.Mass, actor)
			: MinimumStockLevels.ToString("N0", actor);

    private bool BuildingCommandReorder(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"You must either use REORDER OFF to switch reordering functionality off or REORDER <price>|<percentage> <minquantity> [<minweight>].");
            return false;
        }

        if (command.Peek().EqualTo("off"))
        {
            AutoReordering = false;
            Changed = true;
            actor.OutputHandler.Send("This merchandise will no longer be automatically reordered.");
            return true;
        }

        decimal price;
        if (command.PeekSpeech().TryParsePercentageDecimal(actor.Account.Culture, out decimal percentage))
        {
            price = -1.0M * percentage;
            command.PopSpeech();
        }
        else
        {
            price = Shop.Currency.GetBaseCurrency(command.PopSpeech(), out bool success);
            if (!success)
            {
                actor.OutputHandler.Send("That is not a valid price.");
                return false;
            }
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "What minimum quantity of items on stock would you like to have for this merchandise?");
            return false;
        }

        if (!int.TryParse(command.PopSpeech(), out int value) || value <= 0)
        {
            actor.OutputHandler.Send("You must enter a quantity greater than or equal to one.");
            return false;
        }

        double weight = 0.0;
        if (!command.IsFinished)
        {
            weight = Gameworld.UnitManager.GetBaseUnits(command.PopSpeech(), Framework.Units.UnitType.Mass,
                out bool success);
            if (!success)
            {
                actor.OutputHandler.Send("That is not a valid weight.");
                return false;
            }
        }

        AutoReordering = true;
        AutoReorderPrice = price;
        MinimumStockLevels = value;
        MinimumStockLevelsByWeight = weight;
        Changed = true;
        if (AutoReorderPrice < 0)
        {
            actor.OutputHandler.Send($"This merchandise is now auto-reordering at {AutoReorderPrice.Abs().ToString("P2", actor).ColourValue()} of the sell price with a stock target of {DescribeReorderTarget(actor).ColourValue()}.");
        }
        else
        {
            actor.OutputHandler.Send($"This merchandise is now auto-reordering at {Shop.Currency.Describe(AutoReorderPrice, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} with a stock target of {DescribeReorderTarget(actor).ColourValue()}.");
        }
        return true;
    }

    private bool BuildingCommandMaximumAmount(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("How many items should be the maximum number that this shop will buy?");
            return false;
        }

        if (!int.TryParse(command.SafeRemainingArgument, out int value) || value < 0)
        {
            actor.OutputHandler.Send("You must enter a valid number, or 0 to make it unlimited.");
            return false;
        }

        MaximumStockLevelsToBuy = value;
        Changed = true;
        actor.OutputHandler.Send(
            value == 0 ?
                "The store will now buy an unlimited number of this item." :
                $"The store will now buy as many as {value.ToString("N0", actor).ColourValue()} of this item.");
        return true;
    }

    private bool BuildingCommandMinimumCondition(ICharacter actor, StringStack command)
    {
        if (command.IsFinished || !command.SafeRemainingArgument.TryParsePercentage(actor.Account.Culture, out double value) || value < 0.0 || value > 1.0)
        {
            actor.OutputHandler.Send($"You must enter a valid percentage between {0.ToString("P0", actor).ColourValue()} and {1.ToString("P0", actor).ColourValue()}.");
            return false;
        }

        MinimumConditionToBuy = value;
        Changed = true;
        actor.OutputHandler.Send($"This shop will now require this merchandise to be at a minimum condition of {MinimumConditionToBuy.ToString("P2", actor).ColourValue()} to buy.");
        return true;
    }

    private bool BuildingCommandWillSell(ICharacter actor)
    {
        WillSell = !WillSell;
        Changed = true;
        actor.OutputHandler.Send($"The shop will {WillSell.NowNoLonger()} offer this merchandise for sale.");
        return true;
    }

    private bool BuildingCommandWillBuy(ICharacter actor)
    {
        WillBuy = !WillBuy;
        Changed = true;
        actor.OutputHandler.Send($"The shop will {WillBuy.NowNoLonger()} offer to buy this merchandise.");
        if (WillBuy)
        {
            actor.OutputHandler.Send($"#B[Hint]#0: Don't forget to set the markdown price.".SubstituteANSIColour());
        }
        return true;
    }

    private bool BuildingCommandBuyMarkdown(ICharacter actor, StringStack command)
    {
        if (command.IsFinished || !command.SafeRemainingArgument.TryParsePercentageDecimal(actor.Account.Culture, out decimal value) || value < 0.0M)
        {
            actor.OutputHandler.Send("Enter the percentage of the listed price to pay when buying this merchandise.");
            return false;
        }

        BaseBuyModifier = value;
        Changed = true;
        actor.OutputHandler.Send($"The shop now offers {BaseBuyModifier.ToString("P2", actor).ColourValue()} of the listed price when buying this merchandise, or {Shop.Currency.Describe(value * EffectivePrice, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} before adjustments.");
        return true;
    }

    private bool BuildingCommandSkin(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"You must either specify a skin to go with this merchandise, or use {"clear".ColourCommand()} to clear it.");
            return false;
        }

        if (command.PeekSpeech().EqualToAny("clear", "none", "remove", "delete"))
        {
            _skinId = null;
            Changed = true;
            actor.OutputHandler.Send($"This merchandise will no longer have a skin associated with it.");
            return true;
        }

        IGameItemSkin skin;
        if (long.TryParse(command.SafeRemainingArgument, out long id))
        {
            skin = Gameworld.ItemSkins.Get(id);
        }
        else
        {
            skin = Gameworld.ItemSkins.Where(x => x.ItemProto == Item)
                            .GetByNameOrAbbreviation(command.SafeRemainingArgument);
        }

        if (skin is null)
        {
            actor.OutputHandler.Send("There is no such skin.");
            return false;
        }

        if (skin.ItemProto != Item)
        {
            actor.OutputHandler.Send(
                $"{skin.EditHeader().ColourName()} was not designed to be used with {Item.EditHeader().ColourObject()}.");
            return false;
        }

        if (skin.Status != RevisionStatus.Current)
        {
            actor.OutputHandler.Send($"{skin.EditHeader().ColourName()} is not approved for use.");
            return false;
        }

        _skinId = skin.Id;
        Changed = true;
        actor.OutputHandler.Send($"This merchandise will now use {skin.EditHeader().ColourName()}.");
        return true;
    }
    private bool BuildingCommandDecay(ICharacter actor)
    {
        PermitItemDecayOnStockedItems = !PermitItemDecayOnStockedItems;
        if (PermitItemDecayOnStockedItems)
        {
            actor.OutputHandler.Send("Morph timers will now run normally in stock. Prepared food ages independently.");
        }
        else
        {
            actor.OutputHandler.Send("Morph timers will now pause in stock. Prepared food ages independently.");
        }
        Changed = true;
        return true;
    }

    private bool BuildingCommandMarket(ICharacter actor)
    {
        IgnoreMarketPricing = !IgnoreMarketPricing;
        Changed = true;
        actor.OutputHandler.Send($"This merchandise will {IgnoreMarketPricing.NowNoLonger()} ignore market effects on its prices.");
        return true;
    }

    #endregion

    public void ShowToBuilder(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Merchandise Record #{Id.ToString("N0", actor)}: {Name}");
        sb.AppendLine($"Type: {MerchandiseType.DescribeEnum().ColourName()}");
        if (actor.IsAdministrator())
        {
            sb.AppendLine(
                $"Item Proto: {Item.ShortDescription.ColourObject()} ({Item.Id.ToString("N0", actor)}r{Item.RevisionNumber.ToString("N0", actor)})");
        }
        else
        {
            sb.AppendLine(
                $"Item Proto: {Item.ShortDescription.ColourObject()}");
        }

        sb.AppendLine($"Default for Item Proto: {DefaultMerchandiseForItem.ToColouredString()}");
        sb.AppendLine($"Skin: {(Skin is { } skin ? skin.Name.MXPSend($"itemskin show {skin.Id}") : "Default".ColourCommand())}");
        if (MerchandiseType == MerchandiseType.Commodity)
        {
            sb.AppendLine($"Commodity Material: {CommodityMaterial?.Name.ColourName() ?? "None".ColourError()}");
            sb.AppendLine($"Commodity Tag: {CommodityTag?.FullName.ColourName() ?? "Any".ColourValue()}");
            sb.AppendLine($"Commodity Characteristics: {_commodityCharacteristics.Describe()}");
            sb.AppendLine($"Price Weight: {Gameworld.UnitManager.DescribeExact(CommodityPricingWeight, Framework.Units.UnitType.Mass, actor).ColourValue()}");
        }

        sb.AppendLine($"List Description: {ListDescription.ColourObject()}");
        if (BasePrice == -1.0M)
        {
            sb.AppendLine($"Pre-Tax Price: {"Based on Item Cost".ColourCommand()} (currently: {Shop.Currency.Describe(Item.CostInBaseCurrency / Shop.Currency.BaseCurrencyToGlobalBaseCurrencyConversion, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}){(MerchandiseType == MerchandiseType.Commodity ? $" per {Gameworld.UnitManager.DescribeExact(CommodityPricingWeight, Framework.Units.UnitType.Mass, actor)}" : string.Empty)}");
        }
        else
        {
            sb.AppendLine($"Pre-Tax Price: {Shop.Currency.Describe(BasePrice, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}{(MerchandiseType == MerchandiseType.Commodity ? $" per {Gameworld.UnitManager.DescribeExact(CommodityPricingWeight, Framework.Units.UnitType.Mass, actor)}" : string.Empty)}");
        }

        sb.AppendLine($"Will Sell: {WillSell.ToColouredString()}");
        sb.AppendLine($"Sales Markup: {(SalesMarkupMultiplier - 1.0M).ToStringP2Colour(actor)}");
        sb.AppendLine($"Will Buy: {WillBuy.ToColouredString()}");
        sb.AppendLine($"Buy Percentage: {BaseBuyModifier.ToString("P2", actor).ColourValue()}");
        sb.AppendLine($"Minimum Buy Condition: {MinimumConditionToBuy.ToString("P2", actor).ColourValue()}");
        sb.AppendLine($"Maximum Buy Stock: {(MaximumStockLevelsToBuy == 0 ? "Unlimited".ColourValue() : MaximumStockLevelsToBuy.ToString("N0", actor).ColourValue())}");
        sb.AppendLine($"Ignore Market Pricing: {IgnoreMarketPricing.ToColouredString()}");
        sb.AppendLine($"Permit Item Decay When Stocked: {PermitItemDecayOnStockedItems.ToColouredString()}");
		sb.AppendLine(PerishableStock.Describe(FreshnessPolicy, actor));

        sb.AppendLine($"Preferred Display Container: {PreferredDisplayContainer?.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreCanSee) ?? "None".Colour(Telnet.Red)}");

        List<IShopDeal> matchingDeals = Shop.Deals
            .Where(x => x.AppliesToMerchandise(this))
            .OrderBy(x => x.Name)
            .ToList();
        if (matchingDeals.Any())
        {
            sb.AppendLine();
            sb.AppendLine("Deals:");
            foreach (IShopDeal deal in matchingDeals)
            {
                string dealType = deal is ShopDeal shopDeal ? shopDeal.DescribeType(actor) : deal.DealType.DescribeEnum().ColourName();
                string expiry = deal.Expiry.Date is null
                    ? "Never".ColourValue()
                    : deal.Expiry.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short).ColourValue();
                sb.AppendLine(
                    $"\t#{deal.Id.ToString("N0", actor)} {deal.Name.ColourName()} - {dealType}, {ShopDeal.DescribePercentage(deal.PriceAdjustmentPercentage, actor)}, applies to {deal.Applicability.DescribeEnum().ColourName()}, expires {expiry}");
            }
        }

        if (actor.IsAdministrator())
        {
            sb.AppendLine();
            sb.AppendLine($"Load Arguments: {(string.IsNullOrWhiteSpace(LoadArguments) ? "None" : LoadArguments.ColourCommand())}");
            sb.AppendLine($"Auto Reordering: {AutoReordering.ToString(actor).ColourValue()}");
            if (AutoReordering)
            {
                if (AutoReorderPrice < 0.0M)
                {
                    sb.AppendLine(
                        $"Auto Reorder Price: {(-1.0M * AutoReorderPrice).ToString("P2", actor).ColourValue()} of Cost = {Shop.Currency.Describe(EffectivePrice * -1.0M * AutoReorderPrice, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
                }
                else
                {
                    sb.AppendLine(
                        $"Auto Reorder Price: {Shop.Currency.Describe(AutoReorderPrice, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
                }
                sb.AppendLine(
                    $"Minimum Stock Levels: {DescribeReorderTarget(actor).ColourValue()}");
                sb.AppendLine($"Preserve Variables: {PreserveVariablesOnReorder.ToString(actor).ColourValue()}");
            }
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    public IShop Shop { get; private set; }
    public bool AutoReordering { get; private set; }
    public decimal AutoReorderPrice { get; private set; }
    public decimal EffectiveAutoReorderPrice => AutoReorderPrice < 0.0M ? EffectivePrice * -1.0M * AutoReorderPrice : AutoReorderPrice;

    public bool PreserveVariablesOnReorder { get; private set; }
    public string LoadArguments { get; private set; } = string.Empty;
    public int MinimumStockLevels { get; private set; }
    public double MinimumStockLevelsByWeight { get; private set; }
    public bool DefaultMerchandiseForItem { get; private set; }
    private long _itemId;
    public IGameItemProto Item => Gameworld.ItemProtos.Get(_itemId);
    private long? _skinId;
    public IGameItemSkin Skin => _skinId is > 0 ? Gameworld.ItemSkins.Get(_skinId.Value) : null;
    public decimal BasePrice { get; private set; }
    public MerchandiseType MerchandiseType { get; private set; }
    private long? _commodityMaterialId;
    private long? _commodityTagId;
    private readonly CommodityCharacteristicRequirement _commodityCharacteristics = new();
    public ISolid CommodityMaterial => Gameworld.Materials.Get(_commodityMaterialId ?? 0);
    public ITag CommodityTag => Gameworld.Tags.Get(_commodityTagId ?? 0);
    public bool CommodityRequiresNoCharacteristics => _commodityCharacteristics.RequireNoCharacteristics;
    public IReadOnlyDictionary<ICharacteristicDefinition, ICharacteristicValue> CommodityCharacteristicRequirements =>
        _commodityCharacteristics.Requirements
                                 .Where(x => x.Value is not null)
                                 .ToDictionary(x => x.Key, x => x.Value!);
    public double CommodityPricingWeight { get; private set; } = 1.0;
    public string CommodityDescriptor
    {
        get
        {
            if (MerchandiseType != MerchandiseType.Commodity)
            {
                return ListDescription;
            }

            var descriptor = CommodityMaterial?.Name ?? "unknown commodity";
            if (CommodityTag is not null)
            {
                descriptor = $"{descriptor}|{CommodityTag.Name}";
            }

            foreach (var characteristic in _commodityCharacteristics.Requirements
                                                                    .Where(x => x.Value is not null)
                                                                    .OrderBy(x => x.Key.Name)
                                                                    .ThenBy(x => x.Key.Id))
            {
                descriptor = $"{descriptor}|{characteristic.Key.Name}={characteristic.Value!.GetValue}";
            }

            return descriptor;
        }
    }

    public bool WillSell { get; private set; }
    public bool WillBuy { get; private set; }
    public decimal BaseBuyModifier { get; private set; }
    public decimal SalesMarkupMultiplier { get; set; }
    public double MinimumConditionToBuy { get; private set; }
    public int MaximumStockLevelsToBuy { get; private set; }
    public bool IgnoreMarketPricing { get; private set; }
    public bool PermitItemDecayOnStockedItems { get; private set; }
	public MerchandiseFreshnessPolicy FreshnessPolicy { get; private set; }
    public decimal EffectivePrice =>
        (BasePrice == -1
        ? Item.CostInBaseCurrency / Shop.Currency.BaseCurrencyToGlobalBaseCurrencyConversion
        : BasePrice) *
        MarketPriceMultiplier *
        SalesMarkupMultiplier;

    public decimal EffectivePriceForWeight(double weight)
    {
        if (CommodityPricingWeight <= 0.0)
        {
            return EffectivePrice;
        }

        return EffectivePrice * (weight / CommodityPricingWeight).ToAccountingDecimal();
    }

    public decimal MarketPriceMultiplier => Shop.MarketForPricingPurposes?.PriceMultiplierForMerchandise(this) ?? 1.0M;

    public IGameItem PreferredDisplayContainer
    {
        get
        {
            if (_preferredDisplayContainer == null)
            {
                _preferredDisplayContainer = Gameworld.TryGetItem(_preferredDisplayContainerId ?? 0, false);
            }

            return _preferredDisplayContainer;
        }
        private set
        {
            _preferredDisplayContainer = value;
            _preferredDisplayContainerId = value?.Id ?? 0;
        }
    }

    private string _listDescription;
    private long? _preferredDisplayContainerId;
    private IGameItem _preferredDisplayContainer;

    public string ListDescription
    {
        get
        {
            if (!string.IsNullOrEmpty(_listDescription))
            {
                return _listDescription;
            }

            if (MerchandiseType == MerchandiseType.Commodity)
            {
                return CommodityTag is null
                    ? $"{CommodityMaterial?.MaterialDescription ?? "unknown commodity"}"
                    : $"{CommodityMaterial?.MaterialDescription ?? "unknown commodity"} {CommodityTag.Name.ToLowerInvariant().Pluralise()}";
            }

            return Skin?.ShortDescription ?? Item?.ShortDescription ?? Name;
        }
    }

    public bool IsMerchandiseFor(IGameItem item, bool ignoreDefault = false)
    {
        return item.EffectsOfType<ItemOnDisplayInShop>().Any(x => x.Merchandise == this) ||
               (ignoreDefault || DefaultMerchandiseForItem) &&
               (MerchandiseType == MerchandiseType.Commodity
                   ? item.GetItemType<ICommodity>() is { } commodity && IsMerchandiseForCommodity(commodity)
                   : Item.Id == item.Prototype.Id && (_skinId is null || item.Skin == Skin))
            ;
    }

    public bool IsMerchandiseForCommodity(ICommodity commodity)
    {
        return MerchandiseType == MerchandiseType.Commodity &&
               CommodityMaterial is not null &&
               commodity.Material == CommodityMaterial &&
               (CommodityTag is null || commodity.Tag == CommodityTag || commodity.Tag?.IsA(CommodityTag) == true) &&
               _commodityCharacteristics.Matches(commodity);
    }

    public void ShopCurrencyChanged(ICurrency oldCurrency, ICurrency newCurrency)
    {
        BasePrice *= oldCurrency.BaseCurrencyToGlobalBaseCurrencyConversion / newCurrency.BaseCurrencyToGlobalBaseCurrencyConversion;
        BasePrice = Math.Round(BasePrice, 0);
        AutoReorderPrice *= oldCurrency.BaseCurrencyToGlobalBaseCurrencyConversion / newCurrency.BaseCurrencyToGlobalBaseCurrencyConversion;
        AutoReorderPrice = Math.Round(AutoReorderPrice, 0);
        Changed = true;
    }

    public bool CanReprice(decimal multiplier)
    {
        return multiplier > 0.0M &&
               PriceCanReprice(BasePrice, multiplier) &&
               PriceCanReprice(AutoReorderPrice, multiplier);
    }

    private static bool PriceCanReprice(decimal price, decimal multiplier)
    {
        if (price == 0.0M || multiplier <= 1.0M)
        {
            return true;
        }

        return price > 0.0M
            ? price <= decimal.MaxValue / multiplier
            : price >= decimal.MinValue / multiplier;
    }

    public void Reprice(decimal multiplier)
    {
        if (!CanReprice(multiplier))
        {
            return;
        }

        BasePrice *= multiplier;
        BasePrice = Math.Round(BasePrice, 0);
        AutoReorderPrice *= multiplier;
        AutoReorderPrice = Math.Round(AutoReorderPrice, 0);
        Changed = true;
    }

    public bool CanSetBasePrice(decimal amount, out string reason)
    {
        if (amount <= 0.0M)
        {
            reason = "Merchandise prices must be positive.";
            return false;
        }

        reason = string.Empty;
        return true;
    }

    public void SetBasePrice(decimal amount, ICharacter actor)
    {
        if (!CanSetBasePrice(amount, out var reason))
        {
            throw new InvalidOperationException(reason);
        }

        var old = BasePrice;
        BasePrice = amount;
        Changed = true;
        Shop.PriceAdjustmentForMerchandise(this, old, actor);
    }


    public IEnumerable<string> Keywords => ListDescription.Strip_A_An().Split(' ', '-', ',');

    public event EventHandler OnDelete;

    #region IFutureProgVariable Implementation

    public ProgVariableTypes Type => ProgVariableTypes.Merchandise;
    public object GetObject => this;

    public IProgVariable GetProperty(string property)
    {
        switch (property.ToLowerInvariant())
        {
            case "name":
                return new TextVariable(Name);
            case "id":
                return new NumberVariable(Id);
            case "price":
                return new NumberVariable(EffectivePrice);
            case "description":
                return new TextVariable(ListDescription);
            case "shop":
                return Shop;
            case "willbuy":
                return new BooleanVariable(WillBuy);
            case "willsell":
                return new BooleanVariable(WillSell);
            case "mincond":
                return new NumberVariable(MinimumConditionToBuy);
            case "markdown":
                return new NumberVariable(BaseBuyModifier);
            case "markup":
                return new NumberVariable(SalesMarkupMultiplier);
        }

        throw new ApplicationException("Unknown property in Merchandise.GetProperty");
    }

    private static IReadOnlyDictionary<string, ProgVariableTypes> DotReferenceHandler()
    {
        return new Dictionary<string, ProgVariableTypes>(StringComparer.InvariantCultureIgnoreCase)
        {
            { "name", ProgVariableTypes.Text },
            { "id", ProgVariableTypes.Number },
            { "price", ProgVariableTypes.Number },
            { "description", ProgVariableTypes.Text },
            { "shop", ProgVariableTypes.Shop },
            { "willbuy", ProgVariableTypes.Boolean},
            { "willsell", ProgVariableTypes.Boolean},
            { "mincond", ProgVariableTypes.Number},
            { "markdown", ProgVariableTypes.Number},
            { "markup", ProgVariableTypes.Number},
        };
    }

    private static IReadOnlyDictionary<string, string> DotReferenceHelp()
    {
        return new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
        {
            { "name", "The name of the merchandise record" },
            { "id", "The ID of the merchandise record" },
            { "price", "The price that the merchandise is selling for" },
            { "description", "The description of the merchandise on the LIST command" },
            { "shop", "The shop the merchandise is being sold in" },
            { "willbuy", "Whether the merchandise will be bought"},
            { "willsell", "Whether the merchandise will be sold"},
            { "mincond", "The minimum condition (0.0 to 1.0) the item must be in to be bought"},
            { "markdown", "The markdown percentage on sale price for buying"},
            { "markup", "The markup percentage on sale price for selling"},
        };
    }

    public static void RegisterFutureProgCompiler()
    {
        ProgVariable.RegisterDotReferenceCompileInfo(ProgVariableTypes.Merchandise, DotReferenceHandler(),
            DotReferenceHelp());
    }

    #endregion
}
