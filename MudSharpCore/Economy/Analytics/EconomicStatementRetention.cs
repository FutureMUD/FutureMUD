using CultureInfo = System.Globalization.CultureInfo;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Framework;
using MudSharp.Models;

namespace MudSharp.Economy.Analytics;

public enum EconomicStatementSource
{
	Bank = 0,
	Shop = 1,
	VirtualCash = 2
}

public enum EconomicStatementPeriodType
{
	Daily = 1,
	Monthly = 2,
	UndatedLegacy = 3
}

public sealed class EconomicStatementRetentionBatchResult
{
	public bool WorkPerformed { get; internal set; }
	public IReadOnlyCollection<long> BankAccountIds { get; init; } = Array.Empty<long>();
	public IReadOnlyCollection<long> BankTransactionIds { get; init; } = Array.Empty<long>();
	public IReadOnlyCollection<long> ShopIds { get; init; } = Array.Empty<long>();
	public IReadOnlyCollection<long> ShopTransactionIds { get; init; } = Array.Empty<long>();
	public IReadOnlyCollection<(string OwnerType, long OwnerId)> VirtualCashOwners { get; init; } =
		Array.Empty<(string OwnerType, long OwnerId)>();
	public IReadOnlyCollection<long> VirtualCashEntryIds { get; init; } = Array.Empty<long>();

	public void ApplyTo(IFuturemud world)
	{
		VirtualCashLedger.ApplyStatementRetention(VirtualCashEntryIds);
		foreach (var id in BankAccountIds)
		{
			if (world.BankAccounts.Get(id) is Banking.BankAccount account)
			{
				account.ApplyStatementRetention(BankTransactionIds);
			}
		}

		foreach (var id in ShopIds)
		{
			if (world.Shops.Get(id) is Shops.Shop shop)
			{
				shop.ApplyStatementRetention(ShopTransactionIds);
			}
		}
	}
}

/// <summary>
/// Compacts aged detail into bounded daily/monthly statement rows. The caller owns
/// the transaction and must call ApplyTo only after it commits.
/// </summary>
public static class EconomicStatementRetention
{
	private const string LegacyBankAdoptionSetting = "EconomyRetentionBankLegacyAdoptionUtc";
	private const string TotalCategory = "__total";

	private sealed record DetailRow(
		long RowId,
		string OwnerType,
		long OwnerId,
		long CurrencyId,
		DateTime PeriodStartUtc,
		string Category,
		decimal Amount,
		decimal BalanceAfter,
		decimal Tax);

	public static decimal BankTransactionFlow(BankTransactionType type, decimal amount)
	{
		var magnitude = Math.Abs(amount);
		return type switch
		{
			BankTransactionType.Withdrawal or BankTransactionType.Transfer or BankTransactionType.InterBankTransfer or
			BankTransactionType.CurrencyConversion or BankTransactionType.InterestCharge or BankTransactionType.ServiceFee or
			BankTransactionType.OverdraftFee or BankTransactionType.LoanRepayment or BankTransactionType.OverdueFee or
			BankTransactionType.WithdrawalFromTransaction or BankTransactionType.WithdrawalFromTransfer => -magnitude,
			BankTransactionType.Deposit or BankTransactionType.DepositFromTransfer or BankTransactionType.InterestEarned or
			BankTransactionType.AccountCredit or BankTransactionType.DepositFromTransaction => magnitude,
			_ => 0M
		};
	}

	private sealed record SummaryKey(int Source, string OwnerType, long OwnerId, long CurrencyId,
		int PeriodType, DateTime PeriodStartUtc, string Category);

	public static EconomicStatementRetentionBatchResult RunBatch(
		FuturemudDatabaseContext db,
		EconomyRetentionPolicy policy,
		DateTime nowUtc,
		int batchSize,
		int sourceIndex)
	{
		ArgumentNullException.ThrowIfNull(db);
		ArgumentNullException.ThrowIfNull(policy);
		if (batchSize <= 0)
		{
			throw new ArgumentOutOfRangeException(nameof(batchSize));
		}

		if (sourceIndex is < 0 or > 2)
		{
			throw new ArgumentOutOfRangeException(nameof(sourceIndex));
		}

		nowUtc = DateTime.SpecifyKind(nowUtc, DateTimeKind.Utc);
		var detail = sourceIndex switch
		{
			0 => RunBankBatch(db, policy, nowUtc, batchSize),
			1 => RunShopBatch(db, policy, nowUtc, batchSize),
			2 => RunVirtualCashBatch(db, policy, nowUtc, batchSize),
			_ => throw new ArgumentOutOfRangeException(nameof(sourceIndex))
		};
		// Advance every tier even while a busy shop or bank has a detail backlog.
		detail.WorkPerformed |= RollupOrPrune(db, (EconomicStatementSource)sourceIndex, policy, nowUtc, batchSize);
		return detail;
	}

