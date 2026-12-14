#nullable enable

namespace MudSharp.RPG.ScriptedEvents;

internal readonly record struct ScriptedEventQuestionPathResult(
    IScriptedEventQuestion? Question,
    bool BlockedByUncertainConsequence,
    bool Complete,
    bool Malformed);

internal static class ScriptedEventQuestionPath
{
    public static ScriptedEventQuestionPathResult FindFirstUnanswered(IScriptedEvent scriptedEvent)
    {
        return FindFrom(scriptedEvent, scriptedEvent.Questions.FirstOrDefault(), new HashSet<(bool IsMultipleChoice, long Id)>(), 0);
    }

    public static ScriptedEventQuestionPathResult FindNextUnanswered(
        IScriptedEvent scriptedEvent,
        IScriptedEventQuestion current)
    {
        IScriptedEventQuestion? next = scriptedEvent.ResolveNext(
            current,
            (current as IScriptedEventMultipleChoiceQuestion)?.ChosenAnswer);
        return InvalidTarget(current, next) ? new(null, false, false, true) :
            FindFrom(scriptedEvent, next, [Key(current)], 1);
    }

    private static ScriptedEventQuestionPathResult FindFrom(
        IScriptedEvent scriptedEvent,
        IScriptedEventQuestion? question,
        HashSet<(bool IsMultipleChoice, long Id)> visited,
        int traversed)
    {
        while (question is not null && visited.Add(Key(question)))
        {
            traversed++;
            if (question is IScriptedEventMultipleChoiceQuestion multipleChoice &&
                multipleChoice.ChosenAnswer is not null && multipleChoice.ConsequenceState == 1)
            {
                return new ScriptedEventQuestionPathResult(null, true, false, false);
            }

            if (!question.IsAnswered)
            {
                return new ScriptedEventQuestionPathResult(question, false, false, false);
            }

            var previous = question;
            question = scriptedEvent.ResolveNext(
                question,
                (question as IScriptedEventMultipleChoiceQuestion)?.ChosenAnswer);
            if (InvalidTarget(previous, question)) return new(null, false, false, true);
        }

        if (question is not null)
        {
            return new ScriptedEventQuestionPathResult(null, false, false, true);
        }

        return new ScriptedEventQuestionPathResult(null, false, traversed > 0, false);
    }

    private static bool InvalidTarget(IScriptedEventQuestion question, IScriptedEventQuestion? next)
    {
        var answer = (question as IScriptedEventMultipleChoiceQuestion)?.ChosenAnswer;
        return next is null && answer is not null &&
               (answer.NextMultipleChoiceQuestionId.HasValue || answer.NextFreeTextQuestionId.HasValue);
    }

    private static (bool IsMultipleChoice, long Id) Key(IScriptedEventQuestion question)
    {
        return (question is IScriptedEventMultipleChoiceQuestion, question.Id);
    }
}
