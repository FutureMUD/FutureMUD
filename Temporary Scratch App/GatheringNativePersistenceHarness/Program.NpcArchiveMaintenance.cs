#nullable enable

using System.Reflection;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Framework.Scheduling;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Movement;
using MudSharp.Magic;
using MudSharp.Magic.Lifecycle;
using MudSharp.NPC.Templates;
using MudSharp.PerceptionEngine;
using Db = MudSharp.Models;

namespace FutureMUD.GatheringNativePersistenceHarness;

internal static partial class GNHProgram
{
	private static int RunNpcArchiveMaintenanceChecks()
	{
		using var database = TestDatabase.CreateFresh("futuremud_land_");
		ConfigureNativeDatabase(database.ConnectionString);
		Console.WriteLine($"ARM03B-maintenance-created={database.Name}");
		var fixture = FixtureSeed.Create(database, "arm03b_maintenance", true);
		using (var db = NewIndependentContext(database.ConnectionString))
			foreach (var sql in new[] { "ALTER TABLE Characters AUTO_INCREMENT=1000000", "ALTER TABLE Bodies AUTO_INCREMENT=2000000", "ALTER TABLE CharacterInstances AUTO_INCREMENT=3000000" })
				db.Database.ExecuteSqlRaw(sql);
		var native = NativeRuntime.Load(fixture, database.ConnectionString, true);
		ConfigureCastingWorld(native, database.ConnectionString, true); PrepareLifecycleRuntime(native);
		var roots = ArchiveRoots(); ((All<ICharacter>)roots.Characters).Add(native.Actor);
		ConfigureArchiveWorld(native, roots, fixture, database.ConnectionString);
		// Controlled catalogues do not qualify deferred initialization saves; the command's
		// persistence boundary remains real EF/MySQL while its preflight flush host is explicit.
		native.WorldMock.SetupGet(x => x.SaveManager).Returns(new Mock<ISaveManager>().Object);
		var archives = new CharacterArchiveService(); native.WorldMock.SetupGet(x => x.CharacterArchives).Returns(archives);
		var templateId = CreateArchiveTemplate(database);
		native.WorldMock.SetupGet(x => x.Tracks).Returns(new All<ITrack>());
		var template = new Mock<INPCTemplate>(); template.SetupGet(x => x.Id).Returns(templateId);
		var templates = new Mock<IUneditableRevisableAll<INPCTemplate>>(); templates.Setup(x => x.Get(templateId, 0)).Returns(template.Object);
		native.WorldMock.SetupGet(x => x.NpcTemplates).Returns(templates.Object);
		var spell = new MagicSpell("ARM03B maintenance archive", native.Capability.School);
		var store = new SpellOwnedLifecycleStore(); var now = DateTime.UtcNow.AddMinutes(-5);
		SpellOwnedLifecycle NewDeadSpellNpc(out MudSharp.NPC.NPC npc)
		{
			var origin = new SpellLifecycleOrigin(Guid.NewGuid(), spell.Id, 3, fixture.CharacterId, "archive-maintenance-fixture",
				SpellLifecycleMode.TemporaryCleanup, now, now.AddMinutes(1), "Controlled maintenance boundary; native template callback adapter deferred");
			var life = CreateArchiveNpc(store, origin, fixture, templateId); npc = LoadArchiveNpc(native, roots, life);
			life = store.BeginRetirement(life.Origin.Id, life.Version, SpellRetirementReason.Expiry, now.AddMinutes(1));
			Require(npc.Die() is null, "Maintenance fixture race unexpectedly produced a corpse.");
			return store.ObserveDeath(life.Origin.Id, life.Version, null, now.AddMinutes(2));
		}
		var held = NewDeadSpellNpc(out var heldNpc); var eligible = NewDeadSpellNpc(out var eligibleNpc);
		long ordinaryId, ordinaryBody, offlineId, historyId, heldItem, simpleId, cleanId, keptId, recentId;
		long cashId, statementId, ledgerId, pendingId, settledId, ownerId, positionId, queuedId;
		long protectedArchiveId, protectedKeepId, attributedId;
		using (var db = NewIndependentContext(database.ConnectionString))
		{
			Db.Character CopyCharacter(string name)
			{
				var source = db.Characters.AsNoTracking().Single(x => x.Id == fixture.CharacterId);
				var identity = (Db.Character)db.Entry(source).CurrentValues.ToObject(); identity.Id = 0;
				identity.Body = AddLifecycleBody(db, fixture.BodyId); identity.BodyId = 0; identity.Name = name;
				identity.NeedsModel = "NoNeeds"; identity.IsArchived = false; db.Characters.Add(identity); return identity;
			}
			var nextTemplate = db.NpcTemplates.Max(x => x.Id);
			Db.Character Ordinary(string name, string type, string definition, int age = 45)
			{
				var row = CopyCharacter(name);
				row.State = (int)CharacterState.Dead;
				row.Status = (int)CharacterStatus.Deceased;
				row.DeathTime = now.AddDays(-age);
				var revision = new Db.NpcTemplate
				{
					Id = ++nextTemplate, Name = name, Type = type, Definition = definition, BuilderNotes = "",
					EditableItem = new Db.EditableItem { BuilderAccountId = 0, BuilderDate = now, BuilderComment = "", ReviewerComment = "" }
				};
				db.Npcs.Add(new() { Character = row, Template = revision });
				return row;
			}
			var ordinary = Ordinary("Ordinary NPC with history", "Variable", "<Definition />");
			var simple = Ordinary("Simple default", "Simple", "<Definition />");
			var clean = Ordinary("Variable default", "Variable", "<Definition />");
			var attributed = Ordinary("Expired business detail", "Variable", "<Definition />");
			var kept = Ordinary("Protected variable", "Variable", "<Definition><DeadNpcCleanup>Keep</DeadNpcCleanup></Definition>");
			var recent = Ordinary("Recent death", "Variable", "<Definition />", 0);
			var cash = Ordinary("Unsettled cash", "Variable", "<Definition />");
			var statement = Ordinary("Closed statement", "Variable", "<Definition />");
			var ledger = Ordinary("Ledger counterparty", "Variable", "<Definition />");
			var pending = Ordinary("Magic needs review", "Simple", "<Definition />");
			var settled = Ordinary("Completed magic", "Variable", "<Definition />");
			var owner = Ordinary("Item owner", "Variable", "<Definition />");
			var position = Ordinary("Position target", "Variable", "<Definition />");
			var queued = Ordinary("Pending command history", "Variable", "<Definition />");
			Db.Character ProtectOlder(string policy)
			{
				var older = Ordinary($"Older {policy}", "Variable", "<Definition />");
				db.NpcTemplates.Add(new Db.NpcTemplate
				{
					Id = nextTemplate, RevisionNumber = 1, Name = $"Published {policy}", Type = "Variable", BuilderNotes = "",
					Definition = $"<Definition><DeadNpcCleanup>{policy}</DeadNpcCleanup></Definition>",
					EditableItem = new Db.EditableItem
					{
						RevisionStatus = (int)MudSharp.Framework.Revision.RevisionStatus.Current, RevisionNumber = 1,
						BuilderAccountId = 0, BuilderDate = now, BuilderComment = "", ReviewerComment = ""
					}
				});
				return older;
			}
			var protectedArchive = ProtectOlder("Archive");
			var protectedKeep = ProtectOlder("Keep");
			var offline = CopyCharacter("Maintenance temporary offline PC");
			offline.Status = (int)CharacterStatus.Active; offline.State = (int)CharacterState.Awake; offline.DeathTime = null;
			db.SaveChanges(); ordinaryId = ordinary.Id; ordinaryBody = ordinary.BodyId!.Value; offlineId = offline.Id;
			attributedId = attributed.Id;
			simpleId = simple.Id; cleanId = clean.Id; keptId = kept.Id; recentId = recent.Id;
			cashId = cash.Id; statementId = statement.Id; ledgerId = ledger.Id;
			pendingId = pending.Id; settledId = settled.Id;
			ownerId = owner.Id; positionId = position.Id; queuedId = queued.Id;
			protectedArchiveId = protectedArchive.Id; protectedKeepId = protectedKeep.Id;
			// The incoming infection check must use the complete set of wound IDs.
			for (var i = 0; i < 64; i++)
			{
				db.Wounds.Add(new Db.Wound
				{
					BodyId = simple.BodyId, WoundType = "Simple", OriginalDamage = 1,
					CurrentDamage = 1, ExtraInformation = "<Definition />", RealTimeOfWound = now.AddDays(-46)
				});
			}
			var owned = NewLifecycleItem();
			owned.OwnerType = "Character"; owned.OwnerId = owner.Id;
			var targeted = NewLifecycleItem();
			targeted.PositionTargetType = "Body"; targeted.PositionTargetId = position.BodyId;
			db.GameItems.AddRange(owned, targeted);
			var currency = new Db.Currency { Name = "maintenance", BaseCurrencyToGlobalBaseCurrencyConversion = 1 };
			db.Currencies.Add(currency);
			db.SaveChanges();
			db.VirtualCashBalances.Add(new Db.VirtualCashBalance
			{
				OwnerId = cashId, OwnerType = "Character", CurrencyId = currency.Id, Balance = 4
			});
			db.Set<Db.EconomicStatementRetentionSummary>().Add(new Db.EconomicStatementRetentionSummary
			{
				OwnerId = statementId, OwnerType = "Character", CurrencyId = currency.Id, PeriodStartUtc = now, CategoryKey = "__total"
			});
			db.VirtualCashLedgerEntries.Add(new Db.VirtualCashLedgerEntry
			{
				OwnerId = 98765, OwnerType = "Shop", CurrencyId = currency.Id, CounterpartyId = ledgerId,
				CounterpartyType = "Character", CounterpartyName = "former merchant", ActorName = "other",
				Reference = "sale", Reason = "maintenance", ReferenceType = "Sale", SourceKind = "Physical",
				DestinationKind = "Virtual", RealDateTime = now, MudDateTime = "fixture"
			});
			foreach (var character in new[] { pending, settled })
			{
				db.MagicGatheringOperations.Add(new Db.MagicGatheringOperation
				{
					Id = Guid.NewGuid(), OwnerId = character.Id, BodyId = character.BodyId!.Value, ActorId = character.Id,
					MethodKey = Guid.NewGuid(), Status = character == pending ? "NeedsReview" : "Completed",
					Kind = "maintenance", CreatedUtc = now, UpdatedUtc = now
				});
			}
			// A command is allowed to be the final reference. A settled business record
			// with the same age still requires permanent attribution after compaction.
			db.CharacterLogs.AddRange(new[] { cleanId, attributedId }.Select(id => new Db.CharacterLog
			{
				CharacterId = id, RoomId = fixture.RoomId, Command = "expired evidence", Time = now.AddDays(-100)
			}));
			db.SaveChanges();
			using (var attribution = db.Database.BeginTransaction())
			{
				ServerMaintenanceJobs.PreserveAttribution(db, [attributedId]);
				attribution.Commit();
			}
			ServerMaintenanceJobs.CommandLogs(db, new MaintenanceRetention(90, null, [], 7), false, now, true);
			Require(!db.CharacterLogs.Any(x => x.CharacterId == cleanId || x.CharacterId == attributedId),
				"Expired commands unexpectedly survived.");
			var history = new Db.CharacterLog { CharacterId = ordinaryId, RoomId = fixture.RoomId, Command = "maintenance history sentinel", Time = now };
			db.Set<Db.CharacterLog>().Add(history); db.Wounds.Find(fixture.ExistingWoundId)!.ActorOriginId = ordinaryId;
			var item = NewLifecycleItem(); db.GameItems.Add(item); db.SaveChanges(); heldItem = item.Id; historyId = history.Id;
			var corpseProto = new Db.GameItemComponentProto
			{
				Id = db.GameItemComponentProtos.Max(x => (long?)x.Id).GetValueOrDefault() + 1,
				Type = "Corpse", Name = "maintenance corpse", Definition = "<Definition />", Description = "maintenance",
				EditableItem = new Db.EditableItem { BuilderAccountId = 0, BuilderDate = now, BuilderComment = "", ReviewerComment = "" }
			};
			db.GameItemComponentProtos.Add(corpseProto);
			db.GameItemComponents.Add(new() { GameItemId = heldItem, GameItemComponentProtoId = corpseProto.Id, Definition = $"<Definition><OriginalBody>{heldNpc.Body.Id}</OriginalBody></Definition>" }); db.SaveChanges();
		}
		var logs = new Mock<MudSharp.Logging.ILogManager>();
		logs.Setup(x => x.HasPendingCommand(queuedId)).Returns(true);
		native.WorldMock.SetupGet(x => x.LogManager).Returns(logs.Object);
		var statistics = new Mock<IGameStatistics>(); statistics.SetupProperty(x => x.RecordPlayersPaused, false);
		native.WorldMock.SetupGet(x => x.GameStatistics).Returns(statistics.Object);
		var actors = new Dictionary<long, ICharacter> { [fixture.CharacterId] = native.Actor,
			[heldNpc.Id] = heldNpc, [eligibleNpc.Id] = eligibleNpc };
		native.WorldMock.Setup(x => x.TryGetCharacter(It.IsAny<long>(), true))
			.Returns<long, bool>((id, _) => id == offlineId || id == ordinaryId
				? throw new InvalidOperationException("Unqualified identity loaded by maintenance.")
				: actors.GetValueOrDefault(id)!);
		native.WorldMock.Setup(x => x.TryGetItem(It.IsAny<long>(), true))
			.Throws(new InvalidOperationException("Unloaded item materialised by maintenance."));
		native.WorldMock.SetupGet(x => x.Items).Returns(new All<IGameItem>());
		var service = new ServerMaintenanceService(native.World, TimeProvider.System, ServerMaintenanceJobs.Create(native.World),
			ServerMaintenanceStore.Load(), ServerMaintenanceStore.Save);
		native.WorldMock.SetupGet(x => x.ServerMaintenance).Returns(service);
		var founder = new Mock<ICharacter>();
		founder.SetupGet(x => x.Gameworld).Returns(native.World);
		founder.SetupGet(x => x.Account).Returns(Mock.Of<IAccount>(x => x.Id == 7 && x.Authority.Level == PermissionLevel.Founder));
		founder.SetupGet(x => x.PermissionLevel).Returns(PermissionLevel.Founder);
		founder.SetupGet(x => x.OutputHandler).Returns(new Mock<IOutputHandler>().Object);
		Accept? proposal = null;
		founder.Setup(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()))
			.Callback<IEffect, TimeSpan>((effect, _) => proposal = (Accept)effect);
		var command = typeof(ImplementorModule).GetMethod("ImpDebug", BindingFlags.NonPublic | BindingFlags.Static)!;
		Require(service.Preview("orphans").Success && service.Preview("deadnpcs").Success, "Maintenance preview failed.");
		Require(!ServerMaintenanceStore.Load().Any(), "Preview persisted a task or advanced the cursor.");
		var receipts = new List<string>();
		for (var pass = 0; pass < 5; pass++)
		{
			proposal = null;
			command.Invoke(null, [founder.Object, "impdebug cleanupcorpses"]);
			Require(proposal is not null, "Founder confirmation was not offered.");
			proposal!.Proposal.Accept();
			var saved = ServerMaintenanceStore.Load();
			Require(saved["corpses"].LastOutcome == "Succeeded" && saved["deadnpcs"].LastOutcome == "Succeeded" &&
				saved["deadnpcs"].LastRunByAccountId == 7, "Native maintenance failed or lost its receipt.");
			receipts.Add(saved["deadnpcs"].LastResult);
			if (saved["deadnpcs"].Cursor == 0) break;
		}

