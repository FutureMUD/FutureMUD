#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Commands.Modules;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.FutureProg;
using MudSharp.RPG.ScriptedEvents;
using MudSharp.RPG.Stories;
using MySqlConnector;
using Models = MudSharp.Models;

namespace MudSharp_Unit_Tests;

[TestClass]
public class StoryAreaTests
{
	[TestMethod]
	[DataRow(true, "Keep my counsel.", "I kept my counsel.")]
	[DataRow(false, "Abstain.", "You have abstained.")]
	public void Ballot_AbstentionUsesTheRightJournalVoice(bool opinion, string prompt, string journal)
	{
		var plan = Plan() with { Opinion = opinion };
		var ballot = plan.Ballot(1, "Area", 11, Opened, Opened.AddHours(1));
		var answer = ballot.MultipleChoiceQuestions.Single().Answers.Single(a => a.BallotOption == StoryDefinition.Abstain);
		Assert.AreEqual(prompt, answer.DescriptionBeforeChoice);
		Assert.AreEqual(journal, answer.DescriptionAfterChoice);
		Assert.IsTrue(answer.EndsEvent);
	}

	[TestMethod]
	public void OpinionPrelude_ResumesWithoutChoosingAWinnerOrRepeatingEffects()
	{
		var store = Store();
		var calls = new List<string>();
		long id;
		var plan = Plan() with { Opinion = true, PreludeMinutes = 60, VoteMinutes = 30, Developments = [15, 30] };
		using (var db = new FuturemudDatabaseContext(store))
		{
			var arc = Queue(db, 1);
			id = arc.Id;
			StoryProgress.BeginPrelude(db, arc, plan, Opened, calls.Add);
			Assert.AreEqual(StoryProgress.Investigating, arc.Phase);
			StoryProgress.AdvancePrelude(db, arc, plan, Opened.AddMinutes(15), calls.Add);
		}
		using (var db = new FuturemudDatabaseContext(store))
		{
			var arc = db.StoryArcs.Single(x => x.Id == id);
			StoryProgress.AdvancePrelude(db, arc, plan, Opened.AddMinutes(15), calls.Add);
			StoryProgress.AdvancePrelude(db, arc, plan, Opened.AddMinutes(61), calls.Add);
			StoryProgress.Open(db, arc, plan, "Inquiry", new() { [11] = 1 }, Opened.AddMinutes(61));
			Assert.AreEqual(Opened.AddMinutes(60), arc.OpenedUtc);
			Assert.AreEqual(Opened.AddMinutes(90), arc.ClosesUtc);
			StoryProgress.Advance(db, arc, plan, Opened.AddMinutes(90), () => throw new Exception(), calls.Add);
			Assert.AreEqual(StoryProgress.Complete, arc.Phase);
			Assert.AreEqual("opinion", arc.Outcome);
			Assert.IsNull(arc.Tally);
			StoryProgress.Advance(db, arc, plan, Opened.AddHours(3), () => throw new Exception(), calls.Add);
		}
		CollectionAssert.AreEqual(new[] { "start", "step1", "finish" }, calls);
	}

	[TestMethod]
	public void OpinionMissedWindow_DoesNotReopenOrReplayClues()
	{
		using var db = new FuturemudDatabaseContext(Store());
		var arc = Queue(db, 1);
		var plan = Plan() with { Opinion = true, PreludeMinutes = 60, VoteMinutes = 30, Developments = [15] };
		var calls = new List<string>();
		StoryProgress.BeginPrelude(db, arc, plan, Opened, calls.Add);
		StoryProgress.AdvancePrelude(db, arc, plan, Opened.AddHours(2), calls.Add);
		Assert.AreEqual(StoryProgress.Voting, arc.Phase);
		Assert.AreEqual(Opened.AddMinutes(90), arc.ClosesUtc);
		Assert.AreEqual(0, db.ScriptedEvents.Count());
		StoryProgress.Advance(db, arc, plan, Opened.AddHours(2), () => throw new Exception(), calls.Add);
		CollectionAssert.AreEqual(new[] { "start", "finish" }, calls);
	}

