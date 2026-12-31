#nullable enable

using MudSharp.Character;
using MudSharp.Economy.Commerce;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Lending;
using MudSharp.Economy.Shops;
using MudSharp.Framework.Units;
using MudSharp.GameItems;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.Economy.Appraisal;

/// <summary>Read-only, viewer-specific discovery. The caller owns the appraisal checks and publication rules.</summary>
internal static class MarketTradeDiscovery
{
	private const int PageSize = 20;
	private const int MaximumMarkets = 50;
	private const int MaximumListings = 1000;
	private const int MaximumScanned = 10000;
	private const int MaximumComparisons = 5000;
	private const int MaximumQuotes = 15000;
	private const int MaximumResults = 500;

	private sealed record Stock(IMarket Market, IPermanentShop Shop, IMerchandise Line, IReadOnlyList<IGameItem> Items, double Available);
	private sealed record Buyer(IMarket Market, IPermanentShop Shop, IMerchandise Line, long? Capacity);
	private sealed record Work(IMarket Market, MarketWorkListing Listing);
	private sealed record Row(string Text, decimal? Margin = null, long Currency = 0, bool Conditional = false, bool Commission = false);
	private sealed record Search(double? Amount, bool ByWeight, string Name, IGameItem? Held);

	internal static void Execute(ICharacter actor, string verb, StringStack arguments, IReadOnlyList<IMarket> markets,
		Func<IMarket, bool> canQuote, Func<IMarket, bool> canCompare, Func<IMarket, string> age,
		Func<MarketPublicationIndex> publication)
	{
		try
		{
			ExecuteCore(actor, verb, arguments, markets, canQuote, canCompare, age, publication);
		}
		catch (CommercialRefusal)
		{
			actor.OutputHandler.Send("The commercial information is unavailable. Ask staff to check the market's records.");
		}
		catch (Exception error) when (LoanService.IsDatabaseFailure(error))
		{
			actor.OutputHandler.Send("The commercial information could not be checked right now.");
		}
	}

