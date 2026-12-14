#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body.Needs;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Character.Heritage;
using MudSharp.Construction;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Save;
using MudSharp.Framework.Scheduling;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Magic.Environment;
using MudSharp.NPC.AI;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;
using MudSharp.Work.Foraging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using DbRoom = MudSharp.Models.Room;
using DbRoomsForagableYield = MudSharp.Models.RoomsForagableYield;
using DbEditableItem = MudSharp.Models.EditableItem;
using DbForagable = MudSharp.Models.Foragable;
using DbForagableProfile = MudSharp.Models.ForagableProfile;
using DbForagableProfilesForagables = MudSharp.Models.ForagableProfilesForagables;
using DbForagableProfilesMaximumYields = MudSharp.Models.ForagableProfilesMaximumYields;

namespace MudSharp_Unit_Tests;

[TestClass]
public class ForagingRuntimeTests
{
	[TestMethod]
	public void Room_PeekUninitialisedYield_ProjectsWithoutSynchronisingOrResolvingPersistentBinding()
	{
		var profile = CreateProfileMock(90L, ("food", 10.0));
		profile.SetupGet(x => x.YieldDefinitionRevision).Returns(17L);
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(profile.Object);
		var heartbeat = new Mock<IHeartbeatManager>();
		var saves = new Mock<ISaveManager>();
		var environment = new Mock<IEnvironmentalMagicService>();
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(heartbeat.Object);
		gameworld.SetupGet(x => x.SaveManager).Returns(saves.Object);
		gameworld.SetupGet(x => x.EnvironmentalMagic).Returns(environment.Object);
		var room = CreateForagingRoom(gameworld.Object, null, 90L);

		for (var i = 0; i < 10; i++)
		{
			Assert.IsTrue(room.HasForagableProfile);
			Assert.IsTrue(room.TryPeekForagableYield("food", out double value));
			Assert.AreEqual(10.0, value);
			Assert.IsTrue(room.TryPeekForagableYield(" FOOD ", out NativeForageYieldSnapshot snapshot));
			Assert.AreEqual("food", snapshot.Key);
			Assert.AreEqual(90L, snapshot.ProfileId);
			Assert.AreEqual(1, snapshot.ProfileRevision);
			Assert.AreEqual(17L, snapshot.DefinitionRevision);
			Assert.AreEqual(10.0, snapshot.Maximum);
			Assert.AreEqual(10.0, snapshot.Stock);
			Assert.AreEqual(0L, snapshot.SourceRevision);
			Assert.IsFalse(room.TryPeekForagableYield("missing", out double _));
			Assert.IsFalse(room.TryPeekForagableYield("missing", out NativeForageYieldSnapshot _));
		}

		Assert.AreEqual(0, GetStoredYields(room).Count);
		Assert.AreEqual(90L, typeof(Room).GetField("_foragableProfileId", BindingFlags.Instance | BindingFlags.NonPublic)!
			.GetValue(room));
		Assert.IsFalse(room.YieldsChanged);
		heartbeat.VerifyNoOtherCalls();
		saves.VerifyNoOtherCalls();
		environment.VerifyNoOtherCalls();
	}

	[TestMethod]
	public void Room_PeekAfterInheritedProfileChange_ProjectsNewKeysAndCapsWithoutChangingPools()
	{
		var oldProfile = CreateProfileMock(91L, ("food", 10.0), ("stone", 4.0));
		var newProfile = CreateProfileMock(92L, ("food", 2.0), ("wood", 8.0));
		IForagableProfile? effective = oldProfile.Object;
		var zone = new Mock<IZone>();
		zone.SetupGet(x => x.ForagableProfile).Returns(() => effective);
		var heartbeat = new Mock<IHeartbeatManager>();
		var saves = new Mock<ISaveManager>();
		var environment = new Mock<IEnvironmentalMagicService>();
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(heartbeat.Object);
		gameworld.SetupGet(x => x.SaveManager).Returns(saves.Object);
		gameworld.SetupGet(x => x.EnvironmentalMagic).Returns(environment.Object);
		var room = CreateForagingRoom(gameworld.Object, zone.Object, null);
		var model = new DbRoom();
		model.RoomsForagableYields.Add(new DbRoomsForagableYield { ForagableType = "food", Yield = 7.0 });
		room.PostLoadTasks(model);
		heartbeat.Invocations.Clear();
		saves.Invocations.Clear();
		environment.Invocations.Clear();

		effective = newProfile.Object;
		Assert.AreSame(newProfile.Object, room.ForagableProfile);
		Assert.IsTrue(room.TryPeekForagableYield("food", out NativeForageYieldSnapshot projectedSnapshot));
		Assert.AreEqual(92L, projectedSnapshot.ProfileId);
		Assert.AreEqual(1, projectedSnapshot.ProfileRevision);
		for (var i = 0; i < 10; i++)
		{
			Assert.IsTrue(room.TryPeekForagableYield("food", out double food));
			Assert.AreEqual(2.0, food);
			Assert.IsTrue(room.TryPeekForagableYield("wood", out double wood));
			Assert.AreEqual(8.0, wood);
			Assert.IsFalse(room.TryPeekForagableYield("stone", out double _));
		}

		Assert.AreEqual(7.0, GetStoredYields(room)["food"]);
		Assert.AreEqual(4.0, GetStoredYields(room)["stone"]);
		Assert.IsFalse(GetStoredYields(room).ContainsKey("wood"));
		Assert.IsFalse(room.YieldsChanged);
		heartbeat.VerifyNoOtherCalls();
		saves.VerifyNoOtherCalls();
		environment.VerifyNoOtherCalls();

		room.SynchroniseForagableProfile();
		Assert.AreEqual(2.0, GetStoredYields(room)["food"]);
		Assert.AreEqual(8.0, GetStoredYields(room)["wood"]);
		Assert.IsFalse(GetStoredYields(room).ContainsKey("stone"));
		Assert.IsTrue(room.YieldsChanged);
		Assert.IsTrue(room.TryPeekForagableYield("food", out NativeForageYieldSnapshot synchronisedSnapshot));
		Assert.AreEqual(projectedSnapshot.SourceRevision + 1L, synchronisedSnapshot.SourceRevision);
		environment.Verify(x => x.MarkDirty(room, EnvironmentalMagicDirtyReason.Forage), Times.Once);
	}

	[TestMethod]
	public void Room_PeekDepletedAndAbsentProfiles_DistinguishesZeroFromMissingKeyAndSubsystem()
	{
		var profile = CreateProfileMock(93L, ("food", 10.0));
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(profile.Object);
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
		var depleted = CreateLoadedRoom(gameworld.Object, 93L, "food", 0.0);
		var absent = CreateForagingRoom(gameworld.Object, null, null);

		Assert.IsTrue(depleted.HasForagableProfile);
		Assert.IsTrue(depleted.TryPeekForagableYield("food", out double value));
		Assert.AreEqual(0.0, value);
		Assert.IsFalse(depleted.TryPeekForagableYield("missing", out double _));
		Assert.IsFalse(absent.HasForagableProfile);
		Assert.IsFalse(absent.TryPeekForagableYield("food", out double _));
		Assert.IsFalse(depleted.YieldsChanged);
	}

	[TestMethod]
	[DataRow("cell")]
	[DataRow("zone")]
	[DataRow("terrain")]
	public void Room_PeekAfterActualForageRevisionApproval_UsesCurrentRevisionWithoutSynchronisingPools(string binding)
	{
		var gameworld = CreateGameworld();
		var environment = new Mock<IEnvironmentalMagicService>();
		var saves = new Mock<ISaveManager>();
		var heartbeat = new Mock<IHeartbeatManager>();
		gameworld.SetupGet(x => x.EnvironmentalMagic).Returns(environment.Object);
		gameworld.SetupGet(x => x.SaveManager).Returns(saves.Object);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(heartbeat.Object);
		var oldProfile = CreateProfile(gameworld.Object, "food", 1L);
		var newModel = new DbForagableProfile
		{
			Id = oldProfile.Id, RevisionNumber = 1, Name = "Approved Revision", EditableItem = CreateEditableItem()
		};
		newModel.EditableItem.RevisionNumber = 1;
		newModel.EditableItem.RevisionStatus = (int)RevisionStatus.PendingRevision;
		newModel.ForagableProfilesMaximumYields.Add(new DbForagableProfilesMaximumYields { ForageType = "food", Yield = 3.0 });
		newModel.ForagableProfilesHourlyYieldGains.Add(new MudSharp.Models.ForagableProfilesHourlyYieldGains
		{
			ForageType = "food", Yield = 1.0
		});
		var newProfile = new ForagableProfile(newModel, gameworld.Object);
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(oldProfile);
		profiles.Add(newProfile);
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		var zone = TestObjectFactory.CreateUninitialized<Zone>();
		SetLateInitialisingGameworld(zone, gameworld.Object);
		if (binding == "zone")
		{
			zone.ForagableProfile = oldProfile;
		}
		var room = CreateForagingRoom(gameworld.Object, zone, binding == "cell" ? oldProfile.Id : null);
		if (binding == "terrain")
		{
			var terrain = TestObjectFactory.CreateUninitialized<Terrain>();
			typeof(SaveableItem).GetField("_gameworld", BindingFlags.Instance | BindingFlags.NonPublic)!
				.SetValue(terrain, gameworld.Object);
			typeof(Terrain).GetField("_foragableProfile", BindingFlags.Instance | BindingFlags.NonPublic)!
				.SetValue(terrain, oldProfile);
			var overlay = new Mock<IRoomOverlay>();
			overlay.SetupGet(x => x.Terrain).Returns(terrain);
			typeof(Room).GetProperty(nameof(Room.CurrentOverlay))!.SetValue(room, overlay.Object);
		}
		var model = new DbRoom();
		model.RoomsForagableYields.Add(new DbRoomsForagableYield { ForagableType = "food", Yield = 7.0 });
		room.PostLoadTasks(model);
		Assert.AreSame(oldProfile, room.ForagableProfile);
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		actor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		new EditableItemReviewProposal<IForagableProfile>(actor.Object, [newProfile]).Accept();
		Assert.AreEqual(RevisionStatus.Obsolete, oldProfile.Status);
		Assert.AreEqual(RevisionStatus.Current, newProfile.Status);
		environment.Invocations.Clear();
		saves.Invocations.Clear();
		heartbeat.Invocations.Clear();

		for (var i = 0; i < 3; i++)
		{
			Assert.IsTrue(room.TryPeekForagableYield("food", out double food));
			Assert.AreEqual(3.0, food);
		}
		Assert.AreEqual(7.0, GetStoredYields(room)["food"]);
		Assert.IsFalse(room.YieldsChanged);
		environment.VerifyNoOtherCalls();
		saves.VerifyNoOtherCalls();
		heartbeat.VerifyNoOtherCalls();

		room.SynchroniseForagableProfile();
		Assert.AreSame(newProfile, room.ForagableProfile);
		Assert.AreEqual(3.0, GetStoredYields(room)["food"]);
		Assert.IsTrue(room.YieldsChanged);
		environment.Verify(x => x.MarkDirty(room, EnvironmentalMagicDirtyReason.Forage), Times.Once);
	}

