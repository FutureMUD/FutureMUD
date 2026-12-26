#nullable enable

using System.Text.Json;
using MudSharp.Database;
using MudSharp.Framework.Diagnostics;
using MudSharp.Models;

namespace MudSharp.RPG.Stories;

internal static class StoryProgress
{
	internal const string Queued = "Queued";
	internal const string Voting = "Voting";
	internal const string Active = "Active";
	internal const string Complete = "Complete";
	internal const string Starting = "Starting";
	internal const string Developing = "Developing";
	internal const string Finishing = "Finishing";

	internal static bool NeedsReview(string phase) => phase is Starting or Developing or Finishing;

	internal static List<Models.ScriptedEvent> Open(FuturemudDatabaseContext db, StoryArc arc, StoryDefinition plan,
		string areaName, Dictionary<long, int> voters, DateTime now)
	{
		if (arc.Phase != Queued)
		{
			throw new InvalidOperationException("The ballot has already opened.");
		}

		if (plan.Weighted)
		{
			arc.Definition = JsonSerializer.Serialize(plan with { Weights = voters });
		}

		arc.OpenedUtc = now;
		arc.ClosesUtc = now.AddMinutes(plan.VoteMinutes);
		arc.Phase = Voting;
		var copies = voters.Keys
			.Select(id => plan.Ballot(arc.Id, areaName, id, now, arc.ClosesUtc.Value))
			.ToList();
		db.ScriptedEvents.AddRange(copies);
		// One SaveChanges transaction publishes both the roll and its opening checkpoint.
		db.SaveChanges();
		return copies;
	}

	internal static void Advance(FuturemudDatabaseContext db, StoryArc arc, StoryDefinition plan,
		DateTime now, Func<string> resolve, Action<string> apply)
	{
		if (arc.Phase == Voting && now >= arc.ClosesUtc)
		{
			var votes = db.ScriptedEventMultipleChoiceQuestions
				.Where(x => x.ScriptedEvent.StoryArcId == arc.Id && x.VotedUtc >= arc.OpenedUtc &&
				            x.VotedUtc < arc.ClosesUtc && x.ChosenAnswerId != null)
				.Select(x => new { x.ScriptedEvent.CharacterId, x.ChosenAnswer.BallotOption })
				.ToList();
			var (winner, counts) = plan.CountVotes(votes.Select(x => (x.CharacterId, x.BallotOption)));
			arc.Winner = winner;
			arc.Tally = JsonSerializer.Serialize(counts);
			arc.StartedUtc = now;
			arc.EndsUtc = now.AddMinutes(plan.Duration(winner));
			arc.Phase = Starting;
		}
		else if (arc.Phase == Active && now >= arc.EndsUtc)
		{
			var outcome = resolve();
			if (string.IsNullOrWhiteSpace(outcome) || outcome.Length > 120)
			{
				throw new InvalidOperationException("The resolution must return a nonempty ending of at most 120 characters.");
			}

			arc.Outcome = outcome;
			arc.Phase = Finishing;
		}
		else if (arc.Phase == Active && arc.NextStep < plan.Developments.Length &&
		         now >= arc.StartedUtc!.Value.AddMinutes(plan.Developments[arc.NextStep]))
		{
			arc.Phase = Developing;
		}
		else
		{
			return;
		}

		if (plan.Effect.HasValue)
		{
			// Commit the branch before invoking arbitrary game code. An interrupted effect must
			// be checked by staff. A failed callback may already have made irreversible changes.
			db.SaveChanges();
			apply(arc.Phase switch
			{
				Starting => "start",
				Developing => $"step{arc.NextStep + 1}",
				_ => "finish"
			});
		}

		Confirm(arc, now);
		db.SaveChanges();
	}

	internal static void Confirm(StoryArc arc, DateTime now)
	{
		switch (arc.Phase)
		{
			case Starting:
				arc.Phase = Active;
				break;
			case Developing:
				arc.NextStep++;
				arc.Phase = Active;
				break;
			case Finishing:
				arc.FinishedUtc = now;
				arc.Phase = Complete;
				break;
			default:
				throw new InvalidOperationException("No interrupted story effect to acknowledge.");
		}
	}
}

