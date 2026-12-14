#nullable enable

using MudSharp.Body;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Lending;
using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.GameItems;
using MudSharp.Health;
using MudSharp.RPG.Checks;

namespace MudSharp.Economy.Hospitals;

public static partial class HospitalMedicalServiceRunner
{
	// A second device may be at a different site. Expose every required
	// site before starting anaesthesia, without creating any of the items.
	internal static bool TryPrepareImplantSites(ICharacter doctor, ICharacter patient,
		IHospitalServiceRequest request, HospitalImplantPlan plan, IReadOnlyList<ISurgicalProcedure> procedures,
		out string reason)
	{
		var sites = plan.Steps.Where((_, i) => procedures[i].RequiresTargetBodypartExposure)
			.SelectMany(x => x.Targets())
			.Select(x => x.SiteId)
			.Distinct();
		foreach (var id in sites)
		{
			var part = patient.Body.Bodyparts.FirstOrDefault(x => x.Id == id);
			if (part is null)
			{
				reason = "A planned implant site is no longer present.";
				return false;
			}

			if (!IsBodypartExposed(patient.Body, part) &&
			    !TryExposeSurgicalBodypart(doctor, patient, request, part, out reason)) return false;
		}

		reason = string.Empty;
		return true;
	}

	private static bool TryCreateServiceSuppliedImplant(ICharacter doctor, IHospitalService service,
		out IGameItem? implant, out string reason)
	{
		implant = null;
		if (service.ImplantItemPrototype is not { } prototype)
		{
			reason = "The hospital no longer supplies the selected implant.";
			return false;
		}

		var item = prototype.CreateNew(doctor);
		if (!ComponentItemTransfer.IsDetached(item) || ComponentItemTransfer.HasDirectBodyCustody(item))
		{
			reason = "The supplied implant was changed or moved during creation. Check its location.";
			return false;
		}

		if (item.GetItemType<IImplant>() is null)
		{
			item.Delete();
			reason = "The selected item did not produce an implant.";
			return false;
		}

		doctor.Gameworld.Add(item);
		if (!doctor.Body.CanGet(item, 0, ItemCanGetIgnore.IgnoreWeight))
		{
			item.Delete();
			reason = "The doctor cannot safely hold the supplied implant.";
			return false;
		}

		doctor.Body.Get(item, silent: true, ignoreFlags: ItemCanGetIgnore.IgnoreWeight);
		// CreateNew runs prototype progs and structural initialisation only.
		// Activate the components once the item has a real custodian so the
		// plant and its consumers can draw power without a relog.
		bool InHand() => !item.Deleted && !item.Destroyed &&
		                 doctor.Body.HeldItems.Contains(item, ReferenceEqualityComparer.Instance) &&
		                 item.GetItemType<IImplant>() is { InstalledBody: null };

		if (InHand()) item.HandleEvent(EventType.ItemFinishedLoading, item);
		if (InHand()) item.Login();
		if (!InHand())
		{
			if (ComponentItemTransfer.IsDetached(item) && !ComponentItemTransfer.HasDirectBodyCustody(item))
			{
				item.Delete();
				reason = "The doctor could not take the supplied implant.";
				return false;
			}

			reason = $"The supplied implant #{item.Id} left the doctor's hands during preparation. Check its location.";
			return false;
		}

		implant = item;
		reason = string.Empty;
		return true;
	}

	private static IImplant? InstalledDevice(ICharacter patient, HospitalImplantPlan plan, HospitalImplantTarget target)
	{
		var id = target.Source == 0 ? target.ItemId : plan.Supplied.GetValueOrDefault(target.Source);
		return id <= 0 ? null : patient.Body.Implants.FirstOrDefault(x =>
			x.Parent.Id == id && x.InstalledBody == patient.Body && target.Matches(x.Parent) &&
			HospitalImplantCatalogue.SiteOf(patient, x)?.Id == target.SiteId);
	}

	private static string? ImplantVisitFailure(ICharacter doctor, ICharacter patient, IHospitalServiceRequest request)
	{
		if (request.Status != HospitalServiceRequestStatus.InProgress ||
		    !ReferenceEquals(request.Patient, patient) || !doctor.ColocatedWith(patient) ||
		    request.AssignedEmployeeId != CharacterInstanceIdentityComparer.IdentityId(doctor) ||
		    request.OperatingTheatreRoomId != patient.Location?.Id || patient.State.IsDead() ||
		    patient.State.IsInStatis() || !patient.IsHelpless || patient.NeedsToBreathe && !patient.IsBreathing)
		{
			return "The patient or doctor is no longer ready for implant surgery.";
		}

		return null;
	}

