using JetBrains.Annotations;
using MudSharp.Character.Name;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy.Appraisal;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Payment;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.Framework.Save;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;
using MudSharp.PerceptionEngine.Lists;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;
using System.Diagnostics;
using System.Numerics;
using System.Security.Cryptography;

namespace MudSharp.Economy.Shops;

public abstract partial class Shop : SaveableItem, IShop
{
    public static void DoAutopayShopTaxes(IFuturemud gameworld)
    {
        foreach (var zone in gameworld.EconomicZones.OfType<EconomicZone>())
        {
            zone.CheckReturnDeadlines();
        }
        foreach (IShop shop in gameworld.Shops)
        {
            if (!shop.AutoPayTaxes)
            {
                continue;
            }

            decimal owed = shop.EconomicZone.OutstandingTaxesForShop(shop);
            if (owed <= 0.0M)
            {
                continue;
            }

            decimal available = shop.AvailableCashFromAllSources();
            decimal amountToPay = Math.Min(available, owed);
            if (amountToPay <= 0.0M)
            {
                continue;
            }

            shop.TakeCashFromAllSources(amountToPay, "Automatically paying taxes");
            shop.EconomicZone.PayTaxesForShop(shop, amountToPay);
        }
    }

	private bool HadPriceGoalsAtStartup { get; init; }
	internal bool HadUnfinishedTasksAtStartup { get; private init; }

	public static IShop LoadShop(Models.Shop shop, IFuturemud gameworld, bool hasUnfinishedTasks = false,
		bool hasPriceGoals = false)
	{
		return shop.ShopType switch
		{
			"Permanent" => new PermanentShop(shop, gameworld) { HadUnfinishedTasksAtStartup = hasUnfinishedTasks, HadPriceGoalsAtStartup = hasPriceGoals },
			"Restaurant" => new Restaurant(shop, gameworld) { HadUnfinishedTasksAtStartup = hasUnfinishedTasks, HadPriceGoalsAtStartup = hasPriceGoals },
			"Transient" => new TransientShop(shop, gameworld) { HadPriceGoalsAtStartup = hasPriceGoals },
			_ => throw new ApplicationException($"Invalid shop type {shop.ShopType} for shop {shop.Id} ({shop.Name})")
		};
	}

    protected Shop(IEconomicZone zone, IRoom originalShopFront, string name, string type)
    {
        Gameworld = zone.Gameworld;
        Currency = zone.Currency;
        _name = name;
        EconomicZone = zone;
        IsTrading = true;
        AutoPayTaxes = true;
        using (new FMDB())
        {
            Models.Shop dbitem = new();
            FMDB.Context.Shops.Add(dbitem);
            dbitem.Name = name;
            dbitem.CurrencyId = Currency.Id;
            dbitem.EconomicZoneId = zone.Id;
            dbitem.IsTrading = true;
            dbitem.ShopType = type;
            dbitem.AutopayTaxes = true;
            dbitem.EmployeeRecords = "<Employees/>";
            if (originalShopFront is not null)
            {
                dbitem.ShopsStoreroomRooms.Add(new ShopsStoreroomRoom { Shop = dbitem, RoomId = originalShopFront.Id });
            }
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    protected Shop(Models.Shop shop, IFuturemud gameworld)
    {
		Haggling = HaggleSettings.Load(shop.HagglingConfiguration);
        Gameworld = gameworld;
        _id = shop.Id;
        _name = shop.Name;
        _economicZone = gameworld.EconomicZones.Get(shop.EconomicZoneId);
        _cashBalance = shop.CashBalance;
        _expectedCashBalance = shop.ExpectedCashBalance;
        MinimumFloatToBuyItems = shop.MinimumFloatToBuyItems;
        IsTrading = shop.IsTrading;
        _currency = gameworld.Currencies.Get(shop.CurrencyId);
        // Shops load before markets. Keep the saved identity even if a shop saves during startup.
        _marketId = shop.MarketId;
        AutoPayTaxes = shop.AutopayTaxes;
        _canShopProg = gameworld.FutureProgs.Get(shop.CanShopProgId ?? 0);
        _whyCannotShopProg = gameworld.FutureProgs.Get(shop.WhyCannotShopProgId ?? 0);

        _bankAccountId = shop.BankAccountId;
        foreach (Models.Merchandise item in shop.Merchandises)
        {
            _merchandises.Add(new Merchandise(item, this, gameworld));
        }

        foreach (Models.ShopDeal item in shop.ShopDeals)
        {
            _deals.Add(new ShopDeal(item, this, gameworld));
        }

        foreach (ShopTransactionRecord item in shop.ShopTransactionRecords)
        {
            _transactionRecords.Add(new TransactionRecord(item, this, Gameworld));
        }

        XElement employees = XElement.Parse(shop.EmployeeRecords);
        foreach (XElement item in employees.Elements())
        {
            _employeeRecords.Add(new EmployeeRecord(item, gameworld));
        }

        foreach (Models.LineOfCreditAccount item in shop.LineOfCreditAccounts)
        {
            _lineOfCreditAccounts.Add(new LineOfCreditAccount(item, this, Gameworld));
        }
    }

    protected virtual void InitialiseShop()
    {
    }

    public virtual void PostLoadInitialisation()
    {
        // Saved goods are already on the ledger. Establish the opening count before the first stocktake.
        foreach (var merchandise in Merchandises)
        {
            RefreshStockIndex(merchandise);
        }
    }

    private IEconomicZone _economicZone;
    private ICurrency _currency;
    private IFutureProg _canShopProg;
    private IFutureProg _whyCannotShopProg;
    private long? _bankAccountId;
    private IBankAccount _bankAccount;
    private decimal _cashBalance;
    private decimal _expectedCashBalance;

    protected abstract void Save(Models.Shop dbitem);

    public sealed override void Save()
    {
        Models.Shop dbitem = FMDB.Context.Shops.Find(Id);
        dbitem.Name = _name;
        dbitem.CashBalance = _cashBalance;
        dbitem.ExpectedCashBalance = _expectedCashBalance;
        dbitem.BankAccountId = _bankAccountId;
        dbitem.CurrencyId = Currency.Id;
        dbitem.EconomicZoneId = EconomicZone.Id;
        dbitem.IsTrading = IsTrading;
        dbitem.CanShopProgId = CanShopProg?.Id;
        dbitem.WhyCannotShopProgId = WhyCannotShopProg?.Id;
        dbitem.MinimumFloatToBuyItems = MinimumFloatToBuyItems;
        dbitem.MarketId = _marketId;
        dbitem.AutopayTaxes = AutoPayTaxes;
		dbitem.HagglingConfiguration = Haggling.Save().ToString();
        dbitem.EmployeeRecords = new XElement("Employees",
            from employee in EmployeeRecords
            select employee.SaveToXml()
        ).ToString();
        Save(dbitem);
        Changed = false;
    }

    public override string FrameworkItemType => "Shop";

    public IEconomicZone EconomicZone
    {
        get => _economicZone;
        set
        {
            IEconomicZone old = _economicZone;
            Changed = true;
            if (old is not null && old != value)
            {
                decimal owed = old.OutstandingTaxesForShop(this);
                if (owed > 0.0M)
                {
                    decimal available = AvailableCashFromAllSources();
                    decimal amountToPay = Math.Min(available, owed);
                    if (amountToPay > 0.0M)
                    {
                        TakeCashFromAllSources(amountToPay, "Paying taxes due to change of economic zone");
                        old.PayTaxesForShop(this, amountToPay);
                    }

                    if (amountToPay < owed)
                    {
                        old.ForgiveTaxesForShop(this, owed - amountToPay);
                    }
                }
            }

            _economicZone = value;
            if (old is not null && value is not null && old != value)
            {
                MarketForPricingPurposes = null;
                if (old.Currency != value.Currency)
                {
                    CashBalance *= old.Currency.BaseCurrencyToGlobalBaseCurrencyConversion / value.Currency.BaseCurrencyToGlobalBaseCurrencyConversion;
                    ExpectedCashBalance *= old.Currency.BaseCurrencyToGlobalBaseCurrencyConversion / value.Currency.BaseCurrencyToGlobalBaseCurrencyConversion;
                    MinimumFloatToBuyItems *= old.Currency.BaseCurrencyToGlobalBaseCurrencyConversion / value.Currency.BaseCurrencyToGlobalBaseCurrencyConversion;
                    foreach (IMerchandise merch in Merchandises)
                    {
                        merch.ShopCurrencyChanged(old.Currency, value.Currency);
                    }
                }
            }
        }
    }

    public ICurrency Currency
    {
        get => _currency;
        set
        {
            _currency = value;
            Changed = true;
        }
    }

    private readonly List<ITransactionRecord> _transactionRecords = new();
    public IEnumerable<ITransactionRecord> TransactionRecords => _transactionRecords;

	internal void ApplyStatementRetention(IReadOnlyCollection<long> transactionIds)
	{
		if (transactionIds.Count == 0)
		{
			return;
		}

		var ids = transactionIds.ToHashSet();
		_transactionRecords.RemoveAll(x => ids.Contains(x.Id));
	}

    private long? _marketId;
    public IMarket MarketForPricingPurposes
    {
        get => _marketId is { } id ? Gameworld.Markets.Get(id) : null;
        private set => _marketId = value?.Id;
    }

    public decimal CashBalance
    {
        get => _cashBalance;
        set
        {
            _cashBalance = value;
            Changed = true;
        }
    }

    public decimal ExpectedCashBalance
    {
        get => _expectedCashBalance;
        set
        {
            _expectedCashBalance = value;
            Changed = true;
        }
    }

    public decimal MinimumFloatToBuyItems { get; set; }

    public bool AutoPayTaxes { get; private set; }

    public IBankAccount BankAccount
    {
        get
        {
            if (_bankAccount is null && _bankAccountId is not null)
            {
                _bankAccount = Gameworld.BankAccounts.Get(_bankAccountId.Value);
            }

            return _bankAccount;
        }
        set
        {
            _bankAccount = value;
            _bankAccountId = value?.Id;
            Changed = true;
        }
    }


    protected readonly CollectionDictionary<IMerchandise, long> _stockedMerchandise = new();
    protected readonly Counter<IMerchandise> _stockedMerchandiseCounts = new();

    public bool IsTrading { get; protected set; }
    public void ToggleIsTrading()
    {
        IsTrading = !IsTrading;
        Changed = true;
    }

    public abstract bool IsReadyToDoBusiness { get; }

    private readonly List<IEmployeeRecord> _employeeRecords = new();
    public IEnumerable<IEmployeeRecord> EmployeeRecords => _employeeRecords;
    public abstract IEnumerable<IRoom> CurrentLocations { get; }
    public bool IsEmployee(ICharacter actor)
    {
        return this.HasActiveEmploymentContract(actor);
    }

    public bool IsManager(ICharacter actor)
    {
        return this.HasManagerEmploymentAccess(actor);
    }

    public bool IsProprietor(ICharacter actor)
    {
        return this.HasProprietorEmploymentAccess(actor);
    }

    public void SetManager(ICharacter actor, bool isManager)
    {
        var actorIdentityId = CharacterInstanceIdentityComparer.IdentityId(actor);
        _employeeRecords.First(x => x.EmployeeCharacterId == actorIdentityId).IsManager = isManager;
        Changed = true;
    }

    public void SetProprietor(ICharacter actor, bool isProprietor)
    {
        var actorIdentityId = CharacterInstanceIdentityComparer.IdentityId(actor);
        _employeeRecords.First(x => x.EmployeeCharacterId == actorIdentityId).IsProprietor = isProprietor;
        Changed = true;
    }

    public void ClearEmployees()
    {
        _employeeRecords.Clear();
        Changed = true;
    }

    public bool IsClockedIn(ICharacter actor)
    {
        return IsEmployee(actor);
    }

    public IEnumerable<ICharacter> EmployeesOnDuty =>
        Gameworld.Actors.Where(IsEmployee);

    protected readonly List<IMerchandise> _merchandises = new();
    public IEnumerable<IMerchandise> Merchandises => _merchandises;

    public IFutureProg CanShopProg
    {
        get => _canShopProg;
        set
        {
            _canShopProg = value;
            Changed = true;
        }
    }

    public IFutureProg WhyCannotShopProg
    {
        get => _whyCannotShopProg;
        set
        {
            _whyCannotShopProg = value;
            Changed = true;
        }
    }

    public void AddEmployee(ICharacter actor)
    {
        var identityId = CharacterInstanceIdentityComparer.IdentityId(actor);
        if (_employeeRecords.Any(x => x.EmployeeCharacterId == identityId))
        {
            return;
        }

        _employeeRecords.Add(new EmployeeRecord(actor));
        Changed = true;
    }

    public void RemoveEmployee(IEmployeeRecord employee)
    {
        _employeeRecords.Remove(employee);
        Changed = true;
    }

    public void RemoveEmployee(ICharacter actor)
    {
        var actorIdentityId = CharacterInstanceIdentityComparer.IdentityId(actor);
        IEmployeeRecord record = _employeeRecords.FirstOrDefault(x => x.EmployeeCharacterId == actorIdentityId);
        if (record != null)
        {
            RemoveEmployee(record);
        }
    }

    public void EmployeeClockIn(ICharacter actor)
    {
        var actorIdentityId = CharacterInstanceIdentityComparer.IdentityId(actor);
        _employeeRecords.First(x => x.EmployeeCharacterId == actorIdentityId).ClockedIn = true;
        Changed = true;
    }

    public void EmployeeClockOut(ICharacter actor)
    {
        var actorIdentityId = CharacterInstanceIdentityComparer.IdentityId(actor);
        _employeeRecords.First(x => x.EmployeeCharacterId == actorIdentityId).ClockedIn = false;
        Changed = true;
    }

    public void AddMerchandise(IMerchandise merchandise)
    {
        _merchandises.Add(merchandise);
        Changed = true;
    }

    public void RemoveMerchandise(IMerchandise merchandise)
    {
        _merchandises.Remove(merchandise);
        _stockedMerchandise.Remove(merchandise);
        _stockedMerchandiseCounts.Remove(merchandise);
        merchandise.Delete();
        foreach (ITransactionRecord record in TransactionRecords)
        {
            if (record.Merchandise == merchandise)
            {
                record.Merchandise = null;
            }
        }
        Changed = true;
    }

    public void AddTransaction(ITransactionRecord record) => AddTransaction(record, null, false);

    private void AddTransaction(ITransactionRecord record, IShopper shopper, bool virtualSale)
    {
        _transactionRecords.Add(record);
        Changed = true;
		// The shop transaction receives its database ID at the next save. Give its two journal
		// components a shared lookup key without forcing the entire save queue to flush here.
		long? checkout = virtualSale ? Random.Shared.NextInt64(1, long.MaxValue) : null;
		var funding = virtualSale ? EconomicVolumeClassification.Source : EconomicVolumeClassification.None;
		var payerType = virtualSale ? "Shopper" : "Character";
		var analytics = record.TransactionType switch
		{
			ShopTransactionType.Sale => new EconomicActivityEvent(EconomicActivityType.RetailSale,
				EconomicVolumeClassification.Exchange | funding, record.Currency.Id, record.NetValue,
				EconomicZone.Id, shopper?.Id ?? record.ThirdPartyId, payerType, Id, FrameworkItemType,
				checkout ?? record.Merchandise?.Id, virtualSale ? "ShopCheckout" : "Merchandise", Name),
			ShopTransactionType.Purchase => new EconomicActivityEvent(EconomicActivityType.RetailPurchase,
				EconomicVolumeClassification.Exchange, record.Currency.Id, record.NetValue,
				EconomicZone.Id, Id, FrameworkItemType, record.ThirdPartyId, "Character",
				record.Merchandise?.Id, "Merchandise", Name),
			ShopTransactionType.Refund => new EconomicActivityEvent(EconomicActivityType.Refund,
				EconomicVolumeClassification.GeneralTransfer | EconomicVolumeClassification.Refund,
				record.Currency.Id, record.NetValue + record.Tax, EconomicZone.Id, Id, FrameworkItemType,
				record.ThirdPartyId, "Character", record.Merchandise?.Id, "Merchandise", Name),
			ShopTransactionType.TaxPayment => new EconomicActivityEvent(EconomicActivityType.Tax,
				EconomicVolumeClassification.GeneralTransfer, record.Currency.Id, record.PretaxValue,
				EconomicZone.Id, Id, FrameworkItemType, EconomicZone.Id, EconomicZone.FrameworkItemType,
				Id, FrameworkItemType, Name),
			_ => null
		};
		if (analytics is not null)
		{
			Gameworld.EconomyAnalytics?.RecordActivity(analytics);
			if (record.TransactionType == ShopTransactionType.Sale && record.Tax != 0.0M)
			{
				Gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
					EconomicActivityType.Tax, EconomicVolumeClassification.GeneralTransfer | funding,
					record.Currency.Id, record.Tax, EconomicZone.Id, shopper?.Id ?? record.ThirdPartyId, payerType,
					Id, FrameworkItemType, checkout ?? Id, virtualSale ? "ShopCheckout" : FrameworkItemType, $"Sales tax collected by {Name}"));
			}
		}
    }