	private static readonly DateTime Opened = new(2025, 1, 1, 12, 0, 0, DateTimeKind.Utc);

	private static StoryDefinition Plan() => new(42, "Council", "Choose.", null, 60, 30,
		[new("mills", "Mills", "Recorded.", 120), new("roads", "Roads", "Recorded.", 240)],
		null, null, 7, [15, 90]);

	private static DbContextOptions<FuturemudDatabaseContext> Store() =>
		new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
			.Options;

	private static Models.StoryArc Queue(FuturemudDatabaseContext db, long areaId)
	{
		var arc = new Models.StoryArc
		{
			Definition = JsonSerializer.Serialize(Plan()), StoryAreaId = areaId, Phase = StoryProgress.Queued
		};
		db.StoryArcs.Add(arc);
		db.SaveChanges();
		return arc;
	}

	[TestMethod]
	public void RollAndTallySurviveRestartAndKeepOtherAreasSeparate()
	{
		var options = Store();
		long id;
		using (var db = new FuturemudDatabaseContext(options))
		{
			var first = Queue(db, 1);
			id = first.Id;
			var second = Queue(db, 2);
			var ballots = StoryProgress.Open(db, first, Plan(), "Works", new() { [11] = 1, [12] = 1, [13] = 1, [14] = 1 }, Opened);
			var separate = StoryProgress.Open(db, second, Plan(), "Watch", new() { [11] = 1 }, Opened);
			Assert.AreEqual("Works - Council", ballots[0].Name);
			Assert.AreEqual("Watch - Council", separate.Single().Name);
			void Vote(Models.ScriptedEvent copy, string key, DateTime when)
			{
				var question = copy.MultipleChoiceQuestions.Single();
				question.ChosenAnswer = question.Answers.Single(x => x.BallotOption == key);
				question.VotedUtc = when;
			}

			Vote(ballots[0], "mills", Opened);
			Vote(ballots[1], "roads", Opened.AddMinutes(59));
			Vote(ballots[2], "roads", Opened.AddHours(1));
			Vote(ballots[3], "abstain", Opened.AddMinutes(5));
			Vote(separate.Single(), "roads", Opened);
			db.SaveChanges();
		}

		var steps = new List<string>();
		var restart = Opened.AddDays(3);
		using (var db = new FuturemudDatabaseContext(options))
		{
			var arc = db.StoryArcs.Single(x => x.Id == id);
			void Advance(DateTime now) => StoryProgress.Advance(db, arc, StoryDefinition.Read(arc), now,
				() => "partial", steps.Add);
			Advance(Opened.AddMinutes(59));
			Assert.AreEqual(StoryProgress.Voting, arc.Phase);
			Advance(restart);
			Assert.AreEqual("mills", arc.Winner);
			Assert.AreEqual(restart.AddMinutes(120), arc.EndsUtc);
			Assert.AreEqual(StoryProgress.Voting, db.StoryArcs.Single(x => x.StoryAreaId == 2).Phase);
			Advance(restart.AddMinutes(15));
			Advance(restart.AddMinutes(15));
			Advance(restart.AddMinutes(120));
			Assert.AreEqual("partial", arc.Outcome);
			Assert.AreEqual(StoryProgress.Complete, arc.Phase);
		}

		using var reloaded = new FuturemudDatabaseContext(options);
		var finished = reloaded.StoryArcs.Single(x => x.Id == id);
		StoryProgress.Advance(reloaded, finished, Plan(), restart.AddDays(1), () => "wrong", steps.Add);
		CollectionAssert.AreEqual(new[] { "start", "step1", "finish" }, steps);
		Assert.AreEqual("partial", finished.Outcome);
	}