	public static List<EconomicStatementRetentionSummary> LoadSummaries(
		FuturemudDatabaseContext db,
		EconomicStatementSource source,
		string ownerType,
		long ownerId,
		long? currencyId,
		DateTime? periodStartUtc = null,
		DateTime? periodEndUtc = null,
		bool includeCategories = false)
	{
		var query = db.Set<EconomicStatementRetentionSummary>().AsNoTracking()
			.Where(x => x.SourceType == (int)source && x.OwnerType == ownerType && x.OwnerId == ownerId);
		if (currencyId.HasValue)
		{
			query = query.Where(x => x.CurrencyId == currencyId.Value);
		}
		if (periodStartUtc.HasValue)
		{
			query = query.Where(x => x.PeriodStartUtc >= periodStartUtc.Value);
		}

		if (periodEndUtc.HasValue)
		{
			query = query.Where(x => x.PeriodStartUtc < periodEndUtc.Value);
		}

		if (!includeCategories)
		{
			query = query.Where(x => x.CategoryKey == TotalCategory);
		}

		return query.OrderByDescending(x => x.PeriodStartUtc)
			.ThenByDescending(x => x.Id)
			.Take(5001)
			.ToList();
	}

	private static IQueryable<DateTime> LegacyBankPeriods(FuturemudDatabaseContext db) =>
		db.Set<EconomicStatementRetentionSummary>()
			.Where(x => x.SourceType == (int)EconomicStatementSource.Bank &&
			            x.PeriodType == (int)EconomicStatementPeriodType.UndatedLegacy)
			.Select(x => x.PeriodStartUtc);

	// The adoption marker is the eligibility clock. Its round-trip timestamp can have
	// seven fractional digits, while the original MySQL DATETIME key stores none.
	// Resume the actual key from an interrupted legacy run, including servers which
	// rounded up on insert. Never guess between two partially populated buckets.
	internal static DateTime LegacyBankPeriod(FuturemudDatabaseContext db, DateTime adoptionUtc)
	{
		var second = adoptionUtc.AddTicks(-(adoptionUtc.Ticks % TimeSpan.TicksPerSecond));
		var periods = LegacyBankPeriods(db).Distinct().Take(2).ToArray();
		if (periods.Length == 0) return second;
		if (periods.Length == 1 && (periods[0] == second ||
		    adoptionUtc - second >= TimeSpan.FromMilliseconds(500) && periods[0] - second == TimeSpan.FromSeconds(1)))
		{
			return DateTime.SpecifyKind(periods[0], DateTimeKind.Utc);
		}

		throw new InvalidOperationException(
			"Existing undated bank statement periods disagree with the adoption time. Review the legacy summaries before continuing.");
	}

