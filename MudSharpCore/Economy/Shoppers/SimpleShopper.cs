using MudSharp.Economy.Currency;
using MudSharp.GameItems;

namespace MudSharp.Economy.Shoppers;

internal class SimpleShopper : ShopperBase
{
    public static void RegisterLoaders()
    {
        RegisterLoader(
            "simple",
            (game, dbitem) => new SimpleShopper(dbitem, game),
            (game, name, ez) => new SimpleShopper(game, name, ez),
            new SimpleShopper().HelpText,
            "A simple shopper that just spends money with custom logic"
            );
    }

    protected SimpleShopper(Models.Shopper dbitem, IFuturemud gameworld) : base(dbitem, gameworld)
    {
    }

    protected SimpleShopper(SimpleShopper rhs, string name) : base(rhs, name)
    {
        FinishClone(rhs);
    }

    protected SimpleShopper(IFuturemud gameworld, string name, IEconomicZone ez) : base(gameworld, name, ez)
    {
        BudgetPerShop = 0.0M;
        ItemBuyWeightProg = Gameworld.AlwaysOneProg;
        WillBuyItemProg = Gameworld.AlwaysTrueProg;
        WillShopAtShopProg = Gameworld.AlwaysTrueProg;
        ShopSelectionWeightProg = Gameworld.AlwaysOneProg;
        SkipEmptyShops = true;
        DoDatabaseInsert("simple");
    }

    protected SimpleShopper()
    {
    }

    /// <inheritdoc />
    public override IShopper Clone(string name)
    {
        return new SimpleShopper(this, name);
    }

    public decimal BudgetPerShop { get; private set; }
    public IFutureProg WillShopAtShopProg { get; private set; }
    public IFutureProg ShopSelectionWeightProg { get; private set; }
    public IFutureProg WillBuyItemProg { get; private set; }
    public IFutureProg ItemBuyWeightProg { get; private set; }
    public bool SkipEmptyShops { get; private set; }

    #region Overrides of ShopperBase

    /// <inheritdoc />
    protected override XElement SaveDefinition()
    {
        return new XElement("Shopper",
            new XElement("BudgetPerShop", BudgetPerShop),
            new XElement("WillShopAtShopProg", WillShopAtShopProg.Id),
            new XElement("ShopSelectionWeightProg", ShopSelectionWeightProg.Id),
            new XElement("WillBuyItemProg", WillBuyItemProg.Id),
            new XElement("ItemBuyWeightProg", ItemBuyWeightProg.Id),
            new XElement("SkipEmptyShops", SkipEmptyShops)
        );
    }

    /// <inheritdoc />
    protected override void LoadFromDefinition(XElement root)
    {
        BudgetPerShop = decimal.Parse(root.Element("BudgetPerShop").Value);
        WillShopAtShopProg = Gameworld.FutureProgs.Get(long.Parse(root.Element("WillShopAtShopProg").Value));
        WillBuyItemProg = Gameworld.FutureProgs.Get(long.Parse(root.Element("WillBuyItemProg").Value));
        ItemBuyWeightProg = Gameworld.FutureProgs.Get(long.Parse(root.Element("ItemBuyWeightProg").Value));
        ShopSelectionWeightProg = Gameworld.FutureProgs.Get(long.Parse(root.Element("ShopSelectionWeightProg").Value));
        SkipEmptyShops = bool.Parse(root.Element("SkipEmptyShops")?.Value ?? "true");
    }

    /// <inheritdoc />
    protected override string SubtypeHelpText => @"	#3budget <amount>#0 - how much the shopper will spend per trip
	#3shop <prog>#0 - sets the prog that controls whether a shop is selected
	#3shopweight <prog>#0 - sets the prog that determines the priority weight of a shop
	#3item <prog>#0 - sets the Boolean item eligibility prog, taking Item and optionally Merchandise and Number (price)
	#3itemweight <prog>#0 - sets the numeric item selection weight prog with the same parameters
	#3skipempty#0 - skips empty shops when selecting";

