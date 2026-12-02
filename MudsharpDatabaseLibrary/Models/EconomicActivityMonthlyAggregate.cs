#nullable enable

namespace MudSharp.Models;

/// <summary>UTC-month economic journal summary with daily attribution intentionally removed.</summary>
public class EconomicActivityMonthlyAggregate
{
	public long Id { get; set; }
	public System.DateTime BucketUtc { get; set; }
	public long ZoneId { get; set; }
	public long CurrencyId { get; set; }
	public int ActivityType { get; set; }
	public int VolumeClassification { get; set; }
	public decimal Amount { get; set; }
	public decimal GlobalBaseValue { get; set; }
	public long EventCount { get; set; }
	public decimal PcIncomeAmount { get; set; }
	public decimal PcIncomeGlobalBaseValue { get; set; }
	public bool PcInvolved { get; set; }
}
