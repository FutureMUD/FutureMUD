#nullable enable

using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Analytics;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Property;
using MudSharp.Framework;
using MudSharp.Framework.Diagnostics;
using MudSharp.Framework.Save;
using MudSharp.GameItems;
using MudSharp.Logging;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PersistencePerformanceTests
{
	private readonly RuntimePerformanceMonitor _monitor = new();
	private readonly Mock<IFuturemud> _world = new();

	public PersistencePerformanceTests()
	{
		_world.As<IRuntimePerformanceMonitorProvider>().SetupGet(x => x.RuntimePerformanceMonitor).Returns(_monitor);
		_monitor.Enable();
	}

	private string Report()
	{
		var result = new StringBuilder();
		_monitor.AppendReport(result, CultureInfo.InvariantCulture);
		return result.ToString();
	}

	[TestMethod]
	public void PersistenceStage_TracksItemsAtPeakFailuresAndSessionBoundaries()
	{
		_monitor.Disable();
		Assert.IsNull(PersistenceTimer.Start(_monitor, RuntimePersistenceStage.SaveWrite));
		_monitor.RecordPersistenceStage(RuntimePersistenceStage.SaveWrite, 900, 1, 1, false);
		Assert.IsFalse(Report().Contains("SaveWrite"));
		_monitor.Enable();
		_monitor.RecordPersistenceStage(RuntimePersistenceStage.SaveWrite, 500, 11, 4, true);
		_monitor.RecordPersistenceStage(RuntimePersistenceStage.SaveWrite, 100, 13, 2, false);
		_monitor.RecordPersistenceStage((RuntimePersistenceStage)500, 1, 0, 1, false);
		_monitor.RecordSaveOwner(typeof(PersistencePerformanceTests), 50, 42);
		var report = Report();
		StringAssert.Contains(report, "SaveWrite: count 2");
		StringAssert.Contains(report, "alloc 24 bytes, items 6, at max 4, failures 1");
		StringAssert.Contains(report, "alloc 42 bytes");
		Assert.IsFalse(report.Contains("500: count"));
		_monitor.Reset();
		Assert.IsFalse(Report().Contains("Synchronous persistence"));
		Assert.IsFalse(Report().Contains("Slowest save owners"));
	}

	[TestMethod]
	public void SaveOwners_LateSlowOwnerEvictsFastestAndPreservesOverflowAllocations()
	{
		for (var rank = 1; rank <= 32; rank++)
			_monitor.RecordSaveOwner(typeof(int).MakeArrayType(rank), rank, 9);
		_monitor.RecordSaveOwner(typeof(PersistencePerformanceTests), 900, 20);
		_monitor.RecordSaveOwner(typeof(string), 1, 8);
		var report = Report();
		StringAssert.Contains(report, "PersistencePerformanceTests: count 1");
		var overflow = report.Split('\n').Single(x => x.Contains("Other save owners:"));
		StringAssert.Contains(overflow, "count 2");
		StringAssert.Contains(overflow, "alloc 17 bytes");
	}

	[TestMethod]
	public void Flush_SaveOwnerThrows_RequeuesAndSeparatesSuccessfulCommit()
	{
		using var db = new InMemoryDatabaseTestScope();
		var manager = new SaveManager(_monitor);
		var owner = new Mock<ISaveable>();
		owner.SetupSequence(x => x.Save()).Throws<InvalidOperationException>().Pass();
		manager.Add(owner.Object);
		Assert.ThrowsExactly<InvalidOperationException>(manager.Flush);
		Assert.IsTrue(manager.IsQueued(owner.Object));
		Assert.IsFalse(manager.Flushing);
		var report = Report();
		StringAssert.Contains(report, "SavePrepare: count 1");
		StringAssert.Contains(report, "failures 1");
		StringAssert.Contains(report, "Slowest save owners");
		Assert.IsFalse(report.Contains("SaveWrite:"));
		manager.Flush();
		Assert.IsFalse(manager.IsQueued(owner.Object));
		report = Report();
		StringAssert.Contains(report, "SavePrepare: count 2");
		StringAssert.Contains(report, "SaveWrite: count 1");
	}

	[TestMethod]
	public void FlushInitialisation_RecordsThreeWritesAndPreservesPhaseOrder()
	{
		using var db = new InMemoryDatabaseTestScope();
		var manager = new SaveManager(_monitor);
		var actions = new StringBuilder();
		foreach (var phase in new[] { InitialisationPhase.AfterFirstDatabaseHit, InitialisationPhase.Second, InitialisationPhase.First })
		{
			var item = new Mock<ILateInitialisingItem>();
			item.SetupGet(x => x.InitialisationPhase).Returns(phase);
			item.Setup(x => x.InitialiseItem()).Returns(() =>
			{
				actions.Append($"init{(int)phase} ");
				return () => actions.Append($"id{(int)phase} ");
			});
			manager.AddInitialisation(item.Object);
		}
		manager.FlushInitialisationQueue();
		Assert.AreEqual("init0 init1 id0 id1 init2 id2 ", actions.ToString());
		StringAssert.Contains(Report(), "SaveInitialisation: count 1");
		StringAssert.Contains(Report(), "SaveInitialisationWrite: count 3");
	}

	[TestMethod]
	public void LogFlush_FiltersMissingRoomsKeepsOrderAndSeparatesCustomFailure()
	{
		using var db = new InMemoryDatabaseTestScope();
		var manager = new LogManager(_world.Object);
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.Id).Returns(7);
		actor.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		var custom = new Mock<ICustomLogger>();
		custom.Setup(x => x.SaveLog()).Throws<IOException>();
		manager.InstallLogger(custom.Object);
		manager.FlushLog();
		Assert.IsFalse(Report().Contains("LogPrepare:"));
		manager.LogCharacterCommand(actor.Object, "no room");
		actor.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>(x => x.Id == 21));
		manager.LogCharacterCommand(actor.Object, "private first");
		manager.LogCharacterCommand(actor.Object, "private second");
		Assert.ThrowsExactly<IOException>(manager.FlushLog);
		db.Context.ChangeTracker.Clear();
		CollectionAssert.AreEqual(new[] { "private first", "private second" },
			db.Context.CharacterLogs.OrderBy(x => x.Id).Select(x => x.Command).ToArray());
		manager.FlushLog();
		custom.Verify(x => x.SaveLog(), Times.Once);
		var report = Report();
		StringAssert.Contains(report, "LogPrepare: count 1");
		StringAssert.Contains(report, "items 3, at max 3, failures 0");
		StringAssert.Contains(report, "LogWrite: count 1");
		StringAssert.Contains(report, "items 2, at max 2, failures 0");
		StringAssert.Contains(report, "LogCustom: count 1");
		StringAssert.Contains(report, "items 1, at max 1, failures 1");
		Assert.IsFalse(report.Contains("private"));
	}

	[TestMethod]
	public void SkillLog_EmptyFlushDoesNotTouchDisk_RealEntrySavedOnce()
	{
		var dir = Directory.CreateTempSubdirectory();
		try
		{
			var path = Path.Combine(dir.FullName, "skills.txt");
			var logger = new CustomSkillLogger { FileName = path };
			logger.SaveLog();
			Assert.IsFalse(File.Exists(path));
			logger.HandleLog(LogEntryType.SkillImprovement, "improved");
			logger.SaveLog();
			logger.SaveLog();
			StringAssert.Contains(File.ReadAllLines(path).Single(), "improved");
		}
		finally
		{
			dir.Delete(true);
		}
	}

	private void ConfigureMarket()
	{
		var currency = Mock.Of<ICurrency>(x => x.Id == 1 && x.BaseCurrencyToGlobalBaseCurrencyConversion == 2m);
		_world.SetupGet(x => x.Currencies).Returns(new All<ICurrency> { currency });
		_world.SetupGet(x => x.Items).Returns(new All<IGameItem>());
		_world.SetupGet(x => x.BankAccounts).Returns(new All<IBankAccount>());
		_world.SetupGet(x => x.Banks).Returns(new All<IBank>());
		_world.SetupGet(x => x.Shops).Returns(new All<IShop>());
		_world.SetupGet(x => x.Properties).Returns(new All<IProperty>());
		_world.SetupGet(x => x.Characters).Returns(new All<ICharacter>());
		_world.SetupGet(x => x.EconomicZones).Returns(new All<IEconomicZone>());
		_world.SetupGet(x => x.NPCs).Returns(new All<ICharacter>());
		_world.SetupGet(x => x.JobListings).Returns(new All<IJobListing>());
	}

	[TestMethod]
	public void TakeSnapshot_NestedSaveThenMarketFailure_DoesNotPublishPartialHistory()
	{
		using var db = new InMemoryDatabaseTestScope();
		ConfigureMarket();
		_world.Setup(x => x.GetStaticBool(EconomyAnalyticsService.SnapshotsEnabledConfiguration)).Returns(true);
		var service = new EconomyAnalyticsService(_world.Object);
		// First access to an employment host can save its new board in this same FMDB session.
		_world.SetupGet(x => x.JobListings).Returns(() =>
		{
			db.Context.SaveChanges();
			throw new InvalidOperationException("Market unavailable");
		});

		var error = Assert.ThrowsExactly<InvalidOperationException>(() => service.TakeSnapshot(EconomySnapshotReason.Periodic));
		Assert.AreEqual("Market unavailable", error.Message);
		Assert.IsNull(service.LastPeriodicSnapshotUtc);
		db.Context.SaveChanges();
		db.Context.ChangeTracker.Clear();
		Assert.IsEmpty(db.Context.EconomySnapshots);
		Assert.IsEmpty(db.Context.EconomySnapshotEntries);
		var report = Report();
		StringAssert.Contains(report.Split('\n').Single(x => x.Contains("SnapshotEmployment:")), "failures 1");
		Assert.IsFalse(report.Contains("SnapshotWrite:"));

		_world.SetupGet(x => x.JobListings).Returns(new All<IJobListing>());
		var retry = service.TakeSnapshot(EconomySnapshotReason.Periodic);
		Assert.AreEqual(retry, db.Context.EconomySnapshots.Single().Id);
		Assert.IsTrue(db.Context.EconomySnapshotEntries.Any());
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void TakeSnapshot_SavesNestedCashOnceAndSeparatesManualFromPeriodic(bool cyclic)
	{
		using var db = new InMemoryDatabaseTestScope(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), options => options.EnableNullChecks(false)).Options);
		db.Context.Coins.Add(new() { Id = 5, CurrencyId = 1, Value = 3 });
		db.Context.GameItemComponentProtos.Add(new() { Id = 10, RevisionNumber = 1, Type = "Currency" });
		db.Context.GameItems.Add(new() { Id = 1, ContainerId = cyclic ? 2 : null });
		foreach (var id in new[] { 2, 3 })
		{
			db.Context.GameItems.Add(new() { Id = id, ContainerId = 1 });
			db.Context.GameItemComponents.Add(new() { Id = id, GameItemId = id, GameItemComponentProtoId = 10,
				GameItemComponentProtoRevision = 1, Definition = $"<Pile><Coin Id='5' Count='{id}' /></Pile>" });
		}
		db.Context.SaveChanges();
		ConfigureMarket();
		var service = new EconomyAnalyticsService(_world.Object);
		Assert.IsNull(service.TakeSnapshot(EconomySnapshotReason.Manual));
		Assert.IsFalse(Report().Contains("SnapshotManual"));
		_world.Setup(x => x.GetStaticBool(EconomyAnalyticsService.SnapshotsEnabledConfiguration)).Returns(true);
		var manual = service.TakeSnapshot(EconomySnapshotReason.Manual);
		Assert.IsNotNull(manual);
		Assert.IsNull(service.LastPeriodicSnapshotUtc);
		Assert.IsNotNull(service.TakeSnapshot(EconomySnapshotReason.Periodic));
		Assert.IsNotNull(service.LastPeriodicSnapshotUtc);
		db.Context.ChangeTracker.Clear();
		var cash = db.Context.EconomySnapshotEntries.Single(x => x.EconomySnapshotId == manual &&
			x.Metric == (int)EconomyHoldingMetric.PhysicalCash);
		Assert.AreEqual(15m, cash.Amount);
		Assert.AreEqual(30m, cash.GlobalBaseValue);
		Assert.AreEqual(2, cash.EntityCount);
		var report = Report();
		StringAssert.Contains(report, "SnapshotManual: count 1");
		StringAssert.Contains(report, "SnapshotPeriodic: count 1");
		foreach (var stage in new[] { "Holdings", "Grouping", "Volume", "Employment", "Entries", "Write" })
			StringAssert.Contains(report, $"Snapshot{stage}: count 2");
	}
}
