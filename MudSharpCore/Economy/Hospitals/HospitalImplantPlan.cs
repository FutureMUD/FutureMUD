#nullable enable

using System.Text.Json;
using System.Text.Json.Serialization;
using MudSharp.Economy.Currency;
using MudSharp.Effects.Interfaces;
using MudSharp.GameItems;
using MudSharp.Health;

namespace MudSharp.Economy.Hospitals;

// The catalogue is editable while a patient decides. Bind the offer to the actual
// procedure, revision and terms, including any follow-ups included in the fee.
internal sealed record HospitalImplantOffer(
	long ServiceId, string ServiceName, HospitalServiceType ServiceType, decimal Price, bool AllowDebt,
	bool Theatre, bool Recovery, long? DrugId, double Intensity, long? CannulationId, string Equipment,
	long? PrototypeId, int? Revision, long? PowerId, long? InterfaceId,
	long ProcedureId, string ProcedureName, SurgicalProcedureType Kind, bool Included)
{
	internal static HospitalImplantOffer Capture(IHospitalService service, ISurgicalProcedure procedure,
		bool included = false) => new(
		service.Id, service.Name, service.ServiceType, included ? 0M : service.Price, service.AllowDebt,
		service.PreferOperatingTheatre, service.RequiresRecovery, service.AnesthesiaDrug?.Id,
		service.AnesthesiaIntensity, service.AnesthesiaCannulationProcedure?.Id,
		HospitalService.SerializeEquipment(service.RequiredEquipment), service.ImplantItemPrototype?.Id,
		service.ImplantItemPrototype?.RevisionNumber, service.ImplantPowerProcedure?.Id,
		service.ImplantInterfaceProcedure?.Id, procedure.Id, procedure.ProcedureName, procedure.Procedure, included);

	internal bool CompatibleWith(HospitalImplantOffer other) =>
		DrugId is null || other.DrugId is null ||
		DrugId == other.DrugId && Intensity == other.Intensity && CannulationId == other.CannulationId;
}

// A positive Source is the one-based installation line in this visit. Only
// existing implants have an item id when quoted. Never allocate a preview item.
internal sealed record HospitalImplantTarget(
	long ItemId, int Source, long PrototypeId, int Revision, long SiteId, string Site, string Name)
{
	internal string Describe(IPerceiver voyeur) =>
		$"{Name.ColourName()} ({Site}, " +
		(Source == 0 ? $"item #{ItemId.ToString("F0", voyeur)}" : $"line {Source.ToString("F0", voyeur)}") + ")";

	internal bool Matches(IGameItem item) => !item.Deleted && !item.Destroyed &&
		item.Prototype.Id == PrototypeId && item.Prototype.RevisionNumber == Revision;
}

internal sealed record HospitalImplantStep(HospitalImplantOffer Offer, HospitalImplantTarget Device,
	HospitalImplantTarget? Other = null)
{
	internal string Describe(IPerceiver voyeur) => Offer.Kind switch
	{
		SurgicalProcedureType.InstallImplant => $"Install {Device.Describe(voyeur)}",
		SurgicalProcedureType.RemoveImplant => $"Remove {Device.Describe(voyeur)}",
		SurgicalProcedureType.ConfigureImplantPower => $"Power {Device.Describe(voyeur)} from {Other!.Describe(voyeur)}",
		_ => $"Link {Device.Describe(voyeur)} to {Other!.Describe(voyeur)}"
	};

	internal IEnumerable<HospitalImplantTarget> Targets()
	{
		yield return Device;
		if (Other is not null) yield return Other;
	}
}

internal sealed class HospitalImplantPlan(long hospitalId, long patientId, long currencyId, HospitalImplantStep[] steps)
{
	private const string Prefix = "hospital-implants-v1:";
	public long HospitalId { get; } = hospitalId;
	public long PatientId { get; } = patientId;
	public long CurrencyId { get; } = currencyId;
	public HospitalImplantStep[] Steps { get; } = steps;
	// This checkpoint precedes CreateNew. Prototype progs or registration
	// may force the first database write before we have an item ID.
	public bool Issuing { get; set; }
	public int Started { get; set; }
	public int Completed { get; set; }
	public Dictionary<int, long> Supplied { get; init; } = [];

	private IReadOnlyList<HospitalServiceEquipmentRequirement>? _equipment;
	internal IReadOnlyList<HospitalServiceEquipmentRequirement>? Equipment =>
		_equipment ??= HospitalService.ImplantEquipment(Steps.Select(x => x.Offer));

	[JsonIgnore]
	internal decimal Total => Steps.Sum(x => x.Offer.Price);
	internal string Save() => Prefix + JsonSerializer.Serialize(this);

	internal static bool IsEncoded(string? parameters) =>
		parameters?.TrimStart().StartsWith("hospital-implants-", StringComparison.OrdinalIgnoreCase) == true;

