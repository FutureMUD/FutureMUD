#nullable enable
using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Xml.Linq;
using Moq;
using MudSharp.Character;
using MudSharp.Database;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Effects.Concrete;
using MudSharp.NPC.AI;

namespace MudSharp_Unit_Tests;

[TestClass]
public sealed class NpcAnimalDreamTests
{
	private static readonly DateTime Night = new(2026, 11, 28, 0, 0, 0, DateTimeKind.Utc);
	private static NpcResourceRecollections Journeys()
	{
		var book = new NpcResourceRecollections();
		book.Observe(1, "Reeds", "water source", "spring", true, 4, Night, 87);
		book.CheckWater(1, 87, true, Night);
		book.Cross(1, 2, "east", 8);
		book.Cross(1, 2, "east", 8);
		book.Stopped(2, 3, 9, "south");
		return book;
	}

	[TestMethod]
	public void SleepConsolidatesDuplicateJourneysAndDrySourceWithoutDiscoveringAnotherRoom()
	{
		var book = Journeys();
		var experiences = book.DreamMemories([1, 2], 4, Night).ToArray();
		Assert.HasCount(2, experiences);
		Assert.IsEmpty(book.DreamMemories([1, 2], 0, Night));
		book.CommitDream(experiences.Select(x => (x, true)), () => { });
		var copy = new NpcResourceRecollections();
		copy.Load(book.Save());
		var remembered = copy.Recall([1, 2], 4, Night.AddDays(60)).Single();
		Assert.IsTrue(remembered.Lasting && remembered.Dry);
		Assert.AreEqual(1, remembered.Uses);
		var travel = JsonSerializer.SerializeToElement(copy.ExplorationView(1, [1, 2]));
		Assert.AreEqual(1, travel.GetProperty("lasting_journeys").GetArrayLength());
		Assert.AreEqual(0, travel.GetProperty("recent_travel_oldest_first").GetArrayLength());
		Assert.AreEqual("east", copy.NextDirection(1, 2, [1, 2]));
		Assert.IsNull(copy.NextDirection(2, 3, [1, 2, 3]));
		Assert.IsEmpty(copy.Recall([1, 2], 4, Night.AddDays(91)));
		var forgotten = copy.DreamMemories([1, 2], 4, Night).ToArray();
		copy.CommitDream(forgotten.Select(x => (x, false)), () => { });
		Assert.IsEmpty(copy.DreamMemories([1, 2], 4, Night));
		Assert.AreEqual("east", copy.NextDirection(1, 2, [1, 2]));
		Assert.HasCount(1, copy.DreamMemories([2, 3], 4, Night).ToArray());
	}

	[TestMethod]
	public void FailedCommitRestoresEveryOfferedExperienceAndNewSitesCanDisplaceOldLastingOnes()
	{
		var book = Journeys();
		var before = book.Save()!.ToString();
		var memories = book.DreamMemories([1, 2, 3], 4, Night).ToArray();
		Assert.ThrowsExactly<InvalidOperationException>(() =>
			book.CommitDream(memories.Select(x => (x, false)), () => throw new InvalidOperationException()));
		Assert.AreEqual(before, book.Save()!.ToString());
		book.CommitDream(memories.Select(x => (x, true)), () => { });
		book.Observe(2, "Bank", "water source", "stream", true, 1, Night.AddDays(1), 88);
		Assert.AreEqual(88L, book.Recall([1, 2], 1, Night.AddDays(1)).Single().SourceId);
	}

	[TestMethod]
	public void RememberingJourneysAtCapacityRequiresAnExplicitRelease()
	{
		var book = new NpcResourceRecollections();
		long[] rooms = Enumerable.Range(1, 10).Select(i => (long)i).ToArray();
		for (var i = 1; i <= 8; i++) book.Cross(i, i + 1, "east", i);
		book.CommitDream(book.DreamMemories(rooms, 8, Night).ToArray().Select(x => (x, true)), () => { });
		book.Cross(9, 10, "west", 9);
		var offered = book.DreamMemories(rooms, 8, Night).ToArray();
		var extra = offered.Single(x => !x.Lasting);
		Assert.IsFalse(book.FitsJourneyMemory([(extra, true)]));
		Assert.IsTrue(book.FitsJourneyMemory([(extra, true), (offered.First(x => x.Lasting), false)]));
		Assert.IsEmpty(book.DreamMemories(rooms, 8, Night, journeys: false));
	}

