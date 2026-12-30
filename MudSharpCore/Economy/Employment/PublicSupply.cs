using System.Data;
using Microsoft.EntityFrameworkCore;
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Economy.Commerce;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Lending;
using MudSharp.Economy.Shops;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.TimeAndDate;

#nullable enable

namespace MudSharp.Economy.Employment;

public sealed partial class EmploymentActiveTask
{
	internal void SetSupply(PublicSupplyOffer offer, bool retire = false)
	{
		var before = Provenance;
		var previous = Status;
		var states = _stepStates.ToArray();
		LoanService.OnRollback(() =>
		{
			Provenance = before;
			Status = previous;
			for (var i = 0; i < states.Length; i++) _stepStates[i] = states[i];
		});
		Provenance = Provenance with { PublicSupply = offer };
		if (retire)
		{
			// The commissioned purchase used the authority. A replacement needs a new goal evaluation.
			Status = EmploymentTaskStatus.Cancelled;
			Provenance = Provenance with { CompletedAt = EmploymentClock.CurrentInstant(Employer) };
		}
		else if (offer.DeliveredItemId.HasValue)
		{
			Status = EmploymentTaskStatus.Completed;
			Provenance = Provenance with { CompletedAt = EmploymentClock.CurrentInstant(Employer) };
			for (var i = 0; i < _stepStates.Count; i++) _stepStates[i] = EmploymentActionStepStatus.Completed;
		}

		_persistence?.SaveActiveTaskState(this);
	}

	internal void InitialiseSupply(PublicSupplyOffer offer) => Provenance = Provenance with { PublicSupply = offer };
}

// One task owns both the public option and the worker plan. No timer or auxiliary board to recover.
internal static class PublicSupply
{
	private sealed class CustodyChangedException : Exception;

	internal static bool IsClaimedFor(IShop buyer, IMerchandise line) =>
		buyer is not Shop { HasUnloadedEmployment: true, HadUnfinishedTasksAtStartup: false } &&
		EmploymentPersistenceStore.ResolveGameworld(buyer) != null &&
		buyer.TaskBoard?.ActiveTasks.Any(task => task.Provenance?.PublicSupply?.ClaimantId is not null &&
			Held(task) && task.ActionPlan.Steps[^1] is DeliverItemsActionStep &&
			buyer.ManagerGoalBoard.Goals.FirstOrDefault(x => x.Id == task.SourceGoalId)?.Configuration.Conditions?
				.Any(x => ShopCraftRetry.Needs(x, line)) == true) == true;

	internal static bool Held(IEmploymentActiveTask task) =>
		task.Status == EmploymentTaskStatus.Pending &&
		task.Provenance?.PublicSupply is { } offer &&
		(offer.CommissionId.HasValue && !offer.Released && !offer.DeliveredItemId.HasValue ||
		 EmploymentClock.CurrentDateTime(task.Employer) is { Date: not null } now &&
		 now.Calendar.Id == offer.CalendarId && now.Clock.Id == offer.ClockId &&
		 offer.IsLive(MudInstant.FromMudDateTime(now).Ticks));

	internal static string DescribeDeadline(IEmploymentHost shop, PublicSupplyOffer offer, ICharacter actor) =>
		new ManagerGoalTime(default, new MudInstant(MudInstant.CurrentEpoch, offer.Deadline,
			offer.CalendarId, offer.ClockId)).Describe(shop, actor);

	private static bool ReceiptCommitted(Guid task)
	{
		using var scope = FMDB.BeginIndependentScope(requireWrites: true);
		using var handle = new FMDB();
		var db = FMDB.Context;
		using var tx = db.Database.BeginTransaction(IsolationLevel.Serializable);
		return db.Database.SqlQuery<long>($"""
			SELECT Id FROM EmploymentActiveTasks WHERE PublicId = {task.ToString("D")}
			AND Status = {(int)EmploymentTaskStatus.Completed} FOR UPDATE
			""").ToList().Count == 1;
	}

	internal static string Specification(IMerchandise line) =>
		$"{line.Item?.Id}|{line.Skin?.Id}|{line.CommodityMaterial?.Id}|{line.CommodityTag?.Id}|" +
		$"{line.CommodityRequiresNoCharacteristics}|" +
		string.Join(",", line.CommodityCharacteristicRequirements.OrderBy(x => x.Key.Id).Select(x => $"{x.Key.Id}={x.Value.Id}"));

