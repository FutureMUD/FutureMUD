#nullable enable

using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;

namespace FutureMUDLibrary_Unit_Tests;

[TestClass]
public class CrimeEnforcementTests
{
	[TestMethod]
	public void BondOptions_IncludeBothLimitsAndRetainFixedTermsInCombinations()
	{
		var month = MudTimeSpan.FromMonths(1);
		var fixedTerm = new PunishmentOptions { GoodBehaviourBondLength = month };
		var range = new PunishmentOptions
		{
			MinimumGoodBehaviourBondLength = month,
			GoodBehaviourBondLength = MudTimeSpan.FromMonths(3)
		};
		Assert.IsFalse(new PunishmentOptions().AllowsBondLength(MudTimeSpan.Zero));
		Assert.IsFalse(fixedTerm.AllowsBondLength(MudTimeSpan.FromDays(1)));
		Assert.IsTrue(fixedTerm.AllowsBondLength(month));
		Assert.IsTrue(range.AllowsBondLength(month));
		Assert.IsTrue(range.AllowsBondLength(MudTimeSpan.FromMonths(2)));
		Assert.IsTrue(range.AllowsBondLength(MudTimeSpan.FromMonths(3)));
		Assert.IsFalse(range.AllowsBondLength(MudTimeSpan.FromMonths(4)));
		var combined = fixedTerm + range;
		Assert.AreEqual(MudTimeSpan.FromMonths(2), combined.MinimumGoodBehaviourBondLength);
		Assert.AreEqual(MudTimeSpan.FromMonths(4), combined.GoodBehaviourBondLength);
	}

	[TestMethod]
	public void EffectiveStrategy_ArrestPoliciesRequirePermissionAndANonFinalCase()
	{
		foreach (var strategy in Enum.GetValues<EnforcementStrategy>())
		{
			var law = new Mock<ILaw>();
			law.SetupGet(x => x.EnforcementStrategy).Returns(strategy);
			var crime = new Mock<ICrime>();
			crime.SetupGet(x => x.Law).Returns(law.Object);
			var effective = law.Object.EffectiveEnforcementStrategy();
			Assert.AreEqual(strategy.IsArrestable() ? EnforcementStrategy.NoActiveEnforcement : strategy,
				effective, strategy.ToString());
			Assert.IsFalse(crime.Object.CanSupportRemand(), strategy.ToString());
			law.SetupGet(x => x.CanBeArrested).Returns(true);
			Assert.AreEqual(strategy, law.Object.EffectiveEnforcementStrategy());
			Assert.AreEqual(strategy.IsArrestable(), crime.Object.CanSupportRemand(), strategy.ToString());
			crime.SetupGet(x => x.HasBeenFinalised).Returns(true);
			Assert.IsFalse(crime.Object.CanSupportRemand(), strategy.ToString());
		}
	}

	[TestMethod]
	public void EffectiveStrategy_DisablingLethalArrestDoesNotTurnItIntoAnIndependentKillOrder()
	{
		var law = Mock.Of<ILaw>(x => x.EnforcementStrategy == EnforcementStrategy.LethalForceArrestAndDetainNoWarning);
		Assert.IsFalse(law.EffectiveEnforcementStrategy().IsKillable());
		var directOrder = Mock.Of<ILaw>(x => x.EnforcementStrategy == EnforcementStrategy.KillOnSight);
		Assert.IsTrue(directOrder.EffectiveEnforcementStrategy().IsKillable());
		Assert.IsFalse(directOrder.EffectiveEnforcementStrategy().IsArrestable());
	}
}
