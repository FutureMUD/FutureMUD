using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

#nullable enable

namespace MudSharp.Economy.Commerce;

/// <summary>Amounts are in currency base units per lot. Rates are fractions. Weight is in world base units.</summary>
internal sealed record CommercialTerms : ICommercialAuthority
{
	public CommercialPrincipal PrincipalType { get; init; }
	public long PrincipalId { get; init; }
	public long CurrencyId { get; init; }
	public long ZoneId { get; init; }
	public long CalendarId { get; init; }
	public long ClockId { get; init; }
	public long Pickup { get; init; }
	public long Destination { get; init; }
	public long? RecipientId { get; init; }
	public CommercialWork Work { get; init; }
	public long SupplierId { get; init; }
	public long MerchandiseId { get; init; }
	public string Specification { get; init; } = "";
	public FreshnessRequirement? Freshness { get; init; }
	public string Description { get; init; } = "";
	public double Quantity { get; init; }
	public bool ByWeight { get; init; }
	public bool Partial { get; init; }
	public CommercialFunding Funding { get; init; }
	public CommercialPricing Pricing { get; init; }
	public decimal SpendingLimit { get; init; }
	public decimal Price { get; init; }
	public decimal Premium { get; init; }
	public decimal Floor { get; init; }
	public decimal Fee { get; init; }
	public decimal PerUnit { get; init; }
	public decimal Percentage { get; init; }
	public decimal Share { get; init; }
	public decimal Benchmark { get; init; }
	public decimal MaximumFee { get; init; }
	public decimal TotalLimit { get; init; }
	public bool Virtual { get; init; }
	public CommercialDisposition Disposition { get; init; }
	public double Keep { get; init; }
	public int DeliveryMinutes { get; init; }
	public int DurationDays { get; init; }
	public int IntervalDays { get; init; }
	public int PeriodDays { get; init; } = 30;
	public decimal PeriodBudget { get; init; }
	public double PeriodQuantity { get; init; }
	public CommercialAllocation Allocation { get; init; }
	public int PriorityMinutes { get; init; } = 120;
	public int PublicMinutes { get; init; } = 60;
	public int AllocationPercent { get; init; } = 100;
	public CommercialAvailability Availability { get; init; }
	public bool Emergency { get; init; }
	public bool Automatic { get; init; }
	public bool Renewable { get; init; }
	public int MinimumCompleted { get; init; }
	public int MaxOutstanding { get; init; } = 1;
	public decimal MaxPremium { get; init; }
	public int MaxSuppliers { get; init; } = 1;
	public long? HaggleId { get; init; }
	public long? EligibleProgId { get; init; }
	public long? CompletionProgId { get; init; }
	public long? WarrantId { get; init; }
	public long? AppointmentId { get; init; }
	public bool Review { get; init; }

	[JsonIgnore]
	public bool Entrusted => Work is CommercialWork.Sale or CommercialWork.Delivery;

	[JsonIgnore]
	public decimal Reserve => Work switch
	{
		CommercialWork.Sale => 0M,
		CommercialWork.Delivery => MaximumFee,
		CommercialWork.Purchase when Funding == CommercialFunding.Advance => MaximumFee,
		_ => Math.Min(TotalLimit, SpendingLimit + MaximumFee)
	};

	internal decimal? Quote(decimal? posted, decimal? market)
	{
		decimal? amount = Pricing switch
		{
			CommercialPricing.Market => market,
			CommercialPricing.Posted => posted,
			CommercialPricing.CostPlus => SpendingLimit,
			_ => Price
		};
		if (amount is not > 0 || SpendingLimit <= 0M || Floor > SpendingLimit) return null;
		if (Pricing is CommercialPricing.Market or CommercialPricing.Posted)
			amount = Math.Clamp(decimal.Ceiling(amount.Value * (1M + Premium)), Floor, SpendingLimit);
		return amount > 0 && amount <= SpendingLimit ? amount : null;
	}

