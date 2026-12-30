using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Economy;
using MudSharp.Economy.Advances;
using MudSharp.Economy.Commerce;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Lending;
using MudSharp.Framework;
using MudSharp.Framework.Save;

#nullable enable

namespace MudSharp_Unit_Tests.Economy.Commerce;

[TestClass]
public class CommercialContractTests
{
	private static CommercialTerms Agency => new()
	{
		PrincipalType = CommercialPrincipal.Shop, PrincipalId = 1, CurrencyId = 2, ZoneId = 3,
		ClockId = 4, CalendarId = 5, Pickup = 6, Destination = 7, SupplierId = 8, MerchandiseId = 9,
		Specification = "40||34|8|False|", Work = CommercialWork.Purchase, ByWeight = true,
		Quantity = 1000, DeliveryMinutes = 120, Pricing = CommercialPricing.CostPlus,
		SpendingLimit = 200, Fee = 10, Share = 0.25M, MaximumFee = 30, Benchmark = 200, TotalLimit = 210,
		DurationDays = 8, IntervalDays = 2, PeriodDays = 4, PeriodQuantity = 2000, PeriodBudget = 420
	};

	[TestMethod]
	public void AdvanceReview_PaidRestitutionUsesOriginalReceiptAndCourtAllowance()
	{
		using var scope = new InMemoryDatabaseTestScope();
		var db = scope.Context;
		var purchase = new CommercialBook
		{
			Terms = Agency with { Funding = CommercialFunding.Advance, ByWeight = false, Share = 0M, MaximumFee = 10M },
			Status = CommercialStatus.AwaitingReview, Escrow = 10M,
			AgentId = 3, AdvanceId = 4, ReceiptId = 5, Expense = 34M, Delivered = Agency.Quantity
		};
		var row = new MudSharp.Models.CommercialAdvanceRecord { Id = 4, EmployeeId = 3, CurrencyId = 2, ShopId = 1 };
		var book = new AdvanceBook
		{
			State = "Accepted", Amount = 48M, Returned = 8M, Lines = [new Expense(40M, "claimed", 5, 8)]
		};
		book.Save(row);
		db.CommercialAdvances.Add(row);
		db.CommercialCounterfoils.Add(new MudSharp.Models.CommercialCounterfoil
		{
			AdvanceId = 4, SaleId = 5, SupplierId = 8, Amount = 34M, Description = "supplier"
		});
		db.SaveChanges();
		Assert.AreEqual(CommercialBoard.AdvanceReview.Pending, CommercialBoard.ReviewAdvance(purchase));

		book.State = "Restored";
		book.Returned = 14M;
		book.Save(row);
		db.SaveChanges();
		Assert.AreEqual(CommercialBoard.AdvanceReview.Restored, CommercialBoard.ReviewAdvance(purchase));
		var world = EconomicZoneTests.CreateGameworld(Mock.Of<ISaveManager>(), out _, out _, out _).Object;
		var principal = Mock.Of<ICharacter>(x => x.Id == 12 && x.Gameworld == world);
		var shop = Mock.Of<IShop>(x => x.Id == 1 && x.IsManager(principal));
		((All<IShop>)world.Shops).Add(shop);
		var board = CommercialBoard.For(world);
		Assert.Throws<CommercialRefusal>(() => board.Resolve(purchase, null, 100));
		var result = LoanService.GuardedTransaction(world, () => board.Resolve(purchase, principal, 100));
		Assert.AreEqual(CommercialStatus.Completed, result.Status);
		Assert.AreEqual(0M, result.Escrow);
		Assert.AreEqual(10M, result.AgentDue);
		Assert.AreEqual(10M, result.PaidFee);
		Assert.Throws<CommercialRefusal>(() => board.Resolve(result, principal, 100));


		Assert.AreEqual(CommercialBoard.AdvanceReview.Pending, CommercialBoard.ReviewAdvance(purchase with { AgentId = 9 }));
		Assert.AreEqual(CommercialBoard.AdvanceReview.UnmatchedRestitution,
			CommercialBoard.ReviewAdvance(purchase with { ReceiptId = 10 }));
		book.Returned = 15M;
		book.Save(row);
		db.SaveChanges();
		Assert.AreEqual(CommercialBoard.AdvanceReview.UnmatchedRestitution, CommercialBoard.ReviewAdvance(purchase));
	}

