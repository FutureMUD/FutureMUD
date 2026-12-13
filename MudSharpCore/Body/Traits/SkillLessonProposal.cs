using MudSharp.Body.Traits.Subtypes;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Knowledge;

namespace MudSharp.Body.Traits;

public class SkillLessonProposal : LessonProposal
{
    public SkillLessonProposal(ICharacter teacher, ICharacter student, ISkillDefinition skill)
    {
        Teacher = teacher;
        Student = student;
        Skill = skill;
    }

    public ISkillDefinition Skill { get; set; }

    public override IEnumerable<string> Keywords => new[] { "skill", "teach" };

    public override void Accept(string message = "")
    {
        if (!CanMeetForLesson())
        {
            return;
        }

        if (!Teacher.HasTrait(Skill) || !Skill.CanTeach(Teacher))
        {
            RefuseLesson("The teacher can no longer teach that skill.");
            return;
        }

        if (!Skill.CanLearn(Student))
        {
            RefuseLesson("The student cannot learn that skill right now.");
            return;
        }

        var trait = Student.GetTrait(Skill);
        if (trait != null && Student.TraitValue(Skill) >= Teacher.TraitValue(Skill))
        {
            RefuseLesson("The student already knows this skill at least as well as the teacher.");
            return;
        }

        var ceiling = trait == null ? double.PositiveInfinity : Student.TraitMaxValue(trait);
        if (trait != null && (trait is TheoreticalSkill theory ? theory.TheoreticalValue : trait.RawValue) >= ceiling)
        {
            RefuseLesson("The student has reached their limit for this skill through lessons.");
            return;
        }

        if (!CanMeetForLesson() ||
            !TryGetLearningDifficulty(Skill.LearnDifficulty, out var learnDifficulty, out var fatigue))
        {
            return;
        }

        var teachOutcome = Teacher.Gameworld.GetCheck(CheckType.SkillTeachCheck)
            .Check(Teacher, Skill.TeachDifficulty, Skill, Student);
        var learnOutcome = Student.Gameworld.GetCheck(CheckType.SkillLearnCheck)
            .Check(Student, learnDifficulty, Skill, Teacher);
        if (!CanMeetForLesson())
        {
            return;
        }

        var credit = LessonCredit(teachOutcome.Outcome, learnOutcome.Outcome);

        Teacher.OutputHandler.Handle(
            new EmoteOutput(new Emote($"@ teach|teaches $1 about {Skill.Name}.", Teacher, Teacher, Student),
                flags: OutputFlags.SuppressObscured));
        AddFatigue(fatigue);

        if (credit <= 0)
        {
            Student.Send("You do not feel like you learned much from your teacher's lesson.");
            return;
        }

        // A configured learning check can branch the trait while the lesson resolves.
        trait = Student.GetTrait(Skill);
        if (trait == null)
        {
            var opening = Student.Gameworld.GetStaticDouble("BaseTeachSkillOpeningValue") * credit;
            if (!Student.AddTrait(Skill, opening))
            {
                Student.Send("You already know that skill.");
                return;
            }

            Student.Send($"You have successfully learned the {Skill.Name.Colour(Telnet.Green)} skill.");
            return;
        }

        var gain = Student.Gameworld.GetStaticDouble("BaseTeachSkillAmount") * credit;
        ceiling = Student.TraitMaxValue(trait);
        if (!double.IsFinite(gain) || gain <= 0.0)
        {
            Student.Send("The lesson did not improve your skill.");
            return;
        }

        bool gained;
        if (trait is TheoreticalSkill theoretical)
        {
            gained = theoretical.ApplyTheoryLesson(gain, ceiling);
        }
        else
        {
            using var write = CheckLearningScope.EnterTraitWrite(trait, Student);
            var oldValue = trait.RawValue;
            if (oldValue < ceiling)
            {
                trait.Value = Math.Min(oldValue + gain, ceiling);
            }

            gained = trait.RawValue > oldValue;
        }

        Student.Send(gained
            ? "You feel like you learned something from the lesson."
            : "The lesson did not improve your skill.");
    }

    public override string Describe(IPerceiver voyeur)
    {
        return
            $"{Teacher.HowSeen(voyeur)} is proposing to teach {Student.HowSeen(voyeur)} about the {Skill.Name} skill";
    }
}
