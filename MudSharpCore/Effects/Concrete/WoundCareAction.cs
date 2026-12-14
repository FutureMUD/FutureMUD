#nullable enable

using MudSharp.Economy;
using MudSharp.Economy.Hospitals;
using MudSharp.GameItems;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.Health;

namespace MudSharp.Effects.Concrete;

/// <summary>
/// A delayed bedside action. Removal also happens on movement, loss of tools
/// or cancellation. Only the action itself knows when it has finished its work.
/// </summary>
public abstract class WoundCareAction : CharacterActionWithTarget
{
	protected WoundCareAction(ICharacter owner, ICharacter target) : base(owner, target)
	{
		// The runner grants permission only while invoking the command. Keep the
		// supply boundary for subsequent ticks, never the permission itself.
		TreatmentHospital = HospitalFor(owner, target);
	}

	protected IHospital? TreatmentHospital { get; }

	internal static IHospital? HospitalFor(ICharacter medic, ICharacter patient) =>
		patient.EffectsOfType<HospitalTreatmentPermissionEffect>()
			.FirstOrDefault(x => x.Medic == medic)?.Hospital;

	internal static IInventoryPlan CreateTreatmentPlan(IInventoryPlanTemplate template, ICharacter medic, IHospital? hospital) =>
		HospitalTreatmentSupplies.ForBedsideCare(template, hospital).CreatePlan(medic);

	protected bool CanUseSupply(IGameItem item) =>
		TreatmentHospital is null || HospitalTreatmentSupplies.CanUse(TreatmentHospital, item);

	protected IEnumerable<IGameItem> HeldSupplies => CharacterOwner.Body.HeldOrWieldedItems.Where(CanUseSupply);

	public IInventoryPlan? OriginalInventoryPlan { get; set; }

	// A plan remembers its first item. A later application must scout again
	// when a single-use supply was exhausted or deleted by the native treatment.
	protected void ReleaseDepletedSupply(ITreatment? item)
	{
		if (item is not { UsesRemaining: 0 })
		{
			return;
		}

		OriginalInventoryPlan?.FinalisePlan();
		OriginalInventoryPlan = null;
	}

	internal Dictionary<long, List<TreatmentType>>? PlannedUses { get; set; }

	// Prefer the ordinary command's choice unless it would spend the last use
	// of a kit set aside for a different application.
	internal long? AlternativeSupply(long heldId, int remaining, TreatmentType type)
	{
		if (PlannedUses is null || remaining < 0)
		{
			return null;
		}

		if (remaining > 0)
		{
			if (!PlannedUses.TryGetValue(heldId, out var uses))
			{
				return null;
			}

			if (uses.Remove(type) || remaining > uses.Count)
			{
				return null;
			}
		}

		foreach (var (id, alternatives) in PlannedUses)
		{
			if (alternatives.Remove(type))
			{
				return id;
			}
		}

		return null;
	}

	protected ITreatment? SelectPlannedSupply(TreatmentType type, ITreatment? held)
	{
		if (PlannedUses is null ||
		    AlternativeSupply(held?.Parent.Id ?? 0, held?.UsesRemaining ?? 0, type) is not { } id)
		{
			return held;
		}

		OriginalInventoryPlan?.FinalisePlan();
		OriginalInventoryPlan = new InventoryPlanTemplate(Gameworld,
			new InventoryPlanActionHold(Gameworld, 0, 0, item => item.Id == id && CanUseSupply(item), null)).CreatePlan(CharacterOwner);
		if (OriginalInventoryPlan.PlanIsFeasible() != InventoryPlanFeasibility.Feasible)
		{
			return null;
		}

		OriginalInventoryPlan.ExecuteWholePlan();
		var item = HeldSupplies.FirstOrDefault(x => x.Id == id)?.GetItemType<ITreatment>();
		return item is not null && (item.IsTreatmentType(type) ||
		                           type == TreatmentType.Clean && item.IsTreatmentType(TreatmentType.Antiseptic))
			? item
			: null;
	}

	internal long? HospitalRequestId { get; set; }
	internal Action? OnTreatmentFinished { get; set; }

	protected void FinishTreatment()
	{
		var finished = OnTreatmentFinished;
		OnTreatmentFinished = null;
		Owner.RemoveEffect(this, true);
		finished?.Invoke();
	}
}
