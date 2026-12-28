#nullable enable
using MudSharp.Community;
using MudSharp.Economy.Lending;
using MudSharp.NPC;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Wages;

internal static partial class WageService
{
	private sealed record Disbursement(WageAward Claim, IClanMembership Member, ICharacter Actor, decimal Amount,
		decimal Supplement);

	private static bool Collect(IFuturemud world, WageGroup group, WageDesk desk, MudDateTime now)
	{
		var book = Book(world, group, desk.ClanId);
		var clan = world.Clans.Get(desk.ClanId);
		var zone = Zone(world, group);
		var currency = zone.Currency;
		var unit = Unit(currency);
		bool Defer(string warning, bool hold = false)
		{
			Save(world, group, book with { LastAttempt = Stamp(now), Warning = warning, Review = hold });
			return false;
		}

		if (clan is null) return Defer("The employer is missing.", true);
		if (DeskFailure(clan, zone, desk) is { } failure) return Defer(failure, MissingCashbox(clan, desk));
		var start = WagePolicy.Period(group, now);
		if (book.Period.Length > 0 && Date(world, book.Period) > start) return false;
		var funds = Funds(clan, currency);
		var openingFunds = funds.Total;
		if (funds.Float < 0 || funds.Total < book.ExpectedFunds)
			return Defer("Treasury balance fell outside payroll. Check the cash and reconcile the desk.", true);
		if (book.Period != Stamp(start)) book = book with { Period = Stamp(start), Support = 0, Measured = 0 };
		book = book with
		{
			Measured = book.Measured + funds.Total - (book.ExpectedFunds ?? funds.Total),
			ExpectedFunds = funds.Total
		};

		var members = clan.Memberships.ToDictionary(x => x.MemberId);
		var recipients = new Dictionary<long, ICharacter>();
		var deferred = "";
		var budgets = Commitments(clan, currency, funds.Float);
		var reserved = budgets.Total + members.Values.Sum(m => Math.Max(0, m.BackPayDiciontary.GetValueOrDefault(currency)));
		foreach (var claims in book.Claims.GroupBy(x => x.CharacterId))
		{
			var id = claims.Key;
			if (!members.TryGetValue(id, out var membership) ||
			    membership.BackPayDiciontary.GetValueOrDefault(currency) != book.TrackedDebt(id) ||
			    claims.Any(x => x.Owed <= 0 || x.Owed % unit != 0))
				return Defer($"Review mixed or changed backpay for #{id}.", true);
			var account = Account(world, group.ZoneId, id);
			var actor = account.Frozen ? world.TryGetCharacter(id, true) : world.NPCs.Get(id);
			if (actor is not INPC { IsPrimaryInstance: true, IsGuest: false, IsPlayerCharacter: false } ||
			    actor.Id != id || (!account.Frozen && (!Autonomous(actor) || HasLease(world, group.ZoneId, id))))
			{
				deferred = $"Review control, status or an existing lease for #{id}.";
				continue;
			}
			recipients.Add(id, actor);
			reserved -= claims.Where(x => Date(world, x.CollectAfter) <= now).Sum(c => c.Owed);
		}

		var claimsDue = book.Claims.Where(x => recipients.ContainsKey(x.CharacterId) && Date(world, x.CollectAfter) <= now)
			.OrderBy(x => Date(world, x.Due)).ThenBy(x => x.CharacterId).ThenBy(x => x.HistoryId).ToList();
		if (claimsDue.Count == 0) return Defer(deferred);
		var available = WagePolicy.Floor(Math.Max(0, funds.Accessible - desk.Hold - Math.Max(0M, reserved)), unit);
		// A bank restriction is not a loss of income. Do not subsidise inaccessible deposits.
		var cap = group.IncomeEnabled && funds.Accessible == funds.Total && book.ExpectedFunds >= desk.Hold
			? WagePolicy.Floor(WagePolicy.Supplement(decimal.MaxValue, desk.IncomeCap, book.Measured, book.Support), unit)
			: 0M;
		var transfers = new List<Disbursement>();
		var left = book.Claims.ToDictionary(x => x.HistoryId);
		foreach (var period in claimsDue.GroupBy(x => x.Due))
		{
			var ordinary = WagePolicy.Divide(period.Select(x => new WageShare(x.HistoryId, x.Owed)).ToList(),
				available, unit, book.Rotation);
			available -= ordinary.Values.Sum();
			var eligible = period.Where(x => Date(world, x.Due) >= start &&
				StillAppointed(group, members[x.CharacterId], x) && !Account(world, group.ZoneId, x.CharacterId).Frozen)
				.Select(x => new WageShare(x.HistoryId, x.Owed - ordinary[x.HistoryId])).Where(x => x.Amount > 0).ToList();
			var extras = WagePolicy.Divide(eligible, cap, unit, book.Rotation);
			cap -= extras.Values.Sum();
			foreach (var claim in period)
			{
				var supplement = extras.GetValueOrDefault(claim.HistoryId);
				var amount = ordinary[claim.HistoryId] + supplement;
				if (amount <= 0) continue;
				transfers.Add(new Disbursement(claim, members[claim.CharacterId], recipients[claim.CharacterId], amount, supplement));
				left[claim.HistoryId] = claim with { Owed = claim.Owed - amount };
			}
		}

		var actual = transfers.Sum(x => x.Amount - x.Supplement);
		Withdraw(clan, currency, funds, budgets.Float, actual, now);
		foreach (var transfer in transfers) Pay(world, group, desk, now, transfer);
		var remaining = left.Values.Where(x => x.Owed > 0).ToArray();
		Save(world, group, book with
		{
			OtherPay = book.OtherPay.Where(x => remaining.Any(c => c.CharacterId == x.Key))
				.ToDictionary(x => x.Key, x => x.Value),
			Claims = remaining, LastAttempt = Stamp(now), ExpectedFunds = openingFunds - actual,
			Support = book.Support + transfers.Sum(x => x.Supplement),
			Rotation = book.Rotation == int.MaxValue ? 0 : book.Rotation + 1,
			Warning = deferred.Length != 0 ? deferred : remaining.Length > 0 ? "Outstanding pay remains due." : ""
		});
		return transfers.Count > 0;
	}

