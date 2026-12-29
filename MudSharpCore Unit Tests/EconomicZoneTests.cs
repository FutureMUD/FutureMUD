using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.EntityFrameworkCore;
using MudSharp.Accounts;
using MudSharp.Database;
using Moq;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Property;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.PerceptionEngine;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Intervals;
using MudSharp.TimeAndDate.Listeners;
using MudSharp.TimeAndDate.Time;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using DbEconomicZone = MudSharp.Models.EconomicZone;
using RuntimeCalendar = MudSharp.TimeAndDate.Date.Calendar;
using RuntimeClock = MudSharp.TimeAndDate.Time.Clock;
using RuntimeEconomicZone = MudSharp.Economy.EconomicZone;

#nullable enable

namespace MudSharp_Unit_Tests;

[TestClass]
public class EconomicZoneTests
{
	[TestMethod]
	public void CurrencyEditNew_CreatesMintAndStoresReorderedDisplayElements()
	{
		using var database = new InMemoryDatabaseTestScope();
		var world = CreateGameworld(Mock.Of<ISaveManager>(), out _, out _, out _);
		var actor = CreateActor(world.Object, out _, out _);
		actor.Setup(x => x.IsAdministrator(PermissionLevel.SeniorAdmin)).Returns(true);
		world.SetupGet(x => x.AlwaysTrueProg).Returns(Mock.Of<MudSharp.FutureProg.IFutureProg>(x => x.Id == 1));
		world.SetupGet(x => x.FutureProgs).Returns(new All<MudSharp.FutureProg.IFutureProg>());
		var mintedCurrencies = new All<ICurrency>();
		world.SetupGet(x => x.Currencies).Returns(mintedCurrencies);
		world.Setup(x => x.Add(It.IsAny<ICurrency>())).Callback<ICurrency>(x => mintedCurrencies.Add(x));
		typeof(MudSharp.Commands.Modules.EconomyModule).GetMethod("Currency", BindingFlags.NonPublic | BindingFlags.Static)!
			.Invoke(null, new object[] { actor.Object, "currency edit new Alderbridge penny penny" });
		var currency = world.Object.Currencies.GetByName("Alderbridge");
		Assert.IsNotNull(currency);
		Assert.IsTrue(currency.BuildingCommand(actor.Object, new StringStack("adddivision crown 12")));
		var pattern = currency.PatternDictionary[CurrencyDescriptionPatternType.Long].Single();
		Assert.IsTrue(pattern.BuildingCommand(actor.Object, new StringStack("addelement crown crown {0} crown")));
		var crown = pattern.Elements.Single(x => x.TargetDivision.Name == "crown");
		Assert.AreEqual("{0} crown", database.Context.CurrencyDescriptionPatternElements.Find(crown.Id)!.Pattern);
		Assert.IsTrue(crown.BuildingCommand(actor.Object, new StringStack("rounding truncate")));
		Assert.IsTrue(crown.BuildingCommand(actor.Object, new StringStack("order 1")));
		Assert.IsTrue(pattern.BuildingCommand(actor.Object, new StringStack("natural")));
		Assert.AreEqual("3 crowns and 6 pennies", pattern.Describe(42m));
		Assert.AreEqual(2, pattern.Elements.Count());
	}

