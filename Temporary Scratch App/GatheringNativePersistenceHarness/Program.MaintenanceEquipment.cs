#nullable enable

using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Moq;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Character;
using MudSharp.Character.Name;
using MudSharp.CharacterCreation;
using MudSharp.Communication.Language;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Scheduling;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health;
using MudSharp.Health.Breathing;
using MudSharp.Health.Corpses;
using MudSharp.Health.Strategies;
using MudSharp.Magic;
using MudSharp.Magic.Lifecycle;
using MudSharp.NPC.Templates;
using MudSharp.Planes;
using MudSharp.Work.Projects;
using Db = MudSharp.Models;
using RuntimeNpc = MudSharp.NPC.NPC;

namespace FutureMUD.GatheringNativePersistenceHarness;

internal static partial class GNHProgram
{
	private static int RunMaintenanceEquipment()
	{
		using var database = TestDatabase.CreateFresh("futuremud_land_"); ConfigureNativeDatabase(database.ConnectionString);
		Console.WriteLine($"maintenance-equipment-created={database.Name}");
		var fixture = FixtureSeed.Create(database, "maintenance_equipment", true);
		var clock = new HarnessClock(); using var time = RuntimeClock.Push(clock);
		using (var db = NewIndependentContext(database.ConnectionString))
		{
			db.Database.Migrate();
			foreach (var sql in new[] { "ALTER TABLE Characters AUTO_INCREMENT=1000000", "ALTER TABLE Bodies AUTO_INCREMENT=2000000", "ALTER TABLE CharacterInstances AUTO_INCREMENT=3000000" }) db.Database.ExecuteSqlRaw(sql);
		}
		var seedNative = NativeRuntime.Load(fixture, database.ConnectionString, true);
		ConfigureCastingWorld(seedNative, database.ConnectionString, true);
		SeedRetirementPrototypes(database, seedNative.World.Materials.First().Id, fixture.BodypartId, seedNative.World.BodyPrototypes.First().Id);
		var host = PrepareRetirementHost(database, fixture, clock); var native = host.Native;
		// The revision loader resolves a persisted birthday through the culture, then
		// looks up the optional native language even for a template without skills.
		Mock.Get(native.Actor.Culture).SetupGet(x => x.PrimaryCalendar).Returns(native.World.Calendars.First());
		native.WorldMock.SetupGet(x => x.Languages).Returns(new All<ILanguage>());
		var data = new SimpleCharacterTemplate
		{
			Gameworld = native.World, SelectedName = new PersonalName(new XElement("Name", new XAttribute("culture", 1), new XElement("Element", new XAttribute("usage", "BirthName"), "Retiring Guardian")), native.World),
			SelectedRace = native.Body.Race, SelectedEthnicity = native.Body.Ethnicity, SelectedCulture = native.Actor.Culture,
			SelectedBirthday = native.World.Calendars.First().GetDate("1-month-2000"), SelectedStartingLocation = native.Actor.Location,
			SelectedGender = native.Body.Gender.Enum, SelectedHeight = 1.8, SelectedWeight = 80, SelectedSdesc = "a retiring guardian", SelectedFullDesc = "A native guardian.",
			SelectedAccents = [], SelectedAttributes = [], SelectedCharacteristics = [], SelectedEntityDescriptionPatterns = [], SkillValues = [], SelectedRoles = [], SelectedMerits = [],
			SelectedKnowledges = [], MissingBodyparts = [], SelectedDisfigurements = [], SelectedProstheses = []
		};
		var template = new SimpleNPCTemplate(native.World, DummyAccount.Instance, data, "ARM03B2B guardian");
		var room = native.Actor.Location;
		Mock.Get(room).Setup(x => x.LayerGameItems(It.IsAny<RoomLayer>()))
			.Returns<RoomLayer>(layer => room.GameItems.Where(x => x.RoomLayer == layer));
		IGameItem Goods(string name)
		{
			var item = host.Prototypes.Values.Single(x => x.Name == "ARM03B2B " + name).CreateNew();
			native.World.SaveManager.Flush();
			native.World.Add(item);
			return item;
		}

		RuntimeNpc Actor()
		{
			var npc = (RuntimeNpc)template.CreateNewCharacter(room);
			native.World.Add(npc, true);
			native.World.Add(npc.Body);
			native.World.SaveManager.Flush();
			return npc;
		}

		IGameItem Skeleton(RuntimeNpc npc)
		{
			var corpse = npc.Die()!;
			var component = corpse.GetItemType<MudSharp.GameItems.Components.CorpseGameItemComponent>()!;
			component.Decay = DecayState.Skeletal;
			component.Changed = true;
			native.World.SaveManager.Flush();
			// The controlled room implements native custody rollback, but has no room save queue.
			using var db = NewIndependentContext(database.ConnectionString);
			if (!db.RoomsGameItems.Any(x => x.GameItemId == corpse.Id))
				db.RoomsGameItems.Add(new Db.RoomsGameItems { RoomId = room.Id, GameItemId = corpse.Id });
			db.SaveChanges();
			return corpse;
		}

		var owner = Actor();
		var bag = Goods("bag");
		var nested = Goods("goods");
		bag.GetItemType<IContainer>()!.Put(null, nested, allowMerge: false);
		owner.Body.Get(bag, silent: true);
		var implant = Goods("implant").GetItemType<IImplant>()!;
		var cannula = Goods("cannula").GetItemType<MudSharp.GameItems.Components.CannulaGameItemComponent>()!;
		cannula.SetBodypart(owner.Body.Bodyparts.First());
		var prosthetic = Goods("prosthetic").GetItemType<IProsthetic>()!;
		owner.Body.InstallImplant(implant);
		owner.Body.InstallImplant(cannula);
		owner.Body.InstallProsthetic(prosthetic);
		var fittings = new[] { implant.Parent, cannula.Parent, prosthetic.Parent };
		var fittingIds = fittings.Select(x => x.Id).ToArray();
		bool FittingsIntact() => fittings.All(x => ReferenceEquals(x.InInventoryOf, owner.Body)) &&
			owner.Body.Implants.Contains(implant) && owner.Body.Implants.Contains(cannula) &&
			owner.Body.Prosthetics.Contains(prosthetic);
		var lodged = Goods("goods");
		var wound = new MudSharp.Health.Wounds.SimpleWound(native.World, owner, 1, DamageType.Crushing,
			owner.Body.Bodyparts.First(), lodged, null!, null!);
		owner.Body.AddWound(wound);
		owner.Body.RecalculateItemHelpers();
		native.World.SaveManager.Flush();
		var remains = Skeleton(owner);
		var component = remains.GetItemType<ICorpse>()!;
		using (var db = NewIndependentContext(database.ConnectionString))
		{
			// A stale room link and an auction or craft claim must never both win.
			var prototype = new Db.GameItemComponentProto
			{
				Id = db.GameItemComponentProtos.Max(x => x.Id) + 1, Name = "Saved process", Type = "ActiveCraft",
				Definition = "<Definition/>", Description = "Saved process",
				EditableItem = new() { BuilderDate = RuntimeClock.UtcNow, RevisionStatus = (int)RevisionStatus.Current }
			};
			db.GameItemComponentProtos.Add(prototype);
			var process = new Db.GameItemComponent
			{
				GameItemId = bag.Id, GameItemComponentProtoId = prototype.Id,
				Definition = $"<Definition><Produced><Data><Item>{remains.Id}</Item></Data></Produced></Definition>"
			};
			db.GameItemComponents.Add(process);
			db.SaveChanges();
			foreach (var claimed in new[] { remains, lodged })
			{
				process.Definition = $"<Definition><Produced><Data><Item>{claimed.Id}</Item></Data></Produced></Definition>";
				db.SaveChanges();
				var blocked = RemainsMaintenance.Corpses(native.World, 0, true);
				Require(blocked.Summary.Contains("unresolved equipment") && !remains.Deleted && FittingsIntact() &&
				        ReferenceEquals(lodged, wound.Lodged), "A process claim was ignored.");
			}
			db.GameItemComponents.Remove(process);
			db.SaveChanges();
			var activeBorrow = new Db.MagicSpellLifecycle
			{
				Id = Guid.NewGuid(), State = (int)SpellLifecycleState.Active, CreatorId = owner.Id, SpellId = 1, Grade = 1,
				CreatedUtc = RuntimeClock.UtcNow, UpdatedUtc = RuntimeClock.UtcNow, Family = "borrow", Version = 1,
				Mode = (int)SpellLifecycleMode.TemporaryCleanup, DeadlineUtc = RuntimeClock.UtcNow.AddMinutes(2),
				Provenance = $"<CorpseAnimation version='1' corpse='{remains.Id}' owner='{owner.Id}' body='{owner.Body.Id}' cell='{room.Id}' layer='0'><Source>test</Source></CorpseAnimation>"
			};
			db.MagicSpellLifecycles.Add(activeBorrow);
			db.SaveChanges();
			var borrowed = RemainsMaintenance.Corpses(native.World, 0, true);
			Require(borrowed.Summary.Contains("unresolved equipment") && !remains.Deleted && FittingsIntact() &&
			        ReferenceEquals(lodged, wound.Lodged), "Maintenance moved an unfinished animation's equipment.");
			activeBorrow.State = (int)SpellLifecycleState.Completed;
			db.SaveChanges();
			var claimant = db.GameItems.Find(nested.Id)!;
			var originalEffects = claimant.EffectData;
			claimant.EffectData = $"<Effects><Effect><Type>SpellNpcMission</Type><Effect><ParcelId>{remains.Id}</ParcelId></Effect></Effect></Effects>";
			db.SaveChanges();
			var external = RemainsMaintenance.Corpses(native.World, 0, true);
			Require(external.Summary.Contains("external claim") && !remains.Deleted && FittingsIntact() &&
			        ReferenceEquals(lodged, wound.Lodged), "An external parcel reference was ignored.");
			claimant.EffectData = originalEffects;
			var saved = db.GameItems.Find(remains.Id)!;
			var effects = saved.EffectData;
			saved.EffectData = "<Effects><Effect><Type>Preserved</Type></Effect></Effects>";
			db.SaveChanges();
			var preserved = RemainsMaintenance.Corpses(native.World, 0, true);
			Require(preserved.Summary.Contains("unresolved equipment") && !remains.Deleted && FittingsIntact() &&
			        ReferenceEquals(lodged, wound.Lodged), "An unresolved saved effect was ignored.");
			saved.EffectData = effects;
			db.SaveChanges();
			Console.WriteLine("maintenance-process-claims=passed craft, lodged item, active animation, mission parcel and unresolved saved effect held");
		}
		var preview = RemainsMaintenance.Corpses(native.World, 0, false);
		Console.WriteLine($"equipment-preview {preview.Summary}");
		if (!preview.Summary.Contains("Eligible 1"))
		{
			Console.WriteLine($"equipment-hold {RemainsMaintenance.RuntimeHold(native.World, component)}");
			RemainsMaintenance.TransferEquipment(native.World, component, false);
		}
		Require(preview.Summary.Contains("Would drop 5") && FittingsIntact() && !remains.Deleted &&
		        ReferenceEquals(wound.Lodged, lodged) && ReferenceEquals(bag.InInventoryOf, owner.Body),
			"The preview moved gear or failed to prove all five roots.");

		var originalLayer = remains.RoomLayer;
		var changed = false;
		void MoveCorpse(InventoryState oldState, InventoryState newState, IGameItem item)
		{
			changed = true;
			remains.RoomLayer = RoomLayer.InTrees;
		}
		owner.Body.OnInventoryChange += MoveCorpse;
		try
		{
			RemainsMaintenance.Corpses(native.World, 0, true);
			throw new InvalidOperationException("Equipment committed after the corpse moved.");
		}
		catch (InvalidOperationException error) when (error.Message.Contains("drop location changed"))
		{
			Require(changed && !remains.Deleted && FittingsIntact() && ReferenceEquals(wound.Lodged, lodged) &&
			        ReferenceEquals(bag.InInventoryOf, owner.Body) && ReferenceEquals(nested.ContainedIn, bag),
				"Failed transfer did not restore runtime inventory.");
			using var db = NewIndependentContext(database.ConnectionString);
			Require(db.Wounds.Find(wound.Id)!.LodgedItemId == lodged.Id &&
			        db.BodiesGameItems.Any(x => x.BodyId == owner.Body.Id && x.GameItemId == bag.Id) &&
			        db.BodiesImplants.Count(x => x.BodyId == owner.Body.Id && fittingIds.Contains(x.ImplantId)) == 2 &&
			        db.BodiesProsthetics.Any(x => x.BodyId == owner.Body.Id && x.ProstheticId == prosthetic.Parent.Id) &&
			        !db.RoomsGameItems.Any(x => x.GameItemId == bag.Id || x.GameItemId == lodged.Id || fittingIds.Contains(x.GameItemId)),
				"Failed transfer changed durable inventory.");
			Console.WriteLine("maintenance-equipment-rollback=passed corpse layer changed during inventory callback");
		}
		finally
		{
			owner.Body.OnInventoryChange -= MoveCorpse;
			remains.RoomLayer = originalLayer;
		}
		native.World.SaveManager.Flush();
		var pass = RemainsMaintenance.Corpses(native.World, 0, true);
		Console.WriteLine($"equipment-run {pass.Summary}");
		Require(remains.Deleted && owner.Corpse is null && wound.Lodged is null &&
		        owner.Body.Wounds.Contains(wound) && !owner.Body.AllItems.Any() &&
		        ReferenceEquals(nested.ContainedIn, bag) && ReferenceEquals(bag.Location, room) &&
		        ReferenceEquals(lodged.Location, room) && fittings.All(x => x.InInventoryOf is null && ReferenceEquals(x.Location, room)),
			"The skeleton transfer lost native graph state.");
		using (var db = NewIndependentContext(database.ConnectionString))
		{
			Require(db.GameItems.Find(remains.Id) is null && db.GameItems.Find(nested.Id)!.ContainerId == bag.Id &&
			        db.Wounds.Find(wound.Id) is { LodgedItemId: null } &&
			        !db.BodiesGameItems.Any(x => x.BodyId == owner.Body.Id) &&
			        !db.BodiesImplants.Any(x => x.BodyId == owner.Body.Id) &&
			        !db.BodiesProsthetics.Any(x => x.BodyId == owner.Body.Id) &&
			        db.RoomsGameItems.Count(x => x.RoomId == room.Id && fittingIds.Contains(x.GameItemId)) == 3 &&
			        db.RoomsGameItems.Count(x => x.RoomId == room.Id && (x.GameItemId == bag.Id || x.GameItemId == lodged.Id)) == 2,
				"Durable equipment, wound or room custody was lost.");
		}
		Console.WriteLine("maintenance-equipment=passed nested goods, implant, cannula, prosthetic and lodged item dropped, wound retained");
		var survivor = Actor();
		var obsolete = Skeleton(survivor);
		Require(survivor.Resurrect(room) is not null, "Native resurrection failed.");
		native.World.Add(survivor, true);
		var retained = Goods("goods");
		survivor.Body.Get(retained, silent: true);
		var injury = new MudSharp.Health.Wounds.SimpleWound(native.World, survivor, 1, DamageType.Crushing,
			survivor.Body.Bodyparts.First(), null!, null!, null!);
		survivor.Body.AddWound(injury);
		native.World.SaveManager.Flush();
		var living = RemainsMaintenance.Corpses(native.World, 0, true);
		Console.WriteLine($"equipment-living {living.Summary}");
		using (var db = NewIndependentContext(database.ConnectionString))
		{
			Require(obsolete.Deleted && ReferenceEquals(retained.InInventoryOf, survivor.Body) &&
			        survivor.Body.Wounds.Contains(injury) && db.Wounds.Find(injury.Id)?.BodyId == survivor.Body.Id &&
			        db.BodiesGameItems.Any(x => x.BodyId == survivor.Body.Id && x.GameItemId == retained.Id),
				"Obsolete remains consumed a living owner's wounds or possessions.");
		}
		Console.WriteLine("maintenance-resurrected=passed native resurrection retained gear and injuries");

		// A cloned or made Simple template can still be open in the builder at Current.
		// Publishing a weaker revision must protect existing NPCs while affecting new spawns.
		Require(!template.BuildingCommand(native.Actor, new StringStack("cleanup delete")) &&
		        template.CleanupPolicy == NpcCleanupPolicy.Archive, "The creation revision was weakened in place.");
		var original = template;
		template = (SimpleNPCTemplate)original.CreateNewRevision(native.Actor);
		Require(template.Status == RevisionStatus.UnderDesign && template.CleanupPolicy == NpcCleanupPolicy.Archive &&
		        template.BuildingCommand(native.Actor, new StringStack("cleanup delete")),
			"A new draft did not inherit the policy or refused the override.");
		original.ChangeStatus(RevisionStatus.Revised, "Superseded", DummyAccount.Instance);
		template.ChangeStatus(RevisionStatus.Current, "Published", DummyAccount.Instance);
		native.World.SaveManager.Flush();
		using (var db = NewIndependentContext(database.ConnectionString))
		{
			var policies = CharacterArchiveService.ReadDispositions(db.NpcTemplates.Where(x => x.Id == template.Id), 1);
			Require(policies[(original.Id, original.RevisionNumber)].Effective == NpcCleanupPolicy.Archive &&
			        policies[(template.Id, template.RevisionNumber)].Effective == NpcCleanupPolicy.Delete,
				"Saving a new revision changed the protection of the previous generation.");
		}
		Console.WriteLine("maintenance-revision=passed published Delete cannot remove earlier Archive protection");

		// Follow the same native death through both passes, including during the grace
		// period. The other NPC is alive again and must never be a retirement candidate.
		native.World.SaveManager.Flush();
		var beforeGrace = OrdinaryNpcMaintenance.Inspect(native.World, 0, true);
		Require(beforeGrace.Summary.Contains("Checked 0 ordinary"), "A fresh death bypassed the grace interval.");
		clock.Advance(TimeSpan.FromDays(31));
		var retirement = OrdinaryNpcMaintenance.Inspect(native.World, 0, true);
		Console.WriteLine($"maintenance-after-skeleton {retirement.Summary}");
		using (var db = NewIndependentContext(database.ConnectionString))
		{
			Require(db.Characters.Find(owner.Id) is { IsArchived: true, BodyId: null } &&
			        db.CharacterArchives.Find(owner.Id) is { LifecycleId: null } archive &&
			        JsonSerializer.Deserialize<JsonElement>(archive.WoundHistory).EnumerateArray().Any(x => x.GetProperty("Id").GetInt64() == wound.Id) &&
			        db.Characters.Find(survivor.Id) is { IsArchived: false, BodyId: not null } &&
			        db.BodiesGameItems.Any(x => x.BodyId == survivor.Body.Id && x.GameItemId == retained.Id) &&
			        db.GameItems.Find(nested.Id)?.ContainerId == bag.Id &&
			        db.RoomsGameItems.Count(x => x.RoomId == room.Id && fittingIds.Contains(x.GameItemId)) == 3,
				"Native death, equipment recovery and ordinary archival did not preserve the intended graph.");
		}
		Console.WriteLine("maintenance-after-skeleton=passed native death and recovery, 31-day archive, resurrected survivor intact");
		// Exercise an explicit Delete override with a native character, not just a cloned row.
		var disposable = Actor();
		var bodyId = disposable.Body.Id;
		var disposableId = disposable.Id;
		var empty = Skeleton(disposable);
		var clear = RemainsMaintenance.Corpses(native.World, 0, true);
		Require(empty.Deleted, $"Eligible empty remains were retained. {clear.Summary}");
		clock.Advance(TimeSpan.FromDays(31));
		var deleted = OrdinaryNpcMaintenance.Inspect(native.World, 0, true);
		Console.WriteLine($"maintenance-delete-override {deleted.Summary}");
		using (var db = NewIndependentContext(database.ConnectionString))
		{
			Require(db.Characters.Find(disposableId) is null && db.Bodies.Find(bodyId) is null &&
			        !db.Npcs.Any(x => x.CharacterId == disposableId) && db.CharacterArchives.Find(disposableId) is null &&
			        db.CharacterArchives.Find(owner.Id) is not null && db.Characters.Find(survivor.Id)?.BodyId == survivor.Body.Id,
				"A clean native NPC did not follow the explicit Delete override or disturbed another identity.");
		}
		Console.WriteLine("maintenance-delete-override=passed clean native NPC removed, existing archive and survivor preserved");
		return 0;
	}
}