	private static EconomicStatementRetentionBatchResult RunBankBatch(
		FuturemudDatabaseContext db, EconomyRetentionPolicy policy, DateTime nowUtc, int batchSize)
	{
		var adoptionSetting = db.StaticConfigurations.SingleOrDefault(x => x.SettingName == LegacyBankAdoptionSetting);
		if (adoptionSetting is null)
		{
			if (LegacyBankPeriods(db).Any())
			{
				throw new InvalidOperationException(
					$"Undated bank summaries already exist. Restore the original {LegacyBankAdoptionSetting} before continuing.");
			}

			adoptionSetting = new StaticConfiguration
			{
				SettingName = LegacyBankAdoptionSetting,
				Definition = nowUtc.ToString("O", CultureInfo.InvariantCulture)
			};
			db.StaticConfigurations.Add(adoptionSetting);
			return new EconomicStatementRetentionBatchResult { WorkPerformed = true };
		}

		// The engine always writes a round-trip UTC instant. A date alone could
		// grant eligibility early. Surface a failed queue instead of reporting it caught up.
		if (!DateTime.TryParseExact(adoptionSetting.Definition, "O", CultureInfo.InvariantCulture,
			    System.Globalization.DateTimeStyles.RoundtripKind, out var adoptionUtc) || adoptionUtc.Kind != DateTimeKind.Utc)
		{
			throw new InvalidOperationException(
				$"Invalid {LegacyBankAdoptionSetting}. Restore the original UTC timestamp before continuing.");
		}

		if (nowUtc - adoptionUtc >= TimeSpan.FromDays(policy.DetailDays))
		{
			var legacyRows = db.BankAccountTransactions
				.Where(x => x.RealDateTime == null)
				.OrderBy(x => x.Id)
				.Take(batchSize)
				.ToList();
			if (legacyRows.Count > 0)
			{
				var period = LegacyBankPeriod(db, adoptionUtc);
				var inputs = legacyRows.Select(row => new DetailRow(
					row.Id,
					"BankAccount",
					row.BankAccountId,
					row.CurrencyIdAtBooking ?? 0L,
					period,
					$"bank:type:{row.TransactionType}",
					BankTransactionFlow((BankTransactionType)row.TransactionType, row.Amount),
					row.AccountBalanceAfter,
					0M)).ToList();
				UpsertDetailSummaries(db, EconomicStatementSource.Bank, EconomicStatementPeriodType.UndatedLegacy, inputs);
				db.BankAccountTransactions.RemoveRange(legacyRows);
				db.SaveChanges();
				return new EconomicStatementRetentionBatchResult
				{
					WorkPerformed = true,
					BankAccountIds = legacyRows.Select(x => x.BankAccountId).Distinct().ToList(),
					BankTransactionIds = legacyRows.Select(x => x.Id).ToList()
				};
			}
		}

		var oldTransactions = db.BankAccountTransactions
			.Where(x => x.RealDateTime < policy.DetailCutoff(nowUtc))
			.OrderBy(x => x.RealDateTime)
			.ThenBy(x => x.Id)
			.Take(batchSize)
			.ToList();
		if (oldTransactions.Count > 0)
		{
			var inputs = oldTransactions.Select(row => new DetailRow(
				row.Id,
				"BankAccount",
				row.BankAccountId,
				row.CurrencyIdAtBooking ?? 0L,
				DayStartUtc(row.RealDateTime!.Value),
				$"bank:type:{row.TransactionType}",
				BankTransactionFlow((BankTransactionType)row.TransactionType, row.Amount),
				row.AccountBalanceAfter,
				0M)).ToList();
			UpsertDetailSummaries(db, EconomicStatementSource.Bank, EconomicStatementPeriodType.Daily, inputs);
			db.BankAccountTransactions.RemoveRange(oldTransactions);
			db.SaveChanges();
			return new EconomicStatementRetentionBatchResult
			{
				WorkPerformed = true,
				BankAccountIds = oldTransactions.Select(x => x.BankAccountId).Distinct().ToList(),
				BankTransactionIds = oldTransactions.Select(x => x.Id).ToList()
			};
		}

		return new EconomicStatementRetentionBatchResult();
	}

	private static EconomicStatementRetentionBatchResult RunShopBatch(
		FuturemudDatabaseContext db, EconomyRetentionPolicy policy, DateTime nowUtc, int batchSize)
	{
		var oldTransactions = db.ShopTransactionRecords
			.Where(x => x.RealDateTime < policy.DetailCutoff(nowUtc) &&
			            (x.Shop.EconomicZone.CurrentFinancialPeriod == null ||
			             x.RealDateTime < x.Shop.EconomicZone.CurrentFinancialPeriod.PeriodStart))
			.OrderBy(x => x.RealDateTime)
			.ThenBy(x => x.Id)
			.Take(batchSize)
			.ToList();
		if (oldTransactions.Count > 0)
		{
			var inputs = oldTransactions.Select(row => new DetailRow(
				row.Id,
				"Shop",
				row.ShopId,
				row.CurrencyId,
				DayStartUtc(row.RealDateTime),
				$"shop:type:{row.TransactionType}",
				ShopTransactionFlow((ShopTransactionType)row.TransactionType, row.PretaxValue),
				0M,
				row.Tax)).ToList();
			UpsertDetailSummaries(db, EconomicStatementSource.Shop, EconomicStatementPeriodType.Daily, inputs);
			db.ShopTransactionRecords.RemoveRange(oldTransactions);
			db.SaveChanges();
			return new EconomicStatementRetentionBatchResult
			{
				WorkPerformed = true,
				ShopIds = oldTransactions.Select(x => x.ShopId).Distinct().ToList(),
				ShopTransactionIds = oldTransactions.Select(x => x.Id).ToList()
			};
		}

		return new EconomicStatementRetentionBatchResult();
	}