	[TestMethod]
	[DataRow("vat")]
	[DataRow("flat")]
	public void SalesTax_TagCommandExemptsSelectedItems(string type)
	{
		using var database = new InMemoryDatabaseTestScope();
		var world = CreateGameworld(Mock.Of<ISaveManager>(), out var calendar, out _, out _);
		var zone = CreateEconomicZone(world.Object, calendar);
		var actor = CreateActor(world.Object, out _, out _);
		var staple = Mock.Of<ITag>(x => x.Id == 1 && x.Name == "Staple Food");
		var medicine = Mock.Of<ITag>(x => x.Id == 2 && x.Name == "Medicine");
		world.SetupGet(x => x.Tags).Returns(new All<ITag> { staple, medicine });
		var merchandise = new Mock<IMerchandise>();
		merchandise.SetupGet(x => x.Item.Tags).Returns(new[] { staple });

		Assert.IsTrue(zone.BuildingCommand(actor.Object, new StringStack($"salestax add \"Harbour Duty\" {type}")));
		var tax = zone.SalesTaxes.Single();
		Assert.IsTrue(tax.Applies(merchandise.Object, actor.Object));
		Assert.IsTrue(zone.BuildingCommand(actor.Object, new StringStack("salestax \"Harbour Duty\" tag \"Staple Food\" Medicine")));
		Assert.IsFalse(tax.Applies(merchandise.Object, actor.Object));
		Assert.IsTrue(zone.BuildingCommand(actor.Object, new StringStack("salestax \"Harbour Duty\" tag 1")));
		Assert.IsTrue(tax.Applies(merchandise.Object, actor.Object));
	}

	[TestMethod]
	public void ForgiveTaxesForShop_CapsAtOutstandingTaxAndPreservesExistingCredit()
	{
		using var database = new InMemoryDatabaseTestScope();
		var world = CreateGameworld(Mock.Of<ISaveManager>(), out var calendar, out _, out _);
		var zone = CreateEconomicZone(world.Object, calendar);
		var shopMock = new Mock<IShop>();
		shopMock.SetupGet(x => x.Id).Returns(7);
		shopMock.SetupGet(x => x.Name).Returns("Chandlery");
		shopMock.SetupGet(x => x.Currency).Returns(zone.Currency);
		shopMock.SetupGet(x => x.EconomicZone).Returns(zone);
		shopMock.SetupGet(x => x.Gameworld).Returns(world.Object);
		var shop = shopMock.Object;
		((All<IShop>)world.Object.Shops).Add(shop);

		zone.PayTaxesForShop(shop, 0m);
		zone.PayTaxesForShop(shop, -5m);
		shopMock.Verify(x => x.AddTransaction(It.IsAny<ITransactionRecord>()), Times.Never);
		Assert.AreEqual(0m, zone.TotalRevenueHeld);
		zone.PayTaxesForShop(shop, 50m);
		zone.ReportSalesTaxCollected(shop, 20m);
		Assert.AreEqual(-30m, zone.OutstandingTaxesForShop(shop));
		var otherShop = Mock.Of<IShop>(x => x.Id == 9);
		zone.ReportSalesTaxCollected(otherShop, 4m);
		Assert.AreEqual(4m, zone.OutstandingTaxesOwed);
		zone.ForgiveTaxesForShop(shop);
		Assert.AreEqual(-30m, zone.OutstandingTaxesForShop(shop));

		zone.ReportSalesTaxCollected(shop, 40m);
		Assert.AreEqual(10m, zone.OutstandingTaxesForShop(shop));
		zone.ForgiveTaxesForShop(shop, 100m);
		Assert.AreEqual(0m, zone.OutstandingTaxesForShop(shop));
		var actor = CreateActor(world.Object, out _, out _);
		Assert.IsFalse(zone.BuildingCommand(actor.Object, new StringStack("forgive Chandlery 0")));
		shopMock.Verify(x => x.AddTransaction(It.Is<ITransactionRecord>(transaction =>
			transaction.TransactionType == ShopTransactionType.TaxPayment && transaction.PretaxValue == 50m)), Times.Once);
	}

