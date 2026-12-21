#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Economy;
using MudSharp.Economy.Employment;
using MudSharp.Framework;

namespace MudSharp_Unit_Tests.Economy.Employment;

public partial class UnifiedEmploymentDispatchTests
{
	private sealed class LostBatch
	{
		public readonly StockOrder Order = new() { Reserve = 0, Shelf = 0 };
		public readonly IManagerGoal Maker;
		public readonly IManagerGoal Supplier;
		public readonly ManagerGoalDefinition Definition;
		public readonly DateTimeOffset When = DateTimeOffset.MinValue;

		public LostBatch(int retries = 2, bool purchase = false)
		{
			SetRetailRecipe(Order);
			Order.AddWorkshopGoods(1);
			Mock.Get(Order.Store).SetupGet(x => x.GameItems).Returns(() => Order.WorkshopItems);
			var shop = Order.Buyer.Object;
			var stock = new StockThresholdCondition("merch:601", 2, true);
			var input = new ItemThresholdCondition(ItemThresholdCondition.CreateKey(
				EmploymentItemSelector.ForPrototype(701), Order.Store.Id, null), 1, false);
			var plan = new EmploymentActionPlan([
				new CraftTriggerActionStep("123"),
				new ShopStockTransferActionStep(shop, shop, Order.Retail.Object, Order.Floor)
			]);
			Definition = new ManagerGoalDefinition(ManagerGoalType.MaintainCraftedMerchandiseStock,
				plan.RequiredAuthority, new ManagerGoalConfiguration("Make remedies", plan, [stock, input]),
				1, TimeSpan.Zero, new ManagerGoalPolicy(riskLimits: new ManagerGoalRiskLimits { MaximumSpoilageRetries = retries }));
			Maker = shop.ManagerGoalBoard.CreateGoal(Definition, Order.Manager.Object);
			var amount = new MoneyAmount(Order.Money.Object, 3M);
			var orderPlan = purchase
				? new EmploymentActionPlan([
					new CataloguedActionShellStep("authorise", "parcels", amount),
					new CataloguedActionShellStep("reserve", "parcels", amount),
					new PurchaseActionStep(1, EmploymentItemSelector.ForPrototype(701), "402", Order.Money.Object, amount),
					new DeliverItemsActionStep(Order.Store)])
				: new EmploymentActionPlan([new DeliverItemsActionStep(Order.Store)]);
			Supplier = shop.ManagerGoalBoard.CreateGoal(new ManagerGoalDefinition(
				ManagerGoalType.MaintainCraftMaterialSupply, orderPlan.RequiredAuthority,
				new ManagerGoalConfiguration("Replenish parcels", orderPlan, [stock, input with { BelowThreshold = true }]),
				1, TimeSpan.Zero, purchase ? new ManagerGoalPolicy(budgetLimits: [amount]) : null), Order.Manager.Object);
		}

		public IReadOnlyCollection<IEmploymentActiveTask> Check(IManagerGoal goal) =>
			Order.Buyer.Object.ManagerGoalBoard.EvaluateGoal(goal, new EmploymentTaskContext(Order.Buyer.Object), When);

		public EmploymentActiveTask Start()
		{
			var pending = Check(Maker);
			Assert.HasCount(1, pending, Maker.LastEvaluationResult);
			var task = (EmploymentActiveTask)pending.Single();
			task.Assign(Order.Worker.Object);
			return task;
		}

		public EmploymentActiveTask Spoil(string kind = "ordinary")
		{
			var task = Start();
			var state = JsonSerializer.Serialize(new
			{
				Version = "craft-v2", CraftId = 123, Revision = kind == "changed" ? 1 : 0, CraftName = "Make tablets",
				ActiveItemId = 0, TaskInputItemIds = Array.Empty<long>(),
				OutputItemIds = kind == "salvage" ? new long[] { 42 } : [],
				Release = new
				{
					RoomId = 11, WorkerId = kind == "worker" ? 44 : 2, Failed = kind != "success",
					ConsumedItemIds = Array.Empty<long>()
				}
			});
			task.MarkStep(0, kind == "released" ? EmploymentActionStepStatus.InProgress : EmploymentActionStepStatus.Failed,
				new EmploymentActionStepOperationalState(
				OperationalPayload: kind == "released" ? null : "craft-status=failed", CraftJobReference: kind == "missing" ? null : state,
				SelectedResources: kind == "custody" ? "unreturned" : null));
			return task;
		}
	}

