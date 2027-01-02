#nullable enable

using MudSharp.Body;
using MudSharp.Character;
using MudSharp.GameItems;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.Health;
using MudSharp.Health.Wounds;
using MudSharp.Planes;
using MudSharp.RPG.Checks;

namespace MudSharp.Effects.Concrete;

/// <summary>
/// Shared execution boundary for the four timed bedside commands. A successful
/// preview, consent offer or inventory plan alone never authorises an application.
/// </summary>
public abstract class BedsideCareAction : WoundCareAction
{
	private readonly IBody _operatorBody;
	private readonly IBody _patientBody;
	private readonly bool _accepted;
	private readonly Guid _actionId = Guid.NewGuid();
	private int _step;
	private bool _running;
	private bool _removed;
	protected bool UseItems { get; }
	protected IGameItem? Selected { get; }
	protected abstract IInventoryPlanTemplate Template { get; }
	internal ITreatmentJournal Journal { get; init; } = BedsideTreatmentJournal.Instance;

	protected BedsideCareAction(ICharacter owner, ICharacter target, IGameItem? selected, bool useItems, bool accepted)
		: base(owner, target)
	{
		_operatorBody = owner.Body;
		_patientBody = target.Body;
		Selected = selected;
		UseItems = useItems;
		_accepted = accepted;
	}

	internal static bool InReach(ICharacter medic, ICharacter patient) =>
		CharacterState.Able.HasFlag(medic.State) && !patient.State.HasFlag(CharacterState.Dead) &&
		!patient.State.HasFlag(CharacterState.Stasis) && medic.Movement is null && patient.Movement is null &&
		!medic.IsEngagedInMelee && !patient.IsEngagedInMelee &&
		(ReferenceEquals(medic, patient) || medic.ColocatedWith(patient) && medic.RoomLayer == patient.RoomLayer &&
		 medic.CanInteractPlanar(patient, PlanarInteractionKind.Medical));

	protected virtual bool MayContinue() => _accepted ||
		CharacterInstanceIdentityComparer.SamePhysicalInstance(CharacterOwner, TargetCharacter) ||
		TargetCharacter.WillingToPermitMedicalIntervention(CharacterOwner);

	private bool Authorised() =>
		!_removed && ReferenceEquals(CharacterOwner.Body, _operatorBody) && ReferenceEquals(TargetCharacter.Body, _patientBody) &&
		InReach(CharacterOwner, TargetCharacter) && (this is not TendingWounds || CharacterOwner.Combat is null) &&
		CharacterOwner.CanPerformManualAction(out _) &&
		(TreatmentHospital is not null || HospitalRequestId is not null
			? HospitalAuthorised?.Invoke() == true
			: MayContinue());

	protected IEnumerable<IWound> AccessibleWounds() =>
		TargetCharacter.VisibleWounds(CharacterOwner, WoundExaminationType.Examination)
			.Where(wound => BedsideSupplies.CanReachSite(_patientBody, wound, Selected));

	private bool Accessible(IWound wound, ITreatment? supply) =>
		Authorised() && AccessibleWounds().Contains(wound) &&
		(supply is null ? Selected is null : CanUseSupply(supply.Parent) &&
			(Selected is null ? !supply.RequiresExplicitSelection : ReferenceEquals(Selected, supply.Parent)));

	protected void BeginInventoryPlan()
	{
		if (!UseItems || Selected is not null) return;
		OriginalInventoryPlan ??= CreateTreatmentPlan(Template, CharacterOwner, TreatmentHospital);
		if (OriginalInventoryPlan.PlanIsFeasible() == InventoryPlanFeasibility.Feasible)
			OriginalInventoryPlan.ExecuteWholePlan();
	}

	public override void RemovalEffect()
	{
		if (_removed) return;
		_removed = true;
		OriginalInventoryPlan?.FinalisePlan();
		OriginalInventoryPlan = null;
		ReleaseEventHandlers();
	}

	public override void ExpireEffect()
	{
		if (_running || _removed) return;
		_running = true;
		try
		{
			if (!CharacterOwner.CanPerformManualAction(out var reason))
			{
				StopCare(reason);
				return;
			}

			if ((HospitalRequestId is not null || TreatmentHospital is not null) && !CheckContinuation()) return;
			AdvanceCare();
		}
		finally
		{
			_running = false;
		}
	}

	protected abstract void AdvanceCare();

	// A second clinician can finish the work during the timer. An idle
	// hospital action must not acknowledge that clinician's result as its own.
	protected bool PrepareStep(bool hasTarget)
	{
		if (!hasTarget)
		{
			if (HospitalRequestId is null || _step > 0) return true;
			StopCare("There is no longer a suitable wound for this treatment.");
			return false;
		}

		if (!CheckContinuation()) return false;
		BeginInventoryPlan();
		return CheckContinuation();
	}

	protected void StopCare(string reason)
	{
		if (_removed) return;
		CharacterOwner.Send(reason);
		Owner.RemoveEffect(this, true);
	}

