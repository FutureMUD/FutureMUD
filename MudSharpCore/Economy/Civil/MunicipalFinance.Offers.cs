#nullable enable
using System;
using MudSharp.Character;
using System.Linq;
using MudSharp.Framework;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	// Offers do not reserve or create funds. Acceptance repeats these checks and
	// opens the term in a guarded transaction.
	internal static bool CanOpenMunicipalPay(IFuturemud world, Municipality office, long clanId,
		long appointmentId, long characterId, out string error)
	{
		error = "";
		if (!office.Finance.Enabled) return true;
		if (!ValidFinance(office)) { error = "The municipal payroll is not configured."; return false; }
		var rate = office.Finance.Rates.FirstOrDefault(x => x.ClanId == clanId && x.AppointmentId == appointmentId);
		if (rate is null) return true;
		var character = world.TryGetCharacter(characterId, true);
		if (character is null || character.State.IsDead()) { error = "The appointee cannot serve."; return false; }
		if (!character.IsPlayerCharacter)
		{
			if (office.RetainerIds.Contains(characterId)) return true;
			error = "This NPC is not on the in-kind municipal roll.";
			return false;
		}
		var book = FinanceBook(world, office);
		if (book is null || !book.Commissioned) { error = "The municipal treasury is not commissioned."; return false; }
		var now = Date(world, office);
		var key = PayKey(clanId, appointmentId, characterId);
		if (book.Terms.TryGetValue(key, out var previous) && !previous.Closed)
		{
			var end = ParseFinanceDate(world, previous.End);
			if (end > now) return true;
			book = BookEarned(world, office, book, previous, end, true);
		}
		if (book.Terms.Values.Count(x => !x.Closed && x.ClanId == clanId && x.AppointmentId == appointmentId) >= rate.Slots)
		{
			error = "The funded places in this office are full.";
			return false;
		}
		var account = world.BankAccounts.Get(FinanceAccount(office, clanId));
		var owner = world.Clans.Get(clanId);
		if (account is null || owner is null || account.AccountStatus != BankAccountStatus.Active ||
		    account.Currency.Id != office.CurrencyId || !account.IsAccountOwner(owner))
		{
			error = "The municipal pay account is unavailable.";
			return false;
		}
		var shortfall = decimal.Ceiling(rate.MonthlyAmount * office.Finance.ReserveMonths -
		                                (account.CurrentBalance - FinanceHeld(office, book, account.Id)));
		if (shortfall <= 0) return true;
		if (book.PeriodStart != FinancePeriod(office, now).GetDateTimeString())
		{
			error = "The treasury is awaiting its monthly review.";
			return false;
		}
		var zone = world.EconomicZones.Get(office.ZoneId);
		if (zone is null || zone.Currency.Id != office.CurrencyId)
		{
			error = "The municipal tax account is unavailable.";
			return false;
		}
		var tax = ReadRealTaxes(zone, book.LastTaxEntryId);
		var newlyMeasured = Math.Max(0M, tax.Amount);
		var real = decimal.Floor(Math.Min(Math.Max(0M, zone.TotalRevenueHeld),
			Math.Max(0M, book.UnallocatedRealTax + newlyMeasured)));
		var ceiling = decimal.Floor(office.Finance.VirtualTaxableTurnover * office.Finance.VirtualTaxRate);
		var virtualTax = VirtualTaxFor(ceiling, book.PeriodMeasuredTax + newlyMeasured, book.PeriodVirtualTax, shortfall);
		if (real + virtualTax >= shortfall) return true;
		error = "There is insufficient uncommitted money or tax headroom for the funded term.";
		return false;
	}
}
