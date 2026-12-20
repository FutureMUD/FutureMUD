#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Construction;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.FutureProg;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;
using MudSharp.Character;
using MudSharp.Economy.Currency;
using MudSharp.Economy;
using MudSharp.Framework;
using MudSharp.Commands.Modules;
using MudSharp.Economy.Payment;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;

namespace MudSharp_Unit_Tests.Economy;

[TestClass]
[DoNotParallelize]
public class RemandCashPaymentSecurityTests
{
	[TestMethod]
	public void ReturnedBail_RetainsUnpaidClaimAndSettlesExactBalanceAfterTreasuryIsFunded()
	{
		var currency = Mock.Of<ICurrency>(x => x.Id == 17);
		var authority = Mock.Of<ILegalAuthority>(x => x.Id == 317 && x.FrameworkItemType == "LegalAuthority");
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.Currencies).Returns(new All<ICurrency> { currency });
		world.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.Gameworld).Returns(world.Object);
		actor.SetupGet(x => x.PersonalName).Returns(Mock.Of<MudSharp.Character.Name.IPersonalName>());
		actor.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
		actor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		var reserves = new DecimalCounter<ICurrency>();
		var bank = Mock.Of<IBank>(x => x.CurrencyReserves == reserves);
		var account = Mock.Of<IBankAccount>(x => x.Bank == bank && x.Currency == currency);
		var posted = new Dictionary<long, decimal> { [456L] = 10M, [457L] = 2.5M };
		var entries = new List<EconomicActivityEvent>();
		var analytics = new Mock<IEconomyAnalyticsService>();
		analytics.Setup(x => x.RecordActivity(It.IsAny<EconomicActivityEvent>())).Callback<EconomicActivityEvent>(entries.Add);
		world.SetupGet(x => x.EconomyAnalytics).Returns(analytics.Object);
		var due = new BailRefundDue(actor.Object, authority, currency, 12.5M, posted);
		BailRefundDue.InitialiseEffectType();
		var restored = (BailRefundDue)Effect.LoadEffect(due.SaveToXml(new Dictionary<IEffect, TimeSpan>()), actor.Object);
		Assert.AreEqual(12.5M, restored.Amount);
		Assert.AreEqual(authority.Id, restored.AuthorityId);
		Assert.AreEqual(due.SettlementId, restored.SettlementId);
		Assert.AreEqual(currency.Id, restored.CurrencyId);

		VirtualCashLedger.ClearInMemoryForTests();
		try
		{
			CrimeModule.PayBailRefund(actor.Object, authority, restored, account, false);
			actor.Verify(x => x.RemoveEffect(restored, false), Times.Never);
			Assert.AreEqual(0M, reserves[currency]);
			Assert.IsEmpty(entries);
			VirtualCashLedger.Credit(authority, currency, 20M, null, null, "Cash", "opening");
			CrimeModule.PayBailRefund(actor.Object, authority, restored, account, false);
			Assert.AreEqual(7.5M, VirtualCashLedger.Balance(authority, currency));
			Assert.HasCount(2, entries);
			foreach (var entry in entries)
			{
				Assert.AreEqual("Crime", entry.ReferenceType);
				Assert.AreEqual(posted[entry.ReferenceId!.Value], entry.Amount);
				Assert.AreEqual(EconomicVolumeClassification.Refund | EconomicVolumeClassification.GeneralTransfer, entry.Classification);
			}
			Assert.AreEqual(12.5M, reserves[currency]);
			Mock.Get(account).Verify(x => x.DepositFromTransaction(12.5M, "Bail refund"), Times.Once);
			actor.Verify(x => x.RemoveEffect(restored, false), Times.Once);
		}
		finally
		{
			VirtualCashLedger.ClearInMemoryForTests();
		}
	}

	[TestMethod]
	[DataRow(false, true)]
	[DataRow(true, true)]
	[DataRow(true, false)]
	public void ReturnBailCommand_SurrendersAndPaysOnceWhenFundsAreAvailable(bool initiallyFunded, bool stillArrestable)
	{
		using var f = new PaymentFixture();
		f.Currency.SetupGet(x => x.Id).Returns(11);
		var desk = new Mock<IRoom>();
		var storage = new Mock<IRoom>();
		storage.SetupGet(x => x.GameItems).Returns([f.Bundle.Object]);
		f.Bundle.Setup(x => x.AffectedBy<PrisonerBelongings>(f.Actor.Object)).Returns(true);
		var authority = new Mock<ILegalAuthority>();
		authority.SetupGet(x => x.Id).Returns(99);
		authority.SetupGet(x => x.FrameworkItemType).Returns("LegalAuthority");
		authority.SetupGet(x => x.Currency).Returns(f.Currency.Object);
		authority.SetupGet(x => x.PrisonLocation).Returns(desk.Object);
		authority.SetupGet(x => x.PrisonerBelongingsStorageLocation).Returns(storage.Object);
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.Currencies).Returns(new All<ICurrency> { f.Currency.Object });
		world.SetupGet(x => x.LegalAuthorities).Returns(new All<ILegalAuthority> { authority.Object });
		world.Setup(x => x.GetStaticString("ReturnFromBailEmote")).Returns("@ returns.");
		f.Actor.SetupGet(x => x.Gameworld).Returns(world.Object);
		f.Actor.SetupGet(x => x.Location).Returns(desk.Object);
		f.Actor.SetupGet(x => x.PersonalName).Returns(Mock.Of<MudSharp.Character.Name.IPersonalName>());
		f.Actor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		f.Body.Setup(x => x.CanGet(f.Change.Object, 0, ItemCanGetIgnore.None)).Returns(true);
		var law = Mock.Of<ILaw>(x => x.CanBeArrested == stillArrestable && x.EnforcementStrategy == EnforcementStrategy.ArrestAndDetain);
		authority.Setup(x => x.KnownCrimesForIndividual(f.Actor.Object)).Returns([Mock.Of<ICrime>(x => x.Law == law && x.BailPosted)]);
		var bond = new OnBail(f.Actor.Object, authority.Object, MudDateTime.Never, 90M);
		var stillOnBail = true;
		BailRefundDue? pending = null;
		f.Actor.Setup(x => x.EffectsOfType(It.IsAny<Predicate<OnBail>>())).Returns(() => stillOnBail ? [bond] : []);
		f.Actor.Setup(x => x.EffectsOfType(It.IsAny<Predicate<BailRefundDue>>())).Returns(() => pending is null ? [] : [pending]);
		f.Actor.Setup(x => x.AddEffect(It.IsAny<IEffect>())).Callback<IEffect>(effect => pending = (BailRefundDue)effect);
		f.Actor.Setup(x => x.RemoveEffect(It.IsAny<IEffect>(), false)).Callback(() => pending = null);
		authority.Setup(x => x.IncarcerateCriminal(f.Actor.Object)).Callback(() => stillOnBail = false);
		authority.Setup(x => x.EndBail(f.Actor.Object, false)).Callback(() => stillOnBail = false);
		var command = typeof(CrimeModule).GetMethod("ReturnBail", BindingFlags.NonPublic | BindingFlags.Static)!;
		VirtualCashLedger.ClearInMemoryForTests();
		try
		{
			if (initiallyFunded) VirtualCashLedger.Credit(authority.Object, f.Currency.Object, 90M, null, null, "Cash", "bond");
			command.Invoke(null, [f.Actor.Object, "returnbail"]);
			authority.Verify(x => x.IncarcerateCriminal(f.Actor.Object), stillArrestable ? Times.Once() : Times.Never());
			f.Actor.Verify(x => x.RemoveAllEffects(It.IsAny<Predicate<AwaitingSentencing>>(), true),
				stillArrestable ? Times.Never() : Times.Once());
			f.Container.Verify(x => x.Put(f.Actor.Object, f.Change.Object, true),
				initiallyFunded && stillArrestable ? Times.Once() : Times.Never());
			Assert.IsFalse(stillOnBail);
			command.Invoke(null, [f.Actor.Object, "returnbail"]);
			if (!initiallyFunded)
			{
				Assert.IsNotNull(pending);
				VirtualCashLedger.Credit(authority.Object, f.Currency.Object, 90M, null, null, "Cash", "fund claim");
				command.Invoke(null, [f.Actor.Object, "returnbail claim"]);
			}
			Assert.IsNull(pending);
			command.Invoke(null, [f.Actor.Object, "returnbail claim"]);
			Assert.AreEqual(0M, VirtualCashLedger.Balance(authority.Object, f.Currency.Object));
			Assert.AreEqual(1, VirtualCashLedger.LedgerEntries(authority.Object).Count(x => x.Amount == -90M));
		}
		finally
		{
			VirtualCashLedger.ClearInMemoryForTests();
		}
	}

	[TestMethod]
	[DataRow(false, false, 10, 35)]
	[DataRow(true, false, 25, 35)]
	[DataRow(false, true, 25, 20)]
	public void PrivateLawyerSettlement_PostsTheCorrectBankBacking(bool cashPayer, bool sameBank,
		int sourceReserves, int destinationReserves)
	{
		var currency = Mock.Of<ICurrency>();
		var source = new DecimalCounter<ICurrency> { [currency] = 25M };
		var destination = new DecimalCounter<ICurrency> { [currency] = 20M };
		var payer = Mock.Of<IBank>(x => x.CurrencyReserves == source);
		var receiver = sameBank ? payer : Mock.Of<IBank>(x => x.CurrencyReserves == destination);
		var debit = Mock.Of<IBankAccount>(x => x.Bank == payer);
		var credit = Mock.Of<IBankAccount>(x => x.Bank == receiver);
		CrimeModule.SettlePrivateLawyerFee(cashPayer ? null : debit, credit, currency, 15M, "case");
		Assert.AreEqual((decimal)sourceReserves, source[currency]);
		Assert.AreEqual((decimal)destinationReserves, destination[currency]);
		Mock.Get(credit).Verify(x => x.DepositFromTransaction(15M, "case"), Times.Once);
		Mock.Get(debit).Verify(x => x.WithdrawFromTransaction(15M, It.IsAny<string>()), cashPayer ? Times.Never() : Times.Once());
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void LawyerCashPayment_ExhaustedRemotePile_ReturnsChangeToCustody(bool containerHasCapacity)
	{
		using var fixture = new PaymentFixture();
		fixture.Container.Setup(x => x.CanPut(fixture.Change.Object)).Returns(containerHasCapacity);
		var payment = fixture.LawyerPayment([fixture.Bundle.Object]);

		payment.TakePayment(10M);

		Assert.IsNull(fixture.Source.Object.ContainedIn, "The exhausted source pile loses its container.");
		Assert.AreSame(fixture.Bundle.Object, fixture.Change.Object.ContainedIn);
		fixture.Container.Verify(x => x.Put(null, fixture.Change.Object, true), Times.Once);
		fixture.Body.Verify(x => x.CanGet(It.IsAny<IGameItem>(), It.IsAny<int>(), It.IsAny<ItemCanGetIgnore>()), Times.Never);
		fixture.Body.Verify(x => x.Get(It.IsAny<IGameItem>(), It.IsAny<int>(), null, It.IsAny<bool>(), It.IsAny<ItemCanGetIgnore>()), Times.Never);
	}

	[TestMethod]
	public void OtherCashPayment_ExhaustedNormalPile_PreservesSourceContainerForChange()
	{
		using var fixture = new PaymentFixture();
		fixture.Body.SetupGet(x => x.ExternalItems).Returns([fixture.Bundle.Object]);
		fixture.Container.Setup(x => x.CanPut(fixture.Change.Object)).Returns(true);

		new OtherCashPayment(fixture.Currency.Object, fixture.Actor.Object).TakePayment(10M);

		Assert.AreSame(fixture.Bundle.Object, fixture.Change.Object.ContainedIn);
		fixture.Container.Verify(x => x.Put(null, fixture.Change.Object, true), Times.Once);
	}

	[TestMethod]
	public void LawyerCashPayment_NoCustodyBundle_PreservesCarriedCashChange()
	{
		using var fixture = new PaymentFixture();
		fixture.Source.SetupGet(x => x.ContainedIn).Returns((IGameItem)null!);
		fixture.Body.SetupGet(x => x.ExternalItems).Returns([fixture.Source.Object]);
		fixture.Body.Setup(x => x.CanGet(fixture.Change.Object, 0, ItemCanGetIgnore.None)).Returns(true);

		fixture.LawyerPayment([]).TakePayment(10M);

		fixture.Body.Verify(x => x.Get(fixture.Change.Object, 0, null, true, ItemCanGetIgnore.None), Times.Once);
		fixture.Container.Verify(x => x.Put(null, It.IsAny<IGameItem>(), true), Times.Never);
	}

	[TestMethod]
	public void LawyerCashPayment_ExactFee_DoesNotCreateChange()
	{
		using var fixture = new PaymentFixture();

		fixture.LawyerPayment([fixture.Bundle.Object]).TakePayment(100M);

		fixture.Change.Verify(x => x.Login(), Times.Never);
		fixture.Container.Verify(x => x.Put(null, It.IsAny<IGameItem>(), true), Times.Never);
	}

	private sealed class PaymentFixture : IDisposable
	{
		private readonly IGameItemProto _previousPrototype = CurrencyGameItemComponentProto.ItemPrototype;
		public Mock<ICurrency> Currency { get; } = new();
		public Mock<ICharacter> Actor { get; } = new();
		public Mock<IBody> Body { get; } = new();
		public Mock<IGameItem> Bundle { get; } = new();
		public Mock<IContainer> Container { get; } = new();
		public Mock<IGameItem> Source { get; } = new();
		public Mock<IGameItem> Change { get; } = new();

		public PaymentFixture()
		{
			Actor.SetupGet(x => x.Body).Returns(Body.Object);
			Body.SetupGet(x => x.ExternalItems).Returns(Array.Empty<IGameItem>());
			Bundle.Setup(x => x.GetItemType<IContainer>()).Returns(Container.Object);
			Container.SetupGet(x => x.Contents).Returns([Source.Object]);
			Container.Setup(x => x.Put(null, Change.Object, true))
				.Callback(() => Change.SetupGet(x => x.ContainedIn).Returns(Bundle.Object));
			Source.SetupGet(x => x.ContainedIn).Returns(Bundle.Object);
			Source.Setup(x => x.Delete()).Callback(() => Source.SetupGet(x => x.ContainedIn).Returns((IGameItem)null!));
			var pile = new Mock<ICurrencyPile>();
			pile.SetupGet(x => x.Parent).Returns(Source.Object);
			Source.Setup(x => x.IsItemType<ICurrencyPile>()).Returns(true);
			Source.Setup(x => x.GetItemType<ICurrencyPile>()).Returns(pile.Object);
			var coin = Mock.Of<ICoin>(x => x.Value == 100M);
			Currency.Setup(x => x.FindCurrency(It.IsAny<IEnumerable<ICurrencyPile>>(), It.IsAny<decimal>()))
				.Returns<IEnumerable<ICurrencyPile>, decimal>((piles, _) => piles.ToDictionary(x => x, _ => new Dictionary<ICoin, int> { [coin] = 1 }));
			var exact = true;
			Currency.Setup(x => x.FindCoinsForAmount(90M, out exact)).Returns(new Dictionary<ICoin, int> { [Mock.Of<ICoin>(x => x.Value == 1M)] = 90 });
			Change.Setup(x => x.GetItemType<ICurrencyPile>()).Returns(Mock.Of<ICurrencyPile>());
			var prototype = new Mock<IGameItemProto>();
			prototype.Setup(x => x.CreateNew(null)).Returns(Change.Object);
			CurrencyGameItemComponentProto.ItemPrototype = prototype.Object;
		}

		public OtherCashPayment LawyerPayment(IReadOnlyList<IGameItem> bundles)
		{
			var module = typeof(OtherCashPayment).Assembly.GetType("MudSharp.Commands.Modules.CrimeModule")!;
			return (OtherCashPayment)module.GetMethod("CreateLawyerCashPayment", BindingFlags.Static | BindingFlags.NonPublic)!
				.Invoke(null, [Currency.Object, Actor.Object, bundles])!;
		}

		public void Dispose() => CurrencyGameItemComponentProto.ItemPrototype = _previousPrototype;
	}
}