	[TestMethod]
	public void ShopCraftRetry_UnstartedBatchLosesInput_ReleasesClaimForACappedOrder()
	{
		var batch = new LostBatch(purchase: true);
		var pending = batch.Check(batch.Maker).Single();
		Assert.AreEqual(EmploymentTaskStatus.Pending, pending.Status);
		batch.Order.WorkshopItems.Clear();
		Assert.IsEmpty(batch.Check(batch.Maker));
		Assert.AreEqual(EmploymentTaskStatus.Cancelled, pending.Status);
		var order = batch.Check(batch.Supplier).Single();
		Assert.AreEqual(3m, ((PurchaseActionStep)order.ActionPlan.Steps[2]).MaximumAmount!.Amount);
		Assert.IsEmpty(batch.Check(batch.Supplier));
		batch.Order.AddWorkshopGoods(1);
		Assert.IsEmpty(batch.Check(batch.Maker));
		Assert.IsTrue(batch.Order.Buyer.Object.TaskBoard.CancelActiveTask(order, null, "Parcel supplied elsewhere"));
		Assert.HasCount(1, batch.Check(batch.Maker));
	}

	[TestMethod]
	public void ShopCraftRetry_AssignedBatchLosesInput_StillRequiresItsWorker()
	{
		var batch = new LostBatch(purchase: true);
		var assigned = batch.Start();
		batch.Order.WorkshopItems.Clear();
		Assert.IsEmpty(batch.Check(batch.Maker));
		Assert.AreEqual(EmploymentTaskStatus.Assigned, assigned.Status);
		Assert.IsEmpty(batch.Check(batch.Supplier));
	}

	[TestMethod]
	public void ShopCraftRetry_ThirdReleaseBeforeCollectionStopsFreshOrders()
	{
		var batch = new LostBatch();
		batch.Spoil();
		batch.Spoil();
		var last = batch.Spoil("released");
		batch.Order.WorkshopItems.Clear();
		Assert.AreEqual(EmploymentTaskStatus.InProgress, last.Status);
		Assert.IsEmpty(batch.Check(batch.Supplier));
		StringAssert.Contains(batch.Supplier.LastEvaluationResult, "settles");
		last.MarkStep(0, EmploymentActionStepStatus.Failed,
			new EmploymentActionStepOperationalState(OperationalPayload: "craft-status=failed"));
		Assert.IsEmpty(batch.Check(batch.Supplier));
		StringAssert.Contains(batch.Supplier.LastEvaluationResult, "Review");
	}

	[TestMethod]
	public void ShopCraftRetry_QueuedPurchaseRechecksTheProductionHoldAtCheckout()
	{
		var batch = new LostBatch(purchase: true);
		batch.Order.WorkshopItems.Clear();
		var order = (EmploymentActiveTask)batch.Check(batch.Supplier).Single();
		order.Assign(batch.Order.Worker.Object);
		order.MarkStep(0, EmploymentActionStepStatus.Completed);
		order.MarkStep(1, EmploymentActionStepStatus.Completed);
		batch.Order.AddWorkshopGoods(1);
		// A sheet arrived from a different job while this order was en route.
		Assert.IsEmpty(batch.Check(batch.Maker));
		StringAssert.Contains(batch.Maker.LastEvaluationResult, "material order");
		var disputed = (EmploymentActiveTask)batch.Order.Buyer.Object.TaskBoard.CreateActiveTask("Check payment",
			new EmploymentActionPlan([new DeliverItemsActionStep(batch.Order.Store)]), batch.Order.Manager.Object);
		disputed.Quarantine("Pending reconciliation");
		var result = batch.Order.Dispatcher.AdvanceTask(order, batch.Order.Context);
		Assert.IsFalse(result.Success);
		StringAssert.Contains(result.Message, "Material orders are on hold");
		Assert.AreEqual(0, batch.Order.Sold);
	}

