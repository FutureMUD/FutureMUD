#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MudSharp.Character;
using MudSharp.Community;
using MudSharp.Database;
using MudSharp.Economy.Lending;
using MudSharp.Framework;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	private const string CouncilApplicationKind = "MunicipalCouncilApplication";
	private const string CouncilHoldingKind = "MunicipalCouncilHolding";
	private const string CouncilMotionKind = "MunicipalCouncilMotion";

	internal const string CouncilHelp = """
		municipal council status shows the roll and pending business.
		municipal council apply seat|<office> files an application at the public desk.
		municipal council sponsor <application> supports a candidate for a seat.
		municipal council appoint <application> <reason> offers a commission, or refuse <application> <reason>.
		municipal council accept <application> accepts an offer in person.
		municipal council result <application> privately checks your decision.
		municipal council leave <office> <running days> <reason> requests private leave.
		Use leave-review <number>, leave-decide <number> approve|refuse <reason>,
		or leave-end <number> to manage an approved leave or request.
		municipal council withdraw <application> and resign <office> relinquish a claim or office.
		municipal council review application <number> <reason> requests one fresh review.
		municipal council review roll <finding> records a councillor's daily review.
		municipal council motion priority market|provision|works, motion captain <application>,
		motion levy <reference>, motion reserve <reference> and motion budget <reference> put business on the roll.
		municipal council vote <motion> yes|no|abstain records a vote.
		municipal council commission <motion> lets the chair sign an approved captain’s commission.
		Staff can record a public endorsement with endorse <motion> <public reference>.
		""";

	/// <summary>Managed public rosters require the municipal procedures for changes.</summary>
	internal static bool ManagedClan(IFuturemud world, long clanId) =>
		clanId > 0 && Offices(world).Any(o => o.Council is not null &&
			(o.CivicClanId == clanId || o.CourtClanId == clanId || o.LordshipClanId == clanId));

	private static string CouncilKey(long id) => id.ToString(CultureInfo.InvariantCulture);
	private static IEnumerable<CouncilApplication> CouncilApplications(IFuturemud world, Municipality office) =>
		CivilRegistry.For(world).All<CouncilApplication>(CouncilApplicationKind).Where(x => x.ZoneId == office.ZoneId);
	private static IEnumerable<CouncilHolding> CouncilHoldings(IFuturemud world, Municipality office) =>
		CivilRegistry.For(world).All<CouncilHolding>(CouncilHoldingKind).Where(x => x.ZoneId == office.ZoneId);
	private static IEnumerable<CouncilMotion> CouncilMotions(IFuturemud world, Municipality office) =>
		CivilRegistry.For(world).All<CouncilMotion>(CouncilMotionKind).Where(x => x.ZoneId == office.ZoneId);

	private static long NextCouncilId(IEnumerable<long> ids) => checked(ids.DefaultIfEmpty(0).Max() + 1);
	private static void SaveCouncilApplication(IFuturemud world, Municipality office, CouncilApplication app) =>
		CivilRegistry.For(world).Put(office.ZoneId, CouncilApplicationKind, CouncilKey(app.Id), app);
	private static void SaveCouncilMotion(IFuturemud world, Municipality office, CouncilMotion motion) =>
		CivilRegistry.For(world).Put(office.ZoneId, CouncilMotionKind, CouncilKey(motion.Id), motion);
	private static string HoldingKey(long clanId, long appointmentId, long characterId) =>
		$"{clanId}:{appointmentId}:{characterId}";
	private static void SaveCouncilHolding(IFuturemud world, Municipality office, CouncilHolding holding) =>
		CivilRegistry.For(world).Put(office.ZoneId, CouncilHoldingKind,
			HoldingKey(holding.ClanId, holding.AppointmentId, holding.CharacterId), holding);
	private static void RemoveCouncilHolding(IFuturemud world, Municipality office, long clanId, long appointmentId, long characterId) =>
		CivilRegistry.For(world).Remove(office.ZoneId, CouncilHoldingKind, HoldingKey(clanId, appointmentId, characterId));

	private static IClanMembership? CouncilMember(IFuturemud world, long clanId, long characterId) =>
		world.Clans.Get(clanId)?.Memberships.FirstOrDefault(x => !x.IsArchivedMembership && x.MemberId == characterId);

	internal static bool IsCouncilSeat(Municipality office, IClanMembership? member) =>
		office.Council is { } p && member is { IsArchivedMembership: false } &&
		member.Clan.Id == office.CivicClanId && member.Rank.Id == p.CouncillorRankId &&
		member.Appointments.Any(x => x.Id == p.SeatId) &&
		member.MemberCharacter?.State.IsAlive() == true;

	internal static bool EligibleCouncilMember(ICharacter character, long appointmentId)
	{
		if (character?.Gameworld is not { } world || !CivilRegistry.For(world).HasRecords(CharterKind)) return true;
		var office = Offices(world).FirstOrDefault(x => x.Council?.ChairId == appointmentId);
		return office is null || EligibleChair(office, CouncilMember(world, office.CivicClanId,
			CharacterInstanceIdentityComparer.IdentityId(character)));
	}

	internal static bool EligibleChair(Municipality office, IClanMembership? member)
	{
		if (!IsCouncilSeat(office, member)) return false;
		var judge = office.Justice?.JudgeAppointmentId ?? office.Council!.Roles.GetValueOrDefault("deputy-podesta")?.AppointmentId ?? 0;
		return judge == 0 || !Holds(judge, member!.MemberCharacter!);
	}

	private static bool Holds(long appointmentId, ICharacter actor) =>
		appointmentId > 0 && actor.ClanMemberships.Any(x => !x.IsArchivedMembership &&
			x.Appointments.Any(a => a.Id == appointmentId)) && actor.State.IsAlive();

	private static bool AtCouncilDesk(Municipality office, ICharacter actor, long otherDesk = 0) =>
		actor.State.IsAble() && !actor.State.IsInStatis() && actor.Location is { } room &&
		(room.Id == office.DeskId || (otherDesk > 0 && room.Id == otherDesk) || office.CouncilRoomIds.Contains(room.Id));

	private static bool TryCouncilRole(Municipality office, string name, out string key, out MunicipalOfficeRule role)
	{
		key = "";
		role = null!;
		if (office.Council is null) return false;
		foreach (var item in office.Council.Roles)
		{
			if (!string.Equals(item.Key, name, StringComparison.OrdinalIgnoreCase)) continue;
			key = item.Key;
			role = item.Value;
			return true;
		}
		return false;
	}

	private static bool Due(IFuturemud world, string date, MudDateTime now) =>
		MudDateTime.TryParseStored(date, world, out var due, out _) && now >= due;

	private static string AfterGameDays(IFuturemud world, Municipality office, int days) =>
		(Date(world, office) + MudTimeSpan.FromDays(days)).GetDateTimeString();

	private static bool SeatApplicant(IFuturemud world, Municipality office, ICharacter actor)
	{
		if (actor.IsGuest || AnotherSeat(world, office, actor)) return false;
		var p = office.Council!;
		var membership = CouncilMember(world, office.CivicClanId, CharacterInstanceIdentityComparer.IdentityId(actor));
		if (membership is not null) return true;
		var authority = world.LegalAuthorities.Get(p.LegalAuthorityId);
		return authority is not null && authority.GetLegalClass(actor).Id == p.CitizenClassId;
	}

	private static bool QualifiedForRole(IFuturemud world, Municipality office, ICharacter actor,
		MunicipalOfficeRule rule, out string error)
	{
		error = "";
		if (actor.IsGuest || !actor.State.IsAlive()) { error = "The applicant is unable to serve."; return false; }
		var identity = CharacterInstanceIdentityComparer.IdentityId(actor);
		foreach (var (activity, days) in new[] { (rule.Qualification, rule.RequiredDays), (rule.AdditionalQualification, rule.AdditionalDays) })
		{
			if (days <= 0) continue;
			if (string.IsNullOrWhiteSpace(activity) || ActivityDays(world, office, identity, activity) < days)
			{
				error = $"Complete {days} separate game days of {activity} practice first.";
				return false;
			}
		}
		return true;
	}

	private static bool MayReplaceSeat(Municipality office, IClanMembership member)
	{
		var p = office.Council!;
		if (!p.RotatingNpcIds.Contains(member.MemberId) || !IsCouncilSeat(office, member) ||
		    member.MemberCharacter?.IsPlayerCharacter != false) return false;
		if (member.Appointments.Any(x => x.Id == p.ChairId || x.Id == p.DeputyId || x.Id == p.NotaryId)) return false;
		var chair = member.Clan.Appointments.FirstOrDefault(x => x.Id == p.ChairId);
		return chair is not null && !chair.Elections.Where(x => !x.IsFinalised)
			.Any(x => x.Nominees.Any(n => n.MemberId == member.MemberId));
	}

	private static IClanMembership? EligibleSeatReplacement(IFuturemud world, Municipality office)
	{
		var clan = world.Clans.Get(office.CivicClanId);
		return clan?.Memberships.Where(m => MayReplaceSeat(office, m))
			.OrderBy(m => Array.IndexOf(office.Council!.RotatingNpcIds, m.MemberId)).FirstOrDefault();
	}

	private static bool TryEnroll(IFuturemud world, IClan clan, ICharacter actor, long rankId,
		out IClanMembership? member, out string error)
	{
		member = null;
		error = "";
		var rank = clan.Ranks.FirstOrDefault(x => x.Id == rankId);
		if (rank is null) { error = "The office has no valid rank."; return false; }
		member = clan.Memberships.FirstOrDefault(x => x.MemberId == CharacterInstanceIdentityComparer.IdentityId(actor));
		if (member is { IsArchivedMembership: false }) return true;
		if (member is not null)
		{
			ClanMembership.Reactivate(member, actor, rank, rank.Paygrades.FirstOrDefault(), null);
			return true;
		}

		using (new FMDB())
		{
			var model = new MudSharp.Models.ClanMembership
			{
				CharacterId = CharacterInstanceIdentityComparer.IdentityId(actor),
				ClanId = clan.Id,
				RankId = rank.Id,
				PaygradeId = rank.Paygrades.FirstOrDefault()?.Id,
				PersonalName = actor.CurrentName.SaveToXml().ToString(),
				JoinDate = clan.Calendar.CurrentDate.GetDateString()
			};
			FMDB.Context.ClanMemberships.Add(model);
			FMDB.Context.SaveChanges();
			member = new ClanMembership(model, clan, world);
		}
		clan.Memberships.Add(member);
		actor.AddMembership(member);
		return true;
	}

	private static void RemoveSeat(IFuturemud world, Municipality office, IClanMembership member)
	{
		var p = office.Council!;
		var clan = member.Clan;
		CancelCouncilLeaves(world, office, clan.Id, p.SeatId, member.MemberId);
		var seat = clan.Appointments.First(x => x.Id == p.SeatId);
		foreach (var officeId in new[] { p.ChairId, p.DeputyId, p.NotaryId })
		{
			var appointment = clan.Appointments.FirstOrDefault(x => x.Id == officeId);
			if (appointment is null || !member.Appointments.Contains(appointment)) continue;
			foreach (var election in appointment.Elections.Where(x => !x.IsFinalised).ToList()) election.WithdrawNomination(member);
			var tracked = CouncilHoldings(world, office).FirstOrDefault(x => x.ClanId == clan.Id &&
				x.AppointmentId == officeId && x.CharacterId == member.MemberId);
			if (tracked is not null) EndHolding(world, office, tracked);
			else clan.DismissAppointment(member, appointment);
		}
		var holding = CouncilHoldings(world, office).FirstOrDefault(x => x.ClanId == clan.Id &&
			x.AppointmentId == seat.Id && x.CharacterId == member.MemberId);
		clan.DismissAppointment(member, seat);
		var civicRank = clan.Ranks.First(x => x.Id == p.CivicRankId);
		var previous = holding is null ? civicRank : clan.Ranks.FirstOrDefault(x => x.Id == holding.PreviousRankId) ?? civicRank;
		if (member.Rank.Id == p.CouncillorRankId &&
		    !member.Appointments.Any(x => x.MinimumRankToHold is { } rank && rank.RankNumber > previous.RankNumber))
		{
			if (holding?.JoinedForOffice == true && member.Appointments.Count == 0) clan.RemoveMembership(member);
			else clan.SetRank(member, previous);
		}
		RemoveCouncilHolding(world, office, clan.Id, p.SeatId, member.MemberId);
	}

	private static bool GrantSeat(IFuturemud world, Municipality office, ICharacter actor, long expectedOutgoingId, out string error)
	{
		error = "";
		var p = office.Council!;
		var clan = world.Clans.Get(office.CivicClanId);
		var seat = clan?.Appointments.FirstOrDefault(x => x.Id == p.SeatId);
		var rank = clan?.Ranks.FirstOrDefault(x => x.Id == p.CouncillorRankId);
		if (clan is null || seat is null || rank is null) { error = "The civic roll is unavailable."; return false; }
		var identity = CharacterInstanceIdentityComparer.IdentityId(actor);
		var member = CouncilMember(world, clan.Id, identity);
		var hadMembership = member is not null;
		var previousRank = member?.Rank.Id ?? 0;
		if (IsCouncilSeat(office, member)) { error = "You already sit on the council."; return false; }
		var count = clan.Memberships.Count(x => !x.IsArchivedMembership && x.Appointments.Contains(seat));
		var playerSeats = clan.Memberships.Count(x => !x.IsArchivedMembership && x.Appointments.Contains(seat) &&
			x.MemberCharacter?.IsPlayerCharacter == true);
		if (playerSeats >= p.SeatCapacity - p.ContinuingNpcIds.Length)
		{
			error = "All seats available to players are committed.";
			return false;
		}
		var seated = clan.Memberships.Where(x => !x.IsArchivedMembership && x.Appointments.Contains(seat)).ToList();
		var reserved = p.ContinuingNpcIds.Count(id => !seated.Any(x => x.MemberId == id));
		var needsReplacement = count + reserved >= p.SeatCapacity;
		var outgoing = needsReplacement ? seated.FirstOrDefault(x => x.MemberId == expectedOutgoingId && MayReplaceSeat(office, x)) : null;
		if (needsReplacement && outgoing is null) { error = "The seat named in the resolution is no longer available."; return false; }
		if (!TryEnroll(world, clan, actor, p.CivicRankId, out member, out error) || member is null) return false;
		if (outgoing is not null) RemoveSeat(world, office, outgoing);
		clan.SetRank(member, rank);
		member.AppointToPosition(seat);
		if (actor.IsPlayerCharacter)
			SaveCouncilHolding(world, office, new CouncilHolding
			{
				ZoneId = office.ZoneId, ClanId = clan.Id, AppointmentId = seat.Id,
					CharacterId = identity, Started = Seconds(world, office), JoinedForOffice = !hadMembership, PreviousRankId = previousRank,
					LastRelevantService = Seconds(world, office)
			});
		return true;
	}
}

