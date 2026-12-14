#nullable enable
using MudSharp.Construction.Boundary;
using MudSharp.GameItems;

namespace MudSharp.NPC.AI;

internal sealed partial class NpcEmbodiedTools
{
	// Register once. All actor state is supplied by the observation at call time.
	internal static IEnumerable<NpcCapability> RegisterCapabilities()
	{
		foreach (var capability in TurnCapabilities()) yield return capability;
		foreach (var capability in PhysicalCapabilities()) yield return capability;
		foreach (var capability in HandlingCapabilities()) yield return capability;
		foreach (var capability in TravelCapabilities()) yield return capability;
		foreach (var capability in CompanionCapabilities()) yield return capability;
		foreach (var capability in CareCapabilities()) yield return capability;
		foreach (var capability in EncounterCapabilities()) yield return capability;
		foreach (var capability in SpecialistCapabilities()) yield return capability;
	}

	private static IEnumerable<NpcCapability> TurnCapabilities()
	{
		yield return new("appraise", "agency", "Assess the event against your immediate intention. Choose a route and mood change. Use a review route when new evidence calls the plan into question; give the observation in reason.",
			NpcToolLevels.Appraisal, NpcToolEffect.Control, NpcToolHandler.Appraise, s => s.Appraisal(),
			Configurable: false, Immediate: true);
		yield return new("plan", "agency", "Revise your intentions. next_step is the single immediate plan, goal the character's short-term plan, medium_goal the character's long-term plan. Empty leaves a field alone. [clear] finishes or drops that field. [confirm] deliberately renews next_step or a personal goal after checking it against the scene.",
			NpcToolLevels.Routine | NpcToolLevels.Reasoning, NpcToolEffect.Control, NpcToolHandler.Plan, s => s.Plan(),
			Configurable: false, Immediate: true,
			RoutineDescription: "Change next_step (immediate intention) or, when offered, goal (short-term intention). Empty leaves it alone. [clear] finishes that horizon. [confirm] renews it after review. You can act after revising.");
		yield return new("escalate", "agency", "Send a short, specific reason this situation needs more thought.",
			NpcToolLevels.Routine, NpcToolEffect.Control, NpcToolHandler.Escalate, s => s.Field("reason"),
			Configurable: false, Immediate: true);
		yield return new("reappraise", "agency", "Ask appraisal to reconsider your mood in light of a concrete new observation. Explain what changed.",
			NpcToolLevels.Routine, NpcToolEffect.Control, NpcToolHandler.Reappraise, s => s.Field("reason"),
			Configurable: false, Immediate: true);
		yield return new("review_plan", "agency", "Ask reasoning to review the longer plan. State the concrete change or obstacle. You retain your current intentions until revised.",
			NpcToolLevels.Routine, NpcToolEffect.Control, NpcToolHandler.ReviewPlan, s => s.Field("reason"),
			Configurable: false, Immediate: true);
		yield return new("situation", "agency",
			"Keep a tentative local belief beyond this conversation. Use a stable topic (1-40 letters, digits, - or _), summary <=140, reconsider condition <=100, confidence and 1-120 minutes. Same topic revises it. Zero minutes clears it. Do not repeat an observed obstacle. You can still act.",
			NpcToolLevels.Routine | NpcToolLevels.Reasoning, NpcToolEffect.Control, NpcToolHandler.Situation, s =>
			{
				s.Field("topic");
				s.Field("summary");
				s.Choice("confidence", ["tentative", "likely", "strong"]);
				s.Field("reconsider");
				s.Field("minutes", "integer");
			}, Configurable: false, Immediate: true);
		yield return new("objective", "agency",
			"Inspect one saved objective or change its status by id. Resume activates it and suspends any other active work. Complete and abandon retire it. Use fulfil after delivery to also release its sole linked, unchanged, unshared promise. Only the priority action changes priority (1-9). Otherwise pass 0 or the existing priority. You may act after inspecting.",
			NpcToolLevels.Reasoning, NpcToolEffect.Control, NpcToolHandler.Objective, s =>
			{
				s.Choice("action", ["inspect", "resume", "suspend", "monitor", "priority", "complete", "fulfil", "abandon"]);
				s.Target();
				s.Field("priority", "integer");
			}, Configurable: false, Immediate: true);
		yield return new("working_plan", "agency",
			"Use replace with id new for a separate objective, or its id to revise. State active suspends previous work. Priority 1-9. Up to four links to visible situation or other objective ids. Existing unchanged links may stay when out of sight. Choose a duty key or empty, objective (200 chars), up to 3 considerations (120 each), 1-6 short steps (task max 140 chars, prior observation max 120, done_when max 140). Split long tasks. Give the one current step an observable success condition. If already satisfied, mark done with evidence or clear finished work. To delegate that step supply delegation (200) and return_when (140), otherwise both empty. review_minutes 0-1440, zero disables timed review. To clear use the exact id and empty text/arrays, zero minutes. Only intentions change.",
			NpcToolLevels.Reasoning, NpcToolEffect.Control, NpcToolHandler.WorkingPlan, s => s.WorkingPlan(),
			Configurable: false, Immediate: true);
		yield return new("report_progress", "agency",
			"Report an already satisfied condition as completed without repeating the action. Give reasoning one short fact (aim for 100 characters, maximum 200). A report does not change the step or establish a world fact.",
			NpcToolLevels.Routine, NpcToolEffect.Control, NpcToolHandler.Progress,
			s => { s.Choice("status", ["completed", "blocked", "interrupted", "review"]); s.Field("reason"); },
			Configurable: false, Immediate: true);
		yield return new("discover", "agency", "Load the currently applicable tools in one permitted group.",
			NpcToolLevels.Full, NpcToolEffect.Control, NpcToolHandler.Discover, s => s.Discovery(),
			Configurable: false, Immediate: true);
		yield return new("wait", "agency", "Finish this turn. Defer your next scheduled wake by the requested seconds; zero uses your usual schedule.",
			NpcToolLevels.Actors, NpcToolEffect.Control, NpcToolHandler.Wait, s =>
			{
				if (s.Routine) return;
				s.Field("seconds", "integer");
				s.Field("completed", "boolean");
			},
			Configurable: true, Immediate: true,
			RoutineDescription: "End this turn quietly and keep your usual schedule.");
		yield return new("speak", "communication", "Say one line aloud and end this turn. Do any intended immediate action first. When kind and sources are requested, use social and an empty sources array for personal recollections. Cite offered document passages for grounded lore.",
			NpcToolLevels.Actors, NpcToolEffect.World, NpcToolHandler.Speak, s => s.Speech(),
			Configurable: true, Immediate: true,
			RoutineDescription: "Say one line aloud and end this turn. Choose an action instead if you intend to do it now.");
		yield return new("recall_memory", "memory", "Search your own recollections about this person or topic once this turn. Use a short specific topic.",
			NpcToolLevels.Reasoning, NpcToolEffect.Read, NpcToolHandler.Recall, s => s.Field("query"),
			Configurable: true, Immediate: false);
		yield return new("belief", "memory", "Save one enduring private opinion before replying. For a new belief choose new_topic for a general subject, new_here for a property of this place, or new_person:handle for your opinion of the recognised individual, including an entrant or a person you watched act. Give a short topic (48 characters). To update a belief choose revise:b# and keep its topic. Give your view in one short sentence (aim for 90 characters) and confidence. Choose a sentence from belief_sources for a report, reflection for your own judgement. For forget:b# leave text fields empty. Keep private details out of general topics.",
			NpcToolLevels.Reasoning, NpcToolEffect.Memory, NpcToolHandler.Belief, s =>
			{
				s.Target();
				s.Field("topic");
				s.Field("view");
				s.Choice("confidence", ["tentative", "likely", "strong"]);
			}, Configurable: true, Immediate: true);
		yield return new("relationship", "memory", "Only for a new enduring bond or a material change. Use remember for a new tie, revise to replace an existing one. Everyday requests do not need this tool. Choose speaker_and_you for your own bond, including when the speaker says you or me. Use speaker_and_bystander only for a reported tie to a third person. This replaces the previous account for that pair. Quote the speaker exactly in evidence (1-120 characters). Describe the tie briefly (1-100 characters). To forget it leave evidence and description empty.",
			NpcToolLevels.Reasoning, NpcToolEffect.Memory, NpcToolHandler.Relationship, s =>
			{
				s.Target();
				s.Choice("action", ["remember", "revise", "forget"]);
				s.Field("evidence");
				s.Field("description");
			}, Configurable: true, Immediate: true);
		yield return new("remember_impression", "memory", "Save or revise your personal impression of this recognised visitor, citing one offered memory reference. You may express a judgement in up to 100 characters.",
			NpcToolLevels.Reasoning, NpcToolEffect.Memory, NpcToolHandler.Impression, s => { s.Field("reference"); s.Field("impression"); },
			Configurable: true, Immediate: false);
	}

