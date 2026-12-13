#nullable enable
using System.Text;
using System.Text.Json;
using MudSharp.Character;

namespace MudSharp.NPC.AI;

/// <summary>
/// One character-memory slot per recognised person. The NPC labels its own delivered
/// speech and directed actions. Its reading of a reply cannot establish that somebody
/// agreed to or performed a world action.
/// </summary>
internal sealed class NpcExchangeMemory
{
	internal const string Key = "social.exchanges.1";
	internal const string Title = "Exchanges";
	private const int Capacity = 3;
	private const string Pending = "unanswered";
	private static readonly string[] Reactions = ["interested", "resisted", "closed", "accepted", "reopened"];

	internal sealed record Revision(string? Data, string NextStep)
	{
		internal bool Advances(bool saved, NpcAgentRuntime.PlanSnapshot observed, NpcAgentRuntime.PlanSnapshot current) =>
			saved && NextStep.Length != 0 && observed == current;
	}

	internal sealed record Entry(string Approach, string Reaction, string Insight, string Excerpt,
		string EarlierInsight = "", string EarlierExcerpt = "")
	{
		internal bool HasEarlier => EarlierInsight.Length > 0 || EarlierExcerpt.Length > 0;

		internal Entry Reassess(string reaction, string insight, string heard)
		{
			// Keep the other side of a change of heart in the single historical
			// slot. Refining an objection into a refusal needn't erase a prior yes.
			// Only the model's typed readings matter here, never the words used.
			static bool Reluctant(string reading) => reading is "resisted" or "closed";
			var remember = Reaction != Pending && Reaction != reaction &&
			               (!HasEarlier || Reluctant(Reaction) != Reluctant(reaction));
			return new(Approach, reaction, insight, heard, remember ? Insight : EarlierInsight,
				remember ? Excerpt : EarlierExcerpt);
		}

		// Control characters cannot occur in the fields. Omit the optional verbatim
		// excerpt before losing a more valuable judgement under a small byte limit.
		internal string Encode(bool includeQuote, bool includeEarlier = false)
		{
			var line = Reaction == Pending ? $"{Reaction}\t{Approach}" : $"{Reaction}\t{Approach}\t{Insight}";
			var priorQuote = includeEarlier && includeQuote && EarlierExcerpt.Length > 0;
			var earlier = priorQuote || includeEarlier && EarlierInsight.Length > 0;
			var quote = includeQuote || Reaction != Pending && Insight.Length == 0 ? Excerpt : "";
			if (quote.Length != 0 || earlier) line += (Reaction == Pending ? "\t\t" : "\t") + quote;
			if (earlier) line += "\t" + EarlierInsight;
			if (priorQuote) line += "\t" + EarlierExcerpt;
			return line;
		}

		internal static Entry? Decode(string line)
		{
			var fields = line.Split('\t');
			if (fields.Length is < 2 or > 6 || !Valid(fields[1], 72)) return null;
			var insight = fields.Length >= 3 ? fields[2] : "";
			var excerpt = fields.Length >= 4 ? fields[3] : "";
			var earlier = fields.Length >= 5 ? fields[4] : "";
			var priorQuote = fields.Length == 6 ? fields[5] : "";
			if ((fields.Length == 4 || excerpt.Length > 0) && !Valid(excerpt, 64)) return null;
			if ((fields.Length == 5 || earlier.Length > 0) && !Valid(earlier, 100)) return null;
			if (fields.Length == 6 && !Valid(priorQuote, 64)) return null;
			if (fields[0] == Pending)
			{
				if (insight.Length != 0 || fields.Length > 4) return null;
			}
			else if (!Reactions.Contains(fields[0]) || (insight.Length == 0 ? excerpt.Length == 0 : !Valid(insight, 100)))
				return null;
			return new(fields[1], fields[0], insight, excerpt, earlier, priorQuote);
		}
	}

	internal static bool IsExchange(NpcAgentMemoryNote note) => note.NoteKey == Key;

	private static bool Valid(string value, int length) =>
		value.Length <= length && !string.IsNullOrWhiteSpace(value) && !value.Any(char.IsControl);

	private static string Excerpt(string text)
	{
		var line = NpcAgentProtocol.UnwrapSpeech(text);
		if (line.Length <= 64) return line;
		var end = char.IsHighSurrogate(line[63]) ? 63 : 64;
		var gap = line.LastIndexOf(' ', end - 1);
		if (line[end] != ' ' && gap >= 44) end = gap;
		return line[..end].TrimEnd();
	}

