#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.NPC.AI;
using MudSharp.Effects.Concrete;
using MudSharp.Character;
using Moq;
using MudSharp.RPG.AIStorytellers;

namespace MudSharp_Unit_Tests;

[TestClass]
public class NpcEmbodiedProtocolTests
{
	private static readonly DateTime HeardAt = DateTime.UnixEpoch.AddMinutes(1);

	private static NpcAgentMemoryNote ExchangeNote(string text, long person = 54321) =>
		new(88, NpcAgentMemoryStore.Character, person, NpcExchangeMemory.Title, text, "[]",
			DateTime.UnixEpoch, NpcExchangeMemory.Key);

	private static NpcExchangeMemory FirstApproach() =>
		new(54321, [], null, "");

	private static NpcAgentMemoryNote PendingApproach()
	{
		var data = FirstApproach().Update(JsonSerializer.SerializeToElement(new { approach = "Offer to carry their parcel" }),
			"Can I carry that for you?", 240)?.Data;
		Assert.IsNotNull(data);
		return ExchangeNote(data);
	}

	[TestMethod]
	public void Exchanges_RevokedSourceHidesAnOldSlotWithoutBlockingFreshExperiences()
	{
		var old = PendingApproach() with { SourceMetadata = """[{"DocumentId":42,"Fingerprint":"before"}]""" };
		var row = new MudSharp.Models.NpcAgentMemory
		{
			Id = old.Id, Title = old.Title, SubjectId = old.SubjectId, NoteKey = old.NoteKey, StoreKind = (int)old.Store,
			UpdatedOn = old.UpdatedOn, Text = old.Text, SourceMetadata = old.SourceMetadata
		};
		var available = new Dictionary<long, string> { [42] = "before" };
		var changed = new Dictionary<long, string> { [42] = "after" };
		Assert.IsTrue(NpcAgentStore.MayWriteScopedMemory(row, old, available));
		Assert.IsFalse(NpcAgentStore.MayWriteScopedMemory(row, null, available));
		Assert.IsFalse(NpcAgentStore.MayWriteScopedMemory(row, old, changed));
		Assert.IsTrue(NpcAgentStore.MayWriteScopedMemory(row, null, changed));
		Assert.IsTrue(NpcAgentStore.MayWriteScopedMemory(row, null, new Dictionary<long, string>()));
		Assert.IsFalse(NpcAgentStore.MayWriteScopedMemory(null, old, available));
		row.SourceMetadata = "[]";
		Assert.IsFalse(NpcAgentStore.MayWriteScopedMemory(row, null, changed));
		Assert.IsFalse(NpcAgentStore.MayWriteScopedMemory(row, old, available));
	}

	[TestMethod]
	public void Exchanges_OnlyAFreshSavedReadingCanAdvanceTheObservedPlan()
	{
		using var database = new InMemoryDatabaseTestScope();
		var limits = new NpcAgentMemoryLimits(4, 2, 240, 4, 1600);
		var initial = PendingApproach();
		var docs = new Dictionary<long, string> { [42] = "first" };
		bool Store(string text, DateTime time, NpcAgentMemoryNote? expected) =>
			NpcAgentStore.WriteMemory(5, 10, NpcAgentMemoryStore.Character, 54321,
				NpcExchangeMemory.Key, NpcExchangeMemory.Title, text, docs, limits, time, expected);
		NpcAgentMemoryNote[] Read() =>
			NpcAgentStore.ReadMemory(5, 10, NpcAgentMemoryStore.Character, 54321, docs).ToArray();

		Assert.IsTrue(Store(initial.Text, DateTime.UnixEpoch, null));
		var memory = new NpcExchangeMemory(54321, Read(), HeardAt, "They say, \"No thanks.\"", canAdvance: true);
		var step = memory.Update(JsonSerializer.SerializeToElement(new
		{
			assessment = "closed:a1", reply_source = "s1", insight = "They have their own arrangements.",
			step_effect = "replace", next_step = "Look for other work"
		}), null, 240)!;
		var plan = new NpcAgentRuntime.PlanSnapshot(2, "Find work", "Pay my rent", null, false, null);
		var saved = memory.Commit(step, 5, 10, docs, limits, HeardAt.AddSeconds(1));
		Assert.IsTrue(saved);
		Assert.AreEqual(step.Data, Read().Single().Text);
		Assert.IsTrue(step.Advances(saved, plan, plan));
		Assert.IsFalse(step.Advances(saved, plan, plan with { Revision = 3 }));
		Assert.IsFalse(step.Advances(saved, plan, plan with { ShortTerm = "Visit family" }));
		var replay = Store(initial.Text, HeardAt.AddSeconds(2), memory.Previous);
		Assert.IsFalse(replay);
		Assert.IsFalse(step.Advances(replay, plan, plan));
		Assert.IsEmpty(NpcAgentStore.DreamNotes(5, 10, true, false, docs));
		docs[42] = "changed";
		Assert.IsEmpty(Read());
		Assert.IsTrue(Store(initial.Text, HeardAt.AddSeconds(3), null));
		Assert.AreEqual(initial.Text, Read().Single().Text);
		Assert.IsEmpty(NpcAgentStore.ReadMemory(5, 11, NpcAgentMemoryStore.Character, 54321, docs));
		Assert.IsEmpty(NpcAgentStore.ReadMemory(5, 10, NpcAgentMemoryStore.Character, 54322, docs));
	}

	[TestMethod]
	public void Exchanges_FollowUpCanMoveTheStepWithoutRewritingHistoryOrRefreshingAnOldNote()
	{
		using var database = new InMemoryDatabaseTestScope();
		var limits = new NpcAgentMemoryLimits(4, 2, 240, 4, 1600);
		var docs = new Dictionary<long, string> { [42] = "original" };
		const string text = "resisted\tLend a lamp\tThey cannot carry a lamp.";
		Assert.IsTrue(NpcAgentStore.WriteMemory(5, 10, NpcAgentMemoryStore.Character, 54321,
			NpcExchangeMemory.Key, NpcExchangeMemory.Title, text, docs, limits, DateTime.UnixEpoch));
		NpcAgentMemoryNote Read() =>
			NpcAgentStore.ReadMemory(5, 10, NpcAgentMemoryStore.Character, 54321, docs).Single();
		var note = Read();
		const string words = "They ask, \"Would you lead me back now?\"";
		var memory = new NpcExchangeMemory(54321, [note], HeardAt, words, canAdvance: true);
		static JsonElement FollowUp(string source, string effect = "replace") =>
			JsonSerializer.SerializeToElement(new
			{
				assessment = "none", reply_source = source, insight = "", step_effect = effect,
				next_step = "Lead them back to the booth", approach = ""
			});
		var step = memory.Update(FollowUp("s1"), "Come on.", 240);
		Assert.IsNotNull(step);
		Assert.IsNull(step.Data);
		Assert.AreEqual("Lead them back to the booth", step.NextStep);
		Assert.IsTrue(memory.Commit(step, 5, 10, docs, limits, HeardAt));
		Assert.AreEqual(note, Read());
		Assert.IsNull(memory.Update(FollowUp("s1", "keep"), null, 240));
		Assert.IsNull(memory.Update(FollowUp("s2"), null, 240));
		Assert.IsNull(new NpcExchangeMemory(54321, [note], null, words, canAdvance: true)
			.Update(FollowUp("s1"), null, 240));
		Assert.IsNull(new NpcExchangeMemory(54321, [note], HeardAt, words)
			.Update(FollowUp("s1"), null, 240));
		docs[42] = "revoked";
		Assert.IsFalse(memory.Commit(step, 5, 10, docs, limits, HeardAt));
		docs[42] = "original";
		Assert.IsTrue(NpcAgentStore.WriteMemory(5, 10, NpcAgentMemoryStore.Character, 54321,
			NpcExchangeMemory.Key, NpcExchangeMemory.Title, "unanswered\tNew offer", docs, limits, HeardAt, note));
		Assert.IsFalse(memory.Commit(step, 5, 10, docs, limits, HeardAt));
		Assert.AreEqual("unanswered\tNew offer", Read().Text);
	}

	[TestMethod]
	public void Exchanges_CompactBeforeDroppingAnEarlierReason()
	{
		var answer = new NpcExchangeMemory(54321, [PendingApproach()], HeardAt,
			"They say, \"My family would lose everything if I agreed to that.\"");
		var assessment = JsonSerializer.SerializeToElement(new
			{ assessment = "closed:a1", reply_source = "s1", insight = "Their family would suffer.", approach = "Suggest an alternative" });
		var previous = answer.Update(assessment, "Could you be a witness just for me?", 512)!.Data!;
		var second = new NpcExchangeMemory(54321, [ExchangeNote(previous)], HeardAt, "They say, \"No, I promised.\"");
		var args = JsonSerializer.SerializeToElement(new
			{ assessment = "closed:a1", reply_source = "s1", insight = "They gave their word.", approach = "Change the subject" });
		var text = second.Update(args, "I should be getting back to the farm.", 200)?.Data;
		Assert.IsNotNull(text);
		Assert.IsTrue(NpcAgentStore.Utf8Bytes(NpcExchangeMemory.Title, text) <= 200);
		var read = new NpcExchangeMemory(54321, [ExchangeNote(text)], null, "");
		Assert.AreEqual(3, read.Entries.Count);
		Assert.AreEqual("Their family would suffer.", read.Entries[2].Insight);
		Assert.AreEqual("They gave their word.", read.Entries[1].Insight);
		Assert.IsTrue(read.Entries.Any(e => e.Excerpt.Length == 0));
	}

	[TestMethod]
	public void Exchanges_RequiresActualSpeechThenAllowsAssessmentWhileWaitingAndReopeningAfterReload()
	{
		var attempt = JsonSerializer.SerializeToElement(new { approach = "Offer to carry their parcel" });
		Assert.IsNull(FirstApproach().Update(attempt, null, 240));
		var note = PendingApproach();
		var reply = new NpcExchangeMemory(54321, [note], HeardAt,
			"A visitor replies, \"I'm tired. I promised to keep it in my own hands.\"");
		Assert.AreEqual("unanswered", reply.Entries.Single().Reaction);
		Assert.AreEqual("Can I carry that for you?", reply.Entries.Single().Excerpt);
		var review = JsonSerializer.SerializeToElement(new
			{ assessment = "closed:a1", reply_source = "s2", insight = "Keeping a promise matters more than rest." });
		var data = reply.Update(review, null, 240)?.Data;
		Assert.IsNotNull(data);
		var afterReload = new NpcExchangeMemory(54321, [ExchangeNote(data)], null, "");
		var entry = afterReload.Entries.Single();
		Assert.AreEqual("closed", entry.Reaction);
		Assert.AreEqual("Offer to carry their parcel", entry.Approach);
		Assert.AreEqual("I promised to keep it in my own hands.", entry.Excerpt);
		Assert.AreEqual("", entry.EarlierExcerpt, "The NPC's own offer must never become a reply.");
		Assert.IsNull(afterReload.Update(review, null, 240), "No speech to assess on a scheduled wake.");
		var later = new NpcExchangeMemory(54321, [ExchangeNote(data)], HeardAt, "They say, \"You can take it now.\"");
		var change = later.Update(JsonSerializer.SerializeToElement(new
			{ assessment = "reopened:a1", reply_source = "s1", insight = "They are willing now." }), null, 240)?.Data;
		Assert.IsNotNull(change);
		var revised = NpcExchangeMemory.Entry.Decode(change)!;
		Assert.AreEqual("reopened", revised.Reaction);
		Assert.AreEqual("Keeping a promise matters more than rest.", revised.EarlierInsight);
		Assert.AreEqual(entry.Excerpt, revised.EarlierExcerpt);
		var projected = new NpcExchangeMemory(54321, [ExchangeNote(change)], null, "");
		Assert.DoesNotContain(entry.Excerpt, JsonSerializer.Serialize(projected.Describe("reasoning", "visitor")));
		Assert.Contains(revised.EarlierInsight, JsonSerializer.Serialize(projected.Describe("reasoning", "visitor")));
		Assert.DoesNotContain(revised.EarlierInsight, JsonSerializer.Serialize(projected.Describe("routine", "visitor")));
	}

