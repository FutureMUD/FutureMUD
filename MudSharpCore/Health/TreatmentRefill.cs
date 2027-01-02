#nullable enable

using MudSharp.GameItems;
using MudSharp.GameItems.Components;

namespace MudSharp.Health;

internal static class TreatmentRefill
{
	internal static bool TryTransfer(ICharacter actor, IGameItem receiver, IGameItem source, int requested, out int units)
	{
		units = 0;
		if (ReferenceEquals(receiver, source) || receiver.Id == source.Id || requested < 0 ||
		    !ItemManipulationGuard.CanManipulate(actor, out _, receiver, source) ||
		    !actor.Body.ItemsInHands.Contains(receiver) || !actor.Body.ItemsInHands.Contains(source) ||
		    Pool(receiver) is not { Refillable: true } kit || Pool(source) is not { UsesRemaining: > 0 } donor ||
		    !Compatible(kit, donor, requested, out var amount) ||
		    !BedsideTreatmentJournal.Transfer(kit, donor, amount))
			return false;

		// Publish both balances before the donor can emit events or delete its parent.
		donor.PublishBalance(donor.UsesRemaining - amount, persisted: true);
		kit.PublishBalance(kit.UsesRemaining + amount, persisted: true);
		units = amount;
		donor.FinishUse();
		return true;
	}

	private static TreatmentGameItemComponent? Pool(IGameItem item)
	{
		if (item.Deleted || item.Destroyed || item.GetItemType<IStackable>() is not null ||
		    item.GetItemType<IApply>() is not null || item.SpellCreationOrigin is not null) return null;
		var pools = BedsideSupplies.Components(item).Take(2).ToArray();
		return pools is [TreatmentGameItemComponent supply] ? supply : null;
	}

	internal static bool Compatible(TreatmentGameItemComponent kit, TreatmentGameItemComponent donor, int requested,
		out int units)
	{
		units = 0;
		if (ReferenceEquals(kit, donor) || !kit.Refillable || !kit.IsValidStock || !donor.IsValidStock ||
		    kit.Prototype.Id != donor.Prototype.Id || kit.Prototype.RevisionNumber != donor.Prototype.RevisionNumber ||
		    kit.Medication != donor.Medication || kit.MaximumUses <= 0 || kit.MaximumUses != donor.MaximumUses ||
		    donor.UsesRemaining <= 0 || kit.UsesRemaining < 0 || requested < 0) return false;
		var available = Math.Min(kit.MaximumUses - kit.UsesRemaining, donor.UsesRemaining);
		if (available <= 0 || requested > available) return false;
		units = requested == 0 ? available : requested;
		return true;
	}
}
