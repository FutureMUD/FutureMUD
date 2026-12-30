#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy.Hotels;
using MudSharp.Economy.Lending;
using MudSharp.Economy.Shops;
using MudSharp.Models;
using MudSharp.Server;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Intervals;
using DbPeriod = MudSharp.Models.FinancialPeriod;
using DbZone = MudSharp.Models.EconomicZone;
using RuntimeProperty = MudSharp.Economy.Property.Property;

namespace MudSharp.Economy;

public partial class EconomicZone
{
	private sealed record ShopPeriodAssessment(long ShopId, decimal GrossRevenue, decimal NetRevenue, decimal SalesTax,
		decimal ProfitTax, decimal OutstandingProfitTax, decimal TaxCredit, decimal TaxAssessed, decimal OutstandingSalesTax);

	private bool _closingFinancialPeriod;

	public void CloseCurrentFinancialPeriod() => CloseCurrentFinancialPeriod(DateTime.UtcNow);

	internal void CloseCurrentFinancialPeriod(DateTime cutoffUtc)
	{
		if (_closingFinancialPeriod)
		{
			throw new InvalidOperationException("This economic zone is already closing its financial period.");
		}

		_closingFinancialPeriod = true;
		try
		{
			CloseFinancialPeriod(cutoffUtc);
		}
		finally
		{
			_closingFinancialPeriod = false;
		}
	}

