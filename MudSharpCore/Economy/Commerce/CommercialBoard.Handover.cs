using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Lending;
using MudSharp.Economy.Shops;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.TimeAndDate;

#nullable enable

namespace MudSharp.Economy.Commerce;

internal sealed partial class CommercialBoard
{
	internal static bool Clean(IGameItem item, bool retailSource = false) =>
		item is { Deleted: false, Destroyed: false, Id: > 0 } &&
		(retailSource || !item.EffectsOfType<ItemOnDisplayInShop>().Any()) && !SpellOwnedItemValuePolicy.ContainsTemporaryValue(item) &&
		!item.IsInProtectedCustody && !EmploymentEquipmentRegister.ContainsRegistered(item) &&
		!LoanService.IsRetainedPawn(item) && item.GetItemType<IContainer>()?.Contents.Any() != true &&
		item.GetItemType<ICurrencyPile>() == null;

	internal bool Matches(CommercialTerms t, IReadOnlyCollection<IGameItem> goods, double amount, bool checkFreshness = true) =>
		Goods(t) is { } line && goods.Count > 0 && goods.DistinctBy(x => x.Id).Count() == goods.Count &&
		goods.All(x => Clean(x) && PublicSupply.Whole(x) &&
		               (!checkFreshness || t.Freshness?.Accepts(x, DateTime.UtcNow) != false) &&
		               line.IsMerchandiseFor(x, true) && Measure(x, t) > 0) &&
		Math.Abs(goods.Sum(x => Measure(x, t)) - amount) < 1e-7;

	private static void RequireHeld(ICharacter actor, IGameItem item)
	{
		if (!Clean(item) || item.InInventoryOf != actor.Body || !actor.Body.HeldItems.Contains(item) ||
		    !actor.Body.CanDrop(item, 0)) throw new CommercialRefusal("Hold the unencumbered goods in your hands first.");
	}

	private static void Move(ICharacter actor, IGameItem item, IFrameworkItem owner, IRoom? destination,
		ICharacter? recipient = null)
	{
		RequireHeld(actor, item);
		var before = item.Owner;
		var layer = item.RoomLayer;
		LoanService.OnRollback(() =>
		{
			if (item.Deleted || item.Destroyed) return;
			if (item.IsOwnedBy(owner)) item.SetOwner(before);
			if (recipient != null && item.InInventoryOf == recipient.Body) recipient.Body.Take(item);
			if (destination != null && ComponentItemTransfer.DirectLocationOf(item) == destination) item.Get(null);
			if (!ComponentItemTransfer.IsDetached(item)) return;
			item.RoomLayer = layer;
			if (actor.Body.GetWithoutMerge(item, true, false) != item && ComponentItemTransfer.IsDetached(item))
				item.InsertAtSource(actor, newStack: true);
		});
		actor.Body.Take(item);
		if (!ComponentItemTransfer.IsDetached(item) || item.Owner != before || !Clean(item))
			throw new CommercialRefusal("Custody changed during handover.");
		item.SetOwner(owner);
		if (recipient != null)
		{
			if (recipient.Location != actor.Location || recipient.RoomLayer != actor.RoomLayer ||
			    recipient.Body.GetWithoutMerge(item, true, false) != item || item.InInventoryOf != recipient.Body)
				throw new CommercialRefusal("The recipient cannot take the goods here.");
		}
		else if (destination != null)
		{
			destination.Insert(item, true);
			if (ComponentItemTransfer.DirectLocationOf(item) != destination || !destination.GameItems.Contains(item) ||
			    item.ContainedIn != null || item.InInventoryOf != null)
				throw new CommercialRefusal("The goods did not reach the agreed store.");
		}
		if (!item.IsOwnedBy(owner) || !Clean(item)) throw new CommercialRefusal("The handover was interrupted.");
	}

	internal string Lodge(ICharacter actor, CommercialBook b, IGameItem[] items)
	{
		var t = b.Terms;
		if (!Manager(actor, t) || b.Standing || !t.Entrusted || actor.Location.Id != t.Pickup ||
		    b.Status != CommercialStatus.Draft || items.Length == 0 ||
		    items.Any(x => Encumbered(x) || !x.IsOwnedBy(Principal(t)) && !x.IsOwnedBy(actor)))
			throw new CommercialRefusal("Lodge your goods for a draft sale or delivery at its collection point.");
		foreach (var item in items) RequireHeld(actor, item);
		var total = items.Sum(x => Measure(x, t));
		var deposited = b.Items.Select(id => _world.Items.Get(id)!).ToArray();
		if (deposited.Any(x => x == null) || total + deposited.Sum(x => Measure(x, t)) > t.Quantity + 1e-7 ||
		    !Matches(t, items, total)) throw new CommercialRefusal("Supply intact matching goods up to the agreed lot.");
		Post(actor, p =>
		{
			foreach (var item in items) Move(actor, item, Principal(t), actor.Location);
			return p.Save(b with { Items = [.. b.Items, .. items.Select(x => x.Id)] },
				"Deposited", "The principal has lodged goods for collection.", Clock(t).Now);
		});
		return "The goods are held at the collection point under the principal's ownership.";
	}

