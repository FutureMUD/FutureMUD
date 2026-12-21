#nullable enable

using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Economy;
using MudSharp.Economy.Shops;
using MudSharp.Effects.Concrete;
using MudSharp.Form.Characteristics;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;

namespace MudSharp_Unit_Tests;

public partial class ShopTests
{
	private (IShop Shop, IMerchandise Line, Mock<IGameItem> Refill, List<IGameItem> Stock) WeightedStore(
		bool preserve = false, bool stall = false)
	{
		var proto = RegisterPrototype(70);
		var wheat = RegisterMaterial(71, "wheat");
		var grain = RegisterTag(72, "clean grain");
		var skins = new Mock<IUneditableRevisableAll<IGameItemSkin>>();
		var skin = Mock.Of<IGameItemSkin>();
		skins.Setup(x => x.Get(84)).Returns(skin);
		_gameworld.SetupGet(x => x.ItemSkins).Returns(skins.Object);
		var model = new MudSharp.Models.Shop
		{
			Id = 50, EmployeeRecords = "<Employees/>", StockroomId = 91, ShopType = stall ? "Transient" : "Permanent",
			Merchandises =
			{
				new MudSharp.Models.Merchandise
				{
					Id = 51, Name = "grain", ItemProtoId = proto.Object.Id, CommodityMaterialId = wheat.Object.Id,
					SkinId = 84, LoadArguments = "colour=gold",
					CommodityTagId = grain.Object.Id, MerchandiseType = (int)MerchandiseType.Commodity,
					CommodityPricingWeight = 1000, MinimumStockLevels = 1, MinimumStockLevelsByWeight = 10000,
					AutoReordering = true, AutoReorderPrice = 12m, PreserveVariablesOnReorder = preserve, WillSell = true
				}
			}
		};
		var stock = new List<IGameItem>();
		Mock.Get(_gameworld.Object.Rooms).Setup(x => x.Get(91)).Returns(_currentRoom.Object);
		_currentRoom.SetupGet(x => x.GameItems).Returns(stock);
		_currentRoom.Setup(x => x.Insert(It.IsAny<IGameItem>(), false))
			.Callback<IGameItem, bool>((item, _) => stock.Add(item));
		var shop = Shop.LoadShop(model, _gameworld.Object);
		var line = shop.Merchandises.Single();
		var refill = CreateCommodityItem(90, proto.Object, wheat.Object, 0);
		refill.SetupGet(x => x.ShallowItems).Returns([refill.Object]);
		refill.Setup(x => x.AffectedBy<ItemOnDisplayInShop>(line)).Returns(true);
		var commodity = Mock.Get(refill.Object.GetItemType<ICommodity>()!);
		commodity.SetupProperty(x => x.Material);
		commodity.SetupProperty(x => x.Tag);
		commodity.SetupProperty(x => x.UseIndirectQuantityDescription);
		proto.Setup(x => x.CreateNew(null!, skin, 1, "colour=gold")).Returns([refill.Object]);
		return (shop, line, refill, stock);
	}

	[TestMethod]
	public void AutoRestock_EmptyCommodityShelf_UsesProfileAndStopsAtTarget()
	{
		var (shop, line, refill, stock) = WeightedStore();
		var item = shop.DoAutoRestockForMerchandise(line).Single();
		var pile = item.GetItemType<ICommodity>()!;
		Assert.AreSame(line.CommodityMaterial, pile.Material);
		Assert.AreSame(line.CommodityTag, pile.Tag);
		Assert.AreEqual(10000.0, pile.Weight);
		refill.Verify(x => x.SetOwner(shop), Times.Once);
		refill.Verify(x => x.AddEffect(It.IsAny<ItemOnDisplayInShop>()), Times.Once);
		Assert.IsFalse(shop.DoAutoRestockForMerchandise(line).Any());
		Assert.AreSame(item, stock.Single());
		Assert.AreEqual(120m, shop.TransactionRecords.Single().PretaxValue);
	}

	[TestMethod]
	public void AutoRestock_ClonedProfile_RetainsWeightCountAndItemSettings()
	{
		var (_, line, _, _) = WeightedStore();
		var clone = new Merchandise((Merchandise)line, "rye");
		Assert.IsTrue(clone.AutoReordering);
		Assert.AreEqual(10000.0, clone.MinimumStockLevelsByWeight);
		Assert.AreEqual(1, clone.MinimumStockLevels);
		Assert.IsNotNull(line.Skin);
		Assert.AreSame(line.Skin, clone.Skin);
		Assert.AreEqual("colour=gold", clone.LoadArguments);
	}

