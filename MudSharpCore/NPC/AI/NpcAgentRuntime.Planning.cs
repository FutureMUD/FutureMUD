#nullable enable

using MudSharp.Effects.Concrete;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcAgentRuntime
{
	internal readonly record struct PlanSnapshot(long Revision, string ShortTerm, string LongTerm)
	{
		public static PlanSnapshot Capture(NpcEmbodiedIntentEffect intent) => new(intent.PlanRevision, intent.Agenda, intent.MediumGoal);
	}

	internal static object PlanView(string level, NpcEmbodiedIntentEffect intent)
	{
		var plans = new Dictionary<string, string> { ["immediate"] = Short(intent.NextStep, 240) };
		if (level is "routine" or "reasoning") plans["short_term"] = Short(intent.Agenda, 300);
		if (level == "reasoning") plans["long_term"] = Short(intent.MediumGoal, 300);
		if (level == intent.PendingReviewLevel) plans["review_requested"] = intent.PendingReviewReason;
		return plans;
	}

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

		bool TooLong(string value, string setting) => value.Length > 0 && value != "[clear]" &&
			value.Length > t.AI.Gameworld.GetStaticInt(setting);
		if (TooLong(shortPlan, "MaximumShortTermPlanLength") || TooLong(longPlan, "MaximumLongTermPlanLength"))
		{
			Fail(t, "Character plan exceeds the world's length limit");
			return false;
		}

		intent.RevisePlan(shortPlan, completed ? "[clear]" : Field("next_step"), instruction, longPlan, interpretation, t.Level);
		if (call.Name == "plan" && intent.PendingReviewLevel == t.Level) intent.ResolvePlanReview();
		return true;
	}
}
