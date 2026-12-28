#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Shoppers;
using MudSharp.Economy.Wages;
using MudSharp.Economy.Civil;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.PerceptionEngine;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp_Unit_Tests;

public partial class MudDateTimeTests
{
	[TestMethod]
	public void WagePriority_RetryableStapleRetainsPriorityOnlyUntilClosedOrExpired()
	{
		var (world, zone, _) = PopulationShopperWorld(0M);
		var group = new WageGroup(1, zone.Id, zone.Currency.Id, "Test group");
		var morning = _testCalendar.CurrentDateTime + MudTimeSpan.FromHours(9);
		var later = morning + MudTimeSpan.FromHours(1);
		// Scheduling committed before the sale rolled back. The next listener is tomorrow.
		WageShopper.RegisterLoaders();
		var staple = (WageShopper)ShopperBase.LoadShopper(new MudSharp.Models.Shopper
		{
			Id = 76, Name = "Food", Type = "wage", EconomicZoneId = zone.Id,
			Interval = "every 1 days +000", NextDate = (morning + MudTimeSpan.FromDays(1)).GetDateTimeString(),
			Definition = $"""
				<Wage group="1" population="2" limit="10" armed="true" staple="true" slot="{morning.GetDateTimeString()}">
					<Line shop="3" merchandise="5" reserve="1" essential="true" />
				</Wage>
				"""
		}, world.Object);
		try
		{
			world.SetupGet(x => x.Shoppers).Returns(new All<IShopper> { staple });
			Assert.AreSame(staple, WageService.DueStaples(world.Object, group, later).Single());
			Assert.IsEmpty(WageService.DueStaples(world.Object, group, later + MudTimeSpan.FromDays(1)));
			WageService.SkipOutstanding(world.Object, group, staple, "Closed on retry.");
			Assert.IsEmpty(WageService.DueStaples(world.Object, group, later));
			CivilRegistry.For(world.Object).Remove(zone.Id, WageService.ReceiptKind, $"visit:{staple.Id}:{staple.Slot}");
			Assert.IsEmpty(WageService.DueStaples(world.Object, group, later));
			Assert.AreSame(staple, WageService.DueStaples(world.Object, group, staple.NextShop).Single());
		}
		finally
		{
			staple.ReleaseListener();
		}
	}

