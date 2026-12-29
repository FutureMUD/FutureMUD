#nullable enable

using System;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.NPC.AI;

namespace FutureMUDLibrary_Unit_Tests;

[TestClass]
public class GamePlayerProfileTests
{
	[TestMethod]
	public void PrivateOffers_ExistingPurseRequiresSeparateConsentAndReportingPolicy()
	{
		var legacy = GamePlayerProfile.FromXml(XElement.Parse("""<Definition currency="4" unit="2" loss="7" invite="true" />"""));
		Assert.IsTrue(legacy.WillWager(4, 2));
		Assert.IsFalse(legacy.WillWager(4, 2, true));
		Assert.IsFalse(legacy.WouldReport(true));
		var regular = GamePlayerProfile.FromXml((legacy with { Illicit = true, Report = GamingReportPolicy.AfterLoss }).ToXml());
		Assert.IsTrue(regular.WillWager(4, 2, true));
		Assert.IsFalse(regular.WillWager(4, 3, true));
		Assert.IsFalse(regular.WillWager(5, 2, true));
		Assert.IsFalse(regular.WouldReport(false));
		Assert.IsTrue(regular.WouldReport(true));
		Assert.IsTrue((regular with { Report = GamingReportPolicy.Always }).WouldReport(false));
		Assert.IsFalse((regular with { Report = GamingReportPolicy.Never }).WouldReport(true));
		Assert.IsFalse((regular with { Illicit = false }).WouldReport(true));
	}

	[TestMethod]
	public void Profile_DefaultsToPractice_AndRequiresExplicitFundedLimits()
	{
		var profile = GamePlayerProfile.FromXml(new XElement("Definition"));
		Assert.IsFalse(profile.WillWager(1, 1));
		Assert.IsFalse((profile with { Currency = 1, UnitLimit = 4 }).WillWager(1, 3));
		profile = profile with { Games = [41, 77], Currency = 1, UnitLimit = 2.5m, LossLimit = 8,
			Keep = 12, WillPlay = 6, Reaction = 34, Surface = 172, PeriodMinutes = 20, Invite = true, Teach = false };
		var copy = GamePlayerProfile.FromXml(XElement.Parse(profile.ToXml().ToString()));
		Assert.IsTrue(XNode.DeepEquals(profile.ToXml(), copy.ToXml()));
		Assert.IsTrue(copy.Allows(77));
		Assert.IsFalse(copy.Allows(5));
		Assert.IsTrue(copy.WillWager(1, 2.5m));
		Assert.IsFalse(copy.WillWager(2, 2));
		Assert.IsFalse(copy.WillWager(1, 3));
		Assert.ThrowsExactly<FormatException>(() => GamePlayerProfile.FromXml((profile with { Keep = -1 }).ToXml()));
		Assert.ThrowsExactly<FormatException>(() => GamePlayerProfile.FromXml((profile with { Delay = 0 }).ToXml()));
	}
}