	private void CloseFinancialPeriod(DateTime cutoffUtc)
	{
		bool relational;
		using (new FMDB())
		{
			var database = FMDB.Context.Database;
			relational = database.IsRelational();
			if (database.CurrentTransaction is not null || Gameworld.SaveManager.Flushing)
			{
				throw new InvalidOperationException("Finish the current save before closing the financial period.");
			}

			// Sales and remittances already recorded by the world must be durable when their period closes.
			Gameworld.SaveManager.Flush();
		}

		var oldPeriod = CurrentFinancialPeriod;
		var start = oldPeriod.FinancialPeriodStart;
		var end = FinancialPeriod.StoredUtcSecond(cutoffUtc);
		if (end < start)
		{
			end = start;
		}

		var mudNow = FinancialPeriodReferenceCalendar.CurrentDateTime.GetByTimeZone(FinancialPeriodTimezone);
		var mudEnd = mudNow < oldPeriod.FinancialPeriodEndMUD ? mudNow : oldPeriod.FinancialPeriodEndMUD;
		var recurrenceAnchor = FinancialPeriodInterval.Type is IntervalType.Hourly or IntervalType.Minutely
			? mudEnd
			: new MudDateTime(mudEnd.GetByTimeZone(FinancialPeriodTimezone).Date,
				FinancialPeriodReferenceTime, FinancialPeriodTimezone);
		var nextMudEnd = FinancialPeriodInterval.GetNextDateTime(recurrenceAnchor);
		var nextEnd = FinancialPeriodInterval.GetNextDateTime(end);
		var expired = ExpiredPeriods(closing: true);
		var expiredIds = expired.Select(x => x.Id).ToHashSet();
		var successorRow = new DbPeriod
		{
			EconomicZoneId = Id,
			PeriodStart = end,
			PeriodEnd = nextEnd,
			MudPeriodStart = mudEnd.GetDateTimeString(),
			MudPeriodEnd = nextMudEnd.GetDateTimeString()
		};

		var office = RevenueOffice?.Copy();
		var hotelStates = new List<(RuntimeProperty Property, string Accounting, decimal Tax)>();
		List<ShopPeriodAssessment> shops = [];
		decimal totalTax = 0.0M;
		var commitSent = false;
		try
		{
			using var independent = relational ? FMDB.BeginIndependentScope(requireWrites: true) : null;
			using var handle = new FMDB();
			var db = FMDB.Context;
			using var transaction = relational ? db.Database.BeginTransaction() : null;
			if (relational)
			{
				db.Database.SqlQuery<long>($"SELECT Id FROM EconomicZones WHERE Id = {Id} FOR UPDATE").ToList();
			}

			var zoneRow = db.EconomicZones.Include(x => x.EconomicZoneShopTaxes)
				              .Include(x => x.ShopFinancialPeriodResults).AsSplitQuery()
				              .SingleOrDefault(x => x.Id == Id) ??
			              throw new InvalidOperationException($"Economic zone #{Id} is missing from the database.");
			if (zoneRow.CurrentFinancialPeriodId is { } currentId && currentId != oldPeriod.Id)
			{
				throw new InvalidOperationException($"Economic zone #{Id}'s financial period changed in the database.");
			}

			var oldRow = db.FinancialPeriods.Find(oldPeriod.Id) ??
			             throw new InvalidOperationException($"Financial period #{oldPeriod.Id} is missing from the database.");
			ArchiveSettlements(db, office);
			var lendingProfit = LoanService.ShopProfit(this, start, end, PermitTaxableLosses);
			foreach (var shop in Gameworld.Shops.Where(x => x.EconomicZone == this))
			{
				var result = AssessShopPeriod(shop, start, end, lendingProfit.GetValueOrDefault(shop.Id));
				shops.Add(StageReturn(db, office, result, oldPeriod, end, mudEnd));
			}

			totalTax = shops.Sum(x => x.TaxAssessed);
			if (_hotelProfitTaxes.Any(x => x.AppliesInPeriod(oldPeriod)))
			{
				var hotels = Gameworld.Properties.OfType<RuntimeProperty>()
					.Where(x => x.EconomicZone == this && (x.IsApprovedHotel || x.UnassessedHotelRoomRevenue > 0.0M))
					.ToList();
				var expenses = VirtualCashLedger.HotelOperatingExpenses(hotels.Select(x => x.Id).ToArray(),
					Currency.Id, start, end);
				foreach (var property in hotels)
				{
					hotelStates.Add((property, property.HotelAccountingStateXml, property.HotelOutstandingTaxes));
					property.AccrueHotelRoomRevenue(mudEnd);
					totalTax += property.AssessHotelProfit(oldPeriod.Id, expenses.GetValueOrDefault(property.Id));
					HotelPersistenceStore.Save(property);
				}
			}

			totalTax += VirtualCashLedger.SalaryWithheld(this, start, end);
			totalTax += LoanService.BankTaxWithheld(this, start, end);
			oldRow.PeriodEnd = end;
			oldRow.MudPeriodEnd = mudEnd.GetDateTimeString();
			db.FinancialPeriods.Add(successorRow);
			zoneRow.CurrentFinancialPeriod = successorRow;
			zoneRow.SalesTaxOffice = office?.Save();
			StageShopTaxBalances(zoneRow, shops);
			StageShopPeriodReports(zoneRow, successorRow, shops, expiredIds);
			db.EconomicZoneRevenues.Add(new EconomicZoneRevenue
			{
				EconomicZoneId = Id,
				FinancialPeriod = successorRow,
				TotalTaxRevenue = totalTax
			});
			db.FinancialPeriods.RemoveRange(db.FinancialPeriods
				.Where(x => x.EconomicZoneId == Id && expiredIds.Contains(x.Id)).ToList());
			db.SaveChanges();
			commitSent = transaction is not null;
			transaction?.Commit();
		}
		catch (Exception error)
		{
			if (!commitSent || !LoanService.IsDatabaseFailure(error) || !FinancialCloseCommitted(successorRow.Id))
			{
				foreach (var (property, accounting, tax) in hotelStates)
				{
					property.RestoreHotelFiscalState(accounting, tax);
				}

				throw;
			}
		}

		var successor = new FinancialPeriod(this, end, nextEnd, mudEnd, nextMudEnd, successorRow.Id);
		oldPeriod.FinancialPeriodEnd = end;
		oldPeriod.FinancialPeriodEndMUD = mudEnd;
		_financialPeriods.Add(successor);
		CurrentFinancialPeriod = successor;
		RevenueOffice = office;
		foreach (var shop in shops)
		{
			_shopsOutstandingSalesTaxes[shop.ShopId] = shop.OutstandingSalesTax;
			_shopsOutstandingProfitTaxes[shop.ShopId] = shop.OutstandingProfitTax;
			_shopsTaxesInCredit[shop.ShopId] = shop.TaxCredit;
			_shopsPreviousFinancialPeriodResults.Add(shop.ShopId,
				new FinancialPeriodResult(successor, shop.GrossRevenue, shop.NetRevenue, shop.SalesTax, shop.ProfitTax));
		}

		_historicalRevenues.Add((successor, totalTax));
		ReleaseExpiredPeriods(expired);

		ScheduleFinancialPeriodClose();
		try
		{
			if (Gameworld.EconomyAnalytics is { } analytics)
			{
				if (!expiredIds.Contains(oldPeriod.Id))
				{
					analytics.NotifyFinancialPeriodClosed(Id, oldPeriod.Id);
				}
				else if (analytics.SnapshotsEnabled && analytics.RolloverSnapshotsEnabled)
				{
					analytics.TakeSnapshot(EconomySnapshotReason.FinancialPeriodRollover, Id);
				}
			}
		}
		catch (Exception error)
		{
			ExceptionReporter.WriteFallback(null,
				ExceptionReporter.Format(error, "Committed financial period analytics notification", false));
		}
	}