	private static NpcCapability Native(string name, string group, string description, NpcToolEffect effect,
		Func<NpcEmbodiedTools, NpcActionInput, NpcToolOutcome> execute,
		Func<NpcEmbodiedTools, bool>? when = null,
		Func<NpcEmbodiedTools, IEnumerable<string>>? targets = null,
		string? argument = null, IEnumerable<string>? choices = null, bool reason = false,
		bool routine = true, NpcFightAccess fight = NpcFightAccess.None,
		bool movement = false, bool territory = false, Func<string, bool>? reconciles = null, bool directed = false, bool oncePerTurn = false,
		Func<NpcEmbodiedTools, IEnumerable<string>>? currentChoices = null)
	{
		void Parameters(NpcToolSchema schema)
		{
			if (targets is not null) schema.Target();
			if (argument is not null)
			{
				if (choices is null) schema.Field(argument);
				else schema.Choice(argument, schema.Arguments ?? choices);
			}
			if (reason) schema.Field("reason");
		}

		// An observation can narrow a declared enum, never add another verb.
		Func<NpcEmbodiedTools, IEnumerable<string>>? arguments = choices is not null && currentChoices is not null
			? view => choices.Intersect(currentChoices(view), StringComparer.Ordinal)
			: null;
		bool AvailableNow(NpcEmbodiedTools view) =>
			(when is null || when(view)) && (targets is null || targets(view).Any()) &&
			(arguments is null || arguments(view).Any());

		return new(name, group, description, routine ? NpcToolLevels.Actors : NpcToolLevels.Full,
			effect, NpcToolHandler.Native, Parameters,
			new NpcNativeAction(AvailableNow, execute, targets, argument, fight, movement, territory, reconciles, directed, oncePerTurn, arguments));
	}

