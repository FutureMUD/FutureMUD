#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Effects;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.PerceptionEngine;
using MudSharp.PerceptionEngine.Lists;
using MudSharp.RPG.Checks;
using MudSharp.Work.Crafts;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp_Unit_Tests;

[TestClass]
public class CraftToolUsageTests
{
	[TestMethod]
	public void Reservations_DetectOverlappingGroupsAndSingleItemsInEitherOrder()
	{
		var jug = Mock.Of<IGameItem>(x => x.Id == 14);
		var fruit = Mock.Of<IGameItem>(x => x.Id == 15);
		var flour = Mock.Of<IGameItem>(x => x.Id == 16);
		var pair = new PerceivableGroup([fruit, jug]);
		var another = new PerceivableGroup([flour, jug]);
		Assert.IsTrue(Craft.InputsOverlap(pair, jug));
		Assert.IsTrue(Craft.InputsOverlap(jug, pair));
		Assert.IsTrue(Craft.InputsOverlap(pair, another));
		Assert.IsTrue(Craft.InputsOverlap(pair, Mock.Of<IGameItem>(x => x.Id == 14)));
		Assert.IsFalse(Craft.InputsOverlap(pair, new PerceivableGroup([flour])));
	}

	[TestMethod]
	public void IngredientPickup_OnlyHonoursTheCurrentJobsOwnReservation()
	{
		var task = Guid.NewGuid();
		var ingredient = new Mock<IGameItem>();
		ingredient.Setup(x => x.CanGet(ItemCanGetIgnore.None)).Returns(ItemGetResponse.NoGetEffect);
		var effects = new List<INoGetEffect>();
		ingredient.Setup(x => x.EffectsOfType<INoGetEffect>(null)).Returns(effects);
		Assert.IsFalse(Craft.CanTakeIngredient(ingredient.Object, task));
		effects.Add(new EmploymentCraftResourceReservationEffect(ingredient.Object, task, Guid.NewGuid(),
			"Press fruit", "jug", DateTimeOffset.UtcNow.AddMinutes(5)));
		Assert.IsTrue(Craft.CanTakeIngredient(ingredient.Object, task));
		Assert.IsFalse(Craft.CanTakeIngredient(ingredient.Object, null));
		Assert.IsFalse(Craft.CanTakeIngredient(ingredient.Object, Guid.NewGuid()));
		effects.Add(Mock.Of<INoGetEffect>());
		Assert.IsFalse(Craft.CanTakeIngredient(ingredient.Object, task));
	}
    [TestMethod]
    public void PhaseLengths_InvalidPersistedDuration_ReturnsZeroInsteadOfThrowing()
    {
        var craft = BuildCraftWithPhase(double.PositiveInfinity);

        Assert.AreEqual(TimeSpan.Zero, craft.PhaseLengths.Single());
    }

