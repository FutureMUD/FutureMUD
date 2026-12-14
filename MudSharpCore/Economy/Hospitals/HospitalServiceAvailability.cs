using MudSharp.Construction;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Form.Material;
using MudSharp.GameItems;
using MudSharp.Health;
using MudSharp.Health.Surgery;
using MudSharp.NPC;
using MudSharp.NPC.AI;

#nullable enable

namespace MudSharp.Economy.Hospitals;

public sealed record HospitalServiceAvailabilityResult(bool Available, string Reason)
{
	internal HospitalSurgicalPlan? Surgery { get; init; }
	internal HospitalImplantPlan? Implants { get; init; }
	internal HospitalProstheticPlan? Fitting { get; init; }
	internal IRoom? TreatmentRoom { get; init; }
	internal (double Litres, decimal? DonorPayout)? BloodEstimate { get; init; }

	internal string DescribeBloodEstimate(IHospital hospital, ICharacter voyeur)
	{
		if (BloodEstimate is not { } estimate)
		{
			return string.Empty;
		}

		var amount = $"{estimate.Litres.ToString("0.000######", voyeur)}L".ColourValue();
		if (estimate.DonorPayout is not { } payout)
		{
			return $"The current transfusion order would give you up to {amount}.";
		}

		var payment = payout > 0M
			? $"The estimated payout is {hospital.Currency.Describe(payout, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}."
			: "There is currently no donor payout.";
		return $"The hospital can collect {amount} from you. {payment} The final amount is set when collection starts.";
	}

	public string DescribeColoured()
	{
		return Available ? "Available".ColourValue() : $"Unavailable: {Reason}".ColourError();
	}
}

public static class HospitalServiceAvailability
{
	public static HospitalServiceAvailabilityResult Evaluate(IHospital hospital, IHospitalService service,
		ICharacter? actor = null, ICharacter? patient = null, string? procedureParameters = null)
	{
		if (!service.IsActive)
		{
			return Unavailable("inactive");
		}

		if (!hospital.IsTrading)
		{
			return Unavailable("closed");
		}

		if (HospitalSurgicalPlan.BindingError(service, service.SurgicalProcedure) is { } error)
		{
			return Unavailable(error);
		}

		if (service.ImplantItemPrototype is null &&
		    (service.ImplantPowerProcedure is not null || service.ImplantInterfaceProcedure is not null))
		{
			return Unavailable("included connections require a supplied implant");
		}

		if (HospitalProstheticPlan.IsEncoded(procedureParameters))
		{
			return Unavailable("choose a prosthetic by its keyword");
		}

		if (HospitalImplantPlan.IsEncoded(procedureParameters))
		{
			return Unavailable("use hospital implants to select devices");
		}

		if (service is HospitalService { ImplantPlan: { } implants })
		{
			return patient is null
				? Unavailable("an implant visit requires a patient")
				: EvaluateImplantVisit(hospital, service, patient, implants);
		}

		if (patient is not null && HospitalImplantCatalogue.UsesPlanner(service))
		{
			var catalogue = new HospitalImplantCatalogue(hospital, patient);
			if (!catalogue.TrySingle(service, procedureParameters, out var single, out var reason))
			{
				return Unavailable(reason);
			}

			return EvaluateImplantVisit(hospital, new HospitalService(hospital, single!), patient, single!);
		}

		if (HospitalSurgicalPlan.IsBooked(procedureParameters))
		{
			return Unavailable("choose a bodypart by name");
		}

		if (HospitalProstheticPlan.AppliesTo(service))
		{
			return EvaluateFitting(hospital, service, patient, procedureParameters);
		}

		if (patient is not null && HospitalSurgicalPlan.AppliesTo(service))
		{
			return EvaluateSiteProcedure(hospital, service, patient, procedureParameters,
				AvailableMedicalEmployees(hospital, patient.Location).ToList());
		}

		var destination = service.ServiceType == HospitalServiceType.DetailedExamination ? patient?.Location : null;
		var employee = AvailableMedicalEmployees(hospital, destination).FirstOrDefault();
		if (employee is null)
		{
			return Unavailable("no medical employee available");
		}

		if (HospitalServiceBilling.IsUsageBilledServiceType(service.ServiceType))
		{
			return EvaluateCombinedCare(hospital, service, patient);
		}

		if (HospitalBloodSupplies.IsBloodService(service))
		{
			return EvaluateBloodService(hospital, service, patient, procedureParameters);
		}

		if (!HospitalAnaesthesiaSupplies.Required(service, patient) &&
		    !TryFindRequiredEquipmentBundle(hospital, service, actor, out var equipmentReason))
		{
			return Unavailable(equipmentReason);
		}

		var surgicalProcedure = service.SurgicalProcedure;
		if (HospitalMedicalServiceRunner.ServiceTypeToSurgicalProcedureType(service.ServiceType) is not null &&
		    !HasSurgicalFamilyProcedure(hospital, service, employee, patient, procedureParameters,
			    out surgicalProcedure, out var surgeryReason))
		{
			return Unavailable(surgeryReason);
		}

		if (surgicalProcedure?.RequiresUnconsciousPatient == true && HospitalAnaesthesiaSupplies.Required(service, patient))
		{
			var reason = "no available treatment location for IV anaesthesia";
			foreach (var location in HospitalSupplyPreparationActionStep.PreflightTreatmentLocationCandidates(
				         hospital, service, patient))
			{
				if (TryPrepareSurgicalSupplies(hospital, service, patient, location, out var delivery, out reason) &&
				    (patient is null || CanPrepareAnaesthesia(employee, patient, service, surgicalProcedure, location, delivery, out reason)))
				{
					return new HospitalServiceAvailabilityResult(true, string.Empty);
				}
			}

			return Unavailable(reason);
		}

		var requiresSupplyPreparation = HospitalSupplyPreparationActionStep.RequiresSupplyPreparation(hospital, service,
			patient, out var treatmentLocations);
		var suppliesAlreadyStaged = HospitalSupplyPreparationActionStep.TreatmentLocationSuppliesAreReady(hospital,
			service, patient, treatmentLocations);
		if ((requiresSupplyPreparation || !suppliesAlreadyStaged) &&
		    !TryGetAvailableSupplyEmployee(hospital, service, patient, treatmentLocations, out _, out var supplyReason))
		{
			return Unavailable(supplyReason);
		}

		return new HospitalServiceAvailabilityResult(true, string.Empty);
	}

