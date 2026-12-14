#nullable enable

using System.Globalization;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Lending;
using MudSharp.Form.Material;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;

namespace MudSharp.Economy.Hospitals;

public static partial class HospitalMedicalServiceRunner
{
	// The board can release a worker assignment before an interrupted
	// request is closed. The request still identifies its treating doctor.
	internal static ICharacter? BloodWorkflowDoctor(IHospitalServiceRequest request, IEmploymentActiveTask? task) =>
		task?.AssignedEmployee ?? (request.AssignedEmployeeId is { } id
			? request.Hospital.Gameworld.TryGetCharacter(id, true)
			: null);

	// Cancellation and the unavailable-patient path may run between the
	// final heartbeat and the next worker turn. Never lose an earned claim.
	internal static bool TrySettleCollectedDonation(IHospitalServiceRequest request, IEmploymentActiveTask? task,
		out string reason)
	{
		reason = string.Empty;
		if (request.Service.ServiceType != HospitalServiceType.BloodDonation ||
		    task is not EmploymentActiveTask { NextStepIndex: >= 0 } active)
		{
			return true;
		}

		var context = new EmploymentTaskContext(request.Hospital);
		context.HydrateTaskState(active, active.NextStepIndex);
		var progress = HospitalTreatmentProgress.FromPayload(CurrentOperationalPayload(context), request);
		if (!progress.HasConsistentBlood(request) ||
		    progress.BloodWorkflow is not { PayoutIssued: false } workflow ||
		    workflow.Stage is not (BloodWorkflowStageDraining or BloodWorkflowStagePayingDonor or BloodWorkflowStageDecannulating))
		{
			return true;
		}

		if (request.Patient is not { } donor || BloodWorkflowDoctor(request, active) is not { } employee)
		{
			reason = "The hospital must verify the collected donation before closing this request.";
			return false;
		}

		if (workflow.Stage == BloodWorkflowStageDraining)
		{
			var bag = BloodWorkflowContainer(context, employee, request, workflow, "drain");
			if (bag is null || !TryMeasureTransfer(bag, workflow, donor, out var collected, out _) ||
			    collected + BloodWorkflowToleranceLitres < workflow.TargetLitres)
			{
				return true;
			}

			workflow.Stage = BloodWorkflowStagePayingDonor;
			workflow.CompletedLitres = workflow.TargetLitres;
			workflow.UsedContainerIds.Add(bag.Parent.Id);
		}

		var result = TryPayBloodDonor(context, employee, donor, request, progress, workflow, out var issue);
		if (result is BloodDonorPayoutResult.Paid or BloodDonorPayoutResult.NotDue)
		{
			return true;
		}

		if (result == BloodDonorPayoutResult.Failed)
		{
			NeutralizeBloodWorkflowGear(context, employee, donor, request, workflow);
			RemoveHospitalInsertedCannula(employee, donor, workflow);
		}

		reason = $"The donation was collected. This request stays open until the hospital pays the donor. {issue}";
		return false;
	}

