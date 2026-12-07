#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using MudSharp.Economy.Currency;
using MudSharp.Framework;

namespace MudSharp.Economy;

[Flags]
public enum EconomicVolumeClassification
{
	None = 0,
	Exchange = 1 << 0,
	GeneralTransfer = 1 << 1,
	InternalMovement = 1 << 2,
	Source = 1 << 3,
	Sink = 1 << 4,
	Refund = 1 << 5,
	AccruedExchange = 1 << 6
}

public enum EconomicActivityType
{
	Other = 0,
	RetailSale = 1,
	RetailPurchase = 2,
	Service = 3,
	Property = 4,
	Rent = 5,
	Auction = 6,
	Wage = 7,
	ProjectPayment = 8,
	ClanPayment = 9,
	Tax = 10,
	LegalPayment = 11,
	BankTransfer = 12,
	CashGift = 13,
	Refund = 14,
	Loan = 15,
	AdminCurrencyLoad = 16,
	ProgCurrencyLoad = 17,
	ProgCurrencyGive = 18,
	ProgCurrencyTake = 19,
	ProgItemDelete = 20,
	StaffPurge = 21,
	ItemJunk = 22,
	ForeignExchangeReceipt = 23,
	StartingRoleCurrency = 24
}

public enum EconomyHoldingMetric
{
	PhysicalCash = 0,
	BankDeposits = 1,
	BankDebt = 2,
	VirtualBalance = 3,
	BankReserves = 4,
	PropertyEquity = 5,
	LoanReceivable = 6,
	LoanDebt = 7,
	LoanSurplus = 8,
	RetainedGoods = 9,
	ExchangeVolume = 100,
	GrossMovement = 101,
	PcControlledWealth = 102,
	ReserveCoverage = 103,
	BroadMoneySupply = 104,
	PcNetWealth = 105,
	// Earlier snapshots stored the all-currency aggregates under one currency ID.
	CurrencySupply = 130,
	CurrencyPcWealth = 131,
	CurrencyPcNetWealth = 132,
	CurrencyExchange = 133,
	CurrencyMovement = 134,
	PcJobIncome = 110,
	PcProjectIncome = 111,
	PcClanIncome = 112,
	PcOpenJobPostings = 120,
	NpcEmployed = 121,
	NpcFree = 122,
	HostVacantPostings = 123,
	HostVacantPositions = 124,
	NpcMedicalWorkers = 125,
	NpcManagers = 126,
	FreeMedicalWorkers = 127,
	FreeManagers = 128
}

public enum EconomicControlBucket
{
	DirectPc = 0,
	SharedPcControlled = 1,
	Npc = 2,
	Institutional = 3,
	Staff = 4,
	Unclaimed = 5,
	Ambiguous = 6
}

public enum EconomySnapshotReason
{
	Baseline = 0,
	Periodic = 1,
	FinancialPeriodRollover = 2,
	Manual = 3,
	RetainedDaily = 4,
	RetainedMonthly = 5
}

public enum EconomyQueryWindowKind
{
	RealDay = 0,
	RealWeek = 1,
	RealMonth = 2,
	MudDay = 3,
	MudWeek = 4,
	MudMonth = 5,
	FinancialPeriod = 6
}

public sealed record EconomicActivityEvent(
	EconomicActivityType ActivityType,
	EconomicVolumeClassification Classification,
	long CurrencyId,
	decimal Amount,
	long? EconomicZoneId = null,
	long? SourceId = null,
	string? SourceType = null,
	long? DestinationId = null,
	string? DestinationType = null,
	long? ReferenceId = null,
	string? ReferenceType = null,
	string? ReferenceText = null);

public sealed record EconomyHolding(
	long? EconomicZoneId,
	long CurrencyId,
	EconomyHoldingMetric Metric,
	EconomicControlBucket ControlBucket,
	decimal Amount,
	decimal GlobalBaseValue,
	long? ControllerId = null,
	string? ControllerType = null,
	string? Description = null)
{
	public decimal NetWealthValue => Metric switch
	{
		EconomyHoldingMetric.BankReserves => 0M,
		EconomyHoldingMetric.BankDebt or EconomyHoldingMetric.LoanDebt => -GlobalBaseValue,
		_ => GlobalBaseValue
	};
}

