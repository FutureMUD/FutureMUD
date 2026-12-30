#nullable enable
using System;
using System.Linq;
using MudSharp.Character;
using MudSharp.Community;
using MudSharp.Construction;
using MudSharp.Economy.Burial;
using MudSharp.Economy.Estates;
using MudSharp.Economy.Lending;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.RPG.Law;

namespace MudSharp.Economy.Civil;

internal static partial class MortuaryService
{
	internal static MortuaryOffice? ForRoom(IRoom room) =>
		room.Gameworld is null ? null : CivilRegistry.For(room.Gameworld).All<MortuaryOffice>(OfficeKind)
			.FirstOrDefault(x => x.PhysicalZoneId == room.Zone.Id);

	internal static bool CivilDispatch(ICorpseRecoveryReport report) =>
		report.EconomicZone is { } zone && Office(zone) is not null;

	internal static ICorpseRecoveryReport? Report(IEconomicZone zone, MortuaryOffice office, IGameItem corpse,
		ICharacter reporter, out string error)
	{
		error = string.Empty;
		if (zone.Gameworld.LegalAuthorities.Get(office.AuthorityId) is not { } authority ||
		    zone.MorgueOfficeRoom is null || zone.MorgueStorageRoom is null ||
		    corpse.Location != reporter.Location || corpse.RoomLayer != reporter.RoomLayer ||
		    corpse.Location.Zone.Id != office.PhysicalZoneId || corpse.InInventoryOf is not null ||
		    corpse.ContainedIn is not null || Deceased(corpse) is not { } deceased || !IsEligible(zone, deceased) ||
		    corpse.IsInProtectedCustody || !reporter.CanSee(corpse))
		{
			error = "The bearers can only accept a report of a visible, uncollected body here.";
			return null;
		}

		var current = Find(zone, corpse.Id) ?? NewCase(zone, deceased, corpse.Id,
			Estate.ForCharacterDeath(deceased, zone, corpse.Id));
		if (current.Status is FuneralStatus.RevivalReview or FuneralStatus.Interred or FuneralStatus.Stored or FuneralStatus.Ossuary)
		{
			error = "That body is already accounted for.";
			return null;
		}

		var report = authority.ActiveCorpseRecoveryReport(corpse);
		if (current.Status == FuneralStatus.Reported && report is not null &&
		    report.SourceRoom == reporter.Location && current.Delay is null)
		{
			error = "This body has already been reported. Volunteers may still carry it to the receiving desk.";
			return null;
		}

		CompleteReports(zone, corpse.Id, false);
		report = authority.ReportCorpse(corpse, zone, reporter);
		if (report is null)
		{
			error = "The receiving desk could not enter that report.";
			return null;
		}

		current.DispatchAfterUtc = current.Status == FuneralStatus.Reported && current.DispatchAfterUtc.HasValue
			? current.DispatchAfterUtc
			: RuntimeClock.UtcNow.AddSeconds(office.VolunteerSeconds);
		current.Status = FuneralStatus.Reported;
		current.InTransit = false;
		current.Charity = false;
		current.ReportRoomId = reporter.Location.Id;
		current.ReportId = report.Id;
		current.RetryAfterUtc = null;
		current.Delay = null;
		Log(zone, current, reporter, "Reported", $"Room #{reporter.Location.Id}.");
		return report;
	}

	internal static void CompleteReports(IEconomicZone zone, long corpseId, bool collected)
	{
		foreach (var report in zone.Gameworld.LegalAuthorities.SelectMany(x => x.CorpseRecoveryReports)
			         .Where(x => x.Status is CorpseRecoveryReportStatus.Pending or CorpseRecoveryReportStatus.Assigned)
			         .Where(x => x.Corpse?.Id == corpseId).ToList())
		{
			if (collected) report.MarkCompleted();
			else report.MarkFailed();
		}
	}

	internal static bool UnderCareOfAnother(IGameItem corpse, ICharacter actor) =>
		corpse.EffectsOfType<Dragging.DragTarget>().Any(d => !d.Drag.CharacterDraggers.Contains(actor));

	internal static void StopDragging(IGameItem corpse)
	{
		foreach (var target in corpse.EffectsOfType<Dragging.DragTarget>().ToList())
		{
			target.Drag.CharacterOwner.RemoveEffect(target.Drag, true);
		}
	}

	internal static FuneralCase? ForCorpse(IGameItem corpse) =>
		CivilRegistry.For(corpse.Gameworld).All<FuneralCase>(CaseKind)
			.FirstOrDefault(x => x.CorpseId == corpse.Id);

