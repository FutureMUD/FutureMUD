using Microsoft.EntityFrameworkCore;
using MudSharp.Character;
using MudSharp.Community;
using MudSharp.Database;
using MudSharp.Economy.Advances;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Lending;
using MudSharp.GameItems;
using MudSharp.TimeAndDate;

#nullable enable

namespace MudSharp.Economy.Commerce;

internal sealed partial class CommercialBoard
{
	internal static long Identity(ICharacter actor) => CharacterInstanceIdentityComparer.IdentityId(actor);

	internal bool Manager(ICharacter actor, CommercialTerms t) =>
		actor.IsAdministrator() || Represents(actor, t);

	internal bool Represents(ICharacter actor, CommercialTerms t) => t.PrincipalType switch
	{
		CommercialPrincipal.Character => Identity(actor) == t.PrincipalId,
		CommercialPrincipal.Shop => _world.Shops.Get(t.PrincipalId) is { } shop &&
		                            (shop.IsProprietor(actor) || shop.IsManager(actor)),
		CommercialPrincipal.Clan => t.AppointmentId.HasValue && actor.ClanMemberships.Any(x =>
			x.Clan.Id == t.PrincipalId && !x.IsArchivedMembership && x.Appointments.Any(a => a.Id == t.AppointmentId)),
		_ => false
	};

	internal void RequireEligible(ICharacter actor, CommercialTerms terms, bool newWork = true,
		MarketEnquiry? enquiry = null)
	{
		var id = Identity(actor);
		var representsShop = terms.PrincipalType == CommercialPrincipal.Shop
			? enquiry?.Represents(_world.Shops.Get(terms.PrincipalId)) : null;
		if (id <= 0 || actor is NPC.INPC || (representsShop ?? Represents(actor, terms)) ||
		    terms.RecipientId == id || terms.EligibleProgId is { } prog && _world.FutureProgs.Get(prog)?.ExecuteBool(actor) != true)
			throw new CommercialRefusal("You cannot represent both parties or undertake work outside the agreed authority.");
		if (terms.PrincipalType == CommercialPrincipal.Shop &&
		    (_world.Shops.Get(terms.PrincipalId) is not { } shop || shop.Currency.Id != terms.CurrencyId ||
		     !shop.IsTrading || terms.Funding == CommercialFunding.Advance && !shop.IsEmployee(actor) ||
		     Goods(terms) is not { } line || shop.CanShopProg?.ExecuteBool(actor, line.Item?.Id ?? 0L,
			     line.Item?.Tags.Select(x => x.Name)) == false))
			throw new CommercialRefusal("The buyer cannot authorise that work here.");
		if (!newWork) return;

		var standing = enquiry?.Standing(terms) ?? Relationship(terms, id);
		if (!standing.Clear || standing.Completed < terms.MinimumCompleted)
			throw new CommercialRefusal("You need a stronger or settled commercial record with this principal.");
		if (Live.Count(x => x.Accepted && x.AgentId == id && SamePrincipal(x.Terms, terms)) >= terms.MaxOutstanding)
			throw new CommercialRefusal("Finish your current obligations to this principal first.");
	}

	internal static bool SamePrincipal(CommercialTerms a, CommercialTerms b) =>
		a.PrincipalType == b.PrincipalType && a.PrincipalId == b.PrincipalId && a.CurrencyId == b.CurrencyId;

	internal static void Tender(ICharacter actor, ICurrency currency, decimal amount)
	{
		if (amount <= 0M || !LoanService.CanTender(actor, currency, amount))
			throw new CommercialRefusal("You need accessible coins and exact change.");
		var available = actor.Body.ExternalItems.RecursiveGetItems<ICurrencyPile>(true).ToList();
		var selected = currency.FindCurrency(available, amount);
		var tender = selected.Values.Sum(pile => pile.Sum(coin => coin.Key.Value * coin.Value));
		var change = currency.FindCoinsForAmount(tender - amount, out var exact);
		if (tender < amount || tender > amount && !exact || selected.Keys.Any(x =>
			    SpellOwnedItemValuePolicy.ContainsTemporaryValue(x.Parent) || InCustody(x.Parent)))
			throw new CommercialRefusal("You need ordinary coins and exact change.");
		LoanService.ApplyCashTender(actor, currency, available, selected, change);
	}

