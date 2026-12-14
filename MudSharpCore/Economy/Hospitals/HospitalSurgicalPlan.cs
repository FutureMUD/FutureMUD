#nullable enable

using System.Globalization;
using MudSharp.Body;
using MudSharp.Construction;
using MudSharp.Economy.Employment;
using MudSharp.Effects.Interfaces;
using MudSharp.GameItems;
using MudSharp.Health;
using MudSharp.Health.Surgery;

namespace MudSharp.Economy.Hospitals;

// The two native procedures share one external site. Resolve it once at booking so
// an automatic choice, a numbered keyword, or a changed default cannot move a paid
// procedure to a different site while staff are on their way.
internal sealed record HospitalSurgicalPlan(ISurgicalProcedure Procedure, IBodypart Site, IRoom Location)
{
	private const string Prefix = "hospital-site-v1:";
	internal string Parameters => FormattableString.Invariant($"{Prefix}{Procedure.Id}:{Site.Id}");
	internal string Description => $"{Procedure.ProcedureName} on the {Site.FullDescription()}";

	internal static bool AppliesTo(IHospitalService service) =>
		service.ServiceType is HospitalServiceType.ExploratorySurgery or HospitalServiceType.InvasiveProcedureFinalisation ||
		service is { ServiceType: HospitalServiceType.SurgicalProcedure, SurgicalProcedure: ExploratorySurgery or InvasiveProcedureFinalisation };

	internal static string? BindingError(IHospitalService service, ISurgicalProcedure? procedure)
	{
		static bool IsSiteProcedure(SurgicalProcedureType type) =>
			type is SurgicalProcedureType.ExploratorySurgery or SurgicalProcedureType.InvasiveProcedureFinalisation;

		if (procedure is { Procedure: not SurgicalProcedureType.InstallImplant } &&
		    (service.ImplantItemPrototype is not null || service.ImplantPowerProcedure is not null ||
		     service.ImplantInterfaceProcedure is not null))
		{
			return "Clear the supplied implant and its included connections before choosing a different kind of procedure.";
		}

		if (procedure?.Procedure == SurgicalProcedureType.InstallProsthetic &&
		    service.ServiceType is not (HospitalServiceType.InstallProsthetic or HospitalServiceType.SurgicalProcedure))
		{
			return "Choose a prosthetic fitting or general surgery service for a prosthetic procedure.";
		}

		if (procedure is null ||
		    HospitalMedicalServiceRunner.ServiceTypeToSurgicalProcedureType(service.ServiceType) is not { } family ||
		    family == procedure.Procedure || !IsSiteProcedure(family) && !IsSiteProcedure(procedure.Procedure) &&
		    family != SurgicalProcedureType.InstallProsthetic &&
		    !HospitalImplantCatalogue.IsImplant(family) && !HospitalImplantCatalogue.IsImplant(procedure.Procedure))
		{
			return null;
		}

		return $"{service.Name} requires a procedure of type {family.DescribeEnum()}. " +
		       $"{procedure.ProcedureName} is {procedure.Procedure.DescribeEnum()}.";
	}

	internal static bool IsBooked(string? parameters) => parameters?.StartsWith(Prefix, StringComparison.Ordinal) == true;

	private static bool TryRead(string parameters, out long procedureId, out long partId)
	{
		procedureId = partId = 0;
		var ids = parameters.AsSpan(Prefix.Length);
		var colon = ids.IndexOf(':');
		return colon > 0 &&
		       long.TryParse(ids[..colon], NumberStyles.None, CultureInfo.InvariantCulture, out procedureId) && procedureId > 0 &&
		       long.TryParse(ids[(colon + 1)..], NumberStyles.None, CultureInfo.InvariantCulture, out partId) && partId > 0;
	}

	// A finished attempt can leave its own site open, even if a different site is closed.
	internal static string SiteStatus(IHospitalServiceRequest request, IBodypart? site = null, bool reportClosed = false)
	{
		if (HospitalImplantPlan.For(request) is { } implants)
		{
			return implants.SiteStatus(request.Patient);
		}

		if (request.Patient is not { } patient || !AppliesTo(request.Service))
		{
			return string.Empty;
		}

		if (site is null && IsBooked(request.ProcedureParameters) &&
		    TryRead(request.ProcedureParameters, out _, out var partId))
		{
			site = patient.Body.Bodyparts.FirstOrDefault(x => x.Id == partId);
		}

		if (site is null)
		{
			return string.Empty;
		}

		if (patient.EffectsOfType<ISurgeryFinalisationRequiredEffect>().Any(x => x.Bodypart == site))
		{
			return $"Surgical closure is still required on the {site.FullDescription()}.";
		}

		return reportClosed ? $"The {site.FullDescription()} no longer requires surgical closure." : string.Empty;
	}

