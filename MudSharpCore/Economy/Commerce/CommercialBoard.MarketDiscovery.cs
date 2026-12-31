#nullable enable

using MudSharp.Character;
using MudSharp.Economy.Appraisal;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Shops;

namespace MudSharp.Economy.Commerce;

internal sealed partial class CommercialBoard
{
	/// <summary>Read public offers at a published destination without granting authority to accept them remotely.</summary>
	internal IEnumerable<MarketWorkListing> MarketPublicOffers(ICharacter actor, Func<long, bool> publishedRoom,
		Func<bool> scan, MarketEnquiry? enquiry = null)
	{
		if (actor is NPC.INPC || Identity(actor) <= 0 || actor.Location is null) yield break;
		enquiry ??= new MarketEnquiry(actor);
		foreach (var book in Live.OrderBy(x => x.Id))
		{
			if (!scan()) yield break;
			if (book.Status != CommercialStatus.Published || book.InvitedId is not null || book.AgentId is not null ||
			    book.TaskId is not null || book.PolicyId is not null || book.Terms.RecipientId is not null ||
			    book.Work is not (CommercialWork.Supply or CommercialWork.Purchase)) continue;
			var t = book.Terms;
			if (!publishedRoom(t.Destination)) continue;
			MarketWorkListing? result;
			try
			{
				result = PublicMarketListing(actor, book, enquiry);
			}
			catch (CommercialRefusal)
			{
				continue;
			}
			if (result is not null) yield return result;
		}
	}

	private MarketWorkListing? PublicMarketListing(ICharacter actor, CommercialBook book, MarketEnquiry enquiry)
	{
		var t = book.Terms;
		ValidateLot(book);
		var now = Clock(t);
		if (book.Standing ? now.Now >= book.Ends : now.Now >= book.Deadline) return null;
		if (Goods(t) is not { } line || _world.Rooms.Get(t.Destination) is not { } destination) return null;
		if (line.MerchandiseType == MerchandiseType.Commodity != t.ByWeight) return null;
		if (!book.Standing && book.Escrow < t.Reserve) return null;
		RequireEligible(actor, t, enquiry: enquiry);
		if (t.Work == CommercialWork.Supply && t.PrincipalType == CommercialPrincipal.Shop &&
		    _world.Shops.Get(t.PrincipalId) is IPermanentShop buyer && (enquiry.Employed(buyer) ?? Employed(buyer, actor)))
			return null;
		if (book.Standing)
		{
			var active = Live.Where(x => x.Standing && x.Status == CommercialStatus.Active &&
				CommercialBoard.SamePrincipal(x.Terms, t) && x.Terms.SupplierId == t.SupplierId &&
				x.Terms.MerchandiseId == t.MerchandiseId && x.Terms.IntervalDays == t.IntervalDays &&
				x.Ends > now.Now).ToList();
			if (active.Count >= t.MaxSuppliers || active.Any(x => x.AgentId == Identity(actor) ||
			    x.Allocation == CommercialAllocation.Exclusive || t.Allocation == CommercialAllocation.Exclusive) ||
			    Live.Any(x => x.PolicyId == book.Id && !x.Terminal &&
			        (x.AgentId == Identity(actor) || x.ProposerId == Identity(actor)))) return null;
		}

		var price = Price(t);
		var independent = t.Work == CommercialWork.Supply;
		var currency = Currency(t);
		string Money(decimal amount) =>
			$"{currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal)} ({currency.Name})";
		var conditions = book.Standing
			? $"Standing terms, subject to calls and funding · {t.DurationDays.ToString("N0", actor)} game days · " +
			  $"{Math.Max(0, (book.Ends - now.Now) / now.Minute).ToString("N0", actor)} game minutes to sign"
			: $"{Math.Max(0, (book.Deadline - now.Now) / now.Minute).ToString("N0", actor)} game minutes to accept";
		if (book.Standing && independent)
			conditions += $" · indicative {Money(price)} per call";
		if (!independent)
			conditions += $" · {t.Funding.DescribeEnum()} purchase up to {Money(t.SpendingLimit)}, fee up to {Money(t.MaximumFee)}";
		var requiresAuthority = t.WarrantId.HasValue && !actor.Body.ExternalItems.Any(x => x.Id == t.WarrantId.Value);
		if (requiresAuthority)
			conditions += " · letter of authority required";
		conditions += $" · {t.Pricing.DescribeEnum()} terms · {t.DeliveryMinutes.ToString("N0", actor)} game minutes to deliver";
		conditions += t.Partial ? " · partial delivery permitted" : " · full lot";
		if (!book.Standing) conditions += " · price locks at acceptance";
		if (t.Review) conditions += " · subject to review";
		if (t.Freshness is { } freshness) conditions += $" · {PerishableStock.Describe(freshness, actor)}";
		return new MarketWorkListing(line, currency, $"#{book.Id}", destination.HowSeen(actor),
			t.Quantity, t.ByWeight, independent && !book.Standing ? price : null, independent,
			book.Standing, $"{(book.Standing ? "agreement sign" : "commission accept")} {book.Id}", conditions, t.Freshness,
			destination.Id, !independent, independent ? null : t,
			PurchaseLimit: independent ? null : t.SpendingLimit, PurchaseTotal: independent ? null : t.TotalLimit,
			Partial: t.Partial, RequiresAuthority: requiresAuthority);
	}