	[TestMethod]
	public void ShopCraftRetry_OnlyOneMakerClaimsTheSameBlankUntilDelivery()
	{
		var batch = new LostBatch();
		var host = batch.Order.Buyer.Object;
		var other = host.ManagerGoalBoard.CreateGoal(batch.Definition with
		{
			Configuration = batch.Definition.Configuration with { Description = "Other batch using the same parcel" }
		}, batch.Order.Manager.Object);
		var first = batch.Start();
		Assert.IsEmpty(batch.Check(other));
		StringAssert.Contains(other.LastEvaluationResult, "first claim");
		first.MarkStep(0, EmploymentActionStepStatus.Completed);
		first.MarkStep(1, EmploymentActionStepStatus.Completed);
		Assert.HasCount(1, batch.Check(other));
	}

	[TestMethod]
	[DataRow("complete", true)]
	[DataRow("audit", true)]
	[DataRow("interrupted", false)]
	[DataRow("recorded-transfer", false)]
	[DataRow("missing", false)]
	[DataRow("partial", false)]
	[DataRow("salvage", false)]
	[DataRow("wrong-worker", false)]
	public void ShopCraftRetry_ManagerMayResumeOnlyTheSameCompleteDelivery(string kind, bool allowed)
	{
		var batch = new LostBatch();
		var task = batch.Start();
		var order = batch.Order;
		var worker = order.Worker.Object;
		var item = order.Pill.Object;
		var body = new Mock<MudSharp.Body.IBody>();
		body.SetupGet(x => x.HeldOrWieldedItems).Returns(kind == "missing" ? [] : [item]);
		order.Worker.SetupGet(x => x.Body).Returns(body.Object);
		order.Worker.SetupGet(x => x.Location).Returns(order.Floor);
		var receipt = JsonSerializer.Serialize(new
		{
			Version = "craft-v2", CraftId = 123, Revision = 0, CraftName = "Make tablets", ActiveItemId = 0,
			OutputItemIds = kind == "partial" ? new[] { item.Id, 802L } : [item.Id],
			Release = new { RoomId = 11, WorkerId = kind == "wrong-worker" ? 81 : 2, Failed = kind == "salvage" }
		});
		task.MarkStep(0, EmploymentActionStepStatus.Completed, new EmploymentActionStepOperationalState(
			OperationalPayload: "craft-status=complete", CraftJobReference: receipt,
			SelectedResources: $"operation=collect;actor=2;items={item.Id}"));
		if (kind != "audit")
		{
			task.MarkStep(1, kind == "interrupted" ? EmploymentActionStepStatus.InProgress : EmploymentActionStepStatus.Blocked,
				kind == "recorded-transfer" ? new EmploymentActionStepOperationalState(OperationalPayload: "stocktransfer:source=1") : null);
		}
		task.Block("Counter was inaccessible");
		Assert.AreEqual(allowed, order.Buyer.Object.TaskBoard.RetryActiveTask(task, order.Manager.Object, "Check parcel"),
			task.BlockedReason);
		Assert.AreSame(worker, task.AssignedEmployee);
		Assert.AreEqual(1, task.NextStepIndex);
		Assert.AreEqual(EmploymentActionStepStatus.Completed, task.StepStates[0]);
		Assert.AreEqual(allowed ? EmploymentTaskStatus.Assigned : EmploymentTaskStatus.Blocked, task.Status);
	}

