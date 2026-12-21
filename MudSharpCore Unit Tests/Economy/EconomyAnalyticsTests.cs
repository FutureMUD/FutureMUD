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
using MudSharp.Construction;
using MudSharp.GameItems;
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
	public void Issuance_SummarisesCurrenciesAndPagesSavedRowsSharingATimestamp()
	{
		using var db = new InMemoryDatabaseTestScope();
		var now = DateTime.UtcNow.AddMinutes(-1);
		for (var id = 1; id <= 55; id++)
		{
			db.Context.EconomicActivityRecords.Add(new() { Id = id, RealDateTime = now, CurrencyId = 3,
				ReferenceType = "FutureProg", ReferenceId = 91, Amount = 2M, VolumeClassification = (int)EconomicVolumeClassification.Source });
		}
		db.Context.EconomicActivityRecords.Add(new() { Id = 56, RealDateTime = now, CurrencyId = 4,
			ReferenceType = "Account", ReferenceId = 91, Amount = 3M, VolumeClassification = (int)EconomicVolumeClassification.Sink });
		db.Context.EconomicActivityRecords.Add(new() { Id = 57, RealDateTime = now, CurrencyId = 4,
			ReferenceType = "Account", ReferenceId = 91, Amount = 9M, VolumeClassification = (int)EconomicVolumeClassification.GeneralTransfer });
		db.Context.SaveChanges();
		var service = new EconomyAnalyticsService(Mock.Of<IFuturemud>());
		var since = now.AddDays(-7);
		var totals = service.GetIssuance(since).Totals;
		Assert.AreEqual(110M, totals.Single(x => x.CurrencyId == 3).Issued);
		Assert.AreEqual(3M, totals.Single(x => x.CurrencyId == 4).Retired);
		var first = service.GetIssuance(since, null, "FutureProg", 91, true);
		Assert.AreEqual(50, first.Entries.Count);
		Assert.AreEqual(6L, first.NextBefore);
		var second = service.GetIssuance(since, null, "FutureProg", 91, true, first.NextBefore);
		CollectionAssert.AreEqual(new long[] { 5, 4, 3, 2, 1 }, second.Entries.Select(x => x.Id).ToArray());
		Assert.IsNull(second.NextBefore);
		Assert.IsEmpty(service.GetIssuance(since, 42).Totals);
	}

	[TestMethod]
	public void ShopperFundingAndReceivingBankLeg_CountEachPrincipalOnceInWorldVolume()
	{
		using var db = new InMemoryDatabaseTestScope();
		var now = DateTime.UtcNow.AddMinutes(-1);
		void Post(long zone, EconomicActivityType type, EconomicVolumeClassification flags, decimal amount)
		{
			db.Context.EconomicActivityRecords.Add(new() { RealDateTime = now, EconomicZoneId = zone, CurrencyId = 1,
				ActivityType = (int)type, VolumeClassification = (int)flags, Amount = amount, GlobalBaseValue = amount });
		}
		Post(1, EconomicActivityType.RetailSale, EconomicVolumeClassification.Source | EconomicVolumeClassification.Exchange, 40);
		Post(1, EconomicActivityType.Tax, EconomicVolumeClassification.Source | EconomicVolumeClassification.GeneralTransfer, 2);
		Post(1, EconomicActivityType.BankTransfer, EconomicVolumeClassification.GeneralTransfer, 24);
		Post(2, EconomicActivityType.ForeignExchangeReceipt, EconomicVolumeClassification.GeneralTransfer, 48);
		db.Context.SaveChanges();
		var service = new EconomyAnalyticsService(Mock.Of<IFuturemud>());
		Assert.AreEqual(42M, service.GetIssuance(now.AddHours(-1)).Totals.Single().Issued);
		var world = service.GetVolume(EconomyQueryWindowKind.RealDay);
		Assert.AreEqual(40M, world.ExchangeGlobalBaseValue);
		Assert.AreEqual(66M, world.MovementGlobalBaseValue);
		Assert.AreEqual(3L, world.EventCount);
		Assert.AreEqual(48M, service.GetVolume(EconomyQueryWindowKind.RealDay, 2).MovementGlobalBaseValue);
	}

	[TestMethod]
	public void RentPaidInAdvance_RecognisesRentOnceWithoutMovingCashAgain()
	{
		using var db = new InMemoryDatabaseTestScope();
		foreach (var (classification, amount) in new[]
		         {
			         (EconomicVolumeClassification.GeneralTransfer, 20M),
			         (EconomicVolumeClassification.AccruedExchange, 10M),
			         (EconomicVolumeClassification.AccruedExchange, 10M),
			         (EconomicVolumeClassification.None, 20M)
		         })
		{
			db.Context.EconomicActivityRecords.Add(new() { RealDateTime = DateTime.UtcNow, CurrencyId = 1,
				ActivityType = (int)EconomicActivityType.Rent, VolumeClassification = (int)classification,
				Amount = amount, GlobalBaseValue = amount, ReferenceType = "PropertyRentSettlement", ReferenceId = 11 });
		}

		db.Context.SaveChanges();
		var service = new EconomyAnalyticsService(Mock.Of<IFuturemud>());
		var volume = service.GetVolume(EconomyQueryWindowKind.RealDay);
		Assert.AreEqual(20M, volume.ExchangeGlobalBaseValue);
		Assert.AreEqual(20M, volume.MovementGlobalBaseValue);
		Assert.HasCount(4, service.GetSettlement("PropertyRentSettlement", 11));
	}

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
	public void Holdings_TillAndWorkingFundsRemainInTheShopAcrossASweep()
	{
		using var database = new InMemoryDatabaseTestScope(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), options => options.EnableNullChecks(false)).Options);
		var db = database.Context;
		var currency = Mock.Of<ICurrency>(x => x.Id == 1 && x.BaseCurrencyToGlobalBaseCurrencyConversion == 2m);
		var zone = Mock.Of<IEconomicZone>(x => x.Id == 4 && x.Currency == currency);
		var shop = Mock.Of<IShop>(x => x.Id == 8 && x.FrameworkItemType == "Shop" && x.EconomicZone == zone &&
			x.Currency == currency && x.CashBalance == 0.25m);
		Mock.Get(shop).SetupGet(x => x.EmploymentContracts).Returns(Array.Empty<MudSharp.Economy.Employment.IEmploymentContract>());
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.EconomicZones).Returns(new All<IEconomicZone> { zone });
		world.SetupGet(x => x.Shops).Returns(new All<IShop> { shop });
		world.SetupGet(x => x.Currencies).Returns(new All<ICurrency> { currency });
		world.SetupGet(x => x.Items).Returns(new All<IGameItem>());
		world.SetupGet(x => x.Properties).Returns(new All<MudSharp.Economy.Property.IProperty>());
		world.SetupGet(x => x.Characters).Returns(new All<ICharacter>());
		world.SetupGet(x => x.BankAccounts).Returns(new All<IBankAccount>());
		world.SetupGet(x => x.Banks).Returns(new All<IBank>());
		db.Coins.Add(new() { Id = 5, CurrencyId = 1, Value = 1 });
		db.GameItemComponentProtos.Add(new() { Id = 10, RevisionNumber = 1, Type = "Currency Pile" });
		db.GameItems.Add(new() { Id = 50 });
		db.ShopsTills.Add(new() { ShopId = 8, GameItemId = 50 });
		db.GameItems.Add(new() { Id = 51, ContainerId = 50 });
		db.GameItems.Add(new() { Id = 60, OwnerType = "Character", OwnerId = 99 });
		db.GameItems.Add(new() { Id = 61, ContainerId = 60, OwnerType = "Shop", OwnerId = 8 });
		static string PileXml(int count) => $"<Definition Currency='1'><Coins><Coin Id='5' Count='{count}'/></Coins></Definition>";
		var till = db.GameItemComponents.Add(new() { Id = 1, GameItemId = 51, GameItemComponentProtoId = 10,
			GameItemComponentProtoRevision = 1, Definition = PileXml(90) }).Entity;
		db.GameItemComponents.Add(new() { Id = 2, GameItemId = 61, GameItemComponentProtoId = 10,
			GameItemComponentProtoRevision = 1, Definition = PileXml(3) });
		var funds = db.VirtualCashBalances.Add(new() { OwnerType = "Shop", OwnerId = 8, CurrencyId = 1, Balance = 30m }).Entity;
		db.SaveChanges();

		var service = new EconomyAnalyticsService(world.Object);
		var before = service.GetCurrentHoldings(4, 1);
		Assert.AreEqual(93m, before.Where(x => x.Metric == EconomyHoldingMetric.PhysicalCash).Sum(x => x.Amount));
		Assert.AreEqual(30.25m, before.Where(x => x.Metric == EconomyHoldingMetric.VirtualBalance).Sum(x => x.Amount));
		Assert.IsTrue(before.All(x => x.ControllerType == "Shop" && x.ControllerId == 8));
		till.Definition = PileXml(20);
		funds.Balance += 70m;
		db.SaveChanges();
		var after = service.GetCurrentHoldings(4, 1);
		Assert.AreEqual(23m, after.Where(x => x.Metric == EconomyHoldingMetric.PhysicalCash).Sum(x => x.Amount));
		Assert.AreEqual(246.50m, after.Sum(x => x.GlobalBaseValue));
		Assert.AreEqual(before.Sum(x => x.Amount), after.Sum(x => x.Amount));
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
	public void PurgeDeletionScope_AggregatesActuallyDeletedNestedCoinsOncePerCurrencyAndZone()
	{
		var analytics = new Mock<IEconomyAnalyticsService>();
		var zoneForTime = Mock.Of<IZone>();
		var room = new Mock<IRoom>();
		room.SetupGet(x => x.Zone).Returns(zoneForTime);
		var currency = Mock.Of<ICurrency>(x => x.Id == 27);
		var economicZone = Mock.Of<IEconomicZone>(x => x.Id == 31 && x.ZoneForTimePurposes == zoneForTime);
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.EconomyAnalytics).Returns(analytics.Object);
		world.SetupGet(x => x.EconomicZones).Returns(new All<IEconomicZone> { economicZone });

		var nestedCoinPile = Pile(currency, 3m);
		var roomItem = ItemAt(room.Object, nestedCoinPile);
		using (EconomicActivityAttribution.ForDeletion(world.Object, EconomicActivityType.StaffPurge,
			91, "Account", roomItem))
		{
			var carrier = Mock.Of<ICharacter>(x => x.Location == room.Object);
			var inventoryItem = ItemAt(carrier, nestedCoinPile);
			var detachedContainerChild = ItemAt(Mock.Of<IGameItem>(), nestedCoinPile);
			for (var i = 0; i < 1_000; i++)
			{
				var target = i % 3 == 0 ? detachedContainerChild : i % 2 == 0 ? roomItem : inventoryItem;
				var deletedCurrency = EconomicActivityAttribution.CaptureDeletedCurrency(world.Object, target);
				EconomicActivityAttribution.RecordDeletedCurrency(deletedCurrency);
			}
			analytics.Verify(x => x.RecordActivity(It.IsAny<EconomicActivityEvent>()), Times.Never,
				"Records are deferred until the whole purge scope completes.");
		}

		analytics.Verify(x => x.RecordActivity(It.Is<EconomicActivityEvent>(activity =>
			activity.ActivityType == EconomicActivityType.StaffPurge &&
			activity.Classification == EconomicVolumeClassification.Sink &&
			activity.CurrencyId == 27 && activity.Amount == 3_000m && activity.EconomicZoneId == 31 &&
			activity.ReferenceId == 91 && activity.ReferenceType == "Account")), Times.Once);
	}

	[TestMethod]
	public void DeletionScope_DeclinedOrFailedDeleteRecordsNoRetirement()
	{
		var analytics = new Mock<IEconomyAnalyticsService>();
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.EconomyAnalytics).Returns(analytics.Object);

		// A declined command never enters the deletion scope. A failed delete enters it but never
		// reaches GameItem.DeleteCore's post-native-removal capture hook.
		analytics.Verify(x => x.RecordActivity(It.IsAny<EconomicActivityEvent>()), Times.Never);
		using (EconomicActivityAttribution.ForDeletion(world.Object, EconomicActivityType.StaffPurge, 91, "Account"))
		{
			// Simulate a deletion held before its native-removal callback.
		}

		analytics.Verify(x => x.RecordActivity(It.IsAny<EconomicActivityEvent>()), Times.Never);
	}

	[TestMethod]
	public void CurrencyActivity_UsesActualMintedGivenAndRetiredValues()
	{
		Assert.AreEqual(7m, EconomicActivityAttribution.ActualCurrencyAdded(8m, 15m));
		Assert.AreEqual(10m, EconomicActivityAttribution.ActualCurrencyRetired(12m, 2m),
			"A take that returns two units as change retires only the ten-unit requested amount.");

		var analytics = new Mock<IEconomyAnalyticsService>();
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.EconomyAnalytics).Returns(analytics.Object);
		var timeZone = Mock.Of<IZone>();
		var room = new Mock<IRoom>();
		room.SetupGet(x => x.Zone).Returns(timeZone);
		var economicZone = Mock.Of<IEconomicZone>(x => x.Id == 31 && x.ZoneForTimePurposes == timeZone);
		world.SetupGet(x => x.EconomicZones).Returns(new All<IEconomicZone> { economicZone });
		var currency = Mock.Of<ICurrency>(x => x.Id == 27);
		var character = Mock.Of<ICharacter>(x => x.Location == room.Object);
		var item = Mock.Of<IGameItem>(x => x.LocationLevelPerceivable == character);
		Assert.AreEqual<long?>(31L, EconomicActivityAttribution.ResolveEconomicZoneId(world.Object, room.Object));
		Assert.AreEqual<long?>(31L, EconomicActivityAttribution.ResolveEconomicZoneId(world.Object, character));
		Assert.AreEqual<long?>(31L, EconomicActivityAttribution.ResolveEconomicZoneId(world.Object, item));
		EconomicActivityAttribution.RecordCurrencyGiven(world.Object, currency, 8m, 15m, 71, "Character", 44,
			EconomicActivityAttribution.ResolveEconomicZoneId(world.Object, character));
		EconomicActivityAttribution.RecordCurrencyTaken(world.Object, currency, 12m, 2m, 71, "Character", 44,
			EconomicActivityAttribution.ResolveEconomicZoneId(world.Object, item));
		EconomicActivityAttribution.RecordCurrencyCreated(world.Object, EconomicActivityType.ProgCurrencyLoad,
			currency, 17m, null, null, 44, "FutureProg");

		analytics.Verify(x => x.RecordActivity(It.Is<EconomicActivityEvent>(activity =>
			activity.ActivityType == EconomicActivityType.ProgCurrencyLoad &&
			activity.Classification == EconomicVolumeClassification.Source &&
			activity.CurrencyId == 27 && activity.Amount == 17m && activity.ReferenceId == 44 &&
			activity.ReferenceType == "FutureProg")), Times.Once);
		analytics.Verify(x => x.RecordActivity(It.Is<EconomicActivityEvent>(activity =>
			activity.ActivityType == EconomicActivityType.ProgCurrencyGive && activity.Amount == 7m &&
			activity.DestinationId == 71 && activity.EconomicZoneId == 31 && activity.ReferenceId == 44)), Times.Once);
		analytics.Verify(x => x.RecordActivity(It.Is<EconomicActivityEvent>(activity =>
			activity.ActivityType == EconomicActivityType.ProgCurrencyTake && activity.Amount == 10m &&
			activity.SourceId == 71 && activity.EconomicZoneId == 31 && activity.ReferenceId == 44)), Times.Once);
	}

	private static IGameItem ItemAt(IPerceivable effectiveLocation, ICurrencyPile pile)
	{
		var item = new Mock<IGameItem>();
		item.SetupGet(x => x.LocationLevelPerceivable).Returns(effectiveLocation);
		item.Setup(x => x.IsItemType<ICurrencyPile>()).Returns(true);
		item.Setup(x => x.GetItemType<ICurrencyPile>()).Returns(pile);
		return item.Object;
	}

	private static ICurrencyPile Pile(ICurrency currency, decimal value)
	{
		var pile = new Mock<ICurrencyPile>();
		pile.SetupGet(x => x.Currency).Returns(currency);
		pile.SetupGet(x => x.TotalValue).Returns(value);
		return pile.Object;
	}

	[TestMethod]
	public void EconomicActivityAttribution_NestedProgsRestoreTheirCaller()
	{
		using (EconomicActivityAttribution.ForProg(10))
		{
			Assert.AreEqual(10L, EconomicActivityAttribution.ProgId);
			using (EconomicActivityAttribution.ForProg(20))
			{
				Assert.AreEqual(20L, EconomicActivityAttribution.ProgId);
			}

			Assert.AreEqual(10L, EconomicActivityAttribution.ProgId);
		}

		Assert.IsNull(EconomicActivityAttribution.ProgId);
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
		var memo = new string('a', 499) + "\U0001F4B0";
		service.RecordActivity(new EconomicActivityEvent(type, EconomicVolumeClassification.GeneralTransfer, 1, 3m,
			ReferenceText: memo + " change"));
		Assert.IsNotNull(pending);
		Assert.AreEqual(memo, pending.Record.ReferenceText);
		Assert.AreEqual(3m, pending.Record.Amount);
		Assert.AreEqual(6m, pending.Record.GlobalBaseValue);
		Assert.IsNotNull(service.ActivityCoverageStartUtc);
	}
}