internal static partial class MunicipalService
{
	private static bool TryGrantRole(IFuturemud world, Municipality office, string key, MunicipalOfficeRule rule,
		ICharacter applicant, long appointedBy, out string error)
	{
		error = "";
		if (rule.Reserved || !applicant.IsPlayerCharacter || !QualifiedForRole(world, office, applicant, rule, out error))
		{
			if (error.Length == 0) error = "This appointment is reserved.";
			return false;
		}
		var clan = world.Clans.Get(rule.ClanId);
		var appointment = clan?.Appointments.FirstOrDefault(x => x.Id == rule.AppointmentId);
		var rank = clan?.Ranks.FirstOrDefault(x => x.Id == rule.RankId);
		if (clan is null || appointment is null || rank is null || appointment.IsAppointedByElection)
		{
			error = "The appointment is not available through this route.";
			return false;
		}
		var identity = CharacterInstanceIdentityComparer.IdentityId(applicant);
		if (JudicialOfficeConflict(office, applicant, key))
		{
			error = "A judge must relinquish executive and enforcement offices before taking the bench.";
			return false;
		}
		var existing = CouncilMember(world, clan.Id, identity);
		if (HasOtherCommission(world, office, applicant))
		{
			error = "Relinquish your current public commission before taking another.";
			return false;
		}
		if (existing?.Appointments.Contains(appointment) == true)
		{
			error = "You already hold that appointment.";
			return false;
		}
		var holders = clan.Memberships.Where(x => !x.IsArchivedMembership && x.Appointments.Contains(appointment)).ToList();
		var control = clan.ExternalControls.FirstOrDefault(x => x.VassalClan.Id == clan.Id &&
			x.LiegeClan.Id == office.CivicClanId && x.ControlledAppointment.Id == appointment.Id);
		IClanMembership? outgoing = null;
		if (rule.RequiresCouncilVote)
		{
			// Only the Comune's existing commission can be replaced by a successful council motion.
			if (control is null || control.ControllingAppointment?.Id != office.Council!.ChairId)
			{
				error = "The civic commission is not configured.";
				return false;
			}
			outgoing = control.Appointees.FirstOrDefault();
			if (holders.Count(x => x.MemberId != outgoing?.MemberId) >= rule.Capacity)
			{
				error = "The civic commission no longer has a vacancy.";
				return false;
			}
		}
		else if (holders.Count >= rule.Capacity || !clan.FreePosition(appointment))
		{
			error = "The appointment is already filled.";
			return false;
		}
		if (holders.Count(x => x.MemberId != outgoing?.MemberId && x.MemberCharacter?.IsPlayerCharacter == true) >= rule.PcCapacity)
		{
			error = "All player places in that appointment are filled.";
			return false;
		}
		if (!TryOpenMunicipalPay(world, office, clan.Id, appointment.Id, identity, out error)) return false;
		var hadMembership = existing is not null;
		var previousRank = existing?.Rank.Id ?? 0;
		try
		{
			if (!TryEnroll(world, clan, applicant, rank.Id, out var member, out error) || member is null)
			{
				CloseMunicipalPay(world, office, clan.Id, appointment.Id, identity);
				return false;
			}
			if (member.Rank.RankNumber < rank.RankNumber) clan.SetRank(member, rank);
			if (outgoing is not null)
			{
				var oldHolding = CouncilHoldings(world, office).FirstOrDefault(x => x.ClanId == clan.Id &&
					x.AppointmentId == appointment.Id && x.CharacterId == outgoing.MemberId);
				if (oldHolding is not null) EndHolding(world, office, oldHolding);
				else
				{
					CloseMunicipalPay(world, office, clan.Id, appointment.Id, outgoing.MemberId);
					clan.DismissAppointment(outgoing, appointment);
				}
			}
			if (control is not null)
			{
				using (new FMDB())
				{
					var row = FMDB.Context.ExternalClanControls.Find(clan.Id, office.CivicClanId, appointment.Id)
					          ?? throw new InvalidOperationException("The civic commission is missing.");
					row.ExternalClanControlsAppointments.Add(new MudSharp.Models.ExternalClanControlsAppointment { CharacterId = identity });
					FMDB.Context.SaveChanges();
				}
				control.Appointees.Add(member);
			}
			member.AppointToPosition(appointment);
			SaveCouncilHolding(world, office, new CouncilHolding
			{
				ZoneId = office.ZoneId, ClanId = clan.Id, AppointmentId = appointment.Id,
				CharacterId = identity, Started = Seconds(world, office), EndsAt = (Date(world, office) + MudTimeSpan.FromMonths(office.Finance.Enabled ? office.Finance.ReserveMonths : 3)).GetDateTimeString(),
				JoinedForOffice = !hadMembership, PreviousRankId = previousRank, AppointedBy = appointedBy,
				LastRelevantService = Seconds(world, office)
			});
			return true;
		}
		catch
		{
			CloseMunicipalPay(world, office, clan.Id, appointment.Id, identity);
			throw;
		}
	}

	private static void EndHolding(IFuturemud world, Municipality office, CouncilHolding holding)
	{
		if (!CouncilHoldings(world, office).Any(x => x.ClanId == holding.ClanId &&
		    x.AppointmentId == holding.AppointmentId && x.CharacterId == holding.CharacterId)) return;
		CancelCouncilLeaves(world, office, holding.ClanId, holding.AppointmentId, holding.CharacterId);
		CloseMunicipalPay(world, office, holding.ClanId, holding.AppointmentId, holding.CharacterId);
		var clan = world.Clans.Get(holding.ClanId);
		var member = CouncilMember(world, holding.ClanId, holding.CharacterId);
		var appointment = clan?.Appointments.FirstOrDefault(x => x.Id == holding.AppointmentId);
		if (clan is not null && member is not null && appointment is not null && member.Appointments.Contains(appointment))
		{
			clan.DismissAppointment(member, appointment);
			if (!member.Appointments.Any())
			{
				if (holding.JoinedForOffice)
				{
					clan.RemoveMembership(member);
				}
				else if (clan.Ranks.FirstOrDefault(x => x.Id == holding.PreviousRankId) is { } previous)
				{
					var p = office.Council!;
					if (clan.Id == office.CivicClanId && previous.Id == p.CouncillorRankId)
						previous = clan.Ranks.FirstOrDefault(x => x.Id == p.CivicRankId) ?? previous;
					clan.SetRank(member, previous);
				}
			}
		}
		RemoveCouncilHolding(world, office, holding.ClanId, holding.AppointmentId, holding.CharacterId);
	}

	private static bool CanDecideRole(IFuturemud world, Municipality office, ICharacter actor, MunicipalOfficeRule role, CouncilApplication app)
	{
		if (app.ApplicantId == CharacterInstanceIdentityComparer.IdentityId(actor)) return false;
		if (app.ReviewOf > 0 && CouncilApplications(world, office).FirstOrDefault(x => x.Id == app.ReviewOf)?.DecisionBy ==
		    CharacterInstanceIdentityComparer.IdentityId(actor)) return false;
		return !CouncilOnLeave(world, office, CharacterInstanceIdentityComparer.IdentityId(actor)) &&
			AtCouncilDesk(office, actor, role.DeskId) &&
			(Holds(role.AppointerId, actor) || (Due(world, app.DueAt, Date(world, office)) && Holds(role.FallbackAppointmentId, actor)));
	}

	private static ICharacter? OnlineApplicant(IFuturemud world, Municipality office, CouncilApplication app, long deskId = 0)
	{
		var actor = world.Actors.Get(app.ApplicantId);
		return actor is { IsPlayerCharacter: true } && AtCouncilDesk(office, actor, deskId) ? actor : null;
	}

	private static void FileCouncilApplication(ICharacter actor, Municipality office, string name)
	{
		var world = actor.Gameworld;
		if (!actor.IsPlayerCharacter || !AtCouncilDesk(office, actor))
		{
			actor.OutputHandler.Send("File your application at the public desk.");
			return;
		}
		var identity = CharacterInstanceIdentityComparer.IdentityId(actor);
		var isSeat = string.Equals(name, "seat", StringComparison.OrdinalIgnoreCase);
		string key;
		if (isSeat)
		{
			key = "seat";
			if (!SeatApplicant(world, office, actor) || IsCouncilSeat(office, CouncilMember(world, office.CivicClanId, identity)))
			{
				actor.OutputHandler.Send("A council seat requires citizenship and you must not already sit.");
				return;
			}
		}
		else
		{
			if (!TryCouncilRole(office, name, out key, out var role) || role.Reserved || role.PcCapacity < 1)
			{
				actor.OutputHandler.Send("That office is unavailable for application.");
				return;
			}
			if (!QualifiedForRole(world, office, actor, role, out var error))
			{
				actor.OutputHandler.Send(error);
				return;
			}
			if (CouncilMember(world, role.ClanId, identity)?.Appointments.Any(x => x.Id == role.AppointmentId) == true)
			{
				actor.OutputHandler.Send("You already hold that office.");
				return;
			}
		}
		var apps = CouncilApplications(world, office).ToList();
		if (apps.Any(x => x.ApplicantId == identity && x.Role == key && x.Status is CouncilApplicationStatus.Pending or CouncilApplicationStatus.Offered))
		{
			actor.OutputHandler.Send("You already have a pending application for that office.");
			return;
		}
		if (key != "seat" && HasOtherCommission(world, office, actor))
		{
			actor.OutputHandler.Send("Relinquish your current public commission before applying for another.");
			return;
		}
		var app = new CouncilApplication
		{
			ZoneId = office.ZoneId, Id = NextCouncilId(apps.Select(x => x.Id)), ApplicantId = identity,
			Role = key, OpenedAt = Date(world, office).GetDateTimeString(),
			DueAt = AfterGameDays(world, office, office.Council!.DecisionDays), Status = CouncilApplicationStatus.Pending
		};
		SaveCouncilApplication(world, office, app);
		actor.OutputHandler.Send($"Application #{app.Id} for {key} has been entered. Check the roll for its decision.");
	}

	// Judge and executive/enforcement commissions must remain separate, including native
	// appointments that predate this service's holding records.
	internal static bool JudicialOfficeConflict(Municipality office, ICharacter actor, string proposedRole)
	{
		var p = office.Council!;
		if (!p.Roles.TryGetValue("deputy-podesta", out var judge)) return false;
		var holdsJudge = Holds(judge.AppointmentId, actor);
		if (proposedRole == "deputy-podesta")
		{
			var offices = p.Roles.Values.Select(x => x.AppointmentId)
				.Concat(new[] { p.ChairId, p.DeputyId, p.NotaryId }).ToHashSet();
			return actor.ClanMemberships.Where(x => !x.IsArchivedMembership)
				.SelectMany(x => x.Appointments).Any(a => a.Id != p.SeatId && a.Id != judge.AppointmentId &&
				    (offices.Contains(a.Id) || a.Clan.Id == office.CivicClanId ||
				     a.Clan.Id == office.CourtClanId || a.Clan.Id == office.LordshipClanId));
		}
		return holdsJudge;
	}

	private static ICharacter? ReviewApplicant(IFuturemud world, CouncilApplication app) =>
		world.Actors.Get(app.ApplicantId) ?? world.TryGetCharacter(app.ApplicantId, true);