	private static bool TryStartImplantStep(IEmploymentTaskContext context, ICharacter doctor, ICharacter patient,
		IHospitalServiceRequest request, HospitalImplantPlan plan, AnaesthesiaOrder? anaesthesia, out string reason)
	{
		if (ImplantVisitFailure(doctor, patient, request) is { } stopped)
		{
			reason = stopped;
			return false;
		}

		var line = plan.Completed + 1;
		var step = plan.Steps[plan.Completed];
		var offer = step.Offer;
		var hospital = request.Hospital;
		var service = hospital.ActiveServices.FirstOrDefault(x => x.Id == offer.ServiceId);
		var procedure = hospital.Gameworld.SurgicalProcedures.Get(offer.ProcedureId);
		reason = $"The selected devices, procedure or site for implant line {line} have changed.";
		if (service is null || procedure is null || !CanBeRequestedStandalone(service) ||
		    !service.IsActive || plan.Started != plan.Completed ||
		    !offer.Included && service.SurgicalProcedure is { } selected && selected.Id != offer.ProcedureId ||
		    HospitalImplantOffer.Capture(service, procedure, offer.Included) !=
		    (offer with { Price = offer.Included ? 0M : service.Price, AllowDebt = service.AllowDebt }))
		{
			return false;
		}

		var install = offer.Kind == SurgicalProcedureType.InstallImplant;
		var first = install ? null : InstalledDevice(patient, plan, step.Device)?.Parent;
		var second = step.Other is null ? null : InstalledDevice(patient, plan, step.Other)?.Parent;
		if (!install && first is null || step.Other is not null && second is null) return false;

		// Earlier installations now have physical IDs. Check space and access
		// again against the real body before issuing the next item.
		var current = step with
		{
			Device = install ? step.Device with { Source = 1 } :
				step.Device with { Source = 0, ItemId = first!.Id, Name = first.Name },
			Other = second is null ? null : step.Other! with { Source = 0, ItemId = second.Id, Name = second.Name }
		};
		bool CanUseSites() =>
			(!install || HospitalImplantCatalogue.Placement(service.ImplantItemPrototype) is not null) &&
			new HospitalImplantCatalogue(hospital, patient).Options(service, procedure, offer).Contains(current);

		if (!CanUseSites())
		{
			return false;
		}

		var site = patient.Body.Bodyparts.First(x => x.Id == step.Device.SiteId);
		var otherSite = step.Other is null ? null : patient.Body.Bodyparts.First(x => x.Id == step.Other.SiteId);
		if (anaesthesia is not null && CheckAnaesthesia(doctor, patient, request, anaesthesia, out _) is { } interruption)
		{
			reason = interruption;
			return false;
		}

		if (install)
		{
			// Save preceding clinical changes and a non-replayable handover
			// before the item's own identity allocation can commit anything.
			var saves = hospital.Gameworld.SaveManager;
			if (saves.Flushing)
			{
				reason = "The hospital could not record the implant handover.";
				return false;
			}

			plan.Issuing = true;
			request.ProcedureParameters = plan.Save();
			try
			{
				saves.Flush();
			}
			catch (Exception ex) when (LoanService.IsDatabaseFailure(ex))
			{
				plan.Issuing = false;
				request.ProcedureParameters = plan.Save();
				reason = "The hospital could not record the handover. No implant was issued.";
				return false;
			}

			if (!TryCreateServiceSuppliedImplant(doctor, service, out first, out reason) || first is null)
			{
				plan.Issuing = false;
				request.ProcedureParameters = plan.Save();
				return false;
			}
		}

		var item = first!;
		var started = false;
		try
		{
			if (!step.Device.Matches(item) || item.Id <= 0)
			{
				reason = "The prepared implant does not match the booked revision.";
				return false;
			}

			object[] args = install ? [item, site] : otherSite is null ? [site, item] : [site, item, otherSite, second!];
			if (procedure.RequiresTargetBodypartExposure && otherSite is not null && otherSite != site &&
			    !IsBodypartExposed(patient.Body, otherSite) &&
			    !TryExposeSurgicalBodypart(doctor, patient, request, otherSite, out reason)) return false;

			string? CheckDevices()
			{
				if (ImplantVisitFailure(doctor, patient, request) is { } failure) return failure;
				if (plan.Started != line || plan.Completed != line - 1 || !step.Device.Matches(item) ||
				    !CanUseSites() ||
				    procedure.RequiresTargetBodypartExposure && (!IsBodypartExposed(patient.Body, site) ||
					    otherSite is not null && !IsBodypartExposed(patient.Body, otherSite)) ||
				    (install ? !doctor.Body.HeldItems.Contains(item, ReferenceEqualityComparer.Instance) : InstalledDevice(patient, plan, step.Device)?.Parent != item) ||
				    step.Other is not null && InstalledDevice(patient, plan, step.Other)?.Parent != second)
				{
					return "An implant or its site changed while the procedure was in progress.";
				}

				return null;
			}

			if (!TryBeginTrackedProcedure(context, doctor, patient, hospital, request, procedure, args,
				    out reason, anaesthesia: anaesthesia, checkProcedure: CheckDevices)) return false;

			started = true;
			if (install)
			{
				plan.Supplied.Add(line, item.Id);
				plan.Issuing = false;
			}

			plan.Started = line;
			request.ProcedureParameters = plan.Save();
			request.MarkStatus(request.Status, $"Started implant line {line} of {plan.Steps.Length}: {procedure.ProcedureName}.");
			return true;
		}
		finally
		{
			if (install && !started)
			{
				if (!item.Deleted && item.GetItemType<IImplant>() is { InstalledBody: null } &&
				    doctor.Body.HeldItems.Contains(item, ReferenceEqualityComparer.Instance))
				{
					item.Delete();
				}

				plan.Issuing = false;
				request.ProcedureParameters = plan.Save();
			}
		}
	}

