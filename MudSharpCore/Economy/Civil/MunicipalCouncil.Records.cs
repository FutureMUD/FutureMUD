#nullable enable
using System;
using System.Collections.Generic;

namespace MudSharp.Economy.Civil;

internal sealed partial record Municipality
{
	public MunicipalCouncilPolicy? Council { get; init; }
}

/// <summary>Optional local rules for the public roll and its officers.</summary>
internal sealed record MunicipalCouncilPolicy
{
	public int SeatCapacity { get; init; } = 12;
	public int OrdinaryQuorum { get; init; } = 4;
	public int ExtraordinaryThreshold { get; init; } = 8;
	public int SeatServiceDays { get; init; } = 2;
	public int DecisionDays { get; init; } = 4;
	public int ApplicationExpiryDays { get; init; } = 30;
	public int OfferDays { get; init; } = 4;
	public int MaxLeaveDays { get; init; } = 14;
	public int WarningDays { get; init; } = 7;
	public int CommissionIdleDays { get; init; } = 14;
	public int SeatIdleDays { get; init; } = 28;
	public long SeatId { get; init; }
	public long ChairId { get; init; }
	public long DeputyId { get; init; }
	public long NotaryId { get; init; }
	public long CivicRankId { get; init; }
	public long CouncillorRankId { get; init; }
	public long LegalAuthorityId { get; init; }
	public long CitizenClassId { get; init; }
	public long[] ContinuingNpcIds { get; init; } = [];
	public long[] RotatingNpcIds { get; init; } = [];
	public Dictionary<string, MunicipalOfficeRule> Roles { get; init; } = [];
}

/// <summary>One published route into an existing appointment.</summary>
internal sealed record MunicipalOfficeRule
{
	public long ClanId { get; init; }
	public long AppointmentId { get; init; }
	public long RankId { get; init; }
	public long AppointerId { get; init; }
	public long FallbackAppointmentId { get; init; }
	public string AppointerStaffKey { get; init; } = "";
	public string FallbackStaffKey { get; init; } = "";
	public long DeskId { get; init; }
	public int Capacity { get; init; } = 1;
	public int PcCapacity { get; init; } = 1;
	public string Qualification { get; init; } = "";
	public string AdditionalQualification { get; init; } = "";
	public int AdditionalDays { get; init; }
	public int RequiredDays { get; init; } = 2;
	public bool Reserved { get; init; }
	public bool RequiresCouncilVote { get; init; }
}

internal enum CouncilApplicationStatus
{
	Pending,
	Granted,
	Withdrawn,
	Refused,
	Expired,
	Offered,
	Cancelled
}

internal sealed record CouncilApplication
{
	public long ZoneId { get; init; }
	public long Id { get; init; }
	public long ApplicantId { get; init; }
	public string Role { get; init; } = "";
	public string OpenedAt { get; init; } = "";
	public string DueAt { get; init; } = "";
	public CouncilApplicationStatus Status { get; init; }
	public string Reason { get; init; } = "";
	public long DecisionBy { get; init; }
	public long SponsorId { get; init; } = 0;
	public long ReviewOf { get; init; } = 0;
	public string ReviewReason { get; init; } = "";
	public string OfferedAt { get; init; } = "";
	public string OfferExpiresAt { get; init; } = "";
	public long OfferMotionId { get; init; }
	public long OutgoingId { get; init; }
	public bool Renewal { get; init; }
}

internal sealed record CouncilHolding
{
	public long ZoneId { get; init; }
	public long ClanId { get; init; }
	public long AppointmentId { get; init; }
	public long CharacterId { get; init; }
	public long Started { get; init; }
	public bool JoinedForOffice { get; init; }
	public long PreviousRankId { get; init; }
	public string EndsAt { get; init; } = "";
	public bool Warned { get; init; }
	public long AppointedBy { get; init; }
	public long LastIdleReview { get; init; }
	public long LastRelevantService { get; init; }
}

internal enum CouncilMotionStatus
{
	Open,
	Passed,
	Failed,
	Cancelled
}

internal sealed record CouncilMotion
{
	public long ZoneId { get; init; }
	public long Id { get; init; }
	public long ProposerId { get; init; }
	public string Subject { get; init; } = "";
	public string OpenedAt { get; init; } = "";
	public string DueAt { get; init; } = "";
	public string ResolvedAt { get; init; } = "";
	public bool Extraordinary { get; init; }
	public long NomineeId { get; init; }
	public long OutgoingId { get; init; }
	public Dictionary<long, int> Votes { get; init; } = [];
	public CouncilMotionStatus Status { get; init; }
	public string Outcome { get; init; } = "";
	public string Kind { get; init; } = "";
	public string Reference { get; init; } = "";
	public long EndorsedBy { get; init; } = 0;
	public string EndorsedAt { get; init; } = "";
	public string EndorsementReference { get; init; } = "";
	public bool Executed { get; init; } = false;
}

internal sealed record CouncilReview(long ZoneId, long CharacterId, string Day, string Finding);

internal enum CouncilLeaveStatus
{
	Requested,
	Approved,
	Refused,
	Cancelled,
	Completed
}

internal sealed record CouncilLeave
{
	public long ZoneId { get; init; }
	public long Id { get; init; }
	public long CharacterId { get; init; }
	public long ClanId { get; init; }
	public long AppointmentId { get; init; }
	public int Days { get; init; }
	public string Reason { get; init; } = "";
	public long RequestedAt { get; init; }
	public string DueAt { get; init; } = "";
	public string DecisionReason { get; init; } = "";
	public long DecidedBy { get; init; }
	public long Starts { get; init; }
	public long Ends { get; init; }
	public CouncilLeaveStatus Status { get; init; }
}