	[TestMethod]
	public void EmptyRollAndInterruptedEffectRequireAcknowledgementWithoutReplay()
	{
		var options = Store();
		var calls = 0;
		using (var db = new FuturemudDatabaseContext(options))
		{
			var arc = Queue(db, 1);
			StoryProgress.Open(db, arc, Plan(), "Works", [], Opened);
			Assert.ThrowsExactly<InvalidOperationException>(() =>
				StoryProgress.Advance(db, arc, Plan(), Opened.AddHours(1), () => "unused", _ =>
				{
					calls++;
					throw new InvalidOperationException("Stopped after grant");
				}));
		}

		using var restarted = new FuturemudDatabaseContext(options);
		var pending = restarted.StoryArcs.Single();
		Assert.AreEqual(StoryProgress.Starting, pending.Phase);
		Assert.AreEqual("caretaker", pending.Winner);
		Assert.AreEqual(Opened.AddMinutes(90), pending.EndsUtc);
		StoryProgress.Advance(restarted, pending, Plan(), Opened.AddHours(2), () => "unused", _ => calls++);
		Assert.AreEqual(1, calls);
		StoryProgress.Confirm(pending, Opened.AddMinutes(61));
		Assert.AreEqual(StoryProgress.Active, pending.Phase);
		Assert.ThrowsExactly<InvalidOperationException>(() => StoryProgress.Confirm(pending, Opened));
	}

	[TestMethod]
	public void AbstentionDoesNotBeatAnOptionAndUnknownKeysStopSettlement()
	{
		Assert.AreEqual("caretaker", Plan().CountVotes([(1, "abstain")]).Winner);
		Assert.AreEqual("roads", Plan().CountVotes([(1, "abstain"), (2, "roads"), (3, "abstain")]).Winner);
		Assert.ThrowsExactly<InvalidOperationException>(() => Plan().CountVotes([(1, "unknown")]));
	}

	[TestMethod]
	public void WeightedRoll_RestartUsesOriginalInfluenceAndOnlyTimelyResponses()
	{
		var options = Store();
		var roll = new Dictionary<long, int> { [11] = 1, [12] = 2, [13] = 4, [14] = 3 };
		using (var db = new FuturemudDatabaseContext(options))
		{
			var arc = Queue(db, 1);
			var plan = Plan() with { Weighted = true, Electorate = 21 };
			var copies = StoryProgress.Open(db, arc, plan, "Works", roll, Opened);
			Assert.AreEqual(4, copies.Count);
			foreach (var copy in copies)
			{
				var question = copy.MultipleChoiceQuestions.Single();
				var key = copy.CharacterId switch { 12 => "roads", 13 => "abstain", _ => "mills" };
				question.ChosenAnswer = question.Answers.Single(x => x.BallotOption == key);
				question.VotedUtc = copy.CharacterId == 14 ? arc.ClosesUtc : Opened;
			}

			db.SaveChanges();
		}

		roll[12] = 1;
		using var restart = new FuturemudDatabaseContext(options);
		var saved = restart.StoryArcs.Single();
		var frozen = StoryDefinition.Read(saved);
		StoryProgress.Advance(restart, saved, frozen, Opened.AddHours(1), () => "unused", _ => { });
		Assert.AreEqual("roads", saved.Winner);
		var counts = JsonSerializer.Deserialize<Dictionary<string, long>>(saved.Tally!)!;
		Assert.AreEqual(2L, counts["roads"]);
		Assert.AreEqual(1L, counts["mills"]);
		Assert.AreEqual(4L, counts["abstain"]);
		Assert.AreEqual("mills", frozen.CountVotes([(11, "mills"), (12, "mills"), (14, "roads")]).Winner);
		Assert.AreEqual("caretaker", frozen.CountVotes([(13, "abstain")]).Winner);
		Assert.ThrowsExactly<InvalidOperationException>(() => frozen.CountVotes([(15, "mills")]));
	}

	[TestMethod]
	public void Weight_OnlyWholeNonNegativeNumbersAreValid()
	{
		Assert.AreEqual(0, StoryCallbacks.ReadWeight(0m));
		Assert.AreEqual(2, StoryCallbacks.ReadWeight(2m));
		foreach (var value in new object?[] { null, -1m, 1.5m, 2147483648m, true })
		{
			Assert.ThrowsExactly<InvalidOperationException>(() => StoryCallbacks.ReadWeight(value));
		}
	}

