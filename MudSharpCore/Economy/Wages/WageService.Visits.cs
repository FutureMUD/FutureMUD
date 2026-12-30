#nullable enable
using MudSharp.Economy.Civil;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Shoppers;
using MudSharp.Economy.Shops;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Wages;

internal static partial class WageService
{
	private sealed record Cursor(long CharacterId, string Slot);
	private sealed record Buyer(ICharacter Actor, WageAccount After, int Wait);

	internal static WageShopper[] Shoppers(IFuturemud world, WageGroup group) =>
		world.Shoppers.OfType<WageShopper>().Where(x => x.WageGroupId == group.Id).OrderBy(x => x.Id).ToArray();

	internal static bool ValidPair(IFuturemud world, WageGroup group, WageShopper buyer) =>
		buyer.Matches(group) && (buyer.PopulationShopperId == 0 || !world.Shoppers.OfType<IWageShopper>()
			.Any(x => x.Id != buyer.Id && x.WageGroupId > 0 && x.PopulationShopperId == buyer.PopulationShopperId));

	private static void Commission(IFuturemud world, WageGroup group, MudDateTime now)
	{
		var buyers = Shoppers(world, group);
		if (CheckChoices(world, group) != null) return;
		Atomic(world, group.ZoneId, $"arm:{group.Id}", () =>
		{
			foreach (var buyer in buyers) buyer.Arm(group, true);
			Save(world, group with { Commissioned = true });
			Receipt(world, group.ZoneId, Guid.NewGuid().ToString("N"),
				new WageReceipt(group.Id, 0, Stamp(now), "Schedules started", group.Id, 0, Detail:
					string.Join(", ", buyers.Select(b => $"#{b.Id} after #{b.PopulationShopperId}"))));
			return true;
		});
	}

	private static Buyer? Choose(IFuturemud world, WageGroup group, MudDateTime now, WageShopper buyer,
		WageShoppingChoice choice, Shop shop, WageQuote quote, long last, HashSet<long> busy, out string reason)
	{
		var line = buyer.RetailLine(choice);
		var unit = Unit(shop.Currency);
		// Use the same property links as the clan balance sheet. Include the
		// leaseholder as well as every owner with a share in the premises.
		var interests = new HashSet<(string Type, long Id)>();
		foreach (var property in world.Properties.Where(p => p.EconomicZone == shop.EconomicZone &&
			         p.PropertyLocations.Any(room => room.Shop == shop)))
		{
			foreach (var owner in property.PropertyOwners.Where(x => x.ShareOfOwnership > 0))
				interests.Add((owner.OwnerFrameworkItemType, owner.OwnerId));
			if (property.Lease?.Leaseholder is { } tenant)
				interests.Add((tenant.FrameworkItemType, tenant.Id));
		}
		bool HasInterest(IFrameworkItem owner) => interests.Contains((owner.FrameworkItemType, owner.Id)) ||
			shop.BankAccount?.IsAccountOwner(owner) == true;
		var options = new List<Buyer>();
		var dailyLimit = false;
		var personalLimit = false;
		var insufficientFunds = false;
		foreach (var id in group.Sources.Where(x => !x.Retired).Select(x => x.CharacterId).Distinct())
		{
			if (busy.Contains(id) || world.NPCs.Get(id) is not { } actor || !Autonomous(actor) ||
			    shop.IsManager(actor) || shop.IsProprietor(actor) || HasInterest(actor))
				continue;
			var employers = group.Sources.Where(x => x.CharacterId == id).Select(x => x.ClanId).Distinct();
			var desks = group.Desks.Where(x => employers.Contains(x.ClanId)).ToList();
			if (desks.Any(x => x.ExcludedShops.Contains(shop.Id) ||
			    world.Clans.Get(x.ClanId) is not { } clan || HasInterest(clan))) continue;

			var account = CurrentAccount(world, group, id, now);
			if (account.Frozen) continue;
			if (account.LastPurchase.Length > 0 && Date(world, account.LastPurchase).Date >= now.Date)
			{
				dailyLimit = true;
				continue;
			}
			var wait = account.LastByLine.TryGetValue(line.MerchandiseId, out var previous)
				? now.Date.SignedDaysDifference(Date(world, previous).Date) : int.MaxValue;
			if (wait < choice.PersonalDays)
			{
				personalLimit = true;
				continue;
			}
			var overdue = desks.Any(x => Book(world, group, x.ClanId).Claims.Any(c =>
				c.CharacterId == id && Date(world, c.CollectAfter) <= now));
			var allowance = WagePolicy.Floor(group.Rate(id) * group.LocalPercent / 100M, unit);
			var after = WagePolicy.Buy(account, VirtualCashLedger.Balance(account, shop.Currency),
				quote.Price, allowance, overdue, line.Essential, line == buyer.Line && quote.Price <= buyer.Limit && wait >= buyer.Gap);
			if (after != null) options.Add(new Buyer(actor, after, wait));
			else insufficientFunds = true;
		}
		reason = insufficientFunds ? "No eligible household could cover this purchase."
			: personalLimit ? "Personal interval has not elapsed."
			: dailyLimit ? "Eligible buyers have already shopped today."
			: busy.Count > 0 ? "No eligible buyer after allowing for staples."
			: "No eligible household.";
		return options.OrderByDescending(x => x.Wait).ThenBy(x => x.Actor.Id <= last).ThenBy(x => x.Actor.Id).FirstOrDefault();
	}