	[TestMethod]
	public void ShopperRun_RequiresTheIdOrFullNameAndRunsJustOneBuyer()
	{
		var world = new Mock<IFuturemud>();
		var actor = Mock.Of<ICharacter>(x => x.Gameworld == world.Object && x.OutputHandler == Mock.Of<IOutputHandler>());
		var buyer = new Mock<IShopper>();
		buyer.SetupGet(x => x.Id).Returns(17);
		buyer.SetupGet(x => x.Name).Returns("Harbour buyer");
		buyer.Setup(x => x.RunExtraVisit(actor)).Returns("One visit.");
		buyer.SetupGet(x => x.NextShop).Returns(_testCalendar.CurrentDateTime);
		var other = Mock.Of<IShopper>(x => x.Id == 18 && x.Name == "Harbour household");
		world.SetupGet(x => x.Shoppers).Returns(new All<IShopper> { buyer.Object, other });
		var command = typeof(EconomyModule).GetMethod("Shopper", BindingFlags.NonPublic | BindingFlags.Static)!
			.CreateDelegate<Action<ICharacter, string>>();
		command(actor, "shopper run");
		command(actor, "shopper run Harbour");
		command(actor, "shopper run 17 extra");
		buyer.Verify(x => x.RunExtraVisit(actor), Times.Never);
		command(actor, "shopper run 17");
		command(actor, "shopper run \"Harbour buyer\"");
		buyer.Verify(x => x.RunExtraVisit(actor), Times.Exactly(2));
		buyer.Verify(x => x.DoShop(), Times.Never);
		Mock.Get(other).Verify(x => x.RunExtraVisit(actor), Times.Never);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void DoShop_ItemCallbacksReceiveItemOrLegacyShop(bool legacyShopSignature)
	{
		using var database = new InMemoryDatabaseTestScope();
		var world = new Mock<IFuturemud>();
		var shop = new Mock<IShop>();
		var item = Mock.Of<IGameItem>(x => x.Quantity == 1);
		var merchandise = Mock.Of<IMerchandise>();
		const decimal price = 5.0m;
		var zone = Mock.Of<IEconomicZone>(x => x.Id == 1 &&
			x.FinancialPeriodReferenceCalendar == _testCalendar && x.Currency == Mock.Of<ICurrency>());
		shop.SetupGet(x => x.Id).Returns(1);
		shop.SetupGet(x => x.Name).Returns("Market Bakery");
		shop.SetupGet(x => x.EconomicZone).Returns(zone);
		shop.SetupGet(x => x.IsReadyToDoBusiness).Returns(true);
		shop.SetupGet(x => x.IsTrading).Returns(true);
		shop.SetupGet(x => x.AllMerchandiseForVirtualShoppers).Returns([(item, merchandise, price)]);
		var charged = 4M;
		shop.Setup(x => x.TryBuyVirtualShopper(merchandise, item, 1, 5M, 0, It.IsAny<IShopper>(), out charged))
			.Returns(true);
		Mock.Get(zone.Currency).Setup(x => x.Describe(4M, CurrencyDescriptionPatternType.ShortDecimal)).Returns("four coins");
		world.SetupGet(x => x.Shops).Returns(new All<IShop> { shop.Object });
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var selection = CreateShopperProg(1, ProgVariableTypes.Boolean, ProgVariableTypes.Shop);
		var shopWeight = CreateShopperProg(2, ProgVariableTypes.Number, ProgVariableTypes.Shop);
		selection.Setup(x => x.ExecuteBool(shop.Object)).Returns(true);
		shopWeight.Setup(x => x.ExecuteDouble(1.0, shop.Object)).Returns(1.0);
		world.SetupGet(x => x.AlwaysTrueProg).Returns(selection.Object);
		world.SetupGet(x => x.AlwaysOneProg).Returns(shopWeight.Object);
		var firstParameter = legacyShopSignature ? ProgVariableTypes.Shop : ProgVariableTypes.Item;
		var eligibility = CreateShopperProg(3, ProgVariableTypes.Boolean, firstParameter,
			ProgVariableTypes.Merchandise, ProgVariableTypes.Number);
		var weight = CreateShopperProg(4, ProgVariableTypes.Number, firstParameter,
			ProgVariableTypes.Merchandise, ProgVariableTypes.Number);
		object expected = legacyShopSignature ? shop.Object : item;
		eligibility.Setup(x => x.ExecuteBool(expected, merchandise, price)).Returns(true);
		weight.Setup(x => x.ExecuteDouble(1.0, expected, merchandise, price)).Returns(1.0);
		world.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>
		{
			selection.Object, shopWeight.Object, eligibility.Object, weight.Object
		});
		var builder = Mock.Of<ICharacter>(x => x.Gameworld == world.Object &&
			x.OutputHandler == Mock.Of<IOutputHandler>());
		using var shopper = new TestShopper(world.Object, zone);
		shopper.LoadCallbacks(legacyShopSignature ? 3 : 1, legacyShopSignature ? 4 : 2);
		if (!legacyShopSignature)
		{
			Assert.IsTrue(shopper.BuildingCommand(builder, new StringStack("item 3")));
			Assert.IsTrue(shopper.BuildingCommand(builder, new StringStack("itemweight 4")));
		}
		else
		{
			Assert.IsFalse(shopper.BuildingCommand(builder, new StringStack("item 3")));
			Assert.IsFalse(shopper.BuildingCommand(builder, new StringStack("itemweight 4")));
		}

		var scheduled = shopper.NextShop;
		var extra = shopper.RunExtraVisit(builder);
		StringAssert.Contains(extra, "Market Bakery");
		StringAssert.Contains(extra, "four coins");
		Assert.AreSame(scheduled, shopper.NextShop);

		eligibility.Verify(x => x.ExecuteBool(expected, merchandise, price), Times.Once);
		weight.Verify(x => x.ExecuteDouble(1.0, expected, merchandise, price), Times.Once);
		shop.Verify(x => x.TryBuyVirtualShopper(merchandise, item, 1, 5M, 0, shopper, out charged), Times.Once);

		shopper.DoShop();
		Assert.IsTrue(shopper.NextShop > scheduled);
		shop.Verify(x => x.TryBuyVirtualShopper(merchandise, item, 1, 5M, 0, shopper, out charged), Times.Exactly(2));
		shop.Setup(x => x.TryBuyVirtualShopper(merchandise, item, 1, 5M, 0, shopper, out charged)).Returns(false);
		StringAssert.Contains(shopper.RunExtraVisit(builder), "Bought 0 items");
	}

