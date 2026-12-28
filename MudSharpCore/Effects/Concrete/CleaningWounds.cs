using MudSharp.Body;
using MudSharp.Construction;
using MudSharp.Character;
using MudSharp.Economy;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Inventory;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.Health;
using MudSharp.RPG.Checks;

namespace MudSharp.Effects.Concrete;

public class CleaningWounds : WoundCareAction, IAffectProximity
{
    private static string _effectDurationDiceExpression;

    private static string EffectDurationDiceExpression =>
        _effectDurationDiceExpression ?? (_effectDurationDiceExpression = Futuremud.Games.First()
            .GetStaticConfiguration("CleanWoundsEffectDurationDiceExpression"));

    public static TimeSpan EffectDuration => TimeSpan.FromSeconds(Dice.Roll(EffectDurationDiceExpression));

    public bool UseItems { get; set; }

    private readonly HashSet<IWound> _hospitalCleaned = new();
    public WoundSeverity MinimumSeverity { get; set; }

    #region Overrides of Effect

    public override string Describe(IPerceiver voyeur)
    {
        return $"Cleaning the wounds of {TargetCharacter.HowSeen(voyeur)}.";
    }

    protected override string SpecificEffectType => "Cleaning";

    #endregion

    public CleaningWounds(ICharacter owner, ICharacter target, WoundSeverity severity, bool useItems) : base(owner, target)
    {
        WhyCannotMoveEmoteString = "@ cannot move because $0 $0|are|is cleaning $1=0's wounds.";
        CancelEmoteString = "@ $0|stop|stops cleaning $1=0's wounds.";
        LDescAddendum = "cleaning $1=0's wounds";
        ActionDescription = "cleaning $1=0's wounds";
        _blocks.Add("general");
        _blocks.Add("movement");
        UseItems = useItems;
        MinimumSeverity = severity;
        BeginInventoryPlan();
    }

    #region Overrides of TargetedBlockingDelayedAction

    /// <summary>
    ///     Fires when an effect is removed, including a matured scheduled effect
    /// </summary>
    public override void RemovalEffect()
    {
        OriginalInventoryPlan?.FinalisePlan();
        ReleaseEventHandlers();
    }

    #endregion

    private void CleanAntiseptic(IEnumerable<IWound> wounds, ITreatment treatmentItem, ICheck check)
    {
        List<IWound> antisepticWounds = wounds.Where(x => x.CanBeTreated(TreatmentType.Antiseptic) != Difficulty.Impossible)
                                     .ToList();
        // Use the limited antiseptic on a wound which cannot be cleaned
        // normally before using it on a wound that accepts either supply.
        IWound worstWound = (HospitalRequestId is null ? null : antisepticWounds
            .Where(x => x.CanBeTreated(TreatmentType.Clean) == Difficulty.Impossible)
            .FirstMax(x => x.Severity)) ?? antisepticWounds.FirstMax(x => x.Severity);
        if (worstWound is null)
        {
            CharacterOwner.OutputHandler.Send(new EmoteOutput(new Emote("@ $0|have|has no more wounds that can be treated with antiseptic, but still $0|have|has wounds that could benefit from regular cleaning.", TargetCharacter, TargetCharacter)));
            return;
        }
        worstWound.Treat(CharacterOwner, TreatmentType.Antiseptic, treatmentItem,
            check.Check(CharacterOwner, worstWound.CanBeTreated(TreatmentType.Antiseptic)), false);
        ReleaseDepletedSupply(treatmentItem);
        if (HospitalRequestId is not null)
        {
            _hospitalCleaned.Add(worstWound);
        }
    }

