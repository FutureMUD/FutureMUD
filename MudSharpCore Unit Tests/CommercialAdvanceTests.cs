#nullable enable

using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Economy.Advances;
using MudSharp.Models;

namespace MudSharpCore.UnitTests;

[TestClass]
public class CommercialAdvanceTests
{
	[TestMethod]
	public void SubmissionRequiresBalanceAndIndependentDecisionAfterReload()
	{
		var book = new AdvanceBook { Amount = 48, State = "Open" };
		book.Lines.Add(new Expense(31, "paper"));
		Assert.IsFalse(book.Submit());
		book.Returned = 18;
		Assert.IsFalse(book.Submit());
		book.Returned = 17;
		Assert.IsTrue(book.Submit());
		Assert.IsFalse(book.CanReturn(1));
		Assert.IsFalse(book.Decide(true, 42, 42));
		var row = new CommercialAdvanceRecord();
		book.Save(row);
		var copy = AdvanceBook.Load(row);
		Assert.IsTrue(copy.Decide(false, 42, 43));
		Assert.IsTrue(copy.CanReturn(31));
		Assert.IsFalse(copy.CanReturn(32));
		copy.Lines[0] = copy.Lines[0] with { Amount = 25 };
		Assert.IsFalse(copy.Submit());
		copy.Returned += 6;
		Assert.IsTrue(copy.Submit());
		Assert.IsTrue(copy.Decide(true, 42, 43));
		Assert.IsFalse(copy.Decide(true, 42, 43));
		copy.Save(row);
		Assert.IsTrue(row.Closed);
		Assert.AreEqual(2L, row.Revision);
		Assert.AreEqual(23M, AdvanceBook.Load(row).Returned);
	}

	[TestMethod]
	public void SupplierDistinguishesDisagreementFromAlteredCopy()
	{
		var foil = new CommercialCounterfoil { SaleId = 30, SupplierId = 10, Description = "paper", Amount = 25 };
		var line = new Expense(25, "paper", 30, 10, "paper", 25);
		StringAssert.Contains(AdvanceBook.Compare(line, foil), "agree with");
		StringAssert.Contains(AdvanceBook.Compare(line with { Amount = 31 }, foil), "declared amount differs");
		StringAssert.Contains(AdvanceBook.Compare(line with { Amount = 31, Face = 31 }, foil), "presented copy differs");
		StringAssert.Contains(AdvanceBook.Compare(line with { Receipt = "ink" }, foil), "presented copy differs");
		StringAssert.Contains(AdvanceBook.Compare(line with { Sale = 31 }, foil), "reference does not match");
	}

	[TestMethod]
	public void ConcealmentSurvivesAcceptanceAndDiscoveryIsSpecificToVersion()
	{
		var book = new AdvanceBook { Amount = 48, State = "Open", Returned = 48 };
		var item = new Expense(25, "paper", 30, 10, "paper", 25, 55, true);
		book.Lines.Add(item);
		Assert.IsTrue(book.Submit());
		Assert.IsTrue(book.Decide(true, 1, 2));
		Assert.IsFalse(book.CanVerify(1, item));
		Assert.IsFalse(book.Examine(54).Any());
		Assert.IsTrue(book.Examine(55).Any());
		book.Journal.Add(new(2, "date", "Discovered", "", item, 1));
		var row = new CommercialAdvanceRecord();
		book.Save(row);
		var copy = AdvanceBook.Load(row);
		Assert.IsTrue(copy.CanVerify(1, copy.Lines.Single()));
		Assert.IsFalse(copy.CanVerify(2, item));
		Assert.IsFalse(copy.CanVerify(1, item with { Concealment = 60 }));
	}
}
