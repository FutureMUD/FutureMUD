#nullable enable

using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.GameItems.Prototypes;
using MudSharp.NPC.AI;

namespace FutureMUDLibrary_Unit_Tests;

[TestClass]
public class GamePlayerDishonestProfileTests
{
	[TestMethod]
	public void LegacyProfile_BluffingDoesNotEnablePhysicalTricks()
	{
		var profile = GamePlayerProfile.FromXml(XElement.Parse("""<Definition deception="100" />"""));
		Assert.AreEqual(100, profile.Deception);
		Assert.AreEqual(0, profile.TrickChance);
		Assert.AreEqual(0, profile.FocusChance);
		Assert.AreEqual(0, profile.ChallengeChance);
		Assert.AreEqual(0, profile.RefusalChance);
		Assert.IsFalse(profile.PreferredTricks.Any());
	}

	[TestMethod]
	public void ConductSettings_RoundTripInOrderAndRejectUnsupportedValues()
	{
		var profile = new GamePlayerProfile
		{
			PreferredTricks = [GameTrick.Switch, GameTrick.Glimpse, GameTrick.Favour],
			TrickChance = 70, Risk = 23, FocusChance = 34, Suspicion = 67,
			ChallengeChance = 40, RefusalChance = 80, MemoryMinutes = 90
		};
		var copy = GamePlayerProfile.FromXml(XElement.Parse(profile.ToXml().ToString()));
		Assert.IsTrue(XNode.DeepEquals(profile.ToXml(), copy.ToXml()));
		CollectionAssert.AreEqual(profile.PreferredTricks, copy.PreferredTricks);
		Assert.IsFalse((profile with { PreferredTricks = [GameTrick.Signal] }).Valid);
		Assert.IsFalse((profile with { PreferredTricks = [GameTrick.Mark, GameTrick.Mark] }).Valid);
		Assert.IsFalse((profile with { Risk = 101 }).Valid);
		Assert.IsFalse((profile with { MemoryMinutes = 0 }).Valid);
	}
}
