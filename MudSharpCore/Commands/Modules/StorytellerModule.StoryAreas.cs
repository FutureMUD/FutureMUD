#nullable enable

using System.Text.Json;
using MudSharp.Accounts;
using MudSharp.Database;
using MudSharp.Models;
using MudSharp.RPG.Stories;

namespace MudSharp.Commands.Modules;

internal partial class StorytellerModule
{
	private const string StoryAreaHelp = @"Manage independent story areas. Each runs one timed Scripted Event ballot and one undertaking at a time.

	#3storyarea list#0
	#3storyarea new <name>#0 - creates a paused area
	#3storyarea show <area id>#0 - lists the queue and history
	#3storyarea preview <area id> <arc id>#0 - shows the frozen ballot and bindings
	#3storyarea queue <area id> <template id> <vote minutes> <caretaker minutes> <gate> <resolver> <effect> <key> <minutes> <key> <minutes> ... [weight <prog>] [at <minute> ...]#0
	#3storyarea queueopinion <area id> <template id> <investigation minutes> <reply minutes> <gate> <effect> [at <minute> ...]#0
	#3storyarea remove <area id> <queued arc id>#0
	#3storyarea pause|resume <area id>#0 - stops or restarts dispatch. Deadlines still run.
	#3storyarea acknowledge <area id> <arc id> <reason>#0 - confirm an interrupted effect after repair, without replaying it

Use a template with a single multiple-choice question. Supply a key and work duration per answer in order. Abstention is automatic. Progs are numeric IDs or #3none#0. Gate returns Boolean(), resolver returns Text(number arc, text winner, datetime deadline), effect is Void(number arc, text winner, text step, text outcome, datetime deadline). Steps are start, step1, step2 and so on, then finish. Offsets are real minutes from the start of work.

For an unfiltered template, #3weight <prog>#0 uses Number(character) to set each PC's influence at opening. Zero excludes the PC. Positive whole numbers count that many points for one answer.

Example for a two-answer template with a seven-day vote and no callbacks
	#3storyarea queue 1 42 10080 10080 none none none roads 20160 mills 10080#0";