	private NpcToolOutcome OnTarget(string handle, Func<Target, NpcToolOutcome> act)
	{
		if (!_targets.TryGetValue(handle, out var target))
			return NpcToolOutcome.Refused("That target handle has expired or is not visible.");
		return StillPerceivable(target) ? act(target) :
			NpcToolOutcome.Refused("That target is no longer visible or reachable.");
	}

	private IEnumerable<string> Handles(Func<Target, bool> matches) =>
		_targets.Values.Where(matches).Select(x => x.Handle);

	private static IEnumerable<NpcCapability> PhysicalCapabilities()
	{
		yield return Native("stop_activity", "agency",
			"Stop your own current timed activity. This does not cancel your intentions or another person's actions.", NpcToolEffect.World,
			(v, _) => v.StopActivity(), when: v => v.CanStopActivity());
		yield return Native("inspect", "senses",
			"Read-only check of a visible target. A container shows a sample of visible contents when open or transparent. No item moves. Unseen contents are unknown.", NpcToolEffect.Read,
			(v, a) => v.OnTarget(a.Target, v.InspectAndReviewSite),
			targets: v => v.Handles(v.StillPerceivable),
			fight: NpcFightAccess.Allowed, reconciles: _ => true);
		yield return Native("scan_layers", "senses",
			"Quickly look above and below in this room once this turn. Use when a visitor or object might be on a different layer. Sightings are outside reach and a missed sighting proves nothing.",
			NpcToolEffect.Read, (v, _) => v.ScanLayers(), when: v => v.CanScanLayers(), oncePerTurn: true);
		yield return Native("move", "movement",
			"Start ordinary movement along a visible, permitted exit.", NpcToolEffect.World,
			(v, a) => v.OnTarget(a.Target, t => v.Move(t, false)),
			targets: v => v.TravelExits(false),
			movement: true);
		yield return Native("position", "movement",
			"Adopt an offered posture. Target the current room to settle in place, or a loose room item to position yourself beside it.", NpcToolEffect.World,
			(v, a) => v.OnTarget(a.Target, x => v.Position(x, a.Argument)),
			when: v => v.CanPositionNow(),
			targets: v => v.Handles(x => x.Kind == "room" || x is { Kind: "item", Context: "room" }),
			argument: "posture",
			choices: Postures.Select(x => x.Name), currentChoices: v => v._postures, territory: true);
		yield return Native("watch", "senses",
			"Keep watch through a visible adjacent exit. Remain here and notice activity you can perceive through it.", NpcToolEffect.World,
			(v, a) => v.OnTarget(a.Target, v.Watch),
			targets: v => v.Handles(v.CanWatch),
			territory: true);
		yield return Native("stop_watching", "senses",
			"Stop watching adjacent exits.", NpcToolEffect.World,
			(v, a) => v.StopWatching(),
			when: v => v.IsWatching(),
			territory: true);
		yield return Native("emote", "communication",
			"Supply a brief third-person verb phrase describing a visible gesture, e.g. 'lifts its head'. The game prefixes your appearance; omit the subject.", NpcToolEffect.World,
			(v, a) => v.Emote(a.Argument),
			argument: "text",
			territory: true);
		yield return Native("hide", "stealth",
			"Start finding a hiding place. Check your hiding state later. Witnesses may still see you.", NpcToolEffect.World,
			(v, a) => v.ExecuteFieldcraft("hide"),
			when: v => v.CanUseFieldcraft("hide"));
		yield return Native("unhide", "stealth",
			"Leave concealment and reveal yourself.", NpcToolEffect.World,
			(v, a) => v.ExecuteFieldcraft("unhide"),
			when: v => v.CanUseFieldcraft("unhide"));
		yield return Native("sneak", "stealth",
			"Begin moving stealthily on subsequent moves. You stay where you are for now.", NpcToolEffect.World,
			(v, a) => v.ExecuteFieldcraft("sneak"),
			when: v => v.CanUseFieldcraft("sneak"));
		yield return Native("stop_sneaking", "stealth",
			"Resume ordinary movement on subsequent moves.", NpcToolEffect.World,
			(v, a) => v.ExecuteFieldcraft("stop_sneaking"),
			when: v => v.CanUseFieldcraft("stop_sneaking"));
		yield return Native("search_tracks", "senses",
			"Spend one search interval reading nearby tracks with your available senses. On a later wake consult last_search for evidence before following a visible exit.", NpcToolEffect.World,
			(v, a) => v.ExecuteFieldcraft("search_tracks"),
			when: v => v.CanUseFieldcraft("search_tracks"));
		yield return Native("get", "objects",
			"Move a reachable item into your hands. This removes it from its present container or the ground. To verify its location use the scene or inspect.", NpcToolEffect.World,
			(v, a) => v.OnTarget(a.Target, v.Get),
			targets: v => v.Handles(x => x.Kind == "item" && v.CanGet((IGameItem)x.Entity)));
		yield return Native("put", "objects",
			"Transfer a held item into a reachable container. An item already inside is stored. Use the target and destination handles from the same inventory_transfers entry.", NpcToolEffect.World,
			(v, a) => v.TransferItem("put", a.Target, a.Argument),
			targets: v => v.TransferTargets("put"),
			argument: "destination");
		yield return Native("give", "objects",
			"Hand one held item to the intended recipient. inventory_transfers lists possible actions, never past events. Use a give pair there. If the intended recipient is missing for that item, keep it and ask if they can take it. Never substitute someone else.", NpcToolEffect.World,
			(v, a) => v.TransferItem("give", a.Target, a.Argument),
			targets: v => v.TransferTargets("give"),
			argument: "destination", directed: true);
		yield return Native("drop", "objects",
			"Set one whole held item down here. Use its target handle from inventory_transfers.", NpcToolEffect.World,
			(v, a) => v.TransferItem("drop", a.Target, a.Argument),
			targets: v => v.TransferTargets("drop"));
		yield return Native("eat", "sustenance",
			"Take one ordinary bite from the selected food or edible remains. Choose a target marked eat.", NpcToolEffect.World,
			(v, a) => v.OnTarget(a.Target, x => v.ConsumePortion("eat", x)),
			targets: v => v.Handles(x => x.Entity is IGameItem item && v.CanConsumeHere(item) && v.CanConsumePortion("eat", item)));
		yield return Native("drink", "sustenance",
			"Take one ordinary drink from the selected open vessel. Choose a target marked drink.", NpcToolEffect.World,
			(v, a) => v.OnTarget(a.Target, x => v.ConsumePortion("drink", x)),
			targets: v => v.Handles(x => x.Entity is IGameItem item && v.CanConsumeHere(item) && v.CanConsumePortion("drink", item)));
		yield return Native("graze", "sustenance",
			"Eat one bite of an offered local grazing yield directly.", NpcToolEffect.World,
			(v, a) => v.OnTarget(a.Target, x => v.UseYield("graze", x)),
			targets: v => v.Handles(x => x.Kind == "graze" && x.Entity is LocalYield y && v.CanUseYield("graze", y)));
		yield return Native("forage", "sustenance",
			"Begin a native search for food in an offered local yield category. It takes time and may fail. Check last_forage and the actual food on a later wake.", NpcToolEffect.World,
			(v, a) => v.OnTarget(a.Target, x => v.UseYield("forage", x)),
			targets: v => v.Handles(x => x.Kind == "forage" && x.Entity is LocalYield y && v.CanUseYield("forage", y)));
		yield return Native("remember_source", "sustenance",
			"Remember this visibly available source of food or water at this place, even if you do not use it now.", NpcToolEffect.Memory,
			(v, a) => v.OnTarget(a.Target, v.RememberSeenSource),
			targets: v => v.Handles(x => v.SourceAt(x) is not null));
	}

