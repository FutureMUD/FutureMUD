#nullable enable

using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Form.Material;
using MudSharp.Form.Shape;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.Magic;

namespace MudSharp_Unit_Tests;

[TestClass]
public class SurfaceLiquidStateTests
{
	[TestMethod]
	public void GetAdditionalText_BloodOnCharacter_UsesApparentGenderOnlyForCharacter()
	{
		var world = Mock.Of<IFuturemud>();
		var viewer = Mock.Of<IPerceiver>();
		var subject = new Mock<IPerceivable>();
		var blood = CreateLiquid("blood");
		blood.SetupGet(x => x.DrenchedDescription).Returns("It is drenched with blood");
		blood.SetupGet(x => x.DisplayColour).Returns(Telnet.Red);
		var state = new SurfaceLiquidState(world);
		state.AddLiquid(new LiquidMixture(blood.Object, 2.0, world));

		string Describe() => state.GetAdditionalText(0, 1, viewer, true, subject.Object).StripANSIColour();
		subject.Setup(x => x.ApparentGender(viewer)).Returns(Male.Instance);
		Assert.AreEqual("He is drenched with blood", Describe());
		subject.Setup(x => x.ApparentGender(viewer)).Returns(Indeterminate.Instance);
		Assert.AreEqual("They are drenched with blood", Describe());
		subject.Setup(x => x.IsSelf(viewer)).Returns(true);
		Assert.AreEqual("You are drenched with blood", Describe());
		Assert.AreEqual("It is drenched with blood", state.GetAdditionalText(0, 1, viewer, false));
		blood.SetupGet(x => x.DrenchedDescription).Returns("Blood drips everywhere.");
		Assert.AreEqual("Blood drips everywhere.", Describe());
	}

	[TestMethod]
	public void DistinctLots_AreBoundedOnAdditionAndLoad_WhileCompatibleLotsStillMerge()
	{
		var world = new Mock<IFuturemud>();
		var liquid = CreateLiquid("water").Object;
		var liquids = new All<ILiquid>();
		liquids.Add(liquid);
		world.SetupGet(x => x.Liquids).Returns(liquids);
		var state = new SurfaceLiquidState(world.Object);
		var legacy = new LiquidMixture(Enumerable.Range(0, 1000).Select(_ =>
		{
			var instance = new LiquidInstance { Liquid = liquid, Amount = 0.001 };
			instance.MagicalCharges[1] = new();
			return instance;
		}), world.Object);
		state.AddLiquid(legacy);
		Assert.AreEqual(SubstanceDose.MaximumRetainedLots + 1, state.ContaminatingLiquid.Instances.Count());
		var first = state.ContaminatingLiquid.Instances.First();
		first.MagicalCharges[1].Spent.Add(Guid.NewGuid());
		state.AddLiquid(new LiquidMixture(first.Copy(), world.Object));
		Assert.AreEqual(SubstanceDose.MaximumRetainedLots + 1, state.ContaminatingLiquid.Instances.Count());
		Assert.AreEqual(1.001, state.LiquidVolume, 1e-9);
		Assert.AreEqual(1, first.MagicalCharges[1].Spent.Count);
		var restored = new SurfaceLiquidState(world.Object, new System.Xml.Linq.XElement("Surface", legacy.SaveToXml()));
		Assert.AreEqual(SubstanceDose.MaximumRetainedLots + 1, restored.ContaminatingLiquid.Instances.Count());
		Assert.AreEqual(1, restored.LiquidVolume, 1e-9);
	}
	[TestMethod]
	public void AddLiquidVolume_PositiveVolume_IncreasesExistingVolume()
	{
		var liquid = CreateLiquid("water").Object;
		var mixture = new LiquidMixture(liquid, 10.0, null);

		mixture.AddLiquidVolume(5.0);

		Assert.AreEqual(15.0, mixture.TotalVolume, 0.0001);
	}

	[TestMethod]
	public void CleanWithLiquid_UsesAmountAndSolventRatio()
	{
		var gameworld = new Mock<IFuturemud>();
		var solvent = CreateLiquid("water");
		var contaminant = CreateLiquid("oil");
		contaminant.Setup(x => x.Solvent).Returns(solvent.Object);
		contaminant.Setup(x => x.SolventVolumeRatio).Returns(2.0);

		var state = new SurfaceLiquidState(gameworld.Object);
		state.AddLiquid(new LiquidMixture(contaminant.Object, 10.0, gameworld.Object));

		state.CleanWithLiquid(new LiquidMixture(solvent.Object, 6.0, gameworld.Object), 6.0);

		Assert.AreEqual(7.0, state.LiquidVolume, 0.0001);
	}

