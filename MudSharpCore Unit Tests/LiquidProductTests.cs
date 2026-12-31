using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Construction;
using MudSharp.Events;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Units;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;
using MudSharp.Work.Crafts;
using MudSharp.Work.Crafts.Products;
using MudSharp.Work.Crafts.Inputs;
using MudSharp.GameItems.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;

namespace MudSharp_Unit_Tests;

[TestClass]
public class LiquidProductTests
{
	[TestMethod]
	public void LiquidProduct_ProduceProduct_FillsCreatedContainer()
	{
		var liquid = Liquid(1, "barley beer").Object;
		var container = LiquidContainer(capacity: 5.0, currentVolume: 0.0);
		var item = Item(container.Object);
		var proto = Proto(10, "a sealed amphora", item.Object, hasLiquidContainerPrototype: true).Object;
		var product = Product(proto, liquid, volume: 3.0);
		var component = ActiveCraftComponent();

		var data = product.ProduceProduct(component.Object, ItemQuality.Good);

		var products = ((ICraftProductDataWithItems)data).Products.ToList();
		Assert.AreEqual(1, products.Count);
		Assert.AreSame(item.Object, products[0]);
		container.Verify(x => x.MergeLiquid(It.Is<LiquidMixture>(m => Math.Abs(m.TotalVolume - 3.0) < 0.0001), null, "craft"), Times.Once);
		item.Verify(x => x.HandleEvent(EventType.ItemFinishedLoading, item.Object), Times.Never);

		var location = new Mock<IRoom>();
		data.ReleaseProducts(location.Object, RoomLayer.GroundLevel);

		item.Verify(x => x.HandleEvent(EventType.ItemFinishedLoading, item.Object), Times.Once);
		item.Verify(x => x.Login(), Times.Once);
	}

	[TestMethod]
	public void LiquidProduct_ProduceProduct_RejectsNonContainerTargets()
	{
		var liquid = Liquid(1, "barley beer").Object;
		var item = Item(null);
		var proto = Proto(10, "a sealed amphora", item.Object, hasLiquidContainerPrototype: false).Object;
		var product = Product(proto, liquid, volume: 3.0);

		var exception = Assert.ThrowsExactly<ApplicationException>(() =>
			product.ProduceProduct(ActiveCraftComponent().Object, ItemQuality.Standard));

		StringAssert.Contains(exception.Message, "is not a liquid container");
		item.Verify(x => x.Delete(), Times.Once);
	}

	[TestMethod]
	public void LiquidProduct_ProduceProduct_RejectsInsufficientCapacity()
	{
		var liquid = Liquid(1, "barley beer").Object;
		var container = LiquidContainer(capacity: 2.0, currentVolume: 0.5);
		var item = Item(container.Object);
		var proto = Proto(10, "a sealed amphora", item.Object, hasLiquidContainerPrototype: true).Object;
		var product = Product(proto, liquid, volume: 3.0);

		var exception = Assert.ThrowsExactly<ApplicationException>(() =>
			product.ProduceProduct(ActiveCraftComponent().Object, ItemQuality.Standard));

		StringAssert.Contains(exception.Message, "only has");
		container.Verify(x => x.MergeLiquid(It.IsAny<LiquidMixture>(), null, "craft"), Times.Never);
		item.Verify(x => x.Delete(), Times.Once);
	}

	private sealed class VesselProto(IFuturemud world) : LiquidContainerGameItemComponentProto(
		new MudSharp.Models.GameItemComponentProto { Id = 9, Name = "Jug", EditableItem = new(),
			Definition = "<Definition LiquidCapacity='2' WeightLimit='2000'/>" }, world);

	private sealed class Work(IGameItem parent)
		: ActiveCraftGameItemComponent((ActiveCraftGameItemComponentProto)null!, parent, true)
	{
		public XElement Xml => XElement.Parse(SaveToXml());
		public void Load(XElement root) => LoadFromXml(root);
	}

