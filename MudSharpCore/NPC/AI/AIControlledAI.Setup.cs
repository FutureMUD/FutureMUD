#nullable enable

namespace MudSharp.NPC.AI;

public sealed partial class AIControlledAI
{
	internal (string Model, string Effort) DefaultModel(NpcAgentWorldPolicy policy)
	{
		var model = Tier == "featured" ? policy.FeaturedModel : policy.StandardModel;
		var effort = Tier == "featured" ? policy.FeaturedReasoningEffort : policy.StandardReasoningEffort;
		return (string.IsNullOrWhiteSpace(model) ? policy.Model : model,
			string.IsNullOrWhiteSpace(effort) ? policy.ReasoningEffort : effort);
	}

	internal string? ControllerConflict(IEnumerable<IArtificialIntelligence> attached, bool grouped)
	{
		if (!EmbodiedEnabled) return null;
		if (grouped) return "Group AI already directs this body. Remove it from the Group AI before enabling embodied actions.";
		var locomotion = _embodiedTools.Overlaps(["move", "follow", "patrol_step", "patrol_cross", "hunt", "join_as_follower", "offer_to_guide"]);
		var pursuit = _embodiedTools.Overlaps(["engage", "hunt", "withdraw", "switch_target", "stand_down", "set_strategy"]);
		var care = UseActiveNeeds || DreamingEnabled || _embodiedTools.Overlaps(["eat", "drink", "graze", "forage"]);
		if (!locomotion && !pursuit && !care) return null;
		foreach (var other in attached)
		{
			if (other is AnimalAI { Hunting.EmbodiedControl: true }) continue;
			if (other is CreatureAIBase || locomotion && other is PathingAIBase or WandererAI ||
			    pursuit && other is AggressorAI or TrackingAggressorAI or SemiAggressiveAI or AggressivePatherAI)
				return $"{other.Name} also directs this body. Remove the overlapping controller or grants. An Animal AI can use embodied helper mode.";
		}
		return null;
	}

	internal IEnumerable<string> ConfigurationErrors(NpcAgentWorldPolicy policy)
	{
		if (AllowedRoomIds.Count == 0) yield return "Choose a room with ai set area add here.";
		else if (AllowedRoomIds.Any(id => Gameworld.Rooms.Get(id) is null)) yield return "Replace missing rooms with ai set area remove|add.";
		if (DebounceWindow >= DecisionDeadline || DecisionDeadline > SessionTimeout)
			yield return "Set debounce below deadline and deadline at or below session timeout.";
		if (InputTokenLimit <= 0 || OutputTokenLimit <= 0 || HourlyRequestLimit <= 0 || DailyTokenLimit <= 0)
			yield return "A body or world tier limit is zero. Check ai set limit and ai agent policy show.";
		if (ThinkingEnabled && (!EmbodiedEnabled || !policy.ThinkingProfiles.ContainsKey(Thinking.ProfileName)))
			yield return "Tiered thinking requires ai set embodied on and ai set thinking profile <name>.";
		if (ThinkingEnabled && !Thinking.Moods.ContainsKey(Thinking.Baseline))
			yield return "Define a mood and select it with ai set thinking mood baseline <key>.";
		if (EmbodiedEnabled && _embodiedTools.Count == 0) yield return "Grant at least one action with ai set tools add <tool>.";
		if (AttendFollowupSpeech && !AttendDirectSpeech) yield return "Enable direct speech before follow-ups.";
		// Reviewing a warning needs an earlier turn to issue it. A routed combat
		// event can start a turn independently only if the fight can be reviewed.
		if (!AIControlledThinking.EventNames.Any(e => e is not ("review" or "watch" or "hunt" or "companion") &&
		    (e != "combat" || _embodiedTools.Any(NpcEmbodiedTools.IsFightReviewTool)) && WakeBlock(e, policy) is null))
			yield return "No enabled event reaches an available model. Check the routes below and ai agent help starter.";
		if (!EmbodiedEnabled || AttendDirectSpeech || AttendFollowupSpeech || AttendAmbientSpeech)
		{
			if (string.IsNullOrWhiteSpace(RoleInstructions)) yield return "Describe this character with ai set role.";
			if (string.IsNullOrWhiteSpace(VoiceInstructions)) yield return "Choose how they speak with ai set voice.";
			if (!SpeakEnabled && !WaitEnabled) yield return "Enable speech or waiting with ai set capability speak|wait on.";
			if (GroundedKnowledge && !NpcAgentStore.GrantedDocumentIds(Id)
				    .Select(id => Gameworld.AIStorytellerReferenceDocuments.Get(id))
				    .Any(x => x is not null && !string.IsNullOrWhiteSpace(x.DocumentContents)))
				yield return "Grant a populated reference document or select ai set knowledge personal.";
		}
	}

