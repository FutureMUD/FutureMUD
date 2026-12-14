using MudSharp.Economy;

#nullable enable

namespace MudSharp.Effects.Concrete;

public class HospitalTreatmentPermissionEffect : Effect, IEffectSubtype
{
	public HospitalTreatmentPermissionEffect(ICharacter owner, ICharacter medic, IHospitalServiceRequest request,
		IFutureProg? applicabilityProg = null) : base(owner, applicabilityProg)
	{
		Medic = medic;
		RequestId = request.Id;
		Hospital = request.Hospital;
	}

	public ICharacter Medic { get; }
	internal IHospital Hospital { get; }
	public long RequestId { get; }

	public override string Describe(IPerceiver voyeur)
	{
		return $"Permitting hospital treatment from {Medic.HowSeen(voyeur)} for request #{RequestId.ToString("N0", voyeur)}.";
	}

	protected override string SpecificEffectType => "HospitalTreatmentPermission";
}