	[TestMethod]
	public void HotelRentalAnalytics_SplitsRentDepositAndTaxAndKeepsTaxAtHotel()
	{
		var analytics = new Mock<IEconomyAnalyticsService>();
		var activities = new List<EconomicActivityEvent>();
		analytics.Setup(x => x.RecordActivity(It.IsAny<EconomicActivityEvent>()))
			.Callback<EconomicActivityEvent>(activities.Add);
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.EconomyAnalytics).Returns(analytics.Object);
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.Gameworld).Returns(world.Object);
		actor.SetupGet(x => x.Id).Returns(4L);
		actor.SetupGet(x => x.FrameworkItemType).Returns("Character");
		var currency = new Mock<ICurrency>();
		currency.SetupGet(x => x.Id).Returns(8L);
		var zone = new Mock<IEconomicZone>();
		zone.SetupGet(x => x.Id).Returns(3L);
		zone.SetupGet(x => x.FrameworkItemType).Returns("EconomicZone");
		zone.SetupGet(x => x.Currency).Returns(currency.Object);
		var property = new Mock<IProperty>();
		property.SetupGet(x => x.Id).Returns(5L);
		property.SetupGet(x => x.FrameworkItemType).Returns("Property");
		property.SetupGet(x => x.Name).Returns("Harbour Inn");
		property.SetupGet(x => x.EconomicZone).Returns(zone.Object);
		var room = new Mock<IHotelRoom>();
		room.SetupGet(x => x.Name).Returns("Blue Room");
		room.SetupGet(x => x.SecurityDeposit).Returns(10m);

		var module = typeof(MudSharp.Commands.Modules.EconomyModule).Assembly
			.GetType("MudSharp.Commands.Modules.PropertyModule", true)!;
		module.GetMethod("RecordHotelRentalAnalytics", BindingFlags.NonPublic | BindingFlags.Static)!
			.Invoke(null, new object[] { property.Object, actor.Object, room.Object, 40m, 2m });

		analytics.Verify(x => x.RecordActivity(It.IsAny<EconomicActivityEvent>()), Times.Exactly(3));
		CollectionAssert.AreEquivalent(new[] { 40m, 10m, 2m }, activities.Select(x => x.Amount).ToArray());
		Assert.AreEqual(EconomicVolumeClassification.Exchange, activities.Single(x => x.ActivityType == EconomicActivityType.Rent).Classification);
		var tax = activities.Single(x => x.ActivityType == EconomicActivityType.Tax);
		Assert.AreEqual(5L, tax.DestinationId);
		Assert.AreEqual("Property", tax.DestinationType);
	}

	[TestMethod]
	[DataRow(false, 1)]
	[DataRow(true, 1)]
	[DataRow(false, 0)]
	public void PeriodClose_ReportsSalesTaxOnceAndPreservesRemittance(bool paidBeforeClose, int closedPeriodsToKeep)
	{
		using var database = new InMemoryDatabaseTestScope(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), options => options.EnableNullChecks(false)).Options);
		var nextPeriodId = 900L;
		var saveManager = new Mock<ISaveManager>();
		saveManager.Setup(x => x.AddInitialisation(It.IsAny<ILateInitialisingItem>()))
			.Callback<ILateInitialisingItem>(item => ((MudSharp.Framework.Save.LateInitialisingItem)item).InitialiseWithoutPersistence(++nextPeriodId));
		var world = CreateGameworld(saveManager.Object, out var calendar, out _, out var listeners);
		var initialPeriod = new MudSharp.Models.FinancialPeriod
		{
			Id = 900L, EconomicZoneId = 1L, PeriodStart = DateTime.UtcNow.Date.AddDays(-1),
			PeriodEnd = DateTime.UtcNow.Date.AddMonths(1),
			MudPeriodStart = calendar.CurrentDateTime.GetDateTimeString(),
			MudPeriodEnd = new RecurringInterval { Type = IntervalType.Yearly, IntervalAmount = 1 }
				.GetNextDateTime(calendar.CurrentDateTime).GetDateTimeString()
		};
		var zone = CreateEconomicZone(world.Object, calendar, initialPeriod, closedPeriodsToKeep);
		database.Context.EconomicZones.Add(new DbEconomicZone
		{
			Id = zone.Id, ZoneForTimePurposesId = 1, CurrentFinancialPeriod = initialPeriod
		});
		var actor = CreateActor(world.Object, out _, out _);
		var analytics = new Mock<IEconomyAnalyticsService>();
		analytics.SetupGet(x => x.SnapshotsEnabled).Returns(true);
		analytics.SetupGet(x => x.RolloverSnapshotsEnabled).Returns(true);
		world.SetupGet(x => x.EconomyAnalytics).Returns(analytics.Object);
		var allShops = new Mock<IFutureProg>();
		allShops.SetupGet(x => x.Id).Returns(3L);
		allShops.SetupGet(x => x.Name).Returns("AlwaysTrue");
		allShops.SetupGet(x => x.Public).Returns(true);
		allShops.SetupGet(x => x.ReturnType).Returns(ProgVariableTypes.Boolean);
		allShops.Setup(x => x.MatchesParameters(It.IsAny<IEnumerable<ProgVariableTypes>>())).Returns(true);
		allShops.Setup(x => x.ExecuteBool(false, It.IsAny<object[]>())).Returns(true);
		world.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg> { allShops.Object });
		Assert.IsTrue(zone.BuildingCommand(actor.Object, new StringStack("profittax add Surplus net")));
		Assert.IsTrue(zone.BuildingCommand(actor.Object, new StringStack("profittax Surplus prog AlwaysTrue")));
		var tradingPeriod = zone.CurrentFinancialPeriod;
		zone.Save();
		database.Context.SaveChanges();
		Assert.IsNotNull(database.Context.EconomicZones.Find(zone.Id));
		Assert.IsNotNull(database.Context.FinancialPeriods.Find(tradingPeriod.Id),
			"The opening period must be durable before close reconciliation begins.");
		var sale = Mock.Of<ITransactionRecord>(x => x.TransactionType == ShopTransactionType.Sale &&
			x.RealDateTime == tradingPeriod.FinancialPeriodStart && x.PretaxValue == 100m &&
			x.NetValue == 100m && x.Tax == 5m);
		var restock = Mock.Of<ITransactionRecord>(x => x.TransactionType == ShopTransactionType.Restock &&
			x.RealDateTime == tradingPeriod.FinancialPeriodStart && x.NetValue == -40m);
		var shop = Mock.Of<IShop>(x => x.Id == 7 && x.Name == "Chandlery" &&
			x.EconomicZone == zone && x.Gameworld == world.Object && x.Currency == zone.Currency && x.TransactionRecords == new[] { sale, restock });
		((All<IShop>)world.Object.Shops).Add(shop);
		zone.ReportSalesTaxCollected(shop, 5m);
		if (paidBeforeClose)
		{
			zone.PayTaxesForShop(shop, 5m);
		}

		Assert.IsTrue(zone.BuildingCommand(actor.Object, new StringStack("interval every month on day 1")));

		Assert.IsNull(((DateListener)listeners.First()).Payload);
		Assert.AreEqual(calendar.CurrentDateTime, zone.CurrentFinancialPeriod.FinancialPeriodStartMUD);
		Assert.IsTrue(zone.CurrentFinancialPeriod.FinancialPeriodStartMUD < zone.CurrentFinancialPeriod.FinancialPeriodEndMUD);
		Assert.AreEqual("february", zone.CurrentFinancialPeriod.FinancialPeriodEndMUD.Date.Month.Alias);
		Assert.AreEqual(paidBeforeClose ? 6m : 11m, zone.OutstandingTaxesForShop(shop));
		Assert.AreEqual(paidBeforeClose ? 5m : 0m, zone.TotalRevenueHeld);
		if (closedPeriodsToKeep == 0)
		{
			Assert.IsNull(zone.FinancialPeriodResultForShop(shop, tradingPeriod));
			Assert.AreEqual(0, zone.HistoricalRevenues.Count());
			Assert.IsNull(database.Context.FinancialPeriods.Find(tradingPeriod.Id));
			analytics.Verify(x => x.TakeSnapshot(EconomySnapshotReason.FinancialPeriodRollover, zone.Id, null), Times.Once);
			return;
		}

		analytics.Verify(x => x.NotifyFinancialPeriodClosed(zone.Id, tradingPeriod.Id), Times.Once);
		var result = zone.FinancialPeriodResultForShop(shop, tradingPeriod);
		Assert.AreSame(tradingPeriod, result.Period);
		Assert.AreEqual(100m, result.GrossRevenue);
		Assert.AreEqual(60m, result.NetRevenue);
		Assert.AreEqual(5m, result.SalesTax);
		Assert.AreEqual(6m, result.ProfitsTax);
		Assert.IsNull(zone.FinancialPeriodResultForShop(shop, zone.CurrentFinancialPeriod));
		Assert.AreEqual((tradingPeriod, 11m), zone.HistoricalRevenues.Single());

		database.Context.ChangeTracker.Clear();
		var stored = database.Context.EconomicZones.AsNoTracking().Include(x => x.FinancialPeriods)
			.Include(x => x.ShopFinancialPeriodResults).Include(x => x.EconomicZoneShopTaxes)
			.Include(x => x.EconomicZoneRevenues).Single();
		var reloaded = new RuntimeEconomicZone(stored, world.Object);
		var historicalPeriod = reloaded.HistoricalRevenues.Single();
		Assert.AreEqual(tradingPeriod.Id, historicalPeriod.Period.Id);
		Assert.AreEqual(11m, historicalPeriod.TotalTaxRevenue);
		Assert.AreEqual(100m, reloaded.FinancialPeriodResultForShop(shop, historicalPeriod.Period).GrossRevenue);
		Assert.AreEqual(paidBeforeClose ? 6m : 11m, reloaded.OutstandingTaxesForShop(shop));
		Assert.AreEqual(paidBeforeClose ? 6m : 11m, stored.OutstandingTaxesOwed);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void ChangingCalendar_RequiresAcceptanceAndRebuildsFinancialPeriods(bool viaPhysicalZone)
	{
		var originalAcceptPhrasing = SetStandardAcceptPhrasingForTests();
		try
		{
			var saveManager = new Mock<ISaveManager>();
			var gameworld = CreateGameworld(saveManager.Object, out var oldCalendar, out var newCalendar, out var listeners);
			var economicZone = CreateEconomicZone(gameworld.Object, oldCalendar);
			var originalPeriod = economicZone.CurrentFinancialPeriod;
			var actor = CreateActor(gameworld.Object, out var outputMessages, out var capturedEffects);
			var port = new Mock<IZone>();
			port.SetupGet(x => x.Id).Returns(2);
			port.SetupGet(x => x.Name).Returns("Port");
			port.SetupGet(x => x.Calendars).Returns(new[] { newCalendar });
			port.SetupGet(x => x.Clocks).Returns(new[] { newCalendar.FeedClock });
			port.Setup(x => x.TimeZone(newCalendar.FeedClock)).Returns(newCalendar.FeedClock.PrimaryTimezone);
			((All<IZone>)gameworld.Object.Zones).Add(port.Object);

			var result = economicZone.BuildingCommand(actor.Object, new StringStack(viaPhysicalZone ? "zone 2" : "calendar fiscal"));

			Assert.IsTrue(result);
			Assert.AreSame(originalPeriod, economicZone.CurrentFinancialPeriod);
			Assert.AreEqual(1L, economicZone.ZoneForTimePurposes.Id);
			var capturedEffect = capturedEffects.SingleOrDefault();
			Assert.IsNotNull(capturedEffect);
			StringAssert.Contains(outputMessages.First(), "Warning: Changing the calendar will delete all the existing financial periods");

			Assert.IsInstanceOfType(capturedEffect, typeof(Accept));
			((Accept)capturedEffect!).Proposal.Accept();

			Assert.AreSame(newCalendar, economicZone.FinancialPeriodReferenceCalendar);
			Assert.AreEqual(viaPhysicalZone ? 2L : 1L, economicZone.ZoneForTimePurposes.Id);
			Assert.AreNotSame(originalPeriod, economicZone.CurrentFinancialPeriod);
			Assert.AreEqual(1, economicZone.FinancialPeriods.Count());
			Assert.AreSame(economicZone.CurrentFinancialPeriod, economicZone.FinancialPeriods.Single());
			Assert.AreSame(newCalendar, economicZone.CurrentFinancialPeriod.FinancialPeriodStartMUD.Calendar);
			StringAssert.Contains(outputMessages.Last(), "now use");
			StringAssert.Contains(outputMessages.Last(), newCalendar.Name);
			Assert.IsTrue(listeners.Count >= 2);
			saveManager.Verify(x => x.Abort(It.Is<ISaveable>(item => ReferenceEquals(item, originalPeriod))), Times.Once);
		}
		finally
		{
			RestoreStandardAcceptPhrasing(originalAcceptPhrasing);
		}
	}

	private static string? SetStandardAcceptPhrasingForTests()
	{
		var field = typeof(Accept)
			.GetField("_standardAcceptPhrasing", BindingFlags.Static | BindingFlags.NonPublic)!;
		var original = (string?)field.GetValue(null);
		field.SetValue(null, "Type accept to accept, or decline to decline.");
		return original;
	}

	private static void RestoreStandardAcceptPhrasing(string? original)
	{
		typeof(Accept)
			.GetField("_standardAcceptPhrasing", BindingFlags.Static | BindingFlags.NonPublic)!
			.SetValue(null, original);
	}

	private static Mock<ICharacter> CreateActor(IFuturemud gameworld, out List<string> outputMessages, out List<IEffect> capturedEffects)
	{
		var messages = new List<string>();
		outputMessages = messages;
		var effects = new List<IEffect>();
		capturedEffects = effects;

		var output = new Mock<IOutputHandler>();
		output
			.Setup(x => x.Send(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
			.Callback<string, bool, bool>((text, _, _) => messages.Add(text))
			.Returns(true);

		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.Gameworld).Returns(gameworld);
		actor.SetupGet(x => x.OutputHandler).Returns(output.Object);
		actor
			.Setup(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()))
			.Callback<IEffect, TimeSpan>((newEffect, _) => effects.Add(newEffect));

		return actor;
	}

	internal static Mock<IFuturemud> CreateGameworld(
		ISaveManager saveManager,
		out ICalendar oldCalendar,
		out ICalendar newCalendar,
		out List<ITemporalListener> listeners)
	{
		var clocks = new All<IClock>();
		var calendars = new All<ICalendar>();
		var currencies = new All<ICurrency>();
		var zones = new All<IZone>();
		var shops = new All<IShop>();
		var rooms = new All<IRoom>();
		var capturedListeners = new List<ITemporalListener>();
		listeners = capturedListeners;

		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.Clocks).Returns(clocks);
		gameworld.SetupGet(x => x.Calendars).Returns(calendars);
		gameworld.SetupGet(x => x.Currencies).Returns(currencies);
		gameworld.SetupGet(x => x.Zones).Returns(zones);
		gameworld.SetupGet(x => x.Shops).Returns(shops);
		gameworld.SetupGet(x => x.Rooms).Returns(rooms);
		gameworld.SetupGet(x => x.SaveManager).Returns(saveManager);
		gameworld
			.Setup(x => x.Add(It.IsAny<ITemporalListener>()))
			.Callback<ITemporalListener>(listener => capturedListeners.Add(listener));

		var clock = CreateClock(gameworld.Object);
		clocks.Add(clock);

		oldCalendar = CreateCalendar(gameworld.Object, clock, 1L, "civic", "Civic Calendar");
		newCalendar = CreateCalendar(gameworld.Object, clock, 2L, "fiscal", "Fiscal Calendar");
		calendars.Add(oldCalendar);
		calendars.Add(newCalendar);

		var currency = new Mock<ICurrency>();
		currency.SetupGet(x => x.Id).Returns(1L);
		currency.SetupGet(x => x.Name).Returns("Test Dollars");
		currency.SetupGet(x => x.FrameworkItemType).Returns("Currency");
		currencies.Add(currency.Object);

		var zone = new Mock<IZone>();
		zone.SetupGet(x => x.Id).Returns(1L);
		zone.SetupGet(x => x.Name).Returns("Test Zone");
		zone.SetupGet(x => x.FrameworkItemType).Returns("Zone");
		zones.Add(zone.Object);

		return gameworld;
	}

	internal static RuntimeEconomicZone CreateEconomicZone(IFuturemud gameworld, ICalendar oldCalendar,
		MudSharp.Models.FinancialPeriod? openingPeriod = null, int closedPeriodsToKeep = 50,
		bool permitTaxableLosses = false)
	{
		return new RuntimeEconomicZone(new DbEconomicZone
		{
			Id = 1L,
			Name = "Test Economic Zone",
			CurrentFinancialPeriodId = openingPeriod?.Id,
			FinancialPeriods = openingPeriod is null ? [] : [openingPeriod],
			CurrencyId = 1L,
			ZoneForTimePurposesId = 1L,
			ReferenceCalendarId = oldCalendar.Id,
			ReferenceClockId = oldCalendar.FeedClock.Id,
			ReferenceTime = "utc 0:0:0",
			IntervalType = (int)IntervalType.Yearly,
			IntervalAmount = 1,
			IntervalModifier = 0,
			PreviousFinancialPeriodsToKeep = closedPeriodsToKeep,
			EstatesEnabled = true,
			PermitTaxableLosses = permitTaxableLosses
		}, gameworld);
	}

	internal static Mock<IFuturemud> CreateNativeFinancialPeriodTestWorld(ISaveManager saveManager, out ICalendar calendar)
	{
		var world = CreateGameworld(saveManager, out calendar, out _, out _);
		return world;
	}

	private static IClock CreateClock(IFuturemud gameworld)
	{
		var clock = new RuntimeClock(
			XElement.Parse(
			@"<Clock>
	<Alias>UTC</Alias>
	<Description>Universal Time Clock</Description>
	<ShortDisplayString>$j:$m:$s $i</ShortDisplayString>
	<SuperDisplayString>$j:$m:$s $i $t</SuperDisplayString>
	<LongDisplayString>$c $i</LongDisplayString>
	<SecondsPerMinute>60</SecondsPerMinute>
	<MinutesPerHour>60</MinutesPerHour>
	<HoursPerDay>24</HoursPerDay>
	<InGameSecondsPerRealSecond>2</InGameSecondsPerRealSecond>
	<SecondFixedDigits>2</SecondFixedDigits>
	<MinuteFixedDigits>2</MinuteFixedDigits>
	<HourFixedDigits>0</HourFixedDigits>
	<NoZeroHour>true</NoZeroHour>
	<NumberOfHourIntervals>2</NumberOfHourIntervals>
	<HourIntervalNames>
		<HourIntervalName>a.m</HourIntervalName>
		<HourIntervalName>p.m</HourIntervalName>
	</HourIntervalNames>
	<HourIntervalLongNames>
		<HourIntervalLongName>in the morning</HourIntervalLongName>
		<HourIntervalLongName>in the afternoon</HourIntervalLongName>
	</HourIntervalLongNames>
	<CrudeTimeIntervals>
		<CrudeTimeInterval text=""night"" Lower=""-2"" Upper=""4"" />
		<CrudeTimeInterval text=""morning"" Lower=""4"" Upper=""12"" />
		<CrudeTimeInterval text=""afternoon"" Lower=""12"" Upper=""18"" />
		<CrudeTimeInterval text=""evening"" Lower=""18"" Upper=""22"" />
	</CrudeTimeIntervals>
</Clock>"),
			gameworld,
			new MudTimeZone(1, 0, 0, "utc", "utc"),
			0,
			0,
			0)
		{
			Id = 1L
		};
		clock.AddTimezone(clock.PrimaryTimezone);
		return clock;
	}

	private static ICalendar CreateCalendar(IFuturemud gameworld, IClock clock, long id, string alias, string name)
	{
		var calendar = new RuntimeCalendar(
			XElement.Parse(
				$@"<calendar>
	<alias>{alias}</alias>
	<shortname>{name}</shortname>
	<fullname>{name}</fullname>
	<description>Test calendar</description>
	<shortstring>$dd/$mo/$yy</shortstring>
	<longstring>$dd $mo $yy</longstring>
	<wordystring>$dd $mo $yy</wordystring>
	<plane>earth</plane>
	<feedclock>{clock.Id}</feedclock>
	<epochyear>2000</epochyear>
	<weekdayatepoch>5</weekdayatepoch>
	<ancienterashortstring>BC</ancienterashortstring>
	<ancienteralongstring>before common era</ancienteralongstring>
	<modernerashortstring>AD</modernerashortstring>
	<moderneralongstring>common era</moderneralongstring>
	<weekdays>
		<weekday>Monday</weekday>
		<weekday>Tuesday</weekday>
		<weekday>Wednesday</weekday>
		<weekday>Thursday</weekday>
		<weekday>Friday</weekday>
		<weekday>Saturday</weekday>
		<weekday>Sunday</weekday>
	</weekdays>
	<months>
		<month><alias>january</alias><shortname>jan</shortname><fullname>January</fullname><nominalorder>1</nominalorder><normaldays>31</normaldays><intercalarydays /><specialdays /><nonweekdays /></month>
		<month><alias>february</alias><shortname>feb</shortname><fullname>February</fullname><nominalorder>2</nominalorder><normaldays>28</normaldays><intercalarydays /><specialdays /><nonweekdays /></month>
		<month><alias>march</alias><shortname>mar</shortname><fullname>March</fullname><nominalorder>3</nominalorder><normaldays>31</normaldays><intercalarydays /><specialdays /><nonweekdays /></month>
		<month><alias>april</alias><shortname>apr</shortname><fullname>April</fullname><nominalorder>4</nominalorder><normaldays>30</normaldays><intercalarydays /><specialdays /><nonweekdays /></month>
		<month><alias>may</alias><shortname>may</shortname><fullname>May</fullname><nominalorder>5</nominalorder><normaldays>31</normaldays><intercalarydays /><specialdays /><nonweekdays /></month>
		<month><alias>june</alias><shortname>jun</shortname><fullname>June</fullname><nominalorder>6</nominalorder><normaldays>30</normaldays><intercalarydays /><specialdays /><nonweekdays /></month>
		<month><alias>july</alias><shortname>jul</shortname><fullname>July</fullname><nominalorder>7</nominalorder><normaldays>31</normaldays><intercalarydays /><specialdays /><nonweekdays /></month>
		<month><alias>august</alias><shortname>aug</shortname><fullname>August</fullname><nominalorder>8</nominalorder><normaldays>31</normaldays><intercalarydays /><specialdays /><nonweekdays /></month>
		<month><alias>september</alias><shortname>sep</shortname><fullname>September</fullname><nominalorder>9</nominalorder><normaldays>30</normaldays><intercalarydays /><specialdays /><nonweekdays /></month>
		<month><alias>october</alias><shortname>oct</shortname><fullname>October</fullname><nominalorder>10</nominalorder><normaldays>31</normaldays><intercalarydays /><specialdays /><nonweekdays /></month>
		<month><alias>november</alias><shortname>nov</shortname><fullname>November</fullname><nominalorder>11</nominalorder><normaldays>30</normaldays><intercalarydays /><specialdays /><nonweekdays /></month>
		<month><alias>december</alias><shortname>dec</shortname><fullname>December</fullname><nominalorder>12</nominalorder><normaldays>31</normaldays><intercalarydays /><specialdays /><nonweekdays /></month>
	</months>
	<intercalarymonths />
</calendar>"),
			gameworld)
		{
			Id = id
		};
		calendar.FeedClock = clock;
		calendar.SetDate("1/january/2000");
		return calendar;
	}
}