	private static void Pay(IFuturemud world, WageGroup group, WageDesk desk, MudDateTime now, Disbursement transfer)
	{
		var (claim, member, actor, gross, extra) = transfer;
		var zone = Zone(world, group);
		var currency = zone.Currency;
		var step = Unit(currency);
		var account = CurrentAccount(world, group, claim.CharacterId, now);
		if (member.BackPayDiciontary.GetValueOrDefault(currency) < gross || account.Settled && !account.Frozen)
			throw new InvalidOperationException("This wage payment needs probate or payroll review.");
		RememberBackpay(member);
		member.BackPayDiciontary[currency] -= gross;
		member.Changed = true;
		var entry = ClanPayrollHistoryEntry.Create(member, currency, -gross, ClanPayrollHistoryType.PayCollected,
			$"Household collection for award #{claim.HistoryId}");
		var assessed = zone.CalculateIncomeTax(actor, IncomeType.SalariesPaid, gross);
		var tax = IncomeTaxCalculation.WithholdingForCash(currency, gross, assessed);
		if (tax < 0 || tax > gross || tax % step != 0)
			throw new InvalidOperationException("The withholding cannot be paid in this currency.");
		if (tax > 0)
		{
			var revenue = zone.TotalRevenueHeld;
			LoanService.OnRollback(() => zone.TotalRevenueHeld = revenue);
			if (!zone.TryReceiveTaxRevenue(currency, tax, actor, member.Clan, "SalaryWithholding",
				    "Wage withholding", Key(entry.Id))) throw new InvalidOperationException("Withholding was refused.");
		}

		var net = gross - tax;
		var before = VirtualCashLedger.Balance(account, currency);
		var split = account.Frozen ? new WageAllocation(account, 0, 0, 0) :
			WagePolicy.Allocate(group, account, before, net, claim.Rate, step);
		if (extra > 0)
		{
			Receipt(world, group.ZoneId, $"income:{entry.Id}", new WageReceipt(group.Id, actor.Id, Stamp(now),
				"Local income", member.Clan.Id, extra, Reference: entry.Id, Detail: desk.Income, AwardId: claim.HistoryId));
			world.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(EconomicActivityType.Other,
				EconomicVolumeClassification.Source, currency.Id, extra, zone.Id, null, "LocalIncome",
				account.Id, account.FrameworkItemType, entry.Id, "ClanPayrollHistory", desk.Income));
		}
		VirtualCashLedger.Credit(account, currency, net, null, member.Clan, "WagePayment",
			"Net pay received", now, entry);
		if (split.Expenses > 0 && !VirtualCashLedger.Debit(account, currency, split.Expenses, null, null,
			    "HouseholdCosts", "Unrepresented board, domestic services and dependants", null, now, out var error, entry))
			throw new InvalidOperationException(error);
		if (split.Expenses > 0)
			world.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(EconomicActivityType.Service,
				EconomicVolumeClassification.Sink, currency.Id, split.Expenses, zone.Id, account.Id,
				account.FrameworkItemType, null, "HouseholdCosts", entry.Id, "ClanPayrollHistory", "Domestic costs"));
		Save(world, split.Account);
		LatePayment(world, group, split.Account, entry.Id, net);
		Receipt(world, group.ZoneId, $"pay:{entry.Id}", new WageReceipt(group.Id, actor.Id, Stamp(now),
			account.Frozen ? "EstatePay" : "Payment", member.Clan.Id, gross, split.Expenses, extra, tax,
			entry.Id, claim.OfficeId, extra > 0 ? desk.Income : "", AwardId: claim.HistoryId));
	}
}
