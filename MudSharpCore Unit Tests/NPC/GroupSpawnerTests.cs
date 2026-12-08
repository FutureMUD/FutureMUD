#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp_Unit_Tests;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.NPC;
using MudSharp.NPC.AI.Groups;
using MudSharp.NPC.Templates;
using MudSharp.PerceptionEngine;

namespace MudSharpCore_Unit_Tests.NPC;

[TestClass]
public class GroupSpawnerTests
{
	[TestMethod]
	public void Reload_MidBatch_PreservesRefillUntilTargetAndNextRow()
	{
		var now = DateTime.UtcNow;
		var settings = new GroupSpawnerSettings { GroupId = 50, LastRow = 8, LastArrival = now, Batch = 2, Interval = TimeSpan.FromHours(1) };
		settings.Rows.Add(new GroupSpawnerRow(8, 3, 5) { Refilling = true });
		settings.Rows.Add(new GroupSpawnerRow(9, 2, 3) { Condition = 71 });
		var loaded = GroupSpawnerSettings.Load(settings.ToXml());
		Assert.AreEqual(now, loaded.LastArrival);
		Assert.AreEqual(settings.Interval, loaded.Interval);
		Assert.AreEqual(9L, loaded.InTurnOrder().First().TemplateId);
		Assert.IsTrue(loaded.Rows[0].NeedsRefill(3));
		Assert.IsFalse(loaded.Rows[0].NeedsRefill(5));
		Assert.IsFalse(loaded.Rows[1].NeedsRefill(2));
		Assert.IsTrue(loaded.Rows[1].NeedsRefill(1));
		var clone = loaded.CloneSettings();
		Assert.IsNull(clone.GroupId);
		Assert.IsNull(clone.LastArrival);
		Assert.AreEqual(71L, clone.Rows[1].Condition);
		Assert.IsFalse(clone.Rows[0].NeedsRefill(3));
	}

	[TestMethod]
	public void CensusAndPreview_CountLivingRosterAcrossLocationsAndPreserveProgress()
	{
		var f = new Fixture();
		var active = f.Npc(CharacterStatus.Active, CharacterState.Awake);
		var dormant = f.Npc(CharacterStatus.Active, CharacterState.Stasis);
		var dead = f.Npc(CharacterStatus.Deceased, CharacterState.Dead);
		f.Group.SetupGet(x => x.GroupMembers).Returns(new[] { active, dormant, dead });
		var spawner = f.Spawner();
		var original = spawner.SaveDefinition();
		Assert.AreEqual(2, spawner.CountCurrentNPCs());
		Assert.AreEqual(2, spawner.CountCurrentNPCs(f.Template));
		StringAssert.Contains(spawner.GroupReport(f.Actor.Object, true), "No eligible arrival room");
		Assert.AreEqual(original, spawner.SaveDefinition());
		Assert.IsFalse(spawner.Changed);
		f.Room.SetupGet(x => x.Characters).Returns(Array.Empty<ICharacter>());
		StringAssert.Contains(spawner.GroupReport(f.Actor.Object, true), "Up to 1");
	}

	[TestMethod]
	public void GroupBinding_DuplicateOwnerRejectedAndDeletedGroupNeverRecreated()
	{
		var f = new Fixture();
		var first = f.Spawner();
		var second = f.Spawner(2, bind: false);
		f.Spawners.Add(first);
		f.Spawners.Add(second);
		Assert.IsFalse(second.BuildingCommand(f.Actor.Object, new StringStack("group Herd")));
		Assert.IsNull(GroupSpawnerSettings.Load(XElement.Parse(second.SaveDefinition())).GroupId);
		f.Groups.Remove(f.Group.Object);
		first.CheckSpawn();
		StringAssert.Contains(first.GroupReport(f.Actor.Object, true), "missing");
		Assert.AreEqual(0, f.Groups.Count());
	}