	private readonly bool _canAdvance;
	internal long Subject { get; }
	internal NpcAgentMemoryNote? Previous { get; }
	internal IReadOnlyList<Entry> Entries { get; }
	internal IReadOnlyDictionary<string, string>? Sources { get; }

	internal NpcExchangeMemory(long subject, IEnumerable<NpcAgentMemoryNote> notes, DateTime? heardAt,
		string speech, bool canAdvance = false, IReadOnlyDictionary<string, string>? heard = null)
	{
		Subject = subject;
		_canAdvance = canAdvance;
		Previous = notes.FirstOrDefault(n => n.Store == NpcAgentMemoryStore.Character &&
			n.SubjectId == subject && IsExchange(n));
		Entries = Previous?.Text.Split('\n').Take(Capacity).Select(Entry.Decode).OfType<Entry>().ToArray() ?? [];
		// Do not treat a remark already queued before the previous speech as its answer.
		if (Previous is not null && heardAt > Previous.UpdatedOn && Entries.Count != 0 &&
		    (heard ?? NpcBelief.Sources(speech)) is { Count: > 0 } sources) Sources = sources;
	}

	private static string Handle(int index) => $"a{index + 1}";

	internal IEnumerable<string> Assessments => Entries.SelectMany((_, index) =>
		Reactions.Select(result => $"{result}:{Handle(index)}"));

	internal object? Describe(string level, string person)
	{
		if (Entries.Count == 0) return null;
		if (level == "appraisal")
		{
			var cue = Entries.FirstOrDefault(e => e.Reaction != Pending) ?? Entries[0];
			return new { person, your_reading = cue.Reaction };
		}
		if (level == "routine")
			return new { person, recent = Entries.Take(2).Select(e =>
				new { tried = e.Approach, your_reading = e.Reaction, learned = e.Insight }) };
		// Without new speech, a remembered question can sound like an instruction
		// to act now. Keep the NPC's reading but leave the old utterance in memory.
		if (Sources is null)
			return new
			{
				person,
				past_exchanges = Entries.Select(e => new
				{
					tried = e.Approach, your_reading = e.Reaction, learned = e.Insight,
					earlier_impression = e.EarlierInsight.Length == 0 ? null : e.EarlierInsight
				})
			};
		return new
		{
			person,
			newest_first = Entries.Select((e, i) => new
			{
				id = Handle(i), tried = e.Approach,
				earlier = !e.HasEarlier ? null : new
				{
					learned = e.EarlierInsight, words_you_heard = e.EarlierExcerpt
				},
				latest = new
				{
					your_reading = e.Reaction, learned = e.Insight,
					excerpt_of = e.Excerpt.Length == 0 ? null : e.Reaction == Pending ? "what you said" : "what you heard",
					excerpt = e.Excerpt
				}
			})
		};
	}

	// These fields extend actions and deliberate silence without an extra provider round.
	internal string AddFields(NpcToolSchema schema, NpcCapability tool)
	{
		if (tool.Native is { Directed: true })
		{
			schema.Field("approach");
			return " If this is a deliberate approach to the person in focus, name what you are trying with them in approach (max 72 characters). Otherwise leave it empty.";
		}
		var handler = tool.Handler;
		if (handler is not (NpcToolHandler.Speak or NpcToolHandler.Wait)) return "";
		var help = "";
		if (handler == NpcToolHandler.Speak)
		{
			schema.Field("approach");
			help = " In approach name what you are trying with this person, including a different offer or change of tack (max 72 characters). Empty for ordinary talk, acknowledgements or closing the conversation.";
		}
		if (Sources is null) return help;
		schema.Choice("assessment", Assessments.Prepend("none"));
		schema.Choice("reply_source", Sources.Keys);
		schema.Field("insight");
		help += " Assess an earlier approach by id only if these words change your reading of that specific attempt. Accepting an alternative can leave the original refusal intact. Use closed for a spent avenue, resisted for an obstacle. Choose the relevant reply_source from belief_sources and give a private insight about what matters or could change things (max 100 characters). For no change use assessment none and empty insight.";
		if (_canAdvance && schema.Fields.ContainsKey("next_step"))
		{
			schema.Choice("step_effect", ["keep", "replace", "finish"]);
			help += " Independently, if this reply advances your immediate plan, identify the words in reply_source. Use replace with next_step for what to do AFTER this response, or finish to clear a completed step. For unrelated interruptions keep. Your short-term goal stays in place.";
		}
		return help;
	}