	// Cumulative entitlement means splitting one consignment into many sales never multiplies fixed fees.
	internal decimal Earned(decimal net, double delivered, decimal unitsPerWeight = 1M)
	{
		if (delivered <= 0 || Quantity <= 0 || net < 0) return 0M;
		var fraction = Math.Min(1M, (decimal)delivered / (decimal)Quantity);
		var difference = Work == CommercialWork.Sale ? net - Benchmark * fraction : Benchmark * fraction - net;
		var gross = Fee * fraction + PerUnit * (decimal)delivered * unitsPerWeight +
		            Percentage * net + Share * Math.Max(0M, difference);
		var cap = Work == CommercialWork.Sale ? net : Math.Max(0M, TotalLimit - net);
		return decimal.Floor(Math.Min(Math.Min(gross, MaximumFee), cap));
	}

	internal string? Validate(bool standing)
	{
		const decimal maximum = 1_000_000_000_000M;
		if (PrincipalId <= 0 || CurrencyId <= 0 || ZoneId <= 0 || CalendarId <= 0 || ClockId <= 0 ||
		    Pickup <= 0 || Destination <= 0 || SupplierId <= 0 || MerchandiseId <= 0 || Specification.Length == 0)
			return "Choose a principal, goods, a source and a destination.";
		if (Quantity is not (> 0 and <= 1e10) || !ByWeight && (Quantity > 100000 || Quantity != Math.Truncate(Quantity)) ||
		    DeliveryMinutes is < 1 or > 525600)
			return "Choose a positive lot and a delivery period of 1 to 525600 game minutes.";
		if (SpendingLimit is < 0 or > maximum || MaximumFee is < 0 or > maximum ||
		    Price is < 0 or > maximum || Benchmark is < 0 or > maximum || TotalLimit is < 0 or > maximum ||
		    Fee is < 0 or > maximum || PerUnit is < 0 or > maximum || Premium is <= -1 or > 10 ||
		    Floor < 0 || Floor > SpendingLimit || Share is < 0 or > 1 || Percentage is < 0 or > 1 ||
		    Fee > MaximumFee || TotalLimit < MaximumFee || MaxPremium is <= -1 or > 10)
			return "Check the prices, fee cap, percentages and total expenditure ceiling.";
		if (Work != CommercialWork.Delivery && (SpendingLimit <= 0 || Price > SpendingLimit ||
		    Pricing == CommercialPricing.Fixed && Price <= 0) ||
		    Work is not (CommercialWork.Sale or CommercialWork.Delivery) && TotalLimit < SpendingLimit)
			return "Set a price and an expenditure ceiling sufficient for the goods.";
		if (Work == CommercialWork.Purchase && (Funding == CommercialFunding.Independent || Pricing != CommercialPricing.CostPlus) ||
		    Work != CommercialWork.Purchase && (Funding is CommercialFunding.Advance or CommercialFunding.Reimbursement ||
		                                        Pricing == CommercialPricing.CostPlus) ||
		    Funding == CommercialFunding.Advance && PrincipalType != CommercialPrincipal.Shop)
			return "Use cost plus with account, advance or reimbursement for purchases. Advances require a shop.";
		if (Disposition != CommercialDisposition.Physical && (PrincipalType != CommercialPrincipal.Clan ||
		    Work != CommercialWork.Supply || RecipientId.HasValue) ||
		    Virtual && (PrincipalType != CommercialPrincipal.Clan || Work != CommercialWork.Supply) ||
		    Disposition == CommercialDisposition.Divide && (!(Keep > 0 && Keep < Quantity) || !ByWeight && Keep != Math.Truncate(Keep)))
			return "Institutional supply requires a valid consumption or stockpile policy and a separate physical lot for a split.";
		if (Partial && !Entrusted || WarrantId.HasValue && Work != CommercialWork.Purchase)
			return "Only existing consignments allow partial handovers. Warrants apply to purchases.";
		if (MinimumCompleted is < 0 or > 100000 || MaxOutstanding is < 1 or > 1000)
			return "Check the minimum standing and maximum simultaneous commitments.";
		if (!standing) return null;
		if (DurationDays is < 1 or > 3650 || IntervalDays < 0 || IntervalDays > DurationDays ||
		    PeriodDays is < 1 or > 3650 || PeriodBudget < Reserve || PeriodBudget > maximum ||
		    !(PeriodQuantity >= Quantity && PeriodQuantity <= 1e13) ||
		    PriorityMinutes is < 1 or > 525600 || PublicMinutes is < 1 or > 525600 ||
		    AllocationPercent is < 1 or > 100 || MaxSuppliers is < 1 or > 100 ||
		    MaxPremium < Premium && Automatic)
			return "Check the term, period, allocation, premium and limits. Allow at least one full lot within each period.";
		if (IntervalDays == 0 && (PrincipalType != CommercialPrincipal.Shop ||
		    Work is not (CommercialWork.Purchase or CommercialWork.Supply)) ||
		    Work == CommercialWork.Brokerage || IntervalDays > 0 && MaxSuppliers != 1)
			return "Choose a shop purchase or supply for demand-driven work, or a scheduled lot with a single supplier.";
		return null;
	}
}

