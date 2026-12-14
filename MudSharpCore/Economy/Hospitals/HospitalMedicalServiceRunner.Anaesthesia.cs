#nullable enable

using System.Globalization;
using System.Text.Json;
using MudSharp.Economy.Employment;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Components;
using MudSharp.Health;
using MudSharp.RPG.Checks;

namespace MudSharp.Economy.Hospitals;

public static partial class HospitalMedicalServiceRunner
{
	// The step owns the physical identities. Neither a reloaded receipt nor
	// a newly connected replacement bag authorises a second induction.
	internal enum AnaesthesiaStage
	{
		Preparing,
		Operating,
		RemovingAccess
	}

	internal sealed record AnaesthesiaOrder(Guid Id, long ServiceId, long PatientId, long DoctorId, long RoomId,
		long ProcedureId, long InsertionId, long RemovalId, long CannulaId, long DripId, long BagId, long DrugId,
		double Target, double StartingVolume, double Concentration, AnaesthesiaStage Stage)
	{
		// Zero is the legacy default. The builder requires a positive value
		// for an explicit setting. Never prime an order we cannot reload.
		internal static bool ValidTarget(double target) => target is >= 0.0 and < 2.5;

		internal string ToPayload() => JsonSerializer.Serialize(this);

		internal static AnaesthesiaOrder? Read(string text)
		{
			try
			{
				var saved = JsonSerializer.Deserialize<AnaesthesiaOrder>(text);
				if (saved is not { ServiceId: > 0, PatientId: > 0, DoctorId: > 0, RoomId: > 0, ProcedureId: > 0,
						InsertionId: > 0, RemovalId: >= 0, CannulaId: > 0, DripId: > 0, BagId: > 0, DrugId: > 0,
						StartingVolume: > 0, Concentration: > 0 } || !ValidTarget(saved.Target) ||
				    saved.Id == Guid.Empty || !Enum.IsDefined(saved.Stage) ||
				    saved.Stage == AnaesthesiaStage.RemovingAccess && saved.RemovalId == 0 ||
				    saved.DripId == saved.BagId || saved.CannulaId == saved.DripId ||
				    saved.CannulaId == saved.BagId || !double.IsFinite(saved.StartingVolume) ||
				    !double.IsFinite(saved.Concentration) || saved.ToPayload() != text)
				{
					return null;
				}

				return saved;
			}
			catch (JsonException)
			{
				return null;
			}
		}

		internal bool Matches(ICharacter doctor, ICharacter patient, IHospitalServiceRequest request)
		{
			var service = request.Service;
			return request.Status == HospitalServiceRequestStatus.InProgress &&
			       request.AssignedEmployeeId == DoctorId && CharacterInstanceIdentityComparer.IdentityId(doctor) == DoctorId &&
			       ReferenceEquals(request.Patient, patient) && request.PatientId == PatientId &&
			       patient.Location?.Id == RoomId && doctor.ColocatedWith(patient) &&
			       CharacterState.Able.HasFlag(doctor.State) && !patient.State.HasFlag(CharacterState.Stasis) &&
			       !patient.State.HasFlag(CharacterState.Dead) && (!patient.NeedsToBreathe || patient.IsBreathing) &&
			       service.Id == ServiceId && service.AnesthesiaCannulationProcedure?.Id == InsertionId &&
			       service.AnesthesiaDrug is { DoseBehaviour: DrugDoseBehaviour.Normal } drug && drug.Id == DrugId &&
			       drug.DrugVectors.HasFlag(DrugVector.Injected) && service.AnesthesiaIntensity == Target &&
			       (service.SurgicalProcedure is null || service.SurgicalProcedure.Id == ProcedureId);
		}

		internal bool MatchesBag(IVBagGameItemComponent bag, IDrug drug, double used)
		{
			var volume = bag.LiquidVolume;
			return !bag.Parent.Deleted && bag.Parent.Id == BagId && double.IsFinite(volume) &&
			       Math.Abs(StartingVolume - used - volume) <= 1e-9 * Math.Max(1.0, StartingVolume) &&
			       (volume == 0 || Math.Abs(HospitalAnaesthesiaSupplies.Concentration(bag, drug) - Concentration)
			           <= 1e-9 * Concentration);
		}
	}

	private static ICannula? InstalledCannula(ICharacter patient, long id) =>
		patient.Body.Implants.Select(x => x as ICannula ?? x.Parent?.GetItemType<ICannula>())
			.FirstOrDefault(x => x?.Parent?.Id == id);

