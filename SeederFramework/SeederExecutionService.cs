#nullable enable

using MudSharp.Database;
using System;
using System.Collections.Generic;

namespace DatabaseSeeder;

internal sealed record SeederExecutionResult(bool Success, string? Message, Exception? Exception)
{
	public static SeederExecutionResult Failed(Exception exception)
	{
		return new SeederExecutionResult(false, null, exception);
	}

	public static SeederExecutionResult Completed(string message)
	{
		return new SeederExecutionResult(true, message, null);
	}
}

internal static class SeederExecutionService
{
	internal static SeederExecutionResult Execute(
		FuturemudDatabaseContext context,
		IDatabaseSeeder seeder,
		IEnumerable<SeederQuestion> questions,
		IReadOnlyDictionary<string, string> answers,
		Version version)
	{
		try
		{
			using var anatomy = new SeederAnatomyGuard(context);
			var result = seeder.SeedData(context, answers);
			var persistedAnswers = seeder is ISeederAnswerNormalizer normalizer
				? normalizer.NormalizeAnswers(answers)
				: answers;
			SeederAnswerMemory.PersistAnswers(context, seeder, questions, persistedAnswers, version.ToString(), DateTime.UtcNow);
			context.SaveChanges();
			anatomy.Finish();
			return SeederExecutionResult.Completed(result);
		}
		catch (Exception exception)
		{
			context.Database.CurrentTransaction?.Rollback();
			context.ChangeTracker.Clear();
			if (exception is AnatomyReviewRequired review)
			{
				try
				{
					return SeederExecutionResult.Failed(new InvalidOperationException(SeederAnatomyProposal.Record(context, seeder.Name, review.Edits)));
				}
				catch (Exception recordingError)
				{
					return SeederExecutionResult.Failed(new InvalidOperationException("Anatomy changes were rolled back. Recording the review package failed.", recordingError));
				}
			}
			return SeederExecutionResult.Failed(exception);
		}
	}
}
