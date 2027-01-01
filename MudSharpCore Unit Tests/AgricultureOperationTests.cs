using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Body;
using MudSharp.Celestial;
using MudSharp.Character;
using MudSharp.Character.Heritage;
using MudSharp.Climate;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Magic;
using MudSharp.Magic.Environment;
using MudSharp.RPG.Influences;
using MudSharp.Work.Agriculture;
using MudSharp.Work.Crafts;
using MudSharp.Work.Crafts.Inputs;
using MudSharp.Economy.Property;
using MudSharp.NPC.Templates;
using MudSharp.NPC;
using MudSharp.Effects.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;

#nullable enable

namespace MudSharp_Unit_Tests;

[TestClass]
public class AgricultureOperationTests
{
	[TestMethod]
	public void Field_NativeEnvironmentalScores_NotifyOnlyActualRelevantChanges()
	{
		var gameworld = BuildFieldGameworld(enabled: true);
		var environment = new Mock<IEnvironmentalMagicService>();
		gameworld.SetupGet(x => x.EnvironmentalMagic).Returns(environment.Object);
		var field = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Fallow);

		field.Condition = 50;
		field.SetScore(AgricultureScoreType.Pasture, 50);
		field.AdjustScore(AgricultureScoreType.Moisture, 1);
		environment.VerifyNoOtherCalls();

