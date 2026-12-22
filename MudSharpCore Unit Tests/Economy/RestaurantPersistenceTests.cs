#nullable enable

using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Models;
using Restaurant = MudSharp.Economy.Shops.Restaurant;

namespace MudSharp_Unit_Tests;

public partial class ShopTests
{
	[TestMethod]
	[DoNotParallelize]
	public void Save_RestaurantLayoutEdits_RetainExistingLinksAndPersistOnlyChanges()
	{
		using var scope = new InMemoryDatabaseTestScope();
		var db = scope.Context;
		_currency.SetupGet(x => x.Id).Returns(1);
		_zone.SetupGet(x => x.Id).Returns(1);
		_currentRoom.SetupGet(x => x.Id).Returns(71);
		var kitchen = new Mock<IRoom>();
		kitchen.SetupGet(x => x.Id).Returns(72);
		var rooms = Mock.Get(_gameworld.Object.Rooms);
		rooms.Setup(x => x.Get(71)).Returns(_currentRoom.Object);
		rooms.Setup(x => x.Get(72)).Returns(kitchen.Object);

		var row = DisplayShopRow(41);
		row.ShopType = "Restaurant";
		row.ShopsStoreroomRooms.Add(new ShopsStoreroomRoom { RoomId = 71 });
		row.ShopsTills.Add(new ShopsTill { GameItemId = 80 });
		db.GameItems.Add(new MudSharp.Models.GameItem { Id = 80, GameItemProtoId = 1, EffectData = "<Effects/>" });
		var config = new MudSharp.Models.Restaurant { ShopId = row.Id };
		row.Restaurant = config;
		var service = new RestaurantRoom { RoomId = 71, Role = (int)RestaurantRoomRole.Service };
		var table = new RestaurantTable { GameItemId = 81 };
		var store = new RestaurantStorageContainer { GameItemId = 91, Roles = (int)RestaurantStorageRole.Tools };
		config.Rooms.Add(service);
		config.Rooms.Add(new RestaurantRoom { RoomId = 72, Role = (int)RestaurantRoomRole.Internal });
		config.Tables.Add(table);
		config.Tables.Add(new RestaurantTable { GameItemId = 82 });
		config.StorageContainers.Add(store);
		config.StorageContainers.Add(new RestaurantStorageContainer { GameItemId = 92, Roles = (int)RestaurantStorageRole.Tools });
		var neighbour = DisplayShopRow(42);
		neighbour.ShopType = "Restaurant";
		neighbour.Restaurant = new MudSharp.Models.Restaurant { ShopId = neighbour.Id };
		neighbour.Restaurant.Rooms.Add(new RestaurantRoom { RoomId = 73 });
		neighbour.Restaurant.Tables.Add(new RestaurantTable { GameItemId = 83 });
		db.Shops.AddRange(row, neighbour);
		db.SaveChanges();

		static IGameItem Fixture(long id, IRoom room)
		{
			var item = new Mock<IGameItem>();
			item.SetupGet(x => x.Id).Returns(id);
			item.SetupGet(x => x.TrueLocations).Returns([room]);
			item.Setup(x => x.GetItemType<ITable>()).Returns(Mock.Of<ITable>());
			item.Setup(x => x.GetItemType<IContainer>()).Returns(Mock.Of<IContainer>());
			return item.Object;
		}

		var restaurant = new Restaurant(row, _gameworld.Object);
		Assert.IsTrue(restaurant.AddRestaurantRoom(kitchen.Object, RestaurantRoomRole.Kitchen).Success);
		Assert.IsTrue(restaurant.RemoveRestaurantRoom(kitchen.Object, RestaurantRoomRole.Internal).Success);
		Assert.IsTrue(restaurant.RemoveRestaurantTable(Fixture(82, _currentRoom.Object)).Success);
		Assert.IsTrue(restaurant.AddRestaurantTable(Fixture(84, _currentRoom.Object)).Success);
		Assert.IsTrue(restaurant.SetStorageRole(Fixture(91, kitchen.Object), RestaurantStorageRole.Ingredients, true).Success);
		Assert.IsTrue(restaurant.SetStorageRole(Fixture(92, kitchen.Object), RestaurantStorageRole.Tools, false).Success);
		Assert.IsTrue(restaurant.SetStorageRole(Fixture(93, kitchen.Object), RestaurantStorageRole.Tools, true).Success);
		using (new FMDB())
		{
			restaurant.Save();
			Assert.AreEqual(EntityState.Unchanged, db.Entry(service).State);
			Assert.AreEqual(EntityState.Unchanged, db.Entry(table).State);
			Assert.AreEqual(EntityState.Modified, db.Entry(store).State);
			db.SaveChanges();
			db.ChangeTracker.Clear();
			restaurant.AutomatedService = true;
			restaurant.Save();
			db.SaveChanges();
		}

		db.ChangeTracker.Clear();
		var saved = db.Restaurants.Include(x => x.Rooms).Include(x => x.Tables)
			.Include(x => x.StorageContainers).Single(x => x.ShopId == 41);
		Assert.IsTrue(saved.AutomatedService);
		Assert.AreEqual(80L, db.ShopsTills.Single(x => x.ShopId == 41).GameItemId);
		CollectionAssert.AreEquivalent(new long[] { 71, 72 },
			db.ShopsStoreroomRooms.Where(x => x.ShopId == 41).Select(x => x.RoomId).ToArray());
		CollectionAssert.AreEquivalent(new[] { (71L, RestaurantRoomRole.Service), (72L, RestaurantRoomRole.Kitchen) },
			saved.Rooms.Select(x => (x.RoomId, (RestaurantRoomRole)x.Role)).ToArray());
		CollectionAssert.AreEquivalent(new long[] { 81, 84 }, saved.Tables.Select(x => x.GameItemId).ToArray());
		CollectionAssert.AreEquivalent(new[] { (91L, RestaurantStorageRole.Ingredients | RestaurantStorageRole.Tools), (93L, RestaurantStorageRole.Tools) },
			saved.StorageContainers.Select(x => (x.GameItemId, (RestaurantStorageRole)x.Roles)).ToArray());
		Assert.AreEqual(73L, db.RestaurantRooms.Single(x => x.RestaurantShopId == 42).RoomId);
		Assert.AreEqual(83L, db.RestaurantTables.Single(x => x.RestaurantShopId == 42).GameItemId);
	}