	[TestMethod]
	public void Exchanges_CompactPriorImpressionOnlyWhenItFitsAlongsideTheCurrentReading()
	{
		var previous = new NpcExchangeMemory.Entry("Public appeal", "closed", "Protects their family.", "Leave me alone.");
		var reply = new NpcExchangeMemory(54321, [ExchangeNote(previous.Encode(true))], HeardAt,
			"They say, \"My brother has a new job so I could speak if you stand beside me.\"");
		var args = JsonSerializer.SerializeToElement(new
			{ assessment = "reopened:a1", reply_source = "s1", insight = "They want my company." });
		var full = NpcExchangeMemory.Entry.Decode(reply.Update(args, null, 512)!.Data!)!;
		Assert.AreEqual("Protects their family.", full.EarlierInsight);
		Assert.AreEqual(previous.Excerpt, full.EarlierExcerpt);
		var five = full with { EarlierExcerpt = "" };
		var beforeQuotes = NpcAgentStore.Utf8Bytes(NpcExchangeMemory.Title, five.Encode(true, true));
		Assert.AreEqual(five, NpcExchangeMemory.Entry.Decode(reply.Update(args, null, beforeQuotes)!.Data!));
		var limited = NpcAgentStore.Utf8Bytes(NpcExchangeMemory.Title, full.Encode(false, true));
		var compact = NpcExchangeMemory.Entry.Decode(reply.Update(args, null, limited)!.Data!)!;
		Assert.AreEqual("", compact.Excerpt);
		Assert.AreEqual("", compact.EarlierExcerpt);
		Assert.AreEqual(full.EarlierInsight, compact.EarlierInsight);
		var minimal = NpcExchangeMemory.Entry.Decode(reply.Update(args, null, limited - 1)!.Data!)!;
		Assert.AreEqual("", minimal.EarlierInsight);
		Assert.AreEqual(full.Insight, minimal.Insight);
		Assert.IsNull(NpcExchangeMemory.Entry.Decode("unanswered\tx\t\t\timpossible"));
		Assert.IsNull(NpcExchangeMemory.Entry.Decode("unanswered\tx\t\tmy words\t\timpossible"));
		Assert.IsNull(NpcExchangeMemory.Entry.Decode("closed\tx\tlearned\t\tthen\t" + new string('a', 65)));
		Assert.IsNull(NpcExchangeMemory.Entry.Decode("closed\tx\tlearned\t\t" + new string('a', 101)));
	}

	[TestMethod]
	public void Exchanges_ReasoningDistinguishesPastAndPresentWithoutReplacingAnEarlierReplyOnRestatement()
	{
		var previous = new NpcExchangeMemory.Entry("Invite to the fair", "accepted", "", "I'll come on Friday.");
		var reply = new NpcExchangeMemory(54321, [ExchangeNote(previous.Encode(true))], HeardAt,
			"They say, \"Sorry, I must work.\"");
		var args = JsonSerializer.SerializeToElement(new
			{ assessment = "closed:a1", reply_source = "s1", insight = "Work comes first." });
		var change = reply.Update(args, null, 240)!.Data!;
		var repeat = new NpcExchangeMemory(54321, [ExchangeNote(change)], HeardAt,
			"They say, \"I'm still on duty.\"");
		var clarified = repeat.Update(args, null, 240)!.Data!;
		var fresh = new NpcExchangeMemory(54321, [ExchangeNote(clarified)], HeardAt,
			"They ask, \"What had I said before?\"");
		var view = JsonSerializer.SerializeToElement(fresh.Describe("reasoning", "visitor"));
		var item = view.GetProperty("newest_first")[0];
		Assert.AreEqual("a1", item.GetProperty("id").GetString());
		var earlier = item.GetProperty("earlier");
		Assert.AreEqual(previous.Excerpt, earlier.GetProperty("words_you_heard").GetString());
		Assert.AreEqual("", earlier.GetProperty("learned").GetString());
		var latest = item.GetProperty("latest");
		Assert.AreEqual("closed", latest.GetProperty("your_reading").GetString());
		Assert.AreEqual("I'm still on duty.", latest.GetProperty("excerpt").GetString());
		Assert.AreEqual("Work comes first.", latest.GetProperty("learned").GetString());
		Assert.DoesNotContain("Friday", JsonSerializer.Serialize(fresh.Describe("routine", "visitor")));
		Assert.DoesNotContain("Friday", JsonSerializer.Serialize(fresh.Describe("appraisal", "visitor")));
	}

	[TestMethod]
	public void Exchanges_RefiningAnObjectionOrAnAcceptanceKeepsTheOtherSideOfAReversal()
	{
		var invitation = new NpcExchangeMemory.Entry("Offer a seat", "accepted", "Wants to come.", "Save me a seat.");
		var change = invitation.Reassess("resisted", "Work may interfere.", "I may be working.");
		var firm = change.Reassess("closed", "No leave.", "Count me out.");
		Assert.AreEqual("closed", firm.Reaction);
		Assert.AreEqual("Count me out.", firm.Excerpt);
		Assert.AreEqual(invitation.Excerpt, firm.EarlierExcerpt);
		Assert.AreEqual(invitation.Insight, firm.EarlierInsight);
		var reload = NpcExchangeMemory.Entry.Decode(firm.Encode(true, true))!;
		var maybe = reload.Reassess("reopened", "Has a replacement.", "Perhaps I can swap.");
		var again = maybe.Reassess("accepted", "Has the day off.", "Yes, please!");
		Assert.AreEqual("accepted", again.Reaction);
		Assert.AreEqual("Yes, please!", again.Excerpt);
		Assert.AreEqual(firm.Excerpt, again.EarlierExcerpt);
		Assert.AreEqual(firm.Insight, again.EarlierInsight);
	}

	[TestMethod]
	public void Exchanges_RejectsUnheardStaleAndMalformedEvidenceAndKeepsScopesSeparate()
	{
		var note = PendingApproach();
		const string speech = "They say, \"Perhaps later.\"";
		foreach (var memory in new[]
		         {
			         new NpcExchangeMemory(54322, [note], HeardAt, speech),
			         new NpcExchangeMemory(54321, [note with { Store = NpcAgentMemoryStore.General }], HeardAt, speech),
			         new NpcExchangeMemory(54321, [note with { Text = "invalid" }], HeardAt, speech),
			         new NpcExchangeMemory(54321, [note with { UpdatedOn = HeardAt.AddSeconds(1) }], HeardAt, speech),
			         new NpcExchangeMemory(54321, [note], HeardAt, "An onlooker shrugs.")
		         })
			Assert.IsNull(memory.Sources);
		var recognised = new NpcExchangeMemory(54321, [note], HeardAt, speech);
		foreach (var review in new[]
		         {
			         new { assessment = "closed:a1", reply_source = "s9", insight = "invented" },
			         new { assessment = "closed:a9", reply_source = "s1", insight = "wrong person" },
			         new { assessment = "closed:a1", reply_source = "s1", insight = "line\nforged" },
			         new { assessment = "closed:a1", reply_source = "s1", insight = new string('a', 101) }
		         })
			Assert.IsNull(recognised.Update(JsonSerializer.SerializeToElement(review), null, 240));
		Assert.IsFalse(NpcMemorySelection.MayReview(note, true, true));
		Assert.IsEmpty(NpcMemorySelection.Rank([note], "parcel", "carry", true, true, querying: true));
		var row = new MudSharp.Models.NpcAgentMemory
		{
			Id = note.Id, Title = note.Title, SubjectId = note.SubjectId, NoteKey = note.NoteKey, StoreKind = (int)note.Store,
			UpdatedOn = note.UpdatedOn, Text = note.Text, SourceMetadata = note.SourceMetadata
		};
		Assert.IsTrue(NpcAgentStore.MatchesMemory(row, note));
		Assert.IsFalse(NpcAgentStore.MatchesBelief(row, note));
		Assert.IsFalse(NpcAgentStore.MatchesMemory(null, note));
		Assert.IsFalse(NpcAgentStore.MatchesMemory(row, null));
		row.Text = "a different encounter";
		Assert.IsFalse(NpcAgentStore.MatchesMemory(row, note));
	}

	[TestMethod]
	public void Exchanges_BoundsHistoryAndKeepsPrivateQuotesAtReasoningOnly()
	{
		var answer = new NpcExchangeMemory(54321, [PendingApproach()], HeardAt, "They say, \"Precious cargo.\"");
		var args = JsonSerializer.SerializeToElement(new
			{ assessment = "resisted:a1", reply_source = "s1", insight = "Fears damage.", approach = "Offer a cart" });
		var saved = answer.Update(args, "I could lend you this cart.", 512)?.Data;
		Assert.IsNotNull(saved);
		var read = new NpcExchangeMemory(54321, [ExchangeNote(saved)], HeardAt, "They ask, \"How much?\"");
		Assert.AreEqual(2, read.Entries.Count);
		Assert.AreEqual("Offer a cart", read.Entries[0].Approach);
		foreach (var tier in new[] { "appraisal", "routine", "reasoning" })
		{
			var view = JsonSerializer.Serialize(read.Describe(tier, "the visitor"));
			Assert.DoesNotContain("54321", view);
			Assert.Contains("resisted", view);
			Assert.AreEqual(tier != "appraisal", view.Contains("Fears damage"));
			Assert.AreEqual(tier == "reasoning", view.Contains("Precious cargo"));
		}
		var justReview = answer.Update(args, null, 512)!.Data!;
		Assert.AreEqual(justReview, answer.Update(args, "I could lend you this cart.",
			NpcAgentStore.Utf8Bytes(NpcExchangeMemory.Title, justReview))?.Data);
		for (var i = 0; i < 6; i++)
		{
			saved = read.Update(JsonSerializer.SerializeToElement(new { approach = $"Offer {i}" }),
				new string('a', 63) + "\U0001f63a", 512)?.Data;
			Assert.IsNotNull(saved);
			Assert.IsTrue(NpcAgentStore.Utf8Bytes(NpcExchangeMemory.Title, saved) <= 512);
			read = new NpcExchangeMemory(54321, [ExchangeNote(saved)], null, "");
		}
		Assert.AreEqual(3, read.Entries.Count);
		Assert.AreEqual("Offer 5", read.Entries[0].Approach);
		Assert.AreEqual(63, read.Entries[0].Excerpt.Length);
		Assert.IsNull(answer.Update(args, "spoken", 10));
	}

	[TestMethod]
	public void Exchanges_QuietWakeKeepsTheLessonWithoutReplayingAnOldQuestionAsNewSpeech()
	{
		var note = ExchangeNote(new NpcExchangeMemory.Entry("Offer a walk", "accepted", "They want company.",
			"Will you walk with me now?").Encode(true));
		var quiet = new NpcExchangeMemory(54321, [note], null, "periodic");
		var view = JsonSerializer.Serialize(quiet.Describe("reasoning", "visitor"));
		Assert.Contains("past_exchanges", view);
		Assert.Contains("They want company.", view);
		Assert.DoesNotContain("Will you walk", view);
		Assert.DoesNotContain("a1", view);
		Assert.IsNull(quiet.Sources);
		var direct = new NpcExchangeMemory(54321, [note], HeardAt, "They say, \"Ready now.\"");
		var response = JsonSerializer.Serialize(direct.Describe("reasoning", "visitor"));
		Assert.Contains("Will you walk", response);
		Assert.Contains("a1", response);
	}

	[TestMethod]
	public void Exchanges_KeepAChangedReadingWithoutInventingAReason()
	{
		var memory = new NpcExchangeMemory(54321, [PendingApproach()], HeardAt,
			"They say, \"Actually yes!\"");
		var revision = memory.Update(JsonSerializer.SerializeToElement(new
			{ assessment = "reopened:a1", reply_source = "s1", insight = "" }), null, 240);
		Assert.IsNotNull(revision);
		var read = new NpcExchangeMemory(54321, [ExchangeNote(revision.Data!)], null, "");
		var entry = read.Entries.Single();
		Assert.AreEqual("reopened", entry.Reaction);
		Assert.AreEqual("", entry.Insight);
		Assert.AreEqual("Actually yes!", entry.Excerpt);
		Assert.AreEqual(revision.Data, entry.Encode(false), "The only evidence must survive compaction.");
		Assert.IsNull(NpcExchangeMemory.Entry.Decode("closed\tan offer\t"));
	}

