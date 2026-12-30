using Microsoft.EntityFrameworkCore;
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Economy.Advances;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Lending;
using MudSharp.GameItems;
using MudSharp.Server;

#nullable enable

namespace MudSharp.Economy.Commerce;

internal sealed partial class CommercialBoard
{
	internal decimal Price(CommercialTerms t)
	{
		if (t.Work == CommercialWork.Delivery) return 0M;
		var goods = Goods(t) ?? throw new CommercialRefusal("The goods no longer match the original specification.");
		var posted = t.ByWeight ? goods.EffectivePriceForWeight(t.Quantity) : goods.EffectivePrice * (decimal)t.Quantity;
		var basis = goods.BasePrice == -1
			? goods.Item.CostInBaseCurrency / goods.Shop.Currency.BaseCurrencyToGlobalBaseCurrencyConversion
			: goods.BasePrice;
		var market = goods.Shop.MarketForPricingPurposes;
		var units = t.ByWeight ? (decimal)(t.Quantity / goods.CommodityPricingWeight) : (decimal)t.Quantity;
		var amount = t.Quote(posted, market?.PriceMultiplierForMerchandise(goods) * basis * units) ??
		             throw new CommercialRefusal("No valid commercial quote is available for the agreed reference price.");
		Currency(t).FindCoinsForAmount(amount, out var exact);
		if (!exact) throw new CommercialRefusal("That price cannot be settled in the agreed coinage.");
		return amount;
	}

	internal bool OfferedTo(CommercialBook b, ICharacter actor)
	{
		if (b.Status is not (CommercialStatus.Published or CommercialStatus.Offered)) return false;
		var now = Clock(b.Terms).Now;
		if (b.Standing ? now >= b.Ends : now >= b.Deadline) return false;
		if (b.InvitedId is { } who && who != Identity(actor) &&
		    (b.Status == CommercialStatus.Offered || b.PreferredUntil > now)) return false;
		return b.InvitedId == Identity(actor) || _world.Rooms.Get(b.Terms.Destination)?.Zone == actor.Location.Zone ||
		       _world.Rooms.Get(b.Terms.Pickup)?.Zone == actor.Location.Zone;
	}

	private void ValidateLot(CommercialBook b)
	{
		var t = b.Terms;
		if (t.Validate(b.Standing) is { } problem) throw new CommercialRefusal(problem);
		if (Goods(t) is not { } line || _world.Rooms.Get(t.Pickup) == null || _world.Rooms.Get(t.Destination) == null ||
		    line.MerchandiseType == MerchandiseType.Commodity != t.ByWeight ||
		    t.ByWeight && line.CommodityPricingWeight <= 0 ||
		    t.Work == CommercialWork.Purchase && (!line.WillSell || line.Shop is not IPermanentShop || line.Shop == Principal(t)))
			throw new CommercialRefusal("Check the agreed goods, supplier and delivery site.");
		if (!b.Standing && t.Virtual && b.AgreementId == null)
			throw new CommercialRefusal("Virtual expenditure requires an institutional schedule.");
		if (b.Standing && t.IntervalDays == 0 &&
		    (Principal(t) is not IPermanentShop shop || !shop.ShopfrontRooms.Any(x => x.Id == t.Destination) ||
		     t.RecipientId.HasValue || t.Funding == CommercialFunding.Advance))
			throw new CommercialRefusal("Shop demand must come to its own counter under supply or account terms.");
		if (!b.Standing && t.Entrusted)
		{
			var items = b.Items.Select(x => _world.Items.Get(x)!).ToArray();
			if (items.Any(x => x == null || !x.IsOwnedBy(Principal(t)) || ComponentItemTransfer.DirectLocationOf(x)?.Id != t.Pickup) ||
			    !Matches(t, items, t.Quantity))
				throw new CommercialRefusal("Lodge the exact goods at the pickup point before offering the work.");
		}
		_ = Price(t);
	}