	[TestMethod]
	public void SleepReservationSurvivesLoadingAndEndsWhenBodyWakes()
	{
		var owner = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock }.Object;
		var marker = new NpcAnimalSleepEffect(owner, 29);
		var xml = new XElement("Effect", new XElement("ApplicabilityProg", 0),
			typeof(NpcAnimalSleepEffect).GetMethod("SaveDefinition", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(marker, null));
		var loaded = (NpcAnimalSleepEffect)Activator.CreateInstance(typeof(NpcAnimalSleepEffect),
			BindingFlags.NonPublic | BindingFlags.Instance, null, [xml, owner], null)!;
		Assert.IsTrue(loaded.SavingEffect);
		Assert.AreEqual(29L, loaded.AiId);
		Assert.IsFalse(loaded.ShouldRemove(CharacterState.Sleeping));
		Assert.IsTrue(loaded.ShouldRemove(CharacterState.Awake));
		Assert.IsTrue(loaded.ShouldRemove(CharacterState.Dead));
	}

	[TestMethod]
	public void DreamCanForgetOnlyTheCapturedNoteFromTheSameBodyWithCurrentSourceAccess()
	{
		using var db = new InMemoryDatabaseTestScope();
		var limits = new NpcAgentMemoryLimits(4, 4, 240, 4, 1600);
		var documents = new Dictionary<long, string> { [9] = "original" };
		foreach (var body in new long[] { 10, 11 })
		{
			Assert.IsTrue(NpcAgentStore.WriteMemory(1, body, NpcAgentMemoryStore.Character, 5, "meeting", "Encounter",
				"The visitor left quietly.", null, limits, Night));
			Assert.IsTrue(NpcAgentStore.WriteMemory(1, body, NpcAgentMemoryStore.General, null, "book", "Public",
				"The spring floods in summer.", documents, limits, Night));
		}
		var notes = NpcAgentStore.DreamNotes(1, 10, true, false, documents);
		Assert.HasCount(1, notes);
		Assert.IsEmpty(NpcAgentStore.DreamNotes(1, 10, false, true, new Dictionary<long, string>()));
		Assert.HasCount(1, NpcAgentStore.DreamNotes(1, 10, false, true, documents));
		using (new FMDB())
		{
			Assert.ThrowsExactly<InvalidOperationException>(() => NpcAgentStore.StageDreamDeletions(1, 11, notes));
			NpcAgentStore.StageDreamDeletions(1, 10, notes);
			FMDB.Context.SaveChanges();
		}
		Assert.IsEmpty(NpcAgentStore.DreamNotes(1, 10, true, false, documents));
		Assert.HasCount(2, NpcAgentStore.DreamNotes(1, 11, true, true, documents));
	}

	[TestMethod]
	public void OnlyUniqueOfferedReferencesCanChangeMemory()
	{
		var offered = Journeys().DreamMemories([1, 2], 4, Night).ToArray();
		var choices = NpcAgentRuntime.DreamDecision("""{"retain":["s1"],"forget":["j1"]}""", offered)!;
		Assert.IsTrue(choices["s1"]);
		Assert.IsFalse(choices["j1"]);
		foreach (var invalid in new[] { """{"retain":["s1"],"forget":["s1"]}""",
			"""{"retain":[],"forget":["j2"]}""", """{"retain":["s1","s1"],"forget":[]}""",
			"""{"retain":[],"forget":[],"plan":"wake"}""", """{"forget":[]}""", "invalid" })
			Assert.IsNull(NpcAgentRuntime.DreamDecision(invalid, offered));
		Assert.IsEmpty(NpcAgentRuntime.DreamDecision("""{"retain":[],"forget":[]}""", offered)!);
	}
}