	private static ServiceExecutionResult AwaitAnaesthesia(HospitalTreatmentProgress progress, string message) =>
		new(true, message, progress.Anaesthesia!.BagId.ToString(CultureInfo.InvariantCulture), false, Progress: progress);

	private static ServiceExecutionResult BeginAnaesthesia(IEmploymentTaskContext context, ICharacter doctor,
		ICharacter patient, IHospitalServiceRequest request, ISurgicalProcedure surgery, HospitalTreatmentProgress progress,
		IReadOnlyList<ISurgicalProcedure>? surgeries = null)
	{
		var service = request.Service;
		var items = CandidateHospitalItems(context, doctor, request).ToList();
		if (!HospitalAnaesthesiaSupplies.TrySelect(service, patient, items, out var supplies, out var reason) ||
		    !supplies!.TryPlanAccess(doctor, patient, service, surgery, patient.Location, null, out var access, out reason, surgeries))
		{
			return new ServiceExecutionResult(false, reason, string.Empty);
		}

		var line = supplies.Line;
		var bag = supplies.Bag;
		var drug = service.AnesthesiaDrug!;
		var order = new AnaesthesiaOrder(Guid.NewGuid(), service.Id, request.PatientId,
			CharacterInstanceIdentityComparer.IdentityId(doctor), patient.Location.Id, surgery.Id,
			service.AnesthesiaCannulationProcedure!.Id, access?.Remove.Id ?? 0, line.Access.Parent.Id, line.Drip.Parent.Id,
			bag.Parent.Id, drug.Id, service.AnesthesiaIntensity, bag.LiquidVolume,
			HospitalAnaesthesiaSupplies.Concentration(bag, drug), AnaesthesiaStage.Preparing);
		progress.Anaesthesia = order;
		if (!order.Matches(doctor, patient, request))
		{
			return new ServiceExecutionResult(false, "The patient or doctor is no longer ready for IV preparation.", string.Empty);
		}

		if (access is null)
		{
			return TryStartAnaestheticDrip(context, doctor, patient, request, surgery, order, supplies, out reason)
				? AwaitAnaesthesia(progress, "Started IV anaesthesia through the patient's existing cannula.")
				: new ServiceExecutionResult(false, reason, string.Empty, Progress: progress);
		}

		void AfterInsertion(SurgicalProcedureEffect effect, bool completed, CheckOutcome outcome)
		{
			if (request.Status != HospitalServiceRequestStatus.InProgress)
			{
				return;
			}

			var failure = effect.InterruptionReason ?? $"{access.Insert.ProcedureName} stopped during IV preparation.";
			if (completed && TryStartAnaestheticDrip(context, doctor, patient, request, surgery, order, supplies, out failure))
			{
				return;
			}

			failure = $"{failure} {HospitalSurgicalPlan.SiteStatus(request)}".TrimEnd();
			FailStagedRequest(context, doctor, request.Hospital, request, failure,
				$"IV access for hospital request #{request.Id} ended with {outcome.Outcome.DescribeEnum()}. {failure}");
		}

		if (!EnsureHeld(doctor, line.Access.Parent, out reason) ||
		    !TryBeginTrackedProcedure(context, doctor, patient, request.Hospital, request, access.Insert,
			    [HeldItemSelector(doctor, line.Access.Parent), access.Site.Name], out reason, AfterInsertion))
		{
			StageUnusedCannula(doctor, order.CannulaId);
			return new ServiceExecutionResult(false, reason, string.Empty, Progress: progress);
		}

		var started = $"Began {access.Insert.ProcedureName} on the {access.Site.FullDescription()} for IV anaesthesia.";
		request.MarkStatus(request.Status, started);
		return AwaitAnaesthesia(progress, started);
	}

