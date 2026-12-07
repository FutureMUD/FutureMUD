#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Arenas;
using MudSharp.Body;
using MudSharp.Body.Needs;
using MudSharp.Celestial;
using MudSharp.Character;
using MudSharp.Character.Heritage;
using MudSharp.Commands.Helpers;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Events;
using MudSharp.Form.Material;
using MudSharp.Form.Shape;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Health;
using MudSharp.Models;
using MudSharp.Movement;
using MudSharp.NPC;
using MudSharp.NPC.AI;
using MudSharp.NPC.AI.Groups;
using MudSharp.NPC.AI.Groups.GroupTypes;
using MudSharp.PerceptionEngine;
using MudSharp.RPG.Checks;
using MudSharp.Work.Crafts;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;

namespace MudSharp_Unit_Tests;

[TestClass]
public class NpcAiRegressionTests
{
	[TestMethod]
	public void WildAnimalHerdAI_ExistingDefinition_StaysEditableWithCreationBlocked()
	{
		ArtificialIntelligenceBase.SetupAI();
		var (actor, messages) = BuilderActor();
		All<IArtificialIntelligence> ais = new();
		Mock<IFuturemud> world = new();
		var saveManager = Mock.Of<ISaveManager>();
		world.SetupGet(x => x.AIs).Returns(ais);
		world.SetupGet(x => x.SaveManager).Returns(saveManager);
		actor.SetupGet(x => x.Gameworld).Returns(world.Object);
		var model = new ArtificialIntelligence
		{
			Id = 42,
			Name = "Existing Herd",
			Type = "WildAnimalHerd",
			Definition = """
				<Definition>
					<Reactions />
					<RandomEmotes />
					<AttackWhenAttackedEmotes />
					<MinimumRoleCounts />
					<ActiveTimes />
					<RandomEchoChancePerMinute>0</RandomEchoChancePerMinute>
					<SentryScanChancePerMinute>0</SentryScanChancePerMinute>
					<FleersWillEngageInCombatIfCornered>false</FleersWillEngageInCombatIfCornered>
					<ThreatAwarenessDistance>5</ThreatAwarenessDistance>
					<MinimumDistanceForOutsiders>2</MinimumDistanceForOutsiders>
					<MaximumDistanceForOutsiders>4</MaximumDistanceForOutsiders>
					<MaximumHerdDispersement>10</MaximumHerdDispersement>
				</Definition>
				"""
		};

		var loaded = (WildAnimalHerdAI)ArtificialIntelligenceBase.LoadIntelligence(model, world.Object);
		ais.Add(loaded);
		Assert.AreEqual(model.Id, loaded.Id);
		Assert.IsTrue(loaded.IsReadyToBeUsed);
		Assert.IsTrue(loaded.BuildingCommand(actor.Object, new StringStack("opendoors")));
		Assert.IsTrue(loaded.OpenDoors);
		Mock.Get(saveManager).Verify(x => x.Add(loaded), Times.Once);

		var (found, help) = ArtificialIntelligenceBase.GetTypeHelp("wildanimalherd");
		Assert.IsTrue(found);
		StringAssert.Contains(help, "WildAnimalHerd is deprecated.");
		StringAssert.Contains(help, "Wildlife group policy");
		Assert.IsFalse(ArtificialIntelligenceBase.AITypes.Contains("wildanimalherd", StringComparer.OrdinalIgnoreCase));
		Assert.IsTrue(ArtificialIntelligenceBase.AITypes.Contains("animal"));

		messages.Clear();
		EditableItemHelper.AIHelper.EditableNewAction(actor.Object, new StringStack("WildAnimalHerd NewHerd"));
		Assert.AreEqual(help, messages.Single());
		messages.Clear();
		EditableItemHelper.AIHelper.EditableCloneAction(actor.Object, new StringStack("42 HerdCopy"));
		Assert.AreEqual(help, messages.Single());
		Assert.AreEqual(help, Assert.ThrowsExactly<InvalidOperationException>(() => loaded.Clone("HerdCopy")).Message);
		world.Verify(x => x.Add(It.IsAny<IArtificialIntelligence>()), Times.Never);
	}

    private static T CreatePrivateParameterless<T>() where T : class
    {
        ConstructorInfo? ctor = typeof(T).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
        Assert.IsNotNull(ctor, $"Could not find a private parameterless constructor for {typeof(T).Name}.");
        return (T)ctor.Invoke(null);
    }

    private static Mock<IFutureProg> MockProg(long id)
    {
        Mock<IFutureProg> prog = new();
        prog.SetupGet(x => x.Id).Returns(id);
        prog.SetupGet(x => x.Name).Returns($"Prog {id}");
        return prog;
    }

	private static (Mock<ICharacter> Actor, List<string> Messages) BuilderActor()
	{
		List<string> messages = [];
		Mock<IOutputHandler> output = new();
		output.Setup(x => x.Send(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()))
			.Callback<string, bool, bool>((text, _, _) => messages.Add(text))
			.Returns(true);
		Mock<ICharacter> actor = new();
		actor.SetupGet(x => x.OutputHandler).Returns(output.Object);
		return (actor, messages);
	}

	private static void AssertEnumValuesListed<TEnum>(string message)
		where TEnum : struct, Enum
	{
		StringAssert.Contains(message, "Valid values are");
		foreach (TEnum value in Enum.GetValues<TEnum>())
		{
			StringAssert.Contains(message, value.DescribeEnum());
		}
	}

    private static AnimalAI LoadAnimalAIFromDefinition(string definition,
        Action<Mock<IFutureProg>>? configurePrimaryProg = null)
    {
        Mock<IFutureProg> alwaysTrue = MockProg(1);
        Mock<IFutureProg> alwaysFalse = MockProg(2);
        Mock<IFutureProg> alwaysOne = MockProg(3);
		configurePrimaryProg?.Invoke(alwaysTrue);

        Mock<IUneditableAll<IFutureProg>> futureProgs = new();
        futureProgs.Setup(x => x.Get(It.IsAny<long>()))
                   .Returns((long id) => id switch
                   {
                       1 => alwaysTrue.Object,
                       2 => alwaysFalse.Object,
                       3 => alwaysOne.Object,
                       _ => null
                   });

        Mock<IUneditableRevisableAll<ICraft>> crafts = new();
        crafts.Setup(x => x.Get(It.IsAny<long>())).Returns((ICraft)null!);

        Mock<IFuturemud> gameworld = new();
        gameworld.SetupGet(x => x.AlwaysTrueProg).Returns(alwaysTrue.Object);
        gameworld.SetupGet(x => x.AlwaysFalseProg).Returns(alwaysFalse.Object);
        gameworld.SetupGet(x => x.AlwaysOneProg).Returns(alwaysOne.Object);
        gameworld.SetupGet(x => x.FutureProgs).Returns(futureProgs.Object);
        gameworld.SetupGet(x => x.Crafts).Returns(crafts.Object);

        ArtificialIntelligence model = new()
        {
            Id = 1,
            Name = "test animal",
            Type = "Animal",
            Definition = definition
        };
        ConstructorInfo? ctor = typeof(AnimalAI).GetConstructor(
            BindingFlags.Instance | BindingFlags.NonPublic,
            null,
            new[] { typeof(ArtificialIntelligence), typeof(IFuturemud) },
            null);
        Assert.IsNotNull(ctor, "Could not find the AnimalAI database-load constructor.");
        return (AnimalAI)ctor.Invoke(new object[] { model, gameworld.Object });
    }

