#nullable enable
using System;

namespace MudSharp.Economy.Civil;

/// <summary>Configuration for a civil court. An unconfigured zone has no civic forfeiture service.</summary>
public sealed record CourtOffice
{
	public long ZoneId { get; init; }
	public long AuthorityId { get; init; }
	public long HouseId { get; init; }
	public long OfficeRoomId { get; init; }
	public long CourtRoomId { get; init; }
	public long StoreRoomId { get; init; }
	public long TreasuryAccountId { get; init; }
	public long LawId { get; init; }
	public long[] SeizureAppointmentIds { get; init; } = [];
	public long[] ConsignmentAppointmentIds { get; init; } = [];
	public long[] ClerkAppointmentIds { get; init; } = [];
	public long[] JudgeAppointmentIds { get; init; } = [];
	public long[] SeniorJudgeAppointmentIds { get; init; } = [];
	public long[] ProtectedLegalClassIds { get; init; } = [];
	public long[] RestrictedTagIds { get; init; } = [];
	public long[] GamingPrototypeIds { get; init; } = [];
	public long[] GamingTagIds { get; init; } = [];
	public long NoticeSeconds { get; init; } = 691200;
}

public sealed record CourtAppointment
{
	public long Id { get; init; }
	public long ZoneId { get; init; }
	public long CharacterId { get; init; }
	public string Role { get; init; } = "";
	public long AppointedBy { get; init; }
	public string Reason { get; init; } = "";
	public string ExpiresAt { get; init; } = "";
	public bool Revoked { get; init; }
	public long? RevokedBy { get; init; }
	public string? RevocationReason { get; init; }
}

public sealed record CourtContent(long ItemId, int Quantity, long? OwnerId, string? OwnerType);

public sealed record CourtEntry(string Date, long ActorId, string Action, string Reason);

/// <summary>One receipt for one exact item and one case. The item's actual title remains intact until collection.</summary>
public sealed record CourtExhibit
{
	public long Id { get; init; }
	public long ZoneId { get; init; }
	public long AuthorityId { get; init; }
	public long CrimeId { get; init; }
	public long CriminalId { get; init; }
	public long ItemId { get; init; }
	public int Quantity { get; init; }
	public string Description { get; init; } = "";
	public long SourceRoomId { get; init; }
	public long HouseId { get; init; }
	public long TreasuryAccountId { get; init; }
	public CourtContent[] Contents { get; init; } = [];
	public long? OwnerId { get; init; }
	public string? OwnerType { get; init; }
	public bool PresumedOwner { get; init; }
	public string State { get; init; } = "Custody";
	public long? RecipientId { get; init; }
	public string? RecipientType { get; init; }
	public long? DecidedBy { get; init; }
	public long? ConsignedBy { get; init; }
	public string? ReviewAfter { get; init; }
	public string? NoticeEnds { get; init; }
	public long? ObjectorId { get; init; }
	public decimal? Reserve { get; init; }
	public long? BuyerId { get; init; }
	public decimal? SalePrice { get; init; }
	public decimal? Proceeds { get; init; }
	public bool PaymentPending { get; init; }
	public long Version { get; init; }
	public string? OrderOperationId { get; init; }
	public string? ListingOperationId { get; init; }
	public string? SettlementOperationId { get; init; }
	public string? PaymentOperationId { get; init; }
	public long[] CorrectedTitleItemIds { get; init; } = [];
	public CourtEntry[] Entries { get; init; } = [];
}
