using System;
using System.Collections.Generic;

#nullable enable

namespace MudSharp.Economy.Commerce;

public enum CommercialPrincipal { Character, Shop, Clan }
public enum CommercialWork { Purchase, Supply, Delivery, Sale, Brokerage }
public enum CommercialFunding { Account, Advance, Reimbursement, Independent }
public enum CommercialPricing { Fixed, Posted, Market, CostPlus }
public enum CommercialAllocation { Open, Preferred, Allocated, Exclusive }
public enum CommercialAvailability { Online, Always }
public enum CommercialDisposition { Physical, Consume, Reserve, Divide }
public enum CommercialStatus
{
	Draft, Offered, Published, Negotiating, Active, Accepted, InCustody, AwaitingReview,
	Disputed, Recovery, Completed, Cancelled, Expired, Suspended, Returned, Purchasing
}

public interface ICommercialAuthority
{
	long CurrencyId { get; }
	long SupplierId { get; }
	long MerchandiseId { get; }
	double Quantity { get; }
	bool ByWeight { get; }
	decimal SpendingLimit { get; }
	decimal MaximumFee { get; }
	CommercialFunding Funding { get; }
}

public interface ICommercialCommission
{
	long Id { get; }
	long? AgreementId { get; }
	long? AgentId { get; }
	CommercialStatus Status { get; }
	ICommercialAuthority Authority { get; }
	long Deadline { get; }
	decimal Escrow { get; }
}

public interface ICommercialAgreement
{
	long Id { get; }
	CommercialWork Work { get; }
	CommercialAllocation Allocation { get; }
	decimal PeriodBudget { get; }
	long NextCall { get; }
	long Ends { get; }
}

public interface ICommercialRelationship
{
	long CharacterId { get; }
	int Completed { get; }
	int OnTime { get; }
	int Late { get; }
	int Abandoned { get; }
	int Rejected { get; }
	int Disputed { get; }
	int Outstanding { get; }
	decimal Turnover { get; }
}

/// <summary>Builder-editable starting terms. Templates never authorise spending by themselves.</summary>
public sealed record CommercialTemplate(string Name, CommercialWork Work, CommercialFunding Funding,
	CommercialPricing Pricing, bool Standing, int DeliveryMinutes, int DurationDays, int IntervalDays,
	CommercialAllocation Allocation = CommercialAllocation.Open)
{
	public static IReadOnlyList<CommercialTemplate> Defaults { get; } =
	[
		new("purchase", CommercialWork.Purchase, CommercialFunding.Account, CommercialPricing.CostPlus, false, 240, 0, 0),
		new("reimbursement", CommercialWork.Purchase, CommercialFunding.Reimbursement, CommercialPricing.CostPlus, false, 240, 0, 0),
		new("delivery", CommercialWork.Delivery, CommercialFunding.Account, CommercialPricing.Fixed, false, 240, 0, 0),
		new("sale", CommercialWork.Sale, CommercialFunding.Account, CommercialPricing.Fixed, false, 1440, 0, 0),
		new("brokerage", CommercialWork.Brokerage, CommercialFunding.Independent, CommercialPricing.Fixed, false, 1440, 0, 0),
		new("supply", CommercialWork.Supply, CommercialFunding.Independent, CommercialPricing.Posted, false, 240, 0, 0),
		new("preferred", CommercialWork.Supply, CommercialFunding.Independent, CommercialPricing.Posted, true, 240, 30, 0, CommercialAllocation.Preferred),
		new("agency", CommercialWork.Purchase, CommercialFunding.Account, CommercialPricing.CostPlus, true, 240, 30, 0, CommercialAllocation.Preferred),
		new("consignment", CommercialWork.Sale, CommercialFunding.Account, CommercialPricing.Fixed, true, 1440, 30, 7),
		new("scheduled", CommercialWork.Supply, CommercialFunding.Independent, CommercialPricing.Market, true, 1440, 30, 7),
		new("carriage", CommercialWork.Delivery, CommercialFunding.Account, CommercialPricing.Fixed, true, 1440, 30, 7)
	];
}
