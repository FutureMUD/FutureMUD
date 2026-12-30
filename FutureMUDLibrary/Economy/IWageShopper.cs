#nullable enable
using System;
using System.Collections.Generic;

namespace MudSharp.Economy;

/// <summary>One item or one priced weight on a funded visit. Both intervals are in game days.</summary>
public sealed record WageShoppingChoice(long ShopId, long MerchandiseId, int Reserve, decimal Limit,
	int PersonalDays, int GroupDays, double? Weight = null);

/// <summary>
/// A retail schedule which draws on settled earnings. Membership and balances belong
/// to the group and its individual earners, never to a copy of the shopper.
/// </summary>
public interface IWageShopper : IShopper
{
	long WageGroupId { get; }
	long PopulationShopperId { get; }
	bool IsPaired { get; }
	/// <summary>Empty for the original single-line policy. A pending revision does not change this list.</summary>
	IReadOnlyList<WageShoppingChoice> Choices => Array.Empty<WageShoppingChoice>();
}