	internal string Collect(ICharacter actor, CommercialBook b)
	{
		var t = b.Terms;
		if (b.AgentId != Identity(actor) || !t.Entrusted || b.Status is not (CommercialStatus.Accepted or CommercialStatus.InCustody) ||
		    actor.Location.Id != t.Pickup || Clock(t).Now >= b.Deadline || b.Items.Length == 0)
			throw new CommercialRefusal("Collect accepted consignments at the agreed point before the deadline.");
		var item = b.Items.Select(id => _world.Items.Get(id)).FirstOrDefault(x => x != null &&
			ComponentItemTransfer.DirectLocationOf(x) == actor.Location && x.RoomLayer == actor.RoomLayer &&
			x.IsOwnedBy(Principal(t)) && actor.Body.CanGet(x, 0));
		if (item == null) throw new CommercialRefusal("There are no remaining entrusted goods you can pick up here.");
		var source = actor.Location;
		Post(actor, p =>
		{
			LoanService.OnRollback(() =>
			{
				if (item.InInventoryOf == actor.Body) actor.Body.Take(item);
				if (ComponentItemTransfer.IsDetached(item)) source.Insert(item, true);
			});
			item.Get(null);
			if (!ComponentItemTransfer.IsDetached(item) || actor.Body.GetWithoutMerge(item, true, false) != item ||
			    item.InInventoryOf != actor.Body || !item.IsOwnedBy(Principal(t)))
				throw new CommercialRefusal("Collection was interrupted.");
			return p.Save(b with { Status = CommercialStatus.InCustody }, "Collected goods",
				$"Received item #{item.Id}.", Clock(t).Now);
		});
		return $"You take custody of {item.HowSeen(actor)}.";
	}