	private static bool CanOfferRole(IFuturemud world, Municipality office, string key, MunicipalOfficeRule rule,
		ICharacter applicant, long exceptApplication, out string error)
	{
		error = "";
		if (rule.Reserved || !applicant.IsPlayerCharacter || !QualifiedForRole(world, office, applicant, rule, out error))
		{
			if (error.Length == 0) error = "This office is unavailable.";
			return false;
		}
		var id = CharacterInstanceIdentityComparer.IdentityId(applicant);
		if (JudicialOfficeConflict(office, applicant, key) ||
		    HasOtherCommission(world, office, applicant))
		{ error = "Relinquish the conflicting public commission first."; return false; }
		if (CouncilApplications(world, office).Any(x => x.Id != exceptApplication && x.ApplicantId == id &&
		    x.Status == CouncilApplicationStatus.Offered))
		{ error = "The applicant already has an outstanding offer."; return false; }
		var clan = world.Clans.Get(rule.ClanId);
		var appointment = clan?.Appointments.FirstOrDefault(x => x.Id == rule.AppointmentId);
		if (clan is null || appointment is null || appointment.IsAppointedByElection ||
		    !clan.Ranks.Any(x => x.Id == rule.RankId))
		{ error = "The appointment is unavailable."; return false; }
		var councilMember = CouncilMember(world, office.CivicClanId, id);
		var rank = clan.Ranks.First(x => x.Id == rule.RankId);
		if (IsCouncilSeat(office, councilMember) && clan.Id == office.CivicClanId &&
		    rank.RankNumber > councilMember!.Rank.RankNumber)
		{ error = "Relinquish your council seat before accepting a higher civic rank."; return false; }
		var holders = clan.Memberships.Where(x => !x.IsArchivedMembership && x.Appointments.Contains(appointment)).ToList();
		var offers = CouncilApplications(world, office).Count(x => x.Id != exceptApplication && x.Role == key &&
		    x.Status == CouncilApplicationStatus.Offered);
		var outgoing = rule.RequiresCouncilVote ? OutgoingCommission(world, office, rule) : 0;
		if (holders.Any(x => x.MemberId == id) ||
		    holders.Count(x => x.MemberId != outgoing && x.MemberCharacter?.IsPlayerCharacter == true) + offers >= rule.PcCapacity)
		{ error = "All player places are committed."; return false; }
		if (rule.RequiresCouncilVote)
		{
			if (holders.Count(x => x.MemberId != outgoing) + offers >= rule.Capacity)
			{ error = "All civic commissions are occupied."; return false; }
			if (!clan.ExternalControls.Any(x => x.VassalClan.Id == clan.Id && x.LiegeClan.Id == office.CivicClanId &&
			    x.ControlledAppointment.Id == appointment.Id && x.ControllingAppointment?.Id == office.Council!.ChairId))
			{ error = "The civic commission is unavailable."; return false; }
		}
		else if (holders.Count + offers >= rule.Capacity || !clan.FreePosition(appointment))
		{ error = "The appointment is already filled."; return false; }
		return CanOpenMunicipalPay(world, office, clan.Id, appointment.Id, id, out error);
	}

	private static bool CooptionSeatAvailable(IFuturemud world, Municipality office, long outgoingId, bool player)
	{
		var p = office.Council!;
		var clan = world.Clans.Get(office.CivicClanId);
		var seat = clan?.Appointments.FirstOrDefault(x => x.Id == p.SeatId);
		if (clan is null || seat is null) return false;
		var seated = clan.Memberships.Where(x => !x.IsArchivedMembership && x.Appointments.Contains(seat)).ToList();
		if (player && seated.Count(x => x.MemberCharacter?.IsPlayerCharacter == true) >= p.SeatCapacity - p.ContinuingNpcIds.Length)
			return false;
		var reserved = p.ContinuingNpcIds.Count(id => !seated.Any(x => x.MemberId == id));
		return seated.Count + reserved < p.SeatCapacity ||
		       seated.Any(x => x.MemberId == outgoingId && MayReplaceSeat(office, x));
	}

	private static bool OfferCouncilApplication(IFuturemud world, Municipality office, CouncilApplication app,
		long decisionBy, long motionId, long outgoingId, out string error, string reason = "Commission offered")
	{
		error = "";
		if (app.Status != CouncilApplicationStatus.Pending) { error = "That application is closed."; return false; }
		var applicant = ReviewApplicant(world, app);
		if (applicant is null || !applicant.IsPlayerCharacter || applicant.IsGuest || !applicant.State.IsAlive())
		{ error = "The applicant is unavailable."; return false; }
		if (app.Role == "seat")
		{
			if (motionId <= 0 || !CooptionSeatAvailable(world, office, outgoingId, true) ||
			    !CouncilMotions(world, office).Any(x => x.Id == motionId && x.Kind == "cooption" &&
			        x.Status == CouncilMotionStatus.Passed && !x.Executed && x.NomineeId == app.ApplicantId &&
			        x.Reference == CouncilKey(app.Id)) ||
			    !SeatApplicant(world, office, applicant) || !SeatQualification(world, office, app) ||
			    IsCouncilSeat(office, CouncilMember(world, office.CivicClanId, app.ApplicantId)))
			{ error = "The applicant no longer qualifies for a seat."; return false; }
			if (CouncilApplications(world, office).Any(x => x.ApplicantId == app.ApplicantId && x.Status == CouncilApplicationStatus.Offered))
			{ error = "The applicant already has an outstanding offer."; return false; }
		}
		else if (!TryCouncilRole(office, app.Role, out _, out var rule) ||
		         (rule.RequiresCouncilVote && motionId <= 0) ||
		         !CanOfferRole(world, office, app.Role, rule, applicant, app.Id, out error))
		{
			if (error.Length == 0) error = "That commission is unavailable.";
			return false;
		}
		SaveCouncilApplication(world, office, app with
		{
			Status = CouncilApplicationStatus.Offered, DecisionBy = decisionBy, OfferMotionId = motionId,
			OutgoingId = outgoingId, OfferedAt = Date(world, office).GetDateTimeString(),
			OfferExpiresAt = AfterGameDays(world, office, office.Council!.OfferDays), Reason = reason
		});
		world.Actors.Get(app.ApplicantId)?.OutputHandler.Send($"A commission is offered for {app.Role}. Accept at the public desk with municipal council accept {app.Id}.");
		Notice(world, office, $"Application #{app.Id} for {app.Role} has been offered. Reason: {reason}");
		return true;
	}

	private static void AcceptCouncilOffer(ICharacter actor, Municipality office, StringStack args)
	{
		var world = actor.Gameworld;
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		if (!actor.IsPlayerCharacter || actor.IsGuest || !AtCouncilDesk(office, actor) ||
		    !long.TryParse(args.PopSpeech(), out var appId) || !args.IsFinished ||
		    CouncilApplications(world, office).FirstOrDefault(x => x.Id == appId && x.ApplicantId == id &&
		        x.Status == CouncilApplicationStatus.Offered) is not { } app)
		{ actor.OutputHandler.Send("Choose your outstanding offer at the public desk."); return; }
		if (Due(world, app.OfferExpiresAt, Date(world, office)))
		{ actor.OutputHandler.Send("That offer has expired."); return; }
		var problem = "The application has changed.";
		var accepted = LoanService.GuardedTransaction(world, () =>
		{
			if (CouncilApplications(world, office).FirstOrDefault(x => x.Id == app.Id) != app) return false;
			if (app.Role == "seat")
			{
				var motion = CouncilMotions(world, office).FirstOrDefault(x => x.Id == app.OfferMotionId &&
				    x.Kind == "cooption" && x.Status == CouncilMotionStatus.Passed && !x.Executed &&
				    x.NomineeId == id && x.Reference == CouncilKey(app.Id));
				if (motion is null || !CooptionSeatAvailable(world, office, app.OutgoingId, true) ||
				    !SeatApplicant(world, office, actor) || !SeatQualification(world, office, app))
				{ problem = "The co-option is no longer valid."; return false; }
				EnlistCouncilRoll(world, world.Clans.Get(office.CivicClanId)!, actor, app.OutgoingId);
				if (!GrantSeat(world, office, actor, app.OutgoingId, out var error))
				{ problem = error; return false; }
				SaveCouncilMotion(world, office, motion with { Executed = true });
			}
			else
			{
				if (!TryCouncilRole(office, app.Role, out _, out var rule) ||
				    !AtCouncilDesk(office, actor, rule.DeskId) ||
				    !CanOfferRole(world, office, app.Role, rule, actor, app.Id, out var error))
				{ problem = "The office or its qualification is no longer available."; return false; }
				if (!rule.RequiresCouncilVote)
				{
					var authority = world.Actors.Get(app.DecisionBy) ?? world.TryGetCharacter(app.DecisionBy, true);
					if (authority is null || CouncilOnLeave(world, office, app.DecisionBy) || !(Holds(rule.AppointerId, authority) ||
					    (Due(world, app.DueAt, Date(world, office)) && Holds(rule.FallbackAppointmentId, authority))))
					{ problem = "The authorising office has changed. Request a fresh offer."; return false; }
				}
				if (rule.RequiresCouncilVote && (app.OutgoingId != OutgoingCommission(world, office, rule) ||
				    !IsSigningChair(world, office, app.DecisionBy)))
				{ problem = "The chair or the outgoing commission has changed. A new warrant is needed."; return false; }
				if (rule.RequiresCouncilVote && !CouncilMotions(world, office).Any(x => x.Id == app.OfferMotionId &&
				    x.Kind == "captain" && x.Status == CouncilMotionStatus.Passed && !x.Executed &&
				    x.NomineeId == id && x.Reference == CouncilKey(app.Id)))
				{ problem = "The council commission is no longer valid."; return false; }
				EnlistCouncilRoll(world, world.Clans.Get(rule.ClanId)!, actor, app.OutgoingId);
				if (!TryGrantRole(world, office, app.Role, rule, actor, app.DecisionBy, out error))
				{ problem = error; return false; }
				if (app.OfferMotionId > 0 && CouncilMotions(world, office).FirstOrDefault(x => x.Id == app.OfferMotionId) is { } motion)
					SaveCouncilMotion(world, office, motion with { Executed = true });
			}
			SaveCouncilApplication(world, office, app with { Status = CouncilApplicationStatus.Granted, Reason = "Offer accepted" });
			return true;
		}, _ => CivilRegistry.For(world).GetFresh<CouncilApplication>(office.ZoneId, CouncilApplicationKind,
			CouncilKey(app.Id))?.Status == CouncilApplicationStatus.Granted);
		if (!accepted)
		{
			actor.OutputHandler.Send(problem);
			return;
		}
		actor.OutputHandler.Send($"Your commission as {app.Role} has been recorded.");
		Notice(world, office, $"Application #{app.Id} for {app.Role} has been accepted.");
	}

	private static bool ProcessCouncilApplication(IFuturemud world, Municipality office, CouncilApplication app,
		long decisionBy, out string error, string reason = "Standing warrant, earliest qualified application")
	{
		error = "";
		if (app.Role == "seat" || !TryCouncilRole(office, app.Role, out _, out var rule) || rule.Reserved || rule.RequiresCouncilVote)
		{ error = "That office requires a different procedure."; return false; }
		return OfferCouncilApplication(world, office, app, decisionBy, 0, 0, out error, reason);
	}
}


internal static partial class MunicipalService
{
	/// <summary>Last approved ordinary spending priority. Each underlying order still needs its own warrant.</summary>
	internal static string CouncilPriority(IFuturemud world, Municipality office) =>
		CouncilMotions(world, office).Where(x => x.Status == CouncilMotionStatus.Passed && x.Kind == "priority")
			.OrderByDescending(x => x.Id).Select(x => x.Subject).FirstOrDefault() ?? "works";

	private static void OpenCouncilMotion(ICharacter actor, Municipality office, StringStack args)
	{
		var world = actor.Gameworld;
		if (!AtCouncilDesk(office, actor) || !IsCouncilSeat(office, CouncilMember(world, office.CivicClanId,
			    CharacterInstanceIdentityComparer.IdentityId(actor))))
		{
			actor.OutputHandler.Send("Only a seated councillor at the council desk may move business.");
			return;
		}
		var kind = args.PopSpeech().ToLowerInvariant();
		var reference = args.SafeRemainingArgument.Trim();
		long nominee = 0;
		string subject;
		switch (kind)
		{
			case "priority":
				subject = reference.ToLowerInvariant();
				if (subject is not ("market" or "provision" or "works"))
				{
					actor.OutputHandler.Send("Choose market, provision or works.");
					return;
				}
				break;
			case "captain":
				if (!long.TryParse(reference, out var appId) ||
				    CouncilApplications(world, office).FirstOrDefault(x => x.Id == appId && x.Status == CouncilApplicationStatus.Pending) is not { } application ||
				    !TryCouncilRole(office, application.Role, out _, out var role) || !role.RequiresCouncilVote)
				{
					actor.OutputHandler.Send("Name a pending application for the civic commission.");
					return;
				}
				nominee = application.ApplicantId;
				subject = application.Role;
				reference = CouncilKey(application.Id);
				break;
			case "budget":
				if (!ValidCouncilBudgetReference(reference, office.Finance.OrderCaps.Keys))
				{
					actor.OutputHandler.Send("Use budget <source category>:<target category>:<whole base units>.");
					return;
				}
				subject = reference;
				break;
			case "levy":
			case "reserve":
				if (!ValidFinancialReference(office, kind, reference))
				{
					actor.OutputHandler.Send(kind == "reserve"
						? "Use reserve <source clan ID>:<target clan ID>:<base units>."
						: "Use levy <target clan ID>:<base units>.");
					return;
				}
				subject = reference;
				break;
			default:
				actor.OutputHandler.Send("Move priority, captain, levy, reserve or budget.");
				return;
		}
		var motions = CouncilMotions(world, office).ToList();
		if (motions.Any(x => x.Status == CouncilMotionStatus.Open && x.Kind == kind))
		{
			actor.OutputHandler.Send("That kind of business already has an open motion.");
			return;
		}
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		var motion = new CouncilMotion
		{
			ZoneId = office.ZoneId, Id = NextCouncilId(motions.Select(x => x.Id)), ProposerId = id,
			Kind = kind, Subject = subject, Reference = reference, NomineeId = nominee,
			Extraordinary = kind is not ("priority" or "budget"), OpenedAt = Date(world, office).GetDateTimeString(),
			DueAt = AfterGameDays(world, office, office.Council!.DecisionDays), Votes = new Dictionary<long, int> { [id] = 1 }
		};
		SaveCouncilMotion(world, office, motion);
		Credit(actor, office, "council-service");
		Notice(world, office, $"Council motion #{motion.Id} opened for {kind} {subject}. Votes close in {office.Council.DecisionDays.ToString("N0", actor)} game days.");
		actor.OutputHandler.Send($"Your motion #{motion.Id} is on the roll.");
	}

