#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Influences;
using MudSharp.Work.Crafts;
using MudSharp.Work.Crafts.Inputs;
using MudSharp.Work.Crafts.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace MudSharp_Unit_Tests.Crafts;

[TestClass]
public class ConditionRepairInputTests
{
	[TestMethod]
	[DataRow(Outcome.MajorFail, 0.60, 0.60, true)]
	[DataRow(Outcome.Fail, 0.60, 0.85, false)]
	[DataRow(Outcome.Pass, 0.90, 1.00, false)]
	public void LegacyProgress_ResumesAndReturnsOriginalHarness(Outcome outcome, double initial, double expected, bool failed)
	{
		var job = new RepairJob(initial);
		job.Progress.CheckOutcome = outcome;
		var saved = job.Progress.SaveDefinition();
		saved.Element("HasFailed")!.Remove();
		saved.Descendants("RepairApplied").Remove();
		var resumed = new ProgressItem(job.Parent.Object);
		resumed.LoadDefinition(saved);

		Assert.AreEqual(failed, resumed.HasFailed);
		Assert.AreEqual(initial, job.Harness.Object.Condition);
		Assert.IsTrue(resumed.DoNextPhase(job.Effect.Object).Finished);
		Assert.AreEqual(expected, job.Harness.Object.Condition, 0.00001);
		job.Room.Verify(x => x.Insert(job.Harness.Object, It.IsAny<bool>()), Times.Once);
		job.Harness.Verify(x => x.Login(), Times.Once);
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void MaintainedSiteLostDuringFinalPhase_ReloadsPendingProductsWithoutRepeatingThePhase(bool afterRepair)
	{
		var job = new RepairJob(0.35);
		var actor = job.Effect.Object.CharacterOwner;
		Mock.Get(actor).SetupGet(x => x.Gameworld).Returns(job.World.Object);
		var service = new Mock<IInfluenceService>();
		job.World.SetupGet(x => x.Influences).Returns(service.Object);
		var checks = service.SetupSequence(x => x.CheckWork(It.IsAny<InfluenceWork>()));
		if (afterRepair) checks.Returns(InfluenceCheck.Pass);
		checks.Returns(InfluenceCheck.Refuse("The site changed."));
		var craft = Mock.Get(job.Progress.Craft);
		var output = Mock.Of<IGameItem>(x => x.Id == 55);
		job.World.Setup(x => x.TryGetItem(55, true)).Returns(output);
		var product = new Mock<ICraftProduct>();
		product.SetupGet(x => x.Id).Returns(12);
		product.Setup(x => x.LoadDataFromXml(It.IsAny<XElement>(), job.World.Object))
			.Returns<XElement, IFuturemud>((xml, world) => new BaseProduct.SimpleProductData(xml, world));
		craft.SetupGet(x => x.Products).Returns([product.Object]);
		job.Progress.BoundRoomId = 11;
		job.Progress.ProducedProducts[product.Object] = new BaseProduct.SimpleProductData([output]);
		Assert.IsFalse(job.Progress.DoNextPhase(job.Effect.Object).Finished);
		job.Effect.Verify(x => x.CancelEffect(), Times.Once);
		Assert.AreEqual(afterRepair ? 0.60 : 0.35, job.Harness.Object.Condition, 0.00001);
		job.Room.Verify(x => x.Insert(output, It.IsAny<bool>()), Times.Never);
		var restored = new ProgressItem(job.Parent.Object);
		restored.LoadDefinition(job.Progress.SaveDefinition());
		Assert.AreEqual(11L, restored.BoundRoomId);
		Assert.IsTrue(restored.AwaitingRelease);
		service.Setup(x => x.CheckWork(It.IsAny<InfluenceWork>())).Returns(InfluenceCheck.Pass);
		Assert.IsTrue(restored.DoNextPhase(job.Effect.Object).Finished);
		Assert.AreEqual(0.60, job.Harness.Object.Condition, 0.00001);
		job.Room.Verify(x => x.Insert(output, It.IsAny<bool>()), Times.Once);
		craft.Verify(x => x.HandleCraftPhase(actor, job.Effect.Object, It.IsAny<IActiveCraftGameItemComponent>(), 2), Times.Once);
	}

	[TestMethod]
	public void ReleasingCancelledWork_ReturnsOriginalHarnessAtExistingCondition()
	{
		var job = new RepairJob(0.55);
		job.Progress.ReleaseItems(job.Room.Object, RoomLayer.GroundLevel);
		Assert.AreEqual(0.55, job.Harness.Object.Condition);
		job.Room.Verify(x => x.Insert(job.Harness.Object, It.IsAny<bool>()), Times.Once);
		job.Harness.Verify(x => x.Login(), Times.Once);
	}

	[TestMethod]
	public void ReloadedCompletionReceipt_DoesNotApplyRepairTwice()
	{
		var job = new RepairJob(0.35);
		var data = job.Progress.ConsumedInputs[job.Input].Data;
		job.Input.CompleteInput(job.Harness.Object, data);
		var restored = job.Input.LoadDataFromXml(data.SaveToXml(), job.World.Object);
		job.Input.CompleteInput(job.Harness.Object, restored);
		Assert.AreEqual(0.60, job.Harness.Object.Condition, 0.00001);
	}

	[TestMethod]
	[DataRow(false, false)]
	[DataRow(true, false)]
	[DataRow(true, true)]
	public void NativeCompletion_OnlyReportsProductsAndReleasesTheInputOnce(bool tracked, bool failed)
	{
		var job = new RepairJob(0.60);
		job.Progress.HasFailed = failed;
		var product = new Mock<IGameItem>();
		product.SetupGet(x => x.Id).Returns(77);
		job.Progress.ProducedProducts.Add(Mock.Of<ICraftProduct>(), new BaseProduct.SimpleProductData([product.Object]));
		var active = job.ActiveEffect();
		var receipts = new List<IReadOnlyCollection<IGameItem>>();
		if (tracked)
		{
			active.OnProductsReleased = products =>
			{
				Assert.IsTrue(job.Progress.HasFinished);
				Assert.IsEmpty(job.Progress.ProducedProducts);
				job.Room.Verify(x => x.Insert(product.Object, true), Times.Once);
				receipts.Add(products);
			};
		}

		active.ExpireEffect();

		Assert.AreEqual(tracked ? 1 : 0, receipts.Count);
		if (tracked)
		{
			Assert.AreSame(product.Object, receipts.Single().Single());
		}

		job.Room.Verify(x => x.Insert(product.Object, tracked), Times.Once);
		job.Room.Verify(x => x.Insert(job.Harness.Object, It.IsAny<bool>()), Times.Once);
		product.Verify(x => x.Login(), Times.Once);
		job.Parent.Verify(x => x.Delete(), Times.Once);
	}

	[TestMethod]
	public void NativeCompletion_ReceiptFailureDoesNotLeaveAFinishedWorkItemInTheRoom()
	{
		var job = new RepairJob(0.60);
		var active = job.ActiveEffect();
		active.OnProductsReleased = _ => throw new InvalidOperationException("Could not save the task receipt");

		Assert.ThrowsExactly<InvalidOperationException>(active.ExpireEffect);
		Assert.IsTrue(job.Progress.HasFinished);
		job.Parent.Verify(x => x.Delete(), Times.Once);
	}

	private sealed class RepairJob
	{
		public Mock<IFuturemud> World { get; } = new() { DefaultValue = DefaultValue.Mock };
		public Mock<IRoom> Room { get; } = new();
		public Mock<IGameItem> Harness { get; } = new();
		public Mock<IGameItem> Parent { get; } = new();
		public Mock<IActiveCraftEffect> Effect { get; } = new();
		public ConditionRepairInput Input { get; }
		public ProgressItem Progress { get; }

		public ActiveCraftEffect ActiveEffect()
		{
			var effect = new ActiveCraftEffect(Effect.Object.CharacterOwner) { Component = Progress };
			Mock.Get(Progress.Craft).Setup(x => x.HandleCraftPhase(effect.CharacterOwner, effect, Progress, 2))
				.Returns(true);
			return effect;
		}

		public RepairJob(double condition)
		{
			var craft = new Mock<ICraft>();
			craft.SetupGet(x => x.Id).Returns(42);
			craft.SetupGet(x => x.RevisionNumber).Returns(6);
			craft.SetupGet(x => x.FailThreshold).Returns(Outcome.MajorFail);
			craft.SetupGet(x => x.LastPhase).Returns(2);
			craft.Setup(x => x.HandleCraftPhase(It.IsAny<ICharacter>(), Effect.Object,
				It.IsAny<IActiveCraftGameItemComponent>(), 2)).Returns(true);
			World.Setup(x => x.Crafts.Get(42, 6)).Returns(craft.Object);
			Parent.SetupGet(x => x.Gameworld).Returns(World.Object);
			Parent.SetupGet(x => x.Location).Returns(Room.Object);
			Effect.SetupGet(x => x.CharacterOwner).Returns(Mock.Of<ICharacter>(x => x.Location == Room.Object));
			Harness.SetupGet(x => x.Id).Returns(27);
			Harness.SetupProperty(x => x.Condition, condition);
			World.Setup(x => x.TryGetItem(27, false)).Returns(Harness.Object);

			Input = (ConditionRepairInput)CraftInputFactory.Factory.LoadInput(new MudSharp.Models.CraftInput
			{
				Id = 1, InputType = "ConditionRepair",
				Definition = "<Definition><TargetTagId>4</TargetTagId><RepairAmount>0.25</RepairAmount></Definition>"
			}, craft.Object, World.Object);
			craft.SetupGet(x => x.Inputs).Returns([Input]);
			Progress = new ProgressItem(Parent.Object) { Craft = craft.Object, Phase = 2 };
			Progress.ConsumedInputs[Input] = (Harness.Object, Input.ReserveInput(Harness.Object));
		}
	}

	private sealed class ProgressItem(IGameItem parent) : ActiveCraftGameItemComponent((ActiveCraftGameItemComponentProto)null!, parent, true)
	{
		public XElement SaveDefinition() => XElement.Parse(SaveToXml());
		public void LoadDefinition(XElement xml) => LoadFromXml(xml);
	}
}
