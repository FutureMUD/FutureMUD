#nullable enable
using System;
using System.Linq;
using MudSharp.Character;
using MudSharp.Economy.Banking;
using MudSharp.Framework;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Civil;

public static partial class CourtService
{
	internal static long DaySeconds(CourtOffice office, IFuturemud world)
	{
		var clock = world.EconomicZones.Get(office.ZoneId)?.FinancialPeriodReferenceClock;
		return clock is null ? 0 : checked((long)clock.SecondsPerMinute * clock.MinutesPerHour * clock.HoursPerDay);
	}

	internal static bool Configure(ICharacter actor, long zoneId, long authorityId, long houseId,
		long officeRoomId, long courtRoomId, long storeRoomId, long accountId, long lawId, int noticeDays,
		out string message)
	{
		message = "";
		var world = actor.Gameworld;
		var zone = world.EconomicZones.Get(zoneId);
		var authority = world.LegalAuthorities.Get(authorityId);
		var house = world.AuctionHouses.Get(houseId);
		var account = world.BankAccounts.Get(accountId);
		var officeRoom = world.Rooms.Get(officeRoomId);
		var courtRoom = world.Rooms.Get(courtRoomId);
		var storeRoom = world.Rooms.Get(storeRoomId);
		if (!actor.IsAdministrator() || zone?.ControllingClan is null || authority is null || house is null ||
		    account is null || officeRoom is null || courtRoom is null || storeRoom is null ||
		    officeRoomId == courtRoomId || officeRoomId == storeRoomId || courtRoomId == storeRoomId ||
		    authority.CourtLocation?.Id != courtRoomId || !authority.Laws.Any(x => x.Id == lawId) ||
		    house.EconomicZone.Id != zoneId || account.Currency != zone.Currency ||
		    account.AccountStatus != BankAccountStatus.Active || !account.IsAccountOwner(zone.ControllingClan) ||
		    noticeDays < 1 || noticeDays > 365)
		{
			message = "Check the zone, authority, court, distinct office and store, house, treasury, law and notice period.";
			return false;
		}
		var old = Office(world, zoneId);
		if (old is not null && Exhibits(world).Any(x => x.ZoneId == zoneId && IsActive(x)))
		{
			message = "Resolve all active receipts before changing the court's locations or treasury.";
			return false;
		}
		var office = (old ?? new CourtOffice()) with
		{
			ZoneId = zoneId, AuthorityId = authorityId, HouseId = houseId, OfficeRoomId = officeRoomId,
			CourtRoomId = courtRoomId, StoreRoomId = storeRoomId, TreasuryAccountId = accountId, LawId = lawId
		};
		var day = DaySeconds(office, world);
		if (day <= 0) { message = "The zone has no usable calendar clock."; return false; }
		Save(world, office with { NoticeSeconds = checked(day * noticeDays) });
		message = $"Court services for economic zone #{zoneId} have been configured.";
		return true;
	}

	internal static bool ConfigureIds(ICharacter actor, long zoneId, string category, long[] ids, out string message)
	{
		message = "";
		var world = actor.Gameworld;
		var office = Office(world, zoneId);
		if (!actor.IsAdministrator() || office is null || ids.Any(x => x <= 0) || ids.Distinct().Count() != ids.Length)
		{
			message = "That court or list of IDs is invalid.";
			return false;
		}
		var authority = world.LegalAuthorities.Get(office.AuthorityId);
		var appointments = world.Clans.Where(x => !x.IsTemplate).SelectMany(x => x.Appointments)
			.GroupBy(x => x.Id).ToDictionary(x => x.Key, x => x.Count());
		var valid = category switch
		{
			"seize" or "consign" or "clerk" or "judge" or "senior" =>
				ids.All(id => appointments.TryGetValue(id, out var count) && count == 1),
			"protected" => authority is not null && ids.All(id => authority.LegalClasses.Any(x => x.Id == id)),
			"restricted" or "gamingtag" => ids.All(id => world.Tags.Get(id) is not null),
			"gamingproto" => ids.All(id => world.ItemProtos.Get(id) is not null),
			_ => false
		};
		if (!valid) { message = "The category or one of its IDs is invalid."; return false; }
		var updated = category switch
		{
			"seize" => office with { SeizureAppointmentIds = ids },
			"consign" => office with { ConsignmentAppointmentIds = ids },
			"clerk" => office with { ClerkAppointmentIds = ids },
			"judge" => office with { JudgeAppointmentIds = ids },
			"senior" => office with { SeniorJudgeAppointmentIds = ids },
			"protected" => office with { ProtectedLegalClassIds = ids },
			"restricted" => office with { RestrictedTagIds = ids },
			"gamingtag" => office with { GamingTagIds = ids },
			"gamingproto" => office with { GamingPrototypeIds = ids },
			_ => office
		};
		Save(world, updated);
		message = $"Updated {category} for court zone #{zoneId}.";
		return true;
	}

	internal static bool Appoint(ICharacter actor, long zoneId, long characterId, string role, int days,
		string reason, out string message)
	{
		message = "";
		var world = actor.Gameworld;
		var office = Office(world, zoneId);
		var now = office is null ? null : Now(world, office);
		if (!actor.IsAdministrator() || office is null || now is null ||
		    (actor.Location?.Id != office.OfficeRoomId && actor.Location?.Id != office.CourtRoomId) ||
		    world.TryGetCharacter(characterId, true) is null || role is not ("seize" or "consign" or "clerk" or "judge" or "senior") ||
		    days is < 1 or > 365 || string.IsNullOrWhiteSpace(reason))
		{
			message = "An administrator at the court must supply a valid character, role, period and reason.";
			return false;
		}
		var seconds = checked(DaySeconds(office, world) * days);
		if (seconds <= 0) { message = "The court has no usable clock."; return false; }
		var registry = Registry(world);
		var id = registry.All<CourtAppointment>(AppointmentKind).Select(x => x.Id).DefaultIfEmpty(0).Max() + 1;
		var appointment = new CourtAppointment
		{
			Id = id, ZoneId = zoneId, CharacterId = CharacterInstanceIdentityComparer.IdentityId(world.TryGetCharacter(characterId, true)!), Role = role, AppointedBy = actor.Id,
			Reason = reason, ExpiresAt = (new MudDateTime(now) + MudTimeSpan.FromSeconds(seconds)).GetDateTimeString()
		};
		registry.Put(zoneId, AppointmentKind, Key(id), appointment);
		message = $"Appointment #{id} has been recorded.";
		return true;
	}

	internal static bool Revoke(ICharacter actor, long appointmentId, string reason, out string message)
	{
		message = "";
		var registry = Registry(actor.Gameworld);
		var appointment = registry.All<CourtAppointment>(AppointmentKind).FirstOrDefault(x => x.Id == appointmentId);
		if (!actor.IsAdministrator() || appointment is null || appointment.Revoked || string.IsNullOrWhiteSpace(reason))
		{
			message = "That appointment cannot be revoked.";
			return false;
		}
		registry.Put(appointment.ZoneId, AppointmentKind, Key(appointment.Id), appointment with
		{
			Revoked = true, RevokedBy = actor.Id, RevocationReason = reason
		});
		message = $"Appointment #{appointment.Id} has been revoked.";
		return true;
	}
}
