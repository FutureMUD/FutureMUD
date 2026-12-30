#nullable enable

using System;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.GameItems.Prototypes;

namespace FutureMUDLibrary_Unit_Tests;

[TestClass]
public class GameHandlingTests
{
	[TestMethod]
	public void MissingHandling_UsesOriginalProtectedXml_UnknownOrConflictingTermsRejected()
	{
		foreach (var original in new[] { TableGameRules.LastCup(), TableGameRules.Flusso(), TableGameRules.Zara() })
		{
			var xml = original.ToXml();
			Assert.IsNull(xml.Element("Handling"));
			Assert.IsNull(xml.Attribute("demonstration"));
			var rules = TableGameRules.FromXml(xml);
			Assert.AreEqual(GameHandling.Protected, rules.Opportunities);
			Assert.IsTrue(XNode.DeepEquals(xml, rules.ToXml()));
		}

		var badVersion = GameHandling.Observed.ToXml();
		badVersion.SetAttributeValue("v", 2);
		Assert.ThrowsExactly<FormatException>(() => GameHandling.Read(badVersion));
		foreach (var bad in new[]
		{
			GameHandling.Observed with { Tricks = GameTrick.Signal },
			GameHandling.Handled with { Loaded = true },
			GameHandling.Handled with { Cast = false },
			GameHandling.Protected with { Deal = true },
			GameHandling.Handled with { Tricks = GameTrick.SecondDeal, Deal = false },
			GameHandling.Handled with { Tricks = (GameTrick)256 }
		})
		{
			Assert.IsFalse(bad.Valid);
			Assert.ThrowsExactly<FormatException>(() => GameHandling.Read(bad.ToXml()));
		}
	}

	[TestMethod]
	public void OneCardGlimpse_IsTeachingOnly_CannotHideFraudLawInGameDefinition()
	{
		var one = TableGameRules.LastCup() with { Handling = GameHandling.Observed };
		Assert.IsNotNull(one.Error);
		Assert.AreEqual(GameTrick.None, one.Opportunities.Tricks);
		var example = one with { Demonstration = true };
		var copy = TableGameRules.FromXml(example.ToXml());
		Assert.IsTrue(copy.Demonstration);
		Assert.IsNull(copy.Error);
		Assert.AreEqual(GameTrick.Glimpse, copy.Opportunities.Tricks);
		Assert.IsNotNull((copy with { Handling = GameHandling.Observed with { FraudLaw = 9 } }).Error);
		Assert.IsNotNull((TableGameRules.Zara() with { Handling = GameHandling.Observed }).Error);
		Assert.IsNotNull((TableGameRules.Flusso() with { Handling = GameHandling.Handled }).Error);
	}

	[TestMethod]
	public void RulesTableAndAuthority_OnlyNarrowTheOffer_AndBindTheLocalManualLaw()
	{
		var rules = new GameHandling(GameSupervision.Handled, GameHandling.Cards, Deal: true, Mixed: true, Marked: true);
		var table = new GameHandling(GameSupervision.Handled, GameTrick.Glimpse | GameTrick.Switch, Marked: true);
		var licence = GameHandling.Observed with { Intervene = false, FraudLaw = 23 };
		Assert.AreEqual(licence, rules.Restrict(table).Restrict(licence));
		Assert.AreEqual(GameHandling.Protected, rules.Restrict(GameHandling.Protected).Restrict(table));
		Assert.AreEqual(GameTrick.None, new GameHandling(GameSupervision.Handled, GameTrick.Mark).Restrict(licence).Tricks);
		Assert.AreEqual(licence, GameHandling.Read(licence.ToXml()));
	}
}
