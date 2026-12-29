#nullable enable
using MudSharp.Community;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Shoppers;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;
using MudSharp.TimeAndDate.Intervals;

namespace MudSharp.Economy.Wages;

internal static partial class WageService
{
	private static string Money(IEconomicZone zone, decimal amount) =>
		zone.Currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue();

	private static string When(MudDateTime date) =>
		date.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Immortal).ColourValue();

	internal static string DeskReport(ICharacter actor, WageGroup group, WageDesk desk, bool details)
	{
		var world = actor.Gameworld;
		var zone = Zone(world, group);
		var clan = world.Clans.Get(desk.ClanId);
		if (clan is null) return $"Missing employer #{desk.ClanId.ToStringN0(actor)}.".ColourError();
		var funds = Funds(clan, zone.Currency);
		var book = Book(world, group, clan.Id);
		var payroll = group.Sources.Where(x => x.ClanId == clan.Id && !x.Retired).Sum(x => x.Monthly);
		var all = clan.Memberships.Sum(x => x.BackPayDiciontary.GetValueOrDefault(zone.Currency));
		var owing = book.Claims.Sum(x => x.Owed);
		var budgets = Commitments(clan, zone.Currency, funds.Float);
		var shortfall = Math.Max(0M, payroll - Math.Max(0M, funds.Accessible - desk.Hold - budgets.Total - all));
		string Format(decimal amount) => Money(zone, amount);
		var sb = new StringBuilder();
		sb.AppendLine($"{clan.Name.ColourName()} #{clan.Id.ToStringN0(actor)}, next payroll {When(clan.NextPay)}. Monthly orders {Format(payroll)}.");
		sb.AppendLine($"Available funds {Format(funds.Accessible)}, protected {Format(desk.Hold)}, budgets {Format(budgets.Total)}, household arrears {Format(owing)}, other debts {Format(all - owing)}.");
		sb.AppendLine($"Next shortfall before receipts {Format(shortfall)}. Desk open {(!desk.Closed && !book.Review && DeskFailure(clan, zone, desk) == null).ToColouredString()}.");
		if (details)
		{
			sb.AppendLine($"Room #{desk.RoomId.ToStringN0(actor)}, fixture #{desk.FixtureId.ToStringN0(actor)}, cashbox #{desk.CashboxId.ToStringN0(actor)}, coin {Format(funds.Coin)}, virtual {Format(funds.Float)}, bank {Format(funds.Deposit)}.");
			sb.AppendLine($"{desk.Income.ColourName()} limit {Format(desk.IncomeCap)}, counted receipts {Format(book.Measured)}, applied {Format(book.Support)}. Excluded shops {desk.ExcludedShops.Select(x => x.ToStringN0(actor)).ListToString()}.");
			foreach (var claims in book.Claims.GroupBy(x => x.CharacterId))
			{
				var actual = clan.Memberships.SingleOrDefault(x => x.MemberId == claims.Key)
					?.BackPayDiciontary.GetValueOrDefault(zone.Currency);
				var extra = book.OtherPay.GetValueOrDefault(claims.Key);
				if (extra > 0 || actual != book.TrackedDebt(claims.Key))
					sb.AppendLine($"#{claims.Key.ToStringN0(actor)} native debt {(actual.HasValue ? Format(actual.Value) : "unknown")}, approved {Format(claims.Sum(x => x.Owed))}, separate {Format(extra)}.");
			}
			var issue = DeskFailure(clan, zone, desk) ?? book.Warning;
			if (issue.Length > 0) sb.AppendLine(issue.ColourError());
		}
		return sb.ToString().TrimEnd();
	}

	internal static string Preview(ICharacter actor, WageGroup group, int days)
	{
		var world = actor.Gameworld;
		var zone = Zone(world, group);
		var now = zone.FinancialPeriodReferenceCalendar.CurrentDateTime;
		var end = now + MudTimeSpan.FromDays(days);
		var sb = new StringBuilder();
		sb.AppendLine($"#{group.Id.ToStringN0(actor)} {group.Name.ColourName()} in {zone.Name.ColourName()} - {group.Status.DescribeEnum().ColourValue()}");
		sb.AppendLine($"Shopping {group.LocalPercent.ToStringN0(actor)}%, saving {group.SavePercent.ToStringN0(actor)}%, target {group.SavingTargetPercent.ToStringN0(actor)}%. Background income {group.IncomeEnabled.ToColouredString()}.");
		sb.AppendLine($"Month begins on day {group.PeriodDay.ToStringN0(actor)} at hour {group.PeriodHour.ToStringN0(actor)}. Collection delay {group.DelayMinutes.ToStringN0(actor)} game minutes. Schedules started {group.Commissioned.ToColouredString()}.");
		foreach (var desk in group.Desks) sb.AppendLine(DeskReport(actor, group, desk, true));
		foreach (var x in group.Sources)
		{
			var name = world.NPCs.Get(x.CharacterId)?.Name ?? "Absent";
			var role = x.OfficeId == 0 ? "rank" : $"office #{x.OfficeId.ToStringN0(actor)}";
			sb.AppendLine($"#{x.CharacterId.ToStringN0(actor)} {name.ColourName()}, clan #{x.ClanId.ToStringN0(actor)}, {role}, {Money(zone, x.Monthly)} from {When(Date(world, x.Effective))}{(x.Retired ? " (retired)" : "")}.");
		}

		var maximum = 0M;
		foreach (var buyer in Shoppers(world, group))
		{
			var date = buyer.NextShop;
			var step = buyer.ShoppingInterval;
			var visits = 0;
			if (!buyer.IsPaired && world.Shoppers.Get(buyer.PopulationShopperId) is PopulationShopper source)
			{
				date = source.ShoppingInterval.GetNextDateTimeAfter(source.NextShop);
				step = new RecurringInterval { Type = IntervalType.Daily, IntervalAmount = 2 * source.ShoppingInterval.IntervalAmount };
			}
			for (var next = date; next < end && visits < 10000 && next >= now; visits++)
			{
				var later = step.GetNextDateTimeAfter(next);
				if (later <= next) break;
				next = later;
			}
			maximum += visits * buyer.Limit;
			sb.AppendLine($"#{buyer.Id.ToStringN0(actor)} {buyer.Name.ColourName()} after #{buyer.PopulationShopperId.ToStringN0(actor)}. First {When(date)}, {visits.ToStringN0(actor)} possible, up to {Money(zone, buyer.Limit)} each. {PreviewLine(buyer, world)}");
		}
		var receipts = CivilRegistry.For(world).All<WageReceipt>(ReceiptKind).Where(x => x.GroupId == group.Id).ToArray();
		sb.AppendLine($"Over {days.ToStringN0(actor)} game days if active now, maximum {Money(zone, maximum)}. Historical missed visits {receipts.Count(x => x.Action == "Skipped").ToStringN0(actor)}.");
		sb.AppendLine($"Paid {Money(zone, receipts.Where(x => x.Action is "Payment" or "EstatePay").Sum(x => x.Gross))}, background income {Money(zone, receipts.Sum(x => x.Supplement))}, household costs {Money(zone, receipts.Sum(x => x.Household))}.");
		sb.AppendLine((Validate(world, group) ?? "Mandates and schedules agree.").ColourValue());
		return sb.ToString().TrimEnd();
	}

	internal static string Statement(ICharacter actor, WageGroup group, long person, int page)
	{
		var world = actor.Gameworld;
		var zone = Zone(world, group);
		var account = Account(world, zone.Id, person);
		var balance = VirtualCashLedger.Balance(account, zone.Currency);
		string Format(decimal amount) => Money(zone, amount);
		var receipts = CivilRegistry.For(world).All<WageReceipt>(ReceiptKind)
			.Where(x => x.CharacterId == person && x.GroupId == group.Id)
			.OrderByDescending(x => Date(world, x.Date)).ThenByDescending(x => x.Reference).ToList();
		var payments = receipts.Where(x => x.Action is "Payment" or "EstatePay").ToList();
		var sb = new StringBuilder();
		sb.AppendLine($"{group.Name.ColourName()} household #{person.ToStringN0(actor)}, frozen {account.Frozen.ToColouredString()}.");
		var owed = group.Desks.Sum(x => Book(world, group, x.ClanId).Claims.Where(c => c.CharacterId == person).Sum(c => c.Owed));
		sb.AppendLine($"Earned {Format(receipts.Where(x => x.Action == "Award").Sum(x => x.Gross))}, owed {Format(owed)}, paid {Format(payments.Sum(x => x.Gross))}, withheld {Format(payments.Sum(x => x.Tax))}.");
		sb.AppendLine($"Purse {Format(account.Available(balance))}, savings {Format(account.Savings)}, held {Format(account.Held)}, rounding reserve {Format(account.RoundingReserve)}. Estate #{account.EstateId.ToStringN0(actor)}.");
		sb.AppendLine($"Domestic costs {Format(payments.Sum(x => x.Household))}, purchases {Format(receipts.Where(x => x.Action == "Purchase").Sum(x => x.Gross))}, probate {Format(receipts.Where(x => x.Action == "Probate").Sum(x => x.Gross))}.");
		sb.AppendLine($"Page {page.ToStringN0(actor)} of {Math.Max(1, (receipts.Count + 19) / 20).ToStringN0(actor)}.");
		foreach (var r in receipts.Skip((page - 1) * 20).Take(20))
			sb.AppendLine($"{When(Date(world, r.Date))} {r.Action.ColourName()} #{r.SourceId.ToStringN0(actor)} {Format(r.Gross)}, tax {Format(r.Tax)}, domestic {Format(r.Household)}, support {Format(r.Supplement)}, ref #{r.Reference.ToStringN0(actor)}, award #{r.AwardId.ToStringN0(actor)}. {r.Detail}");
		return sb.ToString().TrimEnd();
	}
}
