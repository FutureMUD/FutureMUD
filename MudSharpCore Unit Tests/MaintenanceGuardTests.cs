#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Discord;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Save;
using MudSharp.Framework.Scheduling;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.Health;
using MudSharp.Magic;
using MudSharp.Movement;
using MudSharp.NPC;
using MudSharp.NPC.Templates;
using MudSharp.PerceptionEngine;
using MudSharp.Traps;
using Db = MudSharp.Models;

namespace MudSharp_Unit_Tests;

[TestClass]
public class MaintenanceGuardTests
{
	[TestMethod]
	public void PhysicalClaims_FlushBeforeRemovalButRefuseReentrantSaves()
	{
		var saves = new Mock<ISaveManager>();
		var world = Mock.Of<IFuturemud>(x => x.SaveManager == saves.Object);
		saves.SetupGet(x => x.Flushing).Returns(true);
		Assert.ThrowsExactly<InvalidOperationException>(() => ServerMaintenanceJobs.FlushPhysicalClaims(world));
		saves.Verify(x => x.Flush(), Times.Never);
		saves.SetupGet(x => x.Flushing).Returns(false);
		ServerMaintenanceJobs.FlushPhysicalClaims(world);
		saves.Verify(x => x.Flush(), Times.Once);
	}

	[TestMethod]
	public void PendingWrites_DistinguishesDeferredFailuresFromLazyLoading()
	{
		var saves = new SaveManager();
		saves.AddLazyLoad(Mock.Of<ILazyLoadDuringIdleTime>());
		Assert.IsFalse(saves.HasPendingWrites);
		var delayed = Mock.Of<ISaveable>();
		saves.RecoverFailedSaveBatch([delayed], new HashSet<ISaveable>());
		Assert.IsTrue(saves.HasPendingWrites);
		saves.Abort(delayed);
		Assert.IsFalse(saves.HasPendingWrites);
	}

	[TestMethod]
	[DataRow(RevisionStatus.Current)]
	[DataRow(RevisionStatus.Revised)]
	[DataRow(RevisionStatus.PendingRevision)]
	[DataRow(RevisionStatus.Obsolete)]
	[DataRow(RevisionStatus.Rejected)]
	public void CleanupPolicy_CannotWeakenTheCreationRevisionInPlace(RevisionStatus status)
	{
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		var template = (SimpleNPCTemplate)RuntimeHelpers.GetUninitializedObject(typeof(SimpleNPCTemplate));
		typeof(EditableItem).GetProperty(nameof(EditableItem.Status))!.SetValue(template, status);
		Assert.IsFalse(template.BuildingCommand(actor.Object, new StringStack("cleanup delete")));
		Assert.AreEqual(NpcCleanupPolicy.Keep, template.CleanupPolicy);
		Assert.IsFalse(template.Changed);
	}

	[TestMethod]
	[DataRow("Simple", "<Definition/>", NpcCleanupPolicy.Archive)]
	[DataRow("Variable", "<Definition/>", NpcCleanupPolicy.Delete)]
	[DataRow("Variable", "<Definition><DeadNpcCleanup>Archive</DeadNpcCleanup></Definition>", NpcCleanupPolicy.Archive)]
	[DataRow("Simple", "<Definition><DeadNpcCleanup>Delete</DeadNpcCleanup></Definition>", NpcCleanupPolicy.Delete)]
	[DataRow("Variable", "<Definition><DeadNpcCleanup>Keep</DeadNpcCleanup></Definition>", NpcCleanupPolicy.Keep)]
	[DataRow("Variable", "<Definition><DeadNpcCleanup>2</DeadNpcCleanup></Definition>", NpcCleanupPolicy.Keep)]
	[DataRow("Variable", "<Definition><DeadNpcCleanup>Delete</DeadNpcCleanup><DeadNpcCleanup>Keep</DeadNpcCleanup></Definition>", NpcCleanupPolicy.Keep)]
	[DataRow("Other", "<Definition><DeadNpcCleanup>Delete</DeadNpcCleanup></Definition>", NpcCleanupPolicy.Keep)]
	[DataRow("Variable", "<damaged", NpcCleanupPolicy.Keep)]
	[DataRow("Variable", "<wrong/>", NpcCleanupPolicy.Keep)]
	[DataRow("Variable", "<Definition><deadnpccleanup>Keep</deadnpccleanup></Definition>", NpcCleanupPolicy.Keep)]
	[DataRow("Variable", "<Definition><DeadNpcCleanup xml:lang='en'>Delete</DeadNpcCleanup></Definition>", NpcCleanupPolicy.Keep)]
	public void OrdinaryNpcPolicy_UsesDefinitionAndFailsClosed(string type, string xml, NpcCleanupPolicy expected) =>
		Assert.AreEqual(expected, CharacterArchiveService.OrdinaryPolicy(type, xml));

