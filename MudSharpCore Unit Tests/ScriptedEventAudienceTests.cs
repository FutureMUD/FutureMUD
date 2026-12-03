using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.RPG.ScriptedEvents;

namespace MudSharp_Unit_Tests;

[TestClass]
public class ScriptedEventAudienceTests
{
	[TestMethod]
	public void TryParseAudienceDuration_SuffixedDuration_ParsesInvariantly()
	{
		Assert.IsTrue(ScriptedEvent.TryParseAudienceDuration("2 days", out var duration));
		Assert.AreEqual(TimeSpan.FromDays(2), duration);

		Assert.IsTrue(ScriptedEvent.TryParseAudienceDuration("1.5h", out duration));
		Assert.AreEqual(TimeSpan.FromMinutes(90), duration);
	}

	[TestMethod]
	public void TryParseAudienceDuration_TimeSpanText_Parses()
	{
		Assert.IsTrue(ScriptedEvent.TryParseAudienceDuration("00:15:00", out var duration));
		Assert.AreEqual(TimeSpan.FromMinutes(15), duration);
	}

	[TestMethod]
	public void TryParseAudienceDuration_UnknownOrOversizedSuffix_Fails()
	{
		Assert.IsFalse(ScriptedEvent.TryParseAudienceDuration("nonsense", out _));
		Assert.IsFalse(ScriptedEvent.TryParseAudienceDuration("31d", out _));
	}
}
