using System;

namespace MudSharp.Models;

/// <summary>
/// A retained statement bucket for bank, shop, or virtual-cash activity.
/// Category rows use the same period key; only the "__total" row carries
/// opening and closing balances.
/// </summary>
public class EconomicStatementRetentionSummary
{
	public long Id { get; set; }
	public int SourceType { get; set; }
	public string OwnerType { get; set; }
	public long OwnerId { get; set; }
	public long CurrencyId { get; set; }
	public int PeriodType { get; set; }
	public DateTime PeriodStartUtc { get; set; }
	public string CategoryKey { get; set; }
	public long TransactionCount { get; set; }
	public long OpeningEventId { get; set; }
	public long ClosingEventId { get; set; }
	public decimal OpeningBalance { get; set; }
	public decimal Credits { get; set; }
	public decimal Debits { get; set; }
	public decimal Tax { get; set; }
	public decimal ClosingBalance { get; set; }
}
