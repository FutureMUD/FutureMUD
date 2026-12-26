#nullable enable

using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Models;
using MySqlConnector;
using DbCurrency = MudSharp.Models.Currency;
using DbEconomicZone = MudSharp.Models.EconomicZone;
using DbFinancialPeriod = MudSharp.Models.FinancialPeriod;
using RuntimeEconomicZone = MudSharp.Economy.EconomicZone;

namespace MudSharp_Unit_Tests.Economy;

[TestClass, DoNotParallelize]
public class FinancialPeriodCloseMySqlTests
{
	[TestMethod, TestCategory("Integration")]
	public void CloseCurrentFinancialPeriod_FailureRollsBackAndRetryKeepsCutoffReportsAndLiabilities()
	{
		var connection = Environment.GetEnvironmentVariable("FUTUREMUD_FISCAL_TEST_CONNECTION");
		if (string.IsNullOrWhiteSpace(connection))
		{
			Assert.Inconclusive("Set FUTUREMUD_FISCAL_TEST_CONNECTION to an externally provisioned empty fiscal-close schema.");
		}

		var builder = new MySqlConnectionStringBuilder(connection);
		Assert.IsTrue(builder.Database.StartsWith("f08_tax_close_", StringComparison.OrdinalIgnoreCase),
			"The fiscal-close integration test may only write to a schema prefixed f08_tax_close_.");

		var previousConnection = FMDB.ConnectionString;
		FMDB.ConnectionString = connection;
		try
		{
			RunScenario(Environment.GetEnvironmentVariable("FUTUREMUD_FISCAL_RESUME_INTERRUPTED_CLOSE") == "1");
		}
		finally
		{
			FMDB.ConnectionString = previousConnection;
		}
	}

	private static (long ZoneId, long ShopId, long CurrencyId, DateTime CutoffUtc) SeedFixture()
	{
		long zoneId;
		long shopId;
		long currencyId;
		DateTime cutoffUtc;
		using (var isolated = FMDB.BeginIndependentScope(requireWrites: true))
		using (var scope = new FMDB())
		{
			var db = FMDB.Context;
			Assert.AreEqual(0, db.EconomicZones.Count(), "Use only an empty, disposable schema.");
			Assert.AreEqual(0, db.Shops.Count(), "Use only an empty, disposable schema.");
			Assert.AreEqual(0, db.Currencies.Count(), "Use only an empty, disposable schema.");
			Assert.AreEqual(0, db.Clocks.Count(), "Use only an empty, disposable schema.");
			Assert.AreEqual(0, db.Calendars.Count(), "Use only an empty, disposable schema.");
			Assert.AreEqual(0, db.Zones.Count(), "Use only an empty, disposable schema.");

			var currency = new DbCurrency { Name = "F08 Close Test", BaseCurrencyToGlobalBaseCurrencyConversion = 1M };
			db.Currencies.Add(currency);
			db.SaveChanges();
			currencyId = currency.Id;

			// These records mirror the lightweight runtime clock/calendar/zone supplied below.
			db.Clocks.Add(new Clock { Id = 1, Definition = "<Clock/>", PrimaryTimezoneId = 1 });
			db.SaveChanges();
			db.Timezones.Add(new Timezone { Id = 1, ClockId = 1, Name = "UTC", Description = "UTC" });
			db.Calendars.Add(new Calendar { Id = 1, FeedClockId = 1, Definition = "<Calendar/>", Date = "1/january/2000" });
			db.SkyDescriptionTemplates.Add(new MudSharp.Models.SkyDescriptionTemplate { Id = 1, Name = "F08 test" });
			db.SaveChanges();
			db.Shards.Add(new MudSharp.Models.Shard { Id = 1, Name = "F08 test", SkyDescriptionTemplateId = 1 });
			db.SaveChanges();
			db.Zones.Add(new MudSharp.Models.Zone { Id = 1, Name = "F08 test", ShardId = 1 });
			db.SaveChanges();

			var start = new DateTime(DateTime.UtcNow.Year + 2, 3, 1, 0, 0, 0, DateTimeKind.Utc);
			cutoffUtc = start.AddDays(10);
			EconomicZoneTests.CreateNativeFinancialPeriodTestWorld(new SaveManager(), out var calendar);
			var mudDate = calendar.CurrentDateTime.GetDateTimeString();
			var zone = new DbEconomicZone
			{
				Name = "F08 close test", CurrencyId = currency.Id, ZoneForTimePurposesId = 1,
				ReferenceCalendarId = 1, ReferenceClockId = 1, ReferenceTime = "utc 0:0:0",
				IntervalType = (int)MudSharp.TimeAndDate.Intervals.IntervalType.Yearly, IntervalAmount = 1,
				PreviousFinancialPeriodsToKeep = 50, EstatesEnabled = true,
				EstateDefaultDiscoverTime = "0", EstateClaimPeriodLength = "0", TotalRevenueHeld = 2M
			};
			db.EconomicZones.Add(zone);
			db.SaveChanges();
			zoneId = zone.Id;

			var period = new DbFinancialPeriod
			{
				EconomicZoneId = zone.Id, PeriodStart = start, PeriodEnd = cutoffUtc.AddDays(30),
				MudPeriodStart = mudDate, MudPeriodEnd = mudDate
			};
			db.FinancialPeriods.Add(period);
			db.SaveChanges();
			zone.CurrentFinancialPeriodId = period.Id;

			var shop = new Shop
			{
				Name = "F08 test shop", CurrencyId = currency.Id, EconomicZoneId = zone.Id,
				EmployeeRecords = "<Employees/>", ShopType = "Permanent", IsTrading = true
			};
			db.Shops.Add(shop);
			db.SaveChanges();
			shopId = shop.Id;
			db.EconomicZoneShopTaxes.Add(new EconomicZoneShopTax
			{
				EconomicZoneId = zone.Id, ShopId = shop.Id, OutstandingSalesTaxes = 10M
			});
			db.VirtualCashLedgerEntries.Add(new VirtualCashLedgerEntry
			{
				OwnerId = zone.Id, OwnerType = "EconomicZone", CurrencyId = currency.Id,
				RealDateTime = start.AddDays(1), Amount = 2M, BalanceAfter = 2M,
				SourceKind = "ShopTax", DestinationKind = "VirtualCash", Reason = "Prior remittance",
				MudDateTime = mudDate
			});
			db.ShopTransactionRecords.AddRange(
				new ShopTransactionRecord { ShopId = shop.Id, CurrencyId = currency.Id, RealDateTime = cutoffUtc.AddMinutes(-1), MudDateTime = mudDate, TransactionType = (int)ShopTransactionType.Sale, PretaxValue = 100M, Tax = 5M },
				new ShopTransactionRecord { ShopId = shop.Id, CurrencyId = currency.Id, RealDateTime = cutoffUtc, MudDateTime = mudDate, TransactionType = (int)ShopTransactionType.Sale, PretaxValue = 50M, Tax = 7M });
			db.SaveChanges();
		}

		return (zoneId, shopId, currencyId, cutoffUtc);
	}

