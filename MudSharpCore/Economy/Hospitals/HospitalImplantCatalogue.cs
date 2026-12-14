#nullable enable

using MudSharp.Body;
using MudSharp.Effects.Interfaces;
using MudSharp.Framework.Revision;
using MudSharp.GameItems;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health;

namespace MudSharp.Economy.Hospitals;

// A dry run of the patient's available devices and space after each selection.
// Replaying the same choices at checkout also catches changed sites, service
// definitions and links without ever instantiating a catalogue item.
internal sealed class HospitalImplantCatalogue
{
	private sealed record Device(HospitalImplantTarget Target, IBodypart Site, double Space,
		bool Supply, bool Plant, bool Neural, IImplant? Installed);

	private readonly IHospital _hospital;
	private readonly ICharacter _patient;
	private readonly List<Device> _devices = [];
	private readonly HashSet<IBodypart> _open;
	private readonly List<HospitalImplantStep> _steps = [];
	private readonly Queue<(IHospitalService Service, ISurgicalProcedure Procedure, HospitalImplantTarget Device)> _included = [];
	private readonly List<ISurgicalProcedure> _procedures = [];

	internal IReadOnlyList<ISurgicalProcedure> Procedures => _procedures;
	internal bool NeedsFollowUp => _included.Count > 0;
	internal IEnumerable<HospitalImplantTarget> Devices => _devices.Select(x => x.Target);

	internal HospitalImplantCatalogue(IHospital hospital, ICharacter patient)
	{
		_hospital = hospital;
		_patient = patient;
		_open = patient.EffectsOfType<ISurgeryFinalisationRequiredEffect>().Select(x => x.Bodypart).ToHashSet();
		foreach (var implant in patient.Body.Implants)
		{
			var item = implant.Parent;
			if (implant is ICannula || item.Deleted || item.Destroyed || implant.InstalledBody != patient.Body ||
			    SiteOf(patient, implant) is not { } part) continue;
			_devices.Add(new Device(new HospitalImplantTarget(item.Id, 0, item.Prototype.Id,
				item.Prototype.RevisionNumber, part.Id, part.FullDescription(), item.Name), part,
				implant.ImplantSpaceOccupied, item.GetItemType<IImplantPowerSupply>() is not null,
				item.GetItemType<IImplantPowerPlant>() is not null, item.GetItemType<IImplantNeuralLink>() is not null, implant));
		}
	}

	internal static IBodypart? SiteOf(ICharacter patient, IImplant implant) =>
		implant.TargetBodypart is IOrganProto organ
			? patient.Body.Bodyparts.FirstOrDefault(x => x.Organs.Contains(organ))
			: patient.Body.Bodyparts.FirstOrDefault(x => x == implant.TargetBodypart);

	internal static bool IsImplant(SurgicalProcedureType kind) => kind is SurgicalProcedureType.InstallImplant
		or SurgicalProcedureType.RemoveImplant or SurgicalProcedureType.ConfigureImplantPower
		or SurgicalProcedureType.ConfigureImplantInterface;

	internal static bool AppliesTo(IHospitalService service) =>
		service.ServiceType is HospitalServiceType.InstallImplant or HospitalServiceType.RemoveImplant
			or HospitalServiceType.ConfigureImplantPower or HospitalServiceType.ConfigureImplantInterface ||
		service.ServiceType is HospitalServiceType.ImplantProcedure or HospitalServiceType.SurgicalProcedure &&
		(service.ImplantItemPrototype is not null || service.SurgicalProcedure is { } surgery && IsImplant(surgery.Procedure));

	internal static bool CanSupplyImplant(IHospitalService service) =>
		service.ServiceType is (HospitalServiceType.ImplantProcedure or HospitalServiceType.InstallImplant or
			HospitalServiceType.SurgicalProcedure) &&
		service.SurgicalProcedure is null or { Procedure: SurgicalProcedureType.InstallImplant };

