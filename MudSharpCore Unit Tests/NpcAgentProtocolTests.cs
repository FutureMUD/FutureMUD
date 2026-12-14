#nullable enable
using System;
using System.Linq;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.NPC.AI;

namespace MudSharp_Unit_Tests;

[TestClass]
public class NpcAgentProtocolTests
{
	private static string[] EncounterText(long ai, long npc, long subject, bool warnings, bool handoffs) =>
		NpcMemorySelection.Rank(NpcAgentStore.ReadMemory(ai, npc, NpcAgentMemoryStore.Character, subject, null),
			"hello", "", warnings, handoffs).Select(x => x.Note.Text).ToArray();

	[TestMethod]
	public void StoredImpression_RequiresCurrentEvidenceFromThisBodyAndVisitor()
	{
		using var db = new InMemoryDatabaseTestScope();
		var limits = new NpcAgentMemoryLimits(4, 4, 240, 4, 1600);
		var now = DateTime.UtcNow;
		var documents = new System.Collections.Generic.Dictionary<long, string>();
		Assert.IsTrue(NpcAgentStore.WriteMemory(1, 10, NpcAgentMemoryStore.Character, 5, "handoff.6", "Given",
			"You gave this visitor the red lantern.", null, limits, now));
		var basis = NpcAgentStore.ReadMemory(1, 10, NpcAgentMemoryStore.Character, 5, documents).Single();
		string Reflect(long body, long subject, string opinion) =>
			NpcAgentStore.RememberImpression(1, body, subject, basis, opinion, documents, limits, now.AddSeconds(1));
		Reflect(11, 5, "A stranger");
		Reflect(10, 6, "A stranger");
		Assert.IsEmpty(NpcAgentStore.ReadMemory(1, 11, NpcAgentMemoryStore.Character, 5, documents));
		Assert.IsEmpty(NpcAgentStore.ReadMemory(1, 10, NpcAgentMemoryStore.Character, 6, documents));
		Reflect(10, 5, "I hope they remember.");
		Reflect(10, 5, "I like this traveller.");
		var opinion = NpcAgentStore.ReadMemory(1, 10, NpcAgentMemoryStore.Character, 5, documents).Single(n => n.Title == "Impression");
		StringAssert.Contains(opinion.Text, "I like this traveller.");
		StringAssert.Contains(opinion.Text, basis.Text);
		Assert.IsTrue(NpcAgentStore.WriteMemory(1, 10, NpcAgentMemoryStore.Character, 5, "handoff.6", "Returned",
			"The visitor returned it.", null, limits, now.AddMinutes(1)));
		StringAssert.Contains(Reflect(10, 5, "They still have it."), "changed");
	}

	[TestMethod]
	public void Recall_LinksARecollectionToTheRecognisedParticipantWithoutDisclosingAnIdOrConflatingGeneralInformation()
	{
		var note = new NpcAgentMemoryNote(47, NpcAgentMemoryStore.Character, 914567, "Encounter",
			"This visitor left.", "", DateTime.UtcNow, NpcAgentRuntime.WarningMemoryKey);
		var match = new NpcRecallMatch(note, "witnessed encounter", "recognised person", 1);
		Assert.IsFalse(match.AppliesTo(null));
		Assert.IsFalse(match.AppliesTo(914568));
		Assert.IsTrue(match.AppliesTo(914567));
		var arriving = JsonSerializer.Serialize(match.Evidence(null, true, false));
		Assert.Contains("same visitor", arriving);
		Assert.DoesNotContain("914567", arriving);
		Assert.Contains("speaker", JsonSerializer.Serialize(match.Evidence(null, false, true)));
		var general = match with { Note = note with { Store = NpcAgentMemoryStore.General, SubjectId = null } };
		Assert.IsTrue(general.AppliesTo(null));
		Assert.AreEqual("general", JsonSerializer.SerializeToElement(general.Evidence(null, true, false)).GetProperty("scope").GetString());
	}