public sealed record EconomyCurrencyVolume(decimal Exchange, decimal Movement, decimal ExchangeGlobal, decimal MovementGlobal, long EventCount);

public sealed record EconomyVolumeResult(
	DateTime CoverageStartUtc,
	DateTime WindowStartUtc,
	DateTime WindowEndUtc,
	decimal ExchangeGlobalBaseValue,
	decimal MovementGlobalBaseValue,
	IReadOnlyDictionary<EconomicActivityType, decimal> ByActivity,
	IReadOnlyDictionary<EconomicControlBucket, decimal> ByPcInvolvement,
	long EventCount)
{
	public IReadOnlyDictionary<(long CurrencyId, EconomicActivityType Activity), decimal> PcIncomeNative { get; init; } = new Dictionary<(long, EconomicActivityType), decimal>();
	public IReadOnlyDictionary<long, EconomyCurrencyVolume> CurrencyVolumes { get; init; } = new Dictionary<long, EconomyCurrencyVolume>();
	public IReadOnlyDictionary<(long CurrencyId, EconomicActivityType Activity), decimal> PcIncome { get; init; } =
		new Dictionary<(long, EconomicActivityType), decimal>();
	public bool IncompleteBucketCoverage { get; init; }
}

public sealed record EconomyJobOpening(string Employer, string Role, long Id, bool Legacy,
	bool AcceptsPcs, int? VacantPositions);

public sealed record EconomyEmploymentBreakdown(string Name, int EmployedNpcs, int VacantPostings,
	int VacantPositions);

public sealed record EconomyEmploymentMarket(
	IReadOnlyList<EconomyJobOpening> Openings,
	int EmployedNpcs,
	int FreeNpcs,
	IReadOnlyList<EconomyEmploymentBreakdown> Hosts,
	IReadOnlyList<EconomyEmploymentBreakdown> Roles,
	IReadOnlyDictionary<string, int> FreeCapabilities);

public sealed record EconomySnapshotPoint(
	long SnapshotId,
	DateTime RealDateTimeUtc,
	long? EconomicZoneId,
	long? FinancialPeriodId,
	EconomySnapshotReason Reason,
	decimal GlobalBaseValue)
{
	public decimal? LowGlobalBaseValue { get; init; }
	public decimal? HighGlobalBaseValue { get; init; }
}

public sealed record EconomyRisk(
	string Code,
	string Description,
	decimal? GlobalBaseValue = null,
	long? EconomicZoneId = null,
	long? CurrencyId = null)
{
	public long? LastScheduledSnapshotId { get; init; }
}

public static class EconomyAnalyticsMath
{
	public static decimal Gini(IEnumerable<decimal> values)
	{
		var sorted = values.Where(x => x >= 0.0M).OrderBy(x => x).ToList();
		if (sorted.Count == 0 || sorted.Sum() == 0.0M)
		{
			return 0.0M;
		}

		var weighted = sorted.Select((value, index) => (index + 1) * value).Sum();
		return (2.0M * weighted) / (sorted.Count * sorted.Sum()) -
		       (sorted.Count + 1.0M) / sorted.Count;
	}

	public static DateTime NextPeriodicDue(DateTime lastSuccessfulPeriodicUtc, TimeSpan interval)
	{
		return lastSuccessfulPeriodicUtc.Add(interval);
	}

	public static bool IsValidSnapshotInterval(TimeSpan interval)
	{
		return interval >= TimeSpan.FromHours(1.0);
	}

	public static decimal ConvertGlobalBaseValue(decimal globalBaseValue,
		decimal baseCurrencyToGlobalBaseCurrencyConversion)
	{
		if (baseCurrencyToGlobalBaseCurrencyConversion <= 0.0M)
		{
			throw new ArgumentOutOfRangeException(nameof(baseCurrencyToGlobalBaseCurrencyConversion),
				"A display currency must have a positive global-base conversion factor.");
		}

		return globalBaseValue / baseCurrencyToGlobalBaseCurrencyConversion;
	}
}

public sealed record IssuanceTotal(long CurrencyId, decimal Issued, decimal Retired, long Entries);
public sealed record EconomicJournalLine(long Id, DateTime TimeUtc, long CurrencyId, decimal Amount,
	EconomicActivityType Operation, EconomicVolumeClassification Classification, long? ZoneId,
	string? SourceType, long? SourceId, string? DestinationType, long? DestinationId,
	string? ReferenceType, long? ReferenceId, string? Description);