	internal static void TryOpen(EmploymentActiveTask task)
	{
		if (task.Employer is not IPermanentShop shop ||
		    shop.ManagerGoalBoard?.Goals?.FirstOrDefault(x => x.Id == task.SourceGoalId) is not { } goal ||
		    goal.Policy.RiskLimits.PublicSupplyFee is not decimal fee || fee <= 0M ||
		    !shop.IsTrading || !EmploymentApprovalPolicy.CanExecute(task, out _)) return;

		var steps = task.ActionPlan.Steps;
		if (steps is not [CataloguedActionShellStep { ActionKey: "authorise", Amount: { } authorised },
			    CataloguedActionShellStep { ActionKey: "reserve", Amount: { } reserved }, PurchaseActionStep { MaximumAmount: { } cap } purchase, ..] ||
		    cap.Currency.Id != shop.Currency.Id || authorised.Currency.Id != shop.Currency.Id ||
		    reserved.Currency.Id != shop.Currency.Id || authorised.Amount < cap.Amount || reserved.Amount < cap.Amount) return;

		IMerchandise? target = null;
		switch (goal.GoalType)
		{
			case ManagerGoalType.MaintainCraftMaterialSupply when steps is [_, _, _,
				CataloguedActionShellStep { ActionKey: "release" },
				DeliverItemsActionStep { ContainerSelector: null } delivery] && delivery.Destination == shop.WorkshopRoom:
				break;
			case ManagerGoalType.MaintainPurchasedMerchandiseStock when steps is [_, _, _,
				ShopStockTransferActionStep { ContainerSelector: null } transfer] && transfer.TargetShop == shop &&
				transfer.CheckDestination(out _, out _) && !transfer.TargetMerchandise.WillBuy:
				target = transfer.TargetMerchandise;
				break;
			default:
				return;
		}

		var first = shop.Gameworld.GetStaticInt("PublicSupplyFirstMinutes");
		var claim = shop.Gameworld.GetStaticInt("PublicSupplyClaimMinutes");
		if (first <= 0 || claim <= 0 || EmploymentClock.CurrentDateTime(shop) is not { Date: not null } now ||
		    !EmploymentFinanceService.TryPreviewPurchaseTarget(new EmploymentTaskContext(shop, true), purchase,
			    out var quote, out _, target) || quote.Price <= 0M || quote.Price >= cap.Amount ||
		    quote.Shop == shop || quote.Shop.Currency.Id != shop.Currency.Id) return;

		var payment = quote.Price + Math.Min(fee, cap.Amount - quote.Price);
		shop.Currency.FindCoinsForAmount(payment, out var exact);
		if (!exact || !EmploymentFinanceService.CanFundSupply(shop, task.Id, payment)) return;

		var instant = MudInstant.FromMudDateTime(now).Ticks;
		var offer = new PublicSupplyOffer(quote.Shop.Id, quote.Merchandise.Id, shop.Currency.Id, payment,
			instant + (long)first * now.Clock.SecondsPerMinute, claim,
			now.Calendar.Id, now.Clock.Id, Specification: Specification(quote.Merchandise));
		task.InitialiseSupply(CommercialBoard.Enabled(shop.Gameworld) && quote.Shop is IPermanentShop
			? CommercialBoard.For(shop.Gameworld).Prioritise(task, offer, quote.Price, instant)
			: offer);
	}

	// An accepted purchase fixes the terms, but does not authorise stock in a former store
	// or convert an input order to retail stock if the manager edits the goal.
	internal static bool AcceptsDelivery(EmploymentActiveTask task, long counterId)
	{
		if (task.Employer is not IPermanentShop shop || !shop.ShopfrontRooms.Any(x => x.Id == counterId) ||
		    shop.ManagerGoalBoard.Goals.FirstOrDefault(x => x.Id == task.SourceGoalId) is not { } goal)
			return false;

		return task.ActionPlan.Steps.LastOrDefault() switch
		{
			ShopStockTransferActionStep { ContainerSelector: null } stock =>
				goal.GoalType == ManagerGoalType.MaintainPurchasedMerchandiseStock &&
				stock.TargetShop == shop && shop.Merchandises.Contains(stock.TargetMerchandise) &&
				stock.MatchesPurchaseProfile(goal) && stock.CheckDestination(out _, out _),
			DeliverItemsActionStep { ContainerSelector: null } delivery =>
				goal.GoalType == ManagerGoalType.MaintainCraftMaterialSupply && delivery.Destination == shop.WorkshopRoom,
			_ => false
		};
	}

