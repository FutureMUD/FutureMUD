using JetBrains.Annotations;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MudSharp.Economy;

public interface IShop : IFrameworkItem, ISaveable, IProgVariable, IEmploymentHost
{
	HaggleSettings Haggling { get; }
    decimal CashBalance { get; set; }
    decimal ExpectedCashBalance { get; set; }
    IEconomicZone EconomicZone { get; set; }
    ICurrency Currency { get; set; }
    decimal MinimumFloatToBuyItems { get; }
    bool AutoPayTaxes { get; }

    IEnumerable<ITransactionRecord> TransactionRecords { get; }
    IEnumerable<IEmployeeRecord> EmployeeRecords { get; }
    bool IsEmployee(ICharacter actor);
    bool IsManager(ICharacter actor);
    bool IsProprietor(ICharacter actor);
    bool IsClockedIn(ICharacter actor);
    IEnumerable<ICharacter> EmployeesOnDuty { get; }
    IEnumerable<IMerchandise> Merchandises { get; }
    IEnumerable<IShopDeal> Deals { get; }
    [CanBeNull] IBankAccount BankAccount { get; set; }
    void CheckFloat();
    IEnumerable<IRoom> CurrentLocations { get; }
    IEnumerable<ILineOfCreditAccount> LineOfCreditAccounts { get; }
    void AddLineOfCredit(ILineOfCreditAccount account);
    void RemoveLineOfCredit(ILineOfCreditAccount account);

    bool IsTrading { get; }
    void ToggleIsTrading();
    [CanBeNull] IMarket MarketForPricingPurposes { get; }

    IReadOnlyDictionary<ICurrencyPile, Dictionary<ICoin, int>> GetCurrencyForShop(decimal amount);
    IEnumerable<ICurrencyPile> GetCurrencyPilesForShop();
    decimal AvailableCashFromAllSources();
    void TakeCashFromAllSources(decimal amount, string paymentReference);
    void AddCurrencyToShop(IGameItem currencyPile);
    bool IsReadyToDoBusiness { get; }

    #region AI Related Properties
    /// <summary>
    /// Prog Returns True, takes Character, Number, Tags as a parameter
    /// </summary>
    IFutureProg CanShopProg { get; set; }

    /// <summary>
    /// Prog Returns Text, takes Character, Number, Tags as a parameter
    /// </summary>
    IFutureProg WhyCannotShopProg { get; set; }
    #endregion

    void AddEmployee(ICharacter actor);
    void RemoveEmployee(IEmployeeRecord employee);
    void RemoveEmployee(ICharacter actor);
    void ClearEmployees();
    void EmployeeClockIn(ICharacter actor);
    void EmployeeClockOut(ICharacter actor);
    void SetManager(ICharacter actor, bool isManager);
    void SetProprietor(ICharacter actor, bool isProprietor);
    void AddMerchandise(IMerchandise merchandise);
    void RemoveMerchandise(IMerchandise merchandise);
    void AddDeal(IShopDeal deal);
    void RemoveDeal(IShopDeal deal);
    (int OnFloorCount, int InStockroomCount) StocktakeMerchandise(IMerchandise whichMerchandise);
    (double OnFloorWeight, double InStockroomWeight) StocktakeMerchandiseWeight(IMerchandise whichMerchandise);
    Dictionary<IMerchandise, (int OnFloorCount, int InStockroomCount)> StocktakeAllMerchandise();
    void AddTransaction(ITransactionRecord record);

    void AddToStock(ICharacter actor, IGameItem item, IMerchandise merch);
    /// <summary>Tracks a split of existing displayed stock without recording newly acquired goods.</summary>
    void RegisterStockItemSplit(IGameItem source, IGameItem split);
    /// <summary>Tracks an absorbed display pile without recording missing goods.</summary>
    void RegisterStockItemMerge(IGameItem target, IGameItem absorbed);
    void DisposeFromStock(ICharacter actor, IGameItem item);
    void LoseFromStock(ICharacter actor, IGameItem item);
    /// <summary>Stock available to retail customers. Use StockedItems for internal inventory.</summary>
    IEnumerable<IMerchandise> StockedMerchandise { get; }
    IEnumerable<IGameItem> AllStockedItems { get; }
    IEnumerable<IGameItem> StockedItems(IMerchandise merchandise);

