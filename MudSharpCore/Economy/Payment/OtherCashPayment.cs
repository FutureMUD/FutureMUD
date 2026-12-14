using MudSharp.Economy.Currency;
using MudSharp.GameItems;
using MudSharp.Construction;

namespace MudSharp.Economy.Payment;

public class OtherCashPayment : CashPayment
{
    private readonly IReadOnlyCollection<IGameItem> _paymentItems = Array.Empty<IGameItem>();
    private readonly bool _useCustomPaymentItems;
#nullable enable annotations
    private readonly IContainer? _changeContainer;
#nullable restore annotations

    public OtherCashPayment(ICurrency currency, ICharacter actor) : base(currency, actor)
    {
    }

    public OtherCashPayment(ICurrency currency, ICharacter actor, IEnumerable<IGameItem> paymentItems) : this(currency,
        actor)
    {
        _paymentItems = paymentItems.ToList();
        _useCustomPaymentItems = true;
    }

    protected override IEnumerable<IGameItem> PaymentItems => _useCustomPaymentItems ? _paymentItems : base.PaymentItems;

	public OtherCashPayment(ICurrency currency, ICharacter actor, IEnumerable<IGameItem> paymentItems,
		IContainer changeContainer) : this(currency, actor, paymentItems)
	{
		_changeContainer = changeContainer ?? throw new ArgumentNullException(nameof(changeContainer));
	}

    #region Overrides of CashPayment

    public override void TakePayment(decimal price)
    {
        if (!TryTakePayment(price))
            throw new InvalidOperationException("The available cash cannot settle the amount and change exactly.");
    }

    public bool TryTakePayment(decimal price)
    {
        if (price == 0M) return true;
        if (price < 0M) return false;
        IEnumerable<ICurrencyPile> currency = PaymentItems.RecursiveGetItems<ICurrencyPile>(true);
        Dictionary<ICurrencyPile, Dictionary<ICoin, int>> targetCoins = Currency.FindCurrency(currency, price);
        decimal value = targetCoins.Sum(x => x.Value.Sum(y => y.Value * y.Key.Value));
        var containers = targetCoins.SelectNotNull(x => x.Key.Parent.ContainedIn).Distinct().ToList();
        decimal change = value - price;
        if (change < 0M)
        {
            Actor.OutputHandler.Send("You do not have enough accessible coins to pay that amount.");
            return false;
        }
        if (!TryPrepareCoins(Currency, change, Actor, out var changeCoins)) return false;
        foreach (KeyValuePair<ICurrencyPile, Dictionary<ICoin, int>> item in targetCoins.Where(item =>
                     !item.Key.RemoveCoins(item.Value.Select(x => Tuple.Create(x.Key, x.Value)))))
        {
            item.Key.Parent.Delete();
        }

        if (change <= 0.0M)
        {
            return true;
        }

        IGameItem changeItem =
            GameItems.Prototypes.CurrencyGameItemComponentProto.CreateNewCurrencyPile(Currency,
                changeCoins);
        changeItem.SetOwner(Actor);
		if (_changeContainer is not null)
		{
			// Returning confiscated cash must preserve custody even if the change exceeds container capacity.
			_changeContainer.Put(null, changeItem);
			return true;
		}
        foreach (IGameItem item in containers)
        {
            IContainer container = item.GetItemType<IContainer>();
            if (container.CanPut(changeItem))
            {
                container.Put(null, changeItem);
                break;
            }
        }

        if (!changeItem.Deleted && changeItem.ContainedIn == null)
        {
            if (Actor.Body.CanGet(changeItem, 0))
            {
                Actor.Body.Get(changeItem, silent: true);
            }
            else
            {
                changeItem.InsertAtSource(Actor, true);
                Actor.OutputHandler.Send("You couldn't hold your change, so it is on the ground.");
            }
        }
        return true;
    }

    /// <inheritdoc />
    public override decimal AccessibleMoneyForCredit()
    {
        return 0.0M;
    }

    /// <inheritdoc />
    public override void GivePayment(decimal price)
    {
        // Do nothing
    }

    #endregion
}