	// Reports refer to the successor. Only remove a contiguous oldest prefix, leaving the
	// configured number of closed periods plus the current period (or its new successor).
	internal List<FinancialPeriod> ExpiredPeriods(bool closing = false)
	{
		if (PreviousFinancialPeriodsToKeep < 0 || CurrentFinancialPeriod is null) return [];
		var periods = _financialPeriods.OrderBy(x => x.FinancialPeriodStart).ThenBy(x => x.Id).ToList();
		if (!ReferenceEquals(periods.LastOrDefault(), CurrentFinancialPeriod)) return [];
		return periods.Take(periods.Count - PreviousFinancialPeriodsToKeep - (closing ? 0 : 1)).ToList();
	}

	internal int TrimClosedPeriods(int limit)
	{
		var expired = ExpiredPeriods().Take(limit).ToList();
		if (expired.Count == 0) return 0;
		if (_closingFinancialPeriod || Gameworld.SaveManager.Flushing || FMDB.WritesAreSuppressed ||
		    FMDB.Context?.Database.CurrentTransaction is not null)
			throw new InvalidOperationException("Cannot trim periods during a close, save or transaction.");

		Gameworld.SaveManager.Flush();
		using var session = FMDB.BeginIndependentScope(requireWrites: true);
		using var handle = new FMDB();
		var db = FMDB.Context ?? throw new InvalidOperationException("The financial history session is unavailable.");
		using var tx = db.Database.BeginTransaction();
		db.Database.SqlQuery<long>($"SELECT Id FROM EconomicZones WHERE Id = {Id} FOR UPDATE").ToList();
		var zone = db.EconomicZones.AsNoTracking().Single(x => x.Id == Id);
		var periods = db.FinancialPeriods.Where(x => x.EconomicZoneId == Id);
		var rows = periods.OrderBy(x => x.PeriodStart).ThenBy(x => x.Id).Take(expired.Count).ToList();
		var ids = expired.Select(x => x.Id).ToArray();
		if (zone.CurrentFinancialPeriodId != CurrentFinancialPeriod.Id ||
		    zone.PreviousFinancialPeriodsToKeep != PreviousFinancialPeriodsToKeep ||
		    periods.Count() != _financialPeriods.Count || !rows.Select(x => x.Id).SequenceEqual(ids) ||
		    db.EconomicZones.Any(x => x.CurrentFinancialPeriodId.HasValue && ids.Contains(x.CurrentFinancialPeriodId.Value)))
			throw new InvalidOperationException($"Financial history changed for zone #{Id}. Reload before pruning.");

		db.FinancialPeriods.RemoveRange(rows);
		db.SaveChanges();
		tx.Commit();
		ReleaseExpiredPeriods(expired);
		return expired.Count;
	}

	private void ReleaseExpiredPeriods(List<FinancialPeriod> expired)
	{
		if (expired.Count == 0) return;
		var ids = expired.Select(x => x.Id).ToHashSet();
		foreach (var period in expired)
		{
			Gameworld.SaveManager.Abort(period);
			_financialPeriods.Remove(period);
		}

		_historicalRevenues.RemoveAll(x => ids.Contains(x.Period.Id));
		_shopsPreviousFinancialPeriodResults.RemoveAll(x => ids.Contains(x.Period.Id));
	}

