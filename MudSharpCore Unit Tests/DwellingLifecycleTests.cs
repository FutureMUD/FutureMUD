#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Movement;
using MudSharp.PerceptionEngine;
using Models = MudSharp.Models;

namespace MudSharp_Unit_Tests;

[TestClass]
public class DwellingLifecycleTests
{
	private sealed class Prototype(IFuturemud world, string definition) : DwellingGameItemComponentProto(
		new Models.GameItemComponentProto
		{
			Id = 1, Definition = definition, Name = "Test dwelling", Description = "Test",
			EditableItem = new Models.EditableItem { Id = 1 }
		}, world)
	{
		internal string Definition => SaveToXml().ToString();
	}

	private sealed class Component(Models.GameItemComponent data, Prototype prototype, IGameItem parent) :
		DwellingGameItemComponent(data, prototype, parent)
	{
		internal XElement Definition => XElement.Parse(SaveToXml());
	}

	private sealed class Camp
	{
		internal readonly Mock<IFuturemud> World = new();
		internal readonly Mock<IExitManager> Exits = new();
		internal readonly Mock<IGameItem> Tent = new();
		internal readonly Mock<IRoom> Outside = new();
		internal readonly Mock<IRoom> Inside = new();
		internal readonly Mock<IRoom> Back = new();
		internal readonly Mock<IRoom> Neighbour = new();
		internal readonly Mock<IRoomOverlayPackage> Package = new();
		internal readonly List<ICharacter> Bystanders = [];
		internal readonly IRoomExit Entrance;
		internal readonly Component Component;

		internal Camp(bool shared = false, bool legacy = false)
		{
			var rooms = new All<IRoom>();
			World.SetupGet(x => x.Rooms).Returns(rooms);
			World.SetupGet(x => x.ExitManager).Returns(Exits.Object);
			World.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
			Package.SetupGet(x => x.Id).Returns(55);
			Package.SetupGet(x => x.RevisionNumber).Returns(0);
			SetupRoom(Outside, 10, false, Mock.Of<IRoomOverlayPackage>(x => x.Id == 1));
			SetupRoom(Inside, 20, true, Package.Object);
			SetupRoom(Back, 21, true, Package.Object);
			SetupRoom(Neighbour, 22, true, Mock.Of<IRoomOverlayPackage>(x => x.Id == 56));
			Outside.SetupGet(x => x.Characters).Returns(Bystanders);
			Outside.SetupGet(x => x.GameItems).Returns([Tent.Object]);
			Tent.SetupGet(x => x.Location).Returns(Outside.Object);
			Tent.SetupGet(x => x.Gameworld).Returns(World.Object);
			Entrance = Link(Outside.Object, Inside.Object);
			Exits.Setup(x => x.GetAllExits(Inside.Object)).Returns([Link(Inside.Object, Outside.Object), Link(Inside.Object, Back.Object)]);
			Exits.Setup(x => x.GetAllExits(Back.Object)).Returns([Link(Back.Object, Inside.Object)]);
			var proto = new Prototype(World.Object, $"<Definition><SharedInterior>{(shared ? 1 : 0)}</SharedInterior></Definition>");
			var definition = new XElement("Definition", new XElement("EntranceCell", 20),
				new XElement("LastExteriorRoom", 10),
				legacy ? null : new XElement("InstanceRooms", new XElement("Room", 20), new XElement("Room", 21)),
				legacy ? null : new XElement("GeneratedPackage", new XAttribute("id", 55), new XAttribute("revision", 0)));
			Component = new Component(new Models.GameItemComponent { Definition = definition.ToString() }, proto, Tent.Object);

			void SetupRoom(Mock<IRoom> room, long id, bool temporary, IRoomOverlayPackage package)
			{
				room.SetupGet(x => x.Id).Returns(id);
				room.SetupGet(x => x.Location).Returns(room.Object);
				room.SetupGet(x => x.Gameworld).Returns(World.Object);
				room.SetupGet(x => x.Temporary).Returns(temporary);
				var overlay = Mock.Of<IRoomOverlay>(x => x.Package == package);
				room.SetupGet(x => x.CurrentOverlay).Returns(overlay);
				room.SetupGet(x => x.Overlays).Returns([overlay]);
				rooms.Add(room.Object);
			}
		}

		internal static IRoomExit Link(IRoom origin, IRoom destination) =>
			Mock.Of<IRoomExit>(x => x.Origin == origin && x.Destination == destination && x.Exit == Mock.Of<IExit>());
	}

