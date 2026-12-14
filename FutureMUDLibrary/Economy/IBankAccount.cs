#nullable enable
using MudSharp.Character;
using MudSharp.Community;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.TimeAndDate;
using System.Collections.Generic;

namespace MudSharp.Economy;

public interface IBankAccount : IFrameworkItem, ISaveable, IProgVariable
{
    IBank Bank { get; }
    int AccountNumber { get; }
    /// <summary>
    /// Returns a friendly roundtripaple reference to the bank account in the form BANKCODE:ACCOUNTNUMBER
    /// </summary>
    string AccountReference { get; }

    /// <summary>
    /// Returns an account name with optional alias afterwards
    /// </summary>
    string NameWithAlias { get; }
    IBankAccountType BankAccountType { get; }
    ICurrency Currency { get; }
    decimal CurrentBalance { get; }
    decimal CurrentMonthInterest { get; }
    decimal CurrentMonthFees { get; }

    bool IsAccountOwner(ICharacter character);
    bool IsAccountOwner(IClan clan);
    bool IsAccountOwner(IShop shop);
    bool IsAccountOwner(IFrameworkItem owner);
    bool IsAuthorisedAccountUser(ICharacter character);
	/// <summary>Deposit permission does not grant balance, history, withdrawal or management access.</summary>
	bool IsAuthorisedAccountDepositor(ICharacter character) => IsAuthorisedAccountUser(character);
    IFrameworkItem AccountOwner { get; }
	long AccountOwnerId { get; }
	string AccountOwnerFrameworkItemType { get; }
    void SetAccountOwner(IFrameworkItem owner);
    void SetName(string name);

    bool IsAuthorisedPaymentItem(IBankPaymentItem item);
    void CancelPaymentItems();
    void CancelExistingPaymentItem(IBankPaymentItem item);
    IGameItem? CreateNewPaymentItem();
    int NumberOfIssuedPaymentItems { get; }

    MudDateTime AccountCreationDate { get; }
    BankAccountStatus AccountStatus { get; }

    /// <summary>
    /// Returns the transaction history currently hydrated for this account. Calling the player-facing history
    /// command starts idle-time hydration of remaining persisted records in bounded batches.
    /// </summary>
    IEnumerable<IBankAccountTransaction> Transactions { get; }

    IBankAccount NominatedBenefactor { get; }

    decimal MaximumWithdrawal();
    /// <summary>Largest positive transaction debit the account can fund after its fees and applicable reserve checks.</summary>
    decimal MaximumTransactionWithdrawal(bool ignoreCurrencyReserves = false);
    (bool Truth, string Error) CanWithdraw(decimal amount, bool ignoreCurrencyReserves);
    (bool Truth, string Error) CanTransfer(decimal amount, IBank targetBank);
    void Withdraw(decimal amount);
    void WithdrawFromTransaction(decimal amount, string transactionReference);
    void WithdrawFromTransfer(decimal amount, string toBankCode, int toAccount, string transferReference);
    void Deposit(decimal amount);
    void DepositFromTransaction(decimal amount, string transactionReference);
    void DepositFromTransfer(decimal amount, string fromBankCode, int fromAccount, string transferReference);
    void DoAccountCredit(decimal amount, string reason);
    void ChargeFee(decimal amount, BankTransactionType transactionType, string feeDescription,
        string? transferReference = null);
    void DepositInterest(decimal amount);
    void DoDailyFee(decimal amount);
    (bool Truth, string Reason) CloseAccount(ICharacter actor);
    string Show(ICharacter actor);
    string ShowTransactions(ICharacter actor);
    void SetStatus(BankAccountStatus status);
    void AccountRolledOver();
    void FinaliseMonth();
}