    [TestMethod]
    public void HandleCraftPhase_ToolUsedInMultiplePhases_UsesToolEachPhase()
    {
        Mock<IUneditableAll<ITag>> tags = new();
        tags.Setup(x => x.Get(It.IsAny<long>())).Returns((ITag)null!);

        Mock<IUneditableAll<ITraitDefinition>> traits = new();
        traits.Setup(x => x.Get(It.IsAny<long>())).Returns((ITraitDefinition)null!);

        Mock<IUneditableAll<IFutureProg>> progs = new();
        progs.Setup(x => x.Get(It.IsAny<long>())).Returns((IFutureProg)null!);

        Mock<IFuturemud> gameworld = new();
        gameworld.SetupGet(x => x.Tags).Returns(tags.Object);
        gameworld.SetupGet(x => x.Traits).Returns(traits.Object);
        gameworld.SetupGet(x => x.FutureProgs).Returns(progs.Object);
        gameworld.Setup(x => x.DebugMessage(It.IsAny<string>()));

        Mock<IToolItem> toolItemComponent = new();
        toolItemComponent.Setup(x => x.CanUseTool(It.IsAny<ITag>(), It.IsAny<TimeSpan>())).Returns(true);

        Mock<IGameItemProto> proto = new();
        proto.SetupGet(x => x.Id).Returns(1L);

        Mock<IGameItem> toolItem = new();
        toolItem.SetupProperty(x => x.Condition, 1.0);
		toolItem.SetupGet(x => x.Quality).Returns(ItemQuality.Excellent);
        toolItem.SetupGet(x => x.Prototype).Returns(proto.Object);
        toolItem.SetupGet(x => x.ContainedIn).Returns((IGameItem)null!);
        toolItem.SetupGet(x => x.InInventoryOf).Returns((IBody)null!);
        toolItem.Setup(x => x.IsA(It.IsAny<ITag>())).Returns(true);
        toolItem.Setup(x => x.GetItemType<IToolItem>()).Returns(toolItemComponent.Object);

        Mock<IRoom> room = new();
        room.SetupGet(x => x.GameItems).Returns(new List<IGameItem> { toolItem.Object });
        room.Setup(x => x.LayerGameItems(It.IsAny<RoomLayer>())).Returns(new List<IGameItem> { toolItem.Object });

        Mock<IBody> body = new();
        body.SetupGet(x => x.WieldLocs).Returns(Array.Empty<IWield>());
        body.SetupGet(x => x.HoldLocs).Returns(Array.Empty<IGrab>());
        body.SetupGet(x => x.WornItems).Returns(Array.Empty<IGameItem>());
        body.SetupGet(x => x.WieldedItems).Returns(Array.Empty<IGameItem>());
        body.SetupGet(x => x.HeldItems).Returns(Array.Empty<IGameItem>());
        body.SetupGet(x => x.DirectItems).Returns(Array.Empty<IGameItem>());

        Mock<IOutputHandler> outputHandler = new();
        outputHandler.Setup(x => x.Send(It.IsAny<IOutput>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);

        Mock<ICharacter> character = new();
        character.SetupGet(x => x.Body).Returns(body.Object);
        character.SetupGet(x => x.Location).Returns(room.Object);
        character.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
        character.SetupGet(x => x.OutputHandler).Returns(outputHandler.Object);
        character.Setup(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()));
        character.Setup(x => x.AddEffect(It.IsAny<IEffect>()));
        character.Setup(x => x.RemoveAllEffects(It.IsAny<Predicate<IEffect>>(), It.IsAny<bool>()));
        character.Setup(x => x.EffectsOfType<IInventoryPlanItemEffect>(It.IsAny<Predicate<IInventoryPlanItemEffect>>()))
                 .Returns(Array.Empty<IInventoryPlanItemEffect>());
        outputHandler.SetupGet(x => x.Perceiver).Returns(character.Object);

        MudSharp.Models.Craft craftModel = new()
        {
            Id = 1,
            RevisionNumber = 0,
            Name = "Test Craft",
            Blurb = "Test",
            ActionDescription = "crafting",
            Category = "test",
            Interruptable = false,
            ToolQualityWeighting = 1.0,
            InputQualityWeighting = 1.0,
            CheckQualityWeighting = 1.0,
            FreeSkillChecks = 0,
            FailThreshold = (int)Outcome.MinorFail,
            CheckDifficulty = (int)Difficulty.Normal,
            FailPhase = 1,
            QualityFormula = "5",
            ActiveCraftItemSdesc = "a craft",
            IsPracticalCheck = true,
            EditableItem = new MudSharp.Models.EditableItem
            {
                RevisionNumber = 0,
                RevisionStatus = (int)RevisionStatus.Current,
                BuilderAccountId = 1,
                BuilderDate = DateTime.UtcNow,
                BuilderComment = string.Empty,
                ReviewerComment = string.Empty
            }
        };

        craftModel.CraftPhases.Add(new MudSharp.Models.CraftPhase
        {
            PhaseNumber = 1,
            PhaseLengthInSeconds = 5.0,
            Echo = "Phase 1",
            FailEcho = "Fail 1",
            ExertionLevel = 0,
            StaminaUsage = 0.0
        });

        craftModel.CraftPhases.Add(new MudSharp.Models.CraftPhase
        {
            PhaseNumber = 2,
            PhaseLengthInSeconds = 5.0,
            Echo = "Phase 2",
            FailEcho = "Fail 2",
            ExertionLevel = 0,
            StaminaUsage = 0.0
        });

        craftModel.CraftTools.Add(new MudSharp.Models.CraftTool
        {
            Id = 1,
            ToolType = "SimpleTool",
            Definition = "<Definition><TargetItemId>1</TargetItemId></Definition>",
            DesiredState = (int)DesiredItemState.InRoom,
            ToolQualityWeight = 1.0,
            UseToolDuration = true,
            OriginalAdditionTime = DateTime.UtcNow,
            CraftId = craftModel.Id,
            CraftRevisionNumber = craftModel.RevisionNumber
        });

        Craft craft = new(craftModel, gameworld.Object)
        {
            QualityFormula = null
        };

        Mock<IActiveCraftGameItemComponent> craftComponent = new();
        craftComponent.SetupProperty(x => x.HasFailed, false);
        craftComponent.SetupProperty(x => x.Phase, 1);
        craftComponent.SetupProperty(x => x.QualityCheckOutcome, Outcome.MajorPass);
        craftComponent.SetupGet(x => x.ConsumedInputs).Returns(new Dictionary<ICraftInput, (IPerceivable Input, ICraftInputData Data)>());
        craftComponent.SetupGet(x => x.ProducedProducts).Returns(new Dictionary<ICraftProduct, ICraftProductData>());
        craftComponent.SetupGet(x => x.UsedToolQualities).Returns(new Dictionary<ICraftTool, (ItemQuality Quality, double Weight)>());
        craftComponent.SetupGet(x => x.Craft).Returns(craft);

        Mock<IActiveCraftEffect> effect = new();
        effect.SetupProperty(x => x.NextPhaseDuration);

        Assert.IsTrue(craft.HandleCraftPhase(character.Object, effect.Object, craftComponent.Object, 1));
        craftComponent.Object.Phase = 2;
        Assert.IsTrue(craft.HandleCraftPhase(character.Object, effect.Object, craftComponent.Object, 2));

        toolItemComponent.Verify(x => x.UseTool(null!, It.IsAny<TimeSpan>()), Times.Exactly(2));
		Assert.AreEqual((ItemQuality.Excellent, 1.0), craftComponent.Object.UsedToolQualities.Values.Single());
    }