	private static bool TryStartAnaestheticDrip(IEmploymentTaskContext context, ICharacter doctor, ICharacter patient,
		IHospitalServiceRequest request, ISurgicalProcedure surgery, AnaesthesiaOrder order,
		HospitalAnaesthesiaSupplies supplies, out string reason)
	{
		var bag = supplies.Bag;
		var drip = supplies.Line.Drip;
		var cannula = supplies.Line.Access;
		var service = request.Service;
		var nearby = CandidateHospitalItems(context, doctor, request).ToHashSet(ReferenceEqualityComparer.Instance);
		if (!order.Matches(doctor, patient, request) || patient.IsHelpless || !nearby.Contains(bag.Parent) ||
		    !nearby.Contains(drip.Parent) || InstalledCannula(patient, order.CannulaId) != cannula ||
		    cannula.InstalledBody != patient.Body || bag.TransferReceipt is not null ||
		    !order.MatchesBag(bag, service.AnesthesiaDrug!, 0) ||
		    !HospitalIvEquipment.Free(bag.Parent) || !HospitalIvEquipment.Free(drip.Parent) ||
		    !HospitalIvEquipment.Free(cannula.Parent) || !supplies.Line.Fits(bag))
		{
			reason = "The patient, procedure or prepared IV equipment changed before anaesthesia.";
			return false;
		}

		if (HospitalSurgicalPlan.AppliesTo(service))
		{
			// A blocked or changed site must stop preparation before the first
			// irreversible draw. Check exposure again at the actual operation.
			if (!HospitalSurgicalPlan.TrySelect(doctor, patient, service, request.ProcedureParameters, patient.Location,
				    starting: true, out var plan, out reason) ||
			    !TryPrepareSurgicalTarget(doctor, patient, request, surgery, [plan!.Site], out reason))
			{
				return false;
			}
		}

		IEnumerable<ISurgicalProcedure> remaining = [surgery];
		if (HospitalImplantPlan.For(request) is { } implants)
		{
			// Access insertion can take several phases. Check the entire
			// queue again, including the second end of each connection.
			var catalogue = new HospitalImplantCatalogue(request.Hospital, patient);
			if (!catalogue.TryReplay(implants, true, out reason) ||
			    !TryPrepareImplantSites(doctor, patient, request, implants, catalogue.Procedures, out reason))
			{
				return false;
			}

			remaining = catalogue.Procedures;
			if (order.RemovalId > 0)
			{
				if (doctor.Gameworld.SurgicalProcedures.Get(order.RemovalId) is not { } removal)
				{
					reason = "The planned IV removal is no longer available.";
					return false;
				}

				remaining = remaining.Append(removal);
			}
		}

		var drug = service.AnesthesiaDrug!;
		if (!HospitalSurgicalSupplies.Ready(doctor, patient.Location, remaining, out reason, null, supplies.Stock().ToList()) ||
		    !TryCalculateAnesthesiaDose(doctor, patient, service, drug, out var grams, out reason))
		{
			return false;
		}

		var prime = grams / order.Concentration;
		if (!double.IsFinite(prime) || prime > bag.LiquidVolume)
		{
			reason = "The prepared IV bag no longer contains enough anaesthetic.";
			return false;
		}

		// Native effects are calculated before metabolism on a ten-second
		// tick. Keep both the measured deficit and the actual (active plus
		// latent) mass as ceilings while the patient absorbs the first dose.
		var initial = CirculatingGrams(patient, drug);
		var budget = initial + grams;
		var priming = true;
		double AvailableVolume()
		{
			if (!order.Matches(doctor, patient, request) || drip.Parent.Deleted || cannula.Parent.Deleted ||
			    bag.TransferReceipt is not { } receipt || receipt.Id != order.Id ||
			    !order.MatchesBag(bag, drug, receipt.Volume))
			{
				return double.NaN;
			}

			if (priming)
			{
				return prime;
			}

			// Once surgery has begun, waking is an interruption. Never
			// try to reinduce the patient between two surgical phases.
			if (!patient.IsHelpless && doctor.CombinedEffectsOfType<SurgicalProcedureEffect>()
			        .Any(x => x.HospitalRequestId == request.Id && x.Procedure.RequiresUnconsciousPatient))
			{
				return double.NaN;
			}

			var present = CirculatingGrams(patient, drug);
			if (!double.IsFinite(present) || present < 0 ||
			    !TryCalculateAnesthesiaDose(doctor, patient, service, drug, out var missing, out _))
			{
				return double.NaN;
			}

			// A body that never accepted the injection gets no further dose.
			if (present == 0 || !patient.IsHelpless && bag.LiveDripTime(order.Id) >= TimeSpan.FromMinutes(1))
			{
				return 0;
			}

			return Math.Min(missing, Math.Max(0, budget - present)) / order.Concentration;
		}

		var started = false;
		try
		{
			if (!ConnectIfNeeded(doctor, bag, drip, out reason) ||
			    !ConnectTreatmentDrip(doctor, patient, request, drip, cannula, out reason, forAnaesthesia: true) ||
			    !SetDripRate(doctor, drip, budget / order.Concentration, out reason, forAnaesthesia: true))
			{
				return false;
			}

			if (!bag.Switch(doctor, "drip"))
			{
				reason = bag.WhyCannotSwitch(doctor, "drip");
				return false;
			}

			if (!bag.TryMeter(new IVTransferMeter(order.Id, IVBagGameItemComponent.IVMode.Drip, patient, drip, cannula,
				    bag.LiquidVolume, bag.LiquidVolume, AvailableVolume, controlledDose: true)) ||
			    prime > 0 && !bag.TryPrimeDrip(order.Id, patient, drip, cannula, prime))
			{
				reason = "The IV bag could not begin a measured anaesthetic transfer.";
				return false;
			}

			priming = false;
			started = true;
		}
		finally
		{
			if (!started)
			{
				bag.EndMetering(order.Id);
				DisconnectIfNeeded(doctor, bag, drip);
				DisconnectIfNeeded(doctor, drip, cannula);
			}
		}

		patient.Location.HandleRoomEcho(new EmoteOutput(new Emote(
			"@ connect|connects $1 through $2 to $0's cannula and start|starts the anaesthetic drip.",
			doctor, patient, bag.Parent, drip.Parent)));
		request.MarkStatus(request.Status, $"IV anaesthesia began from bag #{order.BagId}. Waiting for the patient to be ready for surgery.");
		return true;
	}