	private static void Pay(ICharacter actor, ICurrency currency, decimal amount)
	{
		if (amount == 0M) return;
		var coins = currency.FindCoinsForAmount(amount, out var exact);
		if (amount < 0M || !exact) throw new CommercialRefusal("The amount must be payable in exact coin.");
		LoanService.PrepareCashPayment(actor, currency, coins, "Your payment is on the ground here.");
	}

	private CommercialBook Fund(CommercialBook b, ICharacter? actor, decimal amount)
	{
		if (amount == 0M) return b;
		if (amount < 0M || !LoanService.GuardingSettlement)
			throw new InvalidOperationException("Invalid commercial reservation.");
		var t = b.Terms;
		var currency = Currency(t);
		if (t.Virtual)
		{
			if (t.PrincipalType != CommercialPrincipal.Clan || b.AgreementId == null || b.Standing)
				throw new CommercialRefusal("A virtual allotment requires a scheduled institutional call.");
		}
		else if (t.PrincipalType == CommercialPrincipal.Character)
		{
			if (actor == null || Identity(actor) != t.PrincipalId)
				throw new CommercialRefusal("The principal must put up the funds first.");
			Tender(actor, currency, amount);
		}
		else
		{
			var principal = Principal(t);
			if (principal is IShop shop && (currency.Id != shop.Currency.Id ||
			    !EmploymentFinanceService.CanFundSupply(shop, b.TaskId ?? Guid.Empty, amount)) ||
			    principal is IClan clan && VirtualCashLedger.Balance(clan, currency) <
			    amount + EmploymentFinanceService.ReservedForTasks(clan, currency))
				throw new CommercialRefusal("There is insufficient uncommitted working capital for that lot.");
			if (!VirtualCashLedger.Debit(principal, currency, amount, actor, null, "CommissionEscrow",
				    $"Reserve for {b.Reference}", null, Clock(t).Date, out var reason, null, b.Reference))
				throw new CommercialRefusal(reason);
		}

		return b with { Escrow = b.Escrow + amount };
	}

	private CommercialBook CreditPrincipal(CommercialBook b, ICharacter? actor, decimal amount, string operation)
	{
		if (amount < 0M) throw new InvalidOperationException("Invalid commercial credit.");
		if (amount == 0M || b.Terms.Virtual) return b;
		if (b.Terms.PrincipalType == CommercialPrincipal.Character)
			return b with { PrincipalDue = b.PrincipalDue + amount };
		VirtualCashLedger.Credit(Principal(b.Terms), Currency(b.Terms), amount, actor, actor,
			operation, $"Commercial account #{b.Id}", Clock(b.Terms).Date, null, b.Reference);
		return b;
	}

	private CommercialBook Release(CommercialBook b, ICharacter? actor) =>
		CreditPrincipal(b, actor, b.Escrow, "CommissionRelease") with { Escrow = 0M };

	internal string ResolveDiscovery(ICharacter actor, CommercialBook b, string reason)
	{
		if (b.KnowingMisrepresentation != true || !Manager(actor, b.Terms) || b.AgentId is not { } seller ||
		    seller == Identity(actor) || string.IsNullOrWhiteSpace(reason) || reason.Length > 200)
			throw new CommercialRefusal("A separate shop manager must give a reason to resolve a deliberate misrepresentation.");
		var key = $"resolved:{b.Id}";
		Post(actor, p =>
		{
			using var context = new FMDB();
			if (FMDB.Context.CommercialContracts.Any(x => x.Reference == key))
				throw new CommercialRefusal("That incident was already resolved.");
			Review(b.Terms, seller, s => s with { ResolvedMisrepresentations = s.ResolvedMisrepresentations + 1 });
			return p.Save(new CommercialBook { Reference = key, Terms = b.Terms, AgentId = seller,
				Status = CommercialStatus.Completed }, "Resolution", $"Incident #{b.Id}. {reason}", Clock(b.Terms).Now);
		});
		return "You lift this incident's hold on new work. The original evidence remains in the journal.";
	}

