#nullable enable
using MudSharp.Community;
using MudSharp.Economy.Civil;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Intervals;

namespace MudSharp.Economy.Wages;

internal static partial class WageService
{
	internal sealed record Amendment(long GroupId, long ActorId, string At, string Reason, WageGroup? Before,
		WageGroup After, WageBook? OldDesk, WageBook? NewDesk);

	internal static bool NeedsService(IEconomicZone zone) => Groups(zone.Gameworld)
		.Any(x => x.ZoneId == zone.Id && x.Status != WageStatus.Draft &&
			(x.Commissioned || x.Sources.Any(s => !s.Retired || Owed(zone.Gameworld, x, s.CharacterId) > 0 ||
				VirtualCashLedger.HasOutstandingBalance(Account(zone.Gameworld, zone.Id, s.CharacterId)))));

	internal static bool Editable(WageGroup group) =>
		!group.Commissioned && group.Status is WageStatus.Draft or WageStatus.Stopped;

	internal static string? Identify(IFuturemud world, WageGroup group, long person, long employer,
		long office, out WageSource? source)
	{
		source = null;
		var zone = Zone(world, group);
		if (!zone.EstatesEnabled) return "Enable estates in this zone before enrolling a household.";
		if (!Autonomous(world.NPCs.Get(person)) || Account(world, zone.Id, person).Frozen)
			return "Choose an autonomous permanent NPC with no outstanding probate restriction.";
		if (HasLease(world, group.ZoneId, person))
			return "Review this household's real lease before assigning domestic costs.";
		if (Groups(world).Any(x => x.Id != group.Id && x.ZoneId == group.ZoneId &&
		    x.Sources.Any(y => y.CharacterId == person))) return "A group already covers this household.";
		var desk = group.Desks.SingleOrDefault(x => x.ClanId == employer);
		var clan = world.Clans.Get(employer);
		if (clan is null || desk is null) return "Configure this employer's administration desk first.";
		if (DeskFailure(clan, zone, desk) is { } failure) return failure;
		if (clan.PayInterval is not { Type: IntervalType.Monthly, IntervalAmount: 1 })
			return "The first household plan needs a monthly payroll.";
		var member = clan.Memberships.SingleOrDefault(x => x.MemberId == person && !x.IsArchivedMembership);
		if (member == null || MunicipalService.ReplacesNativePay(world, employer, person, office))
			return "Check active service and any municipal pay mandate.";
		var grade = office == 0 ? member.Paygrade : member.Appointments.FirstOrDefault(x => x.Id == office)?.Paygrade;
		if (grade?.PayCurrency != zone.Currency || grade.PayAmount <= 0 || grade.PayAmount % Unit(zone.Currency) != 0)
			return "Choose a current rank or appointment paid in whole local denominations.";
		if (member.BackPayDiciontary.GetValueOrDefault(zone.Currency) !=
		    Book(world, group, employer).TrackedDebt(person))
			return "Reconcile the member's mixed or pre-existing backpay before approval.";
		source = new WageSource(person, employer, office, grade.PayAmount, grade.Id, Stamp(clan.NextPay));
		return null;
	}