	private static EconomicStatementRetentionBatchResult RunVirtualCashBatch(
		FuturemudDatabaseContext db, EconomyRetentionPolicy policy, DateTime nowUtc, int batchSize)
	{
		// An interrupted donation relies on the exact debit as a duplicate-payment guard.
		// The daily summary no longer has that request identity.
		IQueryable<VirtualCashLedgerEntry> eligibleEntries = db.VirtualCashLedgerEntries
			.Where(x => x.RealDateTime < policy.DetailCutoff(nowUtc))
			.Where(x => !(x.OwnerType == "Hospital" && x.DestinationKind == "BloodDonor" &&
				x.ReferenceType == "HospitalServiceRequest" && x.Amount < 0M &&
				db.HospitalServiceRequests.Any(request => request.Id == x.ReferenceId &&
					request.HospitalId == x.OwnerId && request.CompletedAtUtc == null)));
		foreach (var window in policy.OpenWindows.Where(x => x.PeriodStartUtc.HasValue))
		{
			eligibleEntries = ExcludeOpenWindowEntries(db, eligibleEntries, window.ZoneId,
				DateTime.SpecifyKind(window.PeriodStartUtc!.Value, DateTimeKind.Utc));
		}

		var oldEntries = eligibleEntries
			.OrderBy(x => x.RealDateTime)
			.ThenBy(x => x.Id)
			.Take(batchSize)
			.ToList();
		if (oldEntries.Count > 0)
		{
			var inputs = oldEntries.Select(row => new DetailRow(
				row.Id,
				row.OwnerType,
				row.OwnerId,
				row.CurrencyId,
				DayStartUtc(row.RealDateTime),
				$"virtual:{CategoryPart(row.SourceKind)}>{CategoryPart(row.DestinationKind)}",
				row.Amount,
				row.BalanceAfter,
				0M)).ToList();
			UpsertDetailSummaries(db, EconomicStatementSource.VirtualCash, EconomicStatementPeriodType.Daily, inputs);
			db.VirtualCashLedgerEntries.RemoveRange(oldEntries);
			db.SaveChanges();
			return new EconomicStatementRetentionBatchResult
			{
				WorkPerformed = true,
				VirtualCashOwners = oldEntries.Select(x => (x.OwnerType, x.OwnerId)).Distinct().ToList(),
				VirtualCashEntryIds = oldEntries.Select(x => x.Id).ToList()
			};
		}

		return new EconomicStatementRetentionBatchResult();
	}

	private static IQueryable<VirtualCashLedgerEntry> ExcludeOpenWindowEntries(
		FuturemudDatabaseContext db,
		IQueryable<VirtualCashLedgerEntry> query,
		long zoneId,
		DateTime periodStartUtc)
	{
		var propertyIds = db.Properties.AsNoTracking()
			.Where(x => x.EconomicZoneId == zoneId)
			.Select(x => x.Id);
		var auctionHouseIds = db.AuctionHouses.AsNoTracking()
			.Where(x => x.EconomicZoneId == zoneId)
			.Select(x => x.Id);
		var hospitalIds = db.Hospitals.AsNoTracking()
			.Where(x => x.EconomicZoneId == zoneId)
			.Select(x => x.Id);
		var stableIds = db.Stables.AsNoTracking()
			.Where(x => x.EconomicZoneId == zoneId)
			.Select(x => x.Id);
		var estateIds = db.Estates.AsNoTracking()
			.Where(x => x.EconomicZoneId == zoneId)
			.Select(x => x.Id);

		return query.Where(entry => entry.RealDateTime < periodStartUtc ||
		                            !((entry.OwnerType == "EconomicZone" && entry.OwnerId == zoneId) ||
		                              (entry.OwnerType == "Property" && propertyIds.Contains(entry.OwnerId)) ||
		                              (entry.OwnerType == "AuctionHouse" && auctionHouseIds.Contains(entry.OwnerId)) ||
		                              (entry.OwnerType == "Hospital" && hospitalIds.Contains(entry.OwnerId)) ||
		                              (entry.OwnerType == "Stable" && stableIds.Contains(entry.OwnerId)) ||
		                              (entry.OwnerType == "Estate" && estateIds.Contains(entry.OwnerId))));
	}