    private static Craft BuildCraftWithPhase(double phaseLengthInSeconds)
    {
        Mock<IUneditableAll<ITag>> tags = new();
        tags.Setup(x => x.Get(It.IsAny<long>())).Returns((ITag)null!);
        Mock<IUneditableAll<ITraitDefinition>> traits = new();
        traits.Setup(x => x.Get(It.IsAny<long>())).Returns((ITraitDefinition)null!);
        Mock<IUneditableAll<IFutureProg>> progs = new();
        progs.Setup(x => x.Get(It.IsAny<long>())).Returns((IFutureProg)null!);
        Mock<IFuturemud> gameworld = new();
        gameworld.SetupGet(x => x.Tags).Returns(tags.Object);
        gameworld.SetupGet(x => x.Traits).Returns(traits.Object);
        gameworld.SetupGet(x => x.FutureProgs).Returns(progs.Object);
        gameworld.Setup(x => x.DebugMessage(It.IsAny<string>()));

        MudSharp.Models.Craft craftModel = new()
        {
            Id = 1,
            RevisionNumber = 0,
            Name = "Invalid Phase Craft",
            Blurb = "Test",
            ActionDescription = "crafting",
            Category = "test",
            Interruptable = false,
            ToolQualityWeighting = 1.0,
            InputQualityWeighting = 1.0,
            CheckQualityWeighting = 1.0,
            FreeSkillChecks = 0,
            FailThreshold = (int)Outcome.MinorFail,
            CheckDifficulty = (int)Difficulty.Normal,
            FailPhase = 1,
            QualityFormula = "5",
            ActiveCraftItemSdesc = "a craft",
            IsPracticalCheck = true,
            EditableItem = new MudSharp.Models.EditableItem
            {
                RevisionNumber = 0,
                RevisionStatus = (int)RevisionStatus.Current,
                BuilderAccountId = 1,
                BuilderDate = DateTime.UtcNow,
                BuilderComment = string.Empty,
                ReviewerComment = string.Empty
            }
        };
        craftModel.CraftPhases.Add(new MudSharp.Models.CraftPhase
        {
            PhaseNumber = 1,
            PhaseLengthInSeconds = phaseLengthInSeconds,
            Echo = "Phase 1",
            FailEcho = "Fail 1",
            ExertionLevel = 0,
            StaminaUsage = 0.0
        });

        return new Craft(craftModel, gameworld.Object)
        {
            QualityFormula = null
        };
    }