	private sealed class MustInput(IFuturemud world) : LiquidUseInput(
		new CraftInput { Definition = "<Definition><Liquid>1</Liquid><Amount>1.5</Amount></Definition>" },
		Mock.Of<ICraft>(), world);

	[TestMethod]
	[DataRow(1.499, true, false)]
	[DataRow(1.5, false, false)]
	[DataRow(1.5, true, true)]
	[DataRow(1.6, true, true)]
	public void LiquidInput_FindAndScoutAgreeForOneVessel(double amount, bool open, bool matches)
	{
		var liquid = Liquid(1, "must");
		liquid.Setup(x => x.LiquidCountsAs(liquid.Object)).Returns(true);
		var vessel = LiquidContainer(2, amount);
		var item = Item(vessel.Object);
		var world = Gameworld(Proto(10, "ewer", item.Object, true).Object, liquid.Object).Object;
		vessel.SetupGet(x => x.IsOpen).Returns(open);
		vessel.SetupGet(x => x.Parent).Returns(item.Object);
		vessel.SetupGet(x => x.LiquidMixture).Returns(new LiquidMixture(liquid.Object, amount, world));
		var actor = new Mock<MudSharp.Character.ICharacter>();
		actor.SetupGet(x => x.ContextualItems).Returns(new[] { item.Object });
		var input = new MustInput(world);
		Assert.AreEqual(matches, input.ScoutInput(actor.Object).Any());
		Assert.AreEqual(matches, input.IsInput(item.Object));
	}

	private sealed class EmptyVessel(ICraft craft, IFuturemud world) : SimpleItemInput(
		new CraftInput { Id = 11, Definition = "<Definition><TargetItemId>10</TargetItemId><Quantity>1</Quantity>" +
			"<RequireEmptyLiquidContainer>true</RequireEmptyLiquidContainer><MinimumCondition>0.5</MinimumCondition></Definition>" }, craft, world);

