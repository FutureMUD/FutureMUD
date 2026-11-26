#nullable enable
using System;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.PerceptionEngine;

namespace MudSharp_Unit_Tests;

[TestClass]
public sealed class NpcEmbodiedIntentPersistenceTests
{
	private static readonly DateTime MoodUpdate = new(2026, 11, 21, 0, 0, 0, DateTimeKind.Utc);

	[TestMethod]
	public void SeeingAReplacementSourceWithTheSameNameDoesNotTransferPriorDrinks()
	{
		var book = new NpcResourceRecollections();
		book.Observe(10, "Hollow", "drinking vessel", "a bowl", true, 2, MoodUpdate, 11);
		book.Observe(10, "Hollow", "drinking vessel", "a bowl", false, 2, MoodUpdate, 12);
		Assert.AreEqual(0, book.Recall([10], 2, MoodUpdate).Single().Uses);
	}

	[TestMethod]
	public void DiscoveredSources_ArePersonalDurableAndRoutedOnlyByAllowedExperiencedCrossings()
	{
		var learner = Load(new XElement("Effect", new XElement("Ai", 29)));
		var book = learner.Resources;
		book.Cross(10, 11, "north");
		book.Cross(11, 12, "east");
		book.Observe(12, "Willow Hollow", "water source", "a spring", false, 4, MoodUpdate);
		Assert.AreEqual(0, book.Recall([10, 11, 12], 4, MoodUpdate).Single().Uses);
		book.Observe(12, "Willow Hollow", "water source", "a spring", true, 4, MoodUpdate);
		var saved = (XElement)typeof(NpcEmbodiedIntentEffect).GetMethod("SaveDefinition", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(learner, null)!;
		var reloaded = Load(saved).Resources;
		Assert.AreEqual(1, reloaded.Recall([10, 11, 12], 4, MoodUpdate).Single().Uses);
		Assert.AreEqual("north", reloaded.NextDirection(10, 12, [10, 11, 12]));
		Assert.IsNull(reloaded.NextDirection(10, 12, [10, 12]));
		Assert.IsNull(reloaded.NextDirection(12, 10, [10, 11, 12]));
		Assert.IsEmpty(reloaded.Recall([10, 11, 12], 0, MoodUpdate));
		Assert.IsEmpty(Load(new XElement("Effect", new XElement("Ai", 29))).Resources.Recall([10, 11, 12], 4, MoodUpdate));
	}

	[TestMethod]
	public void FailedSiteCheck_CoolsRecallAndLooseFoodExpiresBeforeARepeatableSource()
	{
		var book = new NpcResourceRecollections();
		book.Observe(10, "Meadow", "carcass", "a rabbit", true, 2, MoodUpdate);
		book.Observe(11, "Hill", "pasture", "grass", true, 2, MoodUpdate);
		Assert.IsTrue(book.Miss(11, "pasture"));
		Assert.IsTrue(book.Recall([10, 11], 2, MoodUpdate.AddDays(1)).Single().Missing);
		book.Observe(11, "Hill", "pasture", "grass", true, 2, MoodUpdate.AddDays(1));
		var pasture = book.Recall([10, 11], 2, MoodUpdate.AddDays(1)).Single();
		Assert.IsFalse(pasture.Missing);
		Assert.AreEqual(2, pasture.Uses);
		book.Observe(12, "Vale", "water source", "spring", true, 1, MoodUpdate.AddDays(1));
		Assert.AreEqual(12L, book.Recall([10, 11, 12], 2, MoodUpdate.AddDays(1)).Single().Room);
	}

	[TestMethod]
	public void EffectXmlRoundTrip_PreservesPlansMoodAndLevelBudgets()
	{
		var stored = new XElement("Effect",
			new XElement("Ai", 24),
			new XElement("Agenda", new XCData("Prepare the law lesson")),
			new XElement("NextStep", new XCData("Collect chalk")),
			new XElement("Instruction", new XCData("Answer students, then resume preparation")),
			new XElement("MediumGoal", new XCData("Prepare apprentices for the moot court")),
			new XElement("Interpretation", new XCData("The visitor asked for directions")),
			new XElement("MoodKey", "alert"),
			new XElement("MoodIntensity", 2),
			new XElement("MoodCause", "The recognised visitor asked about a second lantern."),
			new XElement("MoodCue", "May I borrow another?"),
			new XElement("MoodSubject", 12),
			new XElement("PeriodicStimulus", "unchanged bridge scene"),
			new XElement("MoodUpdatedUtc", MoodUpdate.ToString("O")),
			new XElement("PlanRevision", 7),
			new XElement("LevelUsage", new XElement("Level",
				new XAttribute("name", "routine"),
				new XAttribute("hour", MoodUpdate.ToString("O")),
				new XAttribute("count", 3))),
			new XElement("EarliestWakeUtc", MoodUpdate.ToString("O")),
			new XElement("EarliestEntryWakeUtc", MoodUpdate.AddMinutes(2).ToString("O")),
			new XElement("LastOutcome", "Saved preparation plan"),
			new XElement("PlanOutcome", "Chalk acquired"),
			new XElement("Version", 12));

		var first = Load(stored);
		var saved = (XElement)typeof(NpcEmbodiedIntentEffect)
			.GetMethod("SaveDefinition", BindingFlags.Instance | BindingFlags.NonPublic)!
			.Invoke(first, null)!;
		var loaded = Load(saved);

		Assert.AreEqual("Prepare the law lesson", loaded.Agenda);
		Assert.AreEqual("Collect chalk", loaded.NextStep);
		Assert.AreEqual("Answer students, then resume preparation", loaded.Instruction);
		Assert.AreEqual("Prepare apprentices for the moot court", loaded.MediumGoal);
		Assert.AreEqual("The visitor asked for directions", loaded.Interpretation);
		Assert.AreEqual("Chalk acquired", loaded.PlanOutcome);
		Assert.AreEqual(7, loaded.PlanRevision);
		Assert.AreEqual("alert", loaded.Mood("composed", MoodUpdate).Key);
		Assert.AreEqual(1, loaded.Mood("composed", MoodUpdate.AddHours(1)).Intensity);
		Assert.AreEqual(("composed", 0), loaded.Mood("composed", MoodUpdate,
			new System.Collections.Generic.Dictionary<string, string> { ["composed"] = "Calm" }));
		Assert.AreEqual(MoodUpdate.AddHours(2), loaded.MoodExpiresUtc);
		Assert.AreEqual(loaded.MoodCause, loaded.VisibleMoodCause(2, 12));
		Assert.AreNotEqual(loaded.MoodCause, loaded.VisibleMoodCause(2, 12, false));
		Assert.AreNotEqual(loaded.MoodCause, loaded.VisibleMoodCause(2, 13));
		Assert.AreEqual("May I borrow another?", loaded.MoodCue);
		Assert.IsNull(loaded.VisibleMoodCause(0, 12));
		Assert.IsFalse(loaded.Appraise("alert", 1, "composed", MoodUpdate.AddHours(2), "unchanged bridge scene",
			new System.Collections.Generic.Dictionary<string, string> { ["alert"] = "watchful" },
			"An unchanged scene", "quiet", 12, true));
		Assert.AreEqual(1, NpcEmbodiedIntentEffect.AppraisedIntensity("angry", 3, "wary", 1, "composed"));
		Assert.AreEqual(MoodUpdate, loaded.EarliestWakeUtc);
		Assert.AreEqual(MoodUpdate.AddMinutes(2), loaded.EarliestEntryWakeUtc);
		var budget = saved.Element("LevelUsage")!.Elements("Level").Single();
		Assert.AreEqual("routine", budget.Attribute("name")!.Value);
		Assert.AreEqual("3", budget.Attribute("count")!.Value);
		Assert.IsTrue(loaded.RedactMoodEvidence(true));
		var cleared = Load((XElement)typeof(NpcEmbodiedIntentEffect)
			.GetMethod("SaveDefinition", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(loaded, null)!);
		Assert.AreEqual(("alert", 2), cleared.Mood("composed", MoodUpdate));
		Assert.IsNull(cleared.VisibleMoodCause(2, 12));
		Assert.AreEqual("", cleared.MoodCue);
	}

	[TestMethod]
	public void LegacyEffectXml_UsesBuilderBaselineAndEmptyTieredState()
	{
		var legacy = Load(new XElement("Effect", new XElement("Ai", 24),
			new XElement("Agenda", "Existing goal"), new XElement("NextStep", "Existing next step")));
		Assert.AreEqual(("composed", 0), legacy.Mood("composed", MoodUpdate));
		Assert.IsNull(legacy.MoodExpiresUtc);
		Assert.AreEqual(0, legacy.PlanRevision);
		Assert.AreEqual(DateTime.MinValue, legacy.EarliestEntryWakeUtc);
		Assert.AreEqual(string.Empty, legacy.Instruction);
		Assert.AreEqual(string.Empty, legacy.MediumGoal);
		Assert.AreEqual(string.Empty, legacy.PlanOutcome);
	}

	private static NpcEmbodiedIntentEffect Load(XElement definition)
	{
		var programs = new Mock<IUneditableAll<IFutureProg>>();
		programs.Setup(x => x.Get(It.IsAny<long>())).Returns((IFutureProg?)null);
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.FutureProgs).Returns(programs.Object);
		var owner = new Mock<ICharacter>();
		owner.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		var root = new XElement("Effect", new XElement("ApplicabilityProg", 0), definition);
		var constructor = typeof(NpcEmbodiedIntentEffect).GetConstructor(
			BindingFlags.Instance | BindingFlags.NonPublic, null, [typeof(XElement), typeof(IPerceivable)], null)!;
		return (NpcEmbodiedIntentEffect)constructor.Invoke([root, owner.Object]);
	}
}
