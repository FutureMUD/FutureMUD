using MudSharp.Character;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Shops;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Network;
using MudSharp.Server;

#nullable enable

namespace MudSharp.Economy.Commerce;

internal sealed partial class CommercialBoard
{
	private bool Online(long id) => _world.Connections.Any(x => x.State == ConnectionState.Open &&
		x.ControlPuppet?.Actor is { } actor && Identity(actor) == id);

	private static bool EmptyStore(IPermanentShop shop, EmploymentActiveTask task, IMerchandise goods)
	{
		if (task.ActionPlan.Steps[^1] is ShopStockTransferActionStep retail)
			return PerishableStock.ForUse(retail.TargetMerchandise) is null
				? !shop.StockedItems(retail.TargetMerchandise).Any()
				: PerishableStock.UnitsOnHand(shop, retail.TargetMerchandise) == 0;
		return shop.WorkshopRoom?.GameItems.Any(x => x.IsOwnedBy(shop) && goods.IsMerchandiseFor(x, true)) != true;
	}

	internal static bool Selected(Guid id, int percent) =>
		percent >= 100 || percent > 0 && BitConverter.ToUInt32(id.ToByteArray(), 0) % 100 < percent;

	private IEnumerable<CommercialBook> Candidates(EmploymentActiveTask task, PublicSupplyOffer offer, long now,
		ICharacter? reader = null, MarketEnquiry? enquiry = null)
	{
		var shop = (IPermanentShop)task.Employer;
		var readerId = reader is null ? (long?)null : Identity(reader);
		var purchase = (PurchaseActionStep)task.ActionPlan.Steps[2];
		var amount = purchase.CommodityWeight ?? purchase.Quantity ?? 0;
		foreach (var b in Live.Where(x => x.Standing && x.Status == CommercialStatus.Active &&
			         (!readerId.HasValue || x.AgentId == readerId) &&
			         x.Terms.PrincipalType == CommercialPrincipal.Shop && x.Terms.PrincipalId == shop.Id &&
			         x.Terms.IntervalDays == 0 && x.Terms.SupplierId == offer.SupplierShopId &&
			         x.Terms.MerchandiseId == offer.MerchandiseId && x.Terms.CurrencyId == offer.CurrencyId &&
			         x.Terms.Specification == offer.Specification && x.AgentId.HasValue &&
			         x.Terms.ByWeight == purchase.CommodityWeight.HasValue &&
			         Math.Abs(x.Terms.Quantity - amount) < 1e-7 && x.Ends > now &&
			         x.Terms.CalendarId == offer.CalendarId && x.Terms.ClockId == offer.ClockId))
		{
			var t = b.Terms;
			var clock = Clock(t);
			var current = b.Roll(now, clock.Day);
			if (t.PeriodQuantity < current.Ordered + amount ||
			    t.Allocation == CommercialAllocation.Allocated && !Selected(task.Id, t.AllocationPercent) ||
			    t.Availability == CommercialAvailability.Online && !Online(b.AgentId!.Value) ||
			    t.Emergency && Goods(t) is { } goods && EmptyStore(shop, task, goods) ||
			    Live.Count(x => !x.Terminal && x.AgreementId == b.Id) >= t.MaxOutstanding) continue;
			try
			{
				var lot = Narrow(t, Price(t), offer.AccountLimit);
				if (lot.TotalLimit > purchase.MaximumAmount!.Amount || lot.Reserve > t.PeriodBudget - current.Spent ||
				    !shop.ShopfrontRooms.Any(x => x.Id == lot.Destination) ||
				    !EmploymentFinanceService.CanFundSupply(shop, task.Id, lot.Reserve)) continue;
				var person = reader ?? _world.TryGetCharacter(b.AgentId!.Value, true);
				if (person == null || lot.Work == CommercialWork.Supply && Employed(shop, person)) continue;
				RequireEligible(person, lot, enquiry: enquiry);
			}
			catch (CommercialRefusal)
			{
				continue;
			}

			yield return b;
		}
	}

