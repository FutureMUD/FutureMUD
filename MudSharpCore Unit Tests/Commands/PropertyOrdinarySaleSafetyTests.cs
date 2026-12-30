#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Community;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Property;
using MudSharp.Framework;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;

namespace MudSharp_Unit_Tests.Commands;

[TestClass]
[DoNotParallelize]
public class PropertyOrdinarySaleSafetyTests
{
	[TestMethod]
	[DataRow(false, false, "NoAccount")]
	[DataRow(false, true, "NoAccount")]
	[DataRow(true, false, "NoAccount")]
	[DataRow(true, true, "NoAccount")]
	[DataRow(false, true, "Mismatch")]
	[DataRow(true, true, "Closed")]
	[DataRow(false, true, "Outstanding")]
	[DataRow(true, true, "Outstanding")]
	[DataRow(false, false, "RoundsToZero")]
	[DataRow(true, false, "RoundsToZero")]
	[DataRow(false, true, "InvalidShare")]
	[DataRow(true, true, "MixedOwners")]
	[DataRow(false, true, "ZeroShare")]
	public void OrdinaryPurchase_UnsafePayout_RejectsBeforePaymentOrTransfer(bool clanPurchase, bool bankPayment, string scenario)
	{
		var fixture = new Fixture(scenario);
		var before = fixture.Reserves[fixture.Currency];
		var output = BuilderWorkflowImprovementTests.Capture(fixture.Actor);
		fixture.Execute(clanPurchase, bankPayment);
		var reason = scenario switch
		{
			"Outstanding" => "revenue",
			"RoundsToZero" or "InvalidShare" or "ZeroShare" => "shares",
			_ => "account"
		};
		Assert.IsTrue(output.Any(x => x.Contains(reason, StringComparison.OrdinalIgnoreCase)), string.Join(Environment.NewLine, output));
		fixture.BuyerAccount.Verify(x => x.CanWithdraw(It.IsAny<decimal>(), It.IsAny<bool>()), Times.Never);
		fixture.BuyerAccount.Verify(x => x.WithdrawFromTransaction(It.IsAny<decimal>(), It.IsAny<string>()), Times.Never);
		fixture.Actor.VerifyGet(x => x.Body, Times.Never);
		foreach (var owner in fixture.Owners)
		{
			owner.Verify(x => x.CreditRevenue(It.IsAny<ICurrency>(), It.IsAny<decimal>(), It.IsAny<ICharacter>(),
				It.IsAny<IFrameworkItem>(), It.IsAny<string>(), It.IsAny<MudDateTime>()), Times.Never);
			owner.Verify(x => x.Delete(), Times.Never);
		}
		fixture.Property.Verify(x => x.SellProperty(It.IsAny<IFrameworkItem>()), Times.Never);
		Assert.AreEqual(before, fixture.Reserves[fixture.Currency]);
	}

