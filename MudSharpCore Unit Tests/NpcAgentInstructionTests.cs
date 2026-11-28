#nullable enable
using System;
using System.Reflection;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.NPC.AI;
using MudSharp.PerceptionEngine;

namespace MudSharp_Unit_Tests;

[TestClass]
public class NpcAgentInstructionTests
{
	private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

	private static AIControlledAI Definition(IFuturemud world, XElement? saved = null)
	{
		var ai = (AIControlledAI)Activator.CreateInstance(typeof(AIControlledAI), nonPublic: true)!;
		typeof(AIControlledAI).GetProperty("Gameworld")!.SetValue(ai, world);
		typeof(NpcAgentRuntime).GetField("_policy", Private)!.SetValue(NpcAgentRuntime.For(world), new NpcAgentWorldPolicy());
		if (saved is not null)
			typeof(AIControlledAI).GetMethod("LoadDefinition", Private)!.Invoke(ai, [saved.ToString()]);
		return ai;
	}

	private static XElement Save(AIControlledAI ai) =>
		XElement.Parse((string)typeof(AIControlledAI).GetMethod("SaveToXml", Private)!.Invoke(ai, null)!);

	[TestMethod]
	public void ScheduledDreamingRequiresExplicitOptInWhichSurvivesReload()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock }.Object;
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock }.Object;
		var ai = Definition(world, new XElement("AIControlled"));
		Assert.IsFalse(ai.DreamingEnabled);
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("dreaming on")));
		var loaded = Definition(world, Save(ai));
		Assert.IsTrue(loaded.DreamingEnabled);
		Assert.IsTrue(loaded.BuildingCommand(actor, new StringStack("dreaming off")));
		Assert.IsFalse(Definition(world, Save(loaded)).DreamingEnabled);
	}

	[TestMethod]
	public void AdvocateOwnership_RequiresAUsableReasoningWakeForTieredCounsel()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock }.Object;
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock }.Object;
		var ai = Definition(world);
		Assert.IsTrue(NpcEmbodiedTools.HasAdvocacyWake(ai));
		ai.Thinking.Enabled = true;
		ai.Thinking.ProfileName = "bench";
		var profile = new NpcThinkingProfile { Name = "bench" };
		profile.Levels["reasoning"] = new NpcThinkingLevelProfile { Enabled = true };
		NpcAgentRuntime.WorldPolicy(world).ThinkingProfiles = new System.Collections.Generic.Dictionary<string, NpcThinkingProfile> { ["bench"] = profile };
		Assert.IsFalse(NpcEmbodiedTools.HasAdvocacyWake(ai));
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("thinking route court routine")));
		Assert.IsFalse(NpcEmbodiedTools.HasAdvocacyWake(ai));
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("thinking route court reasoning")));
		Assert.IsTrue(NpcEmbodiedTools.HasAdvocacyWake(ai));
		profile.Levels["reasoning"].Enabled = false;
		Assert.IsFalse(NpcEmbodiedTools.HasAdvocacyWake(ai));
	}

	[TestMethod]
	public void HuntWake_IsQuietByDefaultAndPersistsItsConfiguredTier()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock }.Object;
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock }.Object;
		var ai = Definition(world);
		Assert.AreEqual("off", ai.Thinking.Route("hunt"));
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("thinking route hunt routine")));
		Assert.AreEqual("routine", Definition(world, Save(ai)).Thinking.Route("hunt"));
	}

	[TestMethod]
	public void DiscoveredSiteLimit_LoadsBeforeTheFirstRoomIsAssigned()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock }.Object;
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock }.Object;
		var ai = Definition(world);
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("resource memory 8")));
		Assert.AreEqual(8, Definition(world, Save(ai)).ResourceMemoryLimit);
	}

	[TestMethod]
	public void KnownResourceDirections_RequireAllowedRoomAndSurviveReloadUntilAreaIsRemoved()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock }.Object;
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
		actor.SetupGet(x => x.Location.Id).Returns(17);
		actor.SetupGet(x => x.Location.Name).Returns("Willow Pool");
		var ai = Definition(world, new XElement("AIControlled"));
		Assert.IsEmpty(ai.KnownResources);
		Assert.IsFalse(ai.BuildingCommand(actor.Object, new StringStack("resource add water here North of the den")));
		Assert.IsTrue(ai.BuildingCommand(actor.Object, new StringStack("area add here")));
		Assert.IsTrue(ai.BuildingCommand(actor.Object, new StringStack("resource add water here The old spring")));
		Assert.IsTrue(ai.BuildingCommand(actor.Object, new StringStack("resource add water here North of the den")));
		var copy = Definition(world, Save(ai));
		CollectionAssert.AreEqual(new[] { new NpcResourceLandmark(17, "water", "North of the den") },
			new System.Collections.Generic.List<NpcResourceLandmark>(copy.KnownResources));
		var view = System.Text.Json.JsonSerializer.SerializeToElement(NpcEmbodiedTools.KnownResourceView(copy, actor.Object));
		Assert.IsTrue(view[0].GetProperty("here").GetBoolean());
		actor.SetupGet(x => x.Location.Id).Returns(18);
		view = System.Text.Json.JsonSerializer.SerializeToElement(NpcEmbodiedTools.KnownResourceView(copy, actor.Object));
		Assert.IsFalse(view[0].GetProperty("here").GetBoolean());
		actor.SetupGet(x => x.Location.Id).Returns(17);
		Assert.IsTrue(copy.BuildingCommand(actor.Object, new StringStack("area remove here")));
		Assert.IsEmpty(Definition(world, Save(copy)).KnownResources);
	}

	[TestMethod]
	public void BuilderOverrides_ReplaceWholeTemplates_SurviveReloadAndResetIndependently()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock }.Object;
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock }.Object;
		var defaults = Definition(world);
		var older = Definition(world, new XElement("AIControlled"));
		foreach (var section in Enum.GetValues<NpcInstructionSection>())
		{
			Assert.AreEqual(defaults.GetInstructions(section), older.GetInstructions(section));
			Assert.IsTrue(older.BuildingCommand(actor, new StringStack($"prompt {section} Custom {section} & <chalk>")));
		}

		var copy = Definition(world, Save(older));
		foreach (var section in Enum.GetValues<NpcInstructionSection>())
			Assert.AreEqual($"Custom {section} & <chalk>", copy.RenderInstructions(section, 80, true, true));
		Assert.AreEqual("Custom Embodied & <chalk>\n\nCustom StockCounsel & <chalk>",
			copy.RenderInstructions(NpcInstructionSection.Embodied, 80, stockCounsel: true));
		Assert.AreEqual("Custom Routine & <chalk>", copy.RenderInstructions(NpcInstructionSection.Routine, 80, stockCounsel: true));
		Assert.AreEqual("Custom Embodied & <chalk>\n\nCustom CourtRecord & <chalk>",
			copy.RenderInstructions(NpcInstructionSection.Embodied, 80, hearing: true));
		Assert.IsTrue(copy.BuildingCommand(actor, new StringStack("prompt reset routine")));
		Assert.IsFalse(copy.BuildingCommand(actor, new StringStack("prompt reset 1")));
		var saved = Save(copy);
		Assert.IsNull(saved.Element("Instructions")!.Element("Routine"));
		var reloaded = Definition(world, saved);
		Assert.AreEqual(defaults.GetInstructions(NpcInstructionSection.Routine), reloaded.GetInstructions(NpcInstructionSection.Routine));
		Assert.AreEqual("Custom Routine & <chalk>", older.GetInstructions(NpcInstructionSection.Routine));
		Assert.AreEqual("Custom Embodied & <chalk>", reloaded.GetInstructions(NpcInstructionSection.Embodied));
	}

	[TestMethod]
	public void TerritoryWakeRequiresSelectedItemsAndRoutesWhichSurviveReload()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock }.Object;
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock }.Object;
		var original = Definition(world);
		Assert.IsEmpty(original.WatchedItemPrototypeIds);
		Assert.AreEqual("off", original.Thinking.Route("watch"));
		var saved = Save(original);
		saved.Element("WatchedItems")!.Add(new XElement("Prototype", 57), new XElement("Prototype", -2));
		var ai = Definition(world, saved);
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("thinking route item appraisal")));
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("thinking route watch routine")));
		var copy = Definition(world, Save(ai));
		CollectionAssert.AreEquivalent(new long[] { 57 }, new System.Collections.Generic.List<long>(copy.WatchedItemPrototypeIds));
		Assert.AreEqual("appraisal", copy.Thinking.Route("item"));
		Assert.AreEqual("routine", copy.Thinking.Route("watch"));
		Assert.IsTrue(copy.BuildingCommand(actor, new StringStack("wake item remove 57")));
		Assert.IsEmpty(Definition(world, Save(copy)).WatchedItemPrototypeIds);
	}

	[TestMethod]
	public void MultilineEditor_RecallsCurrentText_AndOnlyCommitsOnSubmit()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock }.Object;
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
		var ai = Definition(world);
		var original = ai.GetInstructions(NpcInstructionSection.Embodied);
		Assert.IsTrue(ai.BuildingCommand(actor.Object, new StringStack("prompt embodied")));
		var editor = actor.Invocations[^1];
		Assert.AreEqual("EditorMode", editor.Method.Name);
		Assert.AreEqual(original, editor.Arguments[3]);
		((Action<IOutputHandler, object[]>)editor.Arguments[1]!)(actor.Object.OutputHandler, []);
		Assert.IsNull(Save(ai).Element("Instructions")!.Element("Embodied"));

		Assert.IsTrue(ai.BuildingCommand(actor.Object, new StringStack("prompt embodied")));
		editor = actor.Invocations[^1];
		const string multiline = "You teach law & history.\nAnswer as a curious visitor to <Reed>.";
		((Action<string, IOutputHandler, object[]>)editor.Arguments[0]!)(multiline, actor.Object.OutputHandler, []);
		Assert.AreEqual(multiline, Definition(world, Save(ai)).RenderInstructions(NpcInstructionSection.Embodied, 500));
	}

	[TestMethod]
	public void Render_SubstitutesTrustedFieldsOnce_AndOnlyIncludesApplicableSections()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock }.Object;
		var xml = new XElement("AIControlled",
			new XElement("RoleInstructions", "Teacher {{memory}}"),
			new XElement("VoiceInstructions", "Soft"),
			new XElement("Instructions",
				new XElement("Embodied", "{{role}}\n{{grounding}}|{{memory}}|{{speech_limit}}|{{reasoning}}"),
				new XElement("Grounding", "Consult the ledger."),
				new XElement("Memory", "Remember {{voice}}."),
				new XElement("Reasoning", "Make a plan.")));
		var ai = Definition(world, xml);
		Assert.AreEqual("Teacher {{memory}}\nConsult the ledger.|Remember Soft.|42|Make a plan.",
			ai.RenderInstructions(NpcInstructionSection.Embodied, 42, true, true));
		xml.Add(new XElement("GroundedKnowledge", false));
		Assert.AreEqual("Teacher {{memory}}\n||42|",
			Definition(world, xml).RenderInstructions(NpcInstructionSection.Embodied, 42));
	}
}
