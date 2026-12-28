using MudSharp.Body;
using MudSharp.Construction;
using MudSharp.Form.Material;
using MudSharp.GameItems.Inventory;
using MudSharp.Health;
using MudSharp.RPG.Checks;

namespace MudSharp.Effects.Concrete;

public class BeingBound : Effect, IAffectProximity
{
    public IBodypart Bodypart { get; set; }
    public ICharacter Binder { get; init; }

    public BeingBound(IPerceivable owner, IFutureProg applicabilityProg = null) : base(owner, applicabilityProg)
    {
    }

    #region Overrides of Effect

    public override string Describe(IPerceiver voyeur)
    {
        return "Being Bound";
    }

    protected override string SpecificEffectType => "BeingBound";

    #endregion

    public (bool Affects, Proximity Proximity) GetProximityFor(IPerceivable thing)
    {
        if (Binder == thing)
        {
            return (true, Proximity.Immediate);
        }

        return (false, Proximity.Unapproximable);
    }
}

public class Binding : WoundCareAction, IAffectProximity
{
    public static TimeSpan EffectDuration => DurationFor(Futuremud.Games.First());

    internal static TimeSpan DurationFor(IFuturemud gameworld) =>
        TimeSpan.FromSeconds(Dice.Roll(gameworld.GetStaticConfiguration("BindingEffectDurationDiceExpression")));

    public BeingBound TargetEffect { get; set; }

    public (bool Affects, Proximity Proximity) GetProximityFor(IPerceivable thing)
    {
        if (TargetCharacter == thing)
        {
            return (true, Proximity.Immediate);
        }

        return (false, Proximity.Unapproximable);
    }

    #region Overrides of Effect

    public override string Describe(IPerceiver voyeur)
    {
        return $"Binding the wounds of {TargetCharacter.HowSeen(voyeur)}.";
    }

    protected override string SpecificEffectType => "Binding";

    #endregion

    public Binding(ICharacter owner, ICharacter target) : base(owner, target)
    {
        WhyCannotMoveEmoteString = "@ cannot move because $0 $0|are|is binding $1=0's wounds.";
        CancelEmoteString = "@ $0|stop|stops binding $1=0's wounds.";
        LDescAddendum = "binding $1=0's wounds";
        TargetEffect = new BeingBound(target) { Binder = owner };
        ActionDescription = "binding $1=0's wounds";
        _blocks.Add("general");
        _blocks.Add("movement");
        target.AddEffect(TargetEffect);
        BeginInventoryPlan();
        TargetEffect.Bodypart = TreatableWounds().FirstMax(x => x.Severity)?.Bodypart;
    }

    private List<IWound> TreatableWounds() =>
        TargetCharacter.VisibleWounds(CharacterOwner, WoundExaminationType.Examination)
                       .Where(x => x.BleedStatus == BleedStatus.Bleeding &&
                                   x.CanBeTreated(TreatmentType.Trauma) != Difficulty.Impossible)
                       .ToList();

    #region Overrides of TargetedBlockingDelayedAction

    /// <summary>
    ///     Fires when an effect is removed, including a matured scheduled effect
    /// </summary>
    public override void RemovalEffect()
    {
        OriginalInventoryPlan?.FinalisePlan();
        ReleaseEventHandlers();
        Target.RemoveEffect(TargetEffect);
    }

    #endregion

    private void BeginInventoryPlan()
    {
        OriginalInventoryPlan ??= CreateTreatmentPlan(Gameworld.BindInventoryPlanTemplate, CharacterOwner, TreatmentHospital);
        if (OriginalInventoryPlan.PlanIsFeasible() == InventoryPlanFeasibility.Feasible)
        {
            OriginalInventoryPlan.ExecuteWholePlan();
        }
    }

    protected virtual bool MayContinue() => true;

    private bool CheckContinuation()
    {
        if (MayContinue()) return true;
        Owner.RemoveEffect(this, true);
        return false;
    }

    public override void ExpireEffect()
    {
        if (!CharacterOwner.CanPerformManualAction(out var manualReason))
        {
            CharacterOwner.Send(manualReason);
            Owner.RemoveEffect(this, true);
            return;
        }

        var wounds = TreatableWounds();
        if (wounds.Count == 0)
        {
            FinishBinding();
            return;
        }

        BeginInventoryPlan();
        if (!CheckContinuation()) return;
        Difficulty maxDifficulty = wounds.Max(x => x.CanBeTreated(TreatmentType.Trauma));
        ITreatment treatmentItem =
            HeldSupplies.SelectNotNull(x => x.GetItemType<ITreatment>())
                          .Where(x => x.IsTreatmentType(TreatmentType.Trauma))
                          .FirstMin(x => x.GetTreatmentDifficulty(maxDifficulty));
        treatmentItem = SelectPlannedSupply(TreatmentType.Trauma, treatmentItem);

        if (HospitalRequestId is not null && treatmentItem is null)
        {
            Owner.RemoveEffect(this, true);
            return;
        }

        ICheck bindCheck = Gameworld.GetCheck(CheckType.BindWoundCheck);
        var worstWound = wounds.FirstMax(x => x.Severity);
        var outcome = bindCheck.Check(CharacterOwner, worstWound.CanBeTreated(TreatmentType.Trauma));
        if (!CheckContinuation()) return;
        worstWound.Treat(CharacterOwner, TreatmentType.Trauma, treatmentItem, outcome, false);
        ReleaseDepletedSupply(treatmentItem);
        if (!CheckContinuation()) return;

        wounds = TreatableWounds();
        if (wounds.Any())
        {
            CharacterOwner.OutputHandler.Handle(new EmoteOutput(new Emote(
                "@ continue|continues &0's medical efforts, as $1 $1|are|is still bleeding.", CharacterOwner,
                CharacterOwner, TargetCharacter)));
            if (!CheckContinuation()) return;
            CharacterOwner.Reschedule(this, DurationFor(Gameworld));
            TargetEffect.Bodypart = wounds.FirstMax(x => x.Severity).Bodypart;
            return;
        }

        FinishBinding();
    }

    private void FinishBinding()
    {
        var bleeding = TargetCharacter.VisibleWounds(CharacterOwner, WoundExaminationType.Examination)
                                      .Any(x => x.BleedStatus == BleedStatus.Bleeding);
        CharacterOwner.OutputHandler.Handle(new EmoteOutput(new Emote(bleeding
            ? "@ cannot bind any more of $1=0's visible bleeding wounds."
            : "@ have|has finished binding all of $1=0's visible bleeding wounds.", CharacterOwner, CharacterOwner,
            TargetCharacter)));
        FinishTreatment();
    }
}