	[TestMethod]
	[DataRow(200, 10)]
	[DataRow(180, 15)]
	[DataRow(160, 20)]
	[DataRow(5, 30)]
	public void Agency_CumulativeFee_SharesSavingsWithinBothLimits(int spent, int expected)
	{
		var terms = Agency;
		Assert.IsNull(terms.Validate(true));
		Assert.AreEqual(210M, terms.Reserve);
		Assert.AreEqual((decimal)expected, terms.Earned(spent, terms.Quantity));
		Assert.AreEqual(0M, terms.Earned(spent, 0));
		Assert.AreEqual(1M, (terms with { TotalLimit = 201 }).Earned(200, 1000));
	}

	[TestMethod]
	public void Consignment_PartialSales_CannotCollectFixedFeeTwice()
	{
		var terms = Agency with { Work = CommercialWork.Sale, Fee = 10M, Percentage = 0.08M, Share = 0.5M,
			MaximumFee = 100, TotalLimit = 500, Partial = true, Pricing = CommercialPricing.Fixed, Price = 200 };
		Assert.IsNull(terms.Validate(false));
		Assert.AreEqual(0M, terms.Reserve);
		var first = terms.Earned(120, 500);
		var full = terms.Earned(240, 1000);
		Assert.AreEqual(24M, first);
		Assert.AreEqual(49M, full);
		Assert.AreEqual(25M, full - first);
		Assert.AreEqual(1M, terms.Earned(1M, 1000));
	}

	[TestMethod]
	public void Pricing_MarketAndPostedReferences_LockIndependentlyOfLaterPrices()
	{
		var terms = Agency with { Work = CommercialWork.Supply, Funding = CommercialFunding.Independent,
			Pricing = CommercialPricing.Market, Premium = 0.1M, Floor = 50M };
		Assert.IsNull(terms.Quote(150, null));
		Assert.AreEqual(50M, terms.Quote(150, 30));
		Assert.AreEqual(110M, terms.Quote(150, 100));
		Assert.AreEqual(200M, terms.Quote(150, 500));
		Assert.AreEqual(165M, (terms with { Pricing = CommercialPricing.Posted }).Quote(150, 100));
		var accepted = new CommercialBook { Terms = terms, AcceptedTerms = terms, LockedPrice = terms.Quote(100, 100)!.Value,
			Items = [11, 12], TaskId = Guid.NewGuid(), AgentId = 2, AgreementId = 100, Revision = 3,
			Status = CommercialStatus.InCustody, Deadline = -5, Expense = 15M, Escrow = 95M };
		var roundTrip = CommercialDocument.Decode<CommercialBook>(CommercialDocument.Encode(accepted));
		Assert.AreEqual(terms, roundTrip.AcceptedTerms);
		Assert.AreEqual(110M, roundTrip.LockedPrice);
		Assert.AreNotEqual(roundTrip.LockedPrice, terms.Quote(150, 101));
		Assert.AreEqual(accepted.TaskId, roundTrip.TaskId);
		CollectionAssert.AreEqual(accepted.Items, roundTrip.Items);
		Assert.IsTrue(roundTrip.Committed);
		Assert.IsFalse(roundTrip.Closed);
	}

	[TestMethod]
	public void Agreement_PreEpochRestart_SkipsMissedPeriodsAndNeverDoubleAllocates()
	{
		var terms = Agency;
		var signed = new CommercialBook { Terms = terms, Standing = true, PeriodStart = -10000, NextCall = -10000 };
		var first = signed.Allocate(terms, -9999, 100);
		var full = first.Allocate(terms, -9601, 100);
		Assert.AreEqual(420M, full.Spent);
		Assert.AreEqual(2000.0, full.Ordered);
		Assert.Throws<CommercialRefusal>(() => full.Allocate(terms, -9601, 100));
		Assert.Throws<CommercialRefusal>(() => first.Allocate(terms with { Quantity = 1001 }, -9601, 100));
		Assert.Throws<CommercialRefusal>(() => first.Allocate(terms with { TotalLimit = 211 }, -9601, 100));
		var next = full.Allocate(terms, -9600, 100);
		Assert.AreEqual(210M, next.Spent);
		Assert.AreEqual(-9600L, next.PeriodStart);
		Assert.AreEqual(-9800L, signed.FollowingCall(-10000, 100));
		Assert.AreEqual(-8000L, signed.FollowingCall(-8150, 100));
		Assert.AreEqual(-7800L, signed.FollowingCall(-8000, 100));
	}