	private static IEnumerable<NpcCapability> EncounterCapabilities()
	{
		yield return Native("warn", "combat",
			"Give the selected visitor one visible warning to back away. Supply a short third-person gesture, e.g. 'bares its teeth'. They have time to comply.", NpcToolEffect.World,
			(v, a) => v.OnTarget(a.Target, x => v.Warn(x, a.Argument)),
			targets: v => v.Handles(v.CanWarn),
			argument: "text",
			territory: true);
		yield return Native("engage", "combat",
			"Start normal combat with the warned visitor who still disregards the warning_boundary after time to comply. Choose their current character handle marked can_engage.", NpcToolEffect.World,
			(v, a) => v.OnTarget(a.Target, v.Engage),
			targets: v => v.Handles(v.CanAttack));
		yield return Native("hunt", "combat",
			"Start a native animal pursuit of a currently perceived eligible non-player prey. The engine applies prey, combat, territory and movement rules. Choose a target marked can_hunt.", NpcToolEffect.World,
			(v, a) => v.ExecuteHunting("hunt", a.Target),
			targets: v => v.Handles(v.IsHuntTarget));
		yield return Native("abandon_hunt", "combat",
			"Give up this controller-directed pursuit. In combat the native animal tactic will try to disengage under ordinary rules.", NpcToolEffect.World,
			(v, a) => v.ExecuteHunting("abandon_hunt", a.Target),
			when: v => v.ActiveEmbodiedHunt() is not null,
			fight: NpcFightAccess.Allowed);
		yield return Native("truce", "combat",
			"Seek to end this combat. Accept an opponent's truce, leave if unopposed, or offer a truce under the usual combat rules.", NpcToolEffect.World,
			(v, a) => v.SeekTruce(),
			when: v => v.CanSeekTruce(),
			fight: NpcFightAccess.Review);
		yield return Native("stand_down", "combat",
			"Ease back and end this fight. You saw your opponent put the protected item down, it is still here, and you can now break off.", NpcToolEffect.World,
			(v, a) => v.StandDown(),
			when: v => v.CanStandDown(),
			fight: NpcFightAccess.Review);
		yield return Native("combat_status", "combat",
			"Review your current fight, range, stamina, strategy and local visible combatants.", NpcToolEffect.Read,
			(v, a) => NpcToolOutcome.Success(v.FightStatus()),
			when: v => v.CanManageFight(),
			fight: NpcFightAccess.Review, reconciles: name => name is "set_strategy" or "switch_target" or "withdraw");
		yield return Native("withdraw", "combat",
			"Try one combat action to break away. Use here to leave freely or back out of melee. Leaving the room also requires move and a withdraw_targets exit. Check the result afterwards.",
			NpcToolEffect.World, (v, a) => v.Withdraw(a.Target), targets: v => v.WithdrawTargets(),
			movement: true, fight: NpcFightAccess.Review);
		yield return Native("list_strategies", "combat",
			"Review your current fighting strategy and the melee stances you can adopt now.", NpcToolEffect.Read,
			(v, a) => NpcToolOutcome.Success(v.StrategyList()),
			when: v => v.CanManageFight(),
			fight: NpcFightAccess.Review, reconciles: name => name == "set_strategy");
		yield return Native("set_strategy", "combat",
			"Adopt an available melee stance for this fight. Your saved combat settings still apply.", NpcToolEffect.World,
			(v, a) => v.SetStrategy(a.Argument),
			when: v => v.CanManageFight(),
			argument: "strategy",
			choices: StanceKeys, currentChoices: v => v.AvailableStances(), fight: NpcFightAccess.Review);
		yield return Native("switch_target", "combat",
			"Turn to a different visible opponent already fighting you. Use a current switch_targets handle.", NpcToolEffect.World,
			(v, a) => v.SwitchTarget(a.Target),
			when: v => v.CanManageFight(),
			targets: v => v._switchTargets.Where(handle => v.CanSwitchTo(v._targets[handle])),
			fight: NpcFightAccess.Review);
	}