    private void CleanNormal(IEnumerable<IWound> wounds, ITreatment treatmentItem, ICheck check)
    {
        List<IWound> cleanWounds = wounds.Where(x => x.CanBeTreated(TreatmentType.Clean) != Difficulty.Impossible)
                                .ToList();
        IWound worstWound = cleanWounds.FirstMax(x => x.Severity);
        if (worstWound is null)
        {
            CharacterOwner.OutputHandler.Send(new EmoteOutput(new Emote("@ $0|have|has no more wounds that can benefit from cleaning, but still $0|have|has wounds that could benefit from antiseptic treatment.", TargetCharacter, TargetCharacter)));
            return;
        }
        worstWound.Treat(CharacterOwner, TreatmentType.Clean, treatmentItem,
            check.Check(CharacterOwner, worstWound.CanBeTreated(TreatmentType.Clean)), false);
        ReleaseDepletedSupply(treatmentItem);
        if (HospitalRequestId is not null)
        {
            _hospitalCleaned.Add(worstWound);
        }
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

    public static (bool Success, PeekCanCleanReason Reason) PeekCanClean(ICharacter ch, ICharacter tch, WoundSeverity severity, bool useItems, IHospital hospital = null)
    {
        List<IWound> wounds = tch
                     .VisibleWounds(ch, WoundExaminationType.Examination)
                     .Where(x => x.Severity >= severity)
                     .ToList();
        List<IWound> cleanWounds = wounds.Where(x => x.CanBeTreated(TreatmentType.Clean) != Difficulty.Impossible).ToList();
        List<IWound> antisepticWounds = wounds.Where(x => x.CanBeTreated(TreatmentType.Antiseptic) != Difficulty.Impossible)
                                     .ToList();

        if (!cleanWounds.Any() && !antisepticWounds.Any())
        {
            return (false, PeekCanCleanReason.NoWounds);
        }

        IInventoryPlan plan = useItems ?
            CreateTreatmentPlan(ch.Gameworld.CleanWoundInventoryPlanTemplate, ch, hospital ?? HospitalFor(ch, tch)) :
            null;
        ITreatment treatmentItem = null;
        if (plan?.PlanIsFeasible() == InventoryPlanFeasibility.Feasible)
        {
            treatmentItem = plan.PeekPlanResults()
                                .FirstOrDefault(x => x.OriginalReference?.ToString() == "treatment")
                                ?.PrimaryTarget?.GetItemType<ITreatment>();
        }

        if (treatmentItem?.IsTreatmentType(TreatmentType.Antiseptic) != true && !cleanWounds.Any() &&
            antisepticWounds.Any())
        {
            return (false, PeekCanCleanReason.AntisepticWoundsNoTreatment);
        }

        return (true, PeekCanCleanReason.CanClean);
    }

    private void BeginInventoryPlan()
    {
        if (!UseItems)
        {
            return;
        }

        OriginalInventoryPlan ??= CreateTreatmentPlan(Gameworld.CleanWoundInventoryPlanTemplate, CharacterOwner, TreatmentHospital);
        if (OriginalInventoryPlan.PlanIsFeasible() == InventoryPlanFeasibility.Feasible)
        {
            OriginalInventoryPlan.ExecuteWholePlan();
        }
    }

    private ITreatment GetTreatmentItem()
    {
        var treatments = HeldSupplies
                                      .SelectNotNull(x => x.GetItemType<ITreatment>())
                                      .ToList();
        return treatments.FirstOrDefault(x => x.IsTreatmentType(TreatmentType.Antiseptic)) ??
               treatments.FirstOrDefault(x => x.IsTreatmentType(TreatmentType.Clean));
    }

    public override void ExpireEffect()
    {
        if (!CharacterOwner.CanPerformManualAction(out var manualReason))
        {
            CharacterOwner.Send(manualReason);
            Owner.RemoveEffect(this, true);
            return;
        }

        List<IWound> wounds = TargetCharacter

                     .VisibleWounds(CharacterOwner, WoundExaminationType.Examination)
                     .Where(x =>
                         !_hospitalCleaned.Contains(x) && x.Severity >= MinimumSeverity &&
                         (x.CanBeTreated(TreatmentType.Clean) != Difficulty.Impossible ||
                         x.CanBeTreated(TreatmentType.Antiseptic) != Difficulty.Impossible)
                     )
                     .ToList();

        if (!wounds.Any())
        {
            CharacterOwner.OutputHandler.Handle(new EmoteOutput(new Emote(
                "@ have|has finished cleaning all of $1=0's visible wounds.", CharacterOwner, CharacterOwner,
                TargetCharacter)));
            FinishTreatment();
            return;
        }

        BeginInventoryPlan();

        ITreatment treatmentItem = UseItems ? GetTreatmentItem() : null;
        if (HospitalRequestId is not null)
        {
            var needsAntiseptic = wounds.Any(x => x.CanBeTreated(TreatmentType.Clean) == Difficulty.Impossible);
            treatmentItem = needsAntiseptic
                ? SelectPlannedSupply(TreatmentType.Antiseptic,
                    treatmentItem?.IsTreatmentType(TreatmentType.Antiseptic) == true ? treatmentItem : null)
                : SelectPlannedSupply(TreatmentType.Clean, treatmentItem);
        }

        if (HospitalRequestId is not null && treatmentItem is null)
        {
            Owner.RemoveEffect(this, true);
            return;
        }

        if (treatmentItem == null && wounds.All(x => x.CanBeTreated(TreatmentType.Clean) == Difficulty.Impossible))
        {
            CharacterOwner.OutputHandler.Handle(new EmoteOutput(new Emote("@ stop|stops cleaning $1=0's wounds.",
                CharacterOwner, CharacterOwner, TargetCharacter)));
            CharacterOwner.Send((CharacterInstanceIdentityComparer.SamePhysicalInstance(CharacterOwner, TargetCharacter)
                ? "You require antiseptics to clean your wounds any further."
                : "You require antiseptics to treat your patient any further.").Colour(Telnet.Yellow));
            Owner.RemoveEffect(this, true);
            return;
        }

        ICheck cleanCheck = Gameworld.GetCheck(CheckType.CleanWoundCheck);

        if (treatmentItem?.IsTreatmentType(TreatmentType.Antiseptic) == true)
        {
            CleanAntiseptic(wounds, treatmentItem, cleanCheck);
        }
        else
        {
            CleanNormal(wounds, treatmentItem, cleanCheck);
        }

        // A hospital cleaning phase includes one cleaning per eligible wound.
        // Do not turn a normal cleaning into a second, unquoted antiseptic pass.
        (bool canContinue, PeekCanCleanReason reason) = HospitalRequestId is not null &&
            wounds.All(x => _hospitalCleaned.Contains(x))
            ? (false, PeekCanCleanReason.NoWounds)
            : PeekCanClean(CharacterOwner, TargetCharacter, MinimumSeverity, UseItems, TreatmentHospital);
        if (canContinue)
        {
            CharacterOwner.OutputHandler.Handle(new EmoteOutput(new Emote(
                "@ continue|continues to clean $1=0's wounds.", CharacterOwner, CharacterOwner,
                TargetCharacter)));
            CharacterOwner.Reschedule(this, TimeSpan.FromSeconds(Dice.Roll(EffectDurationDiceExpression)));
            return;
        }

        if (reason == PeekCanCleanReason.AntisepticWoundsNoTreatment)
        {
            CharacterOwner.OutputHandler.Handle(new EmoteOutput(new Emote("@ stop|stops cleaning $1=0's wounds.",
                CharacterOwner, CharacterOwner, TargetCharacter)));
            CharacterOwner.Send((CharacterInstanceIdentityComparer.SamePhysicalInstance(CharacterOwner, TargetCharacter)
                ? "You require antiseptics to clean your wounds any further."
                : "You require antiseptics to treat your patient any further.").Colour(Telnet.Yellow));
            Owner.RemoveEffect(this, true);
            return;
        }

        CharacterOwner.OutputHandler.Handle(new EmoteOutput(new Emote(
            "@ have|has finished cleaning all of $1=0's visible wounds.", CharacterOwner, CharacterOwner,
            TargetCharacter)));
        FinishTreatment();
    }
}