	internal string Publish(ICharacter actor, CommercialBook b, ICharacter? invited)
	{
		if (!Manager(actor, b.Terms) || b.Terms.Virtual && !actor.IsAdministrator() || b.Status != CommercialStatus.Draft)
			throw new CommercialRefusal("Only the principal can issue a draft.");
		if (b.AgreementId.HasValue && b.Deadline <= Clock(b.Terms).Now)
			throw new CommercialRefusal("Finish the expired requisition before issuing a new one.");
		if (invited != null) DistinctParties(actor, invited, b);
		if (b.InvitedId.HasValue && (invited == null || Identity(invited) != b.InvitedId))
			throw new CommercialRefusal("Offer this lot to the contracted agent.");
		ValidateLot(b);
		var t = b.Terms;
		var time = Clock(t);
		var offered = b with
		{
			Starts = time.Now, PeriodStart = time.Now, NextCall = time.Now,
			Deadline = time.Now + t.DeliveryMinutes * time.Minute, Ends = time.Now + t.DurationDays * time.Day,
			Status = invited == null ? CommercialStatus.Published : CommercialStatus.Offered,
			InvitedId = invited == null ? null : Identity(invited)
		};
		Post(actor, p =>
		{
			if (!b.Standing) offered = Fund(offered, actor, t.Reserve - b.Escrow);
			else if (t.PrincipalType == CommercialPrincipal.Character && t.IntervalDays > 0)
				offered = Fund(offered, actor, t.Reserve);
			return p.Save(offered, "Issued", invited == null ? "Public" : $"Invited #{offered.InvitedId}.", time.Now);
		});
		invited?.OutputHandler.Send($"A commercial offer awaits you. See {($"{(b.Standing ? "agreement" : "commission")} show {b.Id}").ColourCommand()}.");
		return $"You issue {(b.Standing ? "agreement" : "commission")} #{b.Id}.";
	}

	internal string Accept(ICharacter actor, CommercialBook b)
	{
		if (b.Standing) return Sign(actor, b);
		if (!OfferedTo(b, actor)) throw new CommercialRefusal("That commission is not available to you.");
		ValidateLot(b);
		RequireEligible(actor, b.Terms);
		var time = Clock(b.Terms);
		var accepted = b with
		{
			AcceptedTerms = b.Terms, AgentId = Identity(actor), Status = CommercialStatus.Accepted,
			LockedPrice = Price(b.Terms), Deadline = time.Now + b.Terms.DeliveryMinutes * time.Minute
		};
		Change(accepted, actor, "Accepted", "Price and authority locked.");
		return $"You accept commission #{b.Id}. Use {($"commission show {b.Id}").ColourCommand()} for its terms.";
	}

	private CommercialBook Flag(CommercialBook b, ICharacter? actor, string reason, CommercialStatus status)
	{
		return Post(actor, p =>
		{
			if (b.AgentId is { } agent && !b.AtRisk)
				Review(b.Terms, agent, s => s with { Outstanding = s.Outstanding + 1,
					Disputed = s.Disputed + (status == CommercialStatus.Disputed ? 1 : 0) });
			return p.Save(b with { Status = status, AtRisk = true, Note = reason }, status.ToString(), reason, Clock(b.Terms).Now);
		});
	}

	internal string Dispute(ICharacter actor, CommercialBook b, string reason, bool reject)
	{
		if (b.Standing || b.Terminal || b.AgentId == null || b.AtRisk || string.IsNullOrWhiteSpace(reason) ||
		    reason.Length > 200 || !Manager(actor, b.Terms) && (reject || Identity(actor) != b.AgentId))
			throw new CommercialRefusal("Give a reason on an accepted, unsettled commission.");
		if (reject)
		{
			Post(actor, p =>
			{
				Review(b.Terms, b.AgentId.Value, s => s with { Rejected = s.Rejected + 1 });
				return p.Save(b with { Note = reason }, "Rejected delivery", reason, Clock(b.Terms).Now);
			});
			return "You record the correction requested. Any goods still entrusted must be delivered or returned.";
		}
		Flag(b, actor, reason, CommercialStatus.Disputed);
		return "You record the dispute. The account remains on hold for reconciliation.";
	}

	private CommercialBook Close(Posting p, CommercialBook b, ICharacter? actor, CommercialStatus status, string reason,
		bool abandoned)
	{
		if (b.AgentId is { } agent && !b.Standing)
			Review(b.Terms, agent, s => s with { Outstanding = Math.Max(0, s.Outstanding - (b.AtRisk ? 1 : 0)),
				Abandoned = s.Abandoned + (abandoned ? 1 : 0) });
		ReleaseTask(b);
		var closed = Release(b, actor) with { Status = status, Items = [], AtRisk = false, Note = reason };
		return p.Save(closed, status.ToString(), reason, Clock(b.Terms).Now);
	}