	internal static HospitalImplantPlan? Read(string? parameters, long hospitalId, long patientId,
		long serviceId, decimal price)
	{
		if (parameters?.StartsWith(Prefix, StringComparison.Ordinal) != true) return null;
		try
		{
			var plan = JsonSerializer.Deserialize<HospitalImplantPlan>(parameters.AsSpan(Prefix.Length));
			if (plan is not { Steps.Length: > 0, Supplied: not null } ||
			    plan.HospitalId != hospitalId || plan.PatientId != patientId ||
			    plan.Completed < 0 || plan.Started < plan.Completed || plan.Started > plan.Completed + 1 ||
			    plan.Started > plan.Steps.Length || plan.Supplied.Values.Distinct().Count() != plan.Supplied.Count ||
			    plan.Supplied.Any(x => x.Key < 1 || x.Key > plan.Started || x.Value <= 0) ||
			    plan.Steps.Any(x => x is not { Device: not null, Offer.Price: >= 0M, Offer.Equipment: not null } ||
				    string.IsNullOrWhiteSpace(x.Offer.ServiceName) || string.IsNullOrWhiteSpace(x.Offer.ProcedureName) ||
				    x.Targets().Any(y => string.IsNullOrWhiteSpace(y.Name) || string.IsNullOrWhiteSpace(y.Site)) ||
			                        !HospitalImplantCatalogue.IsImplant(x.Offer.Kind) ||
			                        (x.Offer.Kind is SurgicalProcedureType.ConfigureImplantPower or
				                        SurgicalProcedureType.ConfigureImplantInterface) != (x.Other is not null)) ||
			    plan.Issuing && (plan.Started != plan.Completed || plan.Started == plan.Steps.Length ||
				    plan.Steps[plan.Started].Offer.Kind != SurgicalProcedureType.InstallImplant) ||
			    plan.Steps[0].Offer.Included || plan.Steps[0].Offer.ServiceId != serviceId ||
			    plan.Total != price || plan.Equipment is null)
			{
				return null;
			}

			for (var i = 0; i < plan.Steps.Length; i++)
			{
				var step = plan.Steps[i];
				if (step.Offer.Kind == SurgicalProcedureType.InstallImplant)
				{
					if (step.Device.Source != i + 1 || step.Device.ItemId != 0 ||
					    step.Offer.Included || step.Device.PrototypeId != step.Offer.PrototypeId ||
					    step.Device.Revision != step.Offer.Revision ||
					    (i < plan.Started) != plan.Supplied.ContainsKey(i + 1)) return null;
					continue;
				}

				if (plan.Supplied.ContainsKey(i + 1) || step.Device == step.Other ||
				    step.Offer.Kind == SurgicalProcedureType.RemoveImplant && step.Device.Source != 0 ||
				    step.Offer.Included && (step.Offer.Price != 0 || step.Offer.ServiceId != plan.Steps[i - 1].Offer.ServiceId) ||
				    step.Targets().Any(x => x.Source == 0
					    ? x.ItemId <= 0
					    : x.Source < 1 || x.Source > i ||
					    plan.Steps[x.Source - 1].Offer.Kind != SurgicalProcedureType.InstallImplant ||
					    plan.Steps[x.Source - 1].Device != x))
				{
					return null;
				}
			}

			return plan;
		}
		catch (Exception error) when (error is JsonException or OverflowException)
		{
			return null;
		}
	}

	internal static HospitalImplantPlan? For(IHospitalServiceRequest request) =>
		(request.Service as HospitalService)?.ImplantPlan;

	internal string Describe(IHospital hospital, ICharacter actor, HospitalServiceRequestStatus? status = null)
	{
		var sb = new StringBuilder();
		var ended = status is HospitalServiceRequestStatus.Failed or HospitalServiceRequestStatus.Cancelled;
		for (var i = 0; i < Steps.Length; i++)
		{
			var step = Steps[i];
			var price = step.Offer.Included ? "included" :
				hospital.Currency.Describe(step.Offer.Price, CurrencyDescriptionPatternType.ShortDecimal);
			var state = status is null ? string.Empty :
				i < Completed ? "done".ColourValue() :
				i < Started ? (ended ? "interrupted".ColourError() : "under way".ColourCommand()) :
				i == Started && Issuing ? (ended ? "issue interrupted".ColourError() : "preparing".ColourCommand()) :
				ended ? "not started".ColourError() : "queued".ColourCommand();
			sb.AppendLine($"{(i + 1).ToString("F0", actor)}. {step.Offer.ServiceName.ColourName()} " +
			              $"({price.ColourValue()}) {state}".TrimEnd());
			sb.Append($"   {step.Describe(actor)}");
			if (Supplied.TryGetValue(i + 1, out var itemId))
			{
				sb.Append($" [item #{itemId.ToString("F0", actor)}]");
			}

			sb.AppendLine();
		}

		sb.Append($"Total {hospital.Currency.Describe(Total, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
		return sb.ToString();
	}

	internal string SiteStatus(ICharacter? patient)
	{
		if (patient is null || Started == 0) return string.Empty;
		var sites = Steps.Take(Started).SelectMany(x => x.Targets()).Select(x => x.SiteId).ToHashSet();
		var open = patient.EffectsOfType<ISurgeryFinalisationRequiredEffect>()
			.Where(x => sites.Contains(x.Bodypart.Id))
			.Select(x => x.Bodypart.FullDescription())
			.Distinct()
			.ToList();
		return open.Count == 0 ? string.Empty : $"Surgical closure is still required on the {open.ListToString()}.";
	}
}
