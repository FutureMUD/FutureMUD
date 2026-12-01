#nullable enable

using System;
using System.Linq;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Commands;
using MudSharp.Commands.Modules;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Analytics;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using MudSharp.PerceptionEngine;

namespace MudSharp_Unit_Tests.Economy;

[TestClass]
public class EconomyAnalyticsTests
{
	[TestMethod]
	public void Holdings_RemitToZone_PreservesSupplyAndCountsMirroredRevenueOnce()
	{
		using var database = new InMemoryDatabaseTestScope();
		var currency = Mock.Of<ICurrency>(x => x.Id == 1 && x.BaseCurrencyToGlobalBaseCurrencyConversion == 2m);
		var zone = Mock.Of<IEconomicZone>(x => x.Id == 4 && x.Currency == currency &&
			x.FrameworkItemType == "EconomicZone" && x.TotalRevenueHeld == 5m);
		var shop = Mock.Of<IShop>(x => x.Id == 8 && x.FrameworkItemType == "Shop" && x.EconomicZone == zone &&
			x.Currency == currency && x.CashBalance == 100m);
		Mock.Get(shop).SetupGet(x => x.EmploymentContracts).Returns(Array.Empty<MudSharp.Economy.Employment.IEmploymentContract>());
		database.Context.VirtualCashBalances.Add(new() { OwnerType = "EconomicZone", OwnerId = 4, CurrencyId = 1, Balance = 5m });
		database.Context.SaveChanges();
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.EconomicZones).Returns(new All<IEconomicZone> { zone });
		world.SetupGet(x => x.Shops).Returns(new All<IShop> { shop });
		world.SetupGet(x => x.Properties).Returns(new All<MudSharp.Economy.Property.IProperty>());
		world.SetupGet(x => x.Characters).Returns(new All<ICharacter>());
		world.SetupGet(x => x.BankAccounts).Returns(new All<IBankAccount>());
		world.SetupGet(x => x.Banks).Returns(new All<IBank>());
		var service = new EconomyAnalyticsService(world.Object);
		var holdings = service.GetCurrentHoldings(4, 1);
		Assert.AreEqual(105m, holdings.Sum(x => x.Amount));
		Assert.AreEqual(10m, holdings.Single(x => x.ControllerType == "EconomicZone").GlobalBaseValue);
		Assert.IsEmpty(service.GetCurrentHoldings(5, 1));
	}

	[TestMethod]
	public void Trends_KeepWorldAndZoneApartAndUseActualCurrencyForFilteredTotals()
	{
		using var database = new InMemoryDatabaseTestScope();
		var currency = Mock.Of<ICurrency>(x => x.Id == 1 && x.BaseCurrencyToGlobalBaseCurrencyConversion == 2m);
		var shell = Mock.Of<ICurrency>(x => x.Id == 2 && x.BaseCurrencyToGlobalBaseCurrencyConversion == 0.5m);
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.Currencies).Returns(new All<ICurrency> { currency, shell });
		var service = new EconomyAnalyticsService(world.Object);
		var snapshot = new MudSharp.Models.EconomySnapshot { RealDateTime = DateTime.UtcNow };
		var local = new MudSharp.Models.EconomySnapshot { EconomicZoneId = 4, RealDateTime = DateTime.UtcNow.AddHours(1) };
		foreach (var header in new[] { snapshot, local })
		{
			header.Entries.Add(new() { CurrencyId = 1, Metric = (int)EconomyHoldingMetric.BroadMoneySupply,
				GlobalBaseValue = header == snapshot ? 125m : 40m });
			database.Context.EconomySnapshots.Add(header);
		}
		var events = new[] { new MudSharp.Models.EconomicActivityRecord { CurrencyId = 2, Amount = 6m,
			GlobalBaseValue = 2m, VolumeClassification = (int)EconomicVolumeClassification.Exchange } };
		var aggregate = EconomyAnalyticsService.BuildVolumeAggregateQuery(events.AsQueryable()).Single();
		var volume = new EconomyVolumeResult(default, default, default, 2m, 2m,
			new System.Collections.Generic.Dictionary<EconomicActivityType, decimal>(),
			new System.Collections.Generic.Dictionary<EconomicControlBucket, decimal>(), 1)
		{
			CurrencyVolumes = new System.Collections.Generic.Dictionary<long, EconomyCurrencyVolume>
			{ [2] = new(aggregate.ExchangeAmount, aggregate.MovementAmount, aggregate.ExchangeGlobalBaseValue, aggregate.MovementGlobalBaseValue, aggregate.EventCount) }
		};
		service.AddCurrencySnapshotEntries(snapshot,
			[new(null, 1, EconomyHoldingMetric.PhysicalCash, EconomicControlBucket.DirectPc, 50m, 100m),
			 new(null, 2, EconomyHoldingMetric.BankDeposits, EconomicControlBucket.DirectPc, 50m, 25m)], volume);
		database.Context.SaveChanges();
		Assert.AreEqual(125m, service.GetTrends(EconomyHoldingMetric.BroadMoneySupply, null).Single().GlobalBaseValue);
		Assert.AreEqual(40m, service.GetTrends(EconomyHoldingMetric.BroadMoneySupply, null, 4).Single().GlobalBaseValue);
		Assert.AreEqual(25m, service.GetTrends(EconomyHoldingMetric.BroadMoneySupply, null, currencyId: 2).Single().GlobalBaseValue);
		Assert.AreEqual(2m, service.GetTrends(EconomyHoldingMetric.ExchangeVolume, null, currencyId: 2).Single().GlobalBaseValue);
		Assert.AreEqual(6m, snapshot.Entries.Single(x => x.CurrencyId == 2 && x.Metric == (int)EconomyHoldingMetric.CurrencyExchange).Amount);
	}

	[TestMethod]
	public void Gini_EqualWealth_IsZero()
	{
		Assert.AreEqual(0.0M, EconomyAnalyticsMath.Gini([10.0M, 10.0M, 10.0M, 10.0M]));
	}

	[TestMethod]
	public void Gini_ConcentratedWealth_IsExpectedValue()
	{
		Assert.AreEqual(0.75M, EconomyAnalyticsMath.Gini([0.0M, 0.0M, 0.0M, 100.0M]));
	}

	[TestMethod]
	public void NextPeriodicDue_UsesLastSuccessfulPeriodicSnapshotOnly()
	{
		var lastPeriodic = new DateTime(2026, 9, 1, 12, 0, 0, DateTimeKind.Utc);
		Assert.AreEqual(lastPeriodic.AddHours(6),
			EconomyAnalyticsMath.NextPeriodicDue(lastPeriodic, TimeSpan.FromHours(6)));
		Assert.AreEqual(lastPeriodic.AddDays(2),
			EconomyAnalyticsMath.NextPeriodicDue(lastPeriodic, TimeSpan.FromDays(2)));
	}

	[TestMethod]
	public void DigestRisks_AggregatesReservesByZoneAndCurrencyAndUsesTheScheduledDeadline()
	{
		var currency = Mock.Of<ICurrency>(x => x.Id == 2 && x.BaseCurrencyToGlobalBaseCurrencyConversion == 2m);
		var zone = Mock.Of<IEconomicZone>(x => x.Id == 4);
		var reserves = new DecimalCounter<ICurrency> { [currency] = 60m };
		var bank = Mock.Of<IBank>(x => x.Id == 1 && x.EconomicZone == zone && x.CurrencyReserves == reserves);
		var otherReserves = new DecimalCounter<ICurrency> { [currency] = 25m };
		var other = Mock.Of<IBank>(x => x.Id == 2 && x.EconomicZone == zone && x.CurrencyReserves == otherReserves);
		var accounts = new All<IBankAccount>();
		foreach (var (id, balance) in new[] { (1L, 80m), (2L, 20m), (3L, -40m) })
		{
			accounts.Add(Mock.Of<IBankAccount>(x => x.Id == id && x.Bank == bank && x.Currency == currency && x.CurrentBalance == balance));
		}
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.Currencies).Returns(new All<ICurrency> { currency });
		world.SetupGet(x => x.Banks).Returns(new All<IBank> { bank, other });
		world.SetupGet(x => x.BankAccounts).Returns(accounts);
		world.Setup(x => x.GetStaticBool(EconomyAnalyticsService.SnapshotsEnabledConfiguration)).Returns(true);
		world.Setup(x => x.GetStaticDouble(EconomyAnalyticsService.SnapshotIntervalConfiguration)).Returns(60);
		var service = new EconomyAnalyticsService(world.Object);
		var risk = service.GetDigestRisks().Single();
		Assert.AreEqual("reserve-shortfall", risk.Code);
		Assert.AreEqual(30m, risk.GlobalBaseValue);
		Assert.AreEqual(4L, risk.EconomicZoneId);
		Assert.AreEqual(2L, risk.CurrencyId);
		reserves[currency] += 15m;
		typeof(EconomyAnalyticsService).GetProperty(nameof(service.LastSnapshotUtc))!.SetValue(service, DateTime.UtcNow);
		var periodic = typeof(EconomyAnalyticsService).GetProperty(nameof(service.LastPeriodicSnapshotUtc))!;
		periodic.SetValue(service, DateTime.UtcNow.AddMinutes(-65));
		Assert.IsEmpty(service.GetDigestRisks());
		periodic.SetValue(service, DateTime.UtcNow.AddMinutes(-71));
		Assert.AreEqual("stale-snapshot", service.GetDigestRisks().Single().Code);
		world.Setup(x => x.GetStaticBool(EconomyAnalyticsService.SnapshotsEnabledConfiguration)).Returns(false);
		Assert.IsEmpty(service.GetDigestRisks());
	}

	[TestMethod]
	public void SnapshotDefaultsAndMinimumInterval_AreStable()
	{
		Assert.AreEqual("true", DefaultStaticSettings.DefaultStaticConfigurations["EconomyAnalyticsSnapshotsEnabled"]);
		Assert.AreEqual("false", DefaultStaticSettings.DefaultStaticConfigurations[EconomyAnalyticsService.CashGiftsEnabledConfiguration]);
		Assert.AreEqual("1440", DefaultStaticSettings.DefaultStaticConfigurations["EconomyAnalyticsSnapshotIntervalMinutes"]);
		Assert.AreEqual("true", DefaultStaticSettings.DefaultStaticConfigurations["EconomyAnalyticsRolloverSnapshotsEnabled"]);
		Assert.AreEqual("0", DefaultStaticSettings.DefaultStaticConfigurations["EconomyAnalyticsGlobalDisplayCurrencyId"]);
		Assert.IsFalse(EconomyAnalyticsMath.IsValidSnapshotInterval(TimeSpan.FromMinutes(59)));
		Assert.IsTrue(EconomyAnalyticsMath.IsValidSnapshotInterval(TimeSpan.FromHours(1)));
	}

	[TestMethod]
	public void GlobalDisplayCurrency_NoConfiguration_UsesFirstCurrency()
	{
		var firstCurrency = new Mock<ICurrency>();
		firstCurrency.SetupGet(x => x.Id).Returns(1L);
		firstCurrency.SetupGet(x => x.Name).Returns("First Currency");
		firstCurrency.SetupGet(x => x.BaseCurrencyToGlobalBaseCurrencyConversion).Returns(1.0M);
		var secondCurrency = new Mock<ICurrency>();
		secondCurrency.SetupGet(x => x.Id).Returns(2L);
		secondCurrency.SetupGet(x => x.Name).Returns("Second Currency");
		secondCurrency.SetupGet(x => x.BaseCurrencyToGlobalBaseCurrencyConversion).Returns(2.0M);
		var currencies = new All<ICurrency>();
		currencies.Add(firstCurrency.Object);
		currencies.Add(secondCurrency.Object);
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.Currencies).Returns(currencies);
		gameworld.Setup(x => x.GetStaticLong(EconomyAnalyticsService.GlobalDisplayCurrencyConfiguration))
			.Returns(0L);

		var service = new EconomyAnalyticsService(gameworld.Object);

		Assert.AreSame(firstCurrency.Object, service.GlobalDisplayCurrency);
	}

	[TestMethod]
	public void GlobalDisplayCurrency_FirstCurrencyCannotConvert_UsesNextUsableCurrency()
	{
		var firstCurrency = new Mock<ICurrency>();
		firstCurrency.SetupGet(x => x.Id).Returns(1L);
		firstCurrency.SetupGet(x => x.Name).Returns("Unconvertible Currency");
		firstCurrency.SetupGet(x => x.BaseCurrencyToGlobalBaseCurrencyConversion).Returns(0.0M);
		var secondCurrency = new Mock<ICurrency>();
		secondCurrency.SetupGet(x => x.Id).Returns(2L);
		secondCurrency.SetupGet(x => x.Name).Returns("Usable Currency");
		secondCurrency.SetupGet(x => x.BaseCurrencyToGlobalBaseCurrencyConversion).Returns(2.0M);
		var currencies = new All<ICurrency>();
		currencies.Add(firstCurrency.Object);
		currencies.Add(secondCurrency.Object);
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.Currencies).Returns(currencies);
		gameworld.Setup(x => x.GetStaticLong(EconomyAnalyticsService.GlobalDisplayCurrencyConfiguration))
			.Returns(0L);

		var service = new EconomyAnalyticsService(gameworld.Object);

		Assert.AreSame(secondCurrency.Object, service.GlobalDisplayCurrency);
	}

	[TestMethod]
	public void DescribeGlobalValue_ConvertsThenUsesCurrencyDescription()
	{
		var currency = new Mock<ICurrency>();
		currency.SetupGet(x => x.BaseCurrencyToGlobalBaseCurrencyConversion).Returns(4.0M);
		currency.Setup(x => x.Describe(25.0M, CurrencyDescriptionPatternType.ShortDecimal))
			.Returns("twenty-five crowns");

		var description = EconomyModule.DescribeGlobalValue(currency.Object, 100.0M);

		Assert.AreEqual("twenty-five crowns", description);
		currency.Verify(x => x.Describe(25.0M, CurrencyDescriptionPatternType.ShortDecimal), Times.Once);
	}

	[TestMethod]
	public void TrySetGlobalDisplayCurrency_ZeroConversion_IsRejectedWithoutPersistence()
	{
		var currency = new Mock<ICurrency>();
		currency.SetupGet(x => x.Name).Returns("Unconvertible Currency");
		currency.SetupGet(x => x.BaseCurrencyToGlobalBaseCurrencyConversion).Returns(0.0M);
		var gameworld = new Mock<IFuturemud>(MockBehavior.Strict);
		var service = new EconomyAnalyticsService(gameworld.Object);

		var result = service.TrySetGlobalDisplayCurrency(currency.Object, out var error);

		Assert.IsFalse(result);
		StringAssert.Contains(error, "conversion factor is zero");
	}

	[TestMethod]
	public void EconomyCommand_NoArguments_ShowsHelpWithoutStartingAnalytics()
	{
		var output = new Mock<IOutputHandler>();
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.OutputHandler).Returns(output.Object);
		var method = typeof(EconomyModule).GetMethod("EconomyAnalytics",
			BindingFlags.Static | BindingFlags.NonPublic);

		Assert.IsNotNull(method);
		method.Invoke(null, [actor.Object, "economy"]);

		output.Verify(x => x.Send(It.Is<string>(text => text.Contains("economy money")), true, false), Times.Once);
		actor.VerifyGet(x => x.Gameworld, Times.Never);
		var help = EconomyModule.Instance.Commands.TCommands["economy"].HelpInfo;
		Assert.IsNotNull(help);
		Assert.AreEqual(AutoHelp.HelpArgOrNoArg, help.AutoHelpSetting);
	}

	[TestMethod]
	public void AnalyticsAggregateQueries_AreRelationallyTranslatable()
	{
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseMySql("server=localhost;port=3306;database=dbo;uid=futuremud;password=unused",
				ServerVersion.Parse("8.0.36-mysql"))
			.Options;
		using var context = new FuturemudDatabaseContext(options);

		var trendSql = EconomyAnalyticsService.BuildTrendQuery(context.EconomySnapshotEntries
			.Where(x => x.Metric == (int)EconomyHoldingMetric.BroadMoneySupply), 2).ToQueryString();
		var volumeSql = EconomyAnalyticsService.BuildVolumeAggregateQuery(context.EconomicActivityRecords)
			.ToQueryString();

		StringAssert.Contains(trendSql, "ORDER BY");
		StringAssert.Contains(trendSql, "LIMIT");
		StringAssert.Contains(volumeSql, "GROUP BY");
	}

	[TestMethod]
	public void RecordActivity_CashGiftDisabled_RepeatedTransfersNeverEnterTheSaveQueue()
	{
		var world = new Mock<IFuturemud>(MockBehavior.Strict);
		world.Setup(x => x.GetStaticBool(EconomyAnalyticsService.CashGiftsEnabledConfiguration)).Returns(false);
		var service = new EconomyAnalyticsService(world.Object);
		for (var i = 0; i < 10000; i++)
		{
			service.RecordActivity(new EconomicActivityEvent(EconomicActivityType.CashGift,
				EconomicVolumeClassification.GeneralTransfer, 1, 1m));
		}
		Assert.IsNull(service.ActivityCoverageStartUtc);
		world.VerifyGet(x => x.SaveManager, Times.Never);
		world.VerifyGet(x => x.Currencies, Times.Never);
	}

	[TestMethod]
	[DataRow(EconomicActivityType.CashGift, true)]
	[DataRow(EconomicActivityType.BankTransfer, false)]
	public void RecordActivity_OptedInGiftOrOtherTransfer_PreservesTheLedger(EconomicActivityType type, bool giftsEnabled)
	{
		var currency = Mock.Of<ICurrency>(x => x.Id == 1 && x.BaseCurrencyToGlobalBaseCurrencyConversion == 2m);
		var currencies = new All<ICurrency>();
		currencies.Add(currency);
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		world.SetupGet(x => x.Currencies).Returns(currencies);
		world.Setup(x => x.GetStaticBool(EconomyAnalyticsService.CashGiftsEnabledConfiguration)).Returns(giftsEnabled);
		EconomicActivityRecordItem? pending = null;
		world.Setup(x => x.SaveManager.AddInitialisation(It.IsAny<MudSharp.Framework.Save.ILateInitialisingItem>()))
			.Callback<MudSharp.Framework.Save.ILateInitialisingItem>(x => pending = (EconomicActivityRecordItem)x);
		var service = new EconomyAnalyticsService(world.Object);
		service.RecordActivity(new EconomicActivityEvent(type, EconomicVolumeClassification.GeneralTransfer, 1, 3m));
		Assert.IsNotNull(pending);
		Assert.AreEqual(3m, pending.Record.Amount);
		Assert.AreEqual(6m, pending.Record.GlobalBaseValue);
		Assert.IsNotNull(service.ActivityCoverageStartUtc);
	}
}
