#nullable enable
using System.Diagnostics;
using MudSharp.Accounts;
using MudSharp.Database;
using MudSharp.Effects.Concrete;
using MudSharp.Events.Hooks;

namespace MudSharp.Commands.Modules;

internal partial class ProgModule
{
	private static readonly HashSet<(IFuturemud World, long HookId)> ActiveHookReviews = [];

	private static void HookReapplyDefault(ICharacter actor, StringStack input)
	{
		var scope = input.PopSpeech().ToLowerInvariant();
		if (scope is not ("characters" or "pcs" or "npcs") || input.IsFinished)
		{
			actor.Send("Use {0}.", "hook reapplydefault characters|pcs|npcs <hook>".ColourCommand());
			return;
		}

		var hook = actor.Gameworld.Hooks.GetByIdOrName(input.SafeRemainingArgument);
		var rules = hook is null ? [] : CharacterDefaults(actor.Gameworld, hook);
		if (hook is null || rules.Length == 0)
		{
			actor.Send("Choose a hook with a character default listed in {0}.", "hook defaults".ColourCommand());
			return;
		}

		actor.Send($"This will cause a full load of all existing {scope.ColourValue()}, including offline characters, and could take a long time. " +
			$"Each character matching any of {rules.Select(x => x.Prog?.FunctionName ?? "(missing prog)").ListToString()} will receive {hook.Name.ColourName()}. " +
			$"Anyone else in that population will lose it, including manual and template installations.\n" +
			$"Type {"accept reapplydefault".ColourCommand()} within two minutes to begin, or {"decline reapplydefault".ColourCommand()} to cancel.");
		actor.AddEffect(new Accept(actor, new GenericProposal(
			_ => StartHookReview(actor, hook, scope, rules),
			_ => actor.Send("You decline to reapply the default hook."),
			() => actor.Send("The default hook review proposal expires."),
			$"reapply {hook.Name} to {scope}", "reapplydefault", hook.Name)), TimeSpan.FromSeconds(120));
	}

	private sealed record ReviewRule(IDefaultHook Rule, IFutureProg? Prog, string? Source);

	private static ReviewRule[] CharacterDefaults(IFuturemud world, IHook hook) =>
		world.DefaultHooks.Where(x => x.Hook == hook && x.PerceivableType.EqualTo("Character"))
			.OrderBy(x => x.EligibilityProg?.Id)
			.Select(x => new ReviewRule(x, x.EligibilityProg, x.EligibilityProg?.FunctionText)).ToArray();

	internal static IQueryable<MudSharp.Models.Character> HookReviewPopulation(IQueryable<MudSharp.Models.Character> characters, string scope)
	{
		var existing = characters.Where(x => !x.IsArchived && x.BodyId.HasValue);
		return scope switch
		{
			"pcs" => existing.Where(x => x.Guest == null && !x.NpcsCharacter.Any()),
			"npcs" => existing.Where(x => x.NpcsCharacter.Any()),
			"characters" => existing,
			_ => throw new ArgumentOutOfRangeException(nameof(scope))
		};
	}

	private static void StartHookReview(ICharacter actor, IHook hook, string scope, ReviewRule[] rules)
	{
		var world = actor.Gameworld;
		bool RulesStillValid() => CharacterDefaults(world, hook).SequenceEqual(rules) &&
			rules.All(x => x.Prog is { } prog && prog.ReturnType == ProgVariableTypes.Boolean &&
				prog.MatchesParameters([ProgVariableTypes.Toon]) && string.IsNullOrEmpty(prog.CompileError));
		if (actor.PermissionLevel < PermissionLevel.SeniorAdmin || !RulesStillValid())
		{
			actor.Send("The character defaults or your permission changed. Request the review again.");
			return;
		}

		var key = (world, hook.Id);
		if (!ActiveHookReviews.Add(key))
		{
			actor.Send("A review of this hook is already in progress.");
			return;
		}

		long[] ids;
		try
		{
			world.SaveManager.Flush();
			using (new FMDB())
			{
				ids = HookReviewPopulation(FMDB.Context.Characters, scope).OrderBy(x => x.Id).Select(x => x.Id).ToArray();
			}
		}
		catch
		{
			ActiveHookReviews.Remove(key);
			throw;
		}

		var index = 0;
		var added = 0;
		var removed = 0;
		var unchanged = 0;
		var skipped = 0;
		var errors = new List<string>();
		var filters = rules.Select(x => x.Prog!).ToArray();
		actor.Send($"Reviewing {ids.Length.ToString("N0", actor)} {scope} for {hook.Name.ColourName()}.");

		void RunBatch()
		{
			var rescheduled = false;
			try
			{
				if (!RulesStillValid())
				{
					actor.Send($"Stopped after {index.ToString("N0", actor)} characters because the default rules changed or a filter is invalid. Correct it and run the review again.");
					return;
				}

				var timer = Stopwatch.StartNew();
				while (index < ids.Length)
				{
					var id = ids[index++];
					try
					{
						var character = world.TryGetCharacterForHookReview(id, hook);
						if (character is null)
						{
							skipped++;
						}
						else
						{
							switch (ReconcileCharacterHook(character, hook, filters))
							{
								case HookReviewResult.Added: added++; break;
								case HookReviewResult.Removed: removed++; break;
								case HookReviewResult.Unchanged: unchanged++; break;
								case HookReviewResult.FilterFailed:
									RecordFailure(id, "filter returned no valid decision");
									break;
							}
						}
					}
					catch (Exception ex)
					{
						RecordFailure(id, ex.Message);
					}

					if (timer.ElapsedMilliseconds >= 25) break;
				}

				if (index < ids.Length)
				{
					world.Scheduler.AddSchedule(new Schedule(RunBatch, ScheduleType.System, TimeSpan.FromMilliseconds(100), $"Default hook review #{hook.Id}"));
					rescheduled = true;
					return;
				}

				world.SaveManager.Flush();
				actor.Send($"Finished reviewing {hook.Name.ColourName()}. Added {added.ToString("N0", actor)}, removed {removed.ToString("N0", actor)}, unchanged {unchanged.ToString("N0", actor)}, skipped {skipped.ToString("N0", actor)}." +
					(errors.Count == 0 ? "" : $"\nFirst failures: {string.Join(", ", errors)}."));
			}
			finally
			{
				if (!rescheduled) ActiveHookReviews.Remove(key);
			}
		}

		void RecordFailure(long id, string reason)
		{
			skipped++;
			if (errors.Count < 5) errors.Add($"#{id.ToString("N0", actor)} ({reason})");
		}

		RunBatch();
	}

	internal enum HookReviewResult { Unchanged, Added, Removed, FilterFailed }

	internal static HookReviewResult ReconcileCharacterHook(ICharacter character, IHook hook, IEnumerable<IFutureProg> filters)
	{
		var failed = false;
		foreach (var filter in filters)
		{
			if (!filter.ExecuteWithStatus(out var result, character) || result is not bool eligible)
			{
				failed = true;
				continue;
			}

			if (!eligible) continue;
			if (!character.InstallHook(hook)) return HookReviewResult.Unchanged;
			character.HooksChanged = true;
			return HookReviewResult.Added;
		}

		if (failed) return HookReviewResult.FilterFailed;
		if (!character.RemoveHook(hook)) return HookReviewResult.Unchanged;
		character.HooksChanged = true;
		return HookReviewResult.Removed;
	}
}
