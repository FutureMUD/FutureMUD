#nullable enable
using MudSharp.Character;
using MudSharp.Accounts;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;

namespace MudSharp.NPC.AI;

internal static class AIControlledBuilderCommands
{
	public static bool Handle(ICharacter actor, StringStack command)
	{
		var section = command.PopForSwitch();
		if (section == "message") section = "messages";
		if (section is "policy" or "check" or "preview" or "usage" or "status" or "memory" or "thinking" or "mood" or "messages" or "plan" or "trace" or "recall" &&
		    command.SafeRemainingArgument.ToLowerInvariant() is "help" or "?")
			return Help(actor, new StringStack(section));
		return section switch
		{
			"help" => Help(actor, command),
			"policy" => Policy(actor, command),
			"thinking" => Thinking(actor, command),
			"check" => Check(actor, command),
			"preview" => Preview(actor, command),
			"usage" => Usage(actor, command),
			"status" => Status(actor, command),
			"mood" or "messages" or "plan" or "trace" or "recall" => Inspect(actor, command, section),
			"memory" => Memory(actor, command),
			_ => Help(actor, new StringStack(""))
		};
	}

	private static bool Help(ICharacter actor, StringStack command)
	{
		var topic = command.PopForSwitch();
		(string heading, string body) = topic switch
		{
			"" => ("AI Controlled NPC Commands", """
				#3ai agent check <definition>#0 - check the definition, model settings and world service
				#3ai agent preview <definition> <question>#0 - see matching curriculum passages
				#3ai agent usage [<definition>]#0 - inspect model calls and tokens since boot
				#3ai agent status <npc>#0 - see why a nearby NPC responded or stayed silent
				#3ai agent mood|plan <npc>#0 - see the body's current mood, instructions or saved goals
				#3ai agent messages|trace <npc>#0 - read recent speech or follow a turn through the engine
				#3ai agent recall <npc>#0 - see which memories each recent tier received and why
				#3ai agent memory <npc> status#0 - inspect persistent memory usage
				#3ai agent policy show#0 - inspect world models and limits
				#3ai agent thinking profile list#0 - list reusable tiered-thinking profiles

				Use #3ai agent help <topic>#0 for syntax and examples for any command above.
				"""),
			"recall" => ("AI NPC Recall", """
				#3ai agent recall <npc>#0

				Show the last eight submitted tier memory views or deliberate lookups for this loaded body. Each shows the turn, tier, eligible and relevant counts, selection reasons in order, and the evidence exactly as supplied. With #3ai set memory exchanges on#0 this also shows what the NPC remembers trying with a recognised person and how it read the response. A search requires reasoning and the #3recall_memory#0 tool. Use #3ai agent mood <npc>#0 to inspect the active feeling, perceived cue and appraised cause.
				"""),
			"mood" => ("AI NPC Mood", """
				#3ai agent mood <npc>#0

				See this body's current mood, intensity, baseline, decay time and the cue and interpretation available to appraisal.
				#3ai agent mood eliza#0
				"""),
			"plan" => ("AI NPC Plan", """
				#3ai agent plan <npc>#0

				Read the optional agenda, current goals, standing instruction, next step, plan revision, latest action results and wake schedule.
				#3ai agent plan eliza#0
				"""),
			"message" or "messages" => ("AI NPC Messages", """
				#3ai agent messages <npc>#0

				Read this body's last 16 admitted speech messages and emitted replies, with UTC times and turn numbers. For filtered speech, consult the trace. Each entry displays up to 768 characters.
				#3ai agent messages eliza#0
				"""),
			"trace" => ("AI NPC Turn Trace", """
				#3ai agent trace <npc>#0

				Read the last 48 diagnostic events for this loaded body. Follow a T-number across admission, routing, API calls, tool selection and the engine's result. Filtered speech shows the gate that stopped it before any request. History starts fresh when a body reloads.

				In a Debug build, staff with #3debug mode#0 enabled also receive full NPC provider request and response bodies as calls happen. The call number links those payloads to the trace.
				#3ai agent trace eliza#0
				"""),
			"policy" => ("AI NPC World Policy", """
				#3ai agent policy show#0

				An Implementor can change the following world settings.

				#3ai agent policy model standard|featured <model> <effort>#0
				#3ai agent policy attention <model> <effort> <input tokens> <output tokens>#0
				#3ai agent policy tier standard|featured <input> <output> <requests/hour> <tokens/day>#0
				#3ai agent policy world <tokens/day> <concurrent requests>#0
				#3ai agent policy memory character <people> <notes/person> <bytes/note>#0
				#3ai agent policy memory general <notes> <total bytes>#0
				#3ai agent policy active on|off#0

				Standard and featured supply the decision model for NPCs in that tier. Attention screens eligible room speech before a decision. Use #3default#0 for the provider's default reasoning effort. Each NPC also observes its own limits. Reducing memory ceilings trims existing notes.

				#3ai agent policy model standard gpt-5-mini minimal#0
				#3ai agent policy attention gpt-5-nano minimal 3000 128#0
				"""),
			"thinking" => ("Tiered Thinking Profiles", """
				World profiles can be managed by Implementors. Each level has its own model, effort, enabled flag and hard input, output and hourly ceilings.

				#3ai agent thinking profile list#0
				#3ai agent thinking profile show <name>#0
				#3ai agent thinking profile create <name>#0
				#3ai agent thinking profile delete <name>#0
				#3ai agent thinking profile level <profile> <appraisal|routine|reasoning> <on|off> <model|default> <effort|default> <input> <output> <hourly>#0

				Zero limits inherit the selected standard or featured world tier. Profile levels default off. A definition can lower limits, choose a model or effort, or defer a level; it cannot raise world token/request ceilings or re-enable a disabled profile level.

				Routine actions also need to be enabled in the AI's ordinary embodied tool allowlist. Each AI opts in separately with a mood baseline and event routes.

				Example profile setup:
				#3ai agent thinking profile create quiet-npc#0
				#3ai agent thinking profile level quiet-npc appraisal on gpt-5-nano minimal 8000 512 20#0
				#3ai agent thinking profile level quiet-npc routine on gpt-5-mini minimal 16000 768 12#0
				#3ai agent thinking profile level quiet-npc reasoning on gpt-5-mini medium 40000 1536 4#0

				The input ceiling must cover tool schemas and conversation history. Check the effective definition and world limits if status reports that the input exceeds the limit.

				On an AI definition:
				#3ai set thinking profile quiet-npc#0
				#3ai set thinking mood add calm patient and observant#0
				#3ai set thinking mood add alert watchful after a disturbance#0
				#3ai set thinking mood baseline calm#0
				#3ai set attention ambient speech on#0
				#3ai set attention cue Attend to greetings addressed to you. Let other people's conversations pass.#0
				#3ai set thinking route ambient appraisal#0
				#3ai set thinking route direct reasoning#0
				#3ai set thinking routine tools inspect emote speak#0
				#3ai set thinking on#0
				"""),
			"check" => ("AI NPC Configuration Check", """
				#3ai agent check <definition name or ID>#0

				Check readiness, activation and the model settings used by this definition. This is a local configuration check. Use #3ai agent status <npc>#0 after speaking to see the actual result.

				#3ai agent check AcademyHistoryTeacher#0
				"""),
			"preview" => ("AI NPC Knowledge Preview", """
				#3ai agent preview <definition> <question>#0

				Search the documents granted to the definition and display matching passage handles. This local search spends no API tokens. Quote a definition name that contains spaces.

				#3ai agent preview AcademyHistoryTeacher When was the eastern gate sealed?#0
				"""),
			"usage" => ("AI NPC Usage", """
				#3ai agent usage [<definition>]#0

				Show calls, replies, failures and provider-reported tokens since startup. Attention and decision calls are counted separately. Omit the definition to see all AI-controlled definitions. Daily allowances survive restarts.

				#3ai agent usage AcademyHistoryTeacher#0
				"""),
			"status" => ("AI NPC Live Status", """
				#3ai agent status <npc>#0

				Target an NPC in your room to inspect its room eligibility, pending work and most recent result. After a fallback, check here for a model error or an exhausted allowance.

				#3ai agent status teacher#0
				"""),
			"memory" => ("AI NPC Memory", """
				#3ai agent memory <npc> status#0
				#3ai agent memory <npc> clear character|general#0

				Status counts the people, notes and bytes retained by this individual. Clear permanently removes all its notes in the selected store. Edit the AI definition to configure which notes future conversations may retain.

				#3ai agent memory teacher status#0
				"""),
			_ => (string.Empty, string.Empty)
		};
		if (heading.Length == 0) return Error(actor, "See ai agent help for the list of topics.");
		actor.OutputHandler.Send(heading.GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite) + "\n\n" +
		                        body.SubstituteANSIColour().Wrap(actor.InnerLineFormatLength));
		return true;
	}

	private static bool Policy(ICharacter actor, StringStack command)
	{
		var policy = NpcAgentStore.GetPolicy();
		var category = command.IsFinished ? "show" : command.PopForSwitch();
		if (category == "show")
		{
			var standardModel = string.IsNullOrWhiteSpace(policy.StandardModel) ? policy.Model : policy.StandardModel;
			var standardEffort = string.IsNullOrWhiteSpace(policy.StandardReasoningEffort) ? policy.ReasoningEffort : policy.StandardReasoningEffort;
			var featuredModel = string.IsNullOrWhiteSpace(policy.FeaturedModel) ? policy.Model : policy.FeaturedModel;
			var featuredEffort = string.IsNullOrWhiteSpace(policy.FeaturedReasoningEffort) ? policy.ReasoningEffort : policy.FeaturedReasoningEffort;
			var sb = new StringBuilder();
			sb.AppendLine("AI Controlled NPC World Policy".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
			sb.AppendLine();
			sb.AppendLine("Service".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
			sb.AppendLine($"Active: {policy.IsActive.ToColouredString()}");
			sb.AppendLine($"World Daily Token Limit: {policy.WorldDailyTokenLimit.ToStringN0Colour(actor)}");
			sb.AppendLine($"Maximum Concurrent Requests: {policy.MaxConcurrentRequests.ToStringN0Colour(actor)}");
			sb.AppendLine();
			sb.AppendLine("Decision Models".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
			sb.AppendLine($"Standard: {standardModel.ColourName()} ({standardEffort.ColourValue()})");
			sb.AppendLine($"Featured: {featuredModel.ColourName()} ({featuredEffort.ColourValue()})");
			sb.AppendLine();
			sb.AppendLine("Attention Classifier".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
			sb.AppendLine($"Model / Effort: {policy.AttentionModel.ColourName()} / {policy.AttentionReasoningEffort.ColourValue()}");
			sb.AppendLine($"Maximum Input / Output Tokens: {policy.AttentionMaxInputTokens.ToStringN0Colour(actor)} / {policy.AttentionMaxOutputTokens.ToStringN0Colour(actor)}");
			sb.AppendLine();
			sb.AppendLine("Budget Tiers".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
			sb.AppendLine($"Standard: {Format(policy.Standard, actor)}");
			sb.AppendLine($"Featured: {Format(policy.Featured, actor)}");
			sb.AppendLine();
			sb.AppendLine("Memory Ceilings".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
			sb.AppendLine($"Character: {policy.MaxCharacterPeople.ToStringN0Colour(actor)} people, {policy.MaxNotesPerPerson.ToStringN0Colour(actor)} notes per person, {policy.MaxBytesPerNote.ToStringN0Colour(actor)} bytes per note");
			sb.AppendLine($"General: {policy.MaxGeneralNotes.ToStringN0Colour(actor)} notes, {policy.MaxGeneralBytes.ToStringN0Colour(actor)} bytes total");
			actor.OutputHandler.Send(sb.ToString());
			return true;
		}
		if (actor.Account.Authority.Level < PermissionLevel.Founder)
			return Error(actor, "Only an implementor can change the AI NPC world policy.");

		if (category == "active")
		{
			if (!ReadToggle(actor, command, out var enabled)) return false;
			if (enabled && (policy.WorldDailyTokenLimit <= 0 || policy.MaxConcurrentRequests <= 0 ||
			                string.IsNullOrWhiteSpace(policy.StandardModel) && string.IsNullOrWhiteSpace(policy.FeaturedModel)))
				return Error(actor, "Configure a tier model, world daily allowance and concurrency before activating the service.");
			policy.IsActive = enabled;
			NpcAgentStore.SavePolicy(policy);
			NpcAgentRuntime.Invalidate(actor.Gameworld);
			actor.OutputHandler.Send($"AI NPC service is now {(enabled ? "enabled" : "disabled")}.");
			return true;
		}

		if (category == "model" || category == "attention")
		{
			if (category == "model")
			{
				var tier = command.PopForSwitch();
				var model = command.PopSpeech();
				var effort = command.SafeRemainingArgument;
				if (tier is not ("standard" or "featured") || model.Length > 100 || effort.Length > 16 || string.IsNullOrWhiteSpace(model) || string.IsNullOrWhiteSpace(effort))
					return Error(actor, "Use policy model standard|featured <model> <effort|default>.");
				if (!NpcAgentProtocol.SupportsEffort(model, effort))
					return Error(actor, $"The model '{model}' does not support reasoning effort '{effort}'. Choose a supported effort or use 'default' to omit reasoning.");
				if (tier == "standard")
				{
					policy.StandardModel = model;
					policy.StandardReasoningEffort = effort;
				}
				else
				{
					policy.FeaturedModel = model;
					policy.FeaturedReasoningEffort = effort;
				}
				NpcAgentStore.SavePolicy(policy);
				NpcAgentRuntime.Invalidate(actor.Gameworld);
				actor.OutputHandler.Send($"The {tier} AI NPC model policy is now {model.ColourName()} with {effort.ColourValue()} reasoning.");
				return true;
			}

			var attentionModel = command.PopSpeech();
			var attentionSettings = new StringStack(command.SafeRemainingArgument);
			var reasoning = attentionSettings.PopSpeech();
			if (attentionModel.Length > 100 || reasoning.Length > 16 || string.IsNullOrWhiteSpace(attentionModel) || string.IsNullOrWhiteSpace(reasoning) ||
			    !int.TryParse(attentionSettings.PopSpeech(), out var input) || !int.TryParse(attentionSettings.SafeRemainingArgument, out var output) || input < 128 || output < 32)
				return Error(actor, "Use policy attention <model> <effort|default> <max input> <max output>.");
			if (!NpcAgentProtocol.SupportsEffort(attentionModel, reasoning))
				return Error(actor, $"The attention model '{attentionModel}' does not support reasoning effort '{reasoning}'. Choose a supported effort or use 'default' to omit reasoning.");
			policy.AttentionModel = attentionModel;
			policy.AttentionReasoningEffort = reasoning;
			policy.AttentionMaxInputTokens = input;
			policy.AttentionMaxOutputTokens = output;
			NpcAgentStore.SavePolicy(policy);
			NpcAgentRuntime.Invalidate(actor.Gameworld);
			actor.OutputHandler.Send("AI NPC attention policy has been updated.");
			return true;
		}

		if (category == "world")
		{
			if (!long.TryParse(command.PopSpeech(), out var tokens) || !int.TryParse(command.SafeRemainingArgument, out var concurrency) || tokens < 1 || concurrency is < 1 or > 64)
				return Error(actor, "Use policy world <positive daily token limit> <concurrency 1-64>.");
			policy.WorldDailyTokenLimit = tokens;
			policy.MaxConcurrentRequests = concurrency;
			NpcAgentStore.SavePolicy(policy);
			NpcAgentRuntime.Invalidate(actor.Gameworld);
			actor.OutputHandler.Send("AI NPC world limits have been updated.");
			return true;
		}

		if (category == "memory")
		{
			var store = command.PopForSwitch();
			if (store == "character")
			{
				if (!int.TryParse(command.PopSpeech(), out var people) || !int.TryParse(command.PopSpeech(), out var notes) ||
				    !int.TryParse(command.SafeRemainingArgument, out var bytes) || people is < 1 or > NpcAgentStore.MaxCharacterPeople ||
				    notes is < 1 or > NpcAgentStore.MaxNotesPerPerson || bytes is < 1 or > NpcAgentStore.MaxBytesPerNote)
					return Error(actor, "Use policy memory character <people> <notes per person> <bytes per note> within the world maxima.");
				policy.MaxCharacterPeople = people;
				policy.MaxNotesPerPerson = notes;
				policy.MaxBytesPerNote = bytes;
			}
			else if (store == "general")
			{
				if (!int.TryParse(command.PopSpeech(), out var notes) || !int.TryParse(command.SafeRemainingArgument, out var bytes) ||
				    notes is < 1 or > NpcAgentStore.MaxGeneralNotes || bytes is < 1 or > NpcAgentStore.MaxGeneralBytes)
					return Error(actor, "Use policy memory general <notes> <total bytes> within the world maxima.");
				policy.MaxGeneralNotes = notes;
				policy.MaxGeneralBytes = bytes;
			}
			else
			{
				return Error(actor, "Use policy memory character|general ... .");
			}
			NpcAgentStore.SavePolicy(policy);
			var kind = store == "character" ? NpcAgentMemoryStore.Character : NpcAgentMemoryStore.General;
			foreach (var definition in actor.Gameworld.AIs.OfType<AIControlledAI>())
			{
				NpcAgentStore.TrimDefinition(definition.Id, definition.EffectiveMemoryLimits(policy), kind);
			}
			NpcAgentRuntime.Invalidate(actor.Gameworld);
			actor.OutputHandler.Send($"The world maximum for {store} NPC memory has been updated.");
			return true;
		}

		if (category == "tier")
		{
			var tierName = command.PopForSwitch();
			var tier = tierName == "standard" ? policy.Standard : tierName == "featured" ? policy.Featured : null;
			if (tier is null || !int.TryParse(command.PopSpeech(), out var input) || !int.TryParse(command.PopSpeech(), out var output) ||
			    !int.TryParse(command.PopSpeech(), out var hourly) || !long.TryParse(command.SafeRemainingArgument, out var daily) ||
			    input < 128 || output < 32 || hourly < 1 || daily < 1)
				return Error(actor, "Use policy tier standard|featured <input> <output> <hourly requests> <daily tokens>.");
			tier.MaxInputTokens = input;
			tier.MaxOutputTokens = output;
			tier.HourlyRequests = hourly;
			tier.DailyTokens = daily;
			NpcAgentStore.SavePolicy(policy);
			NpcAgentRuntime.Invalidate(actor.Gameworld);
			actor.OutputHandler.Send($"The {tierName} AI NPC budget tier has been updated.");
			return true;
		}

		return Error(actor, "Use policy show|model|attention|tier|world|memory|active.");
	}

	private static bool Thinking(ICharacter actor, StringStack command)
	{
		if (command.PopForSwitch() != "profile") return Error(actor,
			"Use ai agent thinking profile list|show|create|delete|level ...");
		var operation = command.PopForSwitch();
		if (operation == "list" && command.IsFinished)
		{
			var profiles = NpcThinkingProfileStore.All();
			actor.OutputHandler.Send(profiles.Count == 0
				? "There are no named AI NPC thinking profiles."
				: "AI NPC thinking profiles: " + string.Join(", ", profiles.Select(x => x.Name).Order(StringComparer.OrdinalIgnoreCase)));
			return true;
		}
		if (operation == "show")
		{
			var profile = NpcThinkingProfileStore.Get(command.SafeRemainingArgument);
			if (profile is null) return Error(actor, "There is no world thinking profile by that name.");
			actor.OutputHandler.Send(string.Join("\n", profile.Levels.OrderBy(x => x.Key).Select(x =>
				$"{x.Key}: {(x.Value.Enabled ? "on" : "off")}, {(x.Value.Model.Length == 0 ? "tier model" : x.Value.Model)}, {x.Value.Effort}, " +
				$"{(x.Value.Input == 0 ? "tier" : x.Value.Input)} input / {(x.Value.Output == 0 ? "tier" : x.Value.Output)} output / {(x.Value.Hourly == 0 ? "tier" : x.Value.Hourly)} requests per hour")));
			return true;
		}
		if (actor.Account.Authority.Level < PermissionLevel.Founder)
			return Error(actor, "Only an implementor can change world thinking profiles.");
		if (operation == "create")
		{
			var name = command.SafeRemainingArgument.Trim();
			if (name.Length is < 1 or > 80 || NpcThinkingProfileStore.Get(name) is not null)
				return Error(actor, "Supply a new profile name of at most 80 characters.");
			var profile = new NpcThinkingProfile { Name = name };
			foreach (var level in new[] { "appraisal", "routine", "reasoning" })
				profile.Levels[level] = new NpcThinkingLevelProfile();
			if (!NpcThinkingProfileStore.Save(profile)) return Error(actor, "The profile could not be saved.");
			NpcAgentRuntime.Invalidate(actor.Gameworld);
			actor.OutputHandler.Send($"Created world thinking profile {name.ColourName()}. Configure its levels before selecting it.");
			return true;
		}
		if (operation == "delete")
		{
			if (!NpcThinkingProfileStore.Delete(command.SafeRemainingArgument))
				return Error(actor, "There is no world thinking profile by that name.");
			NpcAgentRuntime.Invalidate(actor.Gameworld);
			actor.OutputHandler.Send("Deleted the world thinking profile.");
			return true;
		}
		if (operation == "level")
		{
			var name = command.PopSpeech();
			var level = command.PopForSwitch();
			var enabledToken = command.PopForSwitch();
			var model = command.PopSpeech();
			var effort = command.PopSpeech();
			if (!AIControlledThinking.ValidLevel(level) || enabledToken is not ("on" or "off") ||
			    !int.TryParse(command.PopSpeech(), out var input) || !int.TryParse(command.PopSpeech(), out var output) ||
			    !int.TryParse(command.SafeRemainingArgument, out var hourly) ||
				input < 0 || output < 0 || hourly < 0 || input > 128_000 || output > 16_000 || hourly > 10_000 ||
			    model.Length > 100 || effort.Length > 16)
				return Error(actor, "Use thinking profile level <profile> <level> on|off <model|default> <effort|default> <input> <output> <hourly>.");
			var profile = NpcThinkingProfileStore.Get(name);
			if (profile is null) return Error(actor, "There is no world thinking profile by that name.");
			if (model.EqualTo("default")) model = "";
			if (effort.EqualTo("default")) effort = "";
			profile.Levels[level] = new NpcThinkingLevelProfile
			{
				Enabled = enabledToken == "on", Model = model, Effort = effort, Input = input, Output = output, Hourly = hourly
			};
			if (!NpcThinkingProfileStore.Save(profile)) return Error(actor, "The profile limits or model settings are invalid.");
			NpcAgentRuntime.Invalidate(actor.Gameworld);
			actor.OutputHandler.Send($"Updated {level} in world thinking profile {profile.Name.ColourName()}.");
			return true;
		}
		return Error(actor, "Use ai agent thinking profile list|show|create|delete|level ...");
	}

	private static bool Check(ICharacter actor, StringStack command)
	{
		var ai = FindAI(actor, command.SafeRemainingArgument);
		if (ai is null) return Error(actor, "There is no AI-controlled definition by that name or ID.");
		var policy = NpcAgentStore.GetPolicy();
		var selectedModel = ai.Tier == "featured"
			? (string.IsNullOrWhiteSpace(policy.FeaturedModel) ? policy.Model : policy.FeaturedModel)
			: (string.IsNullOrWhiteSpace(policy.StandardModel) ? policy.Model : policy.StandardModel);
		var selectedEffort = ai.Tier == "featured"
			? (string.IsNullOrWhiteSpace(policy.FeaturedReasoningEffort) ? policy.ReasoningEffort : policy.FeaturedReasoningEffort)
			: (string.IsNullOrWhiteSpace(policy.StandardReasoningEffort) ? policy.ReasoningEffort : policy.StandardReasoningEffort);
		var sb = new StringBuilder();
		sb.AppendLine($"AI NPC Configuration Check: {ai.Name}".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine();
		sb.AppendLine($"Definition Ready: {ai.IsReadyToBeUsed.ToColouredString()}");
		sb.AppendLine($"Definition Active: {ai.IsActive.ToColouredString()}");
		sb.AppendLine($"World Service Active: {policy.IsActive.ToColouredString()}");
		sb.AppendLine($"Selected Tier: {ai.Tier.ColourValue()}");
		sb.AppendLine($"Selected Model / Effort: {selectedModel.ColourName()} / {selectedEffort.ColourValue()}");
		if (!ai.IsReadyToBeUsed) sb.AppendLine("Definition needs configuration; see ai show and ai typehelp aicontrolled.".ColourError());
		if (!policy.IsActive) sb.AppendLine("Enable the world service with ai agent policy active on (Implementor authority required).".ColourError());
		if (string.IsNullOrWhiteSpace(selectedModel)) sb.AppendLine($"No model is configured for the {ai.Tier} tier.".ColourError());
		else if (!NpcAgentProtocol.SupportsEffort(selectedModel, selectedEffort))
			sb.AppendLine($"The configured {ai.Tier} model '{selectedModel}' does not support reasoning effort '{selectedEffort}'. Configure a supported effort or use 'default' to omit reasoning.".ColourError());
		if (ai.UseAttentionClassifier && string.IsNullOrWhiteSpace(policy.AttentionModel))
			sb.AppendLine("The attention classifier is enabled but no attention model is configured.".ColourError());
		else if (ai.UseAttentionClassifier && !NpcAgentProtocol.SupportsEffort(policy.AttentionModel, policy.AttentionReasoningEffort))
			sb.AppendLine($"The attention model '{policy.AttentionModel}' does not support reasoning effort '{policy.AttentionReasoningEffort}'.".ColourError());
		actor.OutputHandler.Send(sb.ToString());
		return true;
	}

	private static bool Preview(ICharacter actor, StringStack command)
	{
		var ai = FindAI(actor, command.PopSpeech());
		if (ai is null) return Error(actor, "There is no AI-controlled definition by that name or ID.");
		if (command.IsFinished) return Error(actor, "Supply a question to preview local knowledge retrieval.");
		actor.OutputHandler.Send(NpcAgentRuntime.Preview(actor, ai, command.SafeRemainingArgument));
		return true;
	}

	private static bool Usage(ICharacter actor, StringStack command)
	{
		var query = command.SafeRemainingArgument;
		var targets = actor.Gameworld.AIs.OfType<AIControlledAI>()
			.Where(x => string.IsNullOrWhiteSpace(query) || x.Name.EqualTo(query) || x.Id.ToString() == query)
			.ToList();
		actor.OutputHandler.Send(targets.Count == 0 ? "No matching AI-controlled NPC definition." : string.Join("\n\n", targets.Select(x => NpcAgentRuntime.Usage(actor, x))));
		return true;
	}

	private static bool Status(ICharacter actor, StringStack command)
	{
		var target = FindLiveNpc(actor, command.SafeRemainingArgument);
		if (target is null) return Error(actor, "Specify a live NPC you can target.");
		actor.OutputHandler.Send(NpcAgentRuntime.Status(actor, target));
		return true;
	}

	private static bool Inspect(ICharacter actor, StringStack command, string view)
	{
		var target = FindLiveNpc(actor, command.SafeRemainingArgument);
		if (target is null) return Error(actor, $"Specify a live NPC you can target with ai agent {view} <npc>.");
		actor.OutputHandler.Send(NpcAgentRuntime.Inspect(actor, target, view));
		return true;
	}

	private static bool Memory(ICharacter actor, StringStack command)
	{
		var target = FindLiveNpc(actor, command.PopSpeech());
		if (target is null) return Error(actor, "Specify a live NPC you can target.");
		var operation = command.PopForSwitch();
		if (operation == "status" && command.IsFinished)
		{
			var ai = target is INPC npc ? npc.AIs.OfType<AIControlledAI>().FirstOrDefault() : null;
			if (ai is null) return Error(actor, "That character has no AI-controlled definition.");
			var memory = NpcAgentStore.GetMemoryStatus(ai.Id, CharacterInstanceIdentityComparer.PhysicalInstanceKey(target));
			var sb = new StringBuilder();
			sb.AppendLine($"AI NPC Memory: {target.HowSeen(actor)}".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
			sb.AppendLine();
			sb.AppendLine("Character Memory".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
			sb.AppendLine($"People: {memory.CharacterPeople.ToStringN0Colour(actor)}");
			sb.AppendLine($"Notes: {memory.CharacterNotes.ToStringN0Colour(actor)}");
			sb.AppendLine($"Bytes: {memory.CharacterBytes.ToStringN0Colour(actor)}");
			sb.AppendLine();
			sb.AppendLine("General Memory".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
			sb.AppendLine($"Notes: {memory.GeneralNotes.ToStringN0Colour(actor)}");
			sb.AppendLine($"Bytes: {memory.GeneralBytes.ToStringN0Colour(actor)}");
			actor.OutputHandler.Send(sb.ToString());
			return true;
		}
		var store = command.PopForSwitch();
		if (operation != "clear" || store is not ("character" or "general") || !command.IsFinished)
			return Error(actor, "Use ai agent memory <live-npc> status|clear character|general.");
		var definition = target is INPC live ? live.AIs.OfType<AIControlledAI>().FirstOrDefault() : null;
		if (definition is null) return Error(actor, "That character has no AI-controlled definition.");
		NpcEmbodiedIntentEffect.For(target, definition.Id)?.ForgetMoodEvidence(store == "character");
		var deleted = NpcAgentStore.ClearMemory(definition.Id, CharacterInstanceIdentityComparer.PhysicalInstanceKey(target), store == "character", store == "general");
		NpcAgentRuntime.Invalidate(target);
		actor.OutputHandler.Send($"Cleared {deleted:N0} {store} memory notes from {target.HowSeen(actor)}.");
		return true;
	}

	private static AIControlledAI? FindAI(ICharacter actor, string name) =>
		long.TryParse(name, out var id)
			? actor.Gameworld.AIs.Get(id) as AIControlledAI
			: actor.Gameworld.AIs.OfType<AIControlledAI>().FirstOrDefault(x => x.Name.EqualTo(name));

	private static ICharacter? FindLiveNpc(ICharacter actor, string keyword) => actor.Target(keyword) as ICharacter;

	private static string Format(NpcAgentBudgetTier tier, ICharacter voyeur) =>
		$"{tier.MaxInputTokens.ToStringN0Colour(voyeur)} input / {tier.MaxOutputTokens.ToStringN0Colour(voyeur)} output, {tier.HourlyRequests.ToStringN0Colour(voyeur)}/hour, {tier.DailyTokens.ToStringN0Colour(voyeur)}/day";

	private static bool ReadToggle(ICharacter actor, StringStack command, out bool enabled)
	{
		enabled = false;
		if (command.SafeRemainingArgument.EqualTo("on")) { enabled = true; return true; }
		if (command.SafeRemainingArgument.EqualTo("off")) return true;
		actor.OutputHandler.Send("Enter on or off.");
		return false;
	}

	private static bool Error(ICharacter actor, string message)
	{
		actor.OutputHandler.Send(message.ColourError());
		return false;
	}
}
