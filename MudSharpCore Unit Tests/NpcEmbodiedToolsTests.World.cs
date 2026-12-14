#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Body.Position;
using MudSharp.Body.Position.PositionStates;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Character.Heritage;
using MudSharp.Combat;
using MudSharp.Combat.Moves;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Form.Material;
using MudSharp.Form.Shape;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Prototypes;
using MudSharp.FutureProg;
using MudSharp.Health;
using MudSharp.Movement;
using MudSharp.NPC;
using MudSharp.NPC.AI;
using MudSharp.PerceptionEngine;
using MudSharp.Planes;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

public sealed partial class NpcEmbodiedToolsTests
{
	private sealed class ActionWorld
	{
		internal AIControlledAI Mind { get; }
		internal Mock<ICharacter> Npc { get; }
		internal Mock<IRoom> Room { get; }
		internal Mock<IBody> Body { get; }
		internal Mock<ICharacter> Other { get; } = new();
		internal HashSet<string> Tools => ConfiguredToolSet(Mind);

		internal ActionWorld(params string[] tools)
		{
			(Mind, Npc, Room) = ReadyFixture(true);
			Mind.Id = 42;
			Tools.Clear();
			Tools.UnionWith(tools);
			Body = Mock.Get(Npc.Object.Body);
			Body.SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1));
			var world = Mock.Of<IFuturemud>();
			Npc.SetupGet(x => x.Gameworld).Returns(world);
			Npc.SetupGet(x => x.SpatialLocation).Returns(() => new SpatialLocation(Npc.Object.Location,
				Npc.Object.RoomLayer, Npc.Object.RoutePositionMetres));
			Npc.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
			Npc.SetupGet(x => x.PositionState).Returns(PositionStanding.Instance);
			Npc.Setup(x => x.CanManipulateItem(It.IsAny<IGameItem>())).Returns((true, ""));
			Other.As<ICharacterInstance>();
			Other.SetupGet(x => x.Gameworld).Returns(world);
			Other.SetupGet(x => x.Location).Returns(Room.Object);
			Other.SetupGet(x => x.SpatialLocation).Returns(() => new SpatialLocation(Other.Object.Location,
				Other.Object.RoomLayer, Other.Object.RoutePositionMetres));
			Other.SetupGet(x => x.State).Returns(CharacterState.Awake);
			Other.SetupGet(x => x.InstanceId).Returns(2);
			Npc.Setup(x => x.ColocatedWith(Other.Object)).Returns(() =>
				ReferenceEquals(Other.Object.Location, Npc.Object.Location) && Other.Object.RoomLayer == Npc.Object.RoomLayer);
			Other.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
			Mock.Get(Other.Object.Body).SetupGet(x => x.BasePlanarPresence).Returns(PlanarPresenceDefinition.DefaultMaterial(1));
			Other.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(),
				It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns("a visitor");
			RegisterCombatBodies(Mind, Npc, Other, Room);
			Room.Setup(x => x.LayerCharacters(RoomLayer.GroundLevel)).Returns([Npc.Object, Other.Object]);
		}

		internal NpcEmbodiedTools Observe(bool routine = false) =>
			NpcEmbodiedTools.Observe(Mind, Npc.Object, null, new NpcAgentReferences(), routine);

		internal Mock<IGameItem> Item(string label, bool held = false)
		{
			var item = new Mock<IGameItem>();
			item.Setup(x => x.Equals(It.IsAny<IGameItem>())).Returns<IGameItem>(x => ReferenceEquals(item.Object, x));
			item.Setup(x => x.HowSeen(It.IsAny<IPerceiver>(), It.IsAny<bool>(), It.IsAny<DescriptionType>(),
				It.IsAny<bool>(), It.IsAny<PerceiveIgnoreFlags>())).Returns(label);
			if (held)
			{
				item.SetupGet(x => x.InInventoryOf).Returns(Body.Object);
				Body.SetupGet(x => x.ItemsInHands).Returns([item.Object]);
				Body.SetupGet(x => x.ExternalItems).Returns([item.Object]);
				Body.SetupGet(x => x.HeldOrWieldedItems).Returns([item.Object]);
			}
			else
			{
				item.SetupGet(x => x.Location).Returns(Room.Object);
				Room.SetupGet(x => x.GameItems).Returns([item.Object]);
			}
			return item;
		}

		internal Mock<IRoomExit> Exit()
		{
			var exit = new Mock<IRoomExit> { DefaultValue = DefaultValue.Mock };
			exit.SetupGet(x => x.Origin).Returns(Room.Object);
			exit.SetupGet(x => x.Destination).Returns(Mock.Of<IRoom>(x => x.Id == 18));
			exit.SetupGet(x => x.Exit.Door).Returns((IDoor)null!);
			exit.Setup(x => x.DescribeFor(Npc.Object, true)).Returns("east");
			Room.Setup(x => x.ExitsFor(Npc.Object, false)).Returns([exit.Object]);
			Npc.Setup(x => x.CanSee(Room.Object, exit.Object, PerceiveIgnoreFlags.None)).Returns(true);
			Npc.Setup(x => x.CanCross(exit.Object)).Returns((true, null!));
			AllowedRoomSet(Mind).Add(18);
			return exit;
		}

		internal Mock<ICombat> Fight(bool melee)
		{
			Mind.Thinking.Enabled = true;
			Mind.Thinking.SetRoute("combat", "reasoning");
			var fight = new Mock<ICombat>();
			fight.SetupGet(x => x.Combatants).Returns([Npc.Object, Other.Object]);
			Npc.SetupGet(x => x.Combat).Returns(fight.Object);
			Npc.SetupGet(x => x.CombatTarget).Returns(Other.Object);
			Npc.SetupGet(x => x.MeleeRange).Returns(melee);
			Npc.SetupGet(x => x.CombatSettings).Returns(Mock.Of<ICharacterCombatSettings>());
			Npc.SetupGet(x => x.CombatStrategyMode).Returns(CombatStrategyMode.FullDefense);
			Npc.Setup(x => x.CanMove(CanMoveFlags.IgnoreCancellableActionBlockers)).Returns(CanMoveResponse.True);
			Other.SetupGet(x => x.Combat).Returns(fight.Object);
			return fight;
		}
	}

	private static string OnlyChoice(NpcEmbodiedTools view, string tool)
	{
		Assert.Contains(tool, view.Available);
		return view.TargetChoices(tool)!.Single();
	}

	[TestMethod]
	public void Privacy_AnOptedOutPlayerSuspendsTheWholeSceneOnlyWhilePresent()
	{
		var world = new ActionWorld("inspect");
		world.Room.SetupGet(x => x.Characters).Returns([world.Npc.Object, world.Other.Object]);
		world.Other.SetupGet(x => x.IsPlayerCharacter).Returns(true);
		Assert.IsFalse(NpcAgentRuntime.PrivateScene(world.Npc.Object));
		world.Other.Setup(x => x.AffectedBy<NpcScenePrivacy>()).Returns(true);
		Assert.IsTrue(NpcAgentRuntime.PrivateScene(world.Npc.Object));
		world.Room.SetupGet(x => x.Characters).Returns([world.Npc.Object]);
		Assert.IsFalse(NpcAgentRuntime.PrivateScene(world.Npc.Object));
	}

	[TestMethod]
	public void CloseAndOpen_AreIndependentAndRejectStaleLocationAndAuthority()
	{
		var f = new ActionWorld("open");
		var box = f.Item("a box");
		var lid = new Mock<IOpenable>();
		box.Setup(x => x.GetItemType<IOpenable>()).Returns(lid.Object);
		lid.SetupGet(x => x.Parent).Returns(box.Object);
		var open = true;
		lid.SetupGet(x => x.IsOpen).Returns(() => open);
		lid.Setup(x => x.CanClose(f.Body.Object)).Returns(() => open);
		var revoke = false;
		f.Body.Setup(x => x.CanClose(lid.Object)).Returns(() =>
		{
			if (revoke) f.Tools.Remove("close");
			return true;
		});
		f.Body.Setup(x => x.Close(lid.Object, null!, null!)).Callback(() => open = false);
		f.Body.Setup(x => x.CanOpen(lid.Object)).Returns(true);
		f.Body.Setup(x => x.Open(lid.Object, null!, null!, false)).Callback(() => open = true);
		Assert.DoesNotContain("close", f.Observe().Available);
		f.Tools.Add("close");
		var original = f.Observe();
		var handle = OnlyChoice(original, "close");
		f.Npc.SetupGet(x => x.RoomLayer).Returns(RoomLayer.InTrees);
		Assert.IsFalse(original.Execute("close", handle, "").Succeeded);
		f.Npc.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		revoke = true;
		Assert.IsFalse(original.Execute("close", handle, "").Succeeded);
		Assert.IsTrue(open);
		f.Tools.Add("close");
		revoke = false;
		var now = f.Observe();
		Assert.IsFalse(now.Execute("close", handle, "").Succeeded);
		Assert.IsTrue(now.Execute("close", OnlyChoice(now, "close"), "").Succeeded);
		Assert.IsFalse(open);
		Assert.DoesNotContain("close", now.Available);
		var after = f.Observe();
		Assert.IsTrue(after.Execute("open", OnlyChoice(after, "open"), "").Succeeded);
		Assert.IsTrue(open);
		f.Body.Verify(x => x.Close(lid.Object, null!, null!), Times.Once);
	}

	[TestMethod]
	public void Close_DoesNotOfferLidlessVesselsOrRetainLostAccess()
	{
		var f = new ActionWorld("close");
		var item = f.Item("a pail");
		var lid = new Mock<IOpenable>();
		lid.SetupGet(x => x.IsOpen).Returns(true);
		item.Setup(x => x.GetItemType<IOpenable>()).Returns(lid.Object);
		Assert.DoesNotContain("close", f.Observe().Available);
		lid.Setup(x => x.CanClose(f.Body.Object)).Returns(true);
		var view = f.Observe();
		var handle = OnlyChoice(view, "close");
		lid.Setup(x => x.CanClose(f.Body.Object)).Returns(false);
		Assert.IsFalse(view.Execute("close", handle, "").Succeeded);
		f.Body.Verify(x => x.Close(lid.Object, null!, null!), Times.Never);
	}

	[TestMethod]
	public void Knock_IsBoundToTheDoorThatWasSeenAndTheCurrentExitGrant()
	{
		var f = new ActionWorld("knock");
		var exit = f.Exit();
		var door = new Mock<IDoor>();
		door.SetupGet(x => x.Parent).Returns(Mock.Of<IGameItem>());
		exit.SetupGet(x => x.Exit.Door).Returns(door.Object);
		var view = f.Observe();
		var handle = OnlyChoice(view, "knock");
		exit.SetupGet(x => x.Exit.Door).Returns(Mock.Of<IDoor>(x => x.Parent == door.Object.Parent));
		Assert.IsFalse(view.Execute("knock", handle, "").Succeeded);
		exit.SetupGet(x => x.Exit.Door).Returns(door.Object);
		AllowedRoomSet(f.Mind).Remove(18);
		Assert.IsFalse(view.Execute("knock", handle, "").Succeeded);
		AllowedRoomSet(f.Mind).Add(18);
		Assert.IsTrue(view.Execute("knock", handle, "").Succeeded);
		door.Verify(x => x.Knock(f.Npc.Object, null), Times.Once);
	}

	[TestMethod]
	public void Door_ReportsAVisibleLockBesideTheExitAndHidesUnseenAttachments()
	{
		var f = new ActionWorld("open", "unlock");
		var exit = f.Exit();
		var door = new Mock<IDoor>();
		door.SetupGet(x => x.Parent).Returns(Mock.Of<IGameItem>());
		exit.SetupGet(x => x.Exit.Door).Returns(door.Object);
		var attachment = Mock.Of<IGameItem>();
		var latch = Mock.Of<ILock>(x => x.Parent == attachment && x.IsLocked);
		door.SetupGet(x => x.Locks).Returns([latch]);
		var hidden = false;
		f.Npc.Setup(x => x.CanSee(attachment, PerceiveIgnoreFlags.None)).Returns(() => !hidden);
		var visible = f.Observe();
		Assert.Contains("closed and visibly locked", JsonSerializer.Serialize(visible.View));
		Assert.Contains("unlock", visible.Available);
		hidden = true;
		Assert.DoesNotContain("unlock", visible.Available);
		var fresh = f.Observe();
		Assert.DoesNotContain("visibly locked", JsonSerializer.Serialize(fresh.View));
		Assert.Contains("open", fresh.Available, "A hidden obstruction can still return a native refusal.");
	}

	[TestMethod]
	public void Unlock_UsesOnlyTheHeldKeyFromThisObservationAndDoesNotOpenTheBox()
	{
		var f = new ActionWorld("lock", "unlock");
		var box = f.Item("a box");
		var latch = new Mock<ILock>();
		var keyItem = f.Item("a brass key", true);
		var key = Mock.Of<IKey>(x => x.Parent == keyItem.Object);
		keyItem.Setup(x => x.GetItemType<IKey>()).Returns(key);
		latch.SetupGet(x => x.Parent).Returns(box.Object);
		box.Setup(x => x.GetItemType<ILockable>()).Returns(Mock.Of<ILockable>(x => x.Locks == new[] { latch.Object }));
		var locked = true;
		latch.SetupGet(x => x.IsLocked).Returns(() => locked);
		latch.Setup(x => x.CanUnlock(f.Npc.Object, key)).Returns(true);
		latch.Setup(x => x.Unlock(f.Npc.Object, key, null, null)).Returns(() => { locked = false; return true; });
		latch.Setup(x => x.CanLock(f.Npc.Object, key)).Returns(true);
		latch.Setup(x => x.Lock(f.Npc.Object, key, null, null)).Returns(() => { locked = true; return true; });
		var view = f.Observe();
		var handle = OnlyChoice(view, "unlock");
		f.Body.SetupGet(x => x.HeldOrWieldedItems).Returns([]);
		Assert.IsFalse(view.Execute("unlock", handle, "").Succeeded);
		Assert.IsTrue(locked);
		f.Body.SetupGet(x => x.HeldOrWieldedItems).Returns([keyItem.Object]);
		Assert.IsTrue(view.Execute("unlock", handle, "").Succeeded);
		Assert.IsFalse(locked);
		Assert.DoesNotContain("unlock", view.Available);
		var next = f.Observe();
		Assert.IsTrue(next.Execute("lock", OnlyChoice(next, "lock"), "").Succeeded);
		Assert.IsTrue(locked);
		latch.Verify(x => x.SetLocked(It.IsAny<bool>(), It.IsAny<bool>()), Times.Never);
	}

	[TestMethod]
	public void WearAndRemove_RespectHandOccupancyAndCurrentBody()
	{
		var f = new ActionWorld("wear", "remove");
		var hat = f.Item("a hat", true);
		hat.Setup(x => x.GetItemType<IWearable>()).Returns(Mock.Of<IWearable>());
		var worn = false;
		f.Body.SetupGet(x => x.ItemsInHands).Returns(() => worn ? [] : [hat.Object]);
		f.Body.SetupGet(x => x.WornItems).Returns(() => worn ? [hat.Object] : []);
		f.Body.SetupGet(x => x.DirectWornItems).Returns(() => worn ? [hat.Object] : []);
		f.Body.Setup(x => x.CanWear(hat.Object)).Returns(true);
		f.Body.Setup(x => x.Wear(hat.Object, null, false)).Callback(() => worn = true);
		var view = f.Observe();
		Assert.IsTrue(view.Execute("wear", OnlyChoice(view, "wear"), "").Succeeded);
		var next = f.Observe();
		var handle = OnlyChoice(next, "remove");
		Assert.IsFalse(next.Execute("remove", handle, "").Succeeded);
		Assert.IsTrue(worn);
		f.Body.Setup(x => x.CanRemoveItem(hat.Object, ItemCanGetIgnore.IgnoreWeight)).Returns(true);
		f.Body.Setup(x => x.RemoveItem(hat.Object, null!, false, ItemCanGetIgnore.IgnoreWeight)).Callback(() => worn = false);
		Assert.IsTrue(next.Execute("remove", handle, "").Succeeded);
		Assert.IsFalse(worn);
	}

	[TestMethod]
	public void Lighting_CannotFollowAnItemMovedDuringTheComponentCheck()
	{
		var f = new ActionWorld("light");
		var lamp = f.Item("a lamp");
		var light = new Mock<ILightable>();
		light.As<IProduceLight>();
		lamp.Setup(x => x.GetItemType<ILightable>()).Returns(light.Object);
		light.Setup(x => x.CanLight(f.Npc.Object, null)).Returns(() =>
		{
			lamp.SetupGet(x => x.Location).Returns(Mock.Of<IRoom>());
			return true;
		});
		var view = f.Observe();
		Assert.IsFalse(view.Execute("light", OnlyChoice(view, "light"), "").Succeeded);
		light.Verify(x => x.Light(f.Npc.Object, null, null), Times.Never);
	}

	[TestMethod]
	public void Lighting_UsesTheLampComponentAndRechecksReachAndRoutineGrants()
	{
		var f = new ActionWorld("light", "extinguish");
		var lamp = f.Item("a lamp");
		var light = new Mock<ILightable>();
		light.As<IProduceLight>();
		lamp.Setup(x => x.GetItemType<ILightable>()).Returns(light.Object);
		var lit = false;
		light.SetupGet(x => x.Lit).Returns(() => lit);
		light.Setup(x => x.CanLight(f.Npc.Object, null)).Returns(true);
		light.Setup(x => x.Light(f.Npc.Object, null, null)).Returns(() => { lit = true; return true; });
		light.Setup(x => x.CanExtinguish(f.Npc.Object)).Returns(true);
		light.Setup(x => x.Extinguish(f.Npc.Object, null)).Returns(() => { lit = false; return true; });
		f.Mind.Thinking.Enabled = true;
		f.Mind.Thinking.SetRoutineTools(["extinguish"]);
		Assert.DoesNotContain("light", f.Observe(true).Available);
		var view = f.Observe();
		var handle = OnlyChoice(view, "light");
		f.Npc.Setup(x => x.CanManipulateItem(lamp.Object)).Returns((false, "too far"));
		Assert.IsFalse(view.Execute("light", handle, "").Succeeded);
		f.Npc.Setup(x => x.CanManipulateItem(lamp.Object)).Returns((true, ""));
		Assert.IsTrue(view.Execute("light", handle, "").Succeeded);
		var disabled = f.Observe(true);
		Assert.IsFalse(disabled.Execute("extinguish", OnlyChoice(disabled, "extinguish"), "").Succeeded);
		Assert.IsTrue(lit, "Routine grants alone cannot enable a disabled world level.");
		f.Mind.Thinking.ProfileName = "caretaker";
		NpcAgentRuntime.WorldPolicy(f.Npc.Object.Gameworld).ThinkingProfiles = new Dictionary<string, NpcThinkingProfile>
		{
			["caretaker"] = new() { Levels = { ["routine"] = new() { Enabled = true } } }
		};
		var next = f.Observe(true);
		Assert.IsTrue(next.Execute("extinguish", OnlyChoice(next, "extinguish"), "").Succeeded);
		Assert.IsFalse(lit);
	}

	[TestMethod]
	public void Fill_OnlyOfferedPairsAreAcceptedAndTheSmallerVolumeIsTransferred()
	{
		var f = new ActionWorld("fill");
		var cup = f.Item("a cup", true);
		var jug = f.Item("a jug");
		Mock<IPreparedLiquidContainer> Vessel(Mock<IGameItem> item)
		{
			var container = new Mock<IPreparedLiquidContainer>();
			container.SetupGet(x => x.Parent).Returns(item.Object);
			item.Setup(x => x.GetItemType<ILiquidContainer>()).Returns(container.Object);
			container.SetupGet(x => x.OwnsLiquidMixture).Returns(true);
			container.SetupGet(x => x.IsOpen).Returns(true);
			container.SetupGet(x => x.LiquidCapacity).Returns(1.0);
			container.SetupProperty(x => x.LiquidMixture);
			return container;
		}

		var vessel = Vessel(cup);
		var source = Vessel(jug);
		var water = new Mock<ILiquid>();
		water.SetupGet(x => x.MaterialDescription).Returns("clear water");
		water.SetupGet(x => x.DisplayColour).Returns(Telnet.Cyan);
		LiquidMixture Water() => new(water.Object, 2.0, f.Npc.Object.Gameworld);
		source.Object.LiquidMixture = Water();
		source.Setup(x => x.RemoveLiquidAmount(1.0, f.Npc.Object, "fill"))
			.Returns(() => source.Object.LiquidMixture.RemoveLiquidVolume(1.0));
		vessel.Setup(x => x.MergeLiquid(It.IsAny<LiquidMixture>(), f.Npc.Object, "fill"))
			.Callback<LiquidMixture, ICharacter, string>((mixture, _, _) => vessel.Object.LiquidMixture = mixture);
		var prototype = (LiquidContainerGameItemComponentProto)RuntimeHelpers.GetUninitializedObject(typeof(LiquidContainerGameItemComponentProto));
		source.SetupGet(x => x.Prototype).Returns(prototype);
		var view = f.Observe();
		var handle = OnlyChoice(view, "fill");
		SetField(prototype, "<AdjustQuantityProg>k__BackingField", Mock.Of<IFutureProg>());
		Assert.DoesNotContain("fill", f.Observe().Available, "A scripted source must not run a callback between the two writes.");
		Assert.IsFalse(view.Execute("fill", handle, "").Succeeded);
		source.Verify(x => x.RemoveLiquidAmount(It.IsAny<double>(), It.IsAny<ICharacter>(), It.IsAny<string>()), Times.Never);
		SetField(prototype, "<AdjustQuantityProg>k__BackingField", null!);
		Assert.IsFalse(view.Execute("fill", "arbitrary", "").Succeeded);
		source.Object.LiquidMixture = Water();
		Assert.IsFalse(view.Execute("fill", handle, "").Succeeded, "Replacing the source invalidates the offer.");
		Assert.IsNull(vessel.Object.LiquidMixture);
		var next = f.Observe();
		handle = OnlyChoice(next, "fill");
		Assert.IsTrue(next.Execute("fill", handle, "").Succeeded);
		Assert.AreEqual(1.0, vessel.Object.LiquidMixture.TotalVolume);
		Assert.AreEqual(1.0, source.Object.LiquidMixture.TotalVolume);
		Assert.IsFalse(next.Execute("fill", handle, "").Succeeded);
		Assert.DoesNotContain("fill", f.Observe().Available);
	}

	[TestMethod]
	public void Pace_ChangesTheOfferedPostureOnlyAndRejectsAStaleSpeed()
	{
		var f = new ActionWorld("pace");
		IMoveSpeed Speed(string name) => Mock.Of<IMoveSpeed>(x => x.Position == PositionStanding.Instance && x.Name == name);
		var walk = Speed("walk");
		var run = Speed("run");
		Mock.Get(walk).SetupGet(x => x.Multiplier).Returns(1.0);
		Mock.Get(run).SetupGet(x => x.Multiplier).Returns(0.5);
		var speeds = new Dictionary<IPositionState, IMoveSpeed> { [PositionStanding.Instance] = walk };
		f.Npc.SetupGet(x => x.Speeds).Returns([walk, run]);
		f.Npc.SetupGet(x => x.CurrentSpeeds).Returns(speeds);
		var view = f.Observe();
		var handle = OnlyChoice(view, "pace");
		Assert.Contains("faster", JsonSerializer.Serialize(view.View));
		Assert.IsFalse(view.Execute("pace", "run", "").Succeeded);
		speeds[PositionStanding.Instance] = Speed("limp");
		Assert.IsFalse(view.Execute("pace", handle, "").Succeeded);
		speeds[PositionStanding.Instance] = walk;
		Assert.IsTrue(view.Execute("pace", handle, "").Succeeded);
		Assert.AreSame(run, speeds[PositionStanding.Instance]);
		Assert.Contains("slower", JsonSerializer.Serialize(f.Observe().View));
		Assert.DoesNotContain("pace", view.Available);
	}

	[TestMethod]
	public void PostureAndSwim_CannotEndFlightOrOperateAnotherBody()
	{
		var f = new ActionWorld("position", "swim", "move");
		f.Exit();
		var terrain = new Mock<ITerrain>();
		f.Room.Setup(x => x.Terrain(f.Npc.Object)).Returns(terrain.Object);
		terrain.SetupGet(x => x.TerrainLayers).Returns([RoomLayer.GroundLevel, RoomLayer.Underwater]);
		f.Room.Setup(x => x.IsSwimmingLayer(RoomLayer.GroundLevel)).Returns(true);
		f.Npc.SetupGet(x => x.ValidPositions).Returns([PositionStanding.Instance, PositionLyingDown.Instance, PositionSwimming.Instance]);
		f.Npc.Setup(x => x.CanMovePosition(PositionLyingDown.Instance, PositionModifier.None, null!, false, false)).Returns(true);
		f.Npc.Setup(x => x.CanMovePosition(PositionSwimming.Instance, PositionModifier.None, null!, false, false)).Returns(true);
		var ground = f.Observe();
		var room = OnlyChoice(ground, "position");
		var exit = OnlyChoice(ground, "move");
		Assert.Contains("swim", ground.Offered);
		CollectionAssert.AreEqual(new[] { "lie" }, ground.ArgumentChoices("position")!.ToArray());

		f.Npc.SetupGet(x => x.PositionState).Returns(PositionFlying.Instance);
		Assert.IsFalse(ground.Execute("position", room, "lie").Succeeded);
		var flying = f.Observe();
		Assert.DoesNotContain("swim", flying.Offered);
		Assert.DoesNotContain("position", flying.Offered);
		Assert.IsFalse(flying.Execute("position", room, "lie").Succeeded);
		Assert.IsFalse(flying.Execute("swim", "", "").Succeeded);

		f.Npc.SetupGet(x => x.PositionState).Returns(PositionStanding.Instance);
		f.Npc.SetupGet(x => x.RidingMount).Returns(f.Other.Object);
		Assert.IsFalse(ground.Execute("move", exit, "").Succeeded);
		Assert.IsFalse(ground.Execute("position", room, "lie").Succeeded);
		Assert.DoesNotContain("position", f.Observe().Offered);
		Assert.DoesNotContain("move", f.Observe().Offered);
		f.Npc.SetupGet(x => x.RidingMount).Returns((ICharacter?)null);
		f.Npc.SetupGet(x => x.Riders).Returns([f.Other.Object]);
		Assert.DoesNotContain("move", f.Observe().Offered);
		Assert.DoesNotContain("position", f.Observe().Offered);
		f.Npc.SetupGet(x => x.Riders).Returns([]);
		foreach (var effect in new IEffect[] { Mock.Of<IGrappling>(), Mock.Of<IBeingGrappled>(), Mock.Of<IDragParticipant>() })
		{
			f.Npc.Setup(x => x.CombinedEffectsOfType<IEffect>()).Returns([effect]);
			Assert.IsFalse(ground.Execute("move", exit, "").Succeeded);
			var held = f.Observe();
			Assert.DoesNotContain("swim", held.Offered);
			Assert.DoesNotContain("position", held.Offered);
			Assert.DoesNotContain("move", held.Offered);
		}
		f.Npc.Verify(x => x.MovePosition(It.IsAny<IPositionState>(), PositionModifier.None, null, null, null, false, false), Times.Never);
	}

	[TestMethod]
	public void VerticalMovement_RequiresANativeStepHereAndNeverUsesTheNextRoom()
	{
		var f = new ActionWorld("fly", "ascend", "descend", "climb_up", "land");
		var terrain = new Mock<ITerrain>();
		f.Room.Setup(x => x.Terrain(f.Npc.Object)).Returns(terrain.Object);
		var layer = RoomLayer.GroundLevel;
		IPositionState posture = PositionStanding.Instance;
		f.Npc.SetupGet(x => x.RoomLayer).Returns(() => layer);
		f.Npc.SetupGet(x => x.PositionState).Returns(() => posture);
		f.Npc.Setup(x => x.CanFly()).Returns((true, ""));
		f.Npc.Setup(x => x.Fly(null)).Callback(() => posture = PositionFlying.Instance);
		f.Npc.Setup(x => x.CanClimbUp()).Returns((true, ""));
		f.Npc.Setup(x => x.CanLand()).Returns((true, ""));
		var flyer = Mock.Get<IFly>(f.Npc.Object);
		flyer.Setup(x => x.CanAscend()).Throws(new AssertFailedException("Pricing flight checks a skill during observation."));
		flyer.Setup(x => x.Ascend(null)).Callback(() => layer = RoomLayer.InAir);
		flyer.Setup(x => x.CanDive()).Returns((true, ""));
		flyer.Setup(x => x.Dive(null)).Callback(() => layer = RoomLayer.GroundLevel);
		flyer.Setup(x => x.Land(null)).Callback(() => posture = PositionStanding.Instance);
		terrain.SetupGet(x => x.TerrainLayers).Returns([RoomLayer.GroundLevel]);
		var ground = f.Observe();
		Assert.DoesNotContain("climb_up", ground.Available);
		Assert.IsTrue(ground.Execute("fly", "", "").Succeeded);
		Assert.IsFalse(f.Observe().Execute("ascend", "", "").Succeeded);
		terrain.SetupGet(x => x.TerrainLayers).Returns([RoomLayer.GroundLevel, RoomLayer.InAir]);
		var start = f.Observe();
		Assert.Contains("ascend", start.Available);
		Assert.Contains("ascend", f.Observe().Available);
		flyer.Verify(x => x.CanAscend(), Times.Never);
		Assert.IsTrue(start.Execute("ascend", "", "").Succeeded);
		Assert.AreEqual(RoomLayer.InAir, layer);
		Assert.IsFalse(start.Execute("ascend", "", "").Succeeded);
		var high = f.Observe();
		Assert.Contains("descend", high.Available);
		Assert.DoesNotContain("ascend", high.Available);
		Assert.DoesNotContain("land", high.Available);
		Assert.IsTrue(high.Execute("descend", "", "").Succeeded);
		Assert.IsTrue(f.Observe().Execute("land", "", "").Succeeded);
		Assert.AreSame(PositionStanding.Instance, posture);
		flyer.Verify(x => x.Ascend(null), Times.Once);
		f.Npc.Verify(x => x.ClimbUp(null), Times.Never);
	}

	[TestMethod]
	public void ScanLayers_OneSelectedQuickScanGivesSightingsWithoutConferringReach()
	{
		var f = new ActionWorld("scan_layers", "check_health", "get");
		var terrain = new Mock<ITerrain>();
		f.Room.Setup(x => x.Terrain(f.Npc.Object)).Returns(terrain.Object);
		terrain.SetupGet(x => x.TerrainLayers).Returns([RoomLayer.GroundLevel, RoomLayer.InTrees]);
		f.Npc.SetupGet(x => x.RoomLayer).Returns(RoomLayer.InTrees);
		var parcel = f.Item("a parcel");
		var check = new Mock<ICheck>();
		var world = Mock.Get(f.Npc.Object.Gameworld);
		world.Setup(x => x.GetCheck(CheckType.QuickscanPerceptionCheck)).Returns(check.Object);
		f.Room.SetupGet(x => x.Perceivables).Returns([f.Other.Object, parcel.Object]);
		f.Npc.Setup(x => x.CurrentContextualSize(SizeContext.None)).Returns(SizeCategory.Normal);
		f.Other.Setup(x => x.CurrentContextualSize(SizeContext.Scan)).Returns(SizeCategory.Normal);
		parcel.SetupGet(x => x.Size).Returns(SizeCategory.Normal);
		f.Room.Setup(x => x.SpotDifficulty(f.Npc.Object)).Returns(Difficulty.Normal);
		var rolls = 0;
		check.Setup(x => x.CheckAgainstAllDifficulties(f.Npc.Object, Difficulty.Normal, null,
				It.IsAny<IPerceivable?>(), It.IsAny<double>(), It.IsAny<TraitUseType>(), It.IsAny<(string Parameter, object value)[]>()))
			.Returns(() =>
			{
				rolls++;
				return Enum.GetValues<Difficulty>().ToDictionary(x => x,
					_ => CheckOutcome.SimpleOutcome(CheckType.QuickscanPerceptionCheck, Outcome.Pass));
			});
		var spent = new HashSet<string>();
		NpcEmbodiedTools Observe() =>
			NpcEmbodiedTools.Observe(f.Mind, f.Npc.Object, null, new NpcAgentReferences(), spentTools: spent);
		var start = Observe();
		Assert.Contains("scan_layers", start.Available);
		var scene = JsonSerializer.Serialize(start.View);
		Assert.DoesNotContain("a parcel", scene);
		Assert.DoesNotContain("a visitor", scene);
		Assert.AreEqual(0, rolls);
		var scan = start.Execute("scan_layers", "", "");
		Assert.IsTrue(scan.Succeeded);
		Assert.Contains("a visitor", scan.Message);
		Assert.Contains("a parcel", scan.Message);
		Assert.Contains("GroundLevel", scan.Message);
		Assert.IsFalse(start.Execute("scan_layers", "", "").Succeeded);
		var next = Observe();
		Assert.DoesNotContain("scan_layers", next.Available);
		Assert.IsNull(next.CharacterHandle(f.Other.Object));
		Assert.DoesNotContain("get", next.Available);
		Assert.AreEqual("self", OnlyChoice(next, "check_health"));
		f.Npc.Verify(x => x.SeeTarget(It.IsAny<IMortalPerceiver>()), Times.Never);
		Assert.AreEqual(1, rolls);

		spent.Clear();
		f.Npc.Setup(x => x.CanSee(f.Other.Object, PerceiveIgnoreFlags.IgnoreObscured)).Returns(false);
		parcel.Setup(x => x.GetItemTypes<IItemInteractionPermissions>()).Returns(
			[Mock.Of<IItemInteractionPermissions>(x => x.Restrictions == ItemInteractionRestriction.RoomListing)]);
		var empty = Observe().Execute("scan_layers", "", "");
		Assert.IsTrue(empty.Succeeded);
		Assert.Contains("missed", empty.Message);
		Assert.DoesNotContain("a visitor", empty.Message);
		Assert.DoesNotContain("a parcel", empty.Message);
		Assert.AreEqual(2, rolls);

		spent.Clear();
		var old = Observe();
		f.Npc.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		Assert.IsFalse(old.Execute("scan_layers", "", "").Succeeded);
		Assert.DoesNotContain("a parcel", JsonSerializer.Serialize(Observe().View));
		terrain.SetupGet(x => x.TerrainLayers).Returns([RoomLayer.GroundLevel]);
		Assert.DoesNotContain("scan_layers", Observe().Available);
		Assert.AreEqual(2, rolls);
	}

	[TestMethod]
	public void Breathing_OnlyReportsOwnConditionAndDistinguishesBodiesAcrossTiers()
	{
		var f = new ActionWorld("swim");
		f.Mind.Thinking.Enabled = true;
		f.Mind.Thinking.SetRoutineTools(["swim"]);
		var actor = f.Npc.Object;
		var npc = f.Npc;
		npc.SetupGet(x => x.NeedsToBreathe).Returns(true);
		npc.SetupGet(x => x.HeldBreathPercentage).Returns(0.1);
		Dictionary<string, object?> Appraise() =>
			NpcEmbodiedTools.AppraisalView(f.Mind, actor, new NpcResourceRecollections(), false);
		Assert.IsFalse(Appraise().ContainsKey("breathing"));
		npc.SetupGet(x => x.RoomLayer).Returns(RoomLayer.Underwater);
		f.Room.Setup(x => x.IsSwimmingLayer(RoomLayer.Underwater)).Returns(true);
		f.Room.Setup(x => x.IsUnderwaterLayer(RoomLayer.Underwater)).Returns(true);
		var terrain = new Mock<ITerrain>();
		f.Room.Setup(x => x.Terrain(actor)).Returns(terrain.Object);
		terrain.SetupGet(x => x.TerrainLayers).Returns([RoomLayer.GroundLevel, RoomLayer.Underwater]);
		Assert.AreEqual("You cannot breathe here and are almost out of breath.", Appraise()["breathing"]);
		foreach (var routine in new[] { true, false })
		{
			var scene = JsonSerializer.SerializeToElement(f.Observe(routine).View);
			Assert.AreEqual(Appraise()["breathing"], scene.GetProperty("breathing").GetString());
			Assert.AreEqual("underwater", scene.GetProperty("travel").GetProperty("water").GetString());
		}

		npc.SetupGet(x => x.CanBreathe).Returns(true);
		Assert.AreEqual("Breathing normally.", Appraise()["breathing"]);
		npc.SetupGet(x => x.HeldBreathTime).Returns(TimeSpan.FromSeconds(7));
		Assert.AreEqual("Catching your breath.", Appraise()["breathing"]);
		npc.SetupGet(x => x.NeedsToBreathe).Returns(false);
		Assert.AreEqual("You do not need to breathe.", Appraise()["breathing"]);
		npc.VerifySet(x => x.HeldBreathTime = It.IsAny<TimeSpan>(), Times.Never);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void LayerChange_WaitsForThisActualEffectEvenAfterTheEstimatedTime(bool succeeded)
	{
		var f = new ActionWorld("climb_up");
		var layer = RoomLayer.GroundLevel;
		var terrain = new Mock<ITerrain>();
		terrain.SetupGet(x => x.TerrainLayers).Returns([RoomLayer.GroundLevel, RoomLayer.InTrees]);
		f.Room.Setup(x => x.Terrain(f.Npc.Object)).Returns(terrain.Object);
		f.Npc.SetupGet(x => x.RoomLayer).Returns(() => layer);
		f.Npc.Setup(x => x.CanClimbUp()).Returns((true, ""));
		var delay = new BlockLayerChange(f.Npc.Object);
		var effects = new List<IEffect>();
		f.Npc.SetupGet(x => x.Effects).Returns(effects);
		f.Npc.Setup(x => x.EffectsOfType<BlockLayerChange>(null)).Returns(() => effects.OfType<BlockLayerChange>());
		f.Npc.Setup(x => x.AffectedBy<BlockLayerChange>()).Returns(() => effects.Count > 0);
		f.Npc.Setup(x => x.ScheduledDuration(delay)).Returns(TimeSpan.Zero);
		f.Npc.Setup(x => x.ClimbUp(null)).Callback(() =>
		{
			if (succeeded) layer = RoomLayer.InTrees;
			effects.Add(delay);
		});
		var before = f.Observe();
		Assert.DoesNotContain("short rest", JsonSerializer.Serialize(before.View));
		var result = before.Execute("climb_up", "", "");
		Assert.AreEqual(succeeded, result.Succeeded);
		Assert.AreSame(delay, result.Recovery);
		Assert.IsFalse(NpcAgentRuntime.RecoveryComplete(f.Npc.Object, result.Recovery));
		Assert.IsTrue(NpcAgentRuntime.RecoveryComplete(f.Npc.Object, null));
		Assert.Contains("short rest", JsonSerializer.Serialize(f.Observe().View));
		effects.Remove(delay);
		effects.Add(new BlockLayerChange(f.Npc.Object));
		Assert.IsTrue(NpcAgentRuntime.RecoveryComplete(f.Npc.Object, result.Recovery));
		f.Npc.Verify(x => x.ClimbUp(null), Times.Once);
	}

	[TestMethod]
	public void PositionOnly_ShowsTheRiskOfRestingInWaterWithoutGrantingTravel()
	{
		var f = new ActionWorld("position");
		var terrain = new Mock<ITerrain>();
		terrain.SetupGet(x => x.TerrainLayers).Returns([RoomLayer.GroundLevel, RoomLayer.Underwater]);
		f.Room.Setup(x => x.Terrain(f.Npc.Object)).Returns(terrain.Object);
		f.Npc.SetupGet(x => x.PositionState).Returns(PositionSwimming.Instance);
		f.Room.Setup(x => x.IsSwimmingLayer(RoomLayer.GroundLevel)).Returns(true);
		var view = f.Observe();
		Assert.Contains("may sink", JsonSerializer.Serialize(view.View));
		Assert.DoesNotContain("swim", view.Available);
		Assert.DoesNotContain("descend", view.Available);
		Assert.IsFalse(view.Execute("descend", "", "").Succeeded);
		f.Room.Setup(x => x.IsSwimmingLayer(RoomLayer.GroundLevel)).Returns(false);
		Assert.IsFalse(JsonSerializer.SerializeToElement(f.Observe().View).TryGetProperty("travel", out _));
	}

	[TestMethod]
	public void Swimming_UsesTheBodyAndWillNotDiveOrAscendThroughAnExit()
	{
		var f = new ActionWorld("swim", "ascend", "descend");
		var terrain = new Mock<ITerrain>();
		f.Room.Setup(x => x.Terrain(f.Npc.Object)).Returns(terrain.Object);
		terrain.SetupGet(x => x.TerrainLayers).Returns([RoomLayer.GroundLevel, RoomLayer.Underwater]);
		f.Room.Setup(x => x.IsSwimmingLayer(RoomLayer.GroundLevel)).Returns(true);
		var layer = RoomLayer.GroundLevel;
		IPositionState posture = PositionStanding.Instance;
		f.Npc.SetupGet(x => x.RoomLayer).Returns(() => layer);
		f.Npc.SetupGet(x => x.PositionState).Returns(() => posture);
		f.Npc.Setup(x => x.CanMovePosition(PositionSwimming.Instance, PositionModifier.None, null!, false, false)).Returns(true);
		f.Npc.Setup(x => x.MovePosition(PositionSwimming.Instance, PositionModifier.None, null, null, null, false, false))
			.Callback(() => posture = PositionSwimming.Instance);
		var swimmer = Mock.Get<ISwim>(f.Npc.Object);
		swimmer.Setup(x => x.CanAscend()).Returns((true, ""));
		swimmer.Setup(x => x.CanDive()).Returns((true, ""));
		swimmer.Setup(x => x.Dive(null)).Callback(() => layer = RoomLayer.Underwater);
		swimmer.Setup(x => x.Ascend(null)).Callback(() => layer = RoomLayer.GroundLevel);
		var before = f.Observe();
		Assert.Contains("You are not swimming.", JsonSerializer.Serialize(before.View));
		Assert.IsTrue(before.Execute("swim", "", "").Succeeded);
		var surface = f.Observe();
		Assert.Contains("resting posture stops you swimming", JsonSerializer.Serialize(surface.View));
		Assert.DoesNotContain("ascend", surface.Available);
		Assert.IsTrue(surface.Execute("descend", "", "").Succeeded);
		f.Room.Setup(x => x.IsSwimmingLayer(RoomLayer.Underwater)).Returns(true);
		var below = f.Observe();
		Assert.DoesNotContain("may sink", JsonSerializer.Serialize(below.View));
		Assert.DoesNotContain("descend", below.Available);
		Assert.IsTrue(below.Execute("ascend", "", "").Succeeded);
		Assert.AreEqual(RoomLayer.GroundLevel, layer);
	}

	[TestMethod]
	public void Climb_RechecksTheBodyAndReportsAnUnsuccessfulAttempt()
	{
		var f = new ActionWorld("climb_up", "climb_down");
		var terrain = new Mock<ITerrain>();
		f.Room.Setup(x => x.Terrain(f.Npc.Object)).Returns(terrain.Object);
		terrain.SetupGet(x => x.TerrainLayers).Returns([RoomLayer.GroundLevel, RoomLayer.InTrees]);
		var layer = RoomLayer.GroundLevel;
		f.Npc.SetupGet(x => x.RoomLayer).Returns(() => layer);
		f.Npc.Setup(x => x.CanClimbUp()).Returns((true, ""));
		f.Npc.Setup(x => x.CanClimbDown()).Returns((true, ""));
		Assert.IsFalse(f.Observe().Execute("climb_up", "", "").Succeeded);
		f.Npc.Verify(x => x.ClimbUp(null), Times.Once);
		f.Npc.Setup(x => x.ClimbUp(null)).Callback(() => layer = RoomLayer.InTrees);
		f.Npc.Setup(x => x.ClimbDown(null)).Callback(() => layer = RoomLayer.GroundLevel);
		Assert.IsTrue(f.Observe().Execute("climb_up", "", "").Succeeded);
		var above = f.Observe();
		Assert.DoesNotContain("climb_up", above.Available);
		f.Npc.Setup(x => x.CanClimbDown()).Returns((false, "Cannot climb."));
		Assert.IsFalse(above.Execute("climb_down", "", "").Succeeded);
		f.Npc.Verify(x => x.ClimbDown(null), Times.Never);
		f.Npc.Setup(x => x.CanClimbDown()).Returns((true, ""));
		Assert.IsTrue(f.Observe().Execute("climb_down", "", "").Succeeded);
		Assert.DoesNotContain("climb_down", f.Observe().Available);
	}

	[TestMethod]
	public void CheckHealth_UsesActorVisibleWoundsAndNeverExaminesSomebodyElseAsSelf()
	{
		var f = new ActionWorld("check_health", "bind");
		f.Body.SetupGet(x => x.MaximumStamina).Returns(100);
		f.Body.SetupGet(x => x.CurrentStamina).Returns(45);
		var wound = new Mock<IWound>();
		wound.SetupGet(x => x.Bodypart).Returns(Mock.Of<IBodypart>(p => p.FullDescription(false, PermissionLevel.Any) == "leg"));
		wound.Setup(x => x.Describe(WoundExaminationType.Look, Outcome.MajorPass)).Returns("a bruise");
		f.Other.Setup(x => x.VisibleWounds(f.Npc.Object, WoundExaminationType.Look)).Returns([wound.Object]);
		var view = f.Observe();
		var target = view.CharacterHandle(f.Other.Object)!;
		var self = view.Execute("check_health", "self", "");
		Assert.IsTrue(self.Succeeded);
		StringAssert.Contains(self.Message, "45");
		var look = view.Execute("check_health", target, "");
		Assert.IsTrue(look.Succeeded);
		StringAssert.Contains(look.Message, "a bruise");
		StringAssert.Contains(look.Message, "no active bleeding");
		Assert.IsFalse(look.Message.Contains("45"));
		Assert.DoesNotContain("bind", view.Available);
		f.Other.Verify(x => x.VisibleWounds(f.Npc.Object, It.Is<WoundExaminationType>(t => t != WoundExaminationType.Look)), Times.Never);
		f.Other.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
		Assert.IsFalse(view.Execute("check_health", target, "").Succeeded);
		f.Fight(true);
		var combat = f.Observe();
		var glance = combat.Execute("check_health", combat.CharacterHandle(f.Other.Object)!, "");
		Assert.IsTrue(glance.Succeeded);
		Assert.IsFalse(glance.Message.Contains("bruise"));
		f.Other.Verify(x => x.VisibleWounds(f.Npc.Object, WoundExaminationType.Glance), Times.AtLeastOnce);
	}

	[TestMethod]
	public void Bind_RechecksBleedingPermissionAndHandsBeforeBeginningAnyAction()
	{
		var f = new ActionWorld("bind");
		var wound = new Mock<IWound>();
		wound.SetupGet(x => x.BleedStatus).Returns(BleedStatus.Bleeding);
		wound.Setup(x => x.CanBeTreated(TreatmentType.Trauma)).Returns(Difficulty.Normal);
		f.Other.Setup(x => x.VisibleWounds(f.Npc.Object, WoundExaminationType.Look)).Returns([wound.Object]);
		Assert.DoesNotContain("bind", f.Observe().Available);
		var hand = Mock.Of<IGrab>();
		f.Body.SetupGet(x => x.HoldLocs).Returns([hand]);
		f.Body.Setup(x => x.CanUseBodypart(hand)).Returns(CanUseBodypartResult.CanUse);
		var view = f.Observe();
		var handle = OnlyChoice(view, "bind");
		Assert.AreEqual(view.CharacterHandle(f.Other.Object), handle);
		wound.Setup(x => x.CanBeTreated(TreatmentType.Trauma)).Returns(Difficulty.Impossible);
		Assert.IsFalse(view.Execute("bind", handle, "").Succeeded);
		wound.Setup(x => x.CanBeTreated(TreatmentType.Trauma)).Returns(Difficulty.Normal);
		f.Other.SetupGet(x => x.RoomLayer).Returns(RoomLayer.InTrees);
		Assert.IsFalse(view.Execute("bind", handle, "").Succeeded);
		f.Other.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		f.Other.Setup(x => x.VisibleWounds(f.Npc.Object, WoundExaminationType.Look)).Returns([]);
		Assert.IsFalse(view.Execute("bind", handle, "").Succeeded);
		f.Npc.Verify(x => x.AddEffect(It.IsAny<Binding>(), It.IsAny<TimeSpan>()), Times.Never);
		f.Other.Verify(x => x.AddEffect(It.IsAny<Accept>(), It.IsAny<TimeSpan>()), Times.Never);
	}

	private static (ActionWorld World, Mock<IWound> Wound, Mock<IInventoryPlan> Plan) PreparedForCare()
	{
		var f = new ActionWorld("bind");
		var hand = Mock.Of<IGrab>();
		f.Body.SetupGet(x => x.HoldLocs).Returns([hand]);
		f.Body.Setup(x => x.CanUseBodypart(hand)).Returns(CanUseBodypartResult.CanUse);
		f.Other.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		var wound = new Mock<IWound>();
		wound.SetupGet(x => x.BleedStatus).Returns(BleedStatus.Bleeding);
		wound.SetupGet(x => x.Bodypart).Returns(Mock.Of<IBodypart>());
		wound.Setup(x => x.CanBeTreated(TreatmentType.Trauma)).Returns(Difficulty.Normal);
		f.Other.Setup(x => x.VisibleWounds(f.Npc.Object, It.IsAny<WoundExaminationType>())).Returns([wound.Object]);
		var world = Mock.Get(f.Npc.Object.Gameworld);
		var supplies = new Mock<IInventoryPlan>();
		supplies.Setup(x => x.PlanIsFeasible()).Returns(InventoryPlanFeasibility.Feasible);
		var template = new Mock<IInventoryPlanTemplate>();
		template.Setup(x => x.CreatePlan(f.Npc.Object)).Returns(supplies.Object);
		world.SetupGet(x => x.BindInventoryPlanTemplate).Returns(template.Object);
		world.Setup(x => x.GetStaticConfiguration("BindingEffectDurationDiceExpression")).Returns("1d1+2");
		return (f, wound, supplies);
	}

	private static void MovePatientToAnotherPlane(ActionWorld f) =>
		Mock.Get(f.Other.Object.Body).SetupGet(x => x.BasePlanarPresence)
			.Returns(PlanarPresenceDefinition.DefaultMaterial(2));

	[TestMethod]
	public void Bind_VisiblePatientAcrossPlanesCanBeSeenButCannotBeTreated()
	{
		var (f, _, _) = PreparedForCare();
		f.Tools.Add("check_health");
		var view = f.Observe();
		var handle = OnlyChoice(view, "bind");
		MovePatientToAnotherPlane(f);
		Assert.IsFalse(view.Execute("bind", handle, "").Succeeded);
		var now = f.Observe();
		Assert.DoesNotContain("bind", now.Available);
		Assert.Contains(now.CharacterHandle(f.Other.Object)!, now.TargetChoices("check_health")!);
		f.Other.Verify(x => x.AddEffect(It.IsAny<Accept>(), It.IsAny<TimeSpan>()), Times.Never);
		f.Npc.Verify(x => x.AddEffect(It.IsAny<Binding>(), It.IsAny<TimeSpan>()), Times.Never);
	}

	[TestMethod]
	[DataRow("accept")]
	[DataRow("decline")]
	[DataRow("move")]
	[DataRow("revoke")]
	[DataRow("plane")]
	public void BindingOffers_AcceptanceIsScopedToTheSamePatientAndCircumstances(string response)
	{
		var (f, _, plan) = PreparedForCare();
		var intent = new NpcEmbodiedIntentEffect(f.Npc.Object, f.Mind.Id);
		f.Npc.Setup(x => x.EffectsOfType<NpcEmbodiedIntentEffect>(null)).Returns([intent]);
		Accept? offer = null;
		f.Other.Setup(x => x.AddEffect(It.IsAny<Accept>(), TimeSpan.FromSeconds(30)))
			.Callback<IEffect, TimeSpan>((effect, _) => offer = (Accept)effect);
		var view = f.Observe();
		Assert.IsTrue(view.Execute("bind", OnlyChoice(view, "bind"), "").Succeeded);
		Assert.IsNotNull(offer);
		plan.Verify(x => x.ExecuteWholePlan(), Times.Never);
		if (response == "move") f.Other.SetupGet(x => x.RoomLayer).Returns(RoomLayer.InTrees);
		if (response == "revoke") f.Tools.Remove("bind");
		if (response == "plane") MovePatientToAnotherPlane(f);
		if (response == "decline") offer.Proposal.Reject("");
		else offer.Proposal.Accept("");
		if (response == "accept") StringAssert.Contains(intent.LastOutcome, "accepted care");
		if (response == "decline") StringAssert.Contains(intent.LastOutcome, "declined");
		if (response is "move" or "revoke" or "plane") Assert.AreEqual("No action recorded.", intent.LastOutcome);
		var times = response == "accept" ? Times.Once() : Times.Never();
		plan.Verify(x => x.ExecuteWholePlan(), times);
		f.Npc.Verify(x => x.AddEffect(It.IsAny<Binding>(), It.IsAny<TimeSpan>()), times);
	}

	[TestMethod]
	[DataRow("revoke")]
	[DataRow("plane")]
	public void TimedBinding_LosingAccessDuringSupplyCollectionPreventsTreatmentAndReschedule(string change)
	{
		var (f, wound, plan) = PreparedForCare();
		f.Other.Setup(x => x.WillingToPermitMedicalIntervention(f.Npc.Object)).Returns(true);
		Binding? action = null;
		f.Npc.Setup(x => x.AddEffect(It.IsAny<Binding>(), It.IsAny<TimeSpan>()))
			.Callback<IEffect, TimeSpan>((effect, _) => action = (Binding)effect);
		var view = f.Observe();
		Assert.IsTrue(view.Execute("bind", OnlyChoice(view, "bind"), "").Succeeded);
		Assert.IsNotNull(action);
		plan.Verify(x => x.ExecuteWholePlan(), Times.Once);
		plan.Setup(x => x.ExecuteWholePlan()).Callback(() =>
		{
			if (change == "plane") MovePatientToAnotherPlane(f);
			else f.Tools.Remove("bind");
		}).Returns([]);
		action.ExpireEffect();
		plan.Verify(x => x.ExecuteWholePlan(), Times.Exactly(2));
		f.Npc.Verify(x => x.RemoveEffect(action, true), Times.Once);
		wound.Verify(x => x.Treat(It.IsAny<IPerceiver>(), It.IsAny<TreatmentType>(), It.IsAny<ITreatment>(),
			It.IsAny<Outcome>(), It.IsAny<bool>()), Times.Never);
	}

	[TestMethod]
	public void TimedBinding_StopsIfOnlyUntreatableWoundsRemain()
	{
		var (f, wound, plan) = PreparedForCare();
		var binding = new Binding(f.Npc.Object, f.Other.Object);
		Assert.IsNotNull(binding.TargetEffect.Bodypart);
		wound.Setup(x => x.CanBeTreated(TreatmentType.Trauma)).Returns(Difficulty.Impossible);
		binding.ExpireEffect();
		f.Npc.Verify(x => x.RemoveEffect(binding, true), Times.Once);
		plan.Verify(x => x.ExecuteWholePlan(), Times.Once);
		wound.Verify(x => x.Treat(It.IsAny<IPerceiver>(), It.IsAny<TreatmentType>(), It.IsAny<ITreatment>(),
			It.IsAny<Outcome>(), It.IsAny<bool>()), Times.Never);
	}

	private static System.Collections.ICollection PendingTurns(ICharacter npc) =>
		(System.Collections.ICollection)typeof(NpcAgentRuntime)
			.GetField("_queue", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
			.GetValue(NpcAgentRuntime.For(npc.Gameworld))!;

	[TestMethod]
	public void DisengagementReview_CannotReviveBetweenTicksAfterMeleeResumes()
	{
		var f = new ActionWorld("withdraw");
		var fight = f.Fight(false).Object;
		SetField(f.Mind, "<EmbodiedWakeOnDisengage>k__BackingField", true);
		var live = new Mock<PerceiverItem>();
		var npc = live.As<INPC>();
		npc.SetupGet(x => x.AIs).Returns([f.Mind]);
		npc.SetupGet(x => x.Gameworld).Returns(f.Npc.Object.Gameworld);
		npc.SetupGet(x => x.Location).Returns(f.Room.Object);
		npc.SetupGet(x => x.State).Returns(CharacterState.Awake);
		npc.SetupGet(x => x.PermissionLevel).Returns(PermissionLevel.NPC);
		npc.SetupGet(x => x.Combat).Returns(fight);
		npc.SetupProperty(x => x.MeleeRange, false);
		var actor = npc.Object;
		var queue = PendingTurns(actor);
		Assert.IsTrue(NpcAgentRuntime.ReviewDisengagement(f.Mind, actor, fight));
		Assert.AreEqual(1, queue.Count);
		// The proxy has no Character.MeleeRange setter. Use the real combat setter
		// to advance the same native version while restoring the exact same fight.
		actor.MeleeRange = true;
		live.Object.Combat = fight;
		actor.MeleeRange = false;
		Assert.IsFalse(actor.MeleeRange);
		Assert.AreSame(fight, actor.Combat);
		NpcAgentRuntime.Process(actor.Gameworld);
		Assert.AreEqual(0, queue.Count);
		Assert.IsFalse(NpcAgentRuntime.ReviewDisengagement(f.Mind, actor, fight));
	}

	[TestMethod]
	public void DisengagementReview_IsScopedToOneCurrentBreakPerActorAndEncounter()
	{
		var f = new ActionWorld("withdraw", "move");
		var fight = f.Fight(false);
		var npc = f.Npc.Object;
		var scene = JsonSerializer.SerializeToElement(f.Observe().View).GetProperty("combat");
		Assert.AreEqual(JsonValueKind.Null, scene.GetProperty("warning_boundary").ValueKind);
		Assert.AreEqual(JsonValueKind.Null, scene.GetProperty("visitors").ValueKind);
		bool RequestReview() => NpcAgentRuntime.ReviewDisengagement(f.Mind, npc, fight.Object);
		Assert.IsFalse(RequestReview());
		SetField(f.Mind, "<EmbodiedWakeOnDisengage>k__BackingField", true);
		Assert.IsFalse(NpcAgentRuntime.ReviewDisengagement(f.Mind, npc, Mock.Of<ICombat>()));
		f.Npc.SetupGet(x => x.MeleeRange).Returns(true);
		Assert.IsFalse(RequestReview());
		f.Npc.SetupGet(x => x.MeleeRange).Returns(false);
		f.Tools.Remove("withdraw");
		Assert.IsFalse(RequestReview());
		f.Tools.Add("withdraw");
		f.Mind.Thinking.SetRoute("combat", "off");
		Assert.IsFalse(RequestReview());
		f.Mind.Thinking.SetRoute("combat", "reasoning");
		Assert.IsTrue(RequestReview());
		Assert.IsFalse(RequestReview());
		var queue = PendingTurns(npc);
		Assert.AreEqual(1, queue.Count);
		f.Npc.SetupGet(x => x.MeleeRange).Returns(true);
		NpcAgentRuntime.Process(npc.Gameworld);
		Assert.AreEqual(0, queue.Count, "The chance has passed. A stale wake must not reach the provider.");
		NpcAgentRuntime.Invalidate(npc);
		f.Npc.SetupGet(x => x.MeleeRange).Returns(false);
		Assert.IsFalse(RequestReview(), "Ordinary invalidation cannot renew the allowance for this fight.");
		fight = f.Fight(false);
		Assert.IsTrue(RequestReview());
	}

	[TestMethod]
	[DataRow("leave")]
	[DataRow("back_off")]
	[DataRow("review")]
	[DataRow("escape")]
	[DataRow("blocked")]
	public void Withdrawal_ResolvesTheNativeMoveWithoutTogglingAutoFlight(string mode)
	{
		var f = new ActionWorld("withdraw", "move");
		var melee = mode is "back_off" or "review";
		if (mode == "review") SetField(f.Mind, "<EmbodiedWakeOnDisengage>k__BackingField", true);
		var fight = f.Fight(melee);
		f.Npc.SetupProperty(x => x.MeleeRange, melee);
		fight.Setup(x => x.CanFreelyLeaveCombat(f.Npc.Object)).Returns(mode == "leave");
		var exit = f.Exit();
		var intent = new NpcEmbodiedIntentEffect(f.Npc.Object, f.Mind.Id);
		f.Npc.Setup(x => x.EffectsOfType<NpcEmbodiedIntentEffect>(null)).Returns([intent]);
		fight.Setup(x => x.LeaveCombat(f.Npc.Object)).Callback(() =>
		{
			f.Npc.SetupGet(x => x.Combat).Returns((ICombat)null!);
			f.Mind.HandleEvent(MudSharp.Events.EventType.LeaveCombat, f.Npc.Object, fight.Object);
		});
		f.Npc.Setup(x => x.Move(exit.Object, It.IsAny<IEmote>(), false)).Returns(() =>
		{
			if (mode == "blocked") return false;
			var active = Mock.Of<IMovement>(x => x.Exit == exit.Object);
			f.Npc.SetupGet(x => x.Movement).Returns(active);
			f.Npc.Raise(x => x.OnStartMove += null, f.Npc.Object, new MoveEventArgs(f.Npc.Object, active));
			return true;
		});
		ISelectedCombatAction? selected = null;
		f.Npc.Setup(x => x.TakeOrQueueCombatAction(It.IsAny<ISelectedCombatAction>()))
			.Returns<ISelectedCombatAction>(action => { selected = action; return true; });
		var view = f.Observe();
		var handle = OnlyChoice(view, "withdraw");
		Assert.AreEqual(melee || mode == "leave", handle == "here");
		var queued = view.Execute("withdraw", handle, "");
		Assert.AreEqual(mode == "review", queued.EndsTurn);
		Assert.IsTrue(queued.Succeeded);
		Assert.IsTrue(queued.IsPending);
		intent.DeferredOutcome(queued.Message);
		Assert.IsNotNull(selected);
		var effect = (SelectedCombatAction)selected;
		f.Npc.Setup(x => x.RemoveEffect(effect, true)).Callback(effect.RemovalEffect);
		var move = effect.Consume(f.Npc.Object);
		Assert.AreEqual(queued.Message, intent.LastOutcome, "Taking a move must not prematurely cancel it.");
		Assert.IsInstanceOfType<FleeMove>(move);
		Assert.IsNull(selected.GetMove(f.Npc.Object), "One selection must not produce two moves.");
		var resolution = move.ResolveMove(null!);
		if (mode != "blocked") Assert.IsTrue(resolution.MoveWasSuccessful);
		if (mode == "review")
			Assert.IsFalse(NpcAgentRuntime.ReviewDisengagement(f.Mind, f.Npc.Object, fight.Object),
				"The actual selected action must already have requested this review.");
		Assert.AreEqual(mode switch
		{
			"back_off" or "review" => "You broke out of melee. The fight continues.",
			"leave" => "You are out of that fight.",
			"escape" => NpcEmbodiedIntentEffect.MovementStarted,
			_ => "You did not get away."
		}, intent.LastOutcome);
		Assert.AreSame(CombatMoveResult.Irrelevant, move.ResolveMove(null!));
		fight.Verify(x => x.LeaveCombat(f.Npc.Object), mode == "leave" ? Times.Once() : Times.Never());
		Assert.IsFalse(f.Npc.Object.MeleeRange);
		f.Npc.Verify(x => x.Move(exit.Object, It.IsAny<IEmote>(), false), mode is "escape" or "blocked" ? Times.Once() : Times.Never());
		f.Npc.VerifySet(x => x.CombatStrategyMode = CombatStrategyMode.Flee, Times.Never);
	}

	[TestMethod]
	public void NativeLeaveReceipt_CannotAuthoriseAnotherActionOrSurviveASecondRevocation()
	{
		var f = new ActionWorld("withdraw", "move");
		var actor = f.Npc.Object;
		var permit = new NpcActionPermit(actor, f.Mind, false);
		Assert.IsTrue(permit.Current);
		NpcAgentRuntime.Invalidate(actor, combatChange: true, leftCombat: true);
		Assert.IsFalse(permit.Current);
		Assert.IsTrue(permit.JustLeftCombat);
		Assert.IsFalse(permit.Allows("move"));
		NpcAgentRuntime.Invalidate(actor);
		Assert.IsFalse(permit.JustLeftCombat);
	}

	[TestMethod]
	public void Withdrawal_CanLoseItsGrantDuringNativeChecksBeforeRangeChanges()
	{
		var f = new ActionWorld("withdraw");
		f.Fight(true);
		f.Npc.SetupProperty(x => x.MeleeRange, true);
		ISelectedCombatAction? selected = null;
		f.Npc.Setup(x => x.TakeOrQueueCombatAction(It.IsAny<ISelectedCombatAction>()))
			.Returns<ISelectedCombatAction>(action => { selected = action; return true; });
		Assert.IsTrue(f.Observe().Execute("withdraw", "here", "").IsPending);
		Assert.IsNotNull(selected);
		var move = selected.GetMove(f.Npc.Object);
		Assert.IsNotNull(move);
		// The native move reports success only after the change. Revoke while it
		// evaluates the actor's posture, between initial admission and commitment.
		f.Npc.SetupGet(x => x.PositionState).Returns(() =>
		{
			f.Tools.Remove("withdraw");
			return PositionStanding.Instance;
		});
		move.ResolveMove(null!);
		Assert.IsFalse(f.Tools.Contains("withdraw"));
		Assert.IsTrue(f.Npc.Object.MeleeRange);
		f.Npc.VerifySet(x => x.MeleeRange = false, Times.Never);
	}

	[TestMethod]
	public void Withdrawal_CancelledBeforeItsCombatTurnReportsTheDiscardAndCannotExecute()
	{
		var f = new ActionWorld("withdraw");
		var fight = f.Fight(true);
		var intent = new NpcEmbodiedIntentEffect(f.Npc.Object, f.Mind.Id);
		f.Npc.Setup(x => x.EffectsOfType<NpcEmbodiedIntentEffect>(null)).Returns([intent]);
		ISelectedCombatAction? selected = null;
		f.Npc.Setup(x => x.TakeOrQueueCombatAction(It.IsAny<ISelectedCombatAction>()))
			.Returns<ISelectedCombatAction>(action => { selected = action; return true; });
		var result = f.Observe().Execute("withdraw", "here", "");
		Assert.IsTrue(result.IsPending);
		intent.DeferredOutcome(result.Message);
		Assert.IsNotNull(selected);
		var effect = (SelectedCombatAction)selected;
		f.Npc.Setup(x => x.RemoveEffect(effect, true)).Callback(effect.RemovalEffect);
		f.Npc.SetupGet(x => x.Combat).Returns((ICombat)null!);
		fight.Raise(x => x.CombatEnds += null, EventArgs.Empty);
		f.Npc.Verify(x => x.RemoveEffect(effect, true), Times.Once);
		StringAssert.Contains(intent.LastOutcome, "ended before");
		f.Npc.SetupGet(x => x.Combat).Returns(fight.Object);
		Assert.IsNull(selected.GetMove(f.Npc.Object));
		fight.Verify(x => x.LeaveCombat(It.IsAny<IPerceiver>()), Times.Never);
	}

	[TestMethod]
	public void Withdraw_IsOneSelectedActionAndCannotSurviveRevocationOrAChangedFight()
	{
		var f = new ActionWorld("withdraw");
		var fight = f.Fight(true);
		ISelectedCombatAction? selected = null;
		f.Npc.Setup(x => x.TakeOrQueueCombatAction(It.IsAny<ISelectedCombatAction>()))
			.Returns<ISelectedCombatAction>(action => { selected = action; return true; });
		var view = f.Observe();
		Assert.AreEqual("here", OnlyChoice(view, "withdraw"));
		Assert.IsTrue(view.Execute("withdraw", "here", "").Succeeded);
		Assert.IsNotNull(selected);
		Assert.AreEqual(CombatStrategyMode.FullDefense, f.Npc.Object.CombatStrategyMode);
		f.Npc.Setup(x => x.AffectedBy<ISelectedCombatAction>()).Returns(true);
		Assert.IsFalse(view.Execute("withdraw", "here", "").Succeeded);
		f.Npc.Verify(x => x.TakeOrQueueCombatAction(It.IsAny<ISelectedCombatAction>()), Times.Once);
		var action = selected.GetMove(f.Npc.Object) as FleeMove;
		Assert.IsNotNull(action);
		Assert.AreEqual(0, action.AllowedRooms!.Count);
		f.Tools.Remove("withdraw");
		Assert.IsNull(selected.GetMove(f.Npc.Object));
		Assert.IsFalse(action.MayWithdraw!());
		Assert.AreSame(CombatMoveResult.Irrelevant, action.ResolveMove(null!));
		f.Tools.Add("withdraw");
		f.Npc.SetupGet(x => x.Combat).Returns(Mock.Of<ICombat>());
		Assert.IsNull(selected.GetMove(f.Npc.Object));
		f.Npc.SetupGet(x => x.Combat).Returns(fight.Object);
		f.Npc.SetupGet(x => x.MeleeRange).Returns(false);
		Assert.IsNull(selected.GetMove(f.Npc.Object));
		fight.Verify(x => x.LeaveCombat(It.IsAny<IPerceiver>()), Times.Never);
	}

	[TestMethod]
	public void WithdrawalAtRange_RequiresMovementAndRejectsEquivalentOrHiddenExits()
	{
		var f = new ActionWorld("withdraw");
		var exit = f.Exit();
		var fight = f.Fight(false);
		Assert.DoesNotContain("withdraw", f.Observe().Available);
		f.Tools.Add("move");
		f.Mind.Thinking.SetRoutineTools(["withdraw"]);
		Assert.DoesNotContain("withdraw", f.Observe(true).Available);
		ISelectedCombatAction? selected = null;
		f.Npc.Setup(x => x.TakeOrQueueCombatAction(It.IsAny<ISelectedCombatAction>()))
			.Returns<ISelectedCombatAction>(action => { selected = action; return true; });
		var view = f.Observe();
		var handle = OnlyChoice(view, "withdraw");
		Assert.AreNotEqual("here", handle);
		Assert.IsFalse(view.Execute("withdraw", "here", "").Succeeded);
		Assert.IsTrue(view.Execute("withdraw", handle, "").Succeeded);
		Assert.IsNotNull(selected);
		var move = selected.GetMove(f.Npc.Object) as FleeMove;
		Assert.IsNotNull(move);
		Assert.AreSame(exit.Object, move.RequiredExit);
		Assert.IsTrue(move.AllowedRooms!.SetEquals([18L]));
		f.Npc.Setup(x => x.CanSee(f.Room.Object, exit.Object, PerceiveIgnoreFlags.None)).Returns(false);
		Assert.IsNull(selected.GetMove(f.Npc.Object));
		f.Npc.Setup(x => x.CanSee(f.Room.Object, exit.Object, PerceiveIgnoreFlags.None)).Returns(true);
		f.Tools.Remove("move");
		Assert.IsFalse(move.MayWithdraw!());
		f.Tools.Add("move");
		f.Npc.Setup(x => x.CanCross(exit.Object)).Returns((false, null!));
		Assert.IsFalse(move.MayWithdraw!());
		f.Npc.Setup(x => x.CanCross(exit.Object)).Returns((true, null!));
		Assert.IsTrue(move.MayWithdraw!());
		var alternate = f.Exit();
		Assert.AreEqual(alternate.Object.Destination.Id, exit.Object.Destination.Id);
		Assert.IsFalse(move.MayWithdraw!(), "An equivalent exit is not the observed exit.");
		Assert.IsNull(selected.GetMove(f.Npc.Object));
		fight.Setup(x => x.CanFreelyLeaveCombat(f.Npc.Object)).Returns(true);
		Assert.AreEqual("here", OnlyChoice(f.Observe(), "withdraw"));
		fight.SetupGet(x => x.Friendly).Returns(true);
		Assert.DoesNotContain("withdraw", f.Observe().Available);
	}
}
