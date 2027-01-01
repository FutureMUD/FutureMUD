using MudSharp.Economy;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Shops;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.Work.Crafts.Inputs;

#nullable enable

namespace MudSharp.Work.Crafts;

/// <summary>Per-run selection. Never retain mutable task state in the shared recipe or its prototypes.</summary>
internal sealed record CraftEmploymentSelection(IEmploymentActiveTask Task, int Step, CraftResourceReservation? Reservation)
{
	internal bool Current(ICharacter actor, Guid? id) =>
		id == Task.Id && Task.AssignedEmployee == actor &&
		Task.Status is EmploymentTaskStatus.InProgress or EmploymentTaskStatus.Blocked &&
		Task is EmploymentActiveTask active && active.NextStepIndex == Step &&
		Task.Employer.HasActiveEmploymentContract(actor) &&
		Task.Employer.HasAuthority(actor, EmploymentAuthority.ManageCraftRules) &&
		EmploymentApprovalPolicy.CanExecute(active, out _);

	// Filter the vessels before pooling liquids. A customer's jug must not obscure an
	// available workshop supply, even if the customer vessel sorts first.
	internal static IEnumerable<IPerceivable> ScoutInputs(ICharacter actor, ICraftInput input,
		CraftEmploymentSelection? selection, IReadOnlyDictionary<string, CraftArgumentValue>? arguments = null) => input switch
	{
		ConditionRepairInput repair when selection is null => ManualRepairTargets(actor, repair),
		CommodityInput { PortionItem: > 0 } portion => portion.ScoutInput(actor, selection)
			.Where(x => PermitsInput(actor, input, x, selection)),
		LiquidUseInput liquid => liquid.ScoutInput(actor, item => PermitsInput(actor, input, item, selection)),
		LiquidTagUseInput liquid => liquid.ScoutInput(actor, item => PermitsInput(actor, input, item, selection)),
		_ => input.ScoutInput(actor, arguments ?? new Dictionary<string, CraftArgumentValue>())
			.Where(x => PermitsInput(actor, input, x, selection))
	};

	private static IEnumerable<IPerceivable> ManualRepairTargets(ICharacter actor, ConditionRepairInput input)
	{
		var candidates = input.ScoutInput(actor).Where(x => PermitsInput(actor, input, x, null)).ToList();
		// A service sign-out designates the actual article, even when a more worn personal
		// tool would score higher. Ambiguous sign-outs across employers need resolving first.
		var issued = candidates.OfType<IGameItem>()
			.Where(x => x.InInventoryOf == actor.Body && EmploymentEquipmentRegister.Registered(x))
			.ToList();
		return issued.Count switch
		{
			0 => candidates,
			1 => issued,
			_ => []
		};
	}

