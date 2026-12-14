using MudSharp.Economy.Currency;

namespace MudSharp.Economy.Payment;

public class BankPayment : IShopCheckoutPayment
{
    public string PaymentFailureMessage => "The bank could not settle the purchase.";

    public ICharacter Actor { get; }
    public IBankPaymentItem Item { get; }
    public IShop Shop { get; }

    public BankPayment(ICharacter actor, IBankPaymentItem item, IShop shop)
    {
        Actor = actor;
        Item = item;
        Shop = shop;
    }

    #region Implementation of IPaymentMethod

    public decimal AccessibleMoneyForCredit()
    {
        if (!Item.BankAccount.IsAuthorisedPaymentItem(Item) || Item.BankAccount.AccountStatus != BankAccountStatus.Active)
        {
            return 0.0M;
        }

        return Shop.BankAccount is { AccountStatus: BankAccountStatus.Active } account &&
               account.Currency == Shop.Currency && Currency == Shop.Currency
            ? account.MaximumTransactionWithdrawal(account.Bank.Id == Item.BankAccount.Bank.Id)
            : 0.0M;
    }

    public void GivePayment(decimal price)
    {
        if (!TryGivePayment(price))
        {
            throw new InvalidOperationException("The bank could not settle the payout.");
        }
    }

    public bool TryGivePayment(decimal price) =>
        TrySettle(Shop.BankAccount, Item.BankAccount, price, $"Item sold at {Shop.Name}", "Payment for Goods Sold");

    /// <inheritdoc />
    public decimal AccessibleMoneyForPayment()
    {
        if (!Item.BankAccount.IsAuthorisedPaymentItem(Item))
        {
            return 0.0M;
        }

        return Item.BankAccount.AccountStatus == BankAccountStatus.Active &&
               Shop.BankAccount is { AccountStatus: BankAccountStatus.Active } account && account.Currency == Shop.Currency && Currency == Shop.Currency
            ? Item.BankAccount.MaximumTransactionWithdrawal(Item.BankAccount.Bank.Id == account.Bank.Id)
            : 0.0M;
    }

    /// <inheritdoc />
    public ICurrency Currency => Item.BankAccount.Currency;

    /// <inheritdoc />
    public void TakePayment(decimal price)
    {
        if (!TryTakePayment(price))
        {
            throw new InvalidOperationException(PaymentFailureMessage);
        }
    }

    public bool TryTakePayment(decimal price) =>
        TrySettle(Item.BankAccount, Shop.BankAccount, price, $"Purchase at {Shop.Name}", "Point of Sale");

    private bool TrySettle(IBankAccount payer, IBankAccount recipient, decimal price, string debit, string credit)
    {
        if (price == 0M) return true;
        if (price < 0M || payer is null || recipient is null ||
            !Item.BankAccount.IsAuthorisedPaymentItem(Item) ||
            recipient.AccountStatus != BankAccountStatus.Active ||
            payer.Currency != Shop.Currency || recipient.Currency != Shop.Currency ||
            !payer.CanWithdraw(price, payer.Bank.Id == recipient.Bank.Id).Truth)
        {
            return false;
        }

        payer.WithdrawFromTransaction(price, debit);
        recipient.DepositFromTransaction(price, credit);
        MoveReserves(payer, recipient, price);
        if (Item.CurrentUsesRemaining > 0)
        {
            Item.CurrentUsesRemaining--;
        }
        return true;
    }

    private static void MoveReserves(IBankAccount payer, IBankAccount recipient, decimal amount)
    {
        if (payer.Bank.Id == recipient.Bank.Id) return;
        payer.Bank.CurrencyReserves[payer.Currency] -= amount;
        payer.Bank.Changed = true;
        recipient.Bank.CurrencyReserves[recipient.Currency] += amount;
        recipient.Bank.Changed = true;
    }

    #endregion
}
