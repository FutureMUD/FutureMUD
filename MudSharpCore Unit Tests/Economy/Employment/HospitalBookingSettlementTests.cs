#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Banking;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Hospitals;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using DbAccount = MudSharp.Models.BankAccount;
using DbCard = MudSharp.Models.GameItemComponent;
using RuntimeAccount = MudSharp.Economy.Banking.BankAccount;

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	// Exercise native in-process compensation after the task and register have been prepared.
	// The MySQL replay checks rollback of the database rows. EF InMemory has no transactions.
	private static void FailHospitalBookingFlush(HospitalConsentFixture fixture)
	{
		var manager = Mock.Get(fixture.Hospital.Object.Gameworld.SaveManager);
		manager.SetupSequence(x => x.Flush())
			.Pass()
			.Throws(new DbUpdateException("Rejected the final hospital booking save."));
	}

	private static void AssertHospitalBookingUnpublished(HospitalConsentFixture fixture)
	{
		Assert.IsEmpty(fixture.Requests);
		Assert.AreEqual(0M, VirtualCashLedger.Balance(fixture.Hospital.Object, fixture.Currency.Object));
		Assert.IsEmpty(VirtualCashLedger.LedgerEntries(fixture.Hospital.Object));
		Assert.IsEmpty(fixture.Hospital.Object.TaskBoard.ActiveTasks);
		Assert.IsFalse(fixture.Hospital.Object.EmploymentRegister.Entries
			.Any(x => x.EntryType == EmploymentRegisterEntryType.ActiveTaskCreated));
		StringAssert.Contains(fixture.PayerOutput.Last(), "could not save the booking");
		StringAssert.Contains(fixture.PatientOutput.Last(), "No payment was taken");
		Mock.Get(fixture.Hospital.Object.Gameworld.SaveManager)
			.Verify(x => x.Abort(It.IsAny<HospitalServiceRequest>()), Times.Once);
	}

	[TestMethod]
	[DataRow(12)]
	[DataRow(15)]
	public void HospitalConsent_LateSaveFailureRestoresExactCoinComposition(int tender)
	{
		using var fixture = new HospitalConsentFixture();
		var pile = fixture.GiveCash(tender);
		var before = pile.Coins.Single();
		var exact = true;
		fixture.Currency.Setup(x => x.FindCoinsForAmount(3M, out exact))
			.Returns(new Dictionary<ICoin, int> { [Mock.Of<ICoin>(x => x.Id == 9 && x.Value == 1M)] = 3 });
		FailHospitalBookingFlush(fixture);

		fixture.Offer("cash").Accept();

		AssertHospitalBookingUnpublished(fixture);
		Assert.AreEqual(before, pile.Coins.Single());
		Mock.Get(pile.Parent).Verify(x => x.Delete(), Times.Never);
	}

	[TestMethod]
	public void HospitalConsent_LateSaveFailureRestoresPrepaidCreditAndLastUpdate()
	{
		using var fixture = new HospitalConsentFixture();
		var account = new HospitalPatientDebtAccount(new MudSharp.Models.HospitalPatientDebtAccount
		{
			Id = 810, PatientId = fixture.Patient.Object.Id, PatientName = "Patient",
			MaximumDebt = 50M, Balance = -5M, LastUpdatedAtUtc = DateTime.UnixEpoch
		}, fixture.Hospital.Object);
		fixture.Hospital.Setup(x => x.DebtAccountFor(fixture.Patient.Object, false)).Returns(account);
		FailHospitalBookingFlush(fixture);

		fixture.Offer().Accept();

		AssertHospitalBookingUnpublished(fixture);
		Assert.AreEqual(-5M, account.Balance);
		Assert.AreEqual(DateTimeOffset.UnixEpoch, account.LastUpdatedAt);
		Assert.IsFalse(account.Changed);
		Mock.Get(fixture.Hospital.Object.Gameworld.SaveManager).Verify(x => x.Abort(account), Times.Once);
	}

	[TestMethod]
	[DataRow(1, false)]
	[DataRow(2, false)]
	[DataRow(1, true)]
	public void HospitalConsent_LateSaveFailureRestoresBankFeesAuthorisationAndCardUses(int uses, bool linkedHospital)
	{
		using var fixture = new HospitalConsentFixture();
		var (account, card) = GiveNativeHospitalCard(fixture, uses);
		var recipient = new RuntimeAccount(new DbAccount
		{
			Id = 806, Name = "Hospital", AccountCreationDate = "Never", AccountStatus = (int)BankAccountStatus.Active,
			BankId = account.Bank.Id, BankAccountTypeId = account.BankAccountType.Id, CurrentBalance = 10M
		}, account.Bank);
		if (linkedHospital)
		{
			fixture.Hospital.SetupGet(x => x.BankAccount).Returns(recipient);
		}

		FailHospitalBookingFlush(fixture);

		fixture.Offer("with card").Accept();

		AssertHospitalBookingUnpublished(fixture);
		Assert.AreEqual(100M, account.CurrentBalance);
		Assert.IsEmpty(account.Transactions);
		Assert.AreEqual(0M, account.CurrentMonthFees);
		Assert.AreEqual(100M, account.Bank.CurrencyReserves[account.Currency]);
		Assert.AreEqual(uses, card.CurrentUsesRemaining);
		Assert.IsTrue(account.IsAuthorisedPaymentItem(card));
		Mock.Get(card.Parent).Verify(x => x.Delete(), Times.Never);
		Assert.AreEqual(10M, recipient.CurrentBalance);
		Assert.IsEmpty(recipient.Transactions);
		Mock.Get(account.Gameworld.SaveManager).Verify(x => x.Abort(It.IsAny<BankAccountTransaction>()),
			Times.Exactly(linkedHospital ? 3 : 2));
	}

	[TestMethod]
	public void HospitalConsent_LastBankUseRevokesOnlyOnSuccessfulBooking()
	{
		using var fixture = new HospitalConsentFixture();
		var (account, card) = GiveNativeHospitalCard(fixture, 1);
		var accepted = fixture.Offer("with card");

		accepted.Accept();
		accepted.Accept();

		Assert.AreEqual(12M, fixture.Requests.Single().AmountPaid);
		Assert.AreEqual(86M, account.CurrentBalance);
		Assert.AreEqual(0M, account.CurrentMonthFees);
		Assert.AreEqual(2M, account.Transactions.Single(x => x.TransactionType == BankTransactionType.ServiceFee).Amount);
		Assert.AreEqual(88M, account.Bank.CurrencyReserves[account.Currency]);
		Assert.AreEqual(0, card.CurrentUsesRemaining);
		Assert.IsFalse(account.IsAuthorisedPaymentItem(card));
		Mock.Get(card.Parent).Verify(x => x.Delete(), Times.Once);
	}

	private static (RuntimeAccount, BankPaymentGameItemComponent) GiveNativeHospitalCard(
		HospitalConsentFixture fixture, int uses, DbAccount? accountRow = null, DbCard? cardRow = null)
	{
		accountRow ??= new DbAccount
		{
			Id = 804, Name = "Payer", AccountCreationDate = "Never", AccountStatus = (int)BankAccountStatus.Active,
			BankId = 801, BankAccountTypeId = 802, CurrentBalance = 100M, AuthorisedBankPaymentItems = "803"
		};
		cardRow ??= new DbCard
		{
			Id = 805, GameItemId = 803,
			Definition = $"<Definition><BankAccount>{accountRow.Id}</BankAccount><UsesRemaining>{uses}</UsesRemaining></Definition>"
		};

		var account = NativeHospitalAccount(fixture.Hospital.Object, accountRow);
		var item = Item(cardRow.GameItemId, "card");
		item.SetupGet(x => x.Gameworld).Returns(fixture.Hospital.Object.Gameworld);
		var card = new BankPaymentGameItemComponent(cardRow, null!, item.Object);
		item.Setup(x => x.IsItemType<IBankPaymentItem>()).Returns(true);
		item.Setup(x => x.GetItemType<IBankPaymentItem>()).Returns(card);
		fixture.PayerBody.SetupGet(x => x.ExternalItems).Returns([item.Object]);
		fixture.Requester.Setup(x => x.TargetItem("card")).Returns(item.Object);
		return (account, card);
	}

	private static RuntimeAccount NativeHospitalAccount(IHospital hospital, DbAccount accountRow)
	{
		var world = Mock.Get(hospital.Gameworld);
		world.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
		var zone = Mock.Get(hospital.EconomicZone);
		var location = new Mock<IZone>();
		location.Setup(x => x.DateTime(It.IsAny<ICalendar>())).Returns(MudDateTime.Never);
		zone.SetupGet(x => x.ZoneForTimePurposes).Returns(location.Object);
		var reserves = new DecimalCounter<ICurrency> { [hospital.Currency] = 100M };
		var bank = Mock.Of<IBank>(x => x.Id == accountRow.BankId && x.Gameworld == world.Object &&
			x.PrimaryCurrency == hospital.Currency && x.CurrencyReserves == reserves && x.EconomicZone == zone.Object);
		var type = new BankAccountType(new MudSharp.Models.BankAccountType
		{
			Id = accountRow.BankAccountTypeId, Name = "Checking", CustomerDescription = "Checking", WithdrawalFleeFlat = 2M
		}, bank);
		world.SetupGet(x => x.BankAccountTypes).Returns(new All<IBankAccountType> { type });
		var account = new RuntimeAccount(accountRow, bank);
		world.SetupGet(x => x.BankAccounts).Returns(new All<IBankAccount> { account });
		return account;
	}
}
