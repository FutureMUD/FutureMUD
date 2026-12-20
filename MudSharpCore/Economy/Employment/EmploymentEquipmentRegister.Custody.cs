using MudSharp.Effects.Interfaces;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;

#nullable enable

namespace MudSharp.Economy.Employment;

internal sealed partial class EmploymentEquipmentRegister
{
	internal static bool InUse(IGameItem item) =>
		item.GetItemType<IContainer>()?.Contents.Any() == true ||
		item.GetItemType<ILiquidContainer>() is { LiquidVolume: > 0 };

	internal static bool Usable(EquipmentRequirement rule, IGameItem item) =>
		Health(rule, item) is EquipmentAvailability.Ready or EquipmentAvailability.ServiceDue;

	// InRoom craft phases can set a signed-out tool down while the employee is still
	// working with it. A recovery job must not clear that sign-out midway through the craft.
	private static bool ActiveLoan(RegisteredEquipment entry, IGameItem item) =>
		!entry.TaskId.HasValue && entry.CustodianId is { } id &&
		(item.InInventoryOf?.Actor ?? item.Location?.Characters.FirstOrDefault(x =>
			CharacterInstanceIdentityComparer.IdentityId(x) == id && x.RoomLayer == item.RoomLayer))
			is { } holder && CharacterInstanceIdentityComparer.IdentityId(holder) == id &&
		holder.EffectsOfType<IActiveCraftEffect>().Any();

	private static bool CanHandle(IEmploymentHost host, ICharacter worker) =>
		worker.IsAdministrator() || host.HasActiveEmploymentContract(worker);

	internal bool TryIssue(long itemId, ICharacter worker, out string reason, bool service = false,
		Guid? taskId = null, bool recovery = false)
	{
		var id = CharacterInstanceIdentityComparer.IdentityId(worker);
		if (!CanHandle(_host, worker) || Find(itemId) is not { Lost: false } entry ||
		    entry.TaskId.HasValue && entry.TaskId != taskId ||
		    entry.CustodianId.HasValue && entry.CustodianId != id && !recovery ||
		    Resolve(entry) is not { } item || !item.IsOwnedBy(_host) || ActiveLoan(entry, item))
		{
			reason = "Check your contract, the item's ownership and any outstanding loan or reservation.";
			return false;
		}

		var rule = _rules[entry.Key];
		if (service && !taskId.HasValue && _items.Values.Any(other => other.ItemId != itemId &&
			    other.CustodianId == id && other.ServiceStartCondition.HasValue))
		{
			reason = "Return the item you already signed out for maintenance before starting another repair.";
			return false;
		}

		if (rule.Installed && service && taskId.HasValue && !recovery && AtHome(rule, item) &&
		    Matches(rule, item) && !InUse(item) && item.Location == worker.Location &&
		    item.RoomLayer == worker.RoomLayer && worker.CanSee(item))
		{
			var start = entry.ServiceStartCondition ?? item.Condition;
			Save(Observe(entry with { TaskId = taskId, ServiceStartCondition = start }, item, CurrentTime(_host)));
			reason = $"Reserved installed equipment #{itemId} for service in place.";
			Audit(worker, reason, taskId);
			return true;
		}

		if (rule.Installed || !Matches(rule, item) ||
		    (service && !recovery || rule.Function != EquipmentFunction.LiquidContainer) && InUse(item) ||
		    !service && (entry.ServiceStartCondition.HasValue || entry.ServiceHold is not null || !Usable(rule, item)))
		{
			reason = "Installed, loaded, withdrawn or unsuitable equipment cannot be issued for this work.";
			return false;
		}

		if (Holder(item) != id)
		{
			var bin = item.ContainedIn;
			if (!InWorkshop(rule, item) || (bin ?? item).Location != worker.Location ||
			    (bin ?? item).RoomLayer != worker.RoomLayer || !worker.CanSee(item) ||
			    bin is not null && (!bin.IsOwnedBy(_host) || !worker.Body.CanGet(item, bin, 0)) ||
			    bin is null && !worker.Body.CanGet(item, 0))
			{
				reason = "Go to the item and make sure it is visible, accessible and you can carry it.";
				return false;
			}

			if (bin is not null)
			{
				worker.Body.Get(item, bin);
			}
			else
			{
				worker.Body.Get(item);
			}
		}

		if (Holder(item) != id || !item.IsOwnedBy(_host))
		{
			reason = "The equipment could not be picked up. Check its custody.";
			return false;
		}

		var now = CurrentTime(_host);
		Save(Observe(entry with
		{
			CustodianId = id, TaskId = taskId,
			IssuedAt = entry.CustodianId == id ? entry.IssuedAt ?? now : now,
			ServiceStartCondition = service && !recovery ? entry.ServiceStartCondition ?? item.Condition : null
		}, item, now));
		reason = $"Issued equipment #{itemId} to worker #{id}" + (service ? " for service." : ".");
		Audit(worker, reason, taskId);
		return true;
	}