	[TestMethod]
	public void Recall_RanksWitnessAndStatementsOnceAndAllowsEmptySearch()
	{
		var now = DateTime.UtcNow;
		var given = new NpcAgentMemoryNote(1, NpcAgentMemoryStore.Character, 5, "Given", "You gave this visitor a lantern.", "", now, "handoff.5");
		var promise = given with { Id = 2, Title = "Speaker", Text = "I'll return the lantern.", NoteKey = "speech" };
		var curriculum = given with { Id = 3, Store = NpcAgentMemoryStore.General, SubjectId = null, Title = "Public",
			Text = "The next academy class covers geology.", NoteKey = "class" };
		NpcAgentMemoryNote[] notes = [given, promise, curriculum, promise];
		var automatic = NpcMemorySelection.Rank(notes, "hello", "teach geology", false, true);
		CollectionAssert.AreEqual(new long[] { 3, 1 }, automatic.Select(x => x.Note.Id).ToArray());
		Assert.AreEqual("visible item", NpcMemorySelection.Rank([curriculum], "hello", "", false, false,
			visibleItems: "a geology textbook").Single().Reason);
		Assert.IsEmpty(NpcMemorySelection.Rank(notes, "silver", "", false, true, querying: true));
		var recalled = NpcMemorySelection.Rank(notes, "lantern", "", false, true, querying: true);
		Assert.HasCount(2, recalled);
		Assert.AreEqual("what this person said", recalled.Single(x => x.Note.Id == 2).Basis);
		Assert.AreEqual("witnessed exchange", recalled.Single(x => x.Note.Id == 1).Basis);
		Assert.IsEmpty(NpcMemorySelection.Rank([given], "lantern", "", false, false));
	}

	[TestMethod]
	[DataRow("gpt-6-luna", "minimal", false)]
	[DataRow("gpt-6-luna", "none", true)]
	[DataRow("gpt-5-mini", "minimal", true)]
	[DataRow("gpt-5-mini", "none", false)]
	[DataRow("future-model", "DEFAULT", true)]
	[DataRow("future-model", "1", false)]
	public void ModelPolicy_ValidatesNamedEffortBeforeDispatch(string model, string effort, bool supported)
	{
		Assert.AreEqual(supported, NpcAgentProtocol.SupportsEffort(model, effort));
	}

	[TestMethod]
	public void ProviderDefault_OmitsReasoningAndGroundedTeacherCanGreetWithoutPassages()
	{
		using var request = JsonDocument.Parse(NpcAgentProtocol.Request("model", "Default", 128, "role",
			"hello", false, false, false).ToMemory());
		Assert.IsFalse(request.RootElement.TryGetProperty("reasoning", out _));
		const string greeting = """{"action":"speak","kind":"social","text":"Good morning.","sources":[]}""";
		Assert.IsNotNull(NpcAgentProtocol.ReadAnswer(greeting, false, true, [], 200, out _));
	}

	[TestMethod]
	public void AttentionRequest_ReceivesOnlyClassifierSchema()
	{
		var request = NpcAgentProtocol.Request("cheap", "none", 128, "consider", "question", true, true, true);
		using var body = JsonDocument.Parse(request.ToMemory());
		var properties = body.RootElement.GetProperty("text").GetProperty("format")
			.GetProperty("schema").GetProperty("properties");
		CollectionAssert.AreEqual(new[] { "decision" }, properties.EnumerateObject().Select(x => x.Name).ToArray());
		Assert.IsFalse(body.RootElement.TryGetProperty("tools", out _));
		Assert.IsFalse(body.RootElement.GetProperty("store").GetBoolean());
	}

	[TestMethod]
	[DataRow("""{"decision":"interested"}""", true)]
	[DataRow("""{"decision":"ignore"}""", false)]
	[DataRow("""{"decision":"interested","other":true}""", false)]
	[DataRow("""{"decision":"maybe"}""", false)]
	public void Attention_RequiresExactInterestDecision(string json, bool expected) =>
		Assert.AreEqual(expected, NpcAgentProtocol.IsInterested(json));

