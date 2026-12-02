#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Economy;
using MudSharp.Economy.Banking;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.PerceptionEngine;
using MudSharp.Economy.Payment;
using MudSharp.GameItems.Interfaces;
using System.Runtime.CompilerServices;

namespace MudSharp_Unit_Tests.Economy;

[TestClass]
public class BankWithdrawalFeeTests
{
	private static IFuturemud CreateWorld()
	{
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		return world.Object;
	}

	[TestMethod]
	public void BuildingCommand_WithdrawalFee_LeavesDepositFeeUnchanged()
	{
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var currency = new Mock<ICurrency>();
		decimal amount = 12M;
		currency.Setup(x => x.TryGetBaseCurrency("12", out amount)).Returns(true);
		var bank = Mock.Of<IBank>(x => x.Gameworld == world.Object && x.PrimaryCurrency == currency.Object);
		var accountType = new BankAccountType(new MudSharp.Models.BankAccountType
		{
			Id = 1, Name = "Test", CustomerDescription = "Test", WithdrawalFleeFlat = 2M, DepositFeeFlat = 7M
		}, bank);
		var actor = Mock.Of<ICharacter>(x => x.OutputHandler == Mock.Of<IOutputHandler>());

		Assert.IsTrue(accountType.BuildingCommand(actor, new StringStack("withdrawfee 12")));
		Assert.AreEqual(12M, accountType.WithdrawalFleeFlat);
		Assert.AreEqual(7M, accountType.DepositFeeFlat);
		Assert.IsTrue(accountType.Changed);
	}

	[TestMethod]
	public void QuoteTransactionWithdrawalFees_UsesPositiveOverdraftExposure()
	{
		var world = CreateWorld();
		var bank = Mock.Of<IBank>(x => x.Gameworld == world);
		var accountType = new BankAccountType(new MudSharp.Models.BankAccountType
		{
			Id = 1, Name = "Test", CustomerDescription = "Test", WithdrawalFleeRate = 0.1M,
			OverdrawFeeRate = 0.2M, OverdrawFeeFlat = 3M
		}, bank);
		var account = Mock.Of<IBankAccount>(x => x.CurrentBalance == 5M);

		Assert.AreEqual(5M, accountType.QuoteTransactionWithdrawalFees(account, 10M));
		accountType.DoOverdrawFees(account, -5M);
		Mock.Get(account).Verify(x => x.ChargeFee(4M, BankTransactionType.OverdraftFee, It.IsAny<string>()), Times.Once);
		Mock.Get(account).SetupGet(x => x.CurrentBalance).Returns(-10M);
		accountType.DailyOverdrawnInterestRate = 0.1M;
		accountType.DoDailyAccountFees(account);
		Mock.Get(account).Verify(x => x.DoDailyFee(1M), Times.Once);
	}

	[TestMethod]
	public void TruncatePreservingSuffix_KeepsTransferCorrelationWithinStatementLimit()
	{
		var correlation = " | FX-1234567890-abcdef";
		var result = BankAccount.TruncatePreservingSuffix(new string('x', 400), correlation);

		Assert.AreEqual(BankAccount.MaximumTransactionDescriptionLength, result.Length);
		StringAssert.EndsWith(result, correlation);
	}

	[TestMethod]
	public void DoTransactionFeesTransfer_PreservesSettlementReferenceOnFeeCharge()
	{
		var world = CreateWorld();
		var bank = Mock.Of<IBank>(x => x.Gameworld == world);
		var accountType = new BankAccountType(new MudSharp.Models.BankAccountType
		{
			Id = 1, Name = "Test", CustomerDescription = "Test", TransferFeeFlat = 2M
		}, bank);
		var account = Mock.Of<IBankAccount>();
		const string reference = "FX-123456789";

		accountType.DoTransactionFeesTransfer(account, 10M, reference);

		Mock.Get(account).Verify(x => x.ChargeFee(2M, BankTransactionType.Transfer, "Transfer fee", reference), Times.Once);
	}

