#nullable enable
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MudSharp.NPC.AI;

internal sealed record NpcWorkStep(
	[property: JsonPropertyName("task")] string Task,
	[property: JsonPropertyName("state")] string State,
	[property: JsonPropertyName("observation")] string Observation,
	[property: JsonPropertyName("done_when")] string DoneWhen);

/// <summary>Private intentions and reported beliefs. Nothing here is an executable queue or a game permission.</summary>
internal sealed record NpcWorkingPlan(string Duty, Guid DutyRevision, string Objective, string[] Considerations,
	NpcWorkStep[] Steps, string Delegation, string ReturnWhen, DateTime? ReviewUtc, string Report)
{
	internal string Id { get; init; } = NpcPortfolio.NewId('o');
	internal string State { get; init; } = "active";
	internal int Priority { get; init; } = 5;
	internal bool Delivered { get; init; }
	internal NpcPlanLink[] Links { get; init; } = [];

	internal NpcWorkStep? Current => Steps.FirstOrDefault(s => s.State == "current");
	internal bool Delegated => Delegation.Length != 0 && Report.Length == 0;
	internal bool DutyChanged(AIControlledAI ai) => Duty.Length > 0 && ai.Duty(Duty)?.Revision != DutyRevision;

	internal string? ReviewReason(AIControlledAI ai, DateTime now)
	{
		if (DutyChanged(ai)) return "The standing responsibility changed. Reconsider this plan.";
		if (Links.FirstOrDefault(x => x.Change.Length > 0) is { } link)
			return $"{link.Relation} {link.Source} {link.Change}. Reconsider this objective.";
		if (Delivered) return "You reported delivering the result in conversation. Check whether to fulfil, complete or revise for follow-up.";
		if (Report.Length > 0) return Report;
		if (ReviewUtc <= now) return "This plan reached its review time. Revise or retire it before continuing.";
		return null;
	}

	private const int ConsiderationLimit = 120;
	private const int TaskLimit = 140;
	private const int ObservationLimit = 120;
	private const int ConditionLimit = 140;

	private static bool Text(string value, int max) => value.Length <= max && !value.Any(char.IsControl);
	internal bool Valid => NpcPortfolio.ValidId(Id, 'o') && Priority is >= 1 and <= 9 &&
		State is "active" or "pending" or "monitoring" or "suspended" &&
		Links.Length <= 4 && Links.Select(x => x.Source).Distinct().Count() == Links.Length &&
		Links.All(x => x.Valid && x.Source != Id) && Text(Duty, 24) && (Duty.Length == 0) == (DutyRevision == Guid.Empty) &&
		Objective.Length > 0 && Text(Objective, 200) && Considerations.Length <= 3 &&
		Considerations.All(x => x.Length > 0 && Text(x, ConsiderationLimit)) &&
		Steps.Length is > 0 and <= 6 && Steps.Count(x => x.State == "current") <= 1 &&
		Steps.All(x => x.Task.Length > 0 && Text(x.Task, TaskLimit) && Text(x.Observation, ObservationLimit) && Text(x.DoneWhen, ConditionLimit) &&
			x.State is "pending" or "current" or "blocked" or "done") &&
		Text(Delegation, 200) && Text(ReturnWhen, 140) && Text(Report, 240) &&
		(Delegation.Length == 0 ? ReturnWhen.Length == 0 : Current is not null && ReturnWhen.Length > 0);

	internal static bool TryRead(JsonElement args, AIControlledAI ai, bool routineEnabled, DateTime now,
		out NpcWorkingPlan? result) => TryRead(args, ai, routineEnabled, now, out result, out _);

	internal static bool TryRead(JsonElement args, AIControlledAI ai, bool routineEnabled, DateTime now,
		out NpcWorkingPlan? result, out string failure)
	{
		result = null;
		failure = "Not saved. Check duty, delegation, steps, done_when for the current step and review_minutes.";
		string Field(string key) => args.GetProperty(key).GetString()!.Trim();
		var key = Field("duty");
		var objective = Field("objective");
		var notes = args.GetProperty("considerations").EnumerateArray().Select(x => x.GetString()!.Trim()).ToArray();
		if (notes.Length > 3 || notes.Any(x => x.Length > ConsiderationLimit))
		{
			failure = $"Not saved. Use at most 3 considerations of {ConsiderationLimit} characters each. " +
			          $"Received {notes.Length}, longest {notes.Max(x => x.Length)}. Use short, separate points.";
			return false;
		}
		var steps = args.GetProperty("steps").EnumerateArray().Select(x => new NpcWorkStep(
			x.GetProperty("task").GetString()!.Trim(), x.GetProperty("state").GetString()!,
			x.GetProperty("observation").GetString()!.Trim(), x.GetProperty("done_when").GetString()!.Trim())).ToArray();
		foreach (var step in steps)
		{
			if (step.Task.Length > TaskLimit || step.Observation.Length > ObservationLimit || step.DoneWhen.Length > ConditionLimit)
			{
				failure = $"Not saved. Shorten the step. Characters used/limit: task {step.Task.Length}/{TaskLimit}, " +
				          $"observation {step.Observation.Length}/{ObservationLimit}, done_when {step.DoneWhen.Length}/{ConditionLimit}. " +
				          "Split long work into short steps.";
				return false;
			}
			if (step.State == "current" && step.DoneWhen.Length == 0) return false;
		}
		var delegation = Field("delegation");
		var when = Field("return_when");
		var minutes = args.GetProperty("review_minutes").GetInt32();
		if (args.GetProperty("operation").GetString() == "clear")
			return key.Length + objective.Length + notes.Length + steps.Length + delegation.Length + when.Length == 0 && minutes == 0;
		if (args.GetProperty("operation").GetString() != "replace") return false;
		var duty = ai.Duty(key);
		if (key.Length > 0 && duty is null || minutes is < 0 or > 1440 ||
		    delegation.Length > 0 && !routineEnabled) return false;
		var candidate = new NpcWorkingPlan(key, duty?.Revision ?? Guid.Empty, objective, notes, steps, delegation,
			when, minutes == 0 ? null : now.AddMinutes(minutes), "");
		if (!candidate.Valid) return false;
		result = candidate;
		return true;
	}

	internal XElement Save() => new("WorkingPlan",
		new XAttribute("id", Id), new XAttribute("state", State), new XAttribute("priority", Priority), new XAttribute("delivered", Delivered),
		new XAttribute("duty", Duty), new XAttribute("revision", DutyRevision),
		ReviewUtc.HasValue ? new XAttribute("review", ReviewUtc.Value.ToString("O", CultureInfo.InvariantCulture)) : null,
		Links.Select(x => new XElement("Link", new XAttribute("source", x.Source),
			new XAttribute("relation", x.Relation), new XAttribute("change", x.Change))),
		new XElement("Objective", Objective), Considerations.Select(x => new XElement("Consideration", x)),
		Steps.Select(x => new XElement("Step", new XAttribute("state", x.State),
			new XElement("Task", x.Task), new XElement("Observation", x.Observation), new XElement("DoneWhen", x.DoneWhen))),
		new XElement("Delegation", Delegation), new XElement("ReturnWhen", ReturnWhen), new XElement("Report", Report));

	internal static NpcWorkingPlan? Load(XElement? data)
	{
		if (data is null || !Guid.TryParse((string?)data.Attribute("revision"), out var revision)) return null;
		DateTime? review = null;
		if (data.Attribute("review") is { } time)
		{
			if (!DateTime.TryParseExact(time.Value, "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind,
				    out var parsed) || parsed.Kind != DateTimeKind.Utc) return null;
			review = parsed;
		}
		var plan = new NpcWorkingPlan((string?)data.Attribute("duty") ?? "", revision,
			data.Element("Objective")?.Value ?? "", data.Elements("Consideration").Take(4).Select(x => x.Value).ToArray(),
			data.Elements("Step").Take(7).Select(x => new NpcWorkStep(x.Element("Task")?.Value ?? "",
				(string?)x.Attribute("state") ?? "", x.Element("Observation")?.Value ?? "",
				x.Element("DoneWhen")?.Value ?? "")).ToArray(),
			data.Element("Delegation")?.Value ?? "", data.Element("ReturnWhen")?.Value ?? "", review,
			data.Element("Report")?.Value ?? "");
		if (data.Attribute("id") is { } id)
		{
			if (!int.TryParse((string?)data.Attribute("priority"), NumberStyles.None, CultureInfo.InvariantCulture,
				    out var priority)) return null;
			plan = plan with
			{
				Delivered = (string?)data.Attribute("delivered") == "true",
				Id = id.Value, Priority = priority, State = (string?)data.Attribute("state") ?? "",
				Links = data.Elements("Link").Take(5).Select(x => new NpcPlanLink(
					(string?)x.Attribute("source") ?? "", (string?)x.Attribute("relation") ?? "",
					(string?)x.Attribute("change") ?? "")).ToArray()
			};
		}
		return plan.Valid ? plan : null;
	}
}
