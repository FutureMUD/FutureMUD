#nullable enable
using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.NPC.AI;

namespace MudSharp_Unit_Tests;

[TestClass]
public class NpcThinkingConfigurationTests
{
	[TestMethod]
	public void PerDefinitionLevels_InheritModelsAndCannotRaiseWorldBudgets()
	{
		var ai = (AIControlledAI)Activator.CreateInstance(typeof(AIControlledAI), nonPublic: true)!;
		ai.Thinking.ProfileName = "shared";
		var policy = new NpcAgentWorldPolicy
		{
			StandardModel = "cheap-model",
			StandardReasoningEffort = "low",
			Standard = new NpcAgentBudgetTier { MaxInputTokens = 2000, MaxOutputTokens = 200, HourlyRequests = 12 },
			ThinkingProfiles = new Dictionary<string, NpcThinkingProfile>(StringComparer.OrdinalIgnoreCase)
			{
				["shared"] = new NpcThinkingProfile
				{
					Name = "shared",
					Levels = new Dictionary<string, NpcThinkingLevelProfile>(StringComparer.OrdinalIgnoreCase)
					{
						["routine"] = new() { Enabled = true, Model = "", Effort = "", Input = 5000, Output = 0, Hourly = 100 }
					}
				}
			}
		};

		var selected = ai.Thinking.Level("routine", policy, "standard");

		Assert.IsTrue(selected.Enabled);
		Assert.AreEqual("cheap-model", selected.Model);
		Assert.AreEqual("low", selected.Effort);
		Assert.AreEqual(2000, selected.Input);
		Assert.AreEqual(200, selected.Output);
		Assert.AreEqual(12, selected.Hourly);
		ai.Thinking.SetOverride("routine", new NpcThinkingLevelProfile { EnabledOverride = false });
		Assert.IsFalse(ai.Thinking.Level("routine", policy, "standard").Enabled);
		policy.ThinkingProfiles["shared"].Levels["routine"].Enabled = false;
		ai.Thinking.SetOverride("routine", new NpcThinkingLevelProfile { EnabledOverride = true });
		Assert.IsFalse(ai.Thinking.Level("routine", policy, "standard").Enabled);
	}

	[TestMethod]
	public void ThinkingXml_RoundTripsRoutesMoodsAndRoutineTools_AndDefaultsMissingRoutesOff()
	{
		var ai = (AIControlledAI)Activator.CreateInstance(typeof(AIControlledAI), nonPublic: true)!;
		var thinking = ai.Thinking;
		thinking.Load(new XElement("Thinking",
			new XAttribute("enabled", "true"), new XAttribute("profile", "shared"), new XAttribute("baseline", "calm"),
			new XElement("Routes", new XElement("Route", new XAttribute("event", "direct"), new XAttribute("level", "reasoning"))),
			new XElement("Moods", new XElement("Mood", new XAttribute("key", "calm"), new XCData("calm and attentive")),
				new XElement("Mood", new XAttribute("key", "off"), new XCData("reserved"))),
			new XElement("RoutineTools", new XElement("Tool", "inspect"), new XElement("Tool", "not-a-tool"))));

		Assert.IsTrue(thinking.Enabled);
		Assert.AreEqual("reasoning", thinking.Route("direct"));
		Assert.AreEqual("off", thinking.Route("ambient"));
		Assert.AreEqual("calm", thinking.Baseline);
		Assert.IsTrue(thinking.Moods.ContainsKey("calm"));
		Assert.IsFalse(thinking.Moods.ContainsKey("off"));
		CollectionAssert.AreEqual(new[] { "inspect" }, new System.Collections.Generic.List<string>(thinking.RoutineTools));
	}
}