	[TestMethod]
	public void Exchanges_StepEditsRequireAMatchingReplyAndCannotRideAFailedAssessment()
	{
		const string speech = "They say, \"I promised to carry it myself.\"";
		var memory = new NpcExchangeMemory(54321, [PendingApproach()], HeardAt, speech, canAdvance: true);
		static JsonElement Decide(string effect, string choice = "closed:a1", string step = "Look for other work") =>
			JsonSerializer.SerializeToElement(new
			{
				assessment = choice, reply_source = "s1", insight = "They promised to carry it themselves.",
				step_effect = effect, next_step = step, approach = "Offer water"
			});
		Assert.AreEqual("[clear]", memory.Update(Decide("finish"), null, 240)!.NextStep);
		Assert.AreEqual("Look for other work", memory.Update(Decide("replace"), null, 240)!.NextStep);
		Assert.AreEqual("", memory.Update(Decide("keep"), null, 240)!.NextStep);
		Assert.AreEqual("", memory.Update(Decide("replace", step: "[CLEAR]"), null, 240)!.NextStep);
		Assert.AreEqual("Look for other work", memory.Update(Decide("replace", "none"), "Water?", 240)!.NextStep);
		Assert.AreEqual("", memory.Update(Decide("finish", "closed:a4"), "Water?", 240)!.NextStep);
		Assert.AreEqual("", new NpcExchangeMemory(54321, [PendingApproach()], HeardAt, speech)
			.Update(Decide("finish"), null, 240)!.NextStep);
		var tiny = memory.Update(Decide("finish"), "Water?", 70);
		Assert.IsNotNull(tiny);
		Assert.AreEqual("", tiny.NextStep, "The assessment did not fit, even though the new offer did.");
		Assert.AreEqual(2, tiny.Data!.Split('\n').Length, "The earlier short attempt should still fit.");
	}

	[TestMethod]
	public void Exchanges_StepChoiceRequiresAnActivePersonalPlanAndHeardWordsOutsideWorkingPlans()
	{
		foreach (var active in new[] { true, false })
		foreach (var working in new[] { true, false })
		foreach (var speech in new[] { "They say, \"Perhaps.\"", "" })
		{
			var memory = new NpcExchangeMemory(54321, [PendingApproach()], HeardAt, speech, canAdvance: active);
			var request = JsonSerializer.Deserialize<JsonElement>(new NpcEmbodiedProtocol()
				.Prepare("fixture", "default", 512, "", "", ["speak", "wait"], true, false, "reasoning",
					workingPlan: working, exchanges: memory).ToMemory().Span);
			foreach (var tool in new[] { "speak", "wait" })
			{
				var props = Properties(Function(request, tool));
				Assert.AreEqual(active && !working && speech.Length > 0, props.TryGetProperty("step_effect", out _));
			}
		}
	}

	[TestMethod]
	public void Exchanges_AConfirmedDirectedActionCanStartAnApproachWithoutInventingDialogue()
	{
		var recipient = Mock.Of<ICharacter>();
		var other = Mock.Of<ICharacter>();
		var offer = JsonSerializer.SerializeToElement(new { approach = "Lend a light for the crossing" });
		var memory = FirstApproach();
		var success = NpcToolOutcome.Delivered(recipient, "Handed it over.");
		Assert.IsNull(memory.AfterAction(offer, NpcToolOutcome.Refused("full hands"), recipient, 240));
		Assert.IsNull(memory.AfterAction(offer, NpcToolOutcome.Success("inspected"), recipient, 240));
		Assert.IsNull(memory.AfterAction(offer, success, other, 240));
		Assert.IsNull(memory.AfterAction(offer, success, null, 240));
		Assert.IsNull(memory.AfterAction(JsonSerializer.SerializeToElement(new { approach = "" }), success, recipient, 240));
		var saved = memory.AfterAction(offer, success, recipient, 240);
		Assert.IsNotNull(saved);
		var reply = new NpcExchangeMemory(54321, [ExchangeNote(saved.Data!)], HeardAt, "They say, \"I cannot carry it.\"");
		var attempt = reply.Entries.Single();
		Assert.AreEqual("Lend a light for the crossing", attempt.Approach);
		Assert.AreEqual("unanswered", attempt.Reaction);
		Assert.AreEqual("", attempt.Excerpt);
		Assert.Contains("resisted:a1", reply.Assessments);
		Assert.IsNotNull(reply.Sources);
	}

	[TestMethod]
	public void Exchanges_OnlyMarkedNativeToolsCanLabelAnAttemptWhenEnabled()
	{
		foreach (var tool in new[] { "give", "lesson", "drop", "put", "inspect" })
		foreach (var level in new[] { "legacy", "routine", "reasoning" })
		foreach (var enabled in new[] { true, false })
		{
			if (!NpcCapabilityRegistry.Get(tool).Supports(level)) continue;
			var request = JsonSerializer.Deserialize<JsonElement>(new NpcEmbodiedProtocol()
				.Prepare("fixture", "default", 512, "", "", [tool], true, false, level, reasoningEnabled: false,
					exchanges: enabled ? FirstApproach() : null).ToMemory().Span);
			var fields = Properties(Function(request, tool));
			Assert.AreEqual(enabled && level == "reasoning" && tool is "give" or "lesson",
				fields.TryGetProperty("approach", out _), $"{level} {tool}");
			Assert.IsFalse(fields.TryGetProperty("assessment", out _));
		}
	}

	private static (NpcEmbodiedProtocol Run, BinaryData Data) Continuation(int limit, bool enabled = true)
	{
		var protocol = new NpcEmbodiedProtocol();
		BinaryData Prepare(int bytes) => protocol.Prepare("fixture", "default", 512, "role and authority",
			"""{"conversation":"question","scene":"latest view"}""", ["inspect", "speak", "wait"], true, true, "reasoning",
			exchanges: enabled ? FirstApproach() : null, replyBudgetBytes: bytes);
		var first = JsonSerializer.Deserialize<JsonElement>(Prepare(1).ToMemory().Span);
		var ticket = Ticket(Function(first, "discover"));
		var selection = JsonSerializer.SerializeToElement(new
		{
			status = "completed", output = new object[]
			{
				new { type = "reasoning", encrypted_content = "opaque-state" },
				new { type = "function_call", name = "discover", call_id = "c1",
					arguments = JsonSerializer.Serialize(new { ticket, group = "senses" }) }
			}
		});
		var call = protocol.Consume(selection);
		Assert.IsNotNull(call);
		protocol.Complete(call, "Loaded senses.");
		return (protocol, Prepare(limit));
	}

	[TestMethod]
	public void Exchanges_OversizeContinuationCanEndWithinBudgetWithoutDroppingContextOrGrantingTools()
	{
		var (normal, full) = Continuation(int.MaxValue);
		Assert.IsTrue(normal.CanContinue);
		var budget = full.ToMemory().Length - 1;
		var (run, compact) = Continuation(budget);
		Assert.IsTrue(compact.ToMemory().Length <= budget);
		Assert.IsTrue(run.ReplyOnly);
		Assert.IsFalse(run.CanContinue);
		var request = JsonSerializer.Deserialize<JsonElement>(compact.ToMemory().Span);
		CollectionAssert.AreEqual(new[] { "speak", "wait" }, request.GetProperty("tools").EnumerateArray()
			.Select(x => x.GetProperty("name").GetString()).ToArray());
		var history = request.GetProperty("input").ToString();
		foreach (var kept in new[] { "question", "latest view", "opaque-state", "function_call_output", "Loaded senses." })
			Assert.Contains(kept, history);
		Assert.Contains("role and authority", request.GetProperty("instructions").GetString()!);
		var ticket = Ticket(Function(request, "wait"));
		Assert.IsNotNull(run.Consume(Reply("c2", "wait", new { ticket, goal = "", next_step = "", seconds = 0, completed = false })));
		var (denied, data) = Continuation(budget);
		ticket = Ticket(Function(JsonSerializer.Deserialize<JsonElement>(data.ToMemory().Span), "wait"));
		Assert.IsNull(denied.Consume(Reply("c2", "inspect", new { ticket, target = "t1", goal = "", next_step = "" })));
		var (tooSmall, unchanged) = Continuation(1);
		Assert.IsFalse(tooSmall.ReplyOnly);
		Assert.IsTrue(unchanged.ToMemory().Length > 1, "Dispatch must refuse a still-oversize request.");
		Assert.IsFalse(Continuation(budget, enabled: false).Run.ReplyOnly);
	}

