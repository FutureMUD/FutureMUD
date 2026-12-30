#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Combat.Moves;

namespace MudSharp_Unit_Tests;

[TestClass]
public class DownedMeleeAttackTests
{
	[TestMethod]
	public void ResolveExpression_BlankConfigurationUsesStaggeringFallback()
	{
		Assert.AreEqual(
			"damage + stun",
			DownedMeleeAttack.ResolveExpression(string.Empty, "damage + stun"));
	}

	[TestMethod]
	public void ResolveExpression_CustomDownedExpressionWins()
	{
		Assert.AreEqual(
			"damage + stun",
			DownedMeleeAttack.ResolveExpression("damage + stun", "fallback"));
	}
}