	internal bool TryReturn(long itemId, ICharacter worker, out string reason, Guid? taskId = null)
	{
		var id = CharacterInstanceIdentityComparer.IdentityId(worker);
		if (Find(itemId) is not { Lost: false } entry || entry.TaskId.HasValue && entry.TaskId != taskId ||
		    entry.CustodianId != id && !CanHandle(_host, worker) ||
		    Resolve(entry) is not { } item || !item.IsOwnedBy(_host) || ActiveLoan(entry, item))
		{
			reason = "The equipment is missing, reserved or no longer belongs to this business.";
			return false;
		}

		var rule = _rules[entry.Key];
		if (worker.Location.Id != rule.RoomId)
		{
			reason = $"Return this equipment to room #{rule.RoomId}.";
			return false;
		}

		if (!AtHome(rule, item))
		{
			if (Holder(item) != id || rule.Function != EquipmentFunction.LiquidContainer && InUse(item))
			{
				reason = "Hold the empty item to return it.";
				return false;
			}

			if (rule.BinId is { } binId)
			{
				if (_world?.Items.Get(binId) is not { } bin || !bin.IsOwnedBy(_host) ||
				    bin.Location != worker.Location || bin.RoomLayer != worker.RoomLayer ||
				    !worker.CanSee(bin) || !worker.Body.CanPut(item, bin, null, 0, false))
				{
					reason = "Check the return bin's ownership, location, access and free space.";
					return false;
				}

				worker.Body.Put(item, bin, null, 0, null, false, false);
			}
			else if (worker.Body.CanDrop(item, 0))
			{
				worker.Body.Drop(item);
			}
			else
			{
				reason = worker.Body.WhyCannotDrop(item, 0);
				return false;
			}
		}

		if (!AtHome(rule, item))
		{
			reason = "The item did not reach its registered storage location.";
			return false;
		}

		var now = CurrentTime(_host);
		var manualService = !taskId.HasValue && entry.ServiceStartCondition < item.Condition;
		Save(Observe(entry with
		{
			CustodianId = null, TaskId = null, IssuedAt = null, ServiceStartCondition = null,
			LastService = manualService ? now : entry.LastService, Services = entry.Services + (manualService ? 1 : 0)
		}, item, now));
		reason = $"Returned equipment #{itemId} to {rule.Key}.";
		Audit(worker, reason, taskId);
		return true;
	}

	internal bool TryReview(long itemId, ICharacter manager, out string reason)
	{
		if (Find(itemId) is not { TaskId: null } entry || Resolve(entry) is not { } item ||
		    ActiveLoan(entry, item) || !item.IsOwnedBy(_host) || !AtHome(_rules[entry.Key], item) || !manager.CanSee(item) ||
		    manager.Location.Id != _rules[entry.Key].RoomId)
		{
			reason = "Inspect the original item in its registered storage location after any work finishes.";
			return false;
		}

		Save(Observe(entry with { Lost = false, ServiceHold = null, CustodianId = null, IssuedAt = null, ServiceStartCondition = null }, item,
			CurrentTime(_host)));
		reason = $"Reconciled equipment #{itemId}. Its actual condition still determines serviceability.";
		Audit(manager, reason);
		return true;
	}
}
