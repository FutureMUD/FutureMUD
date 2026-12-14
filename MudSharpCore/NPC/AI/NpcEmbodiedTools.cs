#nullable enable
using System.Text.RegularExpressions;
using MudSharp.Character;
using MudSharp.Body;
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
	// Only short, engine-generated facts may outlive a read. Never copy a
	// description, player text or reference passage into this field.
	internal string? InspectionFact { get; init; }
	internal IEffect? Recovery { get; init; }
	internal bool EndsTurn { get; init; }
	internal bool IsPending { get; private init; }
	internal static NpcToolOutcome Pending(string message) => new(true, message) { IsPending = true };
	internal NpcItemBarrier? Obstacle { get; init; }
	internal ICharacter? Recipient { get; private init; }
	internal static NpcToolOutcome Delivered(ICharacter recipient, string message) => new(true, message) { Recipient = recipient };
	internal static NpcToolOutcome Success(string message) => new(true, message);
	internal static NpcToolOutcome Refused(string message) => new(false, message);
}

/// <summary>One decision's native, perception-bounded action surface. Handles expire when this view is replaced.</summary>
internal sealed partial class NpcEmbodiedTools
{
	private sealed record Target(string Handle, string Kind, string Name, object Entity, string Context,
		IGameItem? ObservedContainer = null, IRoom? ObservedDestination = null);
	private sealed record LessonTarget(ICharacter Pupil, IKnowledge Subject);
	private readonly AIControlledAI _ai;
	private readonly NpcAgentReferences _references;
	private readonly bool _routine;
	private readonly bool _preview;
	private HashSet<string>? _spentTools;
	private readonly ICharacter _npc;
	private readonly IBody _observedBody;
	private readonly SpatialLocation? _observedSite;
	private readonly ICharacter? _speaker;
	private readonly Dictionary<string, Target> _targets = new(StringComparer.Ordinal);
	private readonly List<object> _viewTargets = [];
	private readonly Dictionary<string, int> _categoryCounts = new(StringComparer.Ordinal);
	private readonly List<NpcAgentPassage> _passages = [];
	private int _nextHandle;
	private readonly string _scope = Guid.NewGuid().ToString("N")[..10];
	public (ICharacter Student, ICharacter Teacher, IKnowledge Knowledge)? SuccessfulLessonOffer { get; private set; }

	private NpcEmbodiedTools(AIControlledAI ai, ICharacter npc, ICharacter? speaker, NpcAgentReferences references, bool routine,
		HashSet<string>? spentTools, bool preview)
	{
		_preview = preview;
		_ai = ai;
		_references = references;
		_routine = routine;
		_spentTools = spentTools;
		_npc = npc;
		_journey = NpcCompanionJourney.Enabled(ai) ? NpcAgentRuntime.JourneyFor(npc) : null;
		_journeyRevision = _journey?.Revision ?? 0;
		_observedBody = npc.Body;
		_travelPosition = npc.PositionState;
		_observedSite = npc.Location is null ? null : RouteSpatialService.Instance.GetEffectiveLocation(npc);
		_speaker = speaker;
		_fight = npc.Combat;
		_opponent = npc.CombatTarget;
		_observedStrategy = npc.CombatStrategyMode;
		View = ObserveScene();
	}

	public static NpcEmbodiedTools Observe(AIControlledAI ai, ICharacter npc, ICharacter? speaker, NpcAgentReferences references,
		bool routine = false, HashSet<string>? spentTools = null, bool preview = false) =>
		new(ai, npc, speaker, references, routine, spentTools, preview);

	/// <summary>Compact JSON containing only visible targets, short handles and currently usable actions.</summary>
	public object View { get; }
	// Snapshot for request construction only. Execution and the live Available query recheck current state.
	internal IReadOnlyList<string> Offered { get; private set; } = [];

	internal (string Check, long Script)? DeferredCheck { get; private set; }

	// A policy check is all-or-nothing. An unknown result withholds this option
	// in the local draft, while leaving unrelated capabilities available.
	private bool EligibleFor(string check, Func<bool> evaluate)
	{
		if (!_preview) return evaluate();
		if (FutureProgInspection.TryRead(evaluate, out var allowed, out var script)) return allowed;
		DeferredCheck ??= (check, script);
		return false;
	}

	internal long? RecognisedParticipant(NpcActionInput input)
	{
		var participant = _targets.GetValueOrDefault(input.Target)?.Entity switch
		{
			ICharacter target => target,
			LessonTarget lesson => lesson.Pupil,
			_ => _targets.GetValueOrDefault(input.Argument)?.Entity as ICharacter
		};
		return participant is not null && _npc.CanSee(participant)
			? NpcAgentSpeech.RecognisedSubjectId(_npc, participant) : null;
	}

