#nullable enable

using System.Globalization;
using MudSharp.Effects.Concrete;
using MudSharp.RPG.Checks;
using MudSharp.Work.Foraging;

namespace MudSharp.Commands.Modules;

internal partial class ActivityBuilderModule
{
	private static void ForageStock(ICharacter actor, StringStack command)
	{
		var room = actor.Location;
		var profile = room.ForagableProfile;
		if (profile is null)
		{
			actor.Send("This room has no effective forage profile.");
			return;
		}

		var filter = command.SafeRemainingArgument.Trim();
		var yields = profile.MaximumYieldPoints.Where(x => filter.Length == 0 || x.Key.EqualTo(filter))
			.OrderBy(x => x.Key).ToList();
		if (yields.Count == 0)
		{
			actor.Send(filter.Length == 0 ? "This profile defines no yields." : $"This profile has no yield named {filter.ColourCommand()}.");
			return;
		}

		var foragables = profile.Foragables.ToList();
		var rows = yields.Select(entry => new[]
		{
			entry.Key,
			room.TryPeekForagableYield(entry.Key, out double stock) ? stock.ToString("0.###", actor) : "Unavailable",
			entry.Value.ToString("0.###", actor),
			profile.HourlyYieldPoints.GetValueOrDefault(entry.Key).ToString("0.###", actor),
			foragables.Count(x => ForageResults.MatchesYield(x, entry.Key)).ToString("N0", actor)
		});
		actor.Send($"Forage stock for {profile.Name.ColourName()} (#{profile.Id.ToString("N0", actor)}r{profile.RevisionNumber})\n\n" +
			StringUtilities.GetTextTable(rows, ["Yield", "Stock", "Capacity", "Base Gain/Hour", "Finds"], actor, Telnet.Green));
	}

	private static void ForagePreview(ICharacter actor, StringStack command)
	{
		var target = command.PopSpeech();
		var yield = command.PopSpeech().Trim();
		var basis = command.PopSpeech();
		var byCharacter = !basis.TryParseEnum<Outcome>(out var outcome);
		var characterText = basis.EqualTo("character") ? command.PopSpeech() : basis;
		var trials = byCharacter ? 1_000 : 0;
		if (target.Length == 0 || yield.Length == 0 || characterText.Length == 0 ||
		    !byCharacter && outcome is < Outcome.MajorFail or > Outcome.MajorPass ||
		    !command.IsFinished && (!int.TryParse(command.PopSpeech(), NumberStyles.Integer, actor, out trials) ||
		                            trials is < 1 or > 10_000 || !command.IsFinished))
		{
			actor.Send($"Use {"fp preview <profile|here|editing> <yield> <outcome|character <target>> [<trials>]".ColourCommand()} with MajorFail through MajorPass or a character target, and up to 10,000 trials.");
			return;
		}

		var profile = target.ToLowerInvariant() switch
		{
			"here" => actor.Location.ForagableProfile,
			"editing" => actor.CombinedEffectsOfType<BuilderEditingEffect<IForagableProfile>>().FirstOrDefault()?.EditingItem,
			_ => actor.Gameworld.ForagableProfiles.GetByIdOrName(target)
		};
		if (profile is null || !profile.MaximumYieldPoints.ContainsKey(yield))
		{
			actor.Send("There is no matching forage profile with that yield.");
			return;
		}

		var results = profile.Foragables.Where(x => ForageResults.MatchesYield(x, yield))
			.OrderBy(x => x.Id).ToList();
		if (results.Count == 0)
		{
			actor.Send("This profile has no linked item or commodity outputs for that yield.");
			return;
		}

		if (byCharacter)
		{
			var character = characterText.EqualToAny("me", "self") ? actor :
				long.TryParse(characterText, out var id) ? actor.Gameworld.Actors.Get(id) : actor.TargetActor(characterText);
			if (character is null)
			{
				actor.Send("Choose yourself, a character you can target here, or an active character ID.");
				return;
			}

			PreviewForageCharacter(actor, character, profile, yield, results, trials);
			return;
		}

		var eligible = results.Where(x => x.RelativeChance > 0 && ForageResults.MeetsOutcome(x, outcome) &&
		                                 x is Foragable { CanForageProg: null }).ToList();
		var total = eligible.Sum(x => (long)x.RelativeChance);
		var samples = SampleForageResults(eligible, total, trials);
		var rows = results.Select(result =>
		{
			var included = samples.TryGetValue(result.Id, out var count);
			var eligibility = !ForageResults.MeetsOutcome(result, outcome) ? "Outcome out of range" :
				result.RelativeChance <= 0 ? "No weight" :
				included ? "Eligible" : "Eligibility prog or custom result";
			return new[]
			{
				result.Name, result.ForageDifficulty.DescribeEnum(), eligibility,
				result.RelativeChance.ToString("N0", actor),
				included ? ((double)result.RelativeChance / total).ToString("P2", actor) : "-",
				trials > 0 && included ? count.ToString("N0", actor) : "-",
				(result.YieldConsumptionPercentage / 100.0).ToString("P0", actor)
			};
		});
		var detail = trials == 0 ? string.Empty : $" The {trials.ToString("N0", actor)} draws use a fixed seed.";
		actor.Send($"Forage preview for {profile.Name.ColourName()} / {yield.ColourName()} / {outcome.DescribeEnum()}\n" +
			$"Applies the supplied outcome at every difficulty and samples eligible weights only.{detail}\n" +
			"Stock, check rolls, output quantities and progs are outside this selection preview.\n\n" +
			StringUtilities.GetTextTable(rows, ["Result", "Difficulty", "Eligible?", "Weight", "Share", "Draws", "Cost"],
				actor, Telnet.Green));
	}

