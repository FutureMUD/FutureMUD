#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using MudSharp.Economy.Lending;
using MudSharp.Framework;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	// Register tax credits at source so ledger retention cannot erase revenue
	// before a monthly review. A later sync also recovers a failed observation.
	internal static void ObserveTaxCredit(IFuturemud world, IEconomicZone zone, long currencyId, string sourceKind)
	{
		if (!RealTaxKinds.Contains(sourceKind)) return;
		var office = Office(world, zone.Id);
		if (office is null || !office.Finance.Enabled || office.CurrencyId != currencyId) return;
		try { SyncTaxReceipts(world, office); }
		catch (Exception error) when (!LoanService.GuardingSettlement &&
			(error is InvalidOperationException || LoanService.IsDatabaseFailure(error)))
		{
			MudSharp.Server.ExceptionReporter.WriteFallback(null,
				MudSharp.Server.ExceptionReporter.Format(error, "Municipal tax observation deferred", false));
		}
	}

	private static MunicipalFinanceBook? SyncTaxReceipts(IFuturemud world, Municipality office)
	{
		var book = FinanceBook(world, office);
		var zone = world.EconomicZones.Get(office.ZoneId);
		if (book is null || !book.Commissioned || zone is null || zone.Currency.Id != office.CurrencyId) return book;
		var tax = ReadRealTaxes(zone, book.LastTaxEntryId);
		if (tax.LastId == book.LastTaxEntryId) return book;
		var amount = Math.Max(0M, tax.Amount);
		book = book with
		{
			LastTaxEntryId = tax.LastId,
			UnallocatedRealTax = book.UnallocatedRealTax + amount,
			PendingMeasuredTax = book.PendingMeasuredTax + amount,
			PeriodMeasuredTax = book.PeriodMeasuredTax + amount,
			UnreceiptedTax = book.UnreceiptedTax + amount
		};
		SaveFinance(world, office, book);
		return book;
	}

	// Signing records the receiver's review without transferring or creating cash.
	internal static bool ReceiptTax(IFuturemud world, Municipality office, out decimal amount)
	{
		amount = 0;
		var book = SyncTaxReceipts(world, office);
		if (book is null || !book.Commissioned || book.UnreceiptedTax <= 0) return false;
		amount = book.UnreceiptedTax;
		var signatures = new List<MunicipalTaxSignature>(book.TaxSignatures)
		{
			new(book.PeriodStart, amount)
		};
		SaveFinance(world, office, book with { UnreceiptedTax = 0, TaxSignatures = signatures });
		return true;
	}

	// Fund only a real appointment, using held tax first and then the unused
	// part of the month's virtual-tax ceiling. Failure leaves the book untouched.
	private static bool FundMunicipalTerm(IFuturemud world, Municipality office, MunicipalFinanceBook book,
		long accountId, decimal shortfall, out MunicipalFinanceBook funded)
	{
		funded = book;
		if (shortfall <= 0) return true;
		var period = FinancePeriod(office, Date(world, office)).GetDateTimeString();
		if (book.PeriodStart != period) return false;
		var zone = world.EconomicZones.Get(office.ZoneId);
		if (zone is null || zone.Currency.Id != office.CurrencyId) return false;
		var accounts = FinanceAccounts(world, office);
		var index = Array.FindIndex(accounts, x => x.Id == accountId);
		if (index < 0) return false;

		var tax = ReadRealTaxes(zone, book.LastTaxEntryId);
		var newMeasured = Math.Max(0M, tax.Amount);
		var measured = book.PeriodMeasuredTax + newMeasured;
		var realAvailable = decimal.Floor(Math.Min(Math.Max(0M, zone.TotalRevenueHeld),
			Math.Max(0M, book.UnallocatedRealTax + newMeasured)));
		var real = Math.Min(shortfall, realAvailable);
		var ceiling = decimal.Floor(office.Finance.VirtualTaxableTurnover * office.Finance.VirtualTaxRate);
		var virtualTax = VirtualTaxFor(ceiling, measured, book.PeriodVirtualTax, shortfall - real);
		if (real + virtualTax < shortfall) return false;

		var allocations = new decimal[accounts.Length];
		allocations[index] = real + virtualTax;
		MoveTaxToTreasuries(world, office, zone, accounts, allocations, virtualTax);
		var reviews = new List<MunicipalTaxReview>(book.TaxReviews);
		if (reviews.Count > 0 && reviews[^1].Period == period)
		{
			var review = reviews[^1];
			reviews[^1] = review with
			{
				MeasuredTax = measured,
				RealTransferred = review.RealTransferred + real,
				VirtualTransferred = review.VirtualTransferred + virtualTax,
				Lordship = review.Lordship + allocations[0],
				Civic = review.Civic + allocations[1],
				Court = review.Court + allocations[2]
			};
		}
		else
		{
			reviews.Add(new(period, measured, real, virtualTax, ceiling, allocations[0], allocations[1], allocations[2]));
		}

		funded = book with
		{
			LastTaxEntryId = tax.LastId,
			UnallocatedRealTax = Math.Max(0M, realAvailable - real),
			PendingMeasuredTax = book.PendingMeasuredTax + newMeasured,
			UnreceiptedTax = book.UnreceiptedTax + newMeasured,
			PeriodMeasuredTax = measured,
			PeriodRealTax = book.PeriodRealTax + real,
			PeriodVirtualTax = book.PeriodVirtualTax + virtualTax,
			TaxReviews = reviews
		};
		return true;
	}
}
