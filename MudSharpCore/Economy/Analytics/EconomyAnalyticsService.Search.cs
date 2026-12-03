#nullable enable

using System.Data;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Framework;
using MySqlConnector;

namespace MudSharp.Economy.Analytics;

public sealed partial class EconomyAnalyticsService
{
	private const int SearchPageSize = 50;
	private const int SearchGroupLimit = 200;
	private static readonly TimeSpan IsolatedSearchCommandTimeout = TimeSpan.FromSeconds(5);

	private sealed class SearchRow
	{
		public long Id { get; init; }
		public DateTime Time { get; init; }
		public long? Currency { get; init; }
		public decimal Amount { get; init; }
		public decimal Tax { get; init; }
		public int Code { get; init; }
		public string? FromKind { get; init; }
		public string? ToKind { get; init; }
		public string? FirstType { get; init; }
		public long? FirstId { get; init; }
		public string? SecondType { get; init; }
		public long? SecondId { get; init; }
		public string? ReferenceType { get; init; }
		public long? ReferenceId { get; init; }
		public long? ActorId { get; init; }
		public long? BankId { get; init; }
		public long? ZoneId { get; init; }
		public long? PeriodId { get; init; }
		public string? Description { get; init; }
		public string? ReferenceText { get; init; }
	}

	public EconomicSearchReport SearchTransactions(EconomicSearchRequest request)
	{
		using var scope = new FMDB();
		return SearchTransactions(FMDB.Context, request);
	}

	internal static T RunIsolatedSearch<T>(Func<FuturemudDatabaseContext, T> work)
	{
		ArgumentNullException.ThrowIfNull(work);
		var connection = new MySqlConnectionStringBuilder(FMDB.ConnectionString)
		{
			ConnectionTimeout = 3,
			DefaultCommandTimeout = 5
		};
		var optionsBuilder = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseLazyLoadingProxies()
			.UseMySql(connection.ConnectionString, DetectSearchServerVersion(connection.ConnectionString));
		if (FMDB.ConnectionValidator is { } validate)
			optionsBuilder.AddInterceptors(new FMDB.ValidatedConnectionInterceptor((boundary, dbConnection) =>
				validate($"economic-search-{boundary}", dbConnection)));
		var options = optionsBuilder.Options;
		using var db = new FuturemudDatabaseContext(options) { ConnectionString = connection.ConnectionString };
		db.Database.SetCommandTimeout(IsolatedSearchCommandTimeout);
		FMDB.ConnectionValidator?.Invoke("economic-search-context", db.Database.GetDbConnection());
		return work(db);
	}

	private static ServerVersion DetectSearchServerVersion(string connectionString)
	{
		using var connection = new MySqlConnection(connectionString);
		FMDB.ConnectionValidator?.Invoke("economic-search-before-autodetect", connection);
		connection.Open();
		FMDB.ConnectionValidator?.Invoke("economic-search-autodetect-opened", connection);
		return ServerVersion.AutoDetect(connection);
	}

