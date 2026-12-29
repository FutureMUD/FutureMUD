#nullable enable

using MudSharp.Economy.Shops;
using MudSharp.Framework;
using MudSharp.Work.Crafts;

namespace MudSharp.Economy.Employment;

/// <summary>
/// An attempt always has a new task. Never rewind an existing task, its approval, or its payments.
/// The original material orders keep their individual spending limits and shortage checks.
/// </summary>
internal static class ShopCraftRetry
{
	internal static bool ValidPlan(IEmploymentHost host, ManagerGoalType type, ManagerGoalConfiguration plan,
		ManagerGoalRiskLimits limits)
	{
		if (limits.MaximumSpoilageRetries == 0) return true;
		return limits is { MaximumSpoilageRetries: 1 or 2, MaximumActiveTasks: 1, AllowsUnboundedFinancialSteps: false } &&
		       type == ManagerGoalType.MaintainCraftedMerchandiseStock && host is IShop shop &&
		       plan.ConditionExpression is null && plan.ActionPlan?.Steps is { } steps &&
		       steps is [CraftTriggerActionStep, ShopStockTransferActionStep] or
			       [CraftStationActionStep, CraftTriggerActionStep, ShopStockTransferActionStep] &&
		       steps[^1] is ShopStockTransferActionStep transfer && transfer.SourceShop == shop &&
		       transfer.TargetShop == shop && transfer.TargetMerchandise.WillSell &&
		       plan.Conditions is { } rules && rules.Any(x => Needs(x, transfer.TargetMerchandise)) &&
		       rules.Any(x => x is ItemThresholdCondition { BelowThreshold: false, Threshold: > 0 } or
			       CommodityThresholdCondition { BelowThreshold: false, ThresholdWeight: > 0 } ||
			       x is StockThresholdCondition { BelowThreshold: false, Threshold: > 0 } input &&
			       input.StockKey.StartsWith(ShopIngredientStock.InputPrefix, StringComparison.Ordinal));
	}

	internal const string InvalidPlan = "For spoilage retries use one low retail stock check, an input check, an optional station, one craft and a transfer to the same shop. Allow one active task and keep unbounded payments off.";

	internal static bool Needs(IEmploymentTaskCondition condition, IMerchandise line) =>
		condition is StockThresholdCondition { BelowThreshold: true, Threshold: > 0 } check &&
		check.StockKey.StartsWith("merch:", StringComparison.OrdinalIgnoreCase) &&
		(long.TryParse(check.StockKey[6..], out var id) ? id == line.Id : check.StockKey[6..].EqualTo(line.Name));

	private static bool Uncertain(IEmploymentActiveTask task) =>
		task.Provenance is { UncertainFinancialSteps.Count: > 0 } or { RecoveryIssue: not null } or { RequiresExplicitRetry: true };

	private static bool CleanLoss(IEmploymentActiveTask task, ICraft recipe, IMerchandise line)
	{
		var steps = task.ActionPlan.Steps;
		var trigger = steps.Count - 2;
		return task.Status == EmploymentTaskStatus.Failed && task.AssignedEmployee is { } worker &&
		       !Uncertain(task) && steps.Count is 2 or 3 &&
		       task.StepStates.Count == steps.Count && task.StepOperationalStates.Count == steps.Count &&
		       (trigger == 0 || steps[0] is CraftStationActionStep && task.StepStates[0] == EmploymentActionStepStatus.Completed) &&
		       steps[trigger] is CraftTriggerActionStep && task.StepStates[trigger] == EmploymentActionStepStatus.Failed &&
		       steps[^1] is ShopStockTransferActionStep transfer && transfer.TargetMerchandise.Id == line.Id &&
		       transfer.SourceShop == task.Employer && transfer.TargetShop == task.Employer &&
		       task.StepStates[^1] == EmploymentActionStepStatus.Pending &&
		       task.StepOperationalStates.All(x => string.IsNullOrWhiteSpace(x.SelectedResources) &&
			       string.IsNullOrWhiteSpace(x.LoadedAssets) && string.IsNullOrWhiteSpace(x.TransactionReference)) &&
		       EmploymentEquipmentRegister.For(task.Employer)?.Items.Any(x => x.TaskId == task.Id) != true &&
		       EmploymentCraftService.ConfirmedSpoilage(task.StepOperationalStates[trigger], recipe,
			       CharacterInstanceIdentityComparer.IdentityId(worker));
	}

