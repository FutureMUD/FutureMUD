#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body.Needs;
using MudSharp.CharacterCreation;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.Framework.Scheduling;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health;
using MudSharp.Magic;
using MudSharp.RPG.Checks;
using System;
using System.Linq;

namespace MudSharp_Unit_Tests;

[TestClass]
public class NourishmentTests
{
	[TestMethod]
	[DoNotParallelize]
	public void SetupChargen_UsesConfiguredNeedsBeforeFirstHeartbeatAndClearsOldSelection()
	{
		const string key = "chargenneedsmodelprog";
		var world = new Mock<IFuturemud>();
		var progs = new Mock<IUneditableAll<IFutureProg>>();
		var selected = Mock.Of<IFutureProg>();
		progs.Setup(x => x.Get(42L)).Returns(selected);
		world.SetupGet(x => x.FutureProgs).Returns(progs.Object);
		world.SetupGet(x => x.HeartbeatManager).Returns(Mock.Of<IHeartbeatManager>());
		world.SetupGet(x => x.StaticConfigurationNames).Returns(new[] { key });
		world.Setup(x => x.GetStaticConfiguration(key)).Returns("42");
		var old = Chargen.NeedsModelProg;
		try
		{
			Chargen.SetupChargen(world.Object);
			Assert.AreSame(selected, Chargen.NeedsModelProg);
			world.Setup(x => x.GetStaticConfiguration(key)).Returns("");
			Chargen.SetupChargen(world.Object);
			Assert.IsNull(Chargen.NeedsModelProg);
			world.SetupGet(x => x.StaticConfigurationNames).Returns(Array.Empty<string>());
			Chargen.SetupChargen(world.Object);
			Assert.IsNull(Chargen.NeedsModelProg);
		}
		finally
		{
			Chargen.NeedsModelProg = old;
		}
	}

	[TestMethod]
	[DataRow(NeedsResult.Starving, "GeneralBonusLevelStarving")]
	[DataRow(NeedsResult.Hungry, "GeneralBonusLevelHungry")]
	[DataRow(NeedsResult.Peckish, "GeneralBonusLevelPeckish")]
	[DataRow(NeedsResult.Parched, "GeneralBonusLevelParched")]
	[DataRow(NeedsResult.Thirsty, "GeneralBonusLevelThirsty")]
	[DataRow(NeedsResult.Drunk, "GeneralBonusLevelDrunk")]
	[DataRow(NeedsResult.VeryDrunk, "GeneralBonusLevelVeryDrunk")]
	[DataRow(NeedsResult.BlackoutDrunk, "GeneralBonusLevelBlackoutDrunk")]
	[DataRow(NeedsResult.Paralytic, "GeneralBonusLevelParalytic")]
	public void GeneralBonusLevel_SignedOrUnsignedPenalty_NeverEasesEasyRecipe(NeedsResult status, string setting)
	{
		var world = new Mock<IFuturemud>(MockBehavior.Strict);
		foreach (var amount in new[] { 1.0, -1.0, 0.0 })
		{
			world.Setup(x => x.GetStaticDouble(setting)).Returns(amount);
			var bonus = status.GeneralBonusLevel(world.Object);
			Assert.AreEqual(-Math.Abs(amount), bonus);
			Assert.AreEqual(amount == 0 ? Difficulty.Easy : Difficulty.Normal, Difficulty.Easy.StageDown((int)bonus));
		}
	}

	[TestMethod]
	public void GeneralBonusLevel_MixedSigns_CombinesFractionsBeforeStaging()
	{
		var world = new Mock<IFuturemud>(MockBehavior.Strict);
		world.Setup(x => x.GetStaticDouble("GeneralBonusLevelHungry")).Returns(-0.75);
		world.Setup(x => x.GetStaticDouble("GeneralBonusLevelThirsty")).Returns(0.25);
		world.Setup(x => x.GetStaticDouble("GeneralBonusLevelVeryDrunk")).Returns(1.25);
		Assert.AreEqual(-2.25, (NeedsResult.Hungry | NeedsResult.Thirsty | NeedsResult.VeryDrunk)
			.GeneralBonusLevel(world.Object));
		Assert.AreEqual(0.0, (NeedsResult.Full | NeedsResult.Sated | NeedsResult.Tipsy).GeneralBonusLevel(world.Object));
	}

