#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Framework;
using MudSharp.Construction.Grids;
using MudSharp.Framework.Revision;
using MudSharp.Form.Shape;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Movement;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PortablePowerLifecycleTests
{
    [TestMethod]
    public void GridPowerSupply_RegistersOnlyWhileItsPhysicalCustodyIsCovered()
    {
        var gameworld = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
        var coveredRoom = new Mock<IRoom>().Object;
        var uncoveredRoom = new Mock<IRoom>().Object;
        var currentRoom = uncoveredRoom;
        var carrier = new Mock<ICharacter>();
        var body = new Mock<IBody>();
        body.SetupGet(x => x.Actor).Returns(carrier.Object);
        body.SetupGet(x => x.Location).Returns(() => currentRoom);
        var parent = new Mock<IGameItem>();
        parent.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
        parent.SetupGet(x => x.InInventoryOf).Returns(body.Object);

        var component = new GridPowerSupplyGameItemComponent(CreateGridPrototype(gameworld.Object), parent.Object, true);
        var grid = new Mock<IElectricalGrid>();
        grid.SetupGet(x => x.Locations).Returns([coveredRoom]);
        component.ElectricalGrid = grid.Object;

        component.Login();
        grid.Verify(x => x.JoinGrid((IConsumePower)component), Times.Never);

        currentRoom = coveredRoom;
        carrier.Raise(x => x.OnLocationChanged += null, carrier.Object, null!);
        grid.Verify(x => x.JoinGrid((IConsumePower)component), Times.Once);

        currentRoom = uncoveredRoom;
        carrier.Raise(x => x.OnLocationChanged += null, carrier.Object, null!);
        grid.Verify(x => x.LeaveGrid((IConsumePower)component), Times.Once);
        Assert.AreSame(grid.Object, component.ElectricalGrid, "Leaving coverage must retain the builder's grid assignment.");
    }

    [TestMethod]
    public void GridPowerSupply_RefreshCallbackWaitsForAllocationAndIgnoresQuitComponent()
    {
        var gameworld = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
        var room = new Mock<IRoom>().Object;
        var carrier = new Mock<ICharacter>();
        var body = new Mock<IBody>();
        body.SetupGet(x => x.Actor).Returns(carrier.Object);
        body.SetupGet(x => x.Location).Returns(room);
        var parent = new Mock<IGameItem>();
        parent.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
        parent.SetupGet(x => x.InInventoryOf).Returns(body.Object);
        var component = new GridPowerSupplyGameItemComponent(CreateGridPrototype(gameworld.Object), parent.Object, true);
        var grid = new Mock<IElectricalGrid>();
        grid.SetupGet(x => x.Locations).Returns([room]);
        Action? allocation = null;
        grid.Setup(x => x.RecalculateGrid(It.IsAny<Action>()))
            .Callback<Action>(callback => allocation = callback);
        component.ElectricalGrid = grid.Object;
        component.Login();

        var callbackRan = false;
        ((IRefreshPowerDemand)component).RefreshPowerDemand(() => callbackRan = true);
        Assert.IsFalse(callbackRan);
        component.Quit();
        allocation!();
        Assert.IsFalse(callbackRan, "A completed allocation must not revive a component that has quit.");
    }

    [TestMethod]
    public void PowerSupply_QuitAndRelogin_ReleasesAndReacquiresItsExactUpstreamSource()
    {
        var gameworld = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
        var parent = new Mock<IGameItem>();
        parent.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
        var peerParent = new Mock<IGameItem>();
        var source = new Mock<IProducePower>();
        source.SetupGet(x => x.Parent).Returns(peerParent.Object);
        source.SetupGet(x => x.PrimaryExternalConnectionPowerProducer).Returns(true);
        source.SetupGet(x => x.ProducingPower).Returns(true);
        peerParent.Setup(x => x.GetItemTypes<IProducePower>()).Returns([source.Object]);
        var peer = new Mock<IConnectable>();
        peer.SetupGet(x => x.Parent).Returns(peerParent.Object);
        var port = new ConnectorType(Gender.Male, "power", powered: true);
        var peerPort = new ConnectorType(Gender.Female, "power", powered: true);
        parent.SetupGet(x => x.ConnectedItems).Returns([Tuple.Create(port, peer.Object)]);
        var component = new PowerSupplyGameItemComponent(CreatePowerSupplyPrototype(gameworld.Object), parent.Object, true);

        component.Login();
        component.Login();
        source.Verify(x => x.BeginDrawdown(component), Times.Once);
        parent.Raise(x => x.OnDisconnected += null, peer.Object, peerPort);
        source.Verify(x => x.EndDrawdown(component), Times.Once,
            "A disconnect initiated from the opposite gendered connector must release the source registration.");
        component.Quit();
        source.Verify(x => x.EndDrawdown(component), Times.Once);

        component.Login();
        source.Verify(x => x.BeginDrawdown(component), Times.Exactly(2));
        component.Quit();
        source.Verify(x => x.EndDrawdown(component), Times.Exactly(2));
    }

    [TestMethod]
    public void PowerSupply_RefreshCallbackFromOldSource_IsIgnoredAfterQuit()
    {
        var gameworld = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
        var parent = new Mock<IGameItem>();
        parent.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
        var peerParent = new Mock<IGameItem>();
        var source = new Mock<IProducePower>();
        source.SetupGet(x => x.Parent).Returns(peerParent.Object);
        source.SetupGet(x => x.PrimaryExternalConnectionPowerProducer).Returns(true);
        var refresh = source.As<IRefreshPowerDemand>();
        Action? allocation = null;
        refresh.Setup(x => x.RefreshPowerDemand(It.IsAny<Action>())).Callback<Action>(callback => allocation = callback);
        peerParent.Setup(x => x.GetItemTypes<IProducePower>()).Returns([source.Object]);
        var peer = new Mock<IConnectable>();
        peer.SetupGet(x => x.Parent).Returns(peerParent.Object);
        parent.SetupGet(x => x.ConnectedItems).Returns([
            Tuple.Create(new ConnectorType(Gender.Neuter, "power"), peer.Object)
        ]);
        var component = new PowerSupplyGameItemComponent(CreatePowerSupplyPrototype(gameworld.Object), parent.Object, true);
        component.Login();

        var callbackRan = false;
        ((IRefreshPowerDemand)component).RefreshPowerDemand(() => callbackRan = true);
        Assert.IsFalse(callbackRan);
        component.Quit();
        allocation!();
        Assert.IsFalse(callbackRan);
    }

    private static GridPowerSupplyGameItemComponentProto CreateGridPrototype(IFuturemud gameworld) =>
        (GridPowerSupplyGameItemComponentProto)CreatePrototype(typeof(GridPowerSupplyGameItemComponentProto), gameworld, "Grid Power Supply");

    private static PowerSupplyGameItemComponentProto CreatePowerSupplyPrototype(IFuturemud gameworld) =>
        (PowerSupplyGameItemComponentProto)CreatePrototype(typeof(PowerSupplyGameItemComponentProto), gameworld, "Power Supply");

    private static object CreatePrototype(Type prototypeType, IFuturemud gameworld, string name)
    {
        var model = new MudSharp.Models.GameItemComponentProto
        {
            Id = 1,
            Name = name,
            Description = "Portable power lifecycle test",
            RevisionNumber = 1,
            Definition = "<Definition><Wattage>50</Wattage></Definition>",
            EditableItem = new MudSharp.Models.EditableItem
            {
                RevisionStatus = (int)RevisionStatus.Current,
                RevisionNumber = 1
            }
        };

        return prototypeType.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null,
            [typeof(MudSharp.Models.GameItemComponentProto), typeof(IFuturemud)], null)!
            .Invoke([model, gameworld]);
    }
}
