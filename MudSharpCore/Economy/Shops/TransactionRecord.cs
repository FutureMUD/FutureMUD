using JetBrains.Annotations;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Framework.Save;
using MudSharp.Models;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Shops;

public class TransactionRecord : LateInitialisingItem, ITransactionRecord
{
    private readonly string _salesTaxEvidence;

    public override string FrameworkItemType => "TransactionRecord";

    public override void Save()
    {
        ShopTransactionRecord dbitem = FMDB.Context.ShopTransactionRecords.Find(Id);
        dbitem.MudDateTime = MudDateTime.GetDateTimeString();
        dbitem.RealDateTime = RealDateTime;
        dbitem.Tax = Tax;
        dbitem.SalesTaxEvidence = _salesTaxEvidence;
        dbitem.PretaxValue = PretaxValue;
        dbitem.ThirdPartyId = ThirdPartyId;
        dbitem.ShopId = Shop.Id;
        dbitem.TransactionType = (int)TransactionType;
        dbitem.CurrencyId = Currency.Id;
        dbitem.MerchandiseId = Merchandise?.Id;
		dbitem.StockItemId = StockItemId;
		dbitem.StockQuantity = StockQuantity;
        Changed = false;
    }

    public override object DatabaseInsert()
    {
        ShopTransactionRecord dbitem = new();
        FMDB.Context.ShopTransactionRecords.Add(dbitem);

        dbitem.CurrencyId = Currency.Id;
        dbitem.MudDateTime = MudDateTime.GetDateTimeString();
        dbitem.RealDateTime = RealDateTime;
        dbitem.PretaxValue = PretaxValue;
        dbitem.Tax = Tax;
        dbitem.SalesTaxEvidence = _salesTaxEvidence;
        dbitem.ThirdPartyId = ThirdPartyId;
        dbitem.ShopId = Shop.Id;
        dbitem.TransactionType = (int)TransactionType;
        dbitem.MerchandiseId = Merchandise?.Id;
		dbitem.StockItemId = StockItemId;
		dbitem.StockQuantity = StockQuantity;
        return dbitem;
    }

    public override void SetIDFromDatabase(object dbitem)
    {
        _id = ((Models.ShopTransactionRecord)dbitem).Id;
    }

    public TransactionRecord(ShopTransactionType type, ICurrency currency, IShop shop, MudDateTime mudtime,
        ICharacter thirdparty, decimal pretaxvalue, decimal tax, IMerchandise merchandise, bool? taxable = null)
    {
        Gameworld = shop.Gameworld;
        Gameworld.SaveManager.AddInitialisation(this);
        TransactionType = type;
        Currency = currency;
        Shop = shop;
        EconomicZone = shop.EconomicZone;
        MudDateTime = mudtime;
        RealDateTime = FinancialPeriod.StoredUtcSecond(DateTime.UtcNow);
        ThirdPartyId = thirdparty?.Id;
        PretaxValue = pretaxvalue;
        Tax = tax;
        Merchandise = merchandise;
        if (type is ShopTransactionType.Sale or ShopTransactionType.Refund && EconomicZone.UsesSalesTaxReturns(shop.Id))
        {
            _salesTaxEvidence = Returns.CheckoutEvidence.Capture(merchandise?.ListDescription, tax, taxable);
        }
    }

    public TransactionRecord(Models.ShopTransactionRecord record, IShop shop, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _id = record.Id;
        TransactionType = (ShopTransactionType)record.TransactionType;
        Shop = shop;
        EconomicZone = shop.EconomicZone;
        Currency = gameworld.Currencies.Get(record.CurrencyId);
        MudDateTime = MudDateTime.FromStoredStringOrFallback(record.MudDateTime, gameworld,
            StoredMudDateTimeFallback.CurrentDateTime, "ShopTransactionRecord", record.Id, null, "MudDateTime");
        RealDateTime = record.RealDateTime;
        ThirdPartyId = record.ThirdPartyId;
		StockItemId = record.StockItemId;
		StockQuantity = record.StockQuantity;
        PretaxValue = record.PretaxValue;
        Tax = record.Tax;
        _salesTaxEvidence = record.SalesTaxEvidence;
        Merchandise = shop.Merchandises.Get(record.MerchandiseId ?? 0L);
    }

    public ShopTransactionType TransactionType { get; private set; }
    public ICurrency Currency { get; private set; }
    public decimal PretaxValue { get; private set; }
    public decimal Tax { get; private set; }
    public IShop Shop { get; private set; }
    public IEconomicZone EconomicZone { get; private set; }
    public long? ThirdPartyId { get; private set; }
	public long? StockItemId { get; init; }
	public int? StockQuantity { get; init; }
    public DateTime RealDateTime { get; private set; }
    public MudDateTime MudDateTime { get; private set; }
    public IMerchandise Merchandise { get; set; }

    public decimal NetValue
    {
        get
        {
            switch (TransactionType)
            {
                case ShopTransactionType.Sale:
                    return PretaxValue;
                case ShopTransactionType.Refund:
                    return PretaxValue;
                case ShopTransactionType.Restock:
                    return -1 * PretaxValue;
                case ShopTransactionType.Stock:
                    return PretaxValue;
                case ShopTransactionType.Purchase:
                    return PretaxValue;
                case ShopTransactionType.StockLoss:
                    return -1 * PretaxValue;
                case ShopTransactionType.StockRemoval:
                    return PretaxValue;
                case ShopTransactionType.PriceAdjustment:
                    return PretaxValue;
                case ShopTransactionType.Deposit:
                case ShopTransactionType.Withdrawal:
                case ShopTransactionType.AccessCashDraw:
                case ShopTransactionType.TaxPayment:
				case ShopTransactionType.Spoilage:
				case ShopTransactionType.Salvage:
                    return 0.0M;
                default:
                    return 0.0M;
            }
        }
    }
}