	private static HospitalServiceAvailabilityResult EvaluateCombinedCare(IHospital hospital, IHospitalService service,
		ICharacter? patient)
	{
		if (!HospitalServiceBilling.BedsideComponents(hospital, service.ServiceType).Any() &&
		    HospitalServiceBilling.CombinedComponent(hospital, HospitalServiceType.BloodTransfusion) is null)
		{
			return Unavailable("no active services are configured for this combined treatment");
		}

		if (patient is not null &&
		    HospitalMedicalServiceRunner.NeedsCombinedTransfusion(hospital, service.ServiceType, patient) &&
		    !HasBloodDoctor(hospital, HospitalBloodSupplies.Definition(hospital, service), patient, null, out var ivReason))
		{
			return Unavailable(ivReason);
		}

		var reason = "no available treatment location for combined care";
		var needsWorker = false;
		foreach (var room in HospitalSupplyPreparationActionStep.PreflightTreatmentLocationCandidates(hospital,
			         service, patient))
		{
			var staged = room.GameItems.SelectMany(x => (x.DeepItems ?? []).Append(x)).ToList();
			if (HospitalSupplyPreparationActionStep.TrySelectCombinedSupplies(hospital, service, patient,
				    staged, out _, out reason))
			{
				return new HospitalServiceAvailabilityResult(true, string.Empty) { TreatmentRoom = room };
			}

			if (!hospital.SupplyRooms.Any(store => HospitalSupplyPreparationActionStep.TrySelectCombinedSupplies(
				    hospital, service, patient, staged.Concat(store.GameItems.SelectMany(x => (x.DeepItems ?? []).Append(x))),
				    out _, out _)))
			{
				continue;
			}

			if (TryGetAvailableSupplyEmployee(hospital, service, patient, [room], out _, out _))
			{
				return new HospitalServiceAvailabilityResult(true, string.Empty) { TreatmentRoom = room };
			}

			needsWorker = true;
		}

		return Unavailable(needsWorker ? "no hospital supply employee available to prepare required supplies" : reason);
	}

	private static HospitalServiceAvailabilityResult EvaluateImplantVisit(IHospital hospital, IHospitalService service,
		ICharacter patient, HospitalImplantPlan implants)
	{
		var catalogue = new HospitalImplantCatalogue(hospital, patient);
		if (!catalogue.TryReplay(implants, false, out var reason)) return Unavailable(reason);
		var doctors = AvailableMedicalEmployees(hospital, patient.Location).ToList();
		if (doctors.Count == 0) return Unavailable("no medical employee available");

		reason = "no available treatment location for implant surgery";
		foreach (var room in HospitalSupplyPreparationActionStep.PreflightTreatmentLocationCandidates(hospital,
			         service, patient))
		{
			if (!TryPrepareSurgicalSupplies(hospital, service, patient, room, out var delivery, out reason)) continue;
			foreach (var doctor in doctors)
			{
				if (ImplantVisitReady(doctor, patient, service, catalogue.Procedures, room, delivery, false, out reason))
				{
					return new HospitalServiceAvailabilityResult(true, string.Empty) { TreatmentRoom = room, Implants = implants };
				}
			}
		}

		return Unavailable(reason);
	}

