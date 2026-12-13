#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Construction.Grids;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using System;
using System.Reflection;

namespace MudSharp_Unit_Tests;

[TestClass]
public class ElectricalGridAllocationTests
{
	[TestMethod]
	public void Recalculation_ShedsHighestIdFirst_AndAdmitsSmallestWaitingLoadThatFits()
	{
		var grid = CreateGrid();
		var producer = CreateProducer(100.0);
		grid.JoinGrid(producer.Object);
		var first = CreateConsumer(10, 50.0);
		var second = CreateConsumer(20, 50.0);
		var waiting = CreateConsumer(30, 40.0);
		grid.JoinGrid(first.Consumer.Object);
		grid.JoinGrid(second.Consumer.Object);
		Assert.AreEqual(100.0, grid.TotalDrawdown);
		grid.JoinGrid(waiting.Consumer.Object);
		Assert.AreEqual(100.0, grid.TotalDrawdown);

		producer.SetupGet(x => x.MaximumPowerInWatts).Returns(90.0);
		grid.RecalculateGrid();

		Assert.AreEqual(90.0, grid.TotalDrawdown);
		Assert.AreEqual(1, second.CutOutCount);
		Assert.AreEqual(0, first.CutOutCount);
		Assert.AreEqual(0, waiting.CutOutCount);
		Assert.AreEqual(0.0, second.ActualDraw);
	}

	[TestMethod]
	public void ConsumerAdmission_IsUnique_AndLeavingAnIdleConsumerDoesNotSendCutOut()
	{
		var grid = CreateGrid();
		var producer = CreateProducer(100.0);
		grid.JoinGrid(producer.Object);
		var consumer = CreateConsumer(1, 75.0);
		grid.JoinGrid(consumer.Consumer.Object);
		grid.JoinGrid(consumer.Consumer.Object);
		Assert.AreEqual(75.0, grid.TotalDrawdown);
		Assert.AreEqual(1, consumer.CutInCount);

		var waiting = CreateConsumer(2, 50.0);
		grid.JoinGrid(waiting.Consumer.Object);
		grid.LeaveGrid(waiting.Consumer.Object);

		Assert.AreEqual(0, waiting.CutInCount);
		Assert.AreEqual(0, waiting.CutOutCount);
		Assert.AreEqual(75.0, grid.TotalDrawdown);
	}

	[TestMethod]
	public void DrawdownPulse_RequiresFiniteNonnegativeWattageAndExactSpareCapacity()
	{
		var grid = CreateGrid();
		var producer = CreateProducer(100.0);
		grid.JoinGrid(producer.Object);
		var consumer = CreateConsumer(1, 60.0);
		grid.JoinGrid(consumer.Consumer.Object);

		Assert.IsTrue(((IElectricalGrid)grid).CanDrawdownSpike(40.0));
		Assert.IsTrue(grid.DrawdownSpike(40.0));
		Assert.IsFalse(((IElectricalGrid)grid).CanDrawdownSpike(40.01));
		Assert.IsFalse(grid.DrawdownSpike(40.01));
		Assert.IsFalse(((IElectricalGrid)grid).CanDrawdownSpike(-1.0));
		Assert.IsFalse(grid.DrawdownSpike(-1.0));
		Assert.IsFalse(((IElectricalGrid)grid).CanDrawdownSpike(double.NaN));
		Assert.IsFalse(grid.DrawdownSpike(double.NaN));
		Assert.IsFalse(((IElectricalGrid)grid).CanDrawdownSpike(double.PositiveInfinity));
		Assert.IsFalse(grid.DrawdownSpike(double.PositiveInfinity));
		Assert.AreEqual(60.0, grid.TotalDrawdown);
		Assert.AreEqual(0, consumer.CutOutCount);
	}

	[TestMethod]
	public void GridPowerSupply_OverloadDoesNotPowerWaitingRequest_AndWithdrawalAdmitsIt()
	{
		var gameworld = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var parent = new Mock<IGameItem>();
		parent.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		var room = SetPhysicalCustody(parent);
		var supply = new GridPowerSupplyGameItemComponent(CreateSupplyPrototype(gameworld.Object, 100.0),
			parent.Object, true);
		var grid = new ElectricalGrid(new MudSharp.Models.Grid
		{
			Id = 77,
			Definition = "<Definition></Definition>"
		}, gameworld.Object);
		grid.ExtendTo(room);
		supply.ElectricalGrid = grid;
		supply.Login();
		grid.JoinGrid(CreateProducer(100.0).Object);

		var first = CreateConsumer(10, 70.0);
		var waiting = CreateConsumer(20, 50.0);
		supply.BeginDrawdown(first.Consumer.Object);
		Assert.AreEqual(70.0, supply.PowerConsumptionInWatts);
		Assert.AreEqual(1, first.CutInCount);

		supply.BeginDrawdown(waiting.Consumer.Object);

		Assert.AreEqual(0, waiting.CutInCount);
		Assert.AreEqual(0.0, waiting.ActualDraw);
		Assert.AreEqual(1, first.CutOutCount);
		Assert.AreEqual(0.0, first.ActualDraw);
		Assert.AreEqual(0.0, supply.PowerConsumptionInWatts);

		supply.EndDrawdown(first.Consumer.Object);

		Assert.AreEqual(1, waiting.CutInCount);
		Assert.AreEqual(50.0, waiting.ActualDraw);
		Assert.AreEqual(50.0, supply.PowerConsumptionInWatts);
	}

