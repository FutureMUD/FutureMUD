#nullable enable

namespace MudSharp.Models;

public class CommercialAdvancePolicy
{
	public long ShopId { get; set; }
	public long CurrencyId { get; set; }
	public bool Standing { get; set; }
	public decimal Limit { get; set; }
	public long AuditTraitId { get; set; }
}

public class CommercialAdvanceRecord
{
	public long Id { get; set; }
	public long ShopId { get; set; }
	public long EmployeeId { get; set; }
	public long CurrencyId { get; set; }
	public long AuditTraitId { get; set; }
	public bool Closed { get; set; }
	public long Revision { get; set; }
	public string Definition { get; set; } = string.Empty;
}

// Each original sale can support at most one account, even after it closes.
public class CommercialCounterfoil
{
	public long SaleId { get; set; }
	public long AdvanceId { get; set; }
	public long SupplierId { get; set; }
	public decimal Amount { get; set; }
	public string Description { get; set; } = string.Empty;
}