	internal static bool ImplantVisitReady(ICharacter doctor, ICharacter patient, IHospitalService service,
		IReadOnlyList<ISurgicalProcedure> procedures, IRoom room, IReadOnlyCollection<IGameItem> delivery,
		bool starting, out string reason)
	{
		foreach (var procedure in procedures)
		{
			if (procedure is not SurgicalProcedure surgery ||
			    !surgery.MeetsClinicalRequirements(doctor, patient, requireSameRoom: starting))
			{
				reason = $"The doctor cannot perform {procedure.ProcedureName} on this patient.";
				return false;
			}
		}

		if (procedures.Any(x => x.Procedure == SurgicalProcedureType.InstallImplant) &&
		    !doctor.Body.FunctioningFreeHands.Any())
		{
			reason = "The doctor needs a free hand to hold the implant.";
			return false;
		}

		if (!patient.IsHelpless)
		{
			if (service.AnesthesiaDrug is not { } drug || !drug.DrugTypes.Contains(DrugType.Anesthesia) ||
			    !drug.DrugVectors.HasFlag(DrugVector.Injected))
			{
				reason = "Choose an installation or service with anaesthesia for this visit.";
				return false;
			}

			if (HospitalAnaesthesiaSupplies.Required(service, patient))
			{
				var stock = room.GameItems.SelectMany(x => x.DeepItems.Append(x)).Concat(delivery);
				return HospitalAnaesthesiaSupplies.TrySelect(service, patient, stock, out var supplies, out reason) &&
				       supplies!.TryPlanAccess(doctor, patient, service, procedures[0], room, delivery, out _, out reason,
					       procedures);
			}

			if (!HospitalMedicalServiceRunner.TryCalculateAnesthesiaDose(doctor, patient, service, drug, out _, out reason))
			{
				return false;
			}
		}

		return HospitalSurgicalSupplies.Ready(doctor, room, procedures, out reason, delivery);
	}

	private static HospitalServiceAvailabilityResult EvaluateFitting(IHospital hospital, IHospitalService service,
		ICharacter? patient, string? parameters)
	{
		var selector = string.IsNullOrWhiteSpace(parameters) ? service.ProcedureParameters : parameters;
		if (patient is not null && string.IsNullOrWhiteSpace(selector))
		{
			return Unavailable("use params <keyword> to choose a prosthetic held by the fitter");
		}

		var doctors = AvailableMedicalEmployees(hospital, patient?.Location).ToList();
		if (doctors.Count == 0) return Unavailable("no medical employee available");
		var procedures = HospitalProstheticPlan.Procedures(service).Where(x => x.Phases.Any()).ToList();
		if (procedures.Count == 0) return Unavailable("no prosthetic fitting procedure with phases is configured");

		// Listing a service checks the staff and equipment without inventing a
		// patient or choosing a device on their behalf. Booking resolves the same
		// held-item keyword as a manual fitting, before escort or payment.
		var reserved = hospital.ActiveServiceRequests.Select(HospitalProstheticPlan.For)
			.Where(x => x is not null).Select(x => x!.ItemId).ToHashSet();
		var choices = new List<(ICharacter Doctor, IGameItem Item)>();
		foreach (var doctor in doctors)
		{
			IEnumerable<IGameItem> items = string.IsNullOrWhiteSpace(selector)
				? doctor.Body.HeldOrWieldedItems
				: doctor.TargetHeldItem(new StringStack(selector).SafeRemainingArgument) is { } item ? [item] : [];
			foreach (var held in items.Where(x => x.GetItemType<IProsthetic>() is { InstalledBody: null } &&
			                                      InstallProstheticProcedure.HeldForFitting(doctor, x)))
			{
				if (!reserved.Contains(held.Id)) choices.Add((doctor, held));
			}
		}

		if (choices.Count == 0) return Unavailable("no available fitter is holding that unreserved prosthetic");
		var reason = "no available treatment location for this fitting";
		HospitalServiceAvailabilityResult? selected = null;
		foreach (var location in HospitalSupplyPreparationActionStep.PreflightTreatmentLocationCandidates(
			         hospital, service, patient))
		{
			if (!TryPrepareSurgicalSupplies(hospital, service, patient, location, out var delivery, out reason)) continue;
			foreach (var (doctor, item) in choices)
			{
				if (selected?.Fitting?.ItemId == item.Id) continue;
				foreach (var procedure in procedures)
				{
					if (patient is null
						    ? procedure.KnowledgeRequired is not null && !doctor.Knowledges.Contains(procedure.KnowledgeRequired)
						    : !procedure.MeetsClinicalRequirements(doctor, patient, requireSameRoom: false))
					{
						reason = "the fitter cannot perform this procedure for this patient";
						continue;
					}

					var plan = patient is null ? null :
						HospitalProstheticPlan.Select(service, patient, doctor, item, procedure, location);
					if (patient is not null && plan is null)
					{
						reason = "the prosthetic needs a matching visible, unobstructed sever with no prosthesis already fitted";
						continue;
					}

					if (!HospitalSurgicalSupplies.Ready(doctor, location, [procedure], out reason, delivery,
						    fittingDevice: item)) continue;
					if (patient is null) return new HospitalServiceAvailabilityResult(true, string.Empty);
					if (selected is not null)
					{
						return Unavailable("more than one fitter has a matching prosthetic. Use a more specific keyword");
					}

					selected = new HospitalServiceAvailabilityResult(true, string.Empty) { Fitting = plan, TreatmentRoom = location };
					break;
				}
			}
		}

		return selected ?? Unavailable(reason);
	}

