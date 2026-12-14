#nullable enable

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Database;
using MudSharp.Models;
using MudSharp.NPC.AI;
using MySqlConnector;

namespace MudSharp_Unit_Tests;

[TestClass, DoNotParallelize]
public sealed class NpcAgentAdmissionMySqlTests
{
	[TestMethod, TestCategory("Integration")]
	public async Task Admission_RollbackOvernightFlightConcurrentLastSlotAndSettlementRetry()
	{
		var connection = Environment.GetEnvironmentVariable("FUTUREMUD_NPC_ADMISSION_MYSQL");
		if (string.IsNullOrWhiteSpace(connection))
		{
			Assert.Inconclusive("Requires a disposable NPC schema with empty policy and ledger tables and one primary body.");
		}

		var settings = new MySqlConnectionStringBuilder(connection);
		Assert.IsTrue(settings.Server is "localhost" or "127.0.0.1");
		Assert.IsTrue(settings.Database.StartsWith("npcperf_", StringComparison.Ordinal));
		var previous = FMDB.ConnectionString;
		settings.UseAffectedRows = true;
		FMDB.ConnectionString = settings.ConnectionString;
		try
		{
			await Exercise();
		}
		finally
		{
			FMDB.ConnectionString = previous;
		}
	}

	private static async Task Exercise()
	{
		var now = new DateTime(2026, 12, 14, 0, 1, 0, DateTimeKind.Utc);
		long characterId, instanceId;
		var yesterday = now.Date.AddDays(-1);
		var overnight = new NpcAgentRequestReservation
		{
			DayWindowUtc = yesterday, HourWindowUtc = yesterday.AddHours(23),
			ArtificialIntelligenceId = 1, NpcCharacterId = 2,
			IsInFlight = true, WasSubmitted = true, ReservedInputTokens = 110, ReservedOutputTokens = 20
		};
		using (FMDB.BeginIndependentScope(requireWrites: true))
		using (new FMDB())
		{
			var db = FMDB.Context;
			Assert.IsFalse(db.NpcAgentWorldPolicies.Any(), "The test requires an empty policy table.");
			Assert.IsFalse(db.NpcAgentRequestReservations.Any(), "The test requires an empty ledger.");
			characterId = db.Characters.Select(x => x.Id).Single();
			instanceId = db.CharacterInstances.Where(x => x.CharacterId == characterId && x.IsPrimary)
				.Select(x => x.Id).Single();
			db.NpcAgentWorldPolicies.Add(new MudSharp.Models.NpcAgentWorldPolicy
			{
				Id = 1, IsActive = true, MaxConcurrentRequests = 1, WorldDailyTokenLimit = 130,
				Model = "fixture", StandardModel = "fixture", FeaturedModel = "fixture", AttentionModel = "fixture",
				ReasoningEffort = "low", StandardReasoningEffort = "low",
				FeaturedReasoningEffort = "low", AttentionReasoningEffort = "low"
			});
			db.NpcAgentRequestReservations.Add(overnight);
			db.SaveChanges();
		}

		var original = Snapshots(characterId, instanceId);
		try
		{
			await VerifyAdmissions(now, characterId, instanceId, overnight.Id);
		}
		finally
		{
			// Independent commits are the behaviour under test. Restore just the
			// two effect snapshots and the rows owned by this isolated fixture.
			using (FMDB.BeginIndependentScope(requireWrites: true))
			using (new FMDB())
			{
				var db = FMDB.Context;
				using var tx = db.Database.BeginTransaction();
				db.NpcAgentWorldPolicies.Where(x => x.Id == 1 && x.Model == "fixture").ExecuteDelete();
				db.NpcAgentRequestReservations
					.Where(x => x.Id == overnight.Id || (x.ArtificialIntelligenceId == 1 &&
						x.NpcCharacterId == instanceId && (x.DayWindowUtc == now.Date || x.DayWindowUtc == now.Date.AddDays(1))))
					.ExecuteDelete();
				db.Characters.Where(x => x.Id == characterId)
					.ExecuteUpdate(update => update.SetProperty(x => x.EffectData, original.Character));
				db.CharacterInstances.Where(x => x.Id == instanceId)
					.ExecuteUpdate(update => update.SetProperty(x => x.EffectData, original.Instance));
				tx.Commit();
			}
		}
	}