	[TestMethod]
	public void Dry_CreatesResidueFromLiquidResidueRules()
	{
		var gameworld = new Mock<IFuturemud>();
		var residue = CreateSolid("salt").Object;
		var liquid = CreateLiquid("salt water");
		liquid.Setup(x => x.DriedResidue).Returns(residue);
		liquid.Setup(x => x.ResidueVolumePercentage).Returns(0.25);

		var state = new SurfaceLiquidState(gameworld.Object);
		state.AddLiquid(new LiquidMixture(liquid.Object, 8.0, gameworld.Object));

		state.Dry(4.0);

		Assert.AreEqual(4.0, state.LiquidVolume, 0.0001);
		Assert.AreEqual(1.0, state.ResidueWeight, 0.0001);
	}

	[TestMethod]
	public void Dry_RoomSurface_RespectsLeaveResiduesInRooms()
	{
		var gameworld = new Mock<IFuturemud>();
		var residue = CreateSolid("salt").Object;
		var liquid = CreateLiquid("salt water");
		liquid.Setup(x => x.DriedResidue).Returns(residue);
		liquid.Setup(x => x.ResidueVolumePercentage).Returns(0.25);
		liquid.Setup(x => x.LeaveResiduesInRooms).Returns(false);

		var state = new SurfaceLiquidState(gameworld.Object);
		state.AddLiquid(new LiquidMixture(liquid.Object, 8.0, gameworld.Object));

		state.Dry(4.0, roomSurface: true);

		Assert.AreEqual(0.0, state.ResidueWeight, 0.0001);
	}

	[TestMethod]
	public void Dry_EmptyState_DoesNotMarkChanged()
	{
		var changed = 0;
		var state = new SurfaceLiquidState(new Mock<IFuturemud>().Object, () => changed++);

		state.Dry(10.0);

		Assert.AreEqual(0, changed);
		Assert.IsTrue(state.IsEmpty);
	}

	[TestMethod]
	public void TryAddDriedLiquid_AddsResidueWithoutChangingWetLiquidAndMarksChangedOnce()
	{
		var gameworld = new Mock<IFuturemud>();
		var changed = 0;
		var residue = CreateSolid("salt").Object;
		var wetLiquid = CreateLiquid("water").Object;
		var driedLiquid = CreateLiquid("salt water");
		driedLiquid.Setup(x => x.DriedResidue).Returns(residue);
		driedLiquid.Setup(x => x.ResidueVolumePercentage).Returns(0.25);
		var state = new SurfaceLiquidState(gameworld.Object, () => changed++);
		state.AddLiquid(new LiquidMixture(wetLiquid, 3.0, gameworld.Object));
		changed = 0;

		var result = state.TryAddDriedLiquid(new LiquidMixture(driedLiquid.Object, 4.0, gameworld.Object));

		Assert.IsTrue(result);
		Assert.AreEqual(3.0, state.LiquidVolume, 0.0001);
		Assert.AreEqual(1.0, state.ResidueWeight, 0.0001);
		Assert.AreEqual(1, changed);
	}

	[TestMethod]
	public void TryAddDriedLiquid_ResidueRoundTripsThroughXml()
	{
		var residue = CreateSolid("salt");
		var liquid = CreateLiquid("salt water");
		liquid.Setup(x => x.DriedResidue).Returns(residue.Object);
		liquid.Setup(x => x.ResidueVolumePercentage).Returns(0.25);
		var materials = new Mock<IUneditableAll<ISolid>>();
		materials.Setup(x => x.Get(residue.Object.Id)).Returns(residue.Object);
		var liquids = new Mock<IUneditableAll<ILiquid>>();
		liquids.Setup(x => x.Get(liquid.Object.Id)).Returns(liquid.Object);
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.Materials).Returns(materials.Object);
		gameworld.SetupGet(x => x.Liquids).Returns(liquids.Object);
		var state = new SurfaceLiquidState(gameworld.Object);
		state.TryAddDriedLiquid(new LiquidMixture(liquid.Object, 4.0, gameworld.Object));

