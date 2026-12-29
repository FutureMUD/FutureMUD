#nullable enable

namespace MudSharp.Models;

/// <summary>Hot routing fields and a versioned document containing the accepted terms and their execution.</summary>
public class CommercialContractRecord
{
	public long Id { get; set; }
	public string Reference { get; set; } = null!;
	public int PrincipalType { get; set; }
	public long PrincipalId { get; set; }
	public long? AgentId { get; set; }
	public long? AgreementId { get; set; }
	public long? AdvanceId { get; set; }
	public bool Standing { get; set; }
	public int Status { get; set; }
	public bool Closed { get; set; }
	public long Revision { get; set; }
	public string Definition { get; set; } = null!;
}

public class CommercialJournalRecord
{
	public long Id { get; set; }
	public long ContractId { get; set; }
	public long Revision { get; set; }
	public string CommitKey { get; set; } = null!;
	public long ActorId { get; set; }
	public long GameSeconds { get; set; }
	public string Event { get; set; } = null!;
	public string Detail { get; set; } = null!;
	public decimal Balance { get; set; }
}

/// <summary>An item can belong to only one live consignment. History is retained in the journal.</summary>
public class CommercialCargoRecord
{
	public long ItemId { get; set; }
	public long ContractId { get; set; }
	public double Quantity { get; set; }
}

/// <summary>Each original sale can support a single commissioned expense.</summary>
public class CommercialReceiptRecord
{
	public long SaleId { get; set; }
	public long ContractId { get; set; }
	public long SupplierId { get; set; }
	public long CharacterId { get; set; }
	public long CurrencyId { get; set; }
	public decimal Total { get; set; }
	public string Items { get; set; } = null!;
}

public class CommercialRelationshipRecord
{
	public int PrincipalType { get; set; }
	public long PrincipalId { get; set; }
	public long CharacterId { get; set; }
	public long CurrencyId { get; set; }
	public long Revision { get; set; }
	public string Definition { get; set; } = null!;
}
