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
using MudSharp.NPC.AI;
using MudSharp.PerceptionEngine;
using CharacterClass = MudSharp.Character.Character;

namespace MudSharp_Unit_Tests;

[TestClass]
public sealed class NpcEmbodiedIntentPersistenceTests
{
	private static readonly DateTime MoodUpdate = new(2026, 11, 21, 0, 0, 0, DateTimeKind.Utc);

	[TestMethod]
	public void SecondaryBody_RefreshesOnlyTheAgentEffectsWithoutLosingInstanceMetadata()
	{
		var owner = Mock.Of<ICharacter>();
		var marker = new NpcAgentPause(owner).SaveToXml([]);
		var privacy = new NpcScenePrivacy(owner).SaveToXml([]);
		var intent = new NpcEmbodiedIntentEffect(owner, 6).SaveToXml([]);
		var episode = new NpcAnimalSleepEffect(owner, 6);
		var sleep = episode.SaveToXml(new() { [episode] = TimeSpan.FromSeconds(45) });
		var metadata = new XElement("PhysicalClone", new XAttribute("source", 72));
		var other = new XElement("Effect", new XElement("Type", "Other"));
		var previous = new XElement("Effects", metadata, other, privacy).ToString();
		var current = new XElement("Effects", marker, intent, sleep);
		var first = CharacterClass.MergeNpcInstanceEffects(previous, current);
		var reloaded = XElement.Parse(CharacterClass.MergeNpcInstanceEffects(first, current));
		var active = reloaded.Elements().Where(CharacterClass.IsNpcInstanceEffect).ToArray();
		Assert.HasCount(3, active);
		Assert.AreEqual("NpcAgentPause", active[0].Element("Type")?.Value);
		Assert.AreEqual("NpcEmbodiedIntent", active[1].Element("Type")?.Value);
		Assert.AreEqual("45000", active[2].Element("Remaining")?.Value);
		Assert.IsTrue(XNode.DeepEquals(metadata, reloaded.Element("PhysicalClone")));
		Assert.IsTrue(XNode.DeepEquals(other, reloaded.Elements("Effect").First()));
		var optedOut = CharacterClass.MergeNpcInstanceEffects(first, new XElement("Effects", privacy));
		var restored = XElement.Parse(optedOut).Elements().Single(CharacterClass.IsNpcInstanceEffect);
		Assert.AreEqual("NpcScenePrivacy", restored.Element("Type")?.Value);
		var cleared = CharacterClass.MergeNpcInstanceEffects(optedOut, new XElement("Effects"));
		Assert.AreEqual(new XElement("Effects", metadata, other).ToString(), cleared);
	}