	[TestMethod]
	public void SaveGroupConfiguration_PreservesArrivalRoomWithoutDuplicatingItsRow()
	{
		using var database = new InMemoryDatabaseTestScope();
		var f = new Fixture();
		var spawner = f.Spawner();
		var stored = new MudSharp.Models.NPCSpawner { Id = 1, Name = "Deer", Definition = "<Definition/>" };
		stored.Rooms.Add(new MudSharp.Models.NPCSpawnerRoom { RoomId = 5 });
		stored.Rooms.Add(new MudSharp.Models.NPCSpawnerRoom { RoomId = 7 });
		database.Context.NpcSpawners.Add(stored);
		database.Context.SaveChanges();
		spawner.Save();
		database.Context.SaveChanges();
		database.Context.ChangeTracker.Clear();
		var result = database.Context.NpcSpawners.Include(x => x.Rooms).Single();
		Assert.AreEqual((int)SpawnStrategy.Group, result.SpawnStrategy);
		Assert.AreEqual(5L, result.Rooms.Single().RoomId);
		Assert.AreEqual(50L, GroupSpawnerSettings.Load(XElement.Parse(result.Definition)).GroupId);
	}

	[TestMethod]
	public void Preview_MissingMemberCondition_BlocksOnlyThatRow()
	{
		var f = new Fixture();
		f.Room.SetupGet(x => x.Characters).Returns(Array.Empty<ICharacter>());
		var settings = new GroupSpawnerSettings { GroupId = 50 };
		settings.Rows.Add(new GroupSpawnerRow(8, 3, 5) { Condition = 555 });
		settings.Rows.Add(new GroupSpawnerRow(9, 1, 2));
		var spawner = f.Spawner(settings: settings);
		var preview = spawner.GroupReport(f.Actor.Object, true);
		StringAssert.Contains(preview, "member condition false or unavailable");
		StringAssert.Contains(preview, "Buck (#9): 0");
		StringAssert.Contains(preview, "Up to 1");
	}

	private sealed class Fixture
	{
		private readonly Mock<IFuturemud> _world = new();
		public All<IGroupAI> Groups { get; } = new();
		public All<INPCSpawner> Spawners { get; } = new();
		public Mock<IGroupAI> Group { get; } = new();
		public Mock<IRoom> Room { get; } = new();
		public Mock<ICharacter> Actor { get; } = new();
		public INPCTemplate Template { get; } = Mock.Of<INPCTemplate>(x => x.Id == 8 && x.Name == "Doe" && x.Status == RevisionStatus.Current);

		public Fixture()
		{
			Actor.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
			Actor.SetupGet(x => x.Gameworld).Returns(_world.Object);
			Group.SetupGet(x => x.Id).Returns(50);
			Group.SetupGet(x => x.Name).Returns("Herd");
			Groups.Add(Group.Object);
			var templates = new RevisableAll<INPCTemplate>();
			templates.Add(Template);
			templates.Add(Mock.Of<INPCTemplate>(x => x.Id == 9 && x.Name == "Buck" && x.Status == RevisionStatus.Current));
			var progs = new All<IFutureProg>();
			var active = new Mock<IFutureProg>();
			active.SetupGet(x => x.Id).Returns(4);
			active.Setup(x => x.Execute<bool?>(It.IsAny<object[]>())).Returns(true);
			progs.Add(active.Object);
			var rooms = new All<IRoom>();
			Room.SetupGet(x => x.Id).Returns(5);
			Room.SetupGet(x => x.Characters).Returns(new[] { Mock.Of<ICharacter>(x => x.IsPlayerCharacter) });
			rooms.Add(Room.Object);
			_world.SetupGet(x => x.FutureProgs).Returns(progs);
			_world.SetupGet(x => x.GroupAIs).Returns(Groups);
			_world.SetupGet(x => x.NPCSpawners).Returns(Spawners);
			_world.SetupGet(x => x.NpcTemplates).Returns(templates);
			_world.SetupGet(x => x.Rooms).Returns(rooms);
			_world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		}

		public ICharacter Npc(CharacterStatus status, CharacterState state) =>
			Mock.Of<INPC>(x => x.Status == status && x.State == state && x.Template == Template);

		public NPCSpawner Spawner(long id = 1, bool bind = true, GroupSpawnerSettings? settings = null)
		{
			if (settings is null)
			{
				settings = new GroupSpawnerSettings { GroupId = bind ? 50 : null };
				settings.Rows.Add(new GroupSpawnerRow(8, 3, 5));
			}
			var model = new MudSharp.Models.NPCSpawner { Id = id, Name = "Deer", SpawnStrategy = (int)SpawnStrategy.Group,
				IsActiveProgId = 4, Definition = settings.ToXml().ToString() };
			model.Rooms.Add(new MudSharp.Models.NPCSpawnerRoom { RoomId = 5 });
			return new NPCSpawner(model, _world.Object);
		}
	}
}
