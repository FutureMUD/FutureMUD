using MudSharp.Character;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Lending;
using MudSharp.Economy.Shops;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;

#nullable enable

namespace MudSharp.Economy.Commerce;

internal sealed partial class CommercialBoard
{
	private static void DistinctParties(ICharacter actor, ICharacter other, CommercialBook b)
	{
		if (other is NPC.INPC || Identity(other) <= 0 || Identity(other) == Identity(actor) ||
		    actor.Location != other.Location || actor.RoomLayer != other.RoomLayer ||
		    b.Terms.PrincipalType == CommercialPrincipal.Character && b.Terms.PrincipalId == Identity(other))
			throw new CommercialRefusal("Choose an independent counterparty present here.");
	}

	internal string Introduce(ICharacter actor, CommercialBook b, ICharacter other, decimal price)
	{
		DistinctParties(actor, other, b);
		if (b.Work != CommercialWork.Brokerage || b.Status != CommercialStatus.Accepted ||
		    b.SupplierCharacterId.HasValue || b.AgentId != Identity(actor) || Clock(b.Terms).Now >= b.Deadline ||
		    price <= 0M || price > b.LockedPrice || Represents(other, b.Terms))
			throw new CommercialRefusal("Introduce a separate supplier within the accepted brokerage ceiling.");
		Change(b with { Bidder = Identity(other), Bid = price }, actor, "Introduction",
			$"Proposed supplier #{Identity(other)} for {price}.");
		other.OutputHandler.Send($"You have been offered supply work. See {($"commission show {b.Id}").ColourCommand()} and use {($"commission agree {b.Id}").ColourCommand()} to commit.");
		return "The proposed supplier can now accept the supply obligation. Brokerage is earned on delivery.";
	}

	private double SaleQuantity(CommercialBook b, ICharacter actor, IGameItem[] items)
	{
		if (b.Work != CommercialWork.Sale || b.AgentId != Identity(actor) || b.Status != CommercialStatus.InCustody ||
		    Clock(b.Terms).Now >= b.Deadline || items.Length == 0 ||
		    !b.Terms.Partial && items.Length != b.Items.Length ||
		    items.Any(x => !b.Items.Contains(x.Id) || !x.IsOwnedBy(Principal(b.Terms))))
			throw new CommercialRefusal("Sell only the entrusted goods within the agreed time and lot size.");
		foreach (var item in items) RequireHeld(actor, item);
		var amount = items.Sum(x => Measure(x, b.Terms));
		if (!Matches(b.Terms, items, amount) || amount + b.Delivered > b.Terms.Quantity + 1e-7 ||
		    items.Length == b.Items.Length && Math.Abs(amount + b.Delivered - b.Terms.Quantity) > 1e-7)
			throw new CommercialRefusal("The goods have changed. Check the consignment before selling.");
		return amount;
	}

	private static void RequireProceeds(CommercialBook b, double amount, decimal price)
	{
		if (price <= 0M || price < b.LockedPrice * (decimal)amount / (decimal)b.Terms.Quantity)
			throw new CommercialRefusal("The proceeds fall below the minimum for this share of the consignment.");
	}

	internal string OfferSale(ICharacter actor, CommercialBook b, ICharacter other, decimal price, IGameItem[] items)
	{
		DistinctParties(actor, other, b);
		if (Represents(other, b.Terms)) throw new CommercialRefusal("You cannot sell these goods back to the principal.");
		RequireProceeds(b, SaleQuantity(b, actor, items), price);
		Change(b with { Bidder = Identity(other), Bid = price, BidItems = items.Select(x => x.Id).ToArray() },
			actor, "Sale offered", $"Proposed sale to #{Identity(other)} for {price}.");
		other.OutputHandler.Send($"You have an offer for {items.Select(x => x.HowSeen(other)).ListToString()} at " +
			$"{Currency(b.Terms).Describe(price, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}. " +
			$"Use {($"commission agree {b.Id}").ColourCommand()} to pay and take the goods.");
		return "The buyer may now complete the purchase here.";
	}

	internal string Agree(ICharacter actor, CommercialBook b)
	{
		if (b.Bidder != Identity(actor) || b.AgentId is not { } agent || b.Bid <= 0M || b.Terminal ||
		    Clock(b.Terms).Now >= b.Deadline || Represents(actor, b.Terms))
			throw new CommercialRefusal("There is no current proposal for you.");
		if (b.Work == CommercialWork.Brokerage && b.Status == CommercialStatus.Accepted && !b.SupplierCharacterId.HasValue)
		{
			RequireEligible(actor, b.Terms);
			Change(b with { SupplierCharacterId = Identity(actor), Bidder = null, LockedPrice = b.Bid, Bid = 0 },
				actor, "Supplier agreed", $"Supplier #{Identity(actor)} committed at {b.Bid}.");
			return "You have undertaken the delivery. Use COMMISSION SHOW to check the destination and deadline.";
		}

		if (b.Work != CommercialWork.Sale || _world.TryGetCharacter(agent, false) is not { } seller ||
		    seller.Location != actor.Location || seller.RoomLayer != actor.RoomLayer)
			throw new CommercialRefusal("The selling agent must be here.");
		var items = b.BidItems.Select(x => _world.Items.Get(x)!).ToArray();
		if (items.Any(x => x == null)) throw new CommercialRefusal("The goods are unavailable.");
		var amount = SaleQuantity(b, seller, items);
		RequireProceeds(b, amount, b.Bid);
		Post(actor, p =>
		{
			Tender(actor, Currency(b.Terms), b.Bid);
			foreach (var item in items) Move(seller, item, actor, null, actor);
			if (!Matches(b.Terms, items, amount)) throw new CommercialRefusal("The lot changed during handover.");
			return RecordSale(p, b, seller, items, amount, b.Bid, $"Buyer #{Identity(actor)}");
		});
		seller.OutputHandler.Send($"Your sale for commission #{b.Id} is complete.");
		return "You pay the agreed price and receive the goods.";
	}