	internal static HospitalServiceAvailabilityResult EvaluateSiteProcedure(IHospital hospital, IHospitalService service,
		ICharacter patient, string? parameters, IReadOnlyCollection<ICharacter> doctors)
	{
		if (doctors.Count == 0)
		{
			return Unavailable("no medical employee available");
		}

		// Each candidate must work on its own. The booking reserves the successful
		// room, so preparation and handover cannot silently use another theatre.
		var reason = "no available treatment location for this surgery";
		foreach (var location in HospitalSupplyPreparationActionStep.PreflightTreatmentLocationCandidates(
			         hospital, service, patient))
		{
			if (!TryPrepareSurgicalSupplies(hospital, service, patient, location, out var delivery, out reason))
			{
				continue;
			}

			foreach (var doctor in doctors)
			{
				if (!HospitalSurgicalPlan.TrySelect(doctor, patient, service, parameters, location,
					    starting: false, out var plan, out reason, delivery))
				{
					continue;
				}

				if (!CanPrepareAnaesthesia(doctor, patient, service, plan!.Procedure, location, delivery, out reason))
				{
					continue;
				}

				return new HospitalServiceAvailabilityResult(true, string.Empty) { Surgery = plan };
			}
		}

		return Unavailable(reason);
	}

	// A qualified colleague may be carrying the only instrument. Use the same
	// preflight at both handovers, without letting an obsolete target or a lost
	// supply block every worker from recording a terminal failure on site.
	internal static bool CanAssignSurgicalDoctor(IHospital hospital, IHospitalServiceRequest request,
		ICharacter actor, IRoom location, out string reason)
	{
		reason = string.Empty;
		if (HospitalProstheticPlan.For(request) is { } fitting && !fitting.IsFitter(actor) &&
		    !fitting.Started && HospitalProstheticPlan.DispatchFailure(request) is null)
		{
			reason = "The booked fitter must hold and fit the original prosthetic.";
			return false;
		}

		if (request.Status == HospitalServiceRequestStatus.InProgress || request.Patient is not { } patient)
		{
			return true;
		}

		if (HospitalBloodSupplies.IsBloodService(request.Service) ||
		    HospitalServiceBilling.IsUsageBilledServiceType(request.Service.ServiceType) &&
		    HospitalMedicalServiceRunner.NeedsCombinedTransfusion(hospital, request.Service.ServiceType, patient))
		{
			var component = HospitalBloodSupplies.Definition(hospital, request.Service);
			var parameters = HospitalBloodSupplies.IsBloodService(request.Service) ? request.ProcedureParameters : null;
			if (!HasBloodAccessProcedure(hospital, component, actor, patient, parameters, out _) &&
			    HasBloodDoctor(hospital, component, patient, parameters, out _))
			{
				reason = "Another available doctor can perform both IV access procedures for this patient.";
				return false;
			}

			return true;
		}

		var implants = HospitalImplantPlan.For(request);
		if (implants is null && !HospitalSurgicalPlan.IsBooked(request.ProcedureParameters))
		{
			return true;
		}

		if (implants is null && !HospitalSurgicalPlan.DoctorKnowsBookedProcedure(request, actor))
		{
			reason = "The assigned medical employee does not know the booked procedure.";
			return false;
		}

		var alternatives = AvailableMedicalEmployees(hospital, patient.Location)
			.Where(x => !CharacterInstanceIdentityComparer.SamePhysicalInstance(actor, x))
			.ToList();
		if (alternatives.Count == 0)
		{
			return true;
		}

		IReadOnlyCollection<IGameItem> delivery = [];
		if (!request.SupplyPrepared &&
		    !HospitalSupplyPreparationActionStep.TreatmentLocationSuppliesAreReady(hospital, request.Service, patient, [location]))
		{
			TryGetAvailableSupplyEmployee(hospital, request.Service, patient, [location], out delivery, out _);
		}

		var catalogue = implants is null ? null : new HospitalImplantCatalogue(hospital, patient);
		if (catalogue is not null && !catalogue.TryReplay(implants!, true, out _)) return true;
		bool Ready(ICharacter doctor) => catalogue is not null
			? ImplantVisitReady(doctor, patient, request.Service, catalogue.Procedures, location, delivery, false, out _)
			: HospitalSurgicalPlan.TrySelect(doctor, patient, request.Service,
			request.ProcedureParameters, location, starting: false, out var plan, out _, delivery) &&
			CanPrepareAnaesthesia(doctor, patient, request.Service, plan!.Procedure, location, delivery, out _);

		if (Ready(actor) || !alternatives.Any(Ready))
		{
			return true;
		}

		reason = "Another available doctor can perform the booked procedure with the required equipment.";
		return false;
	}