	private ShopPeriodAssessment AssessShopPeriod(IShop shop, DateTime start, DateTime end, decimal lendingProfit)
	{
		var (salesTax, grossRevenue, netRevenue) = shop.TransactionRecords
			.Where(x => x.RealDateTime >= start && x.RealDateTime < end)
			.Sum3(x => x.Tax, x => x.TransactionType == ShopTransactionType.Sale ? x.PretaxValue : 0.0M, x => x.NetValue);
		netRevenue += lendingProfit;
		var credit = _shopsTaxesInCredit.GetValueOrDefault(shop.Id);
		var profitTax = 0.0M;
		var lossCredit = 0.0M;
		foreach (var tax in ProfitTaxes.Where(x => x.Applies(shop, grossRevenue, netRevenue)))
		{
			var value = tax.TaxValue(shop, grossRevenue, netRevenue);
			if (value >= 0.0M)
			{
				profitTax += value;
			}
			else if (PermitTaxableLosses)
			{
				lossCredit -= value;
			}
		}

		credit += lossCredit;
		var outstanding = _shopsOutstandingProfitTaxes.GetValueOrDefault(shop.Id) + profitTax;
		if (credit > 0.0M)
		{
			var appliedCredit = Math.Min(credit, outstanding);
			outstanding -= appliedCredit;
			credit -= appliedCredit;
		}

		// Immediate tax has already accrued. StageReturn replaces deferred tax with the assessment.
		return new ShopPeriodAssessment(shop.Id, grossRevenue, netRevenue, salesTax, profitTax, outstanding, credit,
			salesTax + profitTax - lossCredit, _shopsOutstandingSalesTaxes.GetValueOrDefault(shop.Id));
	}

	private void StageShopTaxBalances(DbZone zone, IEnumerable<ShopPeriodAssessment> assessments)
	{
		var byShop = assessments.ToDictionary(x => x.ShopId);
		var balances = zone.EconomicZoneShopTaxes.ToDictionary(x => x.ShopId);
		foreach (var shopId in _shopsOutstandingSalesTaxes.Keys.Union(_shopsTaxesInCredit.Keys)
			         .Union(_shopsOutstandingProfitTaxes.Keys).Union(byShop.Keys))
		{
			if (!balances.TryGetValue(shopId, out var row))
			{
				row = new EconomicZoneShopTax { ShopId = shopId };
				zone.EconomicZoneShopTaxes.Add(row);
			}

			var assessment = byShop.GetValueOrDefault(shopId);
			row.OutstandingProfitTaxes = assessment?.OutstandingProfitTax ?? _shopsOutstandingProfitTaxes.GetValueOrDefault(shopId);
			row.OutstandingSalesTaxes = assessment?.OutstandingSalesTax ?? _shopsOutstandingSalesTaxes.GetValueOrDefault(shopId);
			row.TaxesInCredits = assessment?.TaxCredit ?? _shopsTaxesInCredit.GetValueOrDefault(shopId);
		}

		zone.OutstandingTaxesOwed = zone.EconomicZoneShopTaxes.Sum(x =>
			Math.Max(0.0M, x.OutstandingProfitTaxes + x.OutstandingSalesTaxes - x.TaxesInCredits));
		zone.TotalRevenueHeld = TotalRevenueHeld;
	}

	private void StageShopPeriodReports(DbZone zone, DbPeriod successor, IEnumerable<ShopPeriodAssessment> assessments,
		HashSet<long> expiredIds)
	{
		foreach (var row in zone.ShopFinancialPeriodResults.Where(x => !expiredIds.Contains(x.FinancialPeriodId)))
		{
			// Previous reports can have changed if the zone converted to a different currency.
			var result = _shopsPreviousFinancialPeriodResults[row.ShopId]
				.FirstOrDefault(x => x.Period?.Id == row.FinancialPeriodId);
			if (result is null)
			{
				continue;
			}

			row.GrossRevenue = result.GrossRevenue;
			row.NetRevenue = result.NetRevenue;
			row.SalesTax = result.SalesTax;
			row.ProfitsTax = result.ProfitsTax;
		}

		foreach (var assessment in assessments)
		{
			zone.ShopFinancialPeriodResults.Add(new ShopFinancialPeriodResult
			{
				ShopId = assessment.ShopId,
				FinancialPeriod = successor,
				GrossRevenue = assessment.GrossRevenue,
				NetRevenue = assessment.NetRevenue,
				SalesTax = assessment.SalesTax,
				ProfitsTax = assessment.ProfitTax
			});
		}
	}

	private bool FinancialCloseCommitted(long successorId) => LoanService.VerifyCommit(() =>
	{
		using var independent = FMDB.BeginIndependentScope(requireWrites: true);
		using var handle = new FMDB();
		using var transaction = FMDB.Context.Database.BeginTransaction();
		return FMDB.Context.Database.SqlQuery<long>(
			$"SELECT Id FROM EconomicZones WHERE Id = {Id} AND CurrentFinancialPeriodId = {successorId} FOR UPDATE")
			.ToList().Count != 0;
	}, () => System.Threading.Thread.Sleep(TimeSpan.FromSeconds(2)));
}