    /// <inheritdoc />
    public override bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "budget":
                return BuildingCommandBudget(actor, command);
            case "shop":
            case "shopprog":
                return BuildingCommandShopProg(actor, command);
            case "shopweight":
            case "shopweightprog":
                return BuildingCommandShopWeightProg(actor, command);
            case "item":
            case "itemprog":
                return BuildingCommandItemProg(actor, command);
            case "itemweight":
            case "itemweightprog":
                return BuildingCommandItemWeightProg(actor, command);
            case "skipempty":
                return BuildingCommandSkipEmpty(actor);
        }
        return base.BuildingCommand(actor, command.GetUndo());
    }

    private bool BuildingCommandSkipEmpty(ICharacter actor)
    {
        SkipEmptyShops = !SkipEmptyShops;
        Changed = true;
        actor.OutputHandler.Send($"This shopper will {SkipEmptyShops.NowNoLonger()} skip empty shops when deciding where to spend their money.");
        return true;
    }

    private bool BuildingCommandItemWeightProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What prog should be used to determine the priority weight of an item?");
            return false;
        }

        IFutureProg prog = new ProgLookupFromBuilderInput(actor, command.SafeRemainingArgument, ProgVariableTypes.Number,
            [
                [ProgVariableTypes.Item],
                [ProgVariableTypes.Item, ProgVariableTypes.Merchandise],
                [ProgVariableTypes.Item, ProgVariableTypes.Merchandise, ProgVariableTypes.Number]
            ]
        ).LookupProg();
        if (prog is null)
        {
            return false;
        }

        ItemBuyWeightProg = prog;
        Changed = true;
        actor.OutputHandler.Send($"The {prog.MXPClickableFunctionName()} will now be used to determine the priority weight of an item.");
        return true;
    }

    private bool BuildingCommandItemProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What prog should be used to determine whether this shopper will buy an item?");
            return false;
        }

        IFutureProg prog = new ProgLookupFromBuilderInput(actor, command.SafeRemainingArgument, ProgVariableTypes.Boolean,
            [
                [ProgVariableTypes.Item],
                [ProgVariableTypes.Item, ProgVariableTypes.Merchandise],
                [ProgVariableTypes.Item, ProgVariableTypes.Merchandise, ProgVariableTypes.Number]
            ]
            ).LookupProg();
        if (prog is null)
        {
            return false;
        }

        WillBuyItemProg = prog;
        Changed = true;
        actor.OutputHandler.Send($"The {prog.MXPClickableFunctionName()} will now be used to determine if this shopper buys an item.");
        return true;
    }

    private bool BuildingCommandShopWeightProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What prog should be used to determine the priority weighting of a particular shop?");
            return false;
        }

        IFutureProg prog = new ProgLookupFromBuilderInput(actor, command.SafeRemainingArgument, ProgVariableTypes.Number, [ProgVariableTypes.Shop]).LookupProg();
        if (prog is null)
        {
            return false;
        }

        ShopSelectionWeightProg = prog;
        Changed = true;
        actor.OutputHandler.Send($"The {prog.MXPClickableFunctionName()} will now be used to determine the priority weighting of a shop.");
        return true;
    }

    private bool BuildingCommandShopProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What prog should be used to determine whether this shopper will patronise a particular shop?");
            return false;
        }

        IFutureProg prog = new ProgLookupFromBuilderInput(actor, command.SafeRemainingArgument, ProgVariableTypes.Boolean, [ProgVariableTypes.Shop]).LookupProg();
        if (prog is null)
        {
            return false;
        }

        WillShopAtShopProg = prog;
        Changed = true;
        actor.OutputHandler.Send($"The {prog.MXPClickableFunctionName()} will now be used to determine if this shopper patronises a shop.");
        return true;
    }

    private bool BuildingCommandBudget(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What should be the budget per shop for this shopper?");
            return false;
        }

        if (!EconomicZone.Currency.TryGetBaseCurrency(command.SafeRemainingArgument, out decimal value) || value < 0.0M)
        {
            actor.OutputHandler.Send($"The text {command.SafeRemainingArgument.ColourCommand()} is not a valid amount of {EconomicZone.Currency.Name.ColourValue()}.");
            return false;
        }

        BudgetPerShop = value;
        Changed = true;
        actor.OutputHandler.Send($"This shopper will now spend up to {EconomicZone.Currency.Describe(value, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} per shopping trip.");
        return true;
    }

    /// <inheritdoc />
    protected override string ShowSubtype(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Budget Per Shop: {EconomicZone.Currency.Describe(BudgetPerShop, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
        sb.AppendLine($"Will Shop At Shop: {WillShopAtShopProg?.MXPClickableFunctionName() ?? "None".ColourError()}");
        sb.AppendLine($"Shop Selection Weight: {ShopSelectionWeightProg?.MXPClickableFunctionName() ?? "None".ColourError()}");
        sb.AppendLine($"Will Buy Item: {WillBuyItemProg?.MXPClickableFunctionName() ?? "None".ColourError()}");
        sb.AppendLine($"Item Buy Weight: {ItemBuyWeightProg?.MXPClickableFunctionName() ?? "None".ColourError()}");
        sb.AppendLine($"Skip Empty Shops: {SkipEmptyShops.ToColouredString()}");
        return sb.ToString();
    }

    protected override string PerformVisit()
    {
        if (WillShopAtShopProg is null || ShopSelectionWeightProg is null || WillBuyItemProg is null || ItemBuyWeightProg is null)
        {
            DoLogEntry("noshop", "One or more of the required progs (WillShopAtShopProg, ShopSelectionWeightProg, WillBuyItemProg, ItemBuyWeightProg) are not set. Skipped shopping.");
            return "Skipped shopping because one or more required progs are missing.";
        }

        IShop shop = Gameworld.Shops
                            .Where(x => x.EconomicZone == EconomicZone)
                            .Where(x => x.IsReadyToDoBusiness && x.IsTrading)
                            .Where(x => WillShopAtShopProg.ExecuteBool(x))
                            .Where(x => !SkipEmptyShops || x.AllMerchandiseForVirtualShoppers.Any())
                            .GetWeightedRandom(x => ShopSelectionWeightProg.ExecuteDouble(1.0, x));
        if (shop is null)
        {
            DoLogEntry("noshop", "Couldn't find a valid shop to shop at. Skipped shopping.");
            return "No eligible shop was open for business.";
        }

        // Previously the editor accepted Shop as the first parameter. Honour saved progs with that signature.
        bool eligibilityUsesShop = WillBuyItemProg.Parameters?.FirstOrDefault() == ProgVariableTypes.Shop;
        bool weightUsesShop = ItemBuyWeightProg.Parameters?.FirstOrDefault() == ProgVariableTypes.Shop;
        List<(IGameItem Item, IMerchandise Merchandise, decimal Price)> allItems = shop
                       .AllMerchandiseForVirtualShoppers
                       .Where(x => WillBuyItemProg.ExecuteBool(eligibilityUsesShop ? shop : (object)x.Item, x.Merchandise, x.Price))
                       .ToList();
        decimal budget = BudgetPerShop;
        long purchased = 0;

        DoLogEntry("shop", $"Selected the shop {shop.Name} with a budget of {EconomicZone.Currency.Describe(budget, CurrencyDescriptionPatternType.ShortDecimal)} and {allItems.Count:N0} valid {"item".Pluralise(allItems.Count != 1)}");
        while (budget > 0.0M)
        {
            // Update items remaining under budget
            allItems = allItems
                       .Where(x => x.Price <= budget)
                       .ToList();

            // Select a random item
            (IGameItem Item, IMerchandise Merchandise, decimal Price) item = allItems
                .GetWeightedRandom(x => ItemBuyWeightProg.ExecuteDouble(1.0, weightUsesShop ? shop : (object)x.Item, x.Merchandise, x.Price));
            if (item.Item is null)
            {
                break;
            }

            // Work out how many to buy
            int quantity = 1;
            if (item.Merchandise.MerchandiseType != MerchandiseType.Commodity && item.Item.Quantity > 1)
            {
                int maxQuantity = item.Price <= 0M || item.Price <= budget / item.Item.Quantity
                    ? item.Item.Quantity
                    : (int)decimal.Floor(budget / item.Price);
                if (maxQuantity > 1)
                {
                    quantity = RandomUtilities.Random(1, maxQuantity);
                }
            }

            // Rounding and volume deals apply to the whole order. Charge the actual
            // settlement and only describe a purchase after the shop accepts it.
            allItems.RemoveAll(x => x.Item == item.Item);
            var description = item.Item.HowSeen(null, colour: false, flags: PerceiveIgnoreFlags.IgnoreCanSee);
            if (!shop.TryBuyVirtualShopper(item.Merchandise, item.Item, quantity, budget, 0, this, out var paid))
            {
                DoLogEntry("skipped", $"Could not buy {quantity:N0}x {description} within the remaining budget.");
                continue;
            }

            DoLogEntry("buy", $"Bought {quantity:N0}x {description} for {EconomicZone.Currency.Describe(paid, CurrencyDescriptionPatternType.ShortDecimal)}");
            purchased += quantity;
            budget -= paid;
        }
        DoLogEntry("finish", "Finished shopping (ran out of budget or valid items)");
        return $"Bought {purchased:N0} {"item".Pluralise(purchased != 1)} at {shop.Name} for {EconomicZone.Currency.Describe(BudgetPerShop - budget, CurrencyDescriptionPatternType.ShortDecimal)}.";
    }

    /// <inheritdoc />
    public override string ShopperType => "simple";

    #endregion
}