	private static string VisitKey(WageShopper shopper) => $"visit:{shopper.Id}:{shopper.Slot}";

	private static bool VisitClosed(IFuturemud world, WageGroup group, WageShopper shopper, Cursor? cursor,
		MudDateTime scheduled) =>
		cursor != null && Date(world, cursor.Slot) >= scheduled ||
		CivilRegistry.For(world).Get<WageReceipt>(group.ZoneId, ReceiptKind, VisitKey(shopper)) != null;

	internal static IEnumerable<WageShopper> DueStaples(IFuturemud world, WageGroup group, MudDateTime now)
	{
		MudDateTime? Due(WageShopper shopper)
		{
			if (shopper.NextShop >= now && shopper.NextShop.Date.Equals(now.Date)) return shopper.NextShop;

			// The listener advances before checkout. An interrupted slot remains open for a same-day retry.
			if (shopper.Slot.Length == 0) return null;
			var scheduled = Date(world, shopper.Slot);
			if (scheduled > now || !scheduled.Date.Equals(now.Date)) return null;
			var cursor = CivilRegistry.For(world).Get<Cursor>(group.ZoneId, "WageCursor", Key(shopper.Id));
			return VisitClosed(world, group, shopper, cursor, scheduled) ? null : scheduled;
		}

		return Shoppers(world, group)
			.Where(x => x.Staple)
			.Select(x => (Shopper: x, Due: Due(x)))
			.Where(x => x.Due != null)
			.OrderBy(x => x.Due)
			.ThenBy(x => x.Shopper.Id)
			.Select(x => x.Shopper);
	}

	// Keep a willing purchaser free for each affordable staple still due today.
	// Nothing is taken off a shelf or reserved against another shopper or player.
	private static HashSet<long> PriorityBuyers(IFuturemud world, WageGroup group, MudDateTime now)
	{
		var busy = new HashSet<long>();
		foreach (var staple in DueStaples(world, group, now))
		{
			if (!ValidPair(world, group, staple) || staple.Line is not { Essential: true }) continue;
			var last = CivilRegistry.For(world).Get<Cursor>(group.ZoneId, "WageCursor", Key(staple.Id));
			var selected = FindPurchase(world, group, staple, now, last?.CharacterId ?? 0, busy, null);
			if (selected != null) busy.Add(selected.Customer.Actor.Id);
		}
		return busy;
	}