public enum EconomicJournalBucketGranularity
{
	Detail = 0,
	Day = 1,
	Month = 2
}

public sealed record EconomicJournalAggregate(DateTime BucketUtc, EconomicJournalBucketGranularity Granularity,
	long? ZoneId, long CurrencyId, EconomicActivityType Activity, EconomicVolumeClassification Classification,
	long Entries, decimal Amount, decimal GlobalBaseValue, bool PcInvolved, decimal PcIncomeAmount,
	decimal PcIncomeGlobalBaseValue, string? AttributionType, long? AttributionId);

public sealed record EconomicJournalHistory(IReadOnlyList<EconomicJournalAggregate> Rows, bool Truncated);
public sealed record IssuanceReport(DateTime? CoverageStartUtc, IReadOnlyList<IssuanceTotal> Totals,
	IReadOnlyList<EconomicJournalLine> Entries, long? NextBefore)
{
	public bool IncompleteBucketCoverage { get; init; }
	public bool AttributionUnavailable { get; init; }
}

public interface IEconomyAnalyticsService
{
	EconomicSearchReport SearchTransactions(EconomicSearchRequest request);
	EconomicSearchArchiveReport SearchTransactionArchives(EconomicSearchRequest request);
	bool SnapshotsEnabled { get; }
	TimeSpan SnapshotInterval { get; }
	bool RolloverSnapshotsEnabled { get; }
	ICurrency GlobalDisplayCurrency { get; }
	DateTime? LastSnapshotUtc { get; }
	DateTime? NextPeriodicSnapshotUtc { get; }
	DateTime? ActivityCoverageStartUtc { get; }

	string RetentionConfiguration { get; }
	string RetentionStatus { get; }
	void SetRetentionPolicy(MudSharp.Economy.Analytics.EconomyRetentionPolicy policy);
	void Initialise();
	IssuanceReport GetIssuance(DateTime sinceUtc, long? zoneId = null, string? referenceType = null,
		long? referenceId = null, bool details = false, long? before = null);
	IReadOnlyList<EconomicJournalLine> BrowseJournal(DateTime sinceUtc, long? zoneId = null, long? before = null);
	EconomicJournalHistory BrowseJournalHistory(DateTime sinceUtc, DateTime untilUtc, long? zoneId = null,
		long? currencyId = null, int maximumRows = 1000);
	IReadOnlyList<EconomicJournalLine> GetSettlement(string referenceType, long referenceId, long? before = null);
	EconomyEmploymentMarket GetEmploymentMarket(long? economicZoneId = null);
	void RecordActivity(EconomicActivityEvent activity);
	EconomicControlBucket ResolveControl(string? frameworkItemType, long? frameworkItemId);
	IReadOnlyList<EconomyHolding> GetCurrentHoldings(long? economicZoneId = null, long? currencyId = null);
	EconomyVolumeResult GetVolume(EconomyQueryWindowKind window, long? economicZoneId = null,
		long? currencyId = null, long? financialPeriodId = null);
	IReadOnlyList<EconomySnapshotPoint> GetTrends(EconomyHoldingMetric? metric,
		EconomicVolumeClassification? volumeClassification, long? economicZoneId = null,
		long? currencyId = null, int count = 30);
	IReadOnlyList<EconomyRisk> GetRisks(long? economicZoneId = null);
	/// <summary>Live reserve shortfalls and an overdue scheduled snapshot, without scanning physical holdings.</summary>
	IReadOnlyList<EconomyRisk> GetDigestRisks();
	IReadOnlyList<EconomyRisk> GetRisks(IReadOnlyList<EconomyHolding> currentHoldings,
		long? economicZoneId = null);
	long? TakeSnapshot(EconomySnapshotReason reason, long? economicZoneId = null,
		long? financialPeriodId = null);
	void NotifyFinancialPeriodClosed(long economicZoneId, long financialPeriodId);
	void SetSnapshotsEnabled(bool enabled);
	bool TrySetSnapshotInterval(TimeSpan interval, out string error);
	void SetRolloverSnapshotsEnabled(bool enabled);
	bool TrySetGlobalDisplayCurrency(ICurrency currency, out string error);
}
