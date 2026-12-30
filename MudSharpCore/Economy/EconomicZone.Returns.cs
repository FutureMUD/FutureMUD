#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy.Lending;
using MudSharp.Economy.Returns;
using MudSharp.Models;
using MudSharp.Server;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy;

public partial class EconomicZone
{
	internal SalesTaxOffice? RevenueOffice { get; private set; }

	public bool UsesSalesTaxReturns(long shopId) =>
		RevenueOffice?.Shops.GetValueOrDefault(shopId)?.Enrolled == true;

	internal bool HasReturnHistory(long shopId) => RevenueOffice?.Shops.ContainsKey(shopId) == true;

	internal void SetRevenueOffice(SalesTaxOffice office)
	{
		RevenueOffice = office;
		Changed = true;
	}

	private void ArchiveSettlements(FuturemudDatabaseContext db, SalesTaxOffice? office)
	{
		if (office is null || office.PendingSettlements.Count == 0) return;
		var pending = office.PendingSettlements
			.SelectMany(shop => shop.Value.Select(period => (Shop: shop.Key, Period: period.Key, Amount: period.Value)))
			.GroupBy(x => x.Period);
		foreach (var period in pending)
		{
			var shops = period.Select(x => x.Shop).ToArray();
			var rows = db.SalesTaxReturns
				.Where(x => x.EconomicZoneId == Id && x.FinancialPeriodId == period.Key && shops.Contains(x.ShopId))
				.ToDictionary(x => x.ShopId);
			foreach (var allocation in period)
			{
				if (!rows.TryGetValue(allocation.Shop, out var row))
					throw new InvalidOperationException("Cannot archive a payment without its declaration.");
				var book = ReturnBook.Load(row);
				book.Settlement += allocation.Amount;
				book.Save(row);
			}
		}

		office.PendingSettlements.Clear();
	}

	// Capture the same half-open UTC interval as the financial close. Old receipts and
	// sales preceding mid-period enrolment lack evidence and have already been assessed.
	private ShopPeriodAssessment StageReturn(FuturemudDatabaseContext db, SalesTaxOffice? office,
		ShopPeriodAssessment result, IFinancialPeriod period, DateTime end, MudDateTime mudEnd)
	{
		if (office?.Shops.GetValueOrDefault(result.ShopId) is not { } policy) return result;
		var receipts = db.ShopTransactionRecords.AsNoTracking()
			.Where(x => x.ShopId == result.ShopId && x.RealDateTime >= period.FinancialPeriodStart &&
			            x.RealDateTime < end && x.SalesTaxEvidence != null)
			.OrderBy(x => x.Id)
			.ToList();
		if (!policy.Enrolled && receipts.Count == 0)
		{
			var adjusted = office.OffsetCredit(result.ShopId, result.OutstandingSalesTax, result.TaxCredit);
			return result with { OutstandingSalesTax = adjusted.Sales, TaxCredit = adjusted.Credit };
		}
		if (receipts.Any(x => x.CurrencyId != Currency.Id))
			throw new InvalidOperationException("Resolve the return currency before closing the period.");

		var book = ReturnBook.Create(office, policy, period.FinancialPeriodStartMUD, mudEnd,
			receipts.Select(CheckoutEvidence.Freeze).ToList());
		var row = new SalesTaxReturn
		{
			EconomicZoneId = Id, ShopId = result.ShopId, FinancialPeriodId = period.Id, CurrencyId = Currency.Id
		};
		book.Save(row);
		db.SalesTaxReturns.Add(row);
		var (sales, credit) = office.Revise(row.ShopId, period.Id, book.PayBy, book.Assessment,
			result.OutstandingSalesTax, result.TaxCredit);

		return result with
		{
			OutstandingSalesTax = sales, TaxCredit = credit,
			TaxAssessed = result.TaxAssessed - book.Books.Sum(x => x.Tax) + book.Assessment
		};
	}

	// Apply only the difference. The new version, the zone balances and the revenue
	// summary share the same guarded transaction, including on automatic filing.
	internal void SaveReturn(SalesTaxReturn source, ReturnBook book)
	{
		var id = source.Id;
		LoanService.GuardedTransaction(Gameworld, () =>
		{
			using var handle = new FMDB();
			var row = FMDB.Context.SalesTaxReturns.Single(x => x.Id == id);
			if (row.Revision != source.Revision || row.EconomicZoneId != Id || row.CurrencyId != Currency.Id)
				throw new InvalidOperationException("The declaration changed during review.");

			var delta = book.Assessment - row.Assessment;
			if (delta != 0M)
			{
				var previous = RevenueOffice ?? throw new InvalidOperationException("Missing revenue office.");
				var office = previous.Copy();
				var shop = row.ShopId;
				var sales = _shopsOutstandingSalesTaxes[shop];
				var credit = _shopsTaxesInCredit[shop];
				var opening = PeriodClosures().FirstOrDefault(x => x.Closed.Id == row.FinancialPeriodId).Opened;
				var index = opening is null ? -1 : _historicalRevenues.FindIndex(x => x.Period == opening);
				var prior = index < 0 ? 0M : _historicalRevenues[index].TotalTaxRevenue;

				LoanService.OnRollback(() =>
				{
					RevenueOffice = previous;
					_shopsOutstandingSalesTaxes[shop] = sales;
					_shopsTaxesInCredit[shop] = credit;
					if (index >= 0) _historicalRevenues[index] = (opening!, prior);
				});
				var revised = office.Revise(shop, row.FinancialPeriodId, book.PayBy, delta, sales, credit,
					book.Settlement.Forgiven);
				_shopsOutstandingSalesTaxes[shop] = revised.Sales;
				_shopsTaxesInCredit[shop] = revised.Credit;
				if (index >= 0) _historicalRevenues[index] = (opening!, prior + delta);
				SetRevenueOffice(office);
			}
			book.Save(row);
			return row.Revision;
		}, revision =>
		{
			using var independent = FMDB.BeginIndependentScope(requireWrites: true);
			using var handle = new FMDB();
			using var tx = FMDB.Context.Database.BeginTransaction();
			return FMDB.Context.Database.SqlQuery<long>(
				$"SELECT Id FROM SalesTaxReturns WHERE Id = {id} AND Revision = {revision} FOR UPDATE")
				.ToList().Count == 1;
		});
	}

	internal void FileOverdueReturns()
	{
		if (RevenueOffice is null || FMDB.WritesAreSuppressed || Gameworld.SaveManager.Flushing ||
		    LoanService.GuardingSettlement) return;

		var now = FinancialPeriodReferenceCalendar.CurrentDateTime;
		List<SalesTaxReturn> pending;
		using (new FMDB())
		{
			pending = FMDB.Context.SalesTaxReturns.AsNoTracking()
				.Where(x => x.EconomicZoneId == Id && !x.Filed).OrderBy(x => x.Id).ToList();
		}
		foreach (var row in pending)
		{
			var book = ReturnBook.Load(row);
			if (now < new MudDateTime(book.FileBy, Gameworld)) continue;
			book.FileStanding(now.GetDateTimeString(), true);
			SaveReturn(row, book);
		}
	}

	internal void CheckReturnDeadlines()
	{
		try
		{
			FileOverdueReturns();
		}
		catch (Exception error) when (LoanService.IsDatabaseFailure(error) || error is InvalidOperationException)
		{
			ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(error,
				$"Automatic sales tax assessment for zone #{Id} deferred until the next check", false));
		}
	}
}
