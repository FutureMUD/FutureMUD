#nullable enable
using MudSharp.Character;
using MudSharp.Accounts;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;

namespace MudSharp.NPC.AI;

internal static partial class AIControlledBuilderCommands
{
	public static bool Handle(ICharacter actor, StringStack command)
	{
		var section = command.PopForSwitch();
		if (section == "message") section = "messages";
		if (section is "patrol" or "policy" or "check" or "simulate" or "preview" or "usage" or "status" or "memory" or "thinking" or "mood" or "messages" or "plan" or "trace" or "recall" or "health" or "pause" or "resume" or "debug" &&
		    command.SafeRemainingArgument.ToLowerInvariant() is "help" or "?")
			return Help(actor, new StringStack(section));
		if (section is "messages" or "trace" or "recall" or "plan" or "mood" or "pause" or "resume" &&
		    actor.Account.Authority.Level < PermissionLevel.SeniorAdmin)
			return Error(actor, "Senior administrator authority is required. Use ai agent health or status for operational information.");
		return section switch
		{
			"help" => Help(actor, command),
			"setup" => Setup(actor),
			"starter" or "patrol" or "transfer" or "diagnose" => Help(actor, new StringStack(section)),
			"policy" => Policy(actor, command),
			"thinking" => Thinking(actor, command),
			"check" => Check(actor, command),
			"simulate" => Simulate(actor, command),
			"preview" => Preview(actor, command),
			"health" or "pause" or "resume" => Operations(actor, command, section),
			"debug" => Debug(actor, command),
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
			"" => ("AI Controlled NPCs", """
				#6Building a character#0
				  #3ai agent setup#0 - check this world and walk through first setup
				  #3ai agent help starter#0 - compare the four starting configurations
				  #3ai agent check [definition or npc]#0 - check the edited AI, a definition or a nearby NPC
				  #3ai agent simulate <npc> <event> [text]#0 - rehearse a turn locally
				  #3ai agent preview <definition> <question>#0 - search assigned reading
				  #3ai agent help transfer|patrol#0 - set boundaries on gifts or expeditions

				#6Watching a character#0
				  #3ai agent status <npc>#0 - check this body in this room
				  #3ai agent memory <npc> status#0 - see how much it remembers
				  #3ai agent help diagnose#0 - investigate silence or an unavailable action
				  #3ai agent mood|plan|messages|trace|recall <npc>#0 - private views for senior staff

				#6Operating the service#0
				  #3ai agent health [npc]#0 - check queues, failures and remaining allowances
				  #3ai agent pause|resume <npc>#0 - hold one body or release it
				  #3ai agent usage [definition]#0 - see calls and tokens since boot
				  #3ai agent policy show#0 - inspect world limits and models
				  #3ai agent thinking profile list#0 - list shared thinking settings
				  #3ai agent help debug#0 - private diagnostics on Debug builds

				Use #3ai agent help <topic>#0 for the syntax and examples for each command.
				"""),
			"setup" => ("First Setup", "Use #3ai agent setup#0 to see this world's checklist. It changes nothing and makes no provider call."),
			"transfer" => ("Limits on Possessions", AIControlledAI.TransferHelp),
			"diagnose" => ("Why Did Nothing Happen?", """
				#3ai agent check#0 checks the definition you are editing. A ready definition still needs activation, an attached body and a running service.
				#3ai agent status <npc>#0 shows the body's room, pause state and remaining calls. Check ordinary NPC pause, possession, consciousness and any other AI controlling the same activity.
				#3ai agent simulate <npc> direct Hello#0 builds a local request. If it is too large, check the world tier, profile and local limits. An action needs a grant and a suitable target. Routine also needs its own grant.
				#3ai agent health <npc>#0 reports queueing, provider failures and daily allowances. A request must fit the remaining allowance including its maximum output.
				#3ai agent trace <npc>#0 lets senior staff follow one turn. A filtered event made no request. A selected tool can still fail when the room changes. Compare the result with #3ai agent plan <npc>#0 before retrying.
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

				In a Debug build only, an implementor can opt in with #3ai agent debug <npc> <minutes>#0. The call number links private request and response bodies to the trace.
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

				#3ai agent policy model standard <model-id> default#0
				#3ai agent policy attention <model-id> default 4000 512#0
				"""),
			"thinking" => ("Tiered Thinking Profiles", """
				World profiles can be managed by Implementors. Each level has its own model, effort, enabled flag and hard input, output and hourly ceilings.

				#3ai agent thinking profile list#0
				#3ai agent thinking profile show <name>#0
				#3ai agent thinking profile create <name>#0 - all levels off
				#3ai agent thinking profile starter <name>#0 - all levels on, using the tier model and effort
				#3ai agent thinking profile delete <name>#0
				#3ai agent thinking profile level <profile> <appraisal|routine|reasoning> <on|off> <model|default> <effort|default> <input> <output> <hourly>#0

				Zero limits inherit the selected standard or featured world tier. An empty profile starts with its levels off. A definition can lower limits, choose a model or effort, or defer a level; it cannot raise world token/request ceilings or re-enable a disabled profile level.

				Routine actions also need to be enabled in the AI's ordinary embodied tool allowlist. Each AI opts in separately with a mood baseline and event routes.

				To set individual limits on a new profile, try these commands.
				#3ai agent thinking profile create quiet-npc#0
				#3ai agent thinking profile level quiet-npc appraisal on default default 8000 512 20#0
				#3ai agent thinking profile level quiet-npc routine on default default 24000 768 12#0
				#3ai agent thinking profile level quiet-npc reasoning on default default 40000 1536 16#0

				The input ceiling must cover tool schemas and conversation history. Check the effective definition and world limits if status reports that the input exceeds the limit.

				To use it on an embodied definition, configure its moods, triggers and grants.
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
			"health" or "pause" or "resume" => ("Capacity and Operator Holds", """
				#3ai agent health#0 gives world headroom, queue depth, cancellations and recent timings. Add a nearby NPC for its daily and hourly allowances and latest activity. Usage is counted in UTC windows. Uncertain calls retain their reserved amount.
				#3ai agent health <npc>#0 also reports a local manual hearing. A pause leaves the hearing and custody intact. An authorised judge can inspect #3trial#0 and use #3convict#0 or #3acquit#0 to finish the open charges. Check the defendant's disposition before resuming.
				#3ai agent pause <npc>#0 revokes outstanding requests and pauses external decisions on one body across restarts. Existing native consequences remain. Inspect the game before using #3ai agent resume <npc>#0. A senior administrator can hold or release a body.
				For a world emergency use #3ai agent policy active off#0 (implementor).
				"""),
			"debug" => ("Private Provider Diagnostics", """
				#3ai agent debug <npc> <1-5 minutes>#0
				#3ai agent debug off#0

				Only in a Debug build. An implementor may receive full request and result bodies for one nearby NPC. The subscription replaces any previous one and expires automatically. Data can include private dialogue and memories. Prefer #3ai agent health#0 and #3ai agent trace <npc>#0 for ordinary diagnosis.
				"""),
			"starter" => ("Setting Up an AI Controlled NPC", """
				Create a fresh definition with #3ai edit new aicontrolled <name>#0 and pick one starter. Starters use personal knowledge. They leave movement, item transfers, persistent memory and timers off. The world service and this definition stay as they were.

				#3ai set starter creature <profile>#0 - notice a player entering, then inspect, emote or wait. Uses Appraisal and Routine. No speech or Reasoning required.
				#3ai set starter quiet [profile]#0 - respond only when addressed. Without a profile this uses the world decision model.
				#3ai set starter conversational <profile>#0 - send overheard speech to Appraisal, direct speech and follow-ups to Reasoning.
				#3ai set starter worker <profile>#0 - allow planning, inspection and emotes. Routine notices arriving players. Reasoning handles direct speech. Add duties and the specific tools needed to carry them out.

				For a mobile worker, grant #3ai set tools add move#0 after adding each permitted room. To let Routine move too, use #3ai set thinking routine tools inspect emote speak wait move#0. This replaces the Routine list.

				#3ai agent thinking profile list#0 lists world profiles. Set #3ai set role <purpose>#0 and #3ai set voice <style>#0, then #3ai set area add here#0 in each permitted room. Use #3ai set tools list#0 to see available grants. Timers, persistent memory and item transfers are separate choices.
				Use #3ai agent check#0 with the definition open, then #3ai add <definition> <npc>#0 to attach it to an ordinary NPC. Inspect a turn with #3ai agent simulate <npc> direct Hello#0 or #3ai agent simulate <npc> pc-entry#0 before using #3ai set active on#0.
				For a complete example including world setup, use #3ai agent setup#0.
				"""),
			"check" => ("AI NPC Configuration Check", """
				#3ai agent check [definition or npc]#0 - omit the name to check the edited AI. Exact definition names and IDs take priority over nearby NPC keywords.

				Check readiness, activation and the model settings used by this definition. This is a local configuration check. Use #3ai agent status <npc>#0 after speaking to see the actual result.

				#3ai agent check AcademyHistoryTeacher#0
				#3ai agent check Meri#0
				"""),
			"simulate" => ("Preview an Embodied Turn", """
				#3ai agent simulate <npc>#0 - list events and sample request sizes for ordinary entry levels
				#3ai agent simulate <npc> <event> [as <tier>] [from <person>] [detail] [perceived words]#0

				Test a configured event locally. The default tier follows the configured route. Use #3as routine#0 or #3as reasoning#0 to preview a possible escalation without asking any model. For speech you are the default speaker. The NPC must be able to see the person. Use #3detail#0 before any words to inspect private context and denied transfers as a senior administrator.
				#3ai agent simulate eliza direct Where is the registrar?#0
				#3ai agent simulate eliza ambient as reasoning from raven detail Are we late?#0
				#3ai agent simulate eliza periodic#0
				#3ai agent simulate keeper handoff as routine from raven detail lantern#0
				#3ai agent simulate keeper gesture from raven nod#0

				For a handoff, choose an item the player actually holds with a watched prototype. The perceived cue and identity are simulated. The player keeps the item and the inventory shown is current.

				The input bound includes message framing and can exceed actual billed tokens. This command assumes the stimulus has been perceived and admitted. It cannot make an NPC act, reserve a quota or predict what it will choose. For an actual missed event use #3ai agent status <npc>#0.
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
			"patrol" => ("AI NPC Patrols", """
				Grant each room with #3ai set area add here#0. At the rally point, choose one style.

				#3ai set patrol discretionary here 2 30 Inspect the approaches to the bridge.#0
				The order remains in force. Reasoning chooses a purpose, when to return, one or two available recruits, and a route on each outing. Grant #3patrol_status#0, #3patrol_begin#0, #3patrol_enlist#0, #3patrol_cross#0 and #3patrol_finish#0 individually with #3ai set tools add <tool>#0. Omit enlist to take only one recruit.

				#3ai set patrol assignment 30 Inspect the outer gate.#0
				#3ai set patrol route add gate 120 121 120#0
				A single circuit uses all listed recruits. Grant #3patrol_status#0, #3patrol_muster#0, #3patrol_step#0 and #3patrol_finish#0. Add #3patrol_route#0 to choose between circuits that share the path already travelled.

				#3ai set patrol roster add <NPC character ID>#0
				#3ai set patrol roster remove <NPC character ID>#0
				Choose up to six ordinary NPCs. An optional #3patrol_invite#0 lets one player volunteer at muster. Players can decline or leave. Recruits must be visible and free to join. Missions last 5 to 120 minutes. Returning does not decide the outcome.

				Use #3ai agent check <AI>#0 to review grants and wakes. Check muster with #3ai agent simulate <leader> periodic#0 if enabled, or use another configured event that reaches Reasoning. Let Routine lead a step with patrol_status and the matching movement tool. The leader needs another wake to continue after a move.
				"""),
			"memory" => ("AI NPC Memory", """
				#3ai agent memory <npc> status#0
				#3ai agent memory <npc> list <person|identity number|general>#0
				#3ai agent memory <npc> forget <person|identity number> confirm#0
				#3ai agent memory <npc> delete <note id> confirm#0
				#3ai agent memory <npc> clear character|general#0

				Status shows counts. Senior administrators can inspect or remove saved material from this body and definition, including when recall is disabled. Use a visible person or their identity number (for example #3123#0). Forget removes linked notes, promises, mood cues and receipts. Delete removes a single incorrect note. Clear permanently removes a whole store.

				Inspect general notes, plans and older free text separately. Names in prose are never matched automatically. These operations do not undo prior submissions or erase other NPCs' information.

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
			if (enabled && string.IsNullOrWhiteSpace(actor.Gameworld.GetStaticConfiguration("GPT_Secret_Key")))
				return Error(actor, "Set the world's OpenAI key before enabling AI NPCs. See ai agent setup. You can rehearse with the service off.");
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
			"Use ai agent thinking profile list|show|create|starter|delete|level ...");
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
			ShowProfile(actor, profile);
			return true;
		}
		if (actor.Account.Authority.Level < PermissionLevel.Founder)
			return Error(actor, "Only an implementor can change world thinking profiles.");
		if (operation is "create" or "starter")
		{
			var name = command.SafeRemainingArgument.Trim();
			if (name.Length is < 1 or > 80 || NpcThinkingProfileStore.Get(name) is not null)
				return Error(actor, "Supply a new profile name of at most 80 characters.");
			var profile = NewProfile(name, operation == "starter");
			if (!NpcThinkingProfileStore.Save(profile)) return Error(actor, "The profile could not be saved.");
			NpcAgentRuntime.Invalidate(actor.Gameworld);
			actor.OutputHandler.Send(operation == "starter"
				? $"Created {name.ColourName()}. Use {($"ai set starter worker \"{name}\"").ColourCommand()} on a fresh definition. No NPC was enabled."
				: $"Created {name.ColourName()}. Configure the levels with {"ai agent thinking profile level".ColourCommand()}.");
			ShowProfile(actor, profile);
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
		return Error(actor, "Use ai agent thinking profile list|show|create|starter|delete|level ...");
	}

	private static bool Check(ICharacter actor, StringStack command)
	{
		INPC? selected = null;
		var ai = command.IsFinished
			? actor.CombinedEffectsOfType<BuilderEditingEffect<IArtificialIntelligence>>().FirstOrDefault()?.EditingItem as AIControlledAI
			: FindAI(actor, command.SafeRemainingArgument);
		if (ai is null && !command.IsFinished && FindLiveNpc(actor, command.SafeRemainingArgument) is INPC target)
		{
			selected = target;
			ai = NpcAgentRuntime.Definition(target);
			if (ai is null)
				return Error(actor, $"{target.HowSeen(actor, true)} needs exactly one AI Controlled definition. See ai agent help starter.");
		}
		if (ai is null) return Error(actor, "Edit an AI Controlled definition or use ai agent check <definition or npc>.");
		var policy = NpcAgentRuntime.WorldPolicy(actor.Gameworld);
		var errors = ai.ConfigurationErrors(policy).ToList();
		var sb = new StringBuilder();
		sb.AppendLine($"Checking {ai.Name}".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine($"Definition valid: {(errors.Count == 0).ToColouredString()}    Active: {ai.IsActive.ToColouredString()}");
		sb.AppendLine($"World service: {(policy.IsActive ? "enabled".ColourValue() : "off".ColourError())}    " +
		              $"Provider key configured: {(!string.IsNullOrWhiteSpace(actor.Gameworld.GetStaticConfiguration("GPT_Secret_Key"))).ToColouredString()}");
		foreach (var error in errors) sb.AppendLine(error.ColourError());
		if (!policy.IsActive) sb.AppendLine("An implementor must enable the world service with ai agent policy active on.".ColourError());
		if (string.IsNullOrWhiteSpace(actor.Gameworld.GetStaticConfiguration("GPT_Secret_Key")))
			sb.AppendLine("The world has no provider key. Ask an implementor to configure it.".ColourError());
		if (policy.MaxConcurrentRequests <= 0 || policy.WorldDailyTokenLimit <= 0)
			sb.AppendLine("Check the world concurrency and daily token ceilings.".ColourError());
		sb.AppendLine();
		sb.AppendLine($"Effective models and limits ({ai.Tier})".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
		ai.DescribeConfiguration(sb, actor, policy);
		if (ai.EmbodiedEnabled)
		{
			foreach (var warning in ai.GrantWarnings()) sb.AppendLine(warning.ColourError().Wrap(actor.InnerLineFormatLength));
			INPC[] here = selected is not null ? [selected] : actor.Location?.LayerCharacters(actor.RoomLayer).OfType<INPC>()
				.Where(x => x.AIs.Contains(ai) && actor.CanSee(x)).Take(10).ToArray() ?? [];
			if (here.Length == 0)
				sb.AppendLine($"No visible body here uses this definition. Attach it with {($"ai add {ai.Id} <npc>").ColourCommand()}.");
			foreach (var npc in here)
			{
				var issue = ai.ControllerConflict(npc.AIs, npc.GroupAI is not null);
				sb.AppendLine($"{npc.HowSeen(actor)}: {issue?.ColourError() ?? "attached".ColourValue()}");
				if (!ai.AllowedRoomIds.Contains(npc.Location.Id)) sb.AppendLine("    Outside the permitted area.".ColourError());
				if (npc.AffectedBy<NpcAgentPause>()) sb.AppendLine("    External decisions are paused on this body.".ColourError());
				if (NpcAgentRuntime.PrivateScene(npc)) sb.AppendLine("    External decisions are suspended in this scene.".ColourError());
				NpcEmbodiedTools.DescribeLocalCourt(sb, actor, npc, ai);
			}
			if (here.Length > 0) sb.AppendLine("Use ai agent simulate <npc> for event choices and a local size check.".ColourCommand());
		}
		actor.OutputHandler.Send(sb.ToString());
		return true;
	}

	private static bool Simulate(ICharacter actor, StringStack command)
	{
		actor.OutputHandler.Send(NpcAgentRuntime.InspectWithoutScripts(actor, () => ReadSimulation(actor, command)));
		return true;
	}

	private static string ReadSimulation(ICharacter actor, StringStack command)
	{
		if (FindLiveNpc(actor, command.PopSpeech()) is not INPC npc)
			return "Choose a nearby embodied NPC. See ai agent help simulate.".ColourError();
		var wake = command.PopSpeech().ToLowerInvariant();
		string? level = null;
		if (command.PeekSpeech().EqualTo("as"))
		{
			command.PopSpeech();
			level = command.PopForSwitch();
		}
		ICharacter? person = wake is "ambient" or "direct" or "followup" or "pc-entry" or "pc-exit" or "gesture" or "handoff" ? actor : null;
		if (command.PeekSpeech().EqualTo("from"))
		{
			command.PopSpeech();
			person = actor.Target(command.PopSpeech()) as ICharacter;
			if (person is null) return "You cannot see that person.".ColourError();
		}
		var detail = command.PeekSpeech().EqualTo("detail");
		if (detail) command.PopSpeech();
		return NpcAgentRuntime.Simulate(actor, npc, wake, level, person, command.SafeRemainingArgument, detail);
	}

	private static bool Preview(ICharacter actor, StringStack command)
	{
		var ai = FindAI(actor, command.PopSpeech());
		if (ai is null) return Error(actor, "There is no AI-controlled definition by that name or ID.");
		if (command.IsFinished) return Error(actor, "Supply a question to preview local knowledge retrieval.");
		actor.OutputHandler.Send(NpcAgentRuntime.Preview(actor, ai, command.SafeRemainingArgument));
		return true;
	}

	private static bool Operations(ICharacter actor, StringStack command, string section)
	{
		var target = command.IsFinished ? null : FindLiveNpc(actor, command.SafeRemainingArgument) as INPC;
		if (target is null && (section != "health" || !command.IsFinished))
			return Error(actor, "Choose a nearby NPC with ai agent health|pause|resume <npc>.");
		actor.OutputHandler.Send(section == "health" ? NpcAgentRuntime.Health(actor, target) :
			NpcAgentRuntime.SetPaused(actor, target!, section == "pause"));
		return true;
	}

	private static bool Debug(ICharacter actor, StringStack command)
	{
#if DEBUG
		if (actor.Account.Authority.Level < PermissionLevel.Founder) return Error(actor, "Implementor authority is required.");
		if (command.SafeRemainingArgument.EqualTo("off"))
			actor.OutputHandler.Send(NpcAgentRuntime.SetDebug(actor, null, 0));
		else if (FindLiveNpc(actor, command.PopSpeech()) is INPC npc &&
		         int.TryParse(command.SafeRemainingArgument, out var minutes) && minutes is >= 1 and <= 5)
			actor.OutputHandler.Send(NpcAgentRuntime.SetDebug(actor, npc, minutes));
		else return Error(actor, "Use ai agent debug <npc> <1-5 minutes> or ai agent debug off.");
		return true;
#else
		return Error(actor, "Provider payload diagnostics are unavailable in this build.");
#endif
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
		if (actor.Account.Authority.Level < PermissionLevel.SeniorAdmin)
			return Error(actor, "Senior administrator authority is required to administer private memory.");
		var definition = target is INPC live ? live.AIs.OfType<AIControlledAI>().FirstOrDefault() : null;
		if (definition is null) return Error(actor, "That character has no AI-controlled definition.");
		var token = command.PopSpeech();
		var confirm = command.SafeRemainingArgument.EqualTo("confirm");
		var body = CharacterInstanceIdentityComparer.PhysicalInstanceKey(target);
		var intent = NpcEmbodiedIntentEffect.For(target, definition.Id);
		try
		{
			if (operation == "clear" && token.ToLowerInvariant() is "character" or "general" && command.IsFinished)
			{
				var isCharacter = token.EqualTo("character");
				NpcAgentRuntime.ClearPrivateHistory(target);
				intent?.ForgetMoodEvidence(isCharacter);
				var deleted = NpcAgentStore.ClearMemory(definition.Id, body, isCharacter, !isCharacter);
				actor.OutputHandler.Send($"Cleared {deleted.ToStringN0Colour(actor)} {token} memory notes from {target.HowSeen(actor).TrimEnd()}.");
				return true;
			}
			if (operation == "delete" && confirm && long.TryParse(token.TrimStart('#'), System.Globalization.NumberStyles.AllowThousands, actor, out var note) && note > 0)
			{
				if (NpcAgentRuntime.RemoveRetainedInformation(target, definition, null, note) == 0)
					return Error(actor, "No such note on this NPC and definition.");
				actor.OutputHandler.Send($"Removed note #{note.ToStringN0Colour(actor)} from {target.HowSeen(actor).TrimEnd()}.");
				return true;
			}
			if (operation == "list" && command.IsFinished || operation == "forget" && confirm)
			{
				long? person = null;
				if (operation != "list" || !token.EqualTo("general"))
				{
					if (long.TryParse(token.TrimStart('#'), System.Globalization.NumberStyles.AllowThousands, actor, out var id)) person = id;
					else if (token.Length > 0 && actor.Target(token) is ICharacter who)
						person = CharacterInstanceIdentityComparer.IdentityId(who);
					if (person is not > 0) return Error(actor, "Choose a visible person or a positive character identity number.");
				}
				if (operation == "forget")
				{
					var removed = NpcAgentRuntime.RemoveRetainedInformation(target, definition, person, null);
					actor.OutputHandler.Send($"Removed {removed.ToStringN0Colour(actor)} notes and cleared structured links to character #{person!.Value.ToStringN0Colour(actor)} on {target.HowSeen(actor).TrimEnd()}. Review free text separately.");
					return true;
				}
				var notes = NpcAgentStore.AdministrativeNotes(definition.Id, body, person);
				var caption = person.HasValue ? $"Character #{person.Value.ToString("N0", actor)}" : "General Notes";
				var sb = new StringBuilder();
				sb.AppendLine($"{target.HowSeen(actor).TrimEnd()} - {caption}".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
				if (notes.Count == 0) sb.AppendLine("No matching saved notes.");
				foreach (var item in notes)
				{
					sb.AppendLine($"#{item.Id.ToStringN0Colour(actor)}  {item.Store.DescribeEnum().ColourName()}  {item.UpdatedOn.ToString("g", actor)} UTC  {item.Title.RawText().ColourName()}");
					sb.AppendLine(item.Text.RawText().Wrap(actor.InnerLineFormatLength, "\t"));
				}
				if (intent is not null && person.HasValue)
					sb.AppendLine(intent.ParticipantReport(actor, person.Value, DateTime.UtcNow));
				sb.AppendLine("Review general notes and plans separately for references in free text.");
				actor.OutputHandler.Send(sb.ToString());
				return true;
			}
		}
		catch (Exception ex)
		{
			return Error(actor, $"Could not confirm the memory operation ({ex.GetType().Name}). Check persistence and inspect the saved records.");
		}
		return Error(actor, "See ai agent help memory for status, list, forget, delete and clear.");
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