internal sealed record CommercialBook : ICommercialCommission, ICommercialAgreement
{
	public int Version { get; init; } = 1;
	public long Id { get; init; }
	public long Revision { get; init; }
	public string Reference { get; init; } = "";
	public required CommercialTerms Terms { get; init; }
	public CommercialTerms? AcceptedTerms { get; init; }
	// Public scheduled policies keep the original authority behind any negotiated term.
	public CommercialTerms? BasePolicy { get; init; }
	public CommercialTerms? Counter { get; init; }
	public long? ProposerId { get; init; }
	public long? PolicyId { get; init; }
	public long? AgreementId { get; init; }
	public Guid? TaskId { get; init; }
	public long? AgentId { get; init; }
	public long? InvitedId { get; init; }
	public long? SupplierCharacterId { get; init; }
	public long? AdvanceId { get; init; }
	public long? ReceiptId { get; init; }
	public long? EvidenceSale { get; init; }
	public long[] EvidenceItems { get; init; } = [];
	public long? Bidder { get; init; }
	public long[] BidItems { get; init; } = [];
	public decimal Bid { get; init; }
	public long[] Items { get; init; } = [];
	public long[] Sink { get; init; } = [];
	public bool Standing { get; init; }
	public CommercialStatus Status { get; init; }
	public long Starts { get; init; }
	public long Deadline { get; init; }
	public long Ends { get; init; }
	public long NextCall { get; init; }
	public long PeriodStart { get; init; }
	public long? PreferredUntil { get; init; }
	public long? DeliveredAt { get; init; }
	public decimal Escrow { get; init; }
	public decimal Expense { get; init; }
	public decimal LockedPrice { get; init; }
	public decimal PaidFee { get; init; }
	public decimal Proceeds { get; init; }
	public decimal Spent { get; init; }
	public double Ordered { get; init; }
	public double Delivered { get; init; }
	public double Stockpile { get; init; }
	public decimal PrincipalDue { get; init; }
	public decimal AgentDue { get; init; }
	public decimal SupplierDue { get; init; }
	public bool AtRisk { get; init; }
	public bool ReturnedShortDated { get; init; }
	public bool? KnowingMisrepresentation { get; init; }
	public string Note { get; init; } = "";
	[JsonIgnore] public CommercialWork Work => Terms.Work;
	[JsonIgnore] public CommercialAllocation Allocation => Terms.Allocation;
	[JsonIgnore] public decimal PeriodBudget => Terms.PeriodBudget;
	[JsonIgnore] public ICommercialAuthority Authority => Terms;
	[JsonIgnore] public bool Terminal => Status is CommercialStatus.Completed or CommercialStatus.Cancelled
		or CommercialStatus.Expired or CommercialStatus.Returned;
	[JsonIgnore] public bool Closed => Terminal && Sink.Length == 0 && Items.Length == 0 &&
		Escrow == 0 && PrincipalDue == 0 && AgentDue == 0 && SupplierDue == 0;
	[JsonIgnore] public bool Committed => Items.Length > 0 || Expense > 0 || AdvanceId.HasValue || Delivered > 0 ||
		Status is CommercialStatus.Purchasing or CommercialStatus.InCustody or CommercialStatus.AwaitingReview;
	[JsonIgnore] public bool Accepted => AgentId is not null && !Standing && !Terminal;
	[JsonIgnore] public bool Privileged => Status is CommercialStatus.Active or CommercialStatus.Published;
	internal CommercialBook Roll(long now, long day)
	{
		var length = checked(day * Terms.PeriodDays);
		if (now < PeriodStart + length) return this;
		return this with { PeriodStart = PeriodStart + (now - PeriodStart) / length * length, Spent = 0M, Ordered = 0 };
	}