	[TestMethod]
	[DataRow("complete")]
	[DataRow("cancel")]
	[DataRow("delete")]
	[DataRow("failure")]
	public void FillVessel_ReloadedFinalPhase_PreservesOneVesselAndOnlyFillsOnSuccess(string path)
	{
		var liquid = Liquid(1, "must");
		liquid.SetupGet(x => x.Density).Returns(1020);
		var container = new Mock<IPreparedLiquidContainer>();
		var item = Item(container.Object);
		item.SetupGet(x => x.Id).Returns(17);
		item.SetupGet(x => x.Condition).Returns(0.9);
		item.SetupGet(x => x.DamageCondition).Returns(1.0);
		item.SetupGet(x => x.Quantity).Returns(1);
		item.Setup(x => x.GetItemType<IPreparedLiquidContainer>()).Returns(container.Object);
		item.Object.Quality = ItemQuality.Excellent;
		var proto = Proto(10, "a marked jug", item.Object, true);
		var world = Gameworld(proto.Object, liquid.Object);
		Mock.Get(world.Object.UnitManager).SetupGet(x => x.BaseFluidToLitres).Returns(1);
		Mock.Get(world.Object.UnitManager).SetupGet(x => x.BaseWeightToKilograms).Returns(0.001);
		var jug = new VesselProto(world.Object);
		proto.Setup(x => x.GetItemType<ILiquidContainerPrototype>()).Returns(jug);
		container.SetupGet(x => x.Prototype).Returns(jug);
		container.SetupGet(x => x.OwnsLiquidMixture).Returns(true);
		container.SetupGet(x => x.LiquidCapacity).Returns(2);
		var room = new Mock<IRoom>();
		room.SetupGet(x => x.Id).Returns(21);
		world.SetupGet(x => x.Rooms).Returns(Repository(new[] { room.Object }).Object);
		world.Setup(x => x.TryGetItem(17, false)).Returns(item.Object);
		var craft = new Mock<ICraft>();
		craft.SetupGet(x => x.Id).Returns(1);
		craft.SetupGet(x => x.RevisionNumber).Returns(1);
		var crafts = new Mock<IUneditableRevisableAll<ICraft>>();
		crafts.Setup(x => x.Get(1, 1)).Returns(craft.Object);
		world.SetupGet(x => x.Crafts).Returns(crafts.Object);
		var input = new EmptyVessel(craft.Object, world.Object);
		craft.SetupGet(x => x.Inputs).Returns([input]);
		var product = new FillVesselProduct(new CraftProduct { Id = 12,
			Definition = "<Definition><ProductProducedId>10</ProductProducedId><Liquid>1</Liquid>" +
			             "<LiquidVolume>1.5</LiquidVolume></Definition>" }, craft.Object, world.Object);
		craft.SetupGet(x => x.Products).Returns([product]);
		Assert.IsFalse(product.IsValid(), "A fixed vessel cannot be reserved.");
		proto.Setup(x => x.IsItemType<IHoldablePrototype>()).Returns(true);
		proto.Setup(x => x.IsItemType<IStackablePrototype>()).Returns(true);
		Assert.IsFalse(product.IsValid(), "Stackable vessels are ambiguous.");
		proto.Setup(x => x.IsItemType<IStackablePrototype>()).Returns(false);
		Assert.IsTrue(product.IsValid());
		Assert.IsFalse(input.IsInput(item.Object), "A closed vessel must be rejected.");
		container.SetupGet(x => x.IsOpen).Returns(true);
		product.LiquidVolume = 2;
		Assert.IsFalse(input.IsInput(item.Object), "2 L fits by volume but weighs 2040 g.");
		product.LiquidVolume = 1.5;
		container.SetupGet(x => x.LiquidVolume).Returns(0.01);
		Assert.IsFalse(input.IsInput(item.Object));
		container.SetupGet(x => x.LiquidVolume).Returns(0);
		Assert.IsTrue(input.IsInput(item.Object));
		item.SetupGet(x => x.IsInProtectedCustody).Returns(true);
		Assert.IsFalse(input.IsInput(item.Object));
		item.SetupGet(x => x.IsInProtectedCustody).Returns(false);
		container.SetupGet(x => x.LiquidMixture).Returns(new LiquidMixture(Array.Empty<LiquidInstance>(), world.Object));
		Assert.IsTrue(input.IsInput(item.Object), "An emptied jug can retain an empty mixture.");
		item.SetupGet(x => x.Gameworld).Returns(world.Object);
		world.SetupGet(x => x.Items).Returns(Repository(Array.Empty<IGameItem>()).Object);
		var parent = Mock.Of<IGameItem>(x => x.Gameworld == world.Object && x.Location == room.Object);
		var work = new Work(parent) { Craft = craft.Object, Phase = 3 };
		var reservation = input.LoadDataFromXml(XElement.Parse("<Data><Consumed>17</Consumed><VesselRoom>21</VesselRoom>" +
			"<VesselLayer>0</VesselLayer></Data>"), world.Object);
		work.ConsumedInputs[input] = (reservation.Perceivable, reservation);
		var receipt = product.ProduceProduct(work, ItemQuality.Poor);
		Assert.AreEqual(0, ((ICraftProductDataWithItems)receipt).Products.Count());
		work.ProducedProducts[product] = receipt;
		var save = work.Xml;
		save.Add(new XElement("FinalPhasePending", true),
			new XElement("Produced", new XAttribute("id", 12), receipt.SaveToXml()));
		var pending = new Work(parent);
		pending.Load(save);
		var restored = new Work(parent);
		restored.Load(pending.Xml);
		var loaded = restored.ProducedProducts[product];
		Assert.AreSame(item.Object, loaded.Perceivable);
		item.SetupGet(x => x.Condition).Returns(0.4);
		Assert.IsFalse(restored.ValidReservedInputs(out _));
		Assert.IsFalse(product.CompleteProduct(null!, restored, loaded, out _));
		item.SetupGet(x => x.Condition).Returns(0.9);
		Assert.IsTrue(restored.ValidReservedInputs(out var reason), reason);
		if (path == "complete")
		{
			Assert.IsTrue(product.CompleteProduct(null!, restored, loaded, out var error), error);
			Assert.IsTrue(product.CompleteProduct(null!, restored, loaded, out _));
			Assert.AreSame(item.Object, ((ICraftProductDataWithItems)loaded).Products.Single());
		}

		if (path == "failure")
		{
			restored.HasFailed = true;
			Assert.IsFalse(product.CompleteProduct(null!, restored, loaded, out _));
		}

		if (path != "delete") restored.ReleaseItems(room.Object, RoomLayer.GroundLevel);
		restored.Delete();
		restored.Delete();
		container.Verify(x => x.CommitPreparedLiquidMixture(It.Is<LiquidMixture>(m =>
			Math.Abs(m.TotalWeight - 1530.0) < 1e-6)), path == "complete" ? Times.Once() : Times.Never());
		room.Verify(x => x.Insert(item.Object, true), Times.Once());
		world.Verify(x => x.Add(item.Object), Times.Once());
		item.Verify(x => x.Delete(), Times.Never());
		item.Verify(x => x.Login(), Times.Once());
		proto.Verify(x => x.CreateNew(null), Times.Never());
		Assert.AreEqual(ItemQuality.Excellent, item.Object.Quality);
	}