	internal static string LevelName(string level) => level == "legacy" ? "decision" : level;

	internal string EffectiveRoute(string wake) => ThinkingEnabled && EmbodiedEnabled ? Thinking.Route(wake) : "legacy";

	internal string? WakeBlock(string wake, NpcAgentWorldPolicy policy)
	{
		var route = EffectiveRoute(wake);
		if (!EmbodiedEnabled && wake is not ("direct" or "followup" or "ambient")) return "requires embodied behaviour";
		if (route == "legacy" && wake is not ("direct" or "followup" or "ambient" or "pc-entry" or "periodic" or "court"))
			return "requires tiered thinking";
		var disabled = wake switch
		{
			"direct" when !AttendDirectSpeech => "enable direct attention",
			"followup" when !AttendFollowupSpeech || !AttendDirectSpeech => "enable direct and follow-up attention",
			"ambient" when !AttendAmbientSpeech => "enable ambient attention",
			"ambient" when route == "legacy" && (!UseAttentionClassifier || string.IsNullOrWhiteSpace(AttentionCue)) => "enable the classifier and set a cue",
			"ambient" when route == "legacy" && (policy.AttentionMaxInputTokens <= 0 || policy.AttentionMaxOutputTokens <= 0 ||
			    string.IsNullOrWhiteSpace(policy.AttentionModel) || !NpcAgentProtocol.SupportsEffort(policy.AttentionModel, policy.AttentionReasoningEffort)) => "check world classifier model, effort and limits",
			"periodic" when WakeInterval <= TimeSpan.Zero => "set a wake interval",
			"pc-entry" when !EmbodiedWakeOnPcEntry => "enable PC entry",
			"item" or "handoff" when _watchedItemPrototypeIds.Count == 0 => "watch an item prototype",
			"watch" when !_embodiedTools.Contains("watch") => "grant watch",
			"review" when !UsesPlanning => "enable tiered working plans",
			"hunt" when !_embodiedTools.Contains("hunt") => "grant hunt",
			"court" when !_embodiedTools.Contains("advocate_case") || !_embodiedTools.Contains("advocate_argue") => "requires advocate_case and advocate_argue",
			"court" when route is not ("reasoning" or "legacy") => "route counsel notifications to reasoning",
			"companion" when !_embodiedTools.Contains("end_travel") || !_embodiedTools.Contains("move") ||
				!_embodiedTools.Contains("offer_to_guide") && !(_embodiedTools.Contains("join_as_follower") && _embodiedTools.Contains("follow"))
				=> "grant move and end_travel, plus offer_to_guide or both join_as_follower and follow",
			_ when !AIControlledThinking.ValidEvent(wake) => "unknown event",
			_ => null
		};
		if (disabled is not null) return disabled;
		if (route == "off") return "route off";
		return LevelBlock(route, policy);
	}

	internal string? LevelBlock(string route, NpcAgentWorldPolicy policy)
	{
		var (model, effort) = DefaultModel(policy);
		if (route != "legacy")
		{
			var settings = Thinking.Level(route, policy, Tier);
			if (!settings.Enabled) return $"{route} disabled";
			model = settings.Model;
			effort = settings.Effort;
		}
		if (string.IsNullOrWhiteSpace(model)) return "no model configured";
		return NpcAgentProtocol.SupportsEffort(model, effort) ? null : $"unsupported effort {effort} for {model}";
	}