	internal static bool PermitsInput(ICharacter actor, ICraftInput input, IPerceivable candidate,
		CraftEmploymentSelection? selection)
	{
		if (SpellOwnedItemValuePolicy.ContainsTemporaryValue(candidate)) return false;
		if (candidate is IPerceivableGroup group)
		{
			return group.Members.All(x => PermitsInput(actor, input, x, selection));
		}

		if (candidate is not IGameItem item) return true;
		if (item.GetItemType<GraveGameItemComponent>() is not null && input is not GraveInput) return false;
		var task = selection?.Task;
		if (input is ConditionRepairInput)
		{
			if (task is not null)
			{
				if (EmploymentEquipmentRegister.Service(task) is { } service)
				{
					return service.ItemId == item.Id && item.IsOwnedBy(task.Employer) &&
					       EmploymentEquipmentRegister.For(task.Employer) is { } register &&
					       register.Find(item.Id) is { Lost: false } entry && entry.TaskId == task.Id &&
					       register.Requirement(entry.Key) is { } rule && rule.ApprovalVersion == service.Version &&
					       rule.PermitsRoom(actor.Location.Id) && !EmploymentEquipmentRegister.InUse(item) &&
					       (rule.Installed
						       ? EmploymentEquipmentRegister.AtHome(rule, item) && item.Location == actor.Location &&
						         item.RoomLayer == actor.RoomLayer
						       : item.InInventoryOf == actor.Body &&
						         entry.CustodianId == CharacterInstanceIdentityComparer.IdentityId(actor));
				}

				if (item.HasOwner && !item.IsOwnedBy(task.Employer)) return false;
			}

			if (EmploymentEquipmentRegister.Registered(item))
			{
				if (task is not null || item.Owner is not IEmploymentHost host ||
				    EmploymentEquipmentRegister.For(host) is not { } register ||
				    register.Find(item.Id) is not { TaskId: null, Lost: false } entry ||
				    register.Requirement(entry.Key) is not { } rule ||
				    !rule.PermitsRoom(actor.Location.Id) || EmploymentEquipmentRegister.InUse(item) ||
				    !host.HasActiveEmploymentContract(actor) && !actor.IsAdministrator()) return false;

				return rule.Installed
					? EmploymentEquipmentRegister.AtHome(rule, item) && item.Location == actor.Location &&
					  item.RoomLayer == actor.RoomLayer && host.HasAuthority(actor, EmploymentAuthority.ManageCraftRules)
					: entry.ServiceStartCondition.HasValue && entry.CustodianId == CharacterInstanceIdentityComparer.IdentityId(actor) &&
					  item.InInventoryOf == actor.Body;
			}

			return !EmploymentEquipmentRegister.ContainsRegistered(item) && !item.AffectedBy<ItemOnDisplayInShop>();
		}

		if (item.EffectsOfType<EmploymentCraftReservationEffect>().Any(x =>
			    x.ExpiresAt > DateTimeOffset.UtcNow && x.TaskId != task?.Id)) return false;

		if (input is ICraftInputConsumeLiquid && EmploymentEquipmentRegister.Registered(item))
		{
			var reserved = selection?.Reservation?.Inputs.FirstOrDefault(x => x.InputId == input.Id);
			return (reserved is null || reserved.ItemIds.Contains(item.Id)) &&
			       PermitsEquipment(actor, item, task, true);
		}

		return !EmploymentEquipmentRegister.ContainsRegistered(item) &&
		       (task is null || (!item.HasOwner || item.IsOwnedBy(task.Employer)) &&
		        ShopIngredientStock.CanCraftWith(actor, task.Employer as IPermanentShop, item));
	}

	internal static bool PermitsTool(ICharacter actor, ICraftTool tool, int phase, IGameItem item,
		CraftEmploymentSelection? selection)
	{
		if (item.GetItemType<GraveGameItemComponent>() is not null) return false;
		var task = selection?.Task;
		var reserved = selection?.Reservation?.Tools.FirstOrDefault(x => x.Phase == phase && x.ToolId == tool.Id);
		if (reserved is not null && reserved.ItemId != item.Id) return false;
		if (item.EffectsOfType<EmploymentCraftReservationEffect>().Any(x =>
			    x.ExpiresAt > DateTimeOffset.UtcNow && x.TaskId != task?.Id)) return false;

		if (!EmploymentEquipmentRegister.Registered(item))
		{
			if (task is null) return true;
			if (item.HasOwner && !item.IsOwnedBy(task.Employer) || item.AffectedBy<ItemOnDisplayInShop>()) return false;
			return EmploymentEquipmentRegister.For(task.Employer)?.Requirements
				       .Any(rule => EmploymentEquipmentRegister.MatchesIdentity(rule, item)) != true;
		}

		return PermitsEquipment(actor, item, task, false);
	}

	private static bool PermitsEquipment(ICharacter actor, IGameItem item, IEmploymentActiveTask? task, bool liquid)
	{
		var host = task?.Employer ?? item.Owner as IEmploymentHost;
		if (host is null || !item.IsOwnedBy(host) ||
		    EmploymentEquipmentRegister.For(host) is not { } register ||
		    register.Find(item.Id) is not { Lost: false, ServiceHold: null, ServiceStartCondition: null } entry ||
		    register.Requirement(entry.Key) is not { } rule || !rule.PermitsRoom(actor.Location.Id) ||
			liquid && rule.Function != EquipmentFunction.LiquidContainer ||
		    entry.TaskId.HasValue && entry.TaskId != task?.Id ||
		    EmploymentEquipmentRegister.Service(task)?.ItemId == item.Id ||
		    !EmploymentEquipmentRegister.Usable(rule, item) || !host.HasActiveEmploymentContract(actor))
		{
			return false;
		}

		if (entry.CustodianId.HasValue)
		{
			return entry.CustodianId == CharacterInstanceIdentityComparer.IdentityId(actor) &&
			       (item.InInventoryOf == actor.Body || EmploymentEquipmentRegister.InWorkshop(rule, item));
		}

		return (task is not null || rule.Installed || liquid) &&
		       (EmploymentEquipmentRegister.InWorkshop(rule, item) ||
		        entry.TaskId == task?.Id && item.InInventoryOf == actor.Body);
	}
}