	private static HospitalServiceAvailabilityResult Unavailable(string reason)
	{
		return new HospitalServiceAvailabilityResult(false, reason);
	}

	private static IEnumerable<ICharacter> AvailableMedicalEmployees(IHospital hospital, IRoom? destination)
	{
		var contracts = hospital.EmploymentContracts ?? Array.Empty<IEmploymentContract>();
		var activeTasks = hospital.TaskBoard?.ActiveTasks ?? Array.Empty<IEmploymentActiveTask>();
		foreach (var contract in contracts.Where(x =>
			         x.Status == EmploymentStatus.Active &&
			         x.Authority.Contains(EmploymentAuthority.PerformMedicalServices)))
		{
			var candidate = contract.Employee;
			if (!CharacterState.Able.HasFlag(candidate.State) || candidate.Location is null)
			{
				continue;
			}

			if (!CanPerformAutomatedMedicalService(hospital, candidate, destination))
			{
				continue;
			}

			var employeeId = CharacterInstanceIdentityComparer.IdentityId(candidate);
			if (activeTasks.Any(x =>
				    CharacterInstanceIdentityComparer.IdentityId(x.AssignedEmployee) == employeeId &&
				    x.Status is EmploymentTaskStatus.Assigned or EmploymentTaskStatus.InProgress or
					    EmploymentTaskStatus.Blocked))
			{
				continue;
			}

			yield return candidate;
		}
	}

	private static bool TryGetAvailableSupplyEmployee(IHospital hospital, IHospitalService service,
		ICharacter? patient, IReadOnlyCollection<IRoom> treatmentLocations, out IReadOnlyCollection<IGameItem> delivery,
		out string reason, string? ivSite = null)
	{
		delivery = [];
		var contracts = hospital.EmploymentContracts ?? Array.Empty<IEmploymentContract>();
		var activeTasks = hospital.TaskBoard?.ActiveTasks ?? Array.Empty<IEmploymentActiveTask>();
		var context = new EmploymentTaskContext(hospital, usePhysicalItemMovement: true);
		foreach (var contract in contracts.Where(x =>
			         x.Status == EmploymentStatus.Active &&
			         x.Authority.Contains(EmploymentAuthority.PrepareMedicalSupplies)))
		{
			var candidate = contract.Employee;
			if (!CharacterState.Able.HasFlag(candidate.State) || candidate.Location is null ||
			    !CanPrepareHospitalSupplies(hospital, candidate))
			{
				continue;
			}

			var employeeId = CharacterInstanceIdentityComparer.IdentityId(candidate);
			if (activeTasks.Any(x =>
				    CharacterInstanceIdentityComparer.IdentityId(x.AssignedEmployee) == employeeId &&
				    x.Status is EmploymentTaskStatus.Assigned or EmploymentTaskStatus.InProgress or
					    EmploymentTaskStatus.Blocked))
			{
				continue;
			}

			if (HospitalBloodSupplies.IsBloodService(service) || HospitalAnaesthesiaSupplies.Required(service, patient))
			{
				if (!HospitalSupplyPreparationActionStep.TryFindStagedSupplyBundle(context, candidate, hospital,
					    service, patient, treatmentLocations.Single(), out _, out var selected, out _, ivSite))
				{
					continue;
				}

				delivery = selected.Select(x => x.Item).ToList();
			}
			else if (HospitalSurgicalPlan.AppliesTo(service) || HospitalProstheticPlan.AppliesTo(service) ||
			         service is HospitalService { ImplantPlan: not null })
			{
				// Use the worker's actual selector and source, not every item in stores.
				if (!HospitalSupplyPreparationActionStep.TryFindConfiguredSupplyBundle(context, candidate, hospital,
					    service, patient, out var source, out var items, out _) ||
				    !context.CanPath(candidate, source) || !treatmentLocations.Any(x => context.CanPath(candidate, x)))
				{
					continue;
				}

				delivery = items.Select(x => x.Item).ToList();
			}
			else if (!HospitalSupplyPreparationActionStep.CanPrepareRequiredSupplies(hospital, service, patient,
				candidate, treatmentLocations, context, out _))
			{
				continue;
			}

			reason = string.Empty;
			return true;
		}

		reason = "no hospital supply employee available to prepare required supplies";
		return false;
	}

