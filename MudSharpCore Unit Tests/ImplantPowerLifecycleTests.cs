#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Framework;
using MudSharp.Form.Shape;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace MudSharp_Unit_Tests;

[TestClass]
public class ImplantPowerLifecycleTests
{
    [TestMethod]
    public void PlantFinaliseLoad_MissingOrAmbiguousSourceLeavesPlantSafelyUnpowered()
    {
        var missing = CreatePlant(out var missingComponents);
        missingComponents.Add(missing);
        missing.FinaliseLoad();
        Assert.IsFalse(missing.CanBeginDrawDown(1.0));
        Assert.IsFalse(missing.CanDrawdownSpike(1.0));

        var bareSupplyPlant = CreatePlant(out var bareSupplyComponents);
        bareSupplyComponents.Add(bareSupplyPlant);
        bareSupplyComponents.Add(new PowerSupplyGameItemComponent(proto: null!, bareSupplyPlant.Parent, temporary: true));
        bareSupplyPlant.FinaliseLoad();
        Assert.IsFalse(bareSupplyPlant.CanBeginDrawDown(1.0));
        StringAssert.Contains(bareSupplyPlant.ReportStatus(), "no compatible power source");

        var routedSourcePlant = CreatePlant(out var routedSourceComponents);
        routedSourceComponents.Add(routedSourcePlant);
        routedSourceComponents.Add(CreatePrimaryProducer().Object);
        routedSourceComponents.Add(new Mock<IImplantPowerSupply>().Object);
        routedSourcePlant.FinaliseLoad();
        Assert.IsFalse(routedSourcePlant.CanBeginDrawDown(1.0));

        var validDetachablePlant = CreatePlant(out var validDetachableComponents);
        validDetachableComponents.Add(validDetachablePlant);
        var detachableSupply = new PowerSupplyGameItemComponent(proto: null!, validDetachablePlant.Parent, temporary: true);
        validDetachableComponents.Add(detachableSupply);
        var connector = new Mock<IConnectable>();
        connector.SetupGet(x => x.Connections).Returns(new[] { new ConnectorType(Gender.Neuter, "power", true) });
        validDetachableComponents.Add(connector.Object);
        validDetachablePlant.FinaliseLoad();
        Assert.AreSame(detachableSupply, typeof(ImplantPowerPlantGameItemComponent)
            .GetField("_parentProducePower", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(validDetachablePlant));

        var ambiguous = CreatePlant(out var ambiguousComponents);
        ambiguousComponents.Add(ambiguous);
        ambiguousComponents.Add(CreatePrimaryProducer().Object);
        ambiguousComponents.Add(CreatePrimaryProducer().Object);
        ambiguous.FinaliseLoad();
        Assert.IsFalse(ambiguous.CanBeginDrawDown(1.0));
        Assert.IsFalse(ambiguous.CanDrawdownSpike(1.0));
        StringAssert.Contains(ambiguous.ReportStatus(), "no compatible power source");
    }

    [TestMethod]
    public void PlantBeginDrawdown_WaitsForUpstreamAllocationBeforePoweringConsumer()
    {
        var plant = CreatePlant(out _);
        var upstream = new Mock<IProducePower>();
        upstream.SetupGet(x => x.ProducingPower).Returns(true);
        upstream.Setup(x => x.CanBeginDrawDown(0.0)).Returns(true);

        Action? afterAllocation = null;
        upstream.As<IRefreshPowerDemand>()
            .Setup(x => x.RefreshPowerDemand(It.IsAny<Action>()))
            .Callback<Action>(callback => afterAllocation = callback);
        SetPrivateField(plant, "_parentProducePower", upstream.Object);
        SetPrivateField(plant, "_registeredUpstream", true);

        var consumer = new Mock<IConsumePower>();
        consumer.As<IReportPowerDemand>().SetupGet(x => x.RequestedPowerInWatts).Returns(12.0);
        consumer.SetupGet(x => x.PowerConsumptionInWatts).Returns(12.0);
        var cutInCount = 0;
        var cutOutCount = 0;
        consumer.Setup(x => x.OnPowerCutIn()).Callback(() => cutInCount++);
        consumer.Setup(x => x.OnPowerCutOut()).Callback(() => cutOutCount++);

        plant.OnPowerCutIn();
        plant.BeginDrawdown(consumer.Object);

        Assert.AreEqual(12.0, plant.RequestedPowerInWatts);
        Assert.AreEqual(0, cutInCount, "A late consumer must wait until the upstream allocation callback.");
        Assert.IsNotNull(afterAllocation);
        afterAllocation!();
        Assert.AreEqual(1, cutInCount);
        Assert.AreEqual(12.0, plant.PowerConsumptionInWatts);

        plant.EndDrawdown(consumer.Object);
        Assert.AreEqual(1, cutOutCount);
        Assert.AreEqual(0.0, plant.PowerConsumptionInWatts);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void ImplantPowerSupply_RegistersEveryConsumerRegardlessOfComponentOrder(bool loginBeforeConsumers)
    {
        var plant = new Mock<IImplantPowerPlant>();
        plant.SetupGet(x => x.Id).Returns(42);
        var plantItem = new Mock<IGameItem>();
        plantItem.Setup(x => x.GetItemType<IImplantPowerPlant>()).Returns(plant.Object);
        plant.SetupGet(x => x.Parent).Returns(plantItem.Object);
        var body = new Mock<IBody>();
        body.SetupGet(x => x.Implants).Returns(new[] { plant.Object });
        var implant = new Mock<IImplant>();
        implant.SetupGet(x => x.InstalledBody).Returns(body.Object);
        var parent = new Mock<IGameItem>();
        parent.SetupGet(x => x.Gameworld).Returns(Mock.Of<IFuturemud>());
        parent.Setup(x => x.GetItemType<IImplant>()).Returns(implant.Object);
        var supply = new ImplantPowerSupplyGameItemComponent(proto: null!, parent.Object, temporary: true)
        {
            PowerPlant = plant.Object
        };
        var first = new Mock<IConsumePower>();
        var second = new Mock<IConsumePower>();

        if (loginBeforeConsumers)
        {
            supply.Login();
            supply.BeginDrawdown(first.Object);
            supply.BeginDrawdown(second.Object);
        }
        else
        {
            supply.BeginDrawdown(first.Object);
            supply.BeginDrawdown(second.Object);
            supply.Login();
        }

        plant.Verify(x => x.BeginDrawdown(first.Object), Times.Once);
        plant.Verify(x => x.BeginDrawdown(second.Object), Times.Once);

        supply.Quit();

        plant.Verify(x => x.EndDrawdown(first.Object), Times.Once);
        plant.Verify(x => x.EndDrawdown(second.Object), Times.Once);
    }

    [TestMethod]
    public void RouterRemoval_CanReconnectAfterReinstallationWithoutLogout()
    {
        var router = new ImplantPowerRouterGameItemComponent(proto: null!, Mock.Of<IGameItem>(), temporary: true);
        var plant = new Mock<IImplantPowerPlant>();
        var body = new Mock<IBody>();
        body.SetupGet(x => x.Implants).Returns(new[] { plant.Object });
        SetPrivateField(router, "_active", true);
        var consumer = new Mock<IConsumePower>();

        router.InstallImplant(body.Object);
        router.BeginDrawdown(consumer.Object);
        router.RemoveImplant();
        router.InstallImplant(body.Object);
        router.Quit();

        plant.Verify(x => x.BeginDrawdown(router), Times.Exactly(2));
        plant.Verify(x => x.EndDrawdown(router), Times.Exactly(2));
    }

    [TestMethod]
    public void PlantInstall_DoesNotBroadcastPowerToUnregisteredImplants()
    {
        var plant = CreatePlant(out _);
        SetPrivateField(plant, "_powered", true);

        var unrelatedConsumer = new Mock<IConsumePower>();
        var unrelatedItem = new Mock<IGameItem>();
        unrelatedItem.Setup(x => x.GetItemType<IConsumePower>()).Returns(unrelatedConsumer.Object);
        var unrelatedImplant = new Mock<IImplant>();
        unrelatedImplant.SetupGet(x => x.Parent).Returns(unrelatedItem.Object);
        var body = new Mock<IBody>();
        body.SetupGet(x => x.Implants).Returns(new[] { unrelatedImplant.Object });

        plant.InstallImplant(body.Object);

        unrelatedConsumer.Verify(x => x.OnPowerCutIn(), Times.Never);
        unrelatedConsumer.Verify(x => x.OnPowerCutOut(), Times.Never);
    }

    [TestMethod]
    public void RouterPrefersPoweredSameBodyPlantOverWaitingPlant()
    {
        var prototype = TestObjectFactory.CreateUninitialized<ImplantPowerRouterGameItemComponentProto>();
        typeof(ImplantPowerRouterGameItemComponentProto).GetProperty(nameof(prototype.BaseEfficiencyMultiplier))!
            .SetValue(prototype, 1.0);
        var router = new ImplantPowerRouterGameItemComponent(prototype, Mock.Of<IGameItem>(), temporary: true);
        var waiting = new Mock<IImplantPowerPlant>();
        var powered = new Mock<IImplantPowerPlant>();
        powered.SetupGet(x => x.ProducingPower).Returns(true);
        powered.Setup(x => x.CanBeginDrawDown(It.IsAny<double>())).Returns(true);
        var body = new Mock<IBody>();
        body.SetupGet(x => x.Implants).Returns(new IImplant[] { waiting.Object, powered.Object });
        SetPrivateField(router, "_active", true);

        router.InstallImplant(body.Object);
        router.BeginDrawdown(new Mock<IConsumePower>().Object);
        router.Quit();

        waiting.Verify(x => x.BeginDrawdown(It.IsAny<IConsumePower>()), Times.Never);
        powered.Verify(x => x.BeginDrawdown(router), Times.Once);
        powered.Verify(x => x.EndDrawdown(router), Times.Once);
    }

    [TestMethod]
    public void RouterQuit_ReleasesOnlyItsRegisteredPlant()
    {
        var router = new ImplantPowerRouterGameItemComponent(proto: null!, Mock.Of<IGameItem>(), temporary: true);
        var registered = new Mock<IImplantPowerPlant>();
        var other = new Mock<IImplantPowerPlant>();
        var plants = (List<IImplantPowerPlant>)typeof(ImplantPowerRouterGameItemComponent)
            .GetField("_connectedPowerPlants", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(router)!;
        plants.Add(registered.Object);
        plants.Add(other.Object);
        SetPrivateField(router, "_active", true);

        var consumer = new Mock<IConsumePower>();
        router.BeginDrawdown(consumer.Object);
        router.Quit();

        registered.Verify(x => x.BeginDrawdown(router), Times.Once);
        registered.Verify(x => x.EndDrawdown(router), Times.Once);
        other.Verify(x => x.BeginDrawdown(It.IsAny<IConsumePower>()), Times.Never);
        other.Verify(x => x.EndDrawdown(It.IsAny<IConsumePower>()), Times.Never);
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public void ImplantContainers_EnableTheirPowerSourceOnInstallationAndRejoinItOnLogin(bool liquid)
    {
        var parent = new Mock<IGameItem>();
        parent.SetupGet(x => x.Gameworld).Returns(Mock.Of<IFuturemud>());
        var producer = new Mock<IProducePower>();
        parent.Setup(x => x.GetItemType<IProducePower>()).Returns(producer.Object);
        producer.Setup(x => x.BeginDrawdown(It.IsAny<IConsumePower>()))
            .Callback<IConsumePower>(x => x.OnPowerCutIn());
        ImplantBaseGameItemComponent device = liquid
            ? new ImplantLiquidContainerGameItemComponent(
                TestObjectFactory.CreateUninitialized<ImplantLiquidContainerGameItemComponentProto>(), parent.Object, temporary: true)
            : new ImplantContainerGameItemComponent(
                TestObjectFactory.CreateUninitialized<ImplantContainerGameItemComponentProto>(), parent.Object, temporary: true);
        var report = (IImplantReportStatus)device;
        device.Login();
        producer.Verify(x => x.BeginDrawdown(device), Times.Never);
        device.InstallImplant(Mock.Of<IBody>());
        StringAssert.Contains(report.ReportStatus(), "currently empty");
        device.Quit();
        StringAssert.Contains(report.ReportStatus(), "unpowered");
        device.Login();
        StringAssert.Contains(report.ReportStatus(), "currently empty");
        device.RemoveImplant();
        StringAssert.Contains(report.ReportStatus(), "unpowered");
        producer.Verify(x => x.BeginDrawdown(device), Times.Exactly(2));
        producer.Verify(x => x.EndDrawdown(device), Times.Exactly(2));
    }

    private static ImplantPowerPlantGameItemComponent CreatePlant(out List<IGameItemComponent> components)
    {
        var componentList = new List<IGameItemComponent>();
        components = componentList;
        var parent = new Mock<IGameItem>();
        parent.SetupGet(x => x.Gameworld).Returns(Mock.Of<IFuturemud>());
        parent.SetupGet(x => x.Components).Returns(componentList);
        parent.SetupGet(x => x.Quality).Returns(ItemQuality.Standard);
        var prototype = TestObjectFactory.CreateUninitialized<ImplantPowerPlantGameItemComponentProto>();
        typeof(ImplantPowerPlantGameItemComponentProto).GetProperty(nameof(prototype.BaseEfficiencyMultiplier))!
            .SetValue(prototype, 1.0);
        return new ImplantPowerPlantGameItemComponent(prototype, parent.Object, temporary: true);
    }

    private static Mock<IProducePower> CreatePrimaryProducer()
    {
        var producer = new Mock<IProducePower>();
        producer.SetupGet(x => x.PrimaryLoadTimePowerProducer).Returns(true);
        return producer;
    }

    private static void SetPrivateField(object target, string fieldName, object value)
    {
        target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(target, value);
    }
}
