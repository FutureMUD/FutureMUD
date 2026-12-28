#nullable enable
using System;
using System.Collections.Generic;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Civil;

/// <summary>Optional civil recovery contract. Ordinary patrols continue to serve other zones.</summary>
internal sealed record MortuaryOffice
{
	public long ZoneId { get; init; }
	public long PhysicalZoneId { get; init; }
	public long AuthorityId { get; init; }
	public long RaceId { get; init; }
	public long[] OfficerAppointmentIds { get; init; } = [];
	public long[] JudgeAppointmentIds { get; init; } = [];
	public long[] RegistrarAppointmentIds { get; init; } = [];
	public long[] BearerIds { get; init; } = [];
	public long[] NoEntryRoomIds { get; init; } = [];
	public int VolunteerSeconds { get; init; } = 600;
	public int BurialDays { get; init; } = 8;
	public long CommonRoomId { get; init; }
	public long LitterId { get; init; }
	public long ShovelId { get; init; }
	public long ShroudPrototypeId { get; init; }
	public long DigCraftId { get; init; }
	public long FillCraftId { get; init; }
	public int MaximumDistance { get; init; } = 48;
	public DeathReturnPolicy? Returns { get; init; }
	public long OssuaryRoomId { get; init; }
	public long OssuaryItemId { get; init; }
}

internal enum FuneralStatus
{
	AtLarge,
	Reported,
	Stored,
	Released,
	Interred,
	RevivalReview,
	Ossuary
}

internal sealed record OssuaryReceipt(long GraveId, string Reference, long RoomId, long RackId, long KeeperId,
	string Date);

internal sealed record FuneralDelegate(long CharacterId, long RepresentativeId);

internal sealed record FuneralEntry(string Date, long ActorId, string Action, string Details, long ItemId = 0);

internal sealed record InventoryLine(long ItemId, long ParentId, int Quantity, string OwnerType, long OwnerId);

/// <summary>Receipts identify a particular final body, even after a revival and another death.</summary>
internal sealed class FuneralCase
{
	public long ZoneId { get; init; }
	public long CharacterId { get; init; }
	public long CorpseId { get; init; }
	public DeathReturn? Return { get; set; }
	public OssuaryReceipt? Ossuary { get; set; }
	public long EstateId { get; set; }
	public string? TransactionReceipt { get; set; }
	public string Description { get; set; } = "An unidentified person";
	public string? Identification { get; set; }
	public string PublicName => Identification ?? Description;
	public long DelegateId { get; set; }
	public long ReleasedTo { get; set; }
	public FuneralStatus Status { get; set; }
	public FuneralStatus? PreviousStatus { get; set; }
	public string? Admitted { get; set; }
	public string? BurialDue { get; set; }
	public string? HoldUntil { get; set; }
	public string? VigilUntil { get; set; }
	public bool InTransit { get; set; }
	public bool Charity { get; set; }
	public long GraveId { get; set; }
	public long LastExhumedGraveId { get; set; }
	public long ActiveWorkId { get; set; }
	public long ReportId { get; set; }
	public long ReportRoomId { get; set; }
	public DateTime? DispatchAfterUtc { get; set; }
	public string? Delay { get; set; }
	public DateTime? RetryAfterUtc { get; set; }
	public List<InventoryLine> Inventory { get; init; } = [];
	public List<FuneralEntry> Entries { get; init; } = [];

	internal bool HasHold(IEconomicZone zone) =>
		HoldUntil is not null && Now(zone) < new MudDateTime(HoldUntil, zone.Gameworld);

	internal bool HasVigil(IEconomicZone zone) =>
		VigilUntil is not null && Now(zone) < new MudDateTime(VigilUntil, zone.Gameworld);

	internal bool Due(IEconomicZone zone) =>
		Status == FuneralStatus.Stored && BurialDue is not null &&
		Now(zone) >= new MudDateTime(BurialDue, zone.Gameworld) && !HasHold(zone) && !HasVigil(zone);

	internal static MudDateTime Now(IEconomicZone zone) => zone.FinancialPeriodReferenceCalendar.CurrentDateTime;
	internal static string AfterDays(IEconomicZone zone, int days) =>
		(Now(zone) + MudTimeSpan.FromDays(days)).GetDateTimeString();
}