	internal static void SkipOutstanding(IFuturemud world, WageGroup group, WageShopper shopper, string reason)
	{
		if (shopper.Slot.Length == 0) return;
		var records = CivilRegistry.For(world);
		var key = VisitKey(shopper);
		var cursor = records.Get<Cursor>(group.ZoneId, "WageCursor", Key(shopper.Id));
		if (VisitClosed(world, group, shopper, cursor, Date(world, shopper.Slot))) return;
		Receipt(world, group.ZoneId, key, new WageReceipt(group.Id, 0, shopper.Slot,
			"Skipped", shopper.Id, 0, Line: shopper.Line?.MerchandiseId ?? 0, Detail: reason));
		records.Put(group.ZoneId, "WageCursor", Key(shopper.Id), new Cursor(cursor?.CharacterId ?? 0, shopper.Slot));
	}

	internal static string Visit(WageShopper shopper, IFuturemud world)
	{
		if (shopper.Slot.Length == 0 ||
		    Group(world, shopper.WageGroupId) is not { Commissioned: true, Status: WageStatus.Active } group)
			return "No open household visit.";
		var zone = Zone(world, group);
		var now = zone.FinancialPeriodReferenceCalendar.CurrentDateTime;
		var scheduled = Date(world, shopper.Slot);
		if (scheduled > now || !scheduled.Date.Equals(now.Date)) return "No pending visit this game day.";
		var records = CivilRegistry.For(world);
		var key = VisitKey(shopper);
		var cursor = records.Get<Cursor>(group.ZoneId, "WageCursor", Key(shopper.Id));
		if (VisitClosed(world, group, shopper, cursor, scheduled))
			return "This household visit was already closed.";

		return Atomic(world, group.ZoneId, $"visit:{shopper.Id}", () =>
		{
			var offers = new List<WageOffer>();
			string Finish(long owner, string detail, decimal amount = 0, decimal tax = 0, long sale = 0, long? purchased = null)
			{
				if (shopper.Choices.Count > 0)
					foreach (var offer in offers.Where(x => x.Result != "Selected"))
						detail += $" #{offer.Line} {offer.Result}";
				Receipt(world, group.ZoneId, key, new WageReceipt(group.Id, owner, shopper.Slot,
					owner > 0 ? "Purchase" : "Skipped", shopper.Id, amount, Tax: tax, Reference: sale,
					Line: purchased ?? shopper.Line?.MerchandiseId ?? 0, Detail: detail,
					Offers: shopper.Choices.Count == 0 ? null : offers.ToArray()));
				records.Put(group.ZoneId, "WageCursor", Key(shopper.Id),
					new Cursor(owner > 0 ? owner : cursor?.CharacterId ?? 0, shopper.Slot));
				return detail;
			}

			if (!ValidPair(world, group, shopper) || shopper.Line is not { } original)
				return Finish(0, "Check the shop, market and schedule.");
			if (!original.Essential && PopulationShoppingPolicy.DiscretionaryUnits(1, shopper.Stress, shopper.Roll) == 0)
				return Finish(0, "Stress left no discretionary allowance.");
			var order = FindPurchase(world, group, shopper, now, cursor?.CharacterId ?? 0,
				shopper.Staple ? [] : PriorityBuyers(world, group, now), offers);
			if (order == null) return Finish(0, shopper.Choices.Count == 0 && offers.Count == 1
				? offers[0].Result : "No approved choice was available.");
			var (choice, shop, quote, chosen) = order;
			var line = shopper.RetailLine(choice);
			var (actor, after, _) = chosen;
			if (!VirtualCashLedger.Debit(after, zone.Currency, quote.Price, null, shop, "WageShop",
				    "Household purchase", null, now, out var error, shopper, key))
				throw new InvalidOperationException(error);
			var sale = shop.SellToHousehold(line, choice.Limit, quote, actor, payIntoTill: shopper.Choices.Count > 0);
			if (sale <= 0) throw new InvalidOperationException("The shop has no sale record.");
			Save(world, after with
			{
				LastPurchase = Stamp(now),
				LastByLine = new Dictionary<long, string>(after.LastByLine) { [line.MerchandiseId] = Stamp(now) }
			});
			var description = line.Weight is { } weight ? $"{weight} base weight units" : "one item";
			return Finish(actor.Id, $"Household #{actor.Id} bought {description} of {quote.Line.Name} at {shop.Name} from stock #{quote.Item.Id}, sale #{sale}.",
				quote.Price, quote.Tax, sale, line.MerchandiseId);
		});
	}
}