	[TestMethod]
	public void Eligibility_StandingChangesCounteroffer_ButCannotExceedPolicy()
	{
		var terms = Agency with { Premium = 0.05M, MaxPremium = 0.20M };
		var novice = new CommercialStanding(1);
		var trusted = novice with { Completed = 12, OnTime = 12 };
		Assert.IsTrue(CommercialBoard.NegotiablePremium(terms, trusted, 5) >
		              CommercialBoard.NegotiablePremium(terms, novice, 5));
		Assert.AreEqual(0.20M, CommercialBoard.NegotiablePremium(terms, trusted, 500));
		Assert.IsTrue((trusted with { Unwitting = 1 }).Clear);
		Assert.IsFalse((trusted with { Deliberate = 1 }).Clear);
		Assert.IsFalse((trusted with { Outstanding = 1 }).Clear);
	}

	[TestMethod]
	public void InstitutionalFunding_PrivateOrOverdrawnTerms_FailClosed()
	{
		var terms = Agency with { PrincipalType = CommercialPrincipal.Clan, Virtual = true, Work = CommercialWork.Supply,
			Funding = CommercialFunding.Independent, Pricing = CommercialPricing.Market,
			Disposition = CommercialDisposition.Divide, Keep = 200 };
		Assert.IsNull(terms.Validate(true));
		Assert.IsNotNull((terms with { PrincipalType = CommercialPrincipal.Shop }).Validate(true));
		Assert.IsNotNull((terms with { Work = CommercialWork.Delivery }).Validate(true));
		Assert.IsNotNull((terms with { PeriodBudget = 50 }).Validate(true));
		Assert.IsNotNull((terms with { Keep = 1000 }).Validate(true));
		Assert.IsNotNull((terms with { PeriodQuantity = double.NaN }).Validate(true));
		Assert.IsNotNull((terms with { Quantity = double.PositiveInfinity }).Validate(true));
	}

	[TestMethod]
	public void StockLot_HasSeparateTriggerAndBatch_PreservesOldKeys()
	{
		var order = new ShopStockPurchaseCondition(1, 2, 3, 4, 0, 999, Weight:
			new ShopPurchaseWeight(5, 6, 12000, 4000), ReorderAt: 8000);
		Assert.AreEqual(order, ShopStockPurchaseCondition.FromRecord(order.Key, 0, 999));
		Assert.AreEqual(0.0, order.OrderSize(11999));
		Assert.AreEqual(0.0, order.OrderSize(8000.001));
		Assert.AreEqual(4000.0, order.OrderSize(8000));
		Assert.AreEqual(4000.0, order.OrderSize(0));
		Assert.IsFalse((order with { ReorderAt = 8001 }).ValidLot);
		var counted = new ShopStockPurchaseCondition(9, 8, 7, 6, 10, 30, ReorderAt: 6, CountBatch: 4);
		Assert.AreEqual(counted, ShopStockPurchaseCondition.FromRecord(counted.Key, 10, 30));
		Assert.AreEqual(0.0, counted.OrderSize(9));
		Assert.AreEqual(4.0, counted.OrderSize(6));
		var old = order with { ReorderAt = null };
		Assert.AreEqual(1.0, old.OrderSize(11999));
		Assert.AreEqual(old, ShopStockPurchaseCondition.FromRecord(old.Key, 0, 999));
		foreach (var trigger in new[] { "NaN", "11", "-2", "1.5" })
			Assert.AreEqual(0L, ShopStockPurchaseCondition.FromRecord($"lot:v1:{trigger}:4:buystock:v1:9:8:7:6", 10, 30).SupplierId);
	}

	[TestMethod]
	public void Allocation_PerRequirement_IsStableAndBounded()
	{
		var jobs = Enumerable.Range(0, 100).Select(n => new Guid(n, 0, 0, new byte[8])).ToArray();
		Assert.AreEqual(35, jobs.Count(x => CommercialBoard.Selected(x, 35)));
		foreach (var id in jobs)
		{
			Assert.IsFalse(CommercialBoard.Selected(id, 0));
			Assert.IsTrue(CommercialBoard.Selected(id, 100));
			Assert.AreEqual(CommercialBoard.Selected(id, 35), CommercialBoard.Selected(Guid.Parse(id.ToString()), 35));
		}
	}