	[TestMethod]
	public void CanPackDwelling_CompiledProgRechecksDoorsAndRejectsOrdinaryItems()
	{
		FutureProgTestBootstrap.EnsureInitialised();
		var prog = new FutureProg(FutureProgTestBootstrap.Gameworld, "TestPacking", ProgVariableTypes.Boolean,
			[Tuple.Create(ProgVariableTypes.Item, "tent")], "return canpackdwelling(@tent)");
		Assert.IsTrue(prog.Compile(), prog.CompileError);

		var camp = new Camp();
		camp.Tent.SetupGet(x => x.GetObject).Returns(camp.Tent.Object);
		camp.Tent.SetupGet(x => x.Type).Returns(ProgVariableTypes.Item);
		Assert.IsFalse(prog.ExecuteBool(camp.Tent.Object));
		camp.Tent.Setup(x => x.GetItemType<DwellingGameItemComponent>()).Returns(camp.Component);
		Assert.IsTrue(prog.ExecuteBool(camp.Tent.Object));

		var link = camp.Exits.Object.GetAllExits(camp.Inside.Object).Single(x => x.Destination == camp.Outside.Object);
		Mock.Get(link.Exit).SetupGet(x => x.Door).Returns(Mock.Of<IDoor>());
		Assert.IsFalse(prog.ExecuteBool(camp.Tent.Object));
		camp.Tent.Verify(x => x.Delete(), Times.Never);
	}

	[TestMethod]
	public void CanPack_RegisteredVehicleWithOccupantsInACabinStillBlocksTheEntrance()
	{
		var camp = new Camp();
		var mover = Mock.Of<ICharacter>(x => x.Location == camp.Neighbour.Object);
		var vehicle = new Mock<IMovement>();
		vehicle.SetupGet(x => x.Exit).Returns(camp.Entrance);
		vehicle.SetupGet(x => x.CharacterMovers).Returns([mover]);
		camp.Outside.SetupGet(x => x.RegisteredMovements).Returns([vehicle.Object]);
		Assert.IsFalse(camp.Component.CanPack());
		vehicle.Verify(x => x.Cancel(), Times.Never);
	}

	[TestMethod]
	public void Delete_SharedEntranceStopsOnlyItsOwnRegisteredCrossing()
	{
		var camp = new Camp(shared: true);
		IExit? access = null;
		camp.Exits.Setup(x => x.RegisterTransientExit(It.IsAny<IExit>())).Callback<IExit>(x => access = x);
		camp.Component.Login();
		Assert.IsNotNull(access);

		var queued = new Queue<string>(["north"]);
		var rider = Mock.Of<ICharacter>(x => x.Location == camp.Neighbour.Object && x.QueuedMoveCommands == queued);
		var vehicle = new Mock<IMovement>();
		vehicle.SetupGet(x => x.Exit).Returns(access.RoomExitFor(camp.Outside.Object));
		vehicle.SetupGet(x => x.CharacterMovers).Returns([rider]);
		vehicle.Setup(x => x.Cancel()).Returns(true);
		var passer = new Mock<IMovement>();
		passer.SetupGet(x => x.Exit).Returns(Camp.Link(camp.Outside.Object, camp.Neighbour.Object));
		camp.Outside.SetupGet(x => x.RegisteredMovements).Returns([vehicle.Object, passer.Object]);
		camp.Component.Delete();
		vehicle.Verify(x => x.Cancel(), Times.Once);
		passer.Verify(x => x.Cancel(), Times.Never);
		Assert.AreEqual(0, queued.Count);
		camp.Exits.Verify(x => x.UnregisterTransientExit(access), Times.Once);
		camp.Inside.Verify(x => x.Destroy(It.IsAny<IRoom>()), Times.Never);
	}

	[TestMethod]
	public void Delete_LegacyDwellingDiscoversOnlyItsOwnTemporaryRooms()
	{
		var camp = new Camp(legacy: true);
		camp.Inside.Setup(x => x.ExitsFor(null!, false)).Returns([
			Camp.Link(camp.Inside.Object, camp.Outside.Object),
			Camp.Link(camp.Inside.Object, camp.Back.Object),
			Camp.Link(camp.Inside.Object, camp.Neighbour.Object)]);
		camp.Component.Delete();
		camp.Inside.Verify(x => x.Destroy(camp.Outside.Object), Times.Once);
		camp.Back.Verify(x => x.Destroy(camp.Outside.Object), Times.Once);
		camp.Neighbour.Verify(x => x.Destroy(It.IsAny<IRoom>()), Times.Never);
		camp.World.Verify(x => x.Destroy(It.IsAny<IRoomOverlayPackage>()), Times.Never);
	}