	[TestMethod]
	public void Room_YieldDefinitionEditWithinRevision_PeeksImmediatelyAndSynchronisesAtMutationBoundary()
	{
		var gameworld = CreateGameworld();
		var saves = new Mock<ISaveManager>();
		var heartbeat = new Mock<IHeartbeatManager>();
		var environment = new Mock<IEnvironmentalMagicService>();
		gameworld.SetupGet(x => x.SaveManager).Returns(saves.Object);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(heartbeat.Object);
		gameworld.SetupGet(x => x.EnvironmentalMagic).Returns(environment.Object);
		var profile = CreateProfile(gameworld.Object, "food", 1L);
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(profile);
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		var room = CreateLoadedRoom(gameworld.Object, profile.Id, "food", 7.0);
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());

		Assert.IsTrue(profile.BuildingCommand(actor.Object, new StringStack("yield food 2 0")));
		Assert.AreEqual(1L, profile.YieldDefinitionRevision);
		Assert.IsTrue(room.TryPeekForagableYield("food", out double projected));
		Assert.AreEqual(2.0, projected);
		Assert.AreEqual(7.0, GetStoredYields(room)["food"]);
		Assert.IsFalse(room.YieldsChanged);
		environment.Verify(x => x.SourceDefinitionChanged(), Times.Once);
		environment.Verify(x => x.MarkDirty(It.IsAny<IRoom>(), It.IsAny<EnvironmentalMagicDirtyReason>()), Times.Never);