	[TestMethod]
	public void GroundedAnswer_RequiresCurrentOfferedEvidence()
	{
		const string json = """{"action":"speak","kind":"lore","text":"Year twelve.","sources":["d1p1"]}""";
		Assert.IsNotNull(NpcAgentProtocol.ReadAnswer(json, false, true, ["d1p1"], 200, out _));
		const string spoken = "I think my notes called the shelf D1P1.";
		var recollection = JsonSerializer.Serialize(new { action = "speak", kind = "social", text = spoken, sources = Array.Empty<string>() });
		Assert.AreEqual(spoken, NpcAgentProtocol.ReadAnswer(recollection, false, true, ["d1p1"], 200, out _)?.Text);
		Assert.IsNull(NpcAgentProtocol.ReadAnswer(json, false, true, ["d2p1"], 200, out _));
		Assert.IsNull(NpcAgentProtocol.ReadAnswer(json.Replace("\"d1p1\"", ""), false, true, [], 200, out _));
		Assert.IsNull(NpcAgentProtocol.ReadAnswer(json, false, true, ["d1p1"], 3, out _));
	}

	[TestMethod]
	public void DecisionRequest_OnlyOffersEnabledMemoryStores()
	{
		using var doc = JsonDocument.Parse(NpcAgentProtocol.Request("model", "low", 100, "role", "student",
			false, false, true).ToMemory());
		var stores = doc.RootElement.GetProperty("text").GetProperty("format").GetProperty("schema")
			.GetProperty("properties").GetProperty("memory").GetProperty("enum").EnumerateArray()
			.Select(x => x.GetString()).ToArray();
		CollectionAssert.AreEqual(new[] { "none", "general" }, stores);
	}

	[TestMethod]
	[DataRow("""{"status":"incomplete","output":[]}""")]
	[DataRow("""{"status":"completed","output":[{"type":"message","content":[{"type":"refusal"}]}]}""")]
	[DataRow("""{"status":"completed","output":[{"type":"function_call","name":"anything"}]}""")]
	public void UnsupportedProviderResult_OffersNoAction(string json)
	{
		using var doc = JsonDocument.Parse(json);
		Assert.IsNull(NpcAgentProtocol.Output(doc.RootElement));
	}

	[TestMethod]
	public void LongPassage_SplitsOnRuneBoundary()
	{
		var text = new string('x', 599) + "🎓" + new string('y', 100);
		var chunks = NpcAgentReferences.SplitPassages(text);
		Assert.AreEqual(text, string.Concat(chunks));
		Assert.IsTrue(chunks.All(x => x.Length <= 600 && !char.IsHighSurrogate(x[^1])));
	}

	[TestMethod]
	public void MemoryEvidence_RejectsInferredPreferencesAndOtherSpeakersWords()
	{
		const string heard = "A student says in English with a coastal accent, \n   \"I prefer to study flood\n   dates.\"";
		CollectionAssert.AreEqual(new[] { "I prefer to study flood dates." }, NpcAgentProtocol.MemorySentences(heard, true));
		CollectionAssert.AreEqual(new[] { "Certainly.", "I will teach flood dates tomorrow." },
			NpcAgentProtocol.MemorySentences("Certainly. I will teach flood dates tomorrow.", false));
		Assert.AreEqual(0, NpcAgentProtocol.MemorySentences("A student speaks incomprehensibly.", true).Length);
	}

	[TestMethod]
	public void HandoffRecallRequiresSameKeeperVisitorAndPhysicalItemToRecordAReturn()
	{
		using var database = new InMemoryDatabaseTestScope();
		var limits = new NpcAgentMemoryLimits(4, 2, 240, 8, 1600);
		var now = DateTime.UtcNow;
		string Record(long visitor, long item, bool incoming)
		{
			Assert.IsTrue(NpcAgentStore.RecordHandoff(31, 10, visitor, item, "a brass lantern", incoming, limits, now, out var comparison));
			now = now.AddSeconds(1);
			return comparison;
		}
		Record(100, 45, false);
		Assert.Contains("a different object", Record(100, 46, true));
		Assert.IsTrue(EncounterText(31, 10, 100, warnings: false, handoffs: true).Any(x => x.Contains("different object")));
		Assert.AreEqual("Given", NpcAgentStore.PreviousHandoff(31, 10, 100, "handoff.45"));
		Assert.AreEqual("Received", NpcAgentStore.PreviousHandoff(31, 10, 100, "handoff.46"));
		Assert.IsNull(NpcAgentStore.PreviousHandoff(31, 11, 100, "handoff.45"));
		Assert.Contains("the same object you handed someone else", Record(101, 45, true));
		Assert.AreEqual("Received", NpcAgentStore.PreviousHandoff(31, 10, 101, "handoff.45"));
		Assert.AreEqual("Recovered", NpcAgentStore.PreviousHandoff(31, 10, 100, "handoff.45"));
		Assert.IsTrue(EncounterText(31, 10, 100, warnings: false, handoffs: true).Any(x => x.Contains("through someone else")));
		Record(100, 45, false);
		Assert.Contains("the same object you handed this visitor", Record(100, 45, true));
		Assert.AreEqual("Returned", NpcAgentStore.PreviousHandoff(31, 10, 100, "handoff.45"));
		Assert.AreEqual(2, EncounterText(31, 10, 100, warnings: false, handoffs: true).Length);
		Assert.AreEqual(0, EncounterText(31, 10, 100, warnings: true, handoffs: false).Length);
	}