	private static bool Employed(IPermanentShop shop, ICharacter actor) =>
		shop.IsEmployee(actor) || shop.Employment.EmploymentContracts.Any(x =>
			x.Employee.Id == Identity(actor) && x.Status == EmploymentStatus.Active);

	// Only the actual authority for this lot counts towards the period's budget.
	internal static CommercialTerms Narrow(CommercialTerms t, decimal price, decimal authority)
	{
		if (t.Work == CommercialWork.Purchase)
		{
			price = Math.Min(price, authority);
			t = t with { Benchmark = Math.Min(t.Benchmark, price) };
		}
		return t with { SpendingLimit = price, TotalLimit = Math.Min(t.TotalLimit, price + t.MaximumFee) };
	}

	private readonly HashSet<EmploymentActiveTask> _priorities = [];
	private bool _prioritiesLoaded;

	internal static PublicSupplyOffer ReleasePriority(PublicSupplyOffer offer, long now)
	{
		if (offer.ClaimantId.HasValue || offer.PreferredUntil is not { } until || until <= now) return offer;
		return offer with { PriorityIds = null, PreferredUntil = null, Exclusive = false,
			OpenUntil = now + (offer.OpenUntil - until) };
	}

	private void RefreshPriorities()
	{
		if (!_prioritiesLoaded)
		{
			_priorities.UnionWith(_world.Shops.OfType<IPermanentShop>()
				.Where(x => x is not Shop { HasUnloadedEmployment: true, HadUnfinishedTasksAtStartup: false })
				.SelectMany(x => x.TaskBoard.ActiveTasks.OfType<EmploymentActiveTask>())
				.Where(x => x.Status == EmploymentTaskStatus.Pending && x.Provenance.PublicSupply?.PreferredUntil != null));
			_prioritiesLoaded = true;
		}

		foreach (var task in _priorities.ToArray())
		{
			try
			{
				var offer = task.Provenance.PublicSupply;
				if (task.Status != EmploymentTaskStatus.Pending || offer?.PreferredUntil == null ||
				    offer.ClaimantId.HasValue || offer.Released)
				{
					_priorities.Remove(task);
					continue;
				}
				var now = CommercialTime.From(((IShop)task.Employer).EconomicZone).Now;
				if (now < offer.PreferredUntil)
				{
					if (Candidates(task, offer, now).Any(x => offer.PriorityIds?.Contains(x.Id) == true)) continue;
					task.SetSupply(ReleasePriority(offer, now));
				}

				_priorities.Remove(task);
			}
			catch (Exception error)
			{
				ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(error, $"Commercial priority for {task.Id}", false));
			}
		}
	}

	internal PublicSupplyOffer Prioritise(EmploymentActiveTask task, PublicSupplyOffer offer, decimal cost, long now)
	{
		offer = offer with { AccountLimit = cost };
		var candidates = Candidates(task, offer, now).Where(x => x.Allocation != CommercialAllocation.Open).ToList();
		if (candidates.Count == 0) return offer;
		var exclusive = candidates.Any(x => x.Allocation == CommercialAllocation.Exclusive);
		if (exclusive) candidates.RemoveAll(x => x.Allocation != CommercialAllocation.Exclusive);
		var clock = Clock(candidates[0].Terms);
		var priority = exclusive ? candidates.Max(x => x.Ends) :
			candidates.Max(x => Math.Min(x.Ends, now + x.Terms.PriorityMinutes * clock.Minute));
		_priorities.Add(task);
		return offer with
		{
			PriorityIds = candidates.Select(x => x.Id).ToArray(), Exclusive = exclusive,
			PreferredUntil = priority, OpenUntil = priority + candidates.Max(x => x.Terms.PublicMinutes) * clock.Minute
		};
	}

	internal static bool Visible(ICharacter actor, EmploymentActiveTask task, MarketEnquiry? enquiry = null)
	{
		var offer = task.Provenance.PublicSupply!;
		if (offer.ClaimantId.HasValue) return offer.ClaimantId == Identity(actor);
		if (!offer.PreferredUntil.HasValue || !Enabled(actor.Gameworld)) return true;
		var board = For(actor.Gameworld);
		var now = CommercialTime.From(((IShop)task.Employer).EconomicZone).Now;
		return now >= offer.PreferredUntil || board.Candidates(task, offer, now, actor, enquiry)
			.Any(x => offer.PriorityIds?.Contains(x.Id) == true);
	}

	private IEnumerable<CommercialBook> Applicable(ICharacter actor, EmploymentActiveTask task, PublicSupplyOffer offer,
		long now, MarketEnquiry? enquiry = null)
	{
		return Candidates(task, offer, now, actor, enquiry).Where(x =>
			offer.PreferredUntil == null || now >= offer.PreferredUntil || offer.PriorityIds?.Contains(x.Id) == true);
	}

	internal string DescribeOrder(ICharacter actor, EmploymentActiveTask task, string description)
	{
		var offer = task.Provenance.PublicSupply!;
		var shop = (IPermanentShop)task.Employer;
		var reference = task.Id.ToString("N")[..8];
		var now = CommercialTime.From(shop.EconomicZone).Now;
		var priority = now < offer.PreferredUntil;
		var until = priority ? offer with { OpenUntil = offer.PreferredUntil!.Value } : offer;
		var result = new StringBuilder($"{reference.ColourCommand()}  {shop.Name.ColourName()} needs {description}. ");
		result.Append($"{(priority ? "First refusal" : "Open")} until {PublicSupply.DescribeDeadline(shop, until, actor)}.");
		string Money(decimal amount) => shop.Currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue();
		var signed = Applicable(actor, task, offer, now).ToList();
		var supplier = signed.FirstOrDefault(x => x.Work == CommercialWork.Supply);
		var agency = signed.FirstOrDefault(x => x.Work == CommercialWork.Purchase);
		if (supplier != null || !priority && !Employed(shop, actor))
		{
			var price = supplier == null ? offer.Payment : Price(supplier.Terms);
			result.Append($"\n  {($"orders claim {reference}").ColourCommand()} · supply for {Money(price)}");
			if (supplier != null) result.Append($" under agreement #{supplier.Id}");
			if (FreshnessRequirement.Combine(supplier?.Terms.Freshness, task.Provenance.PurchaseFreshness) is { } supply)
				result.Append($" · {PerishableStock.Describe(supply, actor)}");
			result.Append($" · {(supplier?.Terms.DeliveryMinutes ?? offer.ClaimMinutes).ToString("N0", actor)} game minutes.");
		}
		if (agency != null || !priority)
		{
			var t = agency?.Terms;
			var fee = t?.Fee ?? offer.Payment - offer.AccountLimit;
			result.Append($"\n  {($"commission accept {reference}").ColourCommand()} · " +
			              $"{(t?.Funding ?? CommercialFunding.Account).DescribeEnum()} purchase, fee {Money(fee)}");
			if (t != null) result.Append($" up to {Money(t.MaximumFee)} under agreement #{agency!.Id}");
			if (FreshnessRequirement.Combine(t?.Freshness, task.Provenance.PurchaseFreshness) is { } agencyRule)
				result.Append($" · {PerishableStock.Describe(agencyRule, actor)}");
			result.Append($" · {(t?.DeliveryMinutes ?? offer.ClaimMinutes).ToString("N0", actor)} game minutes.");
		}
		return result.ToString();
	}

	// Discovery may inspect the terms from a published site. Only TakeOrder may accept them, at the buyer.
	private (CommercialTerms Terms, CommercialBook? Selected, decimal Price, CommercialTime Time)
		QuoteOrder(ICharacter actor, EmploymentActiveTask task, bool agency, MarketEnquiry? enquiry = null)
	{
		var offer = task.Provenance.PublicSupply!;
		var shop = (IPermanentShop)task.Employer;
		if (!PublicSupply.Held(task) || offer.ClaimantId.HasValue || offer.CommissionId.HasValue || !Visible(actor, task, enquiry) ||
		    !shop.IsTrading || shop.Currency.Id != offer.CurrencyId || !EmploymentApprovalPolicy.CanExecute(task, out _) ||
		    !PublicSupply.Needed(task) || PublicSupply.Line(task) is not { } line ||
		    !shop.ShopfrontRooms.Any())
			throw new CommercialRefusal("The buyer can no longer offer that work.");
		var time = CommercialTime.From(shop.EconomicZone);
		var kind = agency ? CommercialWork.Purchase : CommercialWork.Supply;
		var selected = Applicable(actor, task, offer, time.Now, enquiry).FirstOrDefault(x => x.Work == kind);
		if (offer.PreferredUntil > time.Now && selected == null)
			throw new CommercialRefusal("This is a first-refusal offer. Use the method in your agreement.");
		if (!agency && Employed(shop, actor))
			throw new CommercialRefusal("Employees may use a purchasing commission instead of selling to their employer.");
		if (agency && offer.AccountLimit is not > 0M)
			throw new CommercialRefusal("This order provides independent supply terms only.");
		var step = (PurchaseActionStep)task.ActionPlan.Steps[2];
		var cap = step.MaximumAmount!.Amount;
		var fee = agency ? offer.Payment - offer.AccountLimit : 0;
		var limit = agency ? offer.AccountLimit : offer.Payment;
		var terms = selected?.Terms ?? new CommercialTerms
		{
			PrincipalType = CommercialPrincipal.Shop, PrincipalId = shop.Id, CurrencyId = offer.CurrencyId,
			ZoneId = shop.EconomicZone.Id, ClockId = offer.ClockId, CalendarId = offer.CalendarId,
			Work = kind, Description = line.Name, SupplierId = line.Shop.Id, MerchandiseId = line.Id,
			Specification = offer.Specification!, Pickup = ((IPermanentShop)line.Shop).ShopfrontRooms.First().Id,
			Destination = shop.ShopfrontRooms.First().Id,
			ByWeight = step.CommodityWeight.HasValue, Quantity = step.CommodityWeight ?? step.Quantity ?? 0,
			Pricing = agency ? CommercialPricing.CostPlus : CommercialPricing.Fixed,
			Funding = agency ? CommercialFunding.Account : CommercialFunding.Independent,
			SpendingLimit = limit, Price = limit, MaximumFee = fee, Fee = fee, TotalLimit = offer.Payment,
			DeliveryMinutes = offer.ClaimMinutes, MaxOutstanding = 4
		};
		terms = terms with { Freshness = FreshnessRequirement.Combine(terms.Freshness, task.Provenance.PurchaseFreshness) };
		// A standing ceiling does not increase a manager's authority for this particular purchase.
		// Hold only the locked bid or the actual approved account limit and its fee.
		var price = Price(terms);
		if (selected != null)
		{
			terms = Narrow(terms, price, offer.AccountLimit);
			price = terms.SpendingLimit;
		}
		if (terms.Validate(false) is { } invalid) throw new CommercialRefusal(invalid);
		if (terms.Reserve > cap || terms.TotalLimit > cap || terms.Funding == CommercialFunding.Advance ||
		    !shop.ShopfrontRooms.Any(x => x.Id == terms.Destination) || terms.RecipientId.HasValue)
			throw new CommercialRefusal("The agreement exceeds the buyer's current purchase authority.");
		RequireEligible(actor, terms, enquiry: enquiry);
		return (terms, selected, price, time);
	}

	internal string TakeOrder(ICharacter actor, EmploymentActiveTask task, bool agency)
	{
		var offer = task.Provenance.PublicSupply!;
		var shop = (IPermanentShop)task.Employer;
		if (!shop.ShopfrontRooms.Any(x => x.Zone == actor.Location.Zone))
			throw new CommercialRefusal("The buyer can no longer offer that work.");
		var id = Identity(actor);
		var (terms, selected, price, time) = QuoteOrder(actor, task, agency);
		var book = new CommercialBook
		{
			Terms = terms, AcceptedTerms = terms, AgentId = id, AgreementId = selected?.Id,
			TaskId = task.Id, LockedPrice = price, Status = CommercialStatus.Accepted,
			Reference = $"task:{task.Id:N}", Starts = time.Now, Deadline = time.Now + terms.DeliveryMinutes * time.Minute
		};
		var accepted = Post(actor, p =>
		{
			if (task.Provenance.PublicSupply != offer || !PublicSupply.Held(task) || !PublicSupply.Needed(task))
				throw new CommercialRefusal("This order has changed. Check it again.");
			if (selected != null)
				p.Save(selected.Allocate(terms, time.Now, time.Day), "Called", book.Reference, time.Now);
			var recorded = p.Save(Fund(book, actor, terms.Reserve), "Accepted", book.Reference, time.Now);
			task.SetSupply(offer with { CommissionId = recorded.Id, ClaimantId = id, ClaimedUntil = book.Deadline });
			return recorded;
		});
		return $"Commission #{accepted.Id} accepted. Deliver to {shop.Name.ColourName()} by " +
		       $"{PublicSupply.DescribeDeadline(shop, task.Provenance.PublicSupply!, actor)}. " +
		       $"Use {($"commission show {accepted.Id}").ColourCommand()} for the locked terms.";
	}

	private EmploymentActiveTask RequireTask(CommercialBook b, bool spending)
	{
		if (_world.Shops.Get(b.Terms.PrincipalId) is not IPermanentShop buyer ||
		    buyer.TaskBoard.ActiveTasks.OfType<EmploymentActiveTask>().FirstOrDefault(x => x.Id == b.TaskId) is not { } task ||
		    task.Status != EmploymentTaskStatus.Pending || task.Provenance.PublicSupply?.CommissionId != b.Id ||
		    buyer.Currency.Id != b.Terms.CurrencyId || PublicSupply.Line(task) == null ||
		    spending && (!buyer.IsTrading || !EmploymentApprovalPolicy.CanExecute(task, out _) ||
		                 !PublicSupply.AcceptsDelivery(task, b.Terms.Destination) || !PublicSupply.Needed(task)))
			throw new CommercialRefusal("The underlying business requirement has changed. Ask the principal to reconcile it.");
		return task;
	}

	private static void CompleteTask(EmploymentActiveTask task, CommercialBook b, long item, ICharacter actor)
	{
		task.SetSupply(task.Provenance.PublicSupply! with { DeliveredItemId = item });
		((IShop)task.Employer).EmploymentRegister.Record(EmploymentRegisterEntryType.ActiveTaskCompleted, actor,
			$"Commission #{b.Id} completed order {task.Id:N}.", task.CorrelationId);
	}

	private void ReleaseTask(CommercialBook b)
	{
		if (b.TaskId == null || b.Delivered + 1e-7 >= b.Terms.Quantity) return;
		var task = RequireTask(b, false);
		var spent = b.Terms.Freshness is not null && b.Expense > 0;
		task.SetSupply(task.Provenance.PublicSupply! with { Released = true, CommissionId = null }, retire: spent);
		if (spent)
			((IShop)task.Employer).EmploymentRegister.Record(EmploymentRegisterEntryType.ActiveTaskCancelled, null,
				$"Commission #{b.Id} reconciled a paid shortfall. Order {task.Id:N} cannot be spent again.", task.CorrelationId);
	}

	internal string OrderAction(ICharacter actor, EmploymentActiveTask task, string action, IGameItem? item)
	{
		if (action == "claim") return TakeOrder(actor, task, false);
		if (task.Provenance.PublicSupply?.CommissionId is not { } id || Find(id) is not { } b || b.AgentId != Identity(actor))
			throw new CommercialRefusal("There is no commission for you on this order.");
		return action switch
		{
			"release" => Cancel(actor, b, true),
			"deliver" when item != null => Deliver(actor, b, [item]),
			_ => $"Use {($"commission show {id}").ColourCommand()} to manage that commission."
		};
	}
}