	[TestMethod]
	[DataRow(false, false)]
	[DataRow(true, false)]
	[DataRow(false, true)]
	[DataRow(true, true)]
	public void OrdinaryPurchase_ValidBankAccounts_PaysAndTransfers(bool clanPurchase, bool splitOwnership)
	{
		var fixture = new Fixture(splitOwnership ? "ValidMultiOwner" : "Valid");
		var before = fixture.Reserves[fixture.Currency];
		var price = fixture.Property.Object.SaleOrder.ReservePrice;
		fixture.Execute(clanPurchase, true);
		fixture.BuyerAccount.Verify(x => x.WithdrawFromTransaction(price, It.IsAny<string>()), Times.Once);
		foreach (var owner in fixture.Owners)
		{
			owner.Verify(x => x.CreditRevenue(fixture.Currency, price * owner.Object.ShareOfOwnership, fixture.Actor.Object,
				fixture.Property.Object, It.IsAny<string>(), It.IsAny<MudDateTime>()), Times.Once);
		}
		fixture.Property.Verify(x => x.SellProperty(clanPurchase ? fixture.Clan : fixture.Actor.Object), Times.Once);
		Assert.AreEqual(before - price, fixture.Reserves[fixture.Currency]);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void OutrightSale_ZeroPrice_RequiresNoAccountOnlyIfNoOutstandingRevenue(bool outstanding)
	{
		var fixture = new Fixture(outstanding ? "ZeroPriceOutstanding" : "ZeroPrice");
		Assert.AreEqual(!outstanding, PropertyModule.CheckOrdinarySalePayout(fixture.Actor.Object, fixture.Property.Object, 0M));
	}

	[TestMethod]
	public void PropertyOwner_OutstandingRevenue_DetectsAnyCurrencyAndOnlyOwnRecord()
	{
		var world = BuilderWorkflowRegressionTests.World();
		world.SetupGet(x => x.BankAccounts).Returns(new All<IBankAccount>());
		var owner = new PropertyOwner(new MudSharp.Models.PropertyOwner { Id = 71, FrameworkItemId = 12, FrameworkItemType = "Clan" }, world.Object);
		var other = new PropertyOwner(new MudSharp.Models.PropertyOwner { Id = 72, FrameworkItemId = 12, FrameworkItemType = "Clan" }, world.Object);
		var saleCurrency = Mock.Of<ICurrency>(x => x.Id == 510);
		var otherCurrency = Mock.Of<ICurrency>(x => x.Id == 511);
		VirtualCashLedger.ClearInMemoryForTests();
		try
		{
			VirtualCashLedger.Credit(owner, otherCurrency, 10M, null, null, "PropertyRevenue", "Prior rent");
			Assert.AreEqual(0M, owner.RevenueCashBalance(saleCurrency));
			Assert.IsTrue(owner.HasOutstandingRevenue);
			Assert.IsFalse(other.HasOutstandingRevenue);
			Assert.IsTrue(VirtualCashLedger.Debit(owner, otherCurrency, 10M, null, null, "CashWithdrawal", "Collected rent",
				null, null, out var error), error);
			Assert.IsFalse(owner.HasOutstandingRevenue);
		}
		finally
		{
			VirtualCashLedger.ClearInMemoryForTests();
		}
	}

	private sealed class Fixture
	{
		internal readonly Mock<ICharacter> Actor;
		internal readonly Mock<IBankAccount> BuyerAccount = new();
		internal readonly Mock<IProperty> Property = new();
		internal readonly List<Mock<IPropertyOwner>> Owners = new();
		internal readonly IClan Clan = Mock.Of<IClan>(x => x.Id == 80 && x.Name == "Alder" && x.FullName == "Alder Council" && x.Alias == "alder" &&
			x.FrameworkItemType == "Clan");
		internal readonly ICurrency Currency = Mock.Of<ICurrency>(x => x.Id == 1 &&
			x.Describe(It.IsAny<decimal>(), It.IsAny<CurrencyDescriptionPatternType>()) == "100 crowns");
		internal readonly DecimalCounter<ICurrency> Reserves = new();
		private readonly IBank _bank;

		internal Fixture(string scenario)
		{
			var world = BuilderWorkflowRegressionTests.World();
			Actor = BuilderWorkflowRegressionTests.Actor(world.Object);
			var location = Mock.Of<IRoom>(x => x.Id == 25);
			Actor.SetupGet(x => x.Location).Returns(location);
			Actor.SetupGet(x => x.ClanMemberships).Returns(new[]
			{
				Mock.Of<IClanMembership>(x => x.Clan == Clan && x.NetPrivileges == ClanPrivilegeType.CanManageClanProperty)
			});
			var zone = Mock.Of<IEconomicZone>(x => x.Id == 2 && x.Gameworld == world.Object && x.Currency == Currency &&
				x.ConveyancingRooms == new[] { location } &&
				x.FinancialPeriodReferenceCalendar == Mock.Of<ICalendar>(c => c.CurrentDateTime == MudDateTime.Never));
			world.SetupGet(x => x.EconomicZones).Returns(new All<IEconomicZone> { zone });

			var seller = new Mock<IBankAccount>();
			seller.SetupGet(x => x.AccountStatus).Returns(scenario == "Closed" ? BankAccountStatus.Closed : BankAccountStatus.Active);
			seller.SetupGet(x => x.Currency).Returns(scenario == "Mismatch" ? Mock.Of<ICurrency>() : Currency);
			var owner = new Mock<IPropertyOwner>();
			owner.SetupGet(x => x.ShareOfOwnership).Returns(scenario switch
			{
				"InvalidShare" or "MixedOwners" or "ValidMultiOwner" => 0.5M,
				"ZeroShare" => 0M,
				_ => 1M
			});
			owner.SetupGet(x => x.RevenueAccount).Returns(scenario is "NoAccount" or "ZeroPrice" or "ZeroPriceOutstanding" ? null! : seller.Object);
			owner.SetupGet(x => x.HasOutstandingRevenue).Returns(scenario is "Outstanding" or "ZeroPriceOutstanding");
			Owners.Add(owner);
			if (scenario is "MixedOwners" or "ValidMultiOwner" or "ZeroShare")
			{
				var second = new Mock<IPropertyOwner>();
				second.SetupGet(x => x.ShareOfOwnership).Returns(scenario == "ZeroShare" ? 1M : 0.5M);
				if (scenario == "ValidMultiOwner") second.SetupGet(x => x.RevenueAccount).Returns(seller.Object);
				Owners.Add(second);
			}

			var price = scenario switch { "RoundsToZero" => 0.5M, "ZeroPrice" or "ZeroPriceOutstanding" => 0M, _ => 100M };
			var sale = Mock.Of<IPropertySaleOrder>(x => x.Id == 70 && x.ShowForSale && x.ReservePrice == price);
			Property.SetupGet(x => x.Id).Returns(31);
			Property.SetupGet(x => x.Name).Returns("Warehouse");
			Property.SetupGet(x => x.SaleOrder).Returns(sale);
			Property.SetupGet(x => x.EconomicZone).Returns(zone);
			Property.SetupGet(x => x.Gameworld).Returns(world.Object);
			Property.SetupGet(x => x.PropertyOwners).Returns(Owners.Select(x => x.Object));
			Property.Setup(x => x.HasKeyword("warehouse", It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);
			world.SetupGet(x => x.Properties).Returns(new All<IProperty> { Property.Object });

			Reserves[Currency] = 1000M;
			_bank = Mock.Of<IBank>(x => x.Id == 8 && x.Name == "Harbour Bank" && x.Code == "PORT" &&
				x.CurrencyReserves == Reserves && x.BankAccounts == new[] { BuyerAccount.Object });
			BuyerAccount.SetupGet(x => x.AccountStatus).Returns(BankAccountStatus.Active);
			BuyerAccount.SetupGet(x => x.AccountNumber).Returns(123);
			BuyerAccount.SetupGet(x => x.Currency).Returns(Currency);
			BuyerAccount.SetupGet(x => x.Bank).Returns(_bank);
			BuyerAccount.Setup(x => x.IsAuthorisedAccountUser(Actor.Object)).Returns(true);
			BuyerAccount.Setup(x => x.CanWithdraw(100M, false)).Returns((true, string.Empty));
		}

		internal void Execute(bool clanPurchase, bool bankPayment)
		{
			var game = TestObjectFactory.CreateUninitialized<Futuremud>();
			typeof(Futuremud).GetField("_banks", BindingFlags.Instance | BindingFlags.NonPublic)!
				.SetValue(game, new All<IBank> { _bank });
			var games = (List<Futuremud>)Futuremud.Games;
			games.Insert(0, game);
			try
			{
				var command = clanPurchase ? "clan buy Alder Warehouse" : "property buy Warehouse";
				if (bankPayment) command += " PORT:123";
				var module = clanPurchase ? ClanModule.Instance.Commands : PropertyModule.Instance.Commands;
				Assert.IsTrue(module.TCommands[clanPurchase ? "clan" : "property"]
					.Execute(Actor.Object, command, CharacterState.Awake, PermissionLevel.Any));
			}
			finally
			{
				games.Remove(game);
			}
		}
	}
}