	[TestMethod]
	public void AnimalAI_RefugeExitProducer_AssignsItsOwnerBeforeFirstPathAction()
	{
		var animal = LoadAnimalAIFromDefinition("""
			<Definition><OpenDoors>true</OpenDoors><CloseDoorsBehind>true</CloseDoorsBehind>
			<Refuge type="Home" /></Definition>
			""", prog => prog.Setup(x => x.ExecuteBool(false, It.IsAny<object[]>())).Returns(true));
		var character = new Mock<ICharacter>();
		var origin = new Mock<IRoom>();
		var destination = new Mock<IRoom>();
		destination.SetupGet(x => x.Id).Returns(2);
		destination.SetupGet(x => x.Location).Returns(destination.Object);
		var rooms = new All<IRoom>();
		rooms.Add(destination.Object);
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.Rooms).Returns(rooms);
		character.SetupGet(x => x.Gameworld).Returns(world.Object);
		character.SetupGet(x => x.Location).Returns(origin.Object);
		var exit = new Mock<IRoomExit>();
		exit.SetupGet(x => x.Origin).Returns(origin.Object);
		exit.SetupGet(x => x.Destination).Returns(destination.Object);
		origin.Setup(x => x.ExitsFor(null, true)).Returns([exit.Object]);
		character.Setup(x => x.CanCross(exit.Object)).Returns((true, null!));
		character.Setup(x => x.CanMove(exit.Object, It.IsAny<CanMoveFlags>())).Returns(CanMoveResponse.True);
		character.Setup(x => x.CanMoveForPathPlanning(exit.Object, It.IsAny<CanMoveFlags>())).Returns(CanMoveResponse.True);
		var home = new NpcHomeBaseEffect(character.Object);
		home.SetHomeRoom(destination.Object);
		character.Setup(x => x.CombinedEffectsOfType<NpcHomeBaseEffect>()).Returns([home]);
		FollowingPath? created = null;
		character.Setup(x => x.AddEffect(It.IsAny<IEffect>())).Callback<IEffect>(effect =>
		{
			created = (FollowingPath)effect;
			// Stop at the first consumer; this test covers producer ownership, not locomotion.
			character.SetupGet(x => x.State).Returns(CharacterState.Dead);
		});
		var producer = typeof(AnimalAI).GetMethod("TryMoveToRefuge", BindingFlags.Instance | BindingFlags.NonPublic)!;
		Assert.IsTrue(producer.Invoke(animal, [character.Object]) is true);
		Assert.IsNotNull(created);
		Assert.AreSame(animal, created.PathingOwner);
		Assert.AreSame(exit.Object, created.Exits.Peek());
		Assert.IsTrue(created.OpenDoors);
		Assert.IsTrue(created.CloseDoorsBehind);
		character.Verify(x => x.RemoveEffect(created, It.IsAny<bool>()), Times.Once);
	}

	[TestMethod]
	public void AnimalAI_RefugeLayerProducer_AssignsOwnerAndStartsFlight()
	{
		var animal = LoadAnimalAIFromDefinition("""
			<Definition><OpenDoors>true</OpenDoors><Movement type="Fly" />
			<Refuge type="Sky"><Layer>InAir</Layer></Refuge></Definition>
			""");
		var character = new Mock<ICharacter>();
		var terrain = new Mock<ITerrain>();
		terrain.SetupGet(x => x.GravityModel).Returns(GravityModel.Normal);
		var room = new Mock<IRoom>();
		room.Setup(x => x.Terrain(character.Object)).Returns(terrain.Object);
		character.SetupGet(x => x.Location).Returns(room.Object);
		character.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		character.Setup(x => x.CanFly()).Returns((true, string.Empty));
		FollowingMultiLayerPath? created = null;
		character.Setup(x => x.AddEffect(It.IsAny<IEffect>())).Callback<IEffect>(effect =>
			created = (FollowingMultiLayerPath)effect);
		var producer = typeof(AnimalAI).GetMethod("TryMoveToRefugeLayer", BindingFlags.Instance | BindingFlags.NonPublic)!;
		Assert.IsTrue(producer.Invoke(animal, [character.Object]) is true);
		Assert.IsNotNull(created);
		Assert.AreSame(animal, created.PathingOwner);
		Assert.AreEqual(RoomLayer.InAir, created.TargetFinalLayer);
		Assert.IsTrue(created.OpenDoors);
		character.Verify(x => x.Fly(null), Times.Once);
	}

    [TestMethod]
    public void ArenaParticipantAI_GetOpponents_ReturnsOnlyOpposingSideParticipants()
    {
        Mock<ICharacter> actor = new();
        actor.SetupGet(x => x.Id).Returns(1L);
        Mock<ICharacter> ally = new();
        ally.SetupGet(x => x.Id).Returns(2L);
        Mock<ICharacter> enemy = new();
        enemy.SetupGet(x => x.Id).Returns(3L);

        Mock<IArenaEvent> eventMock = new();
        eventMock.SetupGet(x => x.Participants).Returns(new[]
        {
            MockParticipant(actor.Object, 0),
            MockParticipant(ally.Object, 0),
            MockParticipant(enemy.Object, 1)
        });

        List<IArenaParticipant> opponents = ArenaParticipantAI.GetOpponents(eventMock.Object, actor.Object).ToList();

        Assert.AreEqual(1, opponents.Count);
        Assert.AreSame(enemy.Object, opponents[0].Character);
    }

    [TestMethod]
    public void ArborealWandererAI_RoomSupportsTreeLayers_DetectsTreeCapableTerrain()
    {
        Mock<ICharacter> character = new();
        Mock<ITerrain> treeTerrain = new();
        treeTerrain.SetupGet(x => x.TerrainLayers).Returns(new[] { RoomLayer.GroundLevel, RoomLayer.InTrees });
        Mock<ITerrain> groundTerrain = new();
        groundTerrain.SetupGet(x => x.TerrainLayers).Returns(new[] { RoomLayer.GroundLevel });

        Mock<IRoom> treeRoom = new();
        treeRoom.Setup(x => x.Terrain(character.Object)).Returns(treeTerrain.Object);
        Mock<IRoom> groundRoom = new();
        groundRoom.Setup(x => x.Terrain(character.Object)).Returns(groundTerrain.Object);

        Assert.IsTrue(ArborealWandererAI.RoomSupportsTreeLayers(character.Object, treeRoom.Object));
        Assert.IsFalse(ArborealWandererAI.RoomSupportsTreeLayers(character.Object, groundRoom.Object));
    }

    [TestMethod]
    public void LairScavengerAI_GetScavengedItems_ReturnsOnlyProgApprovedHeldItems()
    {
        Mock<IGameItem> item1 = new();
        Mock<IGameItem> item2 = new();
        Mock<IBody> body = new();
        body.SetupGet(x => x.HeldOrWieldedItems).Returns(new[] { item1.Object, item2.Object });
        Mock<ICharacter> character = new();
        character.SetupGet(x => x.Body).Returns(body.Object);

        Mock<IFutureProg> prog = new();
        prog.Setup(x => x.ExecuteBool(false,
                It.Is<object[]>(vars => vars.Length == 2 &&
                                        ReferenceEquals(vars[0], character.Object) &&
                                        ReferenceEquals(vars[1], item1.Object))))
            .Returns(true);
        prog.Setup(x => x.ExecuteBool(false,
                It.Is<object[]>(vars => vars.Length == 2 &&
                                        ReferenceEquals(vars[0], character.Object) &&
                                        ReferenceEquals(vars[1], item2.Object))))
            .Returns(false);

        List<IGameItem> items = LairScavengerAI.GetScavengedItems(character.Object, prog.Object).ToList();

        CollectionAssert.AreEqual(new[] { item1.Object }, items);
    }

    [TestMethod]
    public void DenBuilderAI_SelectAnchorItem_SkipsActiveCraftItemsAndUsesProgApproval()
    {
        RoomLayer roomLayer = RoomLayer.GroundLevel;
        Mock<IGameItem> activeCraftItem = new();
        IActiveCraftGameItemComponent activeCraftComponent = new Mock<IActiveCraftGameItemComponent>().Object;
        activeCraftItem.Setup(x => x.GetItemType<IActiveCraftGameItemComponent>())
            .Returns(() => activeCraftComponent);
        Mock<IGameItem> anchorItem = new();
        anchorItem.Setup(x => x.GetItemType<IActiveCraftGameItemComponent>()).Returns(() => null!);

        Mock<IRoom> location = new();
        location.Setup(x => x.LayerGameItems(roomLayer)).Returns(new[] { activeCraftItem.Object, anchorItem.Object });
        Mock<ICharacter> character = new();
        character.SetupGet(x => x.Location).Returns(location.Object);
        character.SetupGet(x => x.RoomLayer).Returns(roomLayer);

        Mock<IFutureProg> prog = new();
        prog.Setup(x => x.ExecuteBool(
                It.Is<object[]>(vars => vars.Length == 2 &&
                                        ReferenceEquals(vars[0], character.Object) &&
                                        ReferenceEquals(vars[1], anchorItem.Object))))
            .Returns(true);

        IGameItem? selected = DenBuilderAI.SelectAnchorItem(character.Object, prog.Object);

        Assert.AreSame(anchorItem.Object, selected);
    }

    [TestMethod]
    public void TerritorialWanderer_TryParseWanderChance_AcceptsPercentagesWithinRange()
    {
        Assert.IsTrue(TerritorialWanderer.TryParseWanderChance("25%", out double validValue));
        Assert.AreEqual(0.25, validValue, 0.0001);
        Assert.IsFalse(TerritorialWanderer.TryParseWanderChance("250%", out _));
    }

    [TestMethod]
    public void ScavengeAI_ValidationHelpers_DistinguishExpectedProgShapes()
    {
        Mock<IFutureProg> willProg = new();
        willProg.SetupGet(x => x.ReturnType).Returns(ProgVariableTypes.Boolean);
        willProg.Setup(x => x.MatchesParameters(It.IsAny<IEnumerable<ProgVariableTypes>>())).Returns(true);

        Mock<IFutureProg> onProg = new();
        onProg.SetupGet(x => x.ReturnType).Returns(ProgVariableTypes.Void);
        onProg.Setup(x => x.MatchesParameters(It.IsAny<IEnumerable<ProgVariableTypes>>())).Returns(true);

        Assert.IsTrue(ScavengeAI.IsValidWillScavengeProg(willProg.Object));
        Assert.IsTrue(ScavengeAI.IsValidOnScavengeProg(onProg.Object));
        Assert.IsFalse(ScavengeAI.IsValidWillScavengeProg(onProg.Object));
    }

    [TestMethod]
    public void AggressiveAiTypes_HandleCharacterEnterRoomWitnessEvent()
    {
        AggressivePatherAI aggressivePather = CreatePrivateParameterless<AggressivePatherAI>();
        TrackingAggressorAI trackingAggressor = CreatePrivateParameterless<TrackingAggressorAI>();
        AnimalAI animal = CreatePrivateParameterless<AnimalAI>();

        Assert.IsTrue(aggressivePather.HandlesEvent(EventType.CharacterEnterRoomWitness));
        Assert.IsTrue(trackingAggressor.HandlesEvent(EventType.CharacterEnterRoomWitness));
        Assert.IsTrue(animal.HandlesEvent(EventType.CharacterEnterRoomWitness));
        Assert.IsTrue(animal.HandlesEvent(EventType.CharacterDiesWitness));
        Assert.IsTrue(animal.HandlesEvent(EventType.TenSecondTick));
    }

    [TestMethod]
    public void AnimalAI_HandlesFoodResumeAndMaintenanceEvents()
    {
        AnimalAI animal = CreatePrivateParameterless<AnimalAI>();

        Assert.IsTrue(animal.HandlesEvent(EventType.CharacterEnterRoomFinish));
        Assert.IsTrue(animal.HandlesEvent(EventType.LeaveCombat));
        Assert.IsTrue(animal.HandlesEvent(EventType.MinuteTick));
        Assert.IsTrue(animal.HandlesEvent(EventType.NPCOnGameLoadFinished));
    }

	[TestMethod]
	public void AnimalAI_InactiveActivityPolicySuppressesAmbientPathing()
	{
		AnimalAI animal = LoadAnimalAIFromDefinition("""
			<Definition>
			  <Feeding type="None" />
			  <Water type="Off" />
			  <Activity type="Custom">
			    <ActiveTime>Dawn</ActiveTime>
			  </Activity>
			</Definition>
			""");
		Mock<IRoom> location = new();
		location.SetupGet(x => x.CurrentTimeOfDay).Returns(TimeOfDay.Night);
		Mock<ICharacter> character = new();
		character.SetupGet(x => x.Location).Returns(location.Object);

		MethodInfo? shouldRemainAtRest = typeof(AnimalAI).GetMethod("ShouldRemainAtRest",
			BindingFlags.Instance | BindingFlags.NonPublic);
		MethodInfo? wouldMove = typeof(AnimalAI).GetMethod("WouldMove",
			BindingFlags.Instance | BindingFlags.NonPublic);
		Assert.IsNotNull(shouldRemainAtRest);
		Assert.IsNotNull(wouldMove);
		Assert.IsTrue(shouldRemainAtRest.Invoke(animal, new object[] { character.Object }) is true);
		Assert.IsFalse(wouldMove.Invoke(animal, new object[] { character.Object }) is true);

		location.SetupGet(x => x.CurrentTimeOfDay).Returns(TimeOfDay.Dawn);
		Assert.IsFalse(shouldRemainAtRest.Invoke(animal, new object[] { character.Object }) is true);
	}

    [TestMethod]
    public void AnimalAI_ValidateConfiguration_RejectsInvalidSlotCombinations()
    {
        (bool ready, _) = AnimalAI.ValidateConfiguration(
            AnimalHomeStrategyType.Denning,
            AnimalFeedingStrategyType.DenPredator,
            AnimalThreatStrategyType.HungryPredator);
        Assert.IsTrue(ready);

        (ready, _) = AnimalAI.ValidateConfiguration(
            AnimalHomeStrategyType.None,
            AnimalFeedingStrategyType.DenPredator,
            AnimalThreatStrategyType.Passive);
        Assert.IsFalse(ready);

        (ready, _) = AnimalAI.ValidateConfiguration(
            AnimalHomeStrategyType.Territorial,
            AnimalFeedingStrategyType.Forager,
            AnimalThreatStrategyType.HungryPredator);
        Assert.IsFalse(ready);

        (ready, _) = AnimalAI.ValidateConfiguration(
            AnimalHomeStrategyType.None,
            AnimalFeedingStrategyType.Scavenger,
            AnimalThreatStrategyType.Passive,
            AnimalMovementStrategyType.Ground,
            AnimalRefugeStrategyType.Sky,
            AnimalActivityStrategyType.Always,
            Enum.GetValues<TimeOfDay>());
        Assert.IsFalse(ready);

        (ready, _) = AnimalAI.ValidateConfiguration(
            AnimalHomeStrategyType.None,
            AnimalFeedingStrategyType.Opportunist,
            AnimalThreatStrategyType.Passive,
            AnimalMovementStrategyType.Fly,
            AnimalRefugeStrategyType.Sky,
            AnimalActivityStrategyType.Always,
            Enum.GetValues<TimeOfDay>());
        Assert.IsTrue(ready);

        (ready, _) = AnimalAI.ValidateConfiguration(
            AnimalHomeStrategyType.None,
            AnimalFeedingStrategyType.Forager,
            AnimalThreatStrategyType.Passive,
            AnimalMovementStrategyType.Arboreal,
            AnimalRefugeStrategyType.Trees,
            AnimalActivityStrategyType.Custom,
            Array.Empty<TimeOfDay>());
        Assert.IsFalse(ready);

        (ready, _) = AnimalAI.ValidateConfiguration(
            AnimalHomeStrategyType.Denning,
            AnimalFeedingStrategyType.DenOmnivore,
            AnimalThreatStrategyType.HungryPredator,
            AnimalMovementStrategyType.Amphibious,
            AnimalRefugeStrategyType.Water,
            AnimalActivityStrategyType.Always,
            Enum.GetValues<TimeOfDay>(),
            AnimalWaterStrategyType.Surface,
            false,
            AnimalAwarenessStrategyType.Wary,
            true,
            true,
            false,
            false);
        Assert.IsTrue(ready);

        (ready, _) = AnimalAI.ValidateConfiguration(
            AnimalHomeStrategyType.None,
            AnimalFeedingStrategyType.DenOmnivore,
            AnimalThreatStrategyType.HungryPredator,
            AnimalMovementStrategyType.Ground,
            AnimalRefugeStrategyType.None,
            AnimalActivityStrategyType.Always,
            Enum.GetValues<TimeOfDay>(),
            AnimalWaterStrategyType.Surface,
            false,
            AnimalAwarenessStrategyType.None,
            true,
            false,
            true,
            false);
        Assert.IsFalse(ready);
    }

    [TestMethod]
    public void AnimalAI_SerializesAndLoadsSlotConfiguration()
    {
        AnimalAI animal = LoadAnimalAIFromDefinition("""
            <Definition>
              <Movement type="Fly">
                <Range>37</Range>
                <WanderChancePerMinute>0.25</WanderChancePerMinute>
                <WanderEmote>takes wing.</WanderEmote>
                <MovementEnabledProg>1</MovementEnabledProg>
                <MovementCellProg>1</MovementCellProg>
                <AllowDescentProg>2</AllowDescentProg>
                <TargetFlyingLayer>InAir</TargetFlyingLayer>
                <TargetRestingLayer>HighInTrees</TargetRestingLayer>
                <PreferredTreeLayer>HighInTrees</PreferredTreeLayer>
                <SecondaryTreeLayer>InTrees</SecondaryTreeLayer>
              </Movement>
              <Home type="Denning">
                <SuitableTerritoryProg>1</SuitableTerritoryProg>
                <DesiredTerritorySizeProg>3</DesiredTerritorySizeProg>
                <WillShareTerritory>true</WillShareTerritory>
                <WillShareTerritoryWithOtherRaces>false</WillShareTerritoryWithOtherRaces>
                <BurrowCraftId>0</BurrowCraftId>
                <BurrowSiteProg>1</BurrowSiteProg>
                <BuildEnabledProg>1</BuildEnabledProg>
                <HomeLocationProg>0</HomeLocationProg>
                <AnchorItemProg>0</AnchorItemProg>
              </Home>
              <Feeding type="DenPredator">
                <WillAttackProg>1</WillAttackProg>
                <EngageDelayDiceExpression>500+1d500</EngageDelayDiceExpression>
                <EngageEmote>stalks $1.</EngageEmote>
              </Feeding>
              <Water enabled="true" />
              <Threat type="HungryPredator" />
              <Awareness type="Skittish">
                <ThreatProg>2</ThreatProg>
                <AvoidCellProg>2</AvoidCellProg>
                <Range>6</Range>
                <MemoryMinutes>12</MemoryMinutes>
              </Awareness>
              <Refuge type="Sky">
                <Layer>InAir</Layer>
                <CellProg>2</CellProg>
                <ReturnSeconds>45</ReturnSeconds>
              </Refuge>
              <Activity type="Custom">
                <SleepEnabled>true</SleepEnabled>
                <RestEmote>settles down.</RestEmote>
                <ActiveTime>Dawn</ActiveTime>
                <ActiveTime>Dusk</ActiveTime>
              </Activity>
              <OpenDoors>true</OpenDoors>
              <UseKeys>false</UseKeys>
              <SmashLockedDoors>false</SmashLockedDoors>
              <CloseDoorsBehind>true</CloseDoorsBehind>
              <UseDoorguards>false</UseDoorguards>
              <MoveEvenIfObstructionInWay>true</MoveEvenIfObstructionInWay>
            </Definition>
            """);

        Assert.AreEqual(AnimalMovementStrategyType.Fly, animal.MovementStrategy);
        Assert.AreEqual(AnimalHomeStrategyType.Denning, animal.HomeStrategy);
        Assert.AreEqual(AnimalFeedingStrategyType.DenPredator, animal.FeedingStrategy);
        Assert.AreEqual(AnimalThreatStrategyType.HungryPredator, animal.ThreatStrategy);
        Assert.AreEqual(AnimalAwarenessStrategyType.Skittish, animal.AwarenessStrategy);
        Assert.AreEqual(AnimalRefugeStrategyType.Sky, animal.RefugeStrategy);
        Assert.AreEqual(AnimalActivityStrategyType.Custom, animal.ActivityStrategy);
        Assert.IsTrue(animal.WaterEnabled);
        Assert.AreEqual(AnimalWaterStrategyType.Drink, animal.WaterStrategy);
        Assert.AreEqual(37, animal.MovementRange);
        Assert.AreEqual(6, animal.AwarenessRange);
        Assert.AreEqual(12, animal.AwarenessMemoryMinutes);
        Assert.AreEqual(RoomLayer.InAir, animal.RefugeLayer);
        Assert.AreEqual(45, animal.RefugeReturnSeconds);
        CollectionAssert.AreEquivalent(new[] { TimeOfDay.Dawn, TimeOfDay.Dusk }, animal.ActiveTimesOfDay.ToArray());
        Assert.IsTrue(animal.ActivitySleepEnabled);
        Assert.IsTrue(animal.IsReadyToBeUsed);

        var saved = animal.SaveDefinition();
        Assert.AreEqual("Fly", saved.Element("Movement")?.Attribute("type")?.Value);
        Assert.AreEqual("Denning", saved.Element("Home")?.Attribute("type")?.Value);
        Assert.AreEqual("DenPredator", saved.Element("Feeding")?.Attribute("type")?.Value);
        Assert.AreEqual("Drink", saved.Element("Water")?.Attribute("type")?.Value);
        Assert.AreEqual("HungryPredator", saved.Element("Threat")?.Attribute("type")?.Value);
        Assert.AreEqual("Skittish", saved.Element("Awareness")?.Attribute("type")?.Value);
        Assert.AreEqual("Sky", saved.Element("Refuge")?.Attribute("type")?.Value);
        Assert.AreEqual("Custom", saved.Element("Activity")?.Attribute("type")?.Value);
        Assert.AreEqual("12", saved.Element("Awareness")?.Element("MemoryMinutes")?.Value);
        Assert.AreEqual("InAir", saved.Element("Refuge")?.Element("Layer")?.Value);
        CollectionAssert.AreEquivalent(new[] { "Dawn", "Dusk" }, saved.Element("Activity")?.Elements("ActiveTime").Select(x => x.Value).ToArray());
    }

    [TestMethod]
    public void AnimalAI_SerializesAmphibiousWaterEcologyAndNewFeedingValues()
    {
        AnimalAI scavenger = LoadAnimalAIFromDefinition("""
            <Definition>
              <Feeding type="Scavenger" />
            </Definition>
            """);
        AnimalAI opportunist = LoadAnimalAIFromDefinition("""
            <Definition>
              <Feeding type="Opportunist" />
            </Definition>
            """);
        AnimalAI omnivore = LoadAnimalAIFromDefinition("""
            <Definition>
              <Movement type="Amphibious">
                <Range>19</Range>
                <AmphibiousWaterBias>0.75</AmphibiousWaterBias>
                <AmphibiousLandCellProg>1</AmphibiousLandCellProg>
                <AmphibiousWaterCellProg>1</AmphibiousWaterCellProg>
              </Movement>
              <Home type="Denning" />
              <Feeding type="DenOmnivore" />
              <Water type="Surface" />
              <Threat type="HungryPredator" />
              <Awareness type="Guarding" />
              <Refuge type="Water" />
              <Ecology>
                <ShelterEnabled>true</ShelterEnabled>
                <SeasonalEnabled>true</SeasonalEnabled>
                <NestingEnabled>true</NestingEnabled>
                <ParentingEnabled>true</ParentingEnabled>
                <ShelterNeededProg>1</ShelterNeededProg>
                <ShelterCellProg>1</ShelterCellProg>
                <SeasonalCellProg>1</SeasonalCellProg>
                <NestSiteProg>1</NestSiteProg>
                <ProtectProg>1</ProtectProg>
              </Ecology>
            </Definition>
            """);

        Assert.AreEqual(AnimalFeedingStrategyType.Scavenger, scavenger.FeedingStrategy);
        Assert.AreEqual("Scavenger", scavenger.SaveDefinition().Element("Feeding")?.Attribute("type")?.Value);
        Assert.AreEqual(AnimalFeedingStrategyType.Opportunist, opportunist.FeedingStrategy);
        Assert.AreEqual("Opportunist", opportunist.SaveDefinition().Element("Feeding")?.Attribute("type")?.Value);
        Assert.AreEqual(AnimalMovementStrategyType.Amphibious, omnivore.MovementStrategy);
        Assert.AreEqual(AnimalFeedingStrategyType.DenOmnivore, omnivore.FeedingStrategy);
        Assert.AreEqual(AnimalWaterStrategyType.Surface, omnivore.WaterStrategy);
        Assert.AreEqual(0.75, omnivore.AmphibiousWaterBias, 0.0001);
        Assert.IsTrue(omnivore.EcologyShelterEnabled);
        Assert.IsTrue(omnivore.EcologySeasonalEnabled);
        Assert.IsTrue(omnivore.EcologyNestingEnabled);
        Assert.IsTrue(omnivore.EcologyParentingEnabled);

        XElement saved = omnivore.SaveDefinition();
        Assert.AreEqual("Amphibious", saved.Element("Movement")?.Attribute("type")?.Value);
        Assert.AreEqual("0.75", saved.Element("Movement")?.Element("AmphibiousWaterBias")?.Value);
        Assert.AreEqual("DenOmnivore", saved.Element("Feeding")?.Attribute("type")?.Value);
        Assert.AreEqual("Surface", saved.Element("Water")?.Attribute("type")?.Value);
        Assert.AreEqual("true", saved.Element("Ecology")?.Element("NestingEnabled")?.Value);
    }

	[TestMethod]
	public void AnimalAI_WildlifeConfiguration_RoundTripsHabitatsThreatsSensesAndDormancy()
	{
		AnimalAI animal = LoadAnimalAIFromDefinition("""
			<Definition>
			  <Movement type="Ground">
			    <PreferredHabitatProg>1</PreferredHabitatProg>
			    <ToleratedHabitatProg>2</ToleratedHabitatProg>
			  </Movement>
			  <Home type="Denning"><AllowGroupShelterSharing>true</AllowGroupShelterSharing></Home>
			  <Threat type="Defend">
			    <OrdinaryResponse>Avoid</OrdinaryResponse>
			    <HungryPreyResponse>Attack</HungryPreyResponse>
			    <AttackedResponse>Attack</AttackedResponse>
			    <TerritoryResponse>Posture</TerritoryResponse>
			    <ParentingResponse>Attack</ParentingResponse>
			    <SeasonalResponse>Posture</SeasonalResponse>
			    <PostureEmote>@ posture|postures at $1.</PostureEmote>
			    <PostureDurationDiceExpression>1d12+8</PostureDurationDiceExpression>
			  </Threat>
			  <Awareness type="Wary"><Senses>Tracking</Senses></Awareness>
			  <Activity type="Diurnal">
			    <DormancyMode>Hibernation</DormancyMode>
			    <DormantSeasonGroup>Winter</DormantSeasonGroup>
			    <AggressiveSeasonGroup>Spring</AggressiveSeasonGroup>
			    <NestingSeasonGroup>Summer</NestingSeasonGroup>
			  </Activity>
			  <Ecology><SeasonalHabitat seasonGroup="Autumn">3</SeasonalHabitat></Ecology>
			</Definition>
			""");

		Assert.AreEqual(1L, animal.PreferredHabitatProg.Id);
		Assert.AreEqual(2L, animal.ToleratedHabitatProg.Id);
		Assert.IsTrue(animal.AllowGroupShelterSharing);
		Assert.AreEqual(AnimalThreatResponseType.Posture, animal.TerritoryThreatResponse);
		Assert.AreEqual(AnimalThreatResponseType.Attack, animal.ParentingThreatResponse);
		Assert.AreEqual(AnimalSensesStrategyType.Tracking, animal.SensesStrategy);
		Assert.AreEqual(AnimalDormancyMode.Hibernation, animal.DormancyMode);
		CollectionAssert.Contains(animal.DormantSeasonGroups.ToArray(), "Winter");
		CollectionAssert.Contains(animal.AggressiveSeasonGroups.ToArray(), "Spring");
		CollectionAssert.Contains(animal.NestingSeasonGroups.ToArray(), "Summer");
		Assert.AreEqual(3L, animal.SeasonalHabitatProgs["Autumn"].Id);

		XElement saved = animal.SaveDefinition();
		Assert.AreEqual("1", saved.Element("Movement")?.Element("PreferredHabitatProg")?.Value);
		Assert.AreEqual("2", saved.Element("Movement")?.Element("ToleratedHabitatProg")?.Value);
		Assert.AreEqual("Posture", saved.Element("Threat")?.Element("TerritoryResponse")?.Value);
		Assert.AreEqual("Tracking", saved.Element("Awareness")?.Element("Senses")?.Value);
		Assert.AreEqual("Hibernation", saved.Element("Activity")?.Element("DormancyMode")?.Value);
		Assert.AreEqual("Summer", saved.Element("Activity")?.Element("NestingSeasonGroup")?.Value);
		Assert.AreEqual("3", saved.Element("Ecology")?.Element("SeasonalHabitat")?.Value);
	}

	[TestMethod]
	public void AnimalAI_LegacyXml_DefaultsNewWildlifeSettingsWithoutChangingLegacyBehaviour()
	{
		AnimalAI animal = LoadAnimalAIFromDefinition("""
			<Definition>
			  <Movement type="Ground" />
			  <Threat type="Flee" />
			  <Awareness type="Wary" />
			  <Activity type="Nocturnal" />
			</Definition>
			""");

		Assert.AreEqual(AnimalDormancyMode.Rest, animal.DormancyMode);
		Assert.AreEqual(AnimalSensesStrategyType.None, animal.SensesStrategy);
		Assert.AreEqual(AnimalThreatResponseType.Inherit, animal.OrdinaryThreatResponse);
		Assert.AreEqual(AnimalThreatResponseType.Inherit, animal.AttackedThreatResponse);
		Assert.AreEqual(1L, animal.PreferredHabitatProg.Id,
			"Omitted habitat selectors must remain the old unrestricted default.");
		Assert.AreEqual(1L, animal.ToleratedHabitatProg.Id,
			"Omitted habitat selectors must remain the old unrestricted default.");
		Assert.IsFalse(animal.UseActiveNeeds,
			"Legacy AnimalAI definitions must retain their existing passive/no-needs model unless explicitly opted in.");
	}

	[TestMethod]
	public void AnimalAI_ActiveNeedsOption_RoundTripsWithoutChangingTheLegacyDefault()
	{
		AnimalAI finishedProfile = LoadAnimalAIFromDefinition("""
			<Definition>
			  <Feeding type="Forager">
			    <UseActiveNeeds>true</UseActiveNeeds>
			  </Feeding>
			</Definition>
			""");
		AnimalAI legacyProfile = LoadAnimalAIFromDefinition("""
			<Definition><Feeding type="Forager" /></Definition>
			""");

		Assert.IsTrue(finishedProfile.UseActiveNeeds);
		Assert.AreEqual("true", finishedProfile.SaveDefinition().Element("Feeding")?.Element("UseActiveNeeds")?.Value);
		Assert.IsFalse(legacyProfile.UseActiveNeeds);
	}

	[TestMethod]
	public void AnimalAI_TerritoryHabitatPolicy_AcceptsCharacterFirstAndLegacyLocationFirstProgs()
	{
		Mock<ICharacter> character = new();
		Mock<IRoom> room = new();
		MethodInfo? isSuitableTerritory = typeof(AnimalAI).GetMethod("IsSuitableTerritory",
			BindingFlags.Instance | BindingFlags.NonPublic);
		Assert.IsNotNull(isSuitableTerritory);

		AnimalAI characterFirst = LoadAnimalAIFromDefinition("""
			<Definition><Home type="Territorial"><SuitableTerritoryProg>1</SuitableTerritoryProg></Home></Definition>
			""", prog =>
		{
			prog.Setup(x => x.MatchesParameters(It.Is<IEnumerable<ProgVariableTypes>>(types =>
				types.SequenceEqual(new[] { ProgVariableTypes.Character, ProgVariableTypes.Location })))).Returns(true);
			prog.Setup(x => x.ExecuteBool(false, It.Is<object[]>(values => values.Length == 2 &&
				ReferenceEquals(values[0], character.Object) && ReferenceEquals(values[1], room.Object))))
				.Returns(true);
		});
		AnimalAI legacyLocationFirst = LoadAnimalAIFromDefinition("""
			<Definition><Home type="Territorial"><SuitableTerritoryProg>1</SuitableTerritoryProg></Home></Definition>
			""", prog =>
		{
			prog.Setup(x => x.MatchesParameters(It.IsAny<IEnumerable<ProgVariableTypes>>())).Returns(false);
			prog.Setup(x => x.ExecuteBool(false, It.Is<object[]>(values => values.Length == 2 &&
				ReferenceEquals(values[0], room.Object) && ReferenceEquals(values[1], character.Object))))
				.Returns(true);
		});

		Assert.IsTrue(isSuitableTerritory.Invoke(characterFirst, [character.Object, room.Object]) is true,
			"Finished wildlife profiles reuse character-first habitat progs for territory selection.");
		Assert.IsTrue(isSuitableTerritory.Invoke(legacyLocationFirst, [character.Object, room.Object]) is true,
			"Older location-first territory progs remain loadable and functional.");
	}

	[TestMethod]
	public void WildlifeGroupAIType_LoadsScopeAndExcludesSameRaceBeforeTemplateThreatChecks()
	{
		Mock<IFutureProg> preferred = MockProg(1);
		Mock<IFutureProg> shelter = MockProg(2);
		Mock<IUneditableAll<IFutureProg>> futureProgs = new();
		futureProgs.Setup(x => x.Get(1)).Returns(preferred.Object);
		futureProgs.Setup(x => x.Get(2)).Returns(shelter.Object);
		Mock<IFuturemud> gameworld = new();
		gameworld.SetupGet(x => x.FutureProgs).Returns(futureProgs.Object);
		gameworld.SetupGet(x => x.AlwaysTrueProg).Returns(preferred.Object);
		gameworld.SetupGet(x => x.AlwaysFalseProg).Returns(shelter.Object);

		XElement root = XElement.Parse("""
			<GroupType typename="wildlife">
			  <Gender>0</Gender><ActiveTimes><Time>1</Time><Time>2</Time></ActiveTimes>
			  <Kind>Pack</Kind><Tactic>Hunting</Tactic><ControlScope>Movement, Feeding, Threats, Senses</ControlScope>
			  <PreferredCellProg>1</PreferredCellProg><ShelterCellProg>2</ShelterCellProg>
			  <MovementRange>24</MovementRange><WanderChancePerMinute>0.3</WanderChancePerMinute>
			</GroupType>
			""");
		WildlifeGroupAIType type = (WildlifeGroupAIType)GroupAITypeFactory.LoadFromDatabase(root, gameworld.Object);

		Assert.AreEqual(WildlifeGroupKind.Pack, type.Kind);
		Assert.AreEqual(WildlifeGroupTactic.Hunting, type.Tactic);
		Assert.IsTrue(type.ControlScope.HasFlag(GroupAIControlScope.Feeding));
		Assert.IsTrue(type.ControlScope.HasFlag(GroupAIControlScope.Threats));
		Assert.IsTrue(type.ControlScope.HasFlag(GroupAIControlScope.Senses));
		Assert.AreEqual(24, type.MovementRange);
		Assert.AreEqual("wildlife", type.SaveToXml().Attribute("typename")?.Value);

		Mock<IRace> race = new();
		race.Setup(x => x.SameRace(race.Object)).Returns(true);
		Mock<ICharacter> member = new();
		member.SetupGet(x => x.Race).Returns(race.Object);
		Mock<ICharacter> sameRaceTarget = new();
		sameRaceTarget.SetupGet(x => x.Race).Returns(race.Object);
		Mock<IGroupAI> group = new();
		group.SetupGet(x => x.GroupMembers).Returns(new[] { member.Object });

		Assert.IsFalse(type.ConsidersThreat(sameRaceTarget.Object, group.Object, GroupAlertness.Aggressive));
	}

	[TestMethod]
	public void WildlifeGroupAIType_BuilderEnumErrorsListEveryAcceptedValue()
	{
		Mock<IFuturemud> gameworld = new();
		(IGroupAIType invalidGender, string genderError) = GroupAITypeFactory.LoadFromBuilderArguments(
			"wildlife", "invalid pack hunting always", gameworld.Object);
		Assert.IsNull(invalidGender);
		AssertEnumValuesListed<Gender>(genderError);

		(IGroupAIType invalidKind, string kindError) = GroupAITypeFactory.LoadFromBuilderArguments(
			"wildlife", "male invalid hunting always", gameworld.Object);
		Assert.IsNull(invalidKind);
		AssertEnumValuesListed<WildlifeGroupKind>(kindError);

		(IGroupAIType invalidTactic, string tacticError) = GroupAITypeFactory.LoadFromBuilderArguments(
			"wildlife", "male pack invalid always", gameworld.Object);
		Assert.IsNull(invalidTactic);
		AssertEnumValuesListed<WildlifeGroupTactic>(tacticError);

		Mock<IFutureProg> preferred = MockProg(1);
		Mock<IFutureProg> shelter = MockProg(2);
		Mock<IUneditableAll<IFutureProg>> futureProgs = new();
		futureProgs.Setup(x => x.Get(1)).Returns(preferred.Object);
		futureProgs.Setup(x => x.Get(2)).Returns(shelter.Object);
		gameworld.SetupGet(x => x.FutureProgs).Returns(futureProgs.Object);
		gameworld.SetupGet(x => x.AlwaysTrueProg).Returns(preferred.Object);
		gameworld.SetupGet(x => x.AlwaysFalseProg).Returns(shelter.Object);
		WildlifeGroupAIType type = (WildlifeGroupAIType)GroupAITypeFactory.LoadFromDatabase(XElement.Parse("""
			<GroupType typename="wildlife">
			  <Gender>0</Gender><ActiveTimes><Time>1</Time></ActiveTimes>
			  <Kind>Pack</Kind><Tactic>Hunting</Tactic><ControlScope>Movement</ControlScope>
			  <PreferredCellProg>1</PreferredCellProg><ShelterCellProg>2</ShelterCellProg>
			</GroupType>
			"""), gameworld.Object);
		(Mock<ICharacter> actor, List<string> messages) = BuilderActor();

		Assert.IsFalse(type.BuildingCommand(actor.Object, new StringStack("kind invalid")));
		AssertEnumValuesListed<WildlifeGroupKind>(messages.Single());
		messages.Clear();
		Assert.IsFalse(type.BuildingCommand(actor.Object, new StringStack("scope invalid")));
		AssertEnumValuesListed<GroupAIControlScope>(messages.Single());
	}

	[TestMethod]
	public void AnimalAI_BuilderEnumErrorsListEveryAcceptedValue()
	{
		AnimalAI animal = LoadAnimalAIFromDefinition("<Definition />");
		(Mock<ICharacter> actor, List<string> messages) = BuilderActor();

		Assert.IsFalse(animal.BuildingCommand(actor.Object, new StringStack("activity dormancy invalid")));
		AssertEnumValuesListed<AnimalDormancyMode>(messages.Single());
		messages.Clear();
		Assert.IsFalse(animal.BuildingCommand(actor.Object, new StringStack("movement flying invalid")));
		AssertEnumValuesListed<RoomLayer>(messages.Single());
		messages.Clear();
		Assert.IsFalse(animal.BuildingCommand(actor.Object, new StringStack("activity active invalid")));
		AssertEnumValuesListed<TimeOfDay>(messages.Single());
		messages.Clear();
		Assert.IsFalse(animal.BuildingCommand(actor.Object, new StringStack("awareness senses invalid")));
		AssertEnumValuesListed<AnimalSensesStrategyType>(messages.Single());
		messages.Clear();
		Assert.IsFalse(animal.BuildingCommand(actor.Object, new StringStack("threat response ordinary invalid")));
		AssertEnumValuesListed<AnimalThreatResponseType>(messages.Single());
	}

	[TestMethod]
	public void AnimalAI_GroupControlScopesAndSocialTrustPreventCompetingOrFriendlyThreatHandling()
	{
		Mock<IGroupAIType> groupType = new();
		groupType.As<IGroupAIControlPolicy>()
			.SetupGet(x => x.ControlScope)
			.Returns(GroupAIControlScope.Movement | GroupAIControlScope.Feeding | GroupAIControlScope.Senses);
		Mock<IGroupAI> group = new();
		group.SetupGet(x => x.GroupAIType).Returns(groupType.Object);

		Mock<IRace> ownerRace = new();
		Mock<IRace> differentRace = new();
		Mock<ICharacter> groupMate = new();
		groupMate.SetupGet(x => x.Race).Returns(differentRace.Object);
		group.SetupGet(x => x.GroupMembers).Returns(new[] { groupMate.Object });

		Mock<INPC> owner = new();
		owner.SetupGet(x => x.GroupAI).Returns(group.Object);
		owner.SetupGet(x => x.Race).Returns(ownerRace.Object);

		AnimalAI animal = LoadAnimalAIFromDefinition("<Definition />");
		MethodInfo? isGroupControlled = typeof(AnimalAI).GetMethod("IsGroupControlled",
			BindingFlags.Instance | BindingFlags.NonPublic);
		MethodInfo? isSociallyTrusted = typeof(AnimalAI).GetMethod("IsSociallyTrusted",
			BindingFlags.Instance | BindingFlags.NonPublic);
		Assert.IsNotNull(isGroupControlled);
		Assert.IsNotNull(isSociallyTrusted);

		Assert.IsTrue(isGroupControlled.Invoke(animal,
			new object[] { owner.Object, GroupAIControlScope.Feeding }) is true);
		Assert.IsFalse(isGroupControlled.Invoke(animal,
			new object[] { owner.Object, GroupAIControlScope.Threats }) is true);
		Assert.IsTrue(isSociallyTrusted.Invoke(animal, new object[] { owner.Object, groupMate.Object }) is true);

		Mock<ICharacter> sameRace = new();
		sameRace.SetupGet(x => x.Race).Returns(ownerRace.Object);
		ownerRace.Setup(x => x.SameRace(ownerRace.Object)).Returns(true);
		Assert.IsTrue(isSociallyTrusted.Invoke(animal, new object[] { owner.Object, sameRace.Object }) is true);
	}

	[TestMethod]
	public void GroupAI_ReconcileLegacyDuplicateMemberships_KeepsLowestIdGroup()
	{
		Mock<ICharacter> member = new();
		var firstMembers = new List<ICharacter> { member.Object };
		var secondMembers = new List<ICharacter> { member.Object };
		Mock<IGroupAI> first = new();
		first.SetupGet(x => x.Id).Returns(5L);
		first.SetupGet(x => x.GroupMembers).Returns(() => firstMembers);
		Mock<IGroupAI> second = new();
		second.SetupGet(x => x.Id).Returns(10L);
		second.SetupGet(x => x.GroupMembers).Returns(() => secondMembers);
		second.Setup(x => x.RemoveFromGroup(It.IsAny<ICharacter>())).Callback<ICharacter>(x => secondMembers.Remove(x));

		Assert.AreEqual(1, GroupAI.ReconcileLegacyDuplicateMemberships([second.Object, first.Object]));
		CollectionAssert.AreEqual(new[] { member.Object }, firstMembers);
		second.Verify(x => x.RemoveFromGroup(member.Object), Times.Once);
	}

    [TestMethod]
    public void NpcKnownThreatLocationsEffect_PersistsAndExpiresThreatMemory()
    {
        Mock<IFutureProg> applicabilityProg = MockProg(0);
        Mock<IUneditableAll<IFutureProg>> futureProgs = new();
        futureProgs.Setup(x => x.Get(It.IsAny<long>())).Returns(applicabilityProg.Object);

        Mock<IRoom> oldRoom = new();
        oldRoom.SetupGet(x => x.Id).Returns(11L);
        Mock<IRoom> recentRoom = new();
        recentRoom.SetupGet(x => x.Id).Returns(22L);

        Mock<IUneditableAll<IRoom>> rooms = new();
        rooms.Setup(x => x.Get(11L)).Returns(oldRoom.Object);
        rooms.Setup(x => x.Get(22L)).Returns(recentRoom.Object);

        Mock<IFuturemud> gameworld = new();
        gameworld.SetupGet(x => x.FutureProgs).Returns(futureProgs.Object);
        gameworld.SetupGet(x => x.Rooms).Returns(rooms.Object);

        Mock<ICharacter> owner = new();
        owner.SetupGet(x => x.Gameworld).Returns(gameworld.Object);

        XElement root = XElement.Parse($"""
            <Effect>
              <ApplicabilityProg>0</ApplicabilityProg>
              <Type>NpcKnownThreatLocations</Type>
              <Effect>
                <Cell id="11" utc="{DateTime.UtcNow.AddMinutes(-30):O}" />
                <Cell id="22" utc="{DateTime.UtcNow.AddMinutes(-5):O}" />
              </Effect>
            </Effect>
            """);

        NpcKnownThreatLocationsEffect effect = new(root, owner.Object);
        List<IRoom> known = effect.KnownThreatLocations(TimeSpan.FromMinutes(10)).ToList();

        CollectionAssert.AreEqual(new[] { recentRoom.Object }, known);
        Assert.IsTrue(effect.Knows(recentRoom.Object, TimeSpan.FromMinutes(10)));
        Assert.IsFalse(effect.Knows(oldRoom.Object, TimeSpan.FromMinutes(10)));

        string xml = effect.SaveToXml(new Dictionary<IEffect, TimeSpan>()).ToString();
        StringAssert.Contains(xml, "id=\"22\"");
        Assert.IsFalse(xml.Contains("id=\"11\"", StringComparison.Ordinal));
    }

	[TestMethod]
	public void PredatorAIHelpers_IsHungry_UsesNeedModelHungerStatus()
	{
        Mock<INeedsModel> hungryNeeds = new();
        hungryNeeds.SetupGet(x => x.Status).Returns(NeedsResult.Hungry);
        Mock<ICharacter> hungryCharacter = new();
        hungryCharacter.SetupGet(x => x.NeedsModel).Returns(hungryNeeds.Object);

        Mock<INeedsModel> fullNeeds = new();
        fullNeeds.SetupGet(x => x.Status).Returns(NeedsResult.Full);
        Mock<ICharacter> fullCharacter = new();
        fullCharacter.SetupGet(x => x.NeedsModel).Returns(fullNeeds.Object);

        Assert.IsTrue(PredatorAIHelpers.IsHungry(hungryCharacter.Object));
		Assert.IsFalse(PredatorAIHelpers.IsHungry(fullCharacter.Object));
	}

	[TestMethod]
	public void PredatorAIHelpers_EatLocalCorpseIfHungry_EatsAnAccessibleEdibleCorpse()
	{
		Mock<INeedsModel> needs = new();
		needs.SetupGet(x => x.Status).Returns(NeedsResult.Hungry);
		Mock<IRace> race = new();
		race.SetupGet(x => x.CanEatCorpses).Returns(true);
		race.SetupGet(x => x.BiteWeight).Returns(1.0);
		Mock<IRoom> location = new();
		Mock<ICharacter> predator = new();
		predator.SetupGet(x => x.State).Returns(CharacterState.Awake);
		predator.SetupGet(x => x.NeedsModel).Returns(needs.Object);
		predator.SetupGet(x => x.Race).Returns(race.Object);
		predator.SetupGet(x => x.Location).Returns(location.Object);
		predator.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		predator.SetupGet(x => x.Effects).Returns(Array.Empty<IEffect>());

		Mock<ICorpse> corpse = new();
		Mock<IGameItem> corpseItem = new();
		corpse.SetupGet(x => x.Parent).Returns(corpseItem.Object);
		corpseItem.Setup(x => x.ShallowAccessibleItems(predator.Object)).Returns([corpseItem.Object]);
		corpseItem.Setup(x => x.GetItemType<ICorpse>()).Returns(corpse.Object);
		location.Setup(x => x.LayerGameItems(RoomLayer.GroundLevel)).Returns([corpseItem.Object]);
		predator.Setup(x => x.CanEat(corpse.Object, 1.0)).Returns((true, string.Empty));
		predator.Setup(x => x.Eat(corpse.Object, 1.0, null)).Returns((true, string.Empty));

		Assert.IsTrue(PredatorAIHelpers.EatLocalCorpseIfHungry(predator.Object));
		predator.Verify(x => x.SetTarget(corpseItem.Object), Times.Once);
		predator.Verify(x => x.Eat(corpse.Object, 1.0, null), Times.Once);
	}

	[TestMethod]
	public void AnimalAI_GroundPredatorRejectsUnderwaterPreyBeforePathSelection()
	{
		AnimalAI animal = LoadAnimalAIFromDefinition("""
			<Definition>
			  <Movement type="Ground" />
			  <Feeding type="Predator"><WillAttackProg>1</WillAttackProg></Feeding>
			</Definition>
			""");
		Mock<IRace> wolfRace = new();
		Mock<IRace> salmonRace = new();
		wolfRace.Setup(x => x.SameRace(salmonRace.Object)).Returns(false);
		Mock<ICharacter> wolf = new();
		wolf.SetupGet(x => x.Race).Returns(wolfRace.Object);
		Mock<IRoom> water = new();
		Mock<ICharacter> salmon = new();
		salmon.SetupGet(x => x.Race).Returns(salmonRace.Object);
		salmon.SetupGet(x => x.Location).Returns(water.Object);
		salmon.SetupGet(x => x.RoomLayer).Returns(RoomLayer.Underwater);

		Assert.IsFalse(animal.CanHuntTarget(wolf.Object, salmon.Object));
	}

	[TestMethod]
	public void WildlifeHunting_UsesSeenTargetsDropsUnreachablePreyAndPrioritisesCarrion()
	{
		string creatureSource = File.ReadAllText(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..",
			"..", "..", "MudSharpCore", "NPC", "AI", "CreatureAIBase.cs")));
		string animalSource = File.ReadAllText(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..",
			"..", "..", "MudSharpCore", "NPC", "AI", "AnimalAI.cs")));
		string groupSource = File.ReadAllText(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..",
			"..", "..", "MudSharpCore", "NPC", "AI", "Groups", "GroupTypes", "WildlifeGroupAIType.cs")));

		int remoteCandidates = animalSource.IndexOf("private IEnumerable<ICharacter> RemotePredatorCandidates",
			StringComparison.Ordinal);
		int seenTargets = animalSource.IndexOf("character.SeenTargets", remoteCandidates, StringComparison.Ordinal);
		int currentVisibility = animalSource.IndexOf("IsCurrentVisibleRangedTarget", StringComparison.Ordinal);
		int layerGate = animalSource.IndexOf("CanReachTargetLayer", StringComparison.Ordinal);
		int dropsUnreachable = animalSource.IndexOf("ch.LoseTarget(prey);", StringComparison.Ordinal);
		Assert.IsTrue(remoteCandidates >= 0 && seenTargets > remoteCandidates && currentVisibility >= 0 &&
			layerGate >= 0 && dropsUnreachable >= 0);

		int eatCarrion = groupSource.IndexOf("EatLocalCorpseIfHungry", StringComparison.Ordinal);
		int findCarrion = groupSource.IndexOf("FindLocalEdibleCorpse", StringComparison.Ordinal);
		int huntTargets = groupSource.IndexOf("return HuntingTargets(group, hungryMembers);", StringComparison.Ordinal);
		Assert.IsTrue(eatCarrion >= 0 && findCarrion > eatCarrion && huntTargets > findCarrion,
			"A hungry wildlife group must resolve accessible carrion before it selects live prey.");

		int predatorStrategy = animalSource.IndexOf("private sealed class PredatorFeedingStrategy",
			StringComparison.Ordinal);
		int denPredatorStrategy = animalSource.IndexOf("private sealed class DenPredatorFeedingStrategy",
			StringComparison.Ordinal);
		string predatorStrategyBlock = animalSource[predatorStrategy..denPredatorStrategy];
		StringAssert.Contains(predatorStrategyBlock, "return PredatorAIHelpers.EatLocalCorpseIfHungry(character);");
		StringAssert.Contains(predatorStrategyBlock,
			"return PredatorAIHelpers.FindLocalEdibleCorpse(character) is not null ||");
		StringAssert.Contains(predatorStrategyBlock, "if (!WouldMove(ai, character))");

		int observedCharacters = creatureSource.IndexOf("protected IEnumerable<ICharacter> ObservedCharacters",
			StringComparison.Ordinal);
		int visibleAwarenessThreats = creatureSource.IndexOf("protected IEnumerable<ICharacter> VisibleAwarenessThreats",
			StringComparison.Ordinal);
		int shouldAvoidRoom = creatureSource.IndexOf("protected bool ShouldAvoidRoom", StringComparison.Ordinal);
		int visibleEcologyCharacters = animalSource.IndexOf("private IEnumerable<ICharacter> VisibleEcologyCharacters",
			StringComparison.Ordinal);
		int trySleepAtRefuge = animalSource.IndexOf("private bool TrySleepAtRefuge", StringComparison.Ordinal);
		int contextualThreatCandidates = animalSource.IndexOf("private IEnumerable<ICharacter> ContextualThreatCandidates",
			StringComparison.Ordinal);
		int hasProtectedYoung = animalSource.IndexOf("private bool HasProtectedYoung", StringComparison.Ordinal);
		Assert.IsTrue(observedCharacters >= 0 && visibleAwarenessThreats >= 0 && shouldAvoidRoom > visibleAwarenessThreats &&
			visibleEcologyCharacters >= 0 && trySleepAtRefuge > visibleEcologyCharacters &&
			contextualThreatCandidates >= 0 && hasProtectedYoung > contextualThreatCandidates);
		string awarenessBlock = creatureSource[visibleAwarenessThreats..shouldAvoidRoom];
		string ecologyBlock = animalSource[visibleEcologyCharacters..trySleepAtRefuge];
		string contextualBlock = animalSource[contextualThreatCandidates..hasProtectedYoung];
		StringAssert.Contains(awarenessBlock, "ObservedCharacters(character)");
		StringAssert.Contains(ecologyBlock, "ObservedCharacters(character)");
		StringAssert.Contains(contextualBlock, "ObservedCharacters(character)");
		Assert.IsFalse(awarenessBlock.Contains("RoomsInVicinity", StringComparison.Ordinal));
		Assert.IsFalse(ecologyBlock.Contains("RoomsInVicinity", StringComparison.Ordinal));
		Assert.IsFalse(contextualBlock.Contains("RoomsInVicinity", StringComparison.Ordinal));
		StringAssert.Contains(groupSource, "AnimalAI.CanGroupObserveTarget(member, target)");
		StringAssert.Contains(groupSource, "AnimalAI.CanGroupObserveTarget(x, y)");
	}

    [TestMethod]
    public void AnimalAI_RoomSupportsSurfaceWater_RequiresWaterAndSurfaceLayer()
    {
        Mock<ICharacter> character = new();
        character.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);

        Mock<ITerrain> surfaceTerrain = new();
        surfaceTerrain.SetupGet(x => x.TerrainLayers).Returns(new[] { RoomLayer.GroundLevel, RoomLayer.Underwater });
        Mock<IRoom> surfaceWater = new();
        surfaceWater.Setup(x => x.IsSwimmingLayer(RoomLayer.GroundLevel)).Returns(true);
        surfaceWater.Setup(x => x.Terrain(character.Object)).Returns(surfaceTerrain.Object);

        Mock<ITerrain> deepTerrain = new();
        deepTerrain.SetupGet(x => x.TerrainLayers).Returns(new[] { RoomLayer.Underwater, RoomLayer.DeepUnderwater });
        Mock<IRoom> deepWater = new();
        deepWater.Setup(x => x.IsSwimmingLayer(RoomLayer.GroundLevel)).Returns(true);
        deepWater.Setup(x => x.Terrain(character.Object)).Returns(deepTerrain.Object);

        Assert.IsTrue(AnimalAI.RoomSupportsSurfaceWater(character.Object, surfaceWater.Object));
        Assert.IsFalse(AnimalAI.RoomSupportsSurfaceWater(character.Object, deepWater.Object));
    }

    [TestMethod]
    public void NpcSurvivalAIHelpers_TryHydrateFromAquaticEnvironment_UsesTerrainWater()
    {
        Mock<INeedsModel> needs = new();
        needs.SetupGet(x => x.Status).Returns(NeedsResult.Thirsty);

        Mock<ILiquid> water = new();
        water.SetupGet(x => x.DrinkSatiatedHoursPerLitre).Returns(2.0);
        water.SetupGet(x => x.WaterLitresPerLitre).Returns(1.0);

        Mock<ITerrain> terrain = new();
        terrain.SetupGet(x => x.TerrainLayers).Returns(new[] { RoomLayer.GroundLevel, RoomLayer.Underwater });
        terrain.SetupGet(x => x.WaterFluid).Returns(water.Object);

        Mock<IRoom> location = new();
        location.SetupGet(x => x.Id).Returns(100L);
        location.Setup(x => x.IsSwimmingLayer(RoomLayer.GroundLevel)).Returns(true);
        location.Setup(x => x.Terrain(It.IsAny<IPerceiver>())).Returns(terrain.Object);

        Mock<IBody> body = new();
        body.Setup(x => x.FulfilNeeds(
                It.Is<INeedFulfiller>(f => f.ThirstPoints > 0.0 && f.WaterLitres > 0.0),
                true))
            .Returns(NeedsResult.NotThirsty)
            .Verifiable();

        Mock<IFuturemud> gameworld = new();
        gameworld.Setup(x => x.GetStaticDouble("DefaultAnimalDrinkAmount")).Returns(1.0);

        Mock<ICharacter> character = new();
        character.SetupGet(x => x.State).Returns(CharacterState.Awake);
        character.SetupGet(x => x.NeedsModel).Returns(needs.Object);
        character.SetupGet(x => x.Location).Returns(location.Object);
        character.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
        character.SetupGet(x => x.Body).Returns(body.Object);
        character.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
        character.SetupGet(x => x.Effects).Returns(Array.Empty<IEffect>());
        character.Setup(x => x.CombinedEffectsOfType<NpcKnownWaterLocationsEffect>())
                 .Returns(Array.Empty<NpcKnownWaterLocationsEffect>());

        Assert.IsTrue(NpcSurvivalAIHelpers.TryHydrateFromAquaticEnvironmentIfThirsty(character.Object, true));
        body.Verify();
        character.Verify(x => x.AddEffect(It.IsAny<NpcKnownWaterLocationsEffect>()), Times.Once);
    }

    [TestMethod]
    public void PredatorAIHelpers_CouldEatAfterKilling_RequiresEdibleCorpseMaterial()
    {
        Mock<ISolid> corpseMaterial = new();
        Mock<ICorpseModel> corpseModel = new();
        corpseModel.SetupGet(x => x.CreateCorpse).Returns(true);
        corpseModel.Setup(x => x.CorpseMaterial(0.0)).Returns(corpseMaterial.Object);

        Mock<IRace> predatorRace = new();
        predatorRace.SetupGet(x => x.CanEatCorpses).Returns(true);
        predatorRace.Setup(x => x.CanEatCorpseMaterial(corpseMaterial.Object)).Returns(true);
        Mock<IRace> targetRace = new();
        targetRace.SetupGet(x => x.CorpseModel).Returns(corpseModel.Object);

        Mock<ICharacter> predator = new();
        predator.SetupGet(x => x.Race).Returns(predatorRace.Object);
        Mock<ICharacter> target = new();
        target.SetupGet(x => x.Race).Returns(targetRace.Object);

        Assert.IsTrue(PredatorAIHelpers.CouldEatAfterKilling(predator.Object, target.Object));

        predatorRace.Setup(x => x.CanEatCorpseMaterial(corpseMaterial.Object)).Returns(false);

        Assert.IsFalse(PredatorAIHelpers.CouldEatAfterKilling(predator.Object, target.Object));
    }

    [TestMethod]
    public void NpcBurrowFoodEffect_SaveToXml_PersistsPendingVictimAndFoodItem()
    {
        Mock<IFuturemud> gameworld = new();
        Mock<ICharacter> owner = new();
        owner.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
        Mock<ICharacter> victim = new();
        victim.SetupGet(x => x.Id).Returns(12L);
        Mock<IGameItem> food = new();
        food.SetupGet(x => x.Id).Returns(34L);

        NpcBurrowFoodEffect effect = new(owner.Object);
        effect.SetPendingVictim(victim.Object);
        effect.SetFoodItem(food.Object);

        string xml = effect.SaveToXml(new Dictionary<IEffect, TimeSpan>()).ToString();

        StringAssert.Contains(xml, "PendingVictimId=\"12\"");
        StringAssert.Contains(xml, "FoodItemId=\"34\"");
    }

    [TestMethod]
    public void WildlifeShelterClaimEffect_LegacyZeroSentinelsRemainAnIndividualClaimAfterReload()
    {
        Mock<IUneditableAll<IFutureProg>> futureProgs = new();
        futureProgs.Setup(x => x.Get(It.IsAny<long>())).Returns((IFutureProg)null!);
        Mock<IFuturemud> gameworld = new();
        gameworld.SetupGet(x => x.FutureProgs).Returns(futureProgs.Object);
        Mock<IGameItem> shelter = new();
        shelter.SetupGet(x => x.Gameworld).Returns(gameworld.Object);

        XElement root = XElement.Parse("""
            <Effect>
              <ApplicabilityProg>0</ApplicabilityProg>
              <Type>WildlifeShelterClaim</Type>
              <Effect OwnerCharacterId="42" OwnerInstanceId="0" GroupId="0" AllowGroupSharing="false" LastOccupiedUtc="2026-08-20T00:00:00.0000000Z" />
            </Effect>
            """);
        ConstructorInfo? constructor = typeof(WildlifeShelterClaimEffect).GetConstructor(
            BindingFlags.Instance | BindingFlags.NonPublic,
            null,
            new[] { typeof(XElement), typeof(IPerceivable) },
            null);
        Assert.IsNotNull(constructor, "Could not find the wildlife shelter claim load constructor.");
        WildlifeShelterClaimEffect effect = (WildlifeShelterClaimEffect)constructor.Invoke(new object[]
        {
            root,
            shelter.Object
        });
        Mock<ICharacter> claimant = new();
        claimant.SetupGet(x => x.Id).Returns(42L);
        claimant.SetupGet(x => x.InstanceId).Returns(0L);

        Assert.IsTrue(effect.BelongsTo(claimant.Object, false));
        XElement savedDefinition = effect.SaveToXml(new Dictionary<IEffect, TimeSpan>()).Element("Effect")!;
        Assert.IsNull(savedDefinition.Attribute("OwnerInstanceId"));
        Assert.IsNull(savedDefinition.Attribute("GroupId"));
    }

    [TestMethod]
    public void SelfCareAI_DetermineRequiredSelfCare_PrefersBindingBeforeSuturing()
    {
        Mock<IWound> bleedingWound = CreateWound(BleedStatus.Bleeding);
        Mock<IWound> traumaControlledWound = CreateWound(BleedStatus.TraumaControlled, Difficulty.Easy);

        SelfCareAI.RequiredSelfCare result = SelfCareAI.DetermineRequiredSelfCare(
            new[] { bleedingWound.Object, traumaControlledWound.Object },
            true);

        Assert.AreEqual(SelfCareAI.RequiredSelfCare.Bind, result);
    }

    [TestMethod]
    public void SelfCareAI_DetermineRequiredSelfCare_RequiresSuturingCapability()
    {
        Mock<IWound> traumaControlledWound = CreateWound(BleedStatus.TraumaControlled, Difficulty.Easy);

        SelfCareAI.RequiredSelfCare withoutTools = SelfCareAI.DetermineRequiredSelfCare(
            new[] { traumaControlledWound.Object },
            false);
        SelfCareAI.RequiredSelfCare withTools = SelfCareAI.DetermineRequiredSelfCare(
            new[] { traumaControlledWound.Object },
            true);

        Assert.AreEqual(SelfCareAI.RequiredSelfCare.None, withoutTools);
        Assert.AreEqual(SelfCareAI.RequiredSelfCare.Suture, withTools);
    }

    [TestMethod]
    public void SelfCareAI_RoomHasHostileNpcs_IgnoresPausedAggressiveNpcs()
    {
        Mock<ICharacter> self = new();
        Mock<INPC> pausedAggressiveNpc = CreateAggressiveNpc(paused: true);
        Mock<IRoom> room = new();
        room.SetupGet(x => x.Characters).Returns(new ICharacter[] { self.Object, pausedAggressiveNpc.Object });

        bool hasHostiles = SelfCareAI.RoomHasHostileNpcs(room.Object, self.Object);

        Assert.IsFalse(hasHostiles);
    }

    [TestMethod]
    public void SelfCareAI_RoomHasHostileNpcs_DetectsActiveAggressiveNpcs()
    {
        Mock<ICharacter> self = new();
        Mock<INPC> aggressiveNpc = CreateAggressiveNpc(paused: false);
        Mock<IRoom> room = new();
        room.SetupGet(x => x.Characters).Returns(new ICharacter[] { self.Object, aggressiveNpc.Object });

        bool hasHostiles = SelfCareAI.RoomHasHostileNpcs(room.Object, self.Object);

        Assert.IsTrue(hasHostiles);
    }

    [TestMethod]
    public void SelfCareAI_GetSafeExitForSelfCare_SelectsSafeReachableDestination()
    {
        Mock<ICharacter> self = new();
        Mock<IRoom> currentRoom = new();
        Mock<IRoom> hostileDestination = new();
        Mock<IRoom> safeDestination = new();
        Mock<IRoomExit> hostileExit = new();
        Mock<IRoomExit> safeExit = new();

        Mock<INPC> hostileNpc = CreateAggressiveNpc(paused: false);

        hostileDestination.SetupGet(x => x.Characters).Returns(new ICharacter[] { hostileNpc.Object });
        safeDestination.SetupGet(x => x.Characters).Returns(Array.Empty<ICharacter>());

        hostileExit.SetupGet(x => x.Destination).Returns(hostileDestination.Object);
        safeExit.SetupGet(x => x.Destination).Returns(safeDestination.Object);

        currentRoom.Setup(x => x.ExitsFor(self.Object, true)).Returns(new[] { hostileExit.Object, safeExit.Object });
        self.SetupGet(x => x.Location).Returns(currentRoom.Object);
        self.Setup(x => x.CanMove(hostileExit.Object, It.IsAny<CanMoveFlags>())).Returns(new CanMoveResponse
        {
            Result = false,
            ErrorMessage = "blocked",
            WouldBeAbleToCross = null,
            HighestMovingPositionState = null,
            FastestMoveSpeed = null
        });
        self.Setup(x => x.CanMove(safeExit.Object, It.IsAny<CanMoveFlags>())).Returns(CanMoveResponse.True);

        IRoomExit? chosenExit = SelfCareAI.GetSafeExitForSelfCare(self.Object);

        Assert.AreSame(safeExit.Object, chosenExit);
    }

    private static IArenaParticipant MockParticipant(ICharacter character, int sideIndex)
    {
        Mock<IArenaParticipant> participant = new();
        participant.SetupGet(x => x.Character).Returns(character);
        participant.SetupGet(x => x.ActiveCharacter).Returns(character);
        participant.SetupGet(x => x.CharacterId).Returns(character.Id);
        participant.SetupGet(x => x.SideIndex).Returns(sideIndex);
        return participant.Object;
    }

    private static Mock<IWound> CreateWound(BleedStatus bleedStatus, Difficulty closeDifficulty = Difficulty.Impossible)
    {
        Mock<IWound> wound = new();
        wound.SetupGet(x => x.BleedStatus).Returns(bleedStatus);
        wound.Setup(x => x.CanBeTreated(TreatmentType.Close)).Returns(closeDifficulty);
        return wound;
    }

    private static Mock<INPC> CreateAggressiveNpc(bool paused)
    {
        Mock<IArtificialIntelligence> aggressiveAi = new();
        aggressiveAi.SetupGet(x => x.CountsAsAggressive).Returns(true);

        Mock<INPC> npc = new();
        npc.SetupGet(x => x.State).Returns(CharacterState.Able);
        npc.SetupGet(x => x.AIs).Returns(new[] { aggressiveAi.Object });
        npc.Setup(x => x.AffectedBy<IPauseAIEffect>()).Returns(paused);
        return npc;
    }
}