	internal void DescribeConfiguration(StringBuilder sb, ICharacter viewer, NpcAgentWorldPolicy policy)
	{
		var levels = ThinkingEnabled ? new[] { "appraisal", "routine", "reasoning" } : ["legacy"];
		foreach (var level in levels)
		{
			var settings = Thinking.Level(level, policy, Tier);
			var (model, effort) = level == "legacy" ? DefaultModel(policy) : (settings.Model, settings.Effort);
			var title = level == "legacy" ? "Decision" : level.Proper();
			if (LevelBlock(level, policy) is { } disabled)
			{
				sb.AppendLine($"{title}: {disabled.ColourError()}");
				continue;
			}
			sb.AppendLine($"{title}: {model.ColourName()} / {effort.ColourValue()} | " +
				$"{Math.Min(InputTokenLimit, settings.Input).ToStringN0Colour(viewer)} in, {Math.Min(OutputTokenLimit, settings.Output).ToStringN0Colour(viewer)} out, " +
				$"{Math.Min(HourlyRequestLimit, settings.Hourly).ToStringN0Colour(viewer)}/hour");
			if (level == "routine")
			{
				var tools = Thinking.RoutineTools.Where(x => _embodiedTools.Contains(x) && NpcEmbodiedTools.IsRoutineTool(x)).Order().ToList();
				sb.AppendLine($"    Routine grants: {(tools.Count == 0 ? "none" : tools.ListToString()).ColourValue()}".Wrap(viewer.InnerLineFormatLength));
			}
		}
		if (AttendAmbientSpeech && !ThinkingEnabled)
			sb.AppendLine($"Attention: {policy.AttentionModel.ColourName()} / {policy.AttentionReasoningEffort.ColourValue()}");
		sb.AppendLine($"Shared daily allowance: {DailyTokenLimit.ToStringN0Colour(viewer)} tokens per body");
		sb.AppendLine("Wake routes:");
		foreach (var wake in AIControlledThinking.EventNames)
		{
			var block = WakeBlock(wake, policy);
			if (block is not null && Thinking.Route(wake) == "off" && !RequestedWake(wake)) continue;
			var route = !ThinkingEnabled && wake == "ambient" ? "attention -> decision" : LevelName(EffectiveRoute(wake));
			sb.AppendLine($"    {wake.ColourName()} -> {route.ColourValue()}" + (block is null ? "" : $" ({block})".ColourError()));
		}
	}

	private bool RequestedWake(string wake) => wake switch
	{
		"direct" => AttendDirectSpeech,
		"followup" => AttendFollowupSpeech,
		"ambient" => AttendAmbientSpeech,
		"pc-entry" => EmbodiedWakeOnPcEntry,
		"periodic" => WakeInterval > TimeSpan.Zero,
		_ => false
	};

	internal IEnumerable<string> GrantWarnings()
	{
		if (_embodiedTools.Contains("speak") != SpeakEnabled)
			yield return "Speech needs both ai set tools add speak and ai set capability speak on.";
		if (_embodiedTools.Contains("callback") && EmbodiedCallback is null)
			yield return "No current callback binding. Use ai set callback to select or rebind a permitted program.";
		if (_embodiedTools.Contains("lesson") && !_embodiedLessons.Any(id => Gameworld.Knowledges.Get(id) is not null))
			yield return "Give the teacher an available lesson with ai set lessons add <knowledge>.";
		if (PlanningEnabled && !UsesPlanning)
			yield return "Working plans need tiered thinking and embodied behaviour.";
		if (_embodiedTools.Overlaps(["give", "put", "drop"]) && !Transfers.Valid)
			yield return "Transfers are blocked by an invalid policy. Reconfigure it with ai set transfer.";
		if (_embodiedTools.Any(NpcEmbodiedTools.RequiresCombatRoute) &&
		    WakeBlock("combat", NpcAgentRuntime.WorldPolicy(Gameworld)) is { } combat)
			yield return $"Combat route ({combat}). For warnings or fight reviews, use tiered thinking and ai set thinking route combat <level>.";
		if (_embodiedTools.Contains("engage") && !_embodiedTools.Contains("warn"))
			yield return "Engaging a visitor requires a prior warning. Grant warn or remove engage.";
		if (_embodiedTools.Contains("warn") && !WarnToLeaveRoom && _watchedItemPrototypeIds.Count == 0)
			yield return "Warnings need a watched item (ai set wake item add <prototype>) or ai set combat boundary room.";
		if (_embodiedTools.Overlaps(["offer_to_guide", "join_as_follower", "follow", "end_travel"]))
		{
			if (WakeBlock("companion", NpcAgentRuntime.WorldPolicy(Gameworld)) is { } travel)
				yield return $"Companion travel ({travel}). See ai set tools show offer_to_guide.";
			else if (_embodiedTools.Contains("join_as_follower") != _embodiedTools.Contains("follow"))
				yield return "Following requires both join_as_follower and follow.";
		}
		if (_embodiedTools.Contains("remember_source") && ResourceMemoryLimit == 0)
			yield return "Enable learned sites with ai set resource memory <1-16> before using remember_source.";
		if (_embodiedTools.Any(x => x.StartsWith("patrol_", StringComparison.Ordinal)))
		{
			if (!PatrolConfigured)
				yield return "Patrol needs a permitted rally point, a roster and either a standing order or a circuit. See ai agent help patrol.";
			var required = DiscretionaryPatrol
				? new[] { "patrol_status", "patrol_begin", "patrol_cross", "patrol_finish" }
				: ["patrol_status", "patrol_muster", "patrol_step", "patrol_finish"];
			var missing = required.Except(_embodiedTools).ToArray();
			if (missing.Length > 0)
				yield return $"To lead this patrol, grant {missing.ListToString()} with ai set tools add.";
			if (DiscretionaryPatrol && RecruitLimit > 1 && !_embodiedTools.Contains("patrol_enlist"))
				yield return "Only one recruit can join without patrol_enlist.";
			if (ThinkingEnabled && _thinking.Level("reasoning", NpcAgentRuntime.WorldPolicy(Gameworld), Tier).Enabled == false)
				yield return "Starting and closing a patrol requires Reasoning.";
			if (ThinkingEnabled && _thinking.RoutineTools.Any(x => x is "patrol_cross" or "patrol_step") &&
			    !_thinking.RoutineTools.Contains("patrol_status"))
				yield return "Include patrol_status among Routine tools to let it lead a crossing.";
		}
		if (ThinkingEnabled && _thinking.RoutineTools.Any(x => !_embodiedTools.Contains(x) || !NpcEmbodiedTools.IsRoutineTool(x)))
			yield return "Some Routine tools are unavailable. Use ai set thinking routine tools with granted, Routine-capable tools.";
		if (ThinkingEnabled && _thinking.Level("reasoning", NpcAgentRuntime.WorldPolicy(Gameworld), Tier).Enabled == false &&
		    _thinking.Level("routine", NpcAgentRuntime.WorldPolicy(Gameworld), Tier).Enabled == false)
			yield return "Only Appraisal is available. This NPC can notice things and change mood but cannot act.";
	}