	// Preserve direct single-service requests (including a consent offer) when
	// their arguments identify a unique operation and each included connection.
	// Unspecified partner selection must never fall back to the first item.
	internal static bool UsesPlanner(IHospitalService service) =>
		AppliesTo(service) && (service.ImplantItemPrototype is not null ||
			(service.SurgicalProcedure?.Procedure ??
			 HospitalMedicalServiceRunner.ServiceTypeToSurgicalProcedureType(service.ServiceType)) is
				SurgicalProcedureType.RemoveImplant or SurgicalProcedureType.ConfigureImplantPower or
				SurgicalProcedureType.ConfigureImplantInterface);

	internal bool TrySingle(IHospitalService service, string? parameters, out HospitalImplantPlan? plan,
		out string reason)
	{
		plan = null;
		var text = string.IsNullOrWhiteSpace(parameters) ? service.ProcedureParameters : parameters;
		var choices = Offers().Where(x => x.Service == service)
			.SelectMany(x => Options(x.Service, x.Procedure, x.Offer));
		if (!string.IsNullOrWhiteSpace(text))
		{
			var tokens = new StringStack(text);
			long? DeviceId()
			{
				var part = HospitalSurgicalPlan.FindSite(_patient, tokens.PopSpeech());
				if (part is null || tokens.IsFinished) return null;
				var selector = tokens.PopSpeech();
				return _patient.Body.Implants
					.Where(x => x.TargetBodypart == part ||
					            x.TargetBodypart is IOrganProto organ && part.Organs.Contains(organ))
					.Select(x => x.Parent)
					.GetFromItemListByKeyword(selector, _patient)?.Id;
			}

			if (service.ImplantItemPrototype is not null)
			{
				var site = HospitalSurgicalPlan.FindSite(_patient, text);
				choices = choices.Where(x => x.Device.SiteId == site?.Id);
			}
			else
			{
				var device = DeviceId();
				var paired = !tokens.IsFinished;
				var other = paired ? DeviceId() : null;
				choices = choices.Where(x => tokens.IsFinished && x.Device.ItemId == device &&
				                             (paired ? other is not null && x.Other?.ItemId == other : x.Other is null));
			}
		}

		while (true)
		{
			var matches = choices.Take(2).ToArray();
			if (matches.Length != 1)
			{
				reason = matches.Length == 0
					? "There is no eligible implant selection with access, space and compatible devices. Use hospital implants."
					: "More than one implant selection is possible. Use hospital implants to choose the exact devices.";
				return false;
			}

			if (!TryAppend(matches[0], out reason)) return false;
			if (!NeedsFollowUp) break;
			choices = Offers().SelectMany(x => Options(x.Service, x.Procedure, x.Offer));
		}

		plan = new HospitalImplantPlan(_hospital.Id, CharacterInstanceIdentityComparer.IdentityId(_patient),
			_hospital.Currency.Id, _steps.ToArray());
		return true;
	}

	private static IEnumerable<ISurgicalProcedure> Candidates(IHospitalService service)
	{
		var family = HospitalMedicalServiceRunner.ServiceTypeToSurgicalProcedureType(service.ServiceType);
		if (service.SurgicalProcedure is { } configured)
		{
			return family is null || configured.Procedure == family ? [configured] : [];
		}

		if (service.ImplantItemPrototype is not null && CanSupplyImplant(service))
		{
			family = SurgicalProcedureType.InstallImplant;
		}

		return service.Hospital.Gameworld.SurgicalProcedures.Where(x => x.Procedure == family).OrderBy(x => x.Name);
	}

	private bool Usable(ISurgicalProcedure procedure) =>
		procedure.Phases.Any() && IsImplant(procedure.Procedure) &&
		(procedure.TargetBodyType is null || _patient.Body.Prototype.CountsAs(procedure.TargetBodyType));

