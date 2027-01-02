using MudSharp.Body;
using MudSharp.Construction;
using MudSharp.GameItems.Inventory;
using MudSharp.Health;
using MudSharp.RPG.Checks;

namespace MudSharp.Effects.Concrete;

public class TendingWounds : BedsideCareAction, IAffectProximity
{
    public static TimeSpan EffectDuration => DurationFor(Futuremud.Games.First());

    internal static TimeSpan DurationFor(IFuturemud gameworld) =>
        TimeSpan.FromSeconds(Dice.Roll(gameworld.GetStaticConfiguration("TendingEffectDurationDiceExpression")));

    private readonly HashSet<(IWound Wound, TreatmentType Type)> _treatedWounds = new();

    #region Overrides of Effect

    public override string Describe(IPerceiver voyeur)
    {
        return $"Tending to the wounds of {TargetCharacter.HowSeen(voyeur)}.";
    }

    protected override string SpecificEffectType => "TendingWounds";

    #endregion

    protected override IInventoryPlanTemplate Template => Gameworld.TendInventoryPlanTemplate;

    public TendingWounds(ICharacter owner, ICharacter target, MudSharp.GameItems.IGameItem selected = null,
        bool accepted = false) : base(owner, target, selected, true, accepted)
    {
        WhyCannotMoveEmoteString = "@ cannot move because $0 $0|are|is tending to $1=0's wounds.";
        CancelEmoteString = "@ $0|stop|stops tending to $1=0's wounds.";
        LDescAddendum = "tending to $1=0's wounds";
        ActionDescription = "tending to $1=0's wounds";
        _blocks.Add("general");
        _blocks.Add("movement");
        BeginInventoryPlan();
    }

    public (bool Affects, Proximity Proximity) GetProximityFor(IPerceivable thing)
    {
        if (TargetCharacter == thing)
        {
            return (true, Proximity.Immediate);
        }

        return (false, Proximity.Unapproximable);
    }

	protected override void AdvanceCare()
	{
		var pending = Pending().ToList();
		if (!PrepareStep(pending.Count > 0)) return;
		if (pending.Count == 0)
		{
			FinishTending();
			return;
		}

		foreach (var (wound, type) in pending)
		{
			if (!SupportsSelection(type)) continue;
			var choice = Choose(wound, type);
			// With only an anti-inflammatory available a clinician can still
			// relieve pain. A hospital must honour the quoted applications.
			if (choice is null && HospitalRequestId is null && Selected is null) continue;
			var check = type == TreatmentType.AntiInflammatory ? CheckType.CleanWoundCheck : CheckType.TendWoundCheck;
			if (!Resolve(wound, type, check, choice)) return;
			_treatedWounds.Add((wound, type));

			var remaining = Pending().ToList();
			if (remaining.Count == 0)
			{
				FinishTending();
				return;
			}

			if (Selected is not null && !remaining.Any(x => SupportsSelection(x.Type))) break;
			if (Selected is null && HospitalRequestId is null && !remaining.Any(x =>
				    HeldSupplies.Any(item => BedsideSupplies.Supports(item, x.Type)) ||
				    CreateTreatmentPlan(BedsideSupplies.Template(Gameworld, x.Type), CharacterOwner, null)
					    .PlanIsFeasible() == InventoryPlanFeasibility.Feasible))
				break;

			CharacterOwner.OutputHandler.Handle(new EmoteOutput(new Emote(
				"@ continue|continues &0's medical efforts, as $1 still $1|have|has wounds that need attention.",
				CharacterOwner, CharacterOwner, TargetCharacter)));
			if (CheckContinuation()) CharacterOwner.Reschedule(this, DurationFor(Gameworld));
			return;
		}

		StopCare("You need suitable supplies to tend the remaining wounds.");
	}

	private IEnumerable<(IWound Wound, TreatmentType Type)> Pending()
	{
		var wounds = AccessibleWounds().ToList();
		foreach (var type in new[] { TreatmentType.Tend, TreatmentType.AntiInflammatory })
		{
			var next = wounds
				.Where(x => !_treatedWounds.Contains((x, type)))
				.Select(x => (Wound: x, Difficulty: x.CanBeTreated(type)))
				.Where(x => x.Difficulty != Difficulty.Impossible)
				.OrderByDescending(x => x.Wound.Severity)
				.ThenBy(x => x.Difficulty)
				.FirstOrDefault();
			if (next.Wound is not null) yield return (next.Wound, type);
		}
	}

	private void FinishTending()
	{
		CharacterOwner.OutputHandler.Handle(new EmoteOutput(new Emote(
			"@ have|has finished providing all of the wound care that $1=0's visible wounds currently need.",
			CharacterOwner, CharacterOwner, TargetCharacter)));
		FinishTreatment();
	}
}