	private static void ExecuteCore(ICharacter actor, string verb, StringStack arguments, IReadOnlyList<IMarket> markets,
		Func<IMarket, bool> canQuote, Func<IMarket, bool> canCompare, Func<IMarket, string> age,
		Func<MarketPublicationIndex> publication)
	{
		var words = new List<string>();
		while (!arguments.IsFinished) words.Add(arguments.PopSpeech());
		var page = 1;
		if (words.Count >= 2 && words[^2].Equals("page", StringComparison.OrdinalIgnoreCase) &&
		    int.TryParse(words[^1], out var parsedPage) && parsedPage > 0)
		{
			page = parsedPage;
			words.RemoveRange(words.Count - 2, 2);
		}
		var commandWords = words.ToArray();
		if (verb is not ("work" or "ware" or "routes") || words.Count < (verb == "routes" ? 2 : 1))
		{
			actor.OutputHandler.Send("Use appraise market work <market|all>, ware <market|all> [quantity] <ware>, or routes <market> <market> [quantity] [ware]. Add page <number> for more results.");
			return;
		}

		var all = verb != "routes" && words[0].Equals("all", StringComparison.OrdinalIgnoreCase);
		var selected = new List<IMarket>();
		if (all)
			selected.AddRange(markets.DistinctBy(x => x.Id).OrderBy(x => x.Id));
		else
		{
			if (!MarketKnowledge.TryResolve(markets, words[0], out var first, out var error))
			{
				actor.OutputHandler.Send(error);
				return;
			}
			selected.Add(first);
		}
		words.RemoveAt(0);
		if (verb == "routes")
		{
			if (!MarketKnowledge.TryResolve(markets, words[0], out var second, out var error))
			{
				actor.OutputHandler.Send(error);
				return;
			}

			if (second.Id == selected[0].Id)
			{
				actor.OutputHandler.Send("Specify two different known markets. Use quotes for names containing spaces.");
				return;
			}
			selected.Add(second);
			words.RemoveAt(0);
		}
		if (verb == "work" && words.Count > 0)
		{
			actor.OutputHandler.Send("Use appraise market work <market|all> [page <number>].");
			return;
		}
		var search = ParseSearch(actor, words, verb == "ware");
		if (search is null) return;
		var truncated = selected.Count > MaximumMarkets;
		selected = selected.Take(MaximumMarkets).Where(canQuote).ToList();
		if (selected.Count == 0 || verb == "routes" && (selected.Count != 2 || !selected.All(canCompare)))
		{
			actor.OutputHandler.Send("Your market knowledge is too limited to assess that request. Scout the market, read a better report or try again in a game hour.");
			return;
		}

		var catalogue = ReadListings(actor, verb, selected, search, publication());
		truncated |= catalogue.Truncated;
		var rows = verb == "routes"
			? CompareRoutes(actor, catalogue, search, ref truncated)
			: DescribeListings(actor, catalogue, search, verb == "ware");
		if (rows.Count > MaximumResults) { rows = rows.Take(MaximumResults).ToList(); truncated = true; }
		var output = new StringBuilder();
		foreach (var market in selected) output.AppendLine($"{market.Name.ColourName()} · {age(market)}");
		if (verb == "routes" && rows.Count > 0)
		{
			output.AppendLine("Example lots at current terms. Surplus is your break-even allowance for freight, labour, loss and risk.");
		}
		if (verb != "work" && rows.Count > 0)
		{
			output.AppendLine("Check personal terms, stock and expiry before travelling. Nothing is reserved.");
		}
		var offset = (long)(page - 1) * PageSize;
		if (rows.Count == 0) output.AppendLine("No matching public offers were found.");
		else if (offset >= rows.Count) output.AppendLine("There are no results on that page.");
		else
		{
			var pageRows = rows.Skip((int)offset).Take(PageSize);
			foreach (var row in pageRows) output.AppendLine(row.Text);
			if (offset + PageSize < rows.Count)
				output.AppendLine($"More results · appraise market {verb} {string.Join(" ", commandWords.Select(x => "\"" + x + "\""))} page {page + 1}");
		}
		if (truncated) output.AppendLine("Search limit reached. Narrow the market or ware to see other results.");
		actor.OutputHandler.Send(output.ToString().TrimEnd(), false);
	}

	private sealed record Catalogue(List<Stock> Stock, List<Buyer> Buyers, List<Work> Work, bool Truncated);

	private static Catalogue ReadListings(ICharacter actor, string verb, IReadOnlyList<IMarket> selected, Search search,
		MarketPublicationIndex sites)
	{
		var truncated = false;
		var listingCount = 0;
		var scanned = 0;
		var stock = new List<Stock>();
		var buyers = new List<Buyer>();
		var work = new List<Work>();
		var marketById = selected.ToDictionary(x => x.Id);
		var enquiry = new MarketEnquiry(actor);
		bool TakeListing()
		{
			if (++listingCount <= MaximumListings) return true;
			truncated = true;
			return false;
		}
		bool Scan()
		{
			if (++scanned <= MaximumScanned) return true;
			truncated = true;
			return false;
		}

		foreach (var shop in sites.Shops(marketById))
		{
			if (!Scan()) break;
			if (shop.MarketForPricingPurposes is not { } pricingMarket ||
			    !marketById.TryGetValue(pricingMarket.Id, out var market) ||
			    !shop.IsTrading) continue;
			if (verb != "work")
			{
				foreach (var line in shop.Merchandises.OrderBy(x => x.Id))
				{
					if (!Scan()) break;
					var matchesSearch = MatchesSearch(line, search);
					if (!matchesSearch && verb != "routes" || shop.CanShopProg?.ExecuteBool(actor, line.Item?.Id ?? 0L,
						    line.Item?.Tags.Select(x => x.Name)) == false) continue;
					if (line.WillBuy && (search.ByWeight == (line.MerchandiseType == MerchandiseType.Commodity) || search.Amount is null) &&
					    (search.Held is null || Math.Min(search.Held.Condition, search.Held.DamageCondition) >= line.MinimumConditionToBuy &&
					     MeetsFreshness(line.FreshnessPolicy?.Receipt, search.Held)))
					{
						if (!TakeListing()) break;
						var capacity = Shop.RemainingPurchaseCapacity(shop, line);
						if (capacity is null or > 0)
							buyers.Add(new Buyer(market, shop, line, capacity));
					}
					if (!matchesSearch || !line.WillSell || search.Amount.HasValue &&
					    search.ByWeight != (line.MerchandiseType == MerchandiseType.Commodity)) continue;
					var items = new List<IGameItem>();
					var available = 0.0;
					foreach (var item in shop.ForPurchase(line, preview: true))
					{
						if (!Scan()) break;
						if (!Shop.CanReleaseStock(item) || !line.IsMerchandiseFor(item, true)) continue;
						if (line.MerchandiseType == MerchandiseType.Commodity &&
						    (item.GetItemType<ICommodity>() is not { } commodity || !line.IsMerchandiseForCommodity(commodity))) continue;
						if (!TakeListing()) break;
						var amount = item.GetItemType<ICommodity>()?.Weight ?? item.Quantity;
						if (amount <= 0 || !double.IsFinite(amount)) continue;
						items.Add(item);
						available += amount;
					}
					if (items.Count > 0 && double.IsFinite(available)) stock.Add(new Stock(market, shop, line, items, available));
				}
			}
			if (scanned > MaximumScanned || listingCount > MaximumListings) break;
			foreach (var offer in CommercialBoard.MarketShopOffers(actor, shop, Scan, enquiry))
			{
				if (!TakeListing()) break;
				if (verb == "routes" || MatchesOffer(offer, search)) work.Add(new Work(market, offer));
			}
			if (scanned > MaximumScanned || listingCount > MaximumListings) break;
		}
		if (scanned <= MaximumScanned && listingCount <= MaximumListings && CommercialBoard.Enabled(actor.Gameworld))
		{
			var board = CommercialBoard.For(actor.Gameworld);
			var roomMarkets = new Dictionary<long, IMarket?>();
			IMarket? ResolveRoom(long room)
			{
				if (roomMarkets.TryGetValue(room, out var cached)) return cached;
				var matches = selected.Where(x => sites.Room(x, room)).Take(2).ToArray();
				return roomMarkets[room] = matches.Length == 1 ? matches[0] : null;
			}
			foreach (var offer in board.MarketPublicOffers(actor, room => ResolveRoom(room) is not null, Scan, enquiry))
			{
				if (!TakeListing()) break;
				if (ResolveRoom(offer.DestinationRoomId) is not { } market) continue;
				if (verb == "routes" || MatchesOffer(offer, search)) work.Add(new Work(market, offer));
			}
		}

		return new Catalogue(stock, buyers, work, truncated);
	}

	private static List<Row> DescribeListings(ICharacter actor, Catalogue catalogue, Search search, bool includeShops)
	{
		var rows = new List<Row>();
		if (includeShops)
		{
			foreach (var source in catalogue.Stock)
			{
				var amount = RequestedAmount(search, source.Line);
				if (!CanSupplyAmount(source, amount)) continue;
				if (Quote(actor, source.Shop, source.Line, amount, ShopDealApplicability.Sell, source.Items) is not { } price) continue;
				rows.Add(new Row($"Buy {source.Market.Name} · {source.Shop.Name} · {Description(source.Line)} · " +
					$"{Quantity(actor, amount, source.Line.MerchandiseType == MerchandiseType.Commodity)} for {Money(source.Shop.Currency, price)} " +
					$"including any tax · {MarketFactor(actor, source.Market, source.Line)}" +
					$"{PerishableNotice(source, amount)}{CashNotice(source.Shop.Currency, price, source.Shop)}"));
			}
			foreach (var buyer in catalogue.Buyers)
			{
				var amount = RequestedAmount(search, buyer.Line);
				var weighed = buyer.Line.MerchandiseType == MerchandiseType.Commodity;
				if (buyer.Capacity is { } cap && (weighed ? search.Held?.Quantity ?? 1 : amount) > cap) continue;
				var separate = !weighed && amount > 1 && !buyer.Line.Item.IsItemType<StackableGameItemComponentProto>();
				if (Quote(actor, buyer.Shop, buyer.Line, separate ? 1 : amount, ShopDealApplicability.Buy) is not { } price) continue;
				var cash = CashNotice(buyer.Shop.Currency, price);
				if (separate)
				{
					if (price > decimal.MaxValue / (decimal)amount) continue;
					price *= (decimal)amount;
				}
				var requirements = buyer.Line.FreshnessPolicy?.Receipt is { } rule
					? $" · {PerishableStock.Describe(rule, actor)}" : "";
				if (buyer.Capacity is { } remaining)
					requirements += $" · room for {remaining.ToString("N0", actor)} {(weighed ? "piles" : "units")}";
				rows.Add(new Row($"Sell {buyer.Market.Name} · {buyer.Shop.Name} · {Description(buyer.Line)} · " +
					$"{Quantity(actor, amount, weighed)} for {Money(buyer.Shop.Currency, price)} · " +
					$"{MarketFactor(actor, buyer.Market, buyer.Line)} · minimum condition {buyer.Line.MinimumConditionToBuy.ToString("P0", actor)}" +
					$"{requirements} · {(separate ? "individual sales" : "one lot")}, subject to inspection and funds{cash}", Conditional: true));
			}
		}
		foreach (var entry in catalogue.Work)
		{
			var offer = entry.Listing;
			if (search.Amount is { } requested && (search.ByWeight != offer.ByWeight ||
			    !FitsOrder(offer, requested))) continue;
			if (search.Held is { } held && (!offer.Independent || !CanDeliver(offer, held, false) ||
			    !FitsOrder(offer, held.GetItemType<ICommodity>()?.Weight ?? held.Quantity))) continue;
			rows.Add(new Row($"{(offer.Standing ? "Agreement" : offer.Independent ? "Supply" : "Purchasing commission")} " +
				$"{entry.Market.Name} · {offer.Reference} · {offer.Buyer} · {Quantity(actor, offer.Quantity, offer.ByWeight)} {Description(offer.Goods)} · " +
				$"{(offer.Payment is { } pay ? Money(offer.Currency, pay) + " for the full lot · " : "")}{offer.Conditions} · " +
				offer.FollowUp.ColourCommand()));
		}
		return rows;
	}

	private static List<Row> CompareRoutes(ICharacter actor, Catalogue catalogue, Search search, ref bool truncated)
	{
		var rows = new List<Row>();
		var comparisons = 0;
		var quotes = 0;
		var buyersByGoods = catalogue.Buyers.ToLookup(x => GoodsKey(x.Line));
		var supplyByGoods = catalogue.Work.Where(x => x.Listing.Independent && !x.Listing.Standing && x.Listing.Payment.HasValue)
			.ToLookup(x => GoodsKey(x.Listing.Goods));
		var commissionsBySupplier = catalogue.Work.Where(x => x.Listing.Purchasing && !x.Listing.Standing)
			.ToLookup(x => (x.Listing.Goods.Shop.Id, x.Listing.Goods.Id));
		foreach (var source in catalogue.Stock)
		{
			var key = GoodsKey(source.Line);
			foreach (var buyer in buyersByGoods[key].Where(x => x.Market.Id != source.Market.Id))
			{
				if (++comparisons > MaximumComparisons || rows.Count >= MaximumResults) { truncated = true; break; }
				// Native buying limits count commodity piles, independently of the pricing weight.
				var weighed = source.Line.MerchandiseType == MerchandiseType.Commodity;
				var amounts = Amounts(search, source, buyer.Line, weighed ? null : buyer.Capacity, out var limited);
				truncated |= limited;
				foreach (var amount in amounts)
				{
					if (!CanSupplyAmount(source, amount)) continue;
					var lot = LotItems(source, amount);
					if (lot.Count == 0 || lot.Any(item => !MatchesItem(buyer.Line, item) ||
					    Math.Min(item.Condition, item.DamageCondition) < buyer.Line.MinimumConditionToBuy ||
						    !MeetsFreshness(buyer.Line.FreshnessPolicy?.Receipt, item))) continue;
					var transactions = SaleLots(lot, amount, weighed);
					if (transactions.Count == 0 || weighed && buyer.Capacity is { } piles && transactions.Count > piles) continue;
					if (quotes + 1 + transactions.Count > MaximumQuotes || rows.Count >= MaximumResults) { truncated = true; break; }
					quotes += 1 + transactions.Count;
					var cost = Quote(actor, source.Shop, source.Line, amount, ShopDealApplicability.Sell, lot);
					decimal? pay = 0M;
					foreach (var sale in transactions)
					{
						pay += Quote(actor, buyer.Shop, buyer.Line, sale, ShopDealApplicability.Buy);
						if (pay is null) break;
					}

					if (cost is null || pay is null) continue;
					AddRoute(rows, actor, source, buyer.Market, buyer.Shop.Name, amount, cost.Value, pay.Value,
						buyer.Shop.Currency, true, "Advertised buyback, subject to inspection and funds" +
							(transactions.Count > 1 ? $" · {transactions.Count.ToString("N0", actor)} separate sales" : ""),
						search.Name.Length > 0);
				}
			}
			if (comparisons > MaximumComparisons || quotes >= MaximumQuotes || rows.Count >= MaximumResults)
			{
				truncated = true;
				break;
			}
			foreach (var target in supplyByGoods[key].Where(x => x.Market.Id != source.Market.Id))
			{
				if (++comparisons > MaximumComparisons || rows.Count >= MaximumResults) { truncated = true; break; }
				var offer = target.Listing;
				if (offer.ByWeight != (source.Line.MerchandiseType == MerchandiseType.Commodity) ||
				    search.Amount is { } requested && (search.ByWeight != offer.ByWeight || Math.Abs(requested - offer.Quantity) > 0.0000001) ||
				    !CanSupplyAmount(source, offer.Quantity)) continue;
				var lot = LotItems(source, offer.Quantity);
				if (lot.Count == 0 || offer.SingleItem && SaleLots(lot, offer.Quantity, offer.ByWeight).Count != 1 ||
				    lot.Any(item => !CanDeliver(offer, item, true))) continue;
				if (++quotes > MaximumQuotes) { truncated = true; break; }
				var cost = Quote(actor, source.Shop, source.Line, offer.Quantity, ShopDealApplicability.Sell, lot);
				if (cost is null) continue;
				AddRoute(rows, actor, source, target.Market, offer.Buyer, offer.Quantity, cost.Value, offer.Payment!.Value,
					offer.Currency, offer.RequiresAuthority, $"{offer.Conditions} · {offer.FollowUp}", search.Name.Length > 0);
			}
			foreach (var target in commissionsBySupplier[(source.Shop.Id, source.Line.Id)]
			         .Where(x => x.Market.Id != source.Market.Id))
			{
				if (++comparisons > MaximumComparisons || rows.Count >= MaximumResults) { truncated = true; break; }
				var offer = target.Listing;
				if (source.Shop.Id != offer.Goods.Shop.Id || source.Line.Id != offer.Goods.Id ||
				    source.Shop.Currency.Id != offer.Currency.Id ||
				    search.Amount is { } requested && (search.ByWeight != offer.ByWeight || Math.Abs(requested - offer.Quantity) > 0.0000001) ||
				    !CanSupplyAmount(source, offer.Quantity)) continue;
				var lot = LotItems(source, offer.Quantity);
				if (lot.Count == 0 || lot.Any(item => !CanDeliver(offer, item, true))) continue;
				if (++quotes > MaximumQuotes) { truncated = true; break; }
				if (Quote(actor, source.Shop, source.Line, offer.Quantity, ShopDealApplicability.Sell, lot) is not { } cost ||
				    offer.PurchaseLimit is not { } limit || cost > limit ||
				    offer.PurchaseTotal is not { } total || cost > total) continue;
				var fee = offer.PurchaseTerms is { } terms
					? terms.Earned(cost, offer.Quantity, offer.ByWeight ? (decimal)actor.Gameworld.UnitManager.BaseWeightToKilograms : 1M)
					: Math.Min(offer.StandardFee ?? 0M, total - cost);
				if (fee <= 0M) continue;
				rows.Add(new Row($"Commission · {source.Market.Name} {Arrow(actor)} {target.Market.Name} · {offer.Reference} · " +
					$"{Quantity(actor, offer.Quantity, offer.ByWeight)} {Description(source.Line)} · {source.Shop.Name} to {offer.Buyer} · " +
					$"purchase {Money(offer.Currency, cost)}, estimated fee {Money(offer.Currency, fee)} · " +
					$"{offer.Conditions}{PerishableNotice(source, offer.Quantity)} · {offer.FollowUp}", fee, offer.Currency.Id, true, true));
			}
			if (comparisons > MaximumComparisons || quotes >= MaximumQuotes || rows.Count >= MaximumResults) { truncated = true; break; }
		}
		return rows.OrderBy(x => x.Commission).ThenBy(x => x.Conditional).ThenBy(x => x.Currency)
			.ThenByDescending(x => x.Margin).ThenBy(x => x.Text, StringComparer.Ordinal).ToList();
	}

	private static Search? ParseSearch(ICharacter actor, List<string> words, bool required)
	{
		double? amount = null;
		var weighed = false;
		if (words.Count > 0 && double.TryParse(words[0], System.Globalization.NumberStyles.Float, actor, out var count))
		{
			if (!double.IsFinite(count) || count <= 0 || count > int.MaxValue || count != Math.Truncate(count))
			{
				actor.OutputHandler.Send("Use a positive whole count or a weight with units.");
				return null;
			}
			amount = count;
			words.RemoveAt(0);
		}
		else if (words.Count > 0 && actor.Gameworld.UnitManager.TryGetBaseUnits(words[0], UnitType.Mass, actor, out var weight))
		{
			if (!double.IsFinite(weight) || weight <= 0 || weight > int.MaxValue)
			{
				actor.OutputHandler.Send("Use a positive weight within the supported range.");
				return null;
			}
			amount = weight;
			weighed = true;
			words.RemoveAt(0);
		}
		var held = words.Count > 0 && words[0].Equals("item", StringComparison.OrdinalIgnoreCase);
		if (held) words.RemoveAt(0);
		var name = string.Join(" ", words);
		if ((required || held) && name.Length == 0)
		{
			actor.OutputHandler.Send("Specify the ware or held item to assess.");
			return null;
		}
		var item = held ? actor.TargetHeldItem(name) : null;
		if (held && amount is not null)
		{
			actor.OutputHandler.Send("Use item <sample> for the whole held lot, or give a quantity and ware name.");
			return null;
		}
		if (held && item is null)
		{
			actor.OutputHandler.Send("You are not holding an item matching that description.");
			return null;
		}
		return new Search(amount, weighed, name, item);
	}

	private static bool MatchesItem(IMerchandise line, IGameItem item) =>
		(line.MerchandiseType == MerchandiseType.Commodity) == (item.GetItemType<ICommodity>() is not null) &&
		line.IsMerchandiseFor(item, true) &&
		(item.GetItemType<ICommodity>() is not { } commodity || line.IsMerchandiseForCommodity(commodity));

	private static bool MatchesOffer(MarketWorkListing offer, Search search) =>
		MatchesSearch(offer.Goods, search) && (search.Held is not { } item || MatchesRequirements(offer, item));

	internal static bool MatchesRequirements(MarketWorkListing offer, IGameItem item) =>
		MatchesItem(offer.Goods, item) && (offer.ReceivingLine is null || MatchesItem(offer.ReceivingLine, item));

	private static bool CanDeliver(MarketWorkListing offer, IGameItem item, bool retailSource) =>
		MatchesRequirements(offer, item) && PublicSupply.Whole(item) &&
		CommercialBoard.Clean(item, retailSource) && !CommercialBoard.Encumbered(item) &&
		MeetsFreshness(offer.Freshness, item);

	private static bool MeetsFreshness(FreshnessRequirement? requirement, IGameItem item) =>
		requirement is null || item.IsWholeForTrade() && requirement.Accepts(item.PreviewFreshness(DateTime.UtcNow));

	private static bool FitsOrder(MarketWorkListing offer, double amount) =>
		Math.Abs(amount - offer.Quantity) < 0.0000001 || offer.Partial && amount > 0 && amount < offer.Quantity;

	private static string MarketFactor(ICharacter actor, IMarket market, IMerchandise line) =>
		$"market ×{market.PriceMultiplierForMerchandise(line).ToString("N3", actor)}" +
		(line.IgnoreMarketPricing ? " (exempt)" : "");

	private static string Arrow(ICharacter actor) => actor.Account.UseUnicode ? "→" : "->";

	// SELL settles one held stack at a time. A source's bulk purchase may require several sales.
	internal static IReadOnlyList<double> SaleLots(IReadOnlyList<IGameItem> stock, double amount, bool weighed)
	{
		var lots = new List<double>();
		IGameItem? current = null;
		var remaining = amount;
		foreach (var item in stock)
		{
			if (remaining <= 0) break;
			var available = weighed ? item.GetItemType<ICommodity>()?.Weight ?? 0.0 : item.Quantity;
			if (available <= 0 || !double.IsFinite(available)) return [];
			var part = Math.Min(remaining, available);
			if (current is not null && current.CanMerge(item))
			{
				lots[^1] += part;
			}
			else
			{
				lots.Add(part);
				current = item;
			}

			remaining -= part;
		}

		return remaining > Math.Max(0.000000001, amount * 0.000000000001) ? [] : lots;
	}

	// A coarse index only. Full merchandise matching still checks skins, tags and characteristics.
	private static (bool Commodity, long Id) GoodsKey(IMerchandise line) =>
		line.MerchandiseType == MerchandiseType.Commodity
			? (true, line.CommodityMaterial?.Id ?? 0)
			: (false, line.Item?.Id ?? 0);

	private static IReadOnlyList<IGameItem> LotItems(Stock source, double amount)
	{
		var result = new List<IGameItem>();
		var remaining = amount;
		foreach (var item in source.Items)
		{
			if (remaining <= 0) break;
			result.Add(item);
			remaining -= item.GetItemType<ICommodity>()?.Weight ?? item.Quantity;
		}
		return remaining > Math.Max(0.000000001, amount * 0.000000000001) ? [] : result;
	}

	private static bool MatchesSearch(IMerchandise line, Search search)
	{
		if (search.Held is { } item) return MatchesItem(line, item);
		if (search.Name.Length == 0) return true;
		var words = search.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		var description = Description(line);
		return words.All(word => description.Contains(word, StringComparison.OrdinalIgnoreCase));
	}

	private static double Unit(IMerchandise line) =>
		line.CommodityPricingWeight > 0 && double.IsFinite(line.CommodityPricingWeight) ? line.CommodityPricingWeight : 1;

	private static double RequestedAmount(Search search, IMerchandise line) =>
		search.Amount ?? (search.Held is { } item ? item.GetItemType<ICommodity>()?.Weight ?? item.Quantity :
			line.MerchandiseType == MerchandiseType.Commodity ? Unit(line) : 1);

	private static bool CanSupplyAmount(Stock source, double amount) =>
		amount > 0 && amount <= source.Available &&
		(source.Line.MerchandiseType == MerchandiseType.Commodity || amount == Math.Truncate(amount));

	private static IReadOnlyList<double> Amounts(Search search, Stock source, IMerchandise buyer,
		double? capacity, out bool truncated)
	{
		truncated = false;
		var weighed = source.Line.MerchandiseType == MerchandiseType.Commodity;
		if (search.Amount is { } requested)
			return search.ByWeight == weighed && CanSupplyAmount(source, requested) &&
			       (capacity is null || requested <= capacity) ? [requested] : [];
		IEnumerable<int> Thresholds(IMerchandise line) => line.Shop.Deals
			.Where(x => x.DealType == ShopDealType.Volume && x.AppliesToMerchandise(line))
			.Select(x => x.MinimumQuantity);
		return MarketTradeMath.CandidateAmounts(weighed, source.Available, capacity, Unit(source.Line), Unit(buyer),
			Thresholds(source.Line), Thresholds(buyer), out truncated);
	}

	private static decimal? Quote(ICharacter actor, IPermanentShop shop, IMerchandise line, double amount,
		ShopDealApplicability direction, IReadOnlyList<IGameItem>? stock = null)
	{
		if (shop is not Shop concrete || !double.IsFinite(amount) || amount <= 0) return null;
		try
		{
			var quote = concrete.PreviewMarketLot(actor, line, amount, direction, stock);
			return quote.UnavailableReason is null && quote.TotalPrice > 0 ? quote.TotalPrice : null;
		}
		catch (ArgumentOutOfRangeException) { return null; }
		catch (OverflowException) { return null; }
	}

	private static string Quantity(ICharacter actor, double amount, bool byWeight) =>
		byWeight ? actor.Gameworld.UnitManager.DescribeExact(amount, UnitType.Mass, actor) :
		amount.ToString("N0", actor) + " x";

	private static string Money(ICurrency currency, decimal amount) =>
		$"{currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} ({currency.Name})";

	private static bool ExactCash(ICurrency currency, decimal amount)
	{
		try
		{
			currency.FindCoinsForAmount(amount, out var exact);
			return exact;
		}
		catch (ArithmeticException)
		{
			return false;
		}
	}

	private static string CashNotice(ICurrency currency, decimal price, IPermanentShop? seller = null)
	{
		if (!ExactCash(currency, price)) return " · check payment locally, exact change unavailable";
		return seller is { IsReadyToDoBusiness: false } ? " · cash checkout unavailable, check payment locally" : "";
	}

	private static string Description(IMerchandise line)
	{
		if (line.MerchandiseType != MerchandiseType.Commodity) return line.ListDescription;
		var details = new List<string>();
		if (line.CommodityMaterial?.MaterialDescription is { Length: > 0 } material &&
		    !line.ListDescription.Contains(material, StringComparison.OrdinalIgnoreCase)) details.Add(material);
		if (line.CommodityTag is { } tag && !line.ListDescription.Contains(tag.Name, StringComparison.OrdinalIgnoreCase))
			details.Add(tag.Name);
		details.AddRange(line.CommodityCharacteristicRequirements
			.OrderBy(x => x.Key.Id)
			.Select(x => x.Value.GetValue));
		return details.Count == 0 ? line.ListDescription : $"{line.ListDescription} ({details.ListToCommaSeparatedValues()})";
	}

	private static string PerishableNotice(Stock source, double amount)
	{
		var now = DateTime.UtcNow;
		var perishable = false;
		foreach (var item in LotItems(source, amount))
		{
			if (item.PreviewFreshness(now) is not { } fresh) continue;
			perishable = true;
			if (fresh.State == FoodFreshness.Spoiled) return " · includes spoiled stock";
			if (fresh.State == FoodFreshness.Stale) return " · includes stale stock, check shelf life";
		}
		return perishable ? " · perishable, check shelf life before departure" : "";
	}

	private static void AddRoute(List<Row> rows, ICharacter actor, Stock source, IMarket destination,
		string buyer, double amount, decimal cost, decimal payment, ICurrency currency, bool conditional, string terms,
		bool includeLoss)
	{
		var margin = MarketTradeMath.Margin(source.Shop.Currency.Id, currency.Id, cost, payment);
		if (margin is <= 0 && !includeLoss) return;
		var cash = CashNotice(source.Shop.Currency, cost, source.Shop);
		if (cash.Length == 0) cash = CashNotice(currency, payment);
		var comparison = margin switch
		{
			null => "different tenders · margin unknown",
			0 => "break-even before expenses",
			< 0 => $"loss {Money(currency, -margin.Value)} before expenses",
			_ => $"surplus {Money(currency, margin.Value)}" +
			     (cost > 0 ? $" ({(margin.Value / cost).ToString("P1", actor)})" : "")
		};
		var text = $"{source.Market.Name} {Arrow(actor)} {destination.Name} · {Quantity(actor, amount, source.Line.MerchandiseType == MerchandiseType.Commodity)} " +
			$"{Description(source.Line)} · {source.Shop.Name} to {buyer} · " +
			$"spend {Money(source.Shop.Currency, cost)}, receive {Money(currency, payment)} · {comparison} · {terms}" +
			PerishableNotice(source, amount) + cash;
		rows.Add(new Row(text, margin, currency.Id, conditional || cash.Length > 0 || margin is null));
	}
}
