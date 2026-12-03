#nullable enable

namespace MudSharp.Models;

/// <summary>UTC-day economic journal summary. ZoneId zero represents unattributed global activity.</summary>
public class EconomicActivityDailyAggregate
{
	public long Id { get; set; }
	public System.DateTime BucketUtc { get; set; }
	public long ZoneId { get; set; }
	public long FinancialPeriodKey { get; set; }
	public long MudCalendarKey { get; set; }
	public int MudYearKey { get; set; }
	public int MudMonthKey { get; set; }
	public int MudWeekKey { get; set; }
	public int MudDayKey { get; set; }
	public long CurrencyId { get; set; }
	public int ActivityType { get; set; }
	public int VolumeClassification { get; set; }
	public string AttributionType { get; set; } = string.Empty;
	public long AttributionId { get; set; }
	public decimal Amount { get; set; }
	public decimal GlobalBaseValue { get; set; }
	public long EventCount { get; set; }
	public decimal PcIncomeAmount { get; set; }
	public decimal PcIncomeGlobalBaseValue { get; set; }
	public bool PcInvolved { get; set; }
}
