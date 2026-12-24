#nullable enable

using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Shops;
using MudSharp.GameItems;

namespace MudSharp_Unit_Tests.Economy;

[TestClass]
public class RestaurantDeliveryTests
{
	private sealed class Kitchen
	{
		public Mock<IRoom> Source { get; } = new();
		public Mock<IRoom> DiningRoom { get; } = new();
		public Mock<ICharacter> Guest { get; } = new();
		public Mock<IBody> Body { get; } = new();
		public Mock<IGameItem> Meal { get; } = new();
		public Mock<IRestaurant> Shop { get; } = new();
		public List<IGameItem> OnPass { get; } = [];
		public IRoom? Location { get; set; }

		public Kitchen()
		{
			Location = Source.Object;
			Meal.Setup(x => x.Equals(It.IsAny<IGameItem>()))
				.Returns((IGameItem other) => ReferenceEquals(other, Meal.Object));
			OnPass.Add(Meal.Object);
			Shop.SetupGet(x => x.KitchenRooms).Returns([Source.Object]);
			Source.SetupGet(x => x.GameItems).Returns(OnPass);
			Meal.SetupGet(x => x.Location).Returns(() => Location);
			Meal.Setup(x => x.Get(null!)).Callback(() =>
			{
				OnPass.Remove(Meal.Object);
				Location = null;
			}).Returns(Meal.Object);
			Guest.SetupGet(x => x.Body).Returns(Body.Object);
			Guest.SetupGet(x => x.Location).Returns(DiningRoom.Object);
			DiningRoom.Setup(x => x.Insert(Meal.Object, true)).Callback(() => Location = DiningRoom.Object);
		}

