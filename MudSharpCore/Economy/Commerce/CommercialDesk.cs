using Microsoft.EntityFrameworkCore;
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Economy.Advances;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Lending;
using MudSharp.Framework.Units;
using MudSharp.GameItems;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

#nullable enable

namespace MudSharp.Economy.Commerce;

internal sealed partial class CommercialDesk(ICharacter actor, bool standing)
{
	private readonly CommercialBoard _board = CommercialBoard.For(actor.Gameworld);
	private readonly long _id = CommercialBoard.Identity(actor);
	private string Command => standing ? "agreement" : "commission";
	private string Amount(CommercialTerms t, decimal amount) =>
		_board.Currency(t).Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue();
	private string Quantity(CommercialTerms t, double quantity) =>
		(t.ByWeight ? actor.Gameworld.UnitManager.DescribeExact(quantity, UnitType.Mass, actor) :
			quantity.ToString("N0", actor) + " x").ColourValue();
	private string Person(long? id) => id is { } who ? who == _id ? "you" : $"#{who.ToString("N0", actor)}" : "unassigned";
	private string Date(CommercialTerms t, long ticks)
	{
		var zone = actor.Gameworld.EconomicZones.Get(t.ZoneId) ?? throw new CommercialRefusal("The economic zone is unavailable.");
		var instant = new MudInstant(MudInstant.CurrentEpoch, ticks, t.CalendarId, t.ClockId);
		return instant.ToMudDateTime(zone.FinancialPeriodReferenceCalendar, zone.FinancialPeriodReferenceClock,
			zone.FinancialPeriodTimezone).ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short).ColourValue();
	}

	private bool Party(CommercialBook b) => _board.Manager(actor, b.Terms) || b.AgentId == _id ||
		b.InvitedId == _id || b.ProposerId == _id || b.Bidder == _id || b.SupplierCharacterId == _id ||
		b.Terms.RecipientId == _id;

	private string Summary(CommercialBook b)
	{
		var t = b.Counter ?? b.Terms;
		if (b.KnowingMisrepresentation.HasValue || b.Reference.StartsWith("resolved:", StringComparison.Ordinal))
			return $"#{b.Id} {_board.Principal(t).Name.ColourName()} · {t.Description} · " +
				(b.KnowingMisrepresentation switch { true => "Knowing", false => "Unwitting", _ => "Resolved" });
		var price = b.LockedPrice > 0 ? b.LockedPrice : t.Pricing == CommercialPricing.Fixed ? t.Price : t.SpendingLimit;
		var principal = t.PrincipalType == CommercialPrincipal.Character ? $"Private principal {Person(t.PrincipalId)}" :
			_board.Principal(t).Name;
		return $"#{b.Id.ToString(actor).ColourCommand()} {principal.ColourName()} · {b.Work.DescribeEnum()} " +
		       $"{Quantity(t, t.Quantity)} {t.Description} · {b.Status.DescribeEnum().ColourName()} · " +
		       $"{(t.Work == CommercialWork.Delivery ? "Fee" : b.LockedPrice > 0 ? "Price" : "Limit")} " +
		       $"{Amount(t, t.Work == CommercialWork.Delivery ? t.MaximumFee : price)}";
	}

	internal string List(bool publicOnly)
	{
		var rows = _board.Live.Where(x => x.Standing == standing &&
			    (publicOnly ? _board.OfferedTo(x, actor) : Party(x)))
			.OrderBy(x => x.Id).Select(Summary).ToArray();
		return rows.Length == 0 ? $"There are no matching {Command}s." :
			string.Join("\n", rows) + $"\nUse {($"{Command} show <id>").ColourCommand()} for terms.";
	}

	private string Show(CommercialBook b)
	{
		var t = b.Counter ?? b.Terms;
		if (b.KnowingMisrepresentation.HasValue || b.Reference.StartsWith("resolved:", StringComparison.Ordinal))
			return $"{Summary(b)}\n{History(b.Id)}";
		var sb = new StringBuilder(Summary(b));
		sb.AppendLine();
		var line = _board.Goods(t);
		if (t.Freshness is not null) sb.AppendLine($"Required on delivery: {PerishableStock.Describe(t.Freshness, actor)}.");
		sb.AppendLine($"Source {line?.Shop.Name.ColourName() ?? "unset"} · {line?.ListDescription ?? "no current match"}");
		sb.AppendLine($"Collection {actor.Gameworld.Rooms.Get(t.Pickup)?.HowSeen(actor).ColourName()}");
		sb.AppendLine($"Destination {actor.Gameworld.Rooms.Get(t.Destination)?.HowSeen(actor).ColourName()}" +
		              (t.RecipientId.HasValue ? $" · hand to {Person(t.RecipientId)}" : ""));
		sb.AppendLine($"Funding {t.Funding.DescribeEnum()} · {t.Pricing.DescribeEnum()} {t.Premium.ToString("+0.##%;-0.##%;0%", actor)} · " +
		              $"floor {Amount(t, t.Floor)} · ceiling {Amount(t, t.SpendingLimit)} · total cap {Amount(t, t.TotalLimit)}");
		sb.AppendLine($"Fee {Amount(t, t.Fee)} plus {Amount(t, t.PerUnit)} per {(t.ByWeight ? "kg" : "unit")}, " +
		              $"{t.Percentage.ToString("P1", actor)} of net, {t.Share.ToString("P1", actor)} of " +
		              $"{(t.Work == CommercialWork.Sale ? "surplus" : "savings")} against {Amount(t, t.Benchmark)}. Maximum {Amount(t, t.MaximumFee)}.");
		sb.AppendLine($"Delivery window {t.DeliveryMinutes.ToString("N0", actor)} game minutes · partial {t.Partial.ToColouredString()} · " +
		              $"review {t.Review.ToColouredString()} · minimum completions {t.MinimumCompleted.ToString("N0", actor)}");
		if (t.WarrantId.HasValue) sb.AppendLine($"Carry the warrant #{t.WarrantId} when buying.");
		if (t.Disposition != CommercialDisposition.Physical || t.Virtual)
			sb.AppendLine($"Institutional treatment {t.Disposition.DescribeEnum()} · physical share {Quantity(t, t.Keep)} · virtual budget {t.Virtual.ToColouredString()}");
		if (b.Standing)
		{
			sb.AppendLine($"{t.DurationDays.ToString("N0", actor)} days · " +
			              (t.IntervalDays == 0 ? "shop requirements" : $"every {t.IntervalDays.ToString("N0", actor)} days") +
			              $" · {Quantity(t, t.PeriodQuantity)} or {Amount(t, t.PeriodBudget)} per {t.PeriodDays.ToString("N0", actor)} days");
			sb.AppendLine($"{t.Allocation.DescribeEnum()} ({t.AllocationPercent.ToString("N0", actor)}%) · {t.Availability.DescribeEnum()} · " +
			              $"priority {t.PriorityMinutes} then public {t.PublicMinutes} game minutes · emergency bypass {t.Emergency.ToColouredString()}");
			sb.AppendLine($"Automatic terms {t.Automatic.ToColouredString()} · renewable {t.Renewable.ToColouredString()} · " +
			              $"concurrent work {t.MaxOutstanding} · supplier places {t.MaxSuppliers}");
			if (b.Status != CommercialStatus.Draft)
			{
				sb.AppendLine($"Term ends {Date(t, b.Ends)}." + (t.IntervalDays == 0 ? "" : $" Next call {Date(t, b.NextCall)}."));
				if (b.Status == CommercialStatus.Active && t.IntervalDays > 0)
					sb.AppendLine("Scheduled calls bind the signed contractor even when offline.");
			}
		}
		else if (b.Status != CommercialStatus.Draft)
		{
			sb.AppendLine($"Deadline {Date(t, b.Deadline)} · delivered {Quantity(t, b.Delivered)}" +
			              (b.AgreementId.HasValue ? $" · agreement #{b.AgreementId}" : ""));
			if (b.AgentId.HasValue) sb.AppendLine($"Locked amount {Amount(t, b.LockedPrice)} · agent {Person(b.AgentId)}");
			else if (!b.Terminal && t.Work != CommercialWork.Delivery)
			{
				try { sb.AppendLine($"Current quote {Amount(t, _board.Price(t))}. The amount locks on acceptance."); }
				catch (CommercialRefusal failure) { sb.AppendLine(failure.Message.ColourError()); }
			}
		}

		if (Party(b))
		{
			if (b.Bidder.HasValue)
				sb.AppendLine($"Pending transaction with {Person(b.Bidder)} for {Amount(t, b.Bid)} · {string.Join(", ", b.BidItems.Select(x => $"#{x}"))}");
			if (b.AdvanceId.HasValue) sb.AppendLine($"Advance #{b.AdvanceId} must also be reconciled.");
			if (b.ReceiptId.HasValue || b.EvidenceSale.HasValue) sb.AppendLine($"Sale #{b.ReceiptId ?? b.EvidenceSale}");
			if (b.Items.Length > 0) sb.AppendLine($"Entrusted items {string.Join(", ", b.Items.Select(x => $"#{x}"))}");
			sb.AppendLine($"Reserved {Amount(t, b.Escrow)} · purchases {Amount(t, b.Expense)} · sales {Amount(t, b.Proceeds)} · fees {Amount(t, b.PaidFee)}");
			sb.AppendLine($"To collect · principal {Amount(t, b.PrincipalDue)} · agent {Amount(t, b.AgentDue)} · supplier {Amount(t, b.SupplierDue)}");
			if (b.Standing)
			{
				var time = _board.Clock(t);
				var current = b.Roll(time.Now, time.Day);
				sb.AppendLine($"Period commitments {Quantity(t, current.Ordered)} / {Amount(t, current.Spent)} · reserve stock {Quantity(t, b.Stockpile)}");
			}
			if (b.Note.Length > 0) sb.AppendLine(b.Note.ColourError());
			if (actor.IsAdministrator() || _board.Represents(actor, t))
				sb.AppendLine($"Approval prog #{t.EligibleProgId ?? 0} · completion prog #{t.CompletionProgId ?? 0} · appointment #{t.AppointmentId ?? 0}");
		}
		return sb.ToString();
	}

	private string History(long? id)
	{
		using var context = new FMDB();
		var db = FMDB.Context;
		if (id == null)
		{
			var rows = db.CommercialContracts.AsNoTracking().Where(x => x.Standing == standing &&
					(x.AgentId == _id || x.PrincipalType == (int)CommercialPrincipal.Character && x.PrincipalId == _id))
				.OrderByDescending(x => x.Id).Take(40).ToList();
			return rows.Count == 0 ? "No accounts in your name." :
				string.Join("\n", rows.Select(x => Summary(CommercialDocument.Decode<CommercialBook>(x.Definition))));
		}
		var events = db.CommercialJournal.AsNoTracking().Where(x => x.ContractId == id.Value)
			.OrderByDescending(x => x.Revision).Take(40).ToList();
		return string.Join("\n", events.Select(x =>
		{
			using var detail = System.Text.Json.JsonDocument.Parse(x.Detail);
			return $"#{x.Revision} {x.Event.ColourName()} · {(x.ActorId == 0 ? "system" : Person(x.ActorId))} · {detail.RootElement.GetProperty("detail").GetString()}";
		}));
	}

	private string Relationship(CommercialBook b, StringStack args)
	{
		var t = b.Terms;
		var id = _id;
		if (!args.IsFinished)
		{
			if (!_board.Manager(actor, t)) throw new CommercialRefusal("You may check only your own dealings here.");
			id = args.PeekSpeech().EqualTo("agent") && b.AgentId.HasValue ? b.AgentId.Value :
				CommercialBoard.Identity(Other(args));
		}
		var s = CommercialBoard.Relationship(t, id);
		using var context = new FMDB();
		var db = FMDB.Context;
		var advances = t.PrincipalType == CommercialPrincipal.Shop
			? db.CommercialAdvances.AsNoTracking().Count(x => x.EmployeeId == id && x.ShopId == t.PrincipalId && !x.Closed)
			: 0;
		var incidents = "";
		if (s.Deliberate > s.ResolvedMisrepresentations)
		{
			var unresolved = db.CommercialContracts.AsNoTracking().Where(x => x.PrincipalType == (int)t.PrincipalType &&
				x.PrincipalId == t.PrincipalId && x.AgentId == id && x.Reference.StartsWith("discovery:") &&
				!db.CommercialContracts.Any(y => y.Reference == "resolved:" + x.Id))
				.OrderByDescending(x => x.Id)
				.Select(x => x.Definition)
				.AsEnumerable()
				.Select(CommercialDocument.Decode<CommercialBook>)
				.Where(x => x.KnowingMisrepresentation == true && x.Terms.CurrencyId == t.CurrencyId)
				.Take(10).Select(x => $"#{x.Id}").ToArray();
			if (unresolved.Length > 0)
				incidents = $"\nOutstanding incidents {unresolved.ListToString()}. See {"commission history <id>".ColourCommand()}.";
		}
		return $"Commercial standing with {_board.Principal(t).Name.ColourName()} · {s.Description.ColourValue()}\n" +
		       $"Completed {s.Completed}, on time {s.OnTime}, late {s.Late}, abandoned {s.Abandoned}, rejected {s.Rejected}.\n" +
		       $"Disputed {s.Disputed}, unresolved {s.Outstanding}, open advances {advances}. Turnover {Amount(t, s.Turnover)}.\n" +
		       $"Undisclosed imitations · known {s.Deliberate}, resolved {s.ResolvedMisrepresentations}, unwitting {s.Unwitting}.{incidents}";
	}

	private ICharacter Other(StringStack args) => actor.TargetActor(args.PopSpeech()) ??
		throw new CommercialRefusal("Choose someone present here.");

	private static IGameItem HeldItem(ICharacter holder, string target)
	{
		var item = long.TryParse(target.TrimStart('#'), out var id)
			? holder.Body.HeldItems.FirstOrDefault(x => x.Id == id) : holder.TargetHeldItem(target);
		return item ?? throw new CommercialRefusal("Name a held item or use its item number.");
	}

	internal static (IGameItem Item, bool Disclosed) ReadConsignmentSale(ICharacter seller, StringStack args)
	{
		if (args.IsFinished) throw new CommercialRefusal("Specify the held item to sell.");
		var item = HeldItem(seller, args.PopSpeech());
		if (args.IsFinished) return (item, false);
		if (!seller.Gameworld.GetStaticBool("AppraisalEnabled"))
			throw new CommercialRefusal("Specify one held item to sell.");
		if (!args.PopSpeech().EqualTo("disclosed") || !args.IsFinished)
			throw new CommercialRefusal("Use COMMISSION SELL <id> <item> [disclosed].");
		return (item, true);
	}

	private IGameItem[] Held(StringStack args)
	{
		var items = new List<IGameItem>();
		while (!args.IsFinished)
		{
			var item = HeldItem(actor, args.PopSpeech());
			if (items.Contains(item)) throw new CommercialRefusal("Name distinct held items or use their item numbers.");
			items.Add(item);
		}
		if (items.Count == 0) throw new CommercialRefusal("Specify the held item or items.");
		return items.ToArray();
	}

	internal string Run(StringStack args)
	{
		if (_id <= 0 || actor.Location == null || actor is NPC.INPC) return "Use a permanent player identity at a place of business.";
		if (LoanService.GuardingSettlement) return "Finish the current transaction first.";
		var action = args.IsFinished ? "list" : args.PopSpeech().ToLowerInvariant();
		if (action is "list" or "open") return List(action == "open");
		if (action == "new") return New(args);
		if (action == "templates") return string.Join(", ", Templates().Select(x => x.Name.ColourCommand()));
		if (action == "history" && args.IsFinished) return History(null);
		var token = args.PopSpeech();
		var key = token.TrimStart('#');
		if (!standing && action == "accept" && token.Length == 8 && key.Length == 8)
		{
			var tasks = actor.Gameworld.Shops.OfType<IPermanentShop>()
				.Where(x => x.ShopfrontRooms.Any(room => room.Zone == actor.Location.Zone))
				.SelectMany(x => x.TaskBoard.ActiveTasks.OfType<EmploymentActiveTask>())
				.Where(x => x.Id.ToString("N")[..8].EqualTo(key) && PublicSupply.Held(x) && CommercialBoard.Visible(actor, x))
				.Take(2).ToList();
			if (tasks.Count == 1) return _board.TakeOrder(actor, tasks[0], true);
			if (tasks.Count > 1) return "That reference matches multiple orders.";
		}
		if (!long.TryParse(key, out var id) || id <= 0 || _board.History(id) is not { } b || b.Standing != standing ||
		    !Party(b) && !_board.OfferedTo(b, actor)) return $"No such {Command} is available to you.";
		if (action is "show" or "inspect") return Show(b);
		if (action == "standing") return Relationship(b, args);
		if (action is "accept" or "sign") return _board.Accept(actor, b);
		if (action == "propose" && standing || action == "counter" && standing)
			return _board.Negotiate(actor, b, Rate(args), Number(args), action == "counter");
		if (!Party(b)) return "You are not a party to this account.";
		if (action == "history") return History(id);
		if (!standing && action == "resolve") return _board.ResolveDiscovery(actor, b, args.SafeRemainingArgument);
		if (b.Terminal && action != "withdraw") return "That account is closed.";
		if (action == "set") return Set(b, args);
		if (action == "publish") return _board.Publish(actor, b, null);
		if (action == "offer") return _board.Publish(actor, b, Other(args));
		if (action == "cancel") return _board.Cancel(actor, b);
		if (action == "surrender") return _board.Cancel(actor, b, true);
		if (action == "withdraw") return _board.Withdraw(actor, b);
		if (action == "decline" && (b.InvitedId == _id || b.ProposerId == _id) &&
		    b.Status is CommercialStatus.Offered or CommercialStatus.Negotiating)
			return _board.Decline(actor, b);
		if (standing)
			return action switch
			{
				"renew" => _board.Renew(actor, b),
				"call" => $"You issue commission #{_board.IssueCall(b, _board.Clock(b.Terms), actor, true).Id}.",
				"fund" => _board.Replenish(actor, b, Money(b.Terms, args)),
				_ => "See HELP AGREEMENT for the available actions."
			};
		if (action == "sell")
		{
			var (item, disclosed) = ReadConsignmentSale(actor, args);
			return _board.Sell(actor, b, item, disclosed);
		}

		return action switch
		{
			"buy" when args.IsFinished => _board.Buy(actor, b),
			"buy" => "Use COMMISSION BUY <id>. The signed terms specify the exact goods and quantity.",
			"receipt" => _board.Receipt(actor, b, Long(args)),
			"advance" => _board.Draw(actor, b),
			"lodge" => _board.Lodge(actor, b, Held(args)),
			"collect" => _board.Collect(actor, b),
			"deliver" => _board.Deliver(actor, b, Held(args)),
			"return" => _board.Return(actor, b, Held(args)),
			"bid" => _board.OfferSale(actor, b, Other(args), Money(b.Terms, args), Held(args)),
			"propose" => _board.Introduce(actor, b, Other(args), Money(b.Terms, args)),
			"agree" => _board.Agree(actor, b),
			"dispute" or "reject" => _board.Dispute(actor, b, args.SafeRemainingArgument, action == "reject"),
			"approve" or "settle" => _board.Settle(actor, b, args.SafeRemainingArgument),
			_ => "See HELP COMMISSION for the available actions."
		};
	}
}
