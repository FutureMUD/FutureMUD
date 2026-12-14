#nullable enable

using MudSharp.Construction;
using MudSharp.Form.Material;
using MudSharp.GameItems;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.Health;
using MudSharp.Health.Surgery;

namespace MudSharp.Economy.Hospitals;

internal static class HospitalSurgicalSupplies
{
	// Preview without moving the doctor, spending packs or changing a shared action.
	// The only additional items after escort are those explicitly due for delivery.
	internal static bool Ready(ICharacter doctor, IRoom location, ISurgicalProcedure procedure, out string reason,
		IReadOnlyCollection<IGameItem>? delivery) =>
		Ready(doctor, location, [procedure], out reason, delivery);

	internal static bool Ready(ICharacter doctor, IRoom location, IEnumerable<ISurgicalProcedure> procedures,
		out string reason, IReadOnlyCollection<IGameItem>? delivery, IReadOnlyCollection<IGameItem>? reserved = null,
		IGameItem? fittingDevice = null)
	{
		var nearby = doctor.Location == location
			? location.GameItemsInImmediateVicinity(doctor)
			: location.GameItems.Where(x => x.RoomLayer == doctor.RoomLayer);
		var staged = nearby
			.Concat(delivery ?? [])
			.Distinct<IGameItem>(ReferenceEqualityComparer.Instance)
			.ToList();
		var fittingTools = fittingDevice is null ? null : new HashSet<IGameItem>(ReferenceEqualityComparer.Instance);
		var consumed = new Dictionary<IGameItem, int>(ReferenceEqualityComparer.Instance);
		var massUsed = new Dictionary<IGameItem, double>(ReferenceEqualityComparer.Instance);
		var mixtures = new Dictionary<IGameItem, LiquidMixture>(ReferenceEqualityComparer.Instance);
		foreach (var procedure in procedures)
		foreach (var phase in procedure.Phases)
		{
			if (phase.InventoryPlanTemplate is not { } template)
			{
				continue;
			}

			foreach (var step in template.Phases)
			{
				var preview = new InventoryPlanPhase(step);
				foreach (var templateAction in step.Actions)
				{
					var quantity = templateAction switch
					{
						InventoryPlanActionConsume use => use.Quantity,
						InventoryPlanActionHold hold => hold.Quantity,
						_ => 1
					};

					bool Available(IGameItem candidate)
					{
						if (candidate.Deleted || candidate.Destroyed ||
						    reserved?.Contains(candidate, ReferenceEqualityComparer.Instance) == true ||
						    (candidate.GetItemType<IStackable>()?.Quantity ?? 1) - consumed.GetValueOrDefault(candidate) < quantity ||
						    !candidate.IsInInventory(doctor.Body) && !doctor.CanReachItemOnArrival(candidate))
						{
							return false;
						}

						switch (templateAction)
						{
							case InventoryPlanActionConsumeCommodity commodity:
								return candidate.GetItemType<ICommodity>() is { } stock &&
								       InventoryPlanActionConsumeCommodity.HasSufficientMass(stock.Weight,
									       massUsed.GetValueOrDefault(candidate) + commodity.Weight);
							case InventoryPlanActionConsumeLiquid liquid:
								var mixture = mixtures.GetValueOrDefault(candidate) ??
								              candidate.GetItemType<ILiquidContainer>()?.LiquidMixture;
								return mixture?.CanRemoveLiquid(liquid.LiquidToTake) == true;
							default:
								return true;
						}
					}

					var action = templateAction is InventoryPlanAction native
						? native.ForPreview(location, staged, Available)
						: templateAction;
					var item = action.ScoutTarget(doctor);
					if (item is null)
					{
						reason = $"Missing surgical supply for {procedure.ProcedureName}: {action.Describe(doctor)}.";
						return false;
					}

					// Spend only the preview balance. Reusable tools remain available
					// for the next procedure and the live mixture stays untouched.
					switch (action)
					{
						case InventoryPlanActionConsumeCommodity commodity:
							massUsed[item] = massUsed.GetValueOrDefault(item) + commodity.Weight;
							break;
						case InventoryPlanActionConsumeLiquid liquid:
							if (!mixtures.TryGetValue(item, out var remaining))
							{
								remaining = new LiquidMixture(item.GetItemType<ILiquidContainer>()!.LiquidMixture);
								mixtures.Add(item, remaining);
							}

							remaining.RemoveLiquid(liquid.LiquidToTake);
							break;
						case { DesiredState: DesiredItemState.Consumed }:
							consumed[item] = consumed.GetValueOrDefault(item) + quantity;
							break;
					}

					preview.ScoutedItems.Add((action, item, action.ScoutSecondary(doctor, item)));
				}

				if (fittingDevice is not null && !InstallProstheticProcedure.ToolsFit(doctor, fittingDevice, preview, fittingTools!))
				{
					reason = "The fitter must keep the prosthetic in hand and have room to use separate tools.";
					return false;
				}

				if (template.PlanIsFeasible(doctor, preview) != InventoryPlanFeasibility.Feasible)
				{
					reason = "The doctor cannot use all the required surgical equipment.";
					return false;
				}
			}
		}

		reason = string.Empty;
		return true;
	}
}
