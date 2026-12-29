#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using MudSharp.Character;
using MudSharp.Economy.Lending;
using MudSharp.Framework;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	private static bool OrderCategory(Municipality office, string key, out string category, out decimal cap)
	{
		category = "";
		cap = 0;
		if (string.IsNullOrWhiteSpace(key) || key.Length > 128) return false;
		var colon = key.IndexOf(':');
		if (colon <= 0 || colon == key.Length - 1) return false;
		category = key[..colon];
		return office.Finance.OrderCaps.TryGetValue(category, out cap) && cap > 0;
	}

	// All orders share the same civic treasury. Pending orders reserve funds,
	// while settled orders continue to count against the period's category cap.
	private static bool CheckOrder(IFuturemud world, Municipality office, MunicipalFinanceBook book,
		string orderKey, long authorId, long payeeId, decimal amount, out string category, out string period,
		out string error)
	{
		error = "";
		period = FinancePeriod(office, Date(world, office)).GetDateTimeString();
		if (!ValidFinance(office) || !book.Commissioned || book.PeriodStart != period)
		{
			category = "";
			error = "The civic budget is awaiting its monthly review.";
			return false;
		}
		if (!OrderCategory(office, orderKey, out category, out var cap) ||
		    authorId <= 0 || payeeId <= 0 || amount <= 0 || amount != decimal.Truncate(amount))
		{
			error = "The order reference, payee or amount is invalid.";
			return false;
		}
		cap = OrderCap(office, book, category);
		var categoryName = category;
		var periodName = period;
		var used = book.Reservations.Values.Where(x => x.Category == categoryName && x.Period == periodName &&
		                                              x.State != "Cancelled").Sum(x => x.Amount);
		if (used + amount > cap)
		{
			error = "This order exceeds the remaining monthly allocation.";
			return false;
		}
		var account = world.BankAccounts.Get(office.Finance.CivicAccountId);
		var owner = world.Clans.Get(office.CivicClanId);
		if (account is null || owner is null || account.AccountStatus != BankAccountStatus.Active ||
		    account.Currency.Id != office.CurrencyId || !account.IsAccountOwner(owner) ||
		    account.CurrentBalance - FinanceHeld(office, book, account.Id) < amount)
		{
			error = "The civic treasury has insufficient uncommitted funds.";
			return false;
		}
		return true;
	}

	internal static bool TryReserve(IFuturemud world, Municipality office, string orderKey, long authorId,
		long payeeId, decimal amount, out string error)
	{
		error = "";
		var book = FinanceBook(world, office);
		if (book is null) { error = "The civic treasury is not commissioned."; return false; }
		if (book.Reservations.TryGetValue(orderKey, out var existing))
		{
			if (existing.AuthorId == authorId && existing.PayeeId == payeeId && existing.Amount == amount &&
			    existing.State == "Pending") return true;
			error = "This order reference has already been used.";
			return false;
		}
		if (authorId == payeeId)
		{
			error = "An order cannot pay its author.";
			return false;
		}
		if (!CheckOrder(world, office, book, orderKey, authorId, payeeId, amount, out var category, out var period, out error))
			return false;
		var reservations = new Dictionary<string, MunicipalReservation>(book.Reservations, StringComparer.Ordinal)
		{
			[orderKey] = new(orderKey, category, period, authorId, payeeId, amount)
		};
		SaveFinance(world, office, book with { Reservations = reservations });
		return true;
	}

	internal static bool TrySettle(IFuturemud world, Municipality office, string orderKey, long verifierId,
		out string error)
	{
		error = "";
		var book = FinanceBook(world, office);
		if (book is null || !book.Reservations.TryGetValue(orderKey, out var order))
		{
			error = "No such civic reservation exists.";
			return false;
		}
		if (order.State == "Settled" && order.VerifierId == verifierId) return true;
		if (order.State != "Pending" || verifierId <= 0 || verifierId == order.AuthorId || verifierId == order.PayeeId)
		{
			error = "An independent verifier must settle a pending order.";
			return false;
		}
		var key = "order:" + orderKey;
		if (book.Payables.ContainsKey(key))
		{
			error = "This order has already been credited.";
			return false;
		}
		var reservations = new Dictionary<string, MunicipalReservation>(book.Reservations, StringComparer.Ordinal)
		{
			[orderKey] = order with { State = "Settled", VerifierId = verifierId }
		};
		var payables = new Dictionary<string, MunicipalPayable>(book.Payables, StringComparer.Ordinal)
		{
			[key] = new(key, order.PayeeId, office.Finance.CivicAccountId, order.Amount, "Civic order " + orderKey)
		};
		SaveFinance(world, office, book with { Reservations = reservations, Payables = payables });
		return true;
	}

	internal static bool CancelReservation(IFuturemud world, Municipality office, string orderKey, out string error)
	{
		error = "";
		var book = FinanceBook(world, office);
		if (book is null || !book.Reservations.TryGetValue(orderKey, out var order))
		{
			error = "No such civic reservation exists.";
			return false;
		}
		if (order.State == "Cancelled") return true;
		if (order.State != "Pending") { error = "A settled order cannot be cancelled."; return false; }
		var reservations = new Dictionary<string, MunicipalReservation>(book.Reservations, StringComparer.Ordinal)
		{
			[orderKey] = order with { State = "Cancelled" }
		};
		SaveFinance(world, office, book with { Reservations = reservations });
		return true;
	}

	// The shop calls this immediately before releasing stock. A receipt is never
	// treated as permission to release the stock a second time.
	internal static bool TryPaySupplier(IFuturemud world, Municipality office, string orderKey, long authorId,
		long verifierId, ICharacter runner, IShop supplier, decimal amount, out string error)
	{
		string failure = "";
		bool Pay()
		{
			var book = FinanceBook(world, office);
			if (book is null || book.Reservations.ContainsKey(orderKey))
			{
				failure = "This supplier order is missing or has already been paid.";
				return false;
			}
			if (verifierId <= 0 || verifierId == authorId)
			{
				failure = "The supplier order requires an independent verifier.";
				return false;
			}
			if (!CheckOrder(world, office, book, orderKey, authorId, supplier.Id, amount,
				    out var category, out var period, out failure)) return false;
			var account = world.BankAccounts.Get(office.Finance.CivicAccountId)!;
			if (account.BankAccountType.QuoteTransactionWithdrawalFees(account, amount) != 0)
			{
				failure = "The civic treasury cannot settle this purchase without a fee.";
				return false;
			}
			WithAccountDebit(world, account.Id, amount, () =>
			{
				if (!account.CanWithdraw(amount, false).Truth)
					throw new InvalidOperationException("The civic treasury cannot pay the supplier.");
				account.WithdrawFromTransaction(amount, "Municipal purchase " + orderKey);
				return true;
			});
			LoanService.AdjustReserves(account.Bank, account.Currency, -amount);
			VirtualCashLedger.CreditBankOrVirtual(supplier, account.Currency, amount, runner, account.AccountOwner,
				"ShopPurchase", "Municipal purchase " + orderKey, supplier.BankAccount, Date(world, office),
				account.AccountOwner, orderKey);
			var reservations = new Dictionary<string, MunicipalReservation>(book.Reservations, StringComparer.Ordinal)
			{
				[orderKey] = new(orderKey, category, period, authorId, supplier.Id, amount, "Settled", verifierId)
			};
			SaveFinance(world, office, book with { Reservations = reservations });
			return true;
		}

		bool result;
		try
		{
			result = LoanService.GuardingSettlement ? Pay() : LoanService.GuardedTransaction(world, Pay,
				_ => FreshFinance(world, office)
					?.Reservations.GetValueOrDefault(orderKey)?.State == "Settled");
		}
		catch (Exception ex) when (LoanService.IsDatabaseFailure(ex))
		{
			failure = "The supplier payment could not be completed. Check the order before retrying.";
			result = false;
		}
		error = failure;
		return result;
	}
}