	internal CommercialBook Allocate(CommercialTerms lot, long now, long day)
	{
		var current = Roll(now, day);
		if (lot.Reserve > PeriodBudget - current.Spent || lot.Quantity > Terms.PeriodQuantity - current.Ordered + 1e-7)
			throw new CommercialRefusal("That lot exceeds the remaining authority for this period.");
		return current with { Spent = current.Spent + lot.Reserve, Ordered = current.Ordered + lot.Quantity };
	}

	internal CommercialBook Reopen(long now, long day)
	{
		if (BasePolicy is not { IntervalDays: > 0, Automatic: true, Renewable: true } policy)
			throw new CommercialRefusal("There is no continuing public policy.");
		return this with
		{
			Terms = policy, AcceptedTerms = null, BasePolicy = null, Counter = null, AgentId = null, InvitedId = null,
			ProposerId = null, Status = CommercialStatus.Published, Starts = now, Ends = now + day * policy.DurationDays,
			Note = ""
		};
	}

	internal long FollowingCall(long now, long day)
	{
		var interval = checked(day * Terms.IntervalDays);
		return checked(NextCall + (1 + Math.Max(0L, now - NextCall) / interval) * interval);
	}
}

internal sealed record CommercialStanding(long CharacterId) : ICommercialRelationship
{
	public int Completed { get; init; }
	public int OnTime { get; init; }
	public int Late { get; init; }
	public int Abandoned { get; init; }
	public int Rejected { get; init; }
	public int Disputed { get; init; }
	public int Outstanding { get; init; }
	public int Deliberate { get; init; }
	public int ResolvedMisrepresentations { get; init; }
	public int Unwitting { get; init; }
	public decimal Turnover { get; init; }
	[JsonIgnore] public bool Clear => Outstanding == 0 && Deliberate <= ResolvedMisrepresentations;
	[JsonIgnore] public string Description => !Clear ? "Under review" : Completed == 0 ? "New" :
		OnTime >= 5 + Late + Abandoned + Rejected + Unwitting + Deliberate ? "Trusted" : "Established";
	internal double NegotiationMargin(double haggle) =>
		Math.Clamp(haggle / 150.0 + Math.Min(0.4, OnTime * 0.05) -
		           Math.Min(1, (Unwitting + Rejected + Abandoned + Late + Deliberate) * 0.1), 0.0, 1.0);
}

internal sealed class CommercialRefusal(string reason) : Exception(reason);

internal static class CommercialDocument
{
	internal static string Encode<T>(T source) => JsonSerializer.Serialize(source);
	internal static T Decode<T>(string source) => JsonSerializer.Deserialize<T>(source) ??
		throw new InvalidDataException("Empty commercial record.");
}