	[TestMethod]
	public void PopulationVisit_OverdueReloadKeepsHourAndOneVisitPausesAcrossRestart()
	{
		using var database = new InMemoryDatabaseTestScope();
		var (world, zone, market) = PopulationShopperWorld(1M);
		var shop = TradingShopForPopulation(3, zone, market);
		var merch = Mock.Of<IMerchandise>(x => x.Id == 5 && x.WillSell && x.MerchandiseType == MerchandiseType.Item);
		shop.SetupGet(x => x.Merchandises).Returns([merch]);
		var item = Mock.Of<IGameItem>(x => x.Id == 6 && x.Quantity == 4);
		shop.Setup(x => x.StockedItems(merch)).Returns([item]);
		shop.Setup(x => x.GetPriceCalculation(null, merch, 1, ShopDealApplicability.Sell))
			.Returns(Mock.Of<IShopPriceCalculation>(x => x.TotalPrice == 3M));
		decimal price = 3M;
		shop.Setup(x => x.TryBuyVirtualShopper(merch, item, 1, 4M, 2, It.IsAny<IShopper>(), out price)).Returns(true);
		world.SetupGet(x => x.Shops).Returns(new All<IShop> { shop.Object });

		var appointment = _testCalendar.CurrentDateTime + MudTimeSpan.FromHours(9);
		_testClock.SetTime(MudTime.CreatePrimaryTime(0, 15, 10, _utcTimezone, _testClock));
		var row = new MudSharp.Models.Shopper
		{
			Id = 72, Name = "Test households", Type = "population", EconomicZoneId = zone.Id,
			Interval = "every 1 days +000", NextDate = appointment.GetDateTimeString(),
			Definition = """
				<Shopper valid="true" paused="false" once="true">
					<Population>2</Population><Budget>4</Budget><Units>3</Units>
					<Lines><Line shop="3" merchandise="5" reserve="2" essential="true" /></Lines>
				</Shopper>
				"""
		};
		var shopper = SaveAndLoadPopulationShopper(world.Object, row);
		try
		{
			Assert.AreEqual(appointment + MudTimeSpan.FromHours(24), shopper.NextShop);
			var builder = Mock.Of<ICharacter>(x => x.Id == 406 && x.Gameworld == world.Object &&
				x.OutputHandler == Mock.Of<IOutputHandler>());
			Assert.IsTrue(shopper.BuildingCommand(builder, new StringStack("preview")));
			shop.Verify(x => x.TryBuyVirtualShopper(merch, item, 1, It.IsAny<decimal>(), 2,
				It.IsAny<IShopper>(), out price), Times.Never);
			var next = shopper.NextShop;
			StringAssert.Contains(shopper.RunExtraVisit(builder), "Spent");
			Assert.AreSame(next, shopper.NextShop);
			using (new FMDB())
			{
				var saved = FMDB.Context.Shoppers.Find(row.Id)!;
				Assert.AreEqual(appointment.GetDateTimeString(), saved.NextDate);
				Assert.AreEqual("true", (string?)XElement.Parse(saved.Definition).Attribute("once"));
				StringAssert.Contains(FMDB.Context.ShopperLogs.Single(x => x.LogType == "manual").LogEntry, "#406");
			}

			shop.Verify(x => x.TryBuyVirtualShopper(merch, item, 1, 4M, 2, shopper, out price), Times.Once);
			shopper.DoShop();
			shop.Verify(x => x.TryBuyVirtualShopper(merch, item, 1, 4M, 2, shopper, out price), Times.Exactly(2));
		}
		finally
		{
			shopper.ReleaseListener();
		}

		using (new FMDB())
		{
			var persisted = FMDB.Context.Shoppers.Find(row.Id)!;
			Assert.AreEqual("true", (string?)XElement.Parse(persisted.Definition).Attribute("paused"));
			shopper = (ShopperBase)ShopperBase.LoadShopper(persisted, world.Object);
		}

		try
		{
			StringAssert.Contains(shopper.RunExtraVisit(Mock.Of<ICharacter>()), "paused");
			shopper.DoShop();
			shop.Verify(x => x.TryBuyVirtualShopper(merch, item, 1, It.IsAny<decimal>(), 2,
				It.IsAny<IShopper>(), out price), Times.Exactly(2));
		}
		finally
		{
			shopper.ReleaseListener();
		}
	}