	// DateTimeOffset.MinValue can represent many game dates. The task board preserves insertion order
	// and reloads by database identity. Only a completed delivery resets a run of lost batches.
	internal static string? Review(IManagerGoal goal, out int losses)
	{
		losses = 0;
		if (!ValidPlan(goal.Employer, goal.GoalType, goal.Configuration, goal.Policy.RiskLimits)) return InvalidPlan;
		var tasks = goal.Employer.TaskBoard.ActiveTasks;
		var steps = goal.Configuration.ActionPlan!.Steps;
		var line = ((ShopStockTransferActionStep)steps[^1]).TargetMerchandise;
		ICraft? recipe = null;
		foreach (var task in tasks.Reverse())
		{
			if (task.SourceGoalId != goal.Id) continue;
			if (task.Status == EmploymentTaskStatus.Completed) break;
			if (task.Status != EmploymentTaskStatus.Failed) continue;
			recipe ??= EmploymentPersistenceStore.ResolveGameworld(goal.Employer)?.Crafts
				.GetByIdOrName(((CraftTriggerActionStep)steps[^2]).CraftDescription);
			if (recipe is null || !CleanLoss(task, recipe, line))
			{
				return "Review the failed craft, salvage and custody before authorising more production.";
			}

			if (++losses > goal.Policy.RiskLimits.MaximumSpoilageRetries)
			{
				return $"Spoilage limit reached after {losses} unsuccessful attempts. Review the batch and input costs.";
			}
		}

		return null;
	}

	private static bool Unfinished(IEmploymentActiveTask task) => task.Status is EmploymentTaskStatus.Pending or
		EmploymentTaskStatus.Assigned or EmploymentTaskStatus.InProgress or EmploymentTaskStatus.Blocked;

	private static string? InputKey(IEmploymentTaskCondition condition) => condition switch
	{
		ItemThresholdCondition { BelowThreshold: false } item => item.ItemKey,
		CommodityThresholdCondition { BelowThreshold: false } commodity => commodity.CommodityKey,
		StockThresholdCondition { BelowThreshold: false } stock
			when stock.StockKey.StartsWith(ShopIngredientStock.InputPrefix, StringComparison.Ordinal) => stock.StockKey,
		_ => null
	};

	private static string? CustodyHold(IManagerGoal maker) =>
		maker.Employer.TaskBoard.ActiveTasks.Any(x => Uncertain(x) ||
			x.Status is EmploymentTaskStatus.Blocked or EmploymentTaskStatus.Failed &&
			x.StepOperationalStates.Any(y => !string.IsNullOrEmpty(y.SelectedResources) || !string.IsNullOrEmpty(y.LoadedAssets)))
			? "A payment, recovery or custody hold requires review before another craft attempt."
			: null;

	// A reserve order can travel while the workshop uses the stock already on hand.
	// The craft's own input conditions and competing-batch checks still apply.
	internal static bool ReplenishesReserve(IManagerGoal supply, IManagerGoal maker) =>
		supply.Configuration.Conditions?.OfType<CommodityThresholdCondition>().Any(low =>
			low.BelowThreshold && maker.Configuration.Conditions?.OfType<CommodityThresholdCondition>().Any(input =>
				!input.BelowThreshold && low.CommodityKey.EqualTo(input.CommodityKey) &&
				low.ThresholdWeight > input.ThresholdWeight) == true) == true;

	// The same blank sheet might qualify for two different recipes. Do not reserve it twice
	// or send a worker back from the supplier while their approved order is in progress.
	internal static string? ProductionHold(IManagerGoal maker, IReadOnlyCollection<IManagerGoal> goals,
		IEmploymentTaskContext context, DateTimeOffset now)
	{
		if (CustodyHold(maker) is { } hold) return hold;
		var line = ((ShopStockTransferActionStep)maker.Configuration.ActionPlan!.Steps[^1]).TargetMerchandise;
		foreach (var task in maker.Employer.TaskBoard.ActiveTasks)
		{
			if (!Unfinished(task) || task.SourceGoalId is not { } id) continue;
			if (id == maker.Id)
			{
				// A lost input can strand an unclaimed job and make it count as incoming stock forever.
				// Only withdraw a pristine queue entry. Claimed work and uncertain custody need review.
				if (task.Status == EmploymentTaskStatus.Pending && task.AssignedEmployee is null &&
				    task.Provenance is { AssignedAt: null, StartedAt: null } &&
				    task.StepStates.All(x => x == EmploymentActionStepStatus.Pending) &&
				    task.StepOperationalStates.All(x => x.IsEmpty) &&
				    maker.Configuration.Conditions!.Any(x => InputKey(x) is not null && !x.IsSatisfied(context, now, out _)) &&
				    maker.Employer.TaskBoard.CancelActiveTask(task, null, "An input is no longer available for this unstarted batch."))
				{
					return "An input ran short before assignment. Check supply before starting another batch.";
				}

				continue;
			}

			var other = goals.FirstOrDefault(goal => goal.Id == id);
			if (other?.Configuration.Conditions is not { } rules) continue;

			if (other.GoalType == ManagerGoalType.MaintainCraftMaterialSupply &&
			    rules.Any(x => Needs(x, line)) && !ReplenishesReserve(other, maker))
			{
				return $"Waiting for material order #{id} to finish before making {line.Name}.";
			}

			if (other.GoalType == ManagerGoalType.MaintainCraftedMerchandiseStock &&
			    rules.Any(rule => InputKey(rule) is { } key &&
				    maker.Configuration.Conditions!.Any(x => key.EqualTo(InputKey(x) ?? string.Empty))))
			{
				return $"Production goal #{id} has first claim on the workshop inputs. Check stock again after that batch.";
			}
		}

		return null;
	}