	internal static EconomicSearchReport SearchTransactions(FuturemudDatabaseContext db, EconomicSearchRequest request)
	{
		ValidateSearch(request, false);
		using var snapshot = db.Database.IsRelational() && db.Database.CurrentTransaction is null
			? db.Database.BeginTransaction(IsolationLevel.RepeatableRead) : null;
		var details = new List<EconomicSearchReceipt>();
		var totals = new List<EconomicSearchTotal>();
		foreach (var ledger in Enum.GetValues<EconomicSearchLedger>())
		{
			if (request.Ledger.HasValue && request.Ledger != ledger) continue;
			var query = ledger switch
			{
				EconomicSearchLedger.Journal => JournalSearch(db, request),
				EconomicSearchLedger.Shop => ShopSearch(db, request),
				EconomicSearchLedger.Bank => BankSearch(db, request),
				EconomicSearchLedger.Virtual => VirtualSearch(db, request),
				_ => throw new ArgumentOutOfRangeException(nameof(ledger))
			};
			if (request.CurrencyId is { } currency) query = query.Where(x => x.Currency == currency);
			if (request.Activity is { } activity)
			{
				if (ledger == EconomicSearchLedger.Virtual)
					query = query.Where(x => x.FromKind == activity || x.ToKind == activity);
				else
				{
					var code = EconomicSearchActivity.Code(ledger, activity)!.Value;
					query = query.Where(x => x.Code == code);
				}
			}
			if (request.Minimum is { } minimum) query = query.Where(x => x.Amount >= minimum);
			if (request.Maximum is { } maximum) query = query.Where(x => x.Amount <= maximum);
			if (request.Group is { } group)
			{
				totals.AddRange(GroupSearch(query, ledger, group, request.Subject));
				continue;
			}

			if (request.Before is { } cursor)
			{
				var includeTies = ledger < cursor.Ledger;
				var sameLedger = ledger == cursor.Ledger;
				query = query.Where(x => x.Time < cursor.TimeUtc || (x.Time == cursor.TimeUtc &&
					(includeTies || (sameLedger && x.Id < cursor.Id))));
			}
			var page = query.OrderByDescending(x => x.Time).ThenByDescending(x => x.Id).Take(SearchPageSize + 1).ToList();
			details.AddRange(page.Select(x => DescribeSearchRow(ledger, x)));
		}

		snapshot?.Commit();
		var ordered = details.OrderByDescending(x => x.TimeUtc).ThenByDescending(x => x.Ledger).ThenByDescending(x => x.Id)
			.Take(SearchPageSize).ToList();
		var next = details.Count > SearchPageSize
			? new EconomicSearchCursor(ordered[^1].TimeUtc, ordered[^1].Ledger, ordered[^1].Id) : null;
		var groups = totals.OrderByDescending(x => x.BucketUtc).ThenBy(x => x.Ledger).ThenBy(x => x.CurrencyId)
			.ThenByDescending(x => request.Group == EconomicSearchGroup.Counterparty ? x.Amount : 0M)
			.ThenBy(x => x.Activity, StringComparer.Ordinal).Take(SearchGroupLimit).ToList();
		return new EconomicSearchReport(ordered, groups, next, totals.Count > SearchGroupLimit);
	}

	private static IEnumerable<EconomicSearchSubject> SearchSubjects(EconomicSearchRequest request)
	{
		yield return request.Subject;
		if (request.With is { } other) yield return other;
	}

	private static void ValidateSearch(EconomicSearchRequest request, bool archived)
	{
		static bool ValidSubject(EconomicSearchSubject subject) =>
			subject.Id > 0 && !string.IsNullOrWhiteSpace(subject.Type) && subject.Type.Length <= 100;
		if (!ValidSubject(request.Subject) || request.With is { } other && !ValidSubject(other) ||
		    request.Group is { } group && !Enum.IsDefined(group) || request.Ledger is { } ledger && !Enum.IsDefined(ledger) ||
		    request.FromUtc >= request.ToUtc || (request.ToUtc - request.FromUtc).TotalDays > (archived ? 7320 : 366) ||
		    request.CurrencyId is <= 0 || request.Minimum is < 0M || request.Maximum is < 0M || request.Minimum > request.Maximum ||
		    request.Before is not null && request.Group is not null ||
		    request.Activity is { } activity && (request.Ledger is null || !EconomicSearchActivity.IsValid(request.Ledger.Value, activity)) ||
		    archived && (request.With is not null || request.Minimum is not null || request.Maximum is not null ||
		                 request.Group is not null || request.Before is not null || request.Activity is not null))
			throw new ArgumentException("Invalid economic search filters.", nameof(request));
	}

	private static IQueryable<SearchRow> JournalSearch(FuturemudDatabaseContext db, EconomicSearchRequest request)
	{
		var rows = db.EconomicActivityRecords.AsNoTracking()
			.Where(x => x.RealDateTime >= request.FromUtc && x.RealDateTime < request.ToUtc);
		foreach (var subject in SearchSubjects(request))
		{
			var id = subject.Id;
			var type = subject.Type;
			rows = rows.Where(x => (x.SourceType == type && x.SourceId == id) ||
			                       (x.DestinationType == type && x.DestinationId == id) ||
			                       (x.ReferenceType == type && x.ReferenceId == id) ||
			                       (type == "EconomicZone" && x.EconomicZoneId == id) ||
			                       (type == "FinancialPeriod" && x.FinancialPeriodId == id));
		}
		return rows.Select(x => new SearchRow
		{
			Id = x.Id, Time = x.RealDateTime, Currency = x.CurrencyId, Amount = Math.Abs(x.Amount),
			Tax = 0M, Code = x.ActivityType, FromKind = null, ToKind = null,
			FirstType = x.SourceType, FirstId = x.SourceId, SecondType = x.DestinationType, SecondId = x.DestinationId,
			ReferenceType = x.ReferenceType, ReferenceId = x.ReferenceId, ZoneId = x.EconomicZoneId,
			PeriodId = x.FinancialPeriodId, Description = x.ReferenceText
		});
	}

