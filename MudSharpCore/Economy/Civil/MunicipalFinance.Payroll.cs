#nullable enable
using System;
using MudSharp.Character;
using System.Collections.Generic;
using System.Linq;
using MudSharp.Framework;
using MudSharp.Economy.Lending;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	internal static bool TryOpenMunicipalPay(IFuturemud world, Municipality office, long clanId,
		long appointmentId, long characterId, out string error)
	{
		var token = Guid.NewGuid().ToString("N");
		if (LoanService.GuardingSettlement || !office.Finance.Enabled ||
		    office.Finance.Rates.All(x => x.ClanId != clanId || x.AppointmentId != appointmentId) ||
		    world.TryGetCharacter(characterId, true) is { IsPlayerCharacter: false })
			return OpenMunicipalPayCore(world, office, clanId, appointmentId, characterId, token, out error);
		string failure = "";
		bool result;
		try
		{
			result = LoanService.GuardedTransaction(world,
				() => OpenMunicipalPayCore(world, office, clanId, appointmentId, characterId, token, out failure),
				_ => FreshFinance(world, office)
					?.Terms.GetValueOrDefault(PayKey(clanId, appointmentId, characterId))?.TermId == token);
		}
		catch (Exception ex) when (LoanService.IsDatabaseFailure(ex))
		{
			failure = "The funded appointment could not be recorded. Check the treasury before retrying.";
			result = false;
		}
		error = failure;
		return result;
	}

	private static bool OpenMunicipalPayCore(IFuturemud world, Municipality office, long clanId,
		long appointmentId, long characterId, string token, out string error)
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
			if (ParseFinanceDate(world, previous.End) > now) return true;
			book = BookEarned(world, office, book, previous, ParseFinanceDate(world, previous.End), true);
		}

		var active = book.Terms.Values.Count(x => !x.Closed && x.ClanId == clanId && x.AppointmentId == appointmentId);
		if (active >= rate.Slots) { error = "The funded places in this office are full."; return false; }
		var accountId = FinanceAccount(office, clanId);
		var account = world.BankAccounts.Get(accountId);
		var required = rate.MonthlyAmount * office.Finance.ReserveMonths;
		var owner = world.Clans.Get(clanId);
		if (account is null || owner is null || account.AccountStatus != BankAccountStatus.Active ||
		    account.Currency.Id != office.CurrencyId || !account.IsAccountOwner(owner))
		{
			error = "The municipal pay account is unavailable.";
			return false;
		}
		var shortfall = decimal.Ceiling(required - (account.CurrentBalance - FinanceHeld(office, book, accountId)));
		if (!FundMunicipalTerm(world, office, book, accountId, shortfall, out book))
		{
			error = "There is insufficient uncommitted money or tax headroom for the funded term.";
			return false;
		}

		var terms = new Dictionary<string, MunicipalPayTerm>(book.Terms, StringComparer.Ordinal)
		{
			[key] = new(key, token, clanId, appointmentId, characterId, accountId,
				rate.MonthlyAmount, office.Finance.ReserveMonths, now.GetDateTimeString(), (now + MudTimeSpan.FromMonths(office.Finance.ReserveMonths)).GetDateTimeString(),
				FinancePeriod(office, now).GetDateTimeString())
		};
		SaveFinance(world, office, book with { Terms = terms });
		return true;
	}

	internal static bool MunicipalPayCurrent(IFuturemud world, Municipality office, long clanId,
		long appointmentId, long characterId)
	{
		if (!office.Finance.Enabled) return true;
		var rate = office.Finance.Rates.FirstOrDefault(x => x.ClanId == clanId && x.AppointmentId == appointmentId);
		if (rate is null) return true;
		var character = world.TryGetCharacter(characterId, true);
		if (character is not null && !character.IsPlayerCharacter) return office.RetainerIds.Contains(characterId);
		var book = FinanceBook(world, office);
		return book != null && book.Terms.TryGetValue(PayKey(clanId, appointmentId, characterId), out var term) &&
		       !term.Closed && Date(world, office) < ParseFinanceDate(world, term.End);
	}

	internal static void CloseMunicipalPay(IFuturemud world, Municipality office, long clanId,
		long appointmentId, long characterId)
	{
		if (!office.Finance.Enabled) return;
		var book = FinanceBook(world, office);
		if (book is null || !book.Terms.TryGetValue(PayKey(clanId, appointmentId, characterId), out var term) ||
		    term.Closed) return;
		SaveFinance(world, office, BookEarned(world, office, book, term, Date(world, office), true));
	}

	private static MunicipalFinanceBook AdvancePayroll(IFuturemud world, Municipality office,
		MunicipalFinanceBook book, MudDateTime now)
	{
		var boundary = FinancePeriod(office, now);
		var period = boundary.GetDateTimeString();
		foreach (var term in book.Terms.Values.Where(x => !x.Closed).ToArray())
		{
			var end = ParseFinanceDate(world, term.End);
			if (now >= end)
			{
				book = BookEarned(world, office, book, term, end, true);
			}
			else if (term.LastPeriod != period)
			{
				// A world clock rewind must never reverse or double-pay a booked term.
				var start = ParseFinanceDate(world, term.Start);
				if (boundary > start)
				{
					book = BookEarned(world, office, book, term, boundary, false);
				}
				var terms = new Dictionary<string, MunicipalPayTerm>(book.Terms, StringComparer.Ordinal);
				terms[term.Key] = terms[term.Key] with { LastPeriod = period };
				book = book with { Terms = terms };
			}
		}
		return book;
	}

	internal static void FinanceCheckpoint(IFuturemud world, Municipality office) => FinancePulse(world, office);
}