	internal Revision? Update(JsonElement args, string? spoken, int byteLimit)
	{
		var attempt = spoken is not null && Excerpt(spoken) is { } said && Valid(said, 64)
			? Attempt(args, said) : null;
		if (Sources is null || !args.TryGetProperty("reply_source", out var source) ||
		    !Sources.TryGetValue(source.GetString()!, out var quote) ||
		    !args.TryGetProperty("assessment", out var choice))
			return Fit(byteLimit, attempt);

		// A new request can change what we ought to do without changing what we
		// think of the last attempt. Do not replace the old reading in that case.
		if (choice.GetString() == "none") return Fit(byteLimit, attempt, RequestedStep(args));
		if (choice.GetString()?.Split(':') is [var result, var handle] && Reactions.Contains(result) &&
		    args.TryGetProperty("insight", out var meaning) && meaning.GetString()?.Trim() is { } insight &&
		    (insight.Length == 0 || Valid(insight, 100)) && Excerpt(quote) is { } heard && Valid(heard, 64))
		{
			for (var i = 0; i < Entries.Count; i++)
			{
				if (Handle(i) != handle) continue;
				var review = Entries[i].Reassess(result, insight, heard);
				return Fit(byteLimit, attempt, RequestedStep(args), review, i);
			}
		}
		return Fit(byteLimit, attempt);
	}

	private string RequestedStep(JsonElement args)
	{
		if (!_canAdvance || !args.TryGetProperty("step_effect", out var effect)) return "";
		if (effect.GetString() == "finish") return "[clear]";
		return effect.GetString() == "replace" && args.TryGetProperty("next_step", out var field) &&
		       field.GetString()?.Trim() is { } step && !step.Equals("[clear]", StringComparison.OrdinalIgnoreCase) &&
		       Valid(step, 240) ? step : "";
	}

	private static Entry? Attempt(JsonElement args, string said) =>
		args.TryGetProperty("approach", out var label) &&
		label.GetString()?.Trim() is { } approach && Valid(approach, 72)
			? new(approach, Pending, "", said) : null;

	// The model can label its purpose. Only the native receipt identifies the recipient.
	// Do not turn the action into a quotation or infer the recipient's response.
	internal Revision? AfterAction(JsonElement args, NpcToolOutcome outcome, ICharacter? person, int byteLimit) =>
		outcome.Succeeded && person is not null && ReferenceEquals(outcome.Recipient, person)
			? Fit(byteLimit, Attempt(args, "")) : null;

	private Revision? Fit(int byteLimit, Entry? attempt, string next = "", Entry? reviewed = null, int index = -1)
	{
		if (attempt is null && reviewed is null) return next.Length == 0 ? null : new Revision(null, next);

		// Fit the new assessment, then the new attempt. Prefer past lessons over
		// unanswered appeals. Preserve the order of the entries actually retained.
		var saved = new List<(int Order, Entry Experience)>();
		var available = byteLimit - Encoding.UTF8.GetByteCount(Title);
		void Keep(int order, Entry entry)
		{
			if (saved.Count >= Capacity) return;
			var size = Encoding.UTF8.GetByteCount(entry.Encode(false)) + (saved.Count > 0 ? 1 : 0);
			if (size > available) return;
			available -= size;
			saved.Add((order, entry));
		}
		if (reviewed is not null) Keep(1, reviewed);
		var assessed = saved.Count != 0;
		if (!assessed) index = -1;
		if (attempt is not null) Keep(0, attempt);
		if (saved.Count == 0) return null;
		foreach (var i in Enumerable.Range(0, Entries.Count).Where(i => i != index)
			         .OrderBy(i => Entries[i].Reaction == Pending))
			Keep(i + 2, Entries[i]);

		var lines = new SortedDictionary<int, string>();
		foreach (var (order, entry) in saved.OrderBy(item => item.Experience.Reaction == Pending))
		{
			var summary = entry.Encode(false);
			lines[order] = summary;
			// The earlier reason for a reversal may matter after another change of circumstances.
			string[] details = !entry.HasEarlier
				? [entry.Encode(true)]
				: [entry.Encode(true, true), (entry with { EarlierExcerpt = "" }).Encode(true, true),
					entry.Encode(false, true), entry.Encode(true)];
			foreach (var detail in details)
			{
				var cost = Encoding.UTF8.GetByteCount(detail) - Encoding.UTF8.GetByteCount(summary);
				if (cost > available) continue;
				lines[order] = detail;
				available -= cost;
				break;
			}
		}
		return new(string.Join('\n', lines.Values), reviewed is not null && !assessed ? "" : next);
	}