	internal static bool TryQuoteDonation(IHospital hospital, IHospitalService service, ICharacter donor,
		ILiquidContainer bag, out double amountLitres, out double stockBefore, out decimal payout, out string reason)
	{
		amountLitres = Math.Min(HospitalBloodSupplies.TargetLitres(hospital, service),
			(bag.LiquidCapacity - bag.LiquidVolume) * hospital.Gameworld.UnitManager.BaseFluidToLitres);
		stockBefore = 0.0;
		payout = 0.0M;
		if (donor.Body.Bloodtype is not { } type || !double.IsFinite(amountLitres) ||
		    amountLitres <= HospitalBloodSupplies.EpsilonLitres)
		{
			reason = "no usable donation volume";
			return false;
		}

		var safeMinimum = donor.Body.TotalBloodVolumeLitres * HospitalMedicalServiceRunner.MinimumBloodFractionForDonation;
		if (donor.Body.CurrentBloodVolumeLitres - amountLitres < safeMinimum)
		{
			reason = $"donating {amountLitres.ToString("N3", donor)}L would put the patient below the safe donation threshold";
			return false;
		}

		stockBefore = HospitalMedicalServiceRunner.CurrentBloodStockLitres(hospital, type);
		payout = HospitalServiceBilling.DonorPayout(hospital, service, donor, amountLitres, stockBefore);
		reason = string.Empty;
		if (payout <= 0.0M)
		{
			return true;
		}

		var coins = hospital.Currency.FindCoinsForAmount(payout, out var exact);
		if (!exact || coins.Count == 0)
		{
			reason = "the hospital cannot pay the exact donor fee in this currency's coins";
			return false;
		}

		if (!VirtualCashLedger.CanDebit(hospital, hospital.Currency, payout, hospital.BankAccount, out var error))
		{
			reason = $"the hospital cannot fund the donor payout: {error}";
			return false;
		}

		return true;
	}

	private static bool CanPerformAutomatedMedicalService(IHospital hospital, ICharacter employee, IRoom? destination)
	{
		if (employee is not INPC npc)
		{
			return false;
		}

		return npc.AIs
		          .OfType<EmploymentWorkerAI>()
		          .Any(x =>
		          x.TaskingEnabled &&
		          (x.HostTypeFilter is null || x.HostTypeFilter.Value == hospital.EmploymentHostType) &&
		          x.Capabilities.Contains(EmploymentAICapability.CanPerformMedicalServices) &&
		          (destination is null || x.CommuteDistance(employee, destination) != int.MaxValue));
	}

	private static bool CanPrepareHospitalSupplies(IHospital hospital, ICharacter employee)
	{
		if (employee is not INPC npc)
		{
			return false;
		}

		return npc.AIs
		          .OfType<EmploymentWorkerAI>()
		          .Any(x =>
			          x.TaskingEnabled &&
			          (x.HostTypeFilter is null || x.HostTypeFilter.Value == hospital.EmploymentHostType) &&
			          x.Capabilities.Contains(EmploymentAICapability.CanPrepareHospitalSupplies));
	}

	private static bool TryFindRequiredEquipmentBundle(IHospital hospital, IHospitalService service, ICharacter? actor,
		out string reason)
	{
		reason = string.Empty;
		if (!service.RequiredEquipment.Any())
		{
			return true;
		}

		foreach (var room in HospitalStockRooms(hospital))
		{
			var available = room.GameItems
			                    .SelectMany(x => x.DeepItems.Append(x))
			                    .DistinctBy(x => x.Id)
			                    .ToList();
			var used = new HashSet<long>();
			var failed = false;
			foreach (var requirement in service.RequiredEquipment)
			{
				var matched = available
				              .Where(x => !used.Contains(x.Id) && MatchesSelector(hospital, actor, x, requirement.Selector))
				              .Take(requirement.Quantity)
				              .ToList();
				if (matched.Count < requirement.Quantity)
				{
					failed = true;
					break;
				}

				foreach (var item in matched)
				{
					used.Add(item.Id);
				}
			}

			if (!failed)
			{
				return true;
			}
		}

		reason = "missing required equipment";
		return false;
	}

	private static bool HasSurgicalFamilyProcedure(IHospital hospital, IHospitalService service, ICharacter? employee,
		ICharacter? patient, string? procedureParameters, out ISurgicalProcedure? procedure, out string reason)
	{
		reason = string.Empty;
		procedure = service.SurgicalProcedure;
		if (HospitalMedicalServiceRunner.ServiceTypeToSurgicalProcedureType(service.ServiceType) is not { } procedureType)
		{
			return true;
		}

		if (employee is not null && patient is not null)
		{
			if (HospitalMedicalServiceRunner.TryResolveSurgicalProcedureForService(employee, patient, service,
				    procedureParameters, out procedure))
			{
				return true;
			}

			reason = $"no usable {procedureType.DescribeEnum()} procedure for this patient and doctor";
			return false;
		}

		if (hospital.Gameworld.SurgicalProcedures.Any(x =>
			    x.Procedure == procedureType &&
			    (patient is null || x.TargetBodyType is null || patient.Body.Prototype.CountsAs(x.TargetBodyType))))
		{
			return true;
		}

		reason = $"no {procedureType.DescribeEnum()} procedure";
		return false;
	}

