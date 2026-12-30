#nullable enable

namespace MudSharp.Models;

public partial class EconomicZone
{
	public string? SalesTaxOffice { get; set; }
}

public partial class ShopTransactionRecord
{
	// Null on legacy and immediately assessed sales. The immutable checkout classification
	// is copied into the return before normal statement compaction can remove this row.
	public string? SalesTaxEvidence { get; set; }
}

public class SalesTaxReturn
{
	public long Id { get; set; }
	public long EconomicZoneId { get; set; }
	public long ShopId { get; set; }
	public long FinancialPeriodId { get; set; }
	public long CurrencyId { get; set; }
	public long Revision { get; set; }
	public bool Filed { get; set; }
	public decimal Assessment { get; set; }
	public string Definition { get; set; } = "";
}
