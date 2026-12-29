using MudSharp.Character;
using MudSharp.Body.Traits;

#nullable enable

namespace MudSharp.Economy.Commerce;

internal sealed partial class CommercialBoard
{
	private static bool SameScope(CommercialTerms a, CommercialTerms b) => SamePrincipal(a, b) &&
		a.SupplierId == b.SupplierId && a.MerchandiseId == b.MerchandiseId && a.IntervalDays == b.IntervalDays;

	internal string Negotiate(ICharacter actor, CommercialBook b, decimal premium, int days, bool counter)
	{
		if (!b.Standing || b.AgentId.HasValue || b.Status is not (CommercialStatus.Published or CommercialStatus.Offered or CommercialStatus.Negotiating))
			throw new CommercialRefusal("Negotiate an open agreement before signing it.");
		if (counter ? !Manager(actor, b.Terms) || b.Status != CommercialStatus.Negotiating :
		    !OfferedTo(b, actor) || b.ProposerId.HasValue)
			throw new CommercialRefusal("There is no such negotiation available to you.");
		var t = b.Terms;
		if (days < 1 || days > t.DurationDays || days < t.IntervalDays || premium is <= -1 or > 10 ||
		    t.Pricing is not (CommercialPricing.Posted or CommercialPricing.Market) && premium != t.Premium)
			throw new CommercialRefusal("Propose a term within the permitted duration and a valid market or posted premium.");
		var terms = t with { Premium = premium, DurationDays = days };
		if (counter)
		{
			if (terms.Validate(true) is { } error) throw new CommercialRefusal(error);
			Change(b with { Counter = terms, Status = CommercialStatus.Offered, InvitedId = b.ProposerId }, actor,
				"Counteroffer", $"Premium {premium:P2} for {days} days.");
			return "Your counteroffer awaits the other party's signature.";
		}

		RequireEligible(actor, t);
		var automatic = t.Automatic;
		if (automatic)
		{
			var relationship = Relationship(t, Identity(actor));
			var skill = t.HaggleId is { } trait && _world.Traits.Get(trait) is { } definition
				? actor.TraitValue(definition) : 0;
			var limit = NegotiablePremium(t, relationship, skill);
			if (premium > limit) terms = terms with { Premium = limit };
		}

		var id = Identity(actor);
		if (Live.Any(x => x.PolicyId == b.Id && !x.Terminal && (x.AgentId == id || x.ProposerId == id)))
			throw new CommercialRefusal("Finish your existing negotiation or agreement under this policy first.");
		var draft = new CommercialBook
		{
			Terms = t, Counter = terms, Standing = true, InvitedId = id, ProposerId = id, PolicyId = b.Id,
			Status = automatic ? CommercialStatus.Offered : CommercialStatus.Negotiating,
			Starts = Clock(t).Now, Ends = b.Ends
		};
		var result = Change(draft, actor, automatic ? "Policy counteroffer" : "Proposal",
			$"Requested {premium:P2} for {days} days, offered {terms.Premium:P2}.");
		return automatic
			? $"Agreement #{result.Id} offers {terms.Premium.ToString("P2", actor)} for {days.ToString("N0", actor)} days. Review and sign to accept."
			: $"Proposal #{result.Id} awaits the principal's approval.";
	}

	internal static decimal NegotiablePremium(CommercialTerms t, CommercialStanding standing, double skill) =>
		Math.Min(t.MaxPremium, t.Premium + decimal.Floor((t.MaxPremium - t.Premium) *
			(decimal)standing.NegotiationMargin(skill) * 10000M) / 10000M);