	private static async Task VerifyAdmissions(DateTime now, long characterId, long instanceId, long overnightId)
	{
		var clock = Mock.Of<TimeProvider>(x => x.GetUtcNow() == new DateTimeOffset(now));
		var request = new NpcAgentStore.RequestAllowance(1, instanceId, false, 110, 20, 2, 1, 130);
		var admissions = new NpcAgentStore.Admissions();
		var deadline = now.AddMinutes(5);
		NpcAgentStore.Admission Submit(NpcAgentStore.RequestAllowance allowance, NpcAgentStore.LevelCharge? level = null,
			DateTime? expires = null, NpcAgentStore.Admissions? writer = null) =>
			(writer ?? admissions).Reserve(new(allowance, level, expires ?? deadline), clock, CancellationToken.None);

		await VerifyWriterIsolation(new(request, null, deadline), clock);
		Assert.AreEqual("World concurrency limit reached", Submit(request).Refusal);
		Assert.IsTrue(NpcAgentStore.SettleReservation(overnightId, 17, 2, true));

		// A failed insert rolls back the prune and the charge together. No worker
		// writes either character snapshot, even after an acknowledged commit.
		var due = now.AddSeconds(-1).AddTicks(7);
		var charge = new NpcAgentStore.LevelCharge("appraisal", 1, default, due, due);
		var old = Snapshots(characterId, instanceId);
		using (FMDB.BeginIndependentScope(requireWrites: true))
		using (new FMDB())
		{
			var db = FMDB.Context;
			db.Database.ExecuteSqlRaw("ALTER TABLE NpcAgentRequestReservations ADD CONSTRAINT CK_NpcAdmissionFixture CHECK (IsAttentionRequest = 0)");
			try
			{
				var rejected = Submit(request with { Attention = true }, charge);
				Assert.IsTrue(rejected.Faulted);
				Assert.IsFalse(rejected.Approved);
				StringAssert.Contains(rejected.Refusal, nameof(DbUpdateException));
			}
			finally
			{
				db.Database.ExecuteSqlRaw("ALTER TABLE NpcAgentRequestReservations DROP CHECK CK_NpcAdmissionFixture");
			}
		}
		Assert.AreEqual(old, Snapshots(characterId, instanceId));
		Assert.AreEqual(overnightId, SingleRow().Id);
		Assert.IsFalse(Submit(request, expires: now.AddSeconds(-1)).Approved);
		Assert.AreEqual(overnightId, SingleRow().Id);

		// Two independent connections compete for the one slot at full daily allowance.
		var results = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ => Task.Run(() =>
			Submit(request, writer: new NpcAgentStore.Admissions()))));
		Assert.AreEqual("World concurrency limit reached", results.Single(x => !x.Approved).Refusal);
		var winner = results.Single(x => x.Approved).Id;
		var pending = SingleRow();
		Assert.AreEqual(winner, pending.Id);
		Assert.IsTrue(pending.IsInFlight && pending.WasSubmitted && !pending.IsSettled);
		Assert.IsTrue(NpcAgentStore.SettleReservation(winner, 17, 2, true));
		Assert.IsFalse(NpcAgentStore.SettleReservation(winner, 100, 10, true));
		var settled = SingleRow();
		var ledger = new NpcAgentStore.AdmissionLedger();
		NpcAgentStore.DailyUsage ReadUsage()
		{
			using (FMDB.BeginIndependentScope())
			using (new FMDB())
			{
				return ledger.Read(FMDB.Context.NpcAgentRequestReservations, 1, instanceId, now.Date);
			}
		}

		Assert.AreEqual(new NpcAgentStore.DailyUsage(19, 19, 1, 0), ReadUsage());
		Assert.AreEqual(17L, settled.ActualInputTokens);
		Assert.AreEqual(2L, settled.ActualOutputTokens);
		Assert.AreEqual("World daily token allowance cannot cover this request", Submit(request).Refusal);

		var remaining = request with { Input = 91, Attention = true };
		Assert.AreEqual("NPC hourly request limit reached", Submit(remaining with { Hourly = 1 }).Refusal);
		var released = Submit(remaining, charge);
		Assert.IsTrue(released.Approved, released.Refusal);
		Assert.IsTrue(NpcAgentStore.SettleReservation(released.Id, null, null, false));
		Assert.AreEqual(new NpcAgentStore.DailyUsage(19, 19, 1, 0), ReadUsage());
		// An unsent release must restore the level, review and budget together.
		var abandoned = Submit(remaining, charge);
		Assert.IsTrue(abandoned.Approved, abandoned.Refusal);
		Assert.AreEqual(new NpcAgentStore.DailyUsage(130, 130, 2, 1, Appraisal: 1), ReadUsage());
		Assert.AreEqual(old, Snapshots(characterId, instanceId));
		Assert.AreEqual(1, NpcAgentStore.RecoverAbandonedReservations());
		Assert.IsFalse(NpcAgentStore.SettleReservation(abandoned.Id, 0, 0, false));
		Assert.AreEqual(new NpcAgentStore.BudgetSnapshot(130, 2, 0, 1, 2), NpcAgentStore.Budget(1, instanceId, clock));
		Assert.AreEqual(new NpcAgentStore.DailyUsage(130, 130, 2, 1, Appraisal: 1), ReadUsage());
		var restarted = new NpcAgentStore.Admissions();
		var repeated = Submit(remaining, charge with { ReviewThrough = now }, writer: restarted);
		Assert.IsFalse(repeated.Approved);
		Assert.AreEqual(due, repeated.PreviousReview);
		Assert.AreEqual("appraisal hourly limit reached", Submit(remaining with { Input = 0, Output = 0, Hourly = 3, AttentionHourly = 2 },
			charge with { FirstReview = null, ReviewThrough = null }, writer: restarted).Refusal);

		// The next day's first unrelated call can prune yesterday's ledger
		// before a body with an unsaved review wakes again.
		var nextDay = now.Date.AddDays(1);
		var review = nextDay.AddSeconds(-21).AddTicks(7);
		var nearMidnight = Mock.Of<TimeProvider>(x => x.GetUtcNow() == new DateTimeOffset(nextDay.AddSeconds(-20)));
		var afterMidnight = Mock.Of<TimeProvider>(x => x.GetUtcNow() == new DateTimeOffset(nextDay.AddSeconds(5)));
		var alarm = charge with { FirstReview = review, ReviewThrough = review };
		var held = restarted.Reserve(new(remaining with { Input = 0, Output = 0 }, alarm, nextDay), nearMidnight, default);
		Assert.IsTrue(held.Approved, held.Refusal);
		Assert.IsTrue(NpcAgentStore.SettleReservation(held.Id, 0, 0, true));
		var after = new NpcAgentStore.Admissions();
		var prune = after.Reserve(new(request, null, nextDay.AddMinutes(1)), afterMidnight, default);
		Assert.IsTrue(prune.Approved, prune.Refusal);
		Assert.IsTrue(NpcAgentStore.SettleReservation(prune.Id, 1, 2, true));
		var duplicate = after.Reserve(new(remaining, alarm, nextDay.AddMinutes(1)), afterMidnight, default);
		Assert.IsFalse(duplicate.Approved);
		Assert.AreEqual(review, duplicate.PreviousReview);

		const string effects = "<Effects><Message>O'Brien {1}</Message></Effects>";
		using (FMDB.BeginIndependentScope(requireWrites: true))
		using (new FMDB())
		{
			NpcAgentStore.WritePrimaryEffects(characterId, instanceId, effects);
			Assert.AreEqual((effects, effects), Snapshots(characterId, instanceId));
			// Counting changed rows makes an identical retry report zero.
			NpcAgentStore.WritePrimaryEffects(characterId, instanceId, effects);
			Assert.ThrowsExactly<InvalidOperationException>(() =>
				NpcAgentStore.WritePrimaryEffects(-1, instanceId, "missing character"));
			NpcAgentStore.WritePrimaryEffects(characterId, -1, "legacy primary");
		}
		Assert.AreEqual(("legacy primary", effects), Snapshots(characterId, instanceId));
	}

	private static async Task VerifyWriterIsolation(NpcAgentStore.ReservationRequest request, TimeProvider clock)
	{
		// Leave the overnight flight in place so the worker must read the live
		// policy and refuse this request, without admitting or recovering it.
		var worker = new NpcAgentAccounting(new NpcAgentStore.Admissions().Reserve, _ => { }, () => { });
		using (FMDB.BeginIsolatedScope(suppressEfWrites: true))
		{
			var denied = await worker.Reserve(request, clock, default);
			Assert.AreEqual("Accounting writes suppressed", denied.Value?.Refusal);
		}

		using var scope = FMDB.BeginIndependentScope(requireWrites: true);
		using var owner = new FMDB();
		var original = FMDB.Context;
		var validate = FMDB.ConnectionValidator;
		var opening = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
		using var release = new ManualResetEventSlim();
		var timeout = TimeSpan.FromSeconds(10);
		try
		{
			FMDB.ConnectionValidator = (stage, connection) =>
			{
				validate?.Invoke(stage, connection);
				if (stage != "new-session-before-autodetect") return;
				opening.TrySetResult();
				if (!release.Wait(timeout)) throw new TimeoutException();
			};
			var pending = worker.Reserve(request, clock, default);
			try
			{
				await opening.Task.WaitAsync(timeout);
				// If opening the worker connection holds the shared FMDB lock,
				// constructing this handle stalls until the worker times out.
				using var nested = new FMDB();
				Assert.AreSame(original, FMDB.Context);
				Assert.IsFalse(pending.IsCompleted);
			}
			finally
			{
				release.Set();
				await pending.WaitAsync(timeout);
			}
			var admission = (await pending).Value;
			Assert.AreEqual("World concurrency limit reached", admission?.Refusal);
			Assert.AreSame(original, FMDB.Context);
		}
		finally
		{
			FMDB.ConnectionValidator = validate;
		}
	}

	private static (string Character, string Instance) Snapshots(long character, long instance)
	{
		using (FMDB.BeginIndependentScope())
		using (new FMDB())
		{
			return (FMDB.Context.Characters.Where(x => x.Id == character).Select(x => x.EffectData).Single(),
				FMDB.Context.CharacterInstances.Where(x => x.Id == instance).Select(x => x.EffectData).Single());
		}
	}

	private static NpcAgentRequestReservation SingleRow()
	{
		using (FMDB.BeginIndependentScope())
		using (new FMDB())
		{
			return FMDB.Context.NpcAgentRequestReservations.AsNoTracking().Single();
		}
	}
}
