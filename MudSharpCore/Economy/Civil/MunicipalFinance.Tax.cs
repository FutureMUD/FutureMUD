#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using MudSharp.Economy;
using MudSharp.Economy.Lending;
using MudSharp.Framework;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	private static readonly string[] RealTaxKinds =
		["ShopTax", "HotelTax", "SalaryWithholding", "LendingTax"];

	internal static decimal VirtualTaxFor(decimal ceiling, decimal measured, decimal issued, decimal shortfall) =>
		Math.Min(decimal.Floor(Math.Max(0M, shortfall)), decimal.Floor(Math.Max(0M, ceiling - measured - issued)));

	// Round only at the currency's base unit. Distribute the remainder in a
	// stable order so allocation never creates or loses a unit.
	internal static decimal[] AllocateTax(decimal amount, IReadOnlyList<decimal> needs)
	{
		var result = new decimal[needs.Count];
		var total = needs.Sum();
		amount = Math.Min(decimal.Floor(Math.Max(0M, amount)), total);
		if (amount <= 0 || total <= 0) return result;
		for (var i = 0; i < needs.Count; i++)
			result[i] = decimal.Floor(amount * needs[i] / total);
		var remainder = amount - result.Sum();
		for (var i = 0; i < needs.Count && remainder > 0; i++)
		{
			var extra = Math.Min(remainder, needs[i] - result[i]);
			result[i] += extra;
			remainder -= extra;
		}
		return result;
	}

	private static (long LastId, decimal Amount) ReadRealTaxes(IEconomicZone zone, long after) =>
		VirtualCashLedger.ReadCreditsSince(zone, zone.Currency, after, RealTaxKinds);

	private static IBankAccount[] FinanceAccounts(IFuturemud world, Municipality office)
	{
		var ids = new[] { office.Finance.LordshipAccountId, office.Finance.CivicAccountId, office.Finance.CourtAccountId };
		var clans = new[] { office.LordshipClanId, office.CivicClanId, office.CourtClanId };
		var accounts = new IBankAccount[ids.Length];
		for (var i = 0; i < ids.Length; i++)
		{
			var account = world.BankAccounts.Get(ids[i]);
			var clan = world.Clans.Get(clans[i]);
			if (account is null || clan is null || account.Currency.Id != office.CurrencyId ||
			    account.AccountStatus != BankAccountStatus.Active || !account.IsAccountOwner(clan) ||
			    account.CurrentMonthFees != 0 || account.CurrentMonthInterest != 0)
				throw new InvalidOperationException("A municipal treasury is missing, inactive or incorrectly owned.");
			accounts[i] = account;
		}

		if (accounts.Any(x => x.Bank.Id != accounts[0].Bank.Id))
			throw new InvalidOperationException("Municipal treasuries must use the same bank.");
		return accounts;
	}

	// Internal transfers use a single synchronous, exact-amount debit permit.
	private static void TransferFinance(IFuturemud world, IBankAccount from, IBankAccount to,
		decimal amount, string reason)
	{
		if (amount <= 0) return;
		if (from.Bank.Id != to.Bank.Id || from.Currency.Id != to.Currency.Id ||
		    from.AccountStatus != BankAccountStatus.Active || to.AccountStatus != BankAccountStatus.Active ||
		    from.CurrentBalance < amount || from.BankAccountType.QuoteTransactionWithdrawalFees(from, amount) != 0)
			throw new InvalidOperationException("The municipal transfer cannot be settled without an overdraft or fee.");
		WithAccountDebit(world, from.Id, amount, () =>
		{
			if (!from.CanWithdraw(amount, true).Truth) throw new InvalidOperationException("The source treasury cannot pay.");
			from.WithdrawFromTransaction(amount, reason);
			to.DoAccountCredit(amount, reason);
			return true;
		});
	}

	private static void CommissionFinance(IFuturemud world, Municipality office)
	{
		var accounts = FinanceAccounts(world, office);
		var zone = world.EconomicZones.Get(office.ZoneId) ??
		           throw new InvalidOperationException("The municipal economic zone is missing.");
		if (zone.Currency.Id != office.CurrencyId)
			throw new InvalidOperationException("The municipal tax currency does not match.");
		var now = Date(world, office);
		var period = FinancePeriod(office, now).GetDateTimeString();
		LoanService.GuardedTransaction(world, () =>
		{
			if (FinanceBook(world, office) is { Commissioned: true }) return true;
			var tax = ReadRealTaxes(zone, 0);
			var projected = accounts.Select(x => x.CurrentBalance).ToArray();
			projected[0] -= office.Finance.CommissionTransfer;
			projected[2] += office.Finance.CommissionTransfer;
			if (projected.Where((balance, i) => balance < ProtectedBalance(office, accounts[i].Id)).Any())
				throw new InvalidOperationException("Opening municipal balances do not cover the configured protected funds.");
			TransferFinance(world, accounts[0], accounts[2], office.Finance.CommissionTransfer,
				"Municipal commissioning grant to the court");
			SaveFinance(world, office, new MunicipalFinanceBook
			{
				Commissioned = true,
				PeriodStart = period,
				LastTaxEntryId = tax.LastId
			});
			return true;
		}, _ => FreshFinance(world, office)?.Commissioned == true);
	}

	private static decimal[] FinanceNeeds(Municipality office, MunicipalFinanceBook book, IBankAccount[] accounts, string period)
	{
		var needs = new decimal[accounts.Length];
		for (var i = 0; i < accounts.Length; i++)
		{
			var id = accounts[i].Id;
			// Reserve active terms and claims. Vacant posts do not create money.
			var orderTarget = 0M;
			if (id == office.Finance.CivicAccountId)
			{
				var spent = book.Reservations.Values.Where(x => x.Period == period && x.State != "Cancelled")
					.Sum(x => x.Amount);
				orderTarget = Math.Max(0M, office.Finance.OrderCaps.Values.Sum() - spent);
			}
			var target = FinanceHeld(office, book, id) + orderTarget;
			target = Math.Max(target, ProtectedBalance(office, id));
			needs[i] = decimal.Floor(Math.Max(0M, target - accounts[i].CurrentBalance));
		}

		return needs;
	}

	private static void MoveTaxToTreasuries(IFuturemud world, Municipality office, IEconomicZone zone,
		IBankAccount[] accounts, decimal[] amounts, decimal virtualTax, string sourceKind = "MunicipalVirtualTax")
	{
		var total = amounts.Sum();
		if (total <= 0) return;
		var now = Date(world, office);
		var oldRevenue = zone.TotalRevenueHeld;
		LoanService.OnRollback(() => zone.TotalRevenueHeld = oldRevenue);
		// Match the native opening-balance repair before transferring held revenue.
		var ledger = VirtualCashLedger.Balance(zone, zone.Currency);
		if (oldRevenue > ledger)
			VirtualCashLedger.Credit(zone, zone.Currency, oldRevenue - ledger, null, zone,
				"OpeningBalance", "Opening held revenue for municipal accounts", now);
		if (virtualTax > 0)
		{
			VirtualCashLedger.Credit(zone, zone.Currency, virtualTax, null, zone, sourceKind,
				"Assessed tax on configured offstage activity", now);
			zone.TotalRevenueHeld += virtualTax;
		}

		if (zone.TotalRevenueHeld < total ||
		    !VirtualCashLedger.Debit(zone, zone.Currency, total, null, zone, "MunicipalAppropriation",
			    "Municipal tax appropriation", null, now, out var error))
			throw new InvalidOperationException("The municipal tax appropriation could not be debited.");
		zone.TotalRevenueHeld -= total;
		for (var i = 0; i < accounts.Length; i++)
		{
			if (amounts[i] <= 0) continue;
			accounts[i].DoAccountCredit(amounts[i], "Municipal tax appropriation");
			LoanService.AdjustReserves(accounts[i].Bank, zone.Currency, amounts[i]);
		}
	}

	private static void ReviewFinance(IFuturemud world, Municipality office, MudDateTime now, string period)
	{
		var zone = world.EconomicZones.Get(office.ZoneId) ??
		           throw new InvalidOperationException("The municipal economic zone is missing.");
		var accounts = FinanceAccounts(world, office);
		LoanService.GuardedTransaction(world, () =>
		{
			var book = FinanceBook(world, office) ?? throw new InvalidOperationException("The treasury is not commissioned.");
			if (book.PeriodStart == period) return true;
			book = AdvancePayroll(world, office, book, now);
			var tax = ReadRealTaxes(zone, book.LastTaxEntryId);
			var measured = Math.Max(0M, book.PendingMeasuredTax + tax.Amount);
			var realAvailable = Math.Min(Math.Max(0M, zone.TotalRevenueHeld),
				Math.Max(0M, book.UnallocatedRealTax + tax.Amount));
			realAvailable = decimal.Floor(realAvailable);
			var needs = FinanceNeeds(office, book, accounts, period);
			var real = AllocateTax(realAvailable, needs);
			var remaining = needs.Select((x, i) => x - real[i]).ToArray();
			var ceiling = decimal.Floor(office.Finance.VirtualTaxableTurnover * office.Finance.VirtualTaxRate);
			var virtualTax = VirtualTaxFor(ceiling, measured, 0M, remaining.Sum());
			var virtualAllocation = AllocateTax(virtualTax, remaining);
			var allocations = real.Select((x, i) => x + virtualAllocation[i]).ToArray();
			MoveTaxToTreasuries(world, office, zone, accounts, allocations, virtualTax);
			var reviews = new List<MunicipalTaxReview>(book.TaxReviews)
			{
				new(period, measured, real.Sum(), virtualTax, ceiling, allocations[0], allocations[1], allocations[2])
			};
			SaveFinance(world, office, book with
			{
				PeriodStart = period, LastTaxEntryId = tax.LastId,
				UnallocatedRealTax = Math.Max(0M, realAvailable - real.Sum()),
				PeriodMeasuredTax = measured, PendingMeasuredTax = 0M, UnreceiptedTax = 0M, PeriodRealTax = real.Sum(), PeriodVirtualTax = virtualTax,
				PeriodLevy = 0M, PeriodReserveTransfers = 0M, BudgetAdjustments = new(StringComparer.Ordinal), TaxReviews = reviews
			});
			return true;
		}, _ => FreshFinance(world, office)?.PeriodStart == period);
	}

	internal static void FinancePulse(IFuturemud world, Municipality office)
	{
		if (!office.Finance.Enabled) return;
		if (!ValidFinance(office)) throw new InvalidOperationException("The municipal finance configuration is invalid.");
		var book = FinanceBook(world, office);
		if (book is null || !book.Commissioned)
		{
			CommissionFinance(world, office);
			book = FinanceBook(world, office);
		}
		if (book is null) return;
		var now = Date(world, office);
		var period = FinancePeriod(office, now).GetDateTimeString();
		if (book.PeriodStart != period)
		{
			ReviewFinance(world, office, now, period);
			return;
		}

		var updated = AdvancePayroll(world, office, book, now);
		if (!ReferenceEquals(updated, book)) SaveFinance(world, office, updated);
		ExecuteStaffFinanceWarrants(world, office);
	}
}