	[TestMethod]
	[DataRow(0)]
	[DataRow(1)]
	[DataRow(2)]
	public void ShopCraftRetry_SameTimeLossesStopBothTheMakerAndFreshOrdersAtTheLimit(int retries)
	{
		var batch = new LostBatch(retries);
		for (var i = 0; i <= retries; i++) batch.Spoil();
		batch.Order.WorkshopItems.Clear();
		if (retries > 0)
		{
			Assert.IsEmpty(batch.Check(batch.Supplier), "Checking supply first must not pay for another attempt.");
			StringAssert.Contains(batch.Supplier.LastEvaluationResult, "hold");
		}

		Assert.IsEmpty(batch.Check(batch.Maker));
		Assert.AreEqual(ManagerGoalStatus.Failed, batch.Maker.Status);
		if (retries > 0) StringAssert.Contains(batch.Maker.LastEvaluationResult, "limit");
		Assert.AreEqual(retries + 1, batch.Order.Buyer.Object.TaskBoard.ActiveTasks
			.Count(t => t.Status == EmploymentTaskStatus.Failed));
	}

	[TestMethod]
	[DataRow("salvage")]
	[DataRow("custody")]
	[DataRow("missing")]
	[DataRow("worker")]
	[DataRow("success")]
	[DataRow("changed")]
	public void ShopCraftRetry_OtherFailuresRemainForReview(string receipt)
	{
		var batch = new LostBatch();
		batch.Spoil(receipt);
		Assert.IsEmpty(batch.Check(batch.Maker));
		Assert.AreEqual(ManagerGoalStatus.Failed, batch.Maker.Status);
	}

	[TestMethod]
	public void ShopCraftRetry_StopsWhenASeparatePaymentNeedsReconciliation()
	{
		var batch = new LostBatch();
		batch.Spoil();
		var other = (EmploymentActiveTask)batch.Order.Buyer.Object.TaskBoard.CreateActiveTask("Verify payment",
			new EmploymentActionPlan([new DeliverItemsActionStep(batch.Order.Store)]), batch.Order.Manager.Object);
		other.Quarantine("Uncertain payment");
		Assert.IsEmpty(batch.Check(batch.Supplier));
		StringAssert.Contains(batch.Supplier.LastEvaluationResult, "on hold");
		Assert.IsEmpty(batch.Check(batch.Maker));
		StringAssert.Contains(batch.Maker.LastEvaluationResult, "recovery");
	}

	[TestMethod]
	public void ShopCraftRetry_RechecksTheCounterAndInputsAndOnlyDeliveryRenewsAllowance()
	{
		var batch = new LostBatch(1);
		batch.Spoil();
		batch.Order.WorkshopItems.Clear();
		Assert.IsEmpty(batch.Check(batch.Maker));
		batch.Order.AddWorkshopGoods(1);
		batch.Order.Shelf = 2;
		Assert.IsEmpty(batch.Check(batch.Maker));
		batch.Order.Shelf = 0;
		var success = batch.Start();
		StringAssert.Contains(batch.Maker.LastEvaluationResult, "retry 1 of 1");
		success.MarkStep(0, EmploymentActionStepStatus.Completed);
		success.MarkStep(1, EmploymentActionStepStatus.Completed);
		batch.Spoil();
		batch.Start();
	}

	[TestMethod]
	public void ShopCraftRetry_RequiresAnExplicitSafePlanAndPersistsInTheRiskDocument()
	{
		var batch = new LostBatch();
		var policy = batch.Maker.Policy.RiskLimits;
		Assert.AreEqual(2, JsonSerializer.Deserialize<ManagerGoalRiskLimits>(JsonSerializer.Serialize(policy))!.MaximumSpoilageRetries);
		Assert.AreEqual(0, JsonSerializer.Deserialize<ManagerGoalRiskLimits>("{}")!.MaximumSpoilageRetries);
		var shop = batch.Order.Buyer.Object;
		foreach (var bad in new[]
		{
			batch.Definition with { GoalType = ManagerGoalType.MaintainCraftMaterialSupply },
			batch.Definition with { Configuration = batch.Supplier.Configuration },
			batch.Definition with { Policy = new ManagerGoalPolicy(riskLimits: policy with { MaximumSpoilageRetries = 3 }) },
			batch.Definition with { Policy = new ManagerGoalPolicy(riskLimits: policy with { MaximumActiveTasks = 2 }) }
		})
		{
			Assert.ThrowsExactly<InvalidOperationException>(() => shop.ManagerGoalBoard.CreateGoal(bad, batch.Order.Manager.Object));
		}
	}
}