	[TestMethod]
	public void EntranceDescription_BuilderPhraseRoundTripsAndRejectsInvalidLengths()
	{
		var camp = new Camp();
		var actor = Mock.Of<ICharacter>(x => x.OutputHandler == Mock.Of<IOutputHandler>());
		var proto = new Prototype(camp.World.Object, "<Definition />");
		Assert.AreEqual("the building", proto.EntranceDescription);
		Assert.IsTrue(proto.BuildingCommand(actor, new StringStack("entrancedesc the low tent")));
		Assert.IsFalse(proto.BuildingCommand(actor, new StringStack("entrancedesc")));
		Assert.IsFalse(proto.BuildingCommand(actor, new StringStack("entrancedesc " + new string('x', 256))));
		var restored = new Prototype(camp.World.Object, proto.Definition);
		Assert.AreEqual("the low tent", restored.EntranceDescription);
		Assert.AreEqual("building", restored.EntranceKeyword);
	}

	[TestMethod]
	public void CanPack_OnlyTheActualEntranceCrossingBlocksAnOtherwiseEmptyCamp()
	{
		var camp = new Camp();
		var traveller = new Mock<ICharacter>();
		var movement = new Mock<IMovement>();
		traveller.SetupGet(x => x.Movement).Returns(movement.Object);
		camp.Bystanders.Add(traveller.Object);
		camp.Bystanders.Add(Mock.Of<ICharacter>());
		movement.SetupGet(x => x.Exit).Returns(Camp.Link(camp.Outside.Object, camp.Neighbour.Object));
		Assert.IsTrue(camp.Component.CanPack());
		movement.SetupGet(x => x.Exit).Returns(camp.Entrance);
		Assert.IsFalse(camp.Component.CanPack(), "The person starting to enter is still outside.");
		movement.Verify(x => x.Cancel(), Times.Never);
		movement.SetupGet(x => x.Cancelled).Returns(true);
		Assert.IsTrue(camp.Component.CanPack());
	}

	[TestMethod]
	public void CanPack_RejectsOccupantsAndGearInEveryOwnedRoomAndMissingAccess()
	{
		var camp = new Camp();
		camp.Back.SetupGet(x => x.Characters).Returns([Mock.Of<ICharacter>()]);
		Assert.IsFalse(camp.Component.CanPack());
		camp.Back.SetupGet(x => x.Characters).Returns([]);
		camp.Back.SetupGet(x => x.GameItems).Returns([Mock.Of<IGameItem>()]);
		Assert.IsFalse(camp.Component.CanPack());
		camp.Back.SetupGet(x => x.GameItems).Returns([]);
		Assert.IsTrue(camp.Component.CanPack());
		camp.Exits.Setup(x => x.GetAllExits(camp.Inside.Object)).Returns([]);
		Assert.IsFalse(camp.Component.CanPack());
	}

	[TestMethod]
	public void Delete_OverlayChangeRequiresForcedRemovalAndKeepsTheOtherPackage()
	{
		using var database = new InMemoryDatabaseTestScope();
		var camp = new Camp();
		var owned = camp.Inside.Object.CurrentOverlay;
		var alternate = camp.Neighbour.Object.CurrentOverlay;
		camp.Inside.SetupGet(x => x.Overlays).Returns([owned, alternate]);
		camp.Inside.SetupGet(x => x.CurrentOverlay).Returns(alternate);
		database.Context.RoomOverlayPackages.AddRange(
			new Models.RoomOverlayPackage { Id = 55, Name = "Tent", EditableItemId = 31 },
			new Models.RoomOverlayPackage { Id = 56, Name = "Alternate", EditableItemId = 32 });
		database.Context.SaveChanges();

		Assert.IsFalse(camp.Component.CanPack());
		camp.Component.Delete();
		camp.Inside.Verify(x => x.Destroy(camp.Outside.Object), Times.Once);
		camp.Back.Verify(x => x.Destroy(camp.Outside.Object), Times.Once);
		camp.World.Verify(x => x.Destroy(camp.Package.Object), Times.Once);
		camp.World.Verify(x => x.Destroy(alternate.Package), Times.Never);
		Assert.AreEqual(56L, database.Context.RoomOverlayPackages.AsNoTracking().Single().Id);
	}