	internal static IImplantPlacement? Placement(IGameItemProto? prototype)
	{
		if (prototype is not { Status: RevisionStatus.Current } ||
		    !prototype.Components.Any(x => x is IHoldablePrototype) ||
		    prototype.Components.Any(x => x is ICannulaPrototype)) return null;
		var parts = prototype.Components.OfType<IImplantPlacement>().ToArray();
		return parts is [{ TargetBody: not null, ImplantSpaceOccupied: >= 0.0 } placement] &&
		       double.IsFinite(placement.ImplantSpaceOccupied) ? placement : null;
	}

	internal IEnumerable<(IHospitalService Service, ISurgicalProcedure Procedure, HospitalImplantOffer Offer)> Offers()
	{
		if (_included.TryPeek(out var next))
		{
			yield return (next.Service, next.Procedure, HospitalImplantOffer.Capture(next.Service, next.Procedure, true));
			yield break;
		}

		foreach (var service in _hospital.ActiveServices
			         .Where(x => x.IsActive && AppliesTo(x) && HospitalMedicalServiceRunner.CanBeRequestedStandalone(x))
			         .OrderBy(x => x.SortOrder).ThenBy(x => x.Name))
		foreach (var procedure in Candidates(service).Where(Usable))
		{
			if (procedure.Procedure == SurgicalProcedureType.InstallImplant)
			{
				if (Placement(service.ImplantItemPrototype) is not { } placement ||
				    !_patient.Body.Prototype.CountsAs(placement.TargetBody!) ||
				    service.ImplantPowerProcedure is { } power &&
				    (power.Procedure != SurgicalProcedureType.ConfigureImplantPower || !Usable(power)) ||
				    service.ImplantInterfaceProcedure is { } link &&
				    (link.Procedure != SurgicalProcedureType.ConfigureImplantInterface || !Usable(link))) continue;
			}
			else if (service.ImplantItemPrototype is not null || service.ImplantPowerProcedure is not null ||
			         service.ImplantInterfaceProcedure is not null)
			{
				continue;
			}

			var offer = HospitalImplantOffer.Capture(service, procedure);
			if (offer.Price < 0M || !double.IsFinite(offer.Intensity) || offer.CannulationId is not null && offer.DrugId is null ||
			    _steps.Any(x => !offer.CompatibleWith(x.Offer))) continue;
			yield return (service, procedure, offer);
		}
	}

	private bool Fits(IBodypart part, IImplantPlacement placement)
	{
		if (placement.TargetBodypart is IOrganProto organ
			    ? !part.Organs.Contains(organ)
			    : placement.TargetBodypart is not null && placement.TargetBodypart != part) return false;

		var organs = part.OrganInfo
			.Where(x => x.Value.IsPrimaryInternalLocation && _patient.Body.Organs.Contains(x.Key))
			.Sum(x => x.Key.ImplantSpaceOccupied);
		var occupied = _devices.Where(x => x.Site == part).Sum(x => x.Space);
		return occupied + organs + placement.ImplantSpaceOccupied <= part.ImplantSpace;
	}

	internal IEnumerable<HospitalImplantStep> Options(IHospitalService service, ISurgicalProcedure procedure,
		HospitalImplantOffer offer)
	{
		if (offer.Kind == SurgicalProcedureType.InstallImplant)
		{
			var prototype = service.ImplantItemPrototype!;
			var placement = Placement(prototype)!;
			foreach (var site in _patient.Body.Bodyparts.Where(procedure.IsPermissibleBodypart)
				         .Where(x => Fits(x, placement)).OrderBy(x => x.FullDescription()))
			{
				var target = new HospitalImplantTarget(0, _steps.Count + 1, prototype.Id, prototype.RevisionNumber,
					site.Id, site.FullDescription(), prototype.Name);
				yield return new HospitalImplantStep(offer, target);
			}

			yield break;
		}

		var accessible = _devices.Where(x => _open.Contains(x.Site) && procedure.IsPermissibleBodypart(x.Site)).ToList();
		if (offer.Kind == SurgicalProcedureType.RemoveImplant)
		{
			foreach (var device in accessible.Where(x => x.Installed is not null &&
				         !_steps.Any(step => step.Targets().Contains(x.Target))))
			{
				yield return new HospitalImplantStep(offer, device.Target);
			}

			yield break;
		}

		var power = offer.Kind == SurgicalProcedureType.ConfigureImplantPower;
		foreach (var device in accessible.Where(x => power ? x.Supply : !x.Neural))
		foreach (var other in accessible.Where(x => power ? x.Plant : x.Neural))
		{
			if (device == other ||
			    _included.TryPeek(out var follow) && follow.Device != device.Target && follow.Device != other.Target ||
			    _steps.Any(x => x.Offer.Kind == offer.Kind && x.Device == device.Target)) continue;
			if (device.Installed is { } current && other.Installed is { } partner &&
			    (power ? current.Parent.GetItemType<IImplantPowerSupply>()?.PowerPlant == partner
				    : partner.Parent.GetItemType<IImplantNeuralLink>()?.IsLinkedTo(current) == true)) continue;
			yield return new HospitalImplantStep(offer, device.Target, other.Target);
		}
	}

