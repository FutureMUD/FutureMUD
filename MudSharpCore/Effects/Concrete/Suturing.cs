using MudSharp.Body;
using MudSharp.Construction;
using MudSharp.GameItems.Inventory;
using MudSharp.Health;
using MudSharp.RPG.Checks;

namespace MudSharp.Effects.Concrete;

public class Suturing : WoundCareAction, IAffectProximity
{
    private static string _effectDurationDiceExpression;

    private static string EffectDurationDiceExpression
    {
        get
        {
            if (_effectDurationDiceExpression == null)
            {
                _effectDurationDiceExpression = Futuremud.Games.First()
                                                         .GetStaticConfiguration(
                                                             "SuturingEffectDurationDiceExpression");
            }

            return _effectDurationDiceExpression;
        }
    }

    public static TimeSpan EffectDuration => TimeSpan.FromSeconds(Dice.Roll(EffectDurationDiceExpression));

    #region Overrides of Effect

    public override string Describe(IPerceiver voyeur)
    {
        return $"Suturing the wounds of {TargetCharacter.HowSeen(voyeur)}.";
    }

    protected override string SpecificEffectType => "Suturing";

    #endregion

    public Suturing(ICharacter owner, ICharacter target) : base(owner, target)
    {
        WhyCannotMoveEmoteString = "@ cannot move because $0 $0|are|is suturing $1=0's wounds.";
        CancelEmoteString = "@ $0|stop|stops suturing $1=0's wounds.";
        LDescAddendum = "suturing $1=0's wounds";
        ActionDescription = "suturing $1=0's wounds";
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

    private void BeginInventoryPlan()
    {
        OriginalInventoryPlan ??= CreateTreatmentPlan(Gameworld.SutureInventoryPlanTemplate, CharacterOwner, TreatmentHospital);
        if (OriginalInventoryPlan.PlanIsFeasible() == InventoryPlanFeasibility.Feasible)
        {
            OriginalInventoryPlan.ExecuteWholePlan();
        }
    }

    public override void ExpireEffect()
    {
        if (!CharacterOwner.CanPerformManualAction(out var manualReason))
        {
            CharacterOwner.Send(manualReason);
            Owner.RemoveEffect(this, true);
            return;
        }

        List<IWound> wounds = TargetCharacter.VisibleWounds(CharacterOwner, WoundExaminationType.Examination)
                                    .Where(x => x.BleedStatus == BleedStatus.TraumaControlled &&
                                                x.CanBeTreated(TreatmentType.Close) != Difficulty.Impossible)
                                    .ToList();
        if (!wounds.Any())
        {
            CharacterOwner.OutputHandler.Handle(new EmoteOutput(new Emote(
                "@ have|has finished suturing all of $1=0's visible wounds.", CharacterOwner, CharacterOwner,
                TargetCharacter)));
            FinishTreatment();
            return;
        }

        BeginInventoryPlan();
        Difficulty maxDifficulty = wounds.Select(x => x.CanBeTreated(TreatmentType.Close))
                                  .Where(x => x != Difficulty.Impossible)
                                  .DefaultIfEmpty()
                                  .Max();
        ITreatment treatmentItem =
            HeldSupplies.SelectNotNull(x => x.GetItemType<ITreatment>())
                          .Where(x => x.IsTreatmentType(TreatmentType.Close))
                          .FirstMin(x => x.GetTreatmentDifficulty(maxDifficulty));
        treatmentItem = SelectPlannedSupply(TreatmentType.Close, treatmentItem);

        if (treatmentItem == null)
        {
            CharacterOwner.OutputHandler.Handle(new EmoteOutput(new Emote(
                "@ stop|stops suturing $1=0's wounds because #0 no longer have|has the correct tools.", CharacterOwner,
                CharacterOwner, TargetCharacter)));
            Owner.RemoveEffect(this, true);
            return;
        }

        ICheck sutureCheck = Gameworld.GetCheck(CheckType.SutureWoundCheck);
        IWound worstWound =
            wounds.Where(x => x.CanBeTreated(TreatmentType.Close) != Difficulty.Impossible)
                  .FirstMax(x => x.Severity);
        worstWound.Treat(CharacterOwner, TreatmentType.Close, treatmentItem,
            sutureCheck.Check(CharacterOwner, worstWound.CanBeTreated(TreatmentType.Close)), false);
        ReleaseDepletedSupply(treatmentItem);

        if (TargetCharacter.VisibleWounds(CharacterOwner, WoundExaminationType.Examination)
                           .Any(x => x.BleedStatus == BleedStatus.TraumaControlled))
        {
            CharacterOwner.OutputHandler.Handle(new EmoteOutput(new Emote(
                "@ continue|continues &0's medical efforts, as $1 still $1|have|has wounds that need suturing.",
                CharacterOwner, CharacterOwner, TargetCharacter)));
            CharacterOwner.Reschedule(this, TimeSpan.FromSeconds(Dice.Roll(EffectDurationDiceExpression)));
            return;
        }

        CharacterOwner.OutputHandler.Handle(new EmoteOutput(new Emote(
            "@ have|has finished suturing all of $1=0's visible wounds.", CharacterOwner, CharacterOwner,
            TargetCharacter)));
        FinishTreatment();
    }
}