	[TestMethod]
	public void ObjectiveEvidence_StaysWithItsOriginalObjectiveAfterAnInterruptionAndReload()
	{
		var at = MoodUpdate;
		var first = Assignment("Deliver the parcel");
		var other = Assignment("Attend to the next customer");
		var book = NpcPortfolio.Empty.Write(first, "new", "active", 5, [], [], at)!
			.Write(other, "new", "active", 7, [], [], at)!;
		var intent = Load(new XElement("Effect", new XElement("Ai", 29), book.Save()));
		intent.RecordExperience(at, "give", "refused", "Their hands were full.", first.Id, 12345);
		for (var i = 1; i <= 8; i++)
			intent.RecordExperience(at.AddSeconds(i), "speak", "spoken_only", "You spoke.", other.Id, 27);
		Assert.HasCount(6, intent.RecentExperience(at.AddSeconds(10), TimeSpan.FromMinutes(1)));
		var evidence = intent.ObjectiveEvidence.Single();
		Assert.AreEqual(first.Id, evidence.Objective);
		Assert.AreEqual(12345L, evidence.Participant);
		Assert.AreEqual(other.Id, intent.Work!.Id);
		var definition = (XElement)typeof(NpcEmbodiedIntentEffect).GetMethod("SaveDefinition",
			BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(intent, null)!;
		var loaded = Load(definition);
		Assert.AreEqual(evidence, loaded.ObjectiveEvidence.Single());
		Assert.AreEqual("suspended", loaded.Portfolio.Find(first.Id)!.State);
		var pending = new NpcExperience(at, "move", "started", "Crossing.") { Objective = first.Id };
		definition.Element("ObjectiveEvidence")!.ReplaceNodes(pending.Save());
		Assert.AreEqual("unconfirmed", Load(definition).ObjectiveEvidence.Single().Status);
		definition.Element("Portfolio")!.Remove();
		Assert.IsEmpty(Load(definition).ObjectiveEvidence);
	}

	[TestMethod]
	public void PeriodicOpportunity_DoesNotPresentAPastThresholdAsAScheduledWake()
	{
		var at = MoodUpdate;
		Assert.AreEqual("next eligible minute tick", NpcAgentRuntime.PeriodicOpportunity(at, at.AddHours(-1), _ => "past"));
		Assert.AreEqual("eligible from later", NpcAgentRuntime.PeriodicOpportunity(at, at.AddMinutes(1), _ => "later"));
	}

	[TestMethod]
	public void ScheduledReview_CoalescesInactiveWorkAndLivePromisesAndDoesNotRepeatAfterReload()
	{
		var at = MoodUpdate;
		var due = at.AddMinutes(3);
		var promise = new NpcSituation("promise", 11, "promise", "Review a lesson", "made", "Ready", at, at.AddMinutes(10))
			{ ReviewUtc = due };
		var first = Assignment("Tend the garden") with { ReviewUtc = due };
		var second = Assignment("Prepare") with { ReviewUtc = due.AddMinutes(1) };
		var book = NpcPortfolio.Empty.Write(first, "new", "active", 4, [], [], at)!
			.Write(second, "new", "monitoring", 8, [], [], at)!
			.Write(Assignment("Attend to a visitor"), "new", "active", 5, [], [], at)!;
		var data = new XElement("Effect", new XElement("Ai", 29), book.Save(), new XElement("Situations", promise.Save()));
		var pending = Load(data);
		Assert.IsEmpty(pending.DueReviews(at));
		Assert.HasCount(2, pending.DueReviews(due));
		Assert.HasCount(3, pending.DueReviews(due.AddMinutes(1)));
		Assert.HasCount(2, pending.DueReviews(at.AddMinutes(10)));
		Assert.IsEmpty(pending.DueReviews(due.AddMinutes(31)));
		Assert.AreEqual("Attend to a visitor", pending.Work!.Objective);
		pending.DeferReviews(due.AddMinutes(2));
		Assert.IsEmpty(pending.DueReviews(due.AddMinutes(1)));
		Assert.AreEqual(DateTime.MinValue, pending.LastReviewUtc);
		pending.ConfirmReview(due);
		pending.ConfirmReview(due.AddMinutes(-1));
		Assert.AreEqual(due, pending.LastReviewUtc);
		var reload = Load(pending.SaveToXml([]).Element("Effect")!);
		Assert.IsEmpty(reload.DueReviews(due.AddMinutes(1)));
		Assert.AreEqual(second.Id, reload.DueReviews(due.AddMinutes(2)).Single().Id);
		Assert.AreEqual(due, reload.Situations(due).Single().ReviewUtc);
		Assert.AreEqual("suspended", reload.Portfolio.Find(first.Id)!.State);
	}

	[TestMethod]
	public void Upgrading_RetainsExistingLevelUsageWithoutIncrementingItOnReviewOrMoodChanges()
	{
		var hour = MoodUpdate.Date.AddHours(MoodUpdate.Hour);
		var old = new XElement("LevelUsage", new XElement("Level", new XAttribute("name", "appraisal"),
			new XAttribute("hour", hour), new XAttribute("count", 7)));
		var loaded = Load(new XElement("Effect", new XElement("Ai", 29), old));
		Assert.AreEqual((hour, 7), loaded.LegacyLevelUsage("appraisal"));
		Assert.AreEqual((DateTime.MinValue, 0), loaded.LegacyLevelUsage("routine"));
		loaded.ConfirmReview(MoodUpdate);
		Assert.IsTrue(loaded.Appraise("alert", 1, "calm", MoodUpdate, "arrival",
			new System.Collections.Generic.Dictionary<string, string> { ["calm"] = "Calm", ["alert"] = "Alert" },
			"visitor", "footsteps", 25, false));
		var reload = Load(loaded.SaveToXml([]).Element("Effect")!);
		Assert.AreEqual((hour, 7), reload.LegacyLevelUsage("appraisal"));
		Assert.AreEqual("alert", reload.MoodKey);
		Assert.AreEqual(MoodUpdate, reload.LastReviewUtc);
	}

	[TestMethod]
	public void ScheduledReview_PromiseExpiryAndWakeAreIndependentAndRestrictedToOptedInSchemas()
	{
		var at = MoodUpdate;
		var promise = new NpcSituation("promise", 11, "promise", "Talk later", "made", "Visitor returned", at, at.AddMinutes(10));
		Assert.IsNull(NpcSituation.Load(promise.Save())!.ReviewUtc);
		Assert.IsFalse((promise with { ReviewUtc = promise.Expires }).Valid);
		Assert.IsFalse((promise with { ReviewUtc = at }).Valid);
		foreach (var enabled in new[] { true, false })
		{
			var request = new NpcEmbodiedProtocol().Prepare("gpt-5-mini", "low", 1024, "Role", "{}", ["speak"],
				false, false, "reasoning", promise: true, timedPromises: enabled);
			using var doc = JsonDocument.Parse(request.ToMemory());
			var speech = doc.RootElement.GetProperty("tools").EnumerateArray().Single(x => x.GetProperty("name").GetString() == "speak");
			Assert.AreEqual(enabled, speech.GetProperty("parameters").GetProperty("properties").TryGetProperty("review_minutes", out _));
		}
	}

	[TestMethod]
	public void Reconsider_UsesTheCircumstancesOfEachHorizonWithoutCompletingItOrLeakingAcrossTiers()
	{
		var ai = (AIControlledAI)Activator.CreateInstance(typeof(AIControlledAI), nonPublic: true)!;
		const string next = "Leave to the east";
		const string upcoming = "Take the travellers to a safe inn";
		var intent = Load(new XElement("Effect", new XElement("Ai", 29),
			new XElement("NextStep", next), new XElement("Agenda", upcoming),
			new XElement("MediumGoal", "Reopen the east road"),
			new XElement("ImmediateContext", new XAttribute("at", MoodUpdate), new XAttribute("room", 45),
				new XAttribute("layer", 0), new XAttribute("fighting", true), new XAttribute("travelling", true)),
			new XElement("ShortContext", new XAttribute("at", MoodUpdate), new XAttribute("room", 0), new XAttribute("layer", 0))));
		JsonElement View(string level) => JsonSerializer.SerializeToElement(NpcAgentRuntime.PlanView(level, intent, ai, MoodUpdate));
		var appraisal = View("appraisal");
		var evidence = appraisal.GetProperty("reconsider").GetProperty("immediate").GetString()!;
		Assert.Contains("different room", evidence);
		Assert.Contains("no longer fighting", evidence);
		Assert.Contains("travel arrangement ended", evidence);
		Assert.DoesNotContain(upcoming, appraisal.ToString());
		var routine = View("routine");
		Assert.AreEqual(next, routine.GetProperty("immediate").GetString());
		Assert.AreEqual(upcoming, routine.GetProperty("short_term").GetString());
		Assert.IsFalse(routine.TryGetProperty("long_term", out _));
		Assert.AreEqual(JsonValueKind.Null, routine.GetProperty("reconsider").GetProperty("short_term").ValueKind);
		Assert.AreEqual("Reopen the east road", View("reasoning").GetProperty("long_term").GetString());
		Assert.AreEqual(next, intent.NextStep);
		Assert.AreEqual(0L, intent.PlanRevision);
		Assert.IsNotNull(intent.ReconsiderPlan(false, MoodUpdate + ai.SessionTimeout, ai.SessionTimeout));
	}

	[TestMethod]
	public void Reconsider_AnEmptyPlanIsNotAConfirmationAndLegacyPlansDoNotAcquireInventedEvidence()
	{
		var intent = Load(new XElement("Effect", new XElement("Ai", 29),
			new XElement("NextStep", "Take another step"), new XElement("PlanRevision", 3),
			new XElement("PendingReviewLevel", "routine"), new XElement("PendingReviewRevision", 3)));
		var before = intent.PlanRevision;
		intent.RevisePlan("", "", "", "", "", "routine");
		Assert.Contains("No change", NpcAgentRuntime.PlanReceipt(before, intent.PlanRevision));
		Assert.AreEqual(before, intent.PlanRevision);
		Assert.AreEqual("routine", intent.PendingReviewLevel);
		Assert.Contains("No original circumstances", intent.ReconsiderPlan(true, MoodUpdate, TimeSpan.FromMinutes(5))!);
		Assert.IsNull(intent.ReconsiderPlan(false, MoodUpdate, TimeSpan.FromMinutes(5)));
	}

	[TestMethod]
	public void Reconsider_ConfirmationRenewsJustTheSelectedHorizonAndNeverBecomesPlanText()
	{
		var intent = Load(new XElement("Effect", new XElement("Ai", 29),
			new XElement("NextStep", "Wait by the entrance"), new XElement("Agenda", "Meet the visitors"),
			new XElement("MediumGoal", "Reopen the school")));
		// The test owner is deliberately detached. Examine the edit staged before the write boundary.
		Assert.ThrowsExactly<InvalidOperationException>(() =>
			intent.RevisePlan("", "[confirm]", "", "[confirm]", "", "reasoning", MoodUpdate));
		Assert.AreEqual(1L, intent.PlanRevision);
		Assert.AreEqual("Wait by the entrance", intent.NextStep);
		Assert.AreEqual("Reopen the school", intent.MediumGoal);
		Assert.IsNull(intent.ReconsiderPlan(true, MoodUpdate, TimeSpan.FromMinutes(5)));
		Assert.Contains("No original circumstances", intent.ReconsiderPlan(false, MoodUpdate, TimeSpan.FromMinutes(5))!);
	}

	[TestMethod]
	public void Reconsider_ExternalChangesDoNotInheritEarlierEvidenceAndNoConsentSurvivesReload()
	{
		var data = new XElement("Effect", new XElement("Ai", 29),
			new XElement("CharacterPlanFieldsBound", true), new XElement("Agenda", "Explore the coast"),
			new XElement("ShortContext", new XAttribute("at", MoodUpdate), new XAttribute("room", 0), new XAttribute("layer", 0)));
		var intent = Load(data, "Explore the coast");
		Assert.IsNull(intent.ReconsiderPlan(false, MoodUpdate, TimeSpan.FromMinutes(5)));
		intent.TravelChanged(true);
		var saved = (XElement)typeof(NpcEmbodiedIntentEffect)
			.GetMethod("SaveDefinition", BindingFlags.Instance | BindingFlags.NonPublic)!
			.Invoke(intent, null)!;
		Assert.Contains("arrangement ended", Load(saved, "Explore the coast")
			.ReconsiderPlan(false, MoodUpdate, TimeSpan.FromMinutes(5))!);
		((ICharacter)intent.Owner).ShortTermPlan = "Find my dog";
		Assert.Contains("No original circumstances", intent.ReconsiderPlan(false, MoodUpdate, TimeSpan.FromMinutes(5))!);
	}

	private static NpcWorkingPlan Assignment(string name) =>
		new("", Guid.Empty, name, [], [new NpcWorkStep("Look around", "current", "", "I can see the scene.")],
			"Check locally", "Report a change", null, "");

	[TestMethod]
	public void PersonalPlan_OnlyOwnMirroredTextFollowsTheActiveObjective()
	{
		var plan = Assignment("Prepare the hall");
		var book = NpcPortfolio.Empty.Write(plan, "new", "active", 5, [], [], MoodUpdate)!;
		NpcEmbodiedIntentEffect Bound(string agenda, string owner) => Load(new XElement("Effect",
			new XElement("Ai", 29), new XElement("CharacterPlanFieldsBound", true),
			new XElement("MirroredObjective", owner), book.Save()), agenda);

		var managed = Bound(plan.Objective, plan.Id);
		Assert.IsTrue(managed.MirrorsWork);
		managed.ReconcileShortPlan(null);
		Assert.AreEqual("", managed.Agenda);
		var edited = Bound("Visit family", plan.Id);
		edited.ReconcileShortPlan(null);
		Assert.AreEqual("Visit family", edited.Agenda);
		var independent = Bound(plan.Objective, "");
		independent.ReconcileShortPlan(null);
		Assert.AreEqual(plan.Objective, independent.Agenda);
		var empty = Bound("", "");
		empty.ReconcileShortPlan(plan);
		Assert.AreEqual(plan.Objective, empty.Agenda);
	}

	[TestMethod]
	public void Delivery_ReloadRetainsEvidenceAndOnlyOneUnchangedPromiseCanBeFulfilled()
	{
		var at = MoodUpdate;
		var promise = new NpcSituation("promise", 31, "promise", "Explain the record", "made", "Explained", at, at.AddHours(1));
		var link = new NpcPlanLink(promise.Id, "motivation");
		var plan = Assignment("Review");
		var book = NpcPortfolio.Empty.Write(plan, "new", "monitoring", 6, [link], [promise.Id], at)!;
		NpcEmbodiedIntentEffect Restore(NpcPortfolio saved) => Load(new XElement("Effect",
			new XElement("Ai", 29), saved.Save(), new XElement("Situations", promise.Save())));
		var intent = Restore(book);
		Assert.IsNull(intent.FulfillablePromise(intent.Portfolio.Plans.Single(), at));
		book = book.Delivered(plan.Id, at);
		intent = Restore(book);
		var delivered = intent.Portfolio.Plans.Single();
		Assert.IsTrue(delivered.Delivered);
		Assert.AreEqual(promise.Id, intent.FulfillablePromise(delivered, at)!.Id);
		Assert.IsNull(intent.FulfillablePromise(delivered, at.AddHours(1)));
		var completed = book.Manage(plan.Id, "complete", 0, at)!;
		Assert.AreEqual(plan.Objective, NpcPortfolio.Load(completed.Save(), null).Changes.Last().Result);
		Assert.ThrowsExactly<InvalidOperationException>(() => intent.SavePortfolio(completed, release: promise));
		Assert.AreEqual(promise.Id, intent.Situations(at).Single().Id);
		Assert.IsTrue(intent.Portfolio.Plans.Single().Delivered);
		var shared = Restore(book.Write(Assignment("Another"), "new", "pending", 2, [link], [promise.Id], at)!);
		Assert.IsNull(shared.FulfillablePromise(shared.Portfolio.Find(plan.Id)!, at));
		var revised = Restore(book.Notify(promise.Id, "promise", "revised", at));
		Assert.IsNull(revised.FulfillablePromise(revised.Portfolio.Find(plan.Id)!, at));
	}

	[TestMethod]
	public void Portfolio_AbsentSubjectAllowsOnlyIdenticalUnchangedLinksOnTheirOriginalObjective()
	{
		var plan = Assignment("Arrange visit");
		var link = new NpcPlanLink("s123456789abc", "motivation");
		var book = NpcPortfolio.Empty.Write(plan, "new", "active", 5, [link], [link.Source], MoodUpdate)!;
		book = NpcPortfolio.Load(book.Save(), null);
		Assert.IsNotNull(book.Write(plan, plan.Id, "monitoring", 5, [link], [], MoodUpdate));
		Assert.IsNull(book.Write(Assignment("Copy"), "new", "pending", 5, [link], [], MoodUpdate));
		Assert.IsNull(book.Write(plan, plan.Id, "active", 5, [link with { Relation = "constraint" }], [], MoodUpdate));
		book = book.Notify(link.Source, "promise", "released", MoodUpdate);
		Assert.IsNull(book.Write(plan, plan.Id, "active", 5, [link], [], MoodUpdate));
		Assert.IsNotNull(book.Write(plan, plan.Id, "active", 5, [], [], MoodUpdate));
	}

	[TestMethod]
	public void WorkingPlan_OverlongStepReturnsLengthsWithoutEchoingTheText()
	{
		var ai = (AIControlledAI)Activator.CreateInstance(typeof(AIControlledAI), nonPublic: true)!;
		var args = JsonSerializer.SerializeToElement(new
		{
			duty = "", objective = "Review", considerations = Array.Empty<string>(),
			steps = new[] { new { task = new string('x', 257), observation = new string('y', 133), state = "done", done_when = "" } }
		});
		Assert.IsFalse(NpcWorkingPlan.TryRead(args, ai, false, MoodUpdate, out _, out var error));
		StringAssert.Contains(error, "task 257/140");
		StringAssert.Contains(error, "observation 133/120");
		Assert.IsFalse(error.Contains("xxxx", StringComparison.Ordinal));
	}

	[TestMethod]
	public void Portfolio_ResumeAcceptsRepeatedPriorityWithoutChangingItOrIgnoringSuspendedDependencies()
	{
		var room = Assignment("Prepare");
		var visit = Assignment("Visit");
		var book = NpcPortfolio.Empty.Write(room, "new", "active", 8, [], [], MoodUpdate)!
			.Write(visit, "new", "pending", 6, [new(room.Id, "dependency")], [], MoodUpdate)!;
		Assert.IsNull(book.Manage(visit.Id, "resume", 9, MoodUpdate));
		book = book.Manage(visit.Id, "resume", 6, MoodUpdate)!;
		Assert.AreEqual(6, book.Active!.Priority);
		Assert.AreEqual("suspended", book.Find(room.Id)!.State);
		Assert.AreEqual("suspended", book.Active.Links.Single().Change);
		Assert.IsNull(book.Manage(visit.Id, "resume", 6, MoodUpdate));
	}

	[TestMethod]
	public void Portfolio_ReloadAndResumePreservesIdentityBriefAndCompetingObjectives()
	{
		var at = MoodUpdate;
		var first = Assignment("Prepare");
		var second = Assignment("Teach");
		var book = NpcPortfolio.Empty.Write(first, "new", "active", 4, [], [], at)!
			.Write(second, "new", "active", 8, [], [], at)!;
		Assert.AreEqual("suspended", book.Find(first.Id)!.State);
		Assert.AreEqual(second.Id, book.Active!.Id);
		book = book.Manage(first.Id, "priority", 9, at)!;
		var loaded = Load(new XElement("Effect", new XElement("Ai", 29), book.Save()));
		Assert.AreEqual(2, loaded.Portfolio.Plans.Length);
		Assert.AreEqual(second.Id, loaded.Work!.Id);
		book = loaded.Portfolio.Manage(first.Id, "resume", 0, at)!;
		Assert.AreEqual("suspended", book.Find(second.Id)!.State);
		Assert.AreEqual(9, book.Active!.Priority);
		Assert.AreEqual(first.Delegation, book.Active!.Delegation);
		Assert.AreEqual(first.Current!.DoneWhen, book.Active.Current!.DoneWhen);
		Assert.ThrowsExactly<InvalidOperationException>(() => book.Report(second with { Report = "I am late" }, at));
		book = book.Manage(first.Id, "complete", 0, at)!;
		Assert.IsNull(book.Active);
		Assert.IsNull(book.Manage(first.Id, "resume", 0, at));
		Assert.AreEqual("completed", book.Changes.Last().Event);
		Assert.IsNull(book.Manage(second.Id, "priority", 10, at));
		book = book.Manage(second.Id, "monitor", 0, at)!;
		Assert.AreEqual("monitoring", book.Find(second.Id)!.State);
		for (var n = 0; n < 3; n++) book = book.Write(Assignment($"Task {n}"), "new", "pending", 2, [], [], at)!;
		Assert.IsNull(book.Write(Assignment("Overflow"), "new", "pending", 3, [], [], at));
		Assert.AreEqual(4, book.Plans.Length);
		Assert.IsNull(book.Active);
		Assert.AreEqual(3, book.Manage(second.Id, "abandon", 0, at)!.Plans.Length);
	}

	[TestMethod]
	public void Portfolio_LinksAreScopedAcyclicAndChangesSurviveHistoryEviction()
	{
		var at = MoodUpdate;
		var first = Assignment("First");
		var second = Assignment("Second");
		var book = NpcPortfolio.Empty.Write(first, "new", "active", 4, [], [], at)!;
		Assert.IsNull(book.Write(second, "new", "pending", 1, [new("s012345678901", "constraint")], [], at));
		book = book.Write(second, "new", "pending", 1, [new(first.Id, "dependency")], [], at)!;
		Assert.IsNull(book.Write(first, first.Id, "active", 5, [new(second.Id, "dependency")], [], at));
		Assert.IsNull(book.Write(first, first.Id, "active", 5, [new(first.Id, "motivation")], [], at));
		book = book.Manage(first.Id, "complete", 0, at)!;
		for (var i = 0; i < 14; i++)
			book = book.Notify("s012345678901", "belief", "revised", at);
		book = NpcPortfolio.Load(book.Save(), null);
		Assert.AreEqual(10, book.Changes.Length);
		Assert.AreEqual("completed", book.Find(second.Id)!.Links.Single().Change);
	}

	[TestMethod]
	public void Portfolio_ReleasedPromiseAndExpiredBeliefInvalidateOnlyLinkedWork()
	{
		var at = MoodUpdate;
		var ai = (AIControlledAI)Activator.CreateInstance(typeof(AIControlledAI), nonPublic: true)!;
		typeof(AIControlledAI).GetProperty(nameof(ai.EmbodiedEnabled))!.SetValue(ai, true);
		typeof(AIControlledAI).GetProperty(nameof(ai.PlanningEnabled))!.SetValue(ai, true);
		ai.Thinking.Enabled = true;
		var promise = new NpcSituation("promise", 99, "promise", "Allow time", "made", "Called", at, at.AddMinutes(5));
		var belief = new NpcSituation("belief", 8, "weather", "Storm", "likely", "Sun", at, at.AddMinutes(10));
		var plan = Assignment("Welcome");
		var book = NpcPortfolio.Empty.Write(plan, "new", "active", 5,
			[new(promise.Id, "constraint"), new(belief.Id, "motivation")], [promise.Id, belief.Id], at)!;
		var intent = Load(new XElement("Effect", new XElement("Ai", 29), book.Save(), new XElement("NextStep", plan.Current!.Task),
			new XElement("Situations", promise.Save(), belief.Save())));
		Assert.AreEqual("routine", NpcAgentRuntime.PeriodicPlanRoute(ai, intent, "reasoning", true, true, at).Level);
		Assert.IsTrue(intent.RecordPromise(99, JsonSerializer.SerializeToElement(new { promise_action = "release" }), at));
		Assert.AreEqual("released", intent.Work!.Links[0].Change);
		Assert.AreEqual("reasoning", NpcAgentRuntime.PeriodicPlanRoute(ai, intent, "routine", true, true, at).Level);
		var routine = JsonSerializer.SerializeToElement(NpcAgentRuntime.PlanView("routine", intent, ai, at));
		Assert.IsFalse(routine.TryGetProperty("current_work", out _));
		Assert.AreEqual("", routine.GetProperty("immediate").GetString());
		Assert.IsTrue(intent.RememberSituation(belief with { Summary = "Rain" }));
		Assert.AreEqual(belief.Id, intent.Situations(at).Single().Id);
		Assert.AreEqual("revised", intent.Work.Links[1].Change);
		intent.ExpireSituations(at.AddMinutes(11));
		Assert.AreEqual("expired", intent.Work.Links[1].Change);
		Assert.IsEmpty(intent.Situations(at.AddMinutes(11)));
		Assert.AreEqual(1, intent.Portfolio.Plans.Length);
	}

	[TestMethod]
	public void Privacy_ForgetOnlyParticipantReceiptsAndPromisesRetainsSameNumberedObjectsAfterReload()
	{
		var intent = Load(new XElement("Effect", new XElement("Ai", 27)));
		var at = MoodUpdate;
		var promise = JsonSerializer.SerializeToElement(new { promise_action = "make", commitment = "Carry a message.", reconsider = "Reply arrives", minutes = 90 });
		Assert.IsTrue(intent.RecordPromise(14, promise, at));
		Assert.IsTrue(intent.RecordPromise(15, promise, at));
		intent.ObserveBarrier("open", new NpcItemBarrier(14, "Jammed", "Hinge repaired"), at);
		intent.RecordExperience(at, "give", "succeeded", "Delivery", participant: 14);
		intent.RecordExperience(at, "receive", "succeeded", "Second item", participant: 15);
		intent.RedactParticipant(14, at);
		intent = Load((XElement)typeof(NpcEmbodiedIntentEffect).GetMethod("SaveDefinition",
			BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(intent, null)!);
		Assert.AreEqual(2, intent.Situations(at).Count());
		Assert.AreEqual(15L, intent.Situations(at).Single(x => x.Kind == "promise").Subject);
		Assert.AreEqual(14L, intent.Situations(at).Single(x => x.Kind != "promise").Subject);
		Assert.AreEqual(15L, intent.RecentExperience(at, TimeSpan.FromMinutes(3)).Single().Participant);
	}

	[TestMethod]
	public void Privacy_UsesExplicitIdentityAndAttributionLinksWithoutGuessingFromTextOrDocumentNumbers()
	{
		var old = NpcAgentStore.SourceData(new System.Collections.Generic.Dictionary<long, string> { [14] = "abc" }, null);
		var linked = NpcAgentStore.SourceData(null, 14);
		Assert.IsTrue(old.StartsWith('['));
		Assert.IsFalse(NpcAgentStore.AboutPerson(null, "person14", old, 14));
		Assert.IsFalse(NpcAgentStore.AboutPerson(11, "", "broken", 14));
		Assert.IsTrue(NpcAgentStore.AboutPerson(14, "", old, 14));
		Assert.IsTrue(NpcAgentStore.AboutPerson(15, NpcSocialMemory.Key(14), old, 14));
		Assert.IsTrue(NpcAgentStore.AboutPerson(null, "", linked, 14));
		Assert.IsFalse(NpcAgentStore.AboutPerson(null, "", linked, 15));
	}

	[TestMethod]
	public void Situations_IndependentLimitsReloadExpiryAndExplicitRelease()
	{
		var intent = Load(new XElement("Effect", new XElement("Ai", 27)));
		var at = MoodUpdate;
		var promise = JsonSerializer.SerializeToElement(new { promise_action = "make", commitment = "Guard the gate.", reconsider = "Relief arrives", minutes = 90 });
		Assert.IsTrue(intent.RecordPromise(14, promise, at));
		for (var i = 1; i <= 6; i++)
			intent.ObserveBarrier("open", new NpcItemBarrier(i, "Jammed", "Hinge repaired"), at);
		Assert.AreEqual(4, intent.Situations(at).Count());
		intent = Load((XElement)typeof(NpcEmbodiedIntentEffect).GetMethod("SaveDefinition",
			BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(intent, null)!);
		Assert.AreEqual(4, intent.Situations(at.AddMinutes(8)).Count());
		Assert.AreEqual(14L, intent.Situations(at.AddMinutes(30)).Single().Subject);
		Assert.IsEmpty(intent.Situations(at.AddMinutes(90)));
		var unchanged = JsonSerializer.SerializeToElement(new { promise_action = "keep", commitment = "", minutes = 0 });
		Assert.IsTrue(intent.RecordPromise(14, unchanged, at));
		Assert.AreEqual("Guard the gate.", intent.Situations(at).First().Summary);
		var clear = JsonSerializer.SerializeToElement(new { promise_action = "release", commitment = "", minutes = 0 });
		Assert.IsFalse(intent.RecordPromise(15, clear, at));
		Assert.IsFalse(intent.RecordPromise(14, promise, at));
		Assert.AreEqual(4, intent.Situations(at).Count());
		Assert.IsTrue(intent.RecordPromise(14, clear, at));
		Assert.AreEqual(3, intent.Situations(at).Count());
	}

	[TestMethod]
	public void Situations_RevisionIsLocalAndInvalidEditsPreservePriorBeliefs()
	{
		var intent = Load(new XElement("Effect", new XElement("Ai", 31)));
		JsonElement Edit(string summary, int minutes, string confidence = "likely") =>
			JsonSerializer.SerializeToElement(new { topic = "water", summary, confidence, reconsider = "Rain", minutes });
		Assert.IsTrue(intent.EditBelief(1, Edit("Dry", 45), MoodUpdate));
		Assert.IsTrue(intent.EditBelief(2, Edit("Wet", 30), MoodUpdate));
		var before = intent.ExperienceRevision;
		Assert.IsFalse(intent.EditBelief(1, Edit("Guess", 121), MoodUpdate));
		Assert.IsFalse(intent.EditBelief(1, Edit("Guess", 1, "observed"), MoodUpdate));
		Assert.IsFalse(intent.EditBelief(1, Edit(new string('a', 141), 3), MoodUpdate));
		Assert.AreEqual(before, intent.ExperienceRevision);
		Assert.IsTrue(intent.EditBelief(1, Edit("Trickle", 20), MoodUpdate));
		Assert.AreEqual("Trickle", intent.Situations(MoodUpdate).Single(x => x.Subject == 1).Summary);
		Assert.IsTrue(intent.EditBelief(1, Edit("", 0), MoodUpdate));
		Assert.AreEqual("Wet", intent.Situations(MoodUpdate).Single().Summary);
	}

	[TestMethod]
	public void Experience_PreservesOrderedReceiptsButExpiresAndInvalidatesPendingDecisions()
	{
		var intent = Load(new XElement("Effect", new XElement("Ai", 29)));
		var ai = (AIControlledAI)Activator.CreateInstance(typeof(AIControlledAI), nonPublic: true)!;
		typeof(AIControlledAI).GetProperty(nameof(ai.EmbodiedEnabled))!.SetValue(ai, true);
		typeof(AIControlledAI).GetProperty(nameof(ai.PlanningEnabled))!.SetValue(ai, true);
		typeof(AIControlledAI).GetProperty(nameof(ai.SessionTimeout))!.SetValue(ai, TimeSpan.FromMinutes(3));
		ai.Thinking.Enabled = true;
		for (var i = 0; i < 6; i++) intent.RecordExperience(MoodUpdate, "open", "refused", "Locked");
		intent.RecordExperience(MoodUpdate, "speak", "spoken_only", "You spoke.");
		intent.RecordExperience(MoodUpdate, "give", "succeeded", "You handed the bag to a visitor.");
		var before = NpcAgentRuntime.PlanSnapshot.Capture(intent, ai, MoodUpdate);
		intent.RecordExperience(MoodUpdate, "receive", "succeeded", "You received the bag.");
		Assert.AreNotEqual(before, NpcAgentRuntime.PlanSnapshot.Capture(intent, ai, MoodUpdate));
		intent = Load((XElement)typeof(NpcEmbodiedIntentEffect).GetMethod("SaveDefinition",
			BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(intent, null)!);
		JsonElement Recent(string level) => JsonSerializer.SerializeToElement(NpcAgentRuntime.PlanView(level, intent, ai, MoodUpdate))
			.GetProperty("recent_events_oldest_first");
		Assert.AreEqual(6, Recent("reasoning").GetArrayLength());
		Assert.AreEqual(4, Recent("routine").GetArrayLength());
		Assert.AreEqual("spoken_only", Recent("routine")[1].GetProperty("status").GetString());
		Assert.AreEqual("give", Recent("appraisal")[0].GetProperty("tool").GetString());
		Assert.AreEqual("receive", Recent("appraisal")[1].GetProperty("tool").GetString());
		Assert.IsEmpty(intent.RecentExperience(MoodUpdate.AddMinutes(4), ai.SessionTimeout));
		Assert.IsFalse(JsonSerializer.SerializeToElement(NpcAgentRuntime.PlanView("routine", intent))
			.TryGetProperty("recent_events_oldest_first", out _));
	}

	[TestMethod]
	public void IdlePeriodicWake_RespectsConfiguredTierUntilThereIsAnActualRequestForReview()
	{
		var ai = (AIControlledAI)Activator.CreateInstance(typeof(AIControlledAI), nonPublic: true)!;
		typeof(AIControlledAI).GetProperty(nameof(ai.EmbodiedEnabled))!.SetValue(ai, true);
		ai.Thinking.Enabled = true;
		var intent = Load(new XElement("Effect", new XElement("Ai", 29)));
		foreach (var configured in new[] { "off", "appraisal", "routine", "reasoning" })
		{
			Assert.AreEqual((configured, ""), NpcAgentRuntime.PeriodicPlanRoute(ai, intent, configured, true, true, MoodUpdate));
		}
	}

	[TestMethod]
	[DataRow("bridge", "Keep the bridge approaches safe.", "Inspect the east bank", "The path is flooded.")]
	[DataRow("archive", "Keep the lending collection in order.", "Check the returns shelf", "The library is locked.")]
	public void WorkingPlan_DelegationAcrossInterruptionReloadAndReview(string key, string description, string task, string blocker)
	{
		var ai = (AIControlledAI)Activator.CreateInstance(typeof(AIControlledAI), nonPublic: true)!;
		typeof(AIControlledAI).GetProperty(nameof(ai.EmbodiedEnabled))!.SetValue(ai, true);
		ai.Thinking.Enabled = true;
		var revision = Guid.NewGuid();
		void Configure(Guid id) => typeof(AIControlledAI).GetMethod("LoadPlanning", BindingFlags.NonPublic | BindingFlags.Instance)!
			.Invoke(ai, [new XElement("Planning", new XAttribute("enabled", true),
				new XElement("Duty", new XAttribute("key", key), new XAttribute("priority", 5), new XAttribute("revision", id), description),
				new XElement("Duty", new XAttribute("key", "other"), new XAttribute("priority", 9),
					new XAttribute("revision", Guid.NewGuid()), "Receive visitors."))]);
		Configure(revision);
		JsonElement Request(string duty, int minutes, string secondState = "pending", string condition = "I see the result.") =>
			JsonSerializer.SerializeToElement(new { operation = "replace", duty, objective = "Complete my rounds",
				considerations = new[] { "Check before drawing conclusions" },
				steps = new[] { new { task, state = "current", observation = "", done_when = condition },
					new { task = "Report to the steward", state = secondState, observation = "", done_when = "" } },
				delegation = "Look for changes.", return_when = "Blocked or finished", review_minutes = minutes });
		Assert.IsFalse(NpcWorkingPlan.TryRead(Request("unknown", 1), ai, true, MoodUpdate, out _));
		Assert.IsFalse(NpcWorkingPlan.TryRead(Request(key, 1), ai, false, MoodUpdate, out _));
		Assert.IsFalse(NpcWorkingPlan.TryRead(Request(key, 1441), ai, true, MoodUpdate, out _));
		Assert.IsFalse(NpcWorkingPlan.TryRead(Request(key, 5, "current"), ai, true, MoodUpdate, out _));
		Assert.IsFalse(NpcWorkingPlan.TryRead(Request(key, 5, condition: ""), ai, true, MoodUpdate, out _));
		Assert.IsFalse(NpcWorkingPlan.TryRead(Request(key, 5, condition: new string('a', 141)), ai, true, MoodUpdate, out _));
		Assert.IsTrue(NpcWorkingPlan.TryRead(Request(key, 5), ai, true, MoodUpdate, out var work));
		var legacy = work!.Save();
		legacy.Descendants("DoneWhen").Remove();
		Assert.AreEqual("", NpcWorkingPlan.Load(legacy)!.Current!.DoneWhen);
		var intent = Load(new XElement("Effect", new XElement("Ai", 29), work!.Save(),
			new XElement("NextStep", "Answer a visitor"), new XElement("LastOutcome", "Spoke")));
		var saved = (XElement)typeof(NpcEmbodiedIntentEffect).GetMethod("SaveDefinition", BindingFlags.NonPublic | BindingFlags.Instance)!
			.Invoke(intent, null)!;
		intent = Load(saved);
		JsonElement View(string level) => JsonSerializer.SerializeToElement(NpcAgentRuntime.PlanView(level, intent, ai, MoodUpdate));
		string Route(string level, int minutes = 0, bool reasoning = true) =>
			NpcAgentRuntime.PeriodicPlanRoute(ai, intent, level, true, reasoning, MoodUpdate.AddMinutes(minutes)).Level;
		Assert.AreEqual("appraisal", Route("appraisal"));
		Assert.AreEqual("routine", Route("reasoning"));
		Assert.AreEqual("reasoning", Route("routine", 5));
		Assert.AreEqual("off", Route("off", 6));
		Assert.AreEqual("routine", Route("routine", 6, false));
		Assert.AreNotEqual(NpcAgentRuntime.PlanSnapshot.Capture(intent, ai, MoodUpdate),
			NpcAgentRuntime.PlanSnapshot.Capture(intent, ai, MoodUpdate.AddMinutes(5)));
		var appraisal = View("appraisal");
		Assert.AreEqual(description, appraisal.GetProperty("responsibility").GetString());
		Assert.AreEqual("Answer a visitor", appraisal.GetProperty("immediate").GetString());
		Assert.IsFalse(appraisal.TryGetProperty("current_work", out _));
		var routine = View("routine");
		Assert.AreEqual(task, routine.GetProperty("current_work").GetProperty("task").GetString());
		Assert.AreEqual("I see the result.", routine.GetProperty("current_work").GetProperty("done_when").GetString());
		var retained = Load(new XElement("Effect", new XElement("Ai", 29),
			(work with { Delegation = "", ReturnWhen = "" }).Save()));
		var background = JsonSerializer.SerializeToElement(NpcAgentRuntime.PlanView("routine", retained, ai, MoodUpdate));
		Assert.IsFalse(background.TryGetProperty("current_work", out _));
		Assert.AreEqual(task, background.GetProperty("background_work").GetProperty("task").GetString());
		Assert.IsFalse(routine.TryGetProperty("working_plan", out _));
		Assert.IsFalse(routine.TryGetProperty("responsibilities", out _));
		var reasoning = View("reasoning");
		Assert.AreEqual(2, reasoning.GetProperty("responsibilities").GetArrayLength());
		Assert.AreEqual(2, reasoning.GetProperty("working_plan").GetProperty("steps").GetArrayLength());
		Assert.ThrowsExactly<InvalidOperationException>(() => intent.Portfolio.Report(intent.Work! with
			{ Report = blocker, Objective = "Rewrite my assignment" }, MoodUpdate));
		Assert.ThrowsExactly<InvalidOperationException>(() => intent.SavePortfolio(NpcPortfolio.Empty)); // Unregistered body rolls back.
		Assert.AreEqual(task, intent.Work!.Current!.Task);
		Assert.AreEqual("Answer a visitor", intent.NextStep);
		Assert.IsFalse(NpcWorkingPlan.TryRead(JsonSerializer.SerializeToElement(new { operation = "clear", duty = key,
			objective = "", considerations = Array.Empty<string>(), steps = Array.Empty<string>(), delegation = "",
			return_when = "", review_minutes = 0 }), ai, true, MoodUpdate, out _));
		Assert.IsTrue(NpcWorkingPlan.TryRead(JsonSerializer.SerializeToElement(new { operation = "clear", duty = "",
			objective = "", considerations = Array.Empty<string>(), steps = Array.Empty<string>(), delegation = "",
			return_when = "", review_minutes = 0 }), ai, true, MoodUpdate, out var cleared));
		Assert.IsNull(cleared);
		var beforeEdit = NpcAgentRuntime.PlanSnapshot.Capture(intent, ai, MoodUpdate);
		Configure(Guid.NewGuid());
		Assert.AreNotEqual(beforeEdit, NpcAgentRuntime.PlanSnapshot.Capture(intent, ai, MoodUpdate));
		Assert.AreEqual("reasoning", Route("routine"));
		Assert.IsFalse(View("routine").TryGetProperty("current_work", out _));
		Configure(revision);
		intent = Load(new XElement("Effect", new XElement("Ai", 29), (work with { Report = blocker }).Save()));
		Assert.AreEqual("reasoning", Route("appraisal"));
		Assert.AreEqual(blocker, View("reasoning").GetProperty("working_plan").GetProperty("report").GetString());
		Assert.IsFalse(intent.Work!.Delegated);
		Assert.AreEqual("current", intent.Work.Current!.State);
	}

	[TestMethod]
	public void NativeActivity_ReloadDoesNotReplayOrInferSuccessAndOldCallbacksCannotFinishANewSearch()
	{
		var body = new Mock<ICharacter>();
		var intent = new NpcEmbodiedIntentEffect(body.Object, 29);
		SimpleCharacterAction Search() => new(body.Object, _ => Assert.Fail("Unexpected action"), "search", "general", "searching");
		var first = Search();
		var next = Search();
		intent.BeginActivity("forage", MoodUpdate, first);
		var copy = Load(new XElement("Effect", new XElement("Ai", 29), intent.Activity!.Save()));
		Assert.AreEqual("unconfirmed", copy.Activity!.State);
		Assert.IsNull(copy.StoppableActivity);
		intent.BeginActivity("forage", MoodUpdate.AddMinutes(1), next);
		intent.EndActivity(first, "Found food.");
		Assert.AreEqual("running", intent.Activity!.State);
		intent.ReconcileActivity();
		Assert.AreEqual("interrupted", intent.Activity.State);
		intent.EndActivity(next, "Found food.");
		Assert.AreEqual("interrupted", intent.Activity.State);
		var final = Search();
		intent.BeginActivity("forage", MoodUpdate.AddMinutes(3), final);
		intent.EndActivity(final, "Nothing found.");
		Assert.AreEqual("completed", intent.Activity.State);
		Assert.AreEqual("Nothing found.", NpcActivity.Load(intent.Activity.Save())!.Outcome);
	}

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
	public void Exploration_EmptyLookFollowsTheVisitedPlaceButExpiresAndYieldsToANewSighting()
	{
		var memory = new NpcResourceRecollections();
		var recent = MoodUpdate.AddMinutes(3);
		var way = new NpcResourceRecollections.SeenExit(20, 2, "east");
		Assert.IsFalse(memory.RecordLook(2, false, null, MoodUpdate));
		memory.Survey(2, "Pond", []);
		Assert.IsTrue(memory.RecordLook(2, false, null, MoodUpdate));
		memory.Survey(2, "Pond", [new(20, 1, "west")]);
		Assert.IsTrue(memory.RecordLook(2, null, false, recent));
		var loaded = new NpcResourceRecollections();
		loaded.Load(memory.Save());
		Assert.IsNull(loaded.LastLook(1, "food", recent));
		Assert.IsNull(loaded.LastLook(2, "food", MoodUpdate.AddSeconds(-1)));
		Assert.IsNull(loaded.LastLook(2, "food", MoodUpdate.AddMinutes(31)));
		Assert.IsFalse(loaded.PassageContext(1, way, recent).Contains("food"));
		loaded.Cross(2, 1, "west", 20);
		StringAssert.Contains(loaded.PassageContext(1, way, recent), "no ready food there 3 minutes ago");
		StringAssert.Contains(loaded.LastLook(2, "water", recent)!, "just now");
		loaded.Observe(2, "Pond", "food", "an apple", false, 2, recent);
		Assert.IsNull(loaded.LastLook(2, "food", recent));
		Assert.IsNotNull(loaded.LastLook(2, "water", recent));
		loaded.RecordLook(2, null, true, recent);
		Assert.IsNull(loaded.LastLook(2, "water", recent));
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
		effect.BeginActivity("move", MoodUpdate);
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
		Assert.AreEqual(crossed ? "completed" : "interrupted", effect.Activity!.State);
		Assert.AreEqual(effect.LastOutcome, effect.Activity.Outcome);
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
	[DataRow(false)]
	[DataRow(true)]
	public void ReloadEndsTravelWithoutOverwritingTheReceiptForAnotherAction(bool accepted)
	{
		var data = new XElement("Effect", new XElement("Ai", 29),
			new XElement("LastOutcome", NpcEmbodiedIntentEffect.MovementStarted),
			new XElement("PlanOutcome", NpcEmbodiedIntentEffect.TravelOffered));
		if (accepted)
		{
			// Record a fresh invitation after load, as the running game would.
			var intent = Load(new XElement("Effect", new XElement("Ai", 29)));
			typeof(NpcEmbodiedIntentEffect).GetProperty(nameof(intent.LastOutcome))!
				.SetValue(intent, NpcEmbodiedIntentEffect.MovementStarted);
			typeof(NpcEmbodiedIntentEffect).GetProperty(nameof(intent.PlanOutcome))!
				.SetValue(intent, NpcEmbodiedIntentEffect.TravelOffered);
			intent.ResolveTravelOffer(true);
			Assert.Contains("agreed", intent.PlanOutcome);
			Assert.AreEqual(NpcEmbodiedIntentEffect.MovementStarted, intent.LastOutcome);
			data = (XElement)typeof(NpcEmbodiedIntentEffect)
				.GetMethod("SaveDefinition", BindingFlags.Instance | BindingFlags.NonPublic)!
				.Invoke(intent, null)!;
		}
		var reloaded = Load(data);
		Assert.Contains("fresh agreement", reloaded.PlanOutcome);
		Assert.Contains("before reload", reloaded.LastOutcome);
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
		var snapshot = NpcAgentRuntime.PlanSnapshot.Capture(first);
		((ICharacter)first.Owner).ShortTermPlan = "Search beyond the ridge";
		Assert.AreNotEqual(snapshot, NpcAgentRuntime.PlanSnapshot.Capture(first));
		var saved = (XElement)typeof(NpcEmbodiedIntentEffect)
			.GetMethod("SaveDefinition", BindingFlags.Instance | BindingFlags.NonPublic)!
			.Invoke(first, null)!;
		var reloaded = LoadSecondary(saved, shortPlan: null, longPlan: null);
		reloaded.BindCharacterPlans(true);
		Assert.AreEqual("Search beyond the ridge", reloaded.Agenda);
		Assert.AreEqual(longPlan, reloaded.MediumGoal);
	}

	[TestMethod]
	public void DeferredResults_CannotEraseAnUnconfirmedActionOrReviveAQueuedMove()
	{
		NpcEmbodiedIntentEffect Restore(string receipt) => Load(new XElement("Effect",
			new XElement("Ai", 29), new XElement("LastOutcome", receipt)));
		const string pending = "Unconfirmed put. Inspect the current world before acting again.";
		var intent = Restore(pending);
		var version = intent.Version;
		intent.DeferredOutcome("You did not get away.");
		Assert.AreEqual(pending, intent.LastOutcome);
		Assert.AreEqual(version, intent.Version);
		var reloaded = Restore(NpcEmbodiedIntentEffect.WithdrawalQueued);
		StringAssert.Contains(reloaded.LastOutcome, "before reload");
		Assert.IsNull(reloaded.Activity);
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
		gameworld.Setup(x => x.GetStaticInt("MaximumShortTermPlanLength")).Returns(240);
		owner.SetupProperty(x => x.ShortTermPlan, shortPlan!);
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
