#nullable enable
using System;
using System.Linq;

namespace MudSharp.Economy.Civil;

/// <summary>Optional jurisdiction-specific hearing and custody policy.</summary>
public sealed record MunicipalJusticePolicy
{
	public long AuthorityId { get; init; }
	public long CourtRoomId { get; init; }
	public long IntakeRoomId { get; init; }
	public long[] RemandRoomIds { get; init; } = [];
	public long JudgeAppointmentId { get; init; }
	public long SeniorJudgeAppointmentId { get; init; }
	public long RegentAppointmentId { get; init; }
	public long[] ProtectedLegalClassIds { get; init; } = [];
	public long[] SignorialReviewLawIds { get; init; } = [];
	/// <summary>Only objective, engine-recorded events may be resolved by a duty judge.</summary>
	public long[] AutomaticVerdictLawIds { get; init; } = [];
	public int ReviewSeconds { get; init; } = 900;
	public int DischargeSeconds { get; init; } = 3600;
	public int EvidenceDays { get; init; } = 8;
	public int AppealDays { get; init; } = 4;
	public int ClaimSeconds { get; init; } = 600;
	/// <summary>Zero disables standing orders for admitted, titled exhibits.</summary>
	public decimal AutomaticExhibitReserve { get; init; }
	public int NoticeDays { get; init; } = 2;
	public int AdvocatePracticeDays { get; init; } = 2;
	public long AdvocateQualificationProgId { get; init; }
	public bool ReserveCanHearProtected { get; init; }

	internal bool Valid => AuthorityId > 0 && CourtRoomId > 0 && IntakeRoomId > 0 &&
		RemandRoomIds is { Length: > 0 } && RemandRoomIds.All(x => x > 0) &&
		RemandRoomIds.Distinct().Count() == RemandRoomIds.Length &&
		ProtectedLegalClassIds is not null && ProtectedLegalClassIds.All(x => x > 0) &&
		SignorialReviewLawIds is not null && SignorialReviewLawIds.All(x => x > 0) &&
		(SignorialReviewLawIds.Length == 0 || RegentAppointmentId > 0) &&
		AutomaticVerdictLawIds is not null && AutomaticVerdictLawIds.All(x => x > 0) &&
		JudgeAppointmentId > 0 && SeniorJudgeAppointmentId > 0 &&
		JudgeAppointmentId != SeniorJudgeAppointmentId &&
		ReviewSeconds > 0 && DischargeSeconds >= ReviewSeconds &&
		AutomaticExhibitReserve >= 0 && EvidenceDays > 0 && AppealDays > 0 && ClaimSeconds > 0 && NoticeDays > 0 &&
		NoticeDays < EvidenceDays && AdvocatePracticeDays > 0;
}

internal sealed record MunicipalJusticeTestimony(long WitnessId, bool Supports, string Statement, long FiledAt);
internal sealed record MunicipalJusticeRecusal(long OfficerId, long RecordedBy, string Reason);
internal sealed record MunicipalJusticeSentence
{
	public decimal Fine { get; init; }
	public string Custody { get; init; } = "0s";
	public string Bond { get; init; } = "0s";
	public long[] Hooks { get; init; } = [];
	public int Overrides { get; init; }
}
internal sealed record MunicipalJusticeCase
{
	public long ZoneId { get; init; }
	public long CrimeId { get; init; }
	public long CriminalId { get; init; }
	public long OpenedAt { get; init; }
	public string OpenedDate { get; init; } = "";
	public string State { get; init; } = "Open";
	public string? NoticeDate { get; init; }
	public string? Answer { get; init; }
	public long? ClaimantId { get; init; }
	public long ClaimUntil { get; init; }
	public long? DisconnectedAt { get; init; }
	public long? OfferedTo { get; init; }
	public long OfferUntil { get; init; }
	public long? FinalAt { get; init; }
	public long? JudgeId { get; init; }
	public long? PresenterId { get; init; }
	public long? AdvocateId { get; init; }
	public long? DefenceOfferId { get; init; }
	public long DefenceOfferUntil { get; init; }
	public long? DefenceRepresentativeId { get; init; }
	public long? PresentationOfferId { get; init; }
	public long PresentationOfferUntil { get; init; }
	public long? PresentationRepresentativeId { get; init; }
	public bool? Guilty { get; init; }
	public MunicipalJusticeSentence? Sentence { get; init; }
	public RestitutionOrder? Restitution { get; init; }
	public string? Reasons { get; init; }
	public string? VerdictDate { get; init; }
	public string? AppealReason { get; init; }
	public long? AppellantId { get; init; }
	public string? ReviewDate { get; init; }
	public long ReviewNpcAfter { get; init; }
	public long? ReviewerId { get; init; }
	public long? ReliefJudgeId { get; init; }
	public string? ReliefReason { get; init; }
	public long? SignorialReviewerId { get; init; }
	public string? SignorialReason { get; init; }
	public bool ReleasedOnSummons { get; init; }
	public bool TransferDue { get; init; }
	public MunicipalJusticeTestimony[] Testimony { get; init; } = [];
	public long[] InvestigatorIds { get; init; } = [];
	public MunicipalJusticeRecusal[] Recusals { get; init; } = [];
	public string[] History { get; init; } = [];
}

internal sealed record MunicipalJusticeCustody
{
	public long ZoneId { get; init; }
	public long CharacterId { get; init; }
	public long InstanceId { get; init; }
	public long StartedAt { get; init; }
	public long? ReviewedAt { get; init; }
	public long? ReviewedBy { get; init; }
	public long? AdvocateId { get; init; }
	public string? ReviewGrounds { get; init; }
	public long[] CrimeIds { get; init; } = [];
	public string State { get; init; } = "Remand";
}

internal static class MunicipalJusticeRules
{
	internal static bool CanClaim(bool active, bool qualified, bool conflict, bool present, bool held,
		bool alreadyClaimed) => active && qualified && !conflict && present && !held && !alreadyClaimed;

	internal static bool CanHearProtected(bool protectedCase, bool senior, bool reserve, bool reserveCanHearProtected) =>
		!protectedCase || (reserve ? reserveCanHearProtected : senior);

	internal static bool CanDutyConvict(bool admitted, bool disputed, bool objectiveLaw,
		bool recordedEvent, bool independentEvidence, bool noticeElapsed) =>
		!disputed && independentEvidence && (admitted || objectiveLaw && recordedEvent && noticeElapsed);

	internal static bool IsDeadline(long now, long since, int seconds) =>
		now >= since && now - since >= seconds;

	internal static bool CanWitness(long actorId, long accusedId, bool witnessed, bool recalls,
		bool alreadyFiled) => actorId > 0 && actorId != accusedId && witnessed && recalls && !alreadyFiled;

	internal static bool IsHeld(string state) =>
		state is "Open" or "Claimed" or "Provisional" or "Appealed" or "ReviewReady" or "ReviewExpired" or "Applying";
}