	[TestMethod]
	public void OrdinaryPage_PrefiltersPersistedClaimsAndRespectsDeathGraceAndCursor()
	{
		using var db = new FuturemudDatabaseContext(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), options => options.EnableNullChecks(false)).Options);
		var cutoff = new DateTime(2026, 12, 16, 0, 0, 0, DateTimeKind.Utc);
		foreach (var id in Enumerable.Range(1, 12))
		{
			db.Npcs.Add(new Db.Npc
			{
				Id = id, CharacterId = id, TemplateId = 4, TemplateRevnum = 3,
				Character = new Db.Character
				{
					Id = id, BodyId = id + 100, Body = new Db.Body
					{
						Id = id + 100, EffectData = id == 8 ? "<bad" : "<Effects/>"
					},
					AccountId = id == 10 ? 100 : null,
					Status = (int)CharacterStatus.Deceased,
					State = (int)(id == 11 ? CharacterState.Awake : CharacterState.Dead),
					EffectData = id == 7 ? "<Effects><Effect/></Effects>" : "<Effects />",
					DeathTime = id == 12 ? cutoff.AddTicks(1) : cutoff
				}
			});
		}
		db.BodiesSeveredParts.Add(new Db.BodiesSeveredParts { BodiesId = 102, BodypartProtoId = 6 });
		db.Infections.Add(new Db.Infection { Id = 1, OwnerId = 103 });
		db.BodiesGameItems.Add(new Db.BodiesGameItems { GameItemId = 2, BodyId = 104 });
		db.MagicSpellOwnedEntities.AddRange(
			new Db.MagicSpellOwnedEntity { Kind = (int)SpellOwnedEntityKind.Body, EntityId = 105 },
			new Db.MagicSpellOwnedEntity { Kind = (int)SpellOwnedEntityKind.AutonomousCharacter, EntityId = 6 });
		db.SaveChanges();
		db.ChangeTracker.Clear();
		var page = OrdinaryNpcMaintenance.ReadPage(db, 1, cutoff);
		CollectionAssert.AreEqual(Enumerable.Range(2, 8).Select(x => (long)x).ToArray(), page.Select(x => x.CharacterId).ToArray());
		Assert.IsTrue(page[0].HasSeveredParts);
		Assert.IsTrue(page[1].HasInfections);
		Assert.IsTrue(page[2].HasPossessions);
		Assert.IsTrue(page[3].SpellOwned && page[4].SpellOwned);
		Assert.IsFalse(NpcArchiveReferencePolicy.IsEmptyEffects(page[5].CharacterEffects));
		Assert.IsFalse(NpcArchiveReferencePolicy.IsEmptyEffects(page[6].BodyEffects));
		Assert.IsFalse(page[7].HasInfections || page[7].HasPossessions || page[7].HasSeveredParts || page[7].SpellOwned);
		Assert.IsTrue(NpcArchiveReferencePolicy.IsEmptyEffects(page[7].CharacterEffects));
		Assert.IsTrue(NpcArchiveReferencePolicy.IsEmptyEffects(page[7].BodyEffects));
		Assert.IsFalse(db.ChangeTracker.Entries().Any());
	}

	[TestMethod]
	public void ItemReport_TypedComponentsExcludeOnlyActualChildrenAndRecheckChangedPayloads()
	{
		using var db = new FuturemudDatabaseContext(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), options => options.EnableNullChecks(false)).Options);
		var next = 1;
		Db.GameItemComponent Component(string type, string xml)
		{
			var id = next++;
			db.GameItemComponentProtos.Add(new Db.GameItemComponentProto { Id = id, RevisionNumber = 3, Type = type });
			var component = new Db.GameItemComponent { Id = id, GameItemId = 100, GameItemComponentProtoId = id,
				GameItemComponentProtoRevision = 3, Definition = $"<Definition>{xml}</Definition>" };
			db.GameItemComponents.Add(component);
			return component;
		}

		Component("Belt", "<Connected>1</Connected><Connected>1</Connected>");
		Component("BoltAction", "<ChamberedRound>2</ChamberedRound><Magazine>3</Magazine>");
		Component("Laser", "<PowerPack>4</PowerPack><RemainingUses>10</RemainingUses>");
		Component("Bow", "<Loaded>5</Loaded>");
		Component("Crossbow", "<Loaded>6</Loaded><Magazine><Item>11</Item></Magazine>");
		Component("Pile", "<Contained>7</Contained>");
		Component("Container", "<Contained>8</Contained><Locks><Lock>9</Lock></Locks>");
		Component("Sheath", "<Content />");
		Component("Unrelated", "<Loaded>10</Loaded>");
		var changing = Component("Sheath", "<Contents><Content>100</Content></Contents>");
		db.SaveChanges();
		var documents = new PhysicalReferenceDocuments();
		var ids = Enumerable.Range(1, 11).Select(x => (long)x).Append(100).ToArray();
		var result = ComponentItemClaims.Exclude(db, ids, documents);
		Assert.IsFalse(result.Incomplete);
		Assert.AreEqual(10, result.Protected);
		CollectionAssert.AreEqual(new long[] { 10, 100 }, result.Candidates);
		changing.Definition = "<Definition><Content>10</Content></Definition>";
		db.SaveChanges();
		CollectionAssert.AreEqual(new long[] { 100 }, ComponentItemClaims.Exclude(db, ids, documents).Candidates);
		changing.Definition = "<bad";
		db.SaveChanges();
		result = ComponentItemClaims.Exclude(db, ids, documents);
		Assert.IsTrue(result.Incomplete);
		CollectionAssert.AreEqual(new long[] { 10, 100 }, result.Candidates);
		changing.Definition = "<Definition><Content>not-an-id</Content></Definition>";
		db.SaveChanges();
		Assert.IsTrue(ComponentItemClaims.Exclude(db, ids, documents).Incomplete);
	}

	[TestMethod]
	public void ProcessClaims_CraftMatchesOnlyDetachedItemsAndProducts()
	{
		var definition = XElement.Parse("""
			<Definition>
				<Consumed>
					<Input inputid="601"><Data><Original>602</Original><Consumed>41</Consumed></Data></Input>
					<Input><Data><ConsumedItems><ConsumedItem>42</ConsumedItem><ConsumedItem>43</ConsumedItem></ConsumedItems></Data></Input>
					<Input><Data><OriginalItem>603</OriginalItem><Id>604</Id></Data></Input>
					<Input><NoData /></Input>
				</Consumed>
				<Produced id="605"><Data><Item>44</Item></Data></Produced>
			</Definition>
			""");
		CollectionAssert.AreEqual(new long[] { 41, 42, 43, 44 }, ProcessItemClaims.Craft(definition).ToArray());
	}

	[TestMethod]
	public void ProcessClaims_AuctionMatchesLegacyActiveAndUnclaimedItemsOnly()
	{
		var definition = XElement.Parse("""
			<Definition>
				<ActiveItem item="41" character="701"/>
				<ActiveItem assetid="42" assettype="GameItem" sellerid="702"/>
				<ActiveItem assetid="703" assettype="Property"/>
				<Unclaimed><ActiveItem assetid="43" assettype="GameItem"/><Bid>704</Bid></Unclaimed>
				<Result assetid="705" assettype="GameItem"/>
			</Definition>
			""");
		CollectionAssert.AreEqual(new long[] { 41, 42, 43 }, ProcessItemClaims.Auction(definition).ToArray());
	}

	[TestMethod]
	[DataRow("true")]
	[DataRow("false")]
	public void Cannula_UnresolvedConnectorPreventsDetachment(string independent)
	{
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.BodypartPrototypes).Returns(new All<IBodypart>());
		var parent = Mock.Of<IGameItem>(x => x.Gameworld == world.Object);
		var component = new CannulaGameItemComponent(new Db.GameItemComponent
		{
			Id = 1,
			Definition = $"<Definition><TargetBodypart>1</TargetBodypart><ConnectedItems><Item id='99' independent='{independent}' connectiontype='0-Tube-false'/></ConnectedItems></Definition>"
		}, null!, parent);
		Assert.IsFalse(component.ConnectedItems.Any());
		Assert.IsFalse(component.CanDetachFromRemains);
	}

	[TestMethod]
	[DataRow("empty skeleton", true)]
	[DataRow("active again", true)]
	[DataRow("dead player", false)]
	[DataRow("not skeletal", false)]
	[DataRow("suspended", false)]
	[DataRow("retired", false)]
	[DataRow("inconsistent death", false)]
	[DataRow("sleeve", false)]
	[DataRow("different body", false)]
	[DataRow("unknown body", false)]
	[DataRow("stale instance", false)]
	[DataRow("preserved", false)]
	[DataRow("carried", false)]
	[DataRow("contained", false)]
	[DataRow("not in room", false)]
	[DataRow("unregistered", false)]
	[DataRow("owned", false)]
	[DataRow("gear", false)]
	[DataRow("implant", false)]
	[DataRow("prosthetic", false)]
	[DataRow("lodged", false)]
	[DataRow("container", false)]
	[DataRow("warn", false)]
	public void RuntimeHold_RequiresExactIdentityAndUnencumberedLooseRemains(string scenario, bool eligible)
	{
		var world = new Mock<IFuturemud>(MockBehavior.Strict);
		var room = new Mock<IRoom>();
		var item = new Mock<IGameItem>();
		var other = Mock.Of<IGameItem>();
		var owner = new Mock<ICharacter>();
		if (scenario != "dead player") owner.As<INPC>();
		var body = new Mock<IBody>();
		var corpse = new Mock<ICorpse>();
		item.SetupGet(x => x.Id).Returns(11);
		item.SetupGet(x => x.Location).Returns(room.Object);
		item.Setup(x => x.GetItemType<ICorpse>()).Returns(corpse.Object);
		corpse.SetupGet(x => x.Parent).Returns(item.Object);
		corpse.SetupGet(x => x.OriginalBody).Returns(body.Object);
		corpse.SetupGet(x => x.OriginalBodyId).Returns(scenario == "unknown body" ? 0 : 8);
		corpse.SetupGet(x => x.OriginalCharacter).Returns(owner.Object);
		corpse.SetupGet(x => x.RepresentsFinalCharacterDeath).Returns(scenario != "sleeve");
		corpse.SetupGet(x => x.Decay).Returns(scenario == "not skeletal" ? DecayState.Decaying : DecayState.Skeletal);
		body.SetupGet(x => x.Id).Returns(8);
		owner.SetupGet(x => x.Id).Returns(7);
		owner.SetupGet(x => x.Body).Returns(scenario == "different body" ? Mock.Of<IBody>(x => x.Id == 8) : body.Object);
		owner.SetupGet(x => x.Corpse).Returns(corpse.Object);
		owner.SetupGet(x => x.Status).Returns(scenario switch
		{
			"active again" or "inconsistent death" => CharacterStatus.Active,
			"suspended" => CharacterStatus.Suspended, "retired" => CharacterStatus.Retired,
			_ => CharacterStatus.Deceased
		});
		owner.SetupGet(x => x.State).Returns(scenario is "active again" or "retired" or "suspended"
			? CharacterState.Awake : CharacterState.Dead);
		world.SetupGet(x => x.Items).Returns(scenario == "unregistered" ? new All<IGameItem>() : new All<IGameItem> { item.Object });
		world.SetupGet(x => x.Actors).Returns(new All<ICharacter>());
		world.SetupGet(x => x.CachedActors).Returns(scenario == "stale instance"
			? new All<ICharacter> { Mock.Of<ICharacter>(x => x.Id == 7) } : new All<ICharacter> { owner.Object });
		if (scenario != "not in room") room.Setup(x => x.LayerGameItems(It.IsAny<RoomLayer>())).Returns([item.Object]);

		switch (scenario)
		{
			case "contained": item.SetupGet(x => x.ContainedIn).Returns(other); break;
			case "carried": item.SetupGet(x => x.InInventoryOf).Returns(body.Object); break;
			case "preserved": item.Setup(x => x.AffectedBy<ICorpsePreservationEffect>()).Returns(true); break;
			case "owned": item.SetupGet(x => x.HasOwner).Returns(true); break;
			case "gear": body.SetupGet(x => x.AllItems).Returns([other]); break;
			case "implant": body.SetupGet(x => x.Implants).Returns([Mock.Of<IImplant>()]); break;
			case "prosthetic": body.SetupGet(x => x.Prosthetics).Returns([Mock.Of<IProsthetic>()]); break;
			case "lodged": body.SetupGet(x => x.Wounds).Returns([Mock.Of<IWound>(x => x.Lodged == other)]); break;
			case "container": item.SetupGet(x => x.ShallowItems).Returns([item.Object, other]); break;
			case "warn": item.SetupGet(x => x.WarnBeforePurge).Returns(true); break;
		}

		var reason = RemainsMaintenance.RuntimeHold(world.Object, corpse.Object);
		Assert.AreEqual(eligible, reason is null, reason ?? "");
		world.Verify(x => x.TryGetCharacter(It.IsAny<long>(), It.IsAny<bool>()), Times.Never);
		item.Verify(x => x.Delete(), Times.Never);
	}

	[TestMethod]
	public void RuntimeHold_UnresolvedNativeReferenceNeverInvokesLazyOwnerGetter()
	{
		var corpse = (CorpseGameItemComponent)RuntimeHelpers.GetUninitializedObject(typeof(CorpseGameItemComponent));
		typeof(CorpseGameItemComponent).GetField("_originalBodyId", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(corpse, 23L);
		var world = new Mock<IFuturemud>(MockBehavior.Strict);
		Assert.AreEqual("unresolved or other body", RemainsMaintenance.RuntimeHold(world.Object, corpse));
		world.VerifyNoOtherCalls();
	}

	[TestMethod]
	public void TrackCap_OnlySelectsOldestRegisteredLiveRowsWithinLimit()
	{
		var pending = new Mock<ITrack>(MockBehavior.Strict);
		pending.SetupGet(x => x.Deleted).Returns(false);
		pending.As<ILateInitialisingItem>().SetupGet(x => x.IdHasBeenRegistered).Returns(false);
		var tracks = new[] { Mock.Of<ITrack>(x => x.Id == 7), Mock.Of<ITrack>(x => x.Id == 2 && x.Deleted),
			Mock.Of<ITrack>(x => x.Id == 8), pending.Object, Mock.Of<ITrack>(x => x.Id == 4) };
		CollectionAssert.AreEqual(new[] { 4L, 7L }, Track.OldestTracks(tracks, 2).Select(x => x.Id).ToArray());
		pending.VerifyGet(x => x.Id, Times.Never);
		var world = new Mock<IFuturemud>();
		world.Setup(x => x.GetStaticInt("MaximumTrackCount")).Returns(-1);
		Assert.ThrowsExactly<InvalidOperationException>(() => Track.ExcessCount(world.Object));
	}

	[TestMethod]
	public void MaskExpiredDetails_ProtectsOldPayloadBeforeBatchAndKeepsReplayIdentity()
	{
		var now = new DateTime(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc);
		var row = new Db.DiscordRemoteInvocation
		{
			Id = "nonce", Fingerprint = "hash", Status = "confirmation", Arguments = "private",
			ResultText = "result", ConfirmationId = "ticket", CreatedUtc = now.AddDays(-30)
		};
		DiscordRemoteStore.MaskExpiredDetails(row, now);
		Assert.AreEqual("private", row.Arguments);
		DiscordRemoteStore.MaskExpiredDetails(row, now.AddTicks(1));
		Assert.IsTrue(row.DetailsExpired);
		Assert.AreEqual("expired", row.Status);
		Assert.AreEqual("", row.Arguments);
		Assert.AreEqual(DiscordRemoteStore.ExpiredText, row.ResultText);
		Assert.IsNull(row.ConfirmationId);
		Assert.AreEqual("nonce", row.Id);
		Assert.AreEqual("hash", row.Fingerprint);
	}

	[TestMethod]
	[DataRow("pickup")]
	[DataRow("container")]
	[DataRow("move")]
	[DataRow("removed")]
	[DataRow("demoted")]
	[DataRow("contents")]
	[DataRow("trailing")]
	public void Purge_ChangedRoomTargetsAndAmbiguousSyntaxNeverDelete(string scenario)
	{
		var room = new Mock<IRoom>();
		var actor = new Mock<ICharacter>();
		var account = new Mock<IAccount>();
		account.SetupGet(x => x.Id).Returns(123);
		account.SetupGet(x => x.Authority).Returns(Mock.Of<IAuthority>(x => x.Level == PermissionLevel.Admin));
		actor.SetupGet(x => x.Account).Returns(account.Object);
		actor.SetupGet(x => x.PermissionLevel).Returns(PermissionLevel.Admin);
		actor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		actor.SetupGet(x => x.Location).Returns(room.Object);
		actor.SetupGet(x => x.Gameworld).Returns(Mock.Of<IFuturemud>());
		var item = new Mock<IGameItem>();
		item.SetupGet(x => x.Id).Returns(1);
		item.SetupGet(x => x.Location).Returns(room.Object);
		item.SetupGet(x => x.WarnBeforePurge).Returns(true);
		item.SetupGet(x => x.DeepItems).Returns([item.Object]);
		var contents = new List<IGameItem> { item.Object };
		room.Setup(x => x.LayerGameItems(It.IsAny<RoomLayer>())).Returns(contents);
		actor.Setup(x => x.TargetLocalItem("box")).Returns(item.Object);
		Accept? confirmation = null;
		actor.Setup(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()))
			.Callback<IEffect, TimeSpan>((effect, _) => confirmation = (Accept)effect);
		typeof(StaffModule).GetMethod("Purge", BindingFlags.NonPublic | BindingFlags.Static)!
			.Invoke(null, [actor.Object, scenario == "trailing" ? "purge box extra" : "purge"]);
		if (scenario == "trailing") Assert.IsNull(confirmation);
		else
		{
			Assert.IsNotNull(confirmation);
			switch (scenario)
			{
				case "pickup": item.SetupGet(x => x.InInventoryOf).Returns(Mock.Of<IBody>()); break;
				case "container": item.SetupGet(x => x.ContainedIn).Returns(Mock.Of<IGameItem>()); break;
				case "move": actor.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>()); break;
				case "removed": contents.Clear(); break;
				case "demoted": actor.SetupGet(x => x.PermissionLevel).Returns(PermissionLevel.Player); break;
				case "contents": item.SetupGet(x => x.DeepItems).Returns([item.Object, Mock.Of<IGameItem>()]); break;
			}
			confirmation.Proposal.Accept();
		}
		item.Verify(x => x.Delete(), Times.Never);
	}

	[TestMethod]
	[DataRow("Trap", true)]
	[DataRow("TrapReset", true)]
	[DataRow("TrapPayloadSchedule", true)]
	[DataRow("TrapSpentCleanup", true)]
	[DataRow("TrapComponentReservation", false)]
	[DataRow("TrapKnowledge", false)]
	[DataRow("Other", false)]
	public void ClearTraps_OfflineSearchOnlyRecognisesSavedAnchorEffects(string type, bool expected)
	{
		var data = $"<Effects><Effect><Type>{type}</Type><Definition><Type>Trap</Type></Definition></Effect></Effects>";
		Assert.AreEqual(expected, OfflineTrapAnchors.HasTrap(data));
	}

	[TestMethod]
	public void ItemReport_RecognisesTypedIncomingOwnershipAndSavedPositions()
	{
		using var db = new FuturemudDatabaseContext(
			new DbContextOptionsBuilder<FuturemudDatabaseContext>()
				.UseInMemoryDatabase(Guid.NewGuid().ToString(), options => options.EnableNullChecks(false)).Options);
		db.GameItems.AddRange(Enumerable.Range(1, 5).Select(id => new Db.GameItem { Id = id }));
		db.GameItems.AddRange(
			new Db.GameItem { Id = 6, PositionTargetId = 1, PositionTargetType = "GameItem" },
			new Db.GameItem { Id = 7, OwnerId = 2, OwnerType = "Item" },
			new Db.GameItem { Id = 8, OwnerId = 5, OwnerType = "Character" });
		db.Characters.Add(new Db.Character { Id = 1, PositionTargetId = 3, PositionTargetType = "GameItem" });
		db.CharacterInstances.Add(new Db.CharacterInstance { Id = 1, PositionTargetId = 4, PositionTargetType = "Item" });
		db.SaveChanges();
		CollectionAssert.AreEqual(new long[] { 5 }, ItemCustodyReport.WithoutKnownClaims(db).Select(x => x.Id).ToArray());
		CollectionAssert.AreEqual(new long[] { 5 }, ItemCustodyReport.UnplacedItems(db, [1, 2, 3, 4, 5, 6, 7, 8]));
	}

	[TestMethod]
	public void ClearTraps_ResolvesNestedSecondaryInventoryWithoutLoadingUnrelatedPlayers()
	{
		using var db = new FuturemudDatabaseContext(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), options => options.EnableNullChecks(false)).Options);
		const string timer = "<Effects><Effect><Type>TrapPayloadSchedule</Type></Effect></Effects>";
		foreach (var id in new long[] { 1, 2, 3, 4 })
		{
			db.Characters.Add(new Db.Character { Id = id, BodyId = id, EffectData = id == 4 ? timer : "<Effects/>" });
			db.CharacterInstances.Add(new Db.CharacterInstance
			{
				Id = id, BodyId = id + 10, CharacterId = id, IsPrimary = false, IsEmbodied = id != 3,
				PersistencePolicy = (int)(id == 2 ? CharacterInstancePersistencePolicy.DespawnOnReboot :
					CharacterInstancePersistencePolicy.Persistent)
			});
			db.GameItems.Add(new Db.GameItem { Id = id, ContainerId = id + 20, EffectData = timer });
			db.GameItems.Add(new Db.GameItem { Id = id + 20, EffectData = "<Effects/>" });
			db.BodiesGameItems.Add(new Db.BodiesGameItems { GameItemId = id + 20, BodyId = id + 10 });
		}
		db.SaveChanges();
		var scan = OfflineTrapAnchors.Discover(db, _ => false, id => id == 4);
		Assert.IsTrue(scan.Items.SetEquals([1L, 2L, 3L]));
		Assert.IsTrue(scan.Characters.SetEquals([4L]));
		Assert.IsTrue(scan.Owners.SetEquals([1L, 4L]));
	}

	[TestMethod]
	public void ClearTraps_ReplacementOrNewTimerInvalidatesConfirmationAndCallbacksOnlyRemoveApprovedEffects()
	{
		var world = new Mock<IFuturemud>();
		var room = new Mock<IRoom>();
		room.SetupGet(x => x.Gameworld).Returns(world.Object);
		room.SetupGet(x => x.Id).Returns(1);
		world.SetupGet(x => x.Rooms).Returns(new All<IRoom> { room.Object });
		world.SetupGet(x => x.Items).Returns(new All<IGameItem>());
		world.SetupGet(x => x.Actors).Returns(new All<ICharacter>());
		world.SetupGet(x => x.Characters).Returns(new All<ICharacter>());
		world.SetupGet(x => x.CachedActors).Returns(new All<ICharacter>());
		var first = new TrapEffect(room.Object, Mock.Of<ITrapTemplate>());
		var second = new TrapEffect(room.Object, Mock.Of<ITrapTemplate>());
		var effects = new List<IEffect> { first };
		room.SetupGet(x => x.Effects).Returns(effects);
		var confirmed = TrapModule.TrapCleanupTargets(world.Object);
		effects[0] = second;
		Assert.AreEqual(-1, TrapModule.DeleteAllTraps(world.Object, confirmed));
		effects[0] = first;
		var timer = new TrapResetEffect(room.Object, first.InstanceId);
		effects.Add(timer);
		Assert.AreEqual(-1, TrapModule.DeleteAllTraps(world.Object, confirmed));
		room.Verify(x => x.RemoveEffect(It.IsAny<IEffect>(), true), Times.Never);
		room.Setup(x => x.RemoveEffect(It.IsAny<IEffect>(), true)).Callback<IEffect, bool>((effect, _) =>
		{
			effects.Remove(effect);
			if (ReferenceEquals(effect, first)) effects.Add(second);
		});
		Assert.AreEqual(1, TrapModule.DeleteAllTraps(world.Object, TrapModule.TrapCleanupTargets(world.Object)));
		Assert.AreSame(second, effects.Single());
	}

	[TestMethod]
	[DataRow("NaN")]
	[DataRow("Infinity")]
	[DataRow("123 extra")]
	[DataRow("1.7E308")]
	public void Decay_InvalidOrOverflowingAdjustmentLeavesEveryCorpseUnchanged(string value)
	{
		var actor = new Mock<ICharacter>();
		var room = new Mock<IRoom>();
		actor.SetupGet(x => x.Location).Returns(room.Object);
		actor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		var first = new Mock<ICorpse>();
		var second = new Mock<ICorpse>();
		first.SetupProperty(x => x.DecayPoints, 1);
		second.SetupProperty(x => x.DecayPoints, double.MaxValue);
		room.Setup(x => x.LayerGameItems(It.IsAny<RoomLayer>())).Returns([
			Mock.Of<IGameItem>(x => x.GetItemType<ICorpse>() == first.Object),
			Mock.Of<IGameItem>(x => x.GetItemType<ICorpse>() == second.Object)
		]);
		typeof(StorytellerModule).GetMethod("Decay", BindingFlags.NonPublic | BindingFlags.Static)!
			.Invoke(null, [actor.Object, "decay " + value]);
		Assert.AreEqual(1d, first.Object.DecayPoints);
		Assert.AreEqual(double.MaxValue, second.Object.DecayPoints);
	}

	[TestMethod]
	[DataRow("demote")]
	[DataRow("account")]
	[DataRow("revision")]
	[DataRow("refuse")]
	[DataRow("accept")]
	public void Maintenance_ScheduleAcceptanceBindsActorAccountAndReviewedRevision(string scenario)
	{
		var world = new Mock<IFuturemud>();
		var actor = new Mock<ICharacter>();
		var account = new Mock<IAccount>();
		account.SetupGet(x => x.Id).Returns(7);
		account.SetupGet(x => x.Authority).Returns(Mock.Of<IAuthority>(x => x.Level == PermissionLevel.Founder));
		actor.SetupGet(x => x.Account).Returns(account.Object);
		actor.SetupGet(x => x.Gameworld).Returns(world.Object);
		actor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		actor.SetupGet(x => x.PermissionLevel).Returns(PermissionLevel.Founder);
		var saved = new List<MaintenanceTaskInfo>();
		var service = new ServerMaintenanceService(world.Object, TimeProvider.System, ServerMaintenanceJobs.Create(world.Object),
			new Dictionary<string, Db.ServerMaintenanceTask>(), saved.Add);
		world.SetupGet(x => x.ServerMaintenance).Returns(service);
		var proposals = new List<Accept>();
		actor.Setup(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()))
			.Callback<IEffect, TimeSpan>((effect, _) => proposals.Add((Accept)effect));
		var command = typeof(ImplementorModule).GetMethod("Maintenance", BindingFlags.NonPublic | BindingFlags.Static)!;
		foreach (var tail in new[] { "1m 24:00", "1m 00:30 extra", "0m", "1d 3:00" })
		{
			command.Invoke(null, [actor.Object, "maintenance schedule orphans " + tail]);
			Assert.AreEqual(0, proposals.Count, tail);
		}
		foreach (var tail in new[] { "playerlogs 30 4", "shopperlogs 0", "visits 30", "shopperlogs default 1",
			         "hospitals 90 1", "restaurants 15d extra", "shopperlogs 12d 10 1" })
		{
			command.Invoke(null, [actor.Object, "maintenance retain " + tail]);
			Assert.AreEqual(0, proposals.Count, tail);
		}
		command.Invoke(null, [actor.Object, "maintenance retain shopperlogs 20d 7"]);
		Assert.IsEmpty(saved);
		proposals.Single().Proposal.Accept();
		Assert.AreEqual(20, saved.Single().Retention!.Days);
		Assert.AreEqual(7, saved.Single().Retention!.MinimumPerShopper);
		Assert.IsNull(saved.Single().IntervalMinutes);
		proposals.Clear();
		saved.Clear();
		command.Invoke(null, [actor.Object, "maintenance schedule orphans 2h 11:30"]);

		var proposal = proposals.Single().Proposal;
		Assert.AreEqual(0, saved.Count);
		switch (scenario)
		{
			case "account": account.SetupGet(x => x.Id).Returns(9); break;
			case "demote": actor.SetupGet(x => x.PermissionLevel).Returns(PermissionLevel.HighAdmin); break;
			case "revision": service.Configure("orphans", 0, 99, null, null); saved.Clear(); break;
			case "refuse": proposal.Reject(); break;
		}
		if (scenario != "refuse") proposal.Accept();
		if (scenario == "accept")
		{
			Assert.AreEqual(120, saved.Single().IntervalMinutes);
			Assert.AreEqual(7L, saved.Single().ConfiguredByAccountId);
			Assert.AreEqual(new TimeSpan(11, 30, 0), saved.Single().NextRunUtc!.Value.TimeOfDay);
		}
		else Assert.AreEqual(0, saved.Count);
	}
}
