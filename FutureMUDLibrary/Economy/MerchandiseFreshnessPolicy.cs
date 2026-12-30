using System;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;

#nullable enable

namespace MudSharp.Economy;

/// <summary>An explicit commercial promise. A missing requirement is the legacy unrestricted policy.</summary>
public sealed record FreshnessRequirement(bool AllowStale = false, TimeSpan MinimumFresh = default,
	TimeSpan MinimumUsable = default)
{
	public bool Accepts(FreshnessAssessment? assessment) =>
		assessment is { } lot && lot.State != FoodFreshness.Spoiled &&
		(lot.State == FoodFreshness.Fresh || AllowStale) &&
		(lot.KnownLife || MinimumFresh == TimeSpan.Zero && MinimumUsable == TimeSpan.Zero) &&
		!(lot.FreshLife < MinimumFresh) && !(lot.UsableLife < MinimumUsable);

	public bool Accepts(IGameItem item, DateTime utcNow) =>
		item.IsWholeForTrade() && Accepts(item.AssessFreshness(utcNow));

	public static FreshnessRequirement? Combine(FreshnessRequirement? first, FreshnessRequirement? second)
	{
		if (first is null) return second;
		if (second is null) return first;
		return new(first.AllowStale && second.AllowStale,
			first.MinimumFresh > second.MinimumFresh ? first.MinimumFresh : second.MinimumFresh,
			first.MinimumUsable > second.MinimumUsable ? first.MinimumUsable : second.MinimumUsable);
	}
}

public enum DeterioratedStockAction
{
	Retain,
	Salvage,
	Discard
}

public sealed record MerchandiseFreshnessPolicy(FreshnessRequirement? Sale = null,
	FreshnessRequirement? Receipt = null, decimal StalePrice = 1m,
	DeterioratedStockAction Spoiled = DeterioratedStockAction.Retain,
	DeterioratedStockAction Stale = DeterioratedStockAction.Retain);
