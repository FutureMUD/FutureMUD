#nullable enable

using System;
using System.Diagnostics;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Analytics;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using MudSharp.Framework.Save;

namespace MudSharp_Unit_Tests.Economy;

[TestClass]
[DoNotParallelize]
public class EconomicJournalMySqlTests
{
	public TestContext TestContext { get; set; } = null!;

	[TestMethod]
	[TestCategory("Benchmark")]
	public void Journal_NativeSaveBurstRollbackAndFreshSession()
	{
		var connection = Environment.GetEnvironmentVariable("FUTUREMUD_JOURNAL_TEST_CONNECTION");
		if (string.IsNullOrEmpty(connection)) Assert.Inconclusive("Set FUTUREMUD_JOURNAL_TEST_CONNECTION to a disposable world.");
		var target = new MySqlConnector.MySqlConnectionStringBuilder(connection);
		Assert.IsTrue(target.Database.StartsWith("recordsqa", StringComparison.OrdinalIgnoreCase),
			"The test writes a currency and sample postings to a disposable recordsqa database.");
		var previous = FMDB.ConnectionString;
		FMDB.ConnectionString = connection;
		try
		{
			long id;
			using (new FMDB())
			{
				var currencyRow = new MudSharp.Models.Currency { Name = "Journal " + Guid.NewGuid().ToString("N"), BaseCurrencyToGlobalBaseCurrencyConversion = 1M };
				FMDB.Context.Currencies.Add(currencyRow);
				FMDB.Context.SaveChanges();
				id = currencyRow.Id;
			}
			var coin = Mock.Of<ICurrency>(x => x.Id == id && x.BaseCurrencyToGlobalBaseCurrencyConversion == 1M);
			var owner = Mock.Of<IFrameworkItem>(x => x.Id == id && x.FrameworkItemType == "BenchmarkFund");
			var manager = new SaveManager();
			var world = new Mock<IFuturemud>();
			world.SetupGet(x => x.Currencies).Returns(new All<ICurrency> { coin });
			world.SetupGet(x => x.SaveManager).Returns(manager);
			var service = new EconomyAnalyticsService(world.Object);
			var entry = new EconomicActivityEvent(EconomicActivityType.ProgCurrencyGive, EconomicVolumeClassification.Source,
				id, 10M, ReferenceType: "FutureProg", ReferenceId: id);
			void PostInTransaction(bool fail)
			{
				using var scope = new FMDB();
				using var tx = FMDB.Context.Database.BeginTransaction();
				VirtualCashLedger.Credit(owner, coin, 10M, null, null, "Benchmark", "Journal transaction");
				service.RecordActivity(entry);
				if (fail)
				{
					// Force a real FK failure after the credit. Rolling back restores both sides.
					service.RecordActivity(entry);
					FMDB.Context.ChangeTracker.Entries<MudSharp.Models.EconomicActivityRecord>().Last().Entity.CurrencyId = -1;
					Assert.ThrowsExactly<DbUpdateException>(() => FMDB.Context.SaveChanges());
					tx.Rollback();
					return;
				}
				FMDB.Context.SaveChanges();
				tx.Commit();
			}
			PostInTransaction(true);
			Assert.AreEqual(0M, VirtualCashLedger.Balance(owner, coin));
			using (new FMDB()) Assert.AreEqual(0, FMDB.Context.EconomicActivityRecords.Count(x => x.CurrencyId == id));
			PostInTransaction(false);
			Assert.AreEqual(10M, VirtualCashLedger.Balance(owner, coin));
			using (new FMDB()) Assert.AreEqual(1, FMDB.Context.EconomicActivityRecords.Count(x => x.CurrencyId == id));

			const int burst = 1000;
			var timer = Stopwatch.StartNew();
			for (var i = 0; i < burst; i++) service.RecordActivity(entry);
			var enqueue = timer.Elapsed.TotalMilliseconds;
			timer.Restart();
			manager.Flush();
			TestContext.WriteLine($"Enqueued {burst} rows in {enqueue:F2} ms; normal save queue drained in {timer.Elapsed.TotalMilliseconds:F2} ms.");
			manager.Flush();
			var restarted = new EconomyAnalyticsService(world.Object);
			var result = restarted.GetIssuance(DateTime.UtcNow.AddHours(-1), null, "FutureProg", id);
			Assert.AreEqual((burst + 1) * 10M, result.Totals.Single(x => x.CurrencyId == id).Issued);
			Assert.AreEqual(10M, VirtualCashLedger.Balance(owner, coin));

			// A new process cannot replay a pending item-side event. Model the loss of the
			// old save manager after the holder's separate transaction already committed.
			var beforeLoss = result.Totals.Single(x => x.CurrencyId == id).Entries;
			VirtualCashLedger.Credit(owner, coin, 1M, null, null, "Benchmark", "Separately committed value");
			restarted.RecordActivity(entry with { Amount = 1M });
			world.SetupGet(x => x.SaveManager).Returns(new SaveManager());
			var recovered = new EconomyAnalyticsService(world.Object);
			Assert.AreEqual(11M, VirtualCashLedger.Balance(owner, coin));
			Assert.AreEqual(beforeLoss, recovered.GetIssuance(DateTime.UtcNow.AddHours(-1), null, "FutureProg", id)
				.Totals.Single(x => x.CurrencyId == id).Entries);

		}
		finally
		{
			FMDB.ConnectionString = previous;
		}
	}
}