	internal string Deliver(ICharacter actor, CommercialBook b, IGameItem[] items)
	{
		var t = b.Terms;
		var custody = t.Work is CommercialWork.Delivery or CommercialWork.Purchase;
		if (b.Standing || b.Terminal || t.Work == CommercialWork.Sale || actor.Location.Id != t.Destination ||
		    (t.Work == CommercialWork.Brokerage ? b.SupplierCharacterId : b.AgentId) != Identity(actor) ||
		    (custody ? b.Status is not (CommercialStatus.InCustody or CommercialStatus.Recovery or CommercialStatus.Disputed) :
			    b.Status != CommercialStatus.Accepted || Clock(t).Now >= b.Deadline))
			throw new CommercialRefusal("Deliver accepted goods at the named destination. Resolve overdue work with the principal.");
		if (t.Freshness is { } required && items.Any(x => !required.Accepts(x, DateTime.UtcNow)))
			throw new CommercialRefusal(custody
				? "These goods have too little shelf life. Return the actual goods for review. No further expenditure is authorised."
				: "These goods do not meet the agreed freshness or shelf life. You retain them.");
		var quantity = items.Sum(x => Measure(x, t));
		var remaining = t.Quantity - b.Delivered;
		if (!(quantity > 0 && quantity <= remaining + 1e-7) ||
		    !t.Partial && Math.Abs(remaining - quantity) > 1e-7 && !(t.Work == CommercialWork.Purchase && b.Items.Length > 1) ||
		    !Matches(t, items, quantity))
			throw new CommercialRefusal("Bring the specified quantity in perfect condition, with all the required characteristics.");
		var principal = Principal(t);
		if (custody ? items.Any(x => !b.Items.Contains(x.Id) || !x.IsOwnedBy(principal)) :
		    items.Any(x => !x.IsOwnedBy(actor) || Encumbered(x)))
			throw new CommercialRefusal("Deliver the actual entrusted goods or your own independent supply.");
		foreach (var item in items) RequireHeld(actor, item);
		var recipient = t.RecipientId.HasValue ? _world.TryGetCharacter(t.RecipientId.Value, false) : null;
		if (t.RecipientId.HasValue && (recipient == null || recipient.Location != actor.Location ||
		                               recipient.RoomLayer != actor.RoomLayer))
			throw new CommercialRefusal("The agreed recipient must be present.");
		var owner = (IFrameworkItem?)recipient ?? principal;
		var task = b.TaskId.HasValue ? RequireTask(b, false) : null;
		if (task != null && !PublicSupply.AcceptsDelivery(task, t.Destination))
			throw new CommercialRefusal("The receiving shop or approved destination has changed. Ask the principal to reconcile the order.");
		var stock = task?.ActionPlan.Steps[^1] as ShopStockTransferActionStep;
		var room = stock?.Destination ?? (task?.ActionPlan.Steps[^1] as DeliverItemsActionStep)?.Destination ?? actor.Location;
		if (stock != null && items.Any(x => !stock.TargetMerchandise.IsMerchandiseFor(x, true)))
			throw new CommercialRefusal("These goods do not match the receiving shop's retail specification.");
		var now = Clock(t).Now;
		var keep = Physical(t, items);
		var sink = items.Except(keep).ToArray();
		var complete = Math.Abs(remaining - quantity) < 1e-7;
		var result = Post(actor, p =>
		{
			foreach (var item in items)
			{
				var amount = Measure(item, t);
				Move(actor, item, owner, keep.Contains(item) ? room : null, recipient);
				if (!Matches(t, [item], amount)) throw new CommercialRefusal("The goods changed during delivery.");
			}

			if (task != null && principal is Shop buyer)
			{
				if (!PublicSupply.AcceptsDelivery(task, t.Destination))
					throw new CommercialRefusal("The approved destination changed during delivery.");
				var price = t.Work == CommercialWork.Purchase ? b.Expense : b.LockedPrice;
				foreach (var item in items)
					buyer.RecordSupply(actor, item, price * (decimal)Measure(item, t) / (decimal)t.Quantity, stock?.TargetMerchandise);
				if (complete) CompleteTask(task, b, items[0].Id, actor);
			}

			var reserve = t.Disposition == CommercialDisposition.Reserve ? quantity : 0;
			if (reserve > 0 && b.AgreementId is { } agreement && History(agreement) is { } parent)
				p.Save(parent with { Stockpile = parent.Stockpile + reserve }, "Stockpile",
					$"Received {reserve} from call #{b.Id}.", now);
			var value = b with
			{
				Items = b.Items.Except(items.Select(x => x.Id)).ToArray(), Sink = sink.Select(x => x.Id).ToArray(),
				Delivered = b.Delivered + quantity, DeliveredAt = complete ? now : null,
				Stockpile = reserve, Status = complete ? CommercialStatus.AwaitingReview : CommercialStatus.InCustody
			};
			if (complete && !t.Review && !b.AdvanceId.HasValue && !b.AtRisk)
				value = Resolve(value, actor, now);
			return p.Save(value, "Delivery",
				$"Accepted {quantity}. Physical {keep.Sum(x => Measure(x, t))}, institutional reserve {reserve}, consumed {sink.Sum(x => Measure(x, t)) - reserve}.", now);
		});
		if (result.Sink.Length > 0) FinishSink(result);
		return result.Status switch
		{
			CommercialStatus.Completed => "Delivered and settled. Your payment has been issued.",
			CommercialStatus.AwaitingReview => "The goods have been received. The account awaits review or reconciliation.",
			_ => "Part of the lot has been delivered. The balance remains in your custody."
		};
	}

	private static IGameItem[] Physical(CommercialTerms t, IGameItem[] items)
	{
		if (t.Disposition == CommercialDisposition.Physical) return items;
		if (t.Disposition != CommercialDisposition.Divide) return [];
		var amount = 0.0;
		for (var i = 0; i < items.Length; i++)
		{
			amount += Measure(items[i], t);
			if (Math.Abs(amount - t.Keep) < 1e-7) return items[..(i + 1)];
		}

		throw new CommercialRefusal("Hand over the physical share first as a separate exact lot, followed by the consumption share.");
	}

	// At commit the sink goods are detached, titled and still encumbered. Removal is retryable after a crash.
	private void FinishSink(CommercialBook b)
	{
		foreach (var id in b.Sink)
		{
			var item = _world.Items.Get(id) ?? _world.TryGetItem(id, true);
			if (item is not { Deleted: false, Destroyed: false }) continue;
			if (!ComponentItemTransfer.IsDetached(item) || !item.IsOwnedBy(Principal(b.Terms))) return;
			item.Delete();
		}
		_world.SaveManager.Flush();
		using (new FMDB())
		{
			var ids = b.Sink;
			if (FMDB.Context.GameItems.Any(x => ids.Contains(x.Id))) return;
		}
		Change(b with { Sink = [] }, null, "Consumption posted", $"Withdrew item(s) {string.Join(", ", b.Sink)}.");
	}
}