	internal static bool Needed(EmploymentActiveTask task)
	{
		if (task.Provenance.PublicSupply is null) return true;
		var shop = (IPermanentShop)task.Employer;
		var goal = shop.ManagerGoalBoard.Goals.FirstOrDefault(x => x.Id == task.SourceGoalId);
		if (goal is null || goal.Status != ManagerGoalStatus.Active) return false;

		if (task.ActionPlan.Steps[^1] is ShopStockTransferActionStep transfer)
		{
			var purchase = (PurchaseActionStep)task.ActionPlan.Steps[2];
			return transfer.CheckDestination(out _, out _) && transfer.MatchesPurchaseProfile(goal) &&
			       goal.Configuration.Conditions?.OfType<ShopStockPurchaseCondition>().SingleOrDefault() is { } rule &&
			       rule.TryGetShortfall(shop, out var line, out var need, out _) && line == transfer.TargetMerchandise &&
			       rule.MatchesOrder(purchase, need);
		}

		return task.ActionPlan.Steps[^1] is DeliverItemsActionStep delivery && delivery.Destination == shop.WorkshopRoom &&
		       ManagerGoalBoard.GoalConditionsSatisfied(goal, new EmploymentTaskContext(shop, true),
			       EmploymentClock.CurrentInstant(shop), out _);
	}

	internal static IMerchandise? Line(EmploymentActiveTask task)
	{
		var offer = task.Provenance.PublicSupply!;
		return ((IShop)task.Employer).Gameworld.Shops.Get(offer.SupplierShopId)?.Merchandises
			.FirstOrDefault(x => x.Id == offer.MerchandiseId && Specification(x) == offer.Specification);
	}

	internal static bool Whole(IGameItem item) => item.IsWholeForTrade();

