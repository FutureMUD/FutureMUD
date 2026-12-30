using MudSharp.Economy.Currency;
using MudSharp.GameItems;

namespace MudSharp.Economy.Payment;

public abstract class CashPayment : IPaymentMethod
{
    protected CashPayment(ICurrency currency, ICharacter actor)
    {
        Currency = currency;
        Actor = actor;
    }

    public ICurrency Currency { get; set; }
    public ICharacter Actor { get; set; }

    protected virtual IEnumerable<IGameItem> PaymentItems => Actor.Body.ExternalItems;

    protected static decimal CountAccessibleMoney(IGameItem item, ICurrency whichCurrency, bool respectGetRules)
    {
        ICurrencyPile currency = item.GetItemType<ICurrencyPile>();
        if (currency != null)
        {
            if (currency.Currency == whichCurrency)
            {
                return currency.Coins.Sum(x => x.Item2 * x.Item1.Value);
            }
        }

        if (respectGetRules && item.IsItemType<IOpenable>() && !item.GetItemType<IOpenable>().IsOpen)
        {
            return 0.0M;
        }

        IContainer container = item.GetItemType<IContainer>();
        return container?.Contents.Sum(contained => CountAccessibleMoney(contained, whichCurrency, respectGetRules)) ??
               0.0M;
    }

    public decimal AccessibleMoneyForPayment()
    {
        return PaymentItems.Sum(x => CountAccessibleMoney(x, Currency, true));
    }

	internal static bool CanAddCashPayment(ICurrency currency, decimal outstanding, decimal amount, decimal funded = 0M)
	{
		if (currency is null || amount <= 0M)
		{
			return false;
		}

		try
		{
			// Never accept a supplement that cannot be paid out or overflows the coin counts.
			currency.FindCoinsForAmount(amount, out var exact);
			if (!exact) return false;
			if (outstanding > 0M)
			{
				currency.FindCoinsForAmount(outstanding + amount, out exact);
				if (!exact) return false;
			}

			if (funded > 0M)
			{
				currency.FindCoinsForAmount(funded + outstanding + amount, out exact);
			}

			return exact;
		}
		catch (ArithmeticException)
		{
			return false;
		}
	}

    public static bool TryPrepareCoins(ICurrency currency, decimal amount, ICharacter actor, out Dictionary<ICoin, int> coins)
    {
        coins = currency.FindCoinsForAmount(amount, out var exact);
        if (exact || amount == 0M) return true;
        actor.OutputHandler.Send("The mint cannot make the exact amount in coin. Choose a different amount or payment method.");
        return false;
    }

    public abstract void TakePayment(decimal price);

    public abstract decimal AccessibleMoneyForCredit();

    public abstract void GivePayment(decimal price);
}