	private static bool MatchesSelector(IHospital hospital, ICharacter? actor, IGameItem item,
		EmploymentItemSelector selector)
	{
		return selector.Kind switch
		{
			EmploymentItemSelectorKind.PrototypeId => item.Prototype.Id == selector.Id,
			EmploymentItemSelectorKind.ItemId => item.Id == selector.Id,
			EmploymentItemSelectorKind.Tag => !string.IsNullOrWhiteSpace(selector.Text) && ItemHasTag(item, selector.Text),
			EmploymentItemSelectorKind.Keyword => !string.IsNullOrWhiteSpace(selector.Text) && MatchesKeyword(item,
				selector.Text, actor),
			_ => false
		};
	}

	private static bool ItemHasTag(IGameItem item, string tagName)
	{
		return item.Tags.Any(x =>
			x.Name.EqualTo(tagName) ||
			x.FullName.EqualTo(tagName) ||
			x.Id.ToString("F0").EqualTo(tagName));
	}

	private static bool MatchesKeyword(IGameItem item, string text, ICharacter? actor)
	{
		var keywords = text.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		if (actor is not null)
		{
			return item.HasKeywords(keywords, actor, true, true);
		}

		return keywords.All(keyword => item.Keywords.Any(x =>
			x.StartsWith(keyword, StringComparison.InvariantCultureIgnoreCase) ||
			x.Contains(keyword, StringComparison.InvariantCultureIgnoreCase)));
	}

	private static bool TryPrepareSurgicalSupplies(IHospital hospital, IHospitalService service, ICharacter? patient,
		IRoom location, out IReadOnlyCollection<IGameItem> delivery, out string reason)
	{
		delivery = [];
		reason = string.Empty;
		if (HospitalSupplyPreparationActionStep.TreatmentLocationSuppliesAreReady(hospital, service, patient, [location]))
		{
			return true;
		}

		if (HospitalAnaesthesiaSupplies.Required(service, patient))
		{
			// Distinguish absent stock from a suitable bundle without a reachable orderly.
			var staged = (location.GameItems ?? []).SelectMany(x => x.DeepItems.Append(x)).ToList();
			var found = false;
			foreach (var store in hospital.SupplyRooms)
			{
				var available = staged.Concat((store.GameItems ?? []).SelectMany(x => x.DeepItems.Append(x)))
					.DistinctBy(x => x.Id).ToList();
				if (HospitalSupplyPreparationActionStep.TrySelectAnaesthesiaSupplies(service, patient, available, out _, out reason))
				{
					found = true;
					break;
				}
			}

			if (!found)
			{
				if (string.IsNullOrEmpty(reason))
				{
					HospitalSupplyPreparationActionStep.TrySelectAnaesthesiaSupplies(service, patient, staged, out _, out reason);
				}

				return false;
			}
		}

		return TryGetAvailableSupplyEmployee(hospital, service, patient, [location], out delivery, out reason);
	}

	private static bool CanPrepareAnaesthesia(ICharacter doctor, ICharacter patient, IHospitalService service,
		ISurgicalProcedure surgery, IRoom theatre, IReadOnlyCollection<IGameItem> delivery, out string reason)
	{
		reason = string.Empty;
		if (!surgery.RequiresUnconsciousPatient || !HospitalAnaesthesiaSupplies.Required(service, patient))
		{
			return true;
		}

		var stock = (theatre.GameItems ?? []).SelectMany(x => x.DeepItems.Append(x)).Concat(delivery);
		return HospitalAnaesthesiaSupplies.TrySelect(service, patient, stock, out var supplies, out reason) &&
		       supplies!.TryPlanAccess(doctor, patient, service, surgery, theatre, delivery, out _, out reason);
	}

