#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Hospitals;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.Health;
using MudSharp.NPC;
using MudSharp.PerceptionEngine;

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	private sealed class HospitalConsentFixture : IDisposable
	{
		private readonly HospitalBillingTestDbScope? _scope;
		public Mock<IHospital> Hospital { get; } = new();
		public Mock<IHospitalService> Service { get; } = new();
		public Mock<ICurrency> Currency { get; } = UnifiedEmploymentDispatchTests.Currency();
		public Mock<IRoom> Reception { get; } = Room(710, "Reception");
		public Mock<IRoom> Ward { get; } = Room(711, "Ward");
		public Mock<ICharacter> Requester { get; } = Character(712, "Payer");
		public Mock<ICharacter> Patient { get; } = Character(713, "Patient");
		public Mock<IBody> PayerBody { get; } = new();
		public Mock<IHospitalPatientDebtAccount> Account { get; } = new();
		public List<IHospitalServiceRequest> Requests { get; } = [];
		public List<string> PayerOutput { get; } = [];
		public List<string> PatientOutput { get; } = [];
		public List<Accept> Offers { get; } = [];

		public HospitalConsentFixture(bool useCurrentDatabase = false)
		{
			if (!useCurrentDatabase)
			{
				_scope = new HospitalBillingTestDbScope();
			}

			VirtualCashLedger.ClearInMemoryForTests();
			var world = Gameworld(Currency.Object, new Dictionary<long, ICharacter>
			{
				[Requester.Object.Id] = Requester.Object, [Patient.Object.Id] = Patient.Object
			});
			world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
			Currency.Setup(x => x.FindCurrency(It.IsAny<IEnumerable<ICurrencyPile>>(), It.IsAny<decimal>()))
				.Returns([]);
			SetupAvailableMedicalEmployee(Hospital);
			world.SetupGet(x => x.Hospitals).Returns(new All<IHospital> { Hospital.Object });
			Hospital.SetupGet(x => x.Gameworld).Returns(world.Object);
			Hospital.SetupGet(x => x.Name).Returns("Harbour General");
			Hospital.SetupGet(x => x.Locations).Returns([Reception.Object, Ward.Object]);
			Hospital.SetupGet(x => x.IsTrading).Returns(true);
			Hospital.SetupGet(x => x.Currency).Returns(Currency.Object);
			var zone = new Mock<IEconomicZone>();
			zone.SetupGet(x => x.FinancialPeriodReferenceCalendar).Returns(Mock.Of<MudSharp.TimeAndDate.Date.ICalendar>());
			Hospital.SetupGet(x => x.EconomicZone).Returns(zone.Object);
			Hospital.SetupGet(x => x.Services).Returns([Service.Object]);
			Hospital.Setup(x => x.ServiceByIdOrName("Medical examination")).Returns(Service.Object);
			Hospital.SetupGet(x => x.ActiveServiceRequests).Returns(() => Requests);
			Hospital.Setup(x => x.AddServiceRequest(It.IsAny<IHospitalServiceRequest>()))
				.Callback<IHospitalServiceRequest>(Requests.Add);
			Hospital.SetupGet(x => x.TaskBoard).Returns(Hospital.Object.Employment.TaskBoard);
			Hospital.SetupGet(x => x.EmploymentRegister).Returns(Hospital.Object.Employment.EmploymentRegister);
			Hospital.Setup(x => x.DebtAccountFor(Patient.Object, It.IsAny<bool>())).Returns(Account.Object);
			Account.Setup(x => x.CanCharge(It.IsAny<decimal>(), out It.Ref<string>.IsAny)).Returns(true);
			var doctor = Mock.Get((INPC)Hospital.Object.EmploymentContracts.Single().Employee);
			doctor.SetupGet(x => x.Location).Returns(Reception.Object);
			var procedure = new Mock<ISurgicalProcedure>();
			procedure.SetupGet(x => x.Procedure).Returns(SurgicalProcedureType.DetailedExamination);
			procedure.Setup(x => x.CanPerformProcedure(doctor.Object, Patient.Object, It.IsAny<object[]>())).Returns(true);
			Service.SetupGet(x => x.SurgicalProcedure).Returns(procedure.Object);
			Service.SetupGet(x => x.Id).Returns(714);
			Service.SetupGet(x => x.Name).Returns("Medical examination");
			Service.SetupGet(x => x.ServiceType).Returns(HospitalServiceType.DetailedExamination);
			Service.SetupGet(x => x.Hospital).Returns(Hospital.Object);
			Service.SetupGet(x => x.IsActive).Returns(true);
			Service.SetupGet(x => x.AllowDebt).Returns(true);
			Service.SetupGet(x => x.Price).Returns(12M);
			Service.SetupGet(x => x.RequiredEquipment).Returns([]);
			Reception.SetupGet(x => x.Characters).Returns([Requester.Object, Patient.Object, doctor.Object]);
			Requester.SetupGet(x => x.Body).Returns(PayerBody.Object);
			Patient.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
			Requester.Setup(x => x.TargetActor("patient", PerceiveIgnoreFlags.None)).Returns(Patient.Object);
			Requester.Setup(x => x.ColocatedWith(Patient.Object)).Returns(true);
			Patient.Setup(x => x.ColocatedWith(Requester.Object)).Returns(true);
			foreach (var (actor, output) in new[] { (Requester, PayerOutput), (Patient, PatientOutput) })
			{
				actor.SetupGet(x => x.Gameworld).Returns(world.Object);
				actor.SetupGet(x => x.Location).Returns(Reception.Object);
				actor.SetupGet(x => x.State).Returns(CharacterState.Awake);
				Mock.Get(actor.Object.OutputHandler)
					.Setup(x => x.Send(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
					.Callback<string, bool, bool>((text, _, _) => output.Add(text.StripANSIColour()))
					.Returns(true);
			}

			Patient.Setup(x => x.AddEffect(It.IsAny<IEffect>(), TimeSpan.FromSeconds(120)))
				.Callback<IEffect, TimeSpan>((effect, _) => Offers.Add((Accept)effect));
			Patient.Setup(x => x.EffectsOfType<Accept>()).Returns(() => Offers);
		}

		public (Mock<IBankPaymentItem> Card, Mock<IBankAccount> Account) GiveCard(int uses)
		{
			var account = BankAccount(Currency.Object, 100M);
			account.SetupGet(x => x.BankAccountType).Returns(Mock.Of<IBankAccountType>());
			var item = Item(715, "card");
			var card = new Mock<IBankPaymentItem>();
			card.SetupGet(x => x.Parent).Returns(item.Object);
			card.SetupProperty(x => x.BankAccount, account.Object);
			card.SetupProperty(x => x.CurrentUsesRemaining, uses);
			account.Setup(x => x.IsAuthorisedPaymentItem(card.Object)).Returns(true);
			item.Setup(x => x.IsItemType<IBankPaymentItem>()).Returns(true);
			item.Setup(x => x.GetItemType<IBankPaymentItem>()).Returns(card.Object);
			item.SetupGet(x => x.InInventoryOf).Returns(PayerBody.Object);
			PayerBody.SetupGet(x => x.ExternalItems).Returns([item.Object]);
			Requester.Setup(x => x.TargetItem("card")).Returns(item.Object);
			return (card, account);
		}

		public CurrencyGameItemComponent GiveCash(decimal value)
		{
			var item = Item(716, "coins");
			item.SetupGet(x => x.Gameworld).Returns(Hospital.Object.Gameworld);
			item.Setup(x => x.IsOwnedBy(Requester.Object)).Returns(true);
			var coin = Mock.Of<ICoin>(x => x.Id == 3 && x.Value == value);
			Currency.SetupGet(x => x.Coins).Returns([coin]);
			var component = new MudSharp.Models.GameItemComponent
			{
				Id = 717,
				Definition = $"""<Definition Currency="{Currency.Object.Id}"><Coins><Coin Id="3" Count="1"/></Coins></Definition>"""
			};
			var pile = new CurrencyGameItemComponent(component, null!, item.Object);
			item.Setup(x => x.IsItemType<ICurrencyPile>()).Returns(true);
			item.Setup(x => x.GetItemType<ICurrencyPile>()).Returns(pile);
			PayerBody.SetupGet(x => x.ExternalItems).Returns([item.Object]);
			Currency.Setup(x => x.FindCurrency(It.IsAny<IEnumerable<ICurrencyPile>>(), 12M))
				.Returns((IEnumerable<ICurrencyPile> items, decimal _) => items.Contains(pile)
					? new Dictionary<ICurrencyPile, Dictionary<ICoin, int>> { [pile] = new() { [coin] = 1 } }
					: []);
			return pile;
		}

		public void Command(string command) =>
			typeof(EconomyModule).GetMethod("Hospital", BindingFlags.Static | BindingFlags.NonPublic)!
				.Invoke(null, [Requester.Object, command]);

		public void Request(string payment = "debt") =>
			Command($"hospital request \"Medical examination\" target arm for patient {payment}");

		public IProposal Offer(string payment = "debt")
		{
			Request(payment);
			Assert.HasCount(1, Offers, string.Join("\n", PayerOutput));
			return Offers.Single().Proposal;
		}

		public void AssertNoBooking()
		{
			Assert.IsEmpty(Requests);
			Assert.IsEmpty(_scope!.Database.HospitalServiceRequests);
			Assert.IsEmpty(Hospital.Object.TaskBoard.ActiveTasks);
			Account.Verify(x => x.Charge(It.IsAny<decimal>(), It.IsAny<string>()), Times.Never);
			Assert.AreEqual(0M, VirtualCashLedger.Balance(Hospital.Object, Currency.Object));
		}

		public void Dispose()
		{
			VirtualCashLedger.ClearInMemoryForTests();
			_scope?.Dispose();
		}
	}

	[TestMethod]
	public void HospitalConsent_OfferShowsTargetAndDebtorAndAcceptanceBooksOnce()
	{
		using var fixture = new HospitalConsentFixture();
		var proposal = fixture.Offer();
		fixture.AssertNoBooking();
		var description = proposal.Describe(fixture.Patient.Object).StripANSIColour();
		foreach (var term in new[] { "Payer", "Harbour General", "Medical examination", "arm", "12", "your hospital account" })
		{
			StringAssert.Contains(description, term);
			StringAssert.Contains(string.Join("\n", fixture.PatientOutput), term);
		}

		StringAssert.Contains(string.Join("\n", fixture.PayerOutput), "patient's hospital account");
		proposal.Accept();
		proposal.Accept();

		var request = fixture.Requests.Single();
		Assert.AreEqual(fixture.Requester.Object.Id, request.RequesterId);
		Assert.AreEqual(fixture.Patient.Object.Id, request.PatientId);
		Assert.AreEqual("arm", request.ProcedureParameters);
		Assert.AreEqual(12M, request.DebtCharged);
		Assert.AreEqual(0M, request.AmountPaid);
		Assert.AreEqual(HospitalPaymentMethod.Debt, request.PaymentMethod);
		Assert.AreEqual(fixture.Hospital.Object.TaskBoard.ActiveTasks.Single().Id, request.EmploymentTaskId);
		fixture.Account.Verify(x => x.Charge(12M, It.IsAny<string>()), Times.Once);
		StringAssert.Contains(fixture.PatientOutput.Last(), $"#{request.Id}");
		StringAssert.Contains(fixture.PayerOutput.Last(), $"#{request.Id}");
	}

	[TestMethod]
	[DataRow("accept")]
	[DataRow("decline")]
	[DataRow("abort")]
	public void HospitalConsent_PendingListShowsTermsWithoutResolvingOffer(string verb)
	{
		using var fixture = new HospitalConsentFixture();
		var proposal = fixture.Offer();
		var patient = fixture.Patient.Object;
		fixture.Patient.Setup(x => x.EffectsOfType<IProposalEffect>()).Returns(fixture.Offers);
		var command = GameModule.Instance.Commands.TCommands[verb];
		foreach (var argument in new[] { "?", "help" })
		{
			var input = $"{verb} {argument}";
			if (!command.HelpInfo!.CheckHelp(patient, input, patient.OutputHandler))
			{
				Assert.IsTrue(command.Execute(patient, input, CharacterState.Awake));
			}

			StringAssert.Contains(fixture.PatientOutput.Last(), argument == "?"
				? proposal.Describe(patient).StripANSIColour()
				: "pending proposals");
		}

		fixture.AssertNoBooking();
		fixture.Patient.Verify(x => x.RemoveEffect(It.IsAny<IEffect>(), It.IsAny<bool>()), Times.Never);
	}

	[TestMethod]
	[DataRow("price")]
	[DataRow("currency")]
	[DataRow("name")]
	[DataRow("consent")]
	[DataRow("combined")]
	[DataRow("inactive")]
	[DataRow("closed")]
	[DataRow("removed")]
	[DataRow("procedure")]
	[DataRow("implant revision")]
	[DataRow("recovery policy")]
	[DataRow("theatre policy")]
	[DataRow("debt disabled")]
	[DataRow("patient left")]
	[DataRow("payer left")]
	[DataRow("different layer")]
	[DataRow("payer quit")]
	[DataRow("payer hidden")]
	[DataRow("payer fighting")]
	[DataRow("patient dead")]
	[DataRow("patient unconscious")]
	[DataRow("patient logged out")]
	[DataRow("patient helpless")]
	[DataRow("payer cannot see patient")]
	[DataRow("payer unconscious")]
	[DataRow("doctor left")]
	public void HospitalConsent_ChangedCircumstancesRefuseWithoutBookingOrCharging(string change)
	{
		using var fixture = new HospitalConsentFixture();
		fixture.Service.SetupGet(x => x.ImplantItemPrototype)
			.Returns(Mock.Of<IGameItemProto>(x => x.Id == 88 && x.RevisionNumber == 2));
		var proposal = fixture.Offer();
		switch (change)
		{
			case "price": fixture.Service.SetupGet(x => x.Price).Returns(18M); break;
			case "currency": fixture.Hospital.SetupGet(x => x.Currency).Returns(Currency(99).Object); break;
			case "name": fixture.Service.SetupGet(x => x.Name).Returns("Other examination"); break;
			case "consent": fixture.Service.SetupGet(x => x.ConsentPolicy).Returns(HospitalServiceConsentPolicy.EmergencyPresumedConsent); break;
			case "combined": fixture.Service.SetupGet(x => x.OfferingMode).Returns(HospitalServiceOfferingMode.CombinedOnly); break;
			case "inactive": fixture.Service.SetupGet(x => x.IsActive).Returns(false); break;
			case "closed": fixture.Hospital.SetupGet(x => x.IsTrading).Returns(false); break;
			case "removed": fixture.Hospital.SetupGet(x => x.Services).Returns([]); break;
			case "procedure": fixture.Service.SetupGet(x => x.SurgicalProcedure).Returns(Mock.Of<ISurgicalProcedure>(x => x.Id == 999)); break;
			case "implant revision": fixture.Service.SetupGet(x => x.ImplantItemPrototype)
				.Returns(Mock.Of<IGameItemProto>(x => x.Id == 88 && x.RevisionNumber == 3)); break;
			case "recovery policy": fixture.Service.SetupGet(x => x.RequiresRecovery).Returns(true); break;
			case "theatre policy": fixture.Service.SetupGet(x => x.PreferOperatingTheatre).Returns(true); break;
			case "debt disabled": fixture.Service.SetupGet(x => x.AllowDebt).Returns(false); break;
			case "patient left": fixture.Patient.SetupGet(x => x.Location).Returns(fixture.Ward.Object); break;
			case "payer left": fixture.Requester.SetupGet(x => x.Location).Returns(fixture.Ward.Object); break;
			case "different layer": fixture.Requester.Setup(x => x.ColocatedWith(fixture.Patient.Object)).Returns(false); break;
			case "payer hidden": fixture.Requester.Setup(x => x.AffectedBy<IHideEffect>()).Returns(true); break;
			case "payer fighting": fixture.Requester.SetupGet(x => x.Combat).Returns(Mock.Of<MudSharp.Combat.ICombat>()); break;
			case "patient dead": fixture.Patient.SetupGet(x => x.State).Returns(CharacterState.Dead); break;
			case "patient unconscious": fixture.Patient.SetupGet(x => x.State).Returns(CharacterState.Unconscious); break;
			case "patient logged out": fixture.Reception.SetupGet(x => x.Characters).Returns([fixture.Requester.Object]); break;
			case "payer quit": fixture.Requester.SetupGet(x => x.State).Returns(CharacterState.Stasis); break;
			case "patient helpless": fixture.Patient.SetupGet(x => x.IsHelpless).Returns(true); break;
			case "payer cannot see patient": fixture.Requester.Setup(x => x.CanSee(fixture.Patient.Object)).Returns(false); break;
			case "payer unconscious": fixture.Requester.SetupGet(x => x.State).Returns(CharacterState.Unconscious); break;
			case "doctor left": fixture.Hospital.SetupGet(x => x.EmploymentContracts).Returns([]); break;
			default: Assert.Fail(change); break;
		}

		proposal.Accept();

		fixture.AssertNoBooking();
		StringAssert.Contains(fixture.PatientOutput.Last(), "not booked");
		StringAssert.Contains(fixture.PayerOutput.Last(), "not booked");
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void HospitalConsent_RefusalOrExpiryConsumesProposalWithoutPayment(bool expire)
	{
		using var fixture = new HospitalConsentFixture();
		var proposal = fixture.Offer();
		if (expire)
		{
			proposal.Expire();
		}
		else
		{
			proposal.Reject();
		}

		proposal.Accept();
		fixture.AssertNoBooking();
		foreach (var output in new[] { fixture.PayerOutput, fixture.PatientOutput })
		{
			StringAssert.Contains(output.Last(), expire ? "expired" : "declin");
		}
	}

	[TestMethod]
	public void HospitalConsent_WaiverRequiresManagerAtAcceptance()
	{
		using var fixture = new HospitalConsentFixture();
		fixture.Hospital.Setup(x => x.IsManager(fixture.Requester.Object)).Returns(true);
		var proposal = fixture.Offer("waive");
		fixture.Hospital.Setup(x => x.IsManager(fixture.Requester.Object)).Returns(false);

		proposal.Accept();

		fixture.AssertNoBooking();
		StringAssert.Contains(fixture.PayerOutput.Last(), "waive");
	}

	[TestMethod]
	public void HospitalConsent_DuplicatePendingOfferLeavesOriginalTermsIntact()
	{
		using var fixture = new HospitalConsentFixture();
		var proposal = fixture.Offer();
		fixture.Request("cash");

		Assert.AreSame(proposal, fixture.Offers.Single().Proposal);
		StringAssert.Contains(fixture.PayerOutput.Last(), "pending hospital offer");
		fixture.AssertNoBooking();
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void HospitalConsent_HelplessPatientRequiresEmergencyPolicy(bool emergency)
	{
		using var fixture = new HospitalConsentFixture();
		fixture.Patient.SetupGet(x => x.IsHelpless).Returns(true);
		fixture.Patient.SetupGet(x => x.State).Returns(CharacterState.Unconscious);
		if (emergency)
		{
			fixture.Service.SetupGet(x => x.ConsentPolicy).Returns(HospitalServiceConsentPolicy.EmergencyPresumedConsent);
		}

		fixture.Request();

		Assert.IsEmpty(fixture.Offers);
		if (emergency)
		{
			Assert.AreEqual(12M, fixture.Requests.Single().DebtCharged);
			fixture.Account.Verify(x => x.Charge(12M, It.IsAny<string>()), Times.Once);
		}
		else
		{
			fixture.AssertNoBooking();
			StringAssert.Contains(fixture.PayerOutput.Last(), "informed consent");
		}
	}

	[TestMethod]
	[DataRow(HospitalServiceType.FullTreatment, "your hospital account")]
	[DataRow(HospitalServiceType.Stabilisation, "your hospital account")]
	[DataRow(HospitalServiceType.BloodDonation, "donor payout")]
	public void HospitalConsent_VariableBillingExplainsActualPaymentBeforeAcceptance(HospitalServiceType type, string expected)
	{
		using var fixture = new HospitalConsentFixture();
		fixture.Service.SetupGet(x => x.ServiceType).Returns(type);
		var proposal = fixture.Offer("cash");

		StringAssert.Contains(proposal.Describe(fixture.Patient.Object), expected);
		Assert.IsFalse(fixture.PatientOutput.Last().Contains("in cash"));
		fixture.Hospital.Verify(x => x.DebtAccountFor(fixture.Patient.Object, true), Times.Never);
		fixture.AssertNoBooking();
	}

	[TestMethod]
	public void HospitalConsent_ExistingRequestBeforeAcceptancePreventsAnotherDebit()
	{
		using var fixture = new HospitalConsentFixture();
		var proposal = fixture.Offer();
		var active = new Mock<IHospitalServiceRequest>();
		active.SetupGet(x => x.Id).Returns(750);
		active.SetupGet(x => x.PatientId).Returns(fixture.Patient.Object.Id);
		active.SetupGet(x => x.Service).Returns(fixture.Service.Object);
		fixture.Hospital.SetupGet(x => x.ActiveServiceRequests).Returns([active.Object]);

		proposal.Accept();

		fixture.AssertNoBooking();
		StringAssert.Contains(fixture.PayerOutput.Last(), "#750");
		StringAssert.Contains(fixture.PatientOutput.Last(), "not booked");
	}

	[TestMethod]
	public void HospitalConsent_PatientAccountRefusesChargeAtAcceptance()
	{
		using var fixture = new HospitalConsentFixture();
		var proposal = fixture.Offer();
		var error = "Account suspended.";
		fixture.Account.Setup(x => x.CanCharge(12M, out error)).Returns(false);

		proposal.Accept();

		fixture.AssertNoBooking();
		StringAssert.Contains(fixture.PatientOutput.Last(), "not booked");
	}

	[TestMethod]
	public void HospitalConsent_WaivedOfferRequiresNoFundsOrAccount()
	{
		using var fixture = new HospitalConsentFixture();
		fixture.Hospital.Setup(x => x.IsManager(fixture.Requester.Object)).Returns(true);
		var proposal = fixture.Offer("waive");
		StringAssert.Contains(fixture.PatientOutput.Last(), "waived");

		proposal.Accept();

		Assert.AreEqual(HospitalPaymentMethod.Waived, fixture.Requests.Single().PaymentMethod);
		fixture.Hospital.Verify(x => x.DebtAccountFor(fixture.Patient.Object, true), Times.Never);
		Assert.AreEqual(0M, VirtualCashLedger.Balance(fixture.Hospital.Object, fixture.Currency.Object));
	}

	[TestMethod]
	[DataRow("given away")]
	[DataRow("removed")]
	[DataRow("cancelled")]
	[DataRow("relinked")]
	[DataRow("locked")]
	[DataRow("fees")]
	[DataRow("changed fee")]
	[DataRow("reserves")]
	[DataRow("recipient")]
	public void HospitalConsent_CardMustRemainAccessibleAndAuthorisedWithQuotedFees(string change)
	{
		using var fixture = new HospitalConsentFixture();
		var (card, bank) = fixture.GiveCard(2);
		var proposal = fixture.Offer("with card");
		switch (change)
		{
			case "given away": fixture.PayerBody.SetupGet(x => x.ExternalItems).Returns([]); break;
			case "removed": Mock.Get(card.Object.Parent).SetupGet(x => x.Deleted).Returns(true); break;
			case "cancelled": bank.Setup(x => x.IsAuthorisedPaymentItem(card.Object)).Returns(false); break;
			case "relinked": card.SetupGet(x => x.BankAccount).Returns(BankAccount(fixture.Currency.Object, 100M, id: 905).Object); break;
			case "locked": bank.Object.SetStatus(BankAccountStatus.Locked); break;
			case "fees": bank.Setup(x => x.CanWithdraw(12M, false)).Returns((false, "Insufficient funds for fees.")); break;
			case "changed fee": Mock.Get(bank.Object.BankAccountType).Setup(x => x.QuoteTransactionWithdrawalFees(bank.Object, 12M)).Returns(2M); break;
			case "reserves": bank.Object.Bank.CurrencyReserves[fixture.Currency.Object] = 1M; break;
			case "recipient": fixture.Hospital.SetupGet(x => x.BankAccount).Returns(BankAccount(fixture.Currency.Object, 0M, id: 902, status: BankAccountStatus.Closed).Object); break;
			default: Assert.Fail(change); break;
		}

		proposal.Accept();

		fixture.AssertNoBooking();
		Assert.AreEqual(100M, bank.Object.CurrentBalance);
		Assert.AreEqual(2, card.Object.CurrentUsesRemaining);
		Assert.IsEmpty(VirtualCashLedger.LedgerEntries(fixture.Hospital.Object));
	}

	[TestMethod]
	[DataRow(0, 0, false)]
	[DataRow(2, 1, false)]
	[DataRow(1, 0, true)]
	public void HospitalConsent_CardPaymentDebitsPayerOnceAndCreditsHospital(int uses, int remaining, bool sameBank)
	{
		using var fixture = new HospitalConsentFixture();
		var (card, bank) = fixture.GiveCard(uses);
		var recipient = BankAccount(fixture.Currency.Object, 0M, id: 903);
		if (sameBank)
		{
			recipient.SetupGet(x => x.Bank).Returns(bank.Object.Bank);
			fixture.Hospital.SetupGet(x => x.BankAccount).Returns(recipient.Object);
			bank.Object.Bank.CurrencyReserves[fixture.Currency.Object] = 0M;
		}

		var proposal = fixture.Offer("with card");
		fixture.AssertNoBooking();
		Assert.AreEqual(100M, bank.Object.CurrentBalance);
		Assert.AreEqual(uses, card.Object.CurrentUsesRemaining);
		proposal.Accept();
		proposal.Accept();

		Assert.AreEqual(88M, bank.Object.CurrentBalance);
		Assert.AreEqual(remaining, card.Object.CurrentUsesRemaining);
		Assert.AreEqual(sameBank ? 0M : 988M, bank.Object.Bank.CurrencyReserves[fixture.Currency.Object]);
		Assert.AreEqual(sameBank ? 12M : 0M, recipient.Object.CurrentBalance);
		Assert.AreEqual(sameBank ? 0M : 12M, VirtualCashLedger.Balance(fixture.Hospital.Object, fixture.Currency.Object));
		Assert.AreEqual(12M, fixture.Requests.Single().AmountPaid);
		Assert.AreEqual(0M, fixture.Requests.Single().DebtCharged);
		Assert.AreEqual(fixture.Requester.Object.Id, VirtualCashLedger.LedgerEntries(fixture.Hospital.Object).Single().ActorId);
		bank.Verify(x => x.CanWithdraw(12M, sameBank), Times.AtLeastOnce);
	}

	[TestMethod]
	public void HospitalConsent_CashNeedsExactChangeBeforeRemovingCoins()
	{
		using var fixture = new HospitalConsentFixture();
		var pile = fixture.GiveCash(15M);
		var exact = false;
		fixture.Currency.Setup(x => x.FindCoinsForAmount(3M, out exact)).Returns([]);
		var proposal = fixture.Offer("cash");

		proposal.Accept();

		fixture.AssertNoBooking();
		StringAssert.Contains(fixture.PayerOutput.Last(), "change");
		Assert.AreEqual(15M, pile.TotalValue);
	}

	[TestMethod]
	public void HospitalConsent_CashOfferDebitsOnlyRequesterAndGivesBothAReceipt()
	{
		using var fixture = new HospitalConsentFixture();
		var pile = fixture.GiveCash(12M);
		var proposal = fixture.Offer("cash");
		fixture.AssertNoBooking();
		Assert.AreEqual(12M, pile.TotalValue);

		proposal.Accept();

		var request = fixture.Requests.Single();
		Assert.AreEqual(12M, request.AmountPaid);
		Assert.AreEqual(0M, request.DebtCharged);
		Assert.AreEqual(12M, VirtualCashLedger.Balance(fixture.Hospital.Object, fixture.Currency.Object));
		Assert.AreEqual(0M, pile.TotalValue);
		StringAssert.Contains(fixture.PayerOutput.Last(), $"#{request.Id}");
		StringAssert.Contains(fixture.PatientOutput.Last(), $"#{request.Id}");
		StringAssert.Contains(fixture.PatientOutput.Last(), "requester paid");
	}

	[TestMethod]
	[DataRow("missing")]
	[DataRow("exhausted")]
	[DataRow("unauthorised")]
	[DataRow("wrong currency")]
	[DataRow("no account")]
	public void HospitalConsent_AnInvalidBankItemCannotMakeAnOffer(string reason)
	{
		using var fixture = new HospitalConsentFixture();
		var (card, bank) = fixture.GiveCard(1);
		switch (reason)
		{
			case "missing": fixture.PayerBody.SetupGet(x => x.ExternalItems).Returns([]); break;
			case "exhausted": Mock.Get(card.Object.Parent).SetupGet(x => x.Destroyed).Returns(true); break;
			case "unauthorised": bank.Setup(x => x.IsAuthorisedPaymentItem(card.Object)).Returns(false); break;
			case "wrong currency": bank.SetupGet(x => x.Currency).Returns(Currency(77).Object); break;
			case "no account": card.SetupGet(x => x.BankAccount).Returns((IBankAccount)null!); break;
			default: Assert.Fail(reason); break;
		}

		fixture.Request("with card");

		Assert.IsEmpty(fixture.Offers);
		Assert.IsEmpty(fixture.PatientOutput);
		fixture.AssertNoBooking();
		Assert.AreEqual(100M, bank.Object.CurrentBalance);
		Assert.AreEqual(1, card.Object.CurrentUsesRemaining);
	}

	[TestMethod]
	public void HospitalConsent_BankFeeIsQuotedToPayerOnly()
	{
		using var fixture = new HospitalConsentFixture();
		var (_, account) = fixture.GiveCard(0);
		Mock.Get(account.Object.BankAccountType)
			.Setup(x => x.QuoteTransactionWithdrawalFees(account.Object, 12M)).Returns(3M);

		var offer = fixture.Offer("with card");

		StringAssert.Contains(fixture.PayerOutput.Last(), "arm");
		StringAssert.Contains(fixture.PayerOutput.Last(), "bank fees");
		StringAssert.Contains(fixture.PayerOutput.Last(), "3");
		StringAssert.Contains(fixture.PatientOutput.Last(), "requester will pay");
		StringAssert.Contains(fixture.PatientOutput.Last(), "12");
		Assert.IsFalse(offer.Describe(fixture.Patient.Object).Contains("fees"));
		offer.Accept();
		StringAssert.Contains(fixture.PayerOutput.Last(), "bank fees");
		Assert.IsFalse(fixture.PatientOutput.Last().Contains("fees"));
	}

	[TestMethod]
	[DataRow("lost")]
	[DataRow("short")]
	[DataRow("change")]
	public void HospitalConsent_CheckCurrentCashAndReturnChangeToPayer(string condition)
	{
		using var fixture = new HospitalConsentFixture();
		var original = condition == "short" ? 9M : 15M;
		var pile = fixture.GiveCash(original);
		var exact = true;
		var coin = Mock.Of<ICoin>(x => x.Id == 7 && x.Value == 1M);
		fixture.Currency.Setup(x => x.FindCoinsForAmount(3M, out exact)).Returns(new Dictionary<ICoin, int> { [coin] = 3 });
		var proposal = fixture.Offer("cash");
		if (condition == "lost")
		{
			fixture.PayerBody.SetupGet(x => x.ExternalItems).Returns([]);
		}

		proposal.Accept();

		if (condition == "change")
		{
			Assert.AreEqual(Tuple.Create(coin, 3), pile.Coins.Single());
			Assert.AreEqual(12M, fixture.Requests.Single().AmountPaid);
			Assert.AreEqual(12M, VirtualCashLedger.Balance(fixture.Hospital.Object, fixture.Currency.Object));
			return;
		}

		fixture.AssertNoBooking();
		Assert.AreEqual(original, pile.TotalValue);
		StringAssert.Contains(fixture.PayerOutput.Last(), "accessible cash");
	}

	[TestMethod]
	public void HospitalConsent_InsufficientDebtLimitDoesNotCreateAccount()
	{
		using var fixture = new HospitalConsentFixture();
		fixture.Hospital.Setup(x => x.DebtAccountFor(fixture.Patient.Object, false))
			.Returns((IHospitalPatientDebtAccount?)null);
		fixture.Hospital.SetupGet(x => x.DefaultMaximumDebt).Returns(11M);

		fixture.Offer().Accept();

		fixture.AssertNoBooking();
		fixture.Hospital.Verify(x => x.DebtAccountFor(fixture.Patient.Object, true), Times.Never);
		StringAssert.Contains(fixture.PayerOutput.Last(), "debt limit");
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void HospitalConsent_ReviewedDefaultParametersCannotChangeAtAcceptance(bool changeDefault)
	{
		using var fixture = new HospitalConsentFixture();
		fixture.Service.SetupGet(x => x.ProcedureParameters).Returns("left arm");
		fixture.Command("hospital request \"Medical examination\" for patient debt");
		StringAssert.Contains(fixture.PatientOutput.Last(), "left arm");
		fixture.Service.SetupGet(x => x.ProcedureParameters).Returns(changeDefault ? "right arm" : "left arm");

		fixture.Offers.Single().Proposal.Accept();

		if (changeDefault)
		{
			fixture.AssertNoBooking();
			return;
		}

		Assert.AreEqual("left arm", fixture.Requests.Single().ProcedureParameters);
	}

	[TestMethod]
	[DataRow("with card")]
	[DataRow("cash")]
	public void HospitalConsent_DirectAccountPaymentChecksTenderBeforeOpeningAnAccount(string selection)
	{
		using var fixture = new HospitalConsentFixture();
		var amount = 12M;
		fixture.Currency.Setup(x => x.TryGetBaseCurrency("12", out amount)).Returns(true);
		var (card, bank) = fixture.GiveCard(1);
		bank.Object.SetStatus(BankAccountStatus.Suspended);
		fixture.Hospital.Setup(x => x.DebtAccountFor(fixture.Patient.Object, false))
			.Returns((IHospitalPatientDebtAccount?)null);

		fixture.Command($"hospital debt pay 12 for patient {selection}");

		fixture.Hospital.Verify(x => x.DebtAccountFor(fixture.Patient.Object, true), Times.Never);
		fixture.Account.Verify(x => x.Pay(It.IsAny<decimal>(), It.IsAny<string>()), Times.Never);
		Assert.AreEqual(100M, bank.Object.CurrentBalance);
		Assert.AreEqual(1, card.Object.CurrentUsesRemaining);
		fixture.AssertNoBooking();
	}
}
