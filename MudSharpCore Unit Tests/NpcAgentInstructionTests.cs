#nullable enable
using System;
using System.Reflection;
using System.Linq;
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
	public void DisengagementReview_DefaultsOffAndRequiresItsOwnWakeSetting()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock }.Object;
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock }.Object;
		var ai = Definition(world);
		Assert.IsFalse(ai.EmbodiedWakeOnDisengage);
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("wake disengage on")));
		var saved = Save(ai);
		ai = Definition(world, saved);
		Assert.IsTrue(ai.EmbodiedWakeOnDisengage);
		Assert.IsFalse(ai.EmbodiedTools.Contains("withdraw"));
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("wake disengage off")));
		Assert.IsFalse(Definition(world, Save(ai)).EmbodiedWakeOnDisengage);
		saved.Element("EmbodiedWakeOnDisengage")!.Remove();
		Assert.IsFalse(Definition(world, saved).EmbodiedWakeOnDisengage);
	}

	[TestMethod]
	public void Exchanges_OptInAndPromptRoundTripIndependentlyOfWorkingPlans()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock }.Object;
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock }.Object;
		var ai = Definition(world);
		void Set(string command) => Assert.IsTrue(ai.BuildingCommand(actor, new StringStack(command)), command);
		Assert.IsFalse(ai.ExchangeMemoryEnabled);
		Set("tools add speak");
		Set("embodied on");
		ai.Thinking.Enabled = true;
		Set("memory exchanges on");
		Assert.IsFalse(ai.UsesExchangeMemory);
		Set("memory character on");
		Set("prompt exchanges Consider your last offer.");
		ai = Definition(world, Save(ai));
		Assert.IsTrue(ai.UsesExchangeMemory);
		Assert.IsFalse(ai.UsesPlanning);
		Assert.Contains("Consider your last offer.", ai.RenderInstructions(NpcInstructionSection.Embodied, 200, true, true));
		Assert.DoesNotContain("Consider your last offer.", ai.RenderInstructions(NpcInstructionSection.Routine, 200));
		Set("memory character off");
		Assert.IsFalse(ai.UsesExchangeMemory);
		Set("memory character on");
		Set("memory exchanges off");
		Assert.IsFalse(Definition(world, Save(ai)).UsesExchangeMemory);
		Assert.DoesNotContain("Consider your last offer.", ai.RenderInstructions(NpcInstructionSection.Embodied, 200, true, true));
	}

	[TestMethod]
	public void Personality_ReachesEveryTierOnceAndBeliefGuidanceRequiresAnEnabledStore()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock }.Object;
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock }.Object;
		var ai = Definition(world);
		void Set(string command) => Assert.IsTrue(ai.BuildingCommand(actor, new StringStack(command)), command);
		Set("tools add wait");
		Set("embodied on");
		ai.Thinking.Enabled = true;
		Set("prompt personality Proud and stubborn. " + new string('a', 245) + " Sensitive.");
		Set("prompt routine You are {{personality}}");
		Set("memory general on");
		Set("memory character off");
		Assert.IsFalse(ai.UsesBeliefs);
		Set("tools add belief");
		ai = Definition(world, Save(ai));
		Assert.IsTrue(ai.UsesBeliefs);
		foreach (var section in new[] { NpcInstructionSection.Appraisal, NpcInstructionSection.Routine,
			         NpcInstructionSection.Behaviour, NpcInstructionSection.Embodied })
		{
			var rendered = ai.RenderInstructions(section, 200, true, true);
			Assert.AreEqual(2, rendered.Split("Proud and stubborn.").Length);
			Assert.AreEqual(section is NpcInstructionSection.Embodied or NpcInstructionSection.Behaviour,
				rendered.Contains("Sensitive."));
			Assert.AreEqual(section == NpcInstructionSection.Embodied,
				rendered.Contains(ai.GetInstructions(NpcInstructionSection.Beliefs)));
		}
		Set("memory general off");
		Assert.IsFalse(ai.UsesBeliefs);
		Set("memory character on");
		Assert.IsTrue(ai.UsesBeliefs);
		Set("tools remove belief");
		Assert.IsFalse(ai.UsesBeliefs);
	}

	[TestMethod]
	public void SocialMemory_RequiresExplicitGrantPlanningAndCharacterMemoryAfterReload()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock }.Object;
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock }.Object;
		var ai = Definition(world);
		bool Set(string text) => ai.BuildingCommand(actor, new StringStack(text));
		Assert.IsTrue(Set("tools add wait"));
		Assert.IsTrue(Set("embodied on"));
		Assert.IsTrue(Set("planning on"));
		Assert.IsTrue(Set("memory character on"));
		ai.Thinking.Enabled = true;
		Assert.IsFalse(ai.UsesSocialMemory);
		Assert.IsTrue(Set("tools add relationship"));
		ai = Definition(world, Save(ai));
		Assert.IsTrue(ai.UsesSocialMemory);
		var guidance = ai.GetInstructions(NpcInstructionSection.Social);
		StringAssert.Contains(ai.RenderInstructions(NpcInstructionSection.Routine, 200), guidance);
		Assert.IsTrue(Set("memory character off"));
		Assert.IsFalse(ai.UsesSocialMemory);
		Assert.IsFalse(ai.RenderInstructions(NpcInstructionSection.Routine, 200).Contains(guidance));
		Assert.IsTrue(Set("memory character on"));
		Assert.IsTrue(Set("planning off"));
		Assert.IsFalse(ai.UsesSocialMemory);
	}

	[TestMethod]
	public void Planning_DutiesRoundTripIndependentlyOfPermissionsAndReissueInvalidatesPriorWork()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock }.Object;
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock }.Object;
		var ai = Definition(world, new XElement("AIControlled"));
		Assert.IsFalse(ai.PlanningEnabled);
		bool Set(string text) => ai.BuildingCommand(actor, new StringStack(text));
		Assert.IsTrue(Set("planning on"));
		Assert.IsFalse(ai.UsesPlanning);
		Assert.IsTrue(Set("duty set stores 4 Take stock at dusk."));
		Assert.IsTrue(Set("duty set Bridge 9 Watch the approaches & report delays."));
		Assert.IsTrue(Set("duty list"));
		Assert.IsFalse(Set("duty set extra 10 Invalid priority."));
		Assert.IsFalse(Set("duty set extra 3 " + new string('x', 241)));
		var prior = ai.Duty("bridge")!;
		ai = Definition(world, Save(ai));
		Assert.IsTrue(ai.PlanningEnabled);
		Assert.AreEqual(prior, ai.Duties.First());
		Assert.AreEqual("Watch the approaches & report delays.", prior.Description);
		Assert.IsEmpty(ai.EmbodiedTools);
		Assert.IsTrue(Set("duty remove bridge"));
		Assert.IsTrue(Set("duty set bridge 9 " + prior.Description));
		Assert.AreNotEqual(prior.Revision, ai.Duty("bridge")!.Revision);
		Assert.IsTrue(Set("planning off"));
		Assert.IsFalse(Definition(world, Save(ai)).PlanningEnabled);
		Assert.AreEqual(2, ai.Duties.Count());
	}

	[TestMethod]
	public void BuilderTools_ExistingNamesRoundTripAndInternalToolsCannotBeGranted()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock }.Object;
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock }.Object;
		var ai = Definition(world);
		string[] existing = """
			stop_activity inspect emote move position watch stop_watching hide unhide sneak stop_sneaking search_tracks
			warn engage hunt abandon_hunt truce stand_down combat_status list_strategies set_strategy switch_target
			get put give drop open eat drink graze forage remember_source advocate_case advocate_argue court_docket
			close lock unlock knock wear remove light extinguish fill check_health bind withdraw
			pace fly land swim ascend descend climb_up climb_down
			court_summon court_case court_advance court_rule court_sentence recall_memory remember_impression relationship belief
			curriculum lesson study callback speak wait patrol_status patrol_muster patrol_invite patrol_route patrol_step patrol_finish
			""".Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
		foreach (var name in existing)
			Assert.IsTrue(ai.BuildingCommand(actor, new StringStack($"tools add {name}")), name);
		foreach (var name in new[] { "appraise", "discover", "plan", "review_plan", "report_progress", "working_plan", "escalate", "reappraise", "unknown" })
			Assert.IsFalse(ai.BuildingCommand(actor, new StringStack($"tools add {name}")), name);
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("tools list")));
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("tools show withdraw")));
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("tools show check_health")));
		Assert.IsFalse(ai.BuildingCommand(actor, new StringStack("tools show appraise")));
		Assert.IsTrue(ai.BuildingCommand(actor, new StringStack("thinking routine tools move inspect patrol_step")));
		Assert.IsFalse(ai.BuildingCommand(actor, new StringStack("thinking routine tools court_rule")));
		var copy = Definition(world, Save(ai));
		CollectionAssert.AreEquivalent(existing, copy.EmbodiedTools.ToArray());
		CollectionAssert.AreEquivalent(new[] { "move", "inspect", "patrol_step" }, copy.Thinking.RoutineTools.ToArray());
	}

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
			Assert.AreEqual($"Custom {section} & <chalk>", copy.GetInstructions(section));
		Assert.IsTrue(copy.BuildingCommand(actor, new StringStack("prompt reset personality")));
		foreach (var section in Enum.GetValues<NpcInstructionSection>().Except([NpcInstructionSection.Personality]))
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