	private static double CirculatingGrams(ICharacter patient, IDrug drug) =>
		patient.Body.ActiveDrugDosages.Concat(patient.Body.LatentDrugDosages)
			.Where(x => x.Drug.Id == drug.Id)
			.Sum(x => x.Grams);

	private static string? CheckAnaesthesia(ICharacter doctor, ICharacter patient, IHospitalServiceRequest request,
		AnaesthesiaOrder order, out bool ready)
	{
		ready = false;
		if (!order.Matches(doctor, patient, request))
		{
			return "The IV order, patient or doctor is no longer ready for surgery.";
		}

		if (patient.Gameworld.Items.Get(order.BagId)?.GetItemType<ILiquidContainer>() is not IVBagGameItemComponent bag ||
		    bag.LiveDripTime(order.Id) is not { } elapsed || bag.TransferReceipt is not { } receipt ||
		    receipt.Id != order.Id || !order.MatchesBag(bag, request.Service.AnesthesiaDrug!, receipt.Volume) ||
		    InstalledCannula(patient, order.CannulaId) is not { } cannula || cannula.InstalledBody != patient.Body ||
		    !bag.ConnectedItems.Any(x => x.Item2 is IDrip drip && drip.Parent.Id == order.DripId &&
		                                 drip.ConnectedItems.Any(y => y.Item2 == cannula)))
		{
			return "IV anaesthesia was interrupted. The hospital will not repeat the dose or restart surgery.";
		}

		ready = patient.IsHelpless;
		if (ready) return null;
		if (order.Stage == AnaesthesiaStage.Operating) return "The patient is no longer helpless or unconscious.";
		return elapsed >= TimeSpan.FromMinutes(1)
			? "The IV anaesthetic did not make the patient ready for surgery. No further dose was given."
			: null;
	}

