#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.Health;
using MudSharp.PerceptionEngine;

namespace MudSharp_Unit_Tests;

[TestClass]
public class ThermalImbalanceConsequenceModelTests
{
	[TestMethod]
	public void ContactHeat_CarriesExcessIntoCriticalOrganPenaltiesRegardlessOfSubdivision()
	{
		var whole = ThermalImbalanceConsequenceModel.ApplyLoad(BodyTemperatureStatus.NormalTemperature, 0, 930, 100, -100);
		var split = (Status: BodyTemperatureStatus.NormalTemperature, Progress: 0.0);
		for (var i = 0; i < 93; i++)
			split = ThermalImbalanceConsequenceModel.ApplyLoad(split.Status, split.Progress, 10, 100, -100);

		Assert.AreEqual(whole, split);
		Assert.AreEqual(BodyTemperatureStatus.CriticalHyperthermia, whole.Status);
		Assert.AreEqual(430, whole.Progress, 1e-9);
		Assert.AreEqual(0.53, ThermalImbalanceConsequenceModel.OrganPenaltySeverity(whole.Status, whole.Progress,
			100, -100, 0.1, 9), 1e-9);
	}

	[TestMethod]
	public void ContactHeat_CancelsColdDebtAndRejectsNonFiniteChanges()
	{
		var cold = BodyTemperatureStatus.MildHypothermia;
		var warmed = ThermalImbalanceConsequenceModel.ApplyLoad(cold, -50, 275, 100, -120);
		Assert.AreEqual((BodyTemperatureStatus.NormalTemperature, 25.0), warmed);
		Assert.AreEqual((cold, -50.0), ThermalImbalanceConsequenceModel.ApplyLoad(cold, -50, double.PositiveInfinity, 100, -120));
	}

	[TestMethod]
	public void Recovery_DoesNotIncreaseCriticalOrganPenalties()
	{
		Assert.AreEqual(0, ThermalImbalanceConsequenceModel.CriticalProgressSeverity(
			BodyTemperatureStatus.CriticalHyperthermia, -90, 100, -100, 5), 1e-9);
		Assert.AreEqual(0, ThermalImbalanceConsequenceModel.CriticalProgressSeverity(
			BodyTemperatureStatus.CriticalHypothermia, 90, 100, -100, 5), 1e-9);
	}

	[TestMethod]
	[DataRow(Temperature.Warm, BodyTemperatureStatus.NormalTemperature, BodyTemperatureStatus.VeryMildHyperthermia)]
	[DataRow(Temperature.Cool, BodyTemperatureStatus.NormalTemperature, BodyTemperatureStatus.VeryMildHypothermia)]
	[DataRow(Temperature.Temperate, BodyTemperatureStatus.ModerateHypothermia, BodyTemperatureStatus.NormalTemperature)]
	[DataRow(Temperature.Temperate, BodyTemperatureStatus.ModerateHyperthermia, BodyTemperatureStatus.NormalTemperature)]
	public void AmbientTick_LargeConfiguredStepsStopAtEquilibrium(
		Temperature room, BodyTemperatureStatus start, BodyTemperatureStatus target)
	{
		var world = new Mock<IFuturemud>();
		world.Setup(x => x.GetStaticBool(ThermalImbalanceConsequenceModel.EnabledStaticConfiguration)).Returns(true);
		world.Setup(x => x.GetStaticDouble("TemperatureImbalanceBasePerTenSeconds")).Returns(500);
		world.Setup(x => x.GetStaticDouble("TemperatureImbalanceHotterThreshold")).Returns(100);
		world.Setup(x => x.GetStaticDouble("TemperatureImbalanceColderThreshold")).Returns(-100);
		var owner = new Mock<IPerceivable>();
		owner.SetupGet(x => x.Gameworld).Returns(world.Object);
		owner.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		var thermal = new ThermalImbalance(owner.Object) { TemperatureStatus = start };
		thermal.TenSecondProgress(room);
		Assert.AreEqual(target, thermal.TemperatureStatus);
		Assert.AreEqual(0, thermal.ImbalanceProgress, 1e-9);
		if (room == Temperature.Temperate)
			owner.Verify(x => x.RemoveEffect(thermal, It.IsAny<bool>()), Times.Once);
		else
		{
			thermal.TenSecondProgress(room);
			Assert.AreEqual(target, thermal.TemperatureStatus);
			Assert.AreEqual(0, thermal.ImbalanceProgress, 1e-9);
			owner.Verify(x => x.RemoveEffect(thermal, It.IsAny<bool>()), Times.Never);
		}
	}