	private static void VoteCouncilMotion(ICharacter actor, Municipality office, StringStack args)
	{
		var world = actor.Gameworld;
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		if (!AtCouncilDesk(office, actor) || !IsCouncilSeat(office, CouncilMember(world, office.CivicClanId, id)))
		{
			actor.OutputHandler.Send("Only seated councillors at the council desk may vote.");
			return;
		}
		if (!long.TryParse(args.PopSpeech(), out var motionId) ||
		    CouncilMotions(world, office).FirstOrDefault(x => x.Id == motionId) is not { } motion ||
		    motion.Status != CouncilMotionStatus.Open || Due(world, motion.DueAt, Date(world, office)))
		{
			actor.OutputHandler.Send("That motion is not open.");
			return;
		}
		var choice = args.PopSpeech().ToLowerInvariant() switch { "yes" => 1, "no" => -1, "abstain" => 0, _ => 2 };
		if (choice == 2 || !args.IsFinished || motion.NomineeId == id || motion.OutgoingId == id)
		{
			actor.OutputHandler.Send("Vote yes, no or abstain. A nominee must abstain on their own commission.");
			return;
		}
		var votes = new Dictionary<long, int>(motion.Votes) { [id] = choice };
		SaveCouncilMotion(world, office, motion with { Votes = votes });
		Credit(actor, office, "council-service");
		actor.OutputHandler.Send($"Your vote on motion #{motion.Id} is recorded.");
	}

	private static void EndorseCouncilMotion(ICharacter actor, Municipality office, long motionId, string reference)
	{
		var world = actor.Gameworld;
		if (!actor.IsAdministrator() || !actor.IsPlayerCharacter || string.IsNullOrWhiteSpace(reference) || reference.Length > 160)
		{
			actor.OutputHandler.Send("A staff member must supply a public reference for the endorsement.");
			return;
		}
		var motion = CouncilMotions(world, office).FirstOrDefault(x => x.Id == motionId);
		if (motion is null || !motion.Extraordinary || motion.Status != CouncilMotionStatus.Open ||
		    Due(world, motion.DueAt, Date(world, office)))
		{
			actor.OutputHandler.Send("That extraordinary motion is not open.");
			return;
		}
		SaveCouncilMotion(world, office, motion with
		{
			EndorsedBy = CharacterInstanceIdentityComparer.IdentityId(actor),
			EndorsedAt = Date(world, office).GetDateTimeString(), EndorsementReference = reference
		});
		Notice(world, office, $"Public endorsement recorded for motion #{motionId}, reference {reference}.");
		actor.OutputHandler.Send("The endorsement has been recorded.");
	}

	private static void CloseCouncilMotion(IFuturemud world, Municipality office, CouncilMotion motion)
	{
		var clan = world.Clans.Get(office.CivicClanId);
		if (clan is null) return;
		var seats = clan.Memberships.Where(x => IsCouncilSeat(office, x)).ToList();
		var votes = new Dictionary<long, int>(motion.Votes);
		foreach (var seat in seats.Where(x => x.MemberCharacter?.IsPlayerCharacter == false))
		{
			if (seat.MemberId == motion.NomineeId) continue;
			if (!votes.ContainsKey(seat.MemberId))
				votes[seat.MemberId] = seat.MemberId == motion.OutgoingId ? 0 :
					motion.Kind is "cooption" or "idle-seat" ? 1 : motion.Extraordinary && motion.EndorsedBy > 0 ? 1 : 0;
		}
		// Discard votes from people no longer seated, and any conflicted nominee.
		var eligible = seats.Select(x => x.MemberId).ToHashSet();
		var cast = votes.Where(x => eligible.Contains(x.Key) && x.Key != motion.NomineeId).ToList();
		var passed = motion.Extraordinary
			? CouncilVotePasses(true, cast.Select(x => x.Value), office.Council!.OrdinaryQuorum, office.Council.ExtraordinaryThreshold)
			: CouncilVotePasses(false, cast.Select(x => x.Value), office.Council!.OrdinaryQuorum, office.Council.ExtraordinaryThreshold);
		var outcome = passed ? "Carried" : "Failed";
		SaveCouncilMotion(world, office, motion with
		{
			Status = passed ? CouncilMotionStatus.Passed : CouncilMotionStatus.Failed,
			Votes = votes, Outcome = outcome, ResolvedAt = Date(world, office).GetDateTimeString()
		});
		Notice(world, office, $"Council motion #{motion.Id} for {motion.Kind} {motion.Subject} has {outcome.ToLowerInvariant()}.");
	}

	private static long OutgoingCommission(IFuturemud world, Municipality office, MunicipalOfficeRule role) =>
		world.Clans.Get(role.ClanId)?.ExternalControls.FirstOrDefault(x => x.VassalClan.Id == role.ClanId &&
			x.LiegeClan.Id == office.CivicClanId && x.ControlledAppointment.Id == role.AppointmentId &&
			x.ControllingAppointment?.Id == office.Council!.ChairId)?.Appointees.FirstOrDefault()?.MemberId ?? 0;

	private static bool IsSigningChair(IFuturemud world, Municipality office, long id)
	{
		var member = CouncilMember(world, office.CivicClanId, id);
		return EligibleChair(office, member) && member!.Appointments.Any(x => x.Id == office.Council!.ChairId) &&
		       !CouncilOnLeave(world, office, id);
	}

	private static void SignCaptainMotion(ICharacter actor, Municipality office, StringStack args)
	{
		var world = actor.Gameworld;
		if (!AtCouncilDesk(office, actor) || !long.TryParse(args.PopSpeech(), out var number) ||
		    !args.IsFinished || !IsSigningChair(world, office, CharacterInstanceIdentityComparer.IdentityId(actor)) ||
		    CouncilMotions(world, office).FirstOrDefault(x => x.Id == number && x.Kind == "captain" &&
		        x.Status == CouncilMotionStatus.Passed && !x.Executed) is not { } motion)
		{
			actor.OutputHandler.Send("Only the seated chair can commission a captain under a passed motion at the council desk.");
			return;
		}
		ExecuteCaptainMotion(world, office, motion, actor);
	}

	private static void ExecuteCaptainMotion(IFuturemud world, Municipality office, CouncilMotion motion,
		ICharacter? signingChair = null)
	{
		if (motion.Status != CouncilMotionStatus.Passed || motion.Executed || motion.Kind != "captain" ||
		    !long.TryParse(motion.Reference, out var id)) return;
		var app = CouncilApplications(world, office).FirstOrDefault(x => x.Id == id && x.Status == CouncilApplicationStatus.Pending);
		if (app is null || app.ApplicantId != motion.NomineeId || !TryCouncilRole(office, app.Role, out _, out var role) ||
		    !role.RequiresCouncilVote) return;
		var chair = world.Clans.Get(office.CivicClanId)?.Memberships.FirstOrDefault(x =>
			!x.IsArchivedMembership && x.Appointments.Any(y => y.Id == office.Council!.ChairId));
		if (chair?.MemberCharacter is not { } officer || !officer.State.IsAble() ||
		    !IsSigningChair(world, office, chair.MemberId) || chair.MemberId == motion.NomineeId ||
		    (signingChair is null ? officer.IsPlayerCharacter :
			    chair.MemberId != CharacterInstanceIdentityComparer.IdentityId(signingChair))) return;
		var outgoing = OutgoingCommission(world, office, role);
		if (OfferCouncilApplication(world, office, app, chair.MemberId, motion.Id, outgoing, out var error, $"Council motion #{motion.Id}"))
		{
			Notice(world, office, $"The chair has offered the civic commission authorised by motion #{motion.Id}.");
			signingChair?.OutputHandler.Send("Your signed commission awaits the applicant’s acceptance.");
			if (signingChair is not null) Credit(signingChair, office, "commission-review");
		}
		else signingChair?.OutputHandler.Send(error);
	}

	/// <summary>Call after the referenced council warrant has committed successfully.</summary>
	internal static void MarkCouncilMandateUsed(IFuturemud world, Municipality office, long motionId)
	{
		var motion = CouncilMotions(world, office).FirstOrDefault(x => x.Id == motionId);
		if (motion is null || motion.Status != CouncilMotionStatus.Passed || motion.Executed) return;
		SaveCouncilMotion(world, office, motion with { Executed = true });
	}
}


internal static partial class MunicipalService
{
	internal static bool CouncilMandate(IFuturemud world, Municipality office, string kind, string reference, out long motionId)
	{
		motionId = 0;
		if (kind is not ("levy" or "reserve" or "budget") || string.IsNullOrWhiteSpace(reference)) return false;
		var now = Date(world, office);
		var start = FinancePeriod(office, now);
		var motion = CouncilMotions(world, office)
			.Where(x => x.Kind == kind && x.Reference == reference && CurrentFinanceMandate(world, x, start, now))
			.MinBy(x => x.Id);
		if (motion is null) return false;
		motionId = motion.Id;
		return true;
	}

	private static void RestoreCouncilRoll(IFuturemud world, Municipality office)
	{
		var p = office.Council!;
		var clan = world.Clans.Get(office.CivicClanId);
		var seat = clan?.Appointments.FirstOrDefault(x => x.Id == p.SeatId);
		if (clan is null || seat is null) return;
		var seated = clan.Memberships.Where(x => !x.IsArchivedMembership && x.Appointments.Contains(seat)).ToList();
		var reserved = p.ContinuingNpcIds.Count(id => !seated.Any(x => x.MemberId == id));
		if (seated.Count + reserved >= p.SeatCapacity) return;
		var apps = CouncilApplications(world, office).ToList();
		foreach (var id in p.RotatingNpcIds)
		{
			var member = CouncilMember(world, clan.Id, id);
			if (member?.MemberCharacter is not { IsPlayerCharacter: false } npc || !npc.State.IsAlive() ||
			    member.Appointments.Contains(seat) || apps.Any(x => x.ApplicantId == id && x.Role == "seat" &&
			        x.Status == CouncilApplicationStatus.Pending)) continue;
			var app = new CouncilApplication
			{
				ZoneId = office.ZoneId, Id = NextCouncilId(apps.Select(x => x.Id)), ApplicantId = id,
				Role = "seat", OpenedAt = Date(world, office).GetDateTimeString(),
				DueAt = AfterGameDays(world, office, p.DecisionDays), Status = CouncilApplicationStatus.Pending
			};
			SaveCouncilApplication(world, office, app);
			return;
		}
	}

	private static bool SeatQualification(IFuturemud world, Municipality office, CouncilApplication app) =>
		(office.Council!.RotatingNpcIds.Contains(app.ApplicantId) &&
		 CouncilMember(world, office.CivicClanId, app.ApplicantId)?.MemberCharacter?.IsPlayerCharacter == false) ||
		ServiceDays(world, office, app.ApplicantId) >= office.Council.SeatServiceDays ||
		(app.SponsorId > 0 && IsCouncilSeat(office, CouncilMember(world, office.CivicClanId, app.SponsorId)));

	private static ICharacter? CouncilSeatApplicant(IFuturemud world, Municipality office, CouncilApplication app)
	{
		if (office.Council!.RotatingNpcIds.Contains(app.ApplicantId))
		{
			var npc = CouncilMember(world, office.CivicClanId, app.ApplicantId)?.MemberCharacter;
			return npc is { IsPlayerCharacter: false } && npc.State.IsAlive() ? npc : null;
		}
		return ReviewApplicant(world, app);
	}