	private static void PreviewForageCharacter(ICharacter actor, ICharacter character, IForagableProfile profile,
		string yield, IReadOnlyList<IForagable> results, int trials)
	{
		var check = character.Gameworld.GetCheck(CheckType.ForageCheck);
		Func<Difficulty, double[], Outcome> roll;
		switch (check)
		{
			case StandardCheck standard:
				roll = standard.PrepareAllDifficultyPreview(character, ("yield", yield));
				break;
			case StaticCheck staticCheck:
				var fixedOutcomes = staticCheck.CheckAgainstAllDifficulties(character, Difficulty.Normal, null,
					customParameters: ("yield", yield));
				roll = (difficulty, _) => fixedOutcomes[difficulty].Outcome;
				break;
			default:
				actor.Send("The configured forage check does not support a character preview.");
				return;
		}

		var eligible = results.Where(x => x.RelativeChance > 0 && x is Foragable { CanForageProg: null }).ToList();
		var counts = eligible.ToDictionary(x => x, _ => 0);
		var difficulties = eligible.Select(x => x.ForageDifficulty).Distinct().ToList();
		var outcomes = new Dictionary<Difficulty, Outcome>();
		var candidates = new List<IForagable>(eligible.Count);
		var random = new Random(0);
		var rolls = new double[3];
		var noFind = trials;
		for (var i = 0; i < trials && eligible.Count > 0; i++)
		{
			// The forage command uses the same three rolls for all difficulties in an attempt.
			for (var j = 0; j < rolls.Length; j++)
			{
				rolls[j] = random.NextDouble() * 100.0;
			}

			foreach (var difficulty in difficulties)
			{
				outcomes[difficulty] = roll(difficulty, rolls);
			}

			candidates.Clear();
			var total = 0L;
			foreach (var result in eligible)
			{
				if (ForageResults.MeetsOutcome(result, outcomes[result.ForageDifficulty]))
				{
					candidates.Add(result);
					total += result.RelativeChance;
				}
			}
			if (total == 0)
			{
				continue;
			}

			var draw = random.NextInt64(total);
			foreach (var candidate in candidates)
			{
				draw -= candidate.RelativeChance;
				if (draw < 0)
				{
					counts[candidate]++;
					noFind--;
					break;
				}
			}
		}

		var rows = results.Select(result =>
		{
			var included = counts.TryGetValue(result, out var count);
			return new[]
			{
				result.Name, result.ForageDifficulty.DescribeEnum(),
				included ? count.ToString("N0", actor) : "-",
				included ? ((double)count / trials).ToString("P2", actor) : "-",
				result.RelativeChance <= 0 ? "No weight" : included ? "Sampled" : "Eligibility prog or custom result"
			};
		}).Append(["No result", "-", noFind.ToString("N0", actor), ((double)noFind / trials).ToString("P2", actor), "-"]);
		actor.Send($"Forage preview for {profile.Name.ColourName()} / {yield.ColourName()} / {character.Name.ColourName()}\n" +
			$"{trials.ToString("N0", actor)} fixed-seed attempts using the character's current forage check.\n" +
			"Counts include empty attempts and exclude stock limits, forage progs and output quantities.\n\n" +
			StringUtilities.GetTextTable(rows, ["Result", "Difficulty", "Finds", "Rate", "Status"], actor, Telnet.Green));
	}

	private static Dictionary<long, int> SampleForageResults(IReadOnlyList<IForagable> eligible, long total, int trials)
	{
		var counts = eligible.ToDictionary(x => x.Id, _ => 0);
		if (total == 0 || trials == 0)
		{
			return counts;
		}

		var random = new Random(0);
		var thresholds = new long[eligible.Count];
		var cumulative = 0L;
		for (var i = 0; i < eligible.Count; i++)
		{
			cumulative += eligible[i].RelativeChance;
			thresholds[i] = cumulative;
		}

		for (var i = 0; i < trials; i++)
		{
			var index = Array.BinarySearch(thresholds, random.NextInt64(total) + 1);
			counts[eligible[index < 0 ? ~index : index].Id]++;
		}

		return counts;
	}
}