	internal string? CharacterHandle(ICharacter character) =>
		_targets.Values.FirstOrDefault(x => x.Kind == "character" && ReferenceEquals(x.Entity, character))?.Handle;

	internal bool Grants(string tool) => _ai.EmbodiedTools.Contains(tool) &&
		(!_routine || IsRoutineTool(tool) && _ai.Thinking.RoutineTools.Contains(tool));

	private bool HasGroup(string group) => _ai.EmbodiedTools.Any(tool =>
		NpcCapabilityRegistry.Find(tool)?.Group == group && Grants(tool));

	private bool AvailableNow(NpcCapability capability) =>
		capability.Native is { } native && Grants(capability.Name) &&
		(!native.OncePerTurn || _spentTools?.Contains(capability.Name) != true) &&
		(_fight is null || native.Fight != NpcFightAccess.None) &&
		CanControlHere() && ReferenceEquals(_fight, _npc.Combat) && native.Available(this);

	public IReadOnlyList<string> Available => _ai.EmbodiedTools.Select(NpcCapabilityRegistry.Find)
		.OfType<NpcCapability>().Where(AvailableNow).Select(x => x.Name).ToArray();

	public IReadOnlyCollection<string> OfferedSources => _passages.Select(x => x.Handle).ToArray();
	internal static bool IsRoutineTool(string name) =>
		NpcCapabilityRegistry.Find(name) is { Configurable: true } tool && tool.Supports("routine");

	internal static string Appearance(ICharacter observer, ICharacter subject) =>
		subject.HowSeen(observer, type: DescriptionType.Long, colour: false, flags: PerceiveIgnoreFlags.IgnoreInterfaceTags).RawText();

	public NpcToolOutcome Execute(string tool, string target, string argument, string reason = "") =>
		Execute(tool, new NpcActionInput(target, argument, reason));

	internal NpcToolOutcome Execute(string tool, NpcActionInput input)
	{
		if (_preview) return NpcToolOutcome.Refused("A preview cannot take action.");
		SuccessfulLessonOffer = null;
		if (NpcCapabilityRegistry.Find(tool) is not { Native: { } action } capability || !AvailableNow(capability))
			return NpcToolOutcome.Refused("That action is not currently available.");
		if (action.Targets is not null && !action.Targets(this).Contains(input.Target, StringComparer.Ordinal))
			return NpcToolOutcome.Refused("That target is no longer available.");
		if (action.Arguments is not null && !action.Arguments(this).Contains(input.Argument, StringComparer.Ordinal))
			return NpcToolOutcome.Refused("That option is no longer available.");
		if (action.OncePerTurn) (_spentTools ??= []).Add(tool);
		return action.Execute(this, input);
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
		if (PatrolGranted)
			characters = characters.OrderByDescending(x => x is INPC && _ai.PatrolRoster.Contains(x.Id));
		if (_journey is not null)
			characters = characters.OrderByDescending(x => ReferenceEquals(x, _journey.Partner));
		if (_routine && _speaker is not null)
		{
			if (_speaker.Location == room && _speaker.RoomLayer == _npc.RoomLayer && _npc.CanSee(_speaker))
				Add("character", _speaker.HowSeen(_npc), _speaker, "speaker");
			characters = characters.Where(x => x != _speaker);
		}
		foreach (var character in characters.Take(_routine ? 4 : 12)) Add("character", character.HowSeen(_npc), character);
		var visibleItems = room.GameItems
			.Where(x => x.RoomLayer == _npc.RoomLayer && x.Permits(ItemInteractionRestriction.RoomListing) && _npc.CanSee(x))
			.Take(16).ToArray();
		foreach (var item in _npc.Body.ItemsInHands.Concat(_npc.Body.ExternalItems).Concat(_npc.Body.WornItems).Where(x => _npc.CanSee(x)).Distinct().Take(_routine ? 4 : 16)) Add("item", item.HowSeen(_npc), item, _npc.Body.ItemsInHands.Contains(item) ? "held" : _npc.Body.WornItems.Contains(item) ? "worn" : "carried");
		foreach (var item in visibleItems) Add("item", item.HowSeen(_npc), item, "room");
		var accessibleItems = visibleItems.Concat(_npc.Body.ItemsInHands).Concat(_npc.Body.ExternalItems).Concat(_npc.Body.WornItems).Where(x => _npc.CanSee(x)).Distinct().Take(48).ToArray();
		foreach (var container in accessibleItems)
		{
			if (container.GetItemType<IContainer>() is not { } storage || !CanSeeInside(container, storage)) continue;
			var parent = _targets.Values.FirstOrDefault(x => ReferenceEquals(x.Entity, container));
			if (parent is null) continue;
			foreach (var item in VisibleContents(container, storage).Take(12))
				Add("item", item.HowSeen(_npc), item, $"inside {Bound(parent.Name)} ({parent.Handle})");
		}
		var intent = _ai.ResourceMemoryLimit > 0 && Grants("move") ? NpcEmbodiedIntentEffect.For(_npc, _ai.Id) : null;
		var visibleExits = VisibleExits(_ai, _npc, room);
		if (_journey is { Leading: false })
			visibleExits = visibleExits.OrderByDescending(_journey.Permits);
		var exits = visibleExits.Take(_routine && intent is null ? 4 : 12).ToArray();
		if (!_preview && intent is not null && intent.Resources.Survey(room.Id, room.HowSeen(_npc, colour: false), exits.Select(x => PerceivedWay(_npc, x))))
			intent.RefreshSavedEffect();
		foreach (var exit in exits)
		{
			var context = intent?.Resources.PassageContext(room.Id, PerceivedWay(_npc, exit), DateTime.UtcNow) ?? "";
			if (exit.Exit.Door is { } door && _npc.CanSee(door.Parent))
			{
				var state = door.IsOpen ? "open" : ClosedState(door.Parent, door);
				context = $"The door is {state}. {context}".TrimEnd();
			}
			if (PatrolGranted && PatrolIntent?.Patrol is { Discretionary: true, Running: true, Step: > 0 } journey &&
			    journey.Assignment == _ai.PatrolAssignment && journey.Waypoints[journey.Step] == room.Id &&
			    journey.Waypoints[journey.Step - 1] == exit.Destination.Id)
				context = $"This leads back the way you just came on patrol. {context}".TrimEnd();
			if (_journey is { Leading: false } && _journey.Permits(exit))
				context = $"You saw your guide go this way. {context}".TrimEnd();
			if (_journey?.IsWayBack(exit) == true)
				context = $"Back the way you just came. {context}".TrimEnd();
			Add("exit", exit.DescribeFor(_npc), exit, context);
		}
	}