	private static IQueryable<SearchRow> BankSearch(FuturemudDatabaseContext db, EconomicSearchRequest request)
	{
		var rows = db.BankAccountTransactions.AsNoTracking()
			.Where(x => x.RealDateTime >= request.FromUtc && x.RealDateTime < request.ToUtc);
		foreach (var subject in SearchSubjects(request))
		{
			var id = subject.Id;
			var type = subject.Type;
			rows = rows.Where(x => (type == "BankAccount" && x.BankAccountId == id) ||
			                       (x.OwnerTypeAtBooking == type && x.OwnerIdAtBooking == id));
		}
		return rows.Select(x => new SearchRow
		{
			Id = x.Id, Time = x.RealDateTime!.Value, Currency = x.CurrencyIdAtBooking, Amount = Math.Abs(x.Amount),
			Tax = 0M, Code = x.TransactionType, FromKind = null, ToKind = null,
			BankId = x.BankAccountId, FirstType = x.OwnerTypeAtBooking, FirstId = x.OwnerIdAtBooking,
			Description = x.TransactionDescription
		});
	}

	private static IQueryable<SearchRow> ShopSearch(FuturemudDatabaseContext db, EconomicSearchRequest request)
	{
		var rows = db.ShopTransactionRecords.AsNoTracking()
			.Where(x => x.RealDateTime >= request.FromUtc && x.RealDateTime < request.ToUtc);
		foreach (var subject in SearchSubjects(request))
		{
			rows = subject.Type switch
			{
				"Shop" => rows.Where(x => x.ShopId == subject.Id),
				"Character" => rows.Where(x => x.ThirdPartyId == subject.Id),
				"Merchandise" => rows.Where(x => x.MerchandiseId == subject.Id),
				_ => rows.Where(x => false)
			};
		}
		return rows.Select(x => new SearchRow
		{
			Id = x.Id, Time = x.RealDateTime, Currency = x.CurrencyId, Amount = Math.Abs(x.PretaxValue),
			Code = x.TransactionType, Tax = x.Tax, FromKind = null, ToKind = null,
			FirstType = "Shop", FirstId = x.ShopId, SecondType = "Character", SecondId = x.ThirdPartyId,
			ReferenceType = "Merchandise", ReferenceId = x.MerchandiseId
		});
	}

	private static IQueryable<SearchRow> VirtualSearch(FuturemudDatabaseContext db, EconomicSearchRequest request)
	{
		var rows = db.VirtualCashLedgerEntries.AsNoTracking()
			.Where(x => x.RealDateTime >= request.FromUtc && x.RealDateTime < request.ToUtc);
		foreach (var subject in SearchSubjects(request))
		{
			var id = subject.Id;
			var type = subject.Type;
			rows = rows.Where(x => (x.OwnerType == type && x.OwnerId == id) || (type == "Character" && x.ActorId == id) ||
			                       (x.CounterpartyType == type && x.CounterpartyId == id) ||
			                       (x.ReferenceType == type && x.ReferenceId == id) ||
			                       (type == "BankAccount" && x.LinkedBankAccountId == id));
		}
		return rows.Select(x => new SearchRow
		{
			Id = x.Id, Time = x.RealDateTime, Currency = x.CurrencyId, Amount = Math.Abs(x.Amount),
			Tax = 0M, Code = x.Amount < 0 ? -1 : 1, FromKind = x.SourceKind, ToKind = x.DestinationKind,
			FirstType = x.OwnerType, FirstId = x.OwnerId, SecondType = x.CounterpartyType, SecondId = x.CounterpartyId,
			ActorId = x.ActorId, BankId = x.LinkedBankAccountId, ReferenceType = x.ReferenceType,
			ReferenceId = x.ReferenceId, Description = x.Reason, ReferenceText = x.Reference
		});
	}