	[TestMethod]
	public void ContactHeat_CoolsOnlyAfterRemovingTheSourceAndPreservesAMultiStageLoad()
	{
		var world = new Mock<IFuturemud>();
		world.Setup(x => x.GetStaticBool(ThermalImbalanceConsequenceModel.EnabledStaticConfiguration)).Returns(true);
		world.Setup(x => x.GetStaticDouble("TemperatureImbalanceBasePerTenSeconds")).Returns(10);
		world.Setup(x => x.GetStaticDouble("TemperatureImbalanceHotterThreshold")).Returns(100);
		world.Setup(x => x.GetStaticDouble("TemperatureImbalanceColderThreshold")).Returns(-100);
		var owner = new Mock<IPerceivable>();
		owner.SetupGet(x => x.Gameworld).Returns(world.Object);
		owner.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		var thermal = new ThermalImbalance(owner.Object);
		thermal.ApplyHeat(305);
		Assert.AreEqual(BodyTemperatureStatus.ModerateHyperthermia, thermal.TemperatureStatus);
		Assert.AreEqual(5, thermal.ImbalanceProgress, 1e-9);
		thermal.TenSecondProgress(Temperature.Temperate);
		Assert.AreEqual(BodyTemperatureStatus.ModerateHyperthermia, thermal.TemperatureStatus);
		Assert.AreEqual(-5, thermal.ImbalanceProgress, 1e-9);
		owner.Verify(x => x.RemoveEffect(thermal, It.IsAny<bool>()), Times.Never);
		// At ten points per tick, 300 of the 305 points have dissipated by tick 30.
		for (var i = 1; i < 30; i++) thermal.TenSecondProgress(Temperature.Temperate);
		Assert.AreEqual(BodyTemperatureStatus.VeryMildHyperthermia, thermal.TemperatureStatus);
		Assert.AreEqual(-95, thermal.ImbalanceProgress, 1e-9);
		owner.Verify(x => x.RemoveEffect(thermal, It.IsAny<bool>()), Times.Never);
		thermal.TenSecondProgress(Temperature.Temperate);
		Assert.AreEqual(BodyTemperatureStatus.NormalTemperature, thermal.TemperatureStatus);
		Assert.AreEqual(0, thermal.ImbalanceProgress, 1e-9);
		owner.Verify(x => x.RemoveEffect(thermal, It.IsAny<bool>()), Times.Once);
	}

    [TestMethod]
    public void StageSeverity_VeryMildStages_HaveNoMechanicalPenalty()
    {
        Assert.AreEqual(0.0,
            ThermalImbalanceConsequenceModel.StageSeverity(BodyTemperatureStatus.VeryMildHypothermia));
        Assert.AreEqual(0.0,
            ThermalImbalanceConsequenceModel.StageSeverity(BodyTemperatureStatus.VeryMildHyperthermia));
    }

    [TestMethod]
    public void MovementDelayMultiplier_SevereHypothermia_InterpolatesFromConfiguredMaximum()
    {
        double result = ThermalImbalanceConsequenceModel.MovementDelayMultiplier(
            BodyTemperatureStatus.SevereHypothermia,
            2.0,
            1.5);

        Assert.AreEqual(1.7, result, 0.0001);
    }

    [TestMethod]
    public void StaminaMultiplier_SevereHyperthermia_InterpolatesFromConfiguredMaximum()
    {
        double result = ThermalImbalanceConsequenceModel.StaminaMultiplier(
            BodyTemperatureStatus.SevereHyperthermia,
            1.5,
            1.75);

        Assert.AreEqual(1.525, result, 0.0001);
    }

    [TestMethod]
    public void StaminaRegenerationMultiplier_CriticalHyperthermia_UsesConfiguredMinimum()
    {
        double result = ThermalImbalanceConsequenceModel.StaminaRegenerationMultiplier(
            BodyTemperatureStatus.CriticalHyperthermia,
            0.5,
            0.4);

        Assert.AreEqual(0.4, result, 0.0001);
    }

    [TestMethod]
    public void OrganPenaltySeverity_SevereStage_UsesConfiguredFloorOnly()
    {
        double result = ThermalImbalanceConsequenceModel.OrganPenaltySeverity(
            BodyTemperatureStatus.SevereHyperthermia,
            0.0,
            1800.0,
            -1800.0,
            0.1,
            8.0);

        Assert.AreEqual(0.1, result, 0.0001);
    }

    [TestMethod]
    public void OrganPenaltySeverity_CriticalStage_RampsWithProgressAndClamps()
    {
        double halfway = ThermalImbalanceConsequenceModel.OrganPenaltySeverity(
            BodyTemperatureStatus.CriticalHyperthermia,
            7200.0,
            1800.0,
            -1800.0,
            0.1,
            8.0);
        double capped = ThermalImbalanceConsequenceModel.OrganPenaltySeverity(
            BodyTemperatureStatus.CriticalHypothermia,
            -20000.0,
            1800.0,
            -1800.0,
            0.1,
            8.0);

        Assert.AreEqual(0.55, halfway, 0.0001);
        Assert.AreEqual(1.0, capped, 0.0001);
    }
}