	internal string? LessonAdvice { get; private set; }

	private void ObserveLessons()
	{
		if (_preview && Grants("lesson") && _ai.EmbodiedLessons.Count == 0)
			LessonAdvice = "Add a teachable subject with ai set lessons add <knowledge>.";
		if (Grants("lesson") && _ai.EmbodiedLessons.Count > 0)
		{
			IEnumerable<ICharacter> pupils = _speaker is not null ? [_speaker] :
				_targets.Values.Where(x => x.Kind == "character").Select(x => (ICharacter)x.Entity);
			var subjects = _npc.Knowledges.Where(k => _ai.EmbodiedLessons.Contains(k.Id) &&
				k.Learnable.HasFlag(LearnableType.LearnableFromTeacher)).Take(12).ToList();
			if (_preview && subjects.Count == 0)
				LessonAdvice = "The teacher knows none of the granted subjects in a teachable form. Reference documents alone cannot grant knowledge.";
			foreach (var pupil in pupils.Where(CanOfferLessonNow).Take(6).ToArray())
			{
				foreach (var subject in subjects.Where(k => CanOfferSubject(pupil, k)))
					Add("lesson", subject.Name, new LessonTarget(pupil, subject), $"offer to {pupil.HowSeen(_npc, colour: false)}");
			}
		}
		if (_preview && Grants("lesson") && !_targets.Values.Any(x => x.Kind == "lesson"))
			LessonAdvice ??= "No lesson can be offered here. Try direct speech from a visible, idle pupil with no pending offer.";
		if (Grants("study"))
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
		_targets[handle] = new Target(handle, kind, name, entity, context, (entity as IGameItem)?.ContainedIn,
			(entity as IRoomExit)?.Destination);
		if (kind == "item" && context == "held") context = "held by you";
		if ((_ai.UsesPlanning || NoticesLocks || Grants("close")) && entity is IGameItem visible &&
		    visible.GetItemType<IOpenable>() is { } openable)
			context += openable.IsOpen ? ", open" : $", {ClosedState(visible, null)}";
		if ((Grants("light") || Grants("extinguish")) && entity is IGameItem lamp &&
		    lamp.GetItemType<ILightable>() is { } light && light is IProduceLight)
			context += light.Lit ? ", lit" : ", unlit";
		var label = new { handle, type = kind, name = Bound(name), context = Bound(context) };
		if (kind == "character" && entity is ICharacter character)
		{
			_viewTargets.Add(new { label.handle, label.type, label.name, label.context,
				appearance = Bound(Appearance(_npc, character)), can_hunt = Grants("hunt") && IsHuntTarget(_targets[handle]) });
			return;
		}
		if (entity is IGameItem item && (Grants("eat") || Grants("drink")) && CanConsumeHere(item))
		{
			var uses = new[] { "eat", "drink" }.Where(tool => Grants(tool) && CanConsumePortion(tool, item)).ToArray();
			if (uses.Length > 0)
			{
				_viewTargets.Add(new { label.handle, label.type, label.name, label.context, uses });
				return;
			}
		}
		_viewTargets.Add(label);
	}