	/// <summary>Read public supply using the same terms and eligibility that will be checked at acceptance.</summary>
	internal static IEnumerable<MarketWorkListing> MarketShopOffers(ICharacter actor, IPermanentShop shop, Func<bool> scan,
		MarketEnquiry? enquiry = null)
	{
		if (actor is NPC.INPC || Identity(actor) <= 0 || !shop.IsTrading || !shop.ShopfrontRooms.Any() ||
		    shop is Shop { HasUnloadedEmployment: true, HadUnfinishedTasksAtStartup: false }) yield break;

		enquiry ??= new MarketEnquiry(actor);
		foreach (var task in shop.TaskBoard.ActiveTasks.OfType<EmploymentActiveTask>())
		{
			if (!scan()) yield break;
			if (task.Provenance.PublicSupply is not { } offer || offer.ClaimantId.HasValue ||
			    offer.CommissionId.HasValue || !PublicSupply.Held(task) || !Visible(actor, task, enquiry) ||
			    shop.Currency.Id != offer.CurrencyId || !EmploymentApprovalPolicy.CanExecute(task, out _) ||
			    !PublicSupply.Needed(task) || PublicSupply.Line(task) is not { } line ||
			    shop.CanShopProg?.ExecuteBool(actor, line.Item?.Id ?? 0L, line.Item?.Tags.Select(x => x.Name)) == false)
			{
				continue;
			}

			var purchase = (PurchaseActionStep)task.ActionPlan.Steps[2];
			var receiving = (task.ActionPlan.Steps[^1] as ShopStockTransferActionStep)?.TargetMerchandise;
			var reference = task.Id.ToString("N")[..8];
			var quantity = purchase.CommodityWeight ?? purchase.Quantity ?? 0;
			var byWeight = purchase.CommodityWeight.HasValue;

			// PublicSupply.Act uses the independent order path without a commercial board or purchasing authority.
			if (!Enabled(actor.Gameworld) || offer.AccountLimit <= 0M)
			{
				if (Employed(shop, actor) || shop.IsProprietor(actor) ||
				    !EmploymentFinanceService.CanFundSupply(shop, task.Id, offer.Payment)) continue;
				shop.Currency.FindCoinsForAmount(offer.Payment, out var exact);
				if (!exact) continue;
				var conditions = $"Open until {PublicSupply.DescribeDeadline(shop, offer, actor)} · one whole lot · " +
				                 $"{offer.ClaimMinutes.ToString("N0", actor)} game minutes to deliver";
				if (task.Provenance.PurchaseFreshness is { } freshness)
				{
					conditions += $" · {PerishableStock.Describe(freshness, actor)}";
				}

				yield return new MarketWorkListing(line, shop.Currency, reference, shop.Name, quantity, byWeight,
					offer.Payment, true, false, $"orders claim {reference}", conditions, task.Provenance.PurchaseFreshness,
					SingleItem: true, ReceivingLine: receiving);
				continue;
			}

			var board = For(actor.Gameworld);
			foreach (var agency in new[] { false, true })
			{
				MarketWorkListing? listing;
				try
				{
					listing = board.QuoteTaskListing(actor, shop, task, offer, line, receiving, reference, agency, enquiry);
				}
				catch (CommercialRefusal)
				{
					continue;
				}

				if (listing is not null) yield return listing;
			}
		}
	}

	private MarketWorkListing? QuoteTaskListing(ICharacter actor, IPermanentShop shop, EmploymentActiveTask task,
		PublicSupplyOffer offer, IMerchandise line, IMerchandise? receiving, string reference, bool agency, MarketEnquiry enquiry)
	{
		var (terms, selected, price, time) = QuoteOrder(actor, task, agency, enquiry);
		if (!EmploymentFinanceService.CanFundSupply(shop, task.Id, terms.Reserve) ||
		    !PublicSupply.AcceptsDelivery(task, terms.Destination)) return null;
		var priority = offer.PreferredUntil > time.Now;
		var until = PublicSupply.DescribeDeadline(shop, priority
			? offer with { OpenUntil = offer.PreferredUntil!.Value } : offer, actor);
		var conditions = $"{(priority ? "First refusal" : "Open")} until {until} · {terms.Pricing.DescribeEnum()} " +
		                 $"terms locked at acceptance · {terms.DeliveryMinutes.ToString("N0", actor)} game minutes to deliver";
		if (selected is not null) conditions += $" · agreement #{selected.Id.ToString(actor)}";
		if (agency)
		{
			conditions += $" · {terms.Funding.DescribeEnum()} purchase up to " +
			              shop.Currency.Describe(terms.SpendingLimit, CurrencyDescriptionPatternType.ShortDecimal) +
			              $", fee up to {shop.Currency.Describe(terms.MaximumFee, CurrencyDescriptionPatternType.ShortDecimal)} ({shop.Currency.Name})";
		}

		if (terms.Freshness is not null) conditions += $" · {PerishableStock.Describe(terms.Freshness, actor)}";
		conditions += terms.Partial ? " · partial delivery permitted" : " · full lot";
		return new MarketWorkListing(line, shop.Currency, reference, shop.Name, terms.Quantity, terms.ByWeight,
			agency ? null : price, !agency, false, agency ? $"commission accept {reference}" : $"orders claim {reference}",
			conditions, terms.Freshness, terms.Destination, agency, agency ? terms : null,
			PurchaseLimit: agency ? terms.SpendingLimit : null, PurchaseTotal: agency ? terms.TotalLimit : null,
			ReceivingLine: receiving, Partial: terms.Partial);
	}
}