	[PlayerCommand("StoryArea", "storyarea")]
	[CommandPermission(PermissionLevel.Admin)]
	[HelpInfo("StoryArea", StoryAreaHelp, AutoHelp.HelpArgOrNoArg)]
	protected static void StoryAreaCommand(ICharacter actor, string input)
	{
		var ss = new StringStack(input.RemoveFirstWord());
		var action = ss.PopForSwitch();
		using (new FMDB())
		{
			var db = FMDB.Context;
			if (action == "list")
			{
				var lines = db.StoryAreas.OrderBy(x => x.Id).ToList().Select(x => DescribeArea(actor, x));
				actor.OutputHandler.Send(string.Join("\n", lines.DefaultIfEmpty("There are no story areas.")));
				return;
			}

			if (action == "new")
			{
				var name = ss.SafeRemainingArgument.Trim();
				if (name.Length is 0 or > 120 || db.StoryAreas.Any(x => x.Name == name))
				{
					actor.OutputHandler.Send("Choose a unique name of 1 to 120 characters.".ColourError());
					return;
				}

				var created = new StoryArea { Name = name };
				db.StoryAreas.Add(created);
				db.SaveChanges();
				actor.OutputHandler.Send(DescribeArea(actor, created));
				return;
			}

			if (!long.TryParse(ss.PopSpeech(), out var id) || db.StoryAreas.Find(id) is not { } area)
			{
				actor.OutputHandler.Send("Specify an existing story area ID. See STORYAREA LIST.".ColourError());
				return;
			}

			var arcs = db.StoryArcs.Where(x => x.StoryAreaId == id);
			switch (action)
			{
				case "queueopinion":
					try
					{
						var opinion = ParseOpinion(actor.Gameworld, ss);
						var consultation = new StoryArc
						{
							StoryAreaId = id, Definition = JsonSerializer.Serialize(opinion), Phase = StoryProgress.Queued
						};
						db.StoryArcs.Add(consultation);
						db.SaveChanges();
						actor.OutputHandler.Send($"Queued personal opinion consultation #{consultation.Id.ToString("N0", actor).ColourValue()}.");
					}
					catch (InvalidOperationException ex)
					{
						actor.OutputHandler.Send(ex.Message.ColourError());
					}
					return;
				case "show":
					var report = new StringBuilder(DescribeArea(actor, area));
					foreach (var arc in arcs.OrderBy(x => x.Id))
					{
						var plan = StoryDefinition.Read(arc);
						report.AppendLine();
						report.Append($"#{arc.Id.ToString("N0", actor)} {plan.Name.ColourName()} {arc.Phase.ColourValue()}");
						if (plan.Opinion)
						{
							if (arc.Phase == StoryProgress.Investigating && arc.StartedUtc is { } start)
								report.Append($" | replies open {LocalTime(actor, start.AddMinutes(plan.PreludeMinutes))}");
							if (arc.EndsUtc is { } end) report.Append($" | reply deadline {LocalTime(actor, end)}");
							if (arc.Outcome is not null) report.Append(" | common outcome");
							continue;
						}

						if (arc.ClosesUtc.HasValue) report.Append($" | voting deadline {LocalTime(actor, arc.ClosesUtc.Value)}");
						if (arc.Winner is not null && arc.Tally is not null)
						{
							var counts = JsonSerializer.Deserialize<Dictionary<string, long>>(arc.Tally)!;
							var votes = counts.Select(x => $"{x.Key.ColourName()} {x.Value.ToString("N0", actor).ColourValue()}");
							if (plan.Weighted) report.Append(" | weighted points");
							report.Append($" | selected {arc.Winner.ColourName()} ({votes.ListToCommaSeparatedValues(", ")})");
						}

						if (arc.EndsUtc.HasValue) report.Append($" | work deadline {LocalTime(actor, arc.EndsUtc.Value)}");
						if (arc.Outcome is not null) report.Append($" | {arc.Outcome.ColourValue()}");
					}

					actor.OutputHandler.Send(report.ToString());
					return;
				case "queue":
					StoryDefinition definition;
					try
					{
						definition = ParseBallot(actor.Gameworld, ss);
					}
					catch (InvalidOperationException ex)
					{
						actor.OutputHandler.Send(ex.Message.ColourError());
						return;
					}

					var queued = new StoryArc
					{
						StoryAreaId = id, Definition = JsonSerializer.Serialize(definition), Phase = StoryProgress.Queued
					};
					db.StoryArcs.Add(queued);
					db.SaveChanges();
					actor.OutputHandler.Send($"Queued arc #{queued.Id.ToString("N0", actor).ColourValue()} in {area.Name.ColourName()}.");
					return;
				case "pause" when ss.IsFinished:
					area.Enabled = false;
					area.PauseReason ??= $"Paused by account #{actor.Account.Id}.";
					break;
				case "resume" when ss.IsFinished:
					if (arcs.Select(x => x.Phase).ToList().Any(StoryProgress.NeedsReview))
					{
						actor.OutputHandler.Send("Verify and acknowledge the interrupted effect first.".ColourError());
						return;
					}

					area.Enabled = true;
					area.PauseReason = null;
					break;
				case "remove":
				case "preview":
				case "acknowledge":
					if (!long.TryParse(ss.PopSpeech(), out var arcId) || arcs.SingleOrDefault(x => x.Id == arcId) is not { } target)
					{
						actor.OutputHandler.Send("Specify an arc belonging to this area.".ColourError());
						return;
					}

					if (action == "preview")
					{
						var plan = StoryDefinition.Read(target);
						var text = new StringBuilder($"Arc #{arcId.ToString("N0", actor)} · {plan.Name.ColourName()} · {target.Phase.ColourValue()}");
						text.AppendLine();
						if (plan.Opinion)
						{
							var replyWindow = TimeSpan.FromMinutes(plan.VoteMinutes).Describe(actor);
							text.AppendLine(plan.PreludeMinutes == 0
								? $"Personal opinion consultation. Replies open immediately for {replyWindow}."
								: $"Personal opinion consultation. Investigation {TimeSpan.FromMinutes(plan.PreludeMinutes).Describe(actor)}, replies {replyWindow}.");
							text.AppendLine("Everyone reaches the same outcome. Abstention is available.");
						}
						string DisplayId(long? progId, string fallback = "none") =>
							progId is { } value ? $"#{value.ToString("0", actor)}".ColourValue() : fallback;
						text.Append($"Template {DisplayId(plan.TemplateId)}, electorate {DisplayId(plan.Electorate, "all active PCs")}, gate {DisplayId(plan.Gate)}");
						if (!plan.Opinion) text.Append($", resolver {DisplayId(plan.Resolve)}");
						text.AppendLine($", effect {DisplayId(plan.Effect)}");
						if (plan.Weighted) text.AppendLine("Weighted electorate. Each positive point total is fixed at opening.");
						if (!plan.Opinion)
							text.AppendLine($"Vote {TimeSpan.FromMinutes(plan.VoteMinutes).Describe(actor)}, caretaker {TimeSpan.FromMinutes(plan.CaretakerMinutes).Describe(actor)}");
						text.AppendLine(plan.Question.SubstituteANSIColour());
						foreach (var option in plan.Options)
						{
							if (!plan.Opinion) text.Append($"{option.Key.ColourName()} ({TimeSpan.FromMinutes(option.WorkMinutes).Describe(actor)}) ");
							text.AppendLine(option.Before.SubstituteANSIColour());
							text.AppendLine(option.After.SubstituteANSIColour());
						}

						if (plan.Developments.Length == 0)
						{
							text.AppendLine("No timed developments.");
						}
						else
						{
							var offsets = plan.Developments.Select(x => TimeSpan.FromMinutes(x).Describe(actor));
							text.AppendLine($"Developments occur {offsets.ListToString()} after {(plan.Opinion ? "the investigation" : "work")} starts.");
							if (target.Phase is StoryProgress.Active or StoryProgress.Developing or StoryProgress.Investigating &&
							    target.NextStep < plan.Developments.Length &&
							    target.StartedUtc?.AddMinutes(plan.Developments[target.NextStep]) is { } due &&
							    due < target.EndsUtc)
							{
								text.AppendLine($"Step {(target.NextStep + 1).ToString("N0", actor)} due {LocalTime(actor, due)}.");
							}
						}
						text.Append(target.RecoveryLog);
						actor.OutputHandler.Send(text.ToString());
						return;
					}

					if (action == "remove" && target.Phase == StoryProgress.Queued && ss.IsFinished)
					{
						db.StoryArcs.Remove(target);
						db.SaveChanges();
						actor.OutputHandler.Send("Removed the queued arc.");
						return;
					}

					if (action != "acknowledge" || area.Enabled || !StoryProgress.NeedsReview(target.Phase) ||
					    string.IsNullOrWhiteSpace(ss.SafeRemainingArgument))
					{
						actor.OutputHandler.Send("Only queued arcs can be removed. Acknowledgement requires a paused area, an interrupted effect and a reason.".ColourError());
						return;
					}

					target.RecoveryLog += $"{DateTime.UtcNow:O} account #{actor.Account.Id} confirmed {target.Phase} (offset index {target.NextStep}) — {ss.SafeRemainingArgument}\n";
					StoryProgress.Confirm(target, DateTime.UtcNow);
					area.PauseReason = "Effect acknowledged. Resume when ready.";
					break;
				default:
					actor.OutputHandler.Send(StoryAreaHelp.SubstituteANSIColour());
					return;
			}

			db.SaveChanges();
			actor.OutputHandler.Send(DescribeArea(actor, area));
		}
	}

