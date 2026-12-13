#nullable enable
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Health;
using MudSharp.PerceptionEngine.Outputs;
using MudSharp.PerceptionEngine.Parsers;
using MudSharp.Planes;
using MudSharp.RPG.Checks;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	private static IEnumerable<NpcCapability> CareCapabilities()
	{
		yield return Native("check_health", "care",
			"Check yourself (self) or look for visible injuries on one nearby person. Only your own stamina is available. A clear view is not a diagnosis.",
			NpcToolEffect.Read, (v, a) => v.CheckHealth(a.Target), targets: v => v.CareTargets(false),
			fight: NpcFightAccess.Allowed, reconciles: name => name == "bind");
		yield return Native("bind", "care",
			"Bind visible bleeding on yourself (self) or a nearby person. This requests consent automatically when needed. Treatment takes time and can fail. Check the outcome later.",
			NpcToolEffect.World, (v, a) => v.Bind(a.Target), targets: v => v.CareTargets(true));
	}

	private sealed record Patient(ICharacter Character, IBody Body, bool Bleeding);
	private readonly Dictionary<string, Patient> _patients = new(StringComparer.Ordinal);

	private static WoundExaminationType Examination(ICharacter actor, ICharacter patient) =>
		ReferenceEquals(actor, patient) ? WoundExaminationType.Self :
			actor.Combat is null ? WoundExaminationType.Look : WoundExaminationType.Glance;

	private static bool VisibleBleeding(ICharacter actor, ICharacter patient) =>
		patient.VisibleWounds(actor, Examination(actor, patient)).Any(x => x.BleedStatus == BleedStatus.Bleeding);

	private static bool InReach(ICharacter actor, ICharacter patient) =>
		ReferenceEquals(actor, patient) ||
		actor.ColocatedWith(patient) && actor.CanSee(patient);

	private void ObserveCare()
	{
		void Consider(string handle, ICharacter patient)
		{
			if (patient.Body is not { } body || patient.State.IsDead() || patient.State.IsInStatis() || !InReach(_npc, patient)) return;
			_patients.Add(handle, new(patient, body, VisibleBleeding(_npc, patient)));
		}

		Consider("self", _npc);
		foreach (var target in _targets.Values.Where(x => x.Kind == "character"))
			Consider(target.Handle, (ICharacter)target.Entity);
	}

	private object CareView() => new
	{
		visible_bleeding = _patients.Where(x => x.Value.Bleeding).Select(x => x.Key).ToArray(),
		you_are_binding = _npc.AffectedBy<Binding>(),
		offered_care = _patients.Where(x => PendingOffer(_npc, x.Value.Character)).Select(x => x.Key).ToArray()
	};

	private static bool PendingOffer(ICharacter actor, ICharacter patient) =>
		patient.EffectsOfType<BindingOffer>().Any(x => ReferenceEquals(x.Medic, actor));

	private IEnumerable<string> CareTargets(bool bind)
	{
		if (bind && (!FreeToAct("bind", true) || !_npc.CanPerformManualAction(out _))) yield break;
		foreach (var (handle, seen) in _patients)
		{
			var patient = seen.Character;
			if (!ReferenceEquals(patient.Body, seen.Body) || patient.State.IsDead() || patient.State.IsInStatis() ||
			    !InReach(_npc, patient)) continue;
			if (bind && (!seen.Bleeding || !CanStartCare(_npc, patient) || PendingOffer(_npc, patient))) continue;
			yield return handle;
		}
	}

	private NpcToolOutcome CheckHealth(string handle)
	{
		var patient = _patients[handle].Character;
		var examination = Examination(_npc, patient);
		var visible = patient.VisibleWounds(_npc, examination).ToArray();
		var wounds = visible
			.Select(w => (Wound: w, Description: w.Describe(examination, Outcome.MajorPass)))
			.Where(x => !string.IsNullOrWhiteSpace(x.Description))
			.OrderByDescending(x => x.Wound.BleedStatus == BleedStatus.Bleeding)
			.Take(6)
			.Select(x => $"{Bound(x.Description)} on {Bound(x.Wound.Bodypart.FullDescription())}")
			.ToArray();
		var stamina = ReferenceEquals(patient, _npc) && _npc.Body.MaximumStamina > 0
			? $"Your stamina is {Math.Clamp(_npc.Body.CurrentStamina / _npc.Body.MaximumStamina, 0.0, 1.0):P0}. " : "";
		var bleeding = visible.Any(x => x.BleedStatus == BleedStatus.Bleeding) ? "You see bleeding. " : "You see no active bleeding. ";
		return NpcToolOutcome.Success(stamina + bleeding + (wounds.Length > 0
			? $"Visible injuries (sample): {string.Join(", ", wounds)}." : "You see no obvious injuries."));
	}

	private static bool CanStartCare(ICharacter actor, ICharacter patient) =>
		patient.Movement is null && patient.Combat is null && !patient.AffectedBy<BeingBound>() &&
		actor.CanInteractPlanar(patient, PlanarInteractionKind.Medical) &&
		patient.VisibleWounds(actor, Examination(actor, patient)).Any(w => w.BleedStatus == BleedStatus.Bleeding &&
			w.CanBeTreated(TreatmentType.Trauma) != Difficulty.Impossible);

	private NpcToolOutcome Bind(string handle)
	{
		var seen = _patients[handle];
		var patient = seen.Character;
		var care = new CareRequest(_npc, _observedBody, patient, seen.Body, _observedSite, _ai, _routine);
		if (!care.MayBegin()) return NpcToolOutcome.Refused("The circumstances for care have changed.");
		if (ReferenceEquals(patient, _npc) || patient.WillingToPermitMedicalIntervention(_npc))
			return care.Begin(false) ? NpcToolOutcome.Success("You began binding wounds. Treatment takes time and can be interrupted.")
				: NpcToolOutcome.Refused("You could not start binding wounds.");
		patient.AddEffect(new BindingOffer(care), TimeSpan.FromSeconds(30));
		_npc.OutputHandler.Handle(new EmoteOutput(new Emote("@ offer|offers to bind $0's wounds.", _npc, patient)));
		patient.Send($"Use {"accept bind".ColourCommand()} to allow care or {"decline bind".ColourCommand()} to decline.");
		return NpcToolOutcome.Pending("You offered care. The patient has 30 seconds to accept. Treatment has not started.");
	}

	// An offer and a running effect can outlive the provider turn. Retain no scene, provider or other targets.
	private sealed record CareRequest(ICharacter Medic, IBody MedicBody, ICharacter Patient, IBody PatientBody,
		SpatialLocation? Site, AIControlledAI Mind, bool Routine)
	{
		internal bool Current() => NpcAgentRuntime.MayUseEmbodiedTool(Medic, Mind, "bind", Routine) &&
			ReferenceEquals(Medic.Body, MedicBody) && ReferenceEquals(Patient.Body, PatientBody) &&
			Medic.Movement is null && Patient.Movement is null && Patient.Combat is null &&
			CommandExecutionAuthority.IsCurrent(Medic, false) &&
			(ReferenceEquals(Medic, Patient) || CommandExecutionAuthority.IsCurrent(Patient, false)) &&
			Site == RouteSpatialService.Instance.GetEffectiveLocation(Medic) && InReach(Medic, Patient) &&
			Medic.CanInteractPlanar(Patient, PlanarInteractionKind.Medical);

		internal bool MayBegin() => Current() && FreeToAct(Medic, "bind", true) &&
			Medic.CanPerformManualAction(out _) && CanStartCare(Medic, Patient);

		// Only a later response may supersede the original tool receipt. Do not wake
		// the actor or change their intention on the patient's behalf.
		internal void Report(string outcome)
		{
			if (Current()) NpcEmbodiedIntentEffect.For(Medic, Mind.Id)?.DeferredOutcome(outcome);
		}

		internal bool Begin(bool accepted)
		{
			using var operation = CommandExecutionScope.EnterIndependentPhysicalOperation(Medic, Current);
			if (!MayBegin() || (!accepted && !ReferenceEquals(Medic, Patient) &&
			    !Patient.WillingToPermitMedicalIntervention(Medic)) || !CommandExecutionScope.TryContinue(Medic)) return false;
			var action = new SupervisedBinding(this, accepted);
			if (!CommandExecutionScope.TryContinue(Medic))
			{
				action.RemovalEffect();
				return false;
			}
			Medic.AddEffect(action, Binding.DurationFor(Medic.Gameworld));
			if (Mind.UsesPlanning) NpcEmbodiedIntentEffect.For(Medic, Mind.Id)?.BeginActivity("bind", DateTime.UtcNow, action);
			if (accepted) Report("The patient accepted care and you began binding. Treatment is in progress.");
			Medic.OutputHandler.Handle(new EmoteOutput(new Emote("@ begin|begins tending to $0's bleeding wounds.", Medic, Patient)));
			return true;
		}
	}

	private sealed class BindingOffer(CareRequest request) : Accept(request.Patient,
		new GenericProposal(_ =>
		{
			if (!request.Begin(true)) request.Patient.Send("That offer of care is no longer possible.");
		}, _ =>
		{
			request.Patient.Send("You decline the offer of care.");
			request.Report("The patient declined your offer of care.");
		}, () =>
		{
			request.Patient.Send("The offer of care lapses.");
			request.Report("Your offer of care lapsed without a reply.");
		},
			"offering to bind your wounds", "bind", "care"))
	{
		internal ICharacter Medic { get; } = request.Medic;
	}

	private sealed class SupervisedBinding(CareRequest request, bool accepted) : Binding(request.Medic, request.Patient)
	{
		private bool _finished;

		private bool Authorised() => request.Current() && (accepted || ReferenceEquals(request.Patient, request.Medic) ||
			request.Patient.WillingToPermitMedicalIntervention(request.Medic));

		protected override bool MayContinue() => CommandExecutionScope.TryContinue(request.Medic);

		public override void ExpireEffect()
		{
			using var operation = CommandExecutionScope.EnterIndependentPhysicalOperation(request.Medic, Authorised);
			if (!MayContinue())
			{
				Owner.RemoveEffect(this, true);
				return;
			}

			_finished = true;
			base.ExpireEffect();
			_finished = false;
		}

		public override void RemovalEffect()
		{
			base.RemovalEffect();
			var complete = _finished && MayContinue() && !VisibleBleeding(request.Medic, request.Patient);
			var outcome = complete ? "Binding ended. You see no further bleeding." : "Binding stopped. Recheck the patient.";
			if (request.Mind.UsesPlanning)
				NpcEmbodiedIntentEffect.For(request.Medic, request.Mind.Id)?.EndActivity(this, outcome, !complete);
			else request.Report(outcome);
		}
	}
}