	// A maker can release a failed batch before the worker collects it, and a worker
	// can already be on the way to a supplier when a hold comes into force.
	internal static string? ExecutionHold(IEmploymentActiveTask task, IEmploymentActionStep step, int index)
	{
		if (step is not (PurchaseActionStep or CraftTriggerActionStep) || task.SourceGoalId is not { } id)
			return null;

		var goals = task.Employer.ManagerGoalBoard.Goals;
		var goal = goals.FirstOrDefault(x => x.Id == id);
		if (step is PurchaseActionStep && goal?.GoalType == ManagerGoalType.MaintainCraftMaterialSupply)
			return SupplyHold(goal, goals);

		// Always let an already started native craft finish its custody hand-off.
		return step is CraftTriggerActionStep && goal?.Policy.RiskLimits.MaximumSpoilageRetries > 0 &&
		       string.IsNullOrWhiteSpace(task.StepOperationalStates[index].CraftJobReference)
			? Review(goal, out _) ?? CustodyHold(goal)
			: null;
	}

	// The buyer can run before the maker in the same manager tick. Consult the receipts directly
	// so it cannot commission a fourth set of ingredients after the third loss.
	internal static string? SupplyHold(IManagerGoal supply, IEnumerable<IManagerGoal> goals)
	{
		if (supply.Configuration.Conditions is not { } rules) return null;
		// Recipes can share a bin. Never send a second buyer while a public lot
		// for that same input is outstanding, including the worker's return journey.
		foreach (var task in supply.Employer.TaskBoard.ActiveTasks)
		{
			if (!Unfinished(task) || task.SourceGoalId is not { } id || id == supply.Id ||
			    goals.FirstOrDefault(x => x.Id == id) is not { GoalType: ManagerGoalType.MaintainCraftMaterialSupply } other ||
			    (supply.Policy.RiskLimits.PublicSupplyFee is null && task.Provenance?.PublicSupply is null)) continue;
			if (rules.Any(x => x is CommodityThresholdCondition { BelowThreshold: true } commodity &&
				    other.Configuration.Conditions?.OfType<CommodityThresholdCondition>()
					    .Any(y => y.BelowThreshold && y.CommodityKey.EqualTo(commodity.CommodityKey)) == true))
				return $"An outstanding order for the same workshop material is already covered by goal #{id}.";
		}

		foreach (var maker in goals)
		{
			if (maker.GoalType != ManagerGoalType.MaintainCraftedMerchandiseStock ||
			    maker.Policy.RiskLimits.MaximumSpoilageRetries == 0 ||
			    maker.Status is ManagerGoalStatus.Cancelled or ManagerGoalStatus.Completed ||
			    maker.Configuration.ActionPlan?.Steps.LastOrDefault() is not ShopStockTransferActionStep transfer ||
			    !rules.Any(x => Needs(x, transfer.TargetMerchandise))) continue;

			if (maker.Status is not (ManagerGoalStatus.Active or ManagerGoalStatus.Satisfied) ||
			    Review(maker, out _) is not null || CustodyHold(maker) is not null)
			{
				return $"Material orders are on hold. Review production goal #{maker.Id}.";
			}

			if (!ReplenishesReserve(supply, maker) &&
			    maker.Employer.TaskBoard.ActiveTasks.Any(task => task.SourceGoalId == maker.Id && Unfinished(task)))
			{
				return $"Material orders are on hold until production goal #{maker.Id} settles its current batch.";
			}

			if (supply.Configuration.ActionPlan?.Steps.Any(step => step is PurchaseActionStep
			    { MaximumAmount: not { Amount: > 0 } }) == true)
			{
				return "Set a spending cap for each workshop purchase before ordering supplies.";
			}
		}

		return null;
	}
}
