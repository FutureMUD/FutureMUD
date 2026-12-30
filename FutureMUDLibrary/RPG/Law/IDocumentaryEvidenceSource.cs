#nullable enable

using System;
using MudSharp.Character;

namespace MudSharp.RPG.Law;

/// <summary>A version of a business record that a participant has actually obtained in play.</summary>
public sealed record DocumentaryRecord(string Source, long RecordId, int Version, long ShopId,
	long CurrencyId, string Title, DocumentaryAct Act, string[] Lines, long[] SaleIds,
	DocumentaryAct[] Participants, long[] Interests, decimal? Amount = null, string? PeriodEnd = null,
	string? ReviewUntil = null, bool Independent = false, long Line = 0, long Revision = 0,
	string? FirstStatement = null, bool Withdrawn = false)
{
	[System.Text.Json.Serialization.JsonIgnore]
	public string AccountKey => Source switch
	{
		"verification" or "till" => $"advance/{RecordId}",
		"inspection" or "comparison" or "assessment" => $"return/{RecordId}",
		_ => $"{Source}/{RecordId}"
	};
}

/// <summary>Authority and identity at the time of the act, even when its author later changes office.</summary>
public sealed record DocumentaryAct(long CharacterId, string Name, string Capacity, long? ContractId,
	long RoomId, string Date, DateTime? Utc);

public sealed record DocumentaryRequest(string Source, long RecordId, int Version = 0, long Line = 0);

public interface IDocumentaryEvidenceSource
{
	/// <summary>Return a disclosable snapshot or null. A production order is scoped to one verified record.</summary>
	DocumentaryRecord? Extract(ICharacter actor, DocumentaryRequest request, long? orderedShopId = null);
}
