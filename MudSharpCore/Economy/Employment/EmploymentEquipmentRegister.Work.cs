using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;

#nullable enable

namespace MudSharp.Economy.Employment;

internal sealed partial class EmploymentEquipmentRegister
{
	internal static bool DestinationReady(IEmploymentHost host, EquipmentRequirement rule)
	{
		var world = EmploymentPersistenceStore.ResolveGameworld(host);
		if (world?.Rooms.Get(rule.RoomId) is not { } room ||
		    host.EmploymentHostLocations() is { Count: > 0 } locations && !locations.Any(x => x.Id == rule.RoomId))
		{
			return false;
		}

		return rule.BinId is not { } id || world.Items.Get(id) is { } bin && bin.Location == room &&
		       bin.IsOwnedBy(host) && bin.GetItemType<IContainer>() is not null &&
		       bin.GetItemType<IOpenable>()?.IsOpen != false;
	}

	internal static bool CanSource(EquipmentRequirement rule, IGameItem item) =>
		item.Id > 0 && !Registered(item) && item.GetItemType<IStackable>() is null &&
		item.GetItemType<ICommodity>() is null && !InUse(item) && !SpellOwnedItemValuePolicy.ContainsTemporaryValue(item) &&
		Health(rule, item) == EquipmentAvailability.Ready &&
		(rule.BinId is not { } binId || item.Gameworld.Items.Get(binId)?.GetItemType<IContainer>()?.CanPut(item) == true);

	internal void RecordPurchase(EquipmentInstruction instruction, IEmploymentActiveTask task, ICharacter worker,
		IReadOnlyList<IGameItem> items)
	{
		var custodian = CharacterInstanceIdentityComparer.IdentityId(worker);
		if (items is not [var item] || !item.IsOwnedBy(_host) || Holder(item) != custodian ||
		    Requirement(instruction.Key) is not { } rule || rule.ApprovalVersion != instruction.Version ||
		    !CanSource(rule, item))
		{
			throw new InvalidOperationException("The equipment receipt is inconsistent. Reconcile the paid order before retrying.");
		}

		var entry = new RegisteredEquipment(rule.Key, item.Id, custodian, task.Id);
		Save(Observe(entry, item, CurrentTime(_host)));
		Audit(worker, $"Acquired equipment #{item.Id} for {rule.Key}. Delivery outstanding.", task.Id);
	}

	internal static EquipmentInstruction? Service(IEmploymentActiveTask? task) =>
		task?.ActionPlan.Steps.FirstOrDefault() is EquipmentActionStep { Instruction.Operation: EquipmentOperation.Service } service
			? service.Instruction
			: null;

	// A failure after a successful service sign-out puts this specific item on
	// hold in FinishTask. It must not disable monitoring of the entire requirement.
	internal static bool HasServiceInspectionGate(IEmploymentActiveTask task) =>
		Service(task) is not null &&
		task.StepStates is [EmploymentActionStepStatus.Completed, EmploymentActionStepStatus.Failed, ..];

	internal bool TryClaimTools(IEmploymentActiveTask task, IEnumerable<long> ids, out string reason)
	{
		var entries = ids.Distinct().Select(Find).OfType<RegisteredEquipment>().ToArray();
		if (entries.Any(x => x.Lost || x.ServiceHold is not null ||
		                     x.TaskId.HasValue && x.TaskId != task.Id ||
		                     x.CustodianId.HasValue && x.CustodianId != task.AssignedEmployee?.Id))
		{
			reason = "A registered tool is already claimed, missing or awaiting review.";
			return false;
		}

		foreach (var entry in entries.Where(x => x.TaskId is null))
		{
			Save(entry with { TaskId = task.Id });
		}

		reason = string.Empty;
		return true;
	}

