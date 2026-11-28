#nullable enable
using System.Text.RegularExpressions;
using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.PerceptionEngine.Outputs;
using MudSharp.PerceptionEngine.Parsers;
using MudSharp.Communication;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects.Concrete;
using MudSharp.Effects;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.RPG.Knowledge;
using MudSharp.Events;

namespace MudSharp.NPC.AI;

internal readonly record struct NpcToolOutcome(bool Succeeded, string Message)
{
	internal static NpcToolOutcome Success(string message) => new(true, message);
	internal static NpcToolOutcome Refused(string message) => new(false, message);
}

/// <summary>One decision's native, perception-bounded action surface. Handles expire when this view is replaced.</summary>
internal sealed partial class NpcEmbodiedTools
{
	private sealed record Target(string Handle, string Kind, string Name, object Entity, string Context);
	private sealed record LessonTarget(ICharacter Pupil, IKnowledge Subject);
	private readonly AIControlledAI _ai;
	private readonly NpcAgentReferences _references;
	private readonly bool _routine;
	private readonly ICharacter _npc;
	private readonly ICharacter? _speaker;
	private readonly Dictionary<string, Target> _targets = new(StringComparer.Ordinal);
	private readonly List<object> _viewTargets = [];
	private readonly Dictionary<string, int> _categoryCounts = new(StringComparer.Ordinal);
	private readonly List<NpcAgentPassage> _passages = [];
	private int _nextHandle;
	private readonly string _scope = Guid.NewGuid().ToString("N")[..10];
	public (ICharacter Student, ICharacter Teacher, IKnowledge Knowledge)? SuccessfulLessonOffer { get; private set; }

	private NpcEmbodiedTools(AIControlledAI ai, ICharacter npc, ICharacter? speaker, NpcAgentReferences references, bool routine)
	{
		_ai = ai;
		_references = references;
		_routine = routine;
		_npc = npc;
		_speaker = speaker;
		_fieldSite = npc.Location is not null && HasFieldcraft(ai) ? RouteSpatialService.Instance.GetEffectiveLocation(npc) : null;
		_fight = npc.Combat;
		_opponent = npc.CombatTarget;
		_observedStrategy = npc.CombatStrategyMode;
		if (CombatEnabled && ai.EmbodiedTools.Contains("stand_down") && _opponent is ICharacter opponent)
			_returned = NpcAgentRuntime.For(npc.Gameworld).ReturnedToGuard(ai, npc, opponent);
		if (CombatEnabled && ai.EmbodiedTools.Contains("warn")) _warning = NpcAgentRuntime.For(npc.Gameworld).CurrentWarning(npc, ai);
		ObserveTargets();
		ObserveLocalYields();
		if (_fight is not null && Grants("switch_target") && CanManageFight())
			_switchTargets.UnionWith(_targets.Values.Where(CanSwitchTo).Select(entry => entry.Handle));
		ObserveTransfers();
		ObserveCourt();
		ObserveAdvocacy();
		var available = Available;
		var callback = available.Contains("callback") ? _ai.EmbodiedCallback : null;
		View = new
		{
			room = Bound(_npc.Location?.HowSeen(_npc) ?? "unknown"),
			needs = PerceivedNeeds(_npc),
			known_resources = KnownResourceView(ai, npc),
			learned_resources = LearnedResourceView(ai, npc),
			exploration = ai.ResourceMemoryLimit > 0 && Grants("move") && npc.Location is { } location
				? NpcEmbodiedIntentEffect.For(npc, ai.Id)?.Resources.ExplorationView(location.Id, ai.AllowedRoomIds) : null,
			hunting = HuntView(),
			movement_blocked_by_activity = Grants("move") && MovementBlockedByActivity(),
			last_forage = Grants("forage") ? _npc.EffectsOfType<ForageFinding>().FirstOrDefault(x => x.Mind == ai)?.Result : null,
			combat = CombatEnabled ? CombatView() : null,
			stealth_and_tracking = StealthView(_ai, _npc),
			position_and_watch = _ai.EmbodiedTools.Any(x => x is "position" or "watch" or "stop_watching") ? TerritoryView() : null,
			court = _atBench || HasAdvocacy ? _courtView : null,
			targets = _viewTargets, available,
			inventory_transfers = _transfers.Count == 0 ? null : _transfers,
			known_study_subjects_sample = _ai.EmbodiedTools.Contains("study")
				? _npc.Knowledges.Where(k => k.Learnable.HasFlag(LearnableType.LearnableFromTeacher))
					.Take(8).Select(k => Bound(k.Name)).ToArray()
				: null,
			item_assessment = callback is null ? null : new { name = Bound(callback.FunctionName), predicate = callback.FunctionText.Trim() }
		};
	}