	// Capture the earned amount before removing the circuit. Retrying a
	// payment must neither draw again nor use today's stock price.
	private static BloodDonorPayoutResult TryPayBloodDonor(IEmploymentTaskContext context, ICharacter employee,
		ICharacter donor, IHospitalServiceRequest request, HospitalTreatmentProgress progress,
		BloodWorkflowProgress workflow, out string message)
	{
		var hospital = request.Hospital;
		var payout = workflow.DonorPayout ??= HospitalServiceBilling.DonorPayout(hospital, request.Service,
			donor, workflow.CompletedLitres, workflow.StockBeforeLitres);
		if (payout <= 0M)
		{
			message = string.Empty;
			return BloodDonorPayoutResult.NotDue;
		}

		var display = hospital.Currency.Describe(payout, CurrencyDescriptionPatternType.ShortDecimal);
		message = $", and paid {display} to the donor";
		if (workflow.PayoutIssued)
		{
			return BloodDonorPayoutResult.Paid;
		}

		if (context is not EmploymentTaskContext { CurrentTask: EmploymentActiveTask task } concrete ||
		    request.PaymentMethod != HospitalPaymentMethod.DonorPayout || request.EmploymentTaskId != task.Id)
		{
			message = "The hospital needs the original request and task to pay this donation.";
			return BloodDonorPayoutResult.ClaimPending;
		}

		// Cancellation can be the first observer of the last heartbeat.
		// Publish the earned claim before any temporary payment problem
		// can cause cleanup to erase the only receipt for the full draw.
		var step = concrete.CurrentStepIndex;
		var claim = progress.ToPayload(hospital, request, false);
		if (claim != CurrentOperationalPayload(context))
		{
			var undo = task.CaptureStepRollback(step);
			try
			{
				hospital.Gameworld.SaveManager.Flush();
				task.MarkStep(step, EmploymentActionStepStatus.InProgress,
					new EmploymentActionStepOperationalState(OperationalPayload: claim));
			}
			catch (Exception error) when (LoanService.IsDatabaseFailure(error))
			{
				undo();
				message = "The hospital must save the collected donation before paying it.";
				return BloodDonorPayoutResult.ClaimPending;
			}
		}

		var priorPayment = false;
		var audit = $"Paid {display} to {request.PatientName} for {workflow.CompletedLitres.ToString("N3", CultureInfo.InvariantCulture)}L of blood on hospital request #{request.Id}.";
		try
		{
			using var caller = new FMDB();
			var error = string.Empty;
			var paid = LoanService.GuardedTransaction(hospital.Gameworld, () =>
			{
				priorPayment = request is HospitalServiceRequest savedRequest && savedRequest.HasDonorDebit();
				if (!priorPayment)
				{
					if (donor.Location is null || RouteSpatialService.Instance.GetEffectiveLocation(donor).Room is not Room)
					{
						error = "The hospital needs the donor's location to deliver their coins.";
						return null;
					}

					var coins = hospital.Currency.FindCoinsForAmount(payout, out var exact);
					if (!exact || coins.Count == 0)
					{
						error = "The hospital cannot pay the exact donor fee in this currency's coins.";
						return null;
					}

					if (!VirtualCashLedger.Debit(hospital, hospital.Currency, payout, employee, donor,
						    "BloodDonor", $"Blood donation from {request.PatientName}", hospital.BankAccount,
						    hospital.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime,
						    out error, request, $"Hospital request #{request.Id}"))
					{
						return null;
					}

					var payment = LoanService.PrepareCashPayment(donor, hospital.Currency, coins,
						"Your donation payment is on the ground here. If you leave it here, staff will bring it with you when they escort you out.");
					(request as HospitalServiceRequest)?.RestoreUsageOnRollback();
					request.MarkStatus(request.Status, $"{audit}\n{HospitalPatientFlow.DonationPaymentNote(payment.Id)}");
					request.Save();
				}

				LoanService.OnRollback(task.CaptureStepRollback(step));
				LoanService.OnRollback(() => workflow.PayoutIssued = false);
				workflow.PayoutIssued = true;
				var payload = progress.ToPayload(hospital, request, false);
				task.MarkStep(step, EmploymentActionStepStatus.InProgress,
					new EmploymentActionStepOperationalState(OperationalPayload: payload));
				return payload;
			}, saved => saved is not null && request is HospitalServiceRequest receipt &&
			           receipt.IsUsageCommitted(task.Id, step, saved));
			if (paid is null)
			{
				message = error;
				return BloodDonorPayoutResult.Failed;
			}

			(request as HospitalServiceRequest)?.ReleaseStaleUsageRows(task.Id, null);
		}
		catch (Exception error) when (LoanService.IsDatabaseFailure(error))
		{
			message = "The donor payment could not be saved. The hospital will retry.";
			return BloodDonorPayoutResult.Failed;
		}

		if (!priorPayment)
		{
			donor.OutputHandler.Send($"{hospital.Name.ColourName()} pays you {display.ColourValue()} for your blood donation.");
			context.RecordRegister(EmploymentRegisterEntryType.AuditActionRecorded, employee, audit, CurrentCorrelationId(context));
		}

		return BloodDonorPayoutResult.Paid;
	}

	// The patient authorised a particular treatment, not general access to
	// their inventory. Only the port on this patient's installed cannula is
	// covered. Keep manual, planar, reach, mounting and port checks in force.
	internal static bool ConnectTreatmentDrip(ICharacter doctor, ICharacter patient, IHospitalServiceRequest request,
		IDrip drip, ICannula cannula, out string reason, bool forAnaesthesia = false)
	{
		if (drip.CanConnect(doctor, cannula))
		{
			return ConnectIfNeeded(doctor, drip, cannula, out reason);
		}

		if (request.Status != HospitalServiceRequestStatus.InProgress ||
		    request.AssignedEmployeeId != CharacterInstanceIdentityComparer.IdentityId(doctor) ||
		    !ReferenceEquals(request.Patient, patient) ||
		    !(HospitalBloodSupplies.IsBloodService(request.Service) ||
		      HospitalServiceBilling.IsUsageBilledServiceType(request.Service.ServiceType) ||
		      forAnaesthesia && request.Service.AnesthesiaCannulationProcedure is not null) ||
		    cannula.InstalledBody != patient.Body || cannula.Parent.InInventoryOf != patient.Body ||
		    !patient.Body.Implants.Contains(cannula) || cannula.ConnectedItems.Any() ||
		    !drip.CanConnect(null, cannula))
		{
			reason = drip.WhyCannotConnect(doctor, cannula);
			return false;
		}

		var access = doctor.CanReachItem(cannula.Parent, requireInventoryPermission: false);
		if (!access.Truth)
		{
			reason = access.Message;
			return false;
		}

		if (!doctor.MountedCanManipulate(cannula.Parent, out reason) ||
		    !ItemManipulationGuard.CanManipulate(doctor, out reason, drip.Parent))
		{
			return false;
		}

		// A system connection after the checks above avoids an ambient
		// inventory permission that other commands or effects could reuse.
		drip.Connect(null, cannula);
		if (drip.ConnectedItems.Any(x => x.Item2 == cannula))
		{
			return true;
		}

		reason = "The IV drip could not be connected to the patient's cannula.";
		return false;
	}