	[TestMethod]
	public void Delete_LinkedNeighbourIsNeverPartOfTheRecordedInterior()
	{
		using var database = new InMemoryDatabaseTestScope();
		var camp = new Camp();
		camp.Exits.Setup(x => x.GetAllExits(camp.Back.Object)).Returns([Camp.Link(camp.Back.Object, camp.Neighbour.Object)]);
		Assert.IsFalse(camp.Component.CanPack());
		camp.Component.Delete();
		camp.Inside.Verify(x => x.Destroy(camp.Outside.Object), Times.Once);
		camp.Back.Verify(x => x.Destroy(camp.Outside.Object), Times.Once);
		camp.Neighbour.Verify(x => x.Destroy(It.IsAny<IRoom>()), Times.Never);
	}

	[TestMethod]
	public void Delete_SharedEntranceNeverRetiresWorldRooms()
	{
		var camp = new Camp(shared: true);
		Assert.IsFalse(camp.Component.CanPack());
		camp.Component.Delete();
		camp.Inside.Verify(x => x.Destroy(It.IsAny<IRoom>()), Times.Never);
		camp.World.Verify(x => x.Destroy(It.IsAny<IRoomOverlayPackage>()), Times.Never);
	}

	[TestMethod]
	public void ComponentXml_PreservesOwnedRoomsAndExactPackageAcrossLoadAndSave()
	{
		var camp = new Camp();
		var xml = camp.Component.Definition;
		Assert.AreEqual(20L, (long)xml.Element("EntranceCell")!);
		CollectionAssert.AreEqual(new long[] { 20, 21 }, xml.Element("InstanceRooms")!.Elements().Select(x => (long)x).ToArray());
		Assert.AreEqual(55L, (long)xml.Element("GeneratedPackage")!.Attribute("id")!);
		Assert.AreEqual(0, (int)xml.Element("GeneratedPackage")!.Attribute("revision")!);
		Assert.AreEqual(10L, (long)xml.Element("LastExteriorRoom")!);
	}

	[TestMethod]
	public void ForcedRemoval_InboundPartyIsInterruptedOnceAndEveryoneLosesQueuedSteps()
	{
		var camp = new Camp();
		var leader = new Mock<ICharacter>();
		var follower = new Mock<ICharacter>();
		var passing = new Mock<ICharacter>();
		var inbound = new Mock<IMovement>();
		var unrelated = new Mock<IMovement>();
		inbound.SetupGet(x => x.Exit).Returns(camp.Entrance);
		inbound.SetupGet(x => x.CharacterMovers).Returns([leader.Object, follower.Object]);
		inbound.Setup(x => x.Cancel()).Returns(true);
		unrelated.SetupGet(x => x.Exit).Returns(Camp.Link(camp.Outside.Object, camp.Neighbour.Object));
		var actors = new All<ICharacter>();
		camp.World.SetupGet(x => x.Actors).Returns(actors);
		camp.World.SetupGet(x => x.CachedActors).Returns(new All<ICharacter>());
		foreach (var actor in new[] { leader, follower, passing })
		{
			actor.SetupGet(x => x.Id).Returns(actors.Count() + 1L);
			actor.SetupGet(x => x.Location).Returns(camp.Outside.Object);
			actor.SetupGet(x => x.Movement).Returns(actor == passing ? unrelated.Object : inbound.Object);
			actor.SetupGet(x => x.QueuedMoveCommands).Returns(new Queue<string>(["north"]));
			actors.Add(actor.Object);
		}

		var affected = RoomRemoval.LoadedOccupantsAndTravellers(camp.Inside.Object);
		RoomRemoval.Interrupt(affected.Select(x => x.Movement!));
		inbound.Verify(x => x.Cancel(), Times.Once);
		unrelated.Verify(x => x.Cancel(), Times.Never);
		Assert.AreEqual(0, leader.Object.QueuedMoveCommands.Count);
		Assert.AreEqual(0, follower.Object.QueuedMoveCommands.Count);
		Assert.AreEqual(1, passing.Object.QueuedMoveCommands.Count);
	}

