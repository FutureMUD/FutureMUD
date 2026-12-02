using System.Globalization;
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
	public bool WorkPerformed { get; init; }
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

	private sealed record SummaryKey(
		EconomicStatementSource Source,
		string OwnerType,
		long OwnerId,
		long CurrencyId,
		EconomicStatementPeriodType PeriodType,
		DateTime PeriodStartUtc,
		string Category,
		long OpeningEventId,
		long ClosingEventId);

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
		return sourceIndex switch
		{
			0 => RunBankBatch(db, policy, nowUtc, batchSize),
			1 => RunShopBatch(db, policy, nowUtc, batchSize),
			2 => RunVirtualCashBatch(db, policy, nowUtc, batchSize),
			_ => throw new ArgumentOutOfRangeException(nameof(sourceIndex))
		};
	}

	public static List<EconomicStatementRetentionSummary> LoadSummaries(
		FuturemudDatabaseContext db,
		EconomicStatementSource source,
		string ownerType,
		long ownerId,
		long currencyId,
		DateTime? periodStartUtc = null,
		DateTime? periodEndUtc = null,
		bool includeCategories = false)
	{
		var query = db.Set<EconomicStatementRetentionSummary>().AsNoTracking()
			.Where(x => x.SourceType == (int)source && x.OwnerType == ownerType && x.OwnerId == ownerId &&
			            x.CurrencyId == currencyId);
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
			.Take(5000)
			.ToList();
	}

	private static EconomicStatementRetentionBatchResult RunBankBatch(
		FuturemudDatabaseContext db, EconomyRetentionPolicy policy, DateTime nowUtc, int batchSize)
	{
		var adoptionSetting = db.StaticConfigurations.SingleOrDefault(x => x.SettingName == LegacyBankAdoptionSetting);
		if (adoptionSetting is null)
		{
			adoptionSetting = new StaticConfiguration
			{
				SettingName = LegacyBankAdoptionSetting,
				Definition = nowUtc.ToString("O", CultureInfo.InvariantCulture)
			};
			db.StaticConfigurations.Add(adoptionSetting);
			return new EconomicStatementRetentionBatchResult { WorkPerformed = true };
		}

		if (!DateTime.TryParse(adoptionSetting.Definition, CultureInfo.InvariantCulture,
				DateTimeStyles.RoundtripKind, out var adoptionUtc))
		{
			// A corrupt marker must never make undated historic records eligible for deletion.
			return new EconomicStatementRetentionBatchResult();
		}

		adoptionUtc = DateTime.SpecifyKind(adoptionUtc, DateTimeKind.Utc);
		if (nowUtc >= adoptionUtc.AddDays(policy.DetailDays))
		{
			var legacyRows = db.BankAccountTransactions
				.Where(x => x.RealDateTime == null)
				.OrderBy(x => x.Id)
				.Take(batchSize)
				.ToList();
			if (legacyRows.Count > 0)
			{
				var inputs = legacyRows.Select(row => new DetailRow(
					row.Id,
					"BankAccount",
					row.BankAccountId,
					row.CurrencyIdAtBooking ?? 0L,
					adoptionUtc,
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

		return RollupOrPrune(db, EconomicStatementSource.Bank, policy, nowUtc, batchSize);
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

		return RollupOrPrune(db, EconomicStatementSource.Shop, policy, nowUtc, batchSize);
	}

	private static EconomicStatementRetentionBatchResult RunVirtualCashBatch(
		FuturemudDatabaseContext db, EconomyRetentionPolicy policy, DateTime nowUtc, int batchSize)
	{
		IQueryable<VirtualCashLedgerEntry> eligibleEntries = db.VirtualCashLedgerEntries
			.Where(x => x.RealDateTime < policy.DetailCutoff(nowUtc));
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

		return RollupOrPrune(db, EconomicStatementSource.VirtualCash, policy, nowUtc, batchSize);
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
		foreach (var ownerGroup in rows.GroupBy(x => (x.OwnerType, x.OwnerId, x.CurrencyId, x.PeriodStartUtc)))
		{
			var ordered = ownerGroup.OrderBy(x => x.PeriodStartUtc).ThenBy(x => x.RowId).ToList();
			UpsertSummary(db, new SummaryKey(source, ownerGroup.Key.OwnerType, ownerGroup.Key.OwnerId,
				ownerGroup.Key.CurrencyId, periodType, ownerGroup.Key.PeriodStartUtc, TotalCategory,
				ordered[0].RowId, ordered[^1].RowId),
				ordered.Count, ordered[0].BalanceAfter - ordered[0].Amount,
				ordered.Where(x => x.Amount > 0M).Sum(x => x.Amount),
				ordered.Where(x => x.Amount < 0M).Sum(x => -x.Amount),
				ordered.Sum(x => x.Tax), ordered[^1].BalanceAfter);

			foreach (var categoryGroup in ownerGroup.GroupBy(x => x.Category))
			{
				var category = categoryGroup.ToList();
				UpsertSummary(db, new SummaryKey(source, ownerGroup.Key.OwnerType, ownerGroup.Key.OwnerId,
					ownerGroup.Key.CurrencyId, periodType, ownerGroup.Key.PeriodStartUtc, categoryGroup.Key,
					category.Min(x => x.RowId), category.Max(x => x.RowId)),
					category.Count, 0M,
					category.Where(x => x.Amount > 0M).Sum(x => x.Amount),
					category.Where(x => x.Amount < 0M).Sum(x => -x.Amount),
					category.Sum(x => x.Tax), 0M);
			}
		}
	}

	private static void UpsertSummary(
		FuturemudDatabaseContext db,
		SummaryKey key,
		long count,
		decimal opening,
		decimal credits,
		decimal debits,
		decimal tax,
		decimal closing)
	{
		var existing = db.Set<EconomicStatementRetentionSummary>().SingleOrDefault(x =>
			x.SourceType == (int)key.Source && x.OwnerType == key.OwnerType && x.OwnerId == key.OwnerId &&
			x.CurrencyId == key.CurrencyId && x.PeriodType == (int)key.PeriodType &&
			x.PeriodStartUtc == key.PeriodStartUtc && x.CategoryKey == key.Category);
		if (existing is null)
		{
			db.Set<EconomicStatementRetentionSummary>().Add(new EconomicStatementRetentionSummary
			{
				SourceType = (int)key.Source,
				OwnerType = key.OwnerType,
				OwnerId = key.OwnerId,
				CurrencyId = key.CurrencyId,
				PeriodType = (int)key.PeriodType,
				PeriodStartUtc = key.PeriodStartUtc,
				CategoryKey = key.Category,
				TransactionCount = count,
				OpeningEventId = key.OpeningEventId,
				ClosingEventId = key.ClosingEventId,
				OpeningBalance = opening,
				Credits = credits,
				Debits = debits,
				Tax = tax,
				ClosingBalance = closing
			});
			return;
		}

		if (key.Category == TotalCategory && count > 0)
		{
			var previousSummary = db.Set<EconomicStatementRetentionSummary>().AsNoTracking()
				.SingleOrDefault(x => x.SourceType == (int)key.Source && x.OwnerType == key.OwnerType &&
				                      x.OwnerId == key.OwnerId && x.CurrencyId == key.CurrencyId &&
				                      x.PeriodType == (int)key.PeriodType && x.PeriodStartUtc == key.PeriodStartUtc &&
				                      x.CategoryKey == TotalCategory);
			if (previousSummary is not null)
			{
				if (previousSummary.OpeningEventId > 0 && previousSummary.OpeningEventId <= key.OpeningEventId)
				{
					opening = previousSummary.OpeningBalance;
				}
				if (previousSummary.ClosingEventId >= key.ClosingEventId)
				{
					closing = previousSummary.ClosingBalance;
				}
			}
		}

		existing.TransactionCount += count;
		existing.OpeningEventId = existing.OpeningEventId == 0 || key.OpeningEventId < existing.OpeningEventId
			? key.OpeningEventId
			: existing.OpeningEventId;
		existing.ClosingEventId = Math.Max(existing.ClosingEventId, key.ClosingEventId);
		existing.OpeningBalance = opening;
		existing.Credits += credits;
		existing.Debits += debits;
		existing.Tax += tax;
		existing.ClosingBalance = closing;
	}

	private static EconomicStatementRetentionBatchResult RollupOrPrune(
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
			return new EconomicStatementRetentionBatchResult { WorkPerformed = true };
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
				return new EconomicStatementRetentionBatchResult { WorkPerformed = true };
			}
		}

		return new EconomicStatementRetentionBatchResult();
	}

	private static void RollupSummaries(
		FuturemudDatabaseContext db,
		EconomicStatementSource source,
		IReadOnlyCollection<EconomicStatementRetentionSummary> daily,
		EconomicStatementPeriodType targetType)
	{
		foreach (var group in daily.GroupBy(x => new
		         {
			         x.OwnerType, x.OwnerId, x.CurrencyId,
			         PeriodStartUtc = new DateTime(x.PeriodStartUtc.Year, x.PeriodStartUtc.Month, 1, 0, 0, 0,
				         DateTimeKind.Utc),
			         x.CategoryKey
	         }))
		{
		var rows = group.OrderBy(x => x.OpeningEventId).ThenBy(x => x.Id).ToList();
			var key = new SummaryKey(source, group.Key.OwnerType, group.Key.OwnerId, group.Key.CurrencyId,
				targetType, group.Key.PeriodStartUtc, group.Key.CategoryKey,
				rows.Min(x => x.OpeningEventId), rows.Max(x => x.ClosingEventId));
			UpsertSummary(db, key, rows.Sum(x => x.TransactionCount),
				rows[0].OpeningBalance, rows.Sum(x => x.Credits), rows.Sum(x => x.Debits),
				rows.Sum(x => x.Tax), rows[^1].ClosingBalance);
		}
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
			_ => 0M
		};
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