    public void AddToStock(ICharacter actor, IGameItem item, IMerchandise merch)
    {
		if (ReservedStock(item))
		{
			actor?.OutputHandler.Send("Goods held in custody cannot be added to stock.");
			return;
		}

		if (PlayingCardCustody.ContainsReservation(item))
		{
			actor?.OutputHandler.Send("Finish playing with those cards before adding this to stock.");
			return;
		}

        if (EmploymentEquipmentRegister.ContainsRegistered(item))
        {
            actor?.OutputHandler.Send("Release the registered equipment before adding it to stock.");
            return;
        }

		SpellOwnedItemValuePolicy.RequireOrdinaryValue(item, "stocking for sale");
        item.SetOwner(this);
        item.AddEffect(new ItemOnDisplayInShop(item, this, merch));
        actor?.OutputHandler.Send(
            $"You add {item.HowSeen(actor)} to the {(merch.WillSell ? "for-sale inventory" : "internal stock")} of {Name.TitleCase().ColourName()}.");
        var stockValue = merch.MerchandiseType == MerchandiseType.Commodity && item.GetItemType<ICommodity>() is { } commodity
            ? merch.EffectivePriceForWeight(commodity.Weight)
            : merch.EffectivePrice * item.Quantity;
        stockValue = Lending.LoanService.RetainedStockCost(this, item) ?? stockValue;
        AddTransaction(new TransactionRecord(ShopTransactionType.Stock, Currency, this,
            EconomicZone.ZoneForTimePurposes.DateTime(), actor,
            stockValue * -1, 0.0M, merch));
        _stockedMerchandise.Add(merch, item.Id);
        _stockedMerchandiseCounts.Add(merch, item.Quantity);
    }

    public void RegisterStockItemSplit(IGameItem source, IGameItem split)
    {
        var merchandise = _stockedMerchandise.FirstOrDefault(x => x.Value.Contains(source.Id)).Key;
        if (merchandise is null || _stockedMerchandise[merchandise].Contains(split.Id))
        {
            return;
        }

        _stockedMerchandise.Add(merchandise, split.Id);
        // Stack quantities are conserved; splitting a commodity creates an additional pile.
        if (source.GetItemType<ICommodity>() is not null)
        {
            _stockedMerchandiseCounts.Add(merchandise, split.Quantity);
        }
    }

    public void RegisterStockItemMerge(IGameItem target, IGameItem absorbed)
    {
        if (ReferenceEquals(target, absorbed))
        {
            return;
        }

        var merchandise = _stockedMerchandise
            .FirstOrDefault(x => x.Value.Contains(target.Id) && x.Value.Contains(absorbed.Id)).Key;
        if (merchandise is null)
        {
            return;
        }

        _stockedMerchandise.Remove(merchandise, absorbed.Id);
        // Stack units remain in the surviving stack; other mergeable types lose one physical pile.
        if (absorbed.GetItemType<IStackable>() is null)
        {
            _stockedMerchandiseCounts.Add(merchandise, -absorbed.Quantity);
        }
    }

    public void DisposeFromStock(ICharacter actor, IGameItem item)
    {
        actor?.OutputHandler.Send(
            $"You remove {item.HowSeen(actor)} from the inventory of {Name.TitleCase().ColourName()}.");
        RemoveFromStockInternal(actor, item, ShopTransactionType.StockRemoval);
    }

    public void LoseFromStock(ICharacter actor, IGameItem item)
    {
        RemoveFromStockInternal(actor, item, ShopTransactionType.StockLoss);
    }

    private IMerchandise MerchandiseForStockItem(IGameItem item)
    {
        IMerchandise stockedMerchandise = _stockedMerchandise.FirstOrDefault(x => x.Value.Contains(item.Id)).Key;
        if (stockedMerchandise is not null)
        {
            return stockedMerchandise;
        }

        return item.EffectsOfType<ItemOnDisplayInShop>().FirstOrDefault(x => x.Shop == this)?.Merchandise ??
               _merchandises.FirstOrDefault(x => x.IsMerchandiseFor(item)) ??
               _merchandises.FirstOrDefault(x => x.IsMerchandiseFor(item, true));
    }

    private void RemoveFromStockInternal(ICharacter actor, IGameItem item, ShopTransactionType transactionType)
    {
        IMerchandise merch = MerchandiseForStockItem(item);
        item.RemoveAllEffects<ItemOnDisplayInShop>(fireRemovalAction: true);
        decimal value = merch?.MerchandiseType == MerchandiseType.Commodity && item.GetItemType<ICommodity>() is { } commodity
            ? merch.EffectivePriceForWeight(commodity.Weight)
            : (merch?.EffectivePrice ?? 0.0M) * item.Quantity;
        value = Lending.LoanService.RetainedStockCost(this, item) ?? value;
        AddTransaction(new TransactionRecord(transactionType, Currency, this,
            EconomicZone.ZoneForTimePurposes.DateTime(), actor, value, 0.0M, merch));
        if (merch is null)
        {
            return;
        }

        var wasIndexed = _stockedMerchandise[merch].Contains(item.Id);
        _stockedMerchandise.Remove(merch, item.Id);
        // Legacy or externally created splits may carry the display marker without an index entry.
        // Removing such a commodity must not decrement its remaining source's pile count.
        if (wasIndexed || item.GetItemType<ICommodity>() is null)
        {
            _stockedMerchandiseCounts.Add(merch, item.Quantity * -1);
        }
    }

    private readonly List<ILineOfCreditAccount> _lineOfCreditAccounts = new();
    public IEnumerable<ILineOfCreditAccount> LineOfCreditAccounts => _lineOfCreditAccounts;

    public void AddLineOfCredit(ILineOfCreditAccount account)
    {
        _lineOfCreditAccounts.Add(account);
        Changed = true;
    }

    public void RemoveLineOfCredit(ILineOfCreditAccount account)
    {
        _lineOfCreditAccounts.Remove(account);
        Changed = true;
    }

    public abstract (bool Truth, string Reason) CanSellInternal(ICharacter actor, IMerchandise merchandise,
        IPaymentMethod method,
        IGameItem item);

    public (bool Truth, string Reason) CanSell(ICharacter actor, IMerchandise merchandise, IPaymentMethod method,
        IGameItem item) => CheckSale(actor, merchandise, method, item, out _, out _);

    private (bool Truth, string Reason) CheckSale(ICharacter actor, IMerchandise merchandise, IPaymentMethod method,
        IGameItem item, out (decimal Price, decimal Tax, decimal Pretax) calculation,
        out bool informed, bool disclosed = false, bool consignment = false)
    {
        calculation = default;
        informed = disclosed;
        if (item.IsInProtectedCustody) return (false, "the goods are in sealed custody");
        if (!consignment && Commerce.CommercialBoard.Encumbered(item))
            return (false, "entrusted goods can only be sold through their commission");
        if (EmploymentEquipmentRegister.ContainsRegistered(item)) return (false, "the goods include registered equipment");
		if (PlayingCardCustody.ContainsReservation(item)) return (false, PlayingCardCustody.Reserved);
        if (SpellOwnedItemValuePolicy.ContainsTemporaryValue(item)) return (false, SpellOwnedItemValuePolicy.Refusal);
        if (merchandise is not { WillBuy: true } || !_merchandises.Contains(merchandise) ||
            item.Deleted || item.Destroyed || item.Quantity <= 0 || !merchandise.IsMerchandiseFor(item, true))
        {
            return (false, "this shop does not buy that item under that profile");
        }

        if (item.AffectedBy<ItemOnDisplayInShop>() || item.IsOwnedBy(this) ||
            item.DeepItems.Any(x => x != item && (x.AffectedBy<ItemOnDisplayInShop>() || x.IsOwnedBy(this))))
        {
            return (false, "the goods already belong to this shop or contain shop stock");
        }

		if (merchandise.FreshnessPolicy?.Receipt?.Accepts(item, DateTime.UtcNow) == false)
			return (false, "the goods are incomplete or do not meet the shop's freshness and shelf life requirements");

        if (Math.Min(item.Condition, item.DamageCondition) < merchandise.MinimumConditionToBuy)
        {
            return (false, "the item is in too poor a condition for this shop to accept");
        }

        if (!IsTrading && !actor.IsAdministrator())
        {
            return (false, "the store is currently closed");
        }

        if (CanShopProg?.ExecuteBool(actor, merchandise?.Item.Id ?? 0L,
                merchandise?.Item.Tags.Select(x => x.Name)) == false)
        {
            return (false,
                WhyCannotShopProg.Execute(actor, merchandise?.Item.Id ?? 0L, merchandise.Item.Tags.Select(x => x.Name))
                                 ?.ToString() ?? "of an unknown reason");
        }

		var adjustment = 1m;
		if (Gameworld.GetStaticBool("AppraisalEnabled"))
		{
			var rules = AppraisalRules.For(Gameworld);
			if (rules.Error is not null) return (false, "the shop cannot verify its purchase terms");
			if (rules.Purchasing(Id, merchandise.Id) is { } rule)
			{
				var offer = CommercialDiscovery.InspectOffer(item, Id, rule, disclosed);
				if (!offer.Accepted) return (false, "the goods do not pass the buyer's inspection");
				adjustment = offer.Multiplier;
				informed = offer.Informed;
			}
		}

        calculation = BuybackPriceForItem(actor, merchandise, item, adjustment);
        decimal price = calculation.Price;
        if (price <= 0M)
        {
            return (false, HaggleService.Enabled(this)
                ? "no positive buyback price preserves this shop's minimum resale spread"
                : "the shop has no positive offer for that item");
        }

		if (!CanSettleExactlyInCash(method, price))
		{
			return (false, "that payout cannot be paid exactly with this currency's cash denominations; use bank or credit payment");
		}

        switch (method)
        {
            case null:
                break;
            case ShopCashPayment cash:
                decimal cashonhand = cash.AccessibleMoneyForCredit();
                if (cashonhand < price)
                {
                    return (false, $"the shop does not have enough cash on hand to pay the sale price of that item.");
                }

                if (cashonhand < MinimumFloatToBuyItems)
                {
                    return (false, "the shop is not currently buying items due to insufficient cash on hand.");
                }

                break;
            case LineOfCreditPayment loc:
                switch (loc.Account.IsAuthorisedToUse(actor, 0.0M))
                {
                    case LineOfCreditAuthorisationFailureReason.NotAuthorisedAccountUser:
                        return (false, "you are not an authorised user of that line of credit account.");
                    case LineOfCreditAuthorisationFailureReason.AccountSuspended:
                        return (false, "that account has been temporarily suspended.");
                }

                break;
            case BankPayment bp:
                if (bp.Item.BankAccount is null)
                {
                    return (false, $"{bp.Item.Parent.HowSeen(actor)} is not tied to an actual bank account.");
                }

                if (!bp.Item.BankAccount.IsAuthorisedPaymentItem(bp.Item))
                {
                    return (false, $"{bp.Item.Parent.HowSeen(actor)} is no longer valid for payment.");
                }

                if (bp.Currency != Currency)
                {
                    return (false, $"{bp.Item.Parent.HowSeen(actor)} is for a different currency than this shop uses.");
                }

                decimal cashinbank = bp.AccessibleMoneyForCredit();
                if (cashinbank < price)
                {
                    return (false,
                        $"the shop does not have enough balance in their bank account to pay the sale price of that item.");
                }

                if (cashinbank < MinimumFloatToBuyItems)
                {
                    return (false, "the shop is not currently buying items due to insufficient cash in their bank account.");
                }

                break;
        }

        if (RemainingPurchaseCapacity(this, merchandise) is { } remaining && item.Quantity > remaining)
        {
            return (false, remaining == 0
                ? "the shop has enough of those items in stock or on order"
                : $"the shop will buy at most {remaining.ToString("N0", actor).ColourValue()} of those items");
        }


        (bool Truth, string Reason) baseReason = CanSellInternal(actor, merchandise, method, item);
        if (!baseReason.Truth)
        {
            return baseReason;
        }

        return (true, string.Empty);
    }

