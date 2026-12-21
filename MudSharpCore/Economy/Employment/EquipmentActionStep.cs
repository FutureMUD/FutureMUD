using MudSharp.Construction;

#nullable enable

namespace MudSharp.Economy.Employment;

internal enum EquipmentOperation
{
	Service,
	Recover,
	Return,
	Receive
}

internal sealed record EquipmentInstruction(string Key, Guid Version, EquipmentOperation Operation,
	long ItemId, long RoomId);

internal sealed class EquipmentActionStep(EquipmentInstruction instruction) : EmploymentActionStepBase(
	EmploymentActionStepType.Equipment,
	instruction.Operation == EquipmentOperation.Receive
		? EmploymentAuthority.ManageDeliveryRoutes | EmploymentAuthority.ManageStockRules
		: EmploymentAuthority.ManageCraftRules,
	instruction.Operation == EquipmentOperation.Receive
		? [EmploymentAICapability.CanDeliverItems]
		: [EmploymentAICapability.CanCraft], false, false), IEmploymentActionStepLocationHint
{
	internal EquipmentInstruction Instruction { get; } = instruction;

	public IReadOnlyCollection<IRoom> ExecutionLocationHints(IEmploymentTaskContext context, ICharacter actor) =>
		actor.Gameworld.Rooms.Get(Instruction.RoomId) is { } room ? [room] : [];

	public override bool CanExecute(IEmploymentTaskContext context, ICharacter actor, out string reason)
	{
		if (!base.CanExecute(context, actor, out reason)) return false;
		if (EmploymentEquipmentRegister.For(context.Employer)?.Requirement(Instruction.Key) is not { } rule ||
		    rule.ApprovalVersion != Instruction.Version || !rule.PermitsRoom(Instruction.RoomId) ||
		    !Enum.IsDefined(Instruction.Operation))
		{
			reason = EquipmentCondition.Invalid;
			return false;
		}

		if (Instruction.Operation == EquipmentOperation.Service && context is EmploymentTaskContext { CurrentTask: { } task } &&
		    (task.ActionPlan.Steps is not [EquipmentActionStep, CraftTriggerActionStep craft, EquipmentActionStep] ||
		     !long.TryParse(craft.CraftDescription, out var craftId) || !(rule.ServiceCrafts ?? []).Contains(craftId) ||
		     actor.Gameworld.Crafts.Get(craftId) is not { } recipe || !recipe.AppearInCraftsList(actor) && !actor.IsAdministrator()))
		{
			reason = "This employee does not know the approved service craft.";
			return false;
		}

		return true;
	}

	public override EmploymentActionStepResult Execute(IEmploymentTaskContext context, ICharacter actor)
	{
		if (!CanExecute(context, actor, out var reason)) return EmploymentActionStepResult.Blocked(reason);
		if (context is not EmploymentTaskContext { CurrentTask: { } task } concrete ||
		    task.AssignedEmployee != actor || actor.Location.Id != Instruction.RoomId ||
		    EmploymentEquipmentRegister.For(context.Employer) is not { } register ||
		    register.Requirement(Instruction.Key) is not { } rule)
		{
			return EmploymentActionStepResult.Blocked("The assigned worker must be at the approved equipment location.");
		}

		if (Instruction.Operation == EquipmentOperation.Receive)
		{
			if (task.StepStates is not [_, _, EmploymentActionStepStatus.Completed, _] ||
			    !EmploymentTaskContext.TryParseTaskItemCustody(task.StepOperationalStates[2].SelectedResources,
				    out var operation, out var worker, out var ids, out var bundles, out var managed) ||
			    operation != "collect" || worker != CharacterInstanceIdentityComparer.PhysicalInstanceKey(actor) ||
			    bundles.Length != 0 || managed.Length != 0 || ids is not [var itemId] ||
			    register.Find(itemId) is not { Lost: false } purchased || purchased.Key != rule.Key ||
			    register.Resolve(purchased) is not { } item ||
			    purchased.TaskId != task.Id && !EmploymentEquipmentRegister.AtHome(rule, item))
			{
				return EmploymentActionStepResult.Blocked("Reconcile the original paid equipment receipt and its custodian.");
			}

			if (!register.TryReturn(itemId, actor, out reason, task.Id))
			{
				return EmploymentActionStepResult.Blocked(reason);
			}

			return new EmploymentActionStepResult(true, reason, true, new EmploymentActionStepOperationalState(
				SelectedResources: concrete.FormatTaskItemCustodyForActor("return", actor, [item])));
		}

		if (register.Find(Instruction.ItemId) is not { } entry || entry.Key != rule.Key ||
		    register.Resolve(entry) is not { } original)
		{
			return EmploymentActionStepResult.Blocked("The exact equipment item is unavailable. Check the register.");
		}

		if (Instruction.Operation == EquipmentOperation.Return)
		{
			if (!EmploymentEquipmentRegister.AtHome(rule, original) && original.InInventoryOf is null &&
			    !register.TryIssue(entry.ItemId, actor, out reason, true, task.Id))
			{
				return EmploymentActionStepResult.Blocked(reason);
			}

			return register.TryReturn(entry.ItemId, actor, out reason, task.Id)
				? EmploymentActionStepResult.CompletedResult(reason)
				: EmploymentActionStepResult.Blocked(reason);
		}

		if (Instruction.Operation == EquipmentOperation.Service &&
		    EmploymentEquipmentRegister.Health(rule, original) is not (EquipmentAvailability.Withdrawn or EquipmentAvailability.ServiceDue))
		{
			return EmploymentActionStepResult.Blocked("Service is no longer due or the equipment needs a different repair.");
		}

		return register.TryIssue(entry.ItemId, actor, out reason, true, task.Id, Instruction.Operation == EquipmentOperation.Recover)
			? EmploymentActionStepResult.CompletedResult(reason)
			: EmploymentActionStepResult.Blocked(reason);
	}
}