    [TestMethod]
    public void HandleCraftPhase_TagToolUsedInTwoPhases_ReducesToolConditionEachPhase()
    {
        Mock<ITag> toolTag = new();
        toolTag.Setup(x => x.IsA(It.IsAny<ITag>())).Returns(true);

        Mock<IUneditableAll<ITag>> tags = new();
        tags.Setup(x => x.Get(1L)).Returns(toolTag.Object);
        tags.Setup(x => x.Get(It.Is<long>(id => id != 1L))).Returns((ITag)null!);

        Mock<IUneditableAll<ITraitDefinition>> traits = new();
        traits.Setup(x => x.Get(It.IsAny<long>())).Returns((ITraitDefinition)null!);

        Mock<IUneditableAll<IFutureProg>> progs = new();
        progs.Setup(x => x.Get(It.IsAny<long>())).Returns((IFutureProg)null!);

        Mock<IFuturemud> gameworld = new();
        gameworld.SetupGet(x => x.Tags).Returns(tags.Object);
        gameworld.SetupGet(x => x.Traits).Returns(traits.Object);
        gameworld.SetupGet(x => x.FutureProgs).Returns(progs.Object);
        gameworld.Setup(x => x.DebugMessage(It.IsAny<string>()));

        Mock<IToolItem> toolItemComponent = new();
        toolItemComponent.Setup(x => x.CanUseTool(It.IsAny<ITag>(), It.IsAny<TimeSpan>())).Returns(true);
        toolItemComponent.Setup(x => x.CountAsTool(toolTag.Object)).Returns(true);
        toolItemComponent.Setup(x => x.ToolTimeMultiplier(toolTag.Object)).Returns(0.8);

        Mock<IGameItemProto> proto = new();
        proto.SetupGet(x => x.Id).Returns(1L);

        Mock<IGameItem> toolItem = new();
        toolItem.SetupProperty(x => x.Condition, 1.0);
		toolItem.SetupGet(x => x.Quality).Returns(ItemQuality.Excellent);
        toolItem.SetupGet(x => x.Prototype).Returns(proto.Object);
        toolItem.SetupGet(x => x.ContainedIn).Returns((IGameItem)null!);
        toolItem.SetupGet(x => x.InInventoryOf).Returns((IBody)null!);
        toolItem.Setup(x => x.IsA(It.IsAny<ITag>())).Returns(true);
        toolItem.Setup(x => x.GetItemType<IToolItem>()).Returns(toolItemComponent.Object);

        toolItemComponent
            .Setup(x => x.UseTool(toolTag.Object, It.IsAny<TimeSpan>()))
            .Callback<ITag, TimeSpan>((_, usage) => { toolItem.Object.Condition -= usage.TotalSeconds / 60.0; });

        Mock<IRoom> room = new();
        room.SetupGet(x => x.GameItems).Returns(new List<IGameItem> { toolItem.Object });
        room.Setup(x => x.LayerGameItems(It.IsAny<RoomLayer>())).Returns(new List<IGameItem> { toolItem.Object });

        Mock<IBody> body = new();
        body.SetupGet(x => x.WieldLocs).Returns(Array.Empty<IWield>());
        body.SetupGet(x => x.HoldLocs).Returns(Array.Empty<IGrab>());
        body.SetupGet(x => x.WornItems).Returns(Array.Empty<IGameItem>());
        body.SetupGet(x => x.WieldedItems).Returns(Array.Empty<IGameItem>());
        body.SetupGet(x => x.HeldItems).Returns(Array.Empty<IGameItem>());
        body.SetupGet(x => x.DirectItems).Returns(Array.Empty<IGameItem>());

        Mock<IOutputHandler> outputHandler = new();
        outputHandler.Setup(x => x.Send(It.IsAny<IOutput>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(true);

        Mock<ICharacter> character = new();
        character.SetupGet(x => x.Body).Returns(body.Object);
        character.SetupGet(x => x.Location).Returns(room.Object);
        character.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
        character.SetupGet(x => x.OutputHandler).Returns(outputHandler.Object);
        character.Setup(x => x.AddEffect(It.IsAny<IEffect>(), It.IsAny<TimeSpan>()));
        character.Setup(x => x.AddEffect(It.IsAny<IEffect>()));
        character.Setup(x => x.RemoveAllEffects(It.IsAny<Predicate<IEffect>>(), It.IsAny<bool>()));
        character.Setup(x => x.EffectsOfType<IInventoryPlanItemEffect>(It.IsAny<Predicate<IInventoryPlanItemEffect>>()))
                 .Returns(Array.Empty<IInventoryPlanItemEffect>());
        outputHandler.SetupGet(x => x.Perceiver).Returns(character.Object);

        MudSharp.Models.Craft craftModel = new()
        {
            Id = 1,
            RevisionNumber = 0,
            Name = "Test Craft",
            Blurb = "Test",
            ActionDescription = "crafting",
            Category = "test",
            Interruptable = false,
            ToolQualityWeighting = 1.0,
            InputQualityWeighting = 1.0,
            CheckQualityWeighting = 1.0,
            FreeSkillChecks = 0,
            FailThreshold = (int)Outcome.MinorFail,
            CheckDifficulty = (int)Difficulty.Normal,
            FailPhase = 1,
            QualityFormula = "5",
            ActiveCraftItemSdesc = "a craft",
            IsPracticalCheck = true,
            EditableItem = new MudSharp.Models.EditableItem
            {
                RevisionNumber = 0,
                RevisionStatus = (int)RevisionStatus.Current,
                BuilderAccountId = 1,
                BuilderDate = DateTime.UtcNow,
                BuilderComment = string.Empty,
                ReviewerComment = string.Empty
            }
        };

        craftModel.CraftPhases.Add(new MudSharp.Models.CraftPhase
        {
            PhaseNumber = 1,
            PhaseLengthInSeconds = 5.0,
            Echo = "Phase 1 uses $t1",
            FailEcho = "Fail 1",
            ExertionLevel = 0,
            StaminaUsage = 0.0
        });

        craftModel.CraftPhases.Add(new MudSharp.Models.CraftPhase
        {
            PhaseNumber = 2,
            PhaseLengthInSeconds = 5.0,
            Echo = "Phase 2 uses $t1",
            FailEcho = "Fail 2",
            ExertionLevel = 0,
            StaminaUsage = 0.0
        });

        craftModel.CraftTools.Add(new MudSharp.Models.CraftTool
        {
            Id = 1,
            ToolType = "TagTool",
            Definition = "<Definition><TargetItemTag>1</TargetItemTag></Definition>",
            DesiredState = (int)DesiredItemState.InRoom,
            ToolQualityWeight = 1.0,
            UseToolDuration = true,
            OriginalAdditionTime = DateTime.UtcNow,
            CraftId = craftModel.Id,
            CraftRevisionNumber = craftModel.RevisionNumber
        });

        Craft craft = new(craftModel, gameworld.Object)
        {
            QualityFormula = null
        };

        Mock<IActiveCraftGameItemComponent> craftComponent = new();
        craftComponent.SetupProperty(x => x.HasFailed, false);
        craftComponent.SetupProperty(x => x.Phase, 1);
        craftComponent.SetupProperty(x => x.QualityCheckOutcome, Outcome.MajorPass);
        craftComponent.SetupGet(x => x.ConsumedInputs).Returns(new Dictionary<ICraftInput, (IPerceivable Input, ICraftInputData Data)>());
        craftComponent.SetupGet(x => x.ProducedProducts).Returns(new Dictionary<ICraftProduct, ICraftProductData>());
        craftComponent.SetupGet(x => x.UsedToolQualities).Returns(new Dictionary<ICraftTool, (ItemQuality Quality, double Weight)>());
        craftComponent.SetupGet(x => x.Craft).Returns(craft);

        Mock<IActiveCraftEffect> effect = new();
        effect.SetupProperty(x => x.NextPhaseDuration);

		// Both phases need four seconds after the speed modifier. A five-second
		// tool can complete one phase, but cannot be reserved for the entire run.
		toolItemComponent.Setup(x => x.CanUseTool(toolTag.Object, It.IsAny<TimeSpan>()))
			.Returns((ITag _, TimeSpan duration) => duration.TotalSeconds <= 5);
		var shortTool = craft.CreateResourceReservation(character.Object, craftComponent.Object);
		Assert.IsFalse(shortTool.Success);
		StringAssert.Contains(shortTool.Error, "durability");
		Assert.AreEqual(1.0, toolItem.Object.Condition);
		toolItemComponent.Verify(x => x.UseTool(It.IsAny<ITag>(), It.IsAny<TimeSpan>()), Times.Never);
		toolItemComponent.Setup(x => x.CanUseTool(toolTag.Object, It.IsAny<TimeSpan>())).Returns(true);

        Assert.IsTrue(craft.HandleCraftPhase(character.Object, effect.Object, craftComponent.Object, 1));
        Assert.AreEqual(1.0 - 4.0 / 60.0, toolItem.Object.Condition, 0.000001);

        craftComponent.Object.Phase = 2;
        Assert.IsTrue(craft.HandleCraftPhase(character.Object, effect.Object, craftComponent.Object, 2));
        Assert.AreEqual(1.0 - 8.0 / 60.0, toolItem.Object.Condition, 0.000001);

        toolItemComponent.Verify(
            x => x.UseTool(toolTag.Object, It.Is<TimeSpan>(ts => Math.Abs(ts.TotalSeconds - 4.0) < 0.001)),
            Times.Exactly(2));
    }
}