	private static void EndAnaesthesia(IEmploymentTaskContext context, ICharacter doctor, IHospitalServiceRequest request,
		AnaesthesiaOrder order, bool interrupted)
	{
		var patient = request.Patient;
		var world = request.Hospital.Gameworld;
		var bag = world.Items.Get(order.BagId)?.GetItemType<ILiquidContainer>() as IVBagGameItemComponent;
		var drip = world.Items.Get(order.DripId)?.GetItemType<IDrip>();
		var cannula = patient is null ? null : InstalledCannula(patient, order.CannulaId);
		// Losing the bag releases only its own connection. Release the
		// recorded patient end too, unless someone attached another source.
		var receipt = bag?.TransferReceipt;
		var ownsTransfer = receipt?.Id == order.Id;
		if (ownsTransfer)
		{
			bag!.EndMetering(order.Id);
			if (drip is not null)
			{
				DisconnectIfNeeded(doctor, bag, drip);
			}
		}

		if (drip is not null && cannula is not null && (ownsTransfer || bag is null || bag.Parent.Deleted) &&
		    drip.ConnectedItems.All(x => x.Item2 == cannula))
		{
			DisconnectIfNeeded(doctor, drip, cannula);
		}

		if (bag is not null && receipt is { } delivered && ownsTransfer)
		{
			var litres = world.UnitManager.BaseFluidToLitres;
			var note = FormattableString.Invariant($"IV anaesthetic bag #{order.BagId} delivered {delivered.Volume * litres:G9} L and retained {bag.LiquidVolume * litres:G9} L.");
			if (request.Service.AnesthesiaDrug is not { } current || !order.MatchesBag(bag, current, delivered.Volume))
			{
				note += " The remaining stock changed outside the order. Check the bag before reuse.";
			}

			request.MarkStatus(request.Status, note);
			context.RecordRegister(EmploymentRegisterEntryType.AuditActionRecorded, doctor,
				$"Hospital request #{request.Id}. {note}", CurrentCorrelationId(context));
			ReturnIvBagsToSupplyRoom(context, doctor, request, [order.BagId]);
		}
		else if (interrupted && (bag is null || bag.Parent.Deleted))
		{
			request.MarkStatus(request.Status, $"IV bag #{order.BagId} is missing. Check the transferred volume and stock.");
		}
		else if (interrupted && order.Stage == AnaesthesiaStage.Preparing && bag is not null && receipt is null &&
		         bag.LiquidVolume == order.StartingVolume && HospitalIvEquipment.Free(bag.Parent) &&
		         ReturnIvBagsToSupplyRoom(context, doctor, request, [order.BagId]) > 0)
		{
			request.MarkStatus(request.Status, $"IV bag #{order.BagId} returned unused after preparation.");
		}

		if (interrupted && order.RemovalId > 0 && patient is not null)
		{
			RemoveHospitalInsertedCannula(doctor, patient, order.CannulaId, order.RemovalId);
		}
	}

	// A native removal callback normally finishes the request. On reload it
	// no longer exists, but the main procedure and its charge already stand.
	internal static EmploymentActionStepResult? RecoverCompletedIvSurgery(IEmploymentTaskContext context,
		ICharacter employee, IHospitalServiceRequest request)
	{
		if (request.Status != HospitalServiceRequestStatus.InProgress ||
		    CurrentOperationalPayload(context) is not { } payload ||
		    !payload.Contains(";anaesthesia=", StringComparison.Ordinal) ||
		    HospitalTreatmentProgress.FromPayload(payload, request).Anaesthesia is not
			    { Stage: AnaesthesiaStage.RemovingAccess } order)
		{
			return null;
		}

		if (HospitalImplantPlan.IsEncoded(request.ProcedureParameters) &&
		    (HospitalImplantPlan.For(request) is not { } implants ||
		     implants.Completed != implants.Steps.Length || implants.Steps[0].Offer.ProcedureId != order.ProcedureId ||
		     request.AssignedEmployeeId != order.DoctorId))
		{
			return null;
		}

		var hospital = request.Hospital;
		var doctor = order.DoctorId == CharacterInstanceIdentityComparer.IdentityId(employee)
			? employee
			: hospital.Gameworld.TryGetCharacter(order.DoctorId, true);
		if (doctor?.CombinedEffectsOfType<SurgicalProcedureEffect>().Any(x => x.HospitalRequestId == request.Id) == true)
		{
			return new EmploymentActionStepResult(true, "The hospital is removing the IV cannula.", false);
		}

		if (request.Patient is { } patient)
		{
			RemoveHospitalInsertedCannula(doctor ?? employee, patient, order.CannulaId, order.RemovalId);
		}

		const string summary = "Surgery finished before IV removal was interrupted. Check the access site. No procedure or payment was repeated.";
		request.MarkStatus(HospitalServiceRequestStatus.Completed, summary);
		context.RecordRegister(EmploymentRegisterEntryType.AuditActionRecorded, employee,
			$"Hospital request #{request.Id}. {summary}", CurrentCorrelationId(context));
		RouteAfterIvSurgery(request, doctor, order);
		return CompletedStep(request, summary);
	}

	// A patient can die, leave the room or log out while access is being
	// removed. Apply the same rules on a live abort and a missing callback.
	internal static void RouteAfterIvSurgery(IHospitalServiceRequest request, ICharacter? doctor, AnaesthesiaOrder order)
	{
		if (!request.Service.RequiresRecovery || request.Patient is not { } patient ||
		    patient.Location?.Id != order.RoomId || patient.State.HasFlag(CharacterState.Dead) ||
		    HospitalPatientFlow.DeferRecoveryIfOffline(request) || patient.State.HasFlag(CharacterState.Stasis))
		{
			return;
		}

		HospitalPatientFlow.TransferAfterTreatment(request.Hospital, request, doctor, "Hospital post-surgical recovery");
	}