		foreach (var receipt in receipts) Console.WriteLine("spell " + receipt);
		Require(receipts.Any(x => x.Contains($"Held NPC #{heldNpc.Id}.")) &&
			receipts.Count(x => x.Contains($"Archived NPC #{eligibleNpc.Id}.")) == 1 &&
			receipts.Any(x => x.Contains("End of scan.")), "The native command did not report the complete bounded scan.");
		Require(!statistics.Object.RecordPlayersPaused && !roots.Characters.Has(offlineId), "Maintenance touched offline PC state or statistics.");
		native.WorldMock.Verify(x => x.TryGetCharacter(offlineId, true), Times.Never);
		native.WorldMock.Verify(x => x.TryGetCharacter(ordinaryId, true), Times.Never);
		using (var db = NewIndependentContext(database.ConnectionString))
		{
			Require(db.Characters.Find(ordinaryId) is { IsArchived: false, BodyId: var retainedBody } && retainedBody == ordinaryBody &&
				db.Npcs.Any(x => x.CharacterId == ordinaryId) && db.Bodies.Any(x => x.Id == ordinaryBody) &&
				db.Set<Db.CharacterLog>().Find(historyId)!.CharacterId == ordinaryId && db.Wounds.Find(fixture.ExistingWoundId)!.ActorOriginId == ordinaryId,
				"Ordinary unqualified identity, body or history changed during maintenance.");
			Require(db.Characters.Find(heldNpc.Id) is { IsArchived: false } && db.Npcs.Any(x => x.CharacterId == heldNpc.Id) &&
				db.Bodies.Any(x => x.Id == heldNpc.Body.Id) && db.GameItems.Any(x => x.Id == heldItem) &&
				db.GameItemComponents.Any(x => x.GameItemId == heldItem) && !string.IsNullOrEmpty(store.Find(held.Origin.Id)!.Diagnostic),
				"Held NPC or foreign serialized reference changed or lost its durable hold.");
			Require(db.Characters.Find(eligibleNpc.Id) is { IsArchived: true, BodyId: null } && db.CharacterArchives.Any(x => x.CharacterId == eligibleNpc.Id) &&
				!db.Npcs.Any(x => x.CharacterId == eligibleNpc.Id) && !db.Bodies.Any(x => x.Id == eligibleNpc.Body.Id), "Eligible native NPC was not archived through the proven boundary.");
		}
		// A world can have more than the effect-payload guard's limit of ordinary empty items.
		// This is a disposable native acceptance test, not part of the fast unit suite.
		using (var db = NewIndependentContext(database.ConnectionString))
		{
			db.Database.ExecuteSqlRaw("""
				INSERT INTO GameItems (EffectData,GameItemProtoId,GameItemProtoRevision,MaterialId,PositionModifier,Quality,RoomLayer,Size)
				WITH RECURSIVE n(i) AS (SELECT 1 UNION ALL SELECT i+1 FROM n WHERE i<317)
				SELECT '<Effects />',0,0,0,0,0,0,0 FROM n a CROSS JOIN n b
				""");
		}
		var timer = System.Diagnostics.Stopwatch.StartNew();
		var preview = service.Preview("ordinarynpcs");
		Console.WriteLine($"ordinary-preview-100489-empty-items-ms={timer.ElapsedMilliseconds} {preview.Message}");
		Require(preview.Success && preview.Message.Contains("Would archive") && !ServerMaintenanceStore.Load().ContainsKey("ordinarynpcs"),
			"An ordinary preview must explain history fallback without executing.");
		for (var pass = 0; pass < 16; pass++)
		{
			var task = service.Tasks.Single(x => x.Key == "ordinarynpcs");
			timer.Restart();
			var outcome = service.Run("ordinarynpcs", task.Revision, 7);
			var saved = ServerMaintenanceStore.Load()["ordinarynpcs"];
			Console.WriteLine($"ordinary-ms={timer.ElapsedMilliseconds} {saved.LastResult}");
			Require(outcome.Success, "Ordinary task failed. " + outcome.Message);
			if (saved.Cursor == 0) break;
		}
		using (var db = NewIndependentContext(database.ConnectionString))
		{
			Require(db.Characters.Find(ordinaryId) is { IsArchived: true, BodyId: null } &&
				db.CharacterArchives.Find(ordinaryId) is { LifecycleId: null } && !db.Bodies.Any(x => x.Id == ordinaryBody) &&
				db.Set<Db.CharacterLog>().Find(historyId)!.CharacterId == ordinaryId && db.Wounds.Find(fixture.ExistingWoundId)!.ActorOriginId == ordinaryId &&
				archives.Find(ordinaryId)?.OriginalBodyId == ordinaryBody, "History fallback did not preserve attribution.");
			Require(db.Characters.Find(simpleId) is { IsArchived: true, BodyId: null } &&
				db.CharacterArchives.Find(simpleId) is { LifecycleId: null } archive &&
				JsonSerializer.Deserialize<JsonElement>(archive.WoundHistory).GetArrayLength() == 64,
				"Simple policy did not retain identity and the complete wound history.");
			Require(db.Characters.Find(attributedId) is { IsArchived: true, BodyId: null, HasRetainedAttribution: true } &&
			        db.CharacterArchives.Find(attributedId) is { LifecycleId: null },
				"Expired business detail lost its last attribution link.");
			Require(db.Characters.Find(cleanId) is null && !db.Npcs.Any(x => x.CharacterId == cleanId) &&
				db.CharacterArchives.Find(cleanId) is null, "An unreferenced variable NPC was not deleted.");
			Require(db.Characters.Find(ownerId) is { IsArchived: false, BodyId: not null } &&
			        db.Characters.Find(positionId) is { IsArchived: false, BodyId: not null },
				"Position or owner links must retain the physical graph.");
			Require(db.Characters.Find(cashId) is { IsArchived: false, BodyId: not null } &&
			        db.Characters.Find(pendingId) is { IsArchived: false, BodyId: not null } &&
			        db.Characters.Find(statementId) is { IsArchived: true, BodyId: null } &&
			        db.Characters.Find(ledgerId) is { IsArchived: true, BodyId: null } &&
			        db.Characters.Find(settledId) is { IsArchived: true, BodyId: null },
				"Outstanding balances and magic must hold. Completed statements, counterparties and receipts require archive.");
			Require(db.Characters.Find(protectedArchiveId) is { IsArchived: true, BodyId: null } &&
			        db.CharacterArchives.Find(protectedArchiveId)?.Provenance.Contains("Current r1") == true &&
			        db.Characters.Find(protectedKeepId) is { IsArchived: false, BodyId: not null } &&
			        db.Npcs.Any(x => x.CharacterId == protectedKeepId),
				"Publishing stronger protections did not protect the older population.");
			Require(db.Characters.Find(queuedId) is { IsArchived: true, BodyId: null },
				"Pending command history lost its attribution before the regular log flush.");
			Require(db.Characters.Find(keptId) is { IsArchived: false, BodyId: not null } &&
				db.Characters.Find(recentId) is { IsArchived: false, BodyId: not null }, "Keep or death grace was ignored.");
		}
		native.WorldMock.Verify(x => x.TryGetCharacter(ordinaryId, true), Times.Never);
		Console.WriteLine("maintenance-ordinary=passed disabled-by-default archived-simple deleted-after-final-command-expired archived-after-business-expiry preserved-history held-keep-and-grace no-offline-load");
		Console.WriteLine("ARM03B-maintenance-retention=passed ordinary-history-and-foreign-reference-retained durable-hold");
		Console.WriteLine("ARM03B-maintenance-eligible=passed one-creation-proven-native-NPC-archived");
		Console.WriteLine("ARM03B-maintenance-cleanup=passed real-founder-proposal bounded-scan persisted-receipts no-offline-PC-load no-orphan-materialisation");
		Console.WriteLine("ARM03B-maintenance-qualifier=controlled-world real-EF-MySQL-and-native-NPC-death");
		return 0;
	}
}
