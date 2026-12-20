using System.Globalization;
using MudSharp.Economy.Currency;
using MudSharp.GameItems;
using MudSharp.Work.Crafts.Inputs;

#nullable enable

namespace MudSharp.Economy.Employment;

/// <summary>Approval applies to one revision of one rule, including its source and spending limit.</summary>
internal sealed record EquipmentCondition(string Key, Guid Version, bool Purchases) : IEmploymentTaskCondition
{
	internal const string Invalid = "The equipment requirement is missing or has changed. Review the goal.";
	public EmploymentTaskConditionType ConditionType => EmploymentTaskConditionType.Equipment;
	public EmploymentAuthoritySet RequiredAuthority => new(EmploymentAuthority.ManageStockRules |
		EmploymentAuthority.ManageCraftRules | (Purchases ? EmploymentAuthority.ApprovePurchases |
			EmploymentAuthority.ManageDeliveryRoutes : EmploymentAuthority.None));

	internal string StorageKey => $"{Key}:{Version:N}:{(Purchases ? 1 : 0)}";
	internal static EquipmentCondition FromRecord(string? value) =>
		value?.Split(':') is [var key, var revision, "0" or "1"] && Guid.TryParseExact(revision, "N", out var version)
			? new EquipmentCondition(key, version, value.EndsWith('1'))
			: new EquipmentCondition(string.Empty, Guid.Empty, false);

	internal EquipmentRequirement? Approved(IEmploymentHost host) =>
		EmploymentEquipmentRegister.For(host)?.Requirement(Key) is { } rule && Version != Guid.Empty &&
		rule.ApprovalVersion == Version && rule.Purchase == Purchases ? rule : null;

	internal static EquipmentRequirement? ForGoal(IManagerGoal? goal) =>
		goal?.GoalType == ManagerGoalType.MaintainEquipment &&
		goal.Configuration.Conditions?.OfType<EquipmentCondition>().ToArray() is [var condition]
			? condition.Approved(goal.Employer)
			: null;

	internal static bool Outstanding(IEmploymentHost host, string key, Guid? except = null) =>
		host.TaskBoard.ActiveTasks.Any(x => x.Id != except &&
			x.Status is EmploymentTaskStatus.Pending or EmploymentTaskStatus.Assigned or
				EmploymentTaskStatus.InProgress or EmploymentTaskStatus.Blocked &&
			x.ActionPlan.Steps.OfType<EquipmentActionStep>().Any(s => s.Instruction.Key == key));

	public bool IsSatisfied(IEmploymentTaskContext context, DateTimeOffset now, out string reason)
	{
		if (Approved(context.Employer) is not { } rule ||
		    EmploymentEquipmentRegister.For(context.Employer) is not { } register)
		{
			reason = Invalid;
			return false;
		}

		if (Outstanding(context.Employer, Key))
		{
			reason = "Equipment work is already outstanding. Resolve it before creating another task.";
			return false;
		}

		var entries = register.Items.Where(x => x.Key == Key && !x.Lost).ToList();
		var attention = false;
		var instant = EmploymentEquipmentRegister.CurrentTime(context.Employer);
		foreach (var entry in entries)
		{
			var current = register.Inspect(entry, instant);
			attention |= register.Status(current) is not (EquipmentAvailability.Ready or EquipmentAvailability.Issued
				or EquipmentAvailability.Busy);
		}

		reason = $"{entries.Count} accounted for against a target of {rule.InService} in service and {rule.Spares} spare.";
		return attention || entries.Count < rule.Target;
	}