	private static void OpenCooption(IFuturemud world, Municipality office, CouncilApplication app, MudDateTime now)
	{
		if (!SeatQualification(world, office, app) || CouncilSeatApplicant(world, office, app) is not { } applicant ||
		    !SeatApplicant(world, office, applicant)) return;
		var motions = CouncilMotions(world, office).ToList();
		// One co-option at a time keeps the outgoing seat and filing order unambiguous.
		if (motions.Any(x => x.Kind == "cooption" && (x.Status == CouncilMotionStatus.Open ||
			(x.Status == CouncilMotionStatus.Passed && !x.Executed)))) return;
		var clan = world.Clans.Get(office.CivicClanId);
		var p = office.Council!;
		var seat = clan?.Appointments.FirstOrDefault(x => x.Id == p.SeatId);
		if (clan is null || seat is null) return;
		var seated = clan.Memberships.Where(x => !x.IsArchivedMembership && x.Appointments.Contains(seat)).ToList();
		if (applicant.IsPlayerCharacter && seated.Count(x => x.MemberCharacter?.IsPlayerCharacter == true) >=
		    p.SeatCapacity - p.ContinuingNpcIds.Length) return;
		var reserved = p.ContinuingNpcIds.Count(id => !seated.Any(x => x.MemberId == id));
		if (CouncilApplications(world, office).Any(x => x.ApplicantId == app.ApplicantId && x.Status == CouncilApplicationStatus.Offered)) return;
		var outgoing = seated.Count + reserved >= p.SeatCapacity ? EligibleSeatReplacement(world, office) : null;
		if (seated.Count + reserved >= p.SeatCapacity && outgoing is null) return;
		var motion = new CouncilMotion
		{
			ZoneId = office.ZoneId, Id = NextCouncilId(motions.Select(x => x.Id)), ProposerId = app.ApplicantId,
			Kind = "cooption", Subject = $"Council Seat application #{app.Id}", Reference = CouncilKey(app.Id),
			NomineeId = app.ApplicantId, OutgoingId = outgoing?.MemberId ?? 0,
			OpenedAt = now.GetDateTimeString(), DueAt = AfterGameDays(world, office, p.DecisionDays)
		};
		SaveCouncilMotion(world, office, motion);
		var seatName = outgoing?.PersonalName.GetName(MudSharp.Character.Name.NameStyle.FullName) ?? "a vacant seat";
		var candidate = applicant.PersonalName.GetName(MudSharp.Character.Name.NameStyle.FullName);
		Notice(world, office, $"Council motion #{motion.Id} proposes {candidate} for the seat of {seatName} under application #{app.Id}.");
	}

	private static void ExecuteCooption(IFuturemud world, Municipality office, CouncilMotion motion)
	{
		if (motion.Status != CouncilMotionStatus.Passed || motion.Executed || motion.Kind != "cooption" ||
		    !long.TryParse(motion.Reference, out var appId)) return;
		var app = CouncilApplications(world, office).FirstOrDefault(x => x.Id == appId && x.Status == CouncilApplicationStatus.Pending);
		if (app is null || app.ApplicantId != motion.NomineeId)
		{
			// A pending offer still owns its motion until the player accepts or it expires.
			if (!CouncilApplications(world, office).Any(x => x.Id == appId &&
			    x.Status == CouncilApplicationStatus.Offered && x.OfferMotionId == motion.Id))
				SaveCouncilMotion(world, office, motion with { Status = CouncilMotionStatus.Cancelled, Outcome = "Application unavailable" });
			return;
		}
		var applicant = CouncilSeatApplicant(world, office, app);
		if (applicant is null || !SeatApplicant(world, office, applicant) || !SeatQualification(world, office, app))
		{
			SaveCouncilApplication(world, office, app with { Status = CouncilApplicationStatus.Refused,
				Reason = "The sponsor, qualification or eligibility changed before the seat could be offered." });
			CancelApplicationMotions(world, office, app.Id);
			return;
		}
		if (applicant.IsPlayerCharacter)
		{
			if (!OfferCouncilApplication(world, office, app, motion.ProposerId, motion.Id, motion.OutgoingId, out var error, $"Co-option motion #{motion.Id}"))
			{
				SaveCouncilApplication(world, office, app with { Status = CouncilApplicationStatus.Refused, Reason = error });
				CancelApplicationMotions(world, office, app.Id);
			}
			return;
		}
		if (!GrantSeat(world, office, applicant, motion.OutgoingId, out var failure))
		{
			SaveCouncilApplication(world, office, app with { Status = CouncilApplicationStatus.Refused, Reason = failure });
			CancelApplicationMotions(world, office, app.Id);
			return;
		}
		SaveCouncilApplication(world, office, app with { Status = CouncilApplicationStatus.Granted, DecisionBy = motion.ProposerId, Reason = $"Co-option motion #{motion.Id}" });
		SaveCouncilMotion(world, office, motion with { Executed = true });
		Notice(world, office, $"Council motion #{motion.Id} has been entered on the roll.");
	}

	private static void ProcessDueCouncilApplications(IFuturemud world, Municipality office, MudDateTime now)
	{
		var p = office.Council!;
		foreach (var offer in CouncilApplications(world, office).Where(x => x.Status == CouncilApplicationStatus.Offered).ToList())
		{
			if (Due(world, offer.OfferExpiresAt, now))
			{
				SaveCouncilApplication(world, office, offer with { Status = CouncilApplicationStatus.Expired, Reason = "Offer expired" });
				CancelApplicationMotions(world, office, offer.Id);
				continue;
			}
			var applicant = ReviewApplicant(world, offer);
			if (applicant is null || !applicant.State.IsAlive())
			{
				SaveCouncilApplication(world, office, offer with { Status = CouncilApplicationStatus.Cancelled, Reason = "Applicant unavailable" });
				CancelApplicationMotions(world, office, offer.Id);
				continue;
			}
			if (offer.Role == "seat")
			{
				if (SeatQualification(world, office, offer) && SeatApplicant(world, office, applicant) &&
				    CooptionSeatAvailable(world, office, offer.OutgoingId, true)) continue;
				SaveCouncilApplication(world, office, offer with { Status = CouncilApplicationStatus.Refused, Reason = "The named seat is no longer available" });
				CancelApplicationMotions(world, office, offer.Id);
				continue;
			}
			if (!TryCouncilRole(office, offer.Role, out _, out var role) || role.Reserved)
			{
				SaveCouncilApplication(world, office, offer with { Status = CouncilApplicationStatus.Cancelled, Reason = "Office unavailable" });
				CancelApplicationMotions(world, office, offer.Id);
				continue;
			}
			if (role.RequiresCouncilVote) continue;
			var authority = world.Actors.Get(offer.DecisionBy) ?? world.TryGetCharacter(offer.DecisionBy, true);
			if (authority is not null && (Holds(role.AppointerId, authority) ||
			    (Due(world, offer.DueAt, now) && Holds(role.FallbackAppointmentId, authority)))) continue;
			SaveCouncilApplication(world, office, offer with
			{
				Status = CouncilApplicationStatus.Pending, DecisionBy = 0, OfferedAt = "", OfferExpiresAt = "",
				Reason = "Authorising office changed; awaiting a fresh decision"
			});
		}
		foreach (var app in CouncilApplications(world, office).Where(x => x.Status == CouncilApplicationStatus.Pending)
			         .OrderBy(x => x.Id).ToList())
		{
			if (MudDateTime.TryParseStored(app.OpenedAt, world, out var opened, out _) &&
			    now >= opened + MudTimeSpan.FromDays(p.ApplicationExpiryDays))
			{
				SaveCouncilApplication(world, office, app with { Status = CouncilApplicationStatus.Expired, Reason = "Application expired" });
				CancelApplicationMotions(world, office, app.Id);
				continue;
			}
			if (app.Role == "seat")
			{
				var motion = CouncilMotions(world, office).LastOrDefault(x => x.Kind == "cooption" && x.Reference == CouncilKey(app.Id));
				if (motion is null) OpenCooption(world, office, app, now);
				else if (motion.Status == CouncilMotionStatus.Failed || motion.Status == CouncilMotionStatus.Cancelled)
					SaveCouncilApplication(world, office, app with { Status = CouncilApplicationStatus.Refused, Reason = $"Co-option motion #{motion.Id} failed" });
				continue;
			}
			if (!Due(world, app.DueAt, now) || !TryCouncilRole(office, app.Role, out _, out var role) ||
			    role.Reserved || role.RequiresCouncilVote) continue;
			// A standing delegation permits the designated NPC to grant the first eligible
			// application after the published decision period. A player appointer can decide earlier.
			var deputy = string.IsNullOrWhiteSpace(role.FallbackStaffKey) ? null : AtPost(world, office, role.FallbackStaffKey);
			var primary = string.IsNullOrWhiteSpace(role.AppointerStaffKey) ? null : AtPost(world, office, role.AppointerStaffKey);
			var officer = new[] { primary, deputy }.FirstOrDefault(x => x is { IsPlayerCharacter: false } &&
				CanDecideRole(world, office, x, role, app));
			if (officer is null) continue;
			ProcessCouncilApplication(world, office, app, officer.Id, out _);
		}
	}

	private static void QueueCouncilRenewal(IFuturemud world, Municipality office, CouncilHolding holding)
	{
		var role = office.Council!.Roles.FirstOrDefault(x => x.Value.ClanId == holding.ClanId &&
			x.Value.AppointmentId == holding.AppointmentId);
		EndHolding(world, office, holding);
		if (string.IsNullOrEmpty(role.Key) || role.Value.Reserved) return;
		var apps = CouncilApplications(world, office).ToList();
		if (apps.Any(x => x.ApplicantId == holding.CharacterId && x.Role == role.Key &&
		    x.Status is CouncilApplicationStatus.Pending or CouncilApplicationStatus.Offered)) return;
		var now = Date(world, office).GetDateTimeString();
		var app = new CouncilApplication
		{
			ZoneId = office.ZoneId, Id = NextCouncilId(apps.Select(x => x.Id)), ApplicantId = holding.CharacterId,
			Role = role.Key, OpenedAt = now, DueAt = now,
			Status = CouncilApplicationStatus.Pending, Renewal = true, Reason = "Renewal requested after service"
		};
		SaveCouncilApplication(world, office, app);
		// A continuing non-elective commission can be offered again under the standing
		// authorisation. Council-voted commissions return to the ballot.
		if (!role.Value.RequiresCouncilVote && holding.AppointedBy > 0 &&
		    !apps.Any(x => x.Role == role.Key && x.Status is CouncilApplicationStatus.Pending or CouncilApplicationStatus.Offered))
			OfferCouncilApplication(world, office, app, holding.AppointedBy, 0, 0, out _);
	}

	private static void MaintainCouncilHoldings(IFuturemud world, Municipality office, MudDateTime now)
	{
		var seconds = Seconds(world, office);
		foreach (var holding in CouncilHoldings(world, office).ToList())
		{
			var member = CouncilMember(world, holding.ClanId, holding.CharacterId);
			if (member is null || !member.Appointments.Any(x => x.Id == holding.AppointmentId &&
			        (x.MinimumRankToHold is null || member.Rank.RankNumber >= x.MinimumRankToHold.RankNumber)) ||
			    member.MemberCharacter?.State.IsAlive() != true)
			{
				if (holding.AppointmentId == office.Council!.SeatId)
				{
					if (member is not null && member.Appointments.Any(x => x.Id == holding.AppointmentId))
						RemoveSeat(world, office, member);
					else RemoveCouncilHolding(world, office, holding.ClanId, holding.AppointmentId, holding.CharacterId);
				}
				else EndHolding(world, office, holding);
				continue;
			}
			var idle = CouncilIdleSeconds(world, office, holding, seconds);
			if (holding.AppointmentId == office.Council!.SeatId && !IsCouncilSeat(office, member))
			{
				RemoveSeat(world, office, member);
				Notice(world, office, "A councillor who no longer holds the required rank has left the roll.");
				continue;
			}
			if (holding.AppointmentId != office.Council.SeatId && Due(world, holding.EndsAt, now))
			{
				if (holding.LastRelevantService > holding.Started &&
				    idle < (long)office.Council.CommissionIdleDays * 24 * 60 * 60)
					QueueCouncilRenewal(world, office, holding);
				else EndHolding(world, office, holding);
				continue;
			}
			if (holding.AppointmentId != office.Council.SeatId &&
			    !MunicipalPayCurrent(world, office, holding.ClanId, holding.AppointmentId, holding.CharacterId))
			{
				EndHolding(world, office, holding);
				continue;
			}
			if (!holding.Warned && idle >= (long)office.Council!.WarningDays * 24 * 60 * 60)
			{
				world.Actors.Get(holding.CharacterId)?.OutputHandler.Send("Your public commission has been unattended. Resume service or relinquish it.");
				SaveCouncilHolding(world, office, holding with { Warned = true });
			}
			else if (holding.Warned && idle < (long)office.Council!.WarningDays * 24 * 60 * 60)
			{
				SaveCouncilHolding(world, office, holding with { Warned = false });
			}
			if (holding.AppointmentId == office.Council.SeatId)
			{
				var p = office.Council;
				var chair = member.Clan.Appointments.FirstOrDefault(x => x.Id == p.ChairId);
				var protectedSeat = member.Appointments.Any(x => x.Id == p.ChairId || x.Id == p.DeputyId || x.Id == p.NotaryId) ||
					chair?.Elections.Any(x => !x.IsFinalised && x.Nominees.Any(n => n.MemberId == member.MemberId)) != false;
				if (idle >= (long)p.SeatIdleDays * 24 * 60 * 60 && !protectedSeat &&
				    (holding.LastIdleReview == 0 || seconds - holding.LastIdleReview >= (long)p.WarningDays * 24 * 60 * 60))
				{
					OpenIdleSeatReview(world, office, holding, member, seconds);
					SaveCouncilHolding(world, office, holding with { LastIdleReview = seconds });
				}
			}
			else if (idle >= (long)office.Council!.CommissionIdleDays * 24 * 60 * 60)
			{
				EndHolding(world, office, holding);
			}
		}
	}