		field.SetScore(AgricultureScoreType.Pasture, 60);
		environment.Verify(x => x.MarkDirty(field.Room, EnvironmentalMagicDirtyReason.Agriculture), Times.Once);
		field.Condition = 0;
		field.Condition = 0;
		environment.Verify(x => x.MarkDirty(field.Room, EnvironmentalMagicDirtyReason.Agriculture), Times.Exactly(2));
	}

	[TestMethod]
	public void Field_DailyTick_CoalescesChangedCropInputsIntoOneNotification()
	{
		var gameworld = BuildFieldGameworld(enabled: true);
		var environment = new Mock<IEnvironmentalMagicService>();
		gameworld.SetupGet(x => x.EnvironmentalMagic).Returns(environment.Object);
		var field = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Crop, withCrop: true);

		field.DailyTick();

		Assert.AreEqual(51, field.CropHealth);
		environment.Verify(x => x.MarkDirty(field.Room, EnvironmentalMagicDirtyReason.Agriculture), Times.Once);
	}

	[TestMethod]
	public void InfluenceRestrictedSowing_HoldsBeforePlantingAndChecksTheFieldAgainAtCompletion()
	{
		var world = BuildFieldGameworld(enabled: true);
		var field = BuildFieldWithCustomScore(world.Object, 50, AgricultureFieldUse.Fallow);
		var crop = world.Object.AgricultureCropDefinitions.Get(1);
		var sow = BuildOperation(AgricultureOperationType.Sow, AgricultureFieldUse.Fallow,
			AgricultureFieldUse.Crop, AgricultureTargetType.Crop, gameworldOverride: world.Object);
		var worker = Mock.Of<ICharacter>(x => x.Location == field.Room);
		var gate = new Mock<IInfluenceService>();
		var checks = new List<InfluenceWork>();
		var allowed = false;
		gate.Setup(x => x.CheckWork(It.IsAny<InfluenceWork>())).Returns((InfluenceWork work) =>
		{
			checks.Add(work);
			return allowed ? InfluenceCheck.Pass : InfluenceCheck.Refuse("The roots would blacken.");
		});
		world.SetupGet(x => x.Influences).Returns(gate.Object);

		Assert.IsFalse(field.CanBeginOperation(worker, sow, crop, out var refusal));
		Assert.AreEqual("The roots would blacken.", refusal);
		allowed = true;
		Assert.IsTrue(field.CanBeginOperation(worker, sow, crop, out _));
		allowed = false;
		Assert.IsFalse(field.ApplyOperation(sow, crop, worker, false, out refusal));
		Assert.AreEqual("The roots would blacken.", refusal);
		Assert.AreEqual(AgricultureFieldUse.Fallow, field.CurrentUse);
		allowed = true;
		Assert.IsTrue(field.ApplyOperation(sow, crop, worker, false, out var result), result);
		Assert.AreEqual(AgricultureFieldUse.Crop, field.CurrentUse);
		CollectionAssert.AreEqual(new[] { true, true, false, false }, checks.Select(x => x.Starting).ToArray());
		Assert.IsTrue(checks.All(x => x.Kind == InfluenceWorkKind.Agriculture && x.Site == field.Room &&
			x.DefinitionId == (long)AgricultureOperationType.Sow));
	}

	[TestMethod]
	public void Field_Operation_CoalescesNativeScoreChangesAndIgnoresNoOp()
	{
		var gameworld = BuildFieldGameworld(enabled: true);
		var environment = new Mock<IEnvironmentalMagicService>();
		gameworld.SetupGet(x => x.EnvironmentalMagic).Returns(environment.Object);
		var field = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Fallow);
		var change = BuildOperation(AgricultureOperationType.Improve, AgricultureFieldUse.Fallow,
			AgricultureFieldUse.Fallow, scoreDeltas: [(AgricultureScoreType.Pasture, 3), (AgricultureScoreType.Condition, -2)],
			gameworldOverride: gameworld.Object);
		var noChange = BuildOperation(AgricultureOperationType.Improve, AgricultureFieldUse.Fallow,
			AgricultureFieldUse.Fallow, gameworldOverride: gameworld.Object);

		Assert.IsTrue(field.ApplyOperation(change, null, null!, false, out _));
		Assert.AreEqual(53, field.Pasture);
		Assert.AreEqual(48, field.Condition);
		environment.Verify(x => x.MarkDirty(field.Room, EnvironmentalMagicDirtyReason.Agriculture), Times.Once);
		Assert.IsTrue(field.ApplyOperation(noChange, null, null!, false, out _));
		environment.Verify(x => x.MarkDirty(field.Room, EnvironmentalMagicDirtyReason.Agriculture), Times.Once);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void Field_ConsumeYield_NotifiesOnlySuccessfulNonZeroDebits(bool woodland)
	{
		var gameworld = BuildFieldGameworld(enabled: true);
		var environment = new Mock<IEnvironmentalMagicService>();
		gameworld.SetupGet(x => x.EnvironmentalMagic).Returns(environment.Object);
		var woodlandDefinition = new Mock<IAgricultureWoodlandDefinition>();
		woodlandDefinition.SetupGet(x => x.Id).Returns(1L);
		var woodlands = new All<IAgricultureWoodlandDefinition>();
		woodlands.Add(woodlandDefinition.Object);
		gameworld.SetupGet(x => x.AgricultureWoodlandDefinitions).Returns(woodlands);
		var field = woodland
			? new AgricultureField(new MudSharp.Models.AgricultureField
			{
				Id = 1,
				RoomId = 1,
				ProfileId = 1,
				CurrentUse = (int)AgricultureFieldUse.Woodland,
				Definition = "<Field />",
				AgricultureFieldWoodland = new MudSharp.Models.AgricultureFieldWoodland
				{
					WoodlandDefinitionId = 1,
					Health = 50,
					YieldPotential = 50,
					Definition = "<Woodland />"
				}
			}, gameworld.Object)
			: BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Crop, withCrop: true);

		Assert.IsTrue(woodland ? field.ConsumeWoodlandYield(0, out _) : field.ConsumeCropYield(0, out _));
		Assert.IsFalse(woodland ? field.ConsumeWoodlandYield(51, out _) : field.ConsumeCropYield(51, out _));
		environment.VerifyNoOtherCalls();
		Assert.IsTrue(woodland ? field.ConsumeWoodlandYield(1, out _) : field.ConsumeCropYield(1, out _));
		Assert.AreEqual(49, woodland ? field.WoodlandYieldPotential : field.CropYieldPotential);
		environment.Verify(x => x.MarkDirty(field.Room, EnvironmentalMagicDirtyReason.Agriculture), Times.Once);
	}

	[TestMethod]
	public void CustomScoreTypes_DisabledSlotsDoNotAppearAsActiveScores()
	{
		var gameworld = BuildGameworldWithCustomScore(enabled: false);

		var scores = AgricultureScoreTypeExtensions.ActiveScoreTypes(gameworld.Object).ToList();

		Assert.IsFalse(scores.Contains(AgricultureScoreType.Custom1));
		Assert.IsTrue(scores.Contains(AgricultureScoreType.Moisture));
	}

	[TestMethod]
	public void CustomScoreTypes_EnabledSlotsParseBySlotAndConfiguredName()
	{
		var gameworld = BuildGameworldWithCustomScore(enabled: true, name: "Mana Saturation");

		Assert.IsTrue(AgricultureScoreTypeExtensions.TryParseScoreType("custom1", gameworld.Object, out var slot));
		Assert.AreEqual(AgricultureScoreType.Custom1, slot);
		Assert.IsTrue(AgricultureScoreTypeExtensions.TryParseScoreType("Mana Saturation", gameworld.Object, out var named));
		Assert.AreEqual(AgricultureScoreType.Custom1, named);
		Assert.AreEqual("Mana Saturation", AgricultureScoreType.Custom1.DescribeFor(gameworld.Object));
	}

	[TestMethod]
	public void CustomScoreTypes_HarmfulDirectionMakesNegativeOperationDeltaBeneficial()
	{
		var gameworld = BuildFieldGameworld(enabled: true, higherIsGood: false);
		var neutralField = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Fallow);
		var skilledField = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Fallow);
		var operation = BuildOperation(AgricultureOperationType.Improve, AgricultureFieldUse.Fallow,
			AgricultureFieldUse.Fallow, scoreDeltas: [(AgricultureScoreType.Custom1, -10)], gameworldOverride: gameworld.Object);

		neutralField.ApplyOperation(operation, null, null!, false, AgricultureWorkOutcome.Neutral, out _);
		skilledField.ApplyOperation(operation, null, null!, false,
			AgricultureWorkOutcome.FromSkill(800.0, 10.0, 0.0, 0.0), out _);

		Assert.IsTrue(skilledField.Score(AgricultureScoreType.Custom1) < neutralField.Score(AgricultureScoreType.Custom1));
	}

	[TestMethod]
	public void CropDefinition_LoadsAndSavesCustomScoreRanges()
	{
		var crop = new AgricultureCropDefinition(new MudSharp.Models.AgricultureCropDefinition
		{
			Id = 1,
			Name = "Moonwheat",
			Description = "A test crop.",
			Category = "test",
			Definition = @"<Crop growthDays=""30"" harvestWindowDays=""5"" minMoisture=""10"" maxMoisture=""90"" minTemperature=""0"" maxTemperature=""40""><ScoreRanges><Score type=""Custom1"" min=""20"" max=""70"" /></ScoreRanges></Crop>"
		}, BuildGameworldWithCustomScore(enabled: true).Object);

		Assert.AreEqual(1, crop.ScoreRanges.Count);
		var range = crop.ScoreRanges.Single();
		Assert.AreEqual(AgricultureScoreType.Custom1, range.Score);
		Assert.AreEqual(20, range.Minimum);
		Assert.AreEqual(70, range.Maximum);
	}

	[TestMethod]
	public void CropDefinition_LoadsAndSavesPlantingWindows()
	{
		var crop = new AgricultureCropDefinition(new MudSharp.Models.AgricultureCropDefinition
		{
			Id = 1,
			Name = "Moonwheat",
			Description = "A test crop.",
			Category = "test",
			Definition = @"<Crop growthDays=""30"" harvestWindowDays=""5"" minMoisture=""10"" maxMoisture=""90"" minTemperature=""0"" maxTemperature=""40""><PlantingWindows><Window type=""group"" value=""Spring"" /><Window type=""season"" value=""Early Spring"" /></PlantingWindows></Crop>"
		}, BuildGameworldWithCustomScore(enabled: true).Object);

		Assert.AreEqual(2, crop.PlantingWindows.Count);
		Assert.IsTrue(crop.PlantingWindows.Any(x => x.Type == AgriculturePlantingWindowType.Group && x.Value == "Spring"));
		Assert.IsTrue(crop.PlantingWindows.Any(x => x.Type == AgriculturePlantingWindowType.Season && x.Value == "Early Spring"));

		var saveMethod = typeof(AgricultureCropDefinition).GetMethod("SaveDefinition",
			BindingFlags.Instance | BindingFlags.NonPublic);
		var saved = (XElement)saveMethod!.Invoke(crop, null)!;
		var windows = saved.Element("PlantingWindows")!.Elements("Window").ToList();
		Assert.AreEqual(2, windows.Count);
		Assert.IsTrue(windows.Any(x => x.Attribute("type")!.Value == "group" && x.Attribute("value")!.Value == "Spring"));
		Assert.IsTrue(windows.Any(x => x.Attribute("type")!.Value == "season" && x.Attribute("value")!.Value == "Early Spring"));
	}

	[TestMethod]
	public void CropDefinition_LoadsAndSavesPollinationMetadata()
	{
		var crop = new AgricultureCropDefinition(new MudSharp.Models.AgricultureCropDefinition
		{
			Id = 1,
			Name = "Moonmelon",
			Description = "A test crop.",
			Category = "test",
			Definition = @"<Crop growthDays=""30"" harvestWindowDays=""5"" minMoisture=""10"" maxMoisture=""90"" minTemperature=""0"" maxTemperature=""40""><Pollination dependency=""Required"" healthBonus=""1"" yieldBonus=""2"" /></Crop>"
		}, BuildGameworldWithCustomScore(enabled: true).Object);

		Assert.AreEqual(AgriculturePollinationDependency.Required, crop.PollinationDependency);
		Assert.AreEqual(1, crop.PollinationHealthBonus);
		Assert.AreEqual(2, crop.PollinationYieldBonus);

		var saveMethod = typeof(AgricultureCropDefinition).GetMethod("SaveDefinition",
			BindingFlags.Instance | BindingFlags.NonPublic);
		var saved = (XElement)saveMethod!.Invoke(crop, null)!;
		Assert.AreEqual("Required", saved.Element("Pollination")!.Attribute("dependency")!.Value);
		Assert.AreEqual("1", saved.Element("Pollination")!.Attribute("healthBonus")!.Value);
		Assert.AreEqual("2", saved.Element("Pollination")!.Attribute("yieldBonus")!.Value);
	}

	[TestMethod]
	public void HerdDefinition_LoadsAndSavesSecondaryOutputs()
	{
		var herd = new AgricultureHerdDefinition(new MudSharp.Models.AgricultureHerdDefinition
		{
			Id = 1,
			Name = "Test Herd",
			Description = "A test herd.",
			Definition = @"<Herd animalUnits=""1"" dailyGraze=""1"" maximumCondition=""100""><SecondaryOutputs><Commodity material=""milk"" weight=""3500"" tag=""Raw Milk"" /><Commodity material=""feces"" weight=""2500"" tag=""Manure Commodity"" /></SecondaryOutputs></Herd>"
		}, BuildGameworldWithCustomScore(enabled: true).Object);

		Assert.AreEqual(2, herd.SecondaryOutputs.Count);
		Assert.IsTrue(herd.SecondaryOutputs.Any(x =>
			x.MaterialName == "milk" &&
			x.BaseWeight == 3500 &&
			x.TagName == "Raw Milk"));

		var saveMethod = typeof(AgricultureHerdDefinition).GetMethod("SaveDefinition",
			BindingFlags.Instance | BindingFlags.NonPublic);
		var saved = (XElement)saveMethod!.Invoke(herd, null)!;
		var outputs = saved.Element("SecondaryOutputs")!.Elements("Commodity").ToArray();
		Assert.IsTrue(outputs.Any(x =>
			x.Attribute("material")!.Value == "milk" &&
			x.Attribute("tag")!.Value == "Raw Milk"));
		Assert.IsTrue(outputs.Any(x =>
			x.Attribute("material")!.Value == "feces" &&
			x.Attribute("tag")!.Value == "Manure Commodity"));
	}

	[TestMethod]
	public void WhyCannotApply_SowWithoutPlantingWindowsIsUnrestricted()
	{
		var gameworld = BuildFieldGameworld(enabled: false);
		var field = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Fallow);
		var operation = BuildOperation(AgricultureOperationType.Sow, AgricultureFieldUse.Fallow,
			AgricultureFieldUse.Crop, AgricultureTargetType.Crop, gameworldOverride: gameworld.Object);
		var crop = BuildCrop(false).Object;

		var reason = operation.WhyCannotApply(field, crop);

		Assert.AreEqual(string.Empty, reason);
	}

	[TestMethod]
	public void WhyCannotApply_SeasonGroupMatchAllowsSowing()
	{
		var gameworld = BuildFieldGameworld(enabled: false, season: BuildSeason("early_spring", "Early Spring", "Spring"));
		var field = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Fallow);
		var operation = BuildOperation(AgricultureOperationType.Sow, AgricultureFieldUse.Fallow,
			AgricultureFieldUse.Crop, AgricultureTargetType.Crop, gameworldOverride: gameworld.Object);
		var crop = BuildCrop(false, new AgriculturePlantingWindow(AgriculturePlantingWindowType.Group, "Spring")).Object;

		var reason = operation.WhyCannotApply(field, crop);

		Assert.AreEqual(string.Empty, reason);
	}

	[TestMethod]
	public void WhyCannotApply_SeasonGroupMismatchBlocksSowing()
	{
		var gameworld = BuildFieldGameworld(enabled: false, season: BuildSeason("mid_summer", "Midsummer", "Summer"));
		var field = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Fallow);
		var operation = BuildOperation(AgricultureOperationType.Sow, AgricultureFieldUse.Fallow,
			AgricultureFieldUse.Crop, AgricultureTargetType.Crop, gameworldOverride: gameworld.Object);
		var crop = BuildCrop(false, new AgriculturePlantingWindow(AgriculturePlantingWindowType.Group, "Spring")).Object;

		var reason = operation.WhyCannotApply(field, crop);

		StringAssert.Contains(reason, "Test Crop");
		StringAssert.Contains(reason, "group Spring");
	}

	[TestMethod]
	public void WhyCannotApply_ExactSeasonNameAndDisplayNameAllowSowing()
	{
		var gameworld = BuildFieldGameworld(enabled: false, season: BuildSeason("temperate_early_spring", "Early Spring", "Spring"));
		var field = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Fallow);
		var operation = BuildOperation(AgricultureOperationType.Sow, AgricultureFieldUse.Fallow,
			AgricultureFieldUse.Crop, AgricultureTargetType.Crop, gameworldOverride: gameworld.Object);
		var byName = BuildCrop(false, new AgriculturePlantingWindow(AgriculturePlantingWindowType.Season, "temperate_early_spring")).Object;
		var byDisplay = BuildCrop(false, new AgriculturePlantingWindow(AgriculturePlantingWindowType.Season, "Early Spring")).Object;

		Assert.AreEqual(string.Empty, operation.WhyCannotApply(field, byName));
		Assert.AreEqual(string.Empty, operation.WhyCannotApply(field, byDisplay));
	}

	[TestMethod]
	public void WhyCannotApply_StaticFallbackUsesCelestialYearFractionForSeasonGroups()
	{
		var gameworld = BuildFieldGameworld(enabled: false, celestialDay: 90.0);
		var field = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Fallow);
		var operation = BuildOperation(AgricultureOperationType.Sow, AgricultureFieldUse.Fallow,
			AgricultureFieldUse.Crop, AgricultureTargetType.Crop, gameworldOverride: gameworld.Object);
		var crop = BuildCrop(false, new AgriculturePlantingWindow(AgriculturePlantingWindowType.Group, "Spring")).Object;

		var reason = operation.WhyCannotApply(field, crop);

		Assert.AreEqual(string.Empty, reason);
	}

	[TestMethod]
	public void WhyCannotApply_StaticFallbackHandlesCrossYearWinterRange()
	{
		var gameworld = BuildFieldGameworld(enabled: false, celestialDay: 350.0);
		var field = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Fallow);
		var operation = BuildOperation(AgricultureOperationType.Sow, AgricultureFieldUse.Fallow,
			AgricultureFieldUse.Crop, AgricultureTargetType.Crop, gameworldOverride: gameworld.Object);
		var crop = BuildCrop(false, new AgriculturePlantingWindow(AgriculturePlantingWindowType.Group, "Winter")).Object;

		var reason = operation.WhyCannotApply(field, crop);

		Assert.AreEqual(string.Empty, reason);
	}

	[TestMethod]
	public void ApplyOperation_StartAndCompletionBothEnforcePlantingWindows()
	{
		var gameworld = BuildFieldGameworld(enabled: false, season: BuildSeason("mid_summer", "Midsummer", "Summer"));
		var field = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Fallow);
		var operation = BuildOperation(AgricultureOperationType.Sow, AgricultureFieldUse.Fallow,
			AgricultureFieldUse.Crop, AgricultureTargetType.Crop, gameworldOverride: gameworld.Object);
		var crop = BuildCrop(false, new AgriculturePlantingWindow(AgriculturePlantingWindowType.Group, "Spring")).Object;

		Assert.IsFalse(field.CanBeginOperation(null!, operation, crop, out var startReason));
		StringAssert.Contains(startReason, "group Spring");
		Assert.IsFalse(field.ApplyOperation(operation, crop, null!, false, out var completionReason));
		StringAssert.Contains(completionReason, "group Spring");
	}

	private static AgricultureFieldProfile PlotProfile(IFuturemud world, string limits, string uses = "Fallow,Crop") =>
		new(new MudSharp.Models.AgricultureFieldProfile
		{
			Id = 12, Name = "Test plot", Description = "Test limits",
			Definition = $"<Profile uses=\"{uses}\">{limits}</Profile>"
		}, world);

	[TestMethod]
	public void WateringLimit_CapsOnlyDeliberateWaterAndDoesNotDrainMoistBeds()
	{
		var game = BuildFieldGameworld(enabled: false);
		var field = BuildFieldWithCustomScore(game.Object, 50, AgricultureFieldUse.Fallow);
		var water = BuildOperation(AgricultureOperationType.Improve, AgricultureFieldUse.Fallow,
			AgricultureFieldUse.Fallow, scoreDeltas: [(AgricultureScoreType.Moisture, 45)],
			gameworldOverride: game.Object);
		field.Moisture = 50;
		Assert.IsTrue(field.ApplyOperation(water, null, null!, false, out _));
		Assert.AreEqual(95, field.Moisture);
		field.Profile = PlotProfile(game.Object, "<Plot wateringLimit='65'/>");
		Assert.IsTrue(field.ApplyOperation(water, null, null!, false, out _));
		Assert.AreEqual(95, field.Moisture);
		field.Moisture = 50;
		Assert.IsTrue(field.ApplyOperation(water, null, null!, false, out _));
		Assert.AreEqual(65, field.Moisture);
	}

	[TestMethod]
	public void PlotCalendar_UsesLocalSeasonsAtStartAndCompletionWithoutChangingOpenLand()
	{
		var season = BuildSeason("green", "Green", "Green");
		var game = BuildFieldGameworld(false, season: season);
		var seasons = new All<ISeason>();
		seasons.Add(season);
		game.SetupGet(x => x.Seasons).Returns(seasons);
		var field = BuildFieldWithCustomScore(game.Object, 50, AgricultureFieldUse.Fallow);
		var operation = BuildOperation(AgricultureOperationType.Sow, AgricultureFieldUse.Fallow,
			AgricultureFieldUse.Crop, AgricultureTargetType.Crop, gameworldOverride: game.Object);
		var crop = BuildCrop(false, new AgriculturePlantingWindow(AgriculturePlantingWindowType.Group, "Spring"));
		Assert.IsFalse(field.CanBeginOperation(null!, operation, crop.Object, out _));
		operation.BuildingSetPlotOnly(true);
		crop.SetupGet(x => x.PlantingWindows).Returns(Array.Empty<AgriculturePlantingWindow>());
		Assert.IsFalse(field.CanBeginOperation(null!, operation, crop.Object, out var restricted));
		StringAssert.Contains(restricted, "explicitly");
		field.Profile = PlotProfile(game.Object,
			"<Plot crops='1' operations='1' dryLoss='1'><Planting crop='1' seasons='1' /></Plot>");
		Assert.IsTrue(field.CanBeginOperation(null!, operation, crop.Object, out var reason), reason);
		var missing = BuildCrop(false);
		missing.SetupGet(x => x.Id).Returns(2);
		Assert.IsFalse(field.CanBeginOperation(null!, operation, missing.Object, out var wrong));
		StringAssert.Contains(wrong, "suitable");
		Mock.Get(field.Room).Setup(x => x.CurrentSeason(It.IsAny<IPerceiver>())).Returns(BuildSeason("cold", "Cold", "Winter"));
		Mock.Get(field.Room.CurrentSeason(null)!).SetupGet(x => x.Id).Returns(2);
		Assert.IsFalse(field.ApplyOperation(operation, crop.Object, null!, false, out reason));
		StringAssert.Contains(reason, "Green");
		Assert.IsNull(field.CurrentCrop);
		var start = field.Moisture;
		field.DailyTick();
		Assert.AreEqual(start - 1, field.Moisture);
	}

	[TestMethod]
	public void CropTick_CustomScoreOutsideRangeStressesCrop()
	{
		var gameworld = BuildFieldGameworld(enabled: true);
		var field = BuildFieldWithCustomScore(gameworld.Object, 10, AgricultureFieldUse.Crop, withCrop: true);

		field.DailyTick();

		Assert.AreEqual(46, field.CropHealth);
	}

	[TestMethod]
	public void CropTick_HappyApiarySupportsPollinationCrop()
	{
		var gameworld = BuildFieldGameworld(enabled: false,
			cropPollination: AgriculturePollinationDependency.Strong,
			pollinationHealthBonus: 1,
			pollinationYieldBonus: 2,
			includeNeighbourRoom: true,
			connectNeighbour: true);
		var cropField = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Crop, withCrop: true);
		var apiaryField = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Fallow,
			apiary: new TestApiaryState(2, 70, 40, 60, 2), fieldId: 2, cellId: 2);
		var fields = new All<IAgricultureField>();
		fields.Add(cropField);
		fields.Add(apiaryField);
		gameworld.SetupGet(x => x.AgricultureFields).Returns(fields);

		cropField.DailyTick();

		Assert.AreEqual(52, cropField.CropHealth);
		Assert.AreEqual(52, cropField.CropYieldPotential);
	}

	[TestMethod]
	public void CropTick_OutOfRangeApiaryDoesNotSupportPollinationCrop()
	{
		var gameworld = BuildFieldGameworld(enabled: false,
			cropPollination: AgriculturePollinationDependency.Strong,
			pollinationHealthBonus: 1,
			pollinationYieldBonus: 2,
			includeNeighbourRoom: true,
			connectNeighbour: false);
		var cropField = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Crop, withCrop: true);
		var apiaryField = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Fallow,
			apiary: new TestApiaryState(2, 70, 40, 60, 2), fieldId: 2, cellId: 2);
		var fields = new All<IAgricultureField>();
		fields.Add(cropField);
		fields.Add(apiaryField);
		gameworld.SetupGet(x => x.AgricultureFields).Returns(fields);

		cropField.DailyTick();

		Assert.AreEqual(51, cropField.CropHealth);
		Assert.AreEqual(50, cropField.CropYieldPotential);
	}

	[TestMethod]
	public void CropTick_HappyApiaryDoesNotAffectNonPollinationCrop()
	{
		var gameworld = BuildFieldGameworld(enabled: false,
			cropPollination: AgriculturePollinationDependency.None,
			pollinationHealthBonus: 1,
			pollinationYieldBonus: 2);
		var field = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Crop,
			withCrop: true, apiary: new TestApiaryState(2, 70, 40, 60, 2));
		var fields = new All<IAgricultureField>();
		fields.Add(field);
		gameworld.SetupGet(x => x.AgricultureFields).Returns(fields);

		field.DailyTick();

		Assert.AreEqual(51, field.CropHealth);
		Assert.AreEqual(50, field.CropYieldPotential);
	}

	[TestMethod]
	public void CropTick_RequiredPollinationPenaltyAppliesDuringSettingWithoutHappyApiary()
	{
		var gameworld = BuildFieldGameworld(enabled: false,
			cropPollination: AgriculturePollinationDependency.Required,
			pollinationHealthBonus: 1,
			pollinationYieldBonus: 2);
		var cropField = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Crop,
			withCrop: true, cropStage: AgricultureCropStage.Setting);
		gameworld.SetupGet(x => x.AgricultureFields).Returns(new All<IAgricultureField>());

		cropField.DailyTick();

		Assert.AreEqual(46, cropField.CropHealth);
		Assert.AreEqual(47, cropField.CropYieldPotential);
	}

	[TestMethod]
	public void AgricultureWorkOutcome_HighFarmingSkillImprovesYieldAndQuality()
	{
		var outcome = AgricultureWorkOutcome.FromSkill(800.0, 10.0, 0.0, 0.0);

		Assert.IsTrue(outcome.CropYieldMultiplier > 1.0);
		Assert.IsTrue(outcome.SeedYieldMultiplier > outcome.CropYieldMultiplier);
		Assert.AreEqual(MudSharp.GameItems.ItemQuality.Great, outcome.OutputQuality);
		Assert.IsTrue(outcome.CropYieldDelta > 0);
	}

	[TestMethod]
	public void AgricultureWorkOutcome_SkilledSupervisorImprovesLowSkillLabour()
	{
		var unsupervised = AgricultureWorkOutcome.FromSkill(200.0, 10.0, 0.0, 0.0);
		var supervised = AgricultureWorkOutcome.FromSkill(200.0, 10.0, 160.0, 2.0);

		Assert.IsTrue(supervised.CropYieldMultiplier > unsupervised.CropYieldMultiplier);
		Assert.IsTrue(supervised.BeneficialScoreMultiplier > unsupervised.BeneficialScoreMultiplier);
	}

	[TestMethod]
	public void DriveHerdTo_MovesRequestedAnimalsAndSetsDestinationPasture()
	{
		var (gameworld, herd) = BuildTwoFieldGameworld();
		var source = BuildFieldWithHerd(gameworld.Object, 1, 1, AgricultureFieldUse.Pasture, herd, 10, 60.0);
		var destination = BuildFieldWithHerd(gameworld.Object, 2, 2, AgricultureFieldUse.Fallow, herd, 0, 50.0);

		var success = source.DriveHerdTo(destination, herd, 4, null!, out var result);

		Assert.IsTrue(success, result);
		Assert.AreEqual(6, source.Herds.Single().HeadCount);
		Assert.AreEqual(4, destination.Herds.Single().HeadCount);
		Assert.AreEqual(AgricultureFieldUse.Pasture, destination.CurrentUse);
		StringAssert.Contains(result, "4");
	}

	[TestMethod]
	public void DriveHerdTo_OmittedCountMovesWholeHerd()
	{
		var (gameworld, herd) = BuildTwoFieldGameworld();
		var source = BuildFieldWithHerd(gameworld.Object, 1, 1, AgricultureFieldUse.Pasture, herd, 7, 60.0);
		var destination = BuildFieldWithHerd(gameworld.Object, 2, 2, AgricultureFieldUse.Pasture, herd, 3, 50.0);

		var success = source.DriveHerdTo(destination, herd, 0, null!, out var result);

		Assert.IsTrue(success, result);
		Assert.IsFalse(source.Herds.Any());
		Assert.AreEqual(10, destination.Herds.Single().HeadCount);
		Assert.AreEqual(57.0, destination.Herds.Single().Condition, 0.01);
	}

	[TestMethod]
	public void DriveHerdTo_BlocksOwnedDestinationWithoutAccess()
	{
		var (gameworld, herd) = BuildTwoFieldGameworld(destinationOwned: true);
		var source = BuildFieldWithHerd(gameworld.Object, 1, 1, AgricultureFieldUse.Pasture, herd, 7, 60.0);
		var destination = BuildFieldWithHerd(gameworld.Object, 2, 2, AgricultureFieldUse.Pasture, herd, 0, 50.0);

		var success = source.DriveHerdTo(destination, herd, 1, null!, out var result);

		Assert.IsFalse(success);
		Assert.AreEqual(7, source.Herds.Single().HeadCount);
		Assert.IsFalse(destination.Herds.Any());
	}

	[TestMethod]
	public void DriveHerdTo_RejectsDestinationAlreadyInAnotherUse()
	{
		var (gameworld, herd) = BuildTwoFieldGameworld();
		var source = BuildFieldWithHerd(gameworld.Object, 1, 1, AgricultureFieldUse.Pasture, herd, 7, 60.0);
		var destination = BuildFieldWithHerd(gameworld.Object, 2, 2, AgricultureFieldUse.Crop, herd, 0, 50.0);

		var success = source.DriveHerdTo(destination, herd, 1, null!, out var result);

		Assert.IsFalse(success);
		Assert.AreEqual(7, source.Herds.Single().HeadCount);
		Assert.IsFalse(destination.Herds.Any());
	}

	[TestMethod]
	public void AgricultureFieldInput_ScoutInput_RejectsOwnedFieldWithoutAuthorisation()
	{
		var gameworld = BuildGameworldWithCustomScore(enabled: false);
		var room = new Mock<IRoom>();
		room.SetupGet(x => x.Id).Returns(1L);
		room.SetupGet(x => x.Name).Returns("Owned Crop Field");
		room.SetupGet(x => x.FrameworkItemType).Returns("Cell");
		room.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		var rooms = new All<IRoom>();
		rooms.Add(room.Object);
		gameworld.SetupGet(x => x.Rooms).Returns(rooms);
		var field = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Fallow);
		room.SetupGet(x => x.AgricultureField).Returns(field);
		var property = new Mock<IProperty>();
		property.SetupGet(x => x.Id).Returns(1L);
		property.SetupGet(x => x.Name).Returns("Owned Farm");
		property.SetupGet(x => x.FrameworkItemType).Returns("Property");
		property.SetupGet(x => x.PropertyLocations).Returns([room.Object]);
		var properties = new All<IProperty>();
		properties.Add(property.Object);
		gameworld.SetupGet(x => x.Properties).Returns(properties);
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.Location).Returns(room.Object);
		actor.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		actor.Setup(x => x.IsAdministrator(It.IsAny<PermissionLevel>())).Returns(false);
		var input = AgricultureFieldInputFromDefinition(gameworld.Object,
			new XElement("Definition",
				new XElement("RequiredUse", AgricultureFieldUse.Fallow),
				new XElement("CropDefinitionId", 0),
				new XElement("WoodlandDefinitionId", 0),
				new XElement("MinimumFieldCondition", 0),
				new XElement("MinimumHealth", 0),
				new XElement("MinimumYield", 0),
				new XElement("YieldConsumed", 0)));

		Assert.IsFalse(input.ScoutInput(actor.Object).Any());
	}

	[TestMethod]
	public void AbsorbNpcIntoHerd_RejectsNonAnimalNpc()
	{
		var (gameworld, herd) = BuildTwoFieldGameworld();
		gameworld.SetupGet(x => x.BodyPrototypes).Returns(new All<IBodyPrototype>());
		var source = BuildFieldWithHerd(gameworld.Object, 1, 1, AgricultureFieldUse.Pasture, herd, 0, 60.0);
		var baseBody = new Mock<IBodyPrototype>();
		baseBody.SetupGet(x => x.Id).Returns(1L);
		baseBody.SetupGet(x => x.Name).Returns("Humanoid");
		baseBody.SetupGet(x => x.FrameworkItemType).Returns("BodyPrototype");
		var race = new Mock<IRace>();
		race.SetupGet(x => x.BaseBody).Returns(baseBody.Object);
		var npc = new Mock<ICharacter>();
		npc.SetupGet(x => x.IsPlayerCharacter).Returns(false);
		npc.SetupGet(x => x.Location).Returns(source.Room);
		npc.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		npc.SetupGet(x => x.Race).Returns(race.Object);
		var actor = new Mock<ICharacter>();

		var success = source.AbsorbNpcIntoHerd(npc.Object, herd, actor.Object, out var result);

		Assert.IsFalse(success);
		npc.Verify(x => x.Quit(It.IsAny<bool>()), Times.Never);
	}

	[TestMethod]
	[DataRow("untrusted")]
	[DataRow("template-less")]
	[DataRow("mismatch")]
	[DataRow("ridden")]
	[DataRow("riding")]
	[DataRow("dragged")]
	public void AbsorbNpcIntoHerd_UnauthorisedOrBusyAnimal_RejectsBeforeRemoval(string state)
	{
		var fixture = BuildAbsorptionAnimal();
		if (state == "untrusted") fixture.Npc.Setup(x => x.IsAlly(fixture.Actor.Object)).Returns(false);
		if (state == "template-less") Mock.Get(fixture.Herd).SetupGet(x => x.NpcTemplate).Returns((INPCTemplate)null!);
		if (state == "mismatch") fixture.Npc.SetupGet(x => x.Template).Returns(Mock.Of<INPCTemplate>(x => x.Id == 99L));
		if (state == "ridden") fixture.Npc.SetupGet(x => x.Riders).Returns([fixture.Actor.Object]);
		if (state == "riding") fixture.Npc.SetupGet(x => x.RidingMount).Returns(Mock.Of<ICharacter>());
		if (state == "dragged") fixture.Npc.Setup(x => x.CombinedEffectsOfType<IDragParticipant>()).Returns([Mock.Of<IDragParticipant>()]);

		Assert.IsFalse(fixture.Field.AbsorbNpcIntoHerd(fixture.Npc.Object, fixture.Herd, fixture.Actor.Object, out _));
		fixture.Npc.Verify(x => x.Quit(It.IsAny<bool>()), Times.Never);
		Assert.AreEqual(0, fixture.Field.Herds.Sum(x => x.HeadCount));
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void AbsorbNpcIntoHerd_AnimalAllyOrAdministrator_AddsMatchingStock(bool administrator)
	{
		var fixture = BuildAbsorptionAnimal();
		fixture.Actor.Setup(x => x.IsAdministrator()).Returns(administrator);
		fixture.Npc.Setup(x => x.IsAlly(fixture.Actor.Object)).Returns(!administrator);

		Assert.IsTrue(fixture.Field.AbsorbNpcIntoHerd(fixture.Npc.Object, fixture.Herd, fixture.Actor.Object, out _));
		fixture.Npc.Verify(x => x.Quit(true), Times.Once);
		Assert.AreEqual(1, fixture.Field.Herds.Single().HeadCount);
	}

	[TestMethod]
	public void DrawDownHerd_LivestockRecognisesDrawingActor_AllowsReturnToStock()
	{
		var fixture = BuildAbsorptionAnimal(1);
		var template = Mock.Get(fixture.Herd.NpcTemplate);
		Mock.Get(fixture.Herd).SetupGet(x => x.CanMaterialise).Returns(true);
		template.Setup(x => x.CreateNewCharacter(It.IsAny<SpatialLocation>())).Returns(fixture.Npc.Object);
		fixture.Npc.Setup(x => x.SetAlly(fixture.Actor.Object)).Callback(() =>
			fixture.Npc.Setup(x => x.IsAlly(fixture.Actor.Object)).Returns(true));
		fixture.Npc.Setup(x => x.IsAlly(fixture.Actor.Object)).Returns(false);
		fixture.Actor.SetupGet(x => x.SpatialLocation).Returns(new SpatialLocation(fixture.Field.Room, RoomLayer.GroundLevel));

		Assert.IsTrue(fixture.Field.DrawDownHerd(fixture.Herd, 1, fixture.Actor.Object, out _));
		fixture.Npc.Verify(x => x.SetAlly(fixture.Actor.Object), Times.Once);
		Assert.AreEqual(0, fixture.Field.Herds.Single().HeadCount);
		Assert.IsTrue(fixture.Field.AbsorbNpcIntoHerd(fixture.Npc.Object, fixture.Herd, fixture.Actor.Object, out _));
		Assert.AreEqual(1, fixture.Field.Herds.Single().HeadCount);
	}

	private static (AgricultureField Field, IAgricultureHerdDefinition Herd, Mock<INPC> Npc, Mock<ICharacter> Actor)
		BuildAbsorptionAnimal(int stock = 0)
	{
		var (world, herd) = BuildTwoFieldGameworld();
		world.SetupGet(x => x.BodyPrototypes).Returns(new All<IBodyPrototype>());
		var field = BuildFieldWithHerd(world.Object, 1, 1, AgricultureFieldUse.Pasture, herd, stock, 60.0);
		var template = Mock.Of<INPCTemplate>(x => x.Id == 42L);
		Mock.Get(herd).SetupGet(x => x.NpcTemplate).Returns(template);
		var actor = new Mock<ICharacter>();
		var npc = new Mock<INPC>();
		npc.SetupGet(x => x.Template).Returns(template);
		npc.SetupGet(x => x.Location).Returns(field.Room);
		npc.SetupGet(x => x.Gameworld).Returns(world.Object);
		npc.SetupGet(x => x.Race).Returns(Mock.Of<IRace>(x => x.BaseBody == Mock.Of<IBodyPrototype>(b => b.Name == "Ungulate")));
		npc.SetupGet(x => x.Riders).Returns(Array.Empty<ICharacter>());
		npc.Setup(x => x.IsAlly(actor.Object)).Returns(true);
		return (field, herd, npc, actor);
	}

	[TestMethod]
	public void Enclosure_ConversionIgnoresAnEmptyLegacyHerdOfAnotherType()
	{
		var (field, _, _, _) = BuildAbsorptionAnimal(1);
		var herd = (AgricultureFieldHerd)field.Herds.Single();
		herd.HeadCount = 0;
		field.Profile = PlotProfile(field.Gameworld, "<Plot herd='2' capacity='1'/>", "Pasture");
		Assert.AreEqual(0, AgricultureField.EnclosedCharacters([field]).Count);
		herd.HeadCount = 1;
		Assert.ThrowsExactly<System.IO.InvalidDataException>(() => AgricultureField.EnclosedCharacters([field]));
	}

	[TestMethod]
	public void Enclosure_RoundTripRetainsIndividualAndDoesNotMaterialiseAReplacement()
	{
		var (field, herd, npc, keeper) = BuildAbsorptionAnimal();
		var world = Mock.Get(field.Gameworld);
		field.Profile = PlotProfile(world.Object, "<Plot herd='1' capacity='1'/>", "Pasture");
		keeper.SetupGet(x => x.Location).Returns(field.Room);
		npc.SetupGet(x => x.Id).Returns(71);
		npc.SetupGet(x => x.IsPrimaryInstance).Returns(true);
		var present = new All<ICharacter>();
		present.Add(npc.Object);
		var fields = new All<IAgricultureField>();
		fields.Add(field);
		world.SetupGet(x => x.AgricultureFields).Returns(fields);
		world.SetupGet(x => x.NPCs).Returns(present);
		var actors = new All<ICharacter>();
		world.SetupGet(x => x.Actors).Returns(actors);
		world.Setup(x => x.TryGetCharacter(71L, true)).Returns(npc.Object);
		var room = Mock.Get(field.Room);
		var occupants = new List<ICharacter>();
		room.SetupGet(x => x.Characters).Returns(occupants);
		var summons = new Mock<ISpellOwnedNpcService>();
		world.SetupGet(x => x.SpellOwnedNpcs).Returns(summons.Object);
		summons.Setup(x => x.HasLimitedLifetime(npc.Object)).Returns(true);
		Assert.IsFalse(field.AbsorbNpcIntoHerd(npc.Object, herd, keeper.Object, out _));
		npc.Verify(x => x.Quit(true), Times.Never);
		summons.Setup(x => x.HasLimitedLifetime(npc.Object)).Returns(false);
		Assert.IsFalse(field.AbsorbNpcIntoHerd(npc.Object, herd, keeper.Object, out _));
		Assert.AreEqual(0, field.Herds.Count());
		npc.Setup(x => x.Quit(true)).Returns(true);
		Assert.IsTrue(field.AbsorbNpcIntoHerd(npc.Object, herd, keeper.Object, out var reason), reason);
		Assert.IsFalse(field.AbsorbNpcIntoHerd(npc.Object, herd, keeper.Object, out reason));
		StringAssert.Contains(reason, "enough room");
		npc.Verify(x => x.Quit(true), Times.Exactly(2));
		var resident = (AgricultureFieldHerd)field.Herds.Single();
		var restored = new AgricultureFieldHerd(3, herd, 1, 60);
		restored.LoadResidents(XElement.Parse(resident.SaveDefinition().ToString()));
		Assert.AreEqual(71L, restored.Residents.Single());
		Assert.IsTrue(AgricultureField.EnclosedCharacters(fields).SetEquals([71L]));
		world.Setup(x => x.Add(npc.Object, true)).Throws(new InvalidOperationException("registration failed"));
		Assert.IsFalse(field.DrawDownHerd(herd, 1, keeper.Object, out _));
		Assert.AreEqual(1, resident.HeadCount);
		present.Remove(npc.Object);
		world.Setup(x => x.Add(npc.Object, true)).Callback(() => { actors.Add(npc.Object); present.Add(npc.Object); });
		npc.Setup(x => x.Quit(true)).Callback(() => { actors.Remove(npc.Object); present.Remove(npc.Object); }).Returns(true);
		Assert.IsFalse(field.DrawDownHerd(herd, 1, keeper.Object, out _)); // login refused
		Assert.IsTrue(AgricultureField.EnclosedCharacters(fields).SetEquals([71L]));
		room.Setup(x => x.Login(npc.Object)).Callback(() =>
		{
			Assert.IsFalse(field.DrawDownHerd(herd, 1, keeper.Object, out _));
			occupants.Add(npc.Object);
		});
		Assert.IsTrue(field.DrawDownHerd(herd, 1, keeper.Object, out reason), reason);
		Assert.AreEqual(0, AgricultureField.EnclosedCharacters(fields).Count);
		room.Verify(x => x.Login(npc.Object), Times.Exactly(2));
		Mock.Get(herd.NpcTemplate).Verify(x => x.CreateNewCharacter(It.IsAny<SpatialLocation>()), Times.Never);
	}

	[TestMethod]
	public void AbsorbNpcIntoHerd_ProtectedCropPlotDoesNotAcceptStockOrClearPlanting()
	{
		var (field, herd, npc, actor) = BuildAbsorptionAnimal();
		field.Profile = PlotProfile(field.Gameworld, "<Plot crops='1'/>");
		Assert.IsFalse(field.AbsorbNpcIntoHerd(npc.Object, herd, actor.Object, out var reason));
		StringAssert.Contains(reason, "pasture");
		npc.Verify(x => x.Quit(true), Times.Never);
	}

	[TestMethod]
	public void HerdTick_FedHerdBuildsSecondaryYieldPotential()
	{
		var (gameworld, herd) = BuildTwoFieldGameworld();
		var field = BuildFieldWithHerd(gameworld.Object, 1, 1, AgricultureFieldUse.Pasture, herd, 10, 60.0,
			secondaryYield: 10);

		field.DailyTick();

		Assert.IsTrue(field.Herds.Single().SecondaryYieldPotential > 10);
	}

	[TestMethod]
	public void WhyCannotApply_HarvestHerdProductsRequiresReadySecondaryYield()
	{
		var herd = new Mock<IAgricultureHerdDefinition>();
		herd.SetupGet(x => x.Id).Returns(1);
		herd.SetupGet(x => x.Name).Returns("Cattle Herd");
		herd.SetupGet(x => x.SecondaryOutputs).Returns([
			new AgricultureCommodityYield("milk", 3500, "Raw Milk")
		]);
		var field = new Mock<IAgricultureField>();
		field.SetupGet(x => x.CurrentUse).Returns(AgricultureFieldUse.Pasture);
		field.SetupGet(x => x.Herds).Returns([
			new AgricultureFieldHerd(1, herd.Object, 4, 60.0, 0)
		]);
		var operation = BuildOperation(AgricultureOperationType.HarvestHerdProducts, AgricultureFieldUse.Pasture,
			AgricultureFieldUse.Pasture, AgricultureTargetType.Herd, herdYieldMultiplier: 1.0, herdYieldCost: 55);

		var reason = operation.WhyCannotApply(field.Object, herd.Object);

		Assert.AreEqual("That herd does not have any secondary products ready to collect.", reason);

		field.SetupGet(x => x.Herds).Returns([
			new AgricultureFieldHerd(1, herd.Object, 4, 60.0, 40)
		]);

		Assert.AreEqual(string.Empty, operation.WhyCannotApply(field.Object, herd.Object));
	}

	[TestMethod]
	public void WhyCannotApply_ImproveOperationRequiresConfiguredFieldUse()
	{
		var operation = BuildOperation(AgricultureOperationType.Improve, AgricultureFieldUse.Woodland, AgricultureFieldUse.Woodland);
		var field = new Mock<IAgricultureField>();
		field.SetupGet(x => x.CurrentUse).Returns(AgricultureFieldUse.Crop);

		var reason = operation.WhyCannotApply(field.Object, null);

		StringAssert.Contains(reason, "woodland");
	}

	[TestMethod]
	public void WhyCannotApply_ImproveOperationAllowsMatchingFieldUse()
	{
		var operation = BuildOperation(AgricultureOperationType.Improve, AgricultureFieldUse.Woodland, AgricultureFieldUse.Woodland);
		var field = new Mock<IAgricultureField>();
		field.SetupGet(x => x.CurrentUse).Returns(AgricultureFieldUse.Woodland);

		var reason = operation.WhyCannotApply(field.Object, null);

		Assert.AreEqual(string.Empty, reason);
	}

	[TestMethod]
	public void WhyCannotApply_AllowedUsesPermitApiaryOperationsWithoutChangingPrimaryUse()
	{
		var operation = BuildOperation(AgricultureOperationType.InstallApiary, AgricultureFieldUse.Fallow,
			AgricultureFieldUse.Fallow, allowedUses:
			[
				AgricultureFieldUse.Fallow,
				AgricultureFieldUse.Crop,
				AgricultureFieldUse.Orchard,
				AgricultureFieldUse.Pasture,
				AgricultureFieldUse.Woodland
			], apiaryInstallHives: 2, apiaryRadius: 2);
		var field = new Mock<IAgricultureField>();
		field.SetupGet(x => x.CurrentUse).Returns(AgricultureFieldUse.Crop);
		field.SetupGet(x => x.HasActiveApiary).Returns(false);

		var reason = operation.WhyCannotApply(field.Object, null);

		Assert.AreEqual(string.Empty, reason);
		CollectionAssert.Contains(operation.AllowedUses.ToList(), AgricultureFieldUse.Crop);
	}

	[TestMethod]
	public void ApplyOperation_InstallsTendsHarvestsAndRemovesApiaryState()
	{
		var gameworld = BuildFieldGameworld(enabled: false);
		var field = BuildFieldWithCustomScore(gameworld.Object, 50, AgricultureFieldUse.Fallow);
		gameworld.SetupGet(x => x.AgricultureFields).Returns(new All<IAgricultureField>());
		var install = BuildOperation(AgricultureOperationType.InstallApiary, AgricultureFieldUse.Fallow,
			AgricultureFieldUse.Fallow, apiaryInstallHives: 2, apiaryRadius: 2, gameworldOverride: gameworld.Object);
		var tend = BuildOperation(AgricultureOperationType.TendApiary, AgricultureFieldUse.Fallow,
			AgricultureFieldUse.Fallow, apiaryTendHealth: 5, apiaryTendStores: 4, apiaryTendYield: 3,
			gameworldOverride: gameworld.Object);
		var remove = BuildOperation(AgricultureOperationType.RemoveApiary, AgricultureFieldUse.Fallow,
			AgricultureFieldUse.Fallow, gameworldOverride: gameworld.Object);

		Assert.IsTrue(field.ApplyOperation(install, null, null!, false, out _));
		Assert.AreEqual(AgricultureFieldUse.Fallow, field.CurrentUse);
		Assert.IsTrue(field.HasActiveApiary);
		Assert.AreEqual(2, field.Apiary.HiveCount);

		Assert.IsTrue(field.ApplyOperation(tend, null, null!, false, out _));
		Assert.IsTrue(field.Apiary.ColonyHealth > 50);
		Assert.IsTrue(field.Apiary.Stores > 35);

		var saveMethod = typeof(AgricultureField).GetMethod("SaveFieldDefinition",
			BindingFlags.Instance | BindingFlags.NonPublic);
		var saved = (XElement)saveMethod!.Invoke(field, null)!;
		Assert.AreEqual("2", saved.Element("Apiary")!.Attribute("hives")!.Value);

		Assert.IsTrue(field.ApplyOperation(remove, null, null!, false, out _));
		Assert.IsFalse(field.HasActiveApiary);
	}

	[TestMethod]
	[DoNotParallelize]
	public void ApplyOperation_ConfiguredApiaryHarvest_CreatesWeightedProductAndDebitsStores()
	{
		var world = BuildFieldGameworld(enabled: false);
		var field = BuildFieldWithCustomScore(world.Object, 50, AgricultureFieldUse.Fallow,
			apiary: new TestApiaryState(2, 80, 50, 60, 2));
		var materials = new All<MudSharp.Form.Material.ISolid>();
		materials.Add(Mock.Of<MudSharp.Form.Material.ISolid>(x => x.Id == 1 && x.Name == "honey" && x.Names == new[] { "honey" }));
		world.SetupGet(x => x.Materials).Returns(materials);
		var operation = BuildOperation(AgricultureOperationType.HarvestApiary, AgricultureFieldUse.Fallow,
			AgricultureFieldUse.Fallow, gameworldOverride: world.Object);
		Assert.IsFalse(field.ApplyOperation(operation, null, null!, false, out _));
		operation.BuildingSetApiaryYield(1.5, 10, [new AgricultureCommodityYield("honey", 100)]);
		var commodity = new Mock<MudSharp.GameItems.Interfaces.ICommodity>();
		commodity.SetupAllProperties();
		var item = new Mock<MudSharp.GameItems.IGameItem>();
		item.Setup(x => x.GetItemType<MudSharp.GameItems.Interfaces.ICommodity>()).Returns(commodity.Object);
		var proto = new Mock<MudSharp.GameItems.IGameItemProto>();
		proto.Setup(x => x.CreateNew(null)).Returns(item.Object);
		var previous = MudSharp.GameItems.Prototypes.CommodityGameItemComponentProto.ItemPrototype;
		try
		{
			MudSharp.GameItems.Prototypes.CommodityGameItemComponentProto.ItemPrototype = proto.Object;
			Assert.IsTrue(field.ApplyOperation(operation, null, null!, false, out var harvestResult), harvestResult);
			Assert.AreEqual(60.0, commodity.Object.Weight, 0.0001);
			Assert.AreEqual(40, field.Apiary.Stores);
			Assert.AreEqual(50, field.Apiary.YieldPotential);
			world.Verify(x => x.Add(item.Object), Times.Once);
			operation.BuildingSetApiaryYield(double.MaxValue, 10, [new AgricultureCommodityYield("honey", double.MaxValue)]);
			Assert.IsTrue(field.ApplyOperation(operation, null, null!, false, out _));
			proto.Verify(x => x.CreateNew(null), Times.Once);
		}
		finally { MudSharp.GameItems.Prototypes.CommodityGameItemComponentProto.ItemPrototype = previous; }
	}

	[TestMethod]
	public void WhyCannotApply_SowRejectsPerennialCropTarget()
	{
		var operation = BuildOperation(AgricultureOperationType.Sow, AgricultureFieldUse.Fallow, AgricultureFieldUse.Crop, AgricultureTargetType.Crop);
		var field = new Mock<IAgricultureField>();
		field.SetupGet(x => x.CurrentUse).Returns(AgricultureFieldUse.Fallow);
		var crop = new Mock<IAgricultureCropDefinition>();
		crop.SetupGet(x => x.IsPerennial).Returns(true);

		var reason = operation.WhyCannotApply(field.Object, crop.Object);

		StringAssert.Contains(reason, "Perennial");
	}

	[TestMethod]
	public void WhyCannotApply_PlantOrchardRejectsAnnualCropTarget()
	{
		var operation = BuildOperation(AgricultureOperationType.PlantOrchard, AgricultureFieldUse.Fallow,
			AgricultureFieldUse.Orchard, AgricultureTargetType.Crop);
		var field = new Mock<IAgricultureField>();
		field.SetupGet(x => x.CurrentUse).Returns(AgricultureFieldUse.Fallow);
		var crop = new Mock<IAgricultureCropDefinition>();
		crop.SetupGet(x => x.IsPerennial).Returns(false);

		var reason = operation.WhyCannotApply(field.Object, crop.Object);

		StringAssert.Contains(reason, "Annual");
	}

	private static ISeason BuildSeason(string name, string displayName, string group)
	{
		var season = new Mock<ISeason>();
		season.SetupGet(x => x.Id).Returns(1);
		season.SetupGet(x => x.Name).Returns(name);
		season.SetupGet(x => x.DisplayName).Returns(displayName);
		season.SetupGet(x => x.SeasonGroup).Returns(group);
		season.SetupGet(x => x.FrameworkItemType).Returns("Season");
		return season.Object;
	}

	private static Mock<IAgricultureCropDefinition> BuildCrop(bool perennial,
		params AgriculturePlantingWindow[] plantingWindows)
	{
		var crop = new Mock<IAgricultureCropDefinition>();
		crop.SetupGet(x => x.Id).Returns(1);
		crop.SetupGet(x => x.Name).Returns("Test Crop");
		crop.SetupGet(x => x.FrameworkItemType).Returns("AgricultureCropDefinition");
		crop.SetupGet(x => x.IsPerennial).Returns(perennial);
		crop.SetupGet(x => x.PlantingWindows).Returns(plantingWindows);
		return crop;
	}

	private static AgricultureOperation BuildOperation(AgricultureOperationType type, AgricultureFieldUse requiredUse,
		AgricultureFieldUse resultUse, AgricultureTargetType targetType = AgricultureTargetType.None,
		IEnumerable<(AgricultureScoreType Score, int Delta)>? scoreDeltas = null,
		IFuturemud? gameworldOverride = null,
		IEnumerable<AgricultureFieldUse>? allowedUses = null,
		int apiaryInstallHives = 0,
		int apiaryRadius = 0,
		int apiaryTendHealth = 0,
		int apiaryTendStores = 0,
		int apiaryTendYield = 0,
		double herdYieldMultiplier = 0.0,
		int herdYieldCost = 0)
	{
		var root = new XElement("Operation",
			new XAttribute("herdYieldMultiplier", herdYieldMultiplier),
			new XAttribute("herdYieldCost", herdYieldCost),
			scoreDeltas?.Select(x => new XElement("Score",
				new XAttribute("type", x.Score.ToString()),
				new XAttribute("value", x.Delta))) ?? Enumerable.Empty<XElement>());
		if (allowedUses != null)
		{
			root.Add(new XElement("AllowedUses",
				new XAttribute("uses", string.Join(",", allowedUses.Select(x => x.ToString())))));
		}

		root.Add(new XElement("Apiary",
			new XAttribute("installHives", apiaryInstallHives),
			new XAttribute("pollinationRadius", apiaryRadius),
			new XAttribute("tendHealthDelta", apiaryTendHealth),
			new XAttribute("tendStoresDelta", apiaryTendStores),
			new XAttribute("tendYieldDelta", apiaryTendYield)));
		var model = new MudSharp.Models.AgricultureOperation
		{
			Id = 1,
			Name = "Test Operation",
			Description = "A test agriculture operation.",
			OperationType = (int)type,
			TargetType = (int)targetType,
			RequiredUse = (int)requiredUse,
			ResultUse = (int)resultUse,
			Definition = root.ToString()
		};
		var gameworld = gameworldOverride ?? new Mock<IFuturemud>().Object;
		return new AgricultureOperation(model, gameworld);
	}

	private static Mock<IFuturemud> BuildGameworldWithCustomScore(bool enabled, bool higherIsGood = true,
		string name = "Mana Saturation")
	{
		var definitions = AgricultureScoreTypeExtensions.GetCustomScoreConfiguration(null).ToDictionary(x => x.Key, x => x.Value);
		definitions[AgricultureScoreType.Custom1] = new AgricultureCustomScoreDefinition(
			AgricultureScoreType.Custom1,
			enabled,
			name,
			higherIsGood);
		var text = AgricultureScoreTypeExtensions.SaveCustomScoreConfiguration(definitions).ToString();
		var gameworld = new Mock<IFuturemud>();
		gameworld
			.Setup(x => x.GetStaticConfiguration(AgricultureScoreTypeExtensions.CustomScoreConfigurationStaticConfiguration))
			.Returns(text);
		return gameworld;
	}

	private static Mock<IFuturemud> BuildFieldGameworld(bool enabled, bool higherIsGood = true,
		ISeason? season = null, double? celestialDay = null,
		AgriculturePollinationDependency cropPollination = AgriculturePollinationDependency.None,
		int pollinationHealthBonus = 0,
		int pollinationYieldBonus = 0,
		bool includeNeighbourRoom = false,
		bool connectNeighbour = false)
	{
		var gameworld = BuildGameworldWithCustomScore(enabled, higherIsGood);
		var saveManager = new Mock<ISaveManager>();
		gameworld.SetupGet(x => x.SaveManager).Returns(saveManager.Object);
		gameworld
			.Setup(x => x.GetStaticConfiguration(AgriculturePlantingWindowExtensions.SeasonGroupWindowsStaticConfiguration))
			.Returns(AgriculturePlantingWindowExtensions.DefaultSeasonGroupWindowsConfigurationText);
		var rooms = new All<IRoom>();
		var room = new Mock<IRoom>();
		room.SetupGet(x => x.Id).Returns(1);
		room.SetupGet(x => x.Name).Returns("Test Cell");
		room.SetupGet(x => x.FrameworkItemType).Returns("Cell");
		room.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		room.Setup(x => x.CurrentTemperature(It.IsAny<IPerceiver>())).Returns(20.0);
		room.Setup(x => x.CurrentWeather(It.IsAny<IPerceiver>())).Returns(default(IWeatherEvent)!);
		room.Setup(x => x.CurrentSeason(It.IsAny<IPerceiver>())).Returns(season!);
		room.Setup(x => x.ExitsFor(It.IsAny<IPerceiver>(), It.IsAny<bool>())).Returns(Array.Empty<IRoomExit>());
		rooms.Add(room.Object);
		if (includeNeighbourRoom)
		{
			var neighbour = new Mock<IRoom>();
			neighbour.SetupGet(x => x.Id).Returns(2);
			neighbour.SetupGet(x => x.Name).Returns("Neighbour Cell");
			neighbour.SetupGet(x => x.FrameworkItemType).Returns("Cell");
			neighbour.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
			neighbour.Setup(x => x.CurrentTemperature(It.IsAny<IPerceiver>())).Returns(20.0);
			neighbour.Setup(x => x.CurrentWeather(It.IsAny<IPerceiver>())).Returns(default(IWeatherEvent)!);
			neighbour.Setup(x => x.CurrentSeason(It.IsAny<IPerceiver>())).Returns(season!);
			neighbour.Setup(x => x.ExitsFor(It.IsAny<IPerceiver>(), It.IsAny<bool>())).Returns(Array.Empty<IRoomExit>());
			if (connectNeighbour)
			{
				var outbound = new Mock<IRoomExit>();
				outbound.SetupGet(x => x.Destination).Returns(neighbour.Object);
				var inbound = new Mock<IRoomExit>();
				inbound.SetupGet(x => x.Destination).Returns(room.Object);
				room.Setup(x => x.ExitsFor(It.IsAny<IPerceiver>(), It.IsAny<bool>()))
				    .Returns([outbound.Object]);
				neighbour.Setup(x => x.ExitsFor(It.IsAny<IPerceiver>(), It.IsAny<bool>()))
				         .Returns([inbound.Object]);
			}

			rooms.Add(neighbour.Object);
		}

		gameworld.SetupGet(x => x.Rooms).Returns(rooms);
		var celestials = new All<ICelestialObject>();
		if (celestialDay.HasValue)
		{
			var celestial = new Mock<ICelestialObject>();
			celestial.SetupGet(x => x.Id).Returns(1);
			celestial.SetupGet(x => x.Name).Returns("Test Sun");
			celestial.SetupGet(x => x.FrameworkItemType).Returns("Celestial");
			celestial.SetupGet(x => x.CurrentCelestialDay).Returns(celestialDay.Value);
			celestial.SetupGet(x => x.CelestialDaysPerYear).Returns(365.0);
			celestials.Add(celestial.Object);
		}

		gameworld.SetupGet(x => x.CelestialObjects).Returns(celestials);

		var profiles = new All<IAgricultureFieldProfile>();
		var profile = new Mock<IAgricultureFieldProfile>();
		profile.SetupGet(x => x.Id).Returns(1);
		profile.SetupGet(x => x.Name).Returns("Test Profile");
		profile.SetupGet(x => x.FrameworkItemType).Returns("AgricultureFieldProfile");
		profile.SetupGet(x => x.DefaultScores).Returns(new Dictionary<AgricultureScoreType, int>
		{
			[AgricultureScoreType.Custom1] = 50
		});
		profile.Setup(x => x.AllowsUse(It.IsAny<AgricultureFieldUse>())).Returns(true);
		profiles.Add(profile.Object);
		gameworld.SetupGet(x => x.AgricultureFieldProfiles).Returns(profiles);

		var crops = new All<IAgricultureCropDefinition>();
		var crop = new Mock<IAgricultureCropDefinition>();
		crop.SetupGet(x => x.Id).Returns(1);
		crop.SetupGet(x => x.Name).Returns("Test Crop");
		crop.SetupGet(x => x.FrameworkItemType).Returns("AgricultureCropDefinition");
		crop.SetupGet(x => x.BaseGrowthDays).Returns(30);
		crop.SetupGet(x => x.HarvestWindowDays).Returns(5);
		crop.SetupGet(x => x.MinimumMoisture).Returns(0);
		crop.SetupGet(x => x.MaximumMoisture).Returns(100);
		crop.SetupGet(x => x.MinimumTemperature).Returns(0);
		crop.SetupGet(x => x.MaximumTemperature).Returns(40);
		crop.SetupGet(x => x.PollinationDependency).Returns(cropPollination);
		crop.SetupGet(x => x.PollinationHealthBonus).Returns(pollinationHealthBonus);
		crop.SetupGet(x => x.PollinationYieldBonus).Returns(pollinationYieldBonus);
		crop.SetupGet(x => x.HarvestCycleDays).Returns(30);
		crop.SetupGet(x => x.PlantingWindows).Returns(Array.Empty<AgriculturePlantingWindow>());
		crop.SetupGet(x => x.ScoreRanges).Returns(
		[
			new AgricultureScoreRange(AgricultureScoreType.Custom1, 30, 70)
		]);
		crops.Add(crop.Object);
		gameworld.SetupGet(x => x.AgricultureCropDefinitions).Returns(crops);

		gameworld.SetupGet(x => x.Properties).Returns(new All<IProperty>());
		gameworld.SetupGet(x => x.AgricultureFields).Returns(new All<IAgricultureField>());
		return gameworld;
	}

	private static (Mock<IFuturemud> Gameworld, IAgricultureHerdDefinition Herd) BuildTwoFieldGameworld(
		bool destinationOwned = false)
	{
		var gameworld = BuildGameworldWithCustomScore(false);
		var saveManager = new Mock<ISaveManager>();
		gameworld.SetupGet(x => x.SaveManager).Returns(saveManager.Object);

		var rooms = new All<IRoom>();
		var sourceRoom = BuildRoom(gameworld.Object, 1, "Source Field");
		var destinationRoom = BuildRoom(gameworld.Object, 2, "Destination Field");
		rooms.Add(sourceRoom);
		rooms.Add(destinationRoom);
		gameworld.SetupGet(x => x.Rooms).Returns(rooms);

		var profiles = new All<IAgricultureFieldProfile>();
		var profile = new Mock<IAgricultureFieldProfile>();
		profile.SetupGet(x => x.Id).Returns(1);
		profile.SetupGet(x => x.Name).Returns("Pasture Profile");
		profile.SetupGet(x => x.FrameworkItemType).Returns("AgricultureFieldProfile");
		profile.SetupGet(x => x.DefaultScores).Returns(new Dictionary<AgricultureScoreType, int>());
		profile.Setup(x => x.AllowsUse(It.IsAny<AgricultureFieldUse>())).Returns(true);
		profiles.Add(profile.Object);
		gameworld.SetupGet(x => x.AgricultureFieldProfiles).Returns(profiles);

		var herd = new Mock<IAgricultureHerdDefinition>();
		herd.SetupGet(x => x.Id).Returns(1);
		herd.SetupGet(x => x.Name).Returns("Cattle Herd");
		herd.SetupGet(x => x.FrameworkItemType).Returns("AgricultureHerdDefinition");
		herd.SetupGet(x => x.MaximumCondition).Returns(100);
		herd.SetupGet(x => x.AnimalUnits).Returns(1.0);
		herd.SetupGet(x => x.DailyGraze).Returns(1.0);
		herd.SetupGet(x => x.SecondaryOutputs).Returns([
			new AgricultureCommodityYield("milk", 3500, "Raw Milk")
		]);
		var herds = new All<IAgricultureHerdDefinition>();
		herds.Add(herd.Object);
		gameworld.SetupGet(x => x.AgricultureHerdDefinitions).Returns(herds);

		var properties = new All<IProperty>();
		if (destinationOwned)
		{
			var property = new Mock<IProperty>();
			property.SetupGet(x => x.Id).Returns(1);
			property.SetupGet(x => x.Name).Returns("Owned Destination");
			property.SetupGet(x => x.FrameworkItemType).Returns("Property");
			property.SetupGet(x => x.PropertyLocations).Returns(new[] { destinationRoom });
			properties.Add(property.Object);
		}

		gameworld.SetupGet(x => x.Properties).Returns(properties);
		return (gameworld, herd.Object);
	}

	private static IRoom BuildRoom(IFuturemud gameworld, long id, string name)
	{
		var room = new Mock<IRoom>();
		room.SetupGet(x => x.Id).Returns(id);
		room.SetupGet(x => x.Name).Returns(name);
		room.SetupGet(x => x.FrameworkItemType).Returns("Cell");
		room.SetupGet(x => x.Gameworld).Returns(gameworld);
		return room.Object;
	}

	private static AgricultureField BuildFieldWithHerd(IFuturemud gameworld, long id, long cellId,
		AgricultureFieldUse use, IAgricultureHerdDefinition herd, int count, double herdCondition,
		int secondaryYield = 0)
	{
		var model = new MudSharp.Models.AgricultureField
		{
			Id = id,
			RoomId = cellId,
			ProfileId = 1,
			CurrentUse = (int)use,
			Moisture = 50,
			Drainage = 50,
			Nutrients = 50,
			Salinity = 0,
			Topsoil = 50,
			Tilth = 50,
			Rockiness = 0,
			Weeds = 0,
			Pests = 0,
			Fence = 50,
			Pasture = 50,
			Condition = 50,
			Definition = "<Field />"
		};
		if (count > 0)
		{
			model.AgricultureFieldHerds.Add(new MudSharp.Models.AgricultureFieldHerd
			{
				Id = id * 10,
				AgricultureFieldId = id,
				HerdDefinitionId = herd.Id,
				HeadCount = count,
				Condition = herdCondition,
				Definition = new XElement("Herd",
					new XAttribute("secondaryYield", secondaryYield)).ToString()
			});
		}

		return new AgricultureField(model, gameworld);
	}

	private static AgricultureField BuildFieldWithCustomScore(IFuturemud gameworld, int customScore,
		AgricultureFieldUse use, bool withCrop = false, AgricultureCropStage cropStage = AgricultureCropStage.Growing,
		TestApiaryState? apiary = null, long fieldId = 1, long cellId = 1)
	{
		var model = new MudSharp.Models.AgricultureField
		{
			Id = fieldId,
			RoomId = cellId,
			ProfileId = 1,
			CurrentUse = (int)use,
			Moisture = 50,
			Drainage = 50,
			Nutrients = 50,
			Salinity = 0,
			Topsoil = 50,
			Tilth = 50,
			Rockiness = 0,
			Weeds = 0,
			Pests = 0,
			Fence = 50,
			Pasture = 50,
			Condition = 50,
			Definition = new XElement("Field",
				apiary == null
					? null
					: new XElement("Apiary",
						new XAttribute("hives", apiary.HiveCount),
						new XAttribute("health", apiary.ColonyHealth),
						new XAttribute("stores", apiary.Stores),
						new XAttribute("yield", apiary.YieldPotential),
						new XAttribute("radius", apiary.PollinationRadius)),
				new XElement("CustomScores",
					new XElement("Score",
						new XAttribute("type", AgricultureScoreType.Custom1.ToString()),
						new XAttribute("value", customScore)))).ToString()
		};

		if (withCrop)
		{
			model.AgricultureFieldCrop = new MudSharp.Models.AgricultureFieldCrop
			{
				AgricultureFieldId = fieldId,
				CropDefinitionId = 1,
				Stage = (int)cropStage,
				GrowthDays = cropStage == AgricultureCropStage.Setting ? 20 : 10,
				Health = 50,
				YieldPotential = 50,
				Definition = "<Crop />"
			};
		}

		return new AgricultureField(model, gameworld);
	}

	private static AgricultureFieldInput AgricultureFieldInputFromDefinition(IFuturemud gameworld, XElement definition)
	{
		var model = new MudSharp.Models.CraftInput
		{
			Id = 1,
			InputQualityWeight = 1.0,
			OriginalAdditionTime = DateTime.UtcNow,
			Definition = definition.ToString()
		};

		return (AgricultureFieldInput)Activator.CreateInstance(
			typeof(AgricultureFieldInput),
			BindingFlags.Instance | BindingFlags.NonPublic,
			null,
			[model, new Mock<ICraft>().Object, gameworld],
			null)!;
	}

	private sealed record TestApiaryState(int HiveCount, int ColonyHealth, int Stores, int YieldPotential,
		int PollinationRadius);
}
