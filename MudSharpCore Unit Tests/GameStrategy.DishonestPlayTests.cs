#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.GameItems.Cards;
using MudSharp.NPC.AI;

namespace MudSharp_Unit_Tests;

[TestClass]
public class GameStrategyDishonestPlayTests
{
	[TestMethod]
	public void Attempt_RequiresOptIn_AndRiskLimitsStakesAndConcern()
	{
		var profile = new GamePlayerProfile { Deception = 100 };
		Assert.IsFalse(GameStrategy.Attempt(profile, false, false, _ => 0));
		profile = profile with { TrickChance = 100, Risk = 0 };
		Assert.IsTrue(GameStrategy.Attempt(profile, false, false, _ => 99));
		Assert.IsFalse(GameStrategy.Attempt(profile, true, false, _ => 50));
		Assert.IsFalse(GameStrategy.Attempt(profile, false, true, _ => 0));
		Assert.IsTrue(GameStrategy.Attempt(profile with { Risk = 100 }, true, true, _ => 99));
	}

	[TestMethod]
	public void Avoid_RequiresConcernAndAnExplicitRefusalPolicy()
	{
		var profile = new GamePlayerProfile { RefusalChance = 100 };
		Assert.IsFalse(GameStrategy.Avoid(25, 0, profile));
		Assert.IsTrue(GameStrategy.Attentive(25, profile with { Suspicion = 100 }));
		Assert.IsFalse(GameStrategy.Avoid(25, 0, profile with { Suspicion = 100 }));
		Assert.IsTrue(GameStrategy.Avoid(65, 99, profile));
		Assert.IsFalse(GameStrategy.Avoid(90, 0, profile with { RefusalChance = 0 }));
		Assert.IsFalse(GameStrategy.Avoid(65, 0, profile with { Suspicion = 0 }));
		Assert.IsTrue(GameStrategy.Avoid(55, 0, profile with { Suspicion = 100 }));
	}
}