	private static void CancelApplicationMotions(IFuturemud world, Municipality office, long appId)
	{
		foreach (var motion in CouncilMotions(world, office).Where(x =>
			(x.Kind == "cooption" || x.Kind == "captain") && x.Reference == CouncilKey(appId) &&
			(x.Status == CouncilMotionStatus.Open || (x.Status == CouncilMotionStatus.Passed && !x.Executed))).ToList())
			SaveCouncilMotion(world, office, motion with { Status = CouncilMotionStatus.Cancelled, Outcome = "Application closed" });
	}

	/// <summary>End commissions before death processing starts the estate.</summary>
	internal static void OnCouncilDeath(IFuturemud world, long characterId)
	{
		foreach (var office in Offices(world).Where(x => x.Council is not null))
		{
			foreach (var app in CouncilApplications(world, office).Where(x => x.ApplicantId == characterId &&
			         x.Status is CouncilApplicationStatus.Pending or CouncilApplicationStatus.Offered).ToList())
			{
				SaveCouncilApplication(world, office, app with { Status = CouncilApplicationStatus.Cancelled, Reason = "Applicant died" });
				CancelApplicationMotions(world, office, app.Id);
			}
			foreach (var holding in CouncilHoldings(world, office).Where(x => x.CharacterId == characterId).ToList())
			{
				var member = CouncilMember(world, holding.ClanId, characterId);
				if (holding.AppointmentId == office.Council!.SeatId)
				{
					if (member?.Appointments.Any(x => x.Id == holding.AppointmentId) == true) RemoveSeat(world, office, member);
					else RemoveCouncilHolding(world, office, holding.ClanId, holding.AppointmentId, characterId);
				}
				else EndHolding(world, office, holding);
			}
		}
	}

	internal static void CouncilPulse(IFuturemud world, Municipality office)
	{
		if (office.Council is null) return;
		var now = Date(world, office);
		var chair = world.Clans.Get(office.CivicClanId)?.Appointments.FirstOrDefault(x => x.Id == office.Council.ChairId);
		if (chair is not null)
			foreach (var election in chair.Elections.Where(x => !x.IsFinalised).ToList())
				PrepareCouncilElection(world, election, now);
		ProcessCouncilLeaves(world, office, now);
		MaintainCouncilHoldings(world, office, now);
		RestoreCouncilRoll(world, office);
		ProcessDueCouncilApplications(world, office, now);
		foreach (var motion in CouncilMotions(world, office).Where(x => x.Status == CouncilMotionStatus.Open &&
			         Due(world, x.DueAt, now)).ToList())
			CloseCouncilMotion(world, office, motion);
		foreach (var motion in CouncilMotions(world, office).Where(x =>
			         x.Status == CouncilMotionStatus.Passed && !x.Executed).ToList())
		{
			if (motion.Kind == "captain") ExecuteCaptainMotion(world, office, motion);
			else if (motion.Kind == "cooption") ExecuteCooption(world, office, motion);
			else if (motion.Kind == "idle-seat") ExecuteIdleSeatReview(world, office, motion);
		}
	}

	/// <summary>NPC nominations and ballots participate in the existing election lifecycle.</summary>
	internal static void PrepareCouncilElection(IFuturemud world, IElection election, MudDateTime now)
	{
		var office = Offices(world).FirstOrDefault(x => x.Council?.ChairId == election.Appointment.Id);
		if (office?.Council is not { } p || election.IsRecall || election.IsFinalised ||
		    now < election.NominationStartDate || election.ElectionStage >= ElectionStage.Preinstallation) return;
		var clan = world.Clans.Get(office.CivicClanId);
		if (clan is null) return;
		var eligible = clan.Memberships.Where(x => IsCouncilSeat(office, x)).ToList();
		foreach (var nominee in election.Nominees.Where(x => !EligibleChair(office, x)).ToList())
			election.WithdrawNomination(nominee);
		var playerCandidate = election.Nominees.Any(x => x.MemberCharacter?.IsPlayerCharacter == true);
		if (playerCandidate)
		{
			// A caretaker stands only when no player has nominated. NPCs never inspect secret votes.
			foreach (var npc in election.Nominees.Where(x => x.MemberCharacter?.IsPlayerCharacter == false &&
				(p.ContinuingNpcIds.Contains(x.MemberId) || p.RotatingNpcIds.Contains(x.MemberId))).ToList())
				election.WithdrawNomination(npc);
			return;
		}
		var caretaker = p.ContinuingNpcIds.Skip(2).Concat(p.RotatingNpcIds).Select(id => eligible.FirstOrDefault(x => x.MemberId == id))
			.FirstOrDefault(x => x?.MemberCharacter is { IsPlayerCharacter: false } npc &&
				election.Appointment.CanNominate(npc).Truth);
		if (caretaker is null) return;
		if (!election.Nominees.Contains(caretaker) && now < election.VotingEndDate)
			election.Nominate(caretaker);
		if (now < election.VotingStartDate) return;
		var candidate = election.Nominees.FirstOrDefault(x => eligible.Contains(x));
		if (candidate is null) return;
		foreach (var voter in eligible.Where(x => x.MemberCharacter?.IsPlayerCharacter == false))
		{
			var weight = election.Appointment.NumberOfVotes(voter.MemberCharacter);
			if (weight > 0 && !election.Votes.Any(x => x.Voter == voter))
				election.Vote(voter, candidate, weight);
		}
	}

	internal static bool ValidCouncilElectionMember(IFuturemud world, long appointmentId, IClanMembership member, bool candidate = false)
	{
		var office = Offices(world).FirstOrDefault(x => x.Council?.ChairId == appointmentId);
		return office is null || (candidate ? EligibleChair(office, member) : IsCouncilSeat(office, member));
	}
}


internal static partial class MunicipalService
{
	internal static bool CouncilVotePasses(bool extraordinary, IEnumerable<int> votes, int quorum, int threshold)
	{
		var values = votes.ToArray();
		if (quorum <= 0 || threshold <= 0 || values.Any(x => x is < -1 or > 1)) return false;
		return extraordinary ? values.Count(x => x == 1) >= threshold
			: values.Length >= quorum && values.Count(x => x == 1) > values.Count(x => x == -1);
	}

	private static bool ValidFinancialReference(Municipality office, string kind, string reference) =>
		ValidCouncilFinancialReference(kind, reference, office.CivicClanId, office.CourtClanId, office.LordshipClanId);

