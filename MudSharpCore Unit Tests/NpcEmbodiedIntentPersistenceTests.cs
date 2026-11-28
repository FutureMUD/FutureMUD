#nullable enable
using System;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.FutureProg;
using MudSharp.Movement;
using MudSharp.PerceptionEngine;

namespace MudSharp_Unit_Tests;

[TestClass]
public sealed class NpcEmbodiedIntentPersistenceTests
{
	private static readonly DateTime MoodUpdate = new(2026, 11, 21, 0, 0, 0, DateTimeKind.Utc);

	[TestMethod]
	public void Exploration_OldJourneyWithoutAnExitIdSurvivesAChangeToTheDoor()
	{
		var memory = new NpcResourceRecollections();
		memory.Load(new XElement("Resources", new XElement("Crossing", new XAttribute("from", 1), new XAttribute("to", 2), "North")));
		var familiar = new NpcResourceRecollections.SeenExit(10, 2, "North (open door)");
		Assert.IsFalse(memory.Untried(1, familiar));
		StringAssert.Contains(memory.PassageContext(1, familiar, MoodUpdate), "exact opening");
		Assert.IsTrue(memory.Untried(1, new(20, 2, "courtyard")));
		Assert.IsTrue(memory.Untried(2, new(10, 1, "South")));
	}

	[TestMethod]
	public void Exploration_MultipleRoomEventsForOneMovementRecordOneCrossing()
	{
		var book = new NpcResourceRecollections();
		var journey = Mock.Of<IMovement>();
		Assert.IsTrue(book.Cross(1, 2, "north", 33, journey));
		Assert.IsFalse(book.Cross(1, 2, "north", 33, journey));
		Assert.IsFalse(book.Cross(1, 2, "north", 33, journey));
		Assert.IsTrue(book.Cross(2, 1, "south", 33, Mock.Of<IMovement>()));
		Assert.IsTrue(book.Cross(1, 2, "north", 33, Mock.Of<IMovement>()));
		Assert.AreEqual(3, book.Save()!.Descendants("Travel").Count());
	}

	[TestMethod]
	public void Exploration_ReturnsToASeenJunctionWithoutRevealingTheUntriedDestination()
	{
		var book = new NpcResourceRecollections();
		var north = new NpcResourceRecollections.SeenExit(100, 2, "north");
		var east = new NpcResourceRecollections.SeenExit(200, 3, "east");
		book.Survey(1, "Den", [north, east]);
		book.Cross(1, 2, "north", 100);
		book.Survey(2, "Hollow", [new(100, 1, "south")]);
		book.Observe(2, "Hollow", "water source", "spring", true, 3, MoodUpdate, 44);
		book.CheckWater(2, 44, true, MoodUpdate);
		book.Cross(2, 1, "south", 100);
		var loaded = new NpcResourceRecollections();
		loaded.Load(book.Save());
		var view = JsonSerializer.SerializeToElement(loaded.ExplorationView(1, [1, 2, 3]));
		var travels = view.GetProperty("recent_travel_oldest_first");
		Assert.AreEqual(2, travels.GetArrayLength());
		Assert.AreEqual("Hollow → south → Den", travels[1].GetString());
		var junction = view.GetProperty("seen_openings_without_a_remembered_journey")[0];
		Assert.AreEqual("Den", junction.GetProperty("place").GetString());
		Assert.AreEqual("east", junction.GetProperty("openings").EnumerateArray().Single().GetString());
		StringAssert.Contains(loaded.PassageContext(1, north, MoodUpdate), "empty");
		Assert.IsNull(loaded.NextDirection(1, 3, [1, 2, 3]));
		Assert.IsNull(loaded.ExplorationView(1, [1]));
		Assert.IsNull(loaded.ExplorationView(1, [2, 3]));
	}

