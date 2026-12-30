#nullable enable

using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.GameItems.Prototypes;

namespace FutureMUDLibrary_Unit_Tests;

[TestClass]
public class TableGameRulesTests
{
	[TestMethod]
	public void Definition_RoundTrip_PreservesCustomRanksTurnsAndDecisionLimits()
	{
		var rules = new TableGameRules("Five Islands", TableGameScoring.LowTotal, 2, 4, 3, 0, 75, 2, 2,
			["earth", "water"], [new("five", 2), new("star stone", 0)], 0, 0, false, false);
		Assert.IsNull(rules.Error);
		var copy = TableGameRules.FromXml(XElement.Parse(rules.ToXml().ToString()));
		Assert.IsNull(copy.Error);
		Assert.IsTrue(XNode.DeepEquals(rules.ToXml(), copy.ToXml()));
		Assert.AreEqual("star stone", copy.Ranks.Last().Name);
		Assert.AreEqual(3, copy.Allowance);
		Assert.IsFalse(copy.Clockwise);
		Assert.IsFalse(copy.RotateLead);
	}

	[TestMethod]
	public void Definition_RejectsImpossibleDealsUnsafeLabelsAndMixedEquipment()
	{
		var cards = TableGameRules.LastCup();
		var dice = TableGameRules.Zara();
		TableGameRules[] invalid =
		[
			cards with { Title = "the $0" },
			cards with { Ranks = [new("king", 1), new("KING", 2)] },
			cards with { Suits = ["wands", "Wands"] },
			cards with { MaximumPlayers = 5, HandSize = 12 },
			cards with { MinimumPlayers = 3, MaximumPlayers = 2 },
			cards with { Dice = 3 },
			cards with { Seconds = -1 },
			dice with { Sides = 1 },
			dice with { Dice = 0 },
			dice with { Bet = 1 },
			dice with { HandSize = 1 },
			dice with { Ante = 0 }
		];
		foreach (var rules in invalid)
		{
			Assert.IsNotNull(rules.Error, rules.ToXml().ToString());
		}
	}
}
