#nullable enable

using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.Health;

namespace MudSharp.Economy.Hospitals;

/// <summary>
/// The same dressing must be eligible at booking, during delivery and when the
/// delayed bedside action actually selects it, including at a shared counter.
/// </summary>
internal static class HospitalTreatmentSupplies
{
	internal static bool CanUse(IHospital hospital, IGameItem item)
	{
		// Reservations identify an item, not an independent pool within it.
		// No existing service authorises unattended medication.
		var pools = BedsideSupplies.Components(item).Take(2).ToList();
		if (pools.Count > 1 || pools.Any(x => x.RequiresExplicitSelection)) return false;
		HashSet<IGameItem>? containers = null;
		for (var current = item; current is not null; current = current.ContainedIn)
		{
			if (current.Deleted || current.Destroyed || current.IsInProtectedCustody || current.AffectedBy<ItemOnDisplayInShop>() ||
			    current.HasOwner && !current.IsOwnedBy(hospital))
			{
				return false;
			}

			if (current.ContainedIn is null) break;
			containers ??= new HashSet<IGameItem>(ReferenceEqualityComparer.Instance);
			if (!containers.Add(current)) return false;
		}

		return true;
	}

	// Surgical devices, blood and IV equipment have their own selection rules.
	internal static bool CanStage(IHospital hospital, IGameItem item) =>
		item.GetItemType<ITreatment>() is null || CanUse(hospital, item);

	internal static IInventoryPlanTemplate ForBedsideCare(IInventoryPlanTemplate template, IHospital? hospital)
	{
		if (hospital is null) return template;

		// Only the native wound-care actions are copied. Never change the cached
		// gameworld plan used by another hospital or by a player treating a friend.
		var phases = template.Phases.Select(phase => new InventoryPlanPhaseTemplate(phase.PhaseNumber,
			phase.Actions.Cast<InventoryPlanAction>()
				.Select(action => action.WithAllocationFilter(item => CanUse(hospital, item)))));
		return new InventoryPlanTemplate(template.Gameworld, phases) { Options = template.Options };
	}
}
