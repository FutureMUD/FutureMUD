#nullable enable
using MudSharp.Character.Name;
using MudSharp.Community;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Lending;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	private const string ReceiptKind = "MunicipalDeliveryReceipt";
	private const int BidSeconds = 600;

	private static bool Near(ICharacter actor, ICharacter? clerk) =>
		clerk is not null && actor.Location == clerk.Location && actor.RoomLayer == clerk.RoomLayer;

	private static bool SupplierConflict(IShop? shop, long id) =>
		shop?.EmployeeRecords.Any(x => x.EmployeeCharacterId == id) == true;

	private static bool CorrectSupply(IGameItem item, MunicipalOffer offer) =>
		item.Prototype.Id == offer.PrototypeId && item.Quantity == 1 && item.Condition >= 0.95 &&
		!item.Deleted && !item.Destroyed && item is GameItem &&
		item.Components.All(x => x is GameItemComponent component && component.CaptureCustodyRollback() is not null) &&
		!item.DeepItems.Any(x => x != item) &&
		!item.IsItemType<ICorpse>() && !CivilProtection.IsHeld(item) &&
		!EmploymentEquipmentRegister.ContainsRegistered(item) && !SpellOwnedItemValuePolicy.ContainsTemporaryValue(item);

	private static bool CanDeliver(ICharacter carrier, IGameItem? item, MunicipalOffer offer) =>
		item is not null && item.InInventoryOf == carrier.Body && carrier.Body.HeldItems.Contains(item) &&
		item.IsOwnedBy(carrier) && CorrectSupply(item, offer);

	private static MunicipalOrder OpenOrder(IFuturemud world, Municipality office, string category, MunicipalOffer offer,
		long author, string reason)
	{
		var key = $"{category}:{Guid.NewGuid():N}";
		var order = new MunicipalOrder(office.ZoneId, category, WorkPeriod(world, office), key, offer.Name, author,
			"Open", Until: Seconds(world, office) + BidSeconds, Explanation: reason);
		SaveOrder(world, order);
		Notice(world, office, $"{category.Proper()} order for {offer.Purpose} at up to " +
			$"{WorkMoney(world, office, offer.Maximum)}. Use municipal work claim {category} to deliver it.");
		return order;
	}

	private static void HandleOrder(ICharacter actor, Municipality office, string name, MunicipalLine job,
		string action, StringStack args)
	{
		var world = actor.Gameworld;
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		var now = Seconds(world, office);
		var site = AtPost(world, office, job.Destination);
		var inspector = AtPost(world, office, job.Inspector);
		var order = CurrentOrder(world, office, name);
		var current = order?.Period == WorkPeriod(world, office);
		var officer = Officer(actor, job.AppointmentId) && !CouncilOnLeave(world, office, id);
		if (action == "order")
		{
			var choice = args.PopForSwitch();
			var offer = job.Offers.FirstOrDefault(x => x.Name == choice);
			if (!officer || !Near(actor, inspector) || offer is null || !args.IsFinished)
			{
				actor.OutputHandler.Send("The responsible officer must specify one listed offer at the inspection desk.");
				return;
			}
			if (order is not null && (order.State is "Carried" or "Review" or "Claimed" ||
			                          current && (order.State == "Delivered" || order.Author == id)))
			{
				actor.OutputHandler.Send("This order is already signed, allocated, paid or awaiting reconciliation.");
				return;
			}
			if (SupplierConflict(world.Shops.Get(offer.ShopId), id))
			{
				actor.OutputHandler.Send("You cannot direct a purchase to your own business.");
				return;
			}
			if (FinanceBook(world, office) is not { } book ||
			    !CheckOrder(world, office, book, $"{name}:quote", id, offer.ShopId, offer.Maximum, out _, out _, out _))
			{
				actor.OutputHandler.Send("The purse cannot cover that order.");
				return;
			}
			OpenOrder(world, office, name, offer, id, "Signed by the responsible officer.");
			Credit(actor, office, name);
			actor.OutputHandler.Send("The clerk publishes the order. No money changes hands until receipt.");
			return;
		}

		if (order is null || !current || job.Offers.FirstOrDefault(x => x.Name == order.Choice) is not { } supply)
		{
			actor.OutputHandler.Send("There is no matching order for this month.");
			return;
		}
		if (action is "claim" or "award")
		{
			if (!Near(actor, inspector) || order.State is not ("Open" or "Waiting"))
			{
				actor.OutputHandler.Send("Ask at the staffed inspection desk for an unallocated order.");
				return;
			}
			var worker = actor;
			if (action == "award")
			{
				worker = actor.TargetActor(args.PopSpeech());
				if (!officer || worker is null || !worker.IsPlayerCharacter || worker.IsGuest || !worker.State.IsAble() ||
				    worker.RoomLayer != actor.RoomLayer || worker.Location != actor.Location)
				{
					actor.OutputHandler.Send("The responsible officer can name a present worker for this order.");
					return;
				}
			}
			var payee = CharacterInstanceIdentityComparer.IdentityId(worker);
			if (!args.IsFinished || payee == order.Author || Officer(worker, job.AppointmentId) ||
			    Officer(worker, office.Finance.WarrantAppointmentId) || payee == inspector!.Id ||
			    world.TryGetCharacter(order.Author, true) is { } author && author.IsPlayerCharacter &&
			    author.Account.Id == worker.Account.Id)
			{
				actor.OutputHandler.Send("An order requires a separate worker, author and verifier.");
				return;
			}
			var key = $"{name}:{Guid.NewGuid():N}";
			var error = "";
			var reserved = LoanService.GuardedTransaction(world, () =>
			{
				if (CurrentOrder(world, office, name) != order ||
				    !TryReserve(world, office, key, order.Author, payee, supply.Maximum, out error)) return false;
				SaveOrder(world, order with { State = "Claimed", Key = key, ReservedFor = payee, Until = now + BidSeconds,
					Explanation = "Reserved for ten running minutes." });
				return true;
			});
			if (!reserved)
			{
				actor.OutputHandler.Send(error.Length == 0 ? "The order has changed." : error);
				return;
			}
			if (worker != actor) actor.OutputHandler.Send("The clerk has named the worker in the register.");
			var destination = world.Rooms.Get(office.Stations[job.Destination]);
			worker.OutputHandler.Send($"Bring {supply.Purpose} to {destination?.Name.ColourName() ?? "the receiving counter"} within ten running minutes. " +
				$"Use municipal work deliver {name} <item> while holding it.");
			return;
		}
		if (order.State != "Claimed" || id != order.ReservedFor || order.Until <= now)
		{
			actor.OutputHandler.Send("You do not hold a current claim on this order.");
			return;
		}
		if (action == "release")
		{
			actor.OutputHandler.Send(ReopenOrder(world, office, order) ? "The clerk restores the order to the roll." :
				"The reservation needs reconciliation.");
			return;
		}
		if (action != "deliver" || args.IsFinished)
		{
			actor.OutputHandler.Send(WorkHelp);
			return;
		}
		var item = actor.TargetHeldItem(args.SafeRemainingArgument);
		if (!Near(actor, site) || !CanDeliver(actor, item, supply) || Officer(actor, job.AppointmentId))
		{
			actor.OutputHandler.Send("Bring one sound, unencumbered article of the ordered kind, in your hand and owned by you, to the receiving clerk.");
			return;
		}
		if (!ReceiveSupply(actor, site!, office, order, item!, supply, true, out var failure))
		{
			actor.OutputHandler.Send(failure);
			return;
		}
		Credit(actor, office, name + "-delivery");
		actor.OutputHandler.Send("The clerk inspects the goods and signs the receipt. Collect your pay with municipal finance claim.");
	}

	private static bool ReopenOrder(IFuturemud world, Municipality office, MunicipalOrder order) =>
		LoanService.GuardedTransaction(world, () =>
		{
			if (CurrentOrder(world, office, order.Category) != order || order.State != "Claimed" ||
			    !CancelReservation(world, office, order.Key, out _)) return false;
			SaveOrder(world, order with { Key = $"{order.Category}:{Guid.NewGuid():N}", State = "Open",
				ReservedFor = 0, Until = Seconds(world, office) + 60, Explanation = "Available again." });
			return true;
		});

	private static bool ReceiveSupply(ICharacter carrier, ICharacter clerk, Municipality office, MunicipalOrder order,
		IGameItem item, MunicipalOffer offer, bool worker, out string failure)
	{
		var world = carrier.Gameworld;
		var message = "That order has changed. The receiving clerk cannot sign it.";
		var accepted = LoanService.GuardedTransaction(world, () =>
		{
			var ledger = CivilRegistry.For(world);
			if (CurrentOrder(world, office, order.Category) != order || !Near(carrier, clerk) ||
			    !CanDeliver(carrier, item, offer) || clerk.Id == order.Author || clerk == carrier ||
			    ledger.Get<MunicipalOrder>(office.ZoneId, ReceiptKind, order.Key) is not null ||
			    world.Clans.Get(office.CivicClanId) is not { } owner) return false;
			if (worker && (order.ReservedFor != CharacterInstanceIdentityComparer.IdentityId(carrier) ||
			               order.Until <= Seconds(world, office) || !TrySettle(world, office, order.Key, clerk.Id, out message)))
				return false;
			if (!worker && (order.ItemId != item.Id || order.State != "Carried")) return false;
			CourtService.MoveToRoom(item, clerk.Location, carrier);
			((GameItem)item).SetLendingOwner(owner);
			var receipt = order with { State = "Delivered", ItemId = item.Id, Paid = worker ? offer.Maximum : order.Paid,
				Verifier = clerk.Id, Explanation = "Received and inspected." };
			ledger.Put(office.ZoneId, ReceiptKind, order.Key, receipt);
			SaveOrder(world, receipt);
			return true;
		}, _ => CivilRegistry.For(world).GetFresh<MunicipalOrder>(office.ZoneId, ReceiptKind, order.Key)?.ItemId == item.Id);
		failure = accepted ? "" : message;
		if (accepted)
			Notice(world, office, $"{order.Category.Proper()} receipt for {offer.Purpose}, " +
				$"{WorkMoney(world, office, worker ? offer.Maximum : order.Paid)}. Delivered to {clerk.Location.Name}.");
		return accepted;
	}

	private sealed class PurchaseWarrant(Municipality office, MunicipalOrder order, ICharacter runner,
		ICharacter verifier, IShop shop, decimal quote) : IShopCheckoutPayment
	{
		public ICurrency Currency => shop.Currency;
		public string PaymentFailureMessage { get; private set; } = "The warrant has expired or the price changed.";
		public bool PreservePurchasedItemIdentity => true;
		public bool Paid { get; private set; }
		public decimal AccessibleMoneyForPayment() => Paid ? 0m : quote;
		public decimal AccessibleMoneyForCredit() => 0m;
		public void GivePayment(decimal price) => throw new InvalidOperationException("A warrant cannot issue credit.");

		public bool TryTakePayment(decimal price)
		{
			var world = runner.Gameworld;
			if (Paid || price != quote || price <= 0 || CurrentOrder(world, office, order.Category) != order ||
			    !shop.CurrentLocations.Contains(runner.Location) || SupplierConflict(shop, order.Author) ||
			    SupplierConflict(shop, verifier.Id) || SupplierConflict(shop, runner.Id))
				return false;
			Paid = TryPaySupplier(world, office, order.Key, order.Author, verifier.Id, runner, shop, price, out var failure);
			if (!Paid) PaymentFailureMessage = failure;
			return Paid;
		}

		public void TakePayment(decimal price)
		{
			if (!TryTakePayment(price)) throw new InvalidOperationException(PaymentFailureMessage);
		}
	}

	private sealed record VendorQuote(MunicipalOffer Offer, IShop Shop, IMerchandise Listing, IGameItem Stock, decimal Price);

	private static VendorQuote? Quote(ICharacter runner, Municipality office, MunicipalOffer offer, long author)
	{
		var shop = runner.Gameworld.Shops.Get(offer.ShopId);
		if (shop is not { IsTrading: true, IsReadyToDoBusiness: true } || shop.Currency.Id != office.CurrencyId ||
		    SupplierConflict(shop, author) || shop.Merchandises.FirstOrDefault(x => x.Id == offer.MerchandiseId) is not { } listing ||
		    !shop.CurrentLocations.Any(x => x.Zone.Id == office.PhysicalZoneId)) return null;
		var price = shop.GetPriceCalculation(runner, listing, 1).TotalPrice;
		if (price <= 0 || price > offer.Maximum || decimal.Truncate(price) != price) return null;
		var stock = shop.StockedItems(listing).FirstOrDefault(x => CorrectSupply(x, offer));
		return stock is null ? null : new VendorQuote(offer, shop, listing, stock, price);
	}

	private static void DeferOrder(IFuturemud world, Municipality office, MunicipalOrder order, string reason,
		bool needsReview = false)
	{
		var wait = order with { State = needsReview ? "Review" : "Waiting", Explanation = reason,
			Retry = Seconds(world, office) + 300 };
		SaveOrder(world, wait);
		if (order.State != wait.State || order.Explanation != reason)
			Notice(world, office, $"{order.Category.Proper()} order. {reason}");
	}

	private static void RunPurchase(ICharacter runner, Municipality office, MunicipalOrder order, MunicipalLine line)
	{
		var world = runner.Gameworld;
		var destination = AtPost(world, office, line.Destination);
		var verifier = AtPost(world, office, line.Inspector);
		var choice = line.Offers.First(x => x.Name == order.Choice);
		if (order.State == "Carried")
		{
			if (destination is null || !StaffWalk(runner, destination.Location)) return;
			var held = runner.Body.HeldItems.FirstOrDefault(x => x.Id == order.ItemId);
			if (held is null || !ReceiveSupply(runner, destination, office, order, held, choice, false, out _))
				DeferOrder(world, office, order, "Paid delivery interrupted. Reconcile the physical goods.", true);
			return;
		}

		if (FinanceBook(world, office)?.Reservations.GetValueOrDefault(order.Key)?.State == "Settled")
		{
			DeferOrder(world, office, order, "A paid purchase needs reconciliation.", true);
			return;
		}
		if (destination is null || verifier is null || verifier.Id == order.Author || destination.Id == order.Author)
		{
			DeferOrder(world, office, order, "Awaiting a separate inspector and a receiving desk.");
			return;
		}
		var standing = office.RetainerIds.Contains(order.Author);
		var quote = standing ? line.Offers.Select(x => Quote(runner, office, x, order.Author))
			.OfType<VendorQuote>().OrderBy(x => x.Price).ThenBy(x => x.Offer.Name, StringComparer.Ordinal).FirstOrDefault()
			: Quote(runner, office, choice, order.Author);
		if (quote is null)
		{
			DeferOrder(world, office, order, "No compliant stock at the approved price.");
			return;
		}
		if (quote.Offer.Name != order.Choice)
		{
			order = order with { Choice = quote.Offer.Name };
			SaveOrder(world, order);
		}
		var counter = quote.Shop.CurrentLocations.FirstOrDefault(x => x.Zone.Id == office.PhysicalZoneId);
		if (counter is null || !StaffWalk(runner, counter)) return;
		var payment = new PurchaseWarrant(office, order, runner, verifier, quote.Shop, quote.Price);
		if (!quote.Shop.CanBuyExact(runner, quote.Listing, 1, payment, [quote.Stock]).Truth)
		{
			DeferOrder(world, office, order, "The shop cannot release the selected stock.");
			return;
		}
		var bought = quote.Shop.BuyExact(runner, quote.Listing, 1, payment, [quote.Stock]).SingleOrDefault();
		if (!payment.Paid)
		{
			DeferOrder(world, office, order, payment.PaymentFailureMessage);
			return;
		}
		var paid = order with { Paid = quote.Price, Supplier = quote.Shop.Id, Verifier = verifier.Id,
			ItemId = quote.Stock.Id, ReservedFor = runner.Id };
		if (bought != quote.Stock || !CanDeliver(runner, bought, quote.Offer))
		{
			DeferOrder(world, office, paid, "The shop was paid. A clerk must reconcile the handover.", true);
			return;
		}
		SaveOrder(world, paid with { State = "Carried", Explanation = "A runner is bringing the supplies." });
		world.SaveManager.Flush();
	}

	private static void WorkPulse(IFuturemud world, Municipality office)
	{
		if (FinanceBook(world, office) is not { Commissioned: true } book) return;
		var now = Seconds(world, office);
		var period = WorkPeriod(world, office);
		foreach (var file in CivilRegistry.For(world).All<MunicipalDelivery>(ErrandKind)
			         .Where(x => x.ZoneId == office.ZoneId && !x.Complete && x.Expires <= now))
		{
			if (!file.Voluntary && !CancelReservation(world, office, file.Key, out _) &&
			    book.Reservations.GetValueOrDefault(file.Key)?.State == "Pending") continue;
			SaveErrand(world, file with { Complete = true });
		}
		DutyPulse(world, office);
		if (office.Lines.Count == 0 || book.PeriodStart != period) return;
		var runner = world.NPCs.Get(office.StaffIds.GetValueOrDefault(office.RunnerKey));
		if (runner is null || runner.Movement is not null || !runner.State.IsAble() ||
		    runner.State.IsInStatis() || runner.Combat is not null) return;

		var priority = CouncilPriority(world, office);
		MunicipalOrder? chosen = null;
		foreach (var (category, job) in office.Lines.OrderByDescending(x => x.Key == priority))
		{
			var order = CurrentOrder(world, office, category);
			if (order?.State == "Review") continue;
			if (order?.State == "Carried")
			{
				RunPurchase(runner, office, order, job);
				return;
			}
			if (order?.State == "Claimed")
			{
				if (order.Until > now && order.Period == period) continue;
				if (!ReopenOrder(world, office, order)) continue;
				order = CurrentOrder(world, office, category);
			}
			if (order is null || order.Period != period)
			{
				var buyer = AtPost(world, office, job.Buyer);
				if (buyer is null || job.Offers.Length == 0) continue;
				var quote = job.Offers.Select(x => Quote(runner, office, x, buyer.Id)).OfType<VendorQuote>()
					.OrderBy(x => x.Price).ThenBy(x => x.Offer.Name, StringComparer.Ordinal).FirstOrDefault();
				var offer = quote?.Offer ?? job.Offers.OrderBy(x => x.Maximum).First();
				if (!CheckOrder(world, office, book, category + ":check", buyer.Id, offer.ShopId,
					    quote?.Price ?? offer.Maximum, out _, out _, out _)) continue;
				order = OpenOrder(world, office, category, offer, buyer.Id, "Standing order. An officer may direct another choice.");
			}
			if (order.State is "Open" or "Waiting" && order.Until <= now && order.Retry <= now)
				chosen ??= order;
		}
		if (chosen is not null)
			RunPurchase(runner, office, chosen, office.Lines[chosen.Category]);
		else
			StaffWalk(runner, world.Rooms.Get(office.Stations[office.RunnerKey]));
	}
}