	[TestMethod]
	public void CanTransfer_RequiresPayerReservesOnlyForInterbankAndCoversFees()
	{
		var currency = Mock.Of<ICurrency>();
		var reserves = new DecimalCounter<ICurrency>();
		var world = CreateWorld();
		var bank = Mock.Of<IBank>(x => x.Gameworld == world && x.Id == 1 && x.PrimaryCurrency == currency && x.CurrencyReserves == reserves);
		var otherBank = Mock.Of<IBank>(x => x.Gameworld == world && x.Id == 2);
		var accountType = new BankAccountType(new MudSharp.Models.BankAccountType
		{
			Id = 1, Name = "Test", CustomerDescription = "Test", TransferFeeFlat = 2M
		}, bank);
		var account = (BankAccount)RuntimeHelpers.GetUninitializedObject(typeof(BankAccount));
		account.Bank = bank;
		account.BankAccountType = accountType;
		account.AccountStatus = BankAccountStatus.Active;
		account.CurrentBalance = 20M;

		Assert.IsTrue(account.CanTransfer(9M, bank).Truth, "An intrabank transfer does not consume branch reserves.");
		Assert.IsFalse(account.CanTransfer(9M, otherBank).Truth, "An interbank transfer requires payer reserves.");
		reserves[currency] = 20M;
		account.CurrentBalance = 10M;
		Assert.IsFalse(account.CanTransfer(9M, bank).Truth, "The debit must also cover its transfer fee.");
	}

	[TestMethod]
	public void MaximumTransactionWithdrawal_AccountsForFeesReservesAndStatus()
	{
		var currency = Mock.Of<ICurrency>();
		var reserves = new DecimalCounter<ICurrency>();
		reserves[currency] = 20M;
		var world = CreateWorld();
		var bank = Mock.Of<IBank>(x => x.Gameworld == world && x.Id == 1 && x.PrimaryCurrency == currency && x.CurrencyReserves == reserves);
		var accountType = new BankAccountType(new MudSharp.Models.BankAccountType
		{
			Id = 1, Name = "Test", CustomerDescription = "Test", WithdrawalFleeFlat = 2M
		}, bank);
		var account = (BankAccount)RuntimeHelpers.GetUninitializedObject(typeof(BankAccount));
		account.Bank = bank;
		account.BankAccountType = accountType;
		account.AccountStatus = BankAccountStatus.Active;
		account.CurrentBalance = 10M;

		Assert.AreEqual(8M, account.MaximumTransactionWithdrawal(), 0.00000001M);
		reserves[currency] = 7M;
		Assert.AreEqual(7M, account.MaximumTransactionWithdrawal(), 0.00000001M);
		account.AccountStatus = BankAccountStatus.Locked;
		Assert.AreEqual(0M, account.MaximumTransactionWithdrawal());
	}

	[TestMethod]
	public void BankPayment_InterbankCardPurchaseMovesReservesWithTheDebit()
	{
		var currency = Mock.Of<ICurrency>();
		var payerReserves = new DecimalCounter<ICurrency>();
		payerReserves[currency] = 20M;
		var recipientReserves = new DecimalCounter<ICurrency>();
		var payerBank = Mock.Of<IBank>(x => x.Id == 1 && x.CurrencyReserves == payerReserves);
		var recipientBank = Mock.Of<IBank>(x => x.Id == 2 && x.CurrencyReserves == recipientReserves);
		var payer = new Mock<IBankAccount>();
		payer.SetupGet(x => x.Bank).Returns(payerBank);
		payer.SetupGet(x => x.Currency).Returns(currency);
		payer.Setup(x => x.CanWithdraw(10M, false)).Returns((true, string.Empty));
		var recipient = new Mock<IBankAccount>();
		recipient.SetupGet(x => x.Bank).Returns(recipientBank);
		recipient.SetupGet(x => x.Currency).Returns(currency);
		recipient.SetupGet(x => x.AccountStatus).Returns(BankAccountStatus.Active);
		var paymentItem = Mock.Of<IBankPaymentItem>(x => x.BankAccount == payer.Object);
		payer.Setup(x => x.IsAuthorisedPaymentItem(paymentItem)).Returns(true);
		var shop = Mock.Of<IShop>(x => x.Name == "Shop" && x.BankAccount == recipient.Object && x.Currency == currency);
		var payment = new BankPayment(Mock.Of<ICharacter>(), paymentItem, shop);

		Assert.IsFalse(payment.TryTakePayment(11M));
		Assert.IsTrue(payment.TryTakePayment(10M));

		payer.Verify(x => x.WithdrawFromTransaction(10M, "Purchase at Shop"), Times.Once);
		recipient.Verify(x => x.DepositFromTransaction(10M, "Point of Sale"), Times.Once);
		Assert.AreEqual(10M, payerReserves[currency]);
		Assert.AreEqual(10M, recipientReserves[currency]);
	}
}