    IEnumerable<(IGameItem Item, IMerchandise Merchandise, decimal Price)> AllMerchandiseForVirtualShoppers { get; }
#nullable enable annotations
    void BuyVirtualShopper(IMerchandise merchandise, IGameItem item, int quantity, IShopper? shopper = null);
    /// <summary>Settle a currently stocked sale only if its actual quote fits the maximum price.</summary>
    bool TryBuyVirtualShopper(IMerchandise merchandise, IGameItem item, int quantity, decimal maximumPrice,
        int protectedStock, IShopper? shopper, out decimal price);
	/// <summary>Buy one priced mass from a single sale pile, leaving at least the requested number of whole units.</summary>
	bool TryBuyVirtualCommodityUnit(IMerchandise merchandise, IGameItem pile, double pricingWeight, decimal maximumPrice,
		int protectedUnits, IShopper? shopper, out decimal price);
#nullable restore annotations

    (bool Truth, string Reason) CanBuy(ICharacter actor, IMerchandise merchandise, int quantity, IPaymentMethod method, string extraArguments = null);
    (bool Truth, string Reason) CanBuyExact(ICharacter actor, IMerchandise merchandise, int quantity, IPaymentMethod method, IEnumerable<IGameItem> exactStockItems);
    (bool Truth, string Reason) CanBuyCommodityWeight(ICharacter actor, IMerchandise merchandise, double weight, IPaymentMethod method, IEnumerable<IGameItem> exactStockItems);
    IEnumerable<IGameItem> Buy(ICharacter actor, IMerchandise merchandise, int quantity, IPaymentMethod method, string extraArguments = null);
    IEnumerable<IGameItem> BuyExact(ICharacter actor, IMerchandise merchandise, int quantity, IPaymentMethod method, IEnumerable<IGameItem> exactStockItems);
    IEnumerable<IGameItem> BuyCommodityWeight(ICharacter actor, IMerchandise merchandise, double weight, IPaymentMethod method, IEnumerable<IGameItem> exactStockItems);
    (decimal Price, IEnumerable<IGameItem> Items) PreviewBuy(ICharacter actor, IMerchandise merchandise, int quantity, IPaymentMethod method, string extraArguments = null);
    IShopPriceCalculation GetPriceCalculation(ICharacter actor, IMerchandise merchandise, int quantity, ShopDealApplicability applicability = ShopDealApplicability.Sell);
	IShopPriceCalculation GetPriceCalculation(ICharacter actor, IMerchandise merchandise, int quantity, ICharacter negotiatingCustomer, ShopDealApplicability applicability = ShopDealApplicability.Sell);
    decimal PriceForMerchandise(ICharacter actor, IMerchandise merchandise, int quantity);
    decimal PriceForMerchandiseWeight(ICharacter actor, IMerchandise merchandise, double weight);
	decimal PriceForMerchandiseWeight(ICharacter actor, IMerchandise merchandise, double weight, IPaymentMethod method);
    (decimal TotalPrice, decimal IncludedTax, bool VolumeDealsExist) GetDetailedPriceInfo(ICharacter actor, IMerchandise merchandise);
    (bool Truth, string Reason) CanSell(ICharacter actor, IMerchandise merchandise, IPaymentMethod method, IGameItem item);
    void Sell(ICharacter actor, IMerchandise merchandise, IPaymentMethod method, IGameItem item);
    void SortItemToStorePhysicalLocation(IGameItem item, IMerchandise merchandise, IGameItem container);

    void PriceAdjustmentForMerchandise(IMerchandise merchandise, decimal oldValue, ICharacter actor);
    IEnumerable<IGameItem> DoAutoRestockForMerchandise(IMerchandise merchandise, List<(IGameItem Item, IGameItem Container)> purchasedItems = null);
    IEnumerable<IGameItem> DoAutostockForMerchandise(IMerchandise merchandise);
    IEnumerable<IGameItem> DoAutostockAllMerchandise();
    bool IsWelcomeCustomer(ICharacter customer);

    void ShowDeals(ICharacter actor, ICharacter purchaser, IMerchandise merchandise = null);
    void ShowList(ICharacter actor, ICharacter purchaser, IMerchandise merchandise = null);
    void ShowList(ICharacter actor, ICharacter purchaser, string keyword);
    /// <summary>Shows the shop's purchase offers and remaining demand to a prospective seller.</summary>
    void ShowBuyingList(ICharacter actor, string keyword);
    void ShowInfo(ICharacter actor);

    bool BuildingCommand(ICharacter actor, StringStack command);
    void Delete();

    void PostLoadInitialisation();
}