	internal static bool TryBuildActionPlan(IManagerGoal goal, IEmploymentTaskContext context,
		out EmploymentActionPlan? plan, out string reason)
	{
		plan = null;
		reason = Invalid;
		if (ForGoal(goal) is not { } rule || context is not EmploymentTaskContext concrete ||
		    EmploymentEquipmentRegister.For(context.Employer) is not { } register ||
		    EmploymentPersistenceStore.ResolveGameworld(context.Employer) is not { } world)
		{
			return false;
		}

		if (Outstanding(context.Employer, rule.Key))
		{
			reason = "Finish or reconcile the outstanding equipment task first.";
			return false;
		}

		var entries = register.Items.Where(x => x.Key == rule.Key && !x.Lost)
		                      .OrderBy(x => x.Condition).ThenBy(x => x.ItemId).ToList();
		EquipmentActionStep Step(EquipmentOperation operation, long id, long room) =>
			new(new EquipmentInstruction(rule.Key, rule.ApprovalVersion, operation, id, room));

		foreach (var entry in entries.Where(x => register.Status(x) == EquipmentAvailability.Recover))
		{
			if (register.Resolve(entry) is not { } item) continue;
			plan = EmploymentEquipmentRegister.AtHome(rule, item)
				? new EmploymentActionPlan([Step(EquipmentOperation.Return, entry.ItemId, rule.RoomId)])
				: new EmploymentActionPlan([
					Step(EquipmentOperation.Recover, entry.ItemId, item.Location.Id),
					Step(EquipmentOperation.Return, entry.ItemId, rule.RoomId)]);
			reason = $"Recover equipment #{entry.ItemId}.";
			return true;
		}

		foreach (var entry in entries.Where(x => !x.CustodianId.HasValue &&
		             register.Status(x) is EquipmentAvailability.Withdrawn or EquipmentAvailability.ServiceDue))
		{
			if (register.Resolve(entry) is not { } item) continue;
			var craft = (rule.ServiceCrafts ?? []).Select(id => world.Crafts.Get(id))
			             .FirstOrDefault(x => x?.Inputs.OfType<ConditionRepairInput>().ToArray() is [var repair] &&
			                                  repair.IsInput(item) && repair.RepairAmount > 0);
			if (craft is null) continue;
			var site = item.Location?.Id ?? rule.RoomId;
			plan = new EmploymentActionPlan([
				Step(EquipmentOperation.Service, entry.ItemId, site),
				new CraftTriggerActionStep(craft.Id.ToString(CultureInfo.InvariantCulture)),
				Step(EquipmentOperation.Return, entry.ItemId, rule.RoomId)]);
			reason = $"Service equipment #{entry.ItemId} using {craft.Name}.";
			return true;
		}

		// A spare, an issued tool, a missing tool awaiting confirmation and a repair in progress
		// all occupy a place in the register. Buying on the basis of ready stock alone duplicates them.
		if (entries.Count < rule.Target)
		{
			return TryPurchase(rule, concrete, out plan, out reason);
		}

		var recall = entries.FirstOrDefault(x => x.CustodianId.HasValue &&
			register.Status(x) is not (EquipmentAvailability.Issued or EquipmentAvailability.Busy));
		var issue = recall ?? entries.FirstOrDefault(x =>
			register.Status(x) is not (EquipmentAvailability.Ready or EquipmentAvailability.Issued or EquipmentAvailability.Busy));
		reason = issue is null ? "No equipment work is required." :
			issue.CustodianId.HasValue
				? $"Request return of equipment #{issue.ItemId} from worker #{issue.CustodianId} for inspection."
				: register.Status(issue) switch
				{
					EquipmentAvailability.Damaged => $"Equipment #{issue.ItemId} needs a suitable repair kit for physical damage.",
					EquipmentAvailability.Missing => $"Locate equipment #{issue.ItemId} or confirm its loss after the grace period.",
					EquipmentAvailability.ServiceDue or EquipmentAvailability.Withdrawn =>
						$"Equipment #{issue.ItemId} has no matching approved maintenance craft. Arrange outside service or review the requirement.",
					_ => $"Inspect equipment #{issue.ItemId}. {issue.ServiceHold ?? "Check the requirement and storage location."}"
				};
		return false;
	}