	private static void UpsertDetailSummaries(
		FuturemudDatabaseContext db,
		EconomicStatementSource source,
		EconomicStatementPeriodType periodType,
		IReadOnlyCollection<DetailRow> rows)
	{
		var summaries = new List<EconomicStatementRetentionSummary>();
		foreach (var owner in rows.GroupBy(x => (x.OwnerType, x.OwnerId, x.CurrencyId, x.PeriodStartUtc)))
		{
			void Add(string category, IEnumerable<DetailRow> entries)
			{
				var first = entries.MinBy(x => x.RowId)!;
				var last = entries.MaxBy(x => x.RowId)!;
				summaries.Add(new EconomicStatementRetentionSummary
				{
					SourceType = (int)source, PeriodType = (int)periodType, CategoryKey = category,
					OwnerType = first.OwnerType, OwnerId = first.OwnerId, CurrencyId = first.CurrencyId,
					PeriodStartUtc = first.PeriodStartUtc, TransactionCount = entries.LongCount(),
					OpeningEventId = first.RowId, ClosingEventId = last.RowId,
					OpeningBalance = category == TotalCategory ? first.BalanceAfter - first.Amount : 0M,
					ClosingBalance = category == TotalCategory ? last.BalanceAfter : 0M,
					Credits = entries.Sum(x => Math.Max(0M, x.Amount)),
					Debits = entries.Sum(x => Math.Max(0M, -x.Amount)), Tax = entries.Sum(x => x.Tax)
				});
			}

			Add(TotalCategory, owner);
			foreach (var category in owner.GroupBy(x => x.Category)) Add(category.Key, category);
		}

		MergeSummaries(db, summaries);
	}

	private static void MergeSummaries(FuturemudDatabaseContext db, IEnumerable<EconomicStatementRetentionSummary> summaries)
	{
		var table = db.Set<EconomicStatementRetentionSummary>();
		static SummaryKey Key(EconomicStatementRetentionSummary row) => new(row.SourceType, row.OwnerType, row.OwnerId,
			row.CurrencyId, row.PeriodType, row.PeriodStartUtc, row.CategoryKey);
		var batch = summaries.ToList();
		var existing = EconomicRetentionLookup.Load(table, batch.Select(Key), key => x =>
			x.SourceType == key.Source && x.OwnerType == key.OwnerType && x.OwnerId == key.OwnerId &&
			x.CurrencyId == key.CurrencyId && x.PeriodType == key.PeriodType &&
			x.PeriodStartUtc == key.PeriodStartUtc && x.CategoryKey == key.Category).ToDictionary(Key);
		foreach (var row in batch)
		{
			if (!existing.TryGetValue(Key(row), out var stored))
			{
				table.Add(row);
				continue;
			}

			if (row.OpeningEventId < stored.OpeningEventId)
			{
				stored.OpeningEventId = row.OpeningEventId;
				stored.OpeningBalance = row.OpeningBalance;
			}
			if (row.ClosingEventId > stored.ClosingEventId)
			{
				stored.ClosingEventId = row.ClosingEventId;
				stored.ClosingBalance = row.ClosingBalance;
			}

			stored.TransactionCount += row.TransactionCount;
			stored.Credits += row.Credits;
			stored.Debits += row.Debits;
			stored.Tax += row.Tax;
		}
	}

	private static bool RollupOrPrune(
		FuturemudDatabaseContext db,
		EconomicStatementSource source,
		EconomyRetentionPolicy policy,
		DateTime nowUtc,
		int batchSize)
	{
		var dailyCutoff = policy.DailyCutoff(nowUtc);
		var oldDaily = db.Set<EconomicStatementRetentionSummary>()
			.Where(x => x.SourceType == (int)source && x.PeriodType == (int)EconomicStatementPeriodType.Daily &&
			            x.PeriodStartUtc < dailyCutoff)
			.OrderBy(x => x.PeriodStartUtc)
			.ThenBy(x => x.Id)
			.Take(batchSize)
			.ToList();
		if (oldDaily.Count > 0)
		{
			RollupSummaries(db, source, oldDaily, EconomicStatementPeriodType.Monthly);
			db.Set<EconomicStatementRetentionSummary>().RemoveRange(oldDaily);
			db.SaveChanges();
		}

		var monthlyCutoff = policy.MonthlyCutoff(nowUtc);
		if (monthlyCutoff.HasValue)
		{
			var oldMonthly = db.Set<EconomicStatementRetentionSummary>()
				.Where(x => x.SourceType == (int)source &&
				            (x.PeriodType == (int)EconomicStatementPeriodType.Monthly ||
				             x.PeriodType == (int)EconomicStatementPeriodType.UndatedLegacy) &&
				            x.PeriodStartUtc < monthlyCutoff.Value)
				.OrderBy(x => x.PeriodStartUtc)
				.ThenBy(x => x.Id)
				.Take(batchSize)
				.ToList();
			if (oldMonthly.Count > 0)
			{
				db.Set<EconomicStatementRetentionSummary>().RemoveRange(oldMonthly);
				db.SaveChanges();
				return true;
			}
		}

		return oldDaily.Count > 0;
	}

