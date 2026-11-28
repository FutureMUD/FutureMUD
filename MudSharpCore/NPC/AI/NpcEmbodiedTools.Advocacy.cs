#nullable enable

using MudSharp.Accounts;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.RPG.Law;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	private sealed record AdvocateTarget(OnTrial Trial, ICrime Charge, TrialPhase Phase, bool Defence);
	private readonly Dictionary<string, AdvocateTarget> _advocateTargets = new(StringComparer.Ordinal);

	private static bool AdvocateTool(string name) => name is "advocate_case" or "advocate_argue";

	internal static bool? SeatedSide(ICharacter advocate, OnTrial trial)
	{
		if (!trial.ManualTrial || advocate is not INPC || advocate.PermissionLevel != PermissionLevel.NPC ||
		    advocate.CharacterController is not null and not NPCController ||
		    !advocate.IsPrimaryInstance || !trial.CharacterOwner.IsPrimaryInstance || !advocate.State.IsAble() ||
		    advocate.Combat is not null || advocate.Movement is not null || advocate.Location is null ||
		    advocate.Location != trial.LegalAuthority.CourtLocation || !advocate.ColocatedWith(trial.CharacterOwner) ||
		    !advocate.CanSee(trial.CharacterOwner)) return null;
		if (ReferenceEquals(advocate, trial.Defender)) return true;
		if (ReferenceEquals(advocate, trial.Prosecutor)) return false;
		return null;
	}

	internal static AIControlledAI? AdvocateController(ICharacter? actor, OnTrial trial)
	{
		if (actor is not INPC npc || !npc.AIs.OfType<AIControlledAI>().Any(ai => ai.EmbodiedTools.Contains("advocate_argue")) ||
		    SeatedSide(actor, trial) is null) return null;
		return npc.AIs.OfType<AIControlledAI>().FirstOrDefault(ai => ai.EmbodiedTools.Contains("advocate_case") &&
			NpcAgentRuntime.MayUseEmbodiedTool(npc, ai, "advocate_argue", false) &&
			HasAdvocacyWake(ai));
	}

	internal static bool HasAdvocacyWake(AIControlledAI ai) => !ai.ThinkingEnabled ||
		(ai.Thinking.Route("court") == "reasoning" || ai.WakeInterval > TimeSpan.Zero && ai.Thinking.Route("periodic") == "reasoning") &&
		ai.Thinking.Level("reasoning", NpcAgentRuntime.WorldPolicy(ai.Gameworld), ai.Tier).Enabled;

	private static void WakeAdvocate(ICharacter? actor, OnTrial trial, string cue)
	{
		if (actor is not null && AdvocateController(actor, trial) is { } ai)
			NpcAgentRuntime.Wake(ai, actor, "court", cue: cue);
	}

	internal bool HasAdvocacy => _advocateTargets.Count > 0;

	private void ObserveAdvocacy()
	{
		if (_routine || !Grants("advocate_case") || !CanControlHere()) return;
		foreach (var defendant in _npc.Location.CharactersInImmediateVicinity(_npc))
		foreach (var trial in defendant.EffectsOfType<OnTrial>())
		{
			if (SeatedSide(_npc, trial) is not { } defence) continue;
			var charges = trial.Crimes.Where(c => c.IsKnownCrime && !c.HasBeenFinalised)
				.OrderBy(c => Presented(trial, c, defence)).Take(12).Select(charge =>
				{
					var handle = $"{_scope}-a{_advocateTargets.Count + 1}";
					_advocateTargets.Add(handle, new(trial, charge, trial.Phase, defence));
					return new { handle, number = trial.ChargeNumber(charge), charge = charge.Name,
						plea = trial.HasPleaBeenEntered(charge) ? (trial.Pleas[charge] ? "guilty" : "not guilty") : "no plea recorded",
						your_submission_heard = Presented(trial, charge, defence) };
				}).ToArray();
			_courtView.Add(new { your_side = defence ? "defence" : "prosecution", stage = trial.Phase.DescribeEnum(true),
				defendant = defendant.HowSeen(_npc, colour: false), jurisdiction = trial.LegalAuthority.Name, charges });
		}
	}

	private static bool Presented(OnTrial trial, ICrime crime, bool defence) => defence
		? trial.HasDefenseArgumentBeenPresented(crime) : trial.HasProsecutionArgumentBeenPresented(crime);

	private IEnumerable<string> AdvocateChoices(string tool) => _advocateTargets.Where(pair => tool == "advocate_case" || HasAdvocacyWake(_ai) &&
		pair.Value.Phase.In(TrialPhase.Case, TrialPhase.ClosingArguments) &&
		!Presented(pair.Value.Trial, pair.Value.Charge, pair.Value.Defence)).Select(pair => pair.Key);

	private NpcToolOutcome AdvocateAction(string tool, string handle, string argument)
	{
		if (!Grants("advocate_case") || !NpcAgentRuntime.MayUseEmbodiedTool(_npc, _ai, tool, false) ||
		    !CommandExecutionAuthority.IsCurrent(_npc, false) || !_advocateTargets.TryGetValue(handle, out var target))
			return NpcToolOutcome.Refused("That charge is unavailable to you.");
		var (trial, charge, phase, defence) = target;
		var defendant = trial.CharacterOwner;
		if (SeatedSide(_npc, trial) != defence || trial.Phase != phase || !CommandExecutionAuthority.IsCurrent(defendant, false) ||
		    !defendant.EffectsOfType<OnTrial>().Contains(trial) || !trial.Crimes.Contains(charge) ||
		    charge.HasBeenFinalised || !charge.IsKnownCrime || charge.CriminalId != defendant.Id ||
		    charge.LegalAuthority != trial.LegalAuthority || !trial.LegalAuthority.KnownCrimesForIndividual(defendant).Contains(charge))
			return NpcToolOutcome.Refused("Your seat, the charge or the hearing has changed.");
		if (tool == "advocate_case") return NpcToolOutcome.Success(CaseFile(trial, charge, _npc, includeAssessment: false));
		var result = trial.SubmitAdvocacy(_npc, charge, defence, argument.RawText().Trim());
		if (result is null) return NpcToolOutcome.Refused("Submit one brief public argument on an unheard charge while your side has the floor.");
		if (defendant is MudSharp.Character.Character character) StageCourtChanges = character.StageCourtPresence;
		return NpcToolOutcome.Success($"Your submission on charge {trial.ChargeNumber(charge)} was heard. {OnTrial.DescribeArgument(result).RawText()}");
	}
}