	internal static bool ValidCouncilBudgetReference(string reference, IEnumerable<string> categories)
	{
		var parts = reference.Split(':');
		var allowed = categories.Where(x => x != "errand").ToHashSet(StringComparer.Ordinal);
		return parts.Length == 3 && parts[0] != parts[1] && allowed.Contains(parts[0]) &&
			allowed.Contains(parts[1]) && long.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out var amount) &&
			amount > 0 && CouncilKey(amount) == parts[2];
	}

	internal static bool ValidCouncilFinancialReference(string kind, string reference, long civic, long court, long lordship)
	{
		var parts = reference.Split(':');
		var expected = kind == "reserve" ? 3 : kind == "levy" ? 2 : 0;
		if (expected == 0 || parts.Length != expected) return false;
		var values = new long[parts.Length];
		for (var i = 0; i < parts.Length; i++)
		{
			if (!long.TryParse(parts[i], NumberStyles.None, CultureInfo.InvariantCulture, out values[i]) ||
			    values[i] <= 0 || CouncilKey(values[i]) != parts[i]) return false;
		}
		var allowed = new[] { civic, court, lordship };
		if (!allowed.Contains(values[0])) return false;
		return kind != "reserve" || (allowed.Contains(values[1]) && values[0] != values[1]);
	}

	private static void CouncilStatus(ICharacter actor, Municipality office)
	{
		if (!AtCouncilDesk(office, actor))
		{
			actor.OutputHandler.Send("Consult the roll at the public desk.");
			return;
		}
		var world = actor.Gameworld;
		var p = office.Council!;
		var clan = world.Clans.Get(office.CivicClanId);
		var seats = clan?.Memberships.Where(x => IsCouncilSeat(office, x)).ToList() ?? [];
		var sb = new StringBuilder("The municipal roll\n");
		sb.AppendLine($"Council seats {seats.Count}/{p.SeatCapacity}. Current priority {CouncilPriority(world, office)}.");
		var identity = CharacterInstanceIdentityComparer.IdentityId(actor);
		foreach (var holding in CouncilHoldings(world, office).Where(x => x.CharacterId == identity && x.Warned))
			sb.AppendLine("Private reminder  Your public service has been unattended. Resume the relevant duties or request approved leave.");
		foreach (var leave in CouncilLeaves(world, office).Where(x => x.CharacterId == identity &&
		         x.Status is CouncilLeaveStatus.Requested or CouncilLeaveStatus.Approved))
			sb.AppendLine($"Private leave #{leave.Id}  {leave.Status}");
		foreach (var leave in CouncilLeaves(world, office).Where(x => x.Status == CouncilLeaveStatus.Requested &&
		         CanDecideCouncilLeave(world, office, actor, x)))
			sb.AppendLine($"Private leave request #{leave.Id}  {leave.Days} running days. Use municipal council leave-review {leave.Id}.");
		foreach (var seat in seats)
			sb.AppendLine($"  {seat.PersonalName.GetName(MudSharp.Character.Name.NameStyle.FullName)}");
		sb.AppendLine("Offices");
		foreach (var (name, rule) in p.Roles.OrderBy(x => x.Key))
		{
			var holders = world.Clans.Get(rule.ClanId)?.Memberships.Count(x => !x.IsArchivedMembership &&
				x.Appointments.Any(a => a.Id == rule.AppointmentId)) ?? 0;
			sb.AppendLine($"  {name}  {holders}/{rule.Capacity}" + (rule.Reserved ? "  reserved" : ""));
		}
		foreach (var app in CouncilApplications(world, office).Where(x => x.Status is CouncilApplicationStatus.Pending or CouncilApplicationStatus.Offered).OrderBy(x => x.Id))
		{
			sb.AppendLine($"  Application #{app.Id}  {app.Role}  {app.Status}");
			if (app.Role == "seat" && ReviewApplicant(world, app) is { } candidate)
			    sb.AppendLine($"    Candidate  {candidate.CurrentName.GetName(MudSharp.Character.Name.NameStyle.FullName)}");
			if (app.Status == CouncilApplicationStatus.Offered && app.ApplicantId == CharacterInstanceIdentityComparer.IdentityId(actor))
				sb.AppendLine($"    Your offer expires {app.OfferExpiresAt}. Accept with municipal council accept {app.Id}.");
		}
		foreach (var motion in CouncilMotions(world, office).Where(x => x.Status == CouncilMotionStatus.Open).OrderBy(x => x.Id))
		{
			sb.AppendLine($"  Motion #{motion.Id}  {motion.Kind} {motion.Subject}");
			if (motion.Kind == "cooption" && motion.OutgoingId > 0 &&
			    CouncilMember(world, office.CivicClanId, motion.OutgoingId) is { } outgoing)
				sb.AppendLine($"    Incumbent  {outgoing.PersonalName.GetName(MudSharp.Character.Name.NameStyle.FullName)}");
		}
		actor.OutputHandler.Send(sb.ToString());
	}

	private static void CouncilApplicationResult(ICharacter actor, Municipality office, StringStack args)
	{
		var world = actor.Gameworld;
		if (!AtCouncilDesk(office, actor) || !long.TryParse(args.PopSpeech(), out var id) ||
		    CouncilApplications(world, office).FirstOrDefault(x => x.Id == id &&
		        x.ApplicantId == CharacterInstanceIdentityComparer.IdentityId(actor)) is not { } app)
		{ actor.OutputHandler.Send("Consult your own application at the public desk."); return; }
		actor.OutputHandler.Send($"Application #{app.Id} for {app.Role} is {app.Status}. {app.Reason}." +
			(app.Status == CouncilApplicationStatus.Offered ? $" Accept before {app.OfferExpiresAt} with municipal council accept {app.Id}." : "") +
			(app.Status == CouncilApplicationStatus.Refused && app.ReviewOf == 0 ? " You may request one review." : ""));
	}

	private static void CouncilDecide(ICharacter actor, Municipality office, StringStack args, bool refuse)
	{
		var world = actor.Gameworld;
		if (!long.TryParse(args.PopSpeech(), out var id) ||
		    CouncilApplications(world, office).FirstOrDefault(x => x.Id == id && x.Status == CouncilApplicationStatus.Pending) is not { } app ||
		    !TryCouncilRole(office, app.Role, out _, out var role) || role.Reserved || role.RequiresCouncilVote)
		{
			actor.OutputHandler.Send("Choose a pending application for an appointed office.");
			return;
		}
		if (!CanDecideRole(world, office, actor, role, app) || app.ApplicantId == CharacterInstanceIdentityComparer.IdentityId(actor))
		{
			actor.OutputHandler.Send("Your office cannot decide that application here.");
			return;
		}
		if (refuse)
		{
			var reason = args.SafeRemainingArgument.Trim();
			if (reason.Length is < 3 or > 160)
			{
				actor.OutputHandler.Send("Give a reason of up to 160 characters.");
				return;
			}
			SaveCouncilApplication(world, office, app with
			{
				Status = CouncilApplicationStatus.Refused, DecisionBy = CharacterInstanceIdentityComparer.IdentityId(actor), Reason = reason
			});
			Credit(actor, office, "commission-review");
			Notice(world, office, $"Application #{app.Id} for {app.Role} was refused. Reason: {reason}");
			actor.OutputHandler.Send("The refusal and its reason have been recorded.");
			return;
		}
		var offerReason = args.SafeRemainingArgument.Trim();
		if (offerReason.Length is < 10 or > 160)
		{ actor.OutputHandler.Send("Record a reason of 10 to 160 characters for the offer."); return; }
		if (!ProcessCouncilApplication(world, office, app, CharacterInstanceIdentityComparer.IdentityId(actor), out var error, offerReason))
		{
			actor.OutputHandler.Send(error);
			return;
		}
		Credit(actor, office, "commission-review");
		actor.OutputHandler.Send("The offer has been recorded. The applicant must accept it in person.");
	}

	private static void SponsorCouncilSeat(ICharacter actor, Municipality office, StringStack args)
	{
		var world = actor.Gameworld;
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		if (!AtCouncilDesk(office, actor) || !IsCouncilSeat(office, CouncilMember(world, office.CivicClanId, id)) ||
		    !long.TryParse(args.PopSpeech(), out var appId) ||
		    CouncilApplications(world, office).FirstOrDefault(x => x.Id == appId && x.Role == "seat" &&
			    x.Status == CouncilApplicationStatus.Pending) is not { } app || app.ApplicantId == id)
		{
			actor.OutputHandler.Send("A seated councillor may sponsor another person's pending seat application at the desk.");
			return;
		}
		SaveCouncilApplication(world, office, app with { SponsorId = id });
		Credit(actor, office, "council-service");
		actor.OutputHandler.Send("Your sponsorship has been recorded.");
	}

	private static void WithdrawCouncilApplication(ICharacter actor, Municipality office, StringStack args)
	{
		var world = actor.Gameworld;
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		if (!AtCouncilDesk(office, actor) || !long.TryParse(args.PopSpeech(), out var appId) ||
		    CouncilApplications(world, office).FirstOrDefault(x => x.Id == appId && x.ApplicantId == id &&
			    x.Status is CouncilApplicationStatus.Pending or CouncilApplicationStatus.Offered) is not { } app)
		{
			actor.OutputHandler.Send("Choose your pending application at the public desk.");
			return;
		}
		SaveCouncilApplication(world, office, app with { Status = CouncilApplicationStatus.Withdrawn, Reason = "Withdrawn by applicant" });
		CancelApplicationMotions(world, office, app.Id);
		actor.OutputHandler.Send("Your application has been withdrawn.");
	}

	private static void ResignCouncilOffice(ICharacter actor, Municipality office, StringStack args)
	{
		var world = actor.Gameworld;
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		if (!AtCouncilDesk(office, actor))
		{
			actor.OutputHandler.Send("Return to a public desk to relinquish an office.");
			return;
		}
		var name = args.SafeRemainingArgument.Trim();
		var member = CouncilMember(world, office.CivicClanId, id);
		if (string.Equals(name, "seat", StringComparison.OrdinalIgnoreCase) && IsCouncilSeat(office, member))
		{
			var p = office.Council!;
			if (member!.Appointments.Any(x => x.Id == p.ChairId || x.Id == p.DeputyId || x.Id == p.NotaryId))
			{
				actor.OutputHandler.Send("Relinquish your other council office first.");
				return;
			}
			RemoveSeat(world, office, member);
			RestoreCouncilRoll(world, office);
			actor.OutputHandler.Send("You have relinquished your council seat.");
			return;
		}
		if (string.Equals(name, "chair", StringComparison.OrdinalIgnoreCase) && member is not null &&
		    member.Appointments.FirstOrDefault(x => x.Id == office.Council!.ChairId) is { } chair)
		{
			if (!chair.CanResign) { actor.OutputHandler.Send("The chair does not permit resignation."); return; }
			foreach (var election in chair.Elections.Where(x => !x.IsFinalised).ToList()) election.WithdrawNomination(member);
			member.Clan.DismissAppointment(member, chair);
			actor.OutputHandler.Send("You have relinquished the chair. The deputy convenes until the next lawful election.");
			return;
		}
		if (!TryCouncilRole(office, name, out _, out var role) ||
		    CouncilHoldings(world, office).FirstOrDefault(x => x.CharacterId == id && x.ClanId == role.ClanId &&
			    x.AppointmentId == role.AppointmentId) is not { } holding)
		{
			actor.OutputHandler.Send("You do not hold that municipal commission.");
			return;
		}
		EndHolding(world, office, holding);
		actor.OutputHandler.Send("You have relinquished the commission. Earned pay remains collectible.");
	}

	private static void ReviewCouncilApplication(ICharacter actor, Municipality office, StringStack args)
	{
		var world = actor.Gameworld;
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		if (!actor.IsPlayerCharacter || !AtCouncilDesk(office, actor) || !long.TryParse(args.PopSpeech(), out var appId))
		{
			actor.OutputHandler.Send("Use review application <number> <reason> at the public desk.");
			return;
		}
		var reason = args.SafeRemainingArgument.Trim();
		var apps = CouncilApplications(world, office).ToList();
		var original = apps.FirstOrDefault(x => x.Id == appId && x.ApplicantId == id &&
			x.Status == CouncilApplicationStatus.Refused && x.ReviewOf == 0);
		if (reason.Length is < 10 or > 160 || original is null || apps.Any(x => x.ReviewOf == appId))
		{
			actor.OutputHandler.Send("Choose your refused application with no prior review and give a reason of 10 to 160 characters.");
			return;
		}
		if (original.Role == "seat" ? !SeatApplicant(world, office, actor) ||
		    IsCouncilSeat(office, CouncilMember(world, office.CivicClanId, id)) :
		    !TryCouncilRole(office, original.Role, out _, out var role) || role.Reserved ||
		    !QualifiedForRole(world, office, actor, role, out _))
		{
			actor.OutputHandler.Send("You no longer qualify for that office.");
			return;
		}
		if (apps.Any(x => x.ApplicantId == id && x.Role == original.Role && x.Status is CouncilApplicationStatus.Pending or CouncilApplicationStatus.Offered))
		{
			actor.OutputHandler.Send("You already have a pending application for that office.");
			return;
		}
		var review = new CouncilApplication
		{
			ZoneId = office.ZoneId, Id = NextCouncilId(apps.Select(x => x.Id)), ApplicantId = id,
			Role = original.Role, OpenedAt = Date(world, office).GetDateTimeString(),
			DueAt = AfterGameDays(world, office, office.Council!.DecisionDays),
			Status = CouncilApplicationStatus.Pending, ReviewOf = appId, ReviewReason = reason
		};
		SaveCouncilApplication(world, office, review);
		actor.OutputHandler.Send($"Review application #{review.Id} has been entered.");
	}

	internal static bool TryRecordCouncilFinding(CivilRegistry registry, CouncilReview review)
	{
		// A motion about an unattended seat is not a filing by its holder.
		var key = CouncilKey(review.CharacterId) + ":" + review.Day;
		if (registry.Get<CouncilReview>(review.ZoneId, "MunicipalCouncilReview", key) is not null) return false;
		registry.Put(review.ZoneId, "MunicipalCouncilReview", key, review);
		return true;
	}

	private static void ReviewCouncilRoll(ICharacter actor, Municipality office, StringStack args)
	{
		var world = actor.Gameworld;
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		var subject = args.PopSpeech().ToLowerInvariant();
		var finding = args.SafeRemainingArgument.Trim();
		if (!AtCouncilDesk(office, actor) || !IsCouncilSeat(office, CouncilMember(world, office.CivicClanId, id)) ||
		    subject != "roll" || finding.Length is < 10 or > 160)
		{
			actor.OutputHandler.Send("A seated councillor may use review roll <finding> at the desk. Record 10 to 160 characters.");
			return;
		}
		var review = new CouncilReview(office.ZoneId, id, Date(world, office).Date.GetRoundtripString(), finding);
		if (!TryRecordCouncilFinding(CivilRegistry.For(world), review))
		{
			actor.OutputHandler.Send("You already filed your roll review today.");
			return;
		}
		Credit(actor, office, "council-service");
		actor.OutputHandler.Send("Your finding has been entered in the council review register.");
	}

	internal static void CouncilCommand(ICharacter actor, Municipality office, StringStack args)
	{
		if (office.Council is null) { actor.OutputHandler.Send("There is no council configured here."); return; }
		var action = args.PopSpeech().ToLowerInvariant();
		if (CouncilOnLeave(actor.Gameworld, office, CharacterInstanceIdentityComparer.IdentityId(actor)) &&
		    action is not ("" or "status" or "result" or "leave-review" or "leave-end" or "withdraw"))
		{ actor.OutputHandler.Send("You are on approved leave. End it before conducting public business."); return; }
		switch (action)
		{
			case "":
			case "status": CouncilStatus(actor, office); return;
			case "apply": FileCouncilApplication(actor, office, args.SafeRemainingArgument.Trim()); return;
			case "sponsor": SponsorCouncilSeat(actor, office, args); return;
			case "appoint": CouncilDecide(actor, office, args, false); return;
			case "accept": AcceptCouncilOffer(actor, office, args); return;
			case "result": CouncilApplicationResult(actor, office, args); return;
			case "leave": RequestCouncilLeave(actor, office, args); return;
			case "leave-review": ReviewCouncilLeave(actor, office, args); return;
			case "leave-decide": DecideCouncilLeave(actor, office, args); return;
			case "leave-end": EndCouncilLeave(actor, office, args); return;
			case "refuse": CouncilDecide(actor, office, args, true); return;
			case "withdraw": WithdrawCouncilApplication(actor, office, args); return;
			case "resign": ResignCouncilOffice(actor, office, args); return;
			case "review":
				var subject = args.PopSpeech().ToLowerInvariant();
				if (subject == "application") ReviewCouncilApplication(actor, office, args);
				else if (subject == "roll") ReviewCouncilRoll(actor, office, new StringStack("roll " + args.RemainingArgument));
				else actor.OutputHandler.Send("Use review application or review roll.");
				return;
			case "commission": SignCaptainMotion(actor, office, args); return;
			case "motion": OpenCouncilMotion(actor, office, args); return;
			case "vote": VoteCouncilMotion(actor, office, args); return;
			case "endorse":
				if (long.TryParse(args.PopSpeech(), out var motionId))
					EndorseCouncilMotion(actor, office, motionId, args.SafeRemainingArgument.Trim());
				else actor.OutputHandler.Send("Use endorse <motion> <public reference>.");
				return;
			default: actor.OutputHandler.Send(CouncilHelp); return;
		}
	}
}




internal static partial class MunicipalService
{
	private const string CouncilLeaveKind = "MunicipalCouncilLeave";

	private static IEnumerable<CouncilLeave> CouncilLeaves(IFuturemud world, Municipality office) =>
		CivilRegistry.For(world).All<CouncilLeave>(CouncilLeaveKind).Where(x => x.ZoneId == office.ZoneId);

	private static void SaveCouncilLeave(IFuturemud world, Municipality office, CouncilLeave leave) =>
		CivilRegistry.For(world).Put(office.ZoneId, CouncilLeaveKind, CouncilKey(leave.Id), leave);

	internal static bool CouncilOnLeave(IFuturemud world, Municipality office, long characterId)
	{
		if (office.Council is null) return false;
		var now = Seconds(world, office);
		return CouncilLeaves(world, office).Any(x => x.CharacterId == characterId &&
			x.Status == CouncilLeaveStatus.Approved && x.Starts <= now && now < x.Ends);
	}

	private static long CouncilIdleSeconds(IFuturemud world, Municipality office, CouncilHolding holding, long now)
	{
		var last = Math.Max(holding.Started, holding.LastRelevantService);
		var leave = CouncilLeaves(world, office).Where(x => x.CharacterId == holding.CharacterId &&
			x.ClanId == holding.ClanId && x.AppointmentId == holding.AppointmentId && x.Ends > x.Starts);
		var excused = leave.Sum(x => Math.Max(0L, Math.Min(now, x.Ends) - Math.Max(last, x.Starts)));
		return Math.Max(0L, now - last - excused);
	}

	private static bool CanDecideCouncilLeave(IFuturemud world, Municipality office, ICharacter actor, CouncilLeave leave)
	{
		if (CharacterInstanceIdentityComparer.IdentityId(actor) == leave.CharacterId ||
		    CouncilOnLeave(world, office, CharacterInstanceIdentityComparer.IdentityId(actor))) return false;
		var p = office.Council!;
		if (leave.AppointmentId == p.SeatId)
			return AtCouncilDesk(office, actor) && (Holds(p.DeputyId, actor) || Holds(p.NotaryId, actor));
		var role = p.Roles.Values.FirstOrDefault(x => x.ClanId == leave.ClanId && x.AppointmentId == leave.AppointmentId);
		if (role is null || !AtCouncilDesk(office, actor, role.DeskId)) return false;
		return Holds(role.AppointerId, actor) ||
		       (Due(world, leave.DueAt, Date(world, office)) && Holds(role.FallbackAppointmentId, actor));
	}

