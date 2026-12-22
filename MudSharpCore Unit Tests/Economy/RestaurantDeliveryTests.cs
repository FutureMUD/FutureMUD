#nullable enable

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