	private static LiquidProduct Product(IGameItemProto proto, ILiquid liquid, double volume)
	{
		var gameworld = Gameworld(proto, liquid).Object;
		var craftProduct = new CraftProduct
		{
			Id = 1,
			ProductType = "LiquidProduct",
			Definition = new XElement("Definition",
				new XElement("ProductProducedId", proto.Id),
				new XElement("Quantity", 1),
				new XElement("Liquid", liquid.Id),
				new XElement("LiquidVolume", volume),
				new XElement("Skin", 0)
			).ToString(),
			OriginalAdditionTime = DateTime.UtcNow
		};
		return (LiquidProduct)Activator.CreateInstance(
			typeof(LiquidProduct),
			BindingFlags.Instance | BindingFlags.NonPublic,
			null,
			new object[] { craftProduct, new Mock<ICraft>().Object, gameworld },
			null)!;
	}

	private static Mock<IFuturemud> Gameworld(IGameItemProto proto, ILiquid liquid)
	{
		var unitManager = new Mock<IUnitManager>();
		unitManager.Setup(x => x.DescribeMostSignificantExact(It.IsAny<double>(), UnitType.FluidVolume, It.IsAny<MudSharp.Accounts.IAccount>()))
		           .Returns<double, UnitType, MudSharp.Accounts.IAccount>((value, _, _) => $"{value:N1} litres");
		var gameworld = new Mock<IFuturemud>();
		gameworld.SetupGet(x => x.ItemProtos).Returns(RevisableRepository(new[] { proto }).Object);
		gameworld.SetupGet(x => x.Liquids).Returns(Repository(new[] { liquid }).Object);
		gameworld.SetupGet(x => x.ItemSkins).Returns(RevisableRepository(Array.Empty<IGameItemSkin>()).Object);
		gameworld.SetupGet(x => x.UnitManager).Returns(unitManager.Object);
		gameworld.Setup(x => x.GetStaticBool("DisableCraftQualityCalculation")).Returns(false);
		gameworld.Setup(x => x.Add(It.IsAny<IGameItem>()));
		return gameworld;
	}

	private static Mock<ILiquid> Liquid(long id, string name)
	{
		var mock = new Mock<ILiquid>();
		mock.SetupGet(x => x.Id).Returns(id);
		mock.SetupGet(x => x.Name).Returns(name);
		mock.SetupGet(x => x.DisplayColour).Returns(Telnet.Yellow);
		return mock;
	}

	private static Mock<ILiquidContainer> LiquidContainer(double capacity, double currentVolume)
	{
		var mock = new Mock<ILiquidContainer>();
		mock.SetupGet(x => x.LiquidCapacity).Returns(capacity);
		mock.SetupGet(x => x.LiquidVolume).Returns(currentVolume);
		return mock;
	}