    public void Sell(ICharacter actor, IMerchandise merchandise, IPaymentMethod method, IGameItem item)
		=> Sell(actor, merchandise, method, item, false);

	internal void Sell(ICharacter actor, IMerchandise merchandise, IPaymentMethod method, IGameItem item, bool disclosed)
    {
        var result = CheckSale(actor, merchandise, method, item, out var calculation, out var informed, disclosed);
        if (!result.Truth)
        {
            SpellOwnedItemValuePolicy.RequireOrdinaryValue(item, "selling");
            actor.OutputHandler.Send($"You cannot sell {item.HowSeen(actor)} because {result.Reason}.");
            return;
        }

        ArgumentNullException.ThrowIfNull(method);
		if (merchandise.FreshnessPolicy?.Receipt?.Accepts(item, DateTime.UtcNow) == false)
		{
			actor.OutputHandler.Send("The goods no longer meet this shop's freshness requirements.");
			return;
		}
        if (method is BankPayment card && !card.TryGivePayment(calculation.Price))
        {
            actor.OutputHandler.Send("The bank could not settle the shop's payout.");
            return;
        }
        item.AddEffect(new ItemOnDisplayInShop(item, this, merchandise));
        item.SetOwner(this);
        decimal price = calculation.Price;
        actor.OutputHandler.Handle(new EmoteOutput(new Emote($"@ sell|sells $1 to {Name.TitleCase().ColourName()} for $2.", actor, actor, item, new DummyPerceivable(Currency.Describe(price, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()))));
        AddTransaction(new TransactionRecord(ShopTransactionType.Purchase, Currency, this,
            EconomicZone.ZoneForTimePurposes.DateTime(), actor,
             calculation.Pretax * -1, calculation.Tax, merchandise));
        _stockedMerchandise.Add(merchandise, item.Id);
        _stockedMerchandiseCounts.Add(merchandise, item.Quantity);
        item.InInventoryOf?.Take(item);
        item.Location?.Extract(item);
        SortItemToStorePhysicalLocation(item, merchandise, null);
        if (method is not BankPayment) method.GivePayment(price);
		if (Gameworld.GetStaticBool("AppraisalEnabled"))
			item.EffectsOfType<FalseQuality>().FirstOrDefault()?.RecordPurchase(actor, this, informed);
        CrimeExtensions.CheckPossibleCrimeAllAuthorities(actor, CrimeTypes.SellingContraband, null, item, "");
    }

    protected abstract (bool Truth, string Reason) CanBuyInternal(ICharacter actor, IMerchandise merchandise, int quantity,
        IPaymentMethod method, string extraArguments = null);


	private string DescribeCashShortfall(decimal available, decimal price)
	{
		var required = Currency.Describe(price, CurrencyDescriptionPatternType.Short).ColourValue();
		return available == 0m
			? $"you have no cash on hand and need {required}."
			: $"you have {Currency.Describe(available, CurrencyDescriptionPatternType.Short).ColourValue()} on hand but need {required}.";
	}

    public (bool Truth, string Reason) CanBuy(ICharacter actor, IMerchandise merchandise, int quantity,
        IPaymentMethod method, string extraArguments = null)
    {
        return CanBuyFromStockedItems(actor, merchandise, quantity, method,
            null, extraArguments);
    }

    private List<IGameItem> SelectPurchaseStock(ICharacter actor, IMerchandise merchandise, string extraArguments)
    {
        return this.ForPurchase(merchandise)
			.Where(x => !ReservedStock(x) && !PlayingCardCustody.ContainsReservation(x))
            .Where(x => !SpellOwnedItemValuePolicy.ContainsTemporaryValue(x))
            .Where(x => !EmploymentEquipmentRegister.ContainsRegistered(x))
            .Where(x => string.IsNullOrEmpty(extraArguments) || x.HasKeywords(extraArguments.Split('.'), actor, true))
            .ToList();
    }

    private (bool Truth, string Reason) CanBuyFromStockedItems(ICharacter actor, IMerchandise merchandise,
        int quantity, IPaymentMethod method, List<IGameItem> stockedItems, string extraArguments = null)
    {
        if (!merchandise.WillSell)
        {
            return (false, "the shop does not offer this merchandise for sale");
        }

        if (!IsTrading && !actor.IsAdministrator())
        {
            return (false, "the store is currently closed");
        }

        if (CanShopProg?.ExecuteBool(actor, merchandise?.Item.Id ?? 0L,
                merchandise?.Item.Tags.Select(x => x.Name)) == false)
        {
            return (false,
                WhyCannotShopProg.Execute(actor, merchandise?.Item.Id ?? 0L, merchandise.Item.Tags.Select(x => x.Name))
                                 ?.ToString() ?? "of an unknown reason");
        }

        stockedItems ??= SelectPurchaseStock(actor, merchandise, extraArguments);
		var requirement = FreshnessRequirement.Combine(merchandise.FreshnessPolicy?.Sale,
			(method as IFreshnessCheckout)?.RequiredFreshness);
		if (requirement is not null && stockedItems.Any(x => !CanReleaseStock(x) || !requirement.Accepts(x, DateTime.UtcNow)))
			return (false, "the selected goods no longer meet the freshness requirements");
		if (stockedItems.Any(SpellOwnedItemValuePolicy.ContainsTemporaryValue)) return (false, SpellOwnedItemValuePolicy.Refusal);
		if (stockedItems.Any(EmploymentEquipmentRegister.ContainsRegistered)) return (false, "the goods include registered equipment");
		if (stockedItems.Any(PlayingCardCustody.ContainsReservation)) return (false, PlayingCardCustody.Reserved);

        if (!stockedItems.Any())
        {
            return (false, string.IsNullOrEmpty(extraArguments)
                ? "the store is currently out of stock of that item."
                : "the store does not stock any of that item with the specified keywords.");
        }

        if (!string.IsNullOrEmpty(extraArguments))
        {
            if (stockedItems.Sum(x => x.Quantity) < quantity)
            {
                return (false,
                    $"the store only has {stockedItems.Sum(x => x.Quantity)} of that specified variant of that item in stock.");
            }
        }
        else
        {
            if (stockedItems.Sum(x => x.Quantity) < quantity)
            {
                return (false, $"the store only has {stockedItems.Sum(x => x.Quantity)} of that item in stock.");
            }
        }

        var pricingActor = method is LineOfCreditPayment credit && !credit.Account.IsAccountOwner(actor)
            ? Gameworld.TryGetCharacter(credit.Account.AccountOwnerId, true) : actor;
		var quote = QuoteStock(pricingActor, merchandise, quantity, actor, stockedItems);
        if (quote.UnavailableReason is not null) return (false, ShopReplacementPricing.Unavailable);
        var price = quote.TotalPrice;

        switch (method)
        {
            case null:
                break;
            case ShopCashPayment cash:
				if (!CanSettleExactlyInCash(method, price))
					return (false, "that total cannot be paid exactly with this currency's cash denominations; use bank or credit payment");
                decimal cashonhand = cash.AccessibleMoneyForPayment();
                if (cashonhand < price)
                {
					return (false, DescribeCashShortfall(cashonhand, price));
                }

                break;
            case LineOfCreditPayment loc:
                switch (loc.Account.IsAuthorisedToUse(actor, price))
                {
                    case LineOfCreditAuthorisationFailureReason.NotAuthorisedAccountUser:
                        return (false, "you are not an authorised user of that line of credit account.");
                    case LineOfCreditAuthorisationFailureReason.AccountOverbalanced:
                        return (false,
                            $"that purchase would overdraw the account. You can only draw down {Currency.Describe(loc.Account.MaximumAuthorisedToUse(actor), CurrencyDescriptionPatternType.Short).ColourValue()}.");
                    case LineOfCreditAuthorisationFailureReason.UserOverbalanced:
                        return (false,
                            $"that purchase would exceed your allowance for that account. You can only draw down {Currency.Describe(loc.Account.MaximumAuthorisedToUse(actor), CurrencyDescriptionPatternType.Short).ColourValue()}.");
                    case LineOfCreditAuthorisationFailureReason.AccountSuspended:
                        return (false, "that account has been temporarily suspended.");
                }

                break;
            case BankPayment bp:
                var paymentItemDescription = bp.Item.Parent?.HowSeen(actor) ?? "That payment item";
                if (bp.Item.BankAccount is null)
                {
                    return (false, $"{paymentItemDescription} is not tied to an actual bank account.");
                }

                if (!bp.Item.BankAccount.IsAuthorisedPaymentItem(bp.Item))
                {
                    return (false, $"{paymentItemDescription} is no longer valid for payment.");
                }

                if (bp.Currency != Currency)
                {
                    return (false, $"{paymentItemDescription} is for a different currency than this shop uses.");
                }

                decimal cashinbank = bp.AccessibleMoneyForPayment();
                if (cashinbank < price)
                {
                    return (false,
                        $"you only have {Currency.Describe(cashinbank, CurrencyDescriptionPatternType.Short).ColourValue()} available in your account, but you need {Currency.Describe(price, CurrencyDescriptionPatternType.Short).ColourValue()}.");
                }

                break;
            default:
                if (method.Currency != Currency)
                {
                    return (false, $"that payment method is for a different currency than this shop uses.");
                }

                decimal available = method.AccessibleMoneyForPayment();
                if (available < price)
                {
                    return (false,
                        $"there is only {Currency.Describe(available, CurrencyDescriptionPatternType.Short).ColourValue()} available, but you need {Currency.Describe(price, CurrencyDescriptionPatternType.Short).ColourValue()}.");
                }

                break;
        }

        (bool Truth, string Reason) baseReason = CanBuyInternal(actor, merchandise, quantity, method, extraArguments);
        if (!baseReason.Truth)
        {
            return baseReason;
        }

        return (true, string.Empty);
    }

    public (bool Truth, string Reason) CanBuyExact(ICharacter actor, IMerchandise merchandise, int quantity,
        IPaymentMethod method, IEnumerable<IGameItem> exactStockItems)
    {
        List<IGameItem> exactItems = exactStockItems.Distinct().ToList();
		if (exactItems.Any(ReservedStock)) return (false, "the goods are held in custody");
		if (exactItems.Any(SpellOwnedItemValuePolicy.ContainsTemporaryValue)) return (false, SpellOwnedItemValuePolicy.Refusal);
		if (exactItems.Any(EmploymentEquipmentRegister.ContainsRegistered)) return (false, "the goods include registered equipment");
		if (exactItems.Any(PlayingCardCustody.ContainsReservation)) return (false, PlayingCardCustody.Reserved);
        if (!merchandise.WillSell)
        {
            return (false, "the shop does not offer this merchandise for sale");
        }

        if (!exactItems.Any())
        {
            return (false, "no exact stock items were selected for the purchase.");
        }

        HashSet<long> stockedItemIds = StockedItems(merchandise).Select(x => x.Id).ToHashSet();
        if (exactItems.Any(x => !stockedItemIds.Contains(x.Id)))
        {
            return (false, "one or more selected items are no longer stocked as that merchandise.");
        }

        int exactQuantity = exactItems.Sum(x => x.Quantity);
        if (exactQuantity < quantity)
        {
            return (false,
                $"the selected stock items only provide {exactQuantity.ToString("N0", actor)} of that item.");
        }

        return CanBuyFromStockedItems(actor, merchandise, quantity, method, exactItems);
    }

    public (bool Truth, string Reason) CanBuyCommodityWeight(ICharacter actor, IMerchandise merchandise,
        double weight, IPaymentMethod method, IEnumerable<IGameItem> exactStockItems)
    {
        if (!merchandise.WillSell)
        {
            return (false, "the shop does not offer this merchandise for sale");
        }

        if (merchandise.MerchandiseType != MerchandiseType.Commodity)
        {
            return (false, "that merchandise is not configured as a commodity sold by weight.");
        }

        if (weight <= 0.0)
        {
            return (false, "the requested commodity weight must be positive.");
        }

        if (!IsTrading && !actor.IsAdministrator())
        {
            return (false, "the store is currently closed");
        }

        if (CanShopProg?.ExecuteBool(actor, merchandise.Item.Id, merchandise.Item.Tags.Select(x => x.Name)) == false)
        {
            return (false,
                WhyCannotShopProg.Execute(actor, merchandise.Item.Id, merchandise.Item.Tags.Select(x => x.Name))
                                 ?.ToString() ?? "of an unknown reason");
        }

        var candidateStock = SelectCommodityStock(merchandise, exactStockItems).ToList();
		var requirement = FreshnessRequirement.Combine(merchandise.FreshnessPolicy?.Sale,
			(method as IFreshnessCheckout)?.RequiredFreshness);
		if (requirement is not null && candidateStock.Any(x => !CanReleaseStock(x) || !requirement.Accepts(x, DateTime.UtcNow)))
			return (false, "the selected goods no longer meet the freshness requirements");
		if (candidateStock.Any(ReservedStock)) return (false, "the goods are held in custody");
		if (candidateStock.Any(SpellOwnedItemValuePolicy.ContainsTemporaryValue)) return (false, SpellOwnedItemValuePolicy.Refusal);
		if (candidateStock.Any(EmploymentEquipmentRegister.ContainsRegistered)) return (false, "the goods include registered equipment");
		if (candidateStock.Any(PlayingCardCustody.ContainsReservation)) return (false, PlayingCardCustody.Reserved);
        var stockedIds = StockedItems(merchandise).Select(x => x.Id).ToHashSet();
        if (candidateStock.Any(x => !stockedIds.Contains(x.Id)))
        {
            return (false, "one or more selected commodity items are no longer stocked as that merchandise.");
        }

        var availableWeight = candidateStock.Sum(x => x.GetItemType<ICommodity>()?.Weight ?? 0.0);
        if (availableWeight < weight)
        {
            return (false,
                $"the store only has {Gameworld.UnitManager.DescribeExact(availableWeight, Framework.Units.UnitType.Mass, actor)} of that commodity in stock.");
        }

        var pricingActor = method is LineOfCreditPayment credit && !credit.Account.IsAccountOwner(actor)
            ? Gameworld.TryGetCharacter(credit.Account.AccountOwnerId, true) : actor;
        var quote = PriceAndTaxForMerchandiseWeight(pricingActor, merchandise, weight, negotiatingCustomer: actor);
        if (quote.UnavailableReason is not null) return (false, ShopReplacementPricing.Unavailable);
        var price = quote.TotalPrice;
        switch (method)
        {
            case null:
                break;
            case ShopCashPayment cash:
				if (!CanSettleExactlyInCash(method, price))
					return (false, "that total cannot be paid exactly with this currency's cash denominations; use bank or credit payment");
                var cashonhand = cash.AccessibleMoneyForPayment();
                if (cashonhand < price)
                {
					return (false, DescribeCashShortfall(cashonhand, price));
                }

                break;
            case LineOfCreditPayment loc:
                switch (loc.Account.IsAuthorisedToUse(actor, price))
                {
                    case LineOfCreditAuthorisationFailureReason.NotAuthorisedAccountUser:
                        return (false, "you are not an authorised user of that line of credit account.");
                    case LineOfCreditAuthorisationFailureReason.AccountOverbalanced:
                        return (false,
                            $"that purchase would overdraw the account. You can only draw down {Currency.Describe(loc.Account.MaximumAuthorisedToUse(actor), CurrencyDescriptionPatternType.Short).ColourValue()}.");
                    case LineOfCreditAuthorisationFailureReason.UserOverbalanced:
                        return (false,
                            $"that purchase would exceed your allowance for that account. You can only draw down {Currency.Describe(loc.Account.MaximumAuthorisedToUse(actor), CurrencyDescriptionPatternType.Short).ColourValue()}.");
                    case LineOfCreditAuthorisationFailureReason.AccountSuspended:
                        return (false, "that account has been temporarily suspended.");
                }

                break;
            case BankPayment bp:
                var paymentItemDescription = bp.Item.Parent?.HowSeen(actor) ?? "That payment item";
                if (bp.Item.BankAccount is null)
                {
                    return (false, $"{paymentItemDescription} is not tied to an actual bank account.");
                }

                if (!bp.Item.BankAccount.IsAuthorisedPaymentItem(bp.Item))
                {
                    return (false, $"{paymentItemDescription} is no longer valid for payment.");
                }

                if (bp.Currency != Currency)
                {
                    return (false, $"{paymentItemDescription} is for a different currency than this shop uses.");
                }

                var cashinbank = bp.AccessibleMoneyForPayment();
                if (cashinbank < price)
                {
                    return (false,
                        $"you only have {Currency.Describe(cashinbank, CurrencyDescriptionPatternType.Short).ColourValue()} available in your account, but you need {Currency.Describe(price, CurrencyDescriptionPatternType.Short).ColourValue()}.");
                }

                break;
            default:
                if (method.Currency != Currency)
                {
                    return (false, $"that payment method is for a different currency than this shop uses.");
                }

                var available = method.AccessibleMoneyForPayment();
                if (available < price)
                {
                    return (false,
                        $"there is only {Currency.Describe(available, CurrencyDescriptionPatternType.Short).ColourValue()} available, but you need {Currency.Describe(price, CurrencyDescriptionPatternType.Short).ColourValue()}.");
                }

                break;
        }

        var baseReason = CanBuyInternal(actor, merchandise,
            Math.Max(1, (int)Math.Ceiling(weight / PricingWeightFor(merchandise))), method);
        return baseReason.Truth ? (true, string.Empty) : baseReason;
    }

    public IEnumerable<(IGameItem Item, IMerchandise Merchandise, decimal Price)> AllMerchandiseForVirtualShoppers
    {
        get
        {
            List<(IGameItem Item, IMerchandise Merchandise, decimal Price)> items = new();
            List<IGameItem> allItems = AllStockedItems.ToList();
            foreach (IGameItem item in allItems)
            {
                var merch = item.EffectsOfType<ItemOnDisplayInShop>()
                    .FirstOrDefault(x => x.Shop == this)?.Merchandise;
            if (merch is not { WillSell: true } || !EligibleVirtualStockItem(item, merch)) continue;
                var quote = VirtualSaleQuote(merch, item, 1);
                if (quote is { UnavailableReason: null }) items.Add((item, merch, quote.TotalPrice));
            }

            return items;
        }
    }

    // A simple shopper buys a whole commodity pile. Display and charge its actual mass,
	// including any prorated sales tax.
    private IShopPriceCalculation VirtualSaleQuote(IMerchandise merchandise, IGameItem item, int quantity)
    {
        if (merchandise.MerchandiseType != MerchandiseType.Commodity)
			return QuoteStock(null, merchandise, quantity, null, [item]);

        if (quantity != 1 || item.GetItemType<ICommodity>() is not { Weight: > 0 } commodity ||
            !merchandise.IsMerchandiseForCommodity(commodity)) return null;
        var units = commodity.Weight / PricingWeightFor(merchandise);
        if (!double.IsFinite(units) || units > int.MaxValue || units.ToAccountingDecimal() <= 0M) return null;
        return QuoteMerchandise(null, merchandise, Math.Max(1, (int)Math.Ceiling(units)), null,
            ShopDealApplicability.Sell, null, units.ToAccountingDecimal());
    }

    public void BuyVirtualShopper(IMerchandise merchandise, IGameItem item, int quantity, IShopper shopper = null)
    {
        if (!merchandise.WillSell || quantity <= 0 || ReservedStock(item) ||
		    !PerishableStock.Saleable(merchandise, item)) return;
        var calculation = VirtualSaleQuote(merchandise, item, quantity);
        if (calculation is not { UnavailableReason: null }) return;
        SettleVirtualShopper(merchandise, item, quantity, shopper, calculation);
    }

	// Preview and checkout must count the same saleable units. Items in a
	// customer's hands and equipment cannot satisfy a protected reserve.
	internal static bool CanReleaseStock(IGameItem item) =>
		!item.Deleted && !item.Destroyed && item.InInventoryOf is null &&
		!ReservedStock(item) && !PlayingCardCustody.ContainsReservation(item) &&
		!SpellOwnedItemValuePolicy.ContainsTemporaryValue(item) && !EmploymentEquipmentRegister.ContainsRegistered(item);

    private static bool EligibleVirtualStockItem(IGameItem item, IMerchandise merchandise) =>
		PerishableStock.Saleable(merchandise, item) &&
		(merchandise.FreshnessPolicy?.Sale is null || !SpellOwnedItemValuePolicy.ContainsTemporaryValue(item)) &&
        !item.Deleted && !item.Destroyed && item.Quantity > 0 && item.InInventoryOf is null &&
		!ReservedStock(item) && !PlayingCardCustody.ContainsReservation(item) &&
        (merchandise.MerchandiseType == MerchandiseType.Commodity) == (item.GetItemType<ICommodity>() is not null) &&
        !EmploymentEquipmentRegister.ContainsRegistered(item);

    internal static List<IGameItem> AvailableVirtualStock(IShop shop, IMerchandise merchandise) =>
        shop.StockedItems(merchandise)
            .Where(x => EligibleVirtualStockItem(x, merchandise))
			.Rotate(merchandise.FreshnessPolicy?.Sale)
			.DistinctBy(x => x.Id)
			.ToList();

    public bool TryBuyVirtualShopper(IMerchandise merchandise, IGameItem item, int quantity,
        decimal maximumPrice, int protectedStock, IShopper shopper, out decimal price)
    {
        price = 0M;
        if (merchandise is not { WillSell: true } ||
            merchandise.MerchandiseType == MerchandiseType.Commodity && protectedStock != 0 ||
		    merchandise.Shop != this || !IsTrading || !IsReadyToDoBusiness ||
		    item is null || protectedStock < 0 || quantity <= 0 || quantity > item.Quantity)
		{
			return false;
		}

        var calculation = VirtualSaleQuote(merchandise, item, quantity);
        if (calculation is not { UnavailableReason: null } || calculation.TotalPrice < 0M || calculation.TotalPrice > maximumPrice)
		{
			return false;
		}

		var stock = AvailableVirtualStock(this, merchandise);
		if (!stock.Any(x => ReferenceEquals(item, x)) || stock.Sum(x => (long)x.Quantity) - quantity < protectedStock)
		{
			return false;
		}
        price = calculation.TotalPrice;
        SettleVirtualShopper(merchandise, item, quantity, shopper, calculation);
        return true;
    }

	internal static int VirtualUnits(IMerchandise line, IGameItem item)
	{
		if (line.MerchandiseType != MerchandiseType.Commodity) return item.Quantity;
		if (item.GetItemType<ICommodity>() is not { Weight: > 0 } pile || !double.IsFinite(pile.Weight) ||
		    line.CommodityPricingWeight <= 0 || !double.IsFinite(line.CommodityPricingWeight) || !line.IsMerchandiseForCommodity(pile)) return 0;
		return (int)Math.Min(int.MaxValue, Math.Floor(pile.Weight / line.CommodityPricingWeight));
	}

	public bool TryBuyVirtualCommodityUnit(IMerchandise merchandise, IGameItem pile, double pricingWeight,
		decimal maximumPrice, int protectedUnits, IShopper shopper, out decimal price)
	{
		price = 0M;
		if (merchandise is not { WillSell: true, MerchandiseType: MerchandiseType.Commodity } ||
		    merchandise.Shop != this || !IsTrading || !IsReadyToDoBusiness || protectedUnits < 0 ||
		    pricingWeight != merchandise.CommodityPricingWeight || pile?.GetItemType<ICommodity>() is not { } commodity)
		{
			return false;
		}

		var quote = QuoteMerchandise(null, merchandise, 1, null, ShopDealApplicability.Sell, null, 1M);
		if (quote.UnavailableReason is not null || quote.TotalPrice < 0 || quote.TotalPrice > maximumPrice) return false;
		var stock = AvailableVirtualStock(this, merchandise);
		if (!stock.Any(x => ReferenceEquals(x, pile)) || VirtualUnits(merchandise, pile) < 1 ||
		    stock.Sum(x => (long)VirtualUnits(merchandise, x)) <= protectedUnits) return false;

		price = quote.TotalPrice;
		if (commodity.Weight == pricingWeight)
		{
			SettleVirtualShopper(merchandise, pile, 1, shopper, quote);
			return true;
		}

		// The sale consumes mass but no inventory object disappears. Counting a lost
		// object here would manufacture an extra Stock entry in the shop ledger.
		commodity.Weight -= pricingWeight;
		RecordVirtualSale(merchandise, 1, 0, shopper, quote, [(pile, pile.ContainedIn)]);
		return true;
	}

    private void SettleVirtualShopper(IMerchandise merchandise, IGameItem item, int quantity,
        IShopper shopper, IShopPriceCalculation calculation)
    {

        List<(IGameItem Item, IGameItem Container)> restockInfo = new();
        if (item.DropsWhole(quantity))
        {
            restockInfo.Add((item, item.ContainedIn));
            item.RemoveAllEffects<ItemOnDisplayInShop>(fireRemovalAction: true);
            item.InInventoryOf?.Take(item);
            item.ContainedIn?.Take(item);
            item.Location?.Extract(item);

            _stockedMerchandise.Remove(merchandise, item.Id);
            item.Delete();
        }
        else
        {
            item.GetItemType<IStackable>().Quantity -= quantity;
        }

		RecordVirtualSale(merchandise, quantity, quantity, shopper, calculation, restockInfo);
	}

	private void RecordVirtualSale(IMerchandise merchandise, int quantity, int removed, IShopper shopper,
		IShopPriceCalculation calculation, List<(IGameItem Item, IGameItem Container)> restockInfo)
	{
        decimal price = calculation.TotalPrice;
        decimal tax = calculation.IncludedTax;
        var takings = Currency.FindCoinsForAmount(price, out var exact);
        if (takings.Count > 0)
        {
            AddCurrencyToShop(CurrencyGameItemComponentProto.CreateNewCurrencyPile(Currency, takings));
        }
        if (!exact)
        {
            CashBalance += price - takings.Sum(x => x.Key.Value * x.Value);
        }
        ExpectedCashBalance += price;
        AddTransaction(new TransactionRecord(ShopTransactionType.Sale, Currency, this, CurrentLocations.First().DateTime(), null, calculation.TotalPretaxPrice, tax, merchandise, (calculation as ShopPriceCalculation)?.SaleTerms.Taxable), shopper, true);
        EconomicZone.ReportSalesTaxCollected(this, tax);

		RecalculateStockedItems(merchandise, removed);
		RestockAfterSale(merchandise, restockInfo);

        foreach (ICharacter employee in EmployeesOnDuty)
        {
            if (employee.HandleEvent(EventType.ItemRequiresRestocking, employee, this, merchandise, quantity))
            {
                break;
            }
        }
    }

    public IEnumerable<IGameItem> Buy(ICharacter actor, IMerchandise merchandise, int quantity, IPaymentMethod method,
        string extraArguments = null)
    {
        return BuyFromStockedItems(actor, merchandise, quantity, method,
            SelectPurchaseStock(actor, merchandise, extraArguments));
    }

    public IEnumerable<IGameItem> BuyExact(ICharacter actor, IMerchandise merchandise, int quantity,
        IPaymentMethod method, IEnumerable<IGameItem> exactStockItems)
    {
        return BuyFromStockedItems(actor, merchandise, quantity, method, exactStockItems.Distinct().ToList());
    }

    public IEnumerable<IGameItem> BuyCommodityWeight(ICharacter actor, IMerchandise merchandise, double weight,
        IPaymentMethod method, IEnumerable<IGameItem> exactStockItems)
    {
        var stockedItems = SelectCommodityStock(merchandise, exactStockItems).ToList();
        return BuyCommodityWeightFromStockedItems(actor, merchandise, weight, method, stockedItems);
    }

	// Capture the approved source before payment. Removal effects, room events and
	// split-item scripts can change custody synchronously, even during a single sale.
	internal sealed class PurchaseLine(IGameItem source, int? quantity = null, double? weight = null)
	{
		private readonly IRoom _room = ComponentItemTransfer.DirectLocationOf(source);
		private readonly MudSharp.Body.IBody _holder = source.InInventoryOf;
		private readonly ItemOwnershipReference? _owner = source.OwnershipReference;
		private readonly int _units = source.Quantity;
		private readonly double? _mass = source.GetItemType<ICommodity>()?.Weight;
		internal IGameItem Container { get; } = source.ContainedIn;
		internal long SourceId => source.Id;
		internal IGameItem Source => source;

		private bool Unchanged() => !source.Deleted && !source.Destroyed && !ReservedStock(source) &&
			ReferenceEquals(ComponentItemTransfer.DirectLocationOf(source), _room) &&
			ReferenceEquals(source.InInventoryOf, _holder) && ReferenceEquals(source.ContainedIn, Container) &&
			source.OwnershipReference == _owner && source.Quantity == _units &&
			source.GetItemType<ICommodity>()?.Weight == _mass;

		internal IGameItem Release()
		{
			if (!Unchanged()) return null;

			var item = quantity.HasValue ? source.Get(null, quantity.Value) :
				weight.HasValue ? source.GetByWeight(null, weight.Value) : source;
			var split = quantity.HasValue || weight.HasValue;
			if (split && (ReferenceEquals(source, item) || !ComponentItemTransfer.IsDetached(item) ||
			              item.OwnershipReference != _owner)) return null;

			var units = item.Quantity;
			var mass = item.GetItemType<ICommodity>()?.Weight;
			item.RemoveAllEffects<ItemOnDisplayInShop>(fireRemovalAction: true);
			if (!split)
			{
				if (!Unchanged()) return null;
				if (Container is not null) Container.Take(item);
				else if (_holder is not null) _holder.Take(item);
				// Room.Extract alone leaves the room and route on the item.
				else if (_room is not null) item.Get(null);
			}

			return ComponentItemTransfer.IsDetached(item) && item.OwnershipReference == _owner &&
			       item.Quantity == units && item.GetItemType<ICommodity>()?.Weight == mass
				? item : null;
		}
	}

    internal static bool DeliverPurchasedItems(ICharacter actor, IEnumerable<IGameItem> items, IPaymentMethod method,
        bool preserveIdentity = false)
    {
        var separate = preserveIdentity || method is IShopCheckoutPayment { PreservePurchasedItemIdentity: true };
        var allHeld = true;
        foreach (var item in items)
        {
            if (!ComponentItemTransfer.IsDetached(item))
            {
                allHeld = false;
                continue;
            }

            if (separate)
            {
                // An employee may already be carrying an identical personal stack. The order
                // must keep its own identity through pickup, ownership transfer and recovery.
                if (actor.Body.GetWithoutMerge(item) == item) continue;
                if (ComponentItemTransfer.IsDetached(item))
                {
                    item.InsertAtSource(actor, newStack: true);
                }
            }
            else if (actor.Body.CanGet(item, 0) && ComponentItemTransfer.IsDetached(item))
            {
                actor.Body.Get(item, silent: true);
                continue;
            }
            else if (ComponentItemTransfer.IsDetached(item))
            {
                item.InsertAtSource(actor);
            }

            allHeld = false;
        }

        return allHeld;
    }

    private IEnumerable<IGameItem> BuyFromStockedItems(ICharacter actor, IMerchandise merchandise, int quantity,
        IPaymentMethod method, List<IGameItem> stockedItems)
    {
        var canBuy = CanBuyExact(actor, merchandise, quantity, method, stockedItems);
        if (!canBuy.Truth)
        {
            actor.OutputHandler.Send($"You cannot buy {quantity.ToString("N0", actor)}x {merchandise.ListDescription.ColourObject()} because {canBuy.Reason}".Fullstop());
            return Enumerable.Empty<IGameItem>();
        }

        var pricingActor = method is LineOfCreditPayment credit && !credit.Account.IsAccountOwner(actor)
            ? Gameworld.TryGetCharacter(credit.Account.AccountOwnerId, true)
            : actor;
		var quote = QuoteStock(pricingActor, merchandise, quantity, actor, stockedItems);
        if (quote.UnavailableReason is not null) return [];
		var order = new List<PurchaseLine>();
		var remaining = quantity;
		foreach (var item in stockedItems)
		{
			if (item.DropsWhole(remaining))
			{
				order.Add(new PurchaseLine(item));
				remaining -= item.Quantity;
			}
			else
			{
				order.Add(new PurchaseLine(item, quantity: remaining));
				remaining = 0;
			}

			if (remaining <= 0) break;
		}

		return CompleteCounterSale(actor, merchandise, method, order, quote, quantity);
    }

    private IEnumerable<IGameItem> BuyCommodityWeightFromStockedItems(ICharacter actor, IMerchandise merchandise,
        double weight, IPaymentMethod method, List<IGameItem> stockedItems)
    {
        var canBuy = CanBuyCommodityWeight(actor, merchandise, weight, method, stockedItems);
        if (!canBuy.Truth)
        {
            actor.OutputHandler.Send($"You cannot buy {Gameworld.UnitManager.DescribeExact(weight, Framework.Units.UnitType.Mass, actor)} of {merchandise.ListDescription.ColourObject()} because {canBuy.Reason}.");
            return Enumerable.Empty<IGameItem>();
        }

		var dealCustomer = method is LineOfCreditPayment accountPayment && !accountPayment.Account.IsAccountOwner(actor)
			? Gameworld.TryGetCharacter(accountPayment.Account.AccountOwnerId, true) : actor;
        var calculation = PriceAndTaxForMerchandiseWeight(dealCustomer, merchandise, weight, negotiatingCustomer: actor);
        if (calculation.UnavailableReason is not null) return [];
		var order = new List<PurchaseLine>();
		var remaining = weight;
		foreach (var item in stockedItems)
		{
			var commodity = item.GetItemType<ICommodity>();
			if (commodity is null || !merchandise.IsMerchandiseForCommodity(commodity)) continue;
			var portion = Math.Min(remaining, commodity.Weight);
			if (portion <= 0.0) continue;

			order.Add(portion == commodity.Weight
				? new PurchaseLine(item)
				: new PurchaseLine(item, weight: portion));
			remaining -= portion;
			if (remaining <= 0.0) break;
		}

		return CompleteCounterSale(actor, merchandise, method, order, calculation,
			Math.Max(1, (int)Math.Ceiling(weight / PricingWeightFor(merchandise))), weight);
	}

	private IEnumerable<IGameItem> CompleteCounterSale(ICharacter actor, IMerchandise merchandise,
		IPaymentMethod method, List<PurchaseLine> order, ShopPriceCalculation quote,
		int quantity, double? weight = null)
	{
		if (order.Count == 0) return [];
		var required = FreshnessRequirement.Combine(merchandise.FreshnessPolicy?.Sale,
			(method as IFreshnessCheckout)?.RequiredFreshness);
		if (required is not null && order.Any(x => !CanReleaseStock(x.Source) || !required.Accepts(x.Source, DateTime.UtcNow)))
		{
			actor.OutputHandler.Send("The selected goods no longer meet the freshness requirements. No payment was taken.");
			return [];
		}
		var price = quote.TotalPrice;
		var pretax = quote.TotalPretaxPrice;
		var tax = quote.IncludedTax;
		if (method is IShopCheckoutPayment checkout && !checkout.TryTakePayment(price))
		{
			actor.OutputHandler.Send(checkout.PaymentFailureMessage);
			return [];
		}

		var boughtItems = new List<IGameItem>();
		var restockInfo = new List<(IGameItem Item, IGameItem Container)>();
		var removed = 0;
		foreach (var line in order)
		{
			if (line.Release() is not { } item) continue;
			if (!weight.HasValue || _stockedMerchandise[merchandise].Contains(item.Id)) removed += item.Quantity;
			item.SetOwner(actor);
			_stockedMerchandise.Remove(merchandise, item.Id);
			boughtItems.Add(item);
			restockInfo.Add((item, line.Container));
		}

		RecalculateStockedItems(merchandise, removed);
		if (method is not IShopCheckoutPayment)
		{
			// Credit is charged after release. A callback can divert part or all of
			// the order. Bill only released units at the originally authorised rate.
			if (boughtItems.Count == 0)
			{
				actor.OutputHandler.Send("The shop could not release the goods. Your account has not been charged.".ColourError());
				return [];
			}

			if (boughtItems.Count != order.Count)
			{
				var delivered = weight.HasValue
					? boughtItems.Sum(x => x.GetItemType<ICommodity>().Weight)
					: removed;
				var units = weight.HasValue
					? (Math.Min(weight.Value, delivered) / PricingWeightFor(merchandise)).ToAccountingDecimal()
					: Math.Min(quantity, removed);
				(pretax, tax) = quote.SaleTerms.Settle(units, weight.HasValue,
					PerishableStock.DiscountedUnits(merchandise, boughtItems, removed));
				price = pretax + tax;
				quantity = weight.HasValue ? Math.Max(1, (int)Math.Ceiling(delivered / PricingWeightFor(merchandise))) : removed;
				actor.OutputHandler.Send("The shop could only fill part of your order. You will be charged for the goods released.".ColourError());
			}

			method.TakePayment(price);
		}
		var receipt = new TransactionRecord(ShopTransactionType.Sale, Currency, this,
			actor.Location.DateTime(), actor, pretax, tax, merchandise, quote.SaleTerms.Taxable);
		AddTransaction(receipt);
		if (method is Commerce.CommercialBoard.PurchasePayment payment) payment.Sale = receipt;
		EconomicZone.ReportSalesTaxCollected(this, tax);

		var witnessed = Commerce.CommercialBoard.Witness(actor, merchandise, method, boughtItems);
		var held = DeliverPurchasedItems(actor, boughtItems, method, witnessed is not null ||
			Commerce.CommercialBoard.SeparateSupplyLot(actor, merchandise, boughtItems));
		if (boughtItems.Count > 0)
		{
			actor.OutputHandler.Handle(new EmoteOutput(new Emote("$0 bought $1 from the store for $2.", actor, actor,
				new PerceivableGroup(boughtItems),
				new DummyPerceivable(Currency.Describe(price, CurrencyDescriptionPatternType.Short).ColourValue()))));
			if (!held)
			{
				actor.OutputHandler.Send("You could not hold the whole purchase. Check the ground for any remaining goods.".ColourError());
			}

			actor.HandleEvent(EventType.BuyItemInShop, actor, this, merchandise, boughtItems);
			foreach (var witness in actor.Location.EventHandlersFor(actor))
			{
				witness.HandleEvent(EventType.WitnessBuyItemInShop, actor, witness, this, merchandise, boughtItems);
			}

			RestockAfterSale(merchandise, restockInfo);
			foreach (var employee in EmployeesOnDuty)
			{
				if (employee.HandleEvent(EventType.ItemRequiresRestocking, employee, this, merchandise, quantity)) break;
			}
		}

		// Never let employment retitle items which a callback has taken or destroyed.
		// An empty receipt after payment keeps the existing reconciliation hold in force.
		var exact = method is IShopCheckoutPayment { PreservePurchasedItemIdentity: true };
		if (method is IShopCheckoutPayment && boughtItems.Count != order.Count || exact && boughtItems.Any(item =>
			    item.Deleted || item.Destroyed || !item.IsOwnedBy(actor) ||
			    item.InInventoryOf != actor.Body && ComponentItemTransfer.DirectLocationOf(item) != actor.Location))
		{
			actor.OutputHandler.Send("Payment was taken, but the handover was interrupted. Ask staff to check the sale before buying again.".ColourError());
			Gameworld.DebugMessage($"Interrupted paid sale at shop #{Id} to character #{actor.Id}, stock IDs {string.Join(", ", order.Select(x => x.SourceId))}.");
			if (exact) return [];
		}

		if (witnessed is not null) Commerce.CommercialBoard.Witnessed(actor, witnessed, receipt, boughtItems);
		return boughtItems;
	}

	protected static bool HasWeightTarget(IMerchandise merchandise) =>
		merchandise.MerchandiseType == MerchandiseType.Commodity && merchandise.MinimumStockLevelsByWeight > 0.0;

	private void RestockAfterSale(IMerchandise merchandise, List<(IGameItem Item, IGameItem Container)> purchases)
	{
		if (merchandise.AutoReordering &&
		    (HasWeightTarget(merchandise) || ReorderCount(merchandise) < merchandise.MinimumStockLevels))
		{
			DoAutoRestockForMerchandise(merchandise, purchases);
		}
	}

	protected IEnumerable<IGameItem> RestockCommodityByWeight(IMerchandise merchandise,
		List<(IGameItem Item, IGameItem Container)> purchasedItems)
	{
		double StockWeight(IGameItem item) =>
			item.GetItemType<ICommodity>() is { } commodity && merchandise.IsMerchandiseForCommodity(commodity)
				? commodity.Weight
				: 0.0;

		var before = StockedItems(merchandise).ToDictionary(item => item.Id, StockWeight);
		var deficit = merchandise.MinimumStockLevelsByWeight -
			(PerishableStock.ForUse(merchandise) is null ? before.Values.Sum() : PerishableStock.UsableWeight(this, merchandise));
		if (!double.IsFinite(deficit) || deficit <= 0.0 || merchandise.CommodityMaterial is null ||
		    merchandise.Item is not { } prototype)
		{
			return [];
		}

		void Replenish(double weight, ICommodity source, IGameItem container)
		{
			var item = prototype.CreateNew(null, merchandise.Skin, 1, merchandise.LoadArguments).First();
			if (item.GetItemType<ICommodity>() is not { } commodity)
			{
				item.Delete();
				return;
			}

			if (source?.Parent?.GetItemType<IVariable>() is { } sold && item.GetItemType<IVariable>() is { } replacement)
			{
				foreach (var definition in sold.CharacteristicDefinitions.Intersect(replacement.CharacteristicDefinitions))
				{
					replacement.SetCharacteristic(definition, sold.GetCharacteristic(definition));
				}
			}

			var characteristics = source?.CommodityCharacteristics ?? merchandise.CommodityCharacteristicRequirements;
			CommodityGameItemComponentProto.InitialiseCommodity(commodity, merchandise.CommodityMaterial, weight,
				source?.Tag ?? merchandise.CommodityTag, source?.UseIndirectQuantityDescription ?? false,
				characteristics.Select(x => (x.Key, x.Value)));
			// A requirement for any value of a characteristic may need an actual sale to supply it.
			if (!merchandise.IsMerchandiseForCommodity(commodity) ||
			    this is ITransientShop { CurrentStall: { } stall } && !stall.CanPut(item))
			{
				item.Delete();
				return;
			}

			Gameworld.Add(item);
			item.SetOwner(this);
			item.AddEffect(new ItemOnDisplayInShop(item, this, merchandise));
			SortItemToStorePhysicalLocation(item, merchandise, container);
			if (!item.Deleted)
			{
				item.HandleEvent(EventType.ItemFinishedLoading, item);
				item.Login();
			}

			deficit -= weight;
		}

		if (merchandise.PreserveVariablesOnReorder && purchasedItems is not null)
		{
			foreach (var (item, container) in purchasedItems)
			{
				if (deficit <= 0.0) break;
				if (item.GetItemType<ICommodity>() is { Weight: > 0.0 } sold && merchandise.IsMerchandiseForCommodity(sold))
				{
					Replenish(Math.Min(sold.Weight, deficit), sold, container);
				}
			}
		}

		if (deficit > 0.0)
		{
			Replenish(deficit, null, null);
		}

		// Room insertion may merge the refill into an existing pile and delete the new object.
		var stocked = StockedItems(merchandise).ToList();
		RefreshStockIndex(merchandise, stocked);
		var changed = stocked.Where(item => StockWeight(item) > before.GetValueOrDefault(item.Id)).ToList();
		var added = changed.Sum(item => StockWeight(item) - before.GetValueOrDefault(item.Id));
		if (added > 0.0)
		{
			var cost = merchandise.EffectiveAutoReorderPrice * (added / PricingWeightFor(merchandise)).ToAccountingDecimal();
			AddTransaction(new TransactionRecord(ShopTransactionType.Restock, Currency, this,
				EconomicZone.ZoneForTimePurposes.DateTime(), null, cost, 0.0M, merchandise));
		}

		return changed;
	}

    public abstract IEnumerable<IGameItem> DoAutoRestockForMerchandise(IMerchandise merchandise,
        List<(IGameItem Item, IGameItem Container)> purchasedItems = null);

    public abstract void SortItemToStorePhysicalLocation(IGameItem item, IMerchandise merchandise, IGameItem container);

    public abstract IEnumerable<IGameItem> DoAutostockForMerchandise(IMerchandise merchandise);

    public decimal AvailableCashFromAllSources()
    {
        return
            GetCurrencyPilesForShop()
                .Where(x => x.Currency == Currency)
                .Sum(x => x.TotalValue) +
            CashBalance +
            (BankAccount is not null && BankAccount.Currency == Currency ?
                BankAccount.MaximumTransactionWithdrawal()
            : 0.0M)
        ;
    }

    public void TakeCashFromAllSources(decimal amount, string paymentReference)
    {
        if (amount <= 0M)
        {
            return;
        }
        Changed = true;
        if (CashBalance >= amount)
        {
            ExpectedCashBalance -= amount;
            CashBalance -= amount;
            return;
        }

        ExpectedCashBalance -= CashBalance;
        amount -= CashBalance;
        CashBalance = 0.0M;

        List<ICurrencyPile> piles = GetCurrencyPilesForShop()
                    .Where(x => x.Currency == Currency)
                    .ToList();
        decimal coinBalance = piles
                          .Sum(x => x.TotalValue);
        if (coinBalance >= amount)
        {
            Dictionary<ICurrencyPile, Dictionary<ICoin, int>> targetCoins = Currency.FindCurrency(piles, amount);
            decimal value = targetCoins.Sum(x => x.Value.Sum(y => y.Value * y.Key.Value));
            decimal change = value - amount;
            Dictionary<ICoin, int> changeCoins = new();
            bool exactChange = change <= 0.0M;
            if (change > 0.0M)
            {
                changeCoins = Currency.FindCoinsForAmount(change, out exactChange);
            }

            if (value >= amount)
            {
                foreach (KeyValuePair<ICurrencyPile, Dictionary<ICoin, int>> item in targetCoins.Where(item =>
                             !item.Key.RemoveCoins(item.Value.Select(x => Tuple.Create(x.Key, x.Value)))))
                {
                    item.Key.Parent.Delete();
                }

                if (change > 0.0M)
                {
                    if (exactChange)
                    {
                        AddCurrencyToShop(CurrencyGameItemComponentProto.CreateNewCurrencyPile(Currency, changeCoins));
                    }
                    else
                    {
                        CashBalance += change;
                    }
                }

                ExpectedCashBalance -= amount;
                return;
            }
        }
        else
        {
            amount -= coinBalance;
            ExpectedCashBalance -= coinBalance;
            foreach (ICurrencyPile pile in piles)
            {
                pile.Parent.Delete();
            }
        }

        if (BankAccount != null && BankAccount.Currency == Currency)
        {
            var bankDraw = Math.Min(amount, BankAccount.MaximumTransactionWithdrawal());
            if (bankDraw > 0M && BankAccount.CanWithdraw(bankDraw, false).Truth)
            {
                BankAccount.WithdrawFromTransaction(bankDraw, paymentReference);
                BankAccount.Bank.CurrencyReserves[Currency] -= bankDraw;
                BankAccount.Bank.Changed = true;
                amount -= bankDraw;
            }
        }

        // The caller is settling this amount. Preserve any unfunded remainder as a shop liability.
        CashBalance -= amount;
        ExpectedCashBalance -= amount;
    }

    public virtual IEnumerable<IGameItem> DoAutostockAllMerchandise()
    {
        List<IGameItem> items = new();
#if DEBUG
        Stopwatch sw = new();
#endif
        foreach (IMerchandise merchandise in Merchandises)
        {
#if DEBUG
            sw.Restart();
#endif
            items.AddRange(DoAutostockForMerchandise(merchandise));
#if DEBUG
            sw.Stop();
            $"Autostock for #3{merchandise.Name}#0 (#{merchandise.Id:N0}) - {sw.ElapsedMilliseconds}ms".WriteLineConsole();
#endif
        }

        return items;
    }

    private int RefreshStockIndex(IMerchandise merchandise, List<IGameItem> stocked = null)
    {
        stocked ??= StockedItems(merchandise).ToList();
        var count = stocked.Sum(x => x.Quantity);
        var difference = _stockedMerchandiseCounts.Count(merchandise) - count;
        _stockedMerchandiseCounts[merchandise] = count;
        _stockedMerchandise.Remove(merchandise);
        _stockedMerchandise.AddRange(merchandise, stocked.Select(x => x.Id));
        return difference;
    }

    protected void RecalculateStockedItems(IMerchandise merchandise, int expectedChange)
    {
        var difference = RefreshStockIndex(merchandise);
        if (difference > expectedChange)
        // Some items were missing
        {
            _transactionRecords.Add(new TransactionRecord(ShopTransactionType.StockLoss, Currency, this,
                EconomicZone.ZoneForTimePurposes.DateTime(), null, merchandise.EffectiveAutoReorderPrice * (difference - expectedChange),
                0.0M, merchandise));
        }
        else if (difference < expectedChange)
        // Extras were located
        {
            _transactionRecords.Add(new TransactionRecord(ShopTransactionType.Stock, Currency, this,
                EconomicZone.ZoneForTimePurposes.DateTime(), null,
                merchandise.EffectiveAutoReorderPrice * (expectedChange - difference) * -1, 0.0M, merchandise));
        }

        Changed = true;
    }

    public (decimal Price, IEnumerable<IGameItem> Items) PreviewBuy(ICharacter actor, IMerchandise merchandise,
        int quantity, IPaymentMethod method, string extraArguments = null)
    {
        if (!merchandise.WillSell) return (0M, []);
        List<IGameItem> stockedItems = SelectPurchaseStock(actor, merchandise, extraArguments);
        List<IGameItem> boughtItems = new();
        int quantitySought = quantity;
        foreach (IGameItem item in stockedItems)
        {
            if (quantitySought >= item.Quantity)
            {
                boughtItems.Add(item);
                quantitySought -= item.Quantity;
            }
            else
            {
                IGameItem newItem = item.PeekSplit(quantitySought);
                boughtItems.Add(newItem);
                quantitySought = 0;
            }

            if (quantitySought <= 0)
            {
                break;
            }
        }

        var pricingActor = method is LineOfCreditPayment credit && !credit.Account.IsAccountOwner(actor)
            ? Gameworld.TryGetCharacter(credit.Account.AccountOwnerId, true) : actor;
		var quote = QuoteStock(pricingActor, merchandise, quantity, actor, stockedItems);
        return quote.UnavailableReason is null ? (quote.TotalPrice, boughtItems) : (0M, []);
    }

    public decimal PriceForMerchandise(ICharacter actor, IMerchandise merchandise, int quantity)
    {
        return GetPriceCalculation(actor, merchandise, quantity).TotalPrice;
    }

	private bool CanSettleExactlyInCash(IPaymentMethod method, decimal price)
	{
		if (method is not ShopCashPayment) return true;
		Currency.FindCoinsForAmount(price, out var exactMatch);
		return exactMatch;
	}

	private (decimal Price, decimal Tax, decimal Pretax) BuybackPriceForItem(ICharacter actor, IMerchandise merchandise, IGameItem item, decimal adjustment)
	{
		if (merchandise.MerchandiseType == MerchandiseType.Commodity && item.GetItemType<ICommodity>() is { } commodity)
		{
			var units = commodity.Weight / PricingWeightFor(merchandise);
			var quote = QuoteMerchandise(actor, merchandise, Math.Max(1, (int)Math.Ceiling(units)), actor,
				ShopDealApplicability.Buy, null, units.ToAccountingDecimal(), adjustment);
			return (quote.TotalPrice, quote.IncludedTax, quote.TotalPretaxPrice);
		}
		var calculation = QuoteMerchandise(actor, merchandise, item.Quantity, actor, ShopDealApplicability.Buy, null, null, adjustment);
		return (calculation.TotalPrice, calculation.IncludedTax, calculation.TotalPretaxPrice);
	}

    public decimal PriceForMerchandiseWeight(ICharacter actor, IMerchandise merchandise, double weight)
    {
        return PriceAndTaxForMerchandiseWeight(actor, merchandise, weight).TotalPrice;
    }

	public decimal PriceForMerchandiseWeight(ICharacter actor, IMerchandise merchandise, double weight, IPaymentMethod method)
	{
		var dealCustomer = method is LineOfCreditPayment credit && !credit.Account.IsAccountOwner(actor)
			? Gameworld.TryGetCharacter(credit.Account.AccountOwnerId, true) ?? actor : actor;
		return PriceAndTaxForMerchandiseWeight(dealCustomer, merchandise, weight, negotiatingCustomer: actor).TotalPrice;
	}

    private ShopPriceCalculation PriceAndTaxForMerchandiseWeight(ICharacter actor,
        IMerchandise merchandise, double weight, ShopDealApplicability applicability = ShopDealApplicability.Sell,
		ICharacter negotiatingCustomer = null)
    {
		var units = weight / PricingWeightFor(merchandise);
		var dealQuantity = Math.Max(1, (int)Math.Ceiling(units));
		return QuoteMerchandise(actor, merchandise, dealQuantity, negotiatingCustomer ?? actor, applicability,
			null, units.ToAccountingDecimal());
    }

    private static double PricingWeightFor(IMerchandise merchandise)
    {
        return merchandise.CommodityPricingWeight > 0.0 ? merchandise.CommodityPricingWeight : 1.0;
    }

    public (decimal Price, decimal Tax) PriceAndTaxForMerchandise(ICharacter actor, IMerchandise merchandise,
        int quantity)
    {
        IShopPriceCalculation calculation = GetPriceCalculation(actor, merchandise, quantity);
        return (calculation.TotalPrice, calculation.IncludedTax);
    }

    public (decimal TotalPrice, decimal IncludedTax, bool VolumeDealsExist) GetDetailedPriceInfo(ICharacter actor,
        IMerchandise merchandise)
    {
        IShopPriceCalculation calculation = GetPriceCalculation(actor, merchandise, 1);
        return (calculation.TotalPrice, calculation.IncludedTax, calculation.VolumeDealsExist);
    }

    public void PriceAdjustmentForMerchandise(IMerchandise merchandise, decimal oldValue, ICharacter actor)
    {
        List<IGameItem> stock = _stockedMerchandise[merchandise]
                    .SelectNotNull(x => Gameworld.TryGetItem(x))
                    .ToList();

        int quantity = stock.Sum(x => x.Quantity);
        AddTransaction(new TransactionRecord(ShopTransactionType.PriceAdjustment, Currency, this,
            actor.Location.DateTime(), actor, quantity * (merchandise.EffectivePrice - oldValue), 0.0M, merchandise));
    }

    public IEnumerable<IMerchandise> StockedMerchandise =>
        _stockedMerchandise
            .Where(x => x.Key.WillSell && x.Value.Any() &&
			            (x.Key.FreshnessPolicy?.Sale is null || this.ForPurchase(x.Key).Any()))
            .Select(x => x.Key)
            .OrderBy(x => x.Name);

    public abstract IEnumerable<IGameItem> AllStockedItems { get; }

    public abstract IEnumerable<IGameItem> StockedItems(IMerchandise merchandise);

    public void ShowDeals(ICharacter actor, ICharacter purchaser, IMerchandise merchandise = null)
    {
        actor.OutputHandler.Send(ShowDealsInternal(actor, purchaser, merchandise), false);
    }

    private string DescribeMerchandiseStock(IMerchandise merchandise,
        (int OnFloorCount, int InStockroomCount) countStock, IPerceiver voyeur)
    {
        if (merchandise.MerchandiseType != MerchandiseType.Commodity)
        {
			if (merchandise.FreshnessPolicy?.Sale is not null)
				return this.ForPurchase(merchandise).Sum(x => (long)x.Quantity).ToString("N0", voyeur);
            return (countStock.InStockroomCount + countStock.OnFloorCount).ToString("N0", voyeur);
        }

        var weight = StocktakeMerchandiseWeight(merchandise);
        var total = merchandise.FreshnessPolicy?.Sale is null ? weight.OnFloorWeight + weight.InStockroomWeight :
            PerishableStock.UsableWeight(this, merchandise);
        return Gameworld.UnitManager.DescribeExact(total,
            Framework.Units.UnitType.Mass, voyeur);
    }

    private string DescribeMerchandiseFits(IMerchandise merchandise, IPerceiver voyeur)
    {
        var fitDescriptions = this.ForPurchase(merchandise)
            .Select(x => x.GetItemType<IWearable>())
            .OfType<IWearable>()
            .Where(x => x.UsesSizing)
            .Select(x => WearableSizing.Describe(x, voyeur))
            .GroupBy(x => x)
            .OrderBy(x => x.Key, StringComparer.InvariantCultureIgnoreCase)
            .Select(x => $"{x.Count().ToString("N0", voyeur)} × {x.Key}")
            .ToList();

        return fitDescriptions.ListToString(separator: "; ");
    }

    private string DescribeMerchandisePrice(IMerchandise merchandise, decimal price, IPerceiver voyeur)
    {
        var priceText = Currency.Describe(price, CurrencyDescriptionPatternType.Short);
        return merchandise.MerchandiseType == MerchandiseType.Commodity
            ? $"{priceText} / {Gameworld.UnitManager.DescribeExact(merchandise.CommodityPricingWeight, Framework.Units.UnitType.Mass, voyeur)}"
            : priceText;
    }

    private string DescribeMerchandiseVariants(IMerchandise merchandise, IPerceiver voyeur)
    {
        return merchandise.MerchandiseType == MerchandiseType.Commodity
            ? "Weight".ColourValue()
            : merchandise.Item.IsItemType<VariableGameItemComponentProto>().ToString(voyeur);
    }

    public void ShowList(ICharacter actor, ICharacter purchaser, string keyword)
    {
        StringBuilder sb = new();
        sb.AppendLine(Name.TitleCase().Colour(Telnet.Cyan));
        sb.AppendLine($"Merchandise with keyword {keyword.ColourCommand()}:");
        Dictionary<IMerchandise, (int OnFloorCount, int InStockroomCount)> stockTake = StocktakeAllMerchandise();
        int index = 1;
        Dictionary<IMerchandise, int> merchIndexes = new();
        foreach (IMerchandise item in StockedMerchandise.OrderBy(x => x.Name))
        {
            merchIndexes[item] = index++;
        }

        if (Gameworld.GetStaticBool("DisplayTaxInShopList"))
        {
            sb.AppendLine(StringUtilities.GetTextTable(
            from merch in stockTake
            let priceInfo = GetPriceCalculation(purchaser, merch.Key, 1)
            where priceInfo.UnavailableReason is null && merch.Value.InStockroomCount + merch.Value.OnFloorCount > 0 &&
                  (merch.Key.ListDescription.Contains(keyword, StringComparison.InvariantCultureIgnoreCase) ||
                   merch.Key.Name.Contains(keyword, StringComparison.InvariantCultureIgnoreCase)) &&
                  merchIndexes.ContainsKey(merch.Key)
            orderby merch.Key.Name
            select new[]
            {
                    merchIndexes[merch.Key].ToString("N0", actor),
                    merch.Key.Name,
                    merch.Key.ListDescription.ColourObject() + StockLabel(merch.Key, null, actor),
                    DescribeMerchandiseFits(merch.Key, actor),
                    DescribeMerchandisePrice(merch.Key, priceInfo.TotalPrice, actor),
                    Currency.Describe(priceInfo.IncludedTax, CurrencyDescriptionPatternType.Short),
                    DescribeDealSummary(merch.Key, purchaser, actor, priceInfo),
                    DescribeMerchandiseVariants(merch.Key, actor),
                    DescribeMerchandiseStock(merch.Key, merch.Value, actor)
            },
            new[]
            {
                    "#",
                    "Name",
                    "Description",
                    "Fit",
                    "Price",
                    "Included Tax",
                    "Deals",
                    "Variants?",
                    "Stock"
            },
            actor.LineFormatLength,
            truncatableColumnIndex: 1,
            colour: Telnet.Yellow,
            unicodeTable: actor.Account.UseUnicode
        ));
        }
        else
        {
            sb.AppendLine(StringUtilities.GetTextTable(
            from merch in stockTake
            let priceInfo = GetPriceCalculation(purchaser, merch.Key, 1)
            where priceInfo.UnavailableReason is null && merch.Value.InStockroomCount + merch.Value.OnFloorCount > 0 &&
                  merchIndexes.ContainsKey(merch.Key)
            orderby merch.Key.Name
            select new[]
            {
                merchIndexes[merch.Key].ToString("N0", actor),
                    merch.Key.Name,
                    merch.Key.ListDescription.ColourObject() + StockLabel(merch.Key, null, actor),
                    DescribeMerchandiseFits(merch.Key, actor),
                    DescribeMerchandisePrice(merch.Key, priceInfo.TotalPrice, actor),
                    DescribeDealSummary(merch.Key, purchaser, actor, priceInfo),
                    DescribeMerchandiseVariants(merch.Key, actor),
                    DescribeMerchandiseStock(merch.Key, merch.Value, actor)
            },
            new[]
            {
                    "#",
                    "Name",
                    "Description",
                    "Fit",
                    "Price",
                    "Deals",
                    "Variants?",
                    "Stock"
            },
            actor.LineFormatLength,
            truncatableColumnIndex: 1,
            colour: Telnet.Yellow,
            unicodeTable: actor.Account.UseUnicode
        ));
        }


        if (actor != purchaser)
        {
            sb.AppendLine(
                $"Note: Showing prices for an individual other than yourself. Only valid when using their account."
                    .Colour(Telnet.Red));
        }

        if (Merchandises.Any(x => x.WillBuy))
        {
            sb.AppendLine($"Use {"list buying".ColourCommand()} to see what you can sell here.");
        }

        sb.AppendLine($"Note: Use the {"deals".ColourCommand()} command to follow up on any deals in place.");
        sb.AppendLine(
            $"Note: Use the {"list variants <item>".ColourCommand()} command to view any variants (e.g. colours) available if desired.");
        actor.OutputHandler.Send(sb.ToString(), false);
        return;
    }

    public void ShowList(ICharacter actor, ICharacter purchaser, IMerchandise merchandise = null)
    {
        if (merchandise is { WillSell: false })
        {
            actor.OutputHandler.Send("The shop does not offer that item for sale.");
            return;
        }

        Dictionary<IMerchandise, (int OnFloorCount, int InStockroomCount)> stockTake = StocktakeAllMerchandise();
        StringBuilder sb = new();
        sb.AppendLine(Name.TitleCase().Colour(Telnet.Cyan));
        Dictionary<IMerchandise, int> merchIndexes = new();
        int index = 1;
        foreach (IMerchandise item in StockedMerchandise.OrderBy(x => x.Name))
        {
            merchIndexes[item] = index++;
        }

        if (merchandise == null)
        {
            if (Gameworld.GetStaticBool("DisplayTaxInShopList"))
            {
                sb.AppendLine(StringUtilities.GetTextTable(
                from merch in stockTake
                let priceInfo = GetPriceCalculation(purchaser, merch.Key, 1)
                where priceInfo.UnavailableReason is null && merch.Value.InStockroomCount + merch.Value.OnFloorCount > 0
                      && merchIndexes.ContainsKey(merch.Key)
                orderby merch.Key.Name
                select new[]
                {
                    merchIndexes[merch.Key].ToString("N0", actor),
                    merch.Key.Name,
                    merch.Key.ListDescription.ColourObject() + StockLabel(merch.Key, null, actor),
                    DescribeMerchandiseFits(merch.Key, actor),
                    DescribeMerchandisePrice(merch.Key, priceInfo.TotalPrice, actor),
                    Currency.Describe(priceInfo.IncludedTax, CurrencyDescriptionPatternType.Short),
                    DescribeDealSummary(merch.Key, purchaser, actor, priceInfo),
                    DescribeMerchandiseVariants(merch.Key, actor),
                    DescribeMerchandiseStock(merch.Key, merch.Value, actor)
                },
                new[]
                {
                    "#",
                    "Name",
                    "Description",
                    "Fit",
                    "Price",
                    "Included Tax",
                    "Deals",
                    "Variants?",
                    "Stock"
                },
                actor.LineFormatLength,
                truncatableColumnIndex: 1,
                colour: Telnet.Yellow,
                unicodeTable: actor.Account.UseUnicode
            ));
            }
            else
            {
                sb.AppendLine(StringUtilities.GetTextTable(
                from merch in stockTake
                let priceInfo = GetPriceCalculation(purchaser, merch.Key, 1)
                where priceInfo.UnavailableReason is null && merch.Value.InStockroomCount + merch.Value.OnFloorCount > 0 &&
                      merchIndexes.ContainsKey(merch.Key)
                orderby merch.Key.Name
                select new[]
                {
                    merchIndexes[merch.Key].ToString("N0", actor),
                    merch.Key.Name,
                    merch.Key.ListDescription.ColourObject() + StockLabel(merch.Key, null, actor),
                    DescribeMerchandiseFits(merch.Key, actor),
                    DescribeMerchandisePrice(merch.Key, priceInfo.TotalPrice, actor),
                    DescribeDealSummary(merch.Key, purchaser, actor, priceInfo),
                    DescribeMerchandiseVariants(merch.Key, actor),
                    DescribeMerchandiseStock(merch.Key, merch.Value, actor)
                },
                new[]
                {
                    "#",
                    "Name",
                    "Description",
                    "Fit",
                    "Price",
                    "Deals",
                    "Variants?",
                    "Stock"
                },
                actor.LineFormatLength,
                truncatableColumnIndex: 1,
                colour: Telnet.Yellow,
                unicodeTable: actor.Account.UseUnicode
            ));
            }


            if (actor != purchaser)
            {
                sb.AppendLine(
                    $"Note: Showing prices for an individual other than yourself. Only valid when using their account."
                        .Colour(Telnet.Red));
            }

            if (Merchandises.Any(x => x.WillBuy))
            {
                sb.AppendLine($"Use {"list buying".ColourCommand()} to see what you can sell here.");
            }

            sb.AppendLine($"Note: Use the {"deals".ColourCommand()} command to follow up on any deals in place.");
            sb.AppendLine(
                $"Note: Use the {"list variants <item>".ColourCommand()} command to view any variants (e.g. colours) available if desired.");
            actor.OutputHandler.Send(sb.ToString(), false);
            return;
        }

        sb.AppendLine($"Variants for merchandise {merchandise.ListDescription.Colour(Telnet.BoldMagenta)}:");
		IEnumerable<IGameItem> stock = this.ForPurchase(merchandise);
        foreach (IGameItem item in stock)
        {
            sb.AppendLine($"\t{item.HowSeen(actor, flags: PerceiveIgnoreFlags.IgnoreCanSee)}{StockLabel(merchandise, item, actor)}");
        }

        actor.OutputHandler.Send(sb.ToString(), false);
    }

    protected abstract void ShowInfo(ICharacter actor, StringBuilder sb);

    public void ShowInfo(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine($"This is a shop, called {Name.TitleCase().Colour(Telnet.Cyan)}.");
        sb.AppendLine(
            $"The shop is currently {(IsTrading ? "open".Colour(Telnet.Green) : "closed".Colour(Telnet.Red))}.");

        if (IsProprietor(actor))
        {
            sb.AppendLine("You are a proprietor of this store.");
        }
        else if (IsManager(actor))
        {
            sb.AppendLine("You are a manager of this store.");
        }
        else if (IsEmployee(actor))
        {
            sb.AppendLine("You are an employee of this store.");
        }

        if (IsEmployee(actor) || actor.IsAdministrator())
        {
            if (BankAccount is null)
            {
                sb.AppendLine("This shop does not have a bank account.");
            }
            else
            {
                sb.AppendLine(
                    $"This shop uses the bank account {BankAccount.AccountReference.ColourValue()} for transactions.");
            }

            sb.AppendLine($"Minimum Float to Buy Items: {Currency.Describe(MinimumFloatToBuyItems, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
            sb.AppendLine($"Autopay Taxes: {AutoPayTaxes.ToColouredString()}");
            sb.AppendLine($"Market for Pricing: {MarketForPricingPurposes?.Name.ColourValue() ?? "None".Colour(Telnet.Red)}");
        }

        if (IsProprietor(actor) || actor.IsAdministrator())
        {
            sb.AppendLine(
                $"The CanShopProg is set to {(CanShopProg != null ? $"#{CanShopProg.Id.ToString("N0", actor)} {CanShopProg.FunctionName}".FluentTagMXP("send", $"href='show prog {CanShopProg.Id}'") : "None".Colour(Telnet.Red))}.");
            sb.AppendLine(
                $"The WhyCannotShopProg is set to {(WhyCannotShopProg != null ? $"#{WhyCannotShopProg.Id.ToString("N0", actor)} {WhyCannotShopProg.FunctionName}".FluentTagMXP("send", $"href='show prog {CanShopProg.Id}'") : "None".Colour(Telnet.Red))}.");
        }

        if (IsManager(actor) || actor.IsAdministrator())
        {
            sb.AppendLine($"Total Taxes Owing: {EconomicZone.Currency.Describe(EconomicZone.OutstandingTaxesForShop(this), CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
            CheckFloat();
            sb.AppendLine($"Float: {EconomicZone.Currency.Describe(ExpectedCashBalance, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
            sb.AppendLine($"Shop Cash Balance: {Currency.Describe(CashBalance, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
            sb.AppendLine($"Virtual Cash Ledger: {Currency.Describe(VirtualCashLedger.Balance(this, Currency), CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
            sb.AppendLine($"In Registers: {EconomicZone.Currency.Describe(GetCurrencyPilesForShop().Sum(x => x.TotalValue), CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
        }

        if (actor.IsAdministrator())
        {
            sb.AppendLine();
            sb.AppendLine("Employees:");
            sb.AppendLine(this.ActiveEmploymentContractsTable(actor));
        }

        foreach (ICharacter ch in EmployeesOnDuty)
        {
            if (IsEmployee(actor) || actor.IsAdministrator())
            {
                string tag = "";
                if (IsProprietor(ch))
                {
                    tag = " [proprietor]".Colour(Telnet.BoldWhite);
                }
                else if (IsManager(ch))
                {
                    tag = " [manager]".Colour(Telnet.BoldCyan);
                }

                sb.AppendLine(
                    $"{ch.HowSeen(actor, true, flags: PerceiveIgnoreFlags.IgnoreSelf)}{tag} is currently on duty.");
            }
            else
            {
                sb.AppendLine(
                    $"{ch.HowSeen(actor, true, flags: PerceiveIgnoreFlags.IgnoreSelf)} is currently on duty.");
            }
        }

        ShowInfo(actor, sb);
        actor.OutputHandler.Send(sb.ToString());
    }

    public abstract (int OnFloorCount, int InStockroomCount) StocktakeMerchandise(IMerchandise whichMerchandise);

    public virtual (double OnFloorWeight, double InStockroomWeight) StocktakeMerchandiseWeight(IMerchandise whichMerchandise)
    {
        var total = StockedItems(whichMerchandise)
                    .Sum(x => x.GetItemType<ICommodity>()?.Weight ?? 0.0);
        return (0.0, total);
    }

    public Dictionary<IMerchandise, (int OnFloorCount, int InStockroomCount)> StocktakeAllMerchandise()
    {
        CheckFloat();
        Dictionary<IMerchandise, (int OnFloorCount, int InStockroomCount)> dictionary = new();
        foreach (IMerchandise merch in Merchandises)
        {
            dictionary[merch] = StocktakeMerchandise(merch);
        }

        return dictionary;
    }

    public abstract IReadOnlyDictionary<ICurrencyPile, Dictionary<ICoin, int>> GetCurrencyForShop(decimal amount);
    public abstract void AddCurrencyToShop(IGameItem currencyPile);
    public abstract IEnumerable<ICurrencyPile> GetCurrencyPilesForShop();
    public abstract void CheckFloat();

    public bool IsWelcomeCustomer(ICharacter customer)
    {
        return CanShopProg?.Execute<bool?>(customer, null, new List<string>()) != false;
    }

    #region  Building Commands
    public bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopSpeech().ToLowerInvariant())
        {
			case "haggle":
			case "haggling":
				return BuildingCommandHaggle(actor, command);
            case "can":
            case "canprog":
            case "can_prog":
            case "can prog":
            case "prog":
                return BuildingCommandCanProg(actor, command);
            case "trading":
            case "open":
            case "trades":
                return BuildingCommandTrading(actor);
            case "name":
            case "rename":
                return BuildingCommandName(actor, command);
            case "buyfloat":
            case "minbuyfloat":
            case "minfloat":
                return BuildingCommandBuyFloat(actor, command);
            case "market":
                return BuildingCommandMarket(actor, command);
            case "autopay":
            case "autopaytaxes":
                return BuildingCommandAutopayTaxes(actor);
            default:
                actor.OutputHandler.Send(@"Valid options for this command are as follows:

#3name <name>#0 - renames this shop
#3can <prog> <whyprog>#0 - sets a prog that determines who can shop here and a prog to give an error reason
#3trading#0 - toggles whether this shop is trading
#3market <which>#0 - sets a market to draw pricing multipliers from
#3market none#0 - clears the market pricing
#3minfloat <amount>#0 - sets the minimum float for the shop to buy anything".SubstituteANSIColour());
                return false;
        }
    }

    private bool BuildingCommandAutopayTaxes(ICharacter actor)
    {
        AutoPayTaxes = !AutoPayTaxes;
        Changed = true;
        actor.OutputHandler.Send($"This shop will {AutoPayTaxes.NowNoLonger()} automatically pay its taxes.");
        return true;
    }

    private bool BuildingCommandMarket(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("You must either specify a market, or #3none#0 to remove any market.".SubstituteANSIColour());
            return false;
        }

        if (command.SafeRemainingArgument.EqualToAny("none", "delete", "remove"))
        {
            MarketForPricingPurposes = null;
            Changed = true;
            actor.OutputHandler.Send("This shop will no longer use a market for pricing purposes.");
            return false;
        }

        IMarket market = Gameworld.Markets.GetByIdOrName(command.SafeRemainingArgument);
        if (market is null)
        {
            actor.OutputHandler.Send("There is no such market.");
            return false;
        }

        if (market.EconomicZone != EconomicZone)
        {
            actor.OutputHandler.Send("You cannot link to a market with a different economic zone.");
            return false;
        }

        MarketForPricingPurposes = market;
        Changed = true;
        actor.OutputHandler.Send($"This shop will now use the {market.Name.ColourValue()} market for price multipliers on all non-exempted stock.");
        return true;
    }

    private bool BuildingCommandBuyFloat(ICharacter actor, StringStack command)
    {
        if (command.IsFinished || !Currency.TryGetBaseCurrency(command.SafeRemainingArgument, out decimal amount))
        {
            actor.OutputHandler.Send("You must enter a valid amount of currency.");
            return false;
        }

        MinimumFloatToBuyItems = amount;
        Changed = true;
        actor.OutputHandler.Send($"This shop will no longer buy any items when its cash float is below {Currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}.");
        return true;
    }

    private bool BuildingCommandName(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What name do you want to give to this shop?");
            return false;
        }

        _name = command.SafeRemainingArgument.TitleCase();
        Changed = true;
        actor.OutputHandler.Send($"This shop is now called {_name.ColourName()}.");
        return true;
    }

    private bool BuildingCommandTrading(ICharacter actor)
    {
        IsTrading = !IsTrading;
        Changed = true;
        actor.OutputHandler.Send($"This store is {(IsTrading ? "now" : "no longer")} trading.");
        return true;
    }

    private bool BuildingCommandCanProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "You must specify a prog that returns a boolean and accepts a character, a number and a text collection.");
            return false;
        }

        IFutureProg prog = long.TryParse(command.PopSpeech(), out long value)
            ? Gameworld.FutureProgs.Get(value)
            : Gameworld.FutureProgs.GetByName(command.Last);
        if (prog == null)
        {
            actor.OutputHandler.Send("There is no such prog.");
            return false;
        }

        if (!prog.ReturnType.CompatibleWith(ProgVariableTypes.Boolean))
        {
            actor.OutputHandler.Send("You must specify a prog that returns a boolean value.");
            return false;
        }

        if (!prog.MatchesParameters(new[]
            {
                ProgVariableTypes.Character, ProgVariableTypes.Number,
                ProgVariableTypes.Text | ProgVariableTypes.Collection
            }))
        {
            actor.OutputHandler.Send(
                "You must specify a prog that accepts a character, a number and a text collection.");
            return false;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "You must also supply a prog that returns text (an error message) and accepts a character, a number and a text collection.");
            return false;
        }

        IFutureProg why = long.TryParse(command.PopSpeech(), out value)
            ? Gameworld.FutureProgs.Get(value)
            : Gameworld.FutureProgs.GetByName(command.Last);
        if (why == null)
        {
            actor.OutputHandler.Send("There is no such prog (for the 'why' argument).");
            return false;
        }

        if (!why.ReturnType.CompatibleWith(ProgVariableTypes.Text))
        {
            actor.OutputHandler.Send("You must specify a 'why' prog that returns a text value.");
            return false;
        }

        if (!why.MatchesParameters(new[]
            {
                ProgVariableTypes.Character, ProgVariableTypes.Number,
                ProgVariableTypes.Text | ProgVariableTypes.Collection
            }))
        {
            actor.OutputHandler.Send(
                "You must specify a 'why' prog that accepts a character, a number and a text collection.");
            return false;
        }

        _canShopProg = prog;
        _whyCannotShopProg = why;
        Changed = true;
        actor.OutputHandler.Send(
            $"This shop will now use the {_canShopProg.MXPClickableFunctionNameWithId()} prog to determine who can shop here and the {_whyCannotShopProg.MXPClickableFunctionNameWithId()} prog to deliver an error message to those who can't.");
        return true;
    }
    #endregion
    public void Delete()
    {
        using (new FMDB())
        {
            if (_id != 0)
            {
                if (this is Restaurant restaurant)
                {
                    restaurant.StopService();
                }

                Changed = false;
                Gameworld.SaveManager.Abort(this);
                Gameworld.Destroy(this);
                Gameworld.SaveManager.Flush();
                Models.Shop dbitem = FMDB.Context.Shops.Find(Id);
                if (dbitem != null)
                {
                    FMDB.Context.Shops.Remove(dbitem);
                    FMDB.Context.SaveChanges();
                }
            }
        }
    }

    #region IFutureProgVariable Implementation

    public ProgVariableTypes Type => ProgVariableTypes.Shop;
    public object GetObject => this;

    public virtual IProgVariable GetProperty(string property)
    {
        switch (property.ToLowerInvariant())
        {
            case "id":
                return new NumberVariable(Id);
            case "name":
                return new TextVariable(Name);
            case "merchandise":
                return new CollectionVariable(Merchandises.ToList(), ProgVariableTypes.Merchandise);
            case "shopfront":
                return new CollectionVariable(new List<IRoom>(), ProgVariableTypes.Location);
            case "storeroom":
                return new NullVariable(ProgVariableTypes.Location);
            case "workshop":
                return new NullVariable(ProgVariableTypes.Location);
            case "tills":
                return new CollectionVariable(new List<IGameItem>(), ProgVariableTypes.Item);
            case "employees":
                return new CollectionVariable(_employeeRecords.Select(x => x.EmployeeCharacterId).ToList(),
                    ProgVariableTypes.Number);
            case "employeesonduty":
                return new CollectionVariable(EmployeesOnDuty.ToList(), ProgVariableTypes.Character);
            case "managers":
                return new CollectionVariable(
                    _employeeRecords.Where(x => x.IsManager).Select(x => x.EmployeeCharacterId).ToList(),
                    ProgVariableTypes.Number);
            case "proprietors":
                return new CollectionVariable(
                    _employeeRecords.Where(x => x.IsProprietor).Select(x => x.EmployeeCharacterId).ToList(),
                    ProgVariableTypes.Number);
            case "stock":
                return new CollectionVariable(Merchandises.SelectMany(x => StockedItems(x)).ToList(),
                    ProgVariableTypes.Item);
        }

        throw new ApplicationException("Invalid property in Shop.GetProperty");
    }

    private static ProgVariableTypes DotReferenceHandler(string property)
    {
        switch (property.ToLowerInvariant())
        {
            case "id":
                return ProgVariableTypes.Number;
            case "name":
                return ProgVariableTypes.Text;
            case "merchandise":
                return ProgVariableTypes.Collection | ProgVariableTypes.Merchandise;
            case "shopfront":
                return ProgVariableTypes.Collection | ProgVariableTypes.Location;
            case "storeroom":
                return ProgVariableTypes.Location;
            case "workshop":
                return ProgVariableTypes.Location;
            case "tills":
                return ProgVariableTypes.Collection | ProgVariableTypes.Item;
            case "employees":
                return ProgVariableTypes.Collection | ProgVariableTypes.Number;
            case "employeesonduty":
                return ProgVariableTypes.Collection | ProgVariableTypes.Character;
            case "managers":
                return ProgVariableTypes.Collection | ProgVariableTypes.Number;
            case "proprietors":
                return ProgVariableTypes.Collection | ProgVariableTypes.Number;
            case "stock":
                return ProgVariableTypes.Collection | ProgVariableTypes.Item;
        }

        return ProgVariableTypes.Error;
    }

    private static IReadOnlyDictionary<string, ProgVariableTypes> DotReferenceHandler()
    {
        return new Dictionary<string, ProgVariableTypes>(StringComparer.InvariantCultureIgnoreCase)
        {
            { "id", ProgVariableTypes.Number },
            { "name", ProgVariableTypes.Text },
            { "merchandise", ProgVariableTypes.Collection | ProgVariableTypes.Merchandise },
            { "shopfront", ProgVariableTypes.Collection | ProgVariableTypes.Location },
            { "storeroom", ProgVariableTypes.Location },
            { "workshop", ProgVariableTypes.Location },
            { "tills", ProgVariableTypes.Collection | ProgVariableTypes.Item },
            { "employees", ProgVariableTypes.Collection | ProgVariableTypes.Number },
            { "employeesonduty", ProgVariableTypes.Collection | ProgVariableTypes.Character },
            { "managers", ProgVariableTypes.Collection | ProgVariableTypes.Number },
            { "proprietors", ProgVariableTypes.Collection | ProgVariableTypes.Number },
            { "stock", ProgVariableTypes.Collection | ProgVariableTypes.Item }
        };
    }

    private static IReadOnlyDictionary<string, string> DotReferenceHelp()
    {
        return new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
        {
            { "id", "" },
            { "name", "" },
            { "merchandise", "" },
            { "shopfront", "" },
            { "storeroom", "" },
            { "workshop", "" },
            { "tills", "" },
            { "employees", "" },
            { "employeesonduty", "" },
            { "managers", "" },
            { "proprietors", "" },
            { "stock", "" }
        };
    }

    public static void RegisterFutureProgCompiler()
    {
        ProgVariable.RegisterDotReferenceCompileInfo(ProgVariableTypes.Shop, DotReferenceHandler(),
            DotReferenceHelp());
    }

    #endregion
}