	[TestMethod]
	public void MultipleProducers_ZeroDemandRequiresPositiveSupply_AndLoadsRecoverAfterReconnect()
	{
		var grid = CreateGrid();
		var firstProducer = CreateProducer(50.0);
		var secondProducer = CreateProducer(50.0);
		grid.JoinGrid(firstProducer.Object);
		var load = CreateConsumer(10, 70.0);
		var zeroDemand = CreateConsumer(20, 0.0);
		grid.JoinGrid(load.Consumer.Object);
		grid.JoinGrid(zeroDemand.Consumer.Object);

		Assert.AreEqual(0, load.CutInCount);
		Assert.AreEqual(1, zeroDemand.CutInCount);
		Assert.AreEqual(0.0, grid.TotalDrawdown);

		grid.JoinGrid(secondProducer.Object);
		Assert.AreEqual(1, load.CutInCount);
		Assert.AreEqual(70.0, grid.TotalDrawdown);
		grid.LeaveGrid(secondProducer.Object);
		Assert.AreEqual(1, load.CutOutCount);
		Assert.AreEqual(0, zeroDemand.CutOutCount);

		grid.LeaveGrid(firstProducer.Object);
		Assert.AreEqual(1, zeroDemand.CutOutCount);
		grid.JoinGrid(firstProducer.Object);
		Assert.AreEqual(2, zeroDemand.CutInCount);
		grid.JoinGrid(secondProducer.Object);

		Assert.AreEqual(2, load.CutInCount);
		Assert.AreEqual(1, load.CutOutCount);
		Assert.AreEqual(1, zeroDemand.CutOutCount);
		Assert.AreEqual(70.0, grid.TotalDrawdown);
	}

	[TestMethod]
	public void DeleteOfUnpersistedGrid_CutsOutAndDetachesEndpointsExactlyOnce()
	{
		var gameworld = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var parent = new Mock<IGameItem>();
		parent.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		var room = SetPhysicalCustody(parent);
		var supply = new GridPowerSupplyGameItemComponent(CreateSupplyPrototype(gameworld.Object, 100.0),
			parent.Object, true);
		var grid = new ElectricalGrid(new MudSharp.Models.Grid
		{
			Id = 0,
			Definition = "<Definition></Definition>"
		}, gameworld.Object);
		grid.ExtendTo(room);
		supply.ElectricalGrid = grid;
		supply.Login();
		grid.JoinGrid((IProducePower)supply);
		var consumer = CreateConsumer(10, 40.0);
		supply.BeginDrawdown(consumer.Consumer.Object);
		Assert.AreEqual(1, consumer.CutInCount);

		grid.Delete();

		Assert.IsNull(supply.ElectricalGrid);
		Assert.AreEqual(1, consumer.CutOutCount);
		Assert.AreEqual(0.0, grid.TotalSupply);
		Assert.AreEqual(0.0, grid.TotalDrawdown);
		grid.Delete();
		Assert.AreEqual(1, consumer.CutOutCount);
		gameworld.Verify(x => x.Destroy((IGrid)grid), Times.Once);
		Mock.Get(gameworld.Object.SaveManager).Verify(x => x.Abort(grid), Times.Once);
	}

	[TestMethod]
	public void ReentrantDrawdownDuringGridAdmission_DoesNotDeliverAnOverCapacityRequest()
	{
		var gameworld = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var parent = new Mock<IGameItem>();
		parent.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
		var room = SetPhysicalCustody(parent);
		var supply = new GridPowerSupplyGameItemComponent(CreateSupplyPrototype(gameworld.Object, 100.0),
			parent.Object, true);
		var grid = new ElectricalGrid(new MudSharp.Models.Grid
		{
			Id = 0,
			Definition = "<Definition></Definition>"
		}, gameworld.Object);
		grid.ExtendTo(room);
		var producer = CreateProducer(0.0);
		grid.JoinGrid(producer.Object);
		supply.ElectricalGrid = grid;
		supply.Login();

		var existing = CreateConsumer(10, 40.0);
		var reentrant = CreateConsumer(20, 80.0);
		supply.BeginDrawdown(existing.Consumer.Object);
		Assert.AreEqual(0, existing.CutInCount);
		Assert.AreEqual(0, reentrant.CutInCount);

		existing.Consumer.Setup(x => x.OnPowerCutIn()).Callback(() =>
		{
			existing.CutInCount++;
			existing.ActualDraw = 40.0;
			supply.BeginDrawdown(reentrant.Consumer.Object);
		});

		producer.SetupGet(x => x.MaximumPowerInWatts).Returns(100.0);
		grid.RecalculateGrid();

		Assert.AreEqual(1, existing.CutInCount);
		Assert.AreEqual(0.0, existing.ActualDraw);
		Assert.AreEqual(1, existing.CutOutCount);
		Assert.AreEqual(0, reentrant.CutInCount);
		Assert.AreEqual(0.0, reentrant.ActualDraw);
		Assert.AreEqual(0.0, supply.PowerConsumptionInWatts);
		Assert.AreEqual(0.0, grid.TotalDrawdown);
	}

