#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Body.Implementations;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Shops;
using MudSharp.Framework;
using MudSharp.Effects.Concrete;
using MudSharp.RPG.Checks;
using MudSharp.Form.Material;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PreparedGetStackMergeTests
{
	[TestMethod]
	public void Recognition_LookalikesKeepPhysicalMaterialAndQuantityAcrossStackOperations()
	{
		var (first, second, _) = Pair(4, 2);
		var rule = Mock.Of<IRecognitionRule>();
		var a = Mock.Of<ISolid>(x => x.Recognition == rule && x.MaterialDescription == "grey");
		var b = Mock.Of<ISolid>(x => x.Recognition == rule && x.MaterialDescription == "grey");
		first.Material = a;
		second.Material = b;
		Assert.IsFalse(first.CanMerge(second));
		Assert.IsFalse(second.CanMerge(first));
		second.Material = a;
		Assert.IsTrue(first.CanMerge(second));
		first.Merge(second);
		Assert.AreEqual(6, first.Quantity);
		var split = first.GetItemType<IStackable>()!.Split(2);
		Assert.AreSame(a, split.Material);
		Assert.AreEqual(2, split.Quantity);
		Assert.AreEqual(4, first.Quantity);
	}

	[TestMethod]
	public void EmploymentTransfer_OnlyPreventsMergingDuringTheTaskMove()
	{
		var (personal, product, _) = Pair(4, 2);
		Assert.IsTrue(personal.CanMerge(product));
		using (new EmploymentInventoryPlanLogistics.SeparateTaskItems([product]))
		{
			Assert.IsFalse(personal.CanMerge(product));
			Assert.IsFalse(product.CanMerge(personal));
		}

		Assert.IsTrue(personal.CanMerge(product));
		Assert.IsTrue(product.CanMerge(personal));
	}

	[TestMethod]
	[DataRow(true, true)]
	[DataRow(true, false)]
	[DataRow(false, true)]
	public void ShopDelivery_ReceiptedGoodsStaySeparateFromAnIdenticalPersonalStack(bool receipted, bool canHold)
	{
		var (personal, purchased, holder) = Pair(4, 2);
		purchased.GetItemType<IHoldable>()!.HeldBy = null;
		Assert.IsTrue(personal.CanMerge(purchased));
		var actor = new Mock<ICharacter>();
		var room = new Mock<IRoom>();
		actor.SetupGet(x => x.Body).Returns(holder);
		actor.SetupGet(x => x.Location).Returns(room.Object);
		var payment = new Mock<IShopCheckoutPayment>();
		payment.SetupGet(x => x.PreservePurchasedItemIdentity).Returns(receipted);
		var body = Mock.Get(holder);
		body.Setup(x => x.CanGet(purchased, 0, ItemCanGetIgnore.None)).Returns(canHold);
		body.Setup(x => x.GetWithoutMerge(purchased, true, true)).Returns(() =>
		{
			if (!canHold) return null;
			purchased.GetItemType<IHoldable>()!.HeldBy = holder;
			return purchased;
		});

		Assert.AreEqual(canHold, Shop.DeliverPurchasedItems(actor.Object, [purchased], payment.Object));
		body.Verify(x => x.GetWithoutMerge(purchased, true, true), receipted ? Times.Once : Times.Never);
		body.Verify(x => x.Get(purchased, 0, null, true, ItemCanGetIgnore.None), receipted ? Times.Never : Times.Once);
		room.Verify(x => x.Insert(purchased, true), canHold ? Times.Never : Times.Once);
		Assert.AreEqual(4, personal.Quantity);
		Assert.AreEqual(2, purchased.Quantity);
	}

	[TestMethod]
	public void CommercialFinish_PreviewAndSplitShareIdentityButRejectMergesInEitherDirection()
	{
		var (source, other, _) = Pair(10, 1);
		var world = Mock.Get(source.Gameworld);
		world.Setup(x => x.GetStaticBool("AppraisalEnabled")).Returns(true);
		world.SetupGet(x => x.DefaultPlane).Returns(() => null!);
		Mock.Get(source.Prototype).SetupGet(x => x.BasePlanarPresence).Returns(MudSharp.Planes.PlanarPresenceDefinition.DefaultMaterial(1));
		var maker = Mock.Of<ICharacter>(x => x.Id == 15);
		var shop = Mock.Of<IShop>(x => x.Id == 13);
		Assert.IsTrue(source.CanMerge(other));
		Assert.IsTrue(FalseQuality.Apply(source, maker, ItemQuality.Excellent, Difficulty.Normal));
		var claim = source.EffectsOfType<FalseQuality>().Single();
		claim.RecordPurchase(maker, shop, false);
		var preview = source.PeekSplit(3);
		Assert.AreEqual(10, source.Quantity);
		var split = source.GetItemType<IStackable>()!.Split(3);
		Assert.AreEqual(7, source.Quantity);
		foreach (var part in new[] { preview, split })
		{
			var copy = part.EffectsOfType<FalseQuality>().Single();
			Assert.AreEqual(3, part.Quantity);
			Assert.AreNotSame(copy, claim);
			Assert.AreEqual(claim.Impression, copy.Impression);
			Assert.AreEqual(claim.Sale, copy.Sale);
			Assert.AreEqual(source.Quality, part.Quality);
			Assert.IsFalse(other.CanMerge(part));
			Assert.IsFalse(part.CanMerge(other));
			Assert.IsFalse(part.CanMerge(source));
		}
	}

	[TestMethod]
	public void SurfaceLiquid_FiniteSpillPreviewSplitAndMergeConserveWetWeight()
	{
		var (stack, other, _) = Pair(10, 2);
		var world = Mock.Get(stack.Gameworld);
		world.SetupGet(x => x.UnitManager.BaseFluidToLitres).Returns(0.001);
		world.SetupGet(x => x.UnitManager.BaseWeightToKilograms).Returns(0.001);
		world.SetupGet(x => x.DefaultPlane).Returns(() => null!);
		var exposure = EnvironmentalExposureService.For(stack.Gameworld);
		var now = DateTime.UtcNow;
		exposure.Clock = () => now;
		world.Setup(x => x.GetStaticDouble("LiquidContaminationEffectDuration")).Returns(3600);
		world.Setup(x => x.GetStaticDouble("SurfaceLiquidNormalItemAreaSquareMetres")).Returns(0.1);
		world.Setup(x => x.GetStaticDouble("SurfaceLiquidFilmThicknessMillimetres")).Returns(0.1);
		var proto = Mock.Get(stack.Prototype);
		proto.SetupGet(x => x.BasePlanarPresence).Returns(MudSharp.Planes.PlanarPresenceDefinition.DefaultMaterial(1));
		proto.SetupGet(x => x.Weight).Returns(200);
		proto.SetupGet(x => x.Size).Returns(SizeCategory.Normal);
		var cotton = Mock.Of<ISolid>(s => s.Absorbency == 1.5 && s.Id == 1L);
		Mock.Get(cotton).SetupGet(x => x.ExposureProperties).Returns(new MaterialExposureProperties());
		proto.SetupGet(x => x.Material).Returns(cotton);
		var water = Mock.Of<ILiquid>(l => l.Density == 1000.0 && l.RelativeEnthalpy == 1.0 && l.Id == 1L);
		var oil = Mock.Of<ILiquid>(l => l.Density == 800.0 && l.RelativeEnthalpy == 1.0 && l.Id == 2L);
		stack.GetItemType<IHoldable>()!.HeldBy = null;
		other.GetItemType<IHoldable>()!.HeldBy = null;

		Assert.AreEqual(100.0, stack.LiquidAbsorbtionAmounts.Coating, 1e-9);
		Assert.AreEqual(3000.0, stack.LiquidAbsorbtionAmounts.Absorb, 1e-9);
		var spill = new LiquidMixture(water, 500, stack.Gameworld);
		stack.ExposeToLiquid(spill, null!, LiquidExposureDirection.Irrelevant);
		Assert.AreEqual(0.0, spill.TotalVolume, 1e-9);
		Assert.AreEqual(2500.0, stack.Weight, 1e-9);
		stack.SurfaceLiquidState.DepositResidue(proto.Object.Material, 20);
		var activeItems = exposure.ActiveCount;
		var preview = stack.PeekSplit(3);
		Assert.AreEqual(activeItems, exposure.ActiveCount);
		Assert.AreEqual(756.0, preview.Weight, 1e-9);
		Assert.AreEqual(2520.0, stack.Weight, 1e-9);
		var split = stack.GetItemType<IStackable>()!.Split(3);
		Assert.AreEqual(150.0, split.SurfaceLiquidState.LiquidVolume, 1e-9);
		Assert.AreEqual(6.0, split.SurfaceLiquidState.ResidueWeight, 1e-9);
		Assert.AreEqual(preview.Weight, split.Weight, 1e-9);
		Assert.AreEqual(2520.0, stack.Weight + split.Weight, 1e-9);

		other.SurfaceLiquidState.AddLiquid(new LiquidMixture(oil, 50, stack.Gameworld));
		Assert.IsTrue(other.CanMerge(split));
		other.Merge(split);
		Assert.IsTrue(split.SurfaceLiquidState.IsEmpty);
		Assert.AreEqual(0.0, split.Weight, 1e-9);
		Assert.IsTrue(stack.CanMerge(other));
		stack.Merge(other);
		Assert.AreEqual(12, stack.Quantity);
		Assert.AreEqual(2960.0, stack.Weight, 1e-9);
		Assert.AreEqual(20.0, stack.SurfaceLiquidState.ResidueWeight, 1e-9);
		var amounts = stack.SurfaceLiquidState.ContaminatingLiquid.Instances.ToDictionary(x => x.Liquid, x => x.Amount);
		Assert.AreEqual(500.0, amounts[water], 1e-9);
		Assert.AreEqual(50.0, amounts[oil], 1e-9);
		Assert.IsTrue(other.SurfaceLiquidState.IsEmpty);

		world.Setup(x => x.Liquids.Get(1L)).Returns(water);
		world.Setup(x => x.Liquids.Get(2L)).Returns(oil);
		world.Setup(x => x.Materials.Get(1L)).Returns(cotton);
		var loaded = new SurfaceLiquidState(stack.Gameworld, stack.SurfaceLiquidState.SaveToXml());
		Assert.AreEqual(550.0, loaded.LiquidVolume, 1e-9);
		Assert.AreEqual(560.0, loaded.AddedWeight, 1e-9);

		// A second spill exceeds the remaining space. Displaced liquid belongs to runoff.
		var secondSpill = new LiquidMixture(water, 3500, stack.Gameworld);
		var capacity = stack.LiquidAbsorbtionAmounts;
		ExposureTransport.Retain(stack, stack.SurfaceLiquidState, secondSpill, capacity.Absorb + capacity.Coating,
			LiquidExposureDirection.Irrelevant, null);
		Assert.AreEqual(330.0, secondSpill.TotalVolume, 1e-9);
		Assert.AreEqual(3720.0, stack.SurfaceLiquidState.LiquidVolume, 1e-9);
		Assert.AreEqual(6460.0, stack.Weight + secondSpill.TotalWeight, 1e-7);
	}

	[TestMethod]
	public void SurfaceLiquid_CommittedMergeMovesResidueBeforeItsObservers()
	{
		var (survivor, source, holder) = Pair(5, 3);
		Mock.Get(survivor.Gameworld).SetupGet(x => x.SaveManager.MudBootingMode).Returns(true);
		var grit = Mock.Of<ISolid>();
		source.SurfaceLiquidState.DepositResidue(grit, 12);
		survivor.SurfaceLiquidState.DepositResidue(grit, 4);
		bool observedMerge = false;
		survivor.GetItemType<StackableGameItemComponent>()!.DescriptionUpdate += (_, _) =>
		{
			if (observedMerge) return;
			observedMerge = true;
			Assert.AreEqual(16.0, survivor.SurfaceLiquidState.ResidueWeight);
			Assert.IsTrue(source.SurfaceLiquidState.IsEmpty);
			source.SurfaceLiquidState.DepositResidue(grit, 1);
		};
		survivor.MergeCommittedStackForGet(source, holder);
		Assert.IsTrue(observedMerge);
		Assert.IsFalse(source.Deleted);
		Assert.AreEqual(1.0, source.SurfaceLiquidState.ResidueWeight);
		Assert.AreEqual(16.0, survivor.SurfaceLiquidState.ResidueWeight);
		survivor.GetItemType<IStackable>()!.Quantity = 6;
		Assert.AreEqual(12.0, survivor.SurfaceLiquidState.ResidueWeight);
		survivor.GetItemType<IStackable>()!.Quantity = 8;
		Assert.AreEqual(12.0, survivor.SurfaceLiquidState.ResidueWeight);
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(-1)]
	public void EmptyStack_CannotBeRetrievedMergedOrTargeted(int quantity)
	{
		var (survivor, source, _) = Pair(5, quantity);
		Assert.AreEqual(ItemGetResponse.Unpositionable, source.CanGet());
		Assert.AreEqual(ItemGetResponse.Unpositionable, source.CanGet(0));
		Assert.AreEqual(ItemGetResponse.Unpositionable, source.CanGet(1));
		Assert.AreEqual(ItemGetResponse.Unpositionable, source.CanGet(1, ItemCanGetIgnore.IgnoreCombat | ItemCanGetIgnore.IgnoreInventoryPlans));
		Assert.IsFalse(survivor.CanMerge(source));
		Assert.IsFalse(source.CanMerge(survivor));
		CollectionAssert.AreEqual(new IGameItem[] { survivor },
			MudSharp.Character.Character.IncludeTargetProjections([source, survivor]).ToArray());
		var projections = new Mock<IProvideItemTargetProjections>();
		projections.SetupGet(x => x.TargetProjections).Returns([source, survivor]);
		var host = new Mock<IGameItem>();
		host.SetupGet(x => x.Components).Returns([projections.Object]);
		CollectionAssert.AreEqual(new IGameItem[] { host.Object, survivor },
			MudSharp.Character.Character.IncludeTargetProjections([host.Object]).ToArray());
		Assert.AreEqual(5, survivor.Quantity);
		Assert.AreEqual(quantity, source.Quantity);
	}

	[TestMethod]
	public void CommittedGetStackMerge_AdditionalComponentRemnant_CannotBePickedUpOrMergedAgain()
	{
		var (survivor, source, holder) = Pair(5, 3);
		((List<IGameItemComponent>)typeof(GameItem).GetField("_components", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(source)!)
			.Add(Mock.Of<IGameItemComponent>());
		survivor.MergeCommittedStackForGet(source, holder);
		Assert.IsFalse(source.Deleted);
		Assert.AreEqual(8, survivor.Quantity);
		Assert.AreEqual(0, source.Quantity);
		Assert.AreEqual(ItemGetResponse.Unpositionable, source.CanGet(0));
		Assert.IsFalse(survivor.CanMerge(source));
		source.GetItemType<IStackable>()!.Quantity = 2;
		Assert.IsTrue(survivor.CanMerge(source), "A legitimate later refill remains mergeable.");

	}

	[TestMethod]
	[DataRow(0, false)]
	[DataRow(-1, false)]
	[DataRow(2, false)]
	[DataRow(2, true)]
	public void PreparedFloorRecovery_OnlyRestoresPositiveStackValue(int quantity, bool emptyDuringDrop)
	{
		var (_, source, _) = Pair(5, quantity);
		source.GetItemType<IHoldable>()!.HeldBy = null;
		var floor = new Mock<IRoom>();
		var items = new List<IGameItem>();
		floor.SetupGet(x => x.GameItems).Returns(items);
		floor.Setup(x => x.Insert(It.IsAny<IGameItem>(), It.IsAny<bool>()))
			.Callback<IGameItem, bool>((item, _) => items.Add(item));
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.Location).Returns(floor.Object);
		if (emptyDuringDrop)
		{
			var component = new Mock<IGameItemComponent>();
			var emptied = false;
			component.Setup(x => x.Taken()).Callback(() =>
			{
				if (emptied) return;
				emptied = true;
				source.GetItemType<IStackable>()!.Quantity = 0;
			});
			((List<IGameItemComponent>)typeof(GameItem).GetField("_components", BindingFlags.Instance | BindingFlags.NonPublic)!
				.GetValue(source)!).Add(component.Object);
		}
		var recover = ComponentUnloadCompletion.PrepareFloor(actor.Object, source, actor.Object);
		Assert.IsNotNull(recover);
		recover();

		Assert.AreEqual(emptyDuringDrop ? 0 : quantity, source.Quantity);
		Assert.AreEqual(quantity > 0 && !emptyDuringDrop ? 1 : 0, items.Count);
		Assert.IsNull(source.GetItemType<IHoldable>()!.HeldBy);
		if (quantity <= 0 || emptyDuringDrop) Assert.IsNull(source.DirectLocation);
		else Assert.AreSame(floor.Object, source.DirectLocation);
		if (emptyDuringDrop)
		{
			source.GetItemType<IStackable>()!.Quantity = 2;
			recover();
			Assert.AreSame(floor.Object, source.DirectLocation);
			CollectionAssert.AreEqual(new IGameItem[] { source }, items);
			Assert.AreEqual(2, source.Quantity);
		}
	}

	[TestMethod]
	[DataRow("ammo")]
	[DataRow("foreign-component")]
	[DataRow("callback-component")]
	[DataRow("delete-throw")]
	[DataRow("refill")]
	[DataRow("refill-empty")]
	[DataRow("refill-empty-throw")]
	public void GetCompletion_AbsorbedSourceHasNoEmptyFloorRemnantAndPreservesRefills(string scenario)
	{
		var (survivor, source, _) = Pair(5, 3);
		var body = TestObjectFactory.CreateUninitialized<Body>();
		var floor = new Mock<IRoom>();
		var floorItems = new List<IGameItem>();
		floor.SetupGet(x => x.GameItems).Returns(floorItems);
		floor.Setup(x => x.Insert(It.IsAny<IGameItem>(), It.IsAny<bool>()))
			.Callback<IGameItem, bool>((item, _) => floorItems.Add(item));
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.Body).Returns(body);
		actor.SetupGet(x => x.Location).Returns(floor.Object);
		actor.SetupGet(x => x.Gameworld).Returns(source.Gameworld);
		body.Actor = actor.Object;
		typeof(Body).GetField("_heldItems", BindingFlags.Instance | BindingFlags.NonPublic)!
			.SetValue(body, new List<Tuple<IGameItem, IGrab>> { Tuple.Create<IGameItem, IGrab>(survivor, Mock.Of<IGrab>()) });
		var wielded = typeof(Body).GetField("_wieldedItems", BindingFlags.Instance | BindingFlags.NonPublic)!;
		wielded.SetValue(body, Activator.CreateInstance(wielded.FieldType));
		survivor.GetItemType<IHoldable>()!.HeldBy = body;
		source.GetItemType<IHoldable>()!.HeldBy = body;
		var sourceComponents = (List<IGameItemComponent>)typeof(GameItem)
			.GetField("_components", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(source)!;
		if (scenario == "ammo")
		{
			sourceComponents.Add(new AmmunitionGameItemComponent((AmmunitionGameItemComponentProto)null!, source, temporary: true));
			((List<IGameItemComponent>)typeof(GameItem).GetField("_components", BindingFlags.Instance | BindingFlags.NonPublic)!
				.GetValue(survivor)!).Add(new AmmunitionGameItemComponent((AmmunitionGameItemComponentProto)null!, survivor, temporary: true));
		}
		var foreign = Mock.Of<IGameItemComponent>();
		if (scenario == "foreign-component") sourceComponents.Add(foreign);
		if (scenario == "callback-component") survivor.GetItemType<StackableGameItemComponent>()!.DescriptionUpdate += (_, _) => sourceComponents.Add(foreign);
		var expected = new InvalidOperationException("fixture deletion failure");
		source.OnDeleted += _ =>
		{
			if (scenario == "delete-throw") throw expected;
			if (scenario is "refill" or "refill-empty" or "refill-empty-throw") source.GetItemType<IStackable>()!.Quantity = 2;
			if (scenario is "refill-empty" or "refill-empty-throw")
			{
				var component = new Mock<IGameItemComponent>();
				component.Setup(x => x.Taken()).Callback(() =>
				{
					source.GetItemType<IStackable>()!.Quantity = 0;
					if (scenario == "refill-empty-throw") throw expected;
				});
				sourceComponents.Add(component.Object);
			}
		};
		var preparedType = typeof(Body).GetNestedType("PreparedGet", BindingFlags.NonPublic)!;
		var placement = Activator.CreateInstance(preparedType, [null!, survivor, actor.Object, floor.Object, RoomLayer.GroundLevel])!;
		object?[] arguments = [source, placement, null, true, false];
		var completion = typeof(Body).GetMethod("CompleteGetPlacementWithResult", BindingFlags.Instance | BindingFlags.NonPublic)!;
		if (scenario is "delete-throw" or "refill-empty-throw")
		{
			var error = Assert.ThrowsExactly<TargetInvocationException>(() => completion.Invoke(body, arguments));
			Assert.AreSame(expected, error.InnerException, error.InnerException?.ToString());
		}
		else Assert.IsTrue((bool)completion.Invoke(body, arguments)!);

		// Reflection copies out parameters only on successful completion.
		if (scenario is not ("delete-throw" or "refill-empty-throw")) Assert.AreSame(survivor, arguments[2]);
		Assert.AreEqual(8, survivor.Quantity);
		Assert.AreEqual(scenario == "refill" ? 2 : 0, source.Quantity);
		Assert.AreEqual(scenario == "ammo", source.Deleted);
		Assert.IsNull(source.GetItemType<IHoldable>()!.HeldBy);
		if (scenario == "refill")
		{
			CollectionAssert.AreEqual(new IGameItem[] { source }, floorItems);
			Assert.AreSame(floor.Object, source.DirectLocation);
			Assert.AreEqual(ItemGetResponse.CanGet, source.CanGet(0));
		}
		else
		{
			Assert.AreEqual(0, floorItems.Count);
			Assert.IsNull(source.DirectLocation);
			Assert.IsFalse(survivor.CanMerge(source));
			Assert.AreNotEqual(ItemGetResponse.CanGet, source.CanGet(0));
			Assert.AreEqual(0, MudSharp.Character.Character.IncludeTargetProjections([source]).Count());
		}
		if (scenario is "foreign-component" or "callback-component") Assert.IsTrue(source.Components.Contains(foreign));
	}

	[TestMethod]
	[DataRow("valid")]
	[DataRow("refill")]
	[DataRow("relocate")]
	[DataRow("owner")]
	[DataRow("throw")]
	[DataRow("description-refill")]
	[DataRow("foreign-component")]
	public void CommittedGetStackMerge_ObserversSeeConservedValueAndCleanupPreservesMutation(string scenario)
	{
		var (survivor, source, holder) = Pair(5, 3);
		var a = survivor.GetItemType<StackableGameItemComponent>();
		var b = source.GetItemType<StackableGameItemComponent>();
		var descriptions = 0;
		a.DescriptionUpdate += (_, _) =>
		{
			++descriptions;
			Assert.AreEqual(8, a.Quantity);
			Assert.AreEqual(0, b.Quantity);
			if (scenario == "description-refill") b.Quantity = 2;
			if (scenario == "foreign-component")
				((List<IGameItemComponent>)typeof(GameItem).GetField("_components", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(source)!).Add(Mock.Of<IGameItemComponent>());
		};
		var deletions = 0;
		source.OnDeleted += _ =>
		{
			++deletions;
			Assert.AreEqual(8, a.Quantity);
			Assert.AreEqual(0, b.Quantity);
			if (scenario == "refill") b.Quantity = 2;
			if (scenario == "relocate") typeof(GameItem).GetProperty(nameof(GameItem.Location))!.SetValue(source, Mock.Of<IRoom>());
			if (scenario == "owner") source.SetOwner(Mock.Of<IFrameworkItem>(x => x.Id == 91 && x.FrameworkItemType == "Organisation"));
			if (scenario == "throw") throw new InvalidOperationException("fixture observer");
		};
		var call = typeof(GameItem).GetMethod("MergeCommittedStackForGet", BindingFlags.Instance | BindingFlags.NonPublic)!;
		if (scenario == "throw")
		{
			var error = Assert.ThrowsExactly<TargetInvocationException>(() => call.Invoke(survivor, [source, holder]));
			Assert.IsInstanceOfType(error.InnerException, typeof(InvalidOperationException));
		}
		else call.Invoke(survivor, [source, holder]);
		Assert.AreEqual(8, survivor.Quantity);
		Assert.AreEqual(scenario is "refill" or "description-refill" ? 2 : 0, source.Quantity);
		Assert.AreEqual(1, descriptions);
		Assert.AreEqual(scenario is "description-refill" or "foreign-component" ? 0 : 1, deletions);
		Assert.AreEqual(scenario == "valid", source.Deleted);
		Assert.IsFalse(survivor.Deleted);
		Assert.AreSame(holder, survivor.GetItemType<IHoldable>()!.HeldBy);
		if (scenario == "relocate") Assert.IsNotNull(source.DirectLocation);
		if (scenario == "owner") Assert.AreEqual(new ItemOwnershipReference("Organisation", 91), source.OwnershipReference);
	}

	[TestMethod]
	public void CommittedGetStackMerge_OverflowRefusesBeforeEitherQuantityChanges()
	{
		var (survivor, source, holder) = Pair(int.MaxValue, 1);
		var error = Assert.ThrowsExactly<TargetInvocationException>(() =>
			typeof(GameItem).GetMethod("MergeCommittedStackForGet", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(survivor, [source, holder]));
		Assert.IsInstanceOfType(error.InnerException, typeof(OverflowException));
		Assert.AreEqual(int.MaxValue, survivor.Quantity);
		Assert.AreEqual(1, source.Quantity);
		Assert.IsFalse(source.Deleted);
	}

	[TestMethod]
	[DataRow("load", "valid")]
	[DataRow("load", "refill")]
	[DataRow("load", "foreign")]
	[DataRow("unload", "valid")]
	[DataRow("unload", "refill")]
	[DataRow("unload", "foreign")]
	[DataRow("load", "active")]
	[DataRow("unload", "active")]
	public void AmmoMerge_ConservesNativeLeafAndRefusesActiveProjectile(string operation, string mutation)
	{
		var (survivor, source, holder) = Pair(5, 3);
		void AddAmmo(GameItem item)
		{
			((List<IGameItemComponent>)typeof(GameItem).GetField("_components", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(item)!)
				.Add(new AmmunitionGameItemComponent((AmmunitionGameItemComponentProto)null!, item, temporary: true));
		}
		AddAmmo(survivor); AddAmmo(source);
		if (operation == "load") source.GetItemType<IHoldable>()!.HeldBy = null;
		if (mutation == "active") typeof(AmmunitionGameItemComponent).GetField("_currentFireContext", BindingFlags.Instance | BindingFlags.NonPublic)!
			.SetValue(source.GetItemType<AmmunitionGameItemComponent>(), new RangedFireContext());
		var deletes = 0;
		source.OnDeleted += _ =>
		{
			++deletes; Assert.AreEqual(0, source.Quantity); Assert.AreEqual(8, survivor.Quantity);
			if (mutation == "refill") source.GetItemType<IStackable>()!.Quantity = 2;
		};
		if (mutation == "foreign") ((List<IGameItemComponent>)typeof(GameItem).GetField("_components", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(source)!).Add(Mock.Of<IGameItemComponent>());
		var method = typeof(GameItem).GetMethod(operation == "load" ? "MergeCommittedAmmoStackForLoad" : "MergeCommittedAmmoStackForGet", BindingFlags.Instance | BindingFlags.NonPublic)!;
		if (mutation == "active") Assert.ThrowsExactly<TargetInvocationException>(() => method.Invoke(survivor, [source, holder]));
		else method.Invoke(survivor, [source, holder]);
		Assert.AreEqual(mutation == "active" ? 5 : 8, survivor.Quantity);
		Assert.AreEqual(mutation == "active" ? 3 : mutation == "refill" ? 2 : 0, source.Quantity);
		Assert.AreEqual(mutation == "active" || mutation == "foreign" ? 0 : 1, deletes);
		Assert.AreEqual(mutation == "valid", source.Deleted);
	}

	[TestMethod]
	[DataRow("valid")]
	[DataRow("description-throw")]
	[DataRow("add-throw")]
	[DataRow("reject")]
	public void PreparedAmmoSplit_BindsAndDebitsBeforeCopyObservers(string scenario)
	{
		var (_, source, holder) = Pair(5, 3);
		var world = Mock.Get(source.Gameworld);
		world.SetupGet(x => x.SaveManager.MudBootingMode).Returns(true);
		source.SurfaceLiquidState.DepositResidue(Mock.Of<ISolid>(), 9);
		Mock.Get(source.Prototype).SetupGet(x => x.Morphs).Returns(true);
		var morph = typeof(GameItem).GetProperty("CachedMorphTime", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!;
		morph.SetValue(source, TimeSpan.FromMinutes(2));
		((List<IGameItemComponent>)typeof(GameItem).GetField("_components", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(source)!)
			.Add(new AmmunitionGameItemComponent((AmmunitionGameItemComponentProto)null!, source, temporary: true));
		var expected = new InvalidOperationException("split observer"); GameItem? captured = null; var adds = 0; var guards = 0;
		world.Setup(x => x.Add(It.IsAny<IGameItem>())).Callback<IGameItem>(item =>
		{
			++adds; Assert.AreSame(captured, item); Assert.AreEqual(1, source.Quantity); Assert.AreEqual(2, item.Quantity);
			Assert.AreEqual(3.0, source.SurfaceLiquidState.ResidueWeight);
			Assert.AreEqual(6.0, item.SurfaceLiquidState.ResidueWeight);
			if (scenario == "add-throw") throw expected;
			if (scenario == "description-throw") item.GetItemType<StackableGameItemComponent>()!.DescriptionUpdate += (_, _) => throw expected;
		});
		var method = typeof(StackableGameItemComponent).GetMethod("SplitPrepared", BindingFlags.Instance | BindingFlags.NonPublic)!;
		object? Invoke() => method.Invoke(source.GetItemType<StackableGameItemComponent>(), [2, (Func<bool>)(() => ++guards != 2 || scenario != "reject"), (Action<GameItem>)(copy => captured = copy)]);
		if (scenario == "valid") { var result = Invoke(); Assert.AreSame(captured, result); }
		else
		{
			var error = Assert.ThrowsExactly<TargetInvocationException>(() => Invoke());
			if (scenario != "reject") Assert.AreSame(expected, error.InnerException);
		}
		Assert.AreEqual(scenario == "reject" ? 3 : 1, source.Quantity);
		Assert.AreEqual(scenario == "reject" ? 9.0 : 3.0, source.SurfaceLiquidState.ResidueWeight);
		Assert.AreEqual(scenario == "reject" ? 0 : 1, adds);
		Assert.AreSame(holder, source.GetItemType<IHoldable>()!.HeldBy);
		if (captured is not null)
		{
			Assert.AreEqual(2, captured.Quantity); Assert.IsNull(captured.GetItemType<IHoldable>()!.HeldBy);
			Assert.IsNull(captured.DirectLocation); Assert.AreEqual(source.OwnershipReference, captured.OwnershipReference);
			Assert.AreEqual(morph.GetValue(source), morph.GetValue(captured), "Prepared copy preserves the native cached morph timer even when Add/description observers throw.");
		}
	}

	private static (GameItem Survivor, GameItem Source, IBody Holder) Pair(int first, int second)
	{
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var proto = new Mock<IGameItemProto> { DefaultValue = DefaultValue.Mock };
		proto.SetupGet(x => x.Gameworld).Returns(world.Object);
		proto.SetupGet(x => x.Components).Returns([]);
		proto.SetupGet(x => x.Name).Returns("fixture goods");
		GameItem Item(int quantity)
		{
			var item = new GameItem(proto.Object);
			var components = (List<IGameItemComponent>)typeof(GameItem).GetField("_components", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(item)!;
			var stack = new StackableGameItemComponent((StackableGameItemComponentProto)null!, item, temporary: true) { Quantity = quantity };
			components.Add(stack);
			components.Add(new HoldableGameItemComponent((HoldableGameItemComponentProto)null!, item, temporary: true));
			return item;
		}
		var a = Item(first); var b = Item(second);
		var holder = new Mock<IBody>();
		holder.SetupGet(x => x.HeldOrWieldedItems).Returns([a]);
		a.GetItemType<IHoldable>()!.HeldBy = holder.Object;
		b.GetItemType<IHoldable>()!.HeldBy = holder.Object;
		return (a, b, holder.Object);
	}
}