	private static void RequestCouncilLeave(ICharacter actor, Municipality office, StringStack args)
	{
		var world = actor.Gameworld;
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		var role = args.PopSpeech().ToLowerInvariant();
		if (!actor.IsPlayerCharacter || !AtCouncilDesk(office, actor) ||
		    !long.TryParse(args.PopSpeech(), out var days) || days < 1 || days > office.Council!.MaxLeaveDays)
		{
			actor.OutputHandler.Send($"Use leave <office> <days> <reason> at the desk, for up to {office.Council!.MaxLeaveDays} running days.");
			return;
		}
		var reason = args.SafeRemainingArgument.Trim();
		var holding = CouncilHoldings(world, office).FirstOrDefault(x => x.CharacterId == id &&
			(role == "seat" ? x.AppointmentId == office.Council!.SeatId :
			 TryCouncilRole(office, role, out _, out var rule) && x.ClanId == rule.ClanId && x.AppointmentId == rule.AppointmentId));
		if (holding is null || reason.Length is < 10 or > 160)
		{
			actor.OutputHandler.Send("Name an office you hold and give a private reason of 10 to 160 characters.");
			return;
		}
		var leaves = CouncilLeaves(world, office).ToList();
		if (leaves.Any(x => x.CharacterId == id && x.Status is CouncilLeaveStatus.Requested or CouncilLeaveStatus.Approved))
		{
			actor.OutputHandler.Send("You already have an outstanding leave request or approved leave.");
			return;
		}
		var leave = new CouncilLeave
		{
			ZoneId = office.ZoneId, Id = NextCouncilId(leaves.Select(x => x.Id)), CharacterId = id,
			ClanId = holding.ClanId, AppointmentId = holding.AppointmentId, Days = (int)days,
			Reason = reason, RequestedAt = Seconds(world, office),
			DueAt = AfterGameDays(world, office, office.Council.DecisionDays), Status = CouncilLeaveStatus.Requested
		};
		SaveCouncilLeave(world, office, leave);
		actor.OutputHandler.Send($"Your private leave request #{leave.Id} has been entered.");
	}

	private static void ReviewCouncilLeave(ICharacter actor, Municipality office, StringStack args)
	{
		var world = actor.Gameworld;
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		if (!AtCouncilDesk(office, actor) || !long.TryParse(args.PopSpeech(), out var leaveId) ||
		    CouncilLeaves(world, office).FirstOrDefault(x => x.Id == leaveId) is not { } leave ||
		    (leave.CharacterId != id && !CanDecideCouncilLeave(world, office, actor, leave)))
		{
			actor.OutputHandler.Send("That private leave record is unavailable.");
			return;
		}
		actor.OutputHandler.Send($"Leave #{leave.Id}: {leave.Days} running days, {leave.Status}. Reason: {leave.Reason}" +
			(string.IsNullOrWhiteSpace(leave.DecisionReason) ? "" : $". Decision: {leave.DecisionReason}"));
	}

	private static bool ApplyCouncilLeave(IFuturemud world, Municipality office, CouncilLeave leave,
		long decidedBy, bool approve, string reason)
	{
		if (leave.Status != CouncilLeaveStatus.Requested ||
		    !CouncilHoldings(world, office).Any(x => x.CharacterId == leave.CharacterId && x.ClanId == leave.ClanId &&
		       x.AppointmentId == leave.AppointmentId)) return false;
		var now = Seconds(world, office);
		if (approve && CouncilLeaves(world, office).Any(x => x.Id != leave.Id && x.CharacterId == leave.CharacterId &&
		    x.Status == CouncilLeaveStatus.Approved && x.Ends > now)) return false;
		SaveCouncilLeave(world, office, leave with
		{
			Status = approve ? CouncilLeaveStatus.Approved : CouncilLeaveStatus.Refused,
			DecidedBy = decidedBy, DecisionReason = reason, Starts = approve ? now : 0,
			Ends = approve ? checked(now + (long)leave.Days * 24 * 60 * 60) : 0
		});
		world.Actors.Get(leave.CharacterId)?.OutputHandler.Send(approve
			? "Your leave has been approved. NPC cover will continue your duties."
			: "Your leave request was refused. Consult its private record at the desk.");
		return true;
	}

	private static void DecideCouncilLeave(ICharacter actor, Municipality office, StringStack args)
	{
		var world = actor.Gameworld;
		if (!long.TryParse(args.PopSpeech(), out var leaveId) ||
		    CouncilLeaves(world, office).FirstOrDefault(x => x.Id == leaveId && x.Status == CouncilLeaveStatus.Requested) is not { } leave ||
		    !CanDecideCouncilLeave(world, office, actor, leave))
		{ actor.OutputHandler.Send("Your office cannot decide that leave request."); return; }
		var choice = args.PopSpeech().ToLowerInvariant();
		var reason = args.SafeRemainingArgument.Trim();
		if (choice is not ("approve" or "refuse") || (choice == "refuse" && reason.Length is < 3 or > 160))
		{ actor.OutputHandler.Send("Use leave-decide <number> approve or refuse <reason>."); return; }
		if (!ApplyCouncilLeave(world, office, leave, CharacterInstanceIdentityComparer.IdentityId(actor), choice == "approve", reason))
		{ actor.OutputHandler.Send("The leave request is no longer available."); return; }
		Credit(actor, office, "commission-review");
		actor.OutputHandler.Send("The private leave decision has been recorded.");
	}

	private static void EndCouncilLeave(ICharacter actor, Municipality office, StringStack args)
	{
		var world = actor.Gameworld;
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		if (!AtCouncilDesk(office, actor) || !long.TryParse(args.PopSpeech(), out var leaveId) ||
		    CouncilLeaves(world, office).FirstOrDefault(x => x.Id == leaveId && x.CharacterId == id &&
		        x.Status is CouncilLeaveStatus.Requested or CouncilLeaveStatus.Approved) is not { } leave)
		{ actor.OutputHandler.Send("Choose your outstanding leave request at the desk."); return; }
		SaveCouncilLeave(world, office, leave with
		{
			Status = CouncilLeaveStatus.Cancelled, Ends = leave.Status == CouncilLeaveStatus.Approved ? Seconds(world, office) : 0,
			DecisionReason = "Ended by holder"
		});
		actor.OutputHandler.Send("Your leave has ended.");
	}

	private static void CancelCouncilLeaves(IFuturemud world, Municipality office, long clanId, long appointmentId, long characterId)
	{
		var now = Seconds(world, office);
		foreach (var leave in CouncilLeaves(world, office).Where(x => x.CharacterId == characterId &&
		         x.ClanId == clanId && x.AppointmentId == appointmentId &&
		         x.Status is CouncilLeaveStatus.Requested or CouncilLeaveStatus.Approved).ToList())
			SaveCouncilLeave(world, office, leave with
			{
				Status = CouncilLeaveStatus.Cancelled, Ends = leave.Status == CouncilLeaveStatus.Approved ? Math.Min(now, leave.Ends) : 0,
				DecisionReason = "Commission ended"
			});
	}

	private static void ProcessCouncilLeaves(IFuturemud world, Municipality office, MudDateTime now)
	{
		var seconds = Seconds(world, office);
		foreach (var leave in CouncilLeaves(world, office).Where(x =>
		         x.Status is CouncilLeaveStatus.Requested or CouncilLeaveStatus.Approved).ToList())
		{
			if (leave.Status == CouncilLeaveStatus.Approved)
			{
				if (seconds >= leave.Ends) SaveCouncilLeave(world, office, leave with { Status = CouncilLeaveStatus.Completed });
				continue;
			}
				if (!Due(world, leave.DueAt, now)) continue;
			var p = office.Council!;
			if (MudDateTime.TryParseStored(leave.DueAt, world, out var due, out _) &&
			    now >= due + MudTimeSpan.FromDays(p.ApplicationExpiryDays))
			{
				SaveCouncilLeave(world, office, leave with { Status = CouncilLeaveStatus.Cancelled, DecisionReason = "Request expired" });
				continue;
			}
			var role = p.Roles.Values.FirstOrDefault(x => x.ClanId == leave.ClanId && x.AppointmentId == leave.AppointmentId);
			var keys = leave.AppointmentId == p.SeatId ? new[] { "Deputy", "Notary" } :
				role is null ? [] : new[] { role.AppointerStaffKey, role.FallbackStaffKey };
			var officer = keys.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => AtPost(world, office, x))
				.FirstOrDefault(x => x is { IsPlayerCharacter: false } && CanDecideCouncilLeave(world, office, x, leave));
			if (officer is not null) ApplyCouncilLeave(world, office, leave,
				CharacterInstanceIdentityComparer.IdentityId(officer), true, "Approved under standing relief authority");
		}
	}

	private static bool ProtectedIdleSeat(Municipality office, IClanMembership member)
	{
		var p = office.Council!;
		if (member.Appointments.Any(x => x.Id == p.ChairId || x.Id == p.DeputyId || x.Id == p.NotaryId)) return true;
		var chair = member.Clan.Appointments.FirstOrDefault(x => x.Id == p.ChairId);
		return chair is null || chair.Elections.Any(x => !x.IsFinalised && x.Nominees.Any(n => n.MemberId == member.MemberId));
	}

	private static void OpenIdleSeatReview(IFuturemud world, Municipality office, CouncilHolding holding,
		IClanMembership member, long seconds)
	{
		if (ProtectedIdleSeat(office, member)) return;
		var motions = CouncilMotions(world, office).ToList();
		if (motions.Any(x => x.Kind == "idle-seat" && x.OutgoingId == member.MemberId &&
		    (x.Status == CouncilMotionStatus.Open || (x.Status == CouncilMotionStatus.Passed && !x.Executed)))) return;
		var name = member.PersonalName.GetName(MudSharp.Character.Name.NameStyle.FullName);
		var motion = new CouncilMotion
		{
			ZoneId = office.ZoneId, Id = NextCouncilId(motions.Select(x => x.Id)), Kind = "idle-seat",
			Subject = $"{name}, review after {office.Council!.SeatIdleDays} running days without service",
			Reference = CouncilKey(member.MemberId), OutgoingId = member.MemberId,
			OpenedAt = Date(world, office).GetDateTimeString(), DueAt = AfterGameDays(world, office, office.Council.DecisionDays)
		};
		SaveCouncilMotion(world, office, motion);
		Notice(world, office, $"Motion #{motion.Id} reviews the unattended seat of {name}. The holder may resume service before the vote closes.");
		CivilRegistry.For(world).Put(office.ZoneId, "MunicipalCouncilReview",
			$"seat:{member.MemberId}:{seconds}", new CouncilReview(office.ZoneId, member.MemberId,
				Date(world, office).Date.GetRoundtripString(), motion.Subject));
	}

	private static void ExecuteIdleSeatReview(IFuturemud world, Municipality office, CouncilMotion motion)
	{
		var holding = CouncilHoldings(world, office).FirstOrDefault(x => x.CharacterId == motion.OutgoingId &&
			x.AppointmentId == office.Council!.SeatId);
		var member = CouncilMember(world, office.CivicClanId, motion.OutgoingId);
		if (holding is not null && member is not null && IsCouncilSeat(office, member) && !ProtectedIdleSeat(office, member) &&
		    CouncilIdleSeconds(world, office, holding, Seconds(world, office)) >= (long)office.Council!.SeatIdleDays * 24 * 60 * 60)
		{
			RemoveSeat(world, office, member);
			Notice(world, office, $"Motion #{motion.Id} returned an unattended seat to the roll.");
		}
		SaveCouncilMotion(world, office, motion with { Executed = true });
	}
}




internal static partial class MunicipalService
{
	/// <summary>Only work belonging to a commission keeps that commission active.</summary>
	internal static bool IsCouncilDutyActivity(string role, string activity) => role switch
	{
		"seat" => activity is "council-service" or "commission-review",
		"market-warden" => activity is "inspection" or "market",
		"provisioner" => activity == "provision",
		"master-of-works" => activity == "works",
		"secretary" => activity is "copy" or "audience" or "scribe",
		"messenger" => activity is "delivery" or "serve",
		"receiver" => activity is "receipts" or "receipt",
		"deputy-podesta" => activity == "judgment",
		"bailiff" => activity is "watch-service" or "handover",
		"privy-councillor" => activity == "advice",
		"militia-captain" => activity == "command",
		_ => false
	};

	internal static void ObserveCouncilService(IFuturemud world, Municipality office, long characterId, string activity)
	{
		if (office.Council is not { } policy || CouncilOnLeave(world, office, characterId)) return;
		var now = Seconds(world, office);
		foreach (var holding in CouncilHoldings(world, office).Where(x => x.CharacterId == characterId).ToList())
		{
			var role = holding.AppointmentId == policy.SeatId ? "seat" :
				policy.Roles.FirstOrDefault(x => x.Value.ClanId == holding.ClanId &&
					x.Value.AppointmentId == holding.AppointmentId).Key;
			if (role is null || !IsCouncilDutyActivity(role, activity.ToLowerInvariant())) continue;
			SaveCouncilHolding(world, office, holding with { LastRelevantService = now, Warned = false });
		}
	}
}