	internal static string DescribeParameters(IHospitalServiceRequest request)
	{
		var text = request.ProcedureParameters;
		if (!IsBooked(text))
		{
			return string.IsNullOrWhiteSpace(text) ? "None".ColourError() : text.ColourCommand();
		}

		if (!TryRead(text, out var procedureId, out var partId))
		{
			return "Invalid booked surgery".ColourError();
		}

		var world = request.Hospital.Gameworld;
		var name = world.SurgicalProcedures.Get(procedureId)?.ProcedureName ?? $"procedure #{procedureId}";
		var part = world.BodypartPrototypes.Get(partId)?.FullDescription() ?? $"bodypart #{partId}";
		return $"{name.ColourName()} on the {part.ColourName()}";
	}

	private static IEnumerable<ISurgicalProcedure> Candidates(ICharacter doctor, IHospitalService service)
	{
		var family = HospitalMedicalServiceRunner.ServiceTypeToSurgicalProcedureType(service.ServiceType);
		if (service.SurgicalProcedure is { } configured)
		{
			return family is null || configured.Procedure == family ? [configured] : [];
		}

		return doctor.Gameworld.SurgicalProcedures.Where(x => x.Procedure == family).OrderBy(x => x.Name);
	}

	internal static IBodypart? FindSite(ICharacter patient, string selector)
	{
		var part = new StringStack(selector).SafeRemainingArgument;
		return patient.Body.GetTargetBodypart(part) ??
		       patient.Body.Bodyparts.FirstOrDefault(x => x.FullDescription().EqualTo(part));
	}

	private static IBodypart? SelectSite(ICharacter patient, ISurgicalProcedure procedure, string? selector, long partId)
	{
		if (partId > 0)
		{
			return patient.Body.Bodyparts.FirstOrDefault(x => x.Id == partId);
		}

		if (!string.IsNullOrWhiteSpace(selector))
		{
			return FindSite(patient, selector);
		}

		return HospitalMedicalServiceRunner.BestSurgicalBodypartTarget(patient, procedure);
	}

	internal static bool TrySelect(ICharacter doctor, ICharacter patient, IHospitalService service,
		string? parameters, IRoom location, bool starting, out HospitalSurgicalPlan? plan, out string reason,
		IReadOnlyCollection<IGameItem>? delivery = null)
	{
		plan = null;
		long procedureId = 0, partId = 0;
		if (IsBooked(parameters))
		{
			if (!AppliesTo(service) || !TryRead(parameters!, out procedureId, out partId))
			{
				reason = "The recorded surgical procedure or target is no longer valid.";
				return false;
			}
		}

		var selector = string.IsNullOrWhiteSpace(parameters) ? service.ProcedureParameters : parameters;
		reason = "No matching surgical procedure is configured for this service.";
		foreach (var procedure in Candidates(doctor, service))
		{
			if (procedure is not (ExploratorySurgery or InvasiveProcedureFinalisation) ||
			    procedureId != 0 && procedure.Id != procedureId)
			{
				continue;
			}

			if (!procedure.Phases.Any())
			{
				reason = "The surgical procedure has no phases.";
				continue;
			}

			var site = SelectSite(patient, procedure, selector, partId);
			if (site is null || procedure is ExploratorySurgery exploration && !exploration.CanExplore(site) ||
			    procedure is InvasiveProcedureFinalisation closure && !closure.CanClose(patient, site))
			{
				reason = procedure is InvasiveProcedureFinalisation
					? "There is no outstanding surgical closure at an eligible target site."
					: "Choose a permitted bodypart containing organs for exploration.";
				continue;
			}

			if (starting)
			{
				// Check the actual patient, doctor and tools before any anaesthesia or removal of clothing.
				if (!procedure.CanPerformProcedure(doctor, patient, site))
				{
					reason = procedure.WhyCannotPerformProcedure(doctor, patient, site);
					continue;
				}
			}
			else if (!((SurgicalProcedure)procedure).MeetsClinicalRequirements(doctor, patient, requireSameRoom: false))
			{
				reason = patient.Movement is not null
					? "The patient is moving. Try again once they stop."
					: doctor.Movement is not null
						? "The doctor is moving. Try again once they stop."
						: "The available doctor cannot perform this procedure on this patient.";
				continue;
			}

			if (!HospitalSurgicalSupplies.Ready(doctor, location, procedure, out reason, delivery))
			{
				continue;
			}

			if (procedure.RequiresUnconsciousPatient && !patient.IsHelpless &&
			    (service.AnesthesiaDrug is not { } drug || !drug.DrugTypes.Contains(DrugType.Anesthesia) ||
			     !drug.DrugVectors.HasFlag(DrugVector.Injected) || !(drug.IntensityForType(DrugType.Anesthesia) > 0.0)))
			{
				reason = "This patient needs anaesthesia but the service has no suitable anaesthetic configured.";
				continue;
			}

			plan = new HospitalSurgicalPlan(procedure, site, location);
			reason = string.Empty;
			return true;
		}

		return false;
	}

	internal static bool DoctorKnowsBookedProcedure(IHospitalServiceRequest request, ICharacter doctor)
	{
		return !IsBooked(request.ProcedureParameters) ||
		       !TryRead(request.ProcedureParameters, out var procedureId, out _) ||
		       doctor.Gameworld.SurgicalProcedures.Get(procedureId)?.KnowledgeRequired is not { } knowledge ||
		       doctor.Knowledges.Contains(knowledge);
	}
}
