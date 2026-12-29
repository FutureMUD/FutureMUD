#nullable enable

using System.Globalization;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Cards;

/// <summary>Validate the actual pieces, never just the description or original item prototype.</summary>
internal static class TableGameEquipment
{
	internal static bool Matches(TableGameRules rules, CardPackState pack)
	{
		if (rules.UsesDice || pack.Cards.Count != rules.Ranks.Count * rules.Suits.Count)
		{
			return false;
		}

		var expected = rules.Suits
			.SelectMany(suit => rules.Ranks.Select(rank => (rank.Name, suit)))
			.ToHashSet();
		return pack.Cards.All(c => c.Origin == pack.Printing && c.Mark.Length == 0 &&
		                           expected.Remove((c.Face.Rank, c.Face.Suit))) && expected.Count == 0;
	}

	internal static bool Matches(TableGameRules rules, int count, IEnumerable<string> faces, bool fair) =>
		rules.UsesDice && fair && count == rules.Dice && faces.Order(StringComparer.Ordinal).SequenceEqual(
			Enumerable.Range(1, rules.Sides)
				.Select(i => i.ToString(CultureInfo.InvariantCulture))
				.Order(StringComparer.Ordinal));

	internal static bool Ready(TableGameRules rules, CardTable table, IReadOnlyDictionary<long, CardPackState> packs) =>
		rules.UsesDice ? table.Dice > 0 && packs.Count == 0 :
		table.Dice == 0 && packs.Count == rules.Packs && packs.Values.All(p => Matches(rules, p)) &&
		table.Groups.All(g => g.Owner == 0 || g.Cards.Count == 0);

	internal static int Score(TableGameRules rules, IEnumerable<PlayingCardFace> faces)
	{
		var values = rules.Ranks.ToDictionary(rank => rank.Name, rank => rank.Points);
		return rules.Scoring switch
		{
			TableGameScoring.BestSuit => faces.GroupBy(face => face.Suit)
				.Max(suit => suit.Sum(face => values[face.Rank])),
			TableGameScoring.HighTotal or TableGameScoring.LowTotal => faces.Sum(face => values[face.Rank]),
			_ => throw new InvalidOperationException("This game does not score cards.")
		};
	}
}
