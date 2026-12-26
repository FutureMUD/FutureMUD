using MudSharp.Database;
using MudSharp.Framework.Save;

namespace MudSharp.RPG.ScriptedEvents;
#nullable enable
internal class ScriptedEventFreeTextQuestion : SaveableItem, IScriptedEventFreeTextQuestion
{
    private readonly IScriptedEvent _owner;

    public ScriptedEventFreeTextQuestion(Models.ScriptedEventFreeTextQuestion question, IFuturemud gameworld, IScriptedEvent owner)
    {
        Gameworld = gameworld;
        _owner = owner;
        _id = question.Id;
        _name = "Question";
        Question = question.Question;
        Answer = question.Answer;
        IsAnswered = question.IsAnswered || !string.IsNullOrEmpty(question.Answer);
        DisplayOrder = question.DisplayOrder;
    }

    public ScriptedEventFreeTextQuestion(IScriptedEvent owner, string question, int displayOrder = 0)
    {
        _owner = owner;
        Gameworld = owner.Gameworld;
        _name = "Question";
        Question = question;
        Answer = "";
        IsAnswered = false;
        DisplayOrder = displayOrder;
        using (new FMDB())
        {
            Models.ScriptedEventFreeTextQuestion dbitem = new()
            {
                Question = question,
                Answer = "",
                ScriptedEventId = owner.Id,
                DisplayOrder = displayOrder,
            };
            FMDB.Context.ScriptedEventFreeTextQuestions.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    public void Delete()
    {
        if (!_owner.CanEditStructure)
        {
            return;
        }

        Gameworld.SaveManager.Abort(this);
        if (_id != 0)
        {
            using (new FMDB())
            {
                Gameworld.SaveManager.Flush();
                Models.ScriptedEventFreeTextQuestion? dbitem = FMDB.Context.ScriptedEventFreeTextQuestions.Find(Id);
                if (dbitem != null)
                {
                    FMDB.Context.ScriptedEventFreeTextQuestions.Remove(dbitem);
                    FMDB.Context.SaveChanges();
                }
            }
        }
    }

    public override void Save()
    {
        Models.ScriptedEventFreeTextQuestion dbitem = FMDB.Context.ScriptedEventFreeTextQuestions.Find(Id)!;
        dbitem.Question = Question;
        dbitem.Answer = Answer;
        dbitem.IsAnswered = IsAnswered;
        dbitem.DisplayOrder = DisplayOrder;
        Changed = false;
    }

    public override string FrameworkItemType => "ScriptedEventFreeTextQuestion";
    public string Question { get; private set; }
    public string Answer { get; private set; }
    public bool IsAnswered { get; private set; }
    public int DisplayOrder { get; private set; }

	internal void AcceptPersistedText(string text)
	{
		Answer = text;
		IsAnswered = true;
	}

    public void SetAnswer(string answer)
    {
        Answer = answer;
        Changed = true;
    }

    public void SetIsAnswered(bool isAnswered)
    {
        IsAnswered = isAnswered;
        Changed = true;
    }

    public void SetDisplayOrder(int displayOrder)
    {
        if (!_owner.CanEditStructure)
        {
            throw new InvalidOperationException("A scripted event's question order cannot change after assignment or progress has begun.");
        }

        DisplayOrder = displayOrder;
        Changed = true;
    }

    public bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "question":
                return BuildingCommandQuestion(actor);
        }

        actor.OutputHandler.Send("The only valid option to use when editing free text questions is #3question#0.".SubstituteANSIColour());
        return false;
    }

    private bool BuildingCommandQuestion(ICharacter actor)
    {
        if (!_owner.CanEditStructure)
        {
            actor.OutputHandler.Send("This event's question sequence is locked after assignment or progress has begun.");
            return false;
        }

        actor.OutputHandler.Send($"Replacing:\n\n{Question.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength)}\n\nEnter the question in the editor below:");
        actor.EditorMode(QuestionPost, QuestionCancel, 1.0);
        return true;
    }

    private void QuestionCancel(IOutputHandler handler, object[] arg2)
    {
        handler.Send("You decide not to change the question.");
    }

    private void QuestionPost(string text, IOutputHandler handler, object[] arg3)
    {
        if (!_owner.CanEditStructure)
        {
            handler.Send("This event's question sequence is locked after assignment or progress has begun.");
            return;
        }

        Question = text;
        Changed = true;
        handler.Send("You change the question text.");
    }

    public string Show(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Question #{Id.ToString("N0", actor)}".GetLineWithTitle(actor, Telnet.Blue, Telnet.BoldWhite));
        sb.AppendLine();
        sb.AppendLine("Question:");
        sb.AppendLine();
        sb.AppendLine(Question.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength, "\t"));
        sb.AppendLine();
        sb.AppendLine("Answer:");
        sb.AppendLine();
        if (!string.IsNullOrWhiteSpace(Answer))
        {
            sb.AppendLine(Answer.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength, "\t"));
        }
        else
        {
            sb.AppendLine("\tNot Yet Answered".ColourError());
        }

        return sb.ToString();
    }
}
