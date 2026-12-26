#nullable enable

using System;
using System.Linq;
using System.Threading;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Discord;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.GameItems;
using MySqlConnector;
using Db = MudSharp.Models;

namespace MudSharp_Unit_Tests;

[TestClass, DoNotParallelize]
public class ServerMaintenanceMySqlTests
{
	[TestMethod, TestCategory("Integration")]
	public void Maintenance_ClaimsSurviveRestartAndScopedBatchesKeepProtectedRecords()
	{
		var connection = Environment.GetEnvironmentVariable("FUTUREMUD_MAINTENANCE_TEST_CONNECTION");
		if (string.IsNullOrWhiteSpace(connection))
			Assert.Inconclusive("Requires an empty disposable fm_maintenance_ schema with the current migrations.");
		var builder = new MySqlConnectionStringBuilder(connection);
		Assert.IsTrue(builder.Database.StartsWith("fm_maintenance_", StringComparison.Ordinal));
		var previous = FMDB.ConnectionString;
		FMDB.ConnectionString = connection;
		try
		{
			var now = new DateTime(2026, 12, 25, 11, 0, 0, DateTimeKind.Utc);
			using (var scope = FMDB.BeginIndependentScope(requireWrites: true))
			using (var handle = new FMDB())
			{
				var db = FMDB.Context;
				Assert.IsFalse(db.Database.GetPendingMigrations().Any());
				Assert.IsFalse(db.GameItems.Any() || db.Characters.Any() || db.Accounts.Any() ||
				               db.DiscordRemoteInvocations.Any() || db.CharacterRoomPresences.Any() ||
				               db.ServerMaintenanceTasks.Any(), "Use an empty disposable world.");
				Seed(db, now);
			}

			var world = new Mock<IFuturemud>(MockBehavior.Strict);
			var loaded = Mock.Of<IGameItem>(x => x.Id == 1);
			world.SetupGet(x => x.Items).Returns(new All<IGameItem> { loaded });
			var jobs = ServerMaintenanceJobs.Create(world.Object).ToArray();
			var service = new ServerMaintenanceService(world.Object, TimeProvider.System, jobs,
				ServerMaintenanceStore.Load(), ServerMaintenanceStore.Save);
			var preview = service.Preview("orphans");
			Assert.IsTrue(preview.Success, preview.Message);
			StringAssert.Contains(preview.Message, "Review #8, #9");
			Assert.AreEqual(0, ServerMaintenanceStore.Load().Count);
			void Scan(ServerMaintenanceService owner, long revision)
			{
				var reply = owner.Run("orphans", revision, 123);
				Assert.IsTrue(reply.Success, reply.Message);
				Assert.IsTrue(SpinWait.SpinUntil(() =>
				{
					if (owner.Tasks.Single(x => x.Key == "orphans").Outcome == "Running") owner.Tick();
					return owner.Tasks.Single(x => x.Key == "orphans").Outcome == "Succeeded";
				}, TimeSpan.FromSeconds(30)));
			}

			Assert.IsNull(service.OrphanReport);
			Scan(service, 0);
			var first = service.Tasks.Single(x => x.Key == "orphans");
			Assert.AreEqual(500L, first.Cursor);
			CollectionAssert.AreEqual(Enumerable.Range(8, 493).Select(i => (long)i).ToArray(),
				service.OrphanReport!.Candidates.ToArray());
			Assert.IsFalse(service.OrphanReport.ReachedEnd);
			Assert.IsFalse(first.Result.Contains("#28", StringComparison.Ordinal));
			var restarted = new ServerMaintenanceService(world.Object, TimeProvider.System, jobs,
				ServerMaintenanceStore.Load(), ServerMaintenanceStore.Save);
			var restored = restarted.Tasks.Single(x => x.Key == "orphans");
			Assert.AreEqual(500L, restored.Cursor);
			Assert.IsNull(restarted.OrphanReport);
			Assert.AreEqual(DateTimeKind.Utc, restored.LastFinishedUtc!.Value.Kind);
			Assert.AreEqual(first.Result, restored.Result);
			Assert.AreEqual(first.History.Single(), restored.History.Single());
			Assert.AreEqual(first.Result, restored.History.Single().Result);
			Assert.AreEqual(first.Revision, restored.Revision);
			Assert.AreEqual(123L, restored.LastRunByAccountId);
			Scan(restarted, restored.Revision);
			StringAssert.Contains(restarted.Tasks.Single(x => x.Key == "orphans").Result, "Review #501, #502");
			Assert.AreEqual(500L, restarted.OrphanReport!.AfterId);
			Assert.IsTrue(restarted.OrphanReport.ReachedEnd);
			CollectionAssert.AreEqual(new long[] { 501, 502 }, restarted.OrphanReport.Candidates.ToArray());
			Assert.AreEqual(0L, restarted.Tasks.Single(x => x.Key == "orphans").Cursor);
			Assert.ThrowsExactly<DbUpdateConcurrencyException>(() =>
				ServerMaintenanceStore.Save(first with { Revision = first.Revision + 1, Outcome = "Running" }));
			Assert.AreEqual(4L, ServerMaintenanceStore.Load()["orphans"].Revision);
			Assert.IsTrue(restarted.Preview("corpses").Success);
			Assert.IsTrue(restarted.Preview("deadnpcs").Success);
			Assert.IsTrue(restarted.Preview("ordinarynpcs").Success);
			world.Verify(x => x.TryGetCharacter(It.IsAny<long>(), It.IsAny<bool>()), Times.Never);
			world.Verify(x => x.TryGetItem(It.IsAny<long>(), It.IsAny<bool>()), Times.Never);

			using (var suppressed = FMDB.BeginIsolatedScope(suppressEfWrites: true))
			{
				Assert.IsFalse(restarted.Run("orphans", 4, 123).Success);
				Assert.IsFalse(restarted.Configure("orphans", 4, 123, 10, null).Success);
				restarted.Tick();
			}

			Assert.IsTrue(restarted.SetRetention("playerlogs", 0, 123, 45, null).Success);
			Assert.IsTrue(restarted.SetAccountHold("playerlogs", 1, 124, 456, true).Success);
			Assert.IsTrue(restarted.SetRetention("shopperlogs", 0, 125, 30, 0).Success);
			var reloaded = new ServerMaintenanceService(world.Object, TimeProvider.System, jobs,
				ServerMaintenanceStore.Load(), ServerMaintenanceStore.Save);
			var policy = reloaded.Tasks.Single(x => x.Key == "playerlogs");
			Assert.AreEqual(2L, policy.Revision);
			Assert.IsNull(policy.IntervalMinutes);
			Assert.IsFalse(policy.Paused);
			Assert.AreEqual(45, policy.Retention!.Days);
			Assert.AreEqual(124L, policy.Retention.ChangedByAccountId);
			Assert.AreEqual(456L, policy.Retention.HeldAccountIds!.Single());
			Assert.IsEmpty(reloaded.Tasks.Single(x => x.Key == "npclogs").Retention!.HeldAccountIds!);
			Assert.AreEqual(0, reloaded.Tasks.Single(x => x.Key == "shopperlogs").Retention!.MinimumPerShopper);
			Assert.IsFalse(reloaded.SetAccountHold("playerlogs", 1, 124, 456, false).Success);

			using var isolated = FMDB.BeginIndependentScope(requireWrites: true);
			using var session = new FMDB();
			Assert.AreEqual(502, FMDB.Context.GameItems.Count());
			Assert.AreEqual(4L, FMDB.Context.ServerMaintenanceTasks.Single(x => x.TaskKey == "orphans").Revision);
			VerifyVisitsAndDiscord(FMDB.Context, now);
			VerifyCraftClaims(FMDB.Context, now);
			VerifyOfflineTrapSearch(FMDB.Context);
		}
		finally
		{
			FMDB.ConnectionString = previous;
		}
	}

