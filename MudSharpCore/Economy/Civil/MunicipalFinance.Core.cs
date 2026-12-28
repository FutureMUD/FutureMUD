#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MudSharp.TimeAndDate;
using MudSharp.Framework;
using MudSharp.Database;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	private const string FinanceKind = "MunicipalFinance";
	private const string FinanceKey = "book";

	// A lost COMMIT reply must be checked on a separate connection.
	private static T? FreshCivil<T>(IFuturemud world, long zoneId, string kind, string key) where T : class
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var handle = new FMDB();
		return CivilRegistry.For(world).GetFresh<T>(zoneId, kind, key);
	}

	private static MunicipalFinanceBook? FreshFinance(IFuturemud world, Municipality office) =>
		FreshCivil<MunicipalFinanceBook>(world, office.ZoneId, FinanceKind, FinanceKey);

	private static MunicipalFinanceBook? FinanceBook(IFuturemud world, Municipality office) =>
		CivilRegistry.For(world).Get<MunicipalFinanceBook>(office.ZoneId, FinanceKind, FinanceKey);

	private static void SaveFinance(IFuturemud world, Municipality office, MunicipalFinanceBook book) =>
		CivilRegistry.For(world).Put(office.ZoneId, FinanceKind, FinanceKey, book);

	private static long FinanceAccount(Municipality office, long clanId) =>
		clanId == office.LordshipClanId ? office.Finance.LordshipAccountId :
		clanId == office.CivicClanId ? office.Finance.CivicAccountId :
		clanId == office.CourtClanId ? office.Finance.CourtAccountId : 0;

	private static bool ValidFinance(Municipality office)
	{
		var p = office.Finance;
		var accounts = new[] { p.LordshipAccountId, p.CivicAccountId, p.CourtAccountId };
		return p.Enabled && office.CurrencyId > 0 && accounts.All(x => x > 0) && accounts.Distinct().Count() == 3 &&
		       p.CommissionTransfer >= 0 && p.ReserveTransferCap >= 0 && p.LevyCap >= 0 && p.VirtualTaxableTurnover >= 0 && p.VirtualTaxRate is >= 0 and <= 1 &&
		       p.ReserveMonths is >= 1 and <= 12 && p.PayDay is >= 1 and <= 28 && p.PayHour is >= 0 and <= 23 &&
		       p.Rates.All(r => FinanceAccount(office, r.ClanId) != 0 && r.AppointmentId > 0 &&
		                        r.MonthlyAmount > 0 && r.MonthlyAmount == decimal.Truncate(r.MonthlyAmount) && r.Slots > 0) &&
		       p.Rates.Select(r => (r.ClanId, r.AppointmentId)).Distinct().Count() == p.Rates.Length &&
		       p.OrderCaps.All(x => x.Value > 0 && x.Value == decimal.Truncate(x.Value)) &&
		       p.ProtectedBalances.All(x => FinanceAccount(office, x.Key) != 0 && x.Value >= 0 && x.Value == decimal.Truncate(x.Value));
	}

	// Calendar month boundaries use the world's calendar and feed clock.
	// Short months use the final day when the requested payday does not exist.
	private static MudDateTime FinanceAnchor(Municipality office, MudDateTime month)
	{
		month = month.StartOfMonth();
		var next = month + MudTimeSpan.FromMonths(1);
		var day = month + MudTimeSpan.FromDays(office.Finance.PayDay - 1);
		if (day >= next) day = next - MudTimeSpan.FromDays(1);
		return day + MudTimeSpan.FromHours(office.Finance.PayHour);
	}

	internal static MudDateTime FinancePeriod(Municipality office, MudDateTime now)
	{
		var month = now.StartOfMonth();
		var anchor = FinanceAnchor(office, month);
		return now >= anchor ? anchor : FinanceAnchor(office, month - MudTimeSpan.FromMonths(1));
	}

	internal static MudDateTime FinanceNextPeriod(Municipality office, MudDateTime start) =>
		FinanceAnchor(office, start.StartOfMonth() + MudTimeSpan.FromMonths(1));

	// A complete pay period always earns one posted rate, including a short month.
	// Share the first period between successive holders. At the far end of a
	// term, spread the remainder of the funded amount over its final fragment.
	internal static decimal FinanceEarned(Municipality office, MudDateTime start, MudDateTime until, decimal rate, int months)
	{
		if (rate <= 0 || months <= 0 || until <= start) return 0;
		var expiry = start + MudTimeSpan.FromMonths(months);
		if (until >= expiry) return rate * months;
		var earned = 0M;
		var period = FinancePeriod(office, start);
		while (period < until)
		{
			var next = FinanceNextPeriod(office, period);
			var from = period < start ? start : period;
			var to = next > expiry ? expiry : next;
			var span = (to - from).Ticks;
			if (span <= 0) throw new InvalidOperationException("Invalid municipal pay calendar.");
			var amount = to >= expiry ? rate * months - earned : rate * span / (next - period).Ticks;
			if (until < to) return earned + amount * (until - from).Ticks / span;
			earned += amount;
			period = next;
		}
		return earned;
	}

	internal static decimal FinanceHeld(MunicipalFinanceBook book, long accountId)
	{
		var claims = book.Payables.Values.Where(x => x.AccountId == accountId && !x.Collected).Sum(x => x.Amount);
		return claims + book.Terms.Values.Where(x => x.AccountId == accountId && !x.Closed)
			.Sum(x => Math.Max(0M, x.Rate * x.Months - x.Booked));
	}

	private static decimal ProtectedBalance(Municipality office, long accountId)
	{
		var clan = accountId == office.Finance.LordshipAccountId ? office.LordshipClanId :
			accountId == office.Finance.CivicAccountId ? office.CivicClanId :
			accountId == office.Finance.CourtAccountId ? office.CourtClanId : 0;
		return office.Finance.ProtectedBalances.GetValueOrDefault(clan);
	}

	private static decimal OrderCap(Municipality office, MunicipalFinanceBook book, string category) =>
		office.Finance.OrderCaps.GetValueOrDefault(category) + book.BudgetAdjustments.GetValueOrDefault(category);

	internal static decimal FinanceHeld(Municipality office, MunicipalFinanceBook book, long accountId) =>
		FinanceHeld(book, accountId) + (accountId == office.Finance.CivicAccountId
			? book.Reservations.Values.Where(x => x.State == "Pending").Sum(x => x.Amount) : 0M);

	private static string PayKey(long clanId, long appointmentId, long characterId) =>
		$"{clanId}:{appointmentId}:{characterId}";

	private static MudDateTime ParseFinanceDate(IFuturemud world, string value) => new(value, world);

	internal static MunicipalFinanceBook BookEarned(IFuturemud world, Municipality office, MunicipalFinanceBook book,
		MunicipalPayTerm term, MudDateTime until, bool close)
	{
		var start = ParseFinanceDate(world, term.Start);
		var end = ParseFinanceDate(world, term.End);
		if (until > end) until = end;
		if (until < start) until = start;
		var earned = decimal.Floor(FinanceEarned(office, start, until, term.Rate, term.Months));
		var amount = Math.Max(0M, earned - term.Booked);
		var payables = new Dictionary<string, MunicipalPayable>(book.Payables, StringComparer.Ordinal);
		if (amount > 0)
		{
			var receipt = $"salary:{term.TermId}:{earned.ToString("0", CultureInfo.InvariantCulture)}";
			if (payables.ContainsKey(receipt)) throw new InvalidOperationException("Duplicate municipal salary receipt.");
			// Resigning or handing over a commission freezes the entitlement now.
			// Ordinary collection still follows the published calendar, including a short final month.
			var period = FinancePeriod(office, until);
			var payableOn = until <= period ? period : FinanceNextPeriod(office, period);
			payables.Add(receipt, new MunicipalPayable(receipt, term.CharacterId, term.AccountId, amount,
				"Municipal salary", PayableOn: payableOn.GetDateTimeString()));
		}

		var terms = new Dictionary<string, MunicipalPayTerm>(book.Terms, StringComparer.Ordinal)
		{
			[term.Key] = term with { Booked = term.Booked + amount, Closed = close || until >= end }
		};
		return book with { Terms = terms, Payables = payables };
	}
}
