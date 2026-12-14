using MudSharp.Economy.Currency;
using MudSharp.GameItems;
using MudSharp.Construction;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.Economy.Payment;

/// <summary>
/// A Cash payment type designed to be used with a shop
/// </summary>
public class ShopCashPayment : CashPayment, IShopCheckoutPayment
{
    public string PaymentFailureMessage => "Your coins cannot cover the price and produce exact change.";

    public ShopCashPayment(ICurrency currency, IShop shop, ICharacter actor) : base(currency, actor)
    {
        Shop = shop;
    }

    public IShop Shop { get; set; }

    public override void TakePayment(decimal price)
    {
        if (!TryTakePayment(price))
        {
            throw new InvalidOperationException("The available coins cannot settle the price and change exactly.");
        }
    }

    public bool TryTakePayment(decimal price)
    {
        if (price == 0M) return true;
        if (price < 0M) return false;

        var currency = Actor.Body.ExternalItems.RecursiveGetItems<ICurrencyPile>(true);
        var targetCoins = Currency.FindCurrency(currency, price);
        var value = targetCoins.Sum(x => x.Value.Sum(y => y.Value * y.Key.Value));
        var change = value - price;
        if (change < 0M) return false;
        Dictionary<ICoin, int> changeCoins = new();
        if (change > 0M)
        {
            changeCoins = Currency.FindCoinsForAmount(change, out var exact);
            if (!exact) return false;
        }
        var containers = targetCoins.SelectNotNull(x => x.Key.Parent.ContainedIn).Distinct().ToList();
        foreach (KeyValuePair<ICurrencyPile, Dictionary<ICoin, int>> item in targetCoins.Where(item =>
                     !item.Key.RemoveCoins(item.Value.Select(x => Tuple.Create(x.Key, x.Value)))))
        {
            item.Key.Parent.Delete();
        }

        Counter<ICoin> counter = new();
        foreach (KeyValuePair<ICurrencyPile, Dictionary<ICoin, int>> item in targetCoins)
        {
            foreach (KeyValuePair<ICoin, int> coin in item.Value)
            {
                counter[coin.Key] += coin.Value;
            }
        }

        IGameItem newPile = CurrencyGameItemComponentProto.CreateNewCurrencyPile(Currency, counter);
        Shop.AddCurrencyToShop(newPile);
        Shop.ExpectedCashBalance += value;

        if (change <= 0.0M)
        {
            return true;
        }

        // Now figure out any change
        Shop.TakeCashFromAllSources(change, "change");

        IGameItem changePile =
            CurrencyGameItemComponentProto.CreateNewCurrencyPile(Currency,
                changeCoins);
        changePile.SetOwner(Actor);
        foreach (IGameItem item in containers)
        {
            IContainer container = item.GetItemType<IContainer>();
            if (container.CanPut(changePile))
            {
                container.Put(null, changePile);
                break;
            }
        }

        if (!changePile.Deleted && changePile.ContainedIn == null)
        {
            if (Actor.Body.CanGet(changePile, 0))
            {
                Actor.Body.Get(changePile);
            }
            else
            {
                changePile.InsertAtSource(Actor);
            }
        }
        return true;
    }

    /// <inheritdoc />
    public override void GivePayment(decimal price)
    {
        if (price == 0M) return;
        var coins = Currency.FindCoinsForAmount(price, out var exact);
        if (price < 0M || !exact) throw new InvalidOperationException("The cash payout cannot be made exactly.");
        Shop.TakeCashFromAllSources(price, "buying");
        IGameItem newPile = CurrencyGameItemComponentProto.CreateNewCurrencyPile(Currency, coins);
        newPile.SetOwner(Actor);
        if (Actor.Body.CanGet(newPile, 0))
        {
            Actor.Body.Get(newPile);
        }
        else
        {
            newPile.InsertAtSource(Actor);
        }
    }

    /// <inheritdoc />
    public override decimal AccessibleMoneyForCredit()
    {
        return Shop.AvailableCashFromAllSources();
    }
}
