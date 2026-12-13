#nullable enable
using System.Globalization;

namespace MudSharp.NPC.AI;

internal sealed record NpcPlanLink(string Source, string Relation, string Change = "")
{
	internal bool Valid => (NpcPortfolio.ValidId(Source, 'o') || NpcPortfolio.ValidId(Source, 's')) &&
		Relation is "motivation" or "constraint" or "dependency" &&
		(Change.Length == 0 || NpcPlanChange.ValidEvent(Change));
}

internal sealed record NpcPlanChange(string Source, string Kind, string Event, DateTime At, string? Result = null)
{
	internal static bool ValidEvent(string value) => value is "created" or "revised" or "expired" or "released"
		or "resolved" or "evicted" or "suspended" or "resumed" or "completed" or "abandoned" or "monitoring"
		or "reprioritised" or "reported" or "delivered";

	internal XElement Save() => new("Change", new XAttribute("source", Source), new XAttribute("kind", Kind),
		new XAttribute("event", Event), new XAttribute("at", At), Result);

	internal static NpcPlanChange? Load(XElement e)
	{
		var kind = (string?)e.Attribute("kind") ?? "";
		var id = (string?)e.Attribute("source") ?? "";
		var action = (string?)e.Attribute("event") ?? "";
		if (kind is not ("promise" or "obstacle" or "belief" or "objective") ||
		    !NpcPortfolio.ValidId(id, kind == "objective" ? 'o' : 's') || !ValidEvent(action) ||
		    !DateTime.TryParse((string?)e.Attribute("at"), CultureInfo.InvariantCulture,
			    DateTimeStyles.RoundtripKind, out var at) || at.Kind != DateTimeKind.Utc) return null;
		var result = kind == "objective" && action == "completed" && e.Value.Length is > 0 and <= 200 &&
		             !e.Value.Any(char.IsControl) ? e.Value : null;
		return new(id, kind, action, at, result);
	}
}

/// <summary>Immutable per-body objectives. Only model choices select work. No actions are queued here.</summary>
internal sealed record NpcPortfolio(NpcWorkingPlan[] Plans, NpcPlanChange[] Changes)
{
	internal const int Capacity = 4;
	private const int HistoryLimit = 10;
	internal static readonly NpcPortfolio Empty = new([], []);
	internal static string NewId(char prefix) => prefix + Guid.NewGuid().ToString("N")[..12];
	internal static bool ValidId(string value, char prefix) =>
		value.Length == 13 && value[0] == prefix && value.AsSpan(1).IndexOfAnyExcept("0123456789abcdef") < 0;

	internal NpcWorkingPlan? Active => Plans.FirstOrDefault(x => x.State == "active");
	internal NpcWorkingPlan? Find(string id) => Plans.FirstOrDefault(x => x.Id == id);

	internal NpcPortfolio Notify(string id, string kind, string action, DateTime now, string? result = null)
	{
		// Keep dirty links until Reasoning revises their owner, even if the event rolls out of history.
		var plans = Plans.Select(p => p.Links.Any(l => l.Source == id)
			? p with { Links = p.Links.Select(l => l.Source == id ? l with { Change = action } : l).ToArray() }
			: p).ToArray();
		return new(plans, [.. Changes.TakeLast(HistoryLimit - 1), new(id, kind, action, now, result)]);
	}

	private bool Cyclic(string id, HashSet<string> path)
	{
		if (!path.Add(id)) return true;
		if (Find(id)?.Links.Any(x => x.Source[0] == 'o' && Cyclic(x.Source, path)) == true) return true;
		path.Remove(id);
		return false;
	}

