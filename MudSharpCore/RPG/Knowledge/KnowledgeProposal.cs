using MudSharp.Effects.Concrete;
using MudSharp.RPG.Checks;

namespace MudSharp.RPG.Knowledge;

public class KnowledgeLessonProposal : LessonProposal, IProposal
{
    public KnowledgeLessonProposal(ICharacter teacher, ICharacter student, IKnowledge knowledge)
    {
        Teacher = teacher;
        Student = student;
        Knowledge = knowledge;
    }

    public IKnowledge Knowledge { get; set; }
    internal bool LessonHeld { get; private set; }

    #region IKeyworded Members

    public override IEnumerable<string> Keywords => new[] { "teach" };

    #endregion

    #region IProposal Members

    public override void Accept(string message = "")
    {
        LessonHeld = false;
        RefusalReason = string.Empty;
        if (!CanMeetForLesson())
        {
            return;
        }

		if (!Knowledge.Learnable.HasFlag(LearnableType.LearnableFromTeacher))
		{
			RefuseLesson("That knowledge cannot be taught.");
			return;
		}

		if (!Teacher.Knowledges.Contains(Knowledge) || PsychicSuppressionEffect.Suppresses(Student, "knowledge", Knowledge.Id))
		{
			RefuseLesson("The lesson cannot proceed while the required recollection is unavailable.");
			return;
		}

        if (Student.Knowledges.Contains(Knowledge))
        {
            RefuseLesson("The student already knows that subject.");
            return;
        }

        if (Knowledge.CanLearnProg?.ExecuteBool(Student, Knowledge) == false)
        {
            RefuseLesson("The student cannot learn that knowledge right now.");
            return;
        }

        if (!CanMeetForLesson() ||
            !TryGetLearningDifficulty(Knowledge.LearnDifficulty, out var learnDifficulty, out var fatigue))
        {
            return;
        }

        var teachOutcome = Teacher.Gameworld.GetCheck(CheckType.KnowledgeTeachCheck)
            .Check(Teacher, Knowledge.TeachDifficulty, Student);
        var learnOutcome = Student.Gameworld.GetCheck(CheckType.KnowledgeLearnCheck)
            .Check(Student, learnDifficulty, Teacher);
        if (!CanMeetForLesson())
        {
            return;
        }

        var credit = LessonCredit(teachOutcome.Outcome, learnOutcome.Outcome);

        LessonHeld = true;
        Teacher.OutputHandler.Handle(
            new EmoteOutput(new Emote($"@ teach|teaches $1 about {Knowledge.Name}.", Teacher, Teacher, Student),
                flags: OutputFlags.SuppressObscured));
        AddFatigue(fatigue);
        ICharacterKnowledge teacherKnowledge = Teacher.CharacterKnowledges.FirstOrDefault(x => x.Knowledge == Knowledge);
        teacherKnowledge?.TimesTaught += 1;

        if (credit <= 0)
        {
            Teacher.Send("You do not feel like your student learned much from your lesson.");
            Student.Send("You do not feel like you learned much from your teacher's lesson.");
        }
        else
        {
            IncreasedBranchChance effect = Student.EffectsOfType<IncreasedBranchChance>().FirstOrDefault();
            if (effect == null)
            {
                effect = new IncreasedBranchChance(Student);
                Student.AddEffect(effect);
            }

            if (effect.KnowledgeLesson(Knowledge, credit))
            {
                Student.AddKnowledge(new CharacterKnowledge(Student, Knowledge, $"Taught by {Teacher.Id}"));
                Student.Send($"You have successfully learned the {Knowledge.Name.Colour(Telnet.Green)} knowledge!");
                if (effect.BranchKnowledge(Knowledge))
                {
                    Student.RemoveEffect(effect);
                }
            }
            else
            {
                Student.Send(
                    "You feel like you learned something, but that you will require more lessons before you truly master the knowledge.");
            }
        }
    }

    public override string Describe(IPerceiver voyeur)
    {
        return
            $"{Teacher.HowSeen(voyeur)} is proposing to teach {Student.HowSeen(voyeur)} about the {Knowledge.Name} knowledge";
    }

    #endregion
}
