#nullable enable

using MudSharp.RPG.Checks;

namespace MudSharp.Work.Foraging;

internal static class ForageResults
{
	internal static bool HasOutput(IForagable result) =>
		result.ItemProto is not null ||
		result.CommodityMaterial is not null && !string.IsNullOrWhiteSpace(result.CommodityWeightExpression);

	internal static bool MatchesYield(IForagable result, string yield) =>
		HasOutput(result) && result.ForagableTypes.Any(type => type.EqualTo(yield));

	internal static bool MeetsOutcome(IForagable result, Outcome outcome) =>
		(result.MinimumOutcome == Outcome.None || outcome >= result.MinimumOutcome) &&
		(result.MaximumOutcome == Outcome.None || outcome <= result.MaximumOutcome);
}
