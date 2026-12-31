#nullable enable

namespace MudSharp.Economy.Appraisal;

/// <summary>Small, bounded candidate sets for comparing whole lots at native shop prices.</summary>
internal static class MarketTradeMath
{
	internal const int MaximumThresholds = 64;

	internal static IReadOnlyList<double> CandidateAmounts(bool byWeight, double available, double? capacity,
		double sourceUnit, double buyerUnit, IEnumerable<int> sourceThresholds, IEnumerable<int> buyerThresholds,
		out bool truncated)
	{
		truncated = false;
		if (!double.IsFinite(available) || available <= 0 || capacity is <= 0 ||
		    !double.IsFinite(sourceUnit) || !double.IsFinite(buyerUnit) || sourceUnit <= 0 || buyerUnit <= 0)
			return [];
		var maximum = Math.Min(available, capacity ?? available);
		if (!double.IsFinite(maximum) || maximum <= 0) return [];
		if (!byWeight) maximum = Math.Floor(maximum);
		if (maximum <= 0) return [];
		var result = new SortedSet<double>();
		var wasTruncated = false;
		void Add(double value)
		{
			if (double.IsFinite(value) && value > 0 && value <= maximum && (byWeight || value == Math.Truncate(value)))
				result.Add(value);
		}
		Add(byWeight ? sourceUnit : 1);
		if (byWeight) Add(buyerUnit);
		Add(maximum);
		void Thresholds(IEnumerable<int> thresholds, double unit)
		{
			var relevant = thresholds.Where(x => x > 1).Distinct().OrderBy(x => x)
				.Take(MaximumThresholds + 1).ToArray();
			if (relevant.Length > MaximumThresholds) wasTruncated = true;
			foreach (var threshold in relevant.Take(MaximumThresholds))
			{
				if (byWeight)
				{
					// The shop applies a threshold to ceil(weight / pricing weight).
					var before = (threshold - 1) * unit;
					Add(before);
					var after = Math.BitIncrement(before);
					while (double.IsFinite(after) && Math.Ceiling(after / unit) < threshold)
						after = Math.BitIncrement(after);
					Add(after);
					Add(threshold * unit);
				}
				else
				{
					Add(threshold - 1);
					Add(threshold);
				}
			}
		}
		Thresholds(sourceThresholds, sourceUnit);
		Thresholds(buyerThresholds, buyerUnit);
		truncated = wasTruncated;
		return result.ToArray();
	}

	internal static decimal? Margin(long sourceCurrency, long destinationCurrency, decimal cost, decimal payment)
	{
		if (sourceCurrency != destinationCurrency || cost < 0 || payment < 0) return null;
		return payment - cost;
	}
}
