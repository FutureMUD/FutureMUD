#nullable enable

namespace MudSharp.RPG.ScriptedEvents;

internal static class ScriptedEventQuestionFlow
{
	public static IScriptedEventQuestion? ResolveNext(
		IReadOnlyList<IScriptedEventQuestion> questions,
		IScriptedEventQuestion current,
		IScriptedEventMultipleChoiceQuestionAnswer? chosenAnswer = null)
	{
		int currentIndex = FindQuestionIndex(questions, current);
		if (currentIndex < 0)
		{
			return null;
		}

		if (chosenAnswer is not null)
		{
			if (chosenAnswer.EndsEvent)
			{
				return null;
			}

			int branchIndex = chosenAnswer.NextMultipleChoiceQuestionId is long multipleChoiceId
				? FindQuestionIndex<IScriptedEventMultipleChoiceQuestion>(questions, multipleChoiceId)
				: chosenAnswer.NextFreeTextQuestionId is long freeTextId
					? FindQuestionIndex<IScriptedEventFreeTextQuestion>(questions, freeTextId)
					: -1;

			if (branchIndex > currentIndex)
			{
				return questions[branchIndex];
			}

			if (chosenAnswer.NextMultipleChoiceQuestionId.HasValue || chosenAnswer.NextFreeTextQuestionId.HasValue)
			{
				return null;
			}
		}

		return currentIndex + 1 < questions.Count ? questions[currentIndex + 1] : null;
	}

	public static bool ValidateBranchOrder(IReadOnlyList<IScriptedEventQuestion> questions, out string error)
	{
		for (int sourceIndex = 0; sourceIndex < questions.Count; sourceIndex++)
		{
			if (questions[sourceIndex] is not IScriptedEventMultipleChoiceQuestion question)
			{
				continue;
			}

			foreach (IScriptedEventMultipleChoiceQuestionAnswer answer in question.Answers)
			{
				int targetCount = (answer.NextMultipleChoiceQuestionId.HasValue ? 1 : 0) +
					(answer.NextFreeTextQuestionId.HasValue ? 1 : 0);
				if (targetCount > 1 || (answer.EndsEvent && targetCount > 0))
				{
					error = $"Answer #{answer.Id} has conflicting branch settings.";
					return false;
				}

				int targetIndex = answer.NextMultipleChoiceQuestionId is long multipleChoiceId
					? FindQuestionIndex<IScriptedEventMultipleChoiceQuestion>(questions, multipleChoiceId)
					: answer.NextFreeTextQuestionId is long freeTextId
						? FindQuestionIndex<IScriptedEventFreeTextQuestion>(questions, freeTextId)
						: -1;
				if (targetCount == 1 && targetIndex <= sourceIndex)
				{
					error = $"Answer #{answer.Id} must continue to a later question in this event.";
					return false;
				}
			}
		}

		error = string.Empty;
		return true;
	}

	private static int FindQuestionIndex(IReadOnlyList<IScriptedEventQuestion> questions, IScriptedEventQuestion current)
	{
		for (int i = 0; i < questions.Count; i++)
		{
			if (ReferenceEquals(questions[i], current))
			{
				return i;
			}
		}

		return -1;
	}

	private static int FindQuestionIndex<TQuestion>(IReadOnlyList<IScriptedEventQuestion> questions, long id)
		where TQuestion : IScriptedEventQuestion
	{
		for (int i = 0; i < questions.Count; i++)
		{
			if (questions[i] is TQuestion question && question.Id == id)
			{
				return i;
			}
		}

		return -1;
	}
}