	private static void Seed(FuturemudDatabaseContext db, DateTime now)
	{
		var rows = Enumerable.Range(1, 502).Select(id => new Db.GameItem
		{
			Id = id, GameItemProtoId = 8, EffectData = "<Effects/>", SurfaceLiquidData = "",
			OwnerId = id == 2 ? 77 : null,
			PositionTargetId = id == 3 ? 88 : null,
			NativeDeletionStage = id == 4 ? Db.NativeItemDeletionStage.TeardownInProgress : null,
			ContainerId = id == 6 ? 5 : null
		}).ToArray();
		db.GameItems.AddRange(rows);
		db.HooksPerceivables.Add(new Db.HooksPerceivable
		{
			GameItemId = 7, Hook = new Db.Hooks { Name = "test", Definition = "<Hook/>", Type = "test", Category = "test" }
		});
		foreach (var n in Enumerable.Range(1, 4))
		{
			db.CharacterRoomPresences.Add(new Db.CharacterRoomPresence
			{
				Id = n, CharacterId = n, CharacterInstanceId = n, RoomId = 1,
				EnteredUtc = now.AddDays(-50), ExitedUtc = n == 4 ? null : now.AddDays(-32 + n)
			});
			db.DiscordRemoteInvocations.Add(new Db.DiscordRemoteInvocation
			{
				Id = $"nonce{n}", DiscordUserId = "user", Operation = "test", Arguments = "details",
				CreatedUtc = now.AddDays(-33 + n), UpdatedUtc = now, ResultText = "private",
				Status = n == 2 ? "confirmation" : "indeterminate", ConfirmationId = n == 2 ? "ticket" : null,
				Fingerprint = $"fp{n}", DefinitionFingerprint = "definition"
			});
		}
		db.SaveChanges();
	}