	internal string Withdraw(ICharacter actor, CommercialBook b)
	{
		var id = Identity(actor);
		var primary = b.Terms.PrincipalType == CommercialPrincipal.Character && b.Terms.PrincipalId == id;
		var agent = b.AgentId == id;
		var supplier = b.SupplierCharacterId == id;
		var amount = primary ? b.PrincipalDue : agent ? b.AgentDue : supplier ? b.SupplierDue : 0;
		if (amount <= 0M) throw new CommercialRefusal("There is no payment due to you on that account.");
		var currency = Currency(b.Terms);
		if (actor.Location.Id != b.Terms.Destination && actor.Location.Id != b.Terms.Pickup)
			throw new CommercialRefusal("Collect payment at the agreed pickup or delivery point.");
		Post(actor, p =>
		{
			Pay(actor, currency, amount);
			return p.Save(primary ? b with { PrincipalDue = 0 } : agent ? b with { AgentDue = 0 } :
				b with { SupplierDue = 0 }, "Collected", $"Withdrew {amount}", Clock(b.Terms).Now);
		});
		return $"You collect {currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}.";
	}

	private CommercialBook PayPresent(CommercialBook b, ICharacter? actor)
	{
		if (actor == null) return b;
		if (Identity(actor) == b.AgentId && b.AgentDue > 0M)
		{
			Pay(actor, Currency(b.Terms), b.AgentDue);
			return b with { AgentDue = 0M };
		}
		if (Identity(actor) == b.SupplierCharacterId && b.SupplierDue > 0M)
		{
			Pay(actor, Currency(b.Terms), b.SupplierDue);
			return b with { SupplierDue = 0M };
		}
		return b;
	}

	private decimal Fee(CommercialBook b, decimal net) =>
		b.Terms.Earned(net, b.Delivered, b.Terms.ByWeight ? (decimal)_world.UnitManager.BaseWeightToKilograms : 1M);

	// A principal may approve a reviewed sale or a pro-rata fee for an explicitly
	// divisible delivery on return of the balance. Only the unpaid part is due.
	private CommercialBook ReleaseEarned(CommercialBook b)
	{
		if (b.Delivered <= 0 || b.Terms.Work != CommercialWork.Sale &&
		    (b.Terms.Work != CommercialWork.Delivery || !b.Terms.Partial)) return b;
		var earned = Fee(b, b.Proceeds);
		var due = Math.Max(0M, earned - b.PaidFee);
		if (due > b.Escrow) throw new CommercialRefusal("The account cannot cover the earned fee.");
		return b with { AgentDue = b.AgentDue + due, Escrow = b.Escrow - due, PaidFee = b.PaidFee + due };
	}