		room.SynchroniseForagableProfile();
		Assert.AreEqual(2.0, GetStoredYields(room)["food"]);
		environment.Verify(x => x.MarkDirty(room, EnvironmentalMagicDirtyReason.Forage), Times.Once);
		Assert.IsTrue(profile.BuildingCommand(actor.Object, new StringStack("yield food 2 0")));
		Assert.AreEqual(1L, profile.YieldDefinitionRevision);
		environment.Verify(x => x.SourceDefinitionChanged(), Times.Once);
	}

	[TestMethod]
	public void HourHeartbeat_LoadedDepletedRoomRecoversUntilFullAndCanDepleteAgain()
	{
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(CreateRecoveringProfileMock(94L, "food", 5.0, 1.0).Object);
		var gameworld = new Mock<IFuturemud>();
		var heartbeat = new HeartbeatManager(gameworld.Object);
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(heartbeat);
		gameworld.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var room = CreateLoadedRoom(gameworld.Object, 94L, "food", 3.0);
		room.Id = 101;
		gameworld.Setup(x => x.Rooms.Get(101L)).Returns(room);
		heartbeat.ManuallyFireHeartbeatHour();
		Assert.AreEqual(4.0, room.GetForagableYield("food"));
		heartbeat.ManuallyFireHeartbeatHour();
		Assert.AreEqual(5.0, room.GetForagableYield("food"));
		room.YieldsChanged = false;
		heartbeat.ManuallyFireHeartbeatHour();
		Assert.IsFalse(room.YieldsChanged);
		Assert.IsTrue(room.TryConsumeYield("food", 2.0));
		heartbeat.ManuallyFireHeartbeatHour();
		Assert.AreEqual(4.0, room.GetForagableYield("food"));
	}

	[TestMethod]
	public void HourHeartbeat_FailedSaveBetweenSlicesRequeuesStockWithoutAnotherIncrement()
	{
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(CreateRecoveringProfileMock(94L, "food", 5.0, 1.0).Object);
		var saves = new SaveManager();
		var continuations = new Queue<ISchedule>();
		var scheduler = new Mock<IScheduler>();
		scheduler.Setup(x => x.AddSchedule(It.IsAny<ISchedule>())).Callback<ISchedule>(continuations.Enqueue);
		var gameworld = new Mock<IFuturemud>();
		var heartbeat = new HeartbeatManager(gameworld.Object);
		gameworld.SetupGet(x => x.Scheduler).Returns(scheduler.Object);
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(heartbeat);
		gameworld.SetupGet(x => x.SaveManager).Returns(saves);
		var rooms = new Dictionary<long, Room>();
		gameworld.Setup(x => x.Rooms.Get(It.IsAny<long>())).Returns((long id) => rooms[id]);
		for (var id = 1; id <= 17; id++)
		{
			var room = CreateLoadedRoom(gameworld.Object, 94L, "food", 3.0);
			room.Id = id;
			rooms.Add(id, room);
		}

		heartbeat.ManuallyFireHeartbeatHour();
		Assert.AreEqual(1, continuations.Count);
		var attempted = rooms.Values.First(r => r.YieldsChanged);
		Assert.IsTrue(rooms.Values.Any(r => !r.YieldsChanged));
		attempted.PrepareForSaveAttempt();
		attempted.YieldsChanged = false;
		attempted.Changed = false;
		saves.Abort(attempted);
		saves.RecoverFailedSaveBatch([attempted], new HashSet<ISaveable> { attempted });
		Assert.IsTrue(saves.IsQueued(attempted));
		Assert.IsTrue(attempted.YieldsChanged);
		for (var i = 0; i < rooms.Count && continuations.TryDequeue(out var step); i++) step.Fire();

		Assert.AreEqual(0, continuations.Count);
		foreach (var room in rooms.Values)
		{
			Assert.AreEqual(4.0, room.GetForagableYield("food"));
			Assert.IsTrue(saves.IsQueued(room));
		}
	}

	[TestMethod]
	public void Room_YieldConsumptionAndRecovery_NotifyOnlyActualChanges()
	{
		var profile = CreateRecoveringProfileMock(94L, "food", 5.0, 1.0);
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(profile.Object);
		var environment = new Mock<IEnvironmentalMagicService>();
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
		gameworld.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		gameworld.SetupGet(x => x.EnvironmentalMagic).Returns(environment.Object);
		var room = CreateLoadedRoom(gameworld.Object, 94L, "food", 5.0);

		Assert.IsTrue(room.TryConsumeYield("food", 1.0));
		environment.Verify(x => x.MarkDirty(room, EnvironmentalMagicDirtyReason.Forage), Times.Once);
		room.YieldsChanged = false;
		room.ConsumeYield("food", 0.0);
		Assert.IsFalse(room.TryConsumeYield("food", 10.0));
		Assert.IsFalse(room.YieldsChanged);
		environment.Verify(x => x.MarkDirty(room, EnvironmentalMagicDirtyReason.Forage), Times.Once);

		RunYieldTicks(room, 1);
		Assert.AreEqual(5.0, GetStoredYields(room)["food"]);
		environment.Verify(x => x.MarkDirty(room, EnvironmentalMagicDirtyReason.Forage), Times.Exactly(2));
		room.YieldsChanged = false;
		RunYieldTicks(room, 1);
		Assert.IsFalse(room.YieldsChanged);
		environment.Verify(x => x.MarkDirty(room, EnvironmentalMagicDirtyReason.Forage), Times.Exactly(2));
	}

	[TestMethod]
	public void Room_NativeForageDebit_IsExactAtomicAndLeavesUnrelatedYieldsUntouched()
	{
		var profile = CreateProfileMock(95L, ("food", 2.0), ("mineral", 3.0), ("bulk", 1.0e12));
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(profile.Object);
		var environment = new Mock<IEnvironmentalMagicService>();
		var heartbeat = new Mock<IHeartbeatManager>();
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(heartbeat.Object);
		gameworld.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		gameworld.SetupGet(x => x.EnvironmentalMagic).Returns(environment.Object);
		var room = CreateForagingRoom(gameworld.Object, null, 95L);
		var model = new DbRoom { ForagableProfileId = 95L };
		model.RoomsForagableYields.Add(new DbRoomsForagableYield { ForagableType = "food", Yield = 2.0 });
		model.RoomsForagableYields.Add(new DbRoomsForagableYield { ForagableType = "mineral", Yield = 1.75 });
		model.RoomsForagableYields.Add(new DbRoomsForagableYield { ForagableType = "bulk", Yield = 1.0e12 });
		room.PostLoadTasks(model);
		environment.Invocations.Clear();
		heartbeat.Invocations.Clear();

		Assert.IsTrue(room.TryPeekForagableYield("food", out NativeForageYieldSnapshot food));
		Assert.IsTrue(room.TryPeekForagableYield("bulk", out NativeForageYieldSnapshot bulk));
		var openingRevision = food.SourceRevision;
		Assert.IsFalse(room.TryConsumeYield(food, 0.5e-9, out var tinyReason));
		Assert.IsFalse(string.IsNullOrWhiteSpace(tinyReason));
		Assert.IsFalse(room.TryConsumeYield(food, 2.0 + 0.5e-9, out var insufficientReason));
		Assert.IsFalse(string.IsNullOrWhiteSpace(insufficientReason));
		Assert.IsFalse(room.TryConsumeYield(bulk, 1.0e-9, out var unrepresentableReason));
		Assert.IsFalse(string.IsNullOrWhiteSpace(unrepresentableReason));
		Assert.IsFalse(room.TryConsumeYield(food, double.NaN, out var invalidReason));
		Assert.IsFalse(string.IsNullOrWhiteSpace(invalidReason));
		Assert.AreEqual(2.0, GetStoredYields(room)["food"]);
		Assert.AreEqual(1.75, GetStoredYields(room)["mineral"]);
		Assert.AreEqual(1.0e12, GetStoredYields(room)["bulk"]);
		Assert.IsFalse(room.YieldsChanged);
		Assert.IsTrue(room.TryPeekForagableYield("food", out NativeForageYieldSnapshot unchanged));
		Assert.AreEqual(openingRevision, unchanged.SourceRevision);
		environment.VerifyNoOtherCalls();
		heartbeat.VerifyNoOtherCalls();

		Assert.IsTrue(room.TryConsumeYield(food, 0.375, out var successReason));
		Assert.AreEqual(string.Empty, successReason);
		Assert.AreEqual(1.625, GetStoredYields(room)["food"]);
		Assert.AreEqual(1.75, GetStoredYields(room)["mineral"]);
		Assert.AreEqual(1.0e12, GetStoredYields(room)["bulk"]);
		Assert.IsTrue(room.TryPeekForagableYield("food", out NativeForageYieldSnapshot after));
		Assert.AreEqual(openingRevision + 1L, after.SourceRevision);
		Assert.IsFalse(room.TryConsumeYield(food, 0.125, out var staleReason));
		Assert.IsFalse(string.IsNullOrWhiteSpace(staleReason));
		Assert.AreEqual(1.625, GetStoredYields(room)["food"]);
		environment.Verify(x => x.MarkDirty(room, EnvironmentalMagicDirtyReason.Forage), Times.Once);
	}

	[TestMethod]
	[DataRow(0.3, 0.1, 3, false)]
	[DataRow(1.0, 0.1, 10, false)]
	[DataRow(0.3, 0.1, 3, true)]
	[DataRow(1.0, 0.1, 10, true)]
	[TestCategory("Y-T05")]
	[TestCategory("Y-T14")]
	public void Room_NativeForageDebit_DecimalSplitsConsumeTheExactLogicalTotal(double openingStock,
		double debit, int count, bool batch)
	{
		var profile = CreateProfileMock(951L, ("food", openingStock));
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(profile.Object);
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
		gameworld.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		gameworld.SetupGet(x => x.EnvironmentalMagic).Returns(Mock.Of<IEnvironmentalMagicService>());
		var room = CreateLoadedRoom(gameworld.Object, 951L, "food", openingStock);

		for (var i = 0; i < count; i++)
		{
			Assert.IsTrue(room.TryPeekForagableYield("food", out NativeForageYieldSnapshot snapshot));
			string reason;
			var consumed = batch
				? room.TryConsumeYieldBatch([new(snapshot, debit)], out reason)
				: room.TryConsumeYield(snapshot, debit, out reason);
			Assert.IsTrue(consumed, reason);
		}

		Assert.IsTrue(room.TryPeekForagableYield("food", out NativeForageYieldSnapshot exhausted));
		Assert.AreEqual(0.0, exhausted.Stock);
	}

	[TestMethod]
	[TestCategory("Y-T05")]
	[TestCategory("Y-T24")]
	public async Task Room_NativeForageDebit_RetriesRecoveryFromThePostDebitStock()
	{
		var profile = CreateRecoveringProfileMock(952L, "food", 2.0, 1.0);
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(profile.Object);
		var recoveryEntered = new ManualResetEventSlim();
		var releaseRecovery = new ManualResetEventSlim();
		var evaluations = 0;
		var environment = new Mock<IEnvironmentalMagicService>();
		environment
			.Setup(x => x.EvaluateOrganicPenalty(It.IsAny<IRoom>(),
				NativeOrganicPenaltyChannel.ForageReplenishment, It.IsAny<NativeOrganicPenaltyContext>()))
			.Returns(() =>
			{
				if (Interlocked.Increment(ref evaluations) == 1)
				{
					recoveryEntered.Set();
					releaseRecovery.Wait(TimeSpan.FromSeconds(5));
				}

				return NativeOrganicPenaltyEvaluation.Neutral;
			});
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
		gameworld.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		gameworld.SetupGet(x => x.EnvironmentalMagic).Returns(environment.Object);
		var room = CreateLoadedRoom(gameworld.Object, 952L, "food", 1.0);
		Assert.IsTrue(room.TryPeekForagableYield("food", out NativeForageYieldSnapshot snapshot));

		var recovery = Task.Run(() => RunYieldTicks(room, 1));
		Assert.IsTrue(recoveryEntered.Wait(TimeSpan.FromSeconds(5)),
			"The recovery evaluation did not reach the concurrency barrier.");
		try
		{
			Assert.IsTrue(room.TryConsumeYield(snapshot, 0.5, out var reason), reason);
		}
		finally
		{
			releaseRecovery.Set();
		}

		var completed = await Task.WhenAny(recovery, Task.Delay(TimeSpan.FromSeconds(5)));
		Assert.AreSame(recovery, completed, "The recovery tick did not finish after its barrier was released.");
		await recovery;
		Assert.AreEqual(1.5, room.GetForagableYield("food"), 1e-12,
			"Recovery must recompute from the post-debit stock rather than overwrite the debit from a stale snapshot.");
		Assert.AreEqual(2, evaluations);
	}

	[TestMethod]
	[TestCategory("Y-T24")]
	public void Room_SaveFailureRecovery_RestoresAllSpecialisedDirtyStateAndRequeuesOwner()
	{
		var profile = CreateProfileMock(98L, ("food", 2.0));
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(profile.Object);
		var saveManager = new SaveManager();
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
		gameworld.SetupGet(x => x.SaveManager).Returns(saveManager);
		var room = CreateLoadedRoom(gameworld.Object, 98L, "food", 1.0);

		var surfaceLiquidChanged = typeof(Room)
			.GetField("_surfaceLiquidChanged", BindingFlags.Instance | BindingFlags.NonPublic)!;
		var environmentStateChanged = typeof(Room)
			.GetField("_environmentStateChanged", BindingFlags.Instance | BindingFlags.NonPublic)!;
		var expectedEnvironmentRevision = typeof(Room)
			.GetProperty("ExpectedEnvironmentDatabaseRevision",
				BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!;
		var recordForagableYieldSaveAttempt = typeof(Room)
			.GetMethod("RecordForagableYieldSaveAttempt", BindingFlags.Instance | BindingFlags.NonPublic)!;
		room.YieldsChanged = false;
		room.ContentsChanged = true;
		room.ResourcesChanged = true;
		room.TagsChanged = true;
		room.EffectsChanged = true;
		room.HooksChanged = true;
		surfaceLiquidChanged.SetValue(room, true);
		environmentStateChanged.SetValue(room, true);
		expectedEnvironmentRevision.SetValue(room, 41L);
		room.PrepareForSaveAttempt();
		room.YieldsChanged = true;
		recordForagableYieldSaveAttempt.Invoke(room, null);
		room.ContentsChanged = false;
		room.ResourcesChanged = false;
		room.YieldsChanged = false;
		room.TagsChanged = false;
		room.EffectsChanged = false;
		room.HooksChanged = false;
		surfaceLiquidChanged.SetValue(room, false);
		environmentStateChanged.SetValue(room, false);
		expectedEnvironmentRevision.SetValue(room, 42L);
		room.Changed = false;
		saveManager.Abort(room);
		Assert.IsFalse(saveManager.IsQueued(room));

		saveManager.RecoverFailedSaveBatch(
			[room],
			new HashSet<ISaveable> { room });

		Assert.IsTrue(room.ContentsChanged);
		Assert.IsTrue(room.ResourcesChanged);
		Assert.IsTrue(room.YieldsChanged);
		Assert.IsTrue(room.TagsChanged);
		Assert.IsTrue(room.EffectsChanged);
		Assert.IsTrue(room.HooksChanged);
		Assert.IsTrue((bool)surfaceLiquidChanged.GetValue(room)!);
		Assert.IsTrue((bool)environmentStateChanged.GetValue(room)!);
		Assert.AreEqual(41L, expectedEnvironmentRevision.GetValue(room));
		Assert.IsTrue(room.Changed);
		Assert.IsTrue(saveManager.IsQueued(room));
		Assert.AreEqual(1.0, GetStoredYields(room)["food"]);
	}

	[TestMethod]
	public void Room_YieldRecovery_AppliesConfiguredForagePenaltyOnceAndLeavesOtherKeysNeutral()
	{
		var profile = CreateProfileMock(96L, ("food", 10.0), ("mineral", 10.0), ("full", 10.0));
		profile.SetupGet(x => x.HourlyYieldPoints).Returns(
			new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase)
			{
				["food"] = 4.0,
				["mineral"] = 4.0,
				["full"] = 4.0
			});
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(profile.Object);
		var environment = new Mock<IEnvironmentalMagicService>();
		environment.Setup(x => x.EvaluateOrganicPenalty(
				It.IsAny<IRoom>(),
				NativeOrganicPenaltyChannel.ForageReplenishment,
				It.IsAny<NativeOrganicPenaltyContext>()))
			.Returns((IRoom ignoredRoom, NativeOrganicPenaltyChannel ignoredChannel,
				NativeOrganicPenaltyContext context) =>
				context.Selector == "forage:food"
					? new NativeOrganicPenaltyEvaluation(true, true, 0.25, null)
					: NativeOrganicPenaltyEvaluation.Neutral);
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
		gameworld.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		gameworld.SetupGet(x => x.EnvironmentalMagic).Returns(environment.Object);
		var room = CreateForagingRoom(gameworld.Object, null, 96L);
		var model = new DbRoom { ForagableProfileId = 96L };
		model.RoomsForagableYields.Add(new DbRoomsForagableYield { ForagableType = "food", Yield = 0.0 });
		model.RoomsForagableYields.Add(new DbRoomsForagableYield { ForagableType = "mineral", Yield = 0.0 });
		model.RoomsForagableYields.Add(new DbRoomsForagableYield { ForagableType = "full", Yield = 10.0 });
		room.PostLoadTasks(model);
		environment.Invocations.Clear();

		RunYieldTicks(room, 1);

		Assert.AreEqual(1.0, GetStoredYields(room)["food"]);
		Assert.AreEqual(4.0, GetStoredYields(room)["mineral"]);
		Assert.AreEqual(10.0, GetStoredYields(room)["full"]);
		environment.Verify(x => x.EvaluateOrganicPenalty(
			room,
			NativeOrganicPenaltyChannel.ForageReplenishment,
			It.Is<NativeOrganicPenaltyContext>(context =>
				context.Selector == "forage:food" &&
				context.NativeStock == 0.0 &&
				context.NativeYield == 0.0 &&
				context.NativeCapacity == 10.0 &&
				context.BaselineIncrease == 4.0)), Times.Once);
		environment.Verify(x => x.EvaluateOrganicPenalty(
			room,
			NativeOrganicPenaltyChannel.ForageReplenishment,
			It.Is<NativeOrganicPenaltyContext>(context => context.Selector == "forage:mineral")), Times.Once);
		environment.Verify(x => x.EvaluateOrganicPenalty(
			It.IsAny<IRoom>(),
			It.IsAny<NativeOrganicPenaltyChannel>(),
			It.Is<NativeOrganicPenaltyContext>(context => context.Selector == "forage:full")), Times.Never);
		environment.Verify(x => x.MarkDirty(room, EnvironmentalMagicDirtyReason.Forage), Times.Once);
	}

	[TestMethod]
	[TestCategory("C-R2-01")]
	[TestCategory("C-R2-02")]
	public void Room_YieldRecovery_SuppressesHourlyProductionBeforeCapacityClamp()
	{
		var profile = CreateRecoveringProfileMock(196L, "food", 100.0, 10.0);
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(profile.Object);
		var environment = new Mock<IEnvironmentalMagicService>();
		environment.Setup(x => x.EvaluateOrganicPenalty(It.IsAny<IRoom>(),
				NativeOrganicPenaltyChannel.ForageReplenishment, It.IsAny<NativeOrganicPenaltyContext>()))
			.Returns(new NativeOrganicPenaltyEvaluation(true, true, 0.25, null));
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
		gameworld.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		gameworld.SetupGet(x => x.EnvironmentalMagic).Returns(environment.Object);

		var nearFull = CreateLoadedRoom(gameworld.Object, 196L, "food", 99.0);
		RunYieldTicks(nearFull, 1);
		Assert.AreEqual(100.0, nearFull.GetForagableYield("food"), 1e-12);
		var depleted = CreateLoadedRoom(gameworld.Object, 196L, "food", 95.0);
		RunYieldTicks(depleted, 1);
		Assert.AreEqual(97.5, depleted.GetForagableYield("food"), 1e-12);
		RunYieldTicks(depleted, 1);
		Assert.AreEqual(100.0, depleted.GetForagableYield("food"), 1e-12);
		environment.Verify(x => x.EvaluateOrganicPenalty(It.Is<IRoom>(candidate => ReferenceEquals(candidate, depleted)),
			NativeOrganicPenaltyChannel.ForageReplenishment,
			It.Is<NativeOrganicPenaltyContext>(context => context.BaselineIncrease == 10.0)), Times.Exactly(2));
	}

	[TestMethod]
	public void Room_YieldRecovery_InvalidConfiguredFactorFailsClosed()
	{
		var profile = CreateRecoveringProfileMock(97L, "food", 5.0, 2.0);
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(profile.Object);
		var environment = new Mock<IEnvironmentalMagicService>();
		environment.Setup(x => x.EvaluateOrganicPenalty(
				It.IsAny<IRoom>(),
				NativeOrganicPenaltyChannel.ForageReplenishment,
				It.IsAny<NativeOrganicPenaltyContext>()))
			.Returns(new NativeOrganicPenaltyEvaluation(true, true, double.NaN, "invalid"));
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
		gameworld.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		gameworld.SetupGet(x => x.EnvironmentalMagic).Returns(environment.Object);
		var room = CreateLoadedRoom(gameworld.Object, 97L, "food", 0.0);
		environment.Invocations.Clear();

		RunYieldTicks(room, 1);

		Assert.AreEqual(0.0, GetStoredYields(room)["food"]);
		Assert.IsFalse(room.YieldsChanged);
		environment.Verify(x => x.EvaluateOrganicPenalty(
			room,
			NativeOrganicPenaltyChannel.ForageReplenishment,
			It.IsAny<NativeOrganicPenaltyContext>()), Times.Once);
		environment.Verify(x => x.MarkDirty(It.IsAny<IRoom>(), It.IsAny<EnvironmentalMagicDirtyReason>()), Times.Never);
	}

	private static Dictionary<string, double> GetStoredYields(Room room)
	{
		return (Dictionary<string, double>)typeof(Room)
			.GetField("_foragableYields", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(room)!;
	}

	[TestMethod]
	public void Zone_ForageDefaultChanges_InvalidateOnceAndSuppressRepeatedAssignments()
	{
		var environment = new Mock<IEnvironmentalMagicService>();
		var saves = new Mock<ISaveManager>();
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.EnvironmentalMagic).Returns(environment.Object);
		gameworld.SetupGet(x => x.SaveManager).Returns(saves.Object);
		var zone = TestObjectFactory.CreateUninitialized<Zone>();
		SetLateInitialisingGameworld(zone, gameworld.Object);
		var profile = CreateProfileMock(175L, ("food", 10.0));

		zone.ForagableProfile = null;
		environment.VerifyNoOtherCalls();
		saves.VerifyNoOtherCalls();
		zone.ForagableProfile = profile.Object;
		Assert.AreSame(profile.Object, zone.ForagableProfile);
		environment.Verify(x => x.SourceDefinitionChanged(), Times.Once);
		zone.Changed = false;
		saves.Invocations.Clear();
		zone.ForagableProfile = profile.Object;
		Assert.IsFalse(zone.Changed);
		saves.VerifyNoOtherCalls();
		environment.Verify(x => x.SourceDefinitionChanged(), Times.Once);

		zone.ForagableProfile = null;
		Assert.IsNull(zone.ForagableProfile);
		environment.Verify(x => x.SourceDefinitionChanged(), Times.Exactly(2));
		zone.Changed = false;
		zone.ForagableProfile = null;
		Assert.IsFalse(zone.Changed);
		environment.Verify(x => x.SourceDefinitionChanged(), Times.Exactly(2));
		environment.VerifyNoOtherCalls();
	}

	[TestMethod]
	public void Terrain_ForageDefaultBuilder_ChangesInvalidateButRepeatedCommandsDoNot()
	{
		var environment = new Mock<IEnvironmentalMagicService>();
		var saves = new Mock<ISaveManager>();
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.EnvironmentalMagic).Returns(environment.Object);
		gameworld.SetupGet(x => x.SaveManager).Returns(saves.Object);
		var profiles = new RevisableAll<IForagableProfile>();
		var profile = CreateProfileMock(176L, ("food", 10.0));
		profile.SetupGet(x => x.Name).Returns("Orchard");
		profiles.Add(profile.Object);
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		var terrain = TestObjectFactory.CreateUninitialized<Terrain>();
		typeof(SaveableItem).GetField("_gameworld", BindingFlags.Instance | BindingFlags.NonPublic)!
			.SetValue(terrain, gameworld.Object);
		typeof(FrameworkItem).GetField("_name", BindingFlags.Instance | BindingFlags.NonPublic)!
			.SetValue(terrain, "Test Terrain");
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());

		Assert.IsTrue(terrain.BuildingCommand(actor.Object, new StringStack("forage none")));
		environment.VerifyNoOtherCalls();
		saves.VerifyNoOtherCalls();
		Assert.IsTrue(terrain.BuildingCommand(actor.Object, new StringStack("forage Orchard")));
		Assert.AreSame(profile.Object, terrain.ForagableProfile);
		environment.Verify(x => x.SourceDefinitionChanged(), Times.Once);
		terrain.Changed = false;
		saves.Invocations.Clear();
		Assert.IsTrue(terrain.BuildingCommand(actor.Object, new StringStack("forage 176")));
		Assert.IsFalse(terrain.Changed);
		saves.VerifyNoOtherCalls();
		environment.Verify(x => x.SourceDefinitionChanged(), Times.Once);

		Assert.IsTrue(terrain.BuildingCommand(actor.Object, new StringStack("forage none")));
		Assert.IsNull(terrain.ForagableProfile);
		environment.Verify(x => x.SourceDefinitionChanged(), Times.Exactly(2));
		terrain.Changed = false;
		Assert.IsTrue(terrain.BuildingCommand(actor.Object, new StringStack("forage none")));
		Assert.IsFalse(terrain.Changed);
		environment.Verify(x => x.SourceDefinitionChanged(), Times.Exactly(2));
		environment.VerifyNoOtherCalls();
	}

	[TestMethod]
	public void Zone_PendingForagableProfile_ResolvesAfterProfilesLoad()
	{
		const long profileId = 75L;
		var profiles = new RevisableAll<IForagableProfile>();
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		var zone = TestObjectFactory.CreateUninitialized<Zone>();
		SetLateInitialisingGameworld(zone, gameworld.Object);
		typeof(Zone).GetField("_foragableProfileId", BindingFlags.Instance | BindingFlags.NonPublic)!
		            .SetValue(zone, profileId);

		Assert.IsNull(zone.ForagableProfile);

		var profile = CreateProfileMock(profileId, ("food", 1.0));
		profiles.Add(profile.Object);

		Assert.AreSame(profile.Object, zone.ForagableProfile);
	}

	[TestMethod]
	public void Terrain_PendingForagableProfile_ResolvesAfterProfilesLoad()
	{
		const long profileId = 76L;
		var profiles = new RevisableAll<IForagableProfile>();
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		var terrain = TestObjectFactory.CreateUninitialized<Terrain>();
		typeof(SaveableItem).GetField("_gameworld", BindingFlags.Instance | BindingFlags.NonPublic)!
		                    .SetValue(terrain, gameworld.Object);
		typeof(Terrain).GetField("_foragableProfileId", BindingFlags.Instance | BindingFlags.NonPublic)!
		               .SetValue(terrain, profileId);

		Assert.IsNull(terrain.ForagableProfile);

		var profile = CreateProfileMock(profileId, ("food", 1.0));
		profiles.Add(profile.Object);

		Assert.AreSame(profile.Object, terrain.ForagableProfile);
	}

	[TestMethod]
	public void Room_FractionalRecoveryPersistsAndBecomesDiscreteYieldOnTick48()
	{
		const long profileId = 77L;
		var profiles = new RevisableAll<IForagableProfile>();
		var profile = CreateRecoveringProfileMock(profileId, "junk", 3.0, 1.0 / 48.0);
		profiles.Add(profile.Object);
		var heartbeat = new Mock<IHeartbeatManager>();
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(heartbeat.Object);
		gameworld.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var room = CreateLoadedRoom(gameworld.Object, profileId, "junk", 0.0);

		RunYieldTicks(room, 24);
		var persistedYield = room.GetForagableYield("junk");
		var reloadedRoom = CreateLoadedRoom(gameworld.Object, profileId, "junk", persistedYield);
		RunYieldTicks(reloadedRoom, 23);

		Assert.IsFalse(reloadedRoom.CanConsumeYield("junk", 1.0));
		RunYieldTicks(reloadedRoom, 1);
		Assert.IsTrue(reloadedRoom.CanConsumeYield("junk", 1.0));
		Assert.IsTrue(reloadedRoom.TryConsumeYield("junk", 1.0));
		Assert.AreEqual(0.0, reloadedRoom.GetForagableYield("junk"), 1.0e-12);
		Assert.IsFalse(reloadedRoom.TryConsumeYield("junk", 1.0));
	}

	[TestMethod]
	[DataRow("item")]
	[DataRow("commodity")]
	public void Room_DiscreteItemAndCommodityRequireAWholeYield(string yieldType)
	{
		var profile = CreateProfileMock(78L, (yieldType, 2.0));
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(profile.Object);
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
		gameworld.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var room = CreateLoadedRoom(gameworld.Object, 78L, yieldType, 0.999);

		Assert.IsFalse(room.CanConsumeYield(yieldType, 1.0));
		Assert.IsFalse(room.TryConsumeYield(yieldType, 1.0));
	}

	[TestMethod]
	public void Room_PersistedYields_AreClampedToTheActiveProfile()
	{
		var profile = CreateProfileMock(80L, ("food", 1.0));
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(profile.Object);
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
		gameworld.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());

		var overfullRoom = CreateLoadedRoom(gameworld.Object, 80L, "food", 1.5);
		var negativeRoom = CreateLoadedRoom(gameworld.Object, 80L, "food", -0.5);

		Assert.AreEqual(1.0, overfullRoom.GetForagableYield("food"));
		Assert.AreEqual(0.0, negativeRoom.GetForagableYield("food"));
	}

	[TestMethod]
	public void Room_NonFiniteYields_CannotBeConsumedOrPersisted()
	{
		var profile = CreateProfileMock(81L, ("food", 1.0));
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(profile.Object);
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
		gameworld.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var room = CreateLoadedRoom(gameworld.Object, 81L, "food", 1.0);
		var persistedNonFiniteRoom = CreateLoadedRoom(gameworld.Object, 81L, "food", double.NaN);
		var yields = (Dictionary<string, double>)typeof(Room)
			.GetField("_foragableYields", BindingFlags.Instance | BindingFlags.NonPublic)!
			.GetValue(room)!;
		yields["food"] = double.NaN;

		Assert.IsFalse(room.CanConsumeYield("food", 1.0));
		Assert.IsFalse(room.TryConsumeYield("food", 1.0));
		Assert.IsFalse(room.TryConsumeYield("food", double.NaN));
		room.ConsumeYield("food", double.NaN);
		Assert.AreEqual(0.0, room.GetForagableYield("food"));
		Assert.AreEqual(0.0, persistedNonFiniteRoom.GetForagableYield("food"));
	}

	[TestMethod]
	public void Room_NonFiniteHourlyRecovery_DoesNotPoisonYieldPool()
	{
		var profile = CreateRecoveringProfileMock(83L, "food", 1.0, double.NaN);
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(profile.Object);
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
		gameworld.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var room = CreateLoadedRoom(gameworld.Object, 83L, "food", 0.5);

		RunYieldTicks(room, 1);

		Assert.AreEqual(0.5, room.GetForagableYield("food"));
		Assert.IsFalse(room.TryConsumeYield("food", 1.0));
	}

	[TestMethod]
	[DataRow(false, 100.0, 0.999, false)]
	[DataRow(true, 100.0, 0.999, false)]
	[DataRow(true, 0.0, 0.0, true)]
	[DataRow(true, 25.0, 0.25, true)]
	[DataRow(true, 25.0, 0.249, false)]
	[DataRow(true, 100.0, 1.0, true)]
	[DataRow(false, 0.0, 0.0, true)]
	[DataRow(false, 25.0, 0.25, true)]
	[DataRow(false, 25.0, 0.249, false)]
	[DataRow(false, 100.0, 1.0, true)]
	[DataRow(false, 0.0, 0.0, false, true)]
	[DataRow(false, 0.0, 0.0, false, false, true)]
	[DataRow(false, 100.0, 1.0, false, false, false, "pending")]
	[DataRow(false, 100.0, 1.0, true, false, false, "load")]
	[DataRow(false, 100.0, 1.0, true, false, false, "hook")]
	[DoNotParallelize]
	public void Forage_OutputConsumesConfiguredPercentage(bool commodityOutput, double consumption, double stock, bool succeeds,
		bool removeProfile = false, bool removeType = false, string? revoke = null)
	{
		using var forageTime = new ForageTimeExpressionScope();
		using var commodityPrototype = new CommodityPrototypeScope();
		const long profileId = 82L;
		var profile = CreateProfileMock(profileId, ("food", 2.0));
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(profile.Object);
		var check = new Mock<ICheck>();
		check.Setup(x => x.CheckAgainstAllDifficulties(It.IsAny<IPerceivableHaveTraits>(), It.IsAny<Difficulty>(),
			     It.IsAny<ITraitDefinition>(), It.IsAny<IPerceivable?>(), It.IsAny<double>(),
			     It.IsAny<TraitUseType>(), It.IsAny<(string Parameter, object value)[]>()))
		     .Returns(Enum.GetValues<Difficulty>()
		                  .ToDictionary(x => x, x => CheckOutcome.SimpleOutcome(CheckType.ForageCheck, Outcome.MajorPass)));
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
		gameworld.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		gameworld.Setup(x => x.GetCheck(CheckType.ForageCheck)).Returns(check.Object);
		var room = CreateLoadedRoom(gameworld.Object, profileId, "food", stock);
		var output = new Mock<IGameItem>();
		var proto = new Mock<IGameItemProto>();
		proto.Setup(x => x.CreateNew(It.IsAny<MudSharp.Character.ICharacter>())).Returns(output.Object);
		var foragable = new Mock<IForagable>();
		var hook = new Mock<IFutureProg>();
		foragable.SetupGet(x => x.OnForageProg).Returns(hook.Object);
		foragable.SetupGet(x => x.YieldConsumptionPercentage).Returns(consumption);
		foragable.SetupGet(x => x.QuantityDiceExpression).Returns(revoke == "load" ? "3" : "1");
		foragable.SetupGet(x => x.ForagableTypes).Returns(["food"]);
		foragable.SetupGet(x => x.ForageDifficulty).Returns(Difficulty.Normal);
		if (commodityOutput)
		{
			foragable.SetupGet(x => x.CommodityMaterial).Returns(Mock.Of<ISolid>());
			foragable.SetupGet(x => x.CommodityWeightExpression).Returns("1");
			var commodity = new Mock<ICommodity>();
			commodity.SetupProperty(x => x.Weight, 0.0);
			output.Setup(x => x.GetItemType<ICommodity>()).Returns(commodity.Object);
			CommodityGameItemComponentProto.ItemPrototype = proto.Object;
		}
		else
		{
			foragable.SetupGet(x => x.ItemProto).Returns(proto.Object);
		}

		profile.SetupGet(x => x.Foragables).Returns([foragable.Object]);
		profile.Setup(x => x.GetForageResult(It.IsAny<MudSharp.Character.ICharacter>(),
			              It.IsAny<IReadOnlyDictionary<Difficulty, CheckOutcome>>(), "food"))
		       .Returns(foragable.Object);
		var character = new Mock<MudSharp.Character.ICharacter>();
		var body = PhysicalManipulationTestHelper.SetUpUsableHands(character);
		body.Setup(x => x.CanGet(output.Object, 0, ItemCanGetIgnore.None)).Returns(true);
		character.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		character.SetupGet(x => x.Location).Returns(room);
		SimpleCharacterAction? action = null;
		character.Setup(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()))
		         .Callback<IEffect, TimeSpan>((effect, _) =>
		         {
			         Assert.IsInstanceOfType(effect, typeof(SimpleCharacterAction));
			         action = (SimpleCharacterAction)effect;
		         });

		var origin = new Mock<IRoom>();
		var allowed = true;
		if (revoke is not null)
		{
			origin.SetupGet(x => x.ForagableProfile).Returns(profile.Object);
			origin.Setup(x => x.CanConsumeYield("food", 1)).Returns(() => room.CanConsumeYield("food", 1));
			origin.Setup(x => x.TryConsumeYield("food", 1)).Returns(() => room.TryConsumeYield("food", 1));
			character.SetupGet(x => x.Location).Returns(origin.Object);
			character.SetupGet(x => x.SpatialLocation).Returns(new SpatialLocation(origin.Object, RoomLayer.GroundLevel));
			void Revoke()
			{
				allowed = false;
				character.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
			}
			if (revoke == "load") proto.Setup(x => x.CreateNew(character.Object)).Returns(() => { Revoke(); return output.Object; });
			if (revoke == "hook") hook.Setup(x => x.Execute(It.IsAny<object[]>())).Callback(Revoke);
			SimpleCharacterAction? started = null;
			Assert.IsTrue(MudSharp.Commands.Modules.GameModule.BeginForage(character.Object, "food", null!, null!, () => allowed,
				started: search => started = search));
			Assert.AreSame(action, started);
			if (revoke == "pending") Revoke();
		}
		else
		{
			var forageMethod = typeof(MudSharp.Commands.Modules.GameModule).GetMethod("Forage", BindingFlags.Static | BindingFlags.NonPublic)!;
			forageMethod.Invoke(null, [character.Object, "forage food"]);
		}

		Assert.IsNotNull(action);
		if (removeProfile)
		{
			room.ForagableProfile = null!;
		}
		if (removeType)
		{
			profile.SetupGet(x => x.MaximumYieldPoints).Returns(new Dictionary<string, double>());
		}
		action.Action(character.Object);
		if (!removeProfile && !removeType)
		{
			Assert.AreEqual(succeeds ? stock - consumption / 100.0 : stock, room.GetForagableYield("food"), 0.000001);
		}
		gameworld.Verify(x => x.Add(It.IsAny<IGameItem>()), succeeds ? Times.Once : Times.Never);
		hook.Verify(x => x.Execute(It.IsAny<object[]>()), succeeds && revoke != "load" ? Times.Once : Times.Never);
		if (revoke is not null)
		{
			body.Verify(x => x.CanGet(output.Object, 0, ItemCanGetIgnore.None), Times.Never);
			origin.Verify(x => x.Insert(output.Object, false), succeeds ? Times.Once : Times.Never);
			proto.Verify(x => x.CreateNew(character.Object), succeeds ? Times.Once : Times.Never);
		}
	}

	[TestMethod]
	public void Room_ConcurrentDiscreteCompletionsSpendFinalPointOnce()
	{
		var profile = CreateProfileMock(79L, ("junk", 2.0));
		var profiles = new RevisableAll<IForagableProfile>();
		profiles.Add(profile.Object);
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
		gameworld.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		var room = CreateLoadedRoom(gameworld.Object, 79L, "junk", 1.0);
		var successes = 0;

		Parallel.For(0, 2, _ =>
		{
			if (room.TryConsumeYield("junk", 1.0))
			{
				Interlocked.Increment(ref successes);
			}
		});

		Assert.AreEqual(1, successes);
		Assert.AreEqual(0.0, room.GetForagableYield("junk"));
	}

	[TestMethod]
	public void Race_InheritedForage_UsesTheSameBiteSizeForStockAndNutrition()
	{
		var parent = new Mock<IRace>();
		parent.SetupGet(x => x.EdibleForagableYields).Returns(new[]
		{
			new EdibleForagableYield { YieldType = "browse", YieldPerBite = 0.25, HungerPerYield = 8.0 }
		});
		parent.Setup(x => x.CanEatForagableYield("browse")).Returns(true);
		var child = TestObjectFactory.CreateUninitialized<Race>();
		typeof(Race).GetProperty(nameof(Race.ParentRace))!.SetValue(child, parent.Object);
		typeof(Race).GetField("_edibleForagableYields", BindingFlags.Instance | BindingFlags.NonPublic)!
			.SetValue(child, new List<EdibleForagableYield>());

		Assert.IsTrue(child.CanEatForagableYield("browse"));
		Assert.AreEqual(0.25, child.BiteYield("browse"));
		var (_, nutrition, consumed) = child.EatYield("browse", 2.0);
		Assert.AreEqual(0.5, consumed);
		Assert.AreEqual(4.0, nutrition.SatiationPoints);
	}

	[TestMethod]
	public void ForagerAI_DirectEdibleYieldRemainsFractional()
	{
		var race = new Mock<IRace>();
		race.SetupGet(x => x.EdibleForagableYields).Returns(new[]
		{
			new EdibleForagableYield { YieldType = "grazing", YieldPerBite = 0.1 }
		});
		race.Setup(x => x.CanEatForagableYield("grazing")).Returns(true);
		var character = new Mock<MudSharp.Character.ICharacter>();
		character.SetupGet(x => x.Race).Returns(race.Object);
		var room = new Mock<IRoom>();
		room.Setup(x => x.GetForagableYield("grazing")).Returns(0.1);

		Assert.IsTrue(ForagerAIHelpers.HasDirectEdibleYield(character.Object, room.Object));
		room.Verify(x => x.CanConsumeYield(It.IsAny<string>(), It.IsAny<double>()), Times.Never);
	}

	[TestMethod]
	[DataRow(100.0, false)]
	[DataRow(25.0, false)]
	[DataRow(0.0, true)]
	public void ForagerAI_DiscreteFoodRespectsConsumption(double consumption, bool availableWithoutStock)
	{
		var proto = new Mock<IGameItemProto>();
		proto.Setup(x => x.IsItemType<FoodGameItemComponentProto>()).Returns(true);
		var foragable = new Mock<IForagable>();
		foragable.SetupGet(x => x.YieldConsumptionPercentage).Returns(consumption);
		foragable.SetupGet(x => x.ItemProto).Returns(proto.Object);
		foragable.SetupGet(x => x.ForagableTypes).Returns(new[] { "food" });
		foragable.Setup(x => x.CanForage(It.IsAny<MudSharp.Character.ICharacter>(), Outcome.MajorPass)).Returns(true);
		var profile = new Mock<IForagableProfile>();
		profile.SetupGet(x => x.Foragables).Returns(new[] { foragable.Object });
		var room = new Mock<IRoom>();
		room.SetupGet(x => x.ForagableProfile).Returns(profile.Object);
		room.SetupGet(x => x.ForagableTypes).Returns(["food"]);
		room.Setup(x => x.CanConsumeYield("food", consumption / 100.0)).Returns(false);
		var needs = new Mock<INeedsModel>();
		needs.SetupGet(x => x.Status).Returns(NeedsResult.Hungry);
		var race = new Mock<IRace>();
		race.SetupGet(x => x.EdibleForagableYields).Returns(Array.Empty<EdibleForagableYield>());
		var character = new Mock<MudSharp.Character.ICharacter>();
		character.SetupGet(x => x.State).Returns(CharacterState.Awake);
		character.SetupGet(x => x.Effects).Returns(Array.Empty<IEffect>());
		character.SetupGet(x => x.NeedsModel).Returns(needs.Object);
		character.SetupGet(x => x.Race).Returns(race.Object);
		character.SetupGet(x => x.Location).Returns(room.Object);

		Assert.AreEqual(availableWithoutStock, ForagerAIHelpers.HasEligibleForageableFood(character.Object, room.Object));
		Assert.AreEqual(availableWithoutStock, ForagerAIHelpers.TryForageForFood(character.Object));

		room.Setup(x => x.CanConsumeYield("food", consumption / 100.0)).Returns(true);
		Assert.IsTrue(ForagerAIHelpers.HasEligibleForageableFood(character.Object, room.Object));
		Assert.IsTrue(ForagerAIHelpers.TryForageForFood(character.Object));
		character.Verify(x => x.ExecuteCommand("forage food"), Times.Exactly(availableWithoutStock ? 2 : 1));
	}

	[TestMethod]
	public void Room_ExplicitProfileLoadedAfterConstruction_ResolvesAndRestoresPersistedYields()
	{
		var profiles = new RevisableAll<IForagableProfile>();
		var heartbeat = new Mock<IHeartbeatManager>();
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(profiles);
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(heartbeat.Object);
		var room = CreateForagingRoom(gameworld.Object, null, 42L);

		Assert.IsNull(room.ForagableProfile);

		var profile = CreateProfileMock(42L, ("food", 10.0), ("wood", 8.0), ("stone", 5.0));
		profiles.Add(profile.Object);
		var dbRoom = new DbRoom { Id = 100L, ForagableProfileId = 42L };
		dbRoom.RoomsForagableYields.Add(new DbRoomsForagableYield { ForagableType = "food", Yield = 3.0 });
		dbRoom.RoomsForagableYields.Add(new DbRoomsForagableYield { ForagableType = "wood", Yield = 2.0 });
		dbRoom.RoomsForagableYields.Add(new DbRoomsForagableYield { ForagableType = "stone", Yield = 1.0 });

		room.PostLoadTasks(dbRoom);

		Assert.AreSame(profile.Object, room.ForagableProfile);
		Assert.AreEqual(3.0, room.GetForagableYield("food"));
		Assert.AreEqual(2.0, room.GetForagableYield("wood"));
		Assert.AreEqual(1.0, room.GetForagableYield("stone"));
		CollectionAssert.AreEquivalent(new[] { "food", "wood", "stone" }, room.ForagableTypes.ToArray());
		Assert.IsFalse(room.YieldsChanged);
	}

	[TestMethod]
	public void Room_NullExplicitProfile_StillUsesInheritedProfileAndPersistedYields()
	{
		var inheritedProfile = CreateProfileMock(55L, ("food", 6.0));
		var zone = new Mock<IZone>();
		zone.SetupGet(x => x.ForagableProfile).Returns(inheritedProfile.Object);
		var heartbeat = new Mock<IHeartbeatManager>();
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ForagableProfiles).Returns(new RevisableAll<IForagableProfile>());
		gameworld.SetupGet(x => x.HeartbeatManager).Returns(heartbeat.Object);
		var room = CreateForagingRoom(gameworld.Object, zone.Object, null);
		var dbRoom = new DbRoom();
		dbRoom.RoomsForagableYields.Add(new DbRoomsForagableYield { ForagableType = "food", Yield = 2.5 });

		room.PostLoadTasks(dbRoom);

		Assert.AreSame(inheritedProfile.Object, room.ForagableProfile);
		Assert.AreEqual(2.5, room.GetForagableYield("food"));
		Assert.IsFalse(room.YieldsChanged);
	}

	[TestMethod]
	public void Foragable_LoadFromDb_IgnoresBlankAndDuplicateTypes()
	{
		var proto = new Mock<IGameItemProto>();
		var gameworld = CreateGameworld(itemProto: proto.Object);
		var foragable = new Foragable(new DbForagable
		{
			Id = 1,
			RevisionNumber = 0,
			Name = "Wild Berries",
			ForagableTypes = "food,, Food, wood ",
			ForageDifficulty = (int)Difficulty.Normal,
			RelativeChance = 100,
			MinimumOutcome = (int)Outcome.MajorFail,
			MaximumOutcome = (int)Outcome.MajorPass,
			QuantityDiceExpression = "1",
			ItemProtoId = 1,
			EditableItem = CreateEditableItem()
		}, gameworld.Object);

		CollectionAssert.AreEqual(new[] { "food", "wood" }, foragable.ForagableTypes.ToArray());
		Assert.AreEqual(100.0, foragable.YieldConsumptionPercentage);
	}

	[TestMethod]
	public void Foragable_LoadFromDb_BlankTypesCannotSubmit()
	{
		var proto = new Mock<IGameItemProto>();
		var gameworld = CreateGameworld(itemProto: proto.Object);
		var foragable = new Foragable(new DbForagable
		{
			Id = 1,
			RevisionNumber = 0,
			Name = "Wild Berries",
			ForagableTypes = "",
			ForageDifficulty = (int)Difficulty.Normal,
			RelativeChance = 100,
			MinimumOutcome = (int)Outcome.MajorFail,
			MaximumOutcome = (int)Outcome.MajorPass,
			QuantityDiceExpression = "1",
			ItemProtoId = 1,
			EditableItem = CreateEditableItem()
		}, gameworld.Object);

		Assert.IsFalse(foragable.ForagableTypes.Any());
		Assert.IsFalse(foragable.CanSubmit());
	}

	[TestMethod]
	public void Foragable_LoadFromDb_CommodityOutputCanSubmit()
	{
		var material = new Mock<ISolid>();
		material.SetupGet(x => x.Id).Returns(22);
		material.SetupGet(x => x.Name).Returns("Oak");
		var gameworld = CreateGameworld(material: material.Object);
		var foragable = new Foragable(new DbForagable
		{
			Id = 1,
			RevisionNumber = 0,
			Name = "Fallen Branches",
			ForagableTypes = "wood",
			ForageDifficulty = (int)Difficulty.Normal,
			RelativeChance = 100,
			MinimumOutcome = (int)Outcome.MajorFail,
			MaximumOutcome = (int)Outcome.MajorPass,
			QuantityDiceExpression = "1",
			ItemProtoId = 0,
			CommodityMaterialId = 22,
			CommodityWeightExpression = "500",
			EditableItem = CreateEditableItem()
		}, gameworld.Object);

		Assert.IsNull(foragable.ItemProto);
		Assert.AreSame(material.Object, foragable.CommodityMaterial);
		Assert.AreEqual("500", foragable.CommodityWeightExpression);
		Assert.IsTrue(foragable.CanSubmit());
	}

	[TestMethod]
	public void ForagableProfile_GetForageResult_ReturnsCommodityMatch()
	{
		var actor = Mock.Of<MudSharp.Character.ICharacter>();
		var foragable = CreateForagable(1, "Fallen Branches", "wood", Difficulty.Normal, commodity: true);
		foragable.Setup(x => x.CanForage(actor, Outcome.Pass)).Returns(true);
		var gameworld = CreateGameworld(foragable: foragable.Object);
		var profile = CreateProfile(gameworld.Object, "wood", 1);
		var outcomes = new Dictionary<Difficulty, CheckOutcome>
		{
			[Difficulty.Normal] = CheckOutcome.SimpleOutcome(CheckType.ForageCheck, Outcome.Pass)
		};

		Assert.AreSame(foragable.Object, profile.GetForageResult(actor, outcomes, "wood"));
	}

	[TestMethod]
	public void ForagableProfile_GetForageResult_RequiresMatchingProfileYield()
	{
		var foragable = CreateForagable(1, "Loose Stones", "stone", Difficulty.Normal);
		var gameworld = CreateGameworld(foragable: foragable.Object);
		var profile = CreateProfile(gameworld.Object, "wood", 1);
		var outcomes = new Dictionary<Difficulty, CheckOutcome>
		{
			[Difficulty.Normal] = CheckOutcome.SimpleOutcome(CheckType.ForageCheck, Outcome.Pass)
		};

		Assert.IsNull(profile.GetForageResult(Mock.Of<MudSharp.Character.ICharacter>(), outcomes, "stone"));
	}

	[TestMethod]
	public void ForagableProfile_GetForageResult_SkipsForagablesWithoutDifficultyOutcome()
	{
		var foragable = CreateForagable(1, "Wild Berries", "food", Difficulty.Impossible);
		var gameworld = CreateGameworld(foragable: foragable.Object);
		var profile = CreateProfile(gameworld.Object, "food", 1);
		var outcomes = new Dictionary<Difficulty, CheckOutcome>
		{
			[Difficulty.Normal] = CheckOutcome.SimpleOutcome(CheckType.ForageCheck, Outcome.Pass)
		};

		Assert.IsNull(profile.GetForageResult(Mock.Of<MudSharp.Character.ICharacter>(), outcomes, "food"));
		foragable.Verify(x => x.CanForage(It.IsAny<MudSharp.Character.ICharacter>(), It.IsAny<Outcome>()), Times.Never);
	}

	[TestMethod]
	public void ForagableProfile_GetForageResult_ReturnsWeightedMatch()
	{
		var actor = Mock.Of<MudSharp.Character.ICharacter>();
		var foragable = CreateForagable(1, "Wild Berries", "food", Difficulty.Normal);
		foragable.Setup(x => x.CanForage(actor, Outcome.Pass)).Returns(true);
		var gameworld = CreateGameworld(foragable: foragable.Object);
		var profile = CreateProfile(gameworld.Object, "food", 1);
		var outcomes = new Dictionary<Difficulty, CheckOutcome>
		{
			[Difficulty.Normal] = CheckOutcome.SimpleOutcome(CheckType.ForageCheck, Outcome.Pass)
		};

		Assert.AreSame(foragable.Object, profile.GetForageResult(actor, outcomes, "food"));
	}

	private static Mock<IForagable> CreateForagable(long id, string name, string forageType, Difficulty difficulty,
		bool commodity = false)
	{
		var proto = new Mock<IGameItemProto>();
		proto.SetupGet(x => x.Id).Returns(id + 100);
		proto.SetupGet(x => x.RevisionNumber).Returns(0);
		proto.SetupGet(x => x.Name).Returns(name);

		var foragable = new Mock<IForagable>();
		foragable.SetupGet(x => x.Id).Returns(id);
		foragable.SetupGet(x => x.Name).Returns(name);
		if (commodity)
		{
			foragable.SetupGet(x => x.ItemProto).Returns((IGameItemProto)null!);
		}
		else
		{
			foragable.SetupGet(x => x.ItemProto).Returns(proto.Object);
		}

		if (commodity)
		{
			var material = new Mock<ISolid>();
			material.SetupGet(x => x.Id).Returns(id + 200);
			material.SetupGet(x => x.Name).Returns(name);
			foragable.SetupGet(x => x.CommodityMaterial).Returns(material.Object);
			foragable.SetupGet(x => x.CommodityWeightExpression).Returns("500");
		}
		foragable.SetupGet(x => x.ForagableTypes).Returns(new[] { forageType });
		foragable.SetupGet(x => x.ForageDifficulty).Returns(difficulty);
		foragable.SetupGet(x => x.RelativeChance).Returns(100);
		foragable.SetupGet(x => x.YieldConsumptionPercentage).Returns(100.0);
		return foragable;
	}

	private static ForagableProfile CreateProfile(IFuturemud gameworld, string yieldType, long foragableId)
	{
		var profile = new DbForagableProfile
		{
			Id = 10,
			RevisionNumber = 0,
			Name = "Test Profile",
			EditableItem = CreateEditableItem()
		};
		profile.ForagableProfilesForagables.Add(new DbForagableProfilesForagables
		{
			ForagableId = foragableId
		});
		profile.ForagableProfilesMaximumYields.Add(new DbForagableProfilesMaximumYields
		{
			ForageType = yieldType,
			Yield = 10.0
		});
		return new ForagableProfile(profile, gameworld);
	}

	private static Mock<IFuturemud> CreateGameworld(IGameItemProto? itemProto = null, IForagable? foragable = null,
		ISolid? material = null, ITag? tag = null)
	{
		var progRepo = new Mock<IUneditableAll<IFutureProg>>();
		progRepo.Setup(x => x.Get(It.IsAny<long>())).Returns((IFutureProg)null!);

		var itemRepo = new Mock<IUneditableRevisableAll<IGameItemProto>>();
		itemRepo.Setup(x => x.Get(It.IsAny<long>())).Returns(itemProto!);

		var materialRepo = new Mock<IUneditableAll<ISolid>>();
		materialRepo.Setup(x => x.Get(It.IsAny<long>())).Returns(material!);

		var tagRepo = new Mock<IUneditableAll<ITag>>();
		tagRepo.Setup(x => x.Get(It.IsAny<long>())).Returns(tag!);

		var foragableRepo = new Mock<IUneditableRevisableAll<IForagable>>();
		foragableRepo.Setup(x => x.Get(It.IsAny<long>())).Returns(foragable!);

		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.FutureProgs).Returns(progRepo.Object);
		gameworld.SetupGet(x => x.ItemProtos).Returns(itemRepo.Object);
		gameworld.SetupGet(x => x.Materials).Returns(materialRepo.Object);
		gameworld.SetupGet(x => x.Tags).Returns(tagRepo.Object);
		gameworld.SetupGet(x => x.Foragables).Returns(foragableRepo.Object);
		return gameworld;
	}

	private static DbEditableItem CreateEditableItem()
	{
		return new DbEditableItem
		{
			RevisionNumber = 0,
			RevisionStatus = (int)RevisionStatus.Current,
			BuilderAccountId = 1,
			BuilderDate = DateTime.UtcNow
		};
	}

	private static Room CreateForagingRoom(IFuturemud gameworld, IZone? zone, long? explicitProfileId)
	{
		var room = TestObjectFactory.CreateUninitialized<Room>();
		SetLateInitialisingGameworld(room, gameworld);
		typeof(Room).GetField("_owningZone", BindingFlags.Instance | BindingFlags.NonPublic)!
			.SetValue(room, zone);
		typeof(Room).GetField("_foragableYields", BindingFlags.Instance | BindingFlags.NonPublic)!
			.SetValue(room, new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase));
		typeof(Room).GetField("_foragableProfileId", BindingFlags.Instance | BindingFlags.NonPublic)!
			.SetValue(room, explicitProfileId ?? 0);
		return room;
	}

	private static void SetLateInitialisingGameworld(object item, IFuturemud gameworld)
	{
		typeof(LateKeywordedInitialisingItem)
			.GetProperty(nameof(LateKeywordedInitialisingItem.Gameworld),
				BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
			.SetValue(item, gameworld);
	}

	private sealed class ForageTimeExpressionScope : IDisposable
	{
		private readonly Futuremud _game;
		private readonly List<Futuremud> _games;

		public ForageTimeExpressionScope()
		{
			_game = TestObjectFactory.CreateUninitialized<Futuremud>();
			typeof(Futuremud).GetField("_staticConfigurations", BindingFlags.Instance | BindingFlags.NonPublic)!
			                 .SetValue(_game, new Dictionary<string, string> { ["BaseForageTimeExpression"] = "1" });
			_games = (List<Futuremud>)typeof(Futuremud)
				.GetField("_allgames", BindingFlags.Static | BindingFlags.NonPublic)!
				.GetValue(null)!;
			_games.Insert(0, _game);
		}

		public void Dispose()
		{
			_games.Remove(_game);
		}
	}

	private sealed class CommodityPrototypeScope : IDisposable
	{
		private readonly IGameItemProto _previous = CommodityGameItemComponentProto.ItemPrototype;

		public void Dispose()
		{
			CommodityGameItemComponentProto.ItemPrototype = _previous;
		}
	}

	private static Room CreateLoadedRoom(IFuturemud gameworld, long profileId, string yieldType, double yield)
	{
		var room = CreateForagingRoom(gameworld, null, profileId);
		var dbRoom = new DbRoom { ForagableProfileId = profileId };
		dbRoom.RoomsForagableYields.Add(new DbRoomsForagableYield { ForagableType = yieldType, Yield = yield });
		room.PostLoadTasks(dbRoom);
		return room;
	}

	private static void RunYieldTicks(Room room, int count)
	{
		var yieldTick = typeof(Room).GetMethod("YieldTick", BindingFlags.Instance | BindingFlags.NonPublic)!;
		for (var i = 0; i < count; i++)
		{
			yieldTick.Invoke(room, null);
		}
	}

	private static Mock<IForagableProfile> CreateProfileMock(long id,
		params (string Type, double Maximum)[] yields)
	{
		var profile = new Mock<IForagableProfile>();
		profile.SetupGet(x => x.Id).Returns(id);
		profile.SetupGet(x => x.RevisionNumber).Returns(1);
		profile.SetupGet(x => x.Status).Returns(RevisionStatus.Current);
		profile.SetupGet(x => x.MaximumYieldPoints)
			.Returns(yields.ToDictionary(x => x.Type, x => x.Maximum));
		profile.SetupGet(x => x.HourlyYieldPoints)
			.Returns(new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase));
		return profile;
	}

	private static Mock<IForagableProfile> CreateRecoveringProfileMock(long id, string type, double maximum,
		double hourly)
	{
		var profile = CreateProfileMock(id, (type, maximum));
		profile.SetupGet(x => x.HourlyYieldPoints)
			.Returns(new Dictionary<string, double>(StringComparer.InvariantCultureIgnoreCase) { [type] = hourly });
		return profile;
	}
}