	private static void VerifyCraftClaims(FuturemudDatabaseContext db, DateTime now)
	{
		var proto = new Db.GameItemComponentProto
		{
			Id = 301, RevisionNumber = 5, Type = "ActiveCraft", Definition = "<Definition/>", Name = "test craft",
			Description = "test craft", EditableItem = new Db.EditableItem { BuilderAccountId = 0, BuilderDate = now }
		};
		db.GameItemComponentProtos.Add(proto);
		var craft = new Db.GameItemComponent
		{
			GameItemId = 1, GameItemComponentProtoId = proto.Id, GameItemComponentProtoRevision = proto.RevisionNumber,
			Definition = "<Definition><Consumed><Input><Data><Consumed>9</Consumed></Data></Input></Consumed><Produced><Data><Item>10</Item></Data></Produced></Definition>"
		};
		db.GameItemComponents.Add(craft);
		db.SaveChanges();
		var result = ProcessItemClaims.Exclude(db, [8, 9, 10]);
		CollectionAssert.AreEqual(new long[] { 8 }, result.Candidates);
		Assert.IsFalse(result.Incomplete);
		craft.Definition = "<Definition/>";
		db.SaveChanges();
		CollectionAssert.AreEqual(new long[] { 9, 10 }, ProcessItemClaims.Exclude(db, [9, 10]).Candidates);
		craft.Definition = "<bad";
		db.SaveChanges();
		Assert.IsTrue(ProcessItemClaims.Exclude(db, [8]).Incomplete);
	}

	private static void VerifyOfflineTrapSearch(FuturemudDatabaseContext db)
	{
		db.GameItems.Find(6L)!.EffectData = "<Effects><Effect><Type>TrapReset</Type></Effect></Effects>";
		db.GameItems.Find(8L)!.EffectData = "<Effects><Effect><Type>TrapKnowledge</Type></Effect></Effects>";
		db.GameItems.Find(9L)!.EffectData = "<Effects><Effect><Type>Trap</Type></Effect></Effects>";
		db.GameItems.Find(10L)!.EffectData = "<unreadableTrap";
		db.SaveChanges();
		var scan = OfflineTrapAnchors.Discover(db, _ => false, id => id == 9);
		Assert.IsTrue(scan.Items.SetEquals([6L]));
		Assert.IsEmpty(scan.Owners);
		Assert.AreEqual(1, scan.Malformed);
	}

	private static void VerifyVisitsAndDiscord(FuturemudDatabaseContext db, DateTime now)
	{
		var floor = now.AddDays(-30);
		Assert.AreEqual(1, CharacterRoomPresenceRecorder.Prune(db, floor, 1));
		Assert.AreEqual(1, CharacterRoomPresenceRecorder.Prune(db, floor, 500));
		Assert.AreEqual(0, CharacterRoomPresenceRecorder.Prune(db, floor, 500));
		CollectionAssert.AreEqual(new[] { 3L, 4L }, db.CharacterRoomPresences.OrderBy(x => x.Id).Select(x => x.Id).ToArray());
		Assert.AreEqual(1, DiscordRemoteStore.ExpireDetails(db, now, 1));
		Assert.AreEqual(1, DiscordRemoteStore.ExpireDetails(db, now, 500));
		Assert.AreEqual(0, DiscordRemoteStore.ExpireDetails(db, now, 500));
		var rows = db.DiscordRemoteInvocations.AsNoTracking().OrderBy(x => x.Id).ToArray();
		Assert.AreEqual(4, rows.Length);
		Assert.AreEqual("indeterminate", rows[0].Status);
		Assert.AreEqual("expired", rows[1].Status);
		Assert.IsNull(rows[1].ConfirmationId);
		Assert.IsTrue(rows.Take(2).All(x => x.DetailsExpired && x.ResultText == DiscordRemoteStore.ExpiredText && x.Arguments == ""));
		Assert.IsTrue(rows.Skip(2).All(x => !x.DetailsExpired && x.ResultText == "private"));
		CollectionAssert.AreEqual(new[] { "fp1", "fp2", "fp3", "fp4" }, rows.Select(x => x.Fingerprint).ToArray());
	}
}