	[TestMethod]
	public void EncounterRecall_SeparatesVisitorsBodiesAndDialogueWithinTheCharacterMemoryBudget()
	{
		using var database = new InMemoryDatabaseTestScope();
		var limits = new NpcAgentMemoryLimits(4, 2, 240, 8, 1600);
		var now = DateTime.UtcNow;
		void Record(long ai, long owner, long visitor, string key, string text, int seconds)
		{
			Assert.IsTrue(NpcAgentStore.WriteMemory(ai, owner, NpcAgentMemoryStore.Character, visitor,
				key, "Encounter", text, null, limits, now.AddSeconds(seconds)));
		}
		Record(29, 10, 100, NpcAgentRuntime.WarningMemoryKey, "Returned the cache", 0);
		Record(29, 10, 100, "spoken-preference", "Study law", 1);
		Record(30, 10, 100, NpcAgentRuntime.FightMemoryKey, "Other definition", 1);
		Record(29, 20, 100, NpcAgentRuntime.FightMemoryKey, "Other body", 1);
		CollectionAssert.AreEqual(new[] { "Returned the cache" }, EncounterText(29, 10, 100, warnings: true, handoffs: false));
		Assert.IsEmpty(EncounterText(29, 10, 101, warnings: true, handoffs: false));
		Record(29, 10, 100, NpcAgentRuntime.FightMemoryKey, "Fought over cache", 2);
		CollectionAssert.AreEqual(new[] { "Fought over cache" }, EncounterText(29, 10, 100, warnings: true, handoffs: false));
	}

	[TestMethod]
	public void MemoryLimits_ShrinkOfflineInstancesAndRecallOlderRelevantNotes()
	{
		using var database = new InMemoryDatabaseTestScope();
		var limits = new NpcAgentMemoryLimits(4, 2, 240, 8, 1600);
		var start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		string[] subjects = ["astronomy", "history", "geography", "poetry"];
		foreach (var owner in new long[] { 10, 20 })
		{
			for (var i = 0; i < subjects.Length; i++)
				Assert.IsTrue(NpcAgentStore.WriteMemory(1, owner, NpcAgentMemoryStore.General, null,
					subjects[i], "Lesson", subjects[i], null, limits, start.AddMinutes(i)));
			Assert.IsTrue(NpcAgentStore.WriteMemory(1, owner, NpcAgentMemoryStore.Character, 100, "study",
				"Student", "Wants astronomy exercises", null, limits, start));
		}
		var recall = NpcAgentStore.RecallMemory(1, 10, NpcAgentMemoryStore.General, null, 1, query: "astronomy");
		Assert.AreEqual("astronomy", recall.Single().Text);
		Assert.AreEqual(6, NpcAgentStore.TrimDefinition(1, limits with { MaxGeneralNotes = 1 }, NpcAgentMemoryStore.General));
		foreach (var owner in new long[] { 10, 20 })
		{
			Assert.AreEqual("poetry", NpcAgentStore.RecallMemory(1, owner, NpcAgentMemoryStore.General, null, 8).Single().Text);
			Assert.AreEqual(1, NpcAgentStore.RecallMemory(1, owner, NpcAgentMemoryStore.Character, 100, 2).Count);
			Assert.AreEqual(0, NpcAgentStore.RecallMemory(1, owner, NpcAgentMemoryStore.Character, 101, 2).Count);
		}
	}
}
