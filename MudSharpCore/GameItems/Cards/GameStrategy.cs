#nullable enable

using MudSharp.GameItems.Prototypes;
using MudSharp.NPC.AI;

namespace MudSharp.GameItems.Cards;

/// <summary>The decision boundary. Never pass a session, another seat's hand, the shoe or the pending cast.</summary>
internal sealed record GameView(TableGameRules Rules, IReadOnlyList<PlayingCardFace> Hand,
	int Opponents, bool FacingBet, int PreviousBets, int PreviousHands);

internal static class GameStrategy
{
	internal static int Call(TableGameRules rules, GamePlayerProfile profile, Func<int, int> draw)
	{
		// The most frequent sums of identical fair dice are the middle one or two totals.
		var span = rules.HighestCall - rules.Dice;
		if (rules.Dice == 1 || draw(100) >= profile.Ability)
		{
			return rules.Dice + draw(span + 1);
		}

		return rules.Dice + span / 2 + (span % 2 == 0 ? 0 : draw(2));
	}

	internal static double Strength(GameView view, bool skilled)
	{
		var rules = view.Rules;
		var highest = rules.Ranks.Max(x => x.Points);
		var lowest = rules.Ranks.Min(x => x.Points);
		var suit = rules.Scoring == TableGameScoring.BestSuit;
		var score = TableGameEquipment.Score(rules, view.Hand);
		if (suit && !skilled)
		{
			// A novice overvalues high cards scattered across different suits.
			score = TableGameEquipment.Score(rules with { Scoring = TableGameScoring.HighTotal }, view.Hand);
		}

		var maximum = highest * rules.HandSize;
		var minimum = lowest * rules.HandSize;
		if (suit && skilled)
		{
			maximum = rules.Ranks.SelectMany(r => Enumerable.Repeat(r.Points, rules.Packs))
				.OrderDescending().Take(rules.HandSize).Sum();
			minimum = lowest;
		}

		var fraction = maximum <= minimum ? 0.5 : (double)(score - minimum) / (maximum - minimum);
		return rules.Scoring == TableGameScoring.LowTotal ? 1 - fraction : fraction;
	}

	internal static PracticeMove Choose(GameView view, GamePlayerProfile profile, Func<int, int> draw)
	{
		if (view.Rules.Bet == 0)
		{
			return PracticeMove.Check;
		}

		var skilled = draw(100) < profile.Ability;
		var confidence = Strength(view, skilled) * 100;
		if (skilled)
		{
			confidence -= Math.Min(24, 6 * (view.Opponents - 1));
			if (view.FacingBet && view.PreviousHands >= 3)
			{
				confidence += 24.0 * view.PreviousBets / view.PreviousHands - 12;
			}
		}
		else
		{
			confidence += draw(41) - 20;
		}

		if (view.FacingBet)
		{
			return confidence + draw(21) - 10 >= 15 + profile.Caution * 0.52
				? PracticeMove.Match : PracticeMove.Fold;
		}

		var strong = confidence >= 89 - profile.Aggression * 0.5;
		var wager = strong ? draw(100) >= profile.Deception / 2 :
			draw(100) < profile.Deception * (0.5 + profile.Aggression / 100.0) / view.Opponents;
		return wager ? PracticeMove.Bet : PracticeMove.Check;
	}
}
