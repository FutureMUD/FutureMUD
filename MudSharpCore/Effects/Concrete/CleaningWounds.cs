using MudSharp.Body;
using MudSharp.Construction;
using MudSharp.Character;
using MudSharp.Economy;
using MudSharp.GameItems.Inventory;
using MudSharp.Health;
using MudSharp.RPG.Checks;

namespace MudSharp.Effects.Concrete;

public class CleaningWounds : BedsideCareAction, IAffectProximity
{
    public static TimeSpan EffectDuration => DurationFor(Futuremud.Games.First());

    internal static TimeSpan DurationFor(IFuturemud gameworld) =>
        TimeSpan.FromSeconds(Dice.Roll(gameworld.GetStaticConfiguration("CleanWoundsEffectDurationDiceExpression")));

    protected override IInventoryPlanTemplate Template => Gameworld.CleanWoundInventoryPlanTemplate;

    private readonly HashSet<IWound> _hospitalCleaned = new();
    public WoundSeverity MinimumSeverity { get; set; }

    #region Overrides of Effect

    public override string Describe(IPerceiver voyeur)
    {
        return $"Cleaning the wounds of {TargetCharacter.HowSeen(voyeur)}.";
    }

    protected override string SpecificEffectType => "Cleaning";

    #endregion

    public CleaningWounds(ICharacter owner, ICharacter target, WoundSeverity severity, bool useItems,
        MudSharp.GameItems.IGameItem selected = null, bool accepted = false) : base(owner, target, selected, useItems, accepted)
    {
        WhyCannotMoveEmoteString = "@ cannot move because $0 $0|are|is cleaning $1=0's wounds.";
        CancelEmoteString = "@ $0|stop|stops cleaning $1=0's wounds.";
        LDescAddendum = "cleaning $1=0's wounds";
        ActionDescription = "cleaning $1=0's wounds";
        _blocks.Add("general");
        _blocks.Add("movement");
        MinimumSeverity = severity;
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

    public enum PeekCanCleanReason
    {
        CanClean,
        NoWounds,
        AntisepticWoundsNoTreatment
    }

    public static (bool Success, PeekCanCleanReason Reason) PeekCanClean(ICharacter ch, ICharacter tch,
        WoundSeverity severity, bool useItems, IHospital hospital = null, MudSharp.GameItems.IGameItem selected = null)
    {
        var wounds = tch.VisibleWounds(ch, WoundExaminationType.Examination)
            .Where(x => x.Severity >= severity && BedsideSupplies.CanReachSite(tch.Body, x, selected)).ToList();
        if (wounds.Any(x => x.CanBeTreated(TreatmentType.Clean) != Difficulty.Impossible) &&
            (selected is null || BedsideSupplies.Components(selected).Any(x => x.IsTreatmentType(TreatmentType.Clean))))
            return (true, PeekCanCleanReason.CanClean);

        if (!wounds.Any(x => x.CanBeTreated(TreatmentType.Antiseptic) != Difficulty.Impossible))
            return (false, PeekCanCleanReason.NoWounds);

        var available = useItems && (selected is not null
            ? ch.Body.HeldOrWieldedItems.Contains(selected) &&
              BedsideSupplies.Components(selected).Any(x => x.IsTreatmentType(TreatmentType.Antiseptic))
            : CreateTreatmentPlan(BedsideSupplies.Template(ch.Gameworld, TreatmentType.Antiseptic),
                ch, hospital ?? HospitalFor(ch, tch)).PlanIsFeasible() == InventoryPlanFeasibility.Feasible);
        return available ? (true, PeekCanCleanReason.CanClean) : (false, PeekCanCleanReason.AntisepticWoundsNoTreatment);
    }

    private List<IWound> Pending() => AccessibleWounds()
        .Where(x => !_hospitalCleaned.Contains(x) && x.Severity >= MinimumSeverity)
        .Where(x => x.CanBeTreated(TreatmentType.Clean) != Difficulty.Impossible ||
                    x.CanBeTreated(TreatmentType.Antiseptic) != Difficulty.Impossible)
        .OrderByDescending(x => HospitalRequestId is not null && x.CanBeTreated(TreatmentType.Clean) == Difficulty.Impossible)
        .ThenByDescending(x => x.Severity).ToList();

    protected override void AdvanceCare()
    {
        var wounds = Pending();
        if (!PrepareStep(wounds.Count != 0)) return;
        if (wounds.Count == 0)
        {
            FinishCleaning();
            return;
        }

        foreach (var wound in wounds)
        {
            var cleanable = wound.CanBeTreated(TreatmentType.Clean) != Difficulty.Impossible;
            var reservation = cleanable ? TreatmentType.Clean : TreatmentType.Antiseptic;
            var choice = Choose(wound, TreatmentType.Antiseptic, reservation);
            var type = choice is null ? TreatmentType.Clean : TreatmentType.Antiseptic;
            if (choice is null)
            {
                if (!cleanable || !SupportsSelection(TreatmentType.Clean)) continue;
                choice = Choose(wound, TreatmentType.Clean);
            }

            if (!Resolve(wound, type, CheckType.CleanWoundCheck, choice, reservation)) return;
            // A hospital phase pays for one cleaning per wound, never a second antiseptic pass.
            if (HospitalRequestId is not null) _hospitalCleaned.Add(wound);
            if (Pending().Count == 0)
            {
                FinishCleaning();
                return;
            }

            var (canContinue, reason) = PeekCanClean(CharacterOwner, TargetCharacter, MinimumSeverity, UseItems,
                TreatmentHospital, Selected);
            if (canContinue)
            {
                CharacterOwner.OutputHandler.Handle(new EmoteOutput(new Emote(
                    "@ continue|continues to clean $1=0's wounds.", CharacterOwner, CharacterOwner, TargetCharacter)));
                if (CheckContinuation()) CharacterOwner.Reschedule(this, DurationFor(Gameworld));
                return;
            }

            if (reason == PeekCanCleanReason.NoWounds && Selected is null)
            {
                FinishCleaning();
                return;
            }
            break;
        }

        StopCare("You need suitable supplies to clean the remaining wounds any further.");
    }

    private void FinishCleaning()
    {
        CharacterOwner.OutputHandler.Handle(new EmoteOutput(new Emote(
            "@ have|has finished cleaning all of $1=0's visible wounds.", CharacterOwner, CharacterOwner,
            TargetCharacter)));
        FinishTreatment();
    }
}
