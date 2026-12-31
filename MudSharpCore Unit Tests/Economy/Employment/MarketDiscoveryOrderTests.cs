#nullable enable

using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Economy;
using MudSharp.Economy.Commerce;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Shops;
using MudSharp.Form.Characteristics;
using MudSharp.Framework;
using MudSharp.TimeAndDate.Time;

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	private static (StockOrder Shop, EmploymentActiveTask Task, ICharacter Reader) MarketOrder()
	{
		var shop = new StockOrder(policy: new ManagerGoalPolicy(riskLimits:
			new ManagerGoalRiskLimits { PublicSupplyFee = 0.5M })) { Quote = 1M, Checkout = 1M };
		var zone = ManagerZone("1/january/1300");
		Mock.Get(zone).SetupGet(x => x.Id).Returns(91);
		shop.Buyer.SetupGet(x => x.EconomicZone).Returns(zone);
		shop.Buyer.SetupGet(x => x.IsTrading).Returns(true);
		shop.Wholesale.SetupGet(x => x.CommodityCharacteristicRequirements)
			.Returns(new Dictionary<ICharacteristicDefinition, ICharacteristicValue>());
		var world = Mock.Get(shop.Worker.Object.Gameworld);
		world.Setup(x => x.GetStaticInt("PublicSupplyFirstMinutes")).Returns(1);
		world.Setup(x => x.GetStaticInt("PublicSupplyClaimMinutes")).Returns(2);
		var exact = true;
		var half = Mock.Of<ICoin>(x => x.Value == 0.5M);
		shop.Money.Setup(x => x.FindCoinsForAmount(1.5M, out exact)).Returns(new Dictionary<ICoin, int> { [half] = 3 });
		var clock = zone.FinancialPeriodReferenceClock;
		clock.SetTime(MudTime.CreatePrimaryTime(0, 0, 9, clock.PrimaryTimezone, clock));
		var reader = Character(78, "Scout", gameworld: world.Object);
		reader.SetupGet(x => x.Location).Returns(shop.Market);
		var task = (EmploymentActiveTask)shop.Evaluate().Single();
		Assert.IsTrue(PublicSupply.Held(task));
		return (shop, task, reader.Object);
	}

	[TestMethod]
	public void MarketDiscovery_QuotesTheWholeFundedOrderWithoutClaimingOrMakingPayment()
	{
		var (shop, task, reader) = MarketOrder();
		var offer = task.Provenance.PublicSupply!;
		var buyer = shop.Buyer.Object;
		var balance = VirtualCashLedger.Balance(buyer, shop.Money.Object);
		var listing = CommercialBoard.MarketShopOffers(reader, buyer, () => true).Single();
		Assert.AreEqual(1.5M, listing.Payment);
		Assert.AreSame(shop.Wholesale.Object, listing.Goods);
		Assert.AreSame(shop.Retail.Object, listing.ReceivingLine);
		Assert.AreEqual($"orders claim {task.Id.ToString("N")[..8]}", listing.FollowUp);
		Assert.IsTrue(listing.SingleItem && listing.Independent);
		Assert.IsFalse(listing.Purchasing || listing.Standing);
		Assert.AreSame(offer, task.Provenance.PublicSupply);
		Assert.AreEqual(EmploymentTaskStatus.Pending, task.Status);
		Assert.AreEqual(balance, VirtualCashLedger.Balance(buyer, shop.Money.Object));
		Assert.AreEqual(0, shop.Sold);
		Assert.IsFalse(CommercialBoard.MarketShopOffers(shop.Worker.Object, buyer, () => true).Any());
		Assert.IsFalse(CommercialBoard.MarketShopOffers(reader, buyer, () => false).Any());
		Assert.IsTrue(VirtualCashLedger.Debit(buyer, shop.Money.Object, 2M, null, null,
			"Expense", "Other costs", null, null, out var error), error);
		Assert.IsFalse(CommercialBoard.MarketShopOffers(reader, buyer, () => true).Any());
	}

	[TestMethod]
	public void MarketDiscovery_SkipsClosedClaimedCommissionedReleasedAndExpiredOrders()
	{
		var (shop, task, reader) = MarketOrder();
		var offer = task.Provenance.PublicSupply!;
		bool Visible() => CommercialBoard.MarketShopOffers(reader, shop.Buyer.Object, () => true).Any();
		Assert.IsTrue(Visible());
		shop.Buyer.SetupGet(x => x.IsTrading).Returns(false);
		Assert.IsFalse(Visible());
		shop.Buyer.SetupGet(x => x.IsTrading).Returns(true);
		task.SetSupply(offer with { ClaimantId = 99, ClaimedUntil = offer.OpenUntil + 60 });
		Assert.IsFalse(Visible());
		task.SetSupply(offer with { CommissionId = 42 });
		Assert.IsFalse(Visible());
		task.SetSupply(offer with { Released = true });
		Assert.IsFalse(Visible());
		task.SetSupply(offer);
		Assert.IsTrue(Visible());
		var clock = shop.Buyer.Object.EconomicZone.FinancialPeriodReferenceClock;
		clock.SetTime(MudTime.CreatePrimaryTime(0, 1, 9, clock.PrimaryTimezone, clock));
		Assert.IsFalse(Visible());
		Assert.AreEqual(EmploymentTaskStatus.Pending, task.Status);
	}

	private static CommercialTerms EnableMarketBoard(StockOrder shop, EmploymentActiveTask task)
	{
		var world = Mock.Get(shop.Worker.Object.Gameworld);
		var zone = shop.Buyer.Object.EconomicZone;
		world.Setup(x => x.GetStaticBool("CommercialContractsEnabled")).Returns(true);
		world.SetupGet(x => x.EconomicZones).Returns(new All<IEconomicZone> { zone });
		var supplier = new Mock<IPermanentShop>();
		supplier.SetupGet(x => x.Id).Returns(shop.Supplier.Object.Id);
		supplier.SetupGet(x => x.Currency).Returns(shop.Money.Object);
		supplier.SetupGet(x => x.ShopfrontRooms).Returns([shop.Market]);
		shop.Wholesale.SetupGet(x => x.Shop).Returns(supplier.Object);
		var exact = true;
		shop.Money.Setup(x => x.FindCoinsForAmount(1M, out exact))
			.Returns(new Dictionary<ICoin, int> { [Mock.Of<ICoin>(x => x.Value == 1M)] = 1 });
		var offer = task.Provenance.PublicSupply! with { AccountLimit = 1M };
		task.SetSupply(offer);
		return new CommercialTerms
		{
			PrincipalType = CommercialPrincipal.Shop, PrincipalId = shop.Buyer.Object.Id, CurrencyId = offer.CurrencyId,
			ZoneId = zone.Id, ClockId = offer.ClockId, CalendarId = offer.CalendarId,
			Pickup = shop.Market.Id, Destination = shop.Floor.Id, SupplierId = offer.SupplierShopId,
			MerchandiseId = offer.MerchandiseId, Specification = offer.Specification!,
			Work = CommercialWork.Supply, Funding = CommercialFunding.Independent, Quantity = 1,
			DeliveryMinutes = 30, Pricing = CommercialPricing.Fixed, Price = 1M, SpendingLimit = 1M, TotalLimit = 1M,
			Availability = CommercialAvailability.Always, DurationDays = 10, PeriodDays = 1, PeriodQuantity = 1, PeriodBudget = 1M
		};
	}

	private static void StoreMarketBook(InMemoryDatabaseTestScope scope, CommercialBook book)
	{
		scope.Context.CommercialContracts.Add(new MudSharp.Models.CommercialContractRecord
		{
			Id = book.Id, Reference = book.Reference, Status = (int)book.Status, AgentId = book.AgentId,
			PrincipalId = book.Terms.PrincipalId, PrincipalType = (int)book.Terms.PrincipalType,
			Standing = book.Standing, Definition = CommercialDocument.Encode(book)
		});
	}

	[TestMethod]
	public void MarketDiscovery_UsesTheReadersAgreementAndSeparatesAgencyFromAnIndependentSale()
	{
		var (shop, task, reader) = MarketOrder();
		using var scope = new InMemoryDatabaseTestScope();
		var terms = EnableMarketBoard(shop, task);
		Assert.IsNull(terms.Validate(true));
		var offer = task.Provenance.PublicSupply!;
		var agreement = new CommercialBook
		{
			Id = 31, Reference = "agreement", Terms = terms, AgentId = reader.Id,
			Standing = true, Status = CommercialStatus.Active, Ends = offer.OpenUntil + 600
		};
		StoreMarketBook(scope, agreement with
		{
			Id = 30, Reference = "online", Terms = terms with { Availability = CommercialAvailability.Online }
		});
		StoreMarketBook(scope, agreement);
		scope.Context.SaveChanges();
		var results = CommercialBoard.MarketShopOffers(reader, shop.Buyer.Object, () => true).ToList();
		var independent = results.Single(x => x.Independent);
		Assert.AreEqual(1M, independent.Payment, "The signed price supersedes the open 1.50 offer.");
		StringAssert.Contains(independent.Conditions, "agreement #31");
		var agency = results.Single(x => x.Purchasing);
		Assert.IsNull(agency.Payment);
		Assert.AreEqual(1M, agency.PurchaseLimit);
		Assert.AreEqual(0.5M, agency.PurchaseTerms!.MaximumFee);
		Assert.AreEqual(independent.Reference, agency.Reference);

		task.SetSupply(offer with { PreferredUntil = offer.OpenUntil, PriorityIds = [31] });
		var preferred = CommercialBoard.MarketShopOffers(reader, shop.Buyer.Object, () => true).Single();
		Assert.IsTrue(preferred.Independent);
		StringAssert.Contains(preferred.Conditions, "First refusal");
		var outsider = Character(79, "Another scout", gameworld: reader.Gameworld);
		Assert.IsFalse(CommercialBoard.MarketShopOffers(outsider.Object, shop.Buyer.Object, () => true).Any());
		Assert.IsNull(task.Provenance.PublicSupply!.ClaimantId);
		Assert.IsFalse(scope.Context.CommercialJournal.Any());
	}

	[TestMethod]
	public void MarketDiscovery_OnlyPublishedFundedUnrestrictedCallsAndOpenPoliciesAtTheReceivingSiteAppear()
	{
		var (shop, task, reader) = MarketOrder();
		using var scope = new InMemoryDatabaseTestScope();
		var terms = EnableMarketBoard(shop, task);
		var until = task.Provenance.PublicSupply!.OpenUntil;
		var open = new CommercialBook
		{
			Id = 1, Reference = "public", Terms = terms, Status = CommercialStatus.Published,
			Deadline = until, Escrow = 1M
		};
		StoreMarketBook(scope, open);
		StoreMarketBook(scope, open with { Id = 2, Reference = "policy", Standing = true, Ends = until, Escrow = 0M });
		StoreMarketBook(scope, open with { Id = 3, Reference = "private", InvitedId = 98 });
		StoreMarketBook(scope, open with { Id = 4, Reference = "unfunded", Escrow = 0M });
		StoreMarketBook(scope, open with { Id = 5, Reference = "expired", Deadline = until - 60 });
		StoreMarketBook(scope, open with { Id = 6, Reference = "pending", Status = CommercialStatus.Draft });
		StoreMarketBook(scope, open with { Id = 7, Reference = "restricted", Terms = terms with { MinimumCompleted = 3 } });
		StoreMarketBook(scope, open with { Id = 8, Reference = "linked", TaskId = task.Id });
		scope.Context.SaveChanges();

		var board = CommercialBoard.For(reader.Gameworld);
		Assert.IsFalse(board.MarketPublicOffers(reader, id => id == shop.Market.Id, () => true).Any());
		var listings = board.MarketPublicOffers(reader, id => id == shop.Floor.Id, () => true).ToList();
		Assert.AreEqual(2, listings.Count);
		var call = listings.Single(x => !x.Standing);
		Assert.AreEqual(1M, call.Payment);
		Assert.AreEqual("commission accept 1", call.FollowUp);
		var policy = listings.Single(x => x.Standing);
		Assert.IsNull(policy.Payment);
		Assert.AreEqual("agreement sign 2", policy.FollowUp);
		Assert.AreEqual(1M, board.Find(1)!.Escrow);
		Assert.IsFalse(scope.Context.CommercialJournal.Any());
	}
}