	internal string Sign(ICharacter actor, CommercialBook b)
	{
		var principal = b.Status == CommercialStatus.Negotiating && Manager(actor, b.Terms);
		if (!b.Standing || b.AgentId.HasValue || !principal && !OfferedTo(b, actor))
			throw new CommercialRefusal("That agreement is no longer available.");
		if (!principal && !b.Terms.Automatic && b.Status == CommercialStatus.Published)
			return Negotiate(actor, b, b.Terms.Premium, b.Terms.DurationDays, false);
		var policy = b.PolicyId is { } parent ? Find(parent) : b;
		if (policy == null || policy.Status is not (CommercialStatus.Published or CommercialStatus.Offered) ||
		    policy.Terms != b.Terms || policy.AgentId.HasValue || policy.Ends <= Clock(b.Terms).Now)
			throw new CommercialRefusal("The original policy has changed or ended.");
		var agent = principal ? _world.TryGetCharacter(b.ProposerId ?? 0, true) : actor;
		if (agent == null || principal && Identity(agent) == Identity(actor))
			throw new CommercialRefusal("The supplier must be an independent party.");
		var t = b.Counter ?? b.Terms;
		RequireEligible(agent, t);
		ValidateLot(b with { Terms = t });
		var time = Clock(t);
		var id = Identity(agent);
		var active = Live.Where(x => x.Standing && x.Status == CommercialStatus.Active &&
		                           SameScope(t, x.Terms) && x.Ends > time.Now).ToList();
		if (active.Count >= t.MaxSuppliers || active.Any(x => x.AgentId == id ||
			    x.Allocation == CommercialAllocation.Exclusive || t.Allocation == CommercialAllocation.Exclusive))
			throw new CommercialRefusal("The principal's supplier places for that line are filled.");
		if (t.IntervalDays > 0 && Live.Any(x => x.AgreementId == policy.Id && !x.Terminal && x.AgentId.HasValue))
			throw new CommercialRefusal("Complete the current scheduled obligation before changing suppliers.");
		// A scheduled agreement keeps one calendar and one purse. A policy for spontaneous demand can sign several agents.
		var replace = t.IntervalDays > 0 || policy.Status == CommercialStatus.Offered;
		var signed = (replace ? policy : new CommercialBook { Terms = t, Standing = true, PolicyId = policy.Id }) with
		{
			Terms = t, AcceptedTerms = t, AgentId = id, Status = CommercialStatus.Active, InvitedId = null,
			BasePolicy = policy.Status == CommercialStatus.Published && policy.Terms is
				{ IntervalDays: > 0, Automatic: true, Renewable: true } ? policy.Terms : null,
			Starts = time.Now, Ends = time.Now + t.DurationDays * time.Day,
			PeriodStart = replace ? policy.PeriodStart : time.Now,
			NextCall = replace ? policy.NextCall : time.Now, Note = ""
		};
		var result = Post(actor, p =>
		{
			if (b.Id != policy.Id)
				p.Save(b with { Status = CommercialStatus.Completed }, "Agreed", $"Policy #{policy.Id}.", time.Now);
			return p.Save(signed, "Signed", $"Agent #{id}.", time.Now);
		});
		return $"Agreement #{result.Id} is in force. Each individual call carries its own terms.";
	}

	internal string Renew(ICharacter actor, CommercialBook b)
	{
		if (!b.Standing || b.Status != CommercialStatus.Active || !b.Terms.Renewable ||
		    b.AgentId is not { } id || Identity(actor) != id || !b.Terms.Automatic && b.InvitedId != id)
		{
			if (b.Standing && b.Status == CommercialStatus.Active && Manager(actor, b.Terms) &&
			    b.Terms.Renewable && b.AgentId.HasValue)
			{
				Change(b with { InvitedId = b.AgentId }, actor, "Renewal offered", "Renewal at the same terms.");
				return "You offer another term at the same rates.";
			}
			throw new CommercialRefusal("You need a renewal offer or an automatic renewal policy.");
		}
		var now = Clock(b.Terms);
		if (now.Now >= b.Ends || b.Ends - now.Now > Math.Max(1, b.Terms.DurationDays / 4) * now.Day)
			throw new CommercialRefusal("Renew during the last quarter of the current term.");
		RequireEligible(actor, b.Terms);
		Change(b with { Ends = b.Ends + b.Terms.DurationDays * now.Day, InvitedId = null }, actor,
			"Renewed", "Both parties consent to a further term.");
		return "The agreement is renewed without resetting this period's commitments.";
	}

	internal string Replenish(ICharacter actor, CommercialBook b, decimal amount)
	{
		if (!b.Standing || b.Terms.PrincipalType != CommercialPrincipal.Character || b.Terms.PrincipalId != Identity(actor) ||
		    b.Terms.IntervalDays <= 0 || b.Terminal || b.Status == CommercialStatus.Draft || amount <= 0M ||
		    b.Escrow + amount > b.Terms.PeriodBudget)
			throw new CommercialRefusal("The private principal may deposit up to one period's budget for future calls.");
		Post(actor, p => p.Save(Fund(b, actor, amount), "Funded", $"Deposited {amount}.", Clock(b.Terms).Now));
		return "You put up funds for the next calls.";
	}

