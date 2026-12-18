#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Framework;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.RPG.Influences;
using MudSharp.Work;
using MudSharp.Work.Agriculture;
using MudSharp.Work.Crafts;
using MudSharp.Work.Projects;

namespace MudSharp_Unit_Tests;

[TestClass]
public class InfluenceWorkChecksTests
{
	[TestMethod]
	public void Craft_Maintenance_PassesCurrentAndBoundRoomAndInterruptibility()
	{
		var service = new Mock<IInfluenceService>();
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.Influences).Returns(service.Object);
		var room = Mock.Of<IRoom>(x => x.Id == 20);
		var actor = Mock.Of<ICharacter>(x => x.Gameworld == world.Object && x.Location == room);
		var craft = Mock.Of<ICraft>(x => x.Id == 42 && !x.Interruptable);
		InfluenceWork? observed = null;
		service.Setup(x => x.CheckWork(It.IsAny<InfluenceWork>()))
			.Callback<InfluenceWork>(x => observed = x)
			.Returns(InfluenceCheck.Refuse("Held"));
		var result = InfluenceWorkChecks.Craft(craft, actor, false, 19);
		Assert.IsFalse(result.Allowed);
		Assert.AreEqual("Held", result.Reason);
		Assert.IsNotNull(observed);
		Assert.AreEqual(InfluenceWorkKind.Craft, observed.Kind);
		Assert.AreEqual(42L, observed.DefinitionId);
		Assert.AreSame(room, observed.Site);
		Assert.AreEqual(19L, observed.BoundRoomId);
		Assert.IsFalse(observed.Interruptible);
		Assert.IsFalse(observed.Starting);
	}

	[TestMethod]
	public void Local_Maintenance_UsesProjectSiteRatherThanWorkerLocation()
	{
		var service = new Mock<IInfluenceService>();
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.Influences).Returns(service.Object);
		var site = Mock.Of<IRoom>(x => x.Id == 11);
		var actor = Mock.Of<ICharacter>(x => x.Location == Mock.Of<IRoom>());
		var project = Mock.Of<IProject>(x => x.Id == 5 && x.Gameworld == world.Object);
		InfluenceWork? observed = null;
		service.Setup(x => x.CheckWork(It.IsAny<InfluenceWork>()))
			.Callback<InfluenceWork>(x => observed = x).Returns(InfluenceCheck.Pass);
		Assert.IsTrue(InfluenceWorkChecks.Local(project, site, actor, false, 77).Allowed);
		Assert.IsNotNull(observed);
		Assert.AreSame(site, observed.Site);
		Assert.AreEqual(77L, observed.ActiveProjectId);
	}

	[TestMethod]
	public void Agriculture_UsesOperationTypeAndFieldRoom()
	{
		var service = new Mock<IInfluenceService>();
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.Influences).Returns(service.Object);
		var site = Mock.Of<IRoom>();
		var field = Mock.Of<IAgricultureField>(x => x.Gameworld == world.Object && x.Room == site);
		var operation = Mock.Of<IAgricultureOperation>(x => x.Id == 999 && x.OperationType == AgricultureOperationType.Sow);
		InfluenceWork? observed = null;
		service.Setup(x => x.CheckWork(It.IsAny<InfluenceWork>()))
			.Callback<InfluenceWork>(x => observed = x).Returns(InfluenceCheck.Pass);
		Assert.IsTrue(InfluenceWorkChecks.Agriculture(operation, field, null, false, 77).Allowed);
		Assert.IsNotNull(observed);
		Assert.AreEqual(InfluenceWorkKind.Agriculture, observed.Kind);
		Assert.AreEqual((long)AgricultureOperationType.Sow, observed.DefinitionId);
		Assert.AreSame(site, observed.Site);
		Assert.AreEqual(77L, observed.ActiveProjectId);
	}

	[TestMethod]
	public void UnconfiguredWorld_Passes()
	{
		var world = Mock.Of<IFuturemud>();
		var field = Mock.Of<IAgricultureField>(x => x.Gameworld == world);
		Assert.IsTrue(InfluenceWorkChecks.Agriculture(Mock.Of<IAgricultureOperation>(), field, null, true).Allowed);
	}
}
