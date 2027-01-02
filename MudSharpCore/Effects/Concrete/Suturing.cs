using MudSharp.Body;
using MudSharp.Construction;
using MudSharp.GameItems.Inventory;
using MudSharp.Health;
using MudSharp.RPG.Checks;

namespace MudSharp.Effects.Concrete;

public class Suturing : BedsideCareAction, IAffectProximity
{
    public static TimeSpan EffectDuration => DurationFor(Futuremud.Games.First());

    internal static TimeSpan DurationFor(IFuturemud gameworld) =>
        TimeSpan.FromSeconds(Dice.Roll(gameworld.GetStaticConfiguration("SuturingEffectDurationDiceExpression")));

    #region Overrides of Effect

    public override string Describe(IPerceiver voyeur)
    {
        return $"Suturing the wounds of {TargetCharacter.HowSeen(voyeur)}.";
    }

    protected override string SpecificEffectType => "Suturing";

    #endregion

    protected override IInventoryPlanTemplate Template => Gameworld.SutureInventoryPlanTemplate;

    public Suturing(ICharacter owner, ICharacter target, MudSharp.GameItems.IGameItem selected = null,
        bool accepted = false) : base(owner, target, selected, true, accepted)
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

    protected override void AdvanceCare()
    {
        List<IWound> wounds = AccessibleWounds()
                                    .Where(x => x.BleedStatus == BleedStatus.TraumaControlled &&
                                                x.CanBeTreated(TreatmentType.Close) != Difficulty.Impossible)
                                    .ToList();
        if (!PrepareStep(wounds.Count != 0)) return;
        if (!wounds.Any())
        {
            CharacterOwner.OutputHandler.Handle(new EmoteOutput(new Emote(
                "@ have|has finished suturing all of $1=0's visible wounds.", CharacterOwner, CharacterOwner,
                TargetCharacter)));
            FinishTreatment();
            return;
        }

        var worstWound = wounds.FirstMax(x => x.Severity);
        if (!Resolve(worstWound, TreatmentType.Close, CheckType.SutureWoundCheck,
                Choose(worstWound, TreatmentType.Close))) return;

        if (AccessibleWounds()
                           .Any(x => x.BleedStatus == BleedStatus.TraumaControlled &&
                                     x.CanBeTreated(TreatmentType.Close) != Difficulty.Impossible))
        {
            if (!SupportsSelection(TreatmentType.Close))
            {
                StopCare("You need another suitable supply to suture the remaining wounds.");
                return;
            }

            CharacterOwner.OutputHandler.Handle(new EmoteOutput(new Emote(
                "@ continue|continues &0's medical efforts, as $1 still $1|have|has wounds that need suturing.",
                CharacterOwner, CharacterOwner, TargetCharacter)));
            if (CheckContinuation()) CharacterOwner.Reschedule(this, DurationFor(Gameworld));
            return;
        }

        CharacterOwner.OutputHandler.Handle(new EmoteOutput(new Emote(
            "@ have|has finished suturing all of $1=0's visible wounds.", CharacterOwner, CharacterOwner,
            TargetCharacter)));
        FinishTreatment();
    }
}