	private static string LocalTime(ICharacter actor, DateTime value) =>
		DateTime.SpecifyKind(value, DateTimeKind.Utc).GetLocalDateString(actor).ColourValue();

	private static string DescribeArea(ICharacter actor, StoryArea area) =>
		$"#{area.Id.ToString("N0", actor)} {area.Name.ColourName()} enabled {area.Enabled.ToColouredString()} {area.PauseReason?.ColourError()}";

	internal static StoryDefinition ParseBallot(IFuturemud world, StringStack ss)
	{
		int Minutes() => int.TryParse(ss.PopSpeech(), out var value) && value > 0 ? value :
			throw new InvalidOperationException("Supply a positive number of real minutes.");

		long? Prog()
		{
			var token = ss.PopSpeech();
			if (token.EqualTo("none")) return null;
			return long.TryParse(token, out var id) && id > 0 ? id :
				throw new InvalidOperationException("Supply a numeric prog ID or none for each callback.");
		}

		if (!long.TryParse(ss.PopSpeech(), out var templateId) || world.ScriptedEvents.Get(templateId) is not { } template)
		{
			throw new InvalidOperationException("Supply a Scripted Event template ID.");
		}

		var vote = Minutes();
		var caretaker = Minutes();
		var gate = Prog();
		var resolve = Prog();
		var effect = Prog();
		List<(string, int)> choices = [];
		foreach (var answer in template.MultipleChoiceQuestions.SelectMany(x => x.Answers))
		{
			choices.Add((ss.PopSpeech(), Minutes()));
		}

		long? weight = null;
		if (!ss.IsFinished && ss.PeekSpeech().EqualTo("weight"))
		{
			ss.PopSpeech();
			if (template.CharacterFilterProg is not null)
			{
				throw new InvalidOperationException("Use an unfiltered template. Return zero from the weight prog to exclude a character.");
			}

			weight = Prog() ?? throw new InvalidOperationException("Supply a numeric weight prog ID.");
		}

		List<int> steps = [];
		if (!ss.IsFinished)
		{
			if (!ss.PopSpeech().EqualTo("at") || ss.IsFinished)
			{
				throw new InvalidOperationException("For timed developments add AT followed by one or more minute offsets.");
			}

			while (!ss.IsFinished) steps.Add(Minutes());
		}

		var definition = StoryDefinition.Capture(template, vote, caretaker, choices, gate, resolve, effect, steps.ToArray());
		if (weight.HasValue) definition = definition with { Electorate = weight, Weighted = true };
		new StoryCallbacks(world).Validate(definition);
		return definition;
	}