	public static NpcEmbodiedTools Observe(AIControlledAI ai, ICharacter npc, ICharacter? speaker, NpcAgentReferences references, bool routine = false) =>
		new(ai, npc, speaker, references, routine);

	/// <summary>Compact JSON containing only visible targets, short handles and currently usable actions.</summary>
	public object View { get; }
	internal string? CharacterHandle(ICharacter character) =>
		_targets.Values.FirstOrDefault(x => x.Kind == "character" && ReferenceEquals(x.Entity, character))?.Handle;
	public IReadOnlyList<string> Available => CanControlHere() && ReferenceEquals(_fight, _npc.Combat) ? new[] { "inspect", "emote", "move", "position", "watch", "stop_watching", "hide", "unhide", "sneak", "stop_sneaking", "search_tracks", "warn", "engage", "hunt", "abandon_hunt", "truce", "stand_down", "combat_status", "list_strategies", "set_strategy", "switch_target", "get", "put", "give", "drop", "open", "eat", "drink", "graze", "forage", "remember_source", "curriculum", "lesson", "study", "callback", "advocate_case", "advocate_argue", "court_docket", "court_summon", "court_case", "court_advance", "court_rule", "court_sentence" }
		.Where(x => _fight is null || IsFightReviewTool(x) || x is "inspect" or "abandon_hunt")
		.Where(x => _ai.EmbodiedTools.Contains(x))
		.Where(x => !_routine || IsRoutineTool(x) && _ai.Thinking.RoutineTools.Contains(x))
		.Where(ToolIsCurrentlyAvailable)
		.ToArray() : Array.Empty<string>();
	public IReadOnlyCollection<string> OfferedSources => _passages.Select(x => x.Handle).ToArray();
	internal static bool IsRoutineTool(string name) => name is "inspect" or "get" or "put" or "give" or "drop" or "open" or "move" or "position" or "watch" or "hide" or "unhide" or "sneak" or "stop_sneaking" or "search_tracks" or "stop_watching" or "warn" or "engage" or "hunt" or "abandon_hunt" or "truce" or "stand_down" or "combat_status" or "list_strategies" or "set_strategy" or "switch_target" or "emote" or "speak" or "wait" or "study" or "eat" or "drink" or "graze" or "forage" or "remember_source";

	internal static string Appearance(ICharacter observer, ICharacter subject) =>
		subject.HowSeen(observer, type: DescriptionType.Long, colour: false, flags: PerceiveIgnoreFlags.IgnoreInterfaceTags).RawText();

	public NpcToolOutcome Execute(string tool, string target, string argument, string reason = "")
	{
		SuccessfulLessonOffer = null;
		if (!Available.Contains(tool, StringComparer.Ordinal)) return NpcToolOutcome.Refused("That action is not currently available.");
		if (CourtTool(tool)) return CourtAction(tool, target, argument, reason);
		if (AdvocateTool(tool)) return AdvocateAction(tool, target, argument);
		if (tool is "hunt" or "abandon_hunt") return ExecuteHunting(tool, target);
		if (tool is "put" or "give" or "drop") return TransferItem(tool, target, argument);
		if (tool == "curriculum") return SearchCurriculum(argument);
		if (tool == "emote") return Emote(argument);
		if (tool is "hide" or "unhide" or "sneak" or "stop_sneaking" or "search_tracks") return ExecuteFieldcraft(tool);
		if (tool == "stop_watching") return StopWatching();
		if (tool == "combat_status") return NpcToolOutcome.Success(FightStatus());
		if (tool == "list_strategies") return NpcToolOutcome.Success(StrategyList());
		if (tool == "set_strategy") return SetStrategy(argument);
		if (tool == "switch_target") return SwitchTarget(target);
		if (tool == "truce") return SeekTruce();
		if (tool == "stand_down") return StandDown();
		if (!_targets.TryGetValue(target, out var entry)) return NpcToolOutcome.Refused("That target handle has expired or is not visible.");
		if (!StillPerceivable(entry)) return NpcToolOutcome.Refused("That target is no longer visible or reachable.");
		return tool switch
		{
			"inspect" => InspectAndReviewSite(entry),
			"remember_source" => RememberSeenSource(entry),
			"move" => Move(entry),
			"position" => Position(entry, argument),
			"watch" => Watch(entry),
			"warn" => Warn(entry, argument),
			"engage" => Engage(entry),
			"get" => Get(entry),
			"open" => Open(entry),
			"eat" or "drink" => ConsumePortion(tool, entry),
			"graze" or "forage" => UseYield(tool, entry),
			"lesson" => OfferLesson(entry),
			"study" => RespondToLesson(entry, argument),
			"callback" => RunCallback(entry),
			_ => NpcToolOutcome.Refused("Unknown action.")
		};
	}

