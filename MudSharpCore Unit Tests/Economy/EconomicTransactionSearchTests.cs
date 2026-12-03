#nullable enable

using System;
using System.Linq;
using System.Reflection;
using MudSharp.Commands.Modules;
using MudSharp.Character;
using MudSharp.TimeAndDate;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Analytics;
using MudSharp.Framework;
using MudSharp.Models;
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
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
		var analytics = new Mock<IEconomyAnalyticsService>();
		analytics.Setup(x => x.SearchTransactions(It.IsAny<EconomicSearchRequest>())).Returns(new EconomicSearchReport([], [], null, false));
		actor.SetupGet(x => x.Gameworld.EconomyAnalytics).Returns(analytics.Object);
		var command = typeof(EconomyModule).GetMethod("EconomyAnalytics", BindingFlags.Static | BindingFlags.NonPublic)!;
		void Run(string input) => command.Invoke(null, new object[] { actor.Object, input });
		Run("economy search clan \"Harbour Council\" ledger journal activity wage by day");
		analytics.Verify(x => x.SearchTransactions(It.Is<EconomicSearchRequest>(r =>
			r.Subject.Id == 31 && r.Subject.Type == "Clan" && r.Group == EconomicSearchGroup.Day && r.Activity == "wage")), Times.Once);
		Run("economy search clan 31 by day before 200:Shop:1");
		database.Context.Clans.Add(new Clan { Id = 32, Name = "Another Council", Alias = "Harbour Council", FullName = "Another Council", PayIntervalReferenceDate = "1", PayIntervalReferenceTime = "0" });
		database.Context.SaveChanges();
		Run("economy search clan \"Harbour Council\"");
		analytics.Verify(x => x.SearchTransactions(It.IsAny<EconomicSearchRequest>()), Times.Once);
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