	private void EvaluateAgreement(CommercialBook b, CommercialTime time)
	{
		if (b.Status == CommercialStatus.Suspended)
		{
			if (!Live.Any(x => x.AgreementId == b.Id && !x.Terminal)) Cancel(null, b);
			return;
		}
		var t = b.Terms;
		if (time.Now >= b.Ends)
		{
			if (b.Status == CommercialStatus.Published && t.Renewable && t.Automatic && b.PolicyId == null)
			{
				var period = time.Day * t.DurationDays;
				Change(b with { Ends = b.Ends + (1 + (time.Now - b.Ends) / period) * period }, null, "Policy renewed", "Standing authority.");
			}
			else Cancel(null, b);
			return;
		}
		if (b.Status is not (CommercialStatus.Active or CommercialStatus.Published) || t.IntervalDays == 0 ||
		    b.PolicyId.HasValue || b.NextCall > time.Now) return;
		if (Live.Count(x => x.AgreementId == b.Id && !x.Terminal) >= t.MaxOutstanding) return;
		IssueCall(b, time, null, false);
	}

	internal CommercialBook IssueCall(CommercialBook b, CommercialTime time, ICharacter? actor, bool manual)
	{
		var t = b.Terms;
		if (!b.Standing || !b.Privileged || b.PolicyId.HasValue || b.Ends <= time.Now ||
		    manual && (actor == null || !Manager(actor, t)) ||
		    Live.Count(x => x.AgreementId == b.Id && !x.Terminal) >= t.MaxOutstanding)
			throw new CommercialRefusal("This agreement cannot accept another call.");
		if (t.IntervalDays == 0 && !manual) throw new CommercialRefusal("This agreement awaits a business requirement.");
		if (t.Virtual && (manual || t.IntervalDays <= 0))
			throw new CommercialRefusal("A virtual budget may be used only for its scheduled quantities.");
		var agent = b.AgentId;
		if (agent is { } contractor)
		{
			try
			{
				var character = _world.TryGetCharacter(contractor, true) ??
				                throw new CommercialRefusal("The contracted supplier is unavailable.");
				RequireEligible(character, t);
			}
			catch (CommercialRefusal) when (b.BasePolicy != null)
			{
				// The public schedule continues at its own rates when the contractor is ineligible.
				t = b.BasePolicy;
				agent = null;
			}
		}

		ValidateLot(b with { Terms = t });
		var allocated = b.Allocate(t, time.Now, time.Day);
		var next = manual ? b.NextCall : b.FollowingCall(time.Now, time.Day);
		var assigned = agent.HasValue && !t.Entrusted && b.Status == CommercialStatus.Active;
		var call = new CommercialBook
		{
			Terms = t, AgreementId = b.Id, Starts = time.Now, AcceptedTerms = assigned ? t : null,
			Reference = manual ? $"manual:{b.Id}:{b.Revision}" : $"schedule:{b.Id}:{b.NextCall}",
			Deadline = time.Now + t.DeliveryMinutes * time.Minute, AgentId = assigned ? agent : null,
			InvitedId = t.Entrusted ? agent : null,
			Status = t.Entrusted ? CommercialStatus.Draft : assigned ? CommercialStatus.Accepted : CommercialStatus.Published,
			LockedPrice = assigned ? Price(t) : 0M
		};
		return Post(actor, p =>
		{
			if (t.PrincipalType == CommercialPrincipal.Character)
			{
				if (b.Escrow < t.Reserve) throw new CommercialRefusal("The private principal must replenish the agreement.");
				allocated = allocated with { Escrow = b.Escrow - t.Reserve };
				call = call with { Escrow = t.Reserve };
			}
			else call = Fund(call, actor, t.Reserve);
			var created = p.Save(call, "Requisition", t.Virtual ? "Authorised virtual allotment." : "Funded requisition.", time.Now);
			p.Save(allocated with { NextCall = next, Note = "" }, "Called", $"Commission #{created.Id}.", time.Now);
			return created;
		});
	}
}