	public static bool IsSafeCallback(IFutureProg? prog)
	{
		if (prog is null || prog.AcceptsAnyParameters || prog.StaticType != FutureProgStaticType.NotStatic ||
		    prog.ReturnType != ProgVariableTypes.Boolean ||
		    !prog.Parameters.SequenceEqual(new[] { ProgVariableTypes.Character, ProgVariableTypes.Item }) ||
		    !string.IsNullOrWhiteSpace(prog.CompileError) ||
		    !prog.NamedParameters.Select(x => x.Item2).SequenceEqual(new[] { "actor", "target" }, StringComparer.OrdinalIgnoreCase)) return false;
		// The entire source must be a single, bounded predicate over these ordinary physical properties.
		// In particular, function invocations, other variables and additional statements cannot match.
		const string term = @"(?:true|false|@target\.(?:iscontainer|isopenable|iswearable|isholdable))";
		var source = prog.FunctionText.Trim();
		return source.Length <= 240 && Regex.IsMatch(source,
			$@"\Areturn[ \t]+{term}(?:[ \t]+(?:and|or)[ \t]+{term}){{0,3}}\z",
			RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
	}

	private void ObserveTargets()
	{
		var room = _npc.Location;
		if (room is null || !_ai.AllowedRoomIds.Contains(room.Id)) return;
		Add("room", room.HowSeen(_npc), room);
		Add("inventory", "your inventory", _npc);
		var characters = room.LayerCharacters(_npc.RoomLayer).Where(x => x != _npc && _npc.CanSee(x));
		if (_fight is not null && (Grants("switch_target") || Grants("combat_status")))
			characters = characters.OrderByDescending(x => ReferenceEquals(x.Combat, _fight) && ReferenceEquals(x.CombatTarget, _npc))
				.ThenByDescending(x => ReferenceEquals(x, _opponent)).ThenByDescending(x => ReferenceEquals(x.Combat, _fight));
		if (_routine && _speaker is not null)
		{
			if (_speaker.Location == room && _speaker.RoomLayer == _npc.RoomLayer && _npc.CanSee(_speaker))
				Add("character", _speaker.HowSeen(_npc), _speaker, "speaker");
			characters = characters.Where(x => x != _speaker);
		}
		foreach (var character in characters.Take(_routine ? 4 : 12)) Add("character", character.HowSeen(_npc), character);
		var visibleItems = room.GameItems.Where(x => x.RoomLayer == _npc.RoomLayer && _npc.CanSee(x)).Take(16).ToArray();
		foreach (var item in _npc.Body.ItemsInHands.Concat(_npc.Body.ExternalItems).Concat(_npc.Body.WornItems).Where(x => _npc.CanSee(x)).Distinct().Take(_routine ? 4 : 16)) Add("item", item.HowSeen(_npc), item, _npc.Body.ItemsInHands.Contains(item) ? "held" : _npc.Body.WornItems.Contains(item) ? "worn" : "carried");
		foreach (var item in visibleItems) Add("item", item.HowSeen(_npc), item, "room");
		var accessibleItems = visibleItems.Concat(_npc.Body.ItemsInHands).Concat(_npc.Body.ExternalItems).Concat(_npc.Body.WornItems).Where(x => _npc.CanSee(x)).Distinct().Take(48).ToArray();
		foreach (var container in accessibleItems
			         .Where(x => x.GetItemType<IContainer>() is not null &&
		                     (x.GetItemType<IContainer>()!.Transparent || x.GetItemType<IOpenable>()?.IsOpen != false)))
		{
			var parent = _targets.Values.FirstOrDefault(x => ReferenceEquals(x.Entity, container));
			foreach (var item in container.GetItemType<IContainer>()!.Contents.Where(x => _npc.CanSee(x)).Take(12)) Add("item", item.HowSeen(_npc), item, $"inside {parent?.Handle ?? "visible container"}");
		}
		var intent = _ai.ResourceMemoryLimit > 0 && Grants("move") ? NpcEmbodiedIntentEffect.For(_npc, _ai.Id) : null;
		var exits = VisibleExits(_ai, _npc, room).Take(_routine && intent is null ? 4 : 12).ToArray();
		if (intent is not null && intent.Resources.Survey(room.Id, room.HowSeen(_npc, colour: false), exits.Select(x => PerceivedWay(_npc, x))))
			intent.RefreshSavedEffect();
		foreach (var exit in exits)
		{
			var context = intent?.Resources.PassageContext(room.Id, PerceivedWay(_npc, exit), DateTime.UtcNow) ?? "";
			if (exit.Exit.Door is { IsOpen: false } door && _npc.CanSee(door.Parent))
				context = ("The door is closed. " + context).TrimEnd();
			Add("exit", exit.DescribeFor(_npc), exit, context);
		}
		if (!_routine && _ai.EmbodiedTools.Contains("lesson") && _ai.EmbodiedLessons.Count > 0)
		{
			IEnumerable<ICharacter> pupils = _speaker is not null ? [_speaker] :
				_targets.Values.Where(x => x.Kind == "character").Select(x => (ICharacter)x.Entity);
			var subjects = _npc.Knowledges.Where(k => _ai.EmbodiedLessons.Contains(k.Id) &&
				k.Learnable.HasFlag(LearnableType.LearnableFromTeacher)).Take(12).ToList();
			foreach (var pupil in pupils.Where(CanOfferLessonNow).Take(6).ToArray())
			{
				foreach (var subject in subjects.Where(k => CanOfferSubject(pupil, k)))
					Add("lesson", subject.Name, new LessonTarget(pupil, subject), $"offer to {pupil.HowSeen(_npc, colour: false)}");
			}
		}
		if (_ai.EmbodiedTools.Contains("study"))
		{
			foreach (var offer in _npc.EffectsOfType<Accept>().Where(CanStudy).Take(4))
			{
				var lesson = (KnowledgeLessonProposal)offer.Proposal;
				Add("study", lesson.Knowledge.Name, offer,
					$"offered by {lesson.Teacher.HowSeen(_npc, colour: false)}");
			}
		}
	}

	private static string Bound(string text)
	{
		var plain = text.RawText();
		return plain.Length > 120 ? plain[..120] : plain;
	}

	private static IEnumerable<IRoomExit> VisibleExits(AIControlledAI ai, ICharacter npc, IRoom room) =>
		room.ExitsFor(npc).Where(x => ai.AllowedRoomIds.Contains(x.Destination.Id) && npc.CanSee(room, x));

	private static NpcResourceRecollections.SeenExit PerceivedWay(ICharacter npc, IRoomExit exit) =>
		new(exit.Exit.Id, exit.Destination.Id, Bound(exit.DescribeFor(npc, false)));

	internal static object? AppraisalExploration(AIControlledAI ai, ICharacter npc, NpcResourceRecollections memory)
	{
		if (ai.ResourceMemoryLimit == 0 || !ai.EmbodiedTools.Contains("move") || npc.Location is not { } room ||
		    !ai.AllowedRoomIds.Contains(room.Id)) return null;
		return new { here = Bound(room.HowSeen(npc, colour: false)), visible_untried_openings = VisibleExits(ai, npc, room)
			.Take(12).Select(x => PerceivedWay(npc, x)).Where(x => memory.Untried(room.Id, x)).Take(4)
			.Select(x => x.Direction).ToArray() };
	}
	private void Add(string kind, string name, object entity, string context = "")
	{
		var limit = kind switch { "room" or "inventory" => 1, "character" => 12, "item" => 32, "exit" => 12, "graze" or "forage" => 8, "lesson" or "study" => 12, _ => 0 };
		if (_routine && !(kind == "exit" && _ai.ResourceMemoryLimit > 0 && Grants("move")))
			limit = Math.Min(limit, kind == "item" ? 6 : 4);
		if (limit == 0 || _categoryCounts.GetValueOrDefault(kind) >= limit) return;
		_categoryCounts[kind] = _categoryCounts.GetValueOrDefault(kind) + 1;
		var handle = $"{_scope}-{++_nextHandle}";
		_targets[handle] = new Target(handle, kind, name, entity, context);
		var label = new { handle, type = kind, name = Bound(name), context = Bound(context) };
		if (kind == "character" && entity is ICharacter character)
		{
			_viewTargets.Add(new { label.handle, label.type, label.name, label.context,
				appearance = Bound(Appearance(_npc, character)), can_hunt = _ai.EmbodiedTools.Contains("hunt") && IsHuntTarget(_targets[handle]) });
			return;
		}
		if (entity is IGameItem item && (_ai.EmbodiedTools.Contains("eat") || _ai.EmbodiedTools.Contains("drink")) && CanConsumeHere(item))
		{
			var uses = new[] { "eat", "drink" }.Where(tool => _ai.EmbodiedTools.Contains(tool) &&
				(!_routine || _ai.Thinking.RoutineTools.Contains(tool)) && CanConsumePortion(tool, item)).ToArray();
			if (uses.Length > 0)
			{
				_viewTargets.Add(new { label.handle, label.type, label.name, label.context, uses });
				return;
			}
		}
		_viewTargets.Add(label);
	}

	private bool MovementBlockedByActivity() => _npc.CombinedEffectsOfType<IEffect>().Any(x => x.IsBlockingEffect("movement"));

	// Constrain these physical choices in the provider schema as well as at execution.
	internal IEnumerable<string>? TargetChoices(string tool) => tool switch
	{
		"court_summon" or "court_case" or "court_advance" or "court_rule" or "court_sentence" => CourtChoices(tool),
		"advocate_case" or "advocate_argue" => AdvocateChoices(tool),
		"remember_source" => _targets.Values.Where(x => SourceAt(x) is not null).Select(x => x.Handle),
		"inspect" => _targets.Values.Where(StillPerceivable).Select(x => x.Handle),
		"move" => MovementBlockedByActivity() ? [] : _targets.Values.Where(x => x.Kind == "exit").Select(x => x.Handle),
		"hunt" => _targets.Values.Where(IsHuntTarget).Select(x => x.Handle),
		"graze" or "forage" => _targets.Values.Where(x => x.Kind == tool && x.Entity is LocalYield y && CanUseYield(tool, y)).Select(x => x.Handle),
		"eat" or "drink" => _targets.Values.Where(x => x.Entity is IGameItem item && CanConsumeHere(item) && CanConsumePortion(tool, item)).Select(x => x.Handle),
		_ => null
	};

	private bool ToolIsCurrentlyAvailable(string tool) => tool switch
	{
		"court_docket" => _atBench,
		"advocate_case" or "advocate_argue" => AdvocateChoices(tool).Any(),
		"court_summon" or "court_case" or "court_advance" or "court_rule" or "court_sentence" => CourtChoices(tool).Any(),
		// Memory is offered by the reasoning runtime after checking stores and the recognised subject.
		"recall_memory" or "remember_impression" => false,
		"move" or "graze" or "forage" or "remember_source" or "eat" or "drink" or "hunt" => TargetChoices(tool)!.Any(),
		"abandon_hunt" => ActiveEmbodiedHunt() is not null,
		"hide" or "unhide" or "sneak" or "stop_sneaking" or "search_tracks" => CanUseFieldcraft(tool),
		"position" => CanPositionNow(),
		"watch" => _targets.Values.Any(CanWatch),
		"stop_watching" => IsWatching(),
		"warn" => _targets.Values.Any(CanWarn),
		"engage" => _targets.Values.Any(CanAttack),
		"combat_status" or "list_strategies" => CanManageFight(),
		"set_strategy" => CanManageFight() && CanChangeStance() && AvailableStances().Any(),
		"switch_target" => CanManageFight() && _switchTargets.Any(handle => CanSwitchTo(_targets[handle])),
		"truce" => CanSeekTruce(),
		"stand_down" => CanStandDown(),
		"put" or "give" or "drop" => _transfers.Any(x => x.Tool == tool),
		"get" => _targets.Values.Any(x => x.Kind == "item" && CanGet((IGameItem)x.Entity)),
		"open" => _targets.Values.Any(x => x.Kind == "item" && IsClosedOpenable((IGameItem)x.Entity)) || _targets.Values.Any(x => x.Kind == "exit" && IsClosedDoor((IRoomExit)x.Entity)),
		"lesson" => _targets.Values.Any(x => x.Kind == "lesson" && StillPerceivable(x)),
		"study" => _targets.Values.Any(x => x.Kind == "study" && StillPerceivable(x)),
		"callback" => _ai.EmbodiedCallback is not null && IsSafeCallback(_ai.EmbodiedCallback) && _targets.Values.Any(x => x.Kind == "item"),
		"curriculum" => _ai.GroundedKnowledge,
		_ => true
	};

	private bool CanControlHere() => _ai.IsActive && _npc.InstanceId > 0 && _npc.State.IsAble() &&
		!_npc.State.HasFlag(CharacterState.Stasis) && _npc.Location is not null && _ai.AllowedRoomIds.Contains(_npc.Location.Id);

	private bool StillPerceivable(Target target)
	{
		if (_npc.Location is null) return false;
		return target.Entity switch
		{
			ICharacter character => character.Location == _npc.Location && character.RoomLayer == _npc.RoomLayer && _npc.CanSee(character),
			Accept offer => IsCurrentStudyOffer(offer),
			LessonTarget lesson => CanOfferLessonNow(lesson.Pupil) && _ai.EmbodiedLessons.Contains(lesson.Subject.Id) &&
				_npc.Knowledges.Contains(lesson.Subject) && lesson.Subject.Learnable.HasFlag(LearnableType.LearnableFromTeacher) &&
				CanOfferSubject(lesson.Pupil, lesson.Subject),
			IGameItem item => _npc.CanSee(item) && NpcCanReachItem(item),
			IRoomExit exit => exit.Origin == _npc.Location && _ai.AllowedRoomIds.Contains(exit.Destination.Id) &&
				_npc.Location.ExitsFor(_npc).Contains(exit) && _npc.CanSee(exit.Origin, exit),
			IRoom room => room == _npc.Location,
			_ => true
		};
	}

	private bool AtHand(IGameItem item) =>
		item.Location == _npc.Location && item.RoomLayer == _npc.RoomLayer || _npc.Body.ExternalItems.Contains(item);

	private bool NpcCanReachItem(IGameItem item) => _npc.CanSee(item) && (AtHand(item) ||
		item.ContainedIn is { } container && AtHand(container) && container.GetItemType<IOpenable>()?.IsOpen != false);

	private string Inspect(Target entry) => entry.Entity switch
	{
		ICharacter when entry.Kind == "inventory" => "Visible inventory: " +
			string.Join(", ", _npc.Body.ExternalItems.Where(x => _npc.CanSee(x)).Take(16).Select(x => x.HowSeen(_npc, colour: false))),
		IGameItem item => item.HowSeen(_npc, colour: false, type: DescriptionType.Full),
		ICharacter character => character.HowSeen(_npc, true),
		IRoomExit exit => exit.DescribeFor(_npc),
		IRoom room => room.HowSeen(_npc, colour: false, type: DescriptionType.Full),
		_ => entry.Name
	};

	private NpcToolOutcome Emote(string text)
	{
		if (text.Length is < 1 or > 400 || text.Contains('\n') || text.Contains('\r')) return NpcToolOutcome.Refused("Enter a short, single-line emote.");
		if (!Regex.IsMatch(text, @"^[\p{L}\p{N} .,!?'\-]{1,200}$")) return NpcToolOutcome.Refused("Use plain words for a visible gesture.");
		var emote = new PlayerEmote("@ " + text.Trim().TrimEnd('.', '!', '?') + ".", _npc);
		if (!emote.Valid) return NpcToolOutcome.Refused(emote.ErrorMessage);
		_npc.OutputHandler.Handle(new EmoteOutput(emote));
		return NpcToolOutcome.Success("Emote delivered.");
	}

	private NpcToolOutcome Move(Target entry)
	{
		if (entry.Entity is not IRoomExit exit || exit.Origin != _npc.Location) return NpcToolOutcome.Refused("That exit is no longer here.");
		NpcToolOutcome Stopped(string message)
		{
			if (_ai.ResourceMemoryLimit > 0) NpcAgentRuntime.RememberStopped(_npc, _ai.Id, exit);
			return NpcToolOutcome.Refused(message);
		}
		var permission = _npc.CanMove(exit);
		if (!permission) return Stopped(string.IsNullOrWhiteSpace(permission.ErrorMessage)
			? "You cannot pass through that exit." : Bound(permission.ErrorMessage));
		if (!_npc.Move(exit)) return Stopped("Movement was attempted and blocked by the native movement rules.");
		if (_npc.Movement is not null) return NpcToolOutcome.Success(NpcEmbodiedIntentEffect.MovementStarted);
		return _npc.Location == exit.Destination
			? NpcToolOutcome.Success($"You crossed toward {exit.OutboundDirectionDescription}.")
			: Stopped($"You did not cross toward {exit.OutboundDirectionDescription}.");
	}

	private bool CanGet(IGameItem item)
	{
		if (_npc.Body.ExternalItems.Contains(item) || !NpcCanReachItem(item) || !_npc.Location!.CanGet(item, _npc)) return false;
		return item.ContainedIn is { } container
			? _npc.Body.CanGet(item, container, 0)
			: _npc.Body.CanGet(item, 0);
	}
	private NpcToolOutcome Get(Target entry)
	{
		if (entry.Entity is not IGameItem item || _npc.Body.ExternalItems.Contains(item) || !NpcCanReachItem(item) || !_npc.Location!.CanGet(item, _npc)) return NpcToolOutcome.Refused("The NPC cannot reach or get that item.");
		var container = item.ContainedIn;
		if (container is not null && !_npc.Body.CanGet(item, container, 0)) return NpcToolOutcome.Refused(_npc.Body.WhyCannotGet(item, container, 0));
		if (container is null && !_npc.Body.CanGet(item, 0)) return NpcToolOutcome.Refused(_npc.Body.WhyCannotGet(item, 0));
		if (container is not null) _npc.Body.Get(item, container);
		else _npc.Body.Get(item);
		return _npc.Body.AllItems.Contains(item) ? NpcToolOutcome.Success("The NPC picked up the item.") : NpcToolOutcome.Refused("The native get action was attempted, but the item was not picked up.");
	}

	private bool IsClosedOpenable(IGameItem item) => NpcCanReachItem(item) && item.GetItemType<IOpenable>() is { IsOpen: false };
	private bool IsClosedDoor(IRoomExit exit) => exit.Origin == _npc.Location && exit.Exit.Door is { IsOpen: false };
	private NpcToolOutcome Open(Target entry)
	{
		var item = entry.Entity switch
		{
			IGameItem gameItem => gameItem,
			IRoomExit exit when exit.Origin == _npc.Location => exit.Exit.Door?.Parent,
			_ => null
		};
		var openable = entry.Entity is IRoomExit roomExit ? roomExit.Exit.Door : item?.GetItemType<IOpenable>();
		if (item is null || openable is not { IsOpen: false } || !_npc.CanManipulateItem(item).Truth)
			return NpcToolOutcome.Refused("The NPC cannot open that.");
		if (!_npc.Body.CanOpen(openable)) return NpcToolOutcome.Refused(openable.WhyCannotOpen(_npc.Body).ToString());
		_npc.Body.Open(openable, null, null);
		return openable.IsOpen ? NpcToolOutcome.Success("The NPC opened it.") : NpcToolOutcome.Refused("The native open action was attempted, but it remains closed.");
	}

	private bool CanOfferLessonNow(ICharacter pupil) => pupil.Location is not null && pupil.Location == _npc.Location &&
		pupil.RoomLayer == _npc.RoomLayer && _npc.CanSee(pupil) &&
		(ReferenceEquals(pupil, _speaker) || _speaker is null && _ai.AttendPeerSpeech && NpcAgentRuntime.CanReceivePeerLesson(pupil, _npc)) &&
		_ai.AllowedRoomIds.Contains(pupil.Location.Id) && pupil.State.IsAble() && pupil.Combat is null && pupil.Movement is null &&
		_npc.Combat is null && _npc.Movement is null &&
		!pupil.EffectsOfType<Accept>().Any(x => x.Proposal is KnowledgeLessonProposal lesson && lesson.Teacher == _npc &&
			_ai.EmbodiedLessons.Contains(lesson.Knowledge.Id));

	private NpcToolOutcome OfferLesson(Target entry)
	{
		if (entry.Entity is not LessonTarget lesson) return NpcToolOutcome.Refused("That lesson is unavailable.");
		var (pupil, subject) = lesson;
		pupil.AddEffect(new Accept(pupil, new KnowledgeLessonProposal(_npc, pupil, subject)), TimeSpan.FromSeconds(90));
		SuccessfulLessonOffer = (pupil, _npc, subject);
		_npc.OutputHandler.Handle(new EmoteOutput(new Emote($"@ offer|offers to teach {subject.Name.Colour(Telnet.Cyan)} to $1.", _npc, _npc, pupil)));
		return NpcToolOutcome.Success($"Lesson offered to {pupil.HowSeen(_npc, colour: false)}; the recipient must accept it.");
	}

	// NPC pupils opt into formal lessons to acquire knowledge. Conversational
	// questions and the normal player proposal flow remain available for revision.
	private static bool CanOfferSubject(ICharacter pupil, IKnowledge subject) =>
		pupil is not INPC || !pupil.Knowledges.Contains(subject);

	private bool CanSeeLessonTeacher(ICharacter teacher) =>
		!ReferenceEquals(teacher, _npc) && teacher.Location == _npc.Location &&
		teacher.RoomLayer == _npc.RoomLayer && _npc.CanSee(teacher) &&
		teacher.State.IsAble() && teacher.Combat is null && teacher.Movement is null;

	private bool IsCurrentStudyOffer(Accept offer) =>
		CanStudy(offer) && _npc.EffectsOfType<Accept>().Any(x => ReferenceEquals(x, offer));

	private bool CanStudy(Accept offer) =>
		ReferenceEquals(offer.Owner, _npc) && offer.Proposal is KnowledgeLessonProposal lesson &&
		ReferenceEquals(lesson.Student, _npc) && CanSeeLessonTeacher(lesson.Teacher) &&
		_ai.AllowedRoomIds.Contains(_npc.Location?.Id ?? 0) &&
		lesson.Knowledge.Learnable.HasFlag(LearnableType.LearnableFromTeacher);

	private NpcToolOutcome RespondToLesson(Target entry, string decision)
	{
		if (entry.Entity is not Accept offer || !IsCurrentStudyOffer(offer) ||
		    offer.Proposal is not KnowledgeLessonProposal lesson ||
		    decision is not ("accept" or "decline"))
			return NpcToolOutcome.Refused("That lesson offer is no longer available.");

		if (decision == "accept" && _npc.Knowledges.Contains(lesson.Knowledge))
			return NpcToolOutcome.Refused("You already know that subject. You may decline the formal lesson.");
		if (decision == "accept") offer.Proposal.Accept();
		else offer.Proposal.Reject();
		_npc.RemoveEffect(offer);
		if (decision == "decline") return NpcToolOutcome.Success($"Declined the lesson in {lesson.Knowledge.Name}.");
		var learned = _npc.Knowledges.Contains(lesson.Knowledge) ? "You know this subject." : "You have yet to master this subject.";
		return NpcToolOutcome.Success($"Accepted the lesson in {lesson.Knowledge.Name}. {learned}");
	}

	private NpcToolOutcome RunCallback(Target entry)
	{
		if (_ai.EmbodiedCallback is not { } callback || !IsSafeCallback(callback) || entry.Entity is not IGameItem item)
			return NpcToolOutcome.Refused("The safe item assessment callback is unavailable.");
		if (!callback.ExecuteWithStatus(out var value, _npc, item) || value is not bool assessment)
			return NpcToolOutcome.Refused("The configured assessment could not complete.");
		return NpcToolOutcome.Success(assessment ? "The configured assessment returned true." : "The configured assessment returned false.");
	}

	private NpcToolOutcome SearchCurriculum(string query)
	{
		if (string.IsNullOrWhiteSpace(query) || query.Length > 160) return NpcToolOutcome.Refused("Enter a short curriculum search question.");
		_passages.Clear();
		var results = _references.Search(_ai, query, "");
		foreach (var passage in results) _passages.Add(passage);
		return NpcToolOutcome.Success(results.Count == 0 ? "No granted curriculum passages matched." :
			string.Join("\n", results.Select(x => $"{x.Handle} [{x.Title}]: {x.Text}")));
	}
}
