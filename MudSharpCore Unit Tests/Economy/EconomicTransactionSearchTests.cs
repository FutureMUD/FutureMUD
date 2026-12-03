#nullable enable

using System;
using System.Linq;
using System.Reflection;
using System.Threading;
using MudSharp.Framework.Scheduling;
using MudSharp.Accounts;
using MudSharp.Commands.Modules;
using MudSharp.Character;
using MudSharp.TimeAndDate;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Analytics;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using MudSharp.Models;
using MudSharp.PerceptionEngine;
using MySqlConnector;

namespace MudSharp_Unit_Tests.Economy;

[TestClass]
public class EconomicTransactionSearchTests
{
	private static readonly DateTime Start = new(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	[TestMethod]
	public void Search_TypedRolesAndPaginationKeepStatementAndJournalFiguresSeparate()
	{
		using var database = new InMemoryDatabaseTestScope();
		using var session = new FMDB();
		Exercise(database.Context);
	}

	[TestMethod]
	public void Posting_OwnerChangeBeforeSaveKeepsBookingIdentity()
	{
		using var database = new InMemoryDatabaseTestScope();
		using var session = new FMDB();
		var account = new Mock<IBankAccount> { DefaultValue = DefaultValue.Mock };
		account.SetupGet(x => x.AccountOwnerFrameworkItemType).Returns("Clan");
		account.SetupGet(x => x.AccountOwnerId).Returns(17L);
		var posted = new MudSharp.Economy.Banking.BankAccountTransaction(account.Object, BankTransactionType.Deposit, 2, 2,
			MudDateTime.Never, "Treasury deposit");
		account.SetupGet(x => x.AccountOwnerFrameworkItemType).Returns("Character");
		account.SetupGet(x => x.AccountOwnerId).Returns(9L);
		var row = (BankAccountTransaction)posted.DatabaseInsert();
		Assert.AreEqual(("Clan", (long?)17), (row.OwnerTypeAtBooking, row.OwnerIdAtBooking));
	}

	[TestMethod]
	public void Command_ResolvesQuotedOfflineNameAndRejectsAmbiguousAndIncompatibleFilters()
	{
		using var database = new InMemoryDatabaseTestScope();
		using var session = new FMDB();
		database.Context.Clans.Add(new Clan { Id = 31, Name = "Harbour Council", Alias = "Council", FullName = "Harbour Council", PayIntervalReferenceDate = "1", PayIntervalReferenceTime = "0" });
		database.Context.SaveChanges();
		bool Parse(string query, out EconomicSearchRequest request, out string error) =>
			EconomyModule.TryParseSearch(database.Context, [(2L, "Crowns")], new StringStack(query), out request, out _, out error);
		Assert.IsTrue(Parse("clan \"Harbour Council\" ledger journal activity wage by day currency crow", out var request, out var error), error);
		Assert.AreEqual(new EconomicSearchSubject("Clan", 31), request.Subject);
		Assert.AreEqual(EconomicSearchGroup.Day, request.Group);
		Assert.AreEqual("wage", request.Activity);
		Assert.AreEqual(2L, request.CurrencyId);
		Assert.IsFalse(Parse("clan 31 by day before 200:Shop:1", out _, out error));
		StringAssert.Contains(error, "cursor");
		database.Context.Clans.Add(new Clan { Id = 32, Name = "Another Council", Alias = "Harbour Council", FullName = "Another Council", PayIntervalReferenceDate = "1", PayIntervalReferenceTime = "0" });
		database.Context.SaveChanges();
		Assert.IsFalse(Parse("clan \"Harbour Council\"", out _, out error));
		StringAssert.Contains(error, "More than one");
	}

	[TestMethod]
	public void Dispatcher_BlockedSearchLeavesHeartbeatFreeAndBoundsConcurrentWork()
	{
		var dispatcher = new EconomicSearchDispatcher(Mock.Of<IHeartbeatManager>());
		using var release = new ManualResetEventSlim();
		var delivered = 0;
		var gameThread = Environment.CurrentManagedThreadId;
		var workerThread = 0;
		var deliveryThread = 0;
		string? fault = null;
		try
		{
			Assert.IsNull(dispatcher.TrySubmit(42, () =>
			{
				workerThread = Environment.CurrentManagedThreadId;
				if (!release.Wait(TimeSpan.FromSeconds(10))) throw new TimeoutException();
				return new EconomyModule.SearchResult("first");
			}, _ => { delivered++; deliveryThread = Environment.CurrentManagedThreadId; }));
			Assert.IsNotNull(dispatcher.TrySubmit(42, () => throw new Exception(), _ => { }));
			Assert.IsNull(dispatcher.TrySubmit(7, () => throw new InvalidOperationException(), x => fault = x.Error));
			Assert.IsNotNull(dispatcher.TrySubmit(99, () => throw new Exception(), _ => { }));
			// A failed search can report on the game thread while the first one is still blocked.
			Assert.IsTrue(SpinWait.SpinUntil(() => { dispatcher.DeliverCompleted(); return fault is not null; }, TimeSpan.FromSeconds(5)));
			Assert.AreEqual(0, delivered);
			Assert.IsNull(dispatcher.TrySubmit(7, () => new EconomyModule.SearchResult("retry"), _ => { }));
		}
		finally
		{
			release.Set();
		}
		Assert.IsTrue(SpinWait.SpinUntil(() => { dispatcher.DeliverCompleted(); return delivered == 1; }, TimeSpan.FromSeconds(5)));
		Assert.AreNotEqual(gameThread, workerThread);
		Assert.AreEqual(gameThread, deliveryThread);
	}

	private sealed class SearchClock : TimeProvider
	{
		public long Timestamp { get; set; }
		public override long TimestampFrequency => TimeSpan.TicksPerSecond;
		public override long GetTimestamp() => Timestamp;
	}

	[TestMethod]
	public void Dispatcher_TimesOutOnceBeforeDiscordExpiresAndRetainsSlotUntilSqlStops()
	{
		var clock = new SearchClock();
		var dispatcher = new EconomicSearchDispatcher(Mock.Of<IHeartbeatManager>(), clock);
		using var release = new ManualResetEventSlim();
		string? reply = null;
		var deliveries = 0;
		Assert.IsNull(dispatcher.TrySubmit(42, () =>
		{
			if (!release.Wait(TimeSpan.FromSeconds(10))) throw new TimeoutException();
			return new EconomyModule.SearchResult("late financial information");
		}, result => { reply = result.Error; deliveries++; }));
		try
		{
			clock.Timestamp = TimeSpan.FromSeconds(31).Ticks;
			dispatcher.DeliverCompleted();
			StringAssert.Contains(reply!, "timed out");
			Assert.IsNotNull(dispatcher.TrySubmit(42, () => throw new Exception(), _ => { }));
			dispatcher.DeliverCompleted();
		}
		finally
		{
			release.Set();
		}
		Assert.IsTrue(SpinWait.SpinUntil(() =>
		{
			dispatcher.DeliverCompleted();
			return dispatcher.TrySubmit(42, () => new EconomyModule.SearchResult("retry"), _ => { }) is null;
		}, TimeSpan.FromSeconds(5)));
		Assert.AreEqual(1, deliveries);
	}

	[TestMethod]
	public void Delivery_RequiresTheOriginalControllerAndCurrentAdministratorAuthority()
	{
		var actor = new Mock<ICharacter>();
		var account = new Mock<IAccount> { DefaultValue = DefaultValue.Mock };
		var controller = new Mock<IPlayerController>();
		actor.SetupGet(x => x.CharacterController).Returns(controller.Object);
		actor.SetupGet(x => x.PermissionLevel).Returns(PermissionLevel.Admin);
		controller.SetupGet(x => x.Actor).Returns(actor.Object);
		controller.SetupGet(x => x.Account).Returns(account.Object);
		account.SetupGet(x => x.ControllingContext).Returns(controller.Object);
		account.SetupGet(x => x.AccountStatus).Returns(AccountStatus.Normal);
		account.SetupGet(x => x.Authority.Level).Returns(PermissionLevel.Admin);
		bool CanDeliver() => EconomyModule.CanDeliverSearch(actor.Object, controller.Object, account.Object);
		Assert.IsTrue(CanDeliver());
		account.SetupGet(x => x.Authority.Level).Returns(PermissionLevel.JuniorAdmin);
		Assert.IsFalse(CanDeliver());
		account.SetupGet(x => x.Authority.Level).Returns(PermissionLevel.Admin);
		account.SetupGet(x => x.ControllingContext).Returns(Mock.Of<IPlayerController>());
		Assert.IsFalse(CanDeliver());
	}

	[TestMethod]
	public void DiscordDetail_ContinuesFromLastDisplayedReceiptWhenRowsAreLong()
	{
		var request = new EconomicSearchRequest(new EconomicSearchSubject("Clan", 7), Start, Start.AddDays(30));
		var rows = Enumerable.Range(1, 50).Reverse().Select(id => new EconomicSearchReceipt(EconomicSearchLedger.Shop,
			id, Start, 1, "Sale", 3M, 1M, new string('x', 250), new string('d', 500))).ToArray();
		var detail = new EconomicSearchReport(rows, [], new EconomicSearchCursor(Start, EconomicSearchLedger.Shop, 1), false);
		var text = EconomyModule.FormatRemoteSearch(new EconomyModule.SearchResult(null, request, detail));
		Assert.IsTrue(text.Length < 12000);
		var displayed = rows.Where(row => text.Contains($"Shop:{row.Id} Sale")).ToArray();
		Assert.IsTrue(displayed.Length is > 0 and < 50);
		StringAssert.Contains(text, $"before {new EconomicSearchCursor(Start, EconomicSearchLedger.Shop, displayed.Last().Id)}.");
	}

	[TestMethod, TestCategory("Integration"), DoNotParallelize]
	public void QueuedSearch_MySqlTableLockLeavesTheRequestingThreadFree()
	{
		var settings = Environment.GetEnvironmentVariable("FUTUREMUD_ECONOMIC_SEARCH_TEST_CONNECTION");
		if (string.IsNullOrWhiteSpace(settings)) Assert.Inconclusive("Requires a disposable search acceptance database.");
		var server = new MySqlConnectionStringBuilder(settings);
		Assert.IsTrue(server.Database.StartsWith("recordsqa_search", StringComparison.Ordinal));
		using var locker = new MySqlConnection(settings);
		using var observer = new MySqlConnection(settings);
		locker.Open();
		observer.Open();
		using var tableLock = locker.CreateCommand();
		tableLock.CommandText = "LOCK TABLES EconomicActivityRecords WRITE";
		tableLock.ExecuteNonQuery();
		var previousConnection = FMDB.ConnectionString;
		var heartbeat = new Mock<IHeartbeatManager>();
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.HeartbeatManager).Returns(heartbeat.Object);
		world.SetupGet(x => x.Currencies).Returns(new All<ICurrency>());
		var received = false;
		var success = false;
		string? output = null;
		try
		{
			FMDB.ConnectionString = settings;
			Assert.IsNull(EconomyModule.SubmitRemoteEconomicSearch(world.Object, 42, "character 42 ledger journal",
				(ok, text) => { success = ok; output = text; received = true; }));
			using var waiting = observer.CreateCommand();
			waiting.CommandText = "SELECT COUNT(*) FROM information_schema.PROCESSLIST WHERE DB = DATABASE() AND ID <> CONNECTION_ID() AND STATE LIKE 'Waiting for table%lock'";
			Assert.IsTrue(SpinWait.SpinUntil(() =>
			{
				heartbeat.Raise(x => x.SecondHeartbeat += null);
				return Convert.ToInt32(waiting.ExecuteScalar()) > 0;
			}, TimeSpan.FromSeconds(8)), "The search should reach the locked table on a private connection.");
			Assert.IsFalse(received);
			// The same account cannot bypass admission by changing from Discord to its in-game character.
			var actor = new Mock<ICharacter>();
			var controller = new Mock<IPlayerController> { DefaultValue = DefaultValue.Mock };
			controller.SetupGet(x => x.Account.Id).Returns(42);
			var outputHandler = new Mock<IOutputHandler>();
			actor.SetupGet(x => x.CharacterController).Returns(controller.Object);
			actor.SetupGet(x => x.Gameworld).Returns(world.Object);
			actor.SetupGet(x => x.OutputHandler).Returns(outputHandler.Object);
			typeof(EconomyModule).GetMethod("EconomyAnalytics", BindingFlags.Static | BindingFlags.NonPublic)!
				.Invoke(null, [actor.Object, "economy search character 42"]);
			outputHandler.Verify(x => x.Send(It.Is<string>(text => text.Contains("already running")), It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
		}
		finally
		{
			tableLock.CommandText = "UNLOCK TABLES";
			tableLock.ExecuteNonQuery();
			FMDB.ConnectionString = previousConnection;
		}
		Assert.IsTrue(SpinWait.SpinUntil(() => { heartbeat.Raise(x => x.SecondHeartbeat += null); return received; }, TimeSpan.FromSeconds(8)));
		Assert.IsTrue(success, output);
		StringAssert.Contains(output!, "Character #42");
	}

	[TestMethod, TestCategory("Integration")]
	public void Search_MySqlRunsTheSameReceiptAndArchiveQueries()
	{
		var settings = Environment.GetEnvironmentVariable("FUTUREMUD_ECONOMIC_SEARCH_TEST_CONNECTION");
		if (string.IsNullOrWhiteSpace(settings)) Assert.Inconclusive("Requires a disposable search acceptance database.");
		var builder = new MySqlConnectionStringBuilder(settings) { AllowUserVariables = true, UseAffectedRows = false };
		Assert.IsTrue(builder.Database.StartsWith("recordsqa_search", StringComparison.Ordinal));
		using var connection = new MySqlConnection(builder.ConnectionString);
		connection.Open();
		using var scope = new InMemoryDatabaseTestScope(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseMySql(connection, new MySqlServerVersion(new Version(8, 0, 0))).Options);
		using var session = new FMDB();
		using var transaction = scope.Context.Database.BeginTransaction();
		scope.Context.Database.ExecuteSqlRaw("SET SESSION FOREIGN_KEY_CHECKS = 0");
		try
		{
			Exercise(scope.Context);
		}
		finally
		{
			transaction.Rollback();
			scope.Context.Database.ExecuteSqlRaw("SET SESSION FOREIGN_KEY_CHECKS = 1");
		}
	}

	private static void Exercise(FuturemudDatabaseContext db)
	{
		var service = new EconomyAnalyticsService(Mock.Of<IFuturemud>());
		var person = new EconomicSearchSubject("Character", 7);
		var clan = new EconomicSearchSubject("Clan", 7);
		var prog = new EconomicSearchSubject("FutureProg", 49);
		var range = new EconomicSearchRequest(person, Start, Start.AddMonths(1));
		for (var i = 1; i <= 51; i++)
		{
			db.Add(new EconomicActivityRecord { Id = i, SourceType = clan.Type, SourceId = clan.Id,
				DestinationType = person.Type, DestinationId = person.Id, CurrencyId = 2, Amount = 10M,
				RealDateTime = Start, ActivityType = (int)EconomicActivityType.Wage });
		}
		db.Add(new EconomicActivityRecord { Id = 80, ReferenceType = "Character", ReferenceId = 7, CurrencyId = 3,
			Amount = 20M, ActivityType = (int)EconomicActivityType.Refund, RealDateTime = Start.AddDays(1) });
		db.Add(new EconomicActivityRecord { Id = 82, SourceType = "Character", SourceId = 7, CurrencyId = 2,
			Amount = 999, RealDateTime = range.ToUtc });
		db.Add(new BankAccountTransaction { Id = 1, BankAccountId = 18, OwnerTypeAtBooking = "Character", OwnerIdAtBooking = 7,
			CurrencyIdAtBooking = 2, Amount = 8M, RealDateTime = Start, TransactionType = (int)BankTransactionType.Withdrawal,
			TransactionTime = "port time", TransactionDescription = "branch withdrawal" });
		db.Add(new BankAccountTransaction { Id = 2, BankAccountId = 18, CurrencyIdAtBooking = 2,
			Amount = 4M, RealDateTime = Start, TransactionTime = "port time", TransactionDescription = "owner unknown" });
		db.Add(new BankAccountTransaction { Id = 3, BankAccountId = 18, Amount = 3M,
			TransactionTime = "port time", TransactionDescription = "date unknown" });
		db.Add(new ShopTransactionRecord { Id = 1, ShopId = 19, ThirdPartyId = 7, CurrencyId = 2,
			PretaxValue = 12M, Tax = 2M, RealDateTime = Start, MudDateTime = "port time" });
		db.Add(new VirtualCashLedgerEntry { Id = 1, OwnerType = "Clan", OwnerId = 7, ActorId = 7,
			CounterpartyType = "Character", CounterpartyId = 7, ReferenceType = "FutureProg", ReferenceId = 49,
			CurrencyId = 2, Amount = -5M, SourceKind = "VirtualCash", DestinationKind = "Supplier",
			Reason = "supplies", RealDateTime = Start, MudDateTime = "port time" });
		db.Add(new EconomicActivityDailyAggregate { BucketUtc = Start, AttributionType = "FutureProg", AttributionId = 49,
			CurrencyId = 2, VolumeClassification = (int)EconomicVolumeClassification.Source, EventCount = 3, Amount = 18 });
		db.Add(new EconomicActivityDailyAggregate { BucketUtc = Start, AttributionType = "FutureProg", AttributionId = 49,
			CurrencyId = 2, VolumeClassification = (int)EconomicVolumeClassification.Sink, EventCount = 2, Amount = 4 });
		foreach (var category in new[] { "__total", "virtual:funding" })
			db.Add(new EconomicStatementRetentionSummary { PeriodStartUtc = Start, CategoryKey = category,
				PeriodType = (int)EconomicStatementPeriodType.Monthly, SourceType = (int)EconomicStatementSource.VirtualCash,
				OwnerType = "Clan", OwnerId = 7, CurrencyId = 2, TransactionCount = 4, Credits = 10M, Debits = 3M });
		db.SaveChanges();

		var page = service.SearchTransactions(range);
		Assert.AreEqual(50, page.Receipts.Count);
		Assert.IsNotNull(page.Next);
		Assert.IsTrue(EconomicSearchCursor.TryParse(page.Next.ToString(), out var cursor));
		Assert.AreEqual(page.Next, cursor);
		var next = service.SearchTransactions(range with { Before = cursor });
		Assert.IsNull(next.Next);
		var rows = page.Receipts.Concat(next.Receipts).ToList();
		Assert.AreEqual(55, rows.Count);
		Assert.AreEqual(55, rows.Select(x => (x.Ledger, x.Id)).Distinct().Count());
		var wallet = rows.Single(x => x.Ledger == EconomicSearchLedger.Virtual);
		StringAssert.Contains(wallet.Parties, "actor Character #7");
		StringAssert.Contains(wallet.Parties, "counterparty Character #7");
		Assert.AreEqual(5M, wallet.Amount);
		var wageSearch = service.SearchTransactions(range with { Ledger = EconomicSearchLedger.Journal, Activity = "wage", Group = EconomicSearchGroup.Day });
		Assert.AreEqual(51L, wageSearch.Totals.Single().Count);
		Assert.AreEqual(1, service.SearchTransactions(range with { Ledger = EconomicSearchLedger.Virtual, Activity = "Supplier" }).Receipts.Count);
		var paired = service.SearchTransactions(range with { With = prog });
		Assert.AreEqual(EconomicSearchLedger.Virtual, paired.Receipts.Single().Ledger);
		Assert.AreEqual(0, service.SearchTransactions(range with { Subject = new("Account", 7) }).Receipts.Count);
		Assert.AreEqual(2, service.SearchTransactions(range with { Subject = new("BankAccount", 18) }).Receipts.Count);
		var shop = service.SearchTransactions(range with { CurrencyId = 2, Minimum = 11M, Maximum = 12M });
		Assert.AreEqual((EconomicSearchLedger.Shop, 12M, 2M), (shop.Receipts.Single().Ledger, shop.Receipts[0].Amount, shop.Receipts[0].Tax));
		foreach (var group in Enum.GetValues<EconomicSearchGroup>())
		{
			var totals = service.SearchTransactions(range with { Group = group }).Totals;
			var wages = totals.Single(x => x.Ledger == EconomicSearchLedger.Journal && x.CurrencyId == 2);
			Assert.AreEqual((51L, 510M), (wages.Count, wages.Amount));
			if (group == EconomicSearchGroup.Counterparty) Assert.AreEqual("Clan #7", wages.Activity);
			Assert.AreEqual(55L, totals.Sum(x => x.Count));
			Assert.AreEqual(2M, totals.Sum(x => x.Tax));
		}
		var old = service.SearchTransactionArchives(range with { Subject = prog }).Rows.Single();
		Assert.AreEqual((5L, 18M, 4M), (old.Count, old.Inflow, old.Outflow));
		Assert.AreEqual(4L, service.SearchTransactionArchives(range with { Subject = clan }).Rows.Single().Count);
		Assert.AreEqual(0, service.SearchTransactionArchives(range with { Subject = clan, FromUtc = Start.AddDays(1) }).Rows.Count);
		Assert.AreEqual(0, service.SearchTransactionArchives(range).Rows.Count);

		// The cursor identifies a position even if maintenance removes the last receipt on page one.
		Assert.AreEqual(EconomicSearchLedger.Journal, cursor!.Ledger);
		db.Remove(db.EconomicActivityRecords.Find(cursor.Id)!);
		db.SaveChanges();
		CollectionAssert.AreEqual(next.Receipts.Select(x => (x.Ledger, x.Id)).ToList(),
			service.SearchTransactions(range with { Before = cursor }).Receipts.Select(x => (x.Ledger, x.Id)).ToList());
	}
}