	[TestMethod]
	[DoNotParallelize]
	public void Save_RestaurantHandover_SwapsTheTillAndReleasesTheLastRoleOfOneRoom()
	{
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(System.Guid.NewGuid().ToString()).Options;
		var retiring = new Mock<IRoom>();
		retiring.SetupGet(x => x.Id).Returns(73);
		_currentRoom.SetupGet(x => x.Id).Returns(71);
		var rooms = Mock.Get(_gameworld.Object.Rooms);
		rooms.Setup(x => x.Get(71)).Returns(_currentRoom.Object);
		rooms.Setup(x => x.Get(73)).Returns(retiring.Object);
		_currency.SetupGet(x => x.Id).Returns(1);
		_zone.SetupGet(x => x.Id).Returns(1);

		Restaurant restaurant;
		using (var initial = new InMemoryDatabaseTestScope(options))
		{
			var row = DisplayShopRow(41);
			row.ShopType = "Restaurant";
			row.ShopsTills.Add(new ShopsTill { GameItemId = 80 });
			row.Restaurant = new MudSharp.Models.Restaurant { ShopId = row.Id };
			foreach (var id in new[] { 71L, 73L })
			{
				row.ShopsStoreroomRooms.Add(new ShopsStoreroomRoom { RoomId = id });
				row.Restaurant.Rooms.Add(new RestaurantRoom { RoomId = id, Role = (int)RestaurantRoomRole.Service });
			}

			initial.Context.GameItems.AddRange(
				new MudSharp.Models.GameItem { Id = 80, GameItemProtoId = 1, EffectData = "<Effects/>" },
				new MudSharp.Models.GameItem { Id = 84, GameItemProtoId = 1, EffectData = "<Effects/>" });
			initial.Context.Shops.Add(row);
			initial.Context.SaveChanges();
			restaurant = new Restaurant(row, _gameworld.Object);
		}

		Assert.IsTrue(restaurant.RemoveRestaurantRoom(retiring.Object, RestaurantRoomRole.Service).Success);
		restaurant.RemoveTillItem(Mock.Of<IGameItem>(x => x.Id == 80));
		restaurant.AddTillItem(Mock.Of<IGameItem>(x => x.Id == 84));
		using (var update = new InMemoryDatabaseTestScope(options))
		using (new FMDB())
		{
			restaurant.Save();
			update.Context.SaveChanges();
		}

		using var reload = new InMemoryDatabaseTestScope(options);
		Assert.AreEqual(84L, reload.Context.ShopsTills.Single().GameItemId);
		Assert.AreEqual(71L, reload.Context.ShopsStoreroomRooms.Single().RoomId);
		Assert.AreEqual(71L, reload.Context.RestaurantRooms.Single().RoomId);
	}
}
