#nullable enable

using MudSharp.Economy.Currency;
using MudSharp.Economy.Commerce;

namespace MudSharp.Economy.Appraisal;

/// <summary>A public, currently advertised lot. A standing policy has no guaranteed payment.</summary>
internal sealed record MarketWorkListing(
	IMerchandise Goods,
	ICurrency Currency,
	string Reference,
	string Buyer,
	double Quantity,
	bool ByWeight,
	decimal? Payment,
	bool Independent,
	bool Standing,
	string FollowUp,
	string Conditions,
	FreshnessRequirement? Freshness = null,
	long DestinationRoomId = 0,
	bool Purchasing = false,
	CommercialTerms? PurchaseTerms = null,
	decimal? StandardFee = null,
	decimal? PurchaseLimit = null,
	decimal? PurchaseTotal = null,
	bool SingleItem = false,
	IMerchandise? ReceivingLine = null,
	bool Partial = false,
	bool RequiresAuthority = false);