	private static bool TryPurchase(EquipmentRequirement rule, EmploymentTaskContext context,
		out EmploymentActionPlan? plan, out string reason)
	{
		plan = null;
		reason = "No approved replacement source. Check purchasing, supplier, merchandise, price cap and storage.";
		if (!rule.Purchase || rule.SupplierId is not { } supplierId ||
		    EmploymentPersistenceStore.ResolveGameworld(context.Employer)?.Shops.Get(supplierId) is not { IsTrading: true } supplier ||
		    supplier.Merchandises.FirstOrDefault(x => x.Id == rule.SupplierLineId) is not { WillSell: true, Item: { } proto } line ||
		    !EmploymentEquipmentRegister.DestinationReady(context.Employer, rule))
		{
			return false;
		}

		PurchaseActionStep Order(MoneyAmount amount) => new(1, EmploymentItemSelector.ForPrototype(proto.Id),
			supplierId.ToString(CultureInfo.InvariantCulture), supplier.Currency, amount);
		if (!EmploymentFinanceService.TryPreviewPurchaseTarget(context,
			    Order(new MoneyAmount(supplier.Currency, rule.MaximumPrice)), out var quote, out reason, line, rule))
		{
			return false;
		}

		if (quote.Price <= 0 || !quote.Locations.Any())
		{
			reason = "The equipment supplier needs a positive price and a trading location.";
			return false;
		}

		var cost = new MoneyAmount(supplier.Currency, quote.Price);
		if (!EmploymentFinanceService.CanReserveFunds(context, cost, out reason))
		{
			return false;
		}

		var description = $"Replace {rule.Key} from {supplier.Name}";
		plan = new EmploymentActionPlan([
			new CataloguedActionShellStep("authorise", description, cost),
			new CataloguedActionShellStep("reserve", description, cost),
			Order(cost),
			new EquipmentActionStep(new EquipmentInstruction(rule.Key, rule.ApprovalVersion,
				EquipmentOperation.Receive, 0, rule.RoomId))]);
		reason = description;
		return true;
	}

	internal static bool ValidatePurchase(EmploymentTaskContext context, PurchaseActionStep purchase, IManagerGoal goal,
		out EquipmentRequirement? equipment, out IMerchandise? line)
	{
		equipment = ForGoal(goal);
		line = null;
		if (equipment is not { Purchase: true, SupplierId: { } supplierId } rule ||
		    context.CurrentTask is not { } task || goal.Status is ManagerGoalStatus.Cancelled or ManagerGoalStatus.Suspended ||
		    task.ActionPlan.Steps is not [_, _, PurchaseActionStep order, EquipmentActionStep { Instruction: var receive }] ||
		    order != purchase || receive != new EquipmentInstruction(rule.Key, rule.ApprovalVersion, EquipmentOperation.Receive, 0, rule.RoomId) ||
		    purchase.Quantity != 1 || purchase.ItemSelector is not { Kind: EmploymentItemSelectorKind.PrototypeId } selector ||
		    purchase.SupplierSelector != supplierId.ToString(CultureInfo.InvariantCulture) ||
		    purchase.MaximumAmount is not { Amount: > 0 } cap || cap.Amount > rule.MaximumPrice ||
		    Outstanding(context.Employer, rule.Key, task.Id) ||
		    EmploymentEquipmentRegister.For(context.Employer) is not { } register ||
		    register.Items.Count(x => x.Key == rule.Key && !x.Lost) >= rule.Target ||
		    !EmploymentEquipmentRegister.DestinationReady(context.Employer, rule) ||
		    EmploymentPersistenceStore.ResolveGameworld(context.Employer)?.Shops.Get(supplierId) is not { IsTrading: true } supplier ||
		    supplier.Currency.Id != cap.Currency.Id)
		{
			return false;
		}

		line = supplier.Merchandises.FirstOrDefault(x => x.Id == rule.SupplierLineId && x.WillSell &&
		                                                x.Item?.Id == selector.Id);
		return line is not null;
	}
}