	private static IEnumerable<EconomicSearchTotal> GroupSearch(IQueryable<SearchRow> rows, EconomicSearchLedger ledger,
		EconomicSearchGroup group, EconomicSearchSubject subject)
	{
		var byDay = group == EconomicSearchGroup.Day;
		var byDate = byDay || group == EconomicSearchGroup.Month;
		var byType = group == EconomicSearchGroup.Activity;
		var byParty = group == EconomicSearchGroup.Counterparty && ledger != EconomicSearchLedger.Bank;
		var groups = rows.GroupBy(x => new
			{
				x.Currency, Year = byDate ? x.Time.Year : 0, Month = byDate ? x.Time.Month : 0, Day = byDay ? x.Time.Day : 1,
				Code = byType ? x.Code : 0, From = byType ? x.FromKind : null, To = byType ? x.ToKind : null,
				PartyId = !byParty ? null :
					x.FirstType == subject.Type && x.FirstId == subject.Id ? x.SecondId :
					x.SecondType == subject.Type && x.SecondId == subject.Id ? x.FirstId : null,
				PartyType = !byParty ? null :
					x.FirstType == subject.Type && x.FirstId == subject.Id && x.SecondId.HasValue ? x.SecondType :
					x.SecondType == subject.Type && x.SecondId == subject.Id && x.FirstId.HasValue ? x.FirstType : null
			})
			.OrderByDescending(g => g.Key.Year).ThenByDescending(g => g.Key.Month).ThenByDescending(g => g.Key.Day)
			.ThenBy(g => g.Key.Currency).ThenByDescending(g => byParty ? g.Sum(x => x.Amount) : 0M)
			.ThenBy(g => g.Key.PartyType).ThenBy(g => g.Key.PartyId).ThenBy(g => g.Key.Code).ThenBy(g => g.Key.From).ThenBy(g => g.Key.To)
			.Select(g => new { g.Key, Count = g.LongCount(), Amount = g.Sum(x => x.Amount), Tax = g.Sum(x => x.Tax) })
			.Take(SearchGroupLimit + 1).ToList();
		return groups.Select(g => new EconomicSearchTotal(ledger, g.Key.Currency,
			byType ? SearchActivity(ledger, g.Key.Code, g.Key.From, g.Key.To) :
			group == EconomicSearchGroup.Counterparty ? (g.Key.PartyId is { } id ? $"{g.Key.PartyType} #{id}" : "Unrecorded") : string.Empty,
			byDate ? new DateTime(g.Key.Year, g.Key.Month, g.Key.Day, 0, 0, 0, DateTimeKind.Utc) : null,
			g.Count, g.Amount, g.Tax));
	}

	private static string SearchActivity(EconomicSearchLedger ledger, int code, string? from, string? to) => ledger switch
	{
		EconomicSearchLedger.Journal => ((EconomicActivityType)code).DescribeEnum(),
		EconomicSearchLedger.Bank => ((BankTransactionType)code).DescribeEnum(),
		EconomicSearchLedger.Shop => ((ShopTransactionType)code).DescribeEnum(),
		_ => $"{(code < 0 ? "Debit" : "Credit")} {from} → {to}"
	};

	private static EconomicSearchReceipt DescribeSearchRow(EconomicSearchLedger ledger, SearchRow row)
	{
		var parties = new List<string>();
		void Add(string role, string? type, long? id)
		{
			if (id.HasValue) parties.Add($"{role} {type} #{id.Value}");
		}
		Add(ledger == EconomicSearchLedger.Journal ? "source" : "owner", row.FirstType, row.FirstId);
		Add(ledger == EconomicSearchLedger.Journal ? "destination" : "counterparty", row.SecondType, row.SecondId);
		Add("actor", "Character", row.ActorId);
		Add("account", "BankAccount", row.BankId);
		Add("reference", row.ReferenceType, row.ReferenceId);
		Add("zone", "EconomicZone", row.ZoneId);
		Add("period", "FinancialPeriod", row.PeriodId);
		return new EconomicSearchReceipt(ledger, row.Id, DateTime.SpecifyKind(row.Time, DateTimeKind.Utc), row.Currency,
			SearchActivity(ledger, row.Code, row.FromKind, row.ToKind), row.Amount, row.Tax, string.Join(", ", parties),
			string.Join(" / ", new[] { row.Description, row.ReferenceText }.Where(x => !string.IsNullOrWhiteSpace(x))));
	}
}