	[TestMethod]
	public void Delete_ContinuesDetachingEndpointsWhenOneCutOutCallbackThrows()
	{
		var gameworld = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var grid = new ElectricalGrid(new MudSharp.Models.Grid
		{
			Id = 0,
			Definition = "<Definition></Definition>"
		}, gameworld.Object);
		var producer = CreateProducer(100.0);
		grid.JoinGrid(producer.Object);
		var faulty = CreateConsumer(10, 30.0);
		var healthy = CreateConsumer(20, 30.0);
		grid.JoinGrid(faulty.Consumer.Object);
		grid.JoinGrid(healthy.Consumer.Object);
		Assert.AreEqual(60.0, grid.TotalDrawdown);

		faulty.Consumer.Setup(x => x.OnPowerCutOut()).Callback(() =>
		{
			faulty.CutOutCount++;
			throw new InvalidOperationException("Test cut-out failure");
		});

		var exception = Assert.ThrowsExactly<AggregateException>(grid.Delete);
		Assert.IsInstanceOfType<InvalidOperationException>(exception.InnerException);
		Assert.AreEqual(0.0, grid.TotalSupply);
		Assert.AreEqual(0.0, grid.TotalDrawdown);
		Assert.AreEqual(1, faulty.CutOutCount);
		Assert.AreEqual(1, healthy.CutOutCount);

		grid.Delete();

		Assert.AreEqual(1, faulty.CutOutCount);
		Assert.AreEqual(1, healthy.CutOutCount);
		gameworld.Verify(x => x.Destroy((IGrid)grid), Times.Once);
		Mock.Get(gameworld.Object.SaveManager).Verify(x => x.Abort(grid), Times.Once);
	}

	private static ElectricalGrid CreateGrid()
	{
		return new ElectricalGrid(new MudSharp.Models.Grid
		{
			Id = 77,
			Definition = "<Definition></Definition>"
		}, new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock }.Object);
	}

	private static Mock<IProducePower> CreateProducer(double watts)
	{
		var producer = new Mock<IProducePower>();
		producer.SetupGet(x => x.MaximumPowerInWatts).Returns(watts);
		producer.SetupGet(x => x.ProducingPower).Returns(true);
		return producer;
	}

	private static ConsumerFixture CreateConsumer(long id, double requestedWatts)
	{
		var fixture = new ConsumerFixture();
		var consumer = new Mock<IConsumePower>();
		consumer.SetupGet(x => x.Id).Returns(id);
		consumer.As<IReportPowerDemand>().SetupGet(x => x.RequestedPowerInWatts).Returns(requestedWatts);
		consumer.SetupGet(x => x.PowerConsumptionInWatts).Returns(() => fixture.ActualDraw);
		consumer.Setup(x => x.OnPowerCutIn()).Callback(() =>
		{
			fixture.CutInCount++;
			fixture.ActualDraw = requestedWatts;
		});
		consumer.Setup(x => x.OnPowerCutOut()).Callback(() =>
		{
			fixture.CutOutCount++;
			fixture.ActualDraw = 0.0;
		});
		fixture.Consumer = consumer;
		return fixture;
	}

	private static GridPowerSupplyGameItemComponentProto CreateSupplyPrototype(IFuturemud gameworld,
		double watts)
	{
		var model = new MudSharp.Models.GameItemComponentProto
		{
			Id = 1,
			Name = "Grid Power Supply",
			Description = "Allocation test",
			RevisionNumber = 1,
			Definition = $"<Definition><Wattage>{watts}</Wattage></Definition>",
			EditableItem = new MudSharp.Models.EditableItem
			{
				RevisionStatus = (int)RevisionStatus.Current,
				RevisionNumber = 1
			}
		};

		return (GridPowerSupplyGameItemComponentProto)typeof(GridPowerSupplyGameItemComponentProto)
			.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null,
				[typeof(MudSharp.Models.GameItemComponentProto), typeof(IFuturemud)], null)!
			.Invoke([model, gameworld]);
	}

	private static IRoom SetPhysicalCustody(Mock<IGameItem> item)
	{
		var room = new Mock<IRoom>().Object;
		var body = new Mock<IBody>();
		body.SetupGet(x => x.Location).Returns(room);
		body.SetupGet(x => x.Actor).Returns(new Mock<ICharacter>().Object);
		item.SetupGet(x => x.InInventoryOf).Returns(body.Object);
		return room;
	}

	private sealed class ConsumerFixture
	{
		public Mock<IConsumePower> Consumer { get; set; } = null!;
		public double ActualDraw { get; set; }
		public int CutInCount { get; set; }
		public int CutOutCount { get; set; }
	}
}