	[TestMethod]
	public void Budget_RoutineCanFinishAfterInspectionWithinItsCeilingUsingOnlyTheNewTargets()
	{
		(NpcEmbodiedProtocol Run, BinaryData Data) Next(int ceiling)
		{
			var run = new NpcEmbodiedProtocol();
			var first = PrepareTier(run, "routine", ["inspect", "wait"]);
			var inspected = run.Consume(Reply("first", "inspect",
				new { ticket = Ticket(Function(first, "inspect")), target = "old" }));
			Assert.IsNotNull(inspected);
			run.Complete(inspected, "No fruit in reach.");
			return (run, run.Prepare("fixture", "default", 512, "role", "current room", ["move", "wait"],
				false, false, "routine", reasoningEnabled: false, targetChoices: name => name == "move" ? ["now"] : null,
				replyBudgetBytes: ceiling));
		}

		var ceiling = Next(int.MaxValue).Data.ToMemory().Length - 1;
		foreach (var target in new[] { "old", "now" })
		{
			var (run, data) = Next(ceiling);
			Assert.IsTrue(run.CompactFinalChoice);
			Assert.IsTrue(data.ToMemory().Length <= ceiling);
			var request = JsonSerializer.Deserialize<JsonElement>(data.ToMemory().Span);
			Assert.Contains("No fruit in reach.", request.GetProperty("input").ToString());
			CollectionAssert.AreEquivalent(new[] { "move", "wait" }, request.GetProperty("tools").EnumerateArray()
				.Select(x => x.GetProperty("name").GetString()).ToArray());
			var reply = Reply("second", "move", new { ticket = Ticket(Function(request, "move")), target });
			Assert.AreEqual(target == "now", run.Consume(reply) is not null);
		}
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void Budget_CompactLastChoiceKeepsCurrentLoadedActionsWithoutAnotherCallOrAHiddenGrant(bool social)
	{
		(NpcEmbodiedProtocol Run, BinaryData Data) ContinuationWithMovement(int limit)
		{
			var protocol = new NpcEmbodiedProtocol();
			string[] available = social ? ["move", "position", "open", "speak", "wait"] : ["move", "position", "open", "wait"];
			var first = PrepareTier(protocol, "reasoning", available);
			var choice = protocol.Consume(Reply("a", "discover", new { ticket = Ticket(Function(first, "discover")), group = "movement" }));
			Assert.IsNotNull(choice);
			protocol.Complete(choice, "Movement loaded.");
			return (protocol, protocol.Prepare("fixture", "default", 512, "role and authority",
				"""{"scene":"current exit"}""", available, false, false, "reasoning",
				targetChoices: name => name == "move" ? ["exit_2"] : null,
				exchanges: social ? FirstApproach() : null, replyBudgetBytes: limit));
		}

		var budget = ContinuationWithMovement(int.MaxValue).Data.ToMemory().Length - 1;
		var (run, data) = ContinuationWithMovement(budget);
		Assert.IsTrue(run.CompactFinalChoice);
		Assert.IsFalse(run.ReplyOnly);
		Assert.IsFalse(run.CanContinue);
		Assert.IsTrue(data.ToMemory().Length <= budget);
		var request = JsonSerializer.Deserialize<JsonElement>(data.ToMemory().Span);
		var names = request.GetProperty("tools").EnumerateArray().Select(x => x.GetProperty("name").GetString()).ToArray();
		Assert.AreEqual(social, names.Contains("speak"));
		Assert.Contains("wait", names);
		Assert.Contains("move", names);
		Assert.Contains("position", names);
		Assert.DoesNotContain("open", names);
		Assert.DoesNotContain("discover", names);
		Assert.DoesNotContain("plan", names);
		Assert.Contains("Movement loaded.", request.GetProperty("input").ToString());
		var ticket = Ticket(Function(request, "move"));
		Assert.IsNotNull(run.Consume(Reply("b", "move", new { ticket, target = "exit_2", goal = "", next_step = "" })));

		// Even an invalid response consumes its ticket. Exercise each denial with a fresh request.
		foreach (var (name, target) in new[] { ("open", "exit_2"), ("move", "exit_1") })
		{
			var (denied, separate) = ContinuationWithMovement(budget);
			var separateTicket = Ticket(Function(JsonSerializer.Deserialize<JsonElement>(separate.ToMemory().Span), "move"));
			Assert.IsNull(denied.Consume(Reply("c", name, new { ticket = separateTicket, target, goal = "", next_step = "" })));
			Assert.IsNull(denied.Consume(Reply("d", "move", new { ticket = separateTicket, target = "exit_2", goal = "", next_step = "" })));
		}

		var (tight, smaller) = ContinuationWithMovement(data.ToMemory().Length - 1);
		Assert.IsTrue(smaller.ToMemory().Length < data.ToMemory().Length);
		var reduced = JsonSerializer.Deserialize<JsonElement>(smaller.ToMemory().Span);
		Assert.IsFalse(reduced.GetProperty("tools").EnumerateArray().Any(x => x.GetProperty("name").GetString() == "position"));
		var current = Ticket(Function(reduced, "move"));
		Assert.IsNull(tight.Consume(Reply("e", "position",
			new { ticket = current, target = "room", posture = "stand", goal = "", next_step = "" })));
	}

	[TestMethod]
	public void Exchanges_OnlyReasoningCanAssessOfferedAttemptsAndQuotesOnSpeakOrWait()
	{
		var memory = new NpcExchangeMemory(54321, [PendingApproach()], HeardAt, "A visitor says, \"No.\"");
		static JsonElement Request(NpcEmbodiedProtocol protocol, string level, NpcExchangeMemory? exchanges) =>
			JsonSerializer.Deserialize<JsonElement>(protocol.Prepare("fixture", "default", 512, "", "",
				["speak", "wait"], true, true, level, exchanges: exchanges).ToMemory().Span);
		foreach (var level in new[] { "routine", "legacy", "reasoning" })
		{
			var disabled = Request(new(), level, level == "reasoning" ? null : memory);
			Assert.IsFalse(Properties(Function(disabled, "speak")).TryGetProperty("approach", out _));
			Assert.IsFalse(Properties(Function(disabled, "wait")).TryGetProperty("assessment", out _));
		}
		var first = Properties(Function(Request(new(), "reasoning", FirstApproach()), "speak"));
		Assert.IsTrue(first.TryGetProperty("approach", out _));
		Assert.IsFalse(first.TryGetProperty("assessment", out _));
		foreach (var (assessment, source, valid) in new[]
		         {
			         ("closed:a1", "s1", true), ("closed:a2", "s1", false), ("closed:a1", "s2", false),
			         ("reopened:a1", "none", false), ("none", "s1", true)
		         })
		{
			var run = new NpcEmbodiedProtocol();
			var request = Request(run, "reasoning", memory);
			var wait = Function(request, "wait");
			Assert.IsFalse(Properties(wait).TryGetProperty("approach", out _));
			Assert.IsTrue(Properties(Function(request, "speak")).TryGetProperty("assessment", out _));
			var response = Reply("wait", "wait", new
			{
				ticket = Ticket(wait), goal = "", next_step = "", completed = false, seconds = 0,
				assessment, reply_source = source, insight = "Give them time."
			});
			Assert.AreEqual(valid, run.Consume(response) is not null);
			Assert.IsNull(run.Consume(response));
		}
	}

	[TestMethod]
	public void Beliefs_FocusedEntrantsAndActorsCanBeRememberedWithoutSpeech()
	{
		Assert.AreEqual("new_person:p4", NpcBelief.PersonTarget(77, "p4", false, null));
		Assert.AreEqual("new_person:p4", NpcBelief.PersonTarget(77, "p4", true, 77));
		Assert.IsNull(NpcBelief.PersonTarget(77, null, false, null));
		Assert.IsNull(NpcBelief.PersonTarget(null, "p4", false, null));
		Assert.IsNull(NpcBelief.PersonTarget(77, "p4", true, null));
		Assert.IsNull(NpcBelief.PersonTarget(77, "p4", true, 88));
	}

	[TestMethod]
	public void BeliefSources_RetainOnlyHeardWordsAndAcceptOrdinaryLengthJudgements()
	{
		var sources = NpcBelief.Sources("A clerk says, \"I saw a\r\n receipt. The date was ... winter.\"");
		Assert.AreEqual("I saw a receipt.", sources["s1"]);
		Assert.AreEqual("The date was ... winter.", sources["s2"]);
		Assert.HasCount(2, sources);
		Assert.IsEmpty(NpcBelief.Sources("Nobody said this aloud."));
		Assert.IsTrue(NpcBelief.Valid("receipt", "likely", new string('a', 157), sources["s2"]));
		Assert.IsFalse(NpcBelief.Valid("receipt", "likely", new string('a', 241), sources["s2"]));
	}

	[TestMethod]
	public void Beliefs_RespectIdentityLocationAndTierAndStayOutOfUnscopedRecall()
	{
		NpcAgentMemoryNote Note(string scope, string topic, string strength, long? person = null) =>
			new(1, person.HasValue ? NpcAgentMemoryStore.Character : NpcAgentMemoryStore.General,
				person, topic, $"{strength}\nRae\nI saw it\nI suspect an error", "", DateTime.UnixEpoch,
				NpcBelief.Key(scope, 12345, topic));
		var here = Note("here", "office", "strong");
		var person = Note("person", "honesty", "tentative", 71111);
		var general = Note("topic", "ferry", "likely");
		var notes = new[] { here, person, general };
		Assert.IsNull(NpcBelief.Read(here, 3, null));
		Assert.IsNull(NpcBelief.Read(person, 12345, null));
		Assert.IsNull(NpcBelief.Read(person, 12345, 6));
		Assert.IsNull(NpcBelief.Read(general with { Text = "broken" }, 12345, null));
		Assert.IsEmpty(NpcMemorySelection.Rank(notes, "error", "", true, true));
		Assert.IsFalse(NpcMemorySelection.MayReview(here, true, true));
		var simple = NpcBelief.Select(notes, 12345, 71111, "ferry", "appraisal");
		Assert.AreEqual(here, simple.Single().Note);
		Assert.IsEmpty(NpcBelief.Select(notes, 6, null, "ferry", "appraisal"));
		var routine = NpcBelief.Select(notes, 12345, 71111, "ferry", "routine");
		Assert.HasCount(2, routine);
		Assert.AreEqual(general, routine.First().Note);
		var deep = NpcBelief.Select(notes, 12345, 71111, "ferry", "reasoning");
		Assert.HasCount(3, deep);
		foreach (var level in new[] { "appraisal", "routine", "reasoning" })
		{
			var view = JsonSerializer.Serialize(deep.First().Describe(level, "b1", null));
			Assert.AreEqual(level == "reasoning", view.Contains("I saw it") && view.Contains("Rae"));
			Assert.AreEqual(level == "reasoning", view.Contains("b1"));
			Assert.IsFalse(view.Contains(general.NoteKey));
		}
	}

	[TestMethod]
	public void Belief_StaleRevisionAndDuplicateCreationAreRefused()
	{
		var key = NpcBelief.Key("topic", 12, "Ferry");
		Assert.AreEqual(key, NpcBelief.Key("topic", 4, " ferry "));
		var note = new NpcAgentMemoryNote(11, NpcAgentMemoryStore.General, null, "Ferry", "old", "", DateTime.UnixEpoch, key);
		var row = new MudSharp.Models.NpcAgentMemory { Id = 11, StoreKind = (int)note.Store,
			Title = note.Title, Text = note.Text, UpdatedOn = note.UpdatedOn, SourceMetadata = "", NoteKey = key };
		Assert.IsTrue(NpcAgentStore.MatchesBelief(null, null));
		Assert.IsFalse(NpcAgentStore.MatchesBelief(row, null));
		Assert.IsFalse(NpcAgentStore.MatchesBelief(null, note));
		Assert.IsTrue(NpcAgentStore.MatchesBelief(row, note));
		row.Text = "revised";
		Assert.IsFalse(NpcAgentStore.MatchesBelief(row, note));
		Assert.IsFalse(NpcBelief.Valid("Ferry", "strong", "view\nforged", ""));
		Assert.IsFalse(NpcBelief.Valid("Ferry", "fact", "view", ""));
	}

	[TestMethod]
	public void Belief_OnlyReasoningCanEditOfferedTargetsOncePerTicket()
	{
		foreach (var level in new[] { "appraisal", "routine", "legacy", "reasoning" })
			Assert.IsFalse(PrepareTier(new(), level, ["belief"]).GetProperty("tools").EnumerateArray()
				.Any(x => x.GetProperty("name").GetString() == "belief"));
		foreach (var target in new[] { "new_topic", "new_person", "revise:b1", "forget:b9" })
		{
			var run = new NpcEmbodiedProtocol();
			var request = JsonSerializer.Deserialize<JsonElement>(run.Prepare("fixture", "default", 512, "", "",
				["belief"], false, true, "reasoning", targetChoices: _ => ["new_topic", "revise:b1"], beliefSources: ["s1"]).ToMemory().Span);
			var ticket = Ticket(Function(request, "belief"));
			var reply = Reply("belief", "belief", new { ticket, target, topic = "Ferry", confidence = "likely",
				view = "It was a mistake.", basis = "s1" });
			Assert.AreEqual(target is "new_topic" or "revise:b1", run.Consume(reply) is not null);
			Assert.IsNull(run.Consume(reply));
		}
	}

	[TestMethod]
	public void SocialView_SeparatesPeopleAndRestrictsConnectionsToRecognisedParticipants()
	{
		var plan = new NpcWorkingPlan("", Guid.Empty, "Review", [], [new("Task", "current", "", "Ready")],
			"", "", null, "");
		var book = new NpcPortfolio([plan], []);
		NpcAgentMemoryNote Note(long subject, string key, string title, string text) =>
			new(1, NpcAgentMemoryStore.Character, subject, title, text, "", DateTime.UnixEpoch, key);
		var tie = Note(23456, NpcSocialMemory.Key(34567), "Reported tie", "My sister");
		NpcAgentMemoryNote[] notes = [tie, Note(23456, NpcSocialMemory.Key(0), "Personal impression", "Trusts me"),
			Note(23456, "personal.introduction", "Introduction", "Sam"),
			Note(23456, "work." + plan.Id, "Discussion", "The deed"),
			Note(34567, "personal.introduction", "Introduction", "Jo"),
			Note(34567, "private", "Speaker", "A secret")];
		var handles = new Dictionary<string, long> { ["here"] = 23456, ["there"] = 34567 };
		string View(string level, long subject) => JsonSerializer.Serialize(NpcSocialMemory.Describe(level, subject,
			"visitor", "here", notes, handles, book, subject == 23456));
		var reasoning = View("reasoning", 23456);
		foreach (var part in new[] { "Sam", "promise", "My sister", "there", "Trusts me", plan.Id, "The deed" })
			StringAssert.Contains(reasoning, part);
		foreach (var part in new[] { "23456", "34567", "Jo", "A secret", "relationship.to." })
			Assert.IsFalse(reasoning.Contains(part));
		var appraisal = View("appraisal", 23456);
		StringAssert.Contains(appraisal, "has_current_business");
		Assert.IsFalse(appraisal.Contains("here") || appraisal.Contains("My sister") || appraisal.Contains(plan.Id));
		var routine = View("routine", 23456);
		StringAssert.Contains(routine, "My sister");
		Assert.IsFalse(routine.Contains(plan.Id) || routine.Contains("The deed"));
		var reverse = View("reasoning", 34567);
		StringAssert.Contains(reverse, "Jo");
		Assert.IsFalse(reverse.Contains("My sister") || reverse.Contains("Trusts me") || reverse.Contains("promise"));
		handles.Remove("there");
		Assert.IsFalse(View("reasoning", 23456).Contains("My sister"));
		Assert.IsFalse(NpcMemorySelection.MayReview(tie, true, true));
		Assert.IsEmpty(NpcMemorySelection.Rank([tie], "sister", "", true, true, querying: true));
	}

	[TestMethod]
	public void Relationship_RequiresSpeakerEvidenceAndAnOfferedTarget()
	{
		Assert.IsTrue(NpcSocialMemory.CanWrite("remember", false));
		Assert.IsFalse(NpcSocialMemory.CanWrite("remember", true));
		Assert.IsFalse(NpcSocialMemory.CanWrite("revise", false));
		Assert.IsTrue(NpcSocialMemory.CanWrite("revise", true));
		Assert.IsTrue(NpcSocialMemory.Supported("She says, \"She is my\r\n   sister.\"", "my sister", "Siblings"));
		Assert.IsFalse(NpcSocialMemory.Supported("My sister says, \"Who is she?\"", "my sister", "Siblings"));
		Assert.IsFalse(NpcSocialMemory.Supported("\"My\" followed by \"sister.\"", "my sister", "Siblings"));
		Assert.IsFalse(NpcSocialMemory.Supported("\"Who is she?\"", "my sister", "Siblings"));
		Assert.IsFalse(NpcSocialMemory.Supported("We met.", ".", "Siblings"));
		Assert.IsFalse(NpcSocialMemory.Supported("Hello", "Hello", new string('a', 101)));
		foreach (var target in new[] { "speaker_and_you", "speaker_and_bystander:here", "stale" })
		{
			var run = new NpcEmbodiedProtocol();
			var request = JsonSerializer.Deserialize<JsonElement>(run.Prepare("fixture", "default", 512, "", "",
				["relationship"], true, false, "reasoning", targetChoices: _ => ["speaker_and_you", NpcSocialMemory.OtherTarget("here")],
				workingPlan: true).ToMemory().Span);
			var ticket = Ticket(Function(request, "relationship"));
			var reply = Reply("tie", "relationship", new { ticket, action = "remember", target,
				evidence = "my sister", description = "Siblings" });
			Assert.AreEqual(target != "stale", run.Consume(reply) is not null);
			Assert.IsNull(run.Consume(reply));
		}
		foreach (var tier in new[] { "routine", "appraisal", "legacy", "reasoning" })
			Assert.IsFalse(PrepareTier(new(), tier, ["relationship"]).GetProperty("tools").EnumerateArray()
				.Any(x => x.GetProperty("name").GetString() == "relationship"));
	}

	[TestMethod]
	public void Contact_TwoNoteLimitPreservesIntroductionAndLatestDiscussion()
	{
		var name = new MudSharp.Models.NpcAgentMemory { Id = 1, NoteKey = "personal.introduction", UpdatedOn = DateTime.UnixEpoch };
		var quote = new MudSharp.Models.NpcAgentMemory { Id = 2, NoteKey = "quoted", UpdatedOn = DateTime.UnixEpoch.AddMinutes(1) };
		var tie = new MudSharp.Models.NpcAgentMemory { Id = 3, NoteKey = NpcSocialMemory.Key(77), UpdatedOn = DateTime.UnixEpoch };
		Assert.AreSame(quote, NpcAgentStore.CharacterNoteToReplace([name, tie, quote]));
		Assert.AreSame(tie, NpcAgentStore.CharacterNoteToReplace([name, tie]));
		Assert.AreSame(name, NpcAgentStore.CharacterNoteToReplace([name]));

		var plan = new NpcWorkingPlan("", Guid.Empty, "Review", [], [new("Task", "current", "", "Ready")],
			"", "", null, "");
		var book = new NpcPortfolio([plan], []);
		var note = new NpcAgentMemoryNote(1, NpcAgentMemoryStore.Character, 77, "Discussion", "Review", "",
			DateTime.UnixEpoch, "work." + plan.Id);
		Assert.AreEqual(plan.Id, NpcAgentRuntime.KnownWork([note], 77, book).Single());
		Assert.IsEmpty(NpcAgentRuntime.KnownWork([note], 78, book));
		Assert.IsEmpty(NpcAgentRuntime.KnownWork([note], 77, NpcPortfolio.Empty));
		Assert.IsEmpty(NpcAgentRuntime.OtherBusiness([note], 77, book));
		var other = NpcAgentRuntime.OtherBusiness([note], 78, book);
		Assert.AreEqual(plan.Id, other.Single());
		var run = new NpcEmbodiedProtocol();
		var request = JsonSerializer.Deserialize<JsonElement>(run.Prepare("fixture", "default", 512, "", "",
			["speak"], true, false, "reasoning", workingPlan: true, promise: true,
			objectives: [plan.Id], otherBusiness: other).ToMemory().Span);
		var choices = Properties(Function(request, "speak")).GetProperty("discussion").GetProperty("enum");
		CollectionAssert.AreEquivalent(new[] { "none", "share:" + plan.Id, "deliver:" + plan.Id },
			choices.EnumerateArray().Select(x => x.GetString()).ToArray());
	}

	[TestMethod]
	public void Planning_ActionsDoNotRewritePersonalIntentionsAndDiscussionIsScoped()
	{
		const string id = "o123456789abc";
		var run = new NpcEmbodiedProtocol();
		var request = JsonSerializer.Deserialize<JsonElement>(run.Prepare("fixture", "default", 512, "", "",
			["speak", "wait"], true, false, "reasoning", workingPlan: true, promise: true,
			objectives: [id], introductions: true).ToMemory().Span);
		var speech = Properties(Function(request, "speak"));
		Assert.IsFalse(speech.TryGetProperty("goal", out _));
		Assert.IsFalse(speech.TryGetProperty("next_step", out _));
		Assert.IsTrue(speech.TryGetProperty("introduced_as", out _));
		CollectionAssert.AreEquivalent(new[] { "none", $"discuss:{id}", $"deliver:{id}" },
			speech.GetProperty("discussion").GetProperty("enum").EnumerateArray().Select(x => x.GetString()).ToArray());
		Assert.IsTrue(Properties(Function(request, "plan")).TryGetProperty("goal", out _));
		var wait = Function(request, "wait");
		Assert.IsFalse(Properties(wait).TryGetProperty("completed", out _));
		Assert.IsNotNull(run.Consume(Reply("quiet", "wait", new { ticket = Ticket(wait), seconds = 0 })));
		var normal = new NpcEmbodiedProtocol();
		var old = JsonSerializer.Deserialize<JsonElement>(normal.Prepare("fixture", "default", 512, "", "",
			["speak", "wait"], true, false, "reasoning").ToMemory().Span);
		Assert.IsTrue(Properties(Function(old, "wait")).TryGetProperty("completed", out _));
		Assert.IsTrue(Properties(Function(old, "speak")).TryGetProperty("goal", out _));
		Assert.IsFalse(Properties(Function(old, "speak")).TryGetProperty("discussion", out _));
		Assert.IsFalse(Properties(Function(old, "speak")).TryGetProperty("introduced_as", out _));
	}

	[TestMethod]
	public void Introduction_VerbatimSpeakerClaimIsScopedToRecognisedPerson()
	{
		Assert.IsTrue(NpcAgentRuntime.HeardName("I'm Sam Hill, back again.", "Sam Hill"));
		Assert.IsFalse(NpcAgentRuntime.HeardName("I'm Samantha.", "Sam"));
		Assert.IsFalse(NpcAgentRuntime.HeardName("No introduction.", "Alex"));
		var note = new NpcAgentMemoryNote(1, NpcAgentMemoryStore.Character, 91, "Introduction",
			"Sam Hill", "", DateTime.UtcNow, "personal.introduction");
		Assert.AreEqual("Sam Hill", NpcAgentRuntime.Introduction([note], 91));
		Assert.IsNull(NpcAgentRuntime.Introduction([note], 92));
		Assert.IsNull(NpcAgentRuntime.Introduction([], 91));
		Assert.AreEqual("name this person gave you",
			NpcMemorySelection.Rank([note], "Morning", "", false, false).Single().Basis);
	}

	[TestMethod]
	public void WorkingPlan_OversizedConsiderationGetsCorrectiveFeedbackWithoutBeingSaved()
	{
		var run = new NpcEmbodiedProtocol();
		var request = JsonSerializer.Deserialize<JsonElement>(run.Prepare("fixture", "default", 512, "", "",
			[], false, false, "reasoning", workingPlan: true).ToMemory().Span);
		var schema = Function(request, "working_plan");
		var reply = Reply("work", "working_plan", new
		{
			ticket = Ticket(schema), operation = "replace", id = "new", state = "monitoring", priority = 6,
			links = Array.Empty<string>(), duty = "", objective = "Review", steps = Array.Empty<string>(),
			considerations = new[] { new string('x', 223) }, delegation = "", return_when = "", review_minutes = 0
		});
		var call = run.Consume(reply);
		Assert.IsNotNull(call);
		var ai = (AIControlledAI)Activator.CreateInstance(typeof(AIControlledAI), nonPublic: true)!;
		Assert.IsFalse(NpcWorkingPlan.TryRead(call.Args, ai, false, DateTime.UtcNow, out var plan, out var failure));
		Assert.IsNull(plan);
		StringAssert.Contains(failure, "120 characters");
		StringAssert.Contains(failure, "longest 223");
		Assert.IsNull(run.Consume(reply));
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(2)]
	[DataRow(4)]
	public void WorkingPlan_OnlyOffersKnownIdsAndAvailableSlots(int count)
	{
		var run = new NpcEmbodiedProtocol();
		var ids = Enumerable.Range(1, count).Select(i => $"o{i:x12}").ToArray();
		var request = JsonSerializer.Deserialize<JsonElement>(run.Prepare("fixture", "default", 512, "", "",
			[], false, false, "reasoning", workingPlan: true, objectives: ids).ToMemory().Span);
		var choices = Properties(Function(request, "working_plan")).GetProperty("id").GetProperty("enum")
			.EnumerateArray().Select(x => x.GetString()).ToArray();
		CollectionAssert.AreEquivalent(count == 4 ? ids : ids.Prepend("new").ToArray(), choices);
	}

	[TestMethod]
	[DataRow("appraisal", true, false)]
	[DataRow("routine", true, false)]
	[DataRow("reasoning", false, false)]
	[DataRow("reasoning", true, true)]
	public void Portfolio_OnlyReasoningCanManageAnOfferedId(string level, bool enabled, bool available)
	{
		var run = new NpcEmbodiedProtocol();
		var request = JsonSerializer.Deserialize<JsonElement>(run.Prepare("fixture", "default", 512, "", "{}",
			["objective"], false, false, level, workingPlan: enabled, objectives: ["o123456789abc"]).ToMemory().Span);
		Assert.AreEqual(available, request.GetProperty("tools").EnumerateArray().Any(x =>
			x.GetProperty("name").GetString() == "objective"));
		if (!available) return;
		var schema = Function(request, "objective");
		var reply = Reply("bad", "objective", new { ticket = Ticket(schema), action = "resume", target = "o111111111111", priority = 0 });
		Assert.IsNull(run.Consume(reply));
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void Speaker_OnlyOffersApplicablePromiseDecisions(bool existing)
	{
		var run = new NpcEmbodiedProtocol();
		var request = JsonSerializer.Deserialize<JsonElement>(run.Prepare("fixture", "default", 512, "", "{}",
			["speak"], false, false, "routine", promise: true, reviewPromise: existing).ToMemory().Span);
		var speech = Function(request, "speak");
		var options = Properties(speech).GetProperty("promise_action").GetProperty("enum").EnumerateArray()
			.Select(x => x.GetString()).ToArray();
		CollectionAssert.AreEquivalent(existing ? new[] { "keep", "replace", "release" } : new[] { "none", "make" }, options);
		Assert.IsNull(run.Consume(Reply("promise", "speak", new { ticket = Ticket(speech), text = "Hello.",
			promise_action = existing ? "make" : "release", commitment = "", reconsider = "", minutes = 0 })));
	}

	[TestMethod]
	[DataRow("legacy", true, true, false, false)]
	[DataRow("appraisal", true, true, false, false)]
	[DataRow("routine", false, false, false, false)]
	[DataRow("routine", true, false, true, false)]
	[DataRow("routine", true, true, true, true)]
	[DataRow("reasoning", true, true, true, true)]
	public void Situation_OnlyOfferedToActingTiersAndPromisesRequireSpeaker(string level, bool edit,
		bool speaker, bool canEdit, bool canPromise)
	{
		var protocol = new NpcEmbodiedProtocol();
		var request = JsonSerializer.Deserialize<JsonElement>(protocol.Prepare("fixture", "default", 512, "", "{}",
			["speak", "situation"], false, false, level, situation: edit, promise: speaker).ToMemory().Span);
		var tools = request.GetProperty("tools").EnumerateArray().ToArray();
		Assert.AreEqual(canEdit, tools.Any(x => x.GetProperty("name").GetString() == "situation"));
		Assert.AreEqual(canPromise, tools.Any(x => x.GetProperty("name").GetString() == "speak" &&
			Properties(x).TryGetProperty("commitment", out _)));
		if (!canEdit) return;
		var ticket = Ticket(Function(request, "situation"));
		var forged = Reply("belief", "situation", new { ticket, topic = "stream", confidence = "observed",
			summary = "Still dry.", reconsider = "After rain.", minutes = 30 });
		Assert.IsNull(protocol.Consume(forged));
	}

	[TestMethod]
	public void RepeatedObservations_KeepTheQuestionAndToolResultsButDropOldScenes()
	{
		var run = new NpcEmbodiedProtocol();
		var first = JsonSerializer.Deserialize<JsonElement>(run.Prepare("fixture", "default", 256, "instructions",
			JsonSerializer.Serialize(new { scene = "old handle" + new string('x', 11000), conversation = new { speaker = "Where?" } }),
			["inspect"], false, false, "routine").ToMemory().Span);
		var call = run.Consume(Reply("checked", "inspect", new { ticket = Ticket(Function(first, "inspect")), target = "old" }))!;
		run.Complete(call, "The locker is locked.");
		var next = run.Prepare("fixture", "default", 256, "instructions", JsonSerializer.Serialize(new { scene = "fresh handle" }),
			["wait"], false, false, "routine");
		Assert.IsLessThan(4000, next.ToMemory().Length);
		var input = JsonSerializer.Deserialize<JsonElement>(next.ToMemory().Span).GetProperty("input");
		StringAssert.Contains(input[0].GetProperty("content").GetString()!, "Where?");
		Assert.IsFalse(input[0].GetProperty("content").GetString()!.Contains("old handle"));
		Assert.AreEqual("checked", input[2].GetProperty("call_id").GetString());
		Assert.AreEqual("The locker is locked.", input[2].GetProperty("output").GetString());
		StringAssert.Contains(input[3].GetProperty("content").GetString()!, "fresh handle");
	}

	[TestMethod]
	[DataRow("legacy", true, true, false, false)]
	[DataRow("appraisal", true, true, false, false)]
	[DataRow("routine", false, true, false, false)]
	[DataRow("routine", true, true, false, true)]
	[DataRow("routine", true, false, false, false)]
	[DataRow("reasoning", true, true, true, false)]
	[DataRow("reasoning", false, true, false, false)]
	public void WorkingPlan_InternalToolsRequireBothAuthorityAndOptIn(string level, bool enabled, bool reasoning,
		bool canPlan, bool canReport)
	{
		var protocol = new NpcEmbodiedProtocol();
		var request = JsonSerializer.Deserialize<JsonElement>(protocol.Prepare("fixture", "default", 512, "", "",
			["working_plan", "report_progress"], false, false, level, reasoningEnabled: reasoning,
			workingPlan: enabled, progressReport: enabled).ToMemory().Span);
		var names = request.GetProperty("tools").EnumerateArray().Select(x => x.GetProperty("name").GetString()).ToArray();
		Assert.AreEqual(canPlan, names.Contains("working_plan"));
		Assert.AreEqual(canReport, names.Contains("report_progress"));
		if (!canReport) return;
		var ticket = Ticket(Function(request, "report_progress"));
		var response = Reply("progress", "report_progress", new { ticket, status = "blocked", reason = "The door is shut." });
		Assert.AreEqual("The door is shut.", protocol.Consume(response)!.BriefReason);
		Assert.IsNull(protocol.Consume(response));
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(201)]
	public void ReportProgress_InvalidObservationCanBeCorrectedWithAFreshTicket(int length)
	{
		var run = new NpcEmbodiedProtocol();
		JsonElement Request() => JsonSerializer.Deserialize<JsonElement>(run.Prepare("fixture", "default", 512,
			"", "{}", [], false, false, "routine", progressReport: true).ToMemory().Span);
		var ticket = Ticket(Function(Request(), "report_progress"));
		var bad = run.Consume(Reply("attempt", "report_progress",
			new { ticket, status = "blocked", reason = new string('x', length) }))!;
		Assert.IsNull(bad.ProgressReport);
		run.Complete(bad, "Report not saved.");
		var next = Request();
		Assert.AreEqual("attempt", next.GetProperty("input")[2].GetProperty("call_id").GetString());
		var replacement = Ticket(Function(next, "report_progress"));
		Assert.AreNotEqual(ticket, replacement);
		var corrected = run.Consume(Reply("retry", "report_progress",
			new { ticket = replacement, status = "blocked", reason = " The bridge is shut. " }))!;
		Assert.AreEqual("blocked: The bridge is shut.", corrected.ProgressReport);
	}

	[TestMethod]
	[DataRow("current", false, true)]
	[DataRow("current", true, false)]
	[DataRow("execute", false, false)]
	public void WorkingPlan_StrictNestedStepsNeverAcceptCommands(string state, bool extra, bool expected)
	{
		var run = new NpcEmbodiedProtocol();
		var request = JsonSerializer.Deserialize<JsonElement>(run.Prepare("fixture", "default", 512, "", "",
			[], false, false, "reasoning", workingPlan: true).ToMemory().Span);
		var schema = Function(request, "working_plan");
		var item = Properties(schema).GetProperty("steps").GetProperty("items");
		Assert.IsFalse(item.GetProperty("additionalProperties").GetBoolean());
		Assert.AreEqual(4, item.GetProperty("required").GetArrayLength());
		var step = new Dictionary<string, string> { ["task"] = "Look outside", ["state"] = state, ["observation"] = "", ["done_when"] = "I can see the weather." };
		if (extra) step["command"] = "north";
		var reply = Reply("work", "working_plan", new { ticket = Ticket(schema), operation = "replace", id = "new", state = "active", priority = 5, links = Array.Empty<string>(), duty = "",
			objective = "Check the weather", steps = new[] { step }, considerations = Array.Empty<string>(),
			delegation = "", return_when = "", review_minutes = 0 });
		Assert.AreEqual(expected, run.Consume(reply) is not null);
		Assert.IsNull(run.Consume(reply));
	}

	[TestMethod]
	public void PlanReviewContext_HigherHorizonsAreAbsentFromLowerTierPayloads()
	{
		var intent = new NpcEmbodiedIntentEffect(Mock.Of<ICharacter>(), 31);
		var appraisal = JsonSerializer.SerializeToElement(NpcAgentRuntime.PlanView("appraisal", intent));
		var routine = JsonSerializer.SerializeToElement(NpcAgentRuntime.PlanView("routine", intent));
		var reasoning = JsonSerializer.SerializeToElement(NpcAgentRuntime.PlanView("reasoning", intent));
		CollectionAssert.AreEquivalent(new[] { "immediate" }, appraisal.EnumerateObject().Select(x => x.Name).ToArray());
		CollectionAssert.AreEquivalent(new[] { "immediate", "short_term" }, routine.EnumerateObject().Select(x => x.Name).ToArray());
		CollectionAssert.AreEquivalent(new[] { "immediate", "short_term", "long_term" }, reasoning.EnumerateObject().Select(x => x.Name).ToArray());
	}

	[TestMethod]
	public void DrySpring_RemembersOnlyAnExaminedLocalSourceAcrossReload()
	{
		var places = new NpcResourceRecollections();
		var now = DateTime.UtcNow;
		places.Observe(2, "Hollow", "water source", "spring", true, 4, now, 77);
		Assert.IsFalse(places.CheckWater(1, 77, true, now)); // Blocked on the way there.
		Assert.IsFalse(places.CheckWater(2, 78, true, now)); // Different physical source.
		Assert.IsTrue(places.CheckWater(2, 77, true, now));
		var reloaded = new NpcResourceRecollections();
		reloaded.Load(places.Save());
		var site = reloaded.Recall([2], 4, now).Single();
		Assert.IsTrue(site.Dry);
		Assert.IsFalse(site.Missing);
		Assert.AreEqual(1, site.Uses);
		Assert.IsTrue(reloaded.CheckWater(2, 77, false, now));
		Assert.IsFalse(reloaded.Recall([2], 4, now).Single().Dry);
	}

	[TestMethod]
	public void HuntingTools_EnumerateOnlyCurrentTargetAndAllowExplicitAbandonment()
	{
		var run = new NpcEmbodiedProtocol();
		var request = JsonSerializer.Deserialize<JsonElement>(run.Prepare("fixture", "default", 128, "remit", "scene",
			["hunt", "abandon_hunt"], false, false, "routine",
			targetChoices: name => name == "hunt" ? ["scene-7"] : null).ToMemory().Span);
		var hunt = Function(request, "hunt");
		var choices = Properties(hunt).GetProperty("target").GetProperty("enum");
		CollectionAssert.AreEqual(new[] { "scene-7" }, choices.EnumerateArray().Select(x => x.GetString()).ToArray());
		Assert.AreEqual(1, Properties(Function(request, "abandon_hunt")).EnumerateObject().Count());
		Assert.IsTrue(NpcEmbodiedTools.IsRoutineTool("hunt"));
		Assert.IsTrue(NpcEmbodiedTools.IsRoutineTool("abandon_hunt"));
	}

	private static JsonElement Prepare(NpcEmbodiedProtocol protocol, params string[] tools) =>
		JsonSerializer.Deserialize<JsonElement>(protocol.Prepare("fixture", "default", 128, "remit", "room", tools, false, false).ToMemory().Span);

	private static JsonElement PrepareTier(NpcEmbodiedProtocol protocol, string level, string[] tools, string[]? moods = null) =>
		JsonSerializer.Deserialize<JsonElement>(protocol.Prepare("fixture", "default", 128, "remit", "room",
			tools, false, false, level, moods).ToMemory().Span);

	private static JsonElement Function(JsonElement request, string name) =>
		request.GetProperty("tools").EnumerateArray().Single(x => x.GetProperty("name").GetString() == name);

	private static string Ticket(JsonElement function) => function.GetProperty("parameters").GetProperty("properties")
		.GetProperty("ticket").GetProperty("enum")[0].GetString()!;

	private static JsonElement Properties(JsonElement function) =>
		function.GetProperty("parameters").GetProperty("properties");

	private static JsonElement Reply(string id, string name, object args, string status = "completed") =>
		JsonSerializer.SerializeToElement(new { status, output = new[] { new { type = "function_call", name, call_id = id,
			arguments = JsonSerializer.Serialize(args) } } });

	[TestMethod]
	[DataRow("move", "North", false)]
	[DataRow("eat", "scene-4", false)]
	[DataRow("move", "scene-5", true)]
	public void MovementAndFoodSchemas_OnlyAcceptHandlesFromThisObservation(string tool, string target, bool allowed)
	{
		var protocol = new NpcEmbodiedProtocol();
		var request = JsonSerializer.Deserialize<JsonElement>(protocol.Prepare("fixture", "default", 128, "", "",
			["move", "eat"], false, false, "routine", targetChoices: name => name switch
			{
				"move" => ["scene-4", "scene-5"], "eat" => ["scene-6"], _ => null
			}).ToMemory().Span);
		var call = Function(request, tool);
		var result = protocol.Consume(Reply("choice", tool, new { ticket = Ticket(call), target }));
		Assert.AreEqual(allowed, result is not null);
	}

	[TestMethod]
	public void AdvocateSubmission_UsesAnOfferedChargeAndNeverAcceptsAModelChosenSideOrStrength()
	{
		var run = new NpcEmbodiedProtocol();
		JsonElement Submit(string handle, bool extra)
		{
			var request = JsonSerializer.Deserialize<JsonElement>(run.Prepare("fixture", "default", 128, "", "",
				["advocate_argue"], false, false, "reasoning", targetChoices: _ => ["assigned-a1"]).ToMemory().Span);
			var args = new Dictionary<string, string> { ["ticket"] = Ticket(Function(request, "advocate_argue")),
				["text"] = "The report identifies my client.", ["target"] = handle, ["goal"] = "", ["next_step"] = "" };
			if (extra) { args["side"] = "prosecution"; args["strength"] = "major pass"; }
			return Reply("presentation", "advocate_argue", args);
		}
		Assert.IsNull(run.Consume(Submit("another-hearing", false)));
		Assert.IsNull(run.Consume(Submit("assigned-a1", true)));
		Assert.IsNotNull(run.Consume(Submit("assigned-a1", false)));
		Assert.IsNull(run.Consume(Submit("assigned-a1", false)));
	}

	[TestMethod]
	public void CourtRulings_RequireAnOfferedChargeAndFindingAndRejectDuplicateCalls()
	{
		var run = new NpcEmbodiedProtocol();
		JsonElement Ruling(string charge, string finding)
		{
			var request = JsonSerializer.Deserialize<JsonElement>(run.Prepare("fixture", "default", 128, "", "",
				["court_rule"], false, false, "reasoning", targetChoices: name => name == "court_rule" ? ["bench-c2"] : null).ToMemory().Span);
			return Reply("ruling", "court_rule", new
			{
				ticket = Ticket(Function(request, "court_rule")), target = charge, finding, reason = "Neither witness identified the property.",
				goal = "Hear the charges.", next_step = "Call the next charge."
			});
		}
		Assert.IsNull(run.Consume(Ruling("last-turn-c2", "acquit")));
		Assert.IsNull(run.Consume(Ruling("bench-c2", "imprison")));
		Assert.IsNotNull(run.Consume(Ruling("bench-c2", "acquit")));
		Assert.IsNull(run.Consume(Ruling("bench-c2", "acquit")));
		var routine = PrepareTier(new(), "routine", ["court_docket", "court_summon", "court_rule", "court_sentence"]);
		Assert.IsFalse(routine.GetProperty("tools").EnumerateArray().Any(t => t.GetProperty("name").GetString()!.StartsWith("court_")));
	}

	[TestMethod]
	public void CombatTools_OnlyConsumeKnownStancesAndRequireExplicitTargetHandles()
	{
		var run = new NpcEmbodiedProtocol();
		var native = PrepareTier(run, "routine", ["combat_status", "list_strategies", "set_strategy", "switch_target"]);
		Assert.HasCount(1, Properties(Function(native, "combat_status")).EnumerateObject().ToArray());
		var set = Function(native, "set_strategy");
		Assert.IsNull(run.Consume(Reply("stance", "set_strategy", new { ticket = Ticket(set), strategy = "edit profile" })));
		var target = Function(PrepareTier(run, "routine", ["switch_target"]), "switch_target");
		Assert.IsNotNull(run.Consume(Reply("switch", "switch_target", new { ticket = Ticket(target), target = "scene-handle" })));
	}

	[TestMethod]
	public void MemoryTools_DiscoveryRoundTripThenScopedQueryAndImpression()
	{
		var run = new NpcEmbodiedProtocol();
		string[] available = ["speak","wait","recall_memory","remember_impression"];
		var discovery = PrepareTier(run, "reasoning", available);
		var discover = Function(discovery, "discover");
		var load = run.Consume(Reply("load", "discover", new { ticket = Ticket(discover), group = "memory" }));
		Assert.IsNotNull(load);
		run.Complete(load, "Loaded memory.");
		var recall = Function(PrepareTier(run, "reasoning", available), "recall_memory");
		var search = run.Consume(Reply("search", "recall_memory", new { ticket = Ticket(recall), query = "lantern" }));
		Assert.IsNotNull(search);
		run.Complete(search, "A past exchange with this visitor.");
		var reflect = Function(PrepareTier(run, "reasoning", ["wait","remember_impression"]), "remember_impression");
		Assert.IsNotNull(run.Consume(Reply("impression", "remember_impression", new { ticket = Ticket(reflect),
			reference = "m1", impression = "I feel comfortable lending to them again." })));
		var routine = PrepareTier(new(), "routine", available);
		Assert.IsFalse(routine.GetProperty("tools").EnumerateArray().Any(x =>
			x.GetProperty("name").GetString() is "recall_memory" or "remember_impression"));
	}

	[TestMethod]
	public void Appraisal_ExposesOnlyBoundedRoutingAndMoodFields()
	{
		var run = new NpcEmbodiedProtocol();
		var request = PrepareTier(run, "appraisal", ["move", "speak"], ["composed", "alert"]);
		var tools = request.GetProperty("tools").EnumerateArray().ToArray();
		Assert.AreEqual(1, tools.Length);
		Assert.AreEqual("appraise", tools[0].GetProperty("name").GetString());
		var fields = Properties(tools[0]);
		CollectionAssert.AreEquivalent(new[] { "ticket", "route", "mood", "delta", "reason" },
			fields.EnumerateObject().Select(x => x.Name).ToArray());
		CollectionAssert.AreEquivalent(new[] { "keep", "composed", "alert" },
			fields.GetProperty("mood").GetProperty("enum").EnumerateArray().Select(x => x.GetString()!).ToArray());

		var call = run.Consume(Reply("appraisal", "appraise", new
		{
			ticket = Ticket(tools[0]), route = "routine", mood = "alert", delta = 1, reason = "A visitor entered the classroom."
		}));
		Assert.IsNotNull(call);
		Assert.IsNull(run.Consume(Reply("wrong-level", "move", new { ticket = Ticket(tools[0]), target = "exit" })));
	}

	[TestMethod]
	public void Appraisal_ValidDecisionSurvivesALongRationale()
	{
		var run = new NpcEmbodiedProtocol();
		var appraise = Function(PrepareTier(run, "appraisal", [], ["wary"]), "appraise");
		var prefix = new string('a', 239);
		var choice = run.Consume(Reply("appraisal", "appraise", new
		{
			ticket = Ticket(appraise), route = "routine", mood = "wary", delta = 0, reason = prefix + "🐾 more"
		}));
		Assert.IsNotNull(choice);
		Assert.AreEqual(prefix, choice.BriefReason);
	}

	[TestMethod]
	public void Appraisal_RejectsMoodIntensityOutsideOneStepBounds()
	{
		var run = new NpcEmbodiedProtocol();
		var appraise = Function(PrepareTier(run, "appraisal", []), "appraise");
		var response = Reply("too-strong", "appraise", new
		{
			ticket = Ticket(appraise), route = "reasoning", mood = "alert", delta = 2, reason = "A threat."
		});
		Assert.IsNull(run.Consume(response));
	}

	[TestMethod]
	public void Routine_SeparatesOrdinaryActionsFromScopedPlanEdits()
	{
		var run = new NpcEmbodiedProtocol();
		var request = PrepareTier(run, "routine", ["inspect", "move", "speak", "emote", "wait"]);
		var speak = Function(request, "speak");
		CollectionAssert.AreEquivalent(new[] { "ticket", "text" },
			Properties(speak).EnumerateObject().Select(x => x.Name).ToArray());
		var wait = Function(request, "wait");
		CollectionAssert.AreEquivalent(new[] { "ticket" },
			Properties(wait).EnumerateObject().Select(x => x.Name).ToArray());
		var inspect = Function(request, "inspect");
		CollectionAssert.AreEquivalent(new[] { "ticket", "target" },
			Properties(inspect).EnumerateObject().Select(x => x.Name).ToArray());
		Assert.IsTrue(request.GetProperty("tools").EnumerateArray().Any(x => x.GetProperty("name").GetString() == "escalate"));
		var plan = Function(request, "plan");
		CollectionAssert.AreEquivalent(new[] { "ticket", "next_step" }, Properties(plan).EnumerateObject().Select(x => x.Name).ToArray());
		Assert.IsNull(run.Consume(Reply("overreach", "plan", new { ticket = Ticket(plan), next_step = "Look east", goal = "Take over the range" })));
	}

	[TestMethod]
	public void DisabledReasoningIsAbsentFromAppraisalRoutesAndRoutineTools()
	{
		var run = new NpcEmbodiedProtocol();
		using var appraisal = JsonDocument.Parse(run.Prepare("model", "none", 128, "notice", "entry", ["appraise"],
			false, false, "appraisal", reasoningEnabled: false).ToMemory());
		var routes = Properties(Function(appraisal.RootElement, "appraise")).GetProperty("route").GetProperty("enum");
		CollectionAssert.AreEquivalent(new[] { "drop", "routine", "review_routine" }, routes.EnumerateArray().Select(x => x.GetString()).ToArray());
		using var routine = JsonDocument.Parse(run.Prepare("model", "none", 128, "act", "hungry", ["eat", "wait"],
			false, false, "routine", reasoningEnabled: false).ToMemory());
		CollectionAssert.AreEquivalent(new[] { "eat", "wait", "plan" }, routine.RootElement.GetProperty("tools").EnumerateArray()
			.Select(x => x.GetProperty("name").GetString()).ToArray());
		var plan = Function(routine.RootElement, "plan");
		CollectionAssert.AreEquivalent(new[] { "ticket", "next_step", "goal" }, Properties(plan).EnumerateObject().Select(x => x.Name).ToArray());
		var response = Reply("trial", "plan", new { ticket = Ticket(plan), next_step = "Look farther east", goal = "Find reliable water" });
		Assert.IsNotNull(run.Consume(response));
		Assert.IsNull(run.Consume(response));
	}

	[TestMethod]
	public void SceneChoices_RestrictBothPosturesAndStrategiesOnTheRequestAndOnReceipt()
	{
		var run = new NpcEmbodiedProtocol();
		JsonElement Request(bool positions) => JsonSerializer.Deserialize<JsonElement>(run.Prepare("fixture", "default", 128, "", "",
			["position", "set_strategy"], false, false, "routine",
			targetChoices: name => name == "position" ? ["room"] : null,
			argumentChoices: name => name == "set_strategy" ? ["defend"] : positions ? ["lie"] : []).ToMemory().Span);

		var first = Request(true);
		var position = Function(first, "position");
		var stance = Function(first, "set_strategy");
		Assert.AreEqual("lie", Properties(position).GetProperty("posture").GetProperty("enum").EnumerateArray().Single().GetString());
		Assert.AreEqual("defend", Properties(stance).GetProperty("strategy").GetProperty("enum").EnumerateArray().Single().GetString());
		Assert.IsNull(run.Consume(Reply("rest", "position", new { ticket = Ticket(position), posture = "sit", target = "room" })));
		var second = Request(false);
		Assert.IsFalse(second.GetProperty("tools").EnumerateArray().Any(x => x.GetProperty("name").GetString() == "position"));
		stance = Function(second, "set_strategy");
		Assert.IsNull(run.Consume(Reply("change", "set_strategy", new { ticket = Ticket(stance), strategy = "standard" })));
		stance = Function(Request(false), "set_strategy");
		Assert.IsNotNull(run.Consume(Reply("choose", "set_strategy", new { ticket = Ticket(stance), strategy = "defend" })));
	}

	[TestMethod]
	public void TerritorialRoutineAcceptsScopedPostureAndRejectsUnadvertisedOrInvalidActions()
	{
		var run = new NpcEmbodiedProtocol();
		var request = PrepareTier(run, "routine", ["position", "watch", "stop_watching"]);
		var position = Function(request, "position");
		Assert.IsNull(run.Consume(Reply("jump", "position", new { ticket = Ticket(position), posture = "fly", target = "room" })));
		position = Function(PrepareTier(run, "routine", ["position"]), "position");
		Assert.IsNotNull(run.Consume(Reply("rest", "position", new { ticket = Ticket(position), posture = "lie", target = "room" })));
		var watch = Function(PrepareTier(run, "routine", ["watch"]), "watch");
		Assert.IsNull(run.Consume(Reply("cancel", "stop_watching", new { ticket = Ticket(watch) })));
		var stop = Function(PrepareTier(new NpcEmbodiedProtocol(), "routine", ["stop_watching"]), "stop_watching");
		CollectionAssert.AreEquivalent(new[] { "ticket" }, Properties(stop).EnumerateObject().Select(x => x.Name).ToArray());
	}

	[TestMethod]
	public void StudyTool_IsTypedAndOnlyUsesTheCurrentOfferedTarget()
	{
		var run = new NpcEmbodiedProtocol();
		var request = PrepareTier(run, "routine", ["study"]);
		var study = Function(request, "study");
		var fields = Properties(study);
		CollectionAssert.AreEquivalent(new[] { "ticket", "target", "decision" },
			fields.EnumerateObject().Select(x => x.Name).ToArray());
		CollectionAssert.AreEquivalent(new[] { "accept", "decline" },
			fields.GetProperty("decision").GetProperty("enum").EnumerateArray().Select(x => x.GetString()).ToArray());

		var response = Reply("study-accept", "study", new
		{
			ticket = Ticket(study), target = "fresh-offer-handle", decision = "accept"
		});
		var call = run.Consume(response);
		Assert.IsNotNull(call);
		Assert.AreEqual("study", call.Name);
		Assert.AreEqual("fresh-offer-handle", call.Args.GetProperty("target").GetString());
		Assert.AreEqual("accept", call.Args.GetProperty("decision").GetString());

		var declined = new NpcEmbodiedProtocol();
		var declineTool = Function(PrepareTier(declined, "reasoning", ["study"]), "study");
		Assert.IsNull(declined.Consume(Reply("study-invalid", "study", new
		{
			ticket = Ticket(declineTool), target = "fresh-offer-handle", decision = "teach"
		})));
	}

	[TestMethod]
	public void RoutineInspectionCarriesPrivateObservationOnlyIntoTheSameTurn()
	{
		var run = new NpcEmbodiedProtocol();
		var inspect = Function(PrepareTier(run, "routine", ["inspect"]), "inspect");
		var call = run.Consume(Reply("inspect-held", "inspect", new { ticket = Ticket(inspect), target = "held" }));
		Assert.IsNotNull(call);
		const string detail = "The chalk wrapper bears the registrar's seal.";
		run.Complete(call, detail);
		var next = PrepareTier(run, "routine", ["wait", "emote"]);
		Assert.IsTrue(next.GetProperty("input").EnumerateArray().Any(x => x.TryGetProperty("output", out var output) && output.GetString() == detail));
		Assert.AreEqual("inspect completed", NpcAgentRuntime.ReceiptAfterTool("inspect", NpcToolOutcome.Success(detail), ""));
	}

	[TestMethod]
	public void AmbientCallsLeaveCapacityUnderBothSharedAndLevelLimits()
	{
		Assert.AreEqual(19, NpcAgentRuntime.HourlyAllowance(20, true));
		Assert.AreEqual(1, NpcAgentRuntime.HourlyAllowance(2, true));
		Assert.AreEqual(2, NpcAgentRuntime.HourlyAllowance(2, false));
		Assert.AreEqual(1, NpcAgentRuntime.HourlyAllowance(1, true));
	}

	[TestMethod]
	public void Reasoning_OffersExplicitPlanToolWithBoundedFields()
	{
		var run = new NpcEmbodiedProtocol();
		var request = PrepareTier(run, "reasoning", ["speak", "wait"]);
		var plan = Function(request, "plan");
		CollectionAssert.AreEquivalent(
			new[] { "ticket", "goal", "next_step", "instruction", "medium_goal", "interpretation" },
			Properties(plan).EnumerateObject().Select(x => x.Name).ToArray());
		var args = new
		{
			ticket = Ticket(plan), goal = "[clear]", next_step = "", instruction = "Help students.",
			medium_goal = "", interpretation = "The student needs directions."
		};
		Assert.IsNotNull(run.Consume(Reply("revise-plan", "plan", args)));
	}

	[TestMethod]
	public void Registry_AllBuilderCapabilitiesHaveStrictSchemasAndMatchingLevelAuthority()
	{
		var names = NpcCapabilityRegistry.All.Select(x => x.Name).ToArray();
		Assert.AreEqual(names.Length, names.Distinct(StringComparer.OrdinalIgnoreCase).Count());
		foreach (var tool in NpcCapabilityRegistry.All.Where(x => x.Configurable))
		{
			Assert.IsFalse(string.IsNullOrWhiteSpace(tool.Group), tool.Name);
			Assert.IsFalse(string.IsNullOrWhiteSpace(tool.Description), tool.Name);
			Assert.AreEqual(tool.Handler == NpcToolHandler.Native, tool.Native is not null, tool.Name);
			if (tool.Native?.Reconciles is not null) Assert.AreEqual(NpcToolEffect.Read, tool.Effect);
			foreach (var tier in new[] { "legacy", "routine", "reasoning", "appraisal" })
			{
				var protocol = new NpcEmbodiedProtocol();
				var request = JsonSerializer.Deserialize<JsonElement>(protocol.Prepare("fixture", "default", 128, "", "",
					[tool.Name], false, false, tier, targetChoices: _ => ["here"],
					workingPlan: tool.Handler == NpcToolHandler.Relationship).ToMemory().Span);
				var functions = request.GetProperty("tools").EnumerateArray().ToArray();
				var offered = functions.Any(x => x.GetProperty("name").GetString() == tool.Name);
				Assert.AreEqual(tool.Supports(tier), offered, $"{tool.Name} in {tier}");
				if (!offered) continue;
				var function = Function(request, tool.Name);
				Assert.IsTrue(function.GetProperty("strict").GetBoolean());
				var parameters = function.GetProperty("parameters");
				Assert.IsFalse(parameters.GetProperty("additionalProperties").GetBoolean());
				var fields = Properties(function);
				CollectionAssert.AreEquivalent(fields.EnumerateObject().Select(x => x.Name).ToArray(),
					parameters.GetProperty("required").EnumerateArray().Select(x => x.GetString()).ToArray());
				var scoped = tool.Native?.Targets is not null || tool.Handler is NpcToolHandler.Relationship or NpcToolHandler.Belief;
				Assert.AreEqual(scoped, fields.TryGetProperty("target", out var target), tool.Name);
				if (scoped) Assert.AreEqual("here", target.GetProperty("enum")[0].GetString());
				if (tool.Native?.Argument is { } argument) Assert.IsTrue(fields.TryGetProperty(argument, out _), tool.Name);
			}
		}
	}

	[TestMethod]
	public void Registry_PatrolDiscoveryOnlyLoadsCurrentToolsAndExtractsTypedCompletion()
	{
		var protocol = new NpcEmbodiedProtocol();
		var initial = PrepareTier(protocol, "reasoning", ["patrol_status", "patrol_muster", "get", "wait"]);
		var load = Function(initial, "discover");
		var call = protocol.Consume(Reply("load", "discover", new { ticket = Ticket(load), group = "patrol" }));
		Assert.IsNotNull(call);
		protocol.Complete(call, "Loaded patrol");
		var next = PrepareTier(protocol, "reasoning", ["patrol_status", "patrol_finish", "get", "wait"]);
		Assert.IsFalse(next.GetProperty("tools").EnumerateArray().Any(x =>
			x.GetProperty("name").GetString() is "patrol_muster" or "get"));
		var finish = Function(next, "patrol_finish");
		var accepted = protocol.Consume(Reply("end", "patrol_finish", new
		{
			ticket = Ticket(finish), outcome = "abort", reason = "Missing recruit.", goal = "", next_step = ""
		}));
		Assert.IsNotNull(accepted);
		Assert.AreEqual(NpcToolEffect.World, accepted.Capability.Effect);
		Assert.AreEqual(new NpcActionInput("", "abort", "Missing recruit."),
			NpcActionInput.Read(accepted.Capability.Native!, accepted.Args));
		Assert.IsTrue(NpcAgentRuntime.CanReconcileAction("patrol_status", "Unconfirmed patrol_finish."));
		Assert.IsFalse(NpcAgentRuntime.CanReconcileAction("patrol_status", "Unconfirmed give."));
	}

	[TestMethod]
	public void Discovery_OneObjectsRequestCoversTheDoorAcrossChangesOfState()
	{
		var run = new NpcEmbodiedProtocol();
		var first = Prepare(run, "wait", "move", "unlock", "knock", "open", "light");
		var load = run.Consume(Reply("group", "discover", new { ticket = Ticket(Function(first, "discover")), group = "objects" }));
		Assert.IsNotNull(load);
		run.Complete(load, "Loaded objects.");
		var next = Prepare(run, "wait", "move", "unlock", "open", "light");
		Assert.IsNotNull(Function(next, "open"));
		var turn = run.Consume(Reply("turn", "unlock", new { ticket = Ticket(Function(next, "unlock")), goal = "take the visitor home",
			next_step = "open the way", target = "exit_1" }));
		Assert.IsNotNull(turn);
		run.Complete(turn, "You released one lock.");
		var after = Prepare(run, "wait", "move", "open", "light");
		Assert.IsNotNull(Function(after, "open"));
		Assert.IsFalse(after.GetProperty("tools").EnumerateArray().Any(x =>
			x.GetProperty("name").GetString() is "unlock" or "lock" or "knock" or "light"));
	}

	[TestMethod]
	public void Discovery_LoadsOnlyPermittedCurrentlyApplicableSchemasAndReturnsRealOutcome()
	{
		var run = new NpcEmbodiedProtocol();
		string[] available = ["inspect", "move", "get", "open", "wait"];
		var first = Prepare(run, available);
		var discover = Function(first, "discover");
		Assert.IsFalse(first.GetProperty("tools").EnumerateArray().Any(x => x.GetProperty("name").GetString() == "get"));
		var load = Reply("a", "discover", new { ticket = Ticket(discover), group = "objects" });
		var call = run.Consume(load)!;
		Assert.IsNotNull(call);
		run.Complete(call, "Objects loaded");
		var second = Prepare(run, available);
		Assert.AreEqual("a", second.GetProperty("input")[2].GetProperty("call_id").GetString());
		var attempt = run.Consume(Reply("b", "open", new { ticket = Ticket(Function(second, "open")), goal = "prepare",
			next_step = "fetch supplies", target = "item_1" }))!;
		run.Complete(attempt, "The cupboard is locked.");
		var third = Prepare(run, "wait");
		Assert.IsTrue(third.GetProperty("input").EnumerateArray().Any(x => x.TryGetProperty("output", out var o) &&
			o.GetString() == "The cupboard is locked."));
		Assert.AreEqual(1, third.GetProperty("tools").GetArrayLength());
	}

	[TestMethod]
	public void Response_CannotReplayAcrossTurnsRestartOrAfterAnIncompleteResponse()
	{
		var run = new NpcEmbodiedProtocol();
		var ticket = Ticket(Function(Prepare(run, "get"), "get"));
		var args = new { ticket, goal = "obtain supplies", next_step = "inspect", target = "item_1" };
		var response = Reply("one", "get", args);
		var action = run.Consume(response)!;
		Assert.IsNotNull(action);
		Assert.IsNull(run.Consume(response));
		run.Complete(action, "Acquired chalk");
		var secondTicket = Ticket(Function(Prepare(run, "get"), "get"));
		Assert.IsNull(run.Consume(Reply("one", "get", args with { ticket = secondTicket })));
		var afterReload = new NpcEmbodiedProtocol();
		Prepare(afterReload, "get");
		Assert.IsNull(afterReload.Consume(response));
		var third = Ticket(Function(Prepare(afterReload, "get"), "get"));
		Assert.IsNull(afterReload.Consume(Reply("two", "get", args with { ticket = third }, "incomplete")));
	}

	[TestMethod]
	public void ParallelMutationResponseIsRejectedInFull()
	{
		var run = new NpcEmbodiedProtocol();
		var ticket = Ticket(Function(Prepare(run, "get"), "get"));
		var fields = new { ticket, goal = "prepare", next_step = "fetch chalk", target = "observed-item" };
		var first = Reply("a", "get", fields).GetProperty("output")[0];
		var second = Reply("b", "get", fields).GetProperty("output")[0];
		var parallel = JsonSerializer.SerializeToElement(new { status = "completed", output = new[] { first, second } });
		Assert.IsNull(run.Consume(parallel));
		Assert.IsNull(run.Consume(Reply("a", "get", fields)));
	}

	[TestMethod]
	public void LastChoice_AfterEscalationKeepsSpeechButCannotSpendLastCallOnDiscovery()
	{
		string[] tools = ["inspect", "open", "get", "speak", "wait"];
		var run = new NpcEmbodiedProtocol(NpcEmbodiedProtocol.RoundLimit - 1);
		var request = PrepareTier(run, "reasoning", tools);
		Assert.IsFalse(run.CanContinue);
		Assert.IsFalse(request.GetProperty("tools").EnumerateArray().Any(t => t.GetProperty("name").GetString() == "discover"));
		Assert.Contains("Last choice", request.GetProperty("instructions").GetString()!);
		var ticket = Ticket(Function(request, "speak"));
		Assert.IsNull(run.Consume(Reply("load", "discover", new { ticket, group = "senses" })));
	}

	[TestMethod]
	public void ToolDiscoveryAndReadOnlyRequestsSpendTheSameRoundBudget()
	{
		var run = new NpcEmbodiedProtocol();
		string[] allowed = ["inspect", "open", "get", "wait"];
		var request = Prepare(run, allowed);
		var load = run.Consume(Reply("load", "discover", new { ticket = Ticket(Function(request, "discover")), group = "senses" }));
		Assert.IsNotNull(load);
		run.Complete(load, "Loaded senses");
		for (var index = 1; index < NpcEmbodiedProtocol.RoundLimit; index++)
		{
			request = Prepare(run, allowed);
			var inspection = run.Consume(Reply($"look-{index}", "inspect", new
			{
				ticket = Ticket(Function(request, "inspect")), goal = "", next_step = "", target = "room"
			}));
			Assert.IsNotNull(inspection);
			run.Complete(inspection, "Visible room");
		}
		Assert.IsFalse(run.CanContinue);
		Assert.ThrowsExactly<InvalidOperationException>(() => Prepare(run, allowed));
	}

	[TestMethod]
	public void UnknownToolAndUnpermittedGroup_AreRefused()
	{
		var run = new NpcEmbodiedProtocol();
		var first = Prepare(run, "move", "get", "wait", "speak");
		var ticket = Ticket(Function(first, "discover"));
		Assert.IsNull(run.Consume(Reply("1", "discover", new { ticket, group = "integrations" })));
		first = Prepare(run, "wait");
		Assert.IsNull(run.Consume(Reply("2", "move", new { ticket = Ticket(Function(first, "wait")), target = "exit1" })));
	}

	[TestMethod]
	[TestCategory("Integration")]
	public async Task RealResponses_ContinuesAfterAuthorisedToolDiscovery()
	{
		var key = Environment.GetEnvironmentVariable("FUTUREMUD_NPC_PROTOCOL_TEST_KEY");
		if (string.IsNullOrWhiteSpace(key)) Assert.Inconclusive("Requires an explicitly selected OpenAI project.");
		var protocol = new NpcEmbodiedProtocol();
		var adapter = new StorytellerRequestAdapter();
		using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(40));
		const string instructions = "Discover the knowledge group, then call curriculum with query 'charters'. Echo the supplied ticket. Use empty goal and next_step.";
		string[] tools = ["curriculum", "get", "move", "inspect"];
		async Task<NpcEmbodiedProtocol.Call?> Ask()
		{
			var request = protocol.Prepare("gpt-6-luna", "none", 256, instructions, "Synthetic archive", tools, false, false);
			var response = await adapter.SendAsync(key!, request, deadline.Token);
			using var json = JsonDocument.Parse(response.ToMemory());
			return protocol.Consume(json.RootElement);
		}
		var first = await Ask();
		Assert.AreEqual("discover", first?.Name);
		protocol.Complete(first!, "Authorised knowledge tools loaded.");
		Assert.AreEqual("curriculum", (await Ask())?.Name);
	}
}