	[TestMethod]
	public void Exploration_StoppedAndParallelExitsDoNotConferASuccessfulJourney()
	{
		var book = new NpcResourceRecollections();
		var other = new NpcResourceRecollections.SeenExit(32, 2, "side passage");
		book.Survey(1, "Hall", [new(31, 2, "main passage"), other]);
		book.Stopped(1, 2, 32, "side passage");
		Assert.IsNull(book.NextDirection(1, 2, [1, 2]));
		book.Cross(1, 2, "main passage", 31);
		book.Survey(2, "Meadow", [new(31, 1, "back")]);
		var loaded = new NpcResourceRecollections();
		loaded.Load(book.Save());
		StringAssert.Contains(loaded.PassageContext(1, other, MoodUpdate), "stopped");
		Assert.IsNull(loaded.NextDirection(2, 1, [1, 2]));
		StringAssert.Contains(loaded.PassageContext(2, new(31, 1, "back"), MoodUpdate), "Hall");
		for (var i = 0; i < 12; i++) loaded.Cross(1, 2, "main passage", 31);
		Assert.AreEqual(8, loaded.Save()!.Descendants("Travel").Count());
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void NativeTravelReceiptFollowsOnlyTheRequestedMovementAndCompletesOnce(bool crossed)
	{
		var body = new Mock<ICharacter>();
		var effect = new NpcEmbodiedIntentEffect(body.Object, 29);
		var exit = new Mock<IRoomExit> { DefaultValue = DefaultValue.Mock };
		exit.SetupGet(x => x.OutboundDirectionDescription).Returns("the north");
		var move = new Mock<IMovement>();
		move.Setup(x => x.ExitFor(body.Object)).Returns(exit.Object);
		effect.WatchMovement(move.Object, true);
		// Seed the in-flight state normally committed by UpdateOutcome before the native event.
		typeof(NpcEmbodiedIntentEffect).GetProperty(nameof(effect.LastOutcome))!.SetValue(effect, NpcEmbodiedIntentEffect.MovementStarted);
		typeof(NpcEmbodiedIntentEffect).GetProperty(nameof(effect.PlanOutcome))!.SetValue(effect, NpcEmbodiedIntentEffect.MovementStarted);
		body.Raise(x => x.OnStopMove += null, new MoveEventArgs(body.Object, Mock.Of<IMovement>()));
		Assert.AreEqual(NpcEmbodiedIntentEffect.MovementStarted, effect.LastOutcome);
		var completed = new MoveEventArgs(body.Object, move.Object);
		if (crossed) body.Raise(x => x.OnMoved += null, completed);
		else body.Raise(x => x.OnStopMove += null, completed);
		Assert.AreEqual(crossed ? "You crossed toward the north." : "You stopped before crossing toward the north.", effect.LastOutcome);
		Assert.AreEqual(effect.LastOutcome, effect.PlanOutcome);
		body.Raise(x => x.OnStopMove += null, completed);
		Assert.AreEqual(1L, effect.Version);
	}

	[TestMethod]
	public void FailedCourtCommit_RetainsUnconfirmedReceiptUntilTheCoupledWriteCanSucceed()
	{
		const string previous = "Unconfirmed court_rule. Inspect the current world before acting again.";
		var intent = Load(new XElement("Effect", new XElement("Ai", 29), new XElement("LastOutcome", previous)));
		// An unregistered physical instance prevents a durable commit before any database access.
		Assert.ThrowsExactly<InvalidOperationException>(() => intent.UpdateOutcome("Recorded guilty.", true, () => { }));
		Assert.AreEqual(previous, intent.LastOutcome);
		Assert.AreEqual(string.Empty, intent.PlanOutcome);
		Assert.ThrowsExactly<InvalidOperationException>(() => intent.UpdateOutcome("Read the docket."));
		Assert.AreEqual(previous, intent.LastOutcome);
	}

	[TestMethod]
	public void ReloadDuringNativeTravelAsksForObservation()
	{
		var effect = Load(new XElement("Effect", new XElement("Ai", 29),
			new XElement("LastOutcome", NpcEmbodiedIntentEffect.MovementStarted),
			new XElement("PlanOutcome", NpcEmbodiedIntentEffect.MovementStarted)));
		StringAssert.Contains(effect.PlanOutcome, "before reload");
		Assert.AreEqual(effect.PlanOutcome, effect.LastOutcome);
	}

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
	public void CharacterBackedPlans_RoundTripWithWriterAndCoalescedReviewMetadata()
	{
		var stored = new XElement("Effect",
			new XElement("Ai", 24),
			new XElement("Agenda", "legacy short plan"),
			new XElement("MediumGoal", "legacy long plan"),
			new XElement("PlanRevision", 9),
			new XElement("CharacterPlanFieldsBound", true),
			new XElement("LastPlanWriter", "routine"),
			new XElement("PendingReviewLevel", "reasoning"),
			new XElement("PendingReviewReason", new XCData("The familiar spring was dry")),
			new XElement("PendingReviewRevision", 9));
		var characterPlans = Load(stored, shortPlan: "Find reliable water", longPlan: "Remain within my range");
		Assert.AreEqual("Find reliable water", characterPlans.Agenda);
		Assert.AreEqual("Remain within my range", characterPlans.MediumGoal);
		Assert.AreEqual("routine", characterPlans.LastPlanWriter);
		Assert.AreEqual("reasoning", characterPlans.PendingReviewLevel);
		Assert.AreEqual("The familiar spring was dry", characterPlans.PendingReviewReason);
		Assert.AreEqual(9, characterPlans.PendingReviewRevision);

		var saved = (XElement)typeof(NpcEmbodiedIntentEffect)
			.GetMethod("SaveDefinition", BindingFlags.Instance | BindingFlags.NonPublic)!
			.Invoke(characterPlans, null)!;
		var reloaded = Load(saved, shortPlan: "Search east", longPlan: "Remain within my range");
		Assert.AreEqual("Search east", reloaded.Agenda, "A later character-plan edit is authoritative after reload.");
		Assert.AreEqual("reasoning", reloaded.PendingReviewLevel);
		Assert.AreEqual("The familiar spring was dry", reloaded.PendingReviewReason);
		Assert.AreEqual(9, reloaded.PendingReviewRevision);
	}

	[TestMethod]
	public void LegacyPlanFields_RemainAvailableWhenCharacterBindingWasNeverEnabled()
	{
		var legacy = Load(new XElement("Effect", new XElement("Ai", 24),
			new XElement("Agenda", "Prepare the classroom"),
			new XElement("MediumGoal", "Teach the term's law course")));
		Assert.AreEqual("Prepare the classroom", legacy.Agenda);
		Assert.AreEqual("Teach the term's law course", legacy.MediumGoal);
		Assert.IsFalse((bool)typeof(NpcEmbodiedIntentEffect)
			.GetField("_characterPlanFieldsBound", BindingFlags.Instance | BindingFlags.NonPublic)!
			.GetValue(legacy)!);
	}

	[TestMethod]
	public void ClearedBoundCharacterPlans_DoNotFallBackToStaleLegacyCopies()
	{
		var afterClear = Load(new XElement("Effect", new XElement("Ai", 24),
			new XElement("Agenda", "stale legacy short plan"),
			new XElement("MediumGoal", "stale legacy long plan"),
			new XElement("CharacterPlanFieldsBound", true),
			new XElement("CharacterPlanFieldsInitialised", true)));
		Assert.AreEqual(string.Empty, afterClear.Agenda);
		Assert.AreEqual(string.Empty, afterClear.MediumGoal);
		Assert.IsTrue((bool)typeof(NpcEmbodiedIntentEffect)
			.GetField("_characterPlanFieldsInitialised", BindingFlags.Instance | BindingFlags.NonPublic)!
			.GetValue(afterClear)!);
	}

	[TestMethod]
	public void SecondaryEmbodiedPlans_RoundTripInInstanceIntentWithoutUsingIdentityPlans()
	{
		var stored = new XElement("Effect", new XElement("Ai", 24),
			new XElement("Agenda", "Search the eastern hollow"),
			new XElement("MediumGoal", "Find water in my range"),
			new XElement("CharacterPlanFieldsBound", true),
			new XElement("CharacterPlanFieldsInitialised", true));
		var longPlan = new string('a', 300);
		var first = LoadSecondary(stored, shortPlan: "Search the eastern hollow", longPlan: longPlan);
		first.BindCharacterPlans(true);
		var snapshot = MudSharp.NPC.AI.NpcAgentRuntime.PlanSnapshot.Capture(first);
		((ICharacter)first.Owner).ShortTermPlan = "Search beyond the ridge";
		Assert.AreNotEqual(snapshot, MudSharp.NPC.AI.NpcAgentRuntime.PlanSnapshot.Capture(first));
		var saved = (XElement)typeof(NpcEmbodiedIntentEffect)
			.GetMethod("SaveDefinition", BindingFlags.Instance | BindingFlags.NonPublic)!
			.Invoke(first, null)!;
		var reloaded = LoadSecondary(saved, shortPlan: null, longPlan: null);
		reloaded.BindCharacterPlans(true);
		Assert.AreEqual("Search beyond the ridge", reloaded.Agenda);
		Assert.AreEqual(longPlan, reloaded.MediumGoal);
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

	private static NpcEmbodiedIntentEffect Load(XElement definition, string? shortPlan = null, string? longPlan = null)
	{
		var programs = new Mock<IUneditableAll<IFutureProg>>();
		programs.Setup(x => x.Get(It.IsAny<long>())).Returns((IFutureProg?)null);
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.FutureProgs).Returns(programs.Object);
		var owner = new Mock<ICharacter>();
		owner.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		owner.SetupGet(x => x.ShortTermPlan).Returns(shortPlan!);
		owner.SetupGet(x => x.LongTermPlan).Returns(longPlan!);
		var root = new XElement("Effect", new XElement("ApplicabilityProg", 0), definition);
		var constructor = typeof(NpcEmbodiedIntentEffect).GetConstructor(
			BindingFlags.Instance | BindingFlags.NonPublic, null, [typeof(XElement), typeof(IPerceivable)], null)!;
		return (NpcEmbodiedIntentEffect)constructor.Invoke([root, owner.Object]);
	}

	private static NpcEmbodiedIntentEffect LoadSecondary(XElement definition, string? shortPlan, string? longPlan)
	{
		var programs = new Mock<IUneditableAll<IFutureProg>>();
		programs.Setup(x => x.Get(It.IsAny<long>())).Returns((IFutureProg?)null);
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.FutureProgs).Returns(programs.Object);
		var owner = new Mock<ICharacterInstance>();
		gameworld.Setup(x => x.GetStaticInt("MaximumLongTermPlanLength")).Returns(300);
		owner.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		owner.SetupGet(x => x.IsPrimaryInstance).Returns(false);
		owner.SetupProperty(x => x.ShortTermPlan, shortPlan!);
		owner.SetupProperty(x => x.LongTermPlan, longPlan!);
		var root = new XElement("Effect", new XElement("ApplicabilityProg", 0), definition);
		var constructor = typeof(NpcEmbodiedIntentEffect).GetConstructor(
			BindingFlags.Instance | BindingFlags.NonPublic, null, [typeof(XElement), typeof(IPerceivable)], null)!;
		return (NpcEmbodiedIntentEffect)constructor.Invoke([root, owner.Object]);
	}
}
