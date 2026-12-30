using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MudSharp.RPG.ScriptedEvents;
#nullable enable
public interface IScriptedEvent : IFrameworkItem, ISaveable, IEditableItem
{
    void Delete();
    ICharacter? Character { get; }
    IFutureProg? CharacterFilterProg { get; }
    bool IsReady { get; }
    bool IsFinished { get; }
    bool IsTemplate { get; }
    bool AssignOnChargen { get; }
    DateTime? ChargenAssignmentUntilUtc { get; }
    DateTime EarliestDate { get; }
	DateTime? BallotClosesUtc { get; }
    bool CanEditStructure { get; }
    long? CharacterId { get; }
    long? SourceTemplateId { get; }
    long? AudienceRoomId { get; }
    DateTime? AudienceRoomStartUtc { get; }
    DateTime? AudienceRoomEndUtc { get; }
    int AudienceAttendanceMode { get; }

    IEnumerable<IScriptedEventFreeTextQuestion> FreeTextQuestions { get; }
    IEnumerable<IScriptedEventMultipleChoiceQuestion> MultipleChoiceQuestions { get; }
    IEnumerable<IScriptedEventQuestion> Questions { get; }
    IScriptedEventQuestion? ResolveNext(IScriptedEventQuestion current, IScriptedEventMultipleChoiceQuestionAnswer? chosenAnswer = null);
    bool ValidateConfiguration(out string error);
    string PreviewAs(ICharacter target);
    bool AcknowledgeConsequence(int questionNumber, ICharacter staff, string reason);

    IScriptedEvent Assign(ICharacter actor);
    bool TryAssign(ICharacter actor, out IScriptedEvent? assignedEvent, out string? failure);
    IReadOnlyList<(long CharacterId, string Name, bool Eligible, string Reason)> PreviewRecipients();
    IScriptedEvent Clone();
	bool TryRecordChoice(long characterId, IScriptedEventMultipleChoiceQuestion question,
		IScriptedEventMultipleChoiceQuestionAnswer answer, DateTime now);
	bool TryRecordText(long characterId, IScriptedEventFreeTextQuestion question, string text, DateTime now);
    void SetFinished();
}

public interface IScriptedEventQuestion : IFrameworkItem
{
    string Question { get; }
    int DisplayOrder { get; }
    bool IsAnswered { get; }
}

public interface IScriptedEventFreeTextQuestion : IScriptedEventQuestion, ISaveable, IEditableItem
{
    void Delete();
    string Answer { get; }
    void SetAnswer(string answer);
    void SetDisplayOrder(int order);
    void SetIsAnswered(bool answered);
}

public interface IScriptedEventMultipleChoiceQuestion : IScriptedEventQuestion, ISaveable, IEditableItem
{
    bool CanEditStructure { get; }
    void Delete();
    IScriptedEventMultipleChoiceQuestionAnswer? ChosenAnswer { get; }
    IEnumerable<IScriptedEventMultipleChoiceQuestionAnswer> Answers { get; }
    int ConsequenceState { get; }
    void ChooseAnswer(IScriptedEventMultipleChoiceQuestionAnswer answer);
    void SetDisplayOrder(int order);
    void MarkConsequencePending();
    void MarkConsequenceCompleted();
    void MarkConsequenceUncertain();
}

public interface IScriptedEventMultipleChoiceQuestionAnswer : IFrameworkItem, ISaveable, IEditableItem
{
    void Delete();
    string DescriptionBeforeChoice { get; }
    string DescriptionAfterChoice { get; }
    IFutureProg? AnswerFilterProg { get; }
    IFutureProg? AfterChoiceProg { get; }
    long? NextMultipleChoiceQuestionId { get; }
    long? NextFreeTextQuestionId { get; }
    bool EndsEvent { get; }
    void SetBranch(IScriptedEventQuestion? nextQuestion, bool endsEvent);
}

