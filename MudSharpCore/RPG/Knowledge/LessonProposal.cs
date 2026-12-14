using MudSharp.Effects.Concrete;

using MudSharp.RPG.Checks;

namespace MudSharp.RPG.Knowledge;

public abstract class LessonProposal : Proposal
{
    private static readonly double[,] TeachLearnMatrix =
    {
        { 0, 0, 0, 0, 0, 0 },
        { 0, 0, 0, 0, 0, 1.0 },
        { 0, 0, 0, 0, 1.0, 1.2 },
        { 0, 0, 0, 1.0, 1.2, 1.4 },
        { 0, 0, 0, 1.2, 1.4, 1.6 },
        { 0, 0, 0, 1.4, 1.6, 1.9 }
    };

    public ICharacter Teacher { get; init; }
    public ICharacter Student { get; init; }

    protected virtual bool CanMeetForLesson()
    {
        if (Teacher.Location == null || !Teacher.ColocatedWith(Student) ||
            Teacher.State.IsInStatis() || Student.State.IsInStatis())
        {
            RefuseLesson("You must be together for the lesson.");
            return false;
        }

        if (!Teacher.State.IsConscious() || !Student.State.IsConscious() ||
            Teacher.Combat != null || Student.Combat != null ||
            Teacher.Movement != null || Student.Movement != null)
        {
            RefuseLesson("You both need to be conscious and free from movement or combat for the lesson.");
            return false;
        }

        return true;
    }

    protected bool TryGetLearningDifficulty(Difficulty baseDifficulty, out Difficulty difficulty,
        out ILearningFatigueEffect fatigue)
    {
        fatigue = Student.EffectsOfType<ILearningFatigueEffect>().FirstOrDefault();
        difficulty = baseDifficulty;
        if (fatigue?.BlockUntil > RuntimeClock.UtcNow)
        {
            RefuseLesson("The student is too fatigued for another lesson right now.");
            return false;
        }

        difficulty = difficulty.StageUp(fatigue?.FatigueDegrees ?? 0);
        if (difficulty == Difficulty.Impossible)
        {
            RefuseLesson("The lesson is too difficult for the student right now.");
            return false;
        }

        return true;
    }

    // Both participants receive this reason. Learning progress remains private.
    internal string RefusalReason { get; private protected set; } = string.Empty;

    protected void RefuseLesson(string reason)
    {
        RefusalReason = reason;
        Teacher.Send(reason);
        Student.Send(reason);
    }

    protected static double LessonCredit(Outcome teach, Outcome learn)
    {
        return teach is >= Outcome.MajorFail and <= Outcome.MajorPass &&
               learn is >= Outcome.MajorFail and <= Outcome.MajorPass
            ? TeachLearnMatrix[(int)teach - (int)Outcome.MajorFail, (int)learn - (int)Outcome.MajorFail]
            : 0.0;
    }

    public override void Reject(string message = "")
    {
        Teacher.Send("Your student has declined the lesson.");
        Student.Send("You decline the lesson.");
    }

    public override void Expire()
    {
        RefuseLesson("The offer of a lesson expired.");
    }

    protected void AddFatigue(ILearningFatigueEffect effect)
    {
        if (effect == null)
        {
            effect = new LearningFatigueEffect(Student, true, 1);
            Student.AddEffect(effect, TimeSpan.FromSeconds(LearningFatigueEffect.GetFatigueLength(1)));
        }
        else
        {
            effect.FatigueDegrees++;
            effect.BlockUntil = RuntimeClock.UtcNow + LearningFatigueEffect.GetBlockLength();
            effect.Changed = true;
            Student.Reschedule(effect,
                TimeSpan.FromSeconds(LearningFatigueEffect.GetFatigueLength(effect.FatigueDegrees)));
        }
    }
}