	private static (long ZoneId, long ShopId, long CurrencyId, DateTime CutoffUtc) ReadInterruptedFixture()
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var scope = new FMDB();
		var db = FMDB.Context;
		var zone = db.EconomicZones.AsNoTracking().Single();
		var shop = db.Shops.AsNoTracking().Single();
		var period = db.FinancialPeriods.AsNoTracking().Single();
		Assert.AreEqual(period.Id, zone.CurrentFinancialPeriodId);
		return (zone.Id, shop.Id, zone.CurrencyId, period.PeriodStart.AddDays(10));
	}

	private static void RunScenario(bool resumeInterruptedClose)
	{
		var (zoneId, shopId, currencyId, cutoffUtc) = resumeInterruptedClose ? ReadInterruptedFixture() : SeedFixture();
		if (resumeInterruptedClose)
		{
			DropFailureTrigger();
		}
		else
		{
			CreateFailureTrigger();
			try
			{
				var failedWorld = CreateWorld(currencyId);
				var failedZone = LoadZone(failedWorld, zoneId);
				var failedShop = ShopFor(failedWorld, shopId, failedZone);
				var beforeClose = failedZone.CurrentFinancialPeriod;
				var failure = Assert.ThrowsExactly<DbUpdateException>(() => failedZone.CloseCurrentFinancialPeriod(cutoffUtc));
				StringAssert.Contains(failure.InnerException?.Message ?? string.Empty, "F08 deliberate fiscal close failure");
				Assert.AreSame(beforeClose, failedZone.CurrentFinancialPeriod);
				Assert.AreEqual(10M, failedZone.OutstandingTaxesForShop(failedShop));
			}
			finally
			{
				DropFailureTrigger();
			}
		}

		var afterFailureWorld = CreateWorld(currencyId);
		var afterFailure = LoadZone(afterFailureWorld, zoneId);
		Assert.AreEqual(1, afterFailure.FinancialPeriods.Count());
		Assert.AreEqual(cutoffUtc.AddDays(30), afterFailure.CurrentFinancialPeriod.FinancialPeriodEnd);
		Assert.AreEqual((0, 0, 0), ReadCounts(zoneId));
		var afterFailureShop = ShopFor(afterFailureWorld, shopId, afterFailure);
		Assert.AreEqual(10M, afterFailure.OutstandingTaxesForShop(afterFailureShop));
		Assert.AreEqual(2M, afterFailure.TotalRevenueHeld);

		var retryWorld = CreateWorld(currencyId);
		var retryZone = LoadZone(retryWorld, zoneId);
		ShopFor(retryWorld, shopId, retryZone);
		retryZone.CloseCurrentFinancialPeriod(cutoffUtc);

		var coldWorld = CreateWorld(currencyId);
		var coldZone = LoadZone(coldWorld, zoneId);
		var coldShop = ShopFor(coldWorld, shopId, coldZone);
		Assert.AreEqual(2, coldZone.FinancialPeriods.Count());
		var closed = coldZone.FinancialPeriods.Single(x => x.FinancialPeriodStart == cutoffUtc.AddDays(-10));
		var result = coldZone.FinancialPeriodResultForShop(coldShop, closed);
		Assert.IsNotNull(result);
		Assert.AreEqual(100M, result.GrossRevenue, "Only the sale before cutoff belongs to the closed period.");
		Assert.AreEqual(100M, result.NetRevenue);
		Assert.AreEqual(5M, result.SalesTax);
		Assert.AreEqual(10M, coldZone.OutstandingTaxesForShop(coldShop), "Closing must not charge the already reported taxes again.");
		Assert.AreEqual(2M, coldZone.TotalRevenueHeld, "The existing remittance remains held exactly once.");
		Assert.AreEqual(5M, coldZone.HistoricalRevenues.Single().TotalTaxRevenue);
		Assert.IsNull(coldZone.FinancialPeriodResultForShop(coldShop, coldZone.CurrentFinancialPeriod));
		var counts = ReadCounts(zoneId);
		Assert.AreEqual(1, counts.Reports);
		Assert.AreEqual(1, counts.Revenues);
		Assert.AreEqual(1, counts.Successors);
		var balances = ReadPersistedBalances(zoneId, shopId);
		Assert.AreEqual((10M, 2M, 2M), balances);
		Assert.AreEqual(12M, balances.Tax + balances.Held,
			"The two recorded receipts (5 + 7) reconcile to the 10 still owed and 2 already remitted.");

		var successorId = coldZone.CurrentFinancialPeriod.Id;
		coldZone.CloseCurrentFinancialPeriod(cutoffUtc.AddDays(1));

		var finalWorld = CreateWorld(currencyId);
		var finalZone = LoadZone(finalWorld, zoneId);
		var finalShop = ShopFor(finalWorld, shopId, finalZone);
		var successor = finalZone.FinancialPeriods.Single(x => x.Id == successorId);
		var successorReport = finalZone.FinancialPeriodResultForShop(finalShop, successor);
		Assert.IsNotNull(successorReport);
		Assert.AreEqual(50M, successorReport.GrossRevenue, "The sale stamped at cutoff belongs to the successor.");
		Assert.AreEqual(50M, successorReport.NetRevenue);
		Assert.AreEqual(7M, successorReport.SalesTax);
		Assert.AreEqual((2, 2, 2), ReadCounts(zoneId));
		Assert.AreEqual((10M, 2M, 2M), ReadPersistedBalances(zoneId, shopId));

		// Lower retention without closing a third period. A stale runtime policy must not be
		// allowed to remove records, even when there are excess periods at both limits.
		var currentId = finalZone.CurrentFinancialPeriod.Id;
		void SetRetention(int keep)
		{
			using var isolated = FMDB.BeginIndependentScope(requireWrites: true);
			using var scope = new FMDB();
			FMDB.Context.EconomicZones.Single(x => x.Id == zoneId).PreviousFinancialPeriodsToKeep = keep;
			FMDB.Context.SaveChanges();
		}

		SetRetention(0);
		var stale = LoadZone(CreateWorld(currencyId), zoneId);
		Assert.AreEqual(2, stale.ExpiredPeriods().Count);
		SetRetention(1);
		Assert.ThrowsExactly<InvalidOperationException>(() => stale.TrimClosedPeriods(1));
		Assert.AreEqual((2, 2, 2), ReadCounts(zoneId));
		var trimming = LoadZone(CreateWorld(currencyId), zoneId);
		Assert.AreEqual(1, trimming.TrimClosedPeriods(1));
		Assert.AreEqual(0, trimming.TrimClosedPeriods(1));
		Assert.AreEqual(currentId, trimming.CurrentFinancialPeriod.Id);
		Assert.AreEqual(2, trimming.FinancialPeriods.Count());
		Assert.AreEqual((2, 2, 1), ReadCounts(zoneId));
		SetRetention(0);
		var last = LoadZone(CreateWorld(currencyId), zoneId);
		Assert.AreEqual(1, last.TrimClosedPeriods(100));
		Assert.AreEqual(currentId, last.FinancialPeriods.Single().Id);
		Assert.AreEqual((1, 1, 0), ReadCounts(zoneId));
		Assert.AreEqual((10M, 2M, 2M), ReadPersistedBalances(zoneId, shopId));
		var reloaded = LoadZone(CreateWorld(currencyId), zoneId);
		Assert.AreEqual(currentId, reloaded.CurrentFinancialPeriod.Id);
		Assert.AreEqual(0, reloaded.TrimClosedPeriods(100));
	}

	private static Mock<IFuturemud> CreateWorld(long currencyId)
	{
		var world = EconomicZoneTests.CreateNativeFinancialPeriodTestWorld(new SaveManager(), out _);
		var currency = Mock.Of<ICurrency>(x => x.Id == currencyId && x.FrameworkItemType == "Currency");
		world.SetupGet(x => x.Currencies).Returns(new All<ICurrency> { currency });
		var zone = Mock.Of<IZone>(x => x.Id == 1 && x.Name == "F08 test" && x.FrameworkItemType == "Zone");
		world.SetupGet(x => x.Zones).Returns(new All<IZone> { zone });
		return world;
	}

	private static IShop ShopFor(Mock<IFuturemud> world, long shopId, IEconomicZone zone)
	{
		MudSharp.Models.ShopTransactionRecord[] storedTransactions;
		using (var independent = FMDB.BeginIndependentScope(requireWrites: true))
		using (var scope = new FMDB())
		{
			storedTransactions = FMDB.Context.ShopTransactionRecords.AsNoTracking()
				.Where(x => x.ShopId == shopId).OrderBy(x => x.RealDateTime).ToArray();
		}
		var shop = new Mock<IShop>();
		shop.SetupGet(x => x.Id).Returns(shopId);
		shop.SetupGet(x => x.Name).Returns("F08 test shop");
		shop.SetupGet(x => x.Gameworld).Returns(world.Object);
		shop.SetupGet(x => x.Currency).Returns(world.Object.Currencies.First());
		shop.SetupGet(x => x.EconomicZone).Returns(zone);
		shop.SetupGet(x => x.Merchandises).Returns(Array.Empty<IMerchandise>());
		var transactions = storedTransactions
			.Select(x => new MudSharp.Economy.Shops.TransactionRecord(x, shop.Object, world.Object)).ToArray();
		shop.SetupGet(x => x.TransactionRecords).Returns(transactions);
		((All<IShop>)world.Object.Shops).Add(shop.Object);
		return shop.Object;
	}

	private static RuntimeEconomicZone LoadZone(Mock<IFuturemud> world, long zoneId)
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var scope = new FMDB();
		var stored = FMDB.Context.EconomicZones.AsNoTracking()
			.Include(x => x.FinancialPeriods)
			.Include(x => x.EconomicZoneShopTaxes)
			.Include(x => x.EconomicZoneRevenues)
			.Include(x => x.ShopFinancialPeriodResults)
			.Include(x => x.EconomicZoneTaxes)
			.Single(x => x.Id == zoneId);
		return new RuntimeEconomicZone(stored, world.Object);
	}

	private static (int Reports, int Revenues, int Successors) ReadCounts(long zoneId)
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var scope = new FMDB();
		var db = FMDB.Context;
		return (db.ShopFinancialPeriodResults.Count(x => x.EconomicZoneId == zoneId),
			db.EconomicZoneRevenues.Count(x => x.EconomicZoneId == zoneId),
			db.FinancialPeriods.Count(x => x.EconomicZoneId == zoneId) - 1);
	}

	private static (decimal Tax, decimal Held, decimal Ledger) ReadPersistedBalances(long zoneId, long shopId)
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var scope = new FMDB();
		var db = FMDB.Context;
		return (db.EconomicZoneShopTaxes.Single(x => x.EconomicZoneId == zoneId && x.ShopId == shopId).OutstandingSalesTaxes,
			db.EconomicZones.Single(x => x.Id == zoneId).TotalRevenueHeld,
			db.VirtualCashLedgerEntries.Where(x => x.OwnerId == zoneId && x.OwnerType == "EconomicZone").Sum(x => x.Amount));
	}

	private static void CreateFailureTrigger()
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var scope = new FMDB();
		FMDB.Context.Database.ExecuteSqlRaw("DROP TRIGGER IF EXISTS f08_tax_close_fail_report");
		FMDB.Context.Database.ExecuteSqlRaw("CREATE TRIGGER f08_tax_close_fail_report BEFORE INSERT ON ShopFinancialPeriodResults FOR EACH ROW SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'F08 deliberate fiscal close failure'");
	}

	private static void DropFailureTrigger()
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var scope = new FMDB();
		FMDB.Context.Database.ExecuteSqlRaw("DROP TRIGGER IF EXISTS f08_tax_close_fail_report");
	}
}