	private static Mock<IGameItem> Item(ILiquidContainer container)
	{
		var mock = new Mock<IGameItem>();
		mock.SetupProperty(x => x.RoomLayer, RoomLayer.GroundLevel);
		mock.SetupProperty(x => x.Quality, ItemQuality.Standard);
		mock.SetupProperty(x => x.Skin);
		mock.Setup(x => x.GetItemType<ILiquidContainer>()).Returns(container);
		return mock;
	}

	private static Mock<IGameItemProto> Proto(long id, string sdesc, IGameItem item, bool hasLiquidContainerPrototype)
	{
		var mock = new Mock<IGameItemProto>();
		mock.SetupGet(x => x.Id).Returns(id);
		mock.SetupGet(x => x.Name).Returns(sdesc);
		mock.SetupGet(x => x.ShortDescription).Returns(sdesc);
		mock.Setup(x => x.IsItemType<ILiquidContainerPrototype>()).Returns(hasLiquidContainerPrototype);
		mock.Setup(x => x.CreateNew(null)).Returns(item);
		Mock.Get(item).SetupGet(x => x.Prototype).Returns(mock.Object);
		return mock;
	}

	private static Mock<IActiveCraftGameItemComponent> ActiveCraftComponent()
	{
		var parent = new Mock<IGameItem>();
		parent.SetupGet(x => x.RoomLayer).Returns(RoomLayer.GroundLevel);
		var component = new Mock<IActiveCraftGameItemComponent>();
		component.SetupGet(x => x.Parent).Returns(parent.Object);
		return component;
	}

	private static Mock<IUneditableAll<T>> Repository<T>(IEnumerable<T> items) where T : class, IFrameworkItem
	{
		var list = items.ToList();
		var mock = new Mock<IUneditableAll<T>>();
		mock.As<IEnumerable<T>>()
		    .Setup(x => x.GetEnumerator())
		    .Returns(() => list.GetEnumerator());
		mock.Setup(x => x.Get(It.IsAny<long>()))
		    .Returns((long id) => list.FirstOrDefault(x => x.Id == id));
		mock.Setup(x => x.GetByName(It.IsAny<string>()))
		    .Returns((string name) => list.FirstOrDefault(x => x.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase)));
		mock.Setup(x => x.GetByIdOrName(It.IsAny<string>(), It.IsAny<bool>()))
		    .Returns((string text, bool _) =>
			    long.TryParse(text, out var id)
				    ? list.FirstOrDefault(x => x.Id == id)
				    : list.FirstOrDefault(x => x.Name.Equals(text, StringComparison.InvariantCultureIgnoreCase)));
		mock.SetupGet(x => x.Count).Returns(list.Count);
		return mock;
	}

	private static Mock<IUneditableRevisableAll<T>> RevisableRepository<T>(IEnumerable<T> items) where T : class, IRevisableItem
	{
		var list = items.ToList();
		var mock = new Mock<IUneditableRevisableAll<T>>();
		mock.As<IEnumerable<T>>()
		    .Setup(x => x.GetEnumerator())
		    .Returns(() => list.GetEnumerator());
		mock.Setup(x => x.Get(It.IsAny<long>()))
		    .Returns((long id) => list.FirstOrDefault(x => x.Id == id));
		mock.Setup(x => x.GetByName(It.IsAny<string>(), It.IsAny<bool>()))
		    .Returns((string name, bool ignoreCase) => list.FirstOrDefault(x => x.Name.Equals(name, ignoreCase ? StringComparison.InvariantCultureIgnoreCase : StringComparison.InvariantCulture)));
		mock.Setup(x => x.GetByIdOrName(It.IsAny<string>(), It.IsAny<bool>()))
		    .Returns((string text, bool _) =>
			    long.TryParse(text, out var id)
				    ? list.FirstOrDefault(x => x.Id == id)
				    : list.FirstOrDefault(x => x.Name.Equals(text, StringComparison.InvariantCultureIgnoreCase)));
		return mock;
	}
}