	private sealed class FoodProto(IFuturemud world) : PreparedFoodGameItemComponentProto(
		new MudSharp.Models.GameItemComponentProto
		{
			Id = 5, Name = "Food", Definition = "", EditableItem = new MudSharp.Models.EditableItem()
		}, world);

	[TestMethod]
	[DataRow(1, 4, 0.5)]
	[DataRow(4, 8, 4.0)]
	[DataRow(4, 4, 3.5)]
	public void PreparedFood_AbsorbsExactlyOneExposureAcrossRemainingServings(int quantity, int bites, double servings)
	{
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.MagicalSubstances).Returns(new All<IMagicalSubstance>());
		var item = new Mock<IGameItem>();
		item.SetupGet(x => x.Gameworld).Returns(world.Object);
		item.SetupGet(x => x.Quantity).Returns(quantity);
		var proto = new FoodProto(world.Object);
		proto.Profile.Bites = 8;
		proto.Profile.ServingScope = FoodServingScope.PerStackUnit;
		var food = new PreparedFoodGameItemComponent(proto, item.Object, true) { BitesRemaining = bites };
		var liquid = new Mock<ILiquid>();
		liquid.SetupGet(x => x.Drug).Returns(Mock.Of<IDrug>(x => x.DrugVectors == DrugVector.Ingested));
		liquid.SetupGet(x => x.DrugGramsPerUnitVolume).Returns(0.2);
		liquid.SetupGet(x => x.Density).Returns(1.0);
		food.AbsorbLiquid(new LiquidMixture(liquid.Object, 0.01, world.Object), "absorbed");
		Assert.AreEqual(servings, food.RemainingServings);
		Assert.AreEqual(0.002, food.DrugDoses.Single().Grams * servings, 1e-10);
		Assert.AreEqual(0.01, food.Ingredients.Single(x => x.Role == "absorbed").Volume * servings, 1e-10);
		var residue = new ResidueContamination(item.Object, Mock.Of<ISolid>(), liquid.Object, 0.2);
		residue.TransferToFood(food, 0.25);
		Assert.AreEqual(0.05, food.Ingredients.Single(x => x.Role == "residue").Weight * servings, 1e-10);
	}

	[TestMethod]
	[DataRow(-0.1)]
	[DataRow(0.1)]
	public void PreparedFood_GradeAndStaleness_OnlyScaleSatiation(double thirst)
	{
		var world = new Mock<IFuturemud>();
		var item = new Mock<IGameItem>();
		item.SetupGet(x => x.Gameworld).Returns(world.Object);
		item.SetupGet(x => x.Quality).Returns(ItemQuality.VeryGood);
		var proto = new FoodProto(world.Object);
		proto.Profile.Bites = 8;
		proto.Profile.QualityNutritionMultiplierPerStep = 0.08;
		proto.Profile.SatiationPoints = 5;
		proto.Profile.ThirstPoints = thirst;
		proto.Profile.WaterLitres = 0.08;
		proto.Profile.AlcoholLitres = 0.01;
		proto.Profile.StaleAfter = TimeSpan.FromHours(1);
		proto.Profile.StaleNutritionMultiplier = 0.75;
		var food = new PreparedFoodGameItemComponent(proto, item.Object, true);
		Assert.AreEqual(5.8, food.SatiationPoints, 1e-8);
		Assert.AreEqual(thirst, food.ThirstPoints);
		Assert.AreEqual(0.08, food.WaterLitres);
		food.CreatedAt = DateTime.UtcNow.AddHours(-2);
		Assert.AreEqual(4.35, food.SatiationPoints, 1e-8);
		Assert.AreEqual(thirst, food.ThirstPoints);
		Assert.AreEqual(0.08, food.WaterLitres);
		Assert.AreEqual(0.01, food.AlcoholLitres);
	}
}
