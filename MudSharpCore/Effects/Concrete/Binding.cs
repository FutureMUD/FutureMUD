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

public class Binding : BedsideCareAction, IAffectProximity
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

    protected override IInventoryPlanTemplate Template => Gameworld.BindInventoryPlanTemplate;

    public Binding(ICharacter owner, ICharacter target, MudSharp.GameItems.IGameItem selected = null,
        bool useItems = true, bool accepted = false) : base(owner, target, selected, useItems, accepted)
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
        AccessibleWounds()
                       .Where(x => x.BleedStatus == BleedStatus.Bleeding &&
                                   x.CanBeTreated(TreatmentType.Trauma) != Difficulty.Impossible)
                       .ToList();

    #region Overrides of TargetedBlockingDelayedAction

    /// <summary>
    ///     Fires when an effect is removed, including a matured scheduled effect
    /// </summary>
    public override void RemovalEffect()
    {
        base.RemovalEffect();
        Target.RemoveEffect(TargetEffect);
    }

    #endregion

    protected override void AdvanceCare()
    {
        var wounds = TreatableWounds();
        if (!PrepareStep(wounds.Count != 0)) return;
        if (wounds.Count == 0)
        {
            FinishBinding();
            return;
        }

        var worstWound = wounds.FirstMax(x => x.Severity);
        if (!Resolve(worstWound, TreatmentType.Trauma, CheckType.BindWoundCheck,
                Choose(worstWound, TreatmentType.Trauma))) return;

        wounds = TreatableWounds();
        if (wounds.Any())
        {
            if (!SupportsSelection(TreatmentType.Trauma))
            {
                StopCare("You need another suitable supply to bind the remaining wounds.");
                return;
            }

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