	internal static bool ImplantStepSucceeded(ICharacter patient, HospitalImplantPlan plan,
		HospitalImplantStep step, IGameItem item, IGameItem? partner)
	{
		if (step.Offer.Kind == SurgicalProcedureType.RemoveImplant)
		{
			return step.Device.ItemId == item.Id && step.Device.Matches(item) &&
			       item.GetItemType<IImplant>() is { InstalledBody: null } &&
			       patient.Body.Implants.All(x => x.Parent.Id != item.Id);
		}

		var first = InstalledDevice(patient, plan, step.Device);
		if (first is null || first.Parent != item) return false;
		if (step.Offer.Kind == SurgicalProcedureType.InstallImplant) return true;
		if (step.Other is null || partner is null || InstalledDevice(patient, plan, step.Other)?.Parent != partner)
		{
			return false;
		}

		return step.Offer.Kind switch
		{
			SurgicalProcedureType.ConfigureImplantPower =>
				partner.GetItemType<IImplantPowerPlant>() is { } plant &&
				item.GetItemType<IImplantPowerSupply>()?.PowerPlant == plant,
			SurgicalProcedureType.ConfigureImplantInterface =>
				partner.GetItemType<IImplantNeuralLink>()?.IsLinkedTo(first) == true,
			_ => false
		};
	}

	// Normal extraction hands the old device to the surgeon, or leaves
	// it in the room. Stage that exact item with the patient's belongings
	// before the next installation needs the doctor's free hand.
	private static bool TryStageExtractedImplant(ICharacter doctor, ICharacter patient,
		IHospitalServiceRequest request, IGameItem item)
	{
		if (patient.Location is not { } room || request.OperatingTheatreRoomId != room.Id ||
		    !doctor.ColocatedWith(patient)) return false;

		if (doctor.Body.HeldItems.Contains(item, ReferenceEqualityComparer.Instance) &&
		    item.InInventoryOf == doctor.Body && doctor.Body.CanDrop(item, 0))
		{
			doctor.Body.Drop(item, newStack: true, silent: true);
		}

		if (item.InInventoryOf == patient.Body) return true;
		if (item.Deleted || item.Destroyed || item.ContainedIn is not null || item.InInventoryOf is not null ||
		    ComponentItemTransfer.HasDirectBodyCustody(item) || ComponentItemTransfer.DirectLocationOf(item) != room ||
		    item.RoomLayer != patient.RoomLayer || !room.GameItems.Contains(item, ReferenceEqualityComparer.Instance))
		{
			return false;
		}

		return HospitalPatientFlow.StagePatientBelongings(request, patient, room, [item]);
	}

	private static ImplantPipelineResolution ContinueImplantVisit(IEmploymentTaskContext context,
		ICharacter doctor, IHospitalServiceRequest request, HospitalImplantPlan plan, SurgicalProcedureEffect effect,
		CheckOutcome outcome, AnaesthesiaOrder? anaesthesia, out string message)
	{
		var patient = effect.Patient;
		var line = plan.Started;
		if (line != plan.Completed + 1 || effect.Procedure.Id != plan.Steps[line - 1].Offer.ProcedureId ||
		    effect.AdditionalArguments.FirstOrDefault() is not IGameItem item ||
		    !ImplantStepSucceeded(patient, plan, plan.Steps[line - 1], item,
			    effect.AdditionalArguments.ElementAtOrDefault(2) as IGameItem))
		{
			message = $"The result of implant line {line} could not be verified. Check the patient's implants.";
			return ImplantPipelineResolution.Failed;
		}

		plan.Completed = line;
		request.ProcedureParameters = plan.Save();
		message = $"Implant line {line} of {plan.Steps.Length} completed with {outcome.Outcome.DescribeEnum()} outcome.";
		request.MarkStatus(request.Status, message);
		if (effect.Procedure.Procedure == SurgicalProcedureType.RemoveImplant &&
		    !TryStageExtractedImplant(doctor, patient, request, item))
		{
			message += $" Check the location of extracted implant #{item.Id} before continuing. {plan.SiteStatus(patient)}".TrimEnd();
			return ImplantPipelineResolution.Failed;
		}

		if (line == plan.Steps.Length) return ImplantPipelineResolution.NoNextStep;
		if (!TryStartImplantStep(context, doctor, patient, request, plan, anaesthesia, out var reason))
		{
			message += $" The remaining procedures were stopped. {reason} {plan.SiteStatus(patient)}".TrimEnd();
			return ImplantPipelineResolution.Failed;
		}

		message += $" Began {plan.Steps[line].Offer.ProcedureName}.";
		return ImplantPipelineResolution.Started;
	}
}