	[TestMethod]
	public void Relocation_UsesEachPersistedBodyLocationAndClearsStaleSpatialState()
	{
		using var database = new InMemoryDatabaseTestScope();
		var db = database.Context;
		db.Characters.AddRange(
			new Models.Character { Id = 1, Name = "Camper", EffectData = "<Effects />", BirthdayDate = "1", NeedsModel = "None",
				Location = 20, RoomLayer = 7, RoutePosition = 12, PositionTargetId = 20, PositionTargetType = "Cell" },
			new Models.Character { Id = 2, Name = "Visitor", EffectData = "<Effects />", BirthdayDate = "1", NeedsModel = "None",
				Location = 50, RoomLayer = 5, RoutePosition = 19 });
		db.CharacterInstances.AddRange(
			new Models.CharacterInstance { EffectData = "<Effects />", Id = 1, CharacterId = 1, IsPrimary = true, LocationId = 20, RoomLayer = 7,
				RoutePosition = 12, PositionTargetId = 20, PositionTargetType = "Room:v2" },
			new Models.CharacterInstance { EffectData = "<Effects />", Id = 2, CharacterId = 1, LocationId = 50, RoomLayer = 5, RoutePosition = 19 },
			new Models.CharacterInstance { EffectData = "<Effects />", Id = 3, CharacterId = 2, LocationId = 20, RoomLayer = 7, RoutePosition = 12,
				PositionTargetId = 20, PositionTargetType = "GameItem" });
		db.SaveChanges();
		db.ChangeTracker.Clear();

		RoomRemoval.RelocatePersisted(db, 20, Mock.Of<IRoom>(x => x.Id == 10), RoomLayer.GroundLevel);
		db.SaveChanges();
		db.ChangeTracker.Clear();

		var first = db.Characters.Find(1L)!;
		Assert.AreEqual(10L, first.Location);
		Assert.AreEqual((int)RoomLayer.GroundLevel, first.RoomLayer);
		Assert.IsNull(first.RoutePosition);
		Assert.IsNull(first.PositionTargetId);
		Assert.AreEqual(50L, db.Characters.Find(2L)!.Location);
		var instances = db.CharacterInstances.AsNoTracking().OrderBy(x => x.Id).ToArray();
		Assert.AreEqual(10L, instances[0].LocationId);
		Assert.IsNull(instances[0].PositionTargetId);
		Assert.AreEqual(50L, instances[1].LocationId);
		Assert.AreEqual(19m, instances[1].RoutePosition);
		Assert.AreEqual(10L, instances[2].LocationId);
		Assert.AreEqual((int)RoomLayer.GroundLevel, instances[2].RoomLayer);
		Assert.IsNull(instances[2].RoutePosition);
		Assert.AreEqual(20L, instances[2].PositionTargetId);
	}

	[TestMethod]
	public void ReleaseEmptyPackage_RequiresEmptyExactRevisionAndReleasesItsOwnMetadata()
	{
		using var database = new InMemoryDatabaseTestScope();
		var db = database.Context;
		var camp = new Camp();
		var owned = new Models.RoomOverlayPackage { Id = 55, RevisionNumber = 0, Name = "Tent", EditableItemId = 31 };
		var other = new Models.RoomOverlayPackage { Id = 55, RevisionNumber = 1, Name = "Other revision", EditableItemId = 32 };
		db.EditableItems.AddRange(new Models.EditableItem { Id = 31 }, new Models.EditableItem { Id = 32 });
		db.RoomOverlayPackages.AddRange(owned, other);
		var overlay = new Models.RoomOverlay { Id = 100, RoomId = 20, RoomOverlayPackageId = 55,
			RoomOverlayPackageRevisionNumber = 0, Name = "Tent", RoomName = "Tent", RoomDescription = "Canvas.", AtmosphereType = "gas" };
		db.RoomOverlays.Add(overlay);
		db.SaveChanges();

		DwellingGameItemComponent.ReleaseEmptyPackage(camp.World.Object, camp.Package.Object);
		camp.World.Verify(x => x.Destroy(It.IsAny<IRoomOverlayPackage>()), Times.Never);
		Assert.AreEqual(2, db.RoomOverlayPackages.Count());
		db.RoomOverlays.Remove(overlay);
		db.SaveChanges();
		DwellingGameItemComponent.ReleaseEmptyPackage(camp.World.Object, camp.Package.Object);
		DwellingGameItemComponent.ReleaseEmptyPackage(camp.World.Object, camp.Package.Object);

		Assert.AreEqual(1, db.RoomOverlayPackages.AsNoTracking().Single().RevisionNumber);
		Assert.AreEqual(32L, db.EditableItems.AsNoTracking().Single().Id);
		camp.World.Verify(x => x.Destroy(camp.Package.Object), Times.Once);
	}
}
