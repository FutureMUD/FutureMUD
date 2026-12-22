#nullable enable

using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Property;
using MudSharp.Framework.Save;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using NativeBody = MudSharp.Body.Implementations.Body;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PropertyKeyHandoverTests
{
	private static Mock<IPropertyKey> Key(long id, bool returned = true)
	{
		var key = new Mock<IPropertyKey>();
		key.SetupGet(x => x.Id).Returns(id);
		key.SetupProperty(x => x.IsReturned, returned);
		key.SetupProperty(x => x.GameItem, Mock.Of<IGameItem>());
		return key;
	}

	[TestMethod]
	public void Purchase_IssuesOnlyReturnedKeysAndLeavesGuestKeysAtHotel()
	{
		var owner = Mock.Of<ICharacter>();
		var property = new Mock<IProperty>();
		var main = Key(1);
		var issued = Key(2, false);
		var guest = Key(3);
		var hotelRoom = new Mock<IHotelRoom>();
		hotelRoom.SetupGet(x => x.Keys).Returns([guest.Object]);
		hotelRoom.SetupGet(x => x.Listed).Returns(true);
		property.SetupGet(x => x.HotelRooms).Returns([hotelRoom.Object]);
		property.SetupGet(x => x.IsApprovedHotel).Returns(true);
		property.SetupGet(x => x.PropertyKeys).Returns([main.Object, issued.Object, guest.Object]);
		property.Setup(x => x.IsAuthorisedOwner(owner)).Returns(true);
		Assert.AreSame(main.Object, PropertyModule.CollectablePropertyKeys(property.Object, owner).Single());
		Assert.IsEmpty(PropertyModule.CollectablePropertyKeys(property.Object, Mock.Of<ICharacter>()));
		hotelRoom.SetupGet(x => x.Listed).Returns(false);
		hotelRoom.SetupGet(x => x.ActiveRental).Returns(Mock.Of<IHotelRoomRental>());
		Assert.AreSame(main.Object, PropertyModule.CollectablePropertyKeys(property.Object, owner).Single());
	}

	[TestMethod]
	public void SaleUnderLease_OnlyLeaseholderCanCollect()
	{
		var owner = Mock.Of<ICharacter>();
		var tenant = Mock.Of<ICharacter>();
		var property = new Mock<IProperty>();
		var key = Key(5);
		property.SetupGet(x => x.Lease).Returns(Mock.Of<IPropertyLease>());
		property.SetupGet(x => x.PropertyKeys).Returns([key.Object]);
		property.Setup(x => x.IsAuthorisedOwner(owner)).Returns(true);
		property.Setup(x => x.IsAuthorisedLeaseHolder(tenant)).Returns(true);
		Assert.IsEmpty(PropertyModule.CollectablePropertyKeys(property.Object, owner));
		Assert.AreSame(key.Object, PropertyModule.CollectablePropertyKeys(property.Object, tenant).Single());
	}

	[TestMethod]
	public void FullHands_CollectLaterExactlyOnceWithoutDroppingKey()
	{
		var actor = new Mock<ICharacter>();
		var body = new Mock<IBody>();
		actor.SetupGet(x => x.Body).Returns(body.Object);
		var key = Key(1);
		var item = key.Object.GameItem;
		body.SetupSequence(x => x.GetWithoutMerge(item, true, true)).Returns((IGameItem?)null).Returns(item);
		Assert.IsNull(PropertyModule.TryHandOverKeys(actor.Object, [key.Object]));
		Assert.IsTrue(key.Object.IsReturned);
		Mock.Get(item).Verify(x => x.Login(), Times.Never);
		Assert.AreSame(item, PropertyModule.TryHandOverKeys(actor.Object, [key.Object]));
		Assert.IsFalse(key.Object.IsReturned);
		Assert.IsNull(PropertyModule.TryHandOverKeys(actor.Object, [key.Object]));
		Mock.Get(item).Verify(x => x.Login(), Times.Once);
		body.Verify(x => x.GetWithoutMerge(item, true, true), Times.Exactly(2));
	}

	[TestMethod]
	public void FullHands_BundleStaysInCustodyBeforeAnyKeyMoves()
	{
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.Body).Returns(Mock.Of<IBody>());
		var keys = new[] { Key(1).Object, Key(2).Object, Key(3).Object };
		Assert.IsNull(PropertyModule.TryHandOverKeys(actor.Object, keys));
		Assert.IsTrue(keys.All(key => key.IsReturned && key.GameItem.ContainedIn is null));
	}

	[TestMethod]
	[DoNotParallelize]
	public void BundleRejectedAfterPreflight_DissolvesWithoutDroppingOrDeletingKeys()
	{
		var actor = new Mock<ICharacter>();
		var body = new Mock<IBody>();
		actor.SetupGet(x => x.Body).Returns(body.Object);
		var keys = new[] { Key(3).Object, Key(4).Object, Key(5).Object };
		foreach (var key in keys)
		{
			Mock.Get(key.GameItem).SetupProperty(x => x.ContainedIn);
			Mock.Get(key.GameItem).Setup(x => x.Equals(It.IsAny<IGameItem>()))
				.Returns((IGameItem other) => ReferenceEquals(other, key.GameItem));
		}

		body.Setup(x => x.CanGet(keys[0].GameItem, 0, It.IsAny<ItemCanGetIgnore>())).Returns(true);
		var parent = new Mock<IGameItem>();
		var pile = new PileGameItemComponent((PileGameItemComponentProto)null!, parent.Object, temporary: true);
		parent.Setup(x => x.GetItemType<PileGameItemComponent>()).Returns(pile);
		var prototype = new Mock<IGameItemProto>();
		prototype.Setup(x => x.CreateNew(null)).Returns(parent.Object);
		body.Setup(x => x.GetWithoutMerge(parent.Object, true, true))
			.Callback(() => Assert.AreEqual(3, pile.Contents.Count())).Returns((IGameItem?)null);
		var saved = PileGameItemComponentProto.ItemPrototype;
		try
		{
			PileGameItemComponentProto.ItemPrototype = prototype.Object;
			Assert.IsNull(PropertyModule.TryHandOverKeys(actor.Object, keys));
		}
		finally
		{
			PileGameItemComponentProto.ItemPrototype = saved;
		}

		body.Verify(x => x.GetWithoutMerge(parent.Object, true, true), Times.Once);
		Assert.IsEmpty(pile.Contents);
		parent.Verify(x => x.Delete(), Times.Once);
		foreach (var key in keys)
		{
			Assert.IsTrue(key.IsReturned);
			Assert.IsNull(key.GameItem.ContainedIn);
			Mock.Get(key.GameItem).Verify(x => x.Delete(), Times.Never);
			Mock.Get(key.GameItem).Verify(x => x.Login(), Times.Never);
		}
	}

	[TestMethod]
	public void StaleReturnedFlag_DoesNotSeizeAnotherPersonsKey()
	{
		var actor = new Mock<ICharacter>();
		var key = Key(8);
		var holder = Mock.Of<IBody>();
		Mock.Get(key.Object.GameItem).SetupGet(x => x.InInventoryOf).Returns(holder);
		Assert.IsNull(PropertyModule.TryHandOverKeys(actor.Object, [key.Object]));
		Assert.AreSame(holder, key.Object.GameItem.InInventoryOf);
	}

	[TestMethod]
	public void GuestKey_RequiresMatchingRentalOnSiteAndAnUnissuedKey()
	{
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.Id).Returns(38);
		var lobby = Mock.Of<IRoom>();
		var property = new Mock<IProperty>();
		property.SetupGet(x => x.PropertyLocations).Returns([lobby]);
		var room = new Mock<IHotelRoom>();
		var rental = new Mock<IHotelRoomRental>();
		rental.SetupGet(x => x.GuestId).Returns(38);
		var key = Key(7);
		room.SetupGet(x => x.Property).Returns(property.Object);
		room.SetupGet(x => x.Keys).Returns([key.Object]);
		room.SetupGet(x => x.ActiveRental).Returns(rental.Object);
		Assert.IsFalse(PropertyModule.CanCollectRoomKeys(room.Object, actor.Object));
		actor.SetupGet(x => x.Location).Returns(lobby);
		Assert.IsTrue(PropertyModule.CanCollectRoomKeys(room.Object, actor.Object));
		key.Object.IsReturned = false;
		Assert.IsFalse(PropertyModule.CanCollectRoomKeys(room.Object, actor.Object));
		key.Object.IsReturned = true;
		rental.SetupGet(x => x.GuestId).Returns(39);
		Assert.IsFalse(PropertyModule.CanCollectRoomKeys(room.Object, actor.Object));
		room.SetupGet(x => x.ActiveRental).Returns((IHotelRoomRental)null!);
		Assert.IsFalse(PropertyModule.CanCollectRoomKeys(room.Object, actor.Object));
	}

	[TestMethod]
	public void HotelBelongings_FullHandsOrWrongGuestLeaveTheExactItemInCustody()
	{
		var guest = new Mock<ICharacter>();
		guest.SetupGet(x => x.Id).Returns(51);
		var body = new Mock<IBody>();
		guest.SetupGet(x => x.Body).Returns(body.Object);
		var item = new Mock<IGameItem>();
		var lost = new Mock<IHotelLostProperty>();
		lost.SetupGet(x => x.OwnerId).Returns(51);
		lost.SetupGet(x => x.Status).Returns(HotelLostPropertyStatus.Held);
		lost.SetupGet(x => x.Bundle).Returns(item.Object);
		var hotel = new Mock<IProperty>();
		var held = new List<IHotelLostProperty> { lost.Object };
		hotel.SetupGet(x => x.HotelLostProperties).Returns(held);
		hotel.Setup(x => x.ClaimHotelLostProperty(lost.Object)).Callback(() => held.Clear());
		body.SetupSequence(x => x.GetWithoutMerge(item.Object, true, true))
			.Returns((IGameItem?)null)
			.Returns(item.Object);

		Assert.IsFalse(PropertyModule.TryCollectHotelBelongings(Mock.Of<ICharacter>(), hotel.Object, lost.Object));
		Assert.IsFalse(PropertyModule.TryCollectHotelBelongings(guest.Object, hotel.Object, lost.Object));
		Assert.AreSame(lost.Object, held.Single());
		item.Verify(x => x.Login(), Times.Never);
		Assert.IsTrue(PropertyModule.TryCollectHotelBelongings(guest.Object, hotel.Object, lost.Object));
		Assert.IsEmpty(held);
		Assert.IsFalse(PropertyModule.TryCollectHotelBelongings(guest.Object, hotel.Object, lost.Object));
		item.Verify(x => x.Login(), Times.Once);
		hotel.Verify(x => x.ClaimHotelLostProperty(lost.Object), Times.Once);
	}

	[TestMethod]
	[DoNotParallelize]
	public void HotelRefund_NoSpaceOrNoFundsKeepTheCreditAndASecondClaimCannotDuplicatePayment()
	{
		VirtualCashLedger.ClearInMemoryForTests();
		try
		{
			var guest = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
			guest.SetupGet(x => x.Id).Returns(52);
			var hotel = new Mock<IProperty> { DefaultValue = DefaultValue.Mock };
			hotel.SetupGet(x => x.Id).Returns(2721);
			hotel.SetupGet(x => x.FrameworkItemType).Returns("Property");
			hotel.SetupGet(x => x.HotelBankAccount).Returns(() => null!);
			hotel.SetupGet(x => x.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime).Returns(() => null!);
			var currency = hotel.Object.EconomicZone.Currency;
			var balance = 48.0M;
			hotel.Setup(x => x.HotelBalanceFor(guest.Object)).Returns(() => balance);
			hotel.Setup(x => x.AdjustHotelBalance(guest.Object, It.IsAny<decimal>()))
				.Callback<ICharacter, decimal>((_, amount) => balance += amount);
			var cash = 0;
			var published = 0;
			var placement = new NativeBody.StartingCurrencyPlacement("in your hand", () => cash++, () => cash--,
				() => published++);

			Assert.IsFalse(PropertyModule.TrySettleHotelRefund(guest.Object, hotel.Object, 48.0M, placement, out _));
			Assert.AreEqual(0, cash);
			Assert.AreEqual(0, published);
			Assert.AreEqual(48.0M, balance);
			VirtualCashLedger.Credit(hotel.Object, currency, 96.0M, null, null, "Cash", "opening cash");
			Assert.IsFalse(PropertyModule.TrySettleHotelRefund(guest.Object, hotel.Object, 48.0M, null!, out _));
			Assert.AreEqual(96.0M, VirtualCashLedger.Balance(hotel.Object, currency));
			Assert.AreEqual(48.0M, balance);
			Assert.IsTrue(PropertyModule.TrySettleHotelRefund(guest.Object, hotel.Object, 48.0M, placement, out var error), error);
			Assert.IsFalse(PropertyModule.TrySettleHotelRefund(guest.Object, hotel.Object, 48.0M, placement, out _));
			Assert.AreEqual(48.0M, VirtualCashLedger.Balance(hotel.Object, currency));
			Assert.AreEqual(0.0M, balance);
			Assert.AreEqual(1, cash);
			Assert.AreEqual(1, published);
		}
		finally
		{
			VirtualCashLedger.ClearInMemoryForTests();
		}
	}

	[TestMethod]
	public void IssuingReturningAndReplacingAKey_SchedulePersistenceOnlyWhenChanged()
	{
		var saves = new Mock<ISaveManager>();
		var world = EconomicZoneTests.CreateNativeFinancialPeriodTestWorld(saves.Object, out _);
		var item = Mock.Of<IGameItem>();
		world.Setup(x => x.TryGetItem(5, true)).Returns(item);
		var row = new MudSharp.Models.PropertyKey
		{
			Id = 1, Name = "Gate", PropertyId = 12, GameItemId = 5, IsReturned = true,
			AddedToPropertyOnDate = "1_19/january/2000_1_utc 10:55:23"
		};
		var key = new PropertyKey(row, Mock.Of<IProperty>(), world.Object);
		key.IsReturned = true;
		key.GameItem = item;
		Assert.IsFalse(key.Changed);
		key.IsReturned = false;
		Assert.IsTrue(key.Changed);
		key.Changed = false;
		key.IsReturned = true;
		Assert.IsTrue(key.Changed);
		key.Changed = false;
		key.GameItem = Mock.Of<IGameItem>();
		Assert.IsTrue(key.Changed);
		saves.Verify(x => x.Add(key), Times.Exactly(3));
	}
}
