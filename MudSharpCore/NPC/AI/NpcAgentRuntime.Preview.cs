#nullable enable

using System.Text.Json;
using MudSharp.Accounts;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.Effects.Concrete;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcAgentRuntime
{
	private static string DescribeRehearsal(ICharacter viewer, INPC npc, AIControlledAI ai, NpcAgentWorldPolicy policy)
	{
		var sb = new StringBuilder();
		sb.AppendLine($"Local simulation | {ai.Name}".GetLineWithTitle(viewer, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine("Local examples only. Sizes include tools and current context.".ColourName());
		if (!policy.IsActive || !ai.IsActive)
			sb.AppendLine("The service or definition is off. Examples assume activation.".ColourError());
		var wakes = AIControlledThinking.EventNames.Where(x => ai.WakeBlock(x, policy) is null).ToArray();
		if (wakes.Length == 0)
			return sb.AppendLine($"No usable events. See {($"ai agent check {ai.Id}").ColourCommand()}.".ColourError()).ToString();
		sb.AppendLine($"Enabled events: {wakes.ListToString().ColourName()}".Wrap(viewer.InnerLineFormatLength));
		// Keep this bounded. More specific events need a real target or activity.
		string Example(string wake, string? level = null)
		{
			var words = wake switch { "direct" or "ambient" or "followup" => "Hello.", "gesture" => "nod", _ => "" };
			return Simulate(viewer, npc, wake, level, wake == "periodic" ? null : viewer, words, false, summary: true);
		}

		var levels = new HashSet<string>();
		string? sample = null;
		foreach (var wake in new[] { "direct", "ambient", "pc-entry", "periodic", "gesture", "pc-exit", "followup" })
		{
			if (!wakes.Contains(wake) || !levels.Add(!ai.ThinkingEnabled && wake == "ambient" ? "attention" : ai.EffectiveRoute(wake)))
				continue;
			sample ??= wake;
			if (levels.Count == 1) sb.AppendLine("Examples by entry level    Model    Input upper bound / limit");
			sb.AppendLine($"  {wake.ColourName()} -> {Example(wake)}".Wrap(viewer.InnerLineFormatLength));
		}
		if (ai.ThinkingEnabled && sample is not null)
		{
			foreach (var level in new[] { "appraisal", "routine", "reasoning" })
			{
				if (levels.Contains(level) || ai.LevelBlock(level, policy) is not null) continue;
				sb.AppendLine($"  {sample.ColourName()} (hypothetical) -> {Example(sample, level)}".Wrap(viewer.InnerLineFormatLength));
			}
		}
		sb.AppendLine($"Choose an event with {"ai agent simulate <npc> <event> [text]".ColourCommand()}.");
		sb.AppendLine($"For other speakers, tiers and private observations see {"ai agent help simulate".ColourCommand()}.");
		return sb.ToString();
	}

	internal static string Simulate(ICharacter viewer, INPC npc, string wake, string? level,
		ICharacter? person, string text, bool detail, bool summary = false) =>
		InspectWithoutScripts(viewer, () => SimulateCore(viewer, npc, wake, level, person, text, detail, summary));

	internal static string InspectWithoutScripts(ICharacter viewer, Func<string> inspect)
	{
		if (FutureProgInspection.TryRead(inspect, out var result, out var deferred)) return result;
		return DeferredNotice(viewer, "This observation", deferred);
	}

	internal static string DeferredNotice(ICharacter viewer, string check, long deferred)
	{
		var label = viewer.Account.Authority.Level >= PermissionLevel.SeniorAdmin
			? $"FutureProg #{deferred.ToString("N0", viewer)}" : "a game script";
		return $"{check} deferred. A real turn must evaluate {label}.".ColourError();
	}

	private static string SimulateCore(ICharacter viewer, INPC npc, string wake, string? level,
		ICharacter? person, string text, bool detail, bool summary)
	{
		if (Definition(npc) is not { EmbodiedEnabled: true } ai)
			return "Choose an NPC with one embodied AI definition.".ColourError();
		if (wake.Length > 0 && !AIControlledThinking.ValidEvent(wake)) return $"Choose an event from {AIControlledThinking.EventNames.ListToString()}.".ColourError();
		if (detail && viewer.Account.Authority.Level < PermissionLevel.SeniorAdmin)
			return "Only senior administrators may inspect private context. Omit detail for the capability summary.".ColourError();
		if (npc.IsPlayerCharacter || npc.PermissionLevel != PermissionLevel.NPC || npc.Location is null ||
		    !ai.AllowedRoomIds.Contains(npc.Location.Id) || !npc.State.IsAble() || npc.State.HasFlag(CharacterState.Stasis))
			return "Choose an able, ordinary NPC in its permitted area.".ColourError();
		if (PrivateScene(npc)) return "External NPC observations are suspended in this scene.".ColourError();
		if (ai.ControllerConflict(npc.AIs, npc.GroupAI is not null) is { } conflict) return conflict.ColourError();
		var runtime = For(npc.Gameworld);
		var policy = runtime.Policy;
		if (wake.Length == 0) return DescribeRehearsal(viewer, npc, ai, policy);
		if (ai.WakeBlock(wake, policy) is { } blocked) return $"{wake}: {blocked}. See ai agent check {ai.Id}.".ColourError();
		if (level is not null && (!ai.ThinkingEnabled || !AIControlledThinking.ValidLevel(level)))
			return "Use as appraisal, as routine or as reasoning on a tiered NPC.".ColourError();
		if (level is not null && ai.LevelBlock(level, policy) is { } disabledLevel) return disabledLevel.ColourError();
		var speech = wake is "direct" or "followup" or "ambient";
		if (person is not null && (person == npc || person.Location != npc.Location || person.RoomLayer != npc.RoomLayer ||
		    !viewer.CanSee(person) && !ReferenceEquals(person, viewer) || !npc.CanSee(person)))
			return "Choose someone in the room visible to both you and the NPC.".ColourError();
		if (speech && (string.IsNullOrWhiteSpace(text) || person is null))
			return "Supply a visible speaker and the words the NPC heard. See ai agent help simulate.".ColourError();
		if (wake == "combat" && npc.Combat is null) return "This NPC is not in combat.".ColourError();
		var now = runtime.Now;
		var speaker = speech ? person : null;
		var stimulus = text.Length == 0 ? wake : Short(text, 800);
		TerritoryStimulus? territory = null;
		if (wake is "pc-entry" or "pc-exit" or "gesture" or "handoff")
		{
			if (person is not { IsPlayerCharacter: true }) return "Choose a visible player with from <name>.".ColourError();
			var who = Short(person.HowSeen(npc, colour: false).RawText(), 100);
			switch (wake)
			{
				case "pc-entry":
					stimulus = $"{who} entered your location.";
					break;
				case "pc-exit":
					stimulus = $"{who} left through an exit.";
					territory = new(npc.Location, npc.RoomLayer, null, null, Signal: wake);
					break;
				case "gesture":
					if (string.IsNullOrWhiteSpace(text)) return "Supply the perceived gesture after the name, for example nod.".ColourError();
					stimulus = $"{who} directed this gesture at you: {Short(text.RawText(), 60)}.";
					territory = new(npc.Location, npc.RoomLayer, null, null, person, Signal: wake);
					break;
				case "handoff":
					if (!npc.ColocatedWith(person) || string.IsNullOrWhiteSpace(text))
						return "Choose a nearby player and a watched item they hold. See ai agent help simulate.".ColourError();
					var item = person.Body.ItemsInHands.Where(i => !i.Deleted && !i.Destroyed &&
						npc.CanSee(i) && viewer.CanSee(i)).GetFromItemListByKeyword(text, viewer);
					if (item is null || !ai.WatchedItemPrototypeIds.Contains(item.Prototype.Id))
						return "Choose a watched item that the player holds and both you and this NPC can see.".ColourError();
					stimulus = $"{who} handed you {Short(item.HowSeen(npc, colour: false).RawText(), 80)}.";
					territory = new(npc.Location, npc.RoomLayer, item.Prototype.Id, null, person, Handoff: true);
					break;
			}
		}
		var turn = new Turn(ai, npc, speaker, !ai.ThinkingEnabled && wake == "ambient", stimulus, now,
			now + ai.DecisionDeadline, speaker is null ? null : NpcAgentSpeech.RecognisedSubjectId(npc, speaker), wake, 0)
		{
			Preview = true, Level = level ?? ai.EffectiveRoute(wake), HeardAt = speech ? now : null,
			Entrant = wake == "pc-entry" ? person : null, Addressee = wake == "direct" ? npc : null,
			Fight = npc.Combat, Territory = territory
		};
		turn.ForcedPreviewLevel = level is not null;
		try
		{
			if (runtime.BuildRequest(turn, out var error) is not { } draft)
				return (error ?? "No draft available.").ColourError();
			var notice = turn.Observed?.DeferredCheck is { } pending
				? DeferredNotice(viewer, pending.Check, pending.Script) : "";
			if (summary)
			{
				var bound = $"{draft.Bound.ToString("N0", viewer)} / {draft.InputLimit.ToString("N0", viewer)}";
				return $"{turn.LevelName.ColourName()}    {draft.Model.ColourValue()}    " +
				       (draft.Bound > draft.InputLimit ? $"{bound} exceeds input limit".ColourError() : bound.ColourValue()) +
				       (notice.Length > 0 ? $" (partial) {notice}" : "");
			}
			var sb = new StringBuilder();
			sb.AppendLine($"Local simulation | {ai.Name}".GetLineWithTitle(viewer, Telnet.Cyan, Telnet.BoldWhite));
			sb.AppendLine("Rehearsal only. No call, cost, action, saved change or admission check.");
			if (notice.Length > 0)
				sb.AppendLine($"{notice} Tools and size below exclude unconfirmed options.".Wrap(viewer.InnerLineFormatLength));
			if (wake is "handoff" or "pc-exit")
				sb.AppendLine("Only the cue is hypothetical. Inventory, location and available targets are as they are now.".ColourCommand());
			if (!policy.IsActive || !ai.IsActive) sb.AppendLine("The world service or definition is off. Preview assumes activation.".ColourError());
			if (turn.ForcedPreviewLevel) sb.AppendLine($"Previewing a requested tier. The configured entry is {ai.EffectiveRoute(wake).ColourName()}.");
			sb.AppendLine($"{wake.ColourName()} -> {turn.LevelName.ColourName()}    {draft.Model.ColourValue()} / {draft.Effort.ColourValue()}");
			sb.AppendLine($"Input upper bound: {draft.Bound.ToStringN0Colour(viewer)} of {draft.InputLimit.ToStringN0Colour(viewer)}    Output cap: {draft.OutputLimit.ToStringN0Colour(viewer)}");
			if (draft.Bound > draft.InputLimit) sb.AppendLine("Too large to submit. Reduce context or review the tier and local limits.".ColourError());
			using var body = JsonDocument.Parse(draft.Body.ToMemory());
			var root = body.RootElement;
			var portions = new[] { ("instructions", "Instructions"), ("input", "Observations"), ("tools", "Schemas") }
				.Where(x => root.TryGetProperty(x.Item1, out _))
				.Select(x => (Name: x.Item2, Bytes: Encoding.UTF8.GetByteCount(root.GetProperty(x.Item1).GetRawText())))
				.OrderByDescending(x => x.Bytes);
			sb.AppendLine($"Payload bytes: {portions.Select(x => $"{x.Name} {x.Bytes.ToStringN0Colour(viewer)}").ListToString()}".Wrap(viewer.InnerLineFormatLength));
			var loaded = new HashSet<string>(StringComparer.Ordinal);
			var groups = new HashSet<string>(StringComparer.Ordinal);
			if (root.TryGetProperty("tools", out var tools))
			{
				foreach (var schema in tools.EnumerateArray())
				{
					if (schema.GetProperty("name").GetString() is not { } name) continue;
					loaded.Add(name);
					if (name != "discover") continue;
					var options = schema.GetProperty("parameters").GetProperty("properties").GetProperty("group").GetProperty("enum");
					foreach (var option in options.EnumerateArray()) groups.Add(option.GetString()!);
				}
				sb.AppendLine($"Loaded tools: {loaded.Order().ListToString().ColourCommand()}".Wrap(viewer.InnerLineFormatLength));
			}
			if (turn.Observed is { } scene)
			{
				foreach (var group in groups.Order())
				{
					var choices = scene.Offered.Where(x => !loaded.Contains(x) && NpcEmbodiedProtocol.Group(x) == group).Order().ToList();
					var list = choices.Count == 0 ? "available on request" : choices.ListToString();
					sb.AppendLine($"    Discover {group.ColourName()}: {list.ColourCommand()}".Wrap(viewer.InnerLineFormatLength));
				}
				var native = ai.EmbodiedTools.Where(x => NpcCapabilityRegistry.Find(x)?.Native is not null).Order().ToArray();
				var denied = native.Where(x => !scene.Grants(x)).ToArray();
				var unavailable = native.Where(x => scene.Grants(x) && !scene.Offered.Contains(x)).ToArray();
				if (denied.Length > 0)
					sb.AppendLine($"Outside this level's grants: {denied.ListToString().ColourCommand()}".Wrap(viewer.InnerLineFormatLength));
				if (unavailable.Length > 0)
					sb.AppendLine($"Granted but unavailable here: {unavailable.ListToString().ColourCommand()}".Wrap(viewer.InnerLineFormatLength));
				if (scene.MusterAdvice() is { } muster)
					sb.AppendLine($"Muster: {muster}".ColourError().Wrap(viewer.InnerLineFormatLength));
				if (scene.LessonAdvice is { } lesson)
					sb.AppendLine($"Teaching: {lesson}".ColourError().Wrap(viewer.InnerLineFormatLength));
				if (detail)
				{
					foreach (var exclusion in scene.TransferExclusions.Concat(scene.ConsumptionExclusions().Take(8)))
						sb.AppendLine(exclusion.RawText().ColourError().Wrap(viewer.InnerLineFormatLength));
				}
			}
			if (detail && root.TryGetProperty("input", out var input))
			{
				sb.AppendLine("Private observation".GetLineWithTitleInner(viewer, Telnet.Cyan, Telnet.BoldWhite));
				var content = input.ValueKind == JsonValueKind.Array ? input.EnumerateArray().Last().GetProperty("content").GetString() : input.ToString();
				if (!string.IsNullOrWhiteSpace(content) && content.StartsWith('{'))
				{
					using var data = JsonDocument.Parse(content);
					foreach (var field in data.RootElement.EnumerateObject().Where(x => x.Value.ValueKind != JsonValueKind.Null))
						DescribeObservation(sb, viewer, field.Name, field.Value, 0);
				}
				else sb.AppendLine(content?.RawText());
			}
			return sb.ToString();
		}
		catch (Exception ex)
		{
			return $"Could not assemble the local preview ({ex.GetType().Name}). Check role, model, grants and references with ai agent check {ai.Id}.".ColourError();
		}
	}

	private static void DescribeObservation(StringBuilder sb, IPerceiver viewer, string label, JsonElement data, int depth)
	{
		var margin = new string(' ', 2 * depth);
		var name = label.Replace('_', ' ').Proper().ColourName();
		if (depth < 5 && data.ValueKind == JsonValueKind.Object)
		{
			var fields = data.EnumerateObject().Where(x => x.Value.ValueKind != JsonValueKind.Null).ToList();
			if (fields.Count == 0) return;
			sb.AppendLine($"{margin}{name}");
			foreach (var field in fields) DescribeObservation(sb, viewer, field.Name, field.Value, depth + 1);
			return;
		}
		if (depth < 5 && data.ValueKind == JsonValueKind.Array)
		{
			if (data.GetArrayLength() == 0) return;
			if (data.EnumerateArray().All(x => x.ValueKind == JsonValueKind.String))
			{
				var values = data.EnumerateArray().Select(x => x.GetString()!.RawText()).ListToString();
				sb.AppendLine($"{margin}{name}: {values.ColourValue()}".Wrap(viewer.InnerLineFormatLength));
				return;
			}
			sb.AppendLine($"{margin}{name}");
			var i = 0;
			foreach (var item in data.EnumerateArray()) DescribeObservation(sb, viewer, (++i).ToString("N0", viewer), item, depth + 1);
			return;
		}
		var value = data.ToString().RawText().Trim();
		if (value.Length > 0)
			sb.AppendLine($"{margin}{name}: {value.ColourValue()}".Wrap(viewer.InnerLineFormatLength));
	}
}