	internal static bool TryFinishInterruptedIvRemoval(IHospitalServiceRequest request,
		IEmploymentActiveTask? task, ICharacter actor, out string message)
	{
		message = string.Empty;
		if (task is not EmploymentActiveTask { NextStepIndex: >= 0 } active ||
		    active.ActionPlan.Steps[active.NextStepIndex] is not HospitalServiceActionStep ||
		    active.StepOperationalStates[active.NextStepIndex].OperationalPayload is not { } payload ||
		    !payload.Contains(";anaesthesia=", StringComparison.Ordinal))
		{
			return false;
		}

		var step = active.NextStepIndex;
		var context = new EmploymentTaskContext(request.Hospital);
		context.HydrateTaskState(active, step);
		if (RecoverCompletedIvSurgery(context, active.AssignedEmployee ?? actor, request) is not
		    { Success: true, Completed: true } result)
		{
			return false;
		}

		active.MarkStep(step, EmploymentActionStepStatus.Completed, result.OperationalState);
		message = $"Surgery on hospital request #{request.Id.ToString("N0", actor).ColourValue()} was already complete. " +
		          "Only IV removal was interrupted. The recorded outcome and charges stand.";
		return true;
	}

	private static void FinishAnaesthesia(IEmploymentTaskContext context, ICharacter doctor, ICharacter patient,
		IHospitalServiceRequest request, AnaesthesiaOrder order, string summary, Action<string?> complete)
	{
		EndAnaesthesia(context, doctor, request, order, interrupted: false);
		if (order.RemovalId == 0)
		{
			complete(null);
			return;
		}

		// The main procedure has already taken effect. Preserve that outcome
		// even if the subsequent access removal is stopped or the server exits.
		request.MarkStatus(request.Status, $"{summary} Only removal of the hospital cannula remains.");
		order = order with { Stage = AnaesthesiaStage.RemovingAccess };
		if (context is EmploymentTaskContext { CurrentTask: EmploymentActiveTask task } concrete)
		{
			var step = concrete.CurrentStepIndex;
			var saved = HospitalTreatmentProgress.FromPayload(task.StepOperationalStates[step].OperationalPayload, request);
			if (saved.Anaesthesia?.Id == order.Id)
			{
				// Commit the native surgical consequences before the checkpoint
				// permits recovery of an interrupted access removal as completed care.
				request.Hospital.Gameworld.SaveManager.Flush();
				saved.Anaesthesia = order;
				task.MarkStep(step, EmploymentActionStepStatus.InProgress,
					new EmploymentActionStepOperationalState(OperationalPayload: saved.ToPayload(request.Hospital, request, false)));
			}
		}

		void AfterRemoval(SurgicalProcedureEffect effect, bool completed, CheckOutcome outcome)
		{
			if (request.Status != HospitalServiceRequestStatus.InProgress)
			{
				return;
			}

			if (!completed || InstalledCannula(patient, order.CannulaId) is not null)
			{
				RemoveHospitalInsertedCannula(doctor, patient, order.CannulaId, order.RemovalId);
				complete("The IV removal procedure was interrupted. Check the access site.");
				return;
			}

			StageUnusedCannula(doctor, order.CannulaId);
			complete($"{effect.Procedure.ProcedureName} completed with {outcome.Outcome.DescribeEnum()} outcome.");
		}

		var reason = "No suitable procedure remains available for IV removal.";
		if (InstalledCannula(patient, order.CannulaId) is { } cannula && !cannula.ConnectedItems.Any() &&
		    ResolveBloodAccessProcedures(doctor, patient, request.Hospital, request.Service, SurgicalProcedureType.Decannulation)
			    .FirstOrDefault(x => x.Id == order.RemovalId && x.IsPermissibleBodypart(cannula.TargetBodypart)) is { } removal &&
		    TryDecannulationArguments(doctor, patient, removal, cannula, out var args, out reason) &&
		    TryBeginTrackedProcedure(context, doctor, patient, request.Hospital, request, removal, args,
			    out reason, AfterRemoval, order))
		{
			return;
		}

		RemoveHospitalInsertedCannula(doctor, patient, order.CannulaId, order.RemovalId);
		complete($"{reason} Check the access site.");
	}
}