		public bool Deliver() => Restaurant.TryDeliverAutomatically(Shop.Object, Guest.Object, Meal.Object);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void StaffedService_PlatesWithinReachAndReleasesTheWorkSurface(bool permitted)
	{
		var kitchen = new Kitchen();
		kitchen.Guest.SetupGet(x => x.Location).Returns(kitchen.Source.Object);
		kitchen.Guest.SetupGet(x => x.RoomLayer).Returns(RoomLayer.InTrees);
		var plate = new Mock<IGameItem>();
		plate.SetupProperty(x => x.RoomLayer);
		IRoom? location = null;
		plate.SetupGet(x => x.Location).Returns(() => location!);
		kitchen.Source.Setup(x => x.Insert(plate.Object, true)).Callback(() => location = kitchen.Source.Object);
		// Extraction alone does not clear an item's direct location in a real room.
		plate.Setup(x => x.Get(null!)).Callback(() =>
		{
			kitchen.Source.Object.Extract(plate.Object);
			location = null;
		}).Returns(plate.Object);
		kitchen.Body.Setup(x => x.CanPut(kitchen.Meal.Object, plate.Object, null, 0, false)).Returns(() =>
		{
			Assert.AreSame(kitchen.Source.Object, location);
			Assert.AreEqual(RoomLayer.InTrees, plate.Object.RoomLayer);
			return permitted;
		});

		Assert.AreEqual(permitted, Restaurant.TryPutPreparedItem(kitchen.Guest.Object, kitchen.Meal.Object, plate.Object));

		Assert.IsNull(location);
		plate.Verify(x => x.Get(null!), Times.Once);
		kitchen.Source.Verify(x => x.Extract(plate.Object), Times.Once);
		kitchen.Body.Verify(x => x.Put(kitchen.Meal.Object, plate.Object, null, 0, null, false, false),
			permitted ? Times.Once() : Times.Never());
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void StaffedService_LeavesTransferredPlatesWithTheirNewCustodian(bool pickedUp)
	{
		var kitchen = new Kitchen();
		kitchen.Guest.SetupGet(x => x.Location).Returns(kitchen.Source.Object);
		var plate = new Mock<IGameItem>();
		IRoom? location = null;
		plate.SetupGet(x => x.Location).Returns(() => location!);
		kitchen.Source.Setup(x => x.Insert(plate.Object, true)).Callback(() => location = kitchen.Source.Object);
		kitchen.Body.Setup(x => x.CanPut(kitchen.Meal.Object, plate.Object, null, 0, false)).Returns(true);
		kitchen.Body.Setup(x => x.Put(kitchen.Meal.Object, plate.Object, null, 0, null, false, false)).Callback(() =>
		{
			if (pickedUp)
			{
				plate.SetupGet(x => x.InInventoryOf).Returns(kitchen.Body.Object);
			}
			else
			{
				location = kitchen.DiningRoom.Object;
			}
		});

		Assert.IsFalse(Restaurant.TryPutPreparedItem(kitchen.Guest.Object, kitchen.Meal.Object, plate.Object));
		kitchen.Body.Verify(x => x.Put(kitchen.Meal.Object, plate.Object, null, 0, null, false, false), Times.Once);
		kitchen.Source.Verify(x => x.Extract(plate.Object), Times.Never);
		plate.Verify(x => x.Get(null!), Times.Never);
		plate.Verify(x => x.Delete(), Times.Never);
	}

	[TestMethod]
	public void StaffedService_WhenAPutHookFailsAfterPlating_LeavesTheMealInReach()
	{
		var kitchen = new Kitchen();
		kitchen.Guest.SetupGet(x => x.Location).Returns(kitchen.Source.Object);
		var plate = new Mock<IGameItem>();
		IRoom? location = null;
		plate.SetupGet(x => x.Location).Returns(() => location!);
		kitchen.Source.Setup(x => x.Insert(plate.Object, true)).Callback(() => location = kitchen.Source.Object);
		kitchen.Source.Setup(x => x.Extract(plate.Object)).Callback(() => location = null);
		kitchen.Body.Setup(x => x.CanPut(kitchen.Meal.Object, plate.Object, null, 0, false)).Returns(true);
		kitchen.Body.Setup(x => x.Put(kitchen.Meal.Object, plate.Object, null, 0, null, false, false)).Callback(() =>
		{
			kitchen.Meal.SetupGet(x => x.ContainedIn).Returns(plate.Object);
			throw new InvalidOperationException("Inventory hook failed after transfer");
		});

		Assert.ThrowsExactly<InvalidOperationException>(() =>
			Restaurant.TryPutPreparedItem(kitchen.Guest.Object, kitchen.Meal.Object, plate.Object));
		Assert.AreSame(plate.Object, kitchen.Meal.Object.ContainedIn);
		Assert.AreSame(kitchen.Source.Object, location);
		kitchen.Source.Verify(x => x.Extract(plate.Object), Times.Never);
		plate.Verify(x => x.Get(null!), Times.Never);
	}

	[TestMethod]
	public void AutomatedService_ClearsTheKitchenBeforeOfferingTheExactItem()
	{
		var kitchen = new Kitchen();
		kitchen.Body.Setup(x => x.GetWithoutMerge(kitchen.Meal.Object, true, true))
			.Callback(() => Assert.IsEmpty(kitchen.OnPass)).Returns(kitchen.Meal.Object);
		Assert.IsTrue(kitchen.Deliver());
		kitchen.Body.Verify(x => x.GetWithoutMerge(kitchen.Meal.Object, true, true), Times.Once);
		kitchen.DiningRoom.Verify(x => x.Insert(It.IsAny<IGameItem>(), It.IsAny<bool>()), Times.Never);
	}

	[TestMethod]
	public void AutomatedService_FullHandsLeaveOneSeparateItemAtTheDestination()
	{
		var kitchen = new Kitchen();
		Assert.IsTrue(kitchen.Deliver());
		Assert.IsEmpty(kitchen.OnPass);
		Assert.AreSame(kitchen.DiningRoom.Object, kitchen.Location);
		kitchen.DiningRoom.Verify(x => x.Insert(kitchen.Meal.Object, true), Times.Once);
	}

	[TestMethod]
	public void AutomatedService_LeavesAnItemMovedByARemovalCallbackAlone()
	{
		var kitchen = new Kitchen();
		var elsewhere = Mock.Of<IRoom>();
		kitchen.Meal.Setup(x => x.Get(null!)).Callback(() => kitchen.Location = elsewhere).Returns(kitchen.Meal.Object);
		Assert.IsFalse(kitchen.Deliver());
		Assert.AreSame(elsewhere, kitchen.Location);
		kitchen.Body.Verify(x => x.GetWithoutMerge(It.IsAny<IGameItem>(), true, true), Times.Never);
		kitchen.DiningRoom.Verify(x => x.Insert(It.IsAny<IGameItem>(), It.IsAny<bool>()), Times.Never);
	}

	[TestMethod]
	public void AutomatedService_DoesNotRetrieveSomeoneElsesItem()
	{
		var kitchen = new Kitchen { Location = Mock.Of<IRoom>() };
		Assert.IsFalse(kitchen.Deliver());
		kitchen.Location = kitchen.Source.Object;
		kitchen.Meal.SetupGet(x => x.InInventoryOf).Returns(Mock.Of<IBody>());
		Assert.IsFalse(kitchen.Deliver());
		kitchen.Meal.Verify(x => x.Get(null!), Times.Never);
		kitchen.Body.Verify(x => x.GetWithoutMerge(It.IsAny<IGameItem>(), true, true), Times.Never);
	}
}