	private static void RollupSummaries(
		FuturemudDatabaseContext db,
		EconomicStatementSource source,
		IReadOnlyCollection<EconomicStatementRetentionSummary> daily,
		EconomicStatementPeriodType targetType)
	{
		var summaries = daily.GroupBy(x => new
		{
			x.OwnerType, x.OwnerId, x.CurrencyId, x.CategoryKey,
			Month = new DateTime(x.PeriodStartUtc.Year, x.PeriodStartUtc.Month, 1, 0, 0, 0, DateTimeKind.Utc)
		}).Select(group =>
		{
			var first = group.MinBy(x => x.OpeningEventId)!;
			var last = group.MaxBy(x => x.ClosingEventId)!;
			return new EconomicStatementRetentionSummary
			{
				SourceType = (int)source, OwnerType = first.OwnerType, OwnerId = first.OwnerId,
				CurrencyId = first.CurrencyId, CategoryKey = first.CategoryKey,
				PeriodType = (int)targetType, PeriodStartUtc = group.Key.Month,
				OpeningEventId = first.OpeningEventId, OpeningBalance = first.OpeningBalance,
				ClosingEventId = last.ClosingEventId, ClosingBalance = last.ClosingBalance,
				TransactionCount = group.Sum(x => x.TransactionCount), Credits = group.Sum(x => x.Credits),
				Debits = group.Sum(x => x.Debits), Tax = group.Sum(x => x.Tax)
			};
		});
		MergeSummaries(db, summaries);
	}

	private static DateTime DayStartUtc(DateTime value)
	{
		var utc = DateTime.SpecifyKind(value, DateTimeKind.Utc);
		return new DateTime(utc.Year, utc.Month, utc.Day, 0, 0, 0, DateTimeKind.Utc);
	}

	public static decimal ShopTransactionFlow(ShopTransactionType transactionType, decimal pretaxValue)
	{
		return transactionType switch
		{
			ShopTransactionType.Sale or ShopTransactionType.Refund or ShopTransactionType.Stock or
			ShopTransactionType.Purchase or ShopTransactionType.StockRemoval or ShopTransactionType.PriceAdjustment => pretaxValue,
			ShopTransactionType.Restock or ShopTransactionType.StockLoss => -pretaxValue,
			ShopTransactionType.Spoilage or ShopTransactionType.Salvage => 0m,
			_ => 0M
		};
	}

	public static bool IsStatementBucketWithinPeriod(
		EconomicStatementPeriodType bucketType,
		DateTime bucketStartUtc,
		DateTime periodStartUtc,
		DateTime periodEndUtc)
	{
		var bucketEndUtc = bucketType switch
		{
			EconomicStatementPeriodType.Daily => bucketStartUtc.AddDays(1),
			EconomicStatementPeriodType.Monthly => bucketStartUtc.AddMonths(1),
			_ => bucketStartUtc
		};
		return bucketType is EconomicStatementPeriodType.Daily or EconomicStatementPeriodType.Monthly &&
		       bucketStartUtc >= periodStartUtc && bucketEndUtc <= periodEndUtc;
	}

	public static bool IsStatementBucketOverlappingPeriod(
		EconomicStatementPeriodType bucketType,
		DateTime bucketStartUtc,
		DateTime periodStartUtc,
		DateTime periodEndUtc)
	{
		var bucketEndUtc = bucketType switch
		{
			EconomicStatementPeriodType.Daily => bucketStartUtc.AddDays(1),
			EconomicStatementPeriodType.Monthly => bucketStartUtc.AddMonths(1),
			_ => bucketStartUtc
		};
		return bucketType is EconomicStatementPeriodType.Daily or EconomicStatementPeriodType.Monthly &&
		       bucketStartUtc < periodEndUtc && bucketEndUtc > periodStartUtc;
	}

	private static string CategoryPart(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "unknown";
		}

		var safe = new string(value.Where(x => !char.IsControl(x)).Take(35).ToArray());
		return safe.Length == 0 ? "unknown" : safe;
	}
}