	internal bool ReturnCraftTools(IEmploymentActiveTask task, ICharacter worker, bool abort, out string reason)
	{
		var now = CurrentTime(_host);
		var service = Service(task)?.ItemId;
		foreach (var entry in Items.Where(x => x.TaskId == task.Id && x.ItemId != service).ToArray())
		{
			var item = Resolve(entry);
			var rule = _rules[entry.Key];
			var workerId = CharacterInstanceIdentityComparer.IdentityId(worker);
			// Preserve a personal sign-out. Only return tools drawn specifically for this job.
			if (!abort && !entry.CustodianId.HasValue && item is not null && worker.Location.Id == rule.RoomId)
			{
				// A native craft can put its tools down before releasing its products.
				// An item on the workshop floor is still out of place if it lives in a bin.
				var needsPickup = rule.BinId.HasValue && !rule.Installed && item.ContainedIn is null &&
				                  item.InInventoryOf is null && item.Location == worker.Location;
				if (needsPickup)
				{
					if (!CanHandle(_host, worker) || !item.IsOwnedBy(_host) ||
					    item.RoomLayer != worker.RoomLayer || !worker.CanSee(item) ||
					    rule.Function != EquipmentFunction.LiquidContainer && InUse(item) || !worker.Body.CanGet(item, 0))
					{
						reason = $"Cannot retrieve equipment #{item.Id} for its return bin. Check ownership, access and free hands.";
						return false;
					}

					worker.Body.Get(item);
				}

				if (needsPickup || Holder(item) == workerId)
				{
					if (!TryReturn(entry.ItemId, worker, out reason, task.Id)) return false;
					continue;
				}
			}

			var holder = item is null ? null : Holder(item);
			Save(Observe(entry with { TaskId = null, CustodianId = entry.CustodianId ??
				(holder == workerId ? holder : null) }, item, now));
		}

		reason = string.Empty;
		return true;
	}

	// A task may have reached a terminal state before its separate equipment save ran.
	// Only release known terminal claims. Unrecognised task IDs need explicit investigation.
	internal void ReconcileClaims(IEnumerable<IEmploymentActiveTask> tasks)
	{
		var claimed = Items.Where(x => x.TaskId.HasValue).Select(x => x.TaskId!.Value).ToHashSet();
		if (claimed.Count == 0) return;
		foreach (var task in tasks.Where(x => claimed.Contains(x.Id) &&
		             x.Status is EmploymentTaskStatus.Cancelled or EmploymentTaskStatus.Failed or EmploymentTaskStatus.Completed))
		{
			FinishTask(task);
		}
	}

	internal void FinishTask(IEmploymentActiveTask task)
	{
		foreach (var entry in Items.Where(x => x.TaskId == task.Id).ToList())
		{
			var item = Resolve(entry);
			var service = Service(task)?.ItemId == entry.ItemId;
			var hold = service && task.Status != EmploymentTaskStatus.Completed
				? entry.ServiceHold ?? (task.Status == EmploymentTaskStatus.Failed
					? "Service failed. Recover and inspect this item before another attempt."
					: "Service was interrupted. Recover and inspect this item.")
				: entry.ServiceHold;
			var custodian = item is not null && AtHome(_rules[entry.Key], item) ? null : entry.CustodianId ??
				(item is not null && Holder(item) == task.AssignedEmployee?.Id ? Holder(item) : null);
			Save(Observe(entry with { TaskId = null, ServiceHold = hold, CustodianId = custodian, ServiceStartCondition = null,
				IssuedAt = custodian.HasValue ? entry.IssuedAt : null },
				item, CurrentTime(_host)));
		}
	}

	internal bool VerifyService(IEmploymentActiveTask task, ICharacter worker, out string reason)
	{
		reason = string.Empty;
		if (Service(task) is not { } instruction) return true;
		if (Find(instruction.ItemId) is not { } entry || entry.TaskId != task.Id ||
		    Resolve(entry) is not { } item || !item.IsOwnedBy(_host) || entry.Key != instruction.Key ||
		    Requirement(entry.Key) is not { } rule || rule.ApprovalVersion != instruction.Version)
		{
			reason = "Reconcile the original repair target and its ownership before completing service.";
			return false;
		}

		if (entry.LastServiceTask == task.Id)
		{
			return true;
		}

		var now = CurrentTime(_host);
		var success = item.Condition > entry.ServiceStartCondition;
		Save(Observe(entry with
		{
			LastService = success ? now : entry.LastService,
			Services = entry.Services + (success ? 1 : 0),
			LastServiceTask = success ? task.Id : entry.LastServiceTask,
			ServiceHold = success ? null : "No improvement recorded. Inspect the item before retrying."
		}, item, now));
		reason = success ? $"Serviced equipment #{item.Id} from {entry.ServiceStartCondition:P0} to {item.Condition:P0}."
			: $"Equipment #{item.Id} did not improve. Manager review is required.";
		Audit(worker, reason, task.Id);
		return success;
	}
}
