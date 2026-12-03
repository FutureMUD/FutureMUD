using MudSharp.Database;
using MudSharp.Framework.Save;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Banking;

public class BankAccountTransaction : LateInitialisingItem, IBankAccountTransaction
{
    public BankAccountTransaction(Models.BankAccountTransaction transaction, IBankAccount account)
    {
        Gameworld = account.Gameworld;
        Id = transaction.Id;
        RealDateTime = transaction.RealDateTime;
        CurrencyIdAtBooking = transaction.CurrencyIdAtBooking;
        _ownerTypeAtBooking = transaction.OwnerTypeAtBooking;
        _ownerIdAtBooking = transaction.OwnerIdAtBooking;
        IdInitialised = true;
        Account = account;
        TransactionType = (BankTransactionType)transaction.TransactionType;
        TransactionDescription = transaction.TransactionDescription;
        Amount = transaction.Amount;
        AccountBalanceAfter = transaction.AccountBalanceAfter;
        TransactionTime = MudDateTime.FromStoredStringOrFallback(transaction.TransactionTime, Gameworld,
            StoredMudDateTimeFallback.CurrentDateTime, "BankAccountTransaction", transaction.Id, account.Name, "TransactionTime");
    }

    public BankAccountTransaction(IBankAccount account, BankTransactionType type, decimal amount, decimal amountAfter,
        MudDateTime transactionTime, string description)
    {
        Gameworld = account.Gameworld;
        Gameworld.SaveManager.AddInitialisation(this);
        Account = account;
        TransactionType = type;
        Amount = amount;
        AccountBalanceAfter = amountAfter;
        TransactionTime = transactionTime;
        RealDateTime = DateTime.UtcNow;
        CurrencyIdAtBooking = account.Currency.Id;
        if (account.AccountOwnerId > 0 && !string.IsNullOrWhiteSpace(account.AccountOwnerFrameworkItemType))
        {
            _ownerIdAtBooking = account.AccountOwnerId;
            _ownerTypeAtBooking = account.AccountOwnerFrameworkItemType;
        }
        TransactionDescription = description;
    }

    private readonly string _ownerTypeAtBooking;
    private readonly long? _ownerIdAtBooking;

    public override string FrameworkItemType => "BankTransaction";

    public override void Save()
    {
        // Bank Transactions shouldn't change after being initialised
        Changed = false;
    }

    public override object DatabaseInsert()
    {
        Models.BankAccountTransaction dbitem = new()
        {
            BankAccountId = Account.Id,
            TransactionType = (int)TransactionType,
            TransactionDescription = TransactionDescription,
            TransactionTime = TransactionTime.GetDateTimeString(),
            RealDateTime = RealDateTime,
            CurrencyIdAtBooking = CurrencyIdAtBooking,
            OwnerTypeAtBooking = _ownerTypeAtBooking,
            OwnerIdAtBooking = _ownerIdAtBooking,
            Amount = Amount,
            AccountBalanceAfter = AccountBalanceAfter
        };
        FMDB.Context.BankAccountTransactions.Add(dbitem);
        return dbitem;
    }

    public override void SetIDFromDatabase(object dbitem)
    {
        _id = ((Models.BankAccountTransaction)dbitem).Id;
    }

    public IBankAccount Account { get; set; }
    public BankTransactionType TransactionType { get; set; }
    public decimal Amount { get; set; }
    public decimal AccountBalanceAfter { get; set; }
    public MudDateTime TransactionTime { get; set; }
    public DateTime? RealDateTime { get; }
    public long? CurrencyIdAtBooking { get; }
    public string TransactionDescription { get; set; }
}