	[TestMethod]
	public void ContractedSchedule_ReleasedSupplier_ReopensAtOriginalPriceWithoutRefreshingFunds()
	{
		var policy = Agency with
		{
			Automatic = true, Renewable = true, Fee = 4, MaxPremium = 0.20M,
			Freshness = new FreshnessRequirement(false, TimeSpan.FromHours(24), TimeSpan.FromDays(2))
		};
		var signed = new CommercialBook
		{
			Terms = policy with { Fee = 8 }, Standing = true, BasePolicy = policy,
			AgentId = 11, Status = CommercialStatus.Suspended, Spent = 210, Ordered = 1000,
			PeriodStart = -5000, NextCall = -4800, Stockpile = 4500
		};
		var next = CommercialDocument.Decode<CommercialBook>(CommercialDocument.Encode(signed)).Reopen(-4900, 100);
		Assert.AreEqual(CommercialStatus.Published, next.Status);
		Assert.IsNull(next.AgentId);
		Assert.IsNull(next.AcceptedTerms);
		Assert.AreEqual(policy, next.Terms);
		Assert.AreEqual(-4100L, next.Ends);
		Assert.AreEqual(-4800L, next.NextCall);
		Assert.AreEqual(4500.0, next.Stockpile);
		Assert.AreEqual(420M, next.Allocate(policy, -4800, 100).Spent);
		Assert.Throws<CommercialRefusal>(() => next.Reopen(100, 100));
	}

	[TestMethod]
	public void Priority_UnavailableSupplier_PreservesOnlyPublicWindowAndNeverOverridesAcceptedWork()
	{
		var offer = new PublicSupplyOffer(1, 2, 3, 82, -500, 30, 1, 1, AccountLimit: 70,
			PriorityIds: [22, 23], PreferredUntil: -600, Exclusive: true);
		var open = CommercialBoard.ReleasePriority(offer, -900);
		Assert.IsNull(open.PriorityIds);
		Assert.IsFalse(open.Exclusive);
		Assert.IsNull(open.PreferredUntil);
		Assert.AreEqual(-800L, open.OpenUntil);
		Assert.IsFalse(open.IsLive(-800));
		Assert.AreSame(offer, CommercialBoard.ReleasePriority(offer, -599));
		var accepted = offer with { CommissionId = 17, ClaimantId = 18 };
		Assert.AreSame(accepted, CommercialBoard.ReleasePriority(accepted, -900));
		Assert.IsTrue(accepted.IsLive(0));
		Assert.IsFalse((accepted with { Released = true }).IsLive(0));
	}

	[TestMethod]
	public void Agency_ActualLot_BoundsQuoteFeesAndSavingsAgainstApprovedAccount()
	{
		var call = CommercialBoard.Narrow(Agency, 200, 140);
		Assert.AreEqual(140M, call.SpendingLimit);
		Assert.AreEqual(140M, call.Benchmark);
		Assert.AreEqual(170M, call.Reserve);
		Assert.AreEqual(10M, call.Earned(140M, 1000));
		var supply = Agency with { Work = CommercialWork.Supply, Fee = 0, MaximumFee = 0, Share = 0 };
		Assert.AreEqual(160M, CommercialBoard.Narrow(supply, 160, 140).Reserve);
	}

	[TestMethod]
	public void QualityReview_ResolvingOneIncidentDoesNotClearOtherIncidentsOrUnresolvedLosses()
	{
		var reviewed = new CommercialStanding(1) { Deliberate = 2, ResolvedMisrepresentations = 1 };
		Assert.IsFalse(reviewed.Clear);
		var forgiven = reviewed with { ResolvedMisrepresentations = 2 };
		Assert.IsTrue(forgiven.Clear);
		Assert.IsFalse((forgiven with { Outstanding = 1 }).Clear);
		Assert.AreEqual(2, forgiven.Deliberate);
		Assert.IsTrue(forgiven.NegotiationMargin(80) < new CommercialStanding(1).NegotiationMargin(80));
	}
}