	private bool SetStarter(ICharacter actor, StringStack command)
	{
		var mode = command.PopForSwitch();
		var profile = command.PopSpeech();
		if (mode is not ("quiet" or "creature" or "conversational" or "worker") || !command.IsFinished || mode != "quiet" && profile.Length == 0)
			return Error(actor, "Use ai set starter quiet [profile] or select creature, conversational or worker with a profile. See ai agent help starter.");
		if (IsActive || EmbodiedEnabled || ThinkingEnabled || _embodiedTools.Count > 0 || _thinking.ProfileName.Length > 0 ||
		    _thinking.Moods.Count > 0 || AIControlledThinking.EventNames.Any(x => Thinking.Route(x) != "off") ||
		    AttendDirectSpeech || AttendFollowupSpeech || AttendAmbientSpeech || EmbodiedWakeOnPcEntry || WakeInterval > TimeSpan.Zero)
			return Error(actor, "Starters initialise a new, inactive definition. Edit existing settings individually with ai set.");
		var policy = NpcAgentRuntime.WorldPolicy(Gameworld);
		if (profile.Length > 0)
		{
			if (!policy.ThinkingProfiles.TryGetValue(profile, out var value))
				return Error(actor, "Choose a world profile with ai agent thinking profile list.");
			var required = mode switch
			{
				"creature" => new[] { "appraisal", "routine" },
				"conversational" => ["appraisal", "reasoning"],
				"worker" => ["routine", "reasoning"],
				_ => ["reasoning"]
			};
			var absent = required.Where(x => value.Levels.GetValueOrDefault(x)?.Enabled != true).ToList();
			if (absent.Count > 0)
				return Error(actor, $"This starter needs {absent.ListToString()} enabled. Choose another profile with ai agent thinking profile list.");
		}
		WaitEnabled = EmbodiedEnabled = true;
		AttendDirectSpeech = SpeakEnabled = mode != "creature";
		GroundedKnowledge = false;
		_embodiedTools.Add("wait");
		if (SpeakEnabled) _embodiedTools.Add("speak");
		if (profile.Length > 0)
		{
			_thinking.ProfileName = profile;
			_thinking.SetMood("neutral", "Your usual temperament.");
			_thinking.Baseline = "neutral";
			if (AttendDirectSpeech) _thinking.SetRoute("direct", "reasoning");
			_thinking.Enabled = true;
		}
		if (mode == "conversational")
		{
			AttendFollowupSpeech = AttendAmbientSpeech = true;
			_thinking.SetRoute("ambient", "appraisal");
			_thinking.SetRoute("followup", "reasoning");
		}
		if (mode is "worker" or "creature")
		{
			EmbodiedWakeOnPcEntry = true;
			PlanningEnabled = mode == "worker";
			_thinking.SetRoute("pc-entry", mode == "worker" ? "routine" : "appraisal");
			_embodiedTools.UnionWith(["inspect", "emote"]);
			_thinking.SetRoutineTools(_embodiedTools.Where(NpcEmbodiedTools.IsRoutineTool));
		}
		RefreshEmbodiedWakeSubscriptions();
		var settings = mode == "creature" ? "role and area add here" : "role, voice and area add here";
		return ChangedSetting(actor, $"Starter {mode} applied. Use ai set {settings}, then ai agent check {Id}. Knowledge", "personal".ColourValue());
	}
}