	internal string Sell(ICharacter actor, CommercialBook b, IGameItem item)
	{
		var amount = SaleQuantity(b, actor, [item]);
		if (actor.Location.Shop is not Shop buyer || buyer is not IPermanentShop store ||
		    !store.ShopfrontRooms.Contains(actor.Location) || !buyer.IsTrading || buyer.IsProprietor(actor) ||
		    buyer.IsManager(actor) || buyer.Currency.Id != b.Terms.CurrencyId || buyer == Principal(b.Terms))
			throw new CommercialRefusal("Visit an independent shop buying in the agreed currency.");
		var line = buyer.Merchandises.FirstOrDefault(x => x.WillBuy && x.IsMerchandiseFor(item, true));
		if (line == null) return "That shop has no purchase offer for these goods.";
		var can = buyer.CheckConsignment(actor, item, line, out var price, out var informed);
		if (!can.Truth) return $"This shop will not buy because {can.Reason}.";
		RequireProceeds(b, amount, price.Price);
		if (!EmploymentFinanceService.CanFundSupply(buyer, Guid.Empty, price.Price) ||
		    VirtualCashLedger.Balance(buyer, buyer.Currency) < buyer.MinimumFloatToBuyItems)
			throw new CommercialRefusal("This buyer cannot cover the purchase from free working funds.");
		Post(actor, p =>
		{
			if (!VirtualCashLedger.Debit(buyer, buyer.Currency, price.Price, actor, Principal(b.Terms), "Consignment",
				    $"Commission #{b.Id}", null, actor.Location.DateTime(), out var reason, item, b.Reference))
				throw new CommercialRefusal(reason);
			Move(actor, item, buyer, store.StockroomRoom ?? actor.Location);
			if (!Matches(b.Terms, [item], amount)) throw new CommercialRefusal("The lot changed during handover.");
			buyer.RecordSupply(actor, item, price.Pretax, line, price.Tax);
			if (_world.GetStaticBool("AppraisalEnabled") && item.EffectsOfType<FalseQuality>().FirstOrDefault() is { } claim)
			{
				LoanService.AfterCommit(() => claim.RecordPurchase(actor, buyer, informed));
			}

			return RecordSale(p, b, actor, [item], amount, price.Price, $"Shop #{buyer.Id}");
		});
		return $"You sell the entrusted goods to {buyer.Name.ColourName()} for " +
		       $"{buyer.Currency.Describe(price.Price, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}.";
	}

	private CommercialBook RecordSale(Posting p, CommercialBook b, ICharacter agent, IGameItem[] items,
		double amount, decimal proceeds, string buyer)
	{
		var now = Clock(b.Terms).Now;
		var balance = b with
		{
			Delivered = b.Delivered + amount, DeliveredAt = now, Proceeds = b.Proceeds + proceeds,
			Items = b.Items.Except(items.Select(x => x.Id)).ToArray(), BidItems = [], Bidder = null, Bid = 0
		};
		if (b.Terms.Review)
		{
			// The buyer has paid. Keep both the principal's share and the agent's fee
			// in escrow until review, including proceeds of any partial sales.
			balance = balance with
			{
				Escrow = b.Escrow + proceeds,
				Status = balance.Items.Length == 0 ? CommercialStatus.AwaitingReview : CommercialStatus.InCustody
			};
			return p.Save(balance, "Sale held for review", $"{buyer} paid {proceeds}.", now);
		}

		var fee = Math.Max(0M, Fee(balance, balance.Proceeds) - b.PaidFee);
		if (fee > proceeds) throw new CommercialRefusal("The proceeds do not cover the fee.");
		balance = CreditPrincipal(balance, agent, proceeds - fee, "ConsignmentSale") with
		{
			PaidFee = b.PaidFee + fee, AgentDue = b.AgentDue + fee
		};
		balance = balance.Items.Length == 0 ? Resolve(balance, agent, now) : PayPresent(balance, agent);
		return p.Save(balance, "Consignment sold", $"{buyer} paid {proceeds}, fee {fee}.", now);
	}
}