	internal CommercialBook Resolve(CommercialBook b, ICharacter? actor, long now)
	{
		var t = b.Terms;
		if (b.Status == CommercialStatus.Completed || b.AgentId == null ||
		    b.Items.Length != 0 || b.Delivered + 1e-7 < t.Quantity)
			throw new CommercialRefusal("Complete the physical handover before settlement.");
		if (b.AdvanceId.HasValue)
		{
			switch (ReviewAdvance(b))
			{
				case AdvanceReview.Pending:
					throw new CommercialRefusal("Have the matching advance and receipt reviewed and accepted first.");
				case AdvanceReview.UnmatchedRestitution:
					throw new CommercialRefusal("The court settlement does not cover this receipt. The principal can dispute the account and settle the loss with a reason.");
				case AdvanceReview.Restored when actor is null || !Manager(actor, t):
					throw new CommercialRefusal("The principal must review the purchase after court restitution.");
			}
		}
		if (t.Work == CommercialWork.Sale)
		{
			if (t.Review) b = ReleaseEarned(b);
		}
		else
		{
			var net = t.Work switch
			{
				CommercialWork.Supply or CommercialWork.Brokerage => b.LockedPrice,
				CommercialWork.Purchase => b.Expense,
				_ => 0M
			};
			var charge = t.Work == CommercialWork.Purchase && t.Funding != CommercialFunding.Reimbursement ? 0M : net;
			var earned = Fee(b, net);
			if (charge + earned > b.Escrow || net + earned > t.TotalLimit)
				throw new CommercialRefusal("The remaining funds do not cover the settlement.");
			b = b with
			{
				Escrow = b.Escrow - charge - earned, PaidFee = earned,
				AgentDue = b.AgentDue + earned + (t.Work == CommercialWork.Brokerage ? 0 : charge),
				SupplierDue = b.SupplierDue + (t.Work == CommercialWork.Brokerage ? charge : 0)
			};
		}

		var completed = PayPresent(Release(b, actor), actor) with { Status = CommercialStatus.Completed, AtRisk = false };
		var late = (b.DeliveredAt ?? now) > b.Deadline;
		var value = t.Work switch
		{
			CommercialWork.Purchase => b.Expense,
			CommercialWork.Sale => b.Proceeds,
			CommercialWork.Delivery => b.PaidFee,
			_ => b.LockedPrice
		};
		foreach (var party in new[] { b.AgentId, b.SupplierCharacterId }.OfType<long>().Distinct())
			Review(t, party, s => s with { Completed = s.Completed + 1, OnTime = s.OnTime + (late ? 0 : 1),
				Late = s.Late + (late ? 1 : 0), Turnover = s.Turnover + value,
				Outstanding = Math.Max(0, s.Outstanding - (b.AtRisk && party == b.AgentId ? 1 : 0)) });
		if (t.CompletionProgId is { } prog && b.AgentId is { } contractor)
			LoanService.AfterCommit(() => _world.FutureProgs.Get(prog)?.Execute(_world.TryGetCharacter(contractor, true), b.Id));
		return completed;
	}

	internal enum AdvanceReview { Pending, Accepted, Restored, UnmatchedRestitution }

	internal static AdvanceReview ReviewAdvance(CommercialBook b)
	{
		using var context = new FMDB();
		var db = FMDB.Context;
		if (b.AdvanceId is not long advance || db.CommercialAdvances.AsNoTracking().SingleOrDefault(x =>
			    x.Id == advance && x.Closed && x.ShopId == b.Terms.PrincipalId &&
			    x.EmployeeId == b.AgentId && x.CurrencyId == b.Terms.CurrencyId) is not { } row)
			return AdvanceReview.Pending;

		var book = AdvanceBook.Load(row);
		var matches = db.CommercialCounterfoils.Any(x => x.AdvanceId == advance && x.SaleId == b.ReceiptId &&
			x.Amount == b.Expense && x.SupplierId == b.Terms.SupplierId);
		// A paid order closes the advance without rewriting a possibly false statement.
		// The original supplier record and the amount left for expenses must cover this lot.
		if (book.State == "Restored")
			return matches && book.Amount - book.Returned >= b.Expense
				? AdvanceReview.Restored : AdvanceReview.UnmatchedRestitution;

		return matches && book.State == "Accepted" &&
		       book.Lines.Any(x => x.Sale == b.ReceiptId && !x.Removed && x.Amount == b.Expense)
			? AdvanceReview.Accepted : AdvanceReview.Pending;
	}
}
