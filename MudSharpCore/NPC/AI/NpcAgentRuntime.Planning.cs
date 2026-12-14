#nullable enable

using System.Text.Json;
using MudSharp.Effects.Concrete;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcAgentRuntime
{
	internal readonly record struct PlanSnapshot(long Revision, string ShortTerm, string LongTerm,
		NpcActivity? Activity, bool ReviewDue, Guid? DutyRevision, long ExperienceRevision = 0)
	{
		public static PlanSnapshot Capture(NpcEmbodiedIntentEffect intent, AIControlledAI? ai = null, DateTime now = default)
		{
			if (ai?.UsesPlanning != true)
				return new(intent.PlanRevision, intent.Agenda, intent.MediumGoal, null, false, null);
			var duty = intent.Work is { } work ? ai.Duty(work.Duty) : null;
			return new(intent.PlanRevision, intent.Agenda, intent.MediumGoal, intent.Activity,
				intent.Work?.ReviewUtc <= now, duty?.Revision, intent.ExperienceRevision);
		}
	}

	private static object Detail(NpcWorkingPlan work, AIControlledAI ai, DateTime now) => new
	{
		id = work.Id, state = work.State, priority = work.Priority, delivered = work.Delivered,
		duty = work.Duty, duty_changed = work.DutyChanged(ai), objective = work.Objective,
		considerations = work.Considerations, steps = work.Steps, delegation = work.Delegation,
		return_when = work.ReturnWhen, review_utc = work.ReviewUtc, report = work.Report,
		links = work.Links.Select(x => new { source = x.Source, relation = x.Relation, change = x.Change }),
		review_reason = work.ReviewReason(ai, now)
	};

	private bool ManageObjectives(Turn t, NpcEmbodiedIntentEffect intent, NpcEmbodiedProtocol.Call call,
		out string result)
	{
		result = "Not saved. Check id, capacity, priority, visible links, enabled delegation and done_when on the current step.";
		if (t.Level != "reasoning" || !t.AI.UsesPlanning) return false;
		var book = intent.Portfolio;
		var args = call.Args;
		var priority = args.GetProperty("priority").GetInt32();
		var now = Now;
		NpcPortfolio? next;
		if (call.Handler == NpcToolHandler.Objective)
		{
			var target = args.GetProperty("target").GetString()!;
			var action = args.GetProperty("action").GetString()!;
			if (book.Find(target) is not { } existing) return false;
			if (action != "priority" && priority != 0 && priority != existing.Priority)
			{
				result = $"For {action}, supply priority 0 or the existing priority {existing.Priority}. Use the priority action to change it.";
				return false;
			}
			if (action == "inspect")
			{
				result = JsonSerializer.Serialize(Detail(existing, t.AI, now));
				return false;
			}
			if (action == "resume" && existing.ReviewReason(t.AI, now) is { } reason)
			{
				result = $"Review required: {reason} Inspect and revise this id with working_plan.";
				return false;
			}
			if (action == "fulfil")
			{
				if (intent.FulfillablePromise(existing, now) is not { } promise)
				{
					result = "Requires reported delivery and one unchanged, unshared promise linked as motivation. Complete separately if appropriate.";
					return false;
				}
				intent.SavePortfolio(book.Manage(target, "complete", priority, now)!, release: promise);
				result = "Completed the objective and released the promise.";
				Outcome(t, result);
				return true;
			}
			next = book.Manage(target, action, priority, now);
		}
		else
		{
			var id = args.GetProperty("id").GetString()!;
			if (!NpcWorkingPlan.TryRead(args, t.AI, t.AI.Thinking.Level("routine", Policy, t.AI.Tier).Enabled, now,
				    out var plan, out var failure))
			{
				result = failure;
				return false;
			}
			var links = args.GetProperty("links").EnumerateArray().Select(x =>
				new NpcPlanLink(x.GetProperty("source").GetString()!, x.GetProperty("relation").GetString()!)).ToArray();
			if (plan is null && links.Length > 0) return false;
			next = plan is null ? book.Manage(id, "abandon", 0, now) : book.Write(plan, id,
				args.GetProperty("state").GetString()!, priority, links, t.SituationCues.Select(x => x.Entry.Id), now);
		}
		if (next is null) return false;
		intent.SavePortfolio(next);
		var change = next.Changes[^1];
		result = $"Objective {change.Source} {change.Event}. No physical action taken.";
		Outcome(t, result);
		return true;
	}

	internal static object PlanView(string level, NpcEmbodiedIntentEffect intent, AIControlledAI? ai = null,
		DateTime? utc = null, bool routineEnabled = true, bool reasoningEnabled = true, IReadOnlyList<SituationCue>? situations = null)
	{
		var plans = new Dictionary<string, object?> { ["immediate"] = Short(intent.NextStep, 240) };
		if (level is "routine" or "reasoning") plans["short_term"] = Short(intent.Agenda, 300);
		if (level == "reasoning") plans["long_term"] = Short(intent.MediumGoal, 300);
		if (level == intent.PendingReviewLevel) plans["review_requested"] = intent.PendingReviewReason;
		var now = utc ?? DateTime.UtcNow;
		if (ai is not null)
		{
			var immediate = intent.ReconsiderPlan(true, now, ai.SessionTimeout);
			var upcoming = level == "appraisal" ? null : intent.ReconsiderPlan(false, now, ai.SessionTimeout);
			if (immediate is not null || upcoming is not null)
				plans["reconsider"] = new
				{
					immediate, short_term = upcoming,
					check = level == "appraisal" ? "Pass changed circumstances up for review if relevant." :
						"Check these intentions against what already happened before acting. Clear or replace obsolete ones. A change of scene alone need not end a longer goal."
				};
		}
		if (ai?.UsesPlanning != true) return plans;
		if (situations is { Count: > 0 })
			plans["situations"] = situations.Select(x => x.View(level, now)).ToArray();
		var work = intent.Work;
		plans["revision"] = intent.PlanRevision;
		if (level != "appraisal")
			plans["short_term_source"] = intent.MirrorsWork ? "active objective" : "personal";
		var experience = intent.RecentExperience(now, ai.SessionTimeout).TakeLast(level switch
		{
			"appraisal" => 2, "routine" => 4, _ => 6
		}).Select(x => new
		{
			seconds_ago = (int)(now - x.At).TotalSeconds, tool = x.Tool, status = x.Status,
			during_objective = level == "reasoning" ? x.Objective : null,
			result = level == "appraisal" ? Short(x.Result, 90) : x.Result
		}).ToArray();
		if (experience.Length > 0) plans["recent_events_oldest_first"] = experience;
		var duty = (work is null ? null : ai.Duty(work.Duty)) ?? ai.Duties.FirstOrDefault();
		if (duty is not null && level != "reasoning")
			plans["responsibility"] = level == "appraisal" ? Short(duty.Description, 100) : duty.Description;
		if (level == "reasoning")
		{
			plans["periodic"] = ai.WakeInterval > TimeSpan.Zero && ai.Thinking.Route("periodic") != "off";
			plans["timed_reviews"] = ai.ReviewWakes
				? "One opportunity around each review time, subject to availability, waiting and quotas. Reassess before acting."
				: "Review times are reminders on another turn only. They cannot wake you.";
			var evidence = intent.ObjectiveEvidence.Select(x => new
			{
				during = x.Objective, tool = x.Tool, status = x.Status, result = x.Result, observed_utc = x.At
			}).ToArray();
			if (evidence.Length > 0) plans["last_actions_during_objectives"] = evidence;
			plans["can_delegate"] = routineEnabled;
			if (routineEnabled)
				plans["routine_grants"] = ai.Thinking.RoutineTools.Intersect(ai.EmbodiedTools).Order(StringComparer.Ordinal);
			plans["responsibilities"] = ai.Duties.Select(d => new { key = d.Key, priority = d.Priority, duty = d.Description });
			plans["working_plan"] = work is null ? null : Detail(work, ai, now);
			plans["can_fulfil"] = intent.Portfolio.Plans.Where(p => intent.FulfillablePromise(p, now) is not null)
				.Select(p => p.Id).ToArray();
			plans["recently_completed"] = intent.Portfolio.Changes
				.Where(c => c.Result is not null && c.At <= now && now - c.At < TimeSpan.FromHours(1))
				.TakeLast(3).Select(c => new { objective = c.Result, seconds_ago = (int)(now - c.At).TotalSeconds }).ToArray();
			plans["objective_slots_free"] = NpcPortfolio.Capacity - intent.Portfolio.Plans.Length;
			plans["other_objectives"] = intent.Portfolio.Plans.Where(x => x != work)
				.OrderByDescending(x => x.Priority).Select(x => new
				{
					id = x.Id, state = x.State, priority = x.Priority, objective = x.Objective,
					duty = x.Duty, delivered = x.Delivered, review = x.ReviewReason(ai, now)
				}).ToArray();
			plans["recent_changes"] = intent.Portfolio.Changes.TakeLast(5).Select(x =>
				new { source = x.Source, kind = x.Kind, change = x.Event, seconds_ago = (int)(now - x.At).TotalSeconds }).ToArray();
		}
		if (level is "appraisal" or "routine" && work is not null)
		{
			var changed = work.Links.Where(l => l.Change.Length > 0).ToArray();
			if (changed.Length > 0)
			{
				plans["review_needed"] = $"A {changed[0].Relation} changed ({changed[0].Change}). Reconsider the current step.";
				if (intent.NextStep == work.Current?.Task) plans["immediate"] = "";
			}
			if (level == "routine" && work.Links.Length > 0)
				plans["linked_situations"] = work.Links.Where(l => l.Source[0] == 's')
					.Select(l => new { source = l.Source, relation = l.Relation, change = l.Change }).ToArray();
		}
		if (level == "appraisal" && work is not null)
			plans["delegated"] = work.Delegated && work.ReviewReason(ai, now) is null && routineEnabled && reasoningEnabled;
		if (level == "routine" && work is not null)
		{
			if (!reasoningEnabled) plans["review_needed"] = "Working plan suspended while reasoning is disabled.";
			else if (work.ReviewReason(ai, now) is { } reason) plans["review_needed"] = reason;
			else if (work.Current is { } step)
				plans[work.Delegated ? "current_work" : "background_work"] = new
				{
					task = step.Task, done_when = step.DoneWhen, previous_observation = step.Observation,
					delegation = work.Delegation, return_when = work.ReturnWhen
				};
		}
		if (intent.Activity is { } activity)
			plans["activity"] = level == "appraisal" ? new { tool = activity.Tool, state = activity.State } :
				new { tool = activity.Tool, state = activity.State, outcome = activity.Outcome, started_utc = activity.StartedUtc };
		return plans;
	}

	internal static (string Level, string Handoff) PeriodicPlanRoute(AIControlledAI ai, NpcEmbodiedIntentEffect intent,
		string configured, bool routine, bool reasoning, DateTime now)
	{
		if (configured == "off") return ("off", "");
		if (ai.UsesPlanning && reasoning && intent.Work?.ReviewReason(ai, now) is { } reason)
			return ("reasoning", reason);
		if (intent.PendingReviewLevel == "reasoning" && reasoning || intent.PendingReviewLevel == "routine" && routine)
			return (intent.PendingReviewLevel, intent.PendingReviewReason);
		if (ai.UsesPlanning && reasoning && intent.Work is { } work)
		{
			if (work.Delegated && routine && configured != "appraisal") return ("routine", "Delegated work");
			if (configured == "routine" && (!work.Delegated || !routine)) return ("reasoning", "");
		}
		if (ai.UsesPlanning && reasoning && intent.Work is null && intent.Portfolio.Plans.Length > 0)
			return ("reasoning", "Review remaining objectives and choose whether to resume one.");
		// Being idle is not a request for more authority. Routine can ask to escalate
		// if it needs a decision that exceeds its current instructions or tools.
		return (configured, "");
	}

	private void ReportWork(Turn t, NpcEmbodiedIntentEffect intent, NpcEmbodiedProtocol.Call call)
	{
		if (!t.AI.UsesPlanning || intent.Work is not { Delegated: true } work ||
		    work.ReviewReason(t.AI, Now) is not null || !t.AI.Thinking.Level("reasoning", Policy, t.AI.Tier).Enabled)
		{
			Fail(t, "Delegation expired or report unavailable");
			return;
		}
		if (call.ProgressReport is not { } report)
		{
			const string message = "Report not saved. Retry report_progress with one observed fact in 1-200 characters.";
			if (!t.ReportRetried && t.Submissions < NpcEmbodiedProtocol.RoundLimit && Eligible(t) && _queue.Count < 128)
			{
				t.ReportRetried = true;
				t.Protocol!.Complete(call, message);
				Trace(t, "Report correction", message);
				t.Due = Now;
				EnqueueTurn(t);
				return;
			}
			Fail(t, message);
			return;
		}
		intent.SavePortfolio(intent.Portfolio.Report(work with { Report = report }, Now), report: true);
		Escalate(t, "reasoning", report);
	}

	internal static string PlanReceipt(long before, long after) => after == before
		? "No change. Empty or identical values leave the previous intentions and any review pending. Use [clear] for a finished intention."
		: $"Intentions updated (revision {after}). No physical action taken.";

	private bool ApplyTierPlan(Turn t, NpcEmbodiedIntentEffect intent, NpcEmbodiedProtocol.Call call, bool completed = false)
	{
		string Field(string key) => call.Args.TryGetProperty(key, out var value) ? value.GetString()!.Trim() : "";
		var shortPlan = Field("goal");
		var longPlan = Field("medium_goal");
		var instruction = Field("instruction");
		var interpretation = Field("interpretation");
		var reasoning = t.Level == "reasoning";
		if (!reasoning && (t.Level != "routine" || longPlan.Length > 0 || instruction.Length > 0 ||
		    interpretation.Length > 0 || shortPlan.Length > 0 && t.AI.Thinking.Level("reasoning", Policy, t.AI.Tier).Enabled))
		{
			Fail(t, "Plan edit outside tier authority");
			return false;
		}

		bool TooLong(string value, string setting) => value.Length > 0 && value is not ("[clear]" or "[confirm]") &&
			value.Length > t.AI.Gameworld.GetStaticInt(setting);
		if (TooLong(shortPlan, "MaximumShortTermPlanLength") || TooLong(longPlan, "MaximumLongTermPlanLength"))
		{
			Fail(t, "Character plan exceeds the world's length limit");
			return false;
		}

		intent.RevisePlan(shortPlan, completed ? "[clear]" : Field("next_step"), instruction, longPlan, interpretation, t.Level, Now);
		return true;
	}
}
