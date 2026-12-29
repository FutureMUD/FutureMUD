#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Returns;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Intervals;
using Db = MudSharp.Models;

namespace MudSharp_Unit_Tests;

[TestClass]
public class SalesTaxDeclarationTests
{
	[TestMethod]
	public void CheckoutEvidence_RenamedListingDoesNotChangeSaleOrCounterfoil()
	{
		var row = new Db.ShopTransactionRecord
		{
			Id = 12, ShopId = 5, MerchandiseId = 19, PretaxValue = 35M, Tax = 2M, TransactionType = (int)ShopTransactionType.Sale,
			SalesTaxEvidence = CheckoutEvidence.Capture("quire of paper", 2M, true)
		};
		var sale = CheckoutEvidence.Freeze(row);
		var book = new ReturnBook { Books = [sale] };
		book.FileStanding("today", false);
		var world = EconomicZoneTests.CreateGameworld(Mock.Of<ISaveManager>(), out _, out _, out _);
		var listing = Mock.Of<IMerchandise>(x => x.Id == 19 && x.ListDescription == "renamed merchandise");
		((All<IShop>)world.Object.Shops).Add(Mock.Of<IShop>(x => x.Id == 5 && x.Merchandises == new[] { listing }));
		var actor = Mock.Of<MudSharp.Character.ICharacter>(x => x.Gameworld == world.Object);
		var desk = new MudSharp.Economy.Advances.AdvanceDesk(actor, null);
		var foil = new Db.CommercialCounterfoil { SaleId = row.Id, Amount = 37M, Description = desk.Goods(row) };
		Assert.AreEqual("quire of paper", foil.Description);
		StringAssert.Contains(ReturnReview.Compare(book, foil), "agree");
		row.SalesTaxEvidence = null;
		Assert.AreEqual("renamed merchandise", desk.Goods(row));
	}

	private static readonly TaxNote Note = new(12, "Bookkeeper", "time", "Filed", "");