	private static IEnumerable<NpcCapability> SpecialistCapabilities()
	{
		yield return Native("curriculum", "knowledge",
			"Search your granted curriculum for passages matching a short query.", NpcToolEffect.Read,
			(v, a) => v.SearchCurriculum(a.Argument),
			when: v => v._ai.GroundedKnowledge,
			argument: "query",
			routine: false);
		yield return Native("lesson", "knowledge",
			"Offer formal teaching to the selected pupil, who chooses whether to accept. Check recent responses first. For examples or discussion use speech. Avoid repeating an offer unless the pupil asks for another lesson.", NpcToolEffect.World,
			(v, a) => v.OnTarget(a.Target, v.OfferLesson),
			targets: v => v.Handles(x => x.Kind == "lesson" && v.StillPerceivable(x)),
			routine: false, directed: true);
		yield return Native("study", "knowledge",
			"Accept or decline the specific lesson currently offered to you by a visible teacher.", NpcToolEffect.World,
			(v, a) => v.OnTarget(a.Target, x => v.RespondToLesson(x, a.Argument)),
			targets: v => v.Handles(x => x.Kind == "study" && v.StillPerceivable(x)),
			argument: "decision",
			choices: ["accept", "decline"]);
		yield return Native("callback", "integrations",
			"Apply the builder-bound item assessment to an offered item.", NpcToolEffect.Read,
			(v, a) => v.OnTarget(a.Target, v.RunCallback),
			when: v => IsSafeCallback(v._ai.EmbodiedCallback),
			targets: v => v.Handles(x => x.Kind == "item" && v.StillPerceivable(x)),
			routine: false);
		yield return Native("advocate_case", "advocacy",
			"Read one charge in your assigned hearing: the filing, counsel's actual public words so far, and the statutory penalty.", NpcToolEffect.Read,
			(v, a) => v.AdvocateAction("advocate_case", a.Target, a.Argument),
			targets: v => v.AdvocateChoices("advocate_case"),
			routine: false,
			reconciles: name => name == "advocate_argue");
		yield return Native("advocate_argue", "advocacy",
			"Present your own public, in-character argument on this charge in up to 600 characters. The court records your words and checks your advocacy skill once. Use a currently offered charge.", NpcToolEffect.World,
			(v, a) => v.AdvocateAction("advocate_argue", a.Target, a.Argument),
			targets: v => v.AdvocateChoices("advocate_argue"),
			argument: "text",
			routine: false);
		yield return Native("court_docket", "court",
			"Consult the docket of your authorised courtroom. Use current case handles from the court observation.", NpcToolEffect.Read,
			(v, a) => v.CourtAction("court_docket", a.Target, a.Argument, a.Reason),
			when: v => v._atBench,
			routine: false,
			reconciles: name => name.StartsWith("court_", StringComparison.Ordinal));
		yield return Native("court_summon", "court",
			"Call a docketed defendant to a new manual hearing. Custody, bail and courtroom rules apply.", NpcToolEffect.World,
			(v, a) => v.CourtAction("court_summon", a.Target, a.Argument, a.Reason),
			targets: v => v.CourtChoices("court_summon"),
			routine: false);
		yield return Native("court_case", "court",
			"Read this charge's public evidence, identification and the two counsels' arguments. A charge is an allegation.", NpcToolEffect.Read,
			(v, a) => v.CourtAction("court_case", a.Target, a.Argument, a.Reason),
			targets: v => v.CourtChoices("court_case"),
			routine: false,
			reconciles: name => name.StartsWith("court_", StringComparison.Ordinal));
		yield return Native("court_advance", "court",
			"Conduct the next procedural step for this hearing. The hearing's waiting field explains a pending argument or an open floor. Closing remarks are optional.", NpcToolEffect.World,
			(v, a) => v.CourtAction("court_advance", a.Target, a.Argument, a.Reason),
			targets: v => v.CourtChoices("court_advance"),
			routine: false);
		yield return Native("court_rule", "court",
			"At Verdict, announce and record your finding on one charge. The court hears the reasons you supply. Give one or two complete sentences weighing the evidence and advocacy in character.", NpcToolEffect.World,
			(v, a) => v.CourtAction("court_rule", a.Target, a.Argument, a.Reason),
			targets: v => v.CourtChoices("court_rule"),
			argument: "finding",
			routine: false,
			choices: ["guilty", "acquit"], reason: true);
		yield return Native("court_sentence", "court",
			"Sentence this previously decided guilty charge within its law's native punishment strategy. Severity varies within that law.", NpcToolEffect.World,
			(v, a) => v.CourtAction("court_sentence", a.Target, a.Argument, a.Reason),
			targets: v => v.CourtChoices("court_sentence"),
			argument: "severity",
			routine: false,
			choices: ["lenient", "standard", "severe"]);
		yield return Native("patrol_status", "patrol",
			"Check your orders, current outing, companions and actual progress. Your account of events is separate from confirmed movement.", NpcToolEffect.Read,
			(v, a) => v.PatrolAction("patrol_status", a.Target, a.Argument, a.Reason),
			when: v => v.PatrolAvailable("patrol_status"),
			reconciles: name => name.StartsWith("patrol_", StringComparison.Ordinal));
		yield return Native("patrol_begin", "patrol",
			"Start a new outing under the standing order. Select your first recruit here. Give your purpose in reason and a condition for returning in return_when (each 1-140 characters).", NpcToolEffect.World,
			(v, a) => v.PatrolAction("patrol_begin", a.Target, a.Argument, a.Reason),
			when: v => v.PatrolAvailable("patrol_begin"),
			targets: v => v.RecruitChoices().Select(x => x.Handle),
			argument: "return_when", reason: true, routine: false, oncePerTurn: true);
		yield return Native("patrol_enlist", "patrol",
			"Choose another available recruit before departure. Your order sets a maximum, not a required head count.", NpcToolEffect.World,
			(v, a) => v.PatrolAction("patrol_enlist", a.Target, a.Argument, a.Reason),
			when: v => v.PatrolAvailable("patrol_enlist"),
			targets: v => v.RecruitChoices().Select(x => x.Handle), routine: false);
		yield return Native("patrol_cross", "patrol",
			"Choose a visible permitted exit. Try to lead your own patrol through together. A crossing can be refused. Check progress again after moving.", NpcToolEffect.World,
			(v, a) => v.PatrolAction("patrol_cross", a.Target, a.Argument, a.Reason),
			when: v => v.PatrolAvailable("patrol_cross"),
			targets: v => v.PatrolExits().Select(x => x.Handle), movement: true);
		yield return Native("patrol_muster", "patrol",
			"Muster your assigned recruits who are present and available here. Choose an approved initial route. The assignment runs once.", NpcToolEffect.World,
			(v, a) => v.PatrolAction("patrol_muster", a.Target, a.Argument, a.Reason),
			when: v => v.PatrolAvailable("patrol_muster"),
			targets: v => v.PatrolRouteChoices(),
			routine: false);
		yield return Native("patrol_invite", "patrol",
			"Invite the visible player to join at muster. The invitation is optional and they can leave later.", NpcToolEffect.World,
			(v, a) => v.PatrolAction("patrol_invite", a.Target, a.Argument, a.Reason),
			when: v => v.PatrolAvailable("patrol_invite"),
			targets: v => v.PatrolInviteChoices().Select(x => x.Handle),
			routine: false);
		yield return Native("patrol_route", "patrol",
			"Select an approved alternative that shares the legs you have already travelled.", NpcToolEffect.World,
			(v, a) => v.PatrolAction("patrol_route", a.Target, a.Argument, a.Reason),
			when: v => v.PatrolAvailable("patrol_route"),
			targets: v => v.PatrolRouteChoices(),
			routine: false);
		yield return Native("patrol_step", "patrol",
			"Lead the party along the next approved leg. This tries ordinary party movement, which can be blocked. Inspect the result and regroup or ask reasoning for help when necessary.", NpcToolEffect.World,
			(v, a) => v.PatrolAction("patrol_step", a.Target, a.Argument, a.Reason),
			when: v => v.PatrolAvailable("patrol_step"),
			movement: true);
		yield return Native("patrol_finish", "patrol",
			"Dismiss your party and file a brief report in reason (1-140 characters). Complete after an outing back at muster with the recruits, following the full circuit if assigned. You may instead abort. Speak separately to give a public report.", NpcToolEffect.World,
			(v, a) => v.PatrolAction("patrol_finish", a.Target, a.Argument, a.Reason),
			when: v => v.PatrolAvailable("patrol_finish"),
			argument: "outcome",
			routine: false,
			choices: ["complete", "abort"], reason: true);
	}
}
