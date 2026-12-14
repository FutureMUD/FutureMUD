#nullable enable

using System;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Effects.Concrete;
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
						x.NpcCharacterId == instanceId && x.DayWindowUtc == now.Date))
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
		Assert.IsFalse(admissions.TrySubmit(request, null, deadline, out _, out var reason, clock));
		Assert.AreEqual("World concurrency limit reached", reason);
		Assert.IsTrue(NpcAgentStore.SettleReservation(overnightId, 17, 2, true));

		// A failure after both effect copies have been updated must leave the old
		// effects, pending review, previous day's settlement and no new reservation.
		var owner = new Mock<ICharacter>();
		owner.SetupGet(x => x.Id).Returns(characterId);
		owner.SetupGet(x => x.InstanceId).Returns(instanceId);
		owner.SetupGet(x => x.IsPrimaryInstance).Returns(true);
		var intent = new NpcEmbodiedIntentEffect(owner.Object, 1);
		owner.Setup(x => x.EffectsOfType<NpcEmbodiedIntentEffect>(null)).Returns([intent]);
		owner.Setup(x => x.SaveEffects()).Returns(() =>
			new XElement("Effects", new XElement("Message", "O'Brien {1}"), intent.SaveToXml([])));
		var charge = new NpcAgentStore.LevelCharge(intent, "appraisal", 1, now.AddSeconds(-1));
		var old = Snapshots(characterId, instanceId);
		using (FMDB.BeginIndependentScope(requireWrites: true))
		using (new FMDB())
		{
			var db = FMDB.Context;
			db.Database.ExecuteSqlRaw("ALTER TABLE NpcAgentRequestReservations ADD CONSTRAINT CK_NpcAdmissionFixture CHECK (IsAttentionRequest = 0)");
			try
			{
				Assert.ThrowsExactly<DbUpdateException>(() => admissions.TrySubmit(request with { Attention = true },
					charge, deadline, out _, out _, clock));
			}
			finally
			{
				db.Database.ExecuteSqlRaw("ALTER TABLE NpcAgentRequestReservations DROP CHECK CK_NpcAdmissionFixture");
			}
		}
		Assert.AreEqual(DateTime.MinValue, intent.LastReviewUtc);
		Assert.IsEmpty(intent.SaveToXml([]).Descendants("LevelUsage").Elements("Level"));
		Assert.AreEqual(old, Snapshots(characterId, instanceId));
		Assert.AreEqual(overnightId, SingleRow().Id);
		Assert.IsFalse(admissions.TrySubmit(request, null, now.AddSeconds(-1), out _, out _, clock));
		Assert.AreEqual(overnightId, SingleRow().Id);

		// Two independent connections compete for the one slot at full daily allowance.
		var results = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ => Task.Run(() =>
		{
			var admitted = new NpcAgentStore.Admissions().TrySubmit(request, null, deadline, out var id, out var error, clock);
			return (admitted, id, error);
		})));
		Assert.AreEqual("World concurrency limit reached", results.Single(x => !x.admitted).error);
		var winner = results.Single(x => x.admitted).id;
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
		Assert.IsFalse(admissions.TrySubmit(request, null, deadline, out _, out reason, clock));
		Assert.AreEqual("World daily token allowance cannot cover this request", reason);

		var remaining = request with { Input = 91, Attention = true };
		Assert.IsFalse(admissions.TrySubmit(remaining with { Hourly = 1 }, null, deadline, out _, out reason, clock));
		Assert.AreEqual("NPC hourly request limit reached", reason);
		Assert.IsTrue(admissions.TrySubmit(remaining, charge, deadline, out var abandoned, out reason, clock), reason);
		Assert.AreEqual(charge.ReviewThrough, intent.LastReviewUtc);
		Assert.AreEqual(new NpcAgentStore.DailyUsage(130, 130, 2, 1), ReadUsage());
		var current = Snapshots(characterId, instanceId);
		Assert.AreEqual(current.Character, current.Instance);
		StringAssert.Contains(current.Character, "O'Brien {1}");
		var level = XElement.Parse(current.Character).Descendants("LevelUsage").Elements("Level").Single();
		Assert.AreEqual("appraisal", level.Attribute("name")?.Value);
		Assert.AreEqual("1", level.Attribute("count")?.Value);
		Assert.AreEqual(1, NpcAgentStore.RecoverAbandonedReservations());
		Assert.IsFalse(NpcAgentStore.SettleReservation(abandoned, 0, 0, false));
		Assert.AreEqual(new NpcAgentStore.BudgetSnapshot(130, 2, 0, 1, 2), NpcAgentStore.Budget(1, instanceId, clock));
		Assert.AreEqual(new NpcAgentStore.DailyUsage(130, 130, 2, 1), ReadUsage());

		using (FMDB.BeginIndependentScope(requireWrites: true))
		using (new FMDB())
		{
			// Counting changed rows makes an identical retry report zero.
			NpcAgentStore.WritePrimaryEffects(characterId, instanceId, current.Character);
			Assert.ThrowsExactly<InvalidOperationException>(() =>
				NpcAgentStore.WritePrimaryEffects(-1, instanceId, "missing character"));
			NpcAgentStore.WritePrimaryEffects(characterId, -1, "legacy primary");
		}
		Assert.AreEqual(("legacy primary", current.Instance), Snapshots(characterId, instanceId));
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
