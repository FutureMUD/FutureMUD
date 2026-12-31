using System;
using System.Linq;
using MudSharp.Form.Material;

#nullable enable

namespace MudSharp.GameItems.Interfaces;

/// <summary>Effective durations at the ordinary rate. A null duration with KnownLife means no deadline.</summary>
public readonly record struct FreshnessAssessment(FoodFreshness State, TimeSpan? FreshLife,
	TimeSpan? UsableLife, double Rate, bool KnownLife = true)
{
	public static FreshnessAssessment FromAge(TimeSpan age, TimeSpan? staleAfter, TimeSpan? spoilAfter,
		double rate, FoodFreshness minimum = FoodFreshness.Fresh)
	{
		var state = age >= spoilAfter || minimum == FoodFreshness.Spoiled ? FoodFreshness.Spoiled :
			age >= staleAfter || minimum == FoodFreshness.Stale ? FoodFreshness.Stale : FoodFreshness.Fresh;
		var usable = state == FoodFreshness.Spoiled ? TimeSpan.Zero : spoilAfter - age;
		var fresh = state == FoodFreshness.Fresh ? Earlier(staleAfter - age, usable) : TimeSpan.Zero;
		return new(state, fresh, usable, rate);
	}

	private static TimeSpan? Earlier(TimeSpan? a, TimeSpan? b) =>
		a is null || b < a ? b : a;

	internal FreshnessAssessment Combine(FreshnessAssessment other) =>
		new(State > other.State ? State : other.State, Earlier(FreshLife, other.FreshLife),
			Earlier(UsableLife, other.UsableLife), Math.Max(Rate, other.Rate), KnownLife && other.KnownLife);
}

public interface IPerishable : IGameItemComponent
{
	FreshnessAssessment AssessFreshness(DateTime utcNow);
	/// <summary>Evaluate the same deadlines without advancing or dirtying the stored clock.</summary>
	FreshnessAssessment PreviewFreshness(DateTime utcNow);
}

public static class Perishability
{
	/// <summary>Read the existing mechanisms. No new transformation or expiry rules are created.</summary>
	public static FreshnessAssessment? AssessFreshness(this IGameItem item, DateTime utcNow) =>
		FreshnessAt(item, utcNow, false);

	public static FreshnessAssessment? PreviewFreshness(this IGameItem item, DateTime utcNow) =>
		FreshnessAt(item, utcNow, true);

	private static FreshnessAssessment? FreshnessAt(IGameItem item, DateTime utcNow, bool preview)
	{
		var perishable = item.GetItemType<IPerishable>();
		var result = preview ? perishable?.PreviewFreshness(utcNow) : perishable?.AssessFreshness(utcNow);
		void Include(FreshnessAssessment part) => result = result?.Combine(part) ?? part;

		if (item.GetItemType<ICommodity>() is { ActiveSpoilageRule: not null, SpoilageTime: { } expires })
		{
			var remaining = expires > utcNow ? expires - utcNow : TimeSpan.Zero;
			Include(FreshnessAssessment.FromAge(TimeSpan.Zero, null, remaining, 1));
		}

		foreach (var container in item.GetItemTypes<ILiquidContainer>().Where(x => x.OwnsLiquidMixture))
		{
			if (!preview) container.ResolveLiquidFreshness(utcNow);
			if (container.LiquidMixture is not { } mixture) continue;
			foreach (var part in mixture.Instances)
			{
				if (part.OriginLiquid?.FreshnessConfiguration is not { } config) continue;
				var stage = part.FreshnessStage switch
				{
					LiquidFreshnessStage.Spoiled => FoodFreshness.Spoiled,
					LiquidFreshnessStage.Stale => FoodFreshness.Stale,
					_ => FoodFreshness.Fresh
				};
				var rate = item.TimeRateMultiplier(ItemTimeRateType.LiquidFreshness);
				var age = preview ? part.FreshnessAgeAt(utcNow, rate) : part.EffectiveAge;
				Include(FreshnessAssessment.FromAge(age, config.StaleAfter, config.SpoilAfter, rate, stage));
			}
		}

		if (item.GetItemType<IButcherable>() is { } remains)
		{
			// Biological decay has stages, but no reliable deadline under changing conditions.
			var state = remains.Decay switch
			{
				DecayState.Fresh => FoodFreshness.Fresh,
				DecayState.Recent => FoodFreshness.Stale,
				_ => FoodFreshness.Spoiled
			};
			Include(new(state, null, null, item.TimeRateMultiplier(ItemTimeRateType.BiologicalDecay), false));
		}

		return result;
	}

	public static bool IsWholeForTrade(this IGameItem item) =>
		item.Condition >= 1.0 && item.DamageCondition >= 1.0 &&
		(item.GetItemType<IEdible>() is not { } food || food.BitesRemaining >= food.TotalBites);
}