	private static HospitalServiceAvailabilityResult EvaluateBloodService(IHospital hospital,
		IHospitalService service, ICharacter? patient, string? parameters)
	{
		var donation = service.ServiceType == HospitalServiceType.BloodDonation;
		if (patient is not null)
		{
			if (patient.Body.Bloodtype is null || patient.Body.BloodLiquid is null ||
			    patient.Body.TotalBloodVolumeLitres <= 0.0)
			{
				return Unavailable(donation ? "the patient cannot donate blood" : "the patient cannot receive blood");
			}

			if (!donation && HospitalBloodSupplies.NeededLitres(hospital, service, patient) <= HospitalBloodSupplies.EpsilonLitres)
			{
				return Unavailable("the patient does not need additional blood volume");
			}
		}

		var reason = "no available treatment location for IV care";
		foreach (var room in HospitalSupplyPreparationActionStep.PreflightTreatmentLocationCandidates(hospital,
			         service, patient))
		{
			var stock = room.GameItems.SelectMany(x => (x.DeepItems ?? []).Append(x)).DistinctBy(x => x.Id).ToList();
			if (!HospitalSupplyPreparationActionStep.TrySelectBloodSupplies(hospital, service, patient, stock, out var selected, parameters))
			{
				if (!hospital.SupplyRooms.Any(store => HospitalSupplyPreparationActionStep.TrySelectBloodSupplies(
					    hospital, service, patient, stock.Concat(store.GameItems.SelectMany(x => (x.DeepItems ?? []).Append(x)))
						    .DistinctBy(x => x.Id).ToList(), out _, parameters)))
				{
					reason = donation
						? "missing an empty IV blood bag, drip, suitable access or required equipment"
						: "insufficient compatible blood or missing IV equipment";
					continue;
				}

				if (!TryGetAvailableSupplyEmployee(hospital, service, patient, [room], out var delivery, out reason, parameters) ||
				    !HospitalSupplyPreparationActionStep.TrySelectBloodSupplies(hospital, service, patient,
					    stock.Concat(delivery).DistinctBy(x => x.Id).ToList(), out selected, parameters))
				{
					continue;
				}
			}

			(double Litres, decimal? DonorPayout)? estimate = null;
			if (donation && patient is not null)
			{
				var bag = selected.First(x => HospitalMedicalServiceRunner.IsIvCapableLiquidContainerItem(x, "drain"))
					.GetItemType<ILiquidContainer>()!;
				if (!TryQuoteDonation(hospital, service, patient, bag, out var litres, out _, out var payout, out reason))
				{
					continue;
				}

				estimate = (litres, payout);
			}
			else if (patient is not null)
			{
				estimate = (HospitalBloodSupplies.NeededLitres(hospital, service, patient), null);
			}

			if (patient is not null && !HasBloodDoctor(hospital, service, patient, parameters, out reason))
			{
				continue;
			}

			return new HospitalServiceAvailabilityResult(true, string.Empty)
			{
				TreatmentRoom = HospitalMedicalServiceRunner.ShouldUseTreatmentTheatre(service) ? room : null,
				BloodEstimate = estimate
			};
		}

		return Unavailable(reason);
	}

	private static bool HasBloodDoctor(IHospital hospital, IHospitalService service, ICharacter patient,
		string? parameters, out string reason)
	{
		reason = "no medical employee available to perform IV care";
		foreach (var doctor in AvailableMedicalEmployees(hospital, null))
		{
			if (HasBloodAccessProcedure(hospital, service, doctor, patient, parameters, out reason))
			{
				return true;
			}
		}

		return false;
	}

	private static bool HasBloodAccessProcedure(IHospital hospital, IHospitalService service, ICharacter employee,
		ICharacter? patient, string? procedureParameters, out string reason)
	{
		reason = string.Empty;
		var parameterText = HospitalBloodSupplies.AccessSite(hospital, service, procedureParameters);
		if (patient is null || HospitalIvEquipment.AvailableCannula(patient, parameterText) is not null)
		{
			return true;
		}

		IReadOnlyList<MudSharp.Body.IBodypart> bodyparts;
		if (!string.IsNullOrWhiteSpace(parameterText))
		{
			var requestedBodypart = HospitalSurgicalPlan.FindSite(patient, parameterText);
			if (requestedBodypart is null)
			{
				reason = $"the patient has no bodypart matching {parameterText}";
				return false;
			}

			bodyparts = [requestedBodypart];
		}
		else
		{
			bodyparts = patient.Body.Bodyparts
			                   .Where(x => HospitalMedicalServiceRunner.IsPeripheralBloodAccessBodypart(patient.Body, x))
			                   .ToList();
			if (!bodyparts.Any())
			{
				reason = "the patient has no peripheral bodypart suitable for routine IV access";
				return false;
			}
		}

		var insertion = HospitalMedicalServiceRunner.ResolveBloodAccessProcedures(employee, patient, hospital, service,
			SurgicalProcedureType.Cannulation).ToList();
		var removal = HospitalMedicalServiceRunner.ResolveBloodAccessProcedures(employee, patient, hospital, service,
			SurgicalProcedureType.Decannulation).ToList();
		if (bodyparts.Any(part => insertion.Any(x => x.IsPermissibleBodypart(part)) &&
		                          removal.Any(x => x.IsPermissibleBodypart(part))))
		{
			return true;
		}

		reason = "no available medical employee can perform both cannulation and decannulation at that IV site";
		return false;
	}

	private static IEnumerable<IRoom> HospitalStockRooms(IHospital hospital)
	{
		return (hospital.SupplyRooms ?? Enumerable.Empty<IRoom>())
		       .Concat(hospital.OperatingTheatres ?? Enumerable.Empty<IRoom>())
		       .DistinctBy(x => x.Id);
	}

}
