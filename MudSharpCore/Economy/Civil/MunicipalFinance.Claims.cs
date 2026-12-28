#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using MudSharp.Character;
using MudSharp.Community;
using MudSharp.Economy.Lending;
using MudSharp.Framework;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	private static MunicipalPayable[] Uncollected(MunicipalFinanceBook book, long characterId) =>
		book.Payables.Values.Where(x => !x.Collected && x.CharacterId == characterId).ToArray();

	// Probate transfers the whole debt. Only a living claimant waits for the pay run.
	private static MunicipalPayable[] Collectible(IFuturemud world, Municipality office, MunicipalFinanceBook book,
		long characterId)
	{
		var now = Date(world, office);
		return Uncollected(book, characterId).Where(x =>
			string.IsNullOrEmpty(x.PayableOn) || ParseFinanceDate(world, x.PayableOn) <= now).ToArray();
	}

	internal static bool ReportPayday(ICharacter actor)
	{
		var identity = CharacterInstanceIdentityComparer.IdentityId(actor);
		var office = Offices(actor.Gameworld).FirstOrDefault(x =>
			FinanceBook(actor.Gameworld, x) is { } book && Collectible(actor.Gameworld, x, book, identity).Length > 0);
		if (office is null) return false;
		actor.Send("You have municipal pay or civic receipts waiting. Visit the municipal pay desk and use MUNICIPAL FINANCE CLAIM.");
		return true;
	}

	private static bool ClaimMunicipalPay(ICharacter actor, Municipality office, out string message)
	{
		message = "";
		var world = actor.Gameworld;
		var identity = CharacterInstanceIdentityComparer.IdentityId(actor);
		var book = FinanceBook(world, office);
		var claims = book is null ? [] : Collectible(world, office, book, identity);
		if (book is null || claims.Length == 0)
		{
			message = book is not null && Uncollected(book, identity).Length > 0
				? "Your earned stipend is recorded for the next municipal payday."
				: "There is no municipal pay or civic receipt waiting for you.";
			return false;
		}
		var currency = world.Currencies.Get(office.CurrencyId);
		var total = claims.Sum(x => x.Amount);
		if (currency is null || total <= 0)
		{
			message = "The municipal currency is unavailable.";
			return false;
		}
		var coins = currency.FindCoinsForAmount(total, out var exact);
		if (!exact)
		{
			message = "The pay desk cannot make the exact amount in coin. Your credit remains recorded.";
			return false;
		}

		string failure = "";
		bool Collect()
		{
			var current = FinanceBook(world, office);
			if (current is null || claims.Any(x => !current.Payables.TryGetValue(x.Key, out var live) || live.Collected))
			{
				failure = "These receipts have already been collected.";
				return false;
			}
			var groups = claims.GroupBy(x => x.AccountId).ToArray();
			var accounts = groups.Select(x => (Id: x.Key, Amount: x.Sum(y => y.Amount),
				Account: world.BankAccounts.Get(x.Key))).ToArray();
			if (accounts.Any(x => x.Account is null || x.Account.AccountStatus != BankAccountStatus.Active ||
			                      x.Account.Currency.Id != currency.Id ||
			                      x.Account.BankAccountType.QuoteTransactionWithdrawalFees(x.Account, x.Amount) != 0 ||
			                      x.Account.CurrentBalance < x.Amount) ||
			    accounts.GroupBy(x => x.Account!.Bank.Id).Any(x =>
				    x.Sum(y => y.Amount) > x.First().Account!.Bank.CurrencyReserves[currency]))
			{
				failure = "The pay desk cannot settle these receipts now. Your credit remains recorded.";
				return false;
			}
			foreach (var entry in accounts)
			{
				var account = entry.Account!;
				WithAccountDebit(world, account.Id, entry.Amount, () =>
				{
					if (!account.CanWithdraw(entry.Amount, false).Truth) throw new InvalidOperationException("The pay desk cannot withdraw from its treasury.");
					account.WithdrawFromTransaction(entry.Amount, "Municipal pay desk collection");
					return true;
				});
				LoanService.AdjustReserves(account.Bank, currency, -entry.Amount);
			}
			var payables = new Dictionary<string, MunicipalPayable>(current.Payables, StringComparer.Ordinal);
			foreach (var claim in claims) payables[claim.Key] = claim with { Collected = true };
			SaveFinance(world, office, current with { Payables = payables });
			LoanService.PrepareCashPayment(actor, currency, coins, "Your municipal payment is on the ground at the desk.");
			return true;
		}

		bool result;
		try
		{
			result = LoanService.GuardedTransaction(world, Collect, _ =>
			{
				var fresh = FreshFinance(world, office);
				return fresh != null && claims.All(x => fresh.Payables.GetValueOrDefault(x.Key)?.Collected == true);
			});
		}
		catch (Exception ex) when (LoanService.IsDatabaseFailure(ex))
		{
			message = "The collection could not be completed. Check the pay desk before retrying.";
			return false;
		}
		message = result ? "The pay desk has settled your municipal receipts." : failure;
		return result;
	}

	internal static IEconomicZone[] MunicipalEstateZones(IFuturemud world, long characterId) =>
		Offices(world).Where(office => FinanceBook(world, office) is { } book &&
		    (Uncollected(book, characterId).Length > 0 ||
		     book.Terms.Values.Any(x => x.CharacterId == characterId && !x.Closed)))
			.Select(office => world.EconomicZones.Get(office.ZoneId)).OfType<IEconomicZone>().DistinctBy(x => x.Id).ToArray();

	// Freeze earnings at the death event, including deaths outside municipal limits.
	internal static void FreezeMunicipalEstatePay(IFuturemud world, long characterId)
	{
		foreach (var office in Offices(world))
		{
			var book = FinanceBook(world, office);
			if (book is null) continue;
			var terms = book.Terms.Values.Where(x => x.CharacterId == characterId && !x.Closed).ToArray();
			if (terms.Length == 0) continue;
			foreach (var term in terms) book = BookEarned(world, office, book, term, Date(world, office), true);
			SaveFinance(world, office, book);
		}
	}

	internal static bool HasEstatePayables(IEstate estate) =>
		MunicipalEstateZones(estate.Gameworld, CharacterInstanceIdentityComparer.IdentityId(estate.Character))
			.Any(x => x.Id == estate.EconomicZone.Id);

	internal static T MunicipalEstateTransaction<T>(IEstate estate, Func<T> action)
	{
		if (LoanService.GuardingSettlement) return action();
		var token = Guid.NewGuid().ToString("N");
		var key = estate.Id.ToString(CultureInfo.InvariantCulture);
		return LoanService.GuardedTransaction(estate.Gameworld, () =>
		{
			var result = action();
			CivilRegistry.For(estate.Gameworld).Put(estate.EconomicZone.Id, "MunicipalEstatePay", key, new EstatePayReceipt(token));
			return result;
		}, _ => FreshCivil<EstatePayReceipt>(estate.Gameworld, estate.EconomicZone.Id, "MunicipalEstatePay", key)?.Token == token);
	}

	private sealed record EstatePayReceipt(string Token);

	// Returns reserved pay as estate cash, once, within the estate's guarded settlement.
	internal static bool TryCollectMunicipalEstatePay(IEstate estate, out decimal total)
	{
		total = 0;
		var world = estate.Gameworld;
		var identity = CharacterInstanceIdentityComparer.IdentityId(estate.Character);
		var office = Offices(world).FirstOrDefault(x => x.ZoneId == estate.EconomicZone.Id);
		if (office is null) return true;
		var book = FinanceBook(world, office);
		if (book is null) return true;
		if (!LoanService.GuardingSettlement) return Uncollected(book, identity).Length == 0;
		var terms = book.Terms.Values.Where(x => x.CharacterId == identity && !x.Closed).ToArray();
		foreach (var term in terms) book = BookEarned(world, office, book, term, estate.EstateStartTime, true);
		var claims = Uncollected(book, identity);
		if (claims.Length == 0)
		{
			if (terms.Length > 0) SaveFinance(world, office, book);
			return true;
		}
		var accounts = claims.GroupBy(x => x.AccountId).Select(x =>
			(Id: x.Key, Amount: x.Sum(y => y.Amount), Account: world.BankAccounts.Get(x.Key))).ToArray();
		if (accounts.Any(x => x.Account is null || x.Account.Currency.Id != estate.EconomicZone.Currency.Id ||
		                      x.Account.AccountStatus != BankAccountStatus.Active ||
		                      x.Account.BankAccountType.QuoteTransactionWithdrawalFees(x.Account, x.Amount) != 0 ||
		                      x.Account.CurrentBalance < x.Amount) ||
		    accounts.GroupBy(x => x.Account!.Bank.Id).Any(x =>
			    x.Sum(y => y.Amount) > x.First().Account!.Bank.CurrencyReserves[estate.EconomicZone.Currency]))
			return false;

		foreach (var entry in accounts)
		{
			var account = entry.Account!;
			WithAccountDebit(world, account.Id, entry.Amount, () =>
			{
				if (!account.CanWithdraw(entry.Amount, false).Truth) throw new InvalidOperationException("The estate cannot withdraw municipal pay.");
				account.WithdrawFromTransaction(entry.Amount, "Municipal pay distributed through estate #" + estate.Id);
				return true;
			});
			LoanService.AdjustReserves(account.Bank, estate.EconomicZone.Currency, -entry.Amount);
			total += entry.Amount;
		}
		var payables = new Dictionary<string, MunicipalPayable>(book.Payables, StringComparer.Ordinal);
		foreach (var claim in claims) payables[claim.Key] = claim with { Collected = true };
		SaveFinance(world, office, book with { Payables = payables });
		return true;
	}
}