		var loaded = new SurfaceLiquidState(gameworld.Object, state.SaveToXml());

		Assert.AreEqual(1.0, loaded.ResidueWeight, 0.0001);
		Assert.AreSame(residue.Object, loaded.Residues.Single().Material);
		Assert.AreSame(liquid.Object, loaded.Residues.Single().OriginalLiquid);
	}

	[TestMethod]
	public void TryAddDriedLiquid_LiquidWithoutResidueReturnsFalseWithoutMutation()
	{
		var changed = 0;
		var gameworld = new Mock<IFuturemud>();
		var liquid = CreateLiquid("water").Object;
		var state = new SurfaceLiquidState(gameworld.Object, () => changed++);

		var result = state.TryAddDriedLiquid(new LiquidMixture(liquid, 4.0, gameworld.Object));

		Assert.IsFalse(result);
		Assert.IsTrue(state.IsEmpty);
		Assert.AreEqual(0, changed);
	}

	[TestMethod]
	public void GetAdditionalText_MultipleResidues_HasTemplateSpacingAndNoConjunction()
	{
		var gameworld = new Mock<IFuturemud>();
		var bloodResidue = CreateSolid("dried blood");
		bloodResidue.Setup(x => x.ResidueDesc).Returns("It is caked with {0}dried blood.");
		var ichorResidue = CreateSolid("dried ichor");
		ichorResidue.Setup(x => x.ResidueDesc).Returns("It is caked with {0}dried ichor.");
		var blood = CreateLiquid("blood");
		blood.Setup(x => x.DriedResidue).Returns(bloodResidue.Object);
		blood.Setup(x => x.ResidueVolumePercentage).Returns(0.25);
		var ichor = CreateLiquid("ichor");
		ichor.Setup(x => x.DriedResidue).Returns(ichorResidue.Object);
		ichor.Setup(x => x.ResidueVolumePercentage).Returns(0.25);
		var state = new SurfaceLiquidState(gameworld.Object);
		state.TryAddDriedLiquid(new LiquidMixture(blood.Object, 4.0, gameworld.Object));
		state.TryAddDriedLiquid(new LiquidMixture(ichor.Object, 4.0, gameworld.Object));

		var result = state.GetAdditionalText(0.0, 1.0, new Mock<IPerceiver>().Object, false);

		Assert.AreEqual("It is caked with some dried blood.\n\tIt is caked with some dried ichor.", result);

		var viewer = Mock.Of<IPerceiver>();
		var subject = new Mock<IPerceivable>();
		subject.Setup(x => x.ApparentGender(viewer)).Returns(Female.Instance);
		Assert.AreEqual("She is caked with some dried blood.\n\tShe is caked with some dried ichor.",
			state.GetAdditionalText(0, 1, viewer, false, subject.Object));
	}

	[TestMethod]
	public void ResolveDrying_DriesElapsedIntervalsAndCreatesResidue()
	{
		var gameworld = new Mock<IFuturemud>();
		var changed = 0;
		var residue = CreateSolid("salt").Object;
		var liquid = CreateLiquid("salt water");
		liquid.Setup(x => x.DriedResidue).Returns(residue);
		liquid.Setup(x => x.ResidueVolumePercentage).Returns(0.25);

		var state = new SurfaceLiquidState(gameworld.Object, () => changed++);
		state.AddLiquid(new LiquidMixture(liquid.Object, 8.0, gameworld.Object));
		changed = 0;
		state.LastResolvedUtc = DateTime.UtcNow - TimeSpan.FromSeconds(600);

		var result = state.ResolveDrying(TimeSpan.FromSeconds(300), 0.0, 0.25);

		Assert.IsTrue(result);
		Assert.AreEqual(4.5, state.LiquidVolume, 0.0001);
		Assert.AreEqual(0.875, state.ResidueWeight, 0.0001);
		Assert.AreEqual(1, changed);
	}

	[TestMethod]
	public void NormalItem_ComputesFilmAndInternalUptakeFromDifferentProperties()
	{
		var world = new Mock<IFuturemud>();
		world.Setup(x => x.GetStaticDouble(It.IsAny<string>())).Returns<string>(key =>
			double.Parse(DefaultStaticSettings.DefaultStaticConfigurations[key], System.Globalization.CultureInfo.InvariantCulture));
		world.SetupGet(x => x.UnitManager.BaseFluidToLitres).Returns(0.001);
		world.SetupGet(x => x.UnitManager.BaseWeightToKilograms).Returns(0.001);
		var cotton = CreateSolid("cotton");
		cotton.SetupGet(x => x.Absorbency).Returns(1.5);
		var prototype = new Mock<IGameItemProto>();
		prototype.SetupGet(x => x.Gameworld).Returns(world.Object);
		prototype.SetupGet(x => x.Size).Returns(SizeCategory.Normal);
		prototype.SetupGet(x => x.Weight).Returns(200.0);
		prototype.SetupGet(x => x.Material).Returns(cotton.Object);
		var item = new GameItem(prototype.Object, null, ItemQuality.Standard, deferSpellInitialisation: true);

		var (film, uptake) = item.LiquidAbsorbtionAmounts;
		Assert.AreEqual(10.0, film, 1e-9);
		Assert.AreEqual(300.0, uptake, 1e-9);
		item.Material = CreateSolid("glass").Object;
		Assert.AreEqual(film, item.LiquidAbsorbtionAmounts.Coating);
		Assert.AreEqual(0.0, item.LiquidAbsorbtionAmounts.Absorb);
	}

	[TestMethod]
	public void FilmVolume_ConvertsWettedAreaAndThicknessToWorldUnits()
	{
		var world = new Mock<IFuturemud>();
		world.Setup(x => x.GetStaticDouble("test surface area")).Returns(0.25);
		world.Setup(x => x.GetStaticDouble("SurfaceLiquidFilmThicknessMillimetres")).Returns(0.2);
		world.Setup(x => x.GetStaticDouble("SurfaceLiquidAdjacentSizeLinearScale")).Returns(2.0);
		world.SetupGet(x => x.UnitManager.BaseFluidToLitres).Returns(0.001);

		// 0.25 m² under a 0.2 mm film holds 50 mL. Doubling length quadruples area.
		Assert.AreEqual(50.0, SurfaceLiquidCapacity.FilmVolume(world.Object, SizeCategory.Normal, "test surface area"), 1e-9);
		Assert.AreEqual(12.5, SurfaceLiquidCapacity.FilmVolume(world.Object, SizeCategory.Small, "test surface area"), 1e-9);
		world.Setup(x => x.GetStaticDouble("SurfaceLiquidFilmThicknessMillimetres")).Returns(0.0);
		Assert.AreEqual(0.0, SurfaceLiquidCapacity.FilmVolume(world.Object, SizeCategory.Normal, "test surface area"));
	}

	[TestMethod]
	public void SaturationLevel_UsesCoatingAndAbsorbCapacity()
	{
		var gameworld = new Mock<IFuturemud>();
		var liquid = CreateLiquid("water").Object;
		var state = new SurfaceLiquidState(gameworld.Object);
		state.AddLiquid(new LiquidMixture(liquid, 6.0, gameworld.Object));

		Assert.AreEqual(ItemSaturationLevel.Wet, state.SaturationLevel(5.0, 10.0));
		state.AddLiquid(new LiquidMixture(liquid, 10.0, gameworld.Object));
		Assert.AreEqual(ItemSaturationLevel.Saturated, state.SaturationLevel(5.0, 10.0));
	}

	private static Mock<ILiquid> CreateLiquid(string name)
	{
		var liquid = new Mock<ILiquid>();
		liquid.Setup(x => x.Id).Returns((long)name.GetHashCode());
		liquid.Setup(x => x.Name).Returns(name);
		liquid.Setup(x => x.Density).Returns(1.0);
		liquid.Setup(x => x.RelativeEnthalpy).Returns(1.0);
		liquid.Setup(x => x.LiquidCountsAs(It.IsAny<ILiquid>())).Returns<ILiquid>(other => ReferenceEquals(other, liquid.Object));
		liquid.Setup(x => x.SolventVolumeRatio).Returns(1.0);
		return liquid;
	}

	private static Mock<ISolid> CreateSolid(string name)
	{
		var solid = new Mock<ISolid>();
		solid.Setup(x => x.Id).Returns((long)name.GetHashCode());
		solid.Setup(x => x.Name).Returns(name);
		solid.Setup(x => x.MaterialDescription).Returns(name);
		solid.Setup(x => x.SolventRatio).Returns(1.0);
		return solid;
	}
}