	private static Mock<IFuturemud> World()
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		world.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg>());
		return world;
	}

	[TestMethod]
	public void DeadlineExcludesStaleMenusAndLeavesOrdinaryEventsAvailable()
	{
		var world = World();
		var closes = Opened.AddMinutes(60);
		var copy = Plan().Ballot(1, "Works", 5, Opened, closes);
		copy.Id = 20;
		var ballot = new ScriptedEvent(copy, world.Object);
		var ordinary = new ScriptedEvent(new Models.ScriptedEvent
		{
			Id = 21, CharacterId = 5, EarliestDate = Opened, IsReady = true
		}, world.Object);
		var all = new All<IScriptedEvent> { ballot, ordinary };
		world.SetupGet(x => x.ScriptedEvents).Returns(all);
		Assert.AreEqual(2, ScriptedEventAvailability.DueForCharacter(world.Object, 5, utcNow: closes.AddTicks(-1)).Count());
		Assert.AreSame(ordinary, ScriptedEventAvailability.DueForCharacter(world.Object, 5, utcNow: closes).Single());
		var question = ballot.MultipleChoiceQuestions.Single();
		Assert.IsFalse(ballot.TryRecordChoice(5, question, question.Answers.First(), closes));
		Assert.IsFalse(ballot.TryRecordChoice(7, question, question.Answers.First(), Opened));
	}

	[TestMethod]
	public void BuilderFreezesAnswerOrderAndValidatesKeysBeforeQueuing()
	{
		var world = World();
		var template = Plan().Ballot(1, "Works", 5, Opened, Opened.AddHours(1));
		template.IsTemplate = true;
		template.Id = 42;
		template.IsReady = false;
		template.CharacterId = null;
		template.StoryArcId = null;
		template.BallotClosesUtc = null;
		var answers = template.MultipleChoiceQuestions.Single().Answers;
		answers.Remove(answers.Single(x => x.BallotOption == "abstain"));
		answers.First().Id = 2;
		answers.Last().Id = 1;
		var events = new All<IScriptedEvent> { new ScriptedEvent(template, world.Object) };
		world.SetupGet(x => x.ScriptedEvents).Returns(events);
		StoryDefinition Parse(string options) => StorytellerModule.ParseBallot(world.Object,
			new StringStack($"42 60 30 none none none {options}"));
		var plan = Parse("roads 120 mills 60");
		Assert.AreEqual("Roads", plan.Options[0].Before);
		Assert.AreEqual(120, plan.Duration("roads"));
		Assert.ThrowsExactly<InvalidOperationException>(() => Parse("roads 1 ROADS 2"));
		Assert.ThrowsExactly<InvalidOperationException>(() => Parse("abstain 1 mills 2"));
		Assert.ThrowsExactly<InvalidOperationException>(() => Parse("roads 1 mills 2 at 1"));
		Assert.ThrowsExactly<InvalidOperationException>(() => Parse("roads 1"));
		Assert.ThrowsExactly<InvalidOperationException>(() => Parse("roads 1 mills 2 weight none"));
		Assert.ThrowsExactly<InvalidOperationException>(() => Parse("roads 1 mills 2 weight 21"));
		var weight = new Mock<IFutureProg>();
		weight.SetupGet(x => x.Id).Returns(21);
		weight.SetupGet(x => x.Name).Returns("Influence");
		weight.SetupGet(x => x.ReturnType).Returns(ProgVariableTypes.Number);
		weight.Setup(x => x.MatchesParameters(It.IsAny<IEnumerable<ProgVariableTypes>>())).Returns(true);
		world.SetupGet(x => x.FutureProgs).Returns(new All<IFutureProg> { weight.Object });
		var weighted = Parse("roads 1 mills 2 weight 21");
		Assert.IsTrue(weighted.Weighted);
		Assert.AreEqual(21L, weighted.Electorate);
	}

	[TestMethod, TestCategory("Integration"), DoNotParallelize]
	public void MySqlBallotAcceptsOnlyOneTimelyAnswerAcrossIndependentMenus()
	{
		var connection = Environment.GetEnvironmentVariable("FUTUREMUD_STORY_TEST_CONNECTION");
		if (string.IsNullOrEmpty(connection)) Assert.Inconclusive("Requires a disposable local storyarea_snapshot database.");
		var settings = new MySqlConnectionStringBuilder(connection);
		Assert.AreEqual("127.0.0.1", settings.Server);
		Assert.AreEqual("storyarea_snapshot", settings.Database);
		var previous = FMDB.ConnectionString;
		try
		{
			FMDB.ConnectionString = connection;
			using var isolated = FMDB.BeginIsolatedScope();
			using var database = new FMDB();
			var db = FMDB.Context;
			using var transaction = db.Database.BeginTransaction();
			Assert.IsFalse(db.Database.HasPendingModelChanges());
			var area = new Models.StoryArea { Name = "Ballot fixture" };
			db.StoryAreas.Add(area);
			db.SaveChanges();
			var arc = Queue(db, area.Id);
			// The blank schema has no PCs. Scope the synthetic character IDs to this
			// transaction's connection, restoring checks before exercising the vote.
			List<Models.ScriptedEvent> copies;
			db.Database.ExecuteSqlRaw("SET SESSION FOREIGN_KEY_CHECKS = 0");
			try
			{
				copies = StoryProgress.Open(db, arc, Plan(), area.Name, new() { [11] = 1, [12] = 1 }, Opened);
			}
			finally
			{
				db.Database.ExecuteSqlRaw("SET SESSION FOREIGN_KEY_CHECKS = 1");
			}

			var world = World();
			var ballot = new ScriptedEvent(copies[0], world.Object);
			var staleMenu = new ScriptedEvent(copies[0], world.Object);
			var other = new ScriptedEvent(copies[1], world.Object);
			var question = ballot.MultipleChoiceQuestions.Single();
			var foreignAnswer = other.MultipleChoiceQuestions.Single().Answers.First();
			Assert.AreEqual("Mills", question.Answers.First().DescriptionBeforeChoice);
			Assert.IsFalse(ballot.TryRecordChoice(11, question, foreignAnswer, Opened));
			Assert.IsTrue(ballot.TryRecordChoice(11, question, question.Answers.Skip(1).First(), Opened.AddMinutes(59)));
			Assert.IsTrue(question.IsAnswered);
			var staleQuestion = staleMenu.MultipleChoiceQuestions.Single();
			Assert.IsFalse(staleMenu.TryRecordChoice(11, staleQuestion, staleQuestion.Answers.First(), Opened.AddMinutes(59)));
			db.ChangeTracker.Clear();
			var loaded = db.StoryArcs.Single(x => x.Id == arc.Id);
			StoryProgress.Advance(db, loaded, Plan(), Opened.AddHours(1), () => "unused", _ => { });
			Assert.AreEqual("roads", loaded.Winner);
			Assert.AreEqual(Opened.AddMinutes(59), db.ScriptedEventMultipleChoiceQuestions.Single(x => x.Id == question.Id).VotedUtc);
			ExercisePersonalAnswers(db, world.Object);
			ExerciseClockOnBlankWorld(db, world);
			transaction.Rollback();
		}
		finally
		{
			FMDB.ConnectionString = previous;
		}
	}

	private static void ExercisePersonalAnswers(FuturemudDatabaseContext db, IFuturemud world)
	{
		var choice = new Models.ScriptedEventMultipleChoiceQuestion
		{
			DisplayOrder = 1, Question = "Choose a day",
			Answers =
			{
				new Models.ScriptedEventMultipleChoiceQuestionAnswer
					{ DescriptionBeforeChoice = "Today", DescriptionAfterChoice = "Soon" },
				new Models.ScriptedEventMultipleChoiceQuestionAnswer
					{ DescriptionBeforeChoice = "Tomorrow", DescriptionAfterChoice = "Later" }
			}
		};
		var text = new Models.ScriptedEventFreeTextQuestion
			{ DisplayOrder = 2, Question = "Bring a message", Answer = "" };
		var copy = new Models.ScriptedEvent
		{
			Name = "Private invitation", CharacterId = 11, IsReady = true, EarliestDate = Opened,
			MultipleChoiceQuestions = { choice }, FreeTextQuestions = { text }
		};
		db.Database.ExecuteSqlRaw("SET SESSION FOREIGN_KEY_CHECKS = 0");
		try
		{
			db.ScriptedEvents.Add(copy);
			db.SaveChanges();
		}
		finally
		{
			db.Database.ExecuteSqlRaw("SET SESSION FOREIGN_KEY_CHECKS = 1");
		}

		var first = new ScriptedEvent(copy, world);
		var stale = new ScriptedEvent(copy, world);
		var current = first.MultipleChoiceQuestions.Single();
		var previous = stale.MultipleChoiceQuestions.Single();
		Assert.IsFalse(first.TryRecordText(11, first.FreeTextQuestions.Single(), "out of order", Opened));
		Assert.IsTrue(first.TryRecordChoice(11, current, current.Answers.First(), Opened));
		Assert.IsFalse(stale.TryRecordChoice(11, previous, previous.Answers.Last(), Opened));
		db.ChangeTracker.Clear();
		var reloaded = db.ScriptedEvents
			.Include(x => x.FreeTextQuestions)
			.Include(x => x.MultipleChoiceQuestions)
			.ThenInclude(x => x.Answers)
			.Single(x => x.Id == copy.Id);
		var otherClient = new ScriptedEvent(reloaded, world);
		Assert.AreEqual(2, otherClient.MultipleChoiceQuestions.Single().ConsequenceState);
		Assert.AreEqual("Today", otherClient.MultipleChoiceQuestions.Single().ChosenAnswer!.DescriptionBeforeChoice);
		Assert.IsTrue(first.TryRecordText(11, first.FreeTextQuestions.Single(), "From the quay.", Opened));
		Assert.IsFalse(otherClient.TryRecordText(11, otherClient.FreeTextQuestions.Single(), "Stale draft.", Opened));
		db.ChangeTracker.Clear();
		var saved = db.ScriptedEventFreeTextQuestions.Single(x => x.Id == text.Id);
		Assert.IsTrue(saved.IsAnswered);
		Assert.AreEqual("From the quay.", saved.Answer);
	}

	private static void ExerciseClockOnBlankWorld(FuturemudDatabaseContext db, Mock<IFuturemud> world)
	{
		var area = new Models.StoryArea { Name = "Automatic sequence", Enabled = true };
		db.StoryAreas.Add(area);
		db.SaveChanges();
		var first = Queue(db, area.Id);
		var second = Queue(db, area.Id);
		var definition = JsonSerializer.Serialize(Plan() with { Effect = null, Developments = [] });
		first.Definition = definition;
		second.Definition = definition;
		db.SaveChanges();
		var schedules = new Queue<ISchedule>();
		var scheduler = new Mock<IScheduler>();
		scheduler.Setup(x => x.AddSchedule(It.IsAny<ISchedule>())).Callback<ISchedule>(schedules.Enqueue);
		world.SetupGet(x => x.Scheduler).Returns(scheduler.Object);
		var clock = new StoryClock(world.Object);
		clock.Start();
		schedules.Dequeue().Fire();
		Assert.AreEqual(StoryProgress.Voting, first.Phase, area.PauseReason);
		Assert.AreEqual(StoryProgress.Queued, second.Phase);
		first.ClosesUtc = Opened;
		db.SaveChanges();
		clock.Tick();
		Assert.AreEqual(StoryProgress.Active, first.Phase, area.PauseReason);
		Assert.AreEqual("caretaker", first.Winner);
		first.EndsUtc = Opened;
		db.SaveChanges();
		clock.Tick();
		Assert.AreEqual(StoryProgress.Complete, first.Phase, area.PauseReason);
		Assert.AreEqual("complete", first.Outcome);
		clock.Tick();
		schedules.Dequeue().Fire();
		Assert.AreEqual(StoryProgress.Voting, second.Phase, area.PauseReason);
	}
}