	internal static string? Validate(IFuturemud world, WageGroup group)
	{
		if (!group.ValidPolicy) return "Check the policy and period.";
		var zone = Zone(world, group);
		var unit = Unit(zone.Currency);
		if (!group.Sources.Any(x => !x.Retired) && !group.Desks.Any(x => Book(world, group, x.ClanId).Claims.Length > 0))
			return "Enrol a named source first.";
		if (group.Desks.DistinctBy(x => x.ClanId).Count() != group.Desks.Length ||
		    group.Sources.Where(x => !x.Retired).GroupBy(x => (x.CharacterId, x.ClanId, x.OfficeId)).Any(x => x.Count() > 1))
			return "A desk or pay source appears more than once.";
		foreach (var desk in group.Desks)
		{
			var clan = world.Clans.Get(desk.ClanId);
			if (clan is null || Groups(world).Any(x => x.Id != group.Id && x.Desks.Any(d => d.ClanId == clan.Id)))
				return "An employer is missing or already has another pay mandate.";
			if (DeskFailure(clan, zone, desk) is { } deskError) return deskError;
			if (desk.Hold % unit != 0 || desk.IncomeCap % unit != 0 ||
			    desk.ExcludedShops.Any(x => world.Shops.Get(x)?.EconomicZone != zone))
				return "Check the desk's denominations and excluded shops.";
			var book = Book(world, group, desk.ClanId);
			if (book.Review || Funds(clan, zone.Currency).Total < book.ExpectedFunds)
				return $"Reconcile desk #{desk.ClanId} before approval.";
		}
		foreach (var source in group.Sources.Where(x => !x.Retired))
		{
			var error = Identify(world, group, source.CharacterId, source.ClanId, source.OfficeId, out var current);
			if (error != null) return $"Member #{source.CharacterId}. {error}";
			if (current!.GradeId != source.GradeId || current.Monthly != source.Monthly)
				return $"Review the pay grade for member #{source.CharacterId}.";
			var member = world.Clans.Get(source.ClanId)!.Memberships.Single(x => x.MemberId == source.CharacterId);
			var posts = member.Appointments.Where(x => x.Paygrade?.PayCurrency == zone.Currency && x.Paygrade.PayAmount > 0)
				.Select(x => x.Id).ToList();
			if (member.Paygrade?.PayCurrency == zone.Currency && member.Paygrade.PayAmount > 0) posts.Add(0);
			if (posts.Any(id => !MunicipalService.ReplacesNativePay(world, source.ClanId, source.CharacterId, id) &&
			                    !group.Sources.Any(x => !x.Retired && x.CharacterId == source.CharacterId &&
			                        x.ClanId == source.ClanId && x.OfficeId == id)))
				return $"Member #{source.CharacterId} has other pay on this roll. Resolve the combined debt first.";
		}
		return CheckChoices(world, group);
	}

	// A bonus shares the native member/currency balance with wages. A clerk may
	// identify an exact positive surplus, but cannot edit either balance here.
	internal static WageBook? Separate(WageBook book, long person, decimal total, decimal surplus)
	{
		if (!book.Review || surplus <= 0M) return null;
		var approved = book.Claims.Where(x => x.CharacterId == person).Sum(x => x.Owed);
		if (approved <= 0M || total - approved != surplus ||
		    book.OtherPay.GetValueOrDefault(person) == surplus) return null;
		return book with { OtherPay = new Dictionary<long, decimal>(book.OtherPay) { [person] = surplus } };
	}

	internal static void Amend(ICharacter actor, WageGroup? old, WageGroup next, string reason,
		WageBook? reconciled = null, bool restore = false)
	{
		var world = actor.Gameworld;
		var zone = Zone(world, next);
		var now = zone.FinancialPeriodReferenceCalendar.CurrentDateTime;
		Atomic(world, zone.Id, $"edit:{next.Id}", () =>
		{
			if (Group(world, next.Id) != old)
				throw new InvalidOperationException("The wage group changed. Recheck its preview.");
			// Stopping before the first payday returns the group to editable mode.
			// Discard live drafts just as we do when restoring a paired schedule.
			var disarm = restore || old != null && !Editable(old) && Editable(next);
			if (disarm || old is { Status: WageStatus.Active } && next.Status != WageStatus.Active)
			{
				foreach (var shopper in Shoppers(world, next))
				{
					SkipOutstanding(world, next, shopper, "Closed by a payroll officer.");
					if (disarm) shopper.Arm(next, false);
				}
			}
			if (next.Collecting && old is not { Collecting: true })
			{
				foreach (var desk in next.Desks)
				{
					var book = Book(world, next, desk.ClanId);
					if (!book.ExpectedFunds.HasValue)
						Save(world, next, book with { ExpectedFunds = Funds(world.Clans.Get(desk.ClanId)!, zone.Currency).Total });
				}
			}
			var previous = reconciled == null ? null : Book(world, next, reconciled.ClanId);
			if (reconciled != null) Save(world, next, reconciled);
			Save(world, next);
			CivilRegistry.For(world).Put(zone.Id, "WageChange", Guid.NewGuid().ToString("N"),
				new Amendment(next.Id, actor.Id, Stamp(now), reason, old, next, previous, reconciled));
			return true;
		});
		Attach(world);
	}
}