	private bool StillLodged(CommercialBook b) => b.Terms.Entrusted && b.Delivered == 0 && b.Items.All(id =>
		_world.Items.Get(id) is { } item && item.IsOwnedBy(Principal(b.Terms)) &&
		ComponentItemTransfer.DirectLocationOf(item)?.Id == b.Terms.Pickup);

	internal string Decline(ICharacter actor, CommercialBook b)
	{
		if (b.InvitedId != Identity(actor) && b.ProposerId != Identity(actor) ||
		    b.Status is not (CommercialStatus.Offered or CommercialStatus.Negotiating))
			throw new CommercialRefusal("There is no offer to decline.");
		Post(actor, p => Close(p, b, actor, CommercialStatus.Cancelled, "Offer declined.", false));
		return "You decline the offer.";
	}

	internal string Cancel(ICharacter? actor, CommercialBook b, bool surrender = false)
	{
		var expired = actor == null;
		if (b.Terminal || actor != null && (surrender ? b.AgentId != Identity(actor) : !Manager(actor, b.Terms)))
			throw new CommercialRefusal("Only the principal may cancel, and only the agent may surrender their work.");
		if (b.Standing && Live.Any(x => x.AgreementId == b.Id && !x.Terminal))
		{
			var policy = expired || surrender ? b.BasePolicy : null;
			if (b.Status != CommercialStatus.Suspended || policy != b.BasePolicy)
				Change(b with { Status = CommercialStatus.Suspended, BasePolicy = policy }, actor,
					"Suspended", "Outstanding calls must finish.");
			return "No new calls will be issued. Existing commissions must be reconciled first.";
		}
		if (b.Standing && b.BasePolicy != null && (expired || surrender))
		{
			var clock = Clock(b.Terms);
			Change(b.Reopen(clock.Now, clock.Day), actor, "Policy reopened",
				$"The term for supplier #{b.AgentId} ended. The original schedule continues.");
			return "Your term has ended. The public schedule continues.";
		}
		if (!b.Standing && (b.Committed || b.AtRisk) && !StillLodged(b))
		{
			if (!b.AtRisk)
				Flag(b, actor, expired ? "Overdue with goods or expenditure." : "Return goods or account for expenditure.",
					CommercialStatus.Recovery);
			return "Outstanding goods or expenditure require recovery before the funds can be released.";
		}
		Post(actor, p => Close(p, b, actor, expired ? CommercialStatus.Expired : CommercialStatus.Cancelled,
			expired ? "Term ended." : surrender ? "Surrendered by contractor." : "Cancelled by principal.", surrender || expired));
		return "The work has ended. Unused funds are released to the principal.";
	}