	private (Mock<IFuturemud> World, IEconomicZone Zone, IMarket Market) PopulationShopperWorld(decimal stress)
	{
		var world = new Mock<IFuturemud>();
		var zone = Mock.Of<IEconomicZone>(x => x.Id == 1 &&
			x.FinancialPeriodReferenceCalendar == _testCalendar && x.Currency == Mock.Of<ICurrency>());
		world.SetupGet(x => x.EconomicZones).Returns(new All<IEconomicZone> { zone });
		world.SetupGet(x => x.Calendars).Returns(new All<ICalendar> { _testCalendar });
		world.SetupGet(x => x.Clocks).Returns(new All<IClock> { _testClock });
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var market = Mock.Of<IMarket>(x => x.EconomicZone == zone);
		var population = Mock.Of<IMarketPopulation>(x => x.Id == 2 && x.Market == market && x.CurrentStress == stress);
		world.SetupGet(x => x.MarketPopulations).Returns(new All<IMarketPopulation> { population });
		return (world, zone, market);
	}

	private static Mock<IShop> TradingShopForPopulation(long id, IEconomicZone zone, IMarket market)
	{
		var shop = new Mock<IShop>();
		shop.SetupGet(x => x.Id).Returns(id);
		shop.SetupGet(x => x.EconomicZone).Returns(zone);
		shop.SetupGet(x => x.MarketForPricingPurposes).Returns(market);
		shop.SetupGet(x => x.IsTrading).Returns(true);
		shop.SetupGet(x => x.IsReadyToDoBusiness).Returns(true);
		return shop;
	}

	private static ShopperBase SaveAndLoadPopulationShopper(IFuturemud world, MudSharp.Models.Shopper row)
	{
		PopulationShopper.RegisterLoaders();
		using (new FMDB())
		{
			FMDB.Context.Shoppers.Add(row);
			FMDB.Context.SaveChanges();
		}

		return (ShopperBase)ShopperBase.LoadShopper(row, world);
	}

	[TestMethod]
	public void PopulationVisit_EmptyVisitLogsReservePriceAndStressSeparately()
	{
		using var database = new InMemoryDatabaseTestScope();
		var (world, zone, market) = PopulationShopperWorld(1M);
		var shop = TradingShopForPopulation(3, zone, market);
		var lines = new List<IMerchandise>();
		foreach (var id in new long[] { 5, 6, 7 })
		{
			var line = Mock.Of<IMerchandise>(x => x.Id == id && x.WillSell && x.MerchandiseType == MerchandiseType.Item);
			lines.Add(line);
			var item = Mock.Of<IGameItem>(x => x.Id == id + 10 && x.Quantity == 2);
			shop.Setup(x => x.StockedItems(line)).Returns([item]);
			var price = id == 6 ? 5M : 1M;
			shop.Setup(x => x.GetPriceCalculation(null, line, 1, ShopDealApplicability.Sell))
				.Returns(Mock.Of<IShopPriceCalculation>(x => x.TotalPrice == price));
		}
		shop.SetupGet(x => x.Merchandises).Returns(lines);
		world.SetupGet(x => x.Shops).Returns(new All<IShop> { shop.Object });
		var row = new MudSharp.Models.Shopper
		{
			Id = 74, Name = "Test demand", Type = "population", EconomicZoneId = zone.Id,
			Interval = "every 1 days +000",
			NextDate = (_testCalendar.CurrentDateTime + MudTimeSpan.FromHours(2)).GetDateTimeString(),
			Definition = """
				<Shopper valid="true" paused="false" once="false">
					<Population>2</Population><Budget>4</Budget><Units>1</Units>
					<Lines>
						<Line shop="3" merchandise="5" reserve="2" essential="true" />
						<Line shop="3" merchandise="6" reserve="1" essential="true" />
						<Line shop="3" merchandise="7" reserve="1" essential="false" />
					</Lines>
				</Shopper>
				"""
		};
		var shopper = SaveAndLoadPopulationShopper(world.Object, row);
		try
		{
			shopper.DoShop();
			using var scope = new FMDB();
			var entry = FMDB.Context.ShopperLogs.Single(x => x.ShopperId == row.Id).LogEntry!;
			StringAssert.Contains(entry, "reserve of 2");
			StringAssert.Contains(entry, "above the remaining budget");
			StringAssert.Contains(entry, "Stress left no allowance");
			decimal paid = 0M;
			shop.Verify(x => x.TryBuyVirtualShopper(It.IsAny<IMerchandise>(), It.IsAny<IGameItem>(),
				It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<int>(), It.IsAny<IShopper>(), out paid), Times.Never);
		}
		finally
		{
			shopper.ReleaseListener();
		}
	}

