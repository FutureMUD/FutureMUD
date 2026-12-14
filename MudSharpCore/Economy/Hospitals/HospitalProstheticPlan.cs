#nullable enable

using System.Text.Json;
using MudSharp.Body;
using MudSharp.Construction;
using MudSharp.Economy.Employment;
using MudSharp.GameItems;
using MudSharp.Health;
using MudSharp.Health.Surgery;

namespace MudSharp.Economy.Hospitals;

// The keyword is a choice at the counter. After that, the patient has paid for
// one particular object already in a particular fitter's hands.
internal sealed record HospitalProstheticPlan(
	long HospitalId, long ServiceId, long PatientId, long BodyId, long FitterId, long RoomId,
	long ProcedureId, long ItemId, long PrototypeId, int Revision, long TargetId, long SeverId,
	bool Functional, string Device, string Site, bool Started = false)
{
	private const string Prefix = "hospital-prosthetic-v1:";
	internal const string FeeTerms = "The fee covers one attempt and stays charged if the fitting fails or stops.";

	internal static bool AppliesTo(IHospitalService service) =>
		service.ServiceType == HospitalServiceType.InstallProsthetic ||
		service is { ServiceType: HospitalServiceType.SurgicalProcedure, SurgicalProcedure: InstallProstheticProcedure };

	internal static bool IsEncoded(string? value) =>
		value?.TrimStart().StartsWith("hospital-prosthetic-", StringComparison.OrdinalIgnoreCase) == true;

	internal string Save() => Prefix + JsonSerializer.Serialize(this);

	internal static HospitalProstheticPlan? For(IHospitalServiceRequest request)
	{
		var text = request.ProcedureParameters;
		if (text?.StartsWith(Prefix, StringComparison.Ordinal) != true) return null;

		try
		{
			var plan = JsonSerializer.Deserialize<HospitalProstheticPlan>(text.AsSpan(Prefix.Length));
			return plan is { FitterId: > 0, RoomId: > 0, ProcedureId: > 0, ItemId: > 0, PrototypeId: > 0,
					Revision: >= 0, TargetId: > 0, SeverId: > 0, BodyId: > 0, Site.Length: > 0, Device.Length: > 0 } &&
				plan.HospitalId == request.Hospital.Id && plan.PatientId == request.PatientId &&
				plan.ServiceId == request.Service.Id && plan.RoomId == request.OperatingTheatreRoomId
				? plan : null;
		}
		catch (JsonException)
		{
			return null;
		}
	}

	internal string Describe(IPerceiver voyeur) =>
		$"{Device.ColourName()} (item #{ItemId.ToString("F0", voyeur)}, {(Functional ? "functional" : "cosmetic")}) " +
		$"at the {Site.ColourName()}";

	internal static IEnumerable<InstallProstheticProcedure> Procedures(IHospitalService service) =>
		service.SurgicalProcedure is { } configured
			? configured is InstallProstheticProcedure fitting ? [fitting] : []
			: service.Hospital.Gameworld.SurgicalProcedures.OfType<InstallProstheticProcedure>().OrderBy(x => x.Name);

	private static IBodypart? VisibleSever(IBody body, IBodypart target) =>
		body.SeveredRoots.FirstOrDefault(x =>
			(x == target || x.CountsAs(target) || target.CountsAs(x)) && body.VisiblySeveredBodyparts.Contains(x));

	internal static HospitalProstheticPlan? Select(IHospitalService service, ICharacter patient,
		ICharacter fitter, IGameItem item, InstallProstheticProcedure procedure, IRoom room)
	{
		if (item.Id <= 0 || item.Prototype.Id <= 0 || item.Prototype.RevisionNumber < 0 ||
		    patient.Body.Id <= 0 || room.Id <= 0 || procedure.Id <= 0 ||
		    item.GetItemType<IProsthetic>() is not { TargetBodypart: { Id: > 0 } target } device ||
		    VisibleSever(patient.Body, target) is not { Id: > 0 } sever ||
		    !procedure.CanFit(fitter, patient, item, device, target))
		{
			return null;
		}

		return new HospitalProstheticPlan(service.Hospital.Id, service.Id,
			CharacterInstanceIdentityComparer.IdentityId(patient), patient.Body.Id,
			CharacterInstanceIdentityComparer.IdentityId(fitter), room.Id, procedure.Id,
			item.Id, item.Prototype.Id, item.Prototype.RevisionNumber, target.Id, sever.Id,
			device.Functional, item.HowSeen(fitter, colour: false), sever.FullDescription());
	}

	internal bool IsFitter(ICharacter actor) => CharacterInstanceIdentityComparer.IdentityId(actor) == FitterId;

	internal IGameItem? HeldDevice(ICharacter fitter) => IsFitter(fitter)
		? fitter.Body.HeldOrWieldedItems.FirstOrDefault(x => Matches(x) && InstallProstheticProcedure.HeldForFitting(fitter, x))
		: null;

	private bool Matches(IGameItem item) =>
		item.Id == ItemId && !item.Deleted && !item.Destroyed &&
		item.Prototype.Id == PrototypeId && item.Prototype.RevisionNumber == Revision &&
		item.GetItemType<IProsthetic>() is { } device && device.TargetBodypart?.Id == TargetId &&
		device.Functional == Functional && ReferenceEquals(device.Parent, item);

	internal bool CanContinue(ICharacter fitter, ICharacter patient, InstallProstheticProcedure procedure, IGameItem item) =>
		IsFitter(fitter) && CharacterInstanceIdentityComparer.IdentityId(patient) == PatientId &&
		patient.Body.Id == BodyId && patient.Location?.Id == RoomId && fitter.Location?.Id == RoomId &&
		fitter.ColocatedWith(patient) && !patient.State.IsDead() && !patient.State.IsInStatis() &&
		CharacterState.Able.HasFlag(fitter.State) && patient.Movement is null && fitter.Movement is null &&
		procedure.Id == ProcedureId && Matches(item) &&
		item.GetItemType<IProsthetic>() is { } device &&
		VisibleSever(patient.Body, device.TargetBodypart)?.Id == SeverId &&
		procedure.ValidSite(fitter, patient, item, device, device.TargetBodypart);

	internal bool IsAttached(ICharacter fitter, ICharacter patient, IGameItem item) =>
		Matches(item) && patient.Body.Id == BodyId && CharacterInstanceIdentityComparer.IdentityId(patient) == PatientId &&
		!patient.State.IsDead() && patient.Location?.Id == RoomId &&
		item.GetItemType<IProsthetic>() is { } device && device.InstalledBody == patient.Body &&
		patient.Body.Prosthetics.Contains(device, ReferenceEqualityComparer.Instance) &&
		patient.Body.SeveredRoots.Any(x => x.Id == SeverId) &&
		item.InInventoryOf == patient.Body && item.GetItemType<IHoldable>()?.HeldBy is null &&
		item.GetItemType<IWearable>()?.WornBy is null && item.GetItemType<IImplant>()?.InstalledBody is null &&
		item.GetItemType<IBeltable>()?.ConnectedTo is null &&
		!fitter.Body.HeldOrWieldedItems.Contains(item, ReferenceEqualityComparer.Instance) && item.ContainedIn is null &&
		ComponentItemTransfer.DirectLocationOf(item) is null;

	// A different worker can close a broken order, but cannot inherit the fitting.
	internal static string? DispatchFailure(IHospitalServiceRequest request)
	{
		if (!IsEncoded(request.ProcedureParameters) && !AppliesTo(request.Service)) return null;
		if (For(request) is not { } plan || !AppliesTo(request.Service))
		{
			return "The fitting has no valid record of its original device and treatment room. Staff must review the booking.";
		}

		if (plan.Started || request.Status == HospitalServiceRequestStatus.InProgress) return null;
		var fitter = request.Hospital.EmploymentContracts.FirstOrDefault(x =>
			x.Status == EmploymentStatus.Active && x.Authority.Contains(EmploymentAuthority.PerformMedicalServices) &&
			plan.IsFitter(x.Employee))?.Employee;
		if (fitter is null || plan.HeldDevice(fitter) is null)
		{
			return "The booked fitter is no longer available with the original prosthetic in hand.";
		}

		if (HospitalMedicalServiceRunner.ShouldUseTreatmentTheatre(request.Service)
			    ? !request.Hospital.OperatingTheatres.Any(x => x.Id == plan.RoomId)
			    : request.Patient?.Location?.Id != plan.RoomId)
		{
			return "The booked fitting room is no longer available for this patient.";
		}

		return null;
	}
}
