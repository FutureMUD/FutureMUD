#nullable enable

using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Economy;
using MudSharp.Economy.Property;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.TimeAndDate;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PropertyRekeyingTests
{
	private sealed class Premises
	{
		private readonly Mock<IFuturemud> _world = new();
		private readonly List<IPropertyKey> _keys = [];
		private readonly List<IHotelRoom> _rooms = [];
		private readonly List<IRoom> _locations = [];
		private readonly Mock<IProperty> _property = new();
		public IProperty Property => _property.Object;

		public Premises()
		{
			_property.SetupGet(x => x.Id).Returns(1L);
			_property.SetupGet(x => x.Gameworld).Returns(_world.Object);
			_property.SetupGet(x => x.PropertyKeys).Returns(_keys);
			_property.SetupGet(x => x.HotelRooms).Returns(_rooms);
			_property.SetupGet(x => x.IsApprovedHotel).Returns(true);
			_property.SetupGet(x => x.PropertyLocations).Returns(_locations);
			_world.SetupGet(x => x.Properties).Returns(new All<IProperty> { Property });
		}

		public IPropertyKey Register(int pattern, bool returned = true, string style = "Warded")
		{
			var proto = new Mock<IGameItemProto>();
			IGameItem Make(int cut)
			{
				var item = new Mock<IGameItem>();
				item.SetupGet(x => x.Gameworld).Returns(_world.Object);
				item.SetupGet(x => x.Prototype).Returns(proto.Object);
				item.SetupProperty(x => x.OverrideSdesc);
				item.SetupProperty(x => x.OverrideDesc);
				var key = new Mock<IKey>();
				key.SetupProperty(x => x.Pattern, cut);
				key.SetupGet(x => x.Parent).Returns(item.Object);
				key.SetupGet(x => x.LockType).Returns(style);
				item.Setup(x => x.GetItemType<IKey>()).Returns(key.Object);
				return item.Object;
			}

			proto.Setup(x => x.CreateNew(null)).Returns(() => Make(0));
			var registration = new Mock<IPropertyKey>();
			var id = _keys.Count + 1L;
			registration.SetupGet(x => x.Id).Returns(id);
			registration.SetupProperty(x => x.GameItem, Make(pattern));
			registration.SetupProperty(x => x.IsReturned, returned);
			registration.SetupProperty(x => x.AddedToPropertyOnDate);
			registration.SetupGet(x => x.CostToReplace).Returns(24M);
			_keys.Add(registration.Object);
			return registration.Object;
		}

		public IPropertyKey RegisterRing(params IGameItem[] keys)
		{
			var registration = Register(0, false);
			var proto = new Mock<IGameItemProto>();
			IGameItem Make(List<IGameItem> contents)
			{
				var item = new Mock<IGameItem>();
				var ring = new Mock<IKeyring>();
				var container = ring.As<IContainer>();
				container.SetupGet(x => x.Contents).Returns(contents);
				container.Setup(x => x.Put(null, It.IsAny<IGameItem>(), false))
					.Callback<MudSharp.Character.ICharacter?, IGameItem, bool>((_, child, _) => contents.Add(child));
				item.Setup(x => x.GetItemType<IKey>()).Returns(ring.Object);
				item.SetupGet(x => x.Prototype).Returns(proto.Object);
				item.SetupGet(x => x.Gameworld).Returns(_world.Object);
				return item.Object;
			}

			proto.Setup(x => x.CreateNew(null)).Returns(() => Make([]));
			registration.GameItem = Make(keys.ToList());
			return registration;
		}

		public Mock<IRoom> Location(params IRoomExit[] exits)
		{
			var room = new Mock<IRoom>();
			room.Setup(x => x.ExitsFor(null, true)).Returns(exits);
			_locations.Add(room.Object);
			return room;
		}

		public IHotelRoom HotelRoom(IRoom location, params IPropertyKey[] keys)
		{
			var room = new Mock<IHotelRoom>();
			room.SetupGet(x => x.Keys).Returns(keys);
			room.SetupGet(x => x.Property).Returns(Property);
			room.SetupGet(x => x.Room).Returns(location);
			room.SetupGet(x => x.Listed).Returns(true);
			_rooms.Add(room.Object);
			return room.Object;
		}
	}

	private static ILock Lock(int pattern, string type = "warded")
	{
		var item = new Mock<ILock>();
		item.SetupGet(x => x.LockType).Returns(type);
		item.SetupProperty(x => x.Pattern, pattern);
		return item.Object;
	}

	private static IRoomExit Door(params ILock[] locks)
	{
		var door = new Mock<IDoor>();
		door.SetupGet(x => x.Locks).Returns(locks);
		return Exit(door.Object);
	}

	private static IRoomExit Exit(IDoor door)
	{
		var exit = Mock.Of<IExit>(x => x.Door == door);
		return Mock.Of<IRoomExit>(x => x.Exit == exit);
	}

	private static IGameItem Fixture(ILock component)
	{
		var item = new Mock<IGameItem>();
		item.SetupGet(x => x.Components).Returns([component]);
		item.SetupGet(x => x.ShallowItems).Returns([item.Object]);
		return item.Object;
	}

	private static int Pattern(IPropertyKey key) => key.GameItem.GetItemType<IKey>().Pattern;

	[TestMethod]
	public void Lease_SeparateDoorUpstairsAndTillGroupsKeepSpareKeysAndStamps()
	{
		var site = new Premises();
		var front = site.Register(12, false);
		var original = front.GameItem;
		original.OverrideSdesc = "a stamped key";
		original.OverrideDesc = "There is a shield on the bow.";
		var spare = site.Register(12);
		var atDesk = spare.GameItem;
		var upstairs = site.Register(31);
		var till = site.Register(12, true, "Brass");
		var entrance = Lock(12);
		var rear = Lock(12);
		var register = Lock(12, "brass");
		var unrelated = Lock(77);
		var privateLock = Lock(12);
		var integrated = new Mock<IDoor>();
		var builtIn = integrated.As<ILock>();
		builtIn.SetupProperty(x => x.Pattern, 31);
		builtIn.SetupGet(x => x.LockType).Returns("WARDED");
		var stairs = Exit(integrated.Object);
		var shop = site.Location(Door(entrance, unrelated), Door(rear), stairs);
		site.Location(stairs);
		var tillItem = Fixture(register);
		shop.SetupGet(x => x.GameItems).Returns([tillItem, Fixture(privateLock)]);
		var business = new Mock<IPermanentShop>();
		business.SetupGet(x => x.TillItems).Returns([tillItem]);
		shop.SetupGet(x => x.Shop).Returns(business.Object);

		var turnover = MudDateTime.Never;
		PropertyRekeying.EndLease(site.Property, turnover);

		Assert.AreEqual(3, new[] { entrance.Pattern, builtIn.Object.Pattern, register.Pattern }.Distinct().Count());
		foreach (var key in site.Property.PropertyKeys)
		{
			Assert.IsTrue(Pattern(key) > 0 && Pattern(key) is not (12 or 31 or 77),
				$"Registration {key.Id} retained or reused cut {Pattern(key)}.");
		}
		Assert.AreEqual(entrance.Pattern, Pattern(front));
		Assert.AreEqual(entrance.Pattern, Pattern(spare));
		Assert.AreEqual(entrance.Pattern, rear.Pattern);
		Assert.AreEqual(builtIn.Object.Pattern, Pattern(upstairs));
		Assert.AreEqual(register.Pattern, Pattern(till));
		Assert.AreEqual(77, unrelated.Pattern);
		Assert.AreEqual(12, privateLock.Pattern);
		Assert.AreSame(atDesk, spare.GameItem);
		Assert.AreNotSame(original, front.GameItem);
		Assert.AreEqual(12, original.GetItemType<IKey>().Pattern);
		Assert.AreEqual(original.OverrideSdesc, front.GameItem.OverrideSdesc);
		Assert.AreEqual(original.OverrideDesc, front.GameItem.OverrideDesc);
		Assert.IsTrue(site.Property.PropertyKeys.All(key => key.IsReturned && key.AddedToPropertyOnDate == turnover));
		Mock.Get(front.GameItem).Verify(x => x.Quit(), Times.Once);
		Mock.Get(original).Verify(x => x.Delete(), Times.Never);
		builtIn.VerifySet(x => x.Pattern = It.IsAny<int>(), Times.Once);
	}

	[TestMethod]
	public void Lease_RecutsPropertyFixturesButLeavesBlankAndUnmatchedLocksAlone()
	{
		var site = new Premises();
		var key = site.Register(14);
		var blank = site.Register(0);
		var fixture = Lock(14);
		var owned = Fixture(fixture);
		Mock.Get(owned).Setup(x => x.IsOwnedBy(site.Property)).Returns(true);
		var uncut = Lock(0);
		var other = Lock(14, "Pin");
		var room = site.Location(Door(uncut, other));
		room.SetupGet(x => x.GameItems).Returns([owned]);
		PropertyRekeying.EndLease(site.Property, MudDateTime.Never);
		Assert.AreNotEqual(14, Pattern(key));
		Assert.AreEqual(Pattern(key), fixture.Pattern);
		Assert.AreEqual(0, Pattern(blank));
		Assert.AreEqual(0, uncut.Pattern);
		Assert.AreEqual(14, other.Pattern);
	}

	[TestMethod]
	public void Hotel_LossOnlyRotatesTheMissingGroupAndItsSpareInThatRoom()
	{
		var site = new Premises();
		var key = site.Register(15, false);
		var original = key.GameItem;
		var spare = site.Register(15);
		var cupboardKey = site.Register(16);
		var neighbourKey = site.Register(21, false);
		var entrance = Lock(15);
		var cupboard = Lock(16);
		var neighbour = Lock(21);
		var common = Lock(15);
		var connecting = Lock(15);
		var internalDoor = Door(connecting);
		var other = site.Location(Door(neighbour)).Object;
		Mock.Get(internalDoor).SetupGet(x => x.Destination).Returns(other);
		site.Location(Door(common));
		var room = site.HotelRoom(site.Location(Door(entrance), Door(cupboard), internalDoor).Object,
			key, spare, cupboardKey);
		site.HotelRoom(other, neighbourKey);

		Assert.AreEqual(24M, PropertyRekeying.ReplaceMissingRoomKeys(room));
		Assert.AreEqual(15, original.GetItemType<IKey>().Pattern);
		Assert.AreNotSame(original, key.GameItem);
		Assert.AreNotEqual(15, entrance.Pattern);
		Assert.AreEqual(entrance.Pattern, Pattern(key));
		Assert.AreEqual(entrance.Pattern, Pattern(spare));
		Assert.AreEqual(16, Pattern(cupboardKey));
		Assert.AreEqual(16, cupboard.Pattern);
		Assert.AreEqual(21, neighbour.Pattern);
		Assert.AreEqual(21, Pattern(neighbourKey));
		Assert.IsFalse(neighbourKey.IsReturned);
		Assert.AreEqual(15, common.Pattern);
		Assert.AreEqual(15, connecting.Pattern);
		var after = entrance.Pattern;
		Assert.AreEqual(0M, PropertyRekeying.ReplaceMissingRoomKeys(room));
		Assert.AreEqual(after, entrance.Pattern);
	}

	[TestMethod]
	public void Hotel_KeyAtDeskOrReturned_NoChargeAndNoRotationEvenWhenPropertyTurnsOver()
	{
		var site = new Premises();
		var key = site.Register(55);
		var original = key.GameItem;
		var entrance = Lock(55);
		var room = site.HotelRoom(site.Location(Door(entrance)).Object, key);
		Assert.AreEqual(0M, PropertyRekeying.ReplaceMissingRoomKeys(room));
		PropertyRekeying.EndLease(site.Property, MudDateTime.Never);
		Assert.AreSame(original, key.GameItem);
		Assert.AreEqual(55, entrance.Pattern);
		Assert.AreEqual(55, Pattern(key));
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void LostRegisteredRing_ReplacesJustTheKeysForThePremises(bool hotel)
	{
		var site = new Premises();
		var items = new Premises();
		var outer = items.Register(37);
		var inner = items.Register(48);
		var personal = items.Register(52);
		var ring = site.RegisterRing(outer.GameItem, inner.GameItem, personal.GameItem);
		Mock.Get(ring).SetupGet(x => x.Property).Returns(site.Property);
		var lost = ring.GameItem;
		var first = Lock(37);
		var second = Lock(48);
		var room = site.Location(Door(first), Door(second));
		if (hotel)
		{
			Assert.AreEqual(24M, PropertyRekeying.ReplaceMissingRoomKeys(site.HotelRoom(room.Object, ring)));
			Assert.AreNotEqual(37, first.Pattern);
			Assert.AreNotEqual(48, second.Pattern);
		}
		else
		{
			PropertyRekeying.ReplaceMissingKey(ring);
			Assert.AreEqual(37, first.Pattern);
			Assert.AreEqual(48, second.Pattern);
		}

		Assert.AreNotSame(lost, ring.GameItem);
		var contents = ((IContainer)ring.GameItem.GetItemType<IKey>()).Contents.ToList();
		Assert.HasCount(2, contents);
		Assert.AreEqual(first.Pattern, contents[0].GetItemType<IKey>().Pattern);
		Assert.AreEqual(second.Pattern, contents[1].GetItemType<IKey>().Pattern);
		Assert.AreEqual(37, Pattern(outer));
		Assert.AreEqual(48, Pattern(inner));
		Assert.AreEqual(52, Pattern(personal));
	}

	[TestMethod]
	public void ReplacementWithoutRekey_RetainsTheCutAndDoesNotRecallTheOriginal()
	{
		var site = new Premises();
		var key = site.Register(77, false);
		var original = key.GameItem;
		PropertyRekeying.ReplaceMissingKey(key);
		var replacement = key.GameItem;
		Assert.AreNotSame(original, replacement);
		Assert.AreEqual(77, Pattern(key));
		Assert.IsTrue(key.IsReturned);
		PropertyRekeying.ReplaceMissingKey(key);
		Assert.AreSame(replacement, key.GameItem);
		Mock.Get(original).Verify(x => x.DeepCopy(It.IsAny<bool>(), It.IsAny<bool>()), Times.Never);
	}
}