	private static IEconomicZone? BurialOffice(ICharacter actor, ICharacter deceased) =>
		actor.Location is { } room && BurialService.Ground(actor, room) is { } ground &&
		actor.Gameworld.EconomicZones.Get(ground.ZoneId) is { } zone && IsEligible(zone, deceased)
			? zone
			: null;

	internal static bool CanBury(ICharacter actor, IGameItem corpse, out string reason)
	{
		reason = string.Empty;
		if (Deceased(corpse) is not { } deceased || corpse.AffectedBy<MorgueStoredCorpse>() ||
		    UnderCareOfAnother(corpse, actor) || CivilProtection.IsCourtHeld(corpse))
		{
			reason = "Only released, final remains in your care can be laid to rest.";
			return false;
		}

		var record = ForCorpse(corpse);
		var zone = record is null ? BurialOffice(actor, deceased) : actor.Gameworld.EconomicZones.Get(record.ZoneId);
		if (record is not null && (zone is null ||
		    record.CharacterId != CharacterInstanceIdentityComparer.IdentityId(deceased) ||
		    record.Status is FuneralStatus.Stored or FuneralStatus.RevivalReview or FuneralStatus.Ossuary || record.HasHold(zone)))
		{
			reason = "An outstanding custody or investigation order prevents this burial.";
			return false;
		}

		if (zone is not null && record?.HasVigil(zone) == true && !MayArrange(actor, zone, record))
		{
			reason = "A vigil is still in progress. The family or the mortuary can release the body.";
			return false;
		}

		if (corpse.GetItemType<ICorpse>()!.Body.ExternalItems.Any(CivilProtection.IsCourtHeld))
		{
			reason = "The court must first account for an exhibit on the body.";
			return false;
		}

		if (zone is not null && corpse.GetItemType<ICorpse>()!.Body.ExternalItems.Any() &&
		    (zone.MorgueStorageRoom is null || Office(zone)?.PhysicalZoneId != actor.Location.Zone.Id))
		{
			reason = "There is no receiving clerk here. Remove and account for the personal effects before burial.";
			return false;
		}

		return true;
	}

	internal static bool PrepareBurial(ICharacter actor, IGameItem corpse)
	{
		if (Deceased(corpse) is not { } deceased || !CanBury(actor, corpse, out _)) return false;
		StopDragging(corpse);
		var record = ForCorpse(corpse);
		var zone = record is null ? BurialOffice(actor, deceased) : actor.Gameworld.EconomicZones.Get(record.ZoneId);
		if (zone is null) return record is null;
		var estate = Estate.ForCharacterDeath(deceased, zone, corpse.Id);
		record ??= NewCase(zone, deceased, corpse.Id, estate);
		record.EstateId = estate?.Id ?? record.EstateId;
		if (!Strip(zone, record, deceased, estate, corpse))
		{
			return false;
		}

		LoanService.AfterCommit(() => CompleteReports(zone, corpse.Id, true));
		OpenProbate(estate);
		record.Status = FuneralStatus.Released;
		record.ReleasedTo = actor.Id;
		Log(zone, record, actor, "At graveside");
		return true;
	}

	internal static void RecordExhumation(ICharacter? actor, IGameItem corpse, long graveId)
	{
		if (ForCorpse(corpse) is not { Status: FuneralStatus.Interred } record || record.GraveId != graveId ||
		    corpse.Gameworld.EconomicZones.Get(record.ZoneId) is not { } zone) return;
		record.Status = FuneralStatus.Released;
		record.LastExhumedGraveId = graveId;
		record.GraveId = 0;
		record.ReleasedTo = actor?.Id ?? 0;
		Log(zone, record, actor, "Exhumed", $"Removed from grave #{graveId}.");
	}

	internal static string RegisterBurial(ICharacter actor, IGameItem corpse)
	{
		if (ForCorpse(corpse) is not { } record) return "Unidentified remains";
		if (actor.Gameworld.EconomicZones.Get(record.ZoneId) is not { } zone) return record.PublicName;
		record.GraveId = corpse.ContainedIn?.Id ?? 0;
		record.Status = FuneralStatus.Interred;
		record.Charity = false;
		record.InTransit = false;
		record.ActiveWorkId = 0;
		record.Delay = null;
		record.RetryAfterUtc = null;
		LoanService.AfterCommit(() => CompleteReports(zone, corpse.Id, true));
		Log(zone, record, actor, "Interred", $"Grave #{corpse.ContainedIn?.Id}, room #{actor.Location.Id}.");
		return record.PublicName;
	}
}