	private bool MovementBlockedByActivity() => _npc.CombinedEffectsOfType<IEffect>().Any(x => x.IsBlockingEffect("movement"));

	internal IEnumerable<string>? ArgumentChoices(string name) =>
		Grants(name) ? NpcCapabilityRegistry.Find(name)?.Native?.Arguments?.Invoke(this) : null;

	internal IEnumerable<string>? TargetChoices(string name) =>
		Grants(name) ? NpcCapabilityRegistry.Find(name)?.Native?.Targets?.Invoke(this) : null;

	private bool CanControlHere() => (_preview || _ai.IsActive) && _npc.InstanceId > 0 && _npc.State.IsAble() &&
		!_npc.State.HasFlag(CharacterState.Stasis) && _npc.Location is not null && _ai.AllowedRoomIds.Contains(_npc.Location.Id) &&
		ReferenceEquals(_npc.Body, _observedBody) && _observedSite == RouteSpatialService.Instance.GetEffectiveLocation(_npc);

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
			IGameItem item => !item.Deleted && !item.Destroyed && NpcCanReachItem(item),
			IRoomExit exit => exit.Origin == _npc.Location && ReferenceEquals(target.ObservedDestination, exit.Destination) &&
				_ai.AllowedRoomIds.Contains(exit.Destination.Id) &&
				_npc.Location.ExitsFor(_npc).Contains(exit) && _npc.CanSee(exit.Origin, exit),
			IRoom room => room == _npc.Location,
			_ => true
		};
	}

	private bool AtHand(IGameItem item) =>
		item.Location == _npc.Location && item.RoomLayer == _npc.RoomLayer && item.Permits(ItemInteractionRestriction.RoomListing) ||
		_npc.Body.ExternalItems.Contains(item);

	private bool NpcCanReachItem(IGameItem item) => _npc.CanSee(item) && (AtHand(item) ||
		item.ContainedIn is { } container && AtHand(container) && container.GetItemType<IOpenable>()?.IsOpen != false);

	private bool CanSeeInside(IGameItem item, IContainer storage) =>
		_npc.CanSee(item) && (storage.Transparent || item.GetItemType<IOpenable>()?.IsOpen != false);

	private IEnumerable<IGameItem> VisibleContents(IGameItem parent, IContainer storage) =>
		storage.Contents.Where(x => ReferenceEquals(x.ContainedIn, parent) && _npc.CanSee(x));

	private string InspectItem(IGameItem item)
	{
		// Re-read the relation now. A description may predate a transfer, and absence
		// from a bounded perception sample does not establish that a container is empty.
		var description = item.HowSeen(_npc, colour: false, type: DescriptionType.Full);
		if (item.GetItemType<IContainer>() is { } storage)
		{
			if (!CanSeeInside(item, storage)) return $"Contents not visible. {description}";
			var sample = VisibleContents(item, storage).Take(5).Select(x => Bound(x.HowSeen(_npc, colour: false))).ToArray();
			var contents = sample.Length == 0 ? "none visible" : string.Join(", ", sample);
			return $"Visible contents of {Bound(item.HowSeen(_npc, colour: false))} (sample): {contents}. {description}";
		}

		if (item.ContainedIn is { } parent && parent.GetItemType<IContainer>() is { } container &&
		    CanSeeInside(parent, container))
			return $"Inside {Bound(parent.HowSeen(_npc, colour: false))}. {description}";
		return description;
	}

	private string Inspect(Target entry) => entry.Entity switch
	{
		ICharacter when entry.Kind == "inventory" => "Visible inventory: " +
			string.Join(", ", _npc.Body.ExternalItems.Where(x => _npc.CanSee(x)).Take(16).Select(x => x.HowSeen(_npc, colour: false)).DefaultIfEmpty("nothing visible")),
		IGameItem item => InspectItem(item),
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

	private NpcToolOutcome Move(Target entry, bool following)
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
		if (!CanControlHere() || !StillPerceivable(entry) ||
		    !TravelExits(following).Contains(entry.Handle))
			return NpcToolOutcome.Refused("You can no longer take that exit independently.");
		if (!(_journey?.Step(exit, _routine) ?? StartCrossing(_npc, _ai, _routine, exit))) return Stopped("Movement was attempted and blocked by the native movement rules.");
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
		if (!ReferenceEquals(entry.ObservedContainer, container))
			return NpcToolOutcome.Refused("The item changed location. Check where it is now before picking it up.");
		if (container is not null && !_npc.Body.CanGet(item, container, 0)) return NpcToolOutcome.Refused(_npc.Body.WhyCannotGet(item, container, 0));
		if (container is null && !_npc.Body.CanGet(item, 0)) return NpcToolOutcome.Refused(_npc.Body.WhyCannotGet(item, 0));
		return PickUp(_npc, item, container);
	}

	// Native pickup can consume the source and return the existing stack it merged into.
	internal static NpcToolOutcome PickUp(ICharacter npc, IGameItem item, IGameItem? container)
	{
		var body = npc.Body;
		var result = container is null
			? body.Get(item, 0, null, false, ItemCanGetIgnore.None, null!)
			: body.Get(item, container, 0, null, false, ItemCanGetIgnore.None, null!);
		if (result is null || result.Deleted || result.Destroyed || !ReferenceEquals(npc.Body, body) ||
		    !ReferenceEquals(result.InInventoryOf, body) || !body.AllItems.Any(x => ReferenceEquals(x, result)))
			return NpcToolOutcome.Refused("Pickup did not leave the item in your possession.");
		return NpcToolOutcome.Success($"You picked it up. You now hold {Bound(result.HowSeen(npc, colour: false))}.");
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
		var proposal = new ObservedLesson(_npc, pupil, subject, _ai, _routine);
		pupil.AddEffect(new Accept(pupil, proposal), TimeSpan.FromSeconds(90));
		SuccessfulLessonOffer = (pupil, _npc, subject);
		_npc.OutputHandler.Handle(new EmoteOutput(new Emote($"@ offer|offers to teach {subject.Name.Colour(Telnet.Cyan)} to $1.", _npc, _npc, pupil)));
		if (pupil.IsPlayerCharacter)
			pupil.Send($"Use {"accept teach".ColourCommand()} or {"decline teach".ColourCommand()} to answer the offer.");
		return NpcToolOutcome.Delivered(pupil, $"Lesson offered to {pupil.HowSeen(_npc, colour: false)}; the recipient must accept it.");
	}

	// Observe only the response the teacher receives, never the student's private
	// knowledge, skill checks or learning progress. Ordinary proposal rules still apply.
	internal sealed class ObservedLesson(ICharacter teacher, ICharacter student, IKnowledge knowledge,
		AIControlledAI mind, bool routine) : KnowledgeLessonProposal(teacher, student, knowledge)
	{
		private readonly NpcActionPermit _permit = new(teacher, mind, routine, student);
		private readonly string? _objective = mind.UsesPlanning ? NpcEmbodiedIntentEffect.For(teacher, mind.Id)?.Work?.Id : null;
		private bool _answered;
		public override IEnumerable<string> Keywords => ["teach", "lesson"];
		internal bool Current => _permit.Allows("lesson") && mind.EmbodiedLessons.Contains(Knowledge.Id) &&
			Teacher.CanSee(Student);

		protected override bool CanMeetForLesson()
		{
			if (Current) return base.CanMeetForLesson();
			Student.Send("That lesson is no longer available.");
			return false;
		}

		private void Observe(string response, bool refused = false)
		{
			if (mind.UsesPlanning && Current)
				NpcAgentRuntime.ObserveLessonResponse(Teacher, Student, Knowledge, mind.Id, response, _objective, refused);
		}

		public override void Accept(string message = "")
		{
			if (_answered) return;
			_answered = true;
			base.Accept(message);
			Observe(LessonHeld
				? "accepted. Lesson held. Mastery unknown"
				: $"accepted but blocked. {RefusalReason}", !LessonHeld);
		}

		public override void Reject(string message = "")
		{
			if (_answered) return;
			_answered = true;
			base.Reject(message);
			Observe("declined");
		}

		public override void Expire()
		{
			if (_answered) return;
			_answered = true;
			base.Expire();
			Observe("expired");
		}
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
		(lesson is not ObservedLesson observed || observed.Current) &&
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
		if (!lesson.LessonHeld)
			return NpcToolOutcome.Refused($"Accepted the offer but no lesson took place. {lesson.RefusalReason}".TrimEnd());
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