	internal string Return(ICharacter actor, CommercialBook b, IGameItem[] items)
	{
		if (b.Terminal || b.Standing || actor.Location.Id != (b.Terms.Entrusted ? b.Terms.Pickup : b.Terms.Destination) ||
		    items.Length == 0 || items.Any(x => !b.Items.Contains(x.Id) || !x.IsOwnedBy(Principal(b.Terms))))
			throw new CommercialRefusal("Return the actual entrusted goods at the principal's agreed point.");
		// An intact purchased lot must actually enter the receiving store. A return can
		// discharge physical custody, but the principal still reviews the account.
		if (b.TaskId.HasValue)
		{
			if (Identity(actor) != b.AgentId || b.Work != CommercialWork.Purchase)
				throw new CommercialRefusal("Have the accountable agent return this lot to the shop.");
			if (!b.AtRisk) b = Flag(b, actor, "Goods returned for review.", CommercialStatus.Recovery);
			if (b.Terms.Freshness is not { } rule || items.All(x => rule.Accepts(x, DateTime.UtcNow)))
				return Deliver(actor, b, items);
			// A rejected paid lot is returned to its principal off display. Keep the task held
			// until the principal explicitly reconciles the loss. It earns no delivery credit.
			RequireTask(b, false);
		}

		if (items.DistinctBy(x => x.Id).Count() != items.Length)
			throw new CommercialRefusal("Return each item only once.");
		foreach (var item in items) RequireHeld(actor, item);
		var result = Post(actor, p =>
		{
			foreach (var item in items)
			{
				Move(actor, item, Principal(b.Terms), actor.Location);
				if (b.TaskId.HasValue && Principal(b.Terms) is Shops.Shop buyer)
					buyer.RecordSupply(actor, item, b.Expense * (decimal)Measure(item, b.Terms) / (decimal)b.Terms.Quantity, null);
			}
			var returned = b with { Items = b.Items.Except(items.Select(x => x.Id)).ToArray(),
				ReturnedShortDated = b.ReturnedShortDated || b.Terms.Freshness is { } required &&
					items.Any(x => x.IsWholeForTrade() && !required.Accepts(x, DateTime.UtcNow)),
				Status = CommercialStatus.Recovery, Bid = 0M, Bidder = null, BidItems = [] };
			if (returned.Items.Length == 0 && b.Expense == 0 && !b.AdvanceId.HasValue &&
			    !(b.Terms.Review && b.Delivered > 0))
				return Close(p, ReleaseEarned(returned), actor, CommercialStatus.Returned, "Goods returned.", false);
			return p.Save(returned, "Returned", $"Returned goods #{string.Join(", #", items.Select(x => x.Id))} await reconciliation.", Clock(b.Terms).Now);
		});
		return result.Terminal ? "You return the goods." : "The return is recorded. The principal must reconcile the account.";
	}

	internal string Settle(ICharacter actor, CommercialBook b, string reason = "")
	{
		if (b.Terminal || b.Standing || b.AgentId == null ||
		    !Manager(actor, b.Terms) && !(b.AgentId == Identity(actor) && b.AdvanceId.HasValue && !b.Terms.Review && !b.AtRisk))
			throw new CommercialRefusal("The principal must review the unsettled account.");
		var writeOff = b.AdvanceId.HasValue && b.Status is CommercialStatus.Disputed or CommercialStatus.Recovery &&
		               !string.IsNullOrWhiteSpace(reason) && Manager(actor, b.Terms) &&
		               ReviewAdvance(b) == AdvanceReview.UnmatchedRestitution;
		if (!writeOff && b.Delivered + 1e-7 >= b.Terms.Quantity && b.Items.Length == 0)
		{
			var now = Clock(b.Terms).Now;
			Post(actor, p => p.Save(Resolve(b, actor, now), "Approved", "Account reconciled.", now));
			return "The account is settled. Each party can withdraw their payment.";
		}
		if (b.Status is not (CommercialStatus.Disputed or CommercialStatus.Recovery) ||
		    string.IsNullOrWhiteSpace(reason) || reason.Length > 200)
			throw new CommercialRefusal("Record a dispute or return first and give the reason for a write-off.");
		if (b.AdvanceId is { } advance)
		{
			using var db = new FMDB();
			if (!FMDB.Context.CommercialAdvances.Any(x => x.Id == advance && x.Closed))
				throw new CommercialRefusal("Close the outstanding advance separately first.");
		}
		Post(actor, p =>
		{
			if (b.Terms.Funding == CommercialFunding.Reimbursement && b.ReceiptId.HasValue && b.Expense > 0)
				b = b with { AgentDue = b.AgentDue + b.Expense, Escrow = b.Escrow - b.Expense };
			return Close(p, ReleaseEarned(b), actor, CommercialStatus.Returned, reason,
				!b.ReturnedShortDated || b.Items.Length > 0);
		});
		return "You reconcile the remaining loss and release unused funds. No personal debt has been imposed.";
	}

	internal void Tick()
	{
		if (LoanService.GuardingSettlement) return;
		RefreshPriorities();
		foreach (var b in Live.ToArray())
		{
			if (Find(b.Id)?.Revision != b.Revision) continue;
			try
			{
				if (b.Sink.Length > 0) { FinishSink(b); continue; }
				if (b.Terminal || b.Status == CommercialStatus.Draft && !b.AgreementId.HasValue) continue;
				var clock = Clock(b.Terms);
				if (b.Standing) { EvaluateAgreement(b, clock); continue; }
				if (b.Status == CommercialStatus.Purchasing)
				{
					Flag(b, null, "Paid checkout interrupted. Reconcile before reissuing.", CommercialStatus.Recovery);
					continue;
				}
				if (b.Status is CommercialStatus.Recovery or CommercialStatus.Disputed or CommercialStatus.AwaitingReview)
					continue;
				if (clock.Now >= b.Deadline) Cancel(null, b);
			}
			catch (CommercialRefusal refusal)
			{
				if (b.Note == refusal.Message || Find(b.Id)?.Revision != b.Revision) continue;
				try { Change(b with { Note = refusal.Message }, null, "Call blocked", refusal.Message); }
				catch (Exception error)
				{
					ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(error, $"Blocked commercial account #{b.Id}", false));
				}
			}
			catch (Exception error)
			{
				ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(error, $"Commercial account #{b.Id}", false));
			}
		}
	}
}
