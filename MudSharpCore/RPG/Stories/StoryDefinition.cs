#nullable enable

using System.Text.Json;
using MudSharp.Database;
using MudSharp.Models;
using MudSharp.RPG.ScriptedEvents;

namespace MudSharp.RPG.Stories;

internal sealed record StoryOption(string Key, string Before, string After, int WorkMinutes);

internal sealed record StoryDefinition(long TemplateId, string Name, string Question, long? Electorate,
	int VoteMinutes, int CaretakerMinutes, StoryOption[] Options, long? Gate, long? Resolve, long? Effect,
	int[] Developments, bool Weighted = false, Dictionary<long, int>? Weights = null,
	bool Opinion = false, int PreludeMinutes = 0)
{
	internal const string Abstain = "abstain";
	internal const string Caretaker = "caretaker";
	internal const string OpinionOutcome = "opinion";

	internal static bool IsOpinionBallot(long? arcId)
	{
		if (arcId is not { } id) return false;
		using (new FMDB())
		{
			var arc = FMDB.Context.StoryArcs.Find(id);
			return arc is not null && Read(arc).Opinion;
		}
	}

	internal static StoryDefinition Read(StoryArc arc) =>
		JsonSerializer.Deserialize<StoryDefinition>(arc.Definition) ??
		throw new InvalidOperationException("Missing story definition.");

	internal static StoryDefinition Capture(IScriptedEvent template, int voteMinutes, int caretakerMinutes,
		IReadOnlyList<(string Key, int Minutes)> choices, long? gate, long? resolve, long? effect, int[] developments)
	{
		if (!template.IsTemplate || template.AssignOnChargen || template.AudienceRoomId.HasValue ||
		    template.AudienceAttendanceMode != 0 || template.Questions.Count() != 1 ||
		    template.Questions.First() is not IScriptedEventMultipleChoiceQuestion question)
		{
			throw new InvalidOperationException("Use a dedicated template with one multiple-choice question and no attendance or chargen assignment.");
		}

		var answers = question.Answers.ToArray();
		if (answers.Length < 2 || answers.Length != choices.Count)
		{
			throw new InvalidOperationException("Supply one key and duration for each answer, with at least two answers.");
		}

		if (answers.Any(x => x.AfterChoiceProg is not null ||
		                     x.AnswerFilterProg is { } filter && filter.Id != template.Gameworld.AlwaysTrueProg.Id))
		{
			throw new InvalidOperationException("Remove answer consequences and conditional answers. Set the electorate on the template.");
		}

		var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { Abstain, Caretaker };
		foreach (var (key, duration) in choices)
		{
			if (key.Length is 0 or > 64 || key.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not '_' and not '-') ||
			    !keys.Add(key) || !ValidMinutes(duration))
			{
				throw new InvalidOperationException("Supply unique short option keys and positive work durations. Abstain and caretaker are reserved.");
			}
		}

		if (!ValidMinutes(voteMinutes) || !ValidMinutes(caretakerMinutes) ||
		    !developments.SequenceEqual(developments.Distinct().Order()) ||
		    developments.Any(x => x <= 0 || x >= choices.Max(y => y.Minutes)) ||
		    developments.Length > 0 && effect is null)
		{
			throw new InvalidOperationException("Use durations of 1 to 525600 minutes. Developments require an effect and increasing offsets within the longest undertaking.");
		}

		return new StoryDefinition(template.Id, template.Name, question.Question, template.CharacterFilterProg?.Id,
			voteMinutes, caretakerMinutes, answers.Select((answer, i) => new StoryOption(choices[i].Key,
				answer.DescriptionBeforeChoice, answer.DescriptionAfterChoice, choices[i].Minutes)).ToArray(),
			gate, resolve, effect, developments);
	}

	private static bool ValidMinutes(int minutes) => minutes is > 0 and <= 525600;

	internal int Duration(string winner) => winner == Caretaker
		? CaretakerMinutes
		: Options.Single(x => x.Key == winner).WorkMinutes;

	internal (string Winner, Dictionary<string, long> Counts) CountVotes(IEnumerable<(long? CharacterId, string? Option)> votes)
	{
		var counts = Options.ToDictionary(x => x.Key, _ => 0L);
		counts.Add(Abstain, 0);
		foreach (var (characterId, vote) in votes)
		{
			if (vote is null || !counts.ContainsKey(vote))
			{
				throw new InvalidOperationException("A saved vote does not match the frozen ballot.");
			}

			var weight = 1;
			if (Weighted && (Weights is null || characterId is null ||
			                 !Weights.TryGetValue(characterId.Value, out weight) || weight < 1))
			{
				throw new InvalidOperationException("A saved vote has no valid weight on the frozen roll.");
			}

			counts[vote] += weight;
		}

		// Stable ordering gives the first listed of the joint leaders precedence.
		var leader = Options.MaxBy(x => counts[x.Key])!;
		return (counts[leader.Key] == 0 ? Caretaker : leader.Key, counts);
	}

	internal Models.ScriptedEvent Ballot(long arcId, string areaName, long characterId, DateTime opens, DateTime closes)
	{
		var question = new Models.ScriptedEventMultipleChoiceQuestion
		{
			Question = Question,
			DisplayOrder = 1
		};
		var abstention = Opinion
			? new StoryOption(Abstain, "Keep my counsel.", "I kept my counsel.", 0)
			: new StoryOption(Abstain, "Abstain.", "You have abstained.", 0);
		foreach (var option in Options.Append(abstention))
		{
			question.Answers.Add(new Models.ScriptedEventMultipleChoiceQuestionAnswer
			{
				BallotOption = option.Key,
				DescriptionBeforeChoice = option.Before,
				DescriptionAfterChoice = option.After,
				EndsEvent = true
			});
		}

		return new Models.ScriptedEvent
		{
			Name = $"{areaName} - {Name}",
			StoryArcId = arcId,
			CharacterId = characterId,
			EarliestDate = opens,
			BallotClosesUtc = closes,
			IsReady = true,
			MultipleChoiceQuestions = { question }
		};
	}
}