	protected bool CheckContinuation()
	{
		if (Authorised()) return true;
		StopCare("You can no longer continue this treatment.");
		return false;
	}

	protected bool SupportsSelection(TreatmentType type) =>
		Selected is null || HeldSupplies.Contains(Selected) && !Selected.Deleted && !Selected.Destroyed &&
		BedsideSupplies.Components(Selected).Any(x => x.IsTreatmentType(type));

	private protected TreatmentChoice? Choose(IWound wound, TreatmentType type, TreatmentType? reservation = null)
	{
		if (!UseItems) return null;
		var raw = wound.CanBeTreated(type);
		if (raw == Difficulty.Impossible) return null;
		var selection = new TreatmentSelection(type, raw, Gameworld.GetStaticBool("UseLegacyBedsideTreatmentDifficulty"), Selected);
		if (Selected is not null) return selection.Best(HeldSupplies);

		bool Available(IGameItem item)
		{
			if (!CanUseSupply(item) || selection.Best([item]) is not { } choice ||
			    CharacterOwner.Body.HeldOrWieldedItems.Contains(item) &&
			    !ItemManipulationGuard.CanManipulate(CharacterOwner, out _, item)) return false;
			return PlannedUses is null || !PlannedUses.TryGetValue(item.Id, out var reserved) ||
			       choice.Supply.UsesRemaining < 0 || choice.Supply.UsesRemaining > reserved.Count ||
			       reserved.Contains(reservation ?? type);
		}

		// Scout again for this wound. The hold action orders higher scores first.
		// Equal scores retain the ordinary held/wielded/inventory order.
		var action = new InventoryPlanActionHold(Gameworld, 0, 0, Available, null)
		{
			PrimaryItemFitnessScorer = selection.Fitness,
			OriginalReference = "treatment"
		};
		var candidate = action.ScoutTarget(CharacterOwner);
		if (candidate is null || HeldSupplies.Contains(candidate))
			return selection.Best(HeldSupplies.Where(Available));

		OriginalInventoryPlan?.FinalisePlan();
		OriginalInventoryPlan = new InventoryPlanTemplate(Gameworld,
			new InventoryPlanActionHold(Gameworld, 0, 0, x => ReferenceEquals(x, candidate) && Available(x), null))
			.CreatePlan(CharacterOwner);
		if (OriginalInventoryPlan.PlanIsFeasible() == InventoryPlanFeasibility.Feasible)
			OriginalInventoryPlan.ExecuteWholePlan();
		return selection.Best(HeldSupplies.Where(Available));
	}

	private protected bool Resolve(IWound wound, TreatmentType type, CheckType checkType, TreatmentChoice? choice,
		TreatmentType? reservation = null)
	{
		var supply = choice?.Supply;
		var raw = wound.CanBeTreated(type);
		if (raw == Difficulty.Impossible || choice is { } picked && picked.RawDifficulty != raw ||
		    !Accessible(wound, supply) ||
		    supply is null && (Selected is not null || HospitalRequestId is not null ||
		                       type is not (TreatmentType.Trauma or TreatmentType.Clean)))
		{
			StopCare("You can no longer reach the wound or use the required supplies.");
			return false;
		}

		var difficulty = choice?.Difficulty ?? raw;
		var check = Gameworld.GetCheck(checkType);
		var before = supply?.UsesRemaining;
		_step++;
		if (wound is SimpleOrganicWound organic)
		{
			var attempt = new BedsideTreatmentStep(_actionId, _step, CharacterOwner, TargetCharacter, organic, type,
				supply, raw, difficulty, HospitalRequestId, () => Accessible(wound, supply), Journal);
			if (!attempt.Resolve(check))
			{
				StopCare(attempt.Interrupted
					? "You can no longer continue this treatment."
					: "Treatment stopped. Check the wound and supplies before continuing. An unresolved application needs staff review.");
				return false;
			}
		}
		else
		{
			// Repairs and fracture care keep their native spending and eligibility rules.
			if (supply is not null && (supply.RequiresExplicitSelection ||
			    !ItemManipulationGuard.CanManipulate(CharacterOwner, out _, supply.Parent)))
			{
				StopCare("You cannot use that supply for this wound.");
				return false;
			}
			var result = check.Check(CharacterOwner, difficulty);
			if (!Accessible(wound, supply) || wound.CanBeTreated(type) != raw ||
			    supply is not null && (!HeldSupplies.Contains(supply.Parent) || !supply.IsTreatmentType(type) ||
			                               !ItemManipulationGuard.CanManipulate(CharacterOwner, out _, supply.Parent)))
			{
				StopCare("You can no longer continue this treatment.");
				return false;
			}
			wound.Treat(CharacterOwner, type, supply, result, false);
		}

		if (supply is not null && (before < 0 || supply.UsesRemaining < before))
			AlternativeSupply(supply.Parent.Id, before!.Value, reservation ?? type);
		ReleaseDepletedSupply(supply);
		return CheckContinuation();
	}
}
