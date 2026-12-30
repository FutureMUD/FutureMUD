#nullable enable

using MudSharp.RPG.Stories;
using MudSharp.Server;

namespace MudSharp.RPG.ScriptedEvents;

internal enum ScriptedEventSubmission
{
	Accepted,
	Changed,
	Stale,
	Uncertain
}

/// <summary>
/// Both transports call this on the game thread. A prompt is a view of an assignment,
/// never authority to apply it. Claim the answer durably before running its consequence.
/// </summary>
internal static class ScriptedEventSession
{
	internal const string StaleMessage = "This question changed, closed or was already answered. Open the event again for its current state.";
	internal const string UncertainMessage = "The event could not continue safely. Staff must acknowledge the uncertain outcome before it can resume.";

	internal static string BallotExplanation(IScriptedEvent assignment) =>
		assignment is ScriptedEvent concrete && StoryDefinition.IsOpinionBallot(concrete.StoryArcId)
			? "This records your opinion. There is no winning answer."
			: "Ties favour the first listed of the leading options. If nobody expresses a preference, the caretaker response applies.";

	private static bool Current(IScriptedEvent assignment, ICharacter character, IScriptedEventQuestion question,
		DateTime now) =>
		ScriptedEventAvailability.IsDue(assignment, CharacterInstanceIdentityComparer.IdentityId(character), now) &&
		!question.IsAnswered &&
		ReferenceEquals(ScriptedEventQuestionPath.FindFirstUnanswered(assignment).Question, question);

	internal static bool SubmitText(IScriptedEvent assignment, ICharacter character,
		IScriptedEventFreeTextQuestion question, string text, DateTime now) =>
		Current(assignment, character, question, now) && assignment.BallotClosesUtc is null &&
		assignment.TryRecordText(CharacterInstanceIdentityComparer.IdentityId(character), question, text, now);

	internal static ScriptedEventSubmission SubmitChoice(IScriptedEvent assignment, ICharacter character,
		IScriptedEventMultipleChoiceQuestion question, IReadOnlyList<IScriptedEventMultipleChoiceQuestionAnswer> shown,
		int number, DateTime now)
	{
		if (number < 1 || number > shown.Count || !Current(assignment, character, question, now))
		{
			return ScriptedEventSubmission.Stale;
		}

		if (!shown.SequenceEqual(GetEligibleAnswers(question, character, assignment.Id)))
		{
			return ScriptedEventSubmission.Changed;
		}

		var answer = shown[number - 1];
		if (!assignment.TryRecordChoice(CharacterInstanceIdentityComparer.IdentityId(character), question, answer, now))
		{
			return ScriptedEventSubmission.Stale;
		}

		if (assignment.BallotClosesUtc.HasValue)
		{
			assignment.SetFinished();
			return ScriptedEventSubmission.Accepted;
		}

		if (answer.AfterChoiceProg is not { } prog)
		{
			return ScriptedEventSubmission.Accepted;
		}

		var world = character.Gameworld;
		try
		{
			if (!FutureProg.WorldProgCallback.TryExecute(world,
				    Framework.Diagnostics.RuntimeProgCallback.ScriptedEventConsequence, prog, out _, character))
			{
				throw new InvalidOperationException("The scripted-event consequence prog failed or exceeded its execution budget.");
			}

			question.MarkConsequenceCompleted();
			world.SaveManager.Flush();
			return ScriptedEventSubmission.Accepted;
		}
		catch (Exception exception)
		{
			ExceptionReporter.Annotate(exception,
				("Operation", () => "Scripted event on-choice prog"),
				("EntityId", () => assignment.Id),
				("EntityType", () => "ScriptedEvent"),
				("DefinitionId", () => prog.Id));
			ExceptionReporter.WriteFallback(Console.Error,
				ExceptionReporter.Format(exception, "Scripted event on-choice prog", false));
			question.MarkConsequenceUncertain();
			world.SaveManager.Flush();
			return ScriptedEventSubmission.Uncertain;
		}
	}

	internal static List<IScriptedEventMultipleChoiceQuestionAnswer> GetEligibleAnswers(
		IScriptedEventMultipleChoiceQuestion question,
		ICharacter character,
		long eventId)
	{
		return question.Answers
			.Where(answer => IsAnswerEligible(answer, character, eventId))
			.ToList();
	}

	private static bool IsAnswerEligible(
		IScriptedEventMultipleChoiceQuestionAnswer answer,
		ICharacter character,
		long eventId)
	{
		if (answer.AnswerFilterProg is not { } filter)
		{
			return true;
		}

		try
		{
			if (!FutureProg.WorldProgCallback.TryExecute(character.Gameworld,
					Framework.Diagnostics.RuntimeProgCallback.ScriptedEventAnswerFilter, filter, out var result, character))
			{
				return false;
			}

			return result switch
			{
				bool permitted => permitted,
				_ => false
			};
		}
		catch (Exception exception)
		{
			ExceptionReporter.Annotate(exception,
				("Operation", () => "Scripted event answer filter"),
				("EntityId", () => eventId),
				("EntityType", () => "ScriptedEvent"),
				("DefinitionId", () => filter.Id));
			ExceptionReporter.WriteFallback(Console.Error,
				ExceptionReporter.Format(exception, "Scripted event answer filter", false));
			return false;
		}
	}
}