internal sealed class StoryCallbacks(IFuturemud world)
{
	private static readonly ProgVariableTypes[] EffectParameters =
	[
		ProgVariableTypes.Number, ProgVariableTypes.Text, ProgVariableTypes.Text,
		ProgVariableTypes.Text, ProgVariableTypes.DateTime
	];

	private static readonly ProgVariableTypes[] ResolveParameters =
		[ProgVariableTypes.Number, ProgVariableTypes.Text, ProgVariableTypes.DateTime];

	private IFutureProg Require(long id, ProgVariableTypes result, params ProgVariableTypes[] parameters)
	{
		var prog = world.FutureProgs.Get(id);
		if (prog is null || prog.ReturnType != result || !prog.MatchesParameters(parameters) ||
		    !string.IsNullOrEmpty(prog.CompileError))
		{
			throw new InvalidOperationException($"Check prog #{id} and its signature. Expected {result}({string.Join(", ", parameters)}).");
		}

		return prog;
	}

	internal void Validate(StoryDefinition plan)
	{
		if (plan.Gate is { } gate) Require(gate, ProgVariableTypes.Boolean);
		if (plan.Weighted && plan.Electorate is null)
		{
			throw new InvalidOperationException("A weighted ballot requires a numeric electorate prog.");
		}

		if (plan.Electorate is { } filter) Require(filter, RollType(plan), ProgVariableTypes.Character);
		if (plan.Resolve is { } resolve) Require(resolve, ProgVariableTypes.Text, ResolveParameters);
		if (plan.Effect is { } effect) Require(effect, ProgVariableTypes.Void, EffectParameters);
	}

	private object? Run(IFutureProg prog, params object[] arguments)
	{
		if (!WorldProgCallback.TryExecute(world, RuntimeProgCallback.Recurring, prog, out var result, arguments))
		{
			throw new InvalidOperationException($"Story prog #{prog.Id} failed or exceeded its budget.");
		}

		return result;
	}

	internal bool Eligible(long? gate) => gate is null || (bool)Run(Require(gate.Value, ProgVariableTypes.Boolean))!;

	private static ProgVariableTypes RollType(StoryDefinition plan) =>
		plan.Weighted ? ProgVariableTypes.Number : ProgVariableTypes.Boolean;

	internal int VoteWeight(StoryDefinition plan, long characterId)
	{
		if (plan.Electorate is not { } filter) return 1;
		var character = world.TryGetCharacter(characterId, true) ??
			throw new InvalidOperationException($"Unable to evaluate character #{characterId}.");
		var result = Run(Require(filter, RollType(plan), ProgVariableTypes.Character), character);
		if (!plan.Weighted) return (bool)result! ? 1 : 0;
		return ReadWeight(result);
	}

	internal static int ReadWeight(object? result)
	{
		if (result is not decimal weight || weight < 0 || weight > int.MaxValue || weight != decimal.Truncate(weight))
		{
			throw new InvalidOperationException("A ballot weight must be a non-negative whole number up to 2147483647.");
		}

		return (int)weight;
	}

	internal string Resolve(StoryDefinition plan, StoryArc arc) => plan.Resolve is { } id
		? (string)Run(Require(id, ProgVariableTypes.Text, ResolveParameters), arc.Id, arc.Winner!,
			DateTime.SpecifyKind(arc.EndsUtc!.Value, DateTimeKind.Utc))!
		: "complete";

	internal void Apply(StoryDefinition plan, StoryArc arc, string step)
	{
		Run(Require(plan.Effect!.Value, ProgVariableTypes.Void, EffectParameters), arc.Id, arc.Winner!,
			step, arc.Outcome ?? string.Empty, DateTime.SpecifyKind(arc.EndsUtc!.Value, DateTimeKind.Utc));
		world.SaveManager.Flush();
	}
}