	internal static StoryDefinition ParseOpinion(IFuturemud world, StringStack ss)
	{
		if (!long.TryParse(ss.PopSpeech(), out var id) || world.ScriptedEvents.Get(id) is not { } template)
			throw new InvalidOperationException("Supply a Scripted Event template ID.");
		if (!int.TryParse(ss.PopSpeech(), out var prelude) || prelude < 0 || prelude > 525600 ||
		    !int.TryParse(ss.PopSpeech(), out var replies) || replies < 1 || replies > 525600)
			throw new InvalidOperationException("Supply investigation minutes (zero or more) and positive reply minutes.");
		long? Prog()
		{
			var token = ss.PopSpeech();
			if (token.EqualTo("none")) return null;
			return long.TryParse(token, out var value) && value > 0 ? value :
				throw new InvalidOperationException("Supply a numeric prog ID or none.");
		}
		var gate = Prog();
		var effect = Prog();
		List<int> steps = [];
		if (!ss.IsFinished)
		{
			if (!ss.PopSpeech().EqualTo("at") || ss.IsFinished)
				throw new InvalidOperationException("Use AT followed by increasing investigation minute offsets.");
			while (!ss.IsFinished)
			{
				if (!int.TryParse(ss.PopSpeech(), out var minute) || minute <= 0 || minute >= prelude || steps.Count >= 32)
					throw new InvalidOperationException("Use at most 32 positive offsets within the investigation.");
				steps.Add(minute);
			}
		}
		if (!steps.SequenceEqual(steps.Distinct().Order()) || prelude > 0 && effect is null || steps.Count > 0 && effect is null)
			throw new InvalidOperationException("Offsets must increase and an investigation requires an effect prog.");
		var choices = template.MultipleChoiceQuestions.SelectMany(x => x.Answers)
			.Select((_, i) => ($"answer{i + 1}", 1)).ToList();
		var plan = StoryDefinition.Capture(template, replies, 1, choices, gate, null, effect, []);
		plan = plan with { Opinion = true, PreludeMinutes = prelude, Developments = steps.ToArray() };
		new StoryCallbacks(world).Validate(plan);
		return plan;
	}
}