	[TestMethod]
	[DataRow(0, 10, 2, 1)]
	[DataRow(100, 10, 2, 0)]
	[DataRow(0, 3, 2, 0)]
	[DataRow(0, 10, 1, 0)]
	public void PopulationVisit_EssentialsHavePriorityAndShareCapsWithDiscretionaryItems(
		int stressPercent, int budget, int units, int extras)
	{
		using var database = new InMemoryDatabaseTestScope();
		var (world, zone, market) = PopulationShopperWorld(stressPercent / 100M);
		var sold = new List<(long Product, decimal Available)>();
		var shops = new All<IShop>();
		foreach (var id in new long[] { 3, 4 })
		{
			var shop = TradingShopForPopulation(id, zone, market);
			var line = Mock.Of<IMerchandise>(x => x.Id == id + 10 && x.WillSell && x.MerchandiseType == MerchandiseType.Item);
			shop.SetupGet(x => x.Merchandises).Returns([line]);
			var stock = new Mock<IGameItem>();
			stock.SetupGet(x => x.Id).Returns(id + 20);
			stock.SetupGet(x => x.Quantity).Returns(() => 2 - sold.Count(p => p.Product == line.Id));
			shop.Setup(x => x.StockedItems(line)).Returns([stock.Object]);
			shop.Setup(x => x.GetPriceCalculation(null, line, 1, ShopDealApplicability.Sell))
				.Returns(Mock.Of<IShopPriceCalculation>(x => x.TotalPrice == 3M));
			decimal price = 3M;
			shop.Setup(x => x.TryBuyVirtualShopper(line, stock.Object, 1, It.IsAny<decimal>(), 1,
				It.IsAny<IShopper>(), out price)).Callback(new InvocationAction(invocation =>
					sold.Add((line.Id, (decimal)invocation.Arguments[3]!)))).Returns(true);
			shops.Add(shop.Object);
		}
		world.SetupGet(x => x.Shops).Returns(shops);

		var row = new MudSharp.Models.Shopper
		{
			Id = 73, Name = "Households", Type = "population", EconomicZoneId = zone.Id,
			Interval = "every 1 days +000",
			NextDate = (_testCalendar.CurrentDateTime + MudTimeSpan.FromHours(2)).GetDateTimeString(),
			Definition = $"""
				<Shopper valid="true" paused="false" once="false">
					<Population>2</Population><Budget>{budget}</Budget><Units>{units}</Units>
					<Lines>
						<Line shop="3" merchandise="13" reserve="1" essential="false" />
						<Line shop="4" merchandise="14" reserve="1" essential="true" />
					</Lines>
				</Shopper>
				"""
		};
		var shopper = SaveAndLoadPopulationShopper(world.Object, row);
		try
		{
			shopper.DoShop();
			Assert.HasCount(1 + extras, sold);
			Assert.AreEqual((14L, (decimal)budget), sold[0]);
			if (extras > 0)
			{
				Assert.AreEqual((13L, budget - 3M), sold[1]);
			}
			shopper.DoShop();
			Assert.AreEqual(1, sold.Count(x => x.Product == 14L), "The reserve survives a second appointment.");
		}
		finally
		{
			shopper.ReleaseListener();
		}
	}

	private static Mock<IFutureProg> CreateShopperProg(long id, ProgVariableTypes result,
		params ProgVariableTypes[] parameters)
	{
		var prog = new Mock<IFutureProg>();
		prog.SetupGet(x => x.Id).Returns(id);
		prog.SetupGet(x => x.Name).Returns($"ShopperProg{id}");
		prog.SetupGet(x => x.Public).Returns(true);
		prog.SetupGet(x => x.ReturnType).Returns(result);
		prog.SetupGet(x => x.Parameters).Returns(parameters);
		prog.Setup(x => x.MatchesParameters(It.IsAny<IEnumerable<ProgVariableTypes>>()))
			.Returns((IEnumerable<ProgVariableTypes> arguments) => arguments.SequenceEqual(parameters));
		return prog;
	}

	private sealed class TestShopper(IFuturemud world, IEconomicZone zone) : SimpleShopper(world, "Bakery Customer", zone),
		IDisposable
	{
		public void LoadCallbacks(long eligibility, long weight)
		{
			LoadFromDefinition(new XElement("Shopper",
				new XElement("BudgetPerShop", 5),
				new XElement("WillShopAtShopProg", 1),
				new XElement("ShopSelectionWeightProg", 2),
				new XElement("WillBuyItemProg", eligibility),
				new XElement("ItemBuyWeightProg", weight)));
		}

		public void Dispose() => ReleaseListener();
	}
}
