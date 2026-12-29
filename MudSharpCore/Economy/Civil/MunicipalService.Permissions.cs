#nullable enable
using MudSharp.Community;
using MudSharp.RPG.Law;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	internal static bool ReplacesNativePay(IFuturemud? world, long clanId, long memberId, long appointmentId = 0)
	{
		if (world is null || !CivilRegistry.For(world).HasRecords(CharterKind)) return false;
		foreach (var office in Offices(world))
		{
			if (!office.Finance.Enabled || clanId != office.CivicClanId && clanId != office.CourtClanId &&
			    clanId != office.LordshipClanId) continue;
			if (office.RetainerIds.Contains(memberId)) return true;
			return appointmentId > 0 && office.Finance.Rates.Any(x => x.ClanId == clanId &&
				x.AppointmentId == appointmentId) &&
			       (CouncilHoldings(world, office).Any(x => x.ClanId == clanId && x.CharacterId == memberId &&
			        x.AppointmentId == appointmentId) ||
			        FinanceBook(world, office)?.Terms.GetValueOrDefault(PayKey(clanId, appointmentId, memberId)) is { Closed: false });
		}
		return false;
	}

	private const ClanPrivilegeType PublicRoll = ClanPrivilegeType.CanViewClanStructure |
		ClanPrivilegeType.CanViewClanOfficeHolders | ClanPrivilegeType.CanViewMembers |
		ClanPrivilegeType.CanViewClanStructureEqualRankOrLower | ClanPrivilegeType.CanViewTreasury;

	internal static ClanPrivilegeType OfficePrivileges(IFuturemud? world, IClan? clan, long id,
		ClanPrivilegeType ordinary)
	{
		if (world is null || clan is null || !CivilRegistry.For(world).HasRecords(CharterKind)) return ordinary;
		foreach (var office in Offices(world))
		{
			if (office.Council is not { } policy ||
			    clan.Id != office.CivicClanId && clan.Id != office.LordshipClanId && clan.Id != office.CourtClanId)
				continue;
			// Keep the permanent officers' existing narrow filing and custody duties.
			if (office.RetainerIds.Contains(id) &&
			    clan.Memberships.FirstOrDefault(x => x.MemberId == id && !x.IsArchivedMembership) is { } incumbent &&
			    !incumbent.Appointments.Any(x => x.Id == policy.ChairId)) return ordinary;
			return ordinary & PublicRoll;
		}
		return ordinary;
	}

	internal static bool InvolvedInCase(IFuturemud world, CourtExhibit exhibit, long id)
	{
		var office = JusticeOffice(world, exhibit.AuthorityId);
		if (office is null) return false;
		if (exhibit.Entries.Any(x => x.ActorId == id) || exhibit.CriminalId == id) return true;
		var item = JusticeCase(world, office, exhibit.CrimeId);
		var crime = world.Crimes.Get(exhibit.CrimeId);
		return crime?.AccuserId == id || crime?.VictimId == id || crime?.WitnessIds.Contains(id) == true ||
		       item is not null && (item.JudgeId == id || item.ReliefJudgeId == id || item.PresenterId == id ||
		       item.ReviewerId == id || item.AdvocateId == id || item.SignorialReviewerId == id ||
		       item.InvestigatorIds.Contains(id) || item.Testimony.Any(x => x.WitnessId == id) ||
		       item.Recusals.Any(x => x.OfficerId == id));
	}

	internal static bool MayRuleOnProperty(ICharacter actor, ICrime crime)
	{
		var world = actor.Gameworld;
		var office = JusticeOffice(world, crime.LegalAuthority.Id);
		if (office is null) return true;
		var item = JusticeCase(world, office, crime.Id);
		if (JusticeConflict(actor, crime, item) || CouncilOnLeave(world, office, JusticeIdentity(actor))) return false;
		if (item is null) return Officer(actor, office.Justice!.SeniorJudgeAppointmentId);
		var id = JusticeIdentity(actor);
		return item.JudgeId == id || item.ReviewerId == id || item.ClaimantId == id ||
		       Officer(actor, office.Justice!.SeniorJudgeAppointmentId);
	}
}