	// Validate model references against this particular observation. Situation ids never
	// resolve hidden subjects, and an archived id cannot resurrect a finished objective.
	internal NpcPortfolio? Write(NpcWorkingPlan plan, string id, string state, int priority,
		NpcPlanLink[] links, IEnumerable<string> visible, DateTime now)
	{
		var previous = Find(id);
		if (id == "new" ? Plans.Length >= Capacity : previous is null) return null;
		var next = plan with { Id = previous?.Id ?? plan.Id, Priority = priority, State = state, Links = links };
		// A person can leave while work promised to them continues. Retain an unchanged
		// link on this plan only. A lifecycle notification changes record equality.
		if (!next.Valid || links.Any(x => x.Change.Length > 0 ||
		    Find(x.Source) is null && !visible.Contains(x.Source, StringComparer.Ordinal) &&
		    previous?.Links.Contains(x) != true)) return null;
		var result = Replace(next, previous is null ? "created" : "revised", now);
		return result.Cyclic(next.Id, []) ? null : result;
	}

	private NpcPortfolio Replace(NpcWorkingPlan plan, string action, DateTime now)
	{
		var book = this;
		if (plan.State == "active" && Active is { } old && old.Id != plan.Id)
			book = Replace(old with { State = "suspended" }, "suspended", now);
		// A resume can itself suspend an objective this assignment relies on.
		if (action == "resumed" && book != this && book.Find(plan.Id) is { } updated)
			plan = updated with { State = "active" };
		var plans = book.Plans.Where(p => p.Id != plan.Id).Append(plan).ToArray();
		return (book with { Plans = plans }).Notify(plan.Id, "objective", action, now);
	}

	internal NpcPortfolio? Manage(string id, string action, int priority, DateTime now)
	{
		if (Find(id) is not { } plan) return null;
		// The strict schema requires a priority on every call. Only "priority" may change it.
		if (action != "priority" && priority != 0 && priority != plan.Priority) return null;
		return action switch
		{
			"resume" when plan.State != "active" => Replace(plan with { State = "active" }, "resumed", now),
			"suspend" when plan.State != "suspended" => Replace(plan with { State = "suspended" }, "suspended", now),
			"monitor" when plan.State != "monitoring" => Replace(plan with { State = "monitoring" }, "monitoring", now),
			"priority" when priority is >= 1 and <= 9 => Replace(plan with { Priority = priority }, "reprioritised", now),
			"complete" or "abandon" => (this with { Plans = Plans.Where(p => p.Id != id).ToArray() })
				.Notify(id, "objective", action == "complete" ? "completed" : "abandoned", now, action == "complete" ? plan.Objective : null),
			_ => null
		};
	}

	internal NpcPortfolio Delivered(string id, DateTime now) =>
		Find(id) is { Delivered: false } plan ? Replace(plan with { Delivered = true }, "delivered", now) : this;

	internal NpcPortfolio Report(NpcWorkingPlan plan, DateTime now)
	{
		if (Active is not { Delegated: true } prior || plan.Report.Length == 0 ||
		    prior with { Report = plan.Report } != plan || !plan.Valid)
			throw new InvalidOperationException("A routine report cannot revise a working plan.");
		return Replace(plan, "reported", now);
	}

	internal XElement? Save() => Plans.Length + Changes.Length == 0 ? null :
		new XElement("Portfolio", Plans.Select(x => x.Save()), Changes.Select(x => x.Save()));

	internal static NpcPortfolio Load(XElement? data, XElement? legacy)
	{
		if (data is null) return NpcWorkingPlan.Load(legacy) is { } single ? new([single], []) : Empty;
		var plans = data.Elements("WorkingPlan").Take(Capacity + 1).Select(NpcWorkingPlan.Load)
			.OfType<NpcWorkingPlan>().ToArray();
		if (plans.Length > Capacity || plans.Count(x => x.State == "active") > 1 ||
		    plans.Select(x => x.Id).Distinct().Count() != plans.Length) return Empty;
		var result = new NpcPortfolio(plans, data.Elements("Change").TakeLast(HistoryLimit)
			.Select(NpcPlanChange.Load).OfType<NpcPlanChange>().ToArray());
		return plans.Any(x => result.Cyclic(x.Id, [])) ? Empty : result;
	}
}