	internal static string Act(ICharacter actor, EmploymentActiveTask task, string action, IGameItem? item)
	{
		if (!Held(task) || task.Employer is not IPermanentShop shop) return "That order has closed.";
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		var offer = task.Provenance.PublicSupply!;
		if (LoanService.GuardingSettlement) return "Finish the current transaction first.";
		if (offer.CommissionId.HasValue || action == "claim" && offer.AccountLimit > 0 && CommercialBoard.Enabled(actor.Gameworld))
		{
			try { return CommercialBoard.For(actor.Gameworld).OrderAction(actor, task, action, item); }
			catch (CommercialRefusal refusal) { return refusal.Message; }
			catch (Exception ex) when (LoanService.IsDatabaseFailure(ex)) { return "The commercial account could not be updated."; }
		}
		if (!CommercialBoard.Visible(actor, task)) return "That order is reserved.";
		if (action == "release")
		{
			if (offer.ClaimantId != id) return "You have no claim on that order.";
			task.SetSupply(offer with { Released = true });
			return "You release the order to the buyer's staff. You keep any goods you bought.";
		}

		if (actor is NPC.INPC || shop.IsEmployee(actor) || shop.IsProprietor(actor) ||
		    shop.Employment.EmploymentContracts.Any(x => x.Employee.Id == id && x.Status == EmploymentStatus.Active))
			return "Only independent suppliers can take that order.";
		if (!shop.IsTrading || shop.Currency.Id != offer.CurrencyId || !EmploymentApprovalPolicy.CanExecute(task, out _) ||
		    !Needed(task) || Line(task) is not { } line ||
		    shop.CanShopProg?.ExecuteBool(actor, line.Item?.Id ?? 0L, line.Item?.Tags.Select(x => x.Name)) == false ||
		    !EmploymentFinanceService.CanFundSupply(shop, task.Id, offer.Payment))
			return "The buyer can no longer accept this delivery. You keep your goods.";

		if (action == "claim")
		{
			if (offer.ClaimantId.HasValue) return "That order is already claimed.";
			var now = EmploymentClock.CurrentDateTime(shop)!;
			var deadline = MudInstant.FromMudDateTime(now).Ticks + (long)offer.ClaimMinutes * now.Clock.SecondsPerMinute;
			var claimed = offer with { ClaimantId = id, ClaimedUntil = deadline };
			task.SetSupply(claimed);
			return $"Deliver to {shop.Name} by {DescribeDeadline(shop, claimed, actor)}.";
		}

		if (action != "deliver" || offer.ClaimantId != id) return "You must claim that order first.";
		if (!shop.ShopfrontRooms.Contains(actor.Location)) return $"Deliver at the counter of {shop.Name}.";
		if (!AcceptsDelivery(task, actor.Location.Id)) return "The approved destination has changed. Check with the buyer.";
		if (item is null || !actor.Body.HeldItems.Contains(item) || !actor.Body.CanDrop(item, 0) ||
		    item.Owner != actor || item.EffectsOfType<ItemOnDisplayInShop>().Any() ||
		    SpellOwnedItemValuePolicy.ContainsTemporaryValue(item) || item.IsInProtectedCustody ||
		    Commerce.CommercialBoard.Encumbered(item) ||
		    item.GetItemType<IContainer>()?.Contents.Any() == true)
			return "Hold your own unencumbered goods in one hand to deliver them.";

		var purchase = (PurchaseActionStep)task.ActionPlan.Steps[2];
		var stock = task.ActionPlan.Steps[^1] as ShopStockTransferActionStep;
		bool Suitable() => task.Provenance.PurchaseFreshness?.Accepts(item, DateTime.UtcNow) ?? true;
		if (!Suitable()) return "The lot does not meet the agreed freshness or remaining shelf life. You keep the goods.";
		if (!line.IsMerchandiseFor(item, true) || stock?.TargetMerchandise.IsMerchandiseFor(item, true) == false ||
		    !Whole(item)) return "Supply the specified goods in perfect condition.";
		if (purchase.CommodityWeight is { } weight
			    ? item.GetItemType<ICommodity>() is not { } commodity || !(Math.Abs(commodity.Weight - weight) < 0.000001)
			    : item.Quantity != purchase.Quantity)
			return "Supply exactly the requested amount in one lot.";

		var coins = shop.Currency.FindCoinsForAmount(offer.Payment, out var exact);
		if (!exact || shop is not Shop buyer) return "The shop cannot pay that exact amount.";
		var destination = stock?.Destination ?? shop.WorkshopRoom;
		var amount = shop.Currency.Describe(offer.Payment, CurrencyDescriptionPatternType.ShortDecimal);
		bool Intact() => !item.Deleted && !item.Destroyed && Whole(item) && Suitable() &&
			line.IsMerchandiseFor(item, true) && item.ContainedIn is null && item.InInventoryOf is null &&
			(purchase.CommodityWeight is { } expected
				? item.GetItemType<ICommodity>() is { } lot && Math.Abs(lot.Weight - expected) < 0.000001
				: item.Quantity == purchase.Quantity) &&
			task.Provenance.PublicSupply == offer && Held(task);

		try
		{
			return LoanService.GuardedTransaction(actor.Gameworld, () =>
			{
				if (!Suitable()) throw new CustodyChangedException();
				if (!VirtualCashLedger.Debit(shop, shop.Currency, offer.Payment, actor, actor, "PublicSupply",
					    $"Supply order {task.Id:N}", null, actor.Location.DateTime(), out var error, item, task.Id.ToString("N")))
					return error;

				LoanService.OnRollback(() =>
				{
					if (item.Deleted || item.Destroyed) return;
					if (item.Owner == shop) item.SetOwner(actor);
					if (ComponentItemTransfer.DirectLocationOf(item) == destination) item.Get(null);
					if (ComponentItemTransfer.IsDetached(item) && item.Owner == actor)
						actor.Body.GetWithoutMerge(item, true, false);
				});
				actor.Body.Take(item);
				if (!Intact() || !ComponentItemTransfer.IsDetached(item) || item.Owner != actor || !Needed(task))
					throw new CustodyChangedException();
				item.SetOwner(shop);
				destination.Insert(item, true);
				if (!Intact() || ComponentItemTransfer.DirectLocationOf(item) != destination ||
				    !destination.GameItems.Contains(item) || item.Owner != shop)
					throw new CustodyChangedException();
				buyer.RecordSupply(actor, item, offer.Payment, stock?.TargetMerchandise);
				LoanService.PrepareCashPayment(actor, shop.Currency, coins, "Your payment is on the ground at the counter.");
				task.SetSupply(offer with { DeliveredItemId = item.Id });
				shop.EmploymentRegister.Record(EmploymentRegisterEntryType.ActiveTaskCompleted, actor,
					$"Independent delivery #{item.Id} for {amount} on order {task.Id:N}.", task.CorrelationId);
				return $"You complete the order for {shop.Name} and receive {amount}.";
			}, _ => ReceiptCommitted(task.Id));
		}
		catch (CustodyChangedException)
		{
			return "The goods changed during handover. No payment was made.";
		}
		catch (Exception ex) when (LoanService.IsDatabaseFailure(ex))
		{
			return "The shop could not record the delivery. No payment was made.";
		}
	}
}