	[TestMethod]
	[DataRow("standing", 5)]
	[DataRow("next", 0)]
	[DataRow("manual", 0)]
	public void PeriodClose_OnlyNewCheckoutsAreDeferredAndPostedOnce(string mode, int immediate)
	{
		using var database = new InMemoryDatabaseTestScope(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), options => options.EnableNullChecks(false)).Options);
		var db = database.Context;
		var world = EconomicZoneTests.CreateGameworld(Mock.Of<ISaveManager>(), out var calendar, out _, out _);
		var start = DateTime.UtcNow.Date.AddDays(-1);
		var period = new Db.FinancialPeriod
		{
			Id = 100, EconomicZoneId = 1, PeriodStart = start, PeriodEnd = start.AddMonths(1),
			MudPeriodStart = calendar.CurrentDateTime.GetDateTimeString(),
			MudPeriodEnd = new RecurringInterval { Type = IntervalType.Yearly, IntervalAmount = 1 }
				.GetNextDateTime(calendar.CurrentDateTime).GetDateTimeString()
		};
		var zone = EconomicZoneTests.CreateEconomicZone(world.Object, calendar, period);
		db.EconomicZones.Add(new Db.EconomicZone
		{
			Id = zone.Id, ZoneForTimePurposesId = 1, CurrentFinancialPeriod = period
		});
		var sale = Mock.Of<ITransactionRecord>(x => x.TransactionType == ShopTransactionType.Sale &&
			x.RealDateTime == start && x.Tax == 5M && x.PretaxValue == 99M);
		var legacy = Mock.Of<ITransactionRecord>(x => x.TransactionType == ShopTransactionType.Sale &&
			x.RealDateTime == start && x.Tax == 2M && x.PretaxValue == 40M);
		var shop = Mock.Of<IShop>(x => x.Id == 7 && x.EconomicZone == zone && x.Gameworld == world.Object &&
			x.Currency == zone.Currency && x.TransactionRecords == new[] { legacy, sale });
		((All<IShop>)world.Object.Shops).Add(shop);
		zone.ReportSalesTaxCollected(shop, 2);
		var office = new SalesTaxOffice();
		office.Shops[shop.Id] = new FilingPolicy { Mode = mode };
		zone.SetRevenueOffice(office);
		zone.ReportSalesTaxCollected(shop, 5);
		Assert.AreEqual(2M, zone.OutstandingTaxesForShop(shop));

		Db.ShopTransactionRecord Record(long id, DateTime date, decimal tax, string? evidence) => new()
		{
			Id = id, ShopId = shop.Id, CurrencyId = 1, RealDateTime = date, Tax = tax, PretaxValue = 99,
			SalesTaxEvidence = evidence, TransactionType = (int)ShopTransactionType.Sale
		};
		db.ShopTransactionRecords.AddRange(Record(1, start, 2, null),
			Record(2, start, 5, CheckoutEvidence.Capture("cloth", 5, true)),
			Record(3, start.AddDays(1), 9, CheckoutEvidence.Capture("next", 9, true)));
		zone.Save();
		db.SaveChanges();
		zone.CloseCurrentFinancialPeriod(start.AddDays(1));
		var row = db.SalesTaxReturns.AsNoTracking().Single();
		var book = ReturnBook.Load(row);
		Assert.AreEqual(2L, book.Books.Single().Sale);
		Assert.AreEqual(2M + immediate, zone.OutstandingTaxesForShop(shop));
		Assert.AreEqual(2M + immediate, zone.HistoricalRevenues.Single().TotalTaxRevenue);
		Assert.AreEqual(7M, zone.FinancialPeriodResultForShop(shop, zone.FinancialPeriods.First(x => x.Id == 100)).SalesTax);
		Assert.AreEqual(mode == "manual" ? "manual" : "standing", zone.RevenueOffice!.Shops[7].Mode);
		Assert.AreEqual(0M, zone.TotalRevenueHeld);
		if (!row.Filed)
		{
			book.Draft!.Signed = Note;
			book.Lodge(Note, false);
			zone.SaveReturn(row, book);
			Assert.AreEqual(7M, zone.OutstandingTaxesForShop(shop));
			Assert.AreEqual(7M, zone.HistoricalRevenues.Single().TotalTaxRevenue);
			Assert.ThrowsExactly<InvalidOperationException>(() => zone.SaveReturn(row, book));
		}
		zone.PayTaxesForShop(shop, 7);
		Assert.AreEqual(0M, zone.OutstandingTaxesForShop(shop));
		Assert.AreEqual(7M, zone.TotalRevenueHeld);
		Assert.AreEqual(0M, zone.RevenueOffice.Outstanding(7, 100));
		Assert.AreEqual(5M, zone.RevenueOffice.Pending(7, 100).Paid);
		zone.CloseCurrentFinancialPeriod(start.AddDays(1));
		var archived = ReturnBook.Load(db.SalesTaxReturns.AsNoTracking().Single(x => x.FinancialPeriodId == 100));
		Assert.AreEqual(5M, archived.Settlement.Paid);
		Assert.AreEqual(0M, zone.RevenueOffice.Pending(7, 100).Paid);
		Assert.AreEqual(7M, zone.TotalRevenueHeld);
	}

	[TestMethod]
	public void Assessment_ChangesAfterPaymentOffsetDebtThenCreditWithoutDoubleCharging()
	{
		var office = new SalesTaxOffice();
		var first = office.Revise(10, 1, "first", 12, 2, 0);
		Assert.AreEqual((14M, 0M), first);
		office.Discharge(10, 10, first.Sales);
		Assert.AreEqual(4M, office.Outstanding(10, 1));
		Assert.AreEqual((7M, 0M), office.Revise(10, 2, "next", 3, 4, 0));
		office = SalesTaxOffice.Read(office.Save())!;
		Assert.AreEqual((0M, 2M), office.Revise(10, 1, "first", -9, 7, 0));
		Assert.AreEqual(0, office.Instalments.Count);
		Assert.AreEqual((4M, 0M), office.Revise(10, 1, "first", 6, 0, 2));
		Assert.AreEqual((4M, 0M), office.Revise(10, 1, "first", 0, 4, 0));
		Assert.AreEqual(4M, office.Outstanding(10, 1));
	}

	[TestMethod]
	[DataRow("standing")]
	[DataRow("off")]
	public void PeriodClose_LossCoversUnpaidInstalmentWithNoNewSales(string mode)
	{
		using var database = new InMemoryDatabaseTestScope(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), options => options.EnableNullChecks(false)).Options);
		var db = database.Context;
		var world = EconomicZoneTests.CreateGameworld(Mock.Of<ISaveManager>(), out var calendar, out _, out _);
		var end = DateTime.UtcNow.Date;
		var period = new Db.FinancialPeriod
		{
			Id = 100, EconomicZoneId = 1, PeriodStart = end.AddDays(-1), PeriodEnd = end.AddMonths(1),
			MudPeriodStart = calendar.CurrentDateTime.GetDateTimeString(),
			MudPeriodEnd = new RecurringInterval { Type = IntervalType.Yearly, IntervalAmount = 1 }
				.GetNextDateTime(calendar.CurrentDateTime).GetDateTimeString()
		};
		var zone = EconomicZoneTests.CreateEconomicZone(world.Object, calendar, period, permitTaxableLosses: true);
		db.EconomicZones.Add(new Db.EconomicZone
		{
			Id = zone.Id, ZoneForTimePurposesId = 1, CurrentFinancialPeriod = period
		});
		var shop = Mock.Of<IShop>(x => x.Id == 7 && x.EconomicZone == zone && x.Gameworld == world.Object &&
			x.Currency == zone.Currency && x.TransactionRecords == Array.Empty<ITransactionRecord>());
		((All<IShop>)world.Object.Shops).Add(shop);
		var loss = Mock.Of<IProfitTax>(x => x.Applies(shop, 0M, 0M) && x.TaxValue(shop, 0M, 0M) == -10M);
		((ICollection<IProfitTax>)zone.ProfitTaxes).Add(loss);
		zone.ReportSalesTaxCollected(shop, 10M);
		var office = new SalesTaxOffice();
		office.Shops[shop.Id] = new FilingPolicy { Mode = mode };
		office.Revise(shop.Id, 99, "due", 10M, 0M, 0M);
		zone.SetRevenueOffice(office);
		zone.Save();
		db.SaveChanges();

		zone.CloseCurrentFinancialPeriod(end);

		var saved = SalesTaxOffice.Read(db.EconomicZones.AsNoTracking().Single().SalesTaxOffice)!;
		Assert.AreEqual(0M, zone.OutstandingTaxesForShop(shop));
		Assert.AreEqual(0M, saved.Outstanding(shop.Id, 99));
		Assert.AreEqual(new TaxSettlement(Offset: 10M), saved.Pending(shop.Id, 99));
		Assert.AreEqual(0M, zone.TotalRevenueHeld);
	}

	[TestMethod]
	public void Assessment_LossCreditClearsOldestDebtEvenWithoutANewAssessment()
	{
		var office = new SalesTaxOffice();
		var start = office.Revise(10, 1, "first", 10M, 2M, 0M);
		Assert.AreEqual((7M, 0M), office.Revise(10, 2, "second", 0M, start.Sales, 5M));
		Assert.AreEqual(new TaxSettlement(Offset: 3M), office.Pending(10, 1));
		Assert.AreEqual((0M, 0M), office.Revise(10, 3, "third", 0M, 7M, 7M));

		var reloaded = SalesTaxOffice.Read(office.Save())!;
		Assert.AreEqual(0, reloaded.Instalments.Count);
		Assert.AreEqual(new TaxSettlement(Offset: 10M), reloaded.Pending(10, 1));
		Assert.AreEqual((0M, 0M), reloaded.Revise(10, 3, "third", 0M, 0M, 0M));
		Assert.AreEqual(new TaxSettlement(Offset: 10M), reloaded.Pending(10, 1));
	}

	[TestMethod]
	public void SuspendedShop_RefundSettlesPriorReturnAndKeepsOnlyTheExcessAsCredit()
	{
		using var database = new InMemoryDatabaseTestScope();
		var world = EconomicZoneTests.CreateGameworld(Mock.Of<ISaveManager>(), out var calendar, out _, out _);
		var zone = EconomicZoneTests.CreateEconomicZone(world.Object, calendar);
		var shop = Mock.Of<IShop>(x => x.Id == 10);
		zone.ReportSalesTaxCollected(shop, 10M);
		var office = new SalesTaxOffice();
		office.Shops[10] = new FilingPolicy { Mode = "off" };
		office.Revise(10, 1, "first", 10M, 0M, 0M);
		zone.SetRevenueOffice(office);

		zone.ReportSalesTaxCollected(shop, -12M);
		Assert.AreEqual(-2M, zone.OutstandingTaxesForShop(shop));
		Assert.AreEqual(new TaxSettlement(Offset: 10M), office.Pending(10, 1));
		Assert.AreEqual(0M, SalesTaxOffice.Read(office.Save())!.Outstanding(10, 1));
		zone.ReportSalesTaxCollected(shop, 3M);
		Assert.AreEqual(1M, zone.OutstandingTaxesForShop(shop));
		Assert.AreEqual(0M, zone.TotalRevenueHeld);
	}

	[TestMethod]
	public void Reduction_OnlyReturnsMoneyActuallySettledAfterWaiverAndRollover()
	{
		var office = new SalesTaxOffice();
		office.Revise(10, 100, "due", 12, 0, 2);
		office.Discharge(10, 3, 10);
		office.Discharge(10, 6, 7, SettlementSource.Forgiveness);
		office = SalesTaxOffice.Read(office.Save())!;
		Assert.AreEqual(new TaxSettlement(Paid: 3, Offset: 2, Forgiven: 6), office.Pending(10, 100));
		Assert.AreEqual((0M, 0M), office.Revise(10, 100, "due", -3, 1, 0));
		var archived = office.Pending(10, 100);
		Assert.AreEqual(4M, archived.Forgiven);
		office.PendingSettlements.Clear();
		Assert.AreEqual((0M, 5M), office.Revise(10, 100, "due", -9, 0, 0, archived.Forgiven));
		Assert.AreEqual(new TaxSettlement(Paid: 3, Offset: 2, Credited: 5), archived + office.Pending(10, 100));
	}

	[TestMethod]
	public void AlteredReturn_DeskReviewDiffersFromInspectionAndIndependentComparison()
	{
		var book = new ReturnBook
		{
			Books = [new(7, "cloth", 90, 5, true, false), new(8, "thread", 35, 2, true, false),
				new(9, "food", 10, 0, false, false), new(10, "return", -15, -1, true, true)]
		};
		var draft = book.Draft!;
		draft.Omitted.Add(7);
		draft.Exempt.Add(8);
		draft.Copies[8] = new(8, "bread", 35);
		draft.Traces[7] = 56;
		draft.Signed = Note;
		book.Lodge(Note, false);
		Assert.AreEqual(0M, book.Assessment);
		Assert.AreEqual(6M, book.Books.Sum(x => x.Tax));
		Assert.AreEqual(45M, book.Latest!.Schedule.Totals(book.Books).Exempt);
		StringAssert.Contains(ReturnReview.Examine(book, 55, null), "No obvious");
		StringAssert.Contains(ReturnReview.Examine(book, 56, null), "reworking");
		StringAssert.Contains(ReturnReview.Inspect(book), "missing");
		StringAssert.Contains(ReturnReview.Inspect(book), "claimed exempt");
		var foil = new Db.CommercialCounterfoil { SaleId = 7, SupplierId = 5, Amount = 95, Description = "cloth" };
		StringAssert.Contains(ReturnReview.Compare(book, foil), "absent");
		foil.SaleId = 8;
		foil.Amount = 37;
		foil.Description = "thread";
		StringAssert.Contains(ReturnReview.Compare(book, foil), "copy differs");
		book.Draft = new TaxSchedule { Signed = Note };
		book.Lodge(Note, true);
		Assert.IsTrue(book.PendingDecision);
		Assert.AreEqual(0M, book.Assessment);
		book.Decide(6M, Note);
		var row = new Db.SalesTaxReturn();
		book.Save(row);
		var saved = ReturnBook.Load(row);
		Assert.AreEqual(6M, saved.Assessment);
		Assert.AreEqual(0M, saved.Filings[0].Schedule.Totals(saved.Books).Due);
		Assert.AreEqual(6M, saved.Filings[1].Schedule.Totals(saved.Books).Due);
		StringAssert.Contains(ReturnReview.Compare(saved, foil), "agree");
	}

	[TestMethod]
	public void Deadline_SupersedesUnsignedFiguresWithoutCreatingRefundCredit()
	{
		var book = new ReturnBook { Books = [new(41, "sale", 87M, 4M, true, false)] };
		book.Draft!.Allowances.Add(new(9M, "rejected goods"));
		Assert.AreEqual(0M, book.Draft.Totals(book.Books).Due);
		book.FileStanding("deadline", true);
		Assert.AreEqual(4M, book.Assessment);
		Assert.ThrowsExactly<InvalidOperationException>(() => book.FileStanding("second", true));
		Assert.AreEqual(1, book.Filings.Count);
	}
}