	internal bool Commit(Revision change, long ai, long body, IReadOnlyDictionary<long, string> documents,
		NpcAgentMemoryLimits limits, DateTime now)
	{
		// A step-only follow-up still depends on the exact exchange the model saw.
		// Do not refresh the note's age or resurrect a cleared or revoked memory.
		if (change.Data is null)
			return Previous is not null && NpcAgentStore.ReadMemory(ai, body, NpcAgentMemoryStore.Character,
				Subject, documents).Contains(Previous);

		return NpcAgentStore.WriteMemory(ai, body, NpcAgentMemoryStore.Character, Subject,
			Key, Title, change.Data, documents, limits, now, Previous);
	}
}

internal sealed partial class NpcAgentRuntime
{
	// A directed exchange has an explicit listener. A room remark or an unsolicited
	// offer can only be attributed when there is one visible interlocutor.
	private static bool ExchangeFocus(Turn t, long subject)
	{
		if (!t.AI.UsesExchangeMemory || t.AddressedElsewhere || t.MemoryVisitor is not { } person ||
		    person.RoomLayer != t.Npc.RoomLayer || NpcAgentSpeech.RecognisedSubjectId(t.Npc, person) != subject)
			return false;
		if (t.Speaker is not null)
		{
			if (t.Subject != subject || !ReferenceEquals(t.Speaker, person)) return false;
			if (ReferenceEquals(t.Addressee, t.Npc) || t.Wake == "followup") return true;
		}
		return !t.Npc.Location.LayerCharacters(t.Npc.RoomLayer)
			.Any(x => x != t.Npc && x != person && t.Npc.CanSee(x));
	}

	private static object? ExchangeView(Turn t)
	{
		t.Exchanges = null;
		t.ExchangeDiagnostic = "";
		if (t.Level == "legacy" || t.MemorySubject is not { } subject || !ExchangeFocus(t, subject)) return null;
		var exchanges = new NpcExchangeMemory(subject, t.RecallCandidates!,
			t.Level == "reasoning" ? t.HeardAt : null, t.Text,
			t.Speaker is not null && !t.AI.UsesPlanning && t.ObservedPlan.ShortTerm.Length > 0, t.BeliefSources);
		if (t.Level == "reasoning" || exchanges.Entries.Count != 0) t.Exchanges = exchanges;
		if (exchanges.Sources is not null) t.BeliefSources ??= exchanges.Sources;
		var view = exchanges.Describe(t.Level, Short(t.MemoryVisitor!.HowSeen(t.Npc, colour: false).RawText(), 80));
		if (view is not null) t.ExchangeDiagnostic = $"Exchanges {JsonSerializer.Serialize(view)} ";
		return view;
	}

	private void RememberExchange(Turn t, NpcEmbodiedProtocol.Call call, string? spoken, NpcToolOutcome? action = null)
	{
		if (t.Level != "reasoning" || t.Exchanges is not { } memory || !ExchangeFocus(t, memory.Subject) ||
		    t.Cancelled || !ReferenceEquals(Definition(t.Npc), t.AI)) return;
		var ai = t.AI;
		var limits = ai.EffectiveMemoryLimits(Policy);
		var revision = action is { } outcome
			? memory.AfterAction(call.Args, outcome, t.MemoryVisitor, limits.MaxBytesPerCharacterNote)
			: memory.Update(call.Args, spoken, limits.MaxBytesPerCharacterNote);
		if (revision is null) return;
		var saved = memory.Commit(revision, ai.Id, Id(t.Npc), _references.Fingerprints(ai), limits, Now);
		if (!saved) Trace(t, "Exchange", "Memory changed or limits exceeded.");
		else if (revision.Data is not null) Trace(t, "Exchange", "Updated private experience.");
		if (saved && action.HasValue) t.RecallCandidates = null;
		// Only the immediate intention can change here. A stale exchange or a
		// superseded plan must never let a late reply redirect the character.
		if (ai.UsesPlanning) return;
		var intent = Intent(t.Npc, ai);
		if (!revision.Advances(saved, t.ObservedPlan, PlanSnapshot.Capture(intent, ai, Now))) return;
		intent.RevisePlan("", revision.NextStep, "", "", "", t.Level);
		Trace(t, "Exchange", "Revised immediate intention.");
	}
}
