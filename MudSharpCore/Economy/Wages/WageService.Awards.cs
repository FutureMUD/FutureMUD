#nullable enable
using MudSharp.Community;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Lending;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Wages;

internal static partial class WageService
{
	internal static bool OwnsClaim(IFuturemud world, long clanId, long memberId, long currencyId) =>
		ForClan(world, clanId) is { } group && group.CurrencyId == currencyId &&
		Book(world, group, clanId).Claims.Any(x => x.CharacterId == memberId && x.Owed > 0M);

	internal static bool HasUnresolvedPay(IFuturemud world, long clanId) =>
		ForClan(world, clanId) is { } group && (group.Sources.Any(x => x.ClanId == clanId && !x.Retired) ||
			Book(world, group, clanId).Claims.Length > 0);

	internal static void RememberBackpay(IClanMembership member)
	{
		var original = member.BackPayDiciontary.ToDictionary(x => x.Key, x => x.Value);
		LoanService.OnRollback(() =>
		{
			member.BackPayDiciontary = original;
			member.Changed = true;
		});
	}

	// Keep the native listener, its next date, actual backpay and the source history
	// in one transaction. Approval never creates a second salary clock.
	internal static void Payroll(IFuturemud world, IClan clan, Action<bool> process, Action restore)
	{
		var group = ForClan(world, clan.Id);
		if (group is null)
		{
			process(true);
			return;
		}

		var due = clan.NextPay;
		// Re-registering a past listener can immediately queue a second callback.
		// Never let that callback post the next (still future) period.
		if (due > clan.Calendar.CurrentDateTime) return;
		Atomic(world, group.ZoneId, $"pay:{clan.Id}", () =>
		{
			LoanService.OnRollback(restore);
			var book = Book(world, group, clan.Id);
			if (book.LastAward.Length > 0 && Date(world, book.LastAward) >= due)
			{
				process(false);
				return false;
			}

			foreach (var member in clan.Memberships.Where(x => !x.IsArchivedMembership))
				RememberBackpay(member);
			process(true);
			Save(world, group, Book(world, group, clan.Id) with { LastAward = Stamp(due) });
			return true;
		});
	}

	internal static bool Frozen(IFuturemud world, long clanId, long characterId) =>
		ForClan(world, clanId) is { } group && group.Sources.Any(x => x.CharacterId == characterId && x.ClanId == clanId) &&
		Account(world, group.ZoneId, characterId).Frozen;

	internal static void Award(IFuturemud world, IClanMembership member, IPaygrade grade,
		IAppointment? appointment, decimal increase, long historyId)
	{
		if (!LoanService.GuardingSettlement) return;
		var clan = member.Clan;
		var group = ForClan(world, clan.Id);
		if (group == null || group.CurrencyId != grade.PayCurrency.Id) return;
		var source = group.Sources.SingleOrDefault(s => !s.Retired && s.ClanId == clan.Id &&
			s.CharacterId == member.MemberId && s.OfficeId == (appointment?.Id ?? 0));
		if (source is null || Date(world, source.Effective) > clan.NextPay) return;
		var book = Book(world, group, clan.Id);
		var due = Stamp(clan.NextPay);
		var changed = grade.Id != source.GradeId || source.Monthly != grade.PayAmount || increase < 0;
		Receipt(world, group.ZoneId, $"award:{historyId}", new WageReceipt(group.Id, member.MemberId, due,
			"Award", clan.Id, increase, Reference: historyId, Line: source.OfficeId,
			Detail: changed ? "Review pay grade" : increase < grade.PayAmount ? $"Cap withheld {grade.PayAmount - increase}" : ""));
		if (changed)
		{
			Save(world, group, book with { Review = true, Warning = "The approved rate or pay grade changed. Review native debt." });
			return;
		}
		if (increase <= 0) return;

		var award = new WageAward(member.MemberId, source.OfficeId, historyId, due,
			Stamp(clan.NextPay + MudTimeSpan.FromMinutes(group.DelayMinutes)), increase, increase,
			group.Rate(member.MemberId));
		Save(world, group, book with { Claims = [.. book.Claims, award] });
	}
}
