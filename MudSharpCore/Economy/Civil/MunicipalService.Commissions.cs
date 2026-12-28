#nullable enable
using MudSharp.Community;
using MudSharp.Economy.Lending;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	private static bool AnotherSeat(IFuturemud world, Municipality office, ICharacter applicant) =>
		applicant.IsPlayerCharacter && world.Clans.Get(office.CivicClanId)?.Memberships.Any(x =>
			x.MemberId != CharacterInstanceIdentityComparer.IdentityId(applicant) &&
			IsCouncilSeat(office, x) && x.MemberCharacter is { IsPlayerCharacter: true } other &&
			other.Account.Id == applicant.Account.Id) == true;

	private static bool HasOtherCommission(IFuturemud world, Municipality office, ICharacter applicant) =>
		CouncilHoldings(world, office).Any(x => x.AppointmentId != office.Council!.SeatId &&
			(x.CharacterId == CharacterInstanceIdentityComparer.IdentityId(applicant) ||
			world.TryGetCharacter(x.CharacterId, true) is { IsPlayerCharacter: true } other &&
			other.Account.Id == applicant.Account.Id));

	private static void EnlistCouncilRoll(IFuturemud world, IClan clan, ICharacter applicant, long outgoing)
	{
		var incoming = CharacterInstanceIdentityComparer.IdentityId(applicant);
		var former = clan.Memberships.FirstOrDefault(x => x.MemberId == incoming);
		if (former is null)
		{
			LoanService.OnRollback(() =>
			{
				if (clan.Memberships.FirstOrDefault(x => x.MemberId == incoming) is not { } created) return;
				clan.Memberships.Remove(created);
				applicant.RemoveMembership(created);
				world.SaveManager.Abort(created);
			});
		}

		var touched = new HashSet<long> { incoming, outgoing };
		foreach (var control in clan.ExternalControls.Where(x => x.VassalClan == clan))
		{
			var existing = control.Appointees.ToList();
			if (existing.Any(x => x.MemberId == outgoing || x.Clan == clan && x.MemberId != incoming))
				touched.UnionWith(existing.Select(x => x.MemberId));
			LoanService.OnRollback(() =>
			{
				control.Appointees.Clear();
				control.Appointees.AddRange(existing);
				control.Changed = true;
			});
		}

		foreach (var member in clan.Memberships.Where(x => touched.Contains(x.MemberId)).ToList())
		{
			var appointments = member.Appointments.ToList();
			var rank = member.Rank;
			var grade = member.Paygrade;
			var archived = member.IsArchivedMembership;
			var manager = member.ManagerId;
			var joined = member.JoinDate;
			var actor = member.MemberId == incoming ? applicant : member.MemberCharacter;
			var linked = actor?.ClanMemberships.Contains(member) == true;
			LoanService.OnRollback(() =>
			{
				member.Rank = rank;
				member.Paygrade = grade;
				member.IsArchivedMembership = archived;
				member.ManagerId = manager;
				member.JoinDate = joined;
				member.Appointments.Clear();
				member.Appointments.AddRange(appointments);
				if (actor is not null && linked != actor.ClanMemberships.Contains(member))
				{
					if (linked) actor.AddMembership(member);
					else actor.RemoveMembership(member);
				}
				member.Changed = true;
			});
		}
	}
}