	internal bool TryAppend(HospitalImplantStep step, out string reason, bool booked = false)
	{
		var (service, procedure, offer) = Offers().FirstOrDefault(x => x.Offer.ServiceId == step.Offer.ServiceId &&
		                                                             x.Offer.ProcedureId == step.Offer.ProcedureId);
		// A later price change does not reprice or invalidate paid work.
		var terms = booked && offer is not null
			? step.Offer with { Price = offer.Price, AllowDebt = offer.AllowDebt }
			: step.Offer;
		if (offer != terms || !Options(service, procedure, offer).Contains(step with { Offer = terms }))
		{
			reason = $"The offer, site or implant selection for {step.Offer.ServiceName} is no longer available.";
			return false;
		}

		if (!booked && step.Offer.Price > decimal.MaxValue - _steps.Sum(x => x.Offer.Price))
		{
			reason = "The combined price exceeds the maximum charge.";
			return false;
		}

		if (offer.Included) _included.Dequeue();
		if (offer.Kind == SurgicalProcedureType.InstallImplant)
		{
			var prototype = service.ImplantItemPrototype!;
			var site = _patient.Body.Bodyparts.First(x => x.Id == step.Device.SiteId);
			var components = prototype.Components.ToList();
			_devices.Add(new Device(step.Device, site, Placement(prototype)!.ImplantSpaceOccupied,
				components.Any(x => x is IImplantPowerSupplyPrototype),
				components.Any(x => x is IImplantPowerPlantPrototype),
				components.Any(x => x is IImplantNeuralLinkPrototype), null));
			_open.Add(site);
			if (service.ImplantPowerProcedure is { } power) _included.Enqueue((service, power, step.Device));
			if (service.ImplantInterfaceProcedure is { } link) _included.Enqueue((service, link, step.Device));
		}
		else if (offer.Kind == SurgicalProcedureType.RemoveImplant)
		{
			_devices.RemoveAll(x => x.Target == step.Device);
		}

		_steps.Add(step);
		_procedures.Add(procedure);
		reason = string.Empty;
		return true;
	}

	internal bool TryReplay(HospitalImplantPlan plan, bool booked, out string reason)
	{
		if (plan.HospitalId != _hospital.Id || plan.CurrencyId != _hospital.Currency.Id ||
		    plan.PatientId != CharacterInstanceIdentityComparer.IdentityId(_patient) ||
		    plan.Steps.Length == 0 || plan.Issuing || plan.Started != 0 || plan.Completed != 0 || plan.Supplied.Count != 0)
		{
			reason = "The implant booking has changed or already started. No procedure was repeated.";
			return false;
		}

		if (plan.Equipment is null)
		{
			reason = "The combined equipment quantity is too large for a single visit.";
			return false;
		}

		foreach (var step in plan.Steps)
		{
			if (!TryAppend(step, out reason, booked)) return false;
		}

		reason = NeedsFollowUp ? "Choose all included implant connections before checkout." : string.Empty;
		return !NeedsFollowUp;
	}
}