	private static ICannula? WorkflowCannula(ICharacter patient, BloodWorkflowProgress workflow, string? site = null) =>
		workflow.CannulaId is { } id
			? InstalledCannula(patient, id)
			: HospitalIvEquipment.AvailableCannula(patient, site);

	// The physician runs on a different clock from the bag. Enforce the
	// order on *every* native heartbeat, including the last fractional tick.
	private static bool BeginMeteredTransfer(IHospitalServiceRequest request, ICharacter patient,
		ILiquidContainer container, IDrip drip, ICannula cannula, BloodWorkflowProgress workflow)
	{
		if (container is not IVBagGameItemComponent bag)
		{
			return true;
		}

		var room = patient.Location;
		var layer = patient.RoomLayer;
		var bloodtype = patient.Body.Bloodtype;
		var toLitres = patient.Gameworld.UnitManager.BaseFluidToLitres;
		var draining = workflow.Kind == BloodDonationPhase;
		var remaining = (workflow.TargetLitres - workflow.CompletedLitres) / toLitres;
		var maximum = Math.Min(remaining, draining ? bag.LiquidCapacity - bag.LiquidVolume : bag.LiquidVolume);
		var substitute = workflow.UseSubstitute;
		double AvailableVolume()
		{
			if (request.Status != HospitalServiceRequestStatus.InProgress ||
			    !ReferenceEquals(request.Patient, patient) || patient.Location != room || patient.RoomLayer != layer ||
			    patient.State.HasFlag(CharacterState.Stasis) || patient.State.HasFlag(CharacterState.Dead) ||
			    patient.Body.Bloodtype != bloodtype || patient.Body.BloodLiquid is null ||
			    bag.Parent.Deleted || drip.Parent.Deleted || cannula.Parent.Deleted)
			{
				return 0.0;
			}

			if (draining)
			{
				return MatchesDonor(bag, patient)
					? (patient.Body.CurrentBloodVolumeLitres - patient.Body.TotalBloodVolumeLitres * MinimumBloodFractionForDonation) / toLitres
					: 0.0;
			}

			return Math.Min(HospitalBloodSupplies.ProductAmount(bag, bloodtype, substitute),
				(patient.Body.TotalBloodVolumeLitres - patient.Body.CurrentBloodVolumeLitres) / toLitres);
		}

		var id = Guid.NewGuid();
		if (!double.IsFinite(maximum) || maximum <= 0.0 || !(AvailableVolume() > 0.0) ||
		    !bag.TryMeter(new IVTransferMeter(id,
			    draining ? IVBagGameItemComponent.IVMode.Drain : IVBagGameItemComponent.IVMode.Drip,
			    patient, drip, cannula, bag.LiquidVolume, maximum, AvailableVolume)))
		{
			return false;
		}

		workflow.TransferId = id;
		return true;
	}

	private static bool MatchesDonor(ILiquidContainer bag, ICharacter donor) =>
		bag.LiquidMixture is null || bag.LiquidMixture.Instances.All(x =>
			x is BloodLiquidInstance blood && blood.SourceId == CharacterInstanceIdentityComparer.IdentityId(donor) &&
			blood.BloodType?.Id == donor.Body.Bloodtype?.Id);

	// Patient volume can change independently through natural recovery or
	// other damage. Count the actual transfer once per bag. A metered order
	// also requires its own receipt, even after the native bag goes neutral.
	private static bool TryMeasureTransfer(ILiquidContainer container, BloodWorkflowProgress workflow,
		ICharacter patient, out double litres, out bool active)
	{
		var draining = workflow.Kind == BloodDonationPhase;
		var toLitres = patient.Gameworld.UnitManager.BaseFluidToLitres;
		litres = (draining ? container.LiquidVolume - workflow.StartingContainerVolume
			: workflow.StartingContainerVolume - container.LiquidVolume) * toLitres;
		active = true;
		if (!double.IsFinite(litres) || litres < -BloodWorkflowToleranceLitres)
		{
			return false;
		}

		if (container is IVBagGameItemComponent bag)
		{
			active = false;
			if (workflow.TransferId is not { } id || bag.TransferReceipt is not { } receipt ||
			    receipt.Id != id || Math.Abs(litres - receipt.Volume * toLitres) > BloodWorkflowToleranceLitres ||
			    draining && !MatchesDonor(container, patient))
			{
				return false;
			}

			active = bag.IsMetering(id);
			litres = receipt.Volume * toLitres;
		}
		else if (workflow.TransferId is not null)
		{
			return false;
		}

		litres = Math.Max(0.0, litres);
		return true;
	}
}
