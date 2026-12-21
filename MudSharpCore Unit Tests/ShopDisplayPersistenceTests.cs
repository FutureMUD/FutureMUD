#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy.Shops;
using MudSharp.Framework.Save;
using MudSharp.Models;
using Shop = MudSharp.Models.Shop;

namespace MudSharp_Unit_Tests;

public partial class ShopTests
{
	private static Shop DisplayShopRow(long id) => new()
	{
		Id = id,
		Name = $"Shop {id}",
		ShopType = "Permanent",
		IsTrading = true,
		CurrencyId = 1,
		EconomicZoneId = 1,
		EmployeeRecords = "<Employees/>"
	};

	[TestMethod]
	public void DisplayContainers_LoadedShop_OnlyShowsDesignatedFixturesInItsRooms()
	{
		var row = DisplayShopRow(15);
		row.DisplayContainers.Add(new ShopDisplayContainer { ShopId = row.Id, GameItemId = 120 });
		row.ShopsTills.Add(new ShopsTill { ShopId = row.Id, GameItemId = 121 });
		row.Merchandises.Add(new MudSharp.Models.Merchandise
		{
			Id = 1, Name = "paper", ShopId = row.Id, ItemProtoId = 13, PreferredDisplayContainerId = 122
		});
		var proto = RegisterPrototype(13);
		var display = CreateStackedItem(120, 1, proto.Object).Object;
		var till = CreateStackedItem(121, 1, proto.Object).Object;
		var preferred = CreateStackedItem(122, 1, proto.Object).Object;
		var shop = new PermanentShop(row, _gameworld.Object);
		shop.AddShopfrontRoom(_currentRoom.Object);
		_currentRoom.SetupGet(x => x.GameItems).Returns([till, preferred]);
		Assert.AreEqual(0, shop.DisplayContainers.Count());
		Assert.AreSame(till, shop.TillItems.Single());
		Assert.AreSame(preferred, shop.Merchandises.Single().PreferredDisplayContainer);

		_currentRoom.SetupGet(x => x.GameItems).Returns([till, preferred, display]);
		Assert.AreSame(display, shop.DisplayContainers.Single());
		shop.RemoveDisplayContainer(display);
		Assert.AreEqual(0, shop.DisplayContainers.Count());
		Assert.AreSame(preferred, shop.Merchandises.Single().PreferredDisplayContainer);
	}

	[TestMethod]
	[DoNotParallelize]
	public void Save_DiscardedBatch_RetriesDisplayAdditionAndRemovalInFreshContext()
	{
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString())
			.Options;
		var proto = RegisterPrototype(15);
		var oldDisplay = CreateStackedItem(150, 1, proto.Object).Object;
		var replacement = CreateStackedItem(151, 1, proto.Object).Object;
		PermanentShop store;
		using (var failed = new InMemoryDatabaseTestScope(options))
		{
			var row = DisplayShopRow(16);
			row.DisplayContainers.Add(new ShopDisplayContainer { ShopId = 16, GameItemId = 150 });
			failed.Context.Shops.Add(row);
			failed.Context.GameItems.AddRange(
				new GameItem { Id = 150, GameItemProtoId = 15, EffectData = "<Effects/>" },
				new GameItem { Id = 151, GameItemProtoId = 15, EffectData = "<Effects/>" });
			failed.Context.SaveChanges();
			store = new PermanentShop(row, _gameworld.Object);
			store.RemoveDisplayContainer(oldDisplay);
			store.AddDisplayContainer(replacement);
			using (new FMDB())
			{
				store.Save();
				Assert.IsFalse(store.Changed);
				// Discard the entire staged batch before SaveChanges, as for a later owner failing.
			}
		}

		var manager = new SaveManager();
		manager.RecoverFailedSaveBatch([store], new HashSet<ISaveable> { store });
		Assert.IsTrue(manager.IsQueued(store));
		using var retry = new InMemoryDatabaseTestScope(options);
		Assert.AreEqual(150L, retry.Context.ShopDisplayContainers.Single().GameItemId);
		using (new FMDB())
		{
			store.Save();
			retry.Context.SaveChanges();
		}

		retry.Context.ChangeTracker.Clear();
		Assert.AreEqual(151L, retry.Context.Shops.Include(x => x.DisplayContainers)
			.Single().DisplayContainers.Single().GameItemId);
	}

	[TestMethod]
	[DoNotParallelize]
	public void Save_StandaloneDisplay_ReloadsEditsAndRemovalWithoutChangingAnotherShop()
	{
		using var scope = new InMemoryDatabaseTestScope();
		var db = scope.Context;
		_currency.SetupGet(x => x.Id).Returns(1);
		_zone.SetupGet(x => x.Id).Returns(1);
		_currentRoom.SetupGet(x => x.Id).Returns(99);
		Mock.Get(_gameworld.Object.Rooms).Setup(x => x.Get(99)).Returns(_currentRoom.Object);
		var proto = RegisterPrototype(15);
		var first = CreateStackedItem(150, 1, proto.Object).Object;
		var second = CreateStackedItem(151, 1, proto.Object).Object;
		var missing = CreateStackedItem(152, 1, proto.Object).Object;
		_currentRoom.SetupGet(x => x.GameItems).Returns([first, second]);
		var shop = DisplayShopRow(16);
		shop.ShopsStoreroomRooms.Add(new ShopsStoreroomRoom { ShopId = 16, RoomId = 99 });
		db.Shops.AddRange(shop, DisplayShopRow(17));
		db.GameItems.AddRange(
			new GameItem { Id = 150, GameItemProtoId = 15, EffectData = "<Effects/>" },
			new GameItem { Id = 151, GameItemProtoId = 15, EffectData = "<Effects/>" });
		db.ShopDisplayContainers.Add(new ShopDisplayContainer { ShopId = 17, GameItemId = 151 });
		db.SaveChanges();

		PermanentShop Reload()
		{
			db.ChangeTracker.Clear();
			var saved = db.Shops
				.Include(x => x.ShopsStoreroomRooms)
				.Include(x => x.DisplayContainers)
				.Single(x => x.Id == 16);
			return new PermanentShop(saved, _gameworld.Object);
		}

		void Save(PermanentShop store)
		{
			using (new FMDB())
			{
				store.Save();
				db.SaveChanges();
			}
		}

		var store = Reload();
		Assert.AreEqual(0, store.DisplayContainers.Count());
		store.AddDisplayContainer(first);
		store.AddDisplayContainer(first);
		Save(store);
		store = Reload();
		Assert.AreSame(first, store.DisplayContainers.Single());
		store.AddDisplayContainer(second);
		store.AddDisplayContainer(missing);
		Save(store);
		store = Reload();
		CollectionAssert.AreEquivalent(new[] { first, second }, store.DisplayContainers.ToArray());
		Assert.AreEqual(3, db.ShopDisplayContainers.Count());
		store.RemoveDisplayContainer(first);
		Save(store);
		store = Reload();
		Assert.AreSame(second, store.DisplayContainers.Single());
		store.RemoveDisplayContainer(second);
		Save(store);
		Assert.AreEqual(0, Reload().DisplayContainers.Count());
		Assert.AreEqual(17L, db.ShopDisplayContainers.Single().ShopId);
	}
}