	[TestMethod]
	public void AutoRestock_MergedQuarterKilo_ChargesOnlyTheDeficitAndReturnsTheSurvivingPile()
	{
		var (shop, line, refill, stock) = WeightedStore();
		var original = CreateCommodityItem(91, line.Item, line.CommodityMaterial, 9750);
		var existing = original.Object.GetItemType<ICommodity>()!;
		Mock.Get(existing).SetupGet(x => x.Tag).Returns(line.CommodityTag);
		original.SetupGet(x => x.ShallowItems).Returns([original.Object]);
		original.Setup(x => x.AffectedBy<ItemOnDisplayInShop>(line)).Returns(true);
		stock.Add(original.Object);
		shop.PostLoadInitialisation();
		_currentRoom.Setup(x => x.Insert(It.IsAny<IGameItem>(), false)).Callback<IGameItem, bool>((item, _) =>
		{
			existing.Weight += item.GetItemType<ICommodity>()!.Weight;
			Mock.Get(item).SetupGet(x => x.Deleted).Returns(true);
		});

		Assert.AreSame(original.Object, shop.DoAutoRestockForMerchandise(line).Single());
		Assert.AreEqual(250.0, refill.Object.GetItemType<ICommodity>()!.Weight);
		Assert.AreEqual(10000.0, existing.Weight);
		refill.Verify(x => x.Login(), Times.Never);
		Assert.IsFalse(shop.DoAutoRestockForMerchandise(line).Any());
		var entry = shop.TransactionRecords.Single();
		Assert.AreEqual(ShopTransactionType.Restock, entry.TransactionType);
		Assert.AreEqual(3m, entry.PretaxValue);
	}

	[TestMethod]
	public void AutoRestock_PreservedChildTag_ClampsToTargetWithoutCopyingTheSoldPile()
	{
		var (shop, line, refill, _) = WeightedStore(preserve: true);
		var child = RegisterTag(75, "durum grain");
		child.Setup(x => x.IsA(line.CommodityTag)).Returns(true);
		var sold = CreateCommodityItem(94, line.Item, line.CommodityMaterial, 12000);
		var source = Mock.Get(sold.Object.GetItemType<ICommodity>()!);
		source.SetupGet(x => x.Parent).Returns(sold.Object);
		var colour = Mock.Of<ICharacteristicDefinition>();
		var brown = Mock.Of<ICharacteristicValue>();
		var variables = new Mock<IVariable>();
		var fresh = new Mock<IVariable>();
		variables.SetupGet(x => x.CharacteristicDefinitions).Returns([colour]);
		fresh.SetupGet(x => x.CharacteristicDefinitions).Returns([colour]);
		variables.Setup(x => x.GetCharacteristic(colour)).Returns(brown);
		sold.Setup(x => x.GetItemType<IVariable>()).Returns(variables.Object);
		refill.Setup(x => x.GetItemType<IVariable>()).Returns(fresh.Object);
		source.SetupGet(x => x.Tag).Returns(child.Object);
		source.SetupGet(x => x.UseIndirectQuantityDescription).Returns(true);
		var replacement = shop.DoAutoRestockForMerchandise(line, [(sold.Object, null!)]).Single();
		var pile = replacement.GetItemType<ICommodity>()!;
		Assert.AreSame(child.Object, pile.Tag);
		fresh.Verify(x => x.SetCharacteristic(colour, brown), Times.Once);
		Assert.IsTrue(pile.UseIndirectQuantityDescription);
		Assert.AreEqual(10000.0, pile.Weight);
		Assert.AreEqual(12000.0, source.Object.Weight);
		Assert.AreEqual(120m, shop.TransactionRecords.Single().PretaxValue);
	}

	[TestMethod]
	public void AutoRestock_StallCannotAcceptCommodity_CreatesNoStockOrExpense()
	{
		var (shop, line, refill, _) = WeightedStore(stall: true);
		var transient = (TransientShop)shop;
		Assert.IsFalse(transient.DoAutoRestockForMerchandise(line).Any());
		var stall = new Mock<IShopStall>();
		stall.SetupGet(x => x.Contents).Returns([]);
		stall.Setup(x => x.CanPut(It.IsAny<IGameItem>())).Returns(false);
		transient.CurrentStall = stall.Object;
		Assert.IsFalse(transient.DoAutoRestockForMerchandise(line).Any());
		refill.Verify(x => x.Delete(), Times.Once);
		refill.Verify(x => x.Login(), Times.Never);
		Assert.IsFalse(shop.TransactionRecords.Any());
	}
}
