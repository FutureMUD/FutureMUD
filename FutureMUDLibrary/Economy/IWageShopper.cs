#nullable enable

namespace MudSharp.Economy;

/// <summary>
/// A retail schedule which draws on settled earnings. Membership and balances belong
/// to the group and its individual earners, never to a copy of the shopper.
/// </summary>
public interface IWageShopper : IShopper
{
	long WageGroupId { get; }
	long PopulationShopperId { get; }
	bool IsPaired { get; }
}
