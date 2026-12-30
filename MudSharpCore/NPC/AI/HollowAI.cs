#nullable enable

using System.Runtime.CompilerServices;
using MudSharp.Combat;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Effects;
using MudSharp.Events;
using MudSharp.Form.Audio;
using MudSharp.GameItems;
using MudSharp.Models;
using MudSharp.NPC;
using MudSharp.PerceptionEngine;

namespace MudSharp.NPC.AI;

/// <summary>Slow, local, sound-responsive behaviour for a configurable undead NPC.</summary>
public sealed class HollowAI : ArtificialIntelligenceBase
{
	private static readonly ConditionalWeakTable<IFuturemud, object> LegacyWorlds = new();

	public override bool CountsAsAggressive => true;

	public string BellFamily { get; private set; } = "Church bell";
	public int MinimumVolume { get; private set; } = 3;
	public int NoiseRange { get; private set; } = 4;
	public int MemorySeconds { get; private set; } = 90;
	public int MoveDelaySeconds { get; private set; } = 8;
	public int AttackDelaySeconds { get; private set; } = 8;
	public int MoveChance { get; private set; } = 65;
	public int AttackChance { get; private set; } = 20;

	public HollowAI(ArtificialIntelligence ai, IFuturemud world) : base(ai, world)
	{
		var root = XElement.Parse(ai.Definition);
		BellFamily = (string?)root.Element("BellFamily") ?? BellFamily;
		MinimumVolume = ReadNumber(root, "MinimumVolume", MinimumVolume, 1, 7);
		NoiseRange = ReadNumber(root, "NoiseRange", NoiseRange, 1, 8);
		MemorySeconds = ReadNumber(root, "MemorySeconds", MemorySeconds, 10, 600);
		MoveDelaySeconds = ReadNumber(root, "MoveDelaySeconds", MoveDelaySeconds, 2, 60);
		AttackDelaySeconds = ReadNumber(root, "AttackDelaySeconds", AttackDelaySeconds, 3, 60);
		MoveChance = ReadNumber(root, "MoveChance", MoveChance, 0, 100);
		AttackChance = ReadNumber(root, "AttackChance", AttackChance, 0, 100);
		LegacyWorlds.GetValue(world, _ => new object());
	}

	private HollowAI(IFuturemud world, string name) : base(world, name, "Hollow")
	{
		LegacyWorlds.GetValue(world, _ => new object());
		DatabaseInitialise();
	}

	private HollowAI() { }

	private static int ReadNumber(XElement root, string name, int fallback, int minimum, int maximum) =>
		int.TryParse(root.Element(name)?.Value, out var value) && value >= minimum && value <= maximum
			? value
			: fallback;

	public static void RegisterLoader()
	{
		RegisterAIType("Hollow", (ai, world) => new HollowAI(ai, world));
		RegisterAIBuilderInformation("hollow", (world, name) => new HollowAI(world, name),
			"A slow sound-responsive NPC that only considers active player characters as attack targets.");
	}

	protected override string SaveToXml() => new XElement("Definition",
		new XElement("BellFamily", BellFamily),
		new XElement("MinimumVolume", MinimumVolume),
		new XElement("NoiseRange", NoiseRange),
		new XElement("MemorySeconds", MemorySeconds),
		new XElement("MoveDelaySeconds", MoveDelaySeconds),
		new XElement("AttackDelaySeconds", AttackDelaySeconds),
		new XElement("MoveChance", MoveChance),
		new XElement("AttackChance", AttackChance)).ToString();

	protected override string TypeHelpText => @"	#3bellfamily <family|none>#0 - prioritises signals from this instrument family
	#3volume <1-7>#0 - sets the minimum received AudioVolume
	#3range <1-8>#0 - sets the maximum investigation distance in rooms
	#3memory <10-600>#0 - sets how long a sound is remembered in seconds
	#3movedelay <2-60>#0 - sets the delay before each step in seconds
	#3attackdelay <3-60>#0 - sets the visible warning before engagement in seconds
	#3movechance <0-100>#0 - sets the chance of taking a step per opportunity
	#3attackchance <0-100>#0 - sets the chance of attacking a local player per opportunity";

	public override string Show(ICharacter actor) => base.Show(actor) +
		$"\nBell family: {(string.IsNullOrEmpty(BellFamily) ? "None" : BellFamily).ColourName()}" +
		$"\nMinimum volume: {MinimumVolume.ToString("N0", actor).ColourValue()}" +
		$"\nNoise range: {NoiseRange.ToString("N0", actor).ColourValue()}" +
		$"\nMemory seconds: {MemorySeconds.ToString("N0", actor).ColourValue()}" +
		$"\nMove delay: {MoveDelaySeconds.ToString("N0", actor).ColourValue()} seconds" +
		$"\nAttack delay: {AttackDelaySeconds.ToString("N0", actor).ColourValue()} seconds" +
		$"\nMove chance: {MoveChance.ToString("N0", actor).ColourValue()}%" +
		$"\nAttack chance: {AttackChance.ToString("N0", actor).ColourValue()}%";

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		var keyword = command.PopForSwitch();
		if (keyword == "bellfamily")
		{
			if (command.IsFinished)
			{
				actor.OutputHandler.Send("Which instrument family should be prioritised? Use none to disable.");
				return false;
			}

			var family = command.SafeRemainingArgument.Trim();
			BellFamily = family.EqualTo("none") ? string.Empty : family;
		}
		else
		{
			var bounds = keyword switch
			{
				"volume" => (1, 7),
				"range" => (1, 8),
				"memory" => (10, 600),
				"movedelay" => (2, 60),
				"attackdelay" => (3, 60),
				"movechance" or "attackchance" => (0, 100),
				_ => (-1, -1)
			};
			if (bounds.Item1 < 0) return base.BuildingCommand(actor, command.GetUndo());
			if (!int.TryParse(command.SafeRemainingArgument, out var number) ||
			    number < bounds.Item1 || number > bounds.Item2)
			{
				actor.OutputHandler.Send($"Enter a number from {bounds.Item1} to {bounds.Item2}.");
				return false;
			}

			switch (keyword)
			{
				case "volume": MinimumVolume = number; break;
				case "range": NoiseRange = number; break;
				case "memory": MemorySeconds = number; break;
				case "movedelay": MoveDelaySeconds = number; break;
				case "attackdelay": AttackDelaySeconds = number; break;
				case "movechance": MoveChance = number; break;
				case "attackchance": AttackChance = number; break;
			}
		}

		Changed = true;
		actor.OutputHandler.Send("You update the Hollow AI configuration.");
		return true;
	}

	public override bool HandlesEvent(params EventType[] types) => types.Any(x => x is
		EventType.CharacterNoiseReceived or EventType.CharacterSpeaksWitness or
		EventType.CharacterSpeaksDirectWitness or EventType.CharacterSpeaksNearbyWitness or
		EventType.CharacterAlertHeard or EventType.CharacterEnterRoomWitness or
		EventType.CharacterEnterRoomFinish or EventType.TenSecondTick);

	public override bool HandleEvent(EventType type, params dynamic[] arguments)
	{
		switch (type)
		{
			case EventType.CharacterNoiseReceived when arguments.Length >= 6:
				if ((object)arguments[0] is ICharacter listener && (object)arguments[1] is IRoom origin &&
				    (object)arguments[2] is IPerceiver source &&
				    TryEnum((object)arguments[3], out AudioVolume volume) && TryEnum((object)arguments[4], out Proximity proximity) &&
				    (object)arguments[5] is string noiseType)
					ReceiveNoise(listener, origin, source, volume, proximity, noiseType, false);
				break;
			case EventType.CharacterSpeaksWitness when arguments.Length >= 3:
				if ((object)arguments[0] is ICharacter speaker && (object)arguments[1] is ICharacter witness &&
				    TryEnum((object)arguments[2], out AudioVolume localVolume) && speaker.Location is { } localOrigin)
					ReceiveNoise(witness, localOrigin, speaker, localVolume, witness.GetProximity(speaker), "speech", false);
				break;
			case EventType.CharacterSpeaksDirectWitness when arguments.Length >= 4:
				if ((object)arguments[0] is ICharacter directSpeaker && (object)arguments[2] is ICharacter directWitness &&
				    TryEnum((object)arguments[3], out AudioVolume directVolume) && directSpeaker.Location is { } directOrigin)
					ReceiveNoise(directWitness, directOrigin, directSpeaker, directVolume,
						directWitness.GetProximity(directSpeaker), "speech", false);
				break;
			case EventType.CharacterSpeaksNearbyWitness when arguments.Length >= 4:
				if ((object)arguments[0] is ICharacter distantSpeaker && (object)arguments[2] is ICharacter distantWitness &&
				    TryEnum((object)arguments[3], out AudioVolume distantVolume) && distantSpeaker.Location is { } distantOrigin)
					ReceiveNoise(distantWitness, distantOrigin, distantSpeaker, distantVolume, Proximity.VeryDistant, "speech", false);
				break;
			case EventType.CharacterAlertHeard when arguments.Length >= 3:
				if ((object)arguments[0] is ICharacter alerter && (object)arguments[1] is ICharacter alertWitness &&
				    (object)arguments[2] is IRoom alertOrigin)
				{
					var local = ReferenceEquals(alertWitness.Location, alertOrigin) && alertWitness.RoomLayer == alerter.RoomLayer;
					var distance = arguments.Length > 4 && (object)arguments[4] is double d ? d : 0.0;
					var received = local ? AudioVolume.ExtremelyLoud : distance > 1 ? AudioVolume.Faint : AudioVolume.Decent;
					ReceiveNoise(alertWitness, alertOrigin, alerter, received,
						local ? Proximity.Distant : Proximity.VeryDistant, "alert", true);
				}
				break;
			case EventType.CharacterEnterRoomWitness when arguments.Length >= 4:
				if ((object)arguments[3] is ICharacter witnessActor) Consider(witnessActor);
				break;
			case EventType.CharacterEnterRoomFinish:
			case EventType.TenSecondTick:
				if (arguments.Length > 0 && (object)arguments[0] is ICharacter actor) Consider(actor);
				break;
		}

		return false;
	}

	private static bool TryEnum<T>(object value, out T result) where T : struct, Enum
	{
		if (value is T typed) { result = typed; return Enum.IsDefined(result); }
		if (value is int number)
		{
			result = (T)Enum.ToObject(typeof(T), number);
			return Enum.IsDefined(result);
		}

		result = default;
		return false;
	}

	internal static bool HasLegacyListeners(IFuturemud? world) => world is not null && LegacyWorlds.TryGetValue(world, out _);

	// Legacy echoes already enumerate their audible rooms. Deliver only to attached Hollows,
	// leaving existing hooks and other AI definitions unchanged.
	internal static void NotifyLegacyNoise(IRoom room, IRoom origin, IPerceiver source, AudioVolume volume,
		string noiseType)
	{
		foreach (var listener in room.Characters.ToArray())
		{
			NotifyLegacyListener(listener, origin, source, volume, noiseType);
		}
	}

	internal static void NotifyLegacyListener(ICharacter listener, IRoom origin, IPerceiver source, AudioVolume volume,
		string noiseType)
	{
		if (listener is not INPC npc || listener.Location?.RouteDefinition is not null ||
		    origin.RouteDefinition is not null || ReferenceEquals(listener, source)) return;
		foreach (var ai in npc.AIs.OfType<HollowAI>().ToArray())
		{
			var proximity = ReferenceEquals(listener.Location, origin) ? listener.GetProximity(source) : Proximity.VeryDistant;
			ai.ReceiveNoise(listener, origin, source, volume, proximity, noiseType, false);
		}
	}

	internal static bool ShouldReplaceNoise(bool? previousBell, bool newBell) => previousBell != true || newBell;

	internal bool IsBell(IPerceiver source, string noiseType) =>
		!string.IsNullOrWhiteSpace(BellFamily) && string.Equals(noiseType, "signal", StringComparison.OrdinalIgnoreCase) &&
		source is IGameItem item && item.GetItemType<ISignalInstrument>() is { } instrument &&
		string.Equals(instrument.InstrumentFamily, BellFamily, StringComparison.OrdinalIgnoreCase);

	internal static bool EligibleTarget(ICharacter actor, ICharacter target) =>
		!ReferenceEquals(actor, target) && target.IsPlayerCharacter && target.IsPrimaryInstance &&
		target.IsEmbodied && !target.IsGuest && !target.State.HasFlag(CharacterState.Stasis) &&
		!target.AffectedBy<MudSharp.Effects.Concrete.LinkdeadLogout>() &&
		target.State.IsAble() && !target.IsHelpless;

	private static bool CanListen(ICharacter actor) =>
		actor.State.IsAble() && actor.IsEmbodied && actor.Location is not null &&
		actor.Combat is null && !actor.ShouldFall() &&
		!actor.EffectsOfType<IPauseAIEffect>().Any() &&
		!actor.Effects.Any(x => x.IsBlockingEffect("general")) &&
		!actor.Body.EffectsOfType<IPacifismEffect>().Any(x => x.IsPeaceful || x.IsSuperPeaceful) &&
		!actor.Location.EffectsOfType<IPeacefulEffect>().Any(x => x.Applies(actor, actor));

	private static bool Active(ICharacter actor) => CanListen(actor) && actor.Movement is null;

	internal void ReceiveNoise(ICharacter actor, IRoom origin, IPerceiver source, AudioVolume volume,
		Proximity proximity, string noiseType, bool alreadyHeard)
	{
		if (source is null || !CanListen(actor) || (int)volume < MinimumVolume || ReferenceEquals(actor, source) ||
		    source is INPC npc && npc.AIs.Any(x => x is HollowAI) ||
		    !alreadyHeard && !AudioPerception.CanHear(actor, source, volume, proximity))
			return;

		// Room-only memories cannot represent positions along a route. Fail closed there.
		if (actor.Location.RouteDefinition is not null || origin.RouteDefinition is not null) return;
		var bell = IsBell(source, noiseType);
		if (!ReferenceEquals(actor.Location, origin) && FindStep(actor, origin) is null) return;

		var memory = actor.EffectsOfType<HollowNoiseMemory>().FirstOrDefault(x => ReferenceEquals(x.AI, this));
		if (!ShouldReplaceNoise(memory?.Bell, bell)) return;
		if (memory is not null) actor.RemoveEffect(memory);
		if (!ReferenceEquals(actor.Location, origin) || bell)
			actor.AddEffect(new HollowNoiseMemory(actor, this, origin, bell), TimeSpan.FromSeconds(MemorySeconds));

		if (bell)
		{
			foreach (var intent in actor.EffectsOfType<HollowIntent>()
				         .Where(x => ReferenceEquals(x.AI, this) && x.Attacking).ToArray())
			{
				actor.RemoveEffect(intent);
				actor.OutputHandler.Handle(new EmoteOutput(new Emote(
					"@ lower|lowers &0's hands, turning towards the bell.", actor, actor)));
			}
		}

		// A local sound can draw attention to its visible speaker without creating a chase.
		Consider(actor, source as ICharacter);
	}

	private IRoomExit? FindStep(ICharacter actor, IRoom destination) =>
		actor.PathBetween(destination, (uint)NoiseRange, exit =>
			!exit.IsFallExit && exit.Destination?.RouteDefinition is null &&
			exit.Exit.Door?.IsOpen != false &&
			!(exit.Destination?.EffectsOfType<IPeacefulEffect>().Any(x => x.Applies(actor, actor)) ?? true) &&
			actor.CanMoveForPathPlanning(exit).Result)
			.FirstOrDefault();

	private bool CanAttack(ICharacter actor, ICharacter target) =>
		Active(actor) && actor.Race.CombatSettings.CanAttack && EligibleTarget(actor, target) &&
		ReferenceEquals(actor.Location, target.Location) && actor.RoomLayer == target.RoomLayer &&
		actor.Location.CharactersInSpatialVicinity(actor, false).Contains(target) &&
		actor.CanSee(target) && actor.CanEngage(target) &&
		CombatStrategyFactory.GetStrategy(actor.CombatSettings.PreferredMeleeMode).WillAttack(actor, target);

	internal static bool CrowdAllowsAttack(int visibleOthers) => visibleOthers is > 0 and < 3;

	private static bool CrowdAllowsAttack(ICharacter actor) => CrowdAllowsAttack(
		actor.Location.CharactersInSpatialVicinity(actor, false)
			.Count(x => !ReferenceEquals(x, actor) && x.RoomLayer == actor.RoomLayer && x.State.IsAble() &&
			            actor.CanSee(x) && !(x is INPC npc && npc.AIs.Any(ai => ai is HollowAI))));

	private void Consider(ICharacter actor, ICharacter? preferred = null)
	{
		if (!Active(actor) || actor.EffectsOfType<HollowIntent>().Any(x => ReferenceEquals(x.AI, this))) return;
		var memory = actor.EffectsOfType<HollowNoiseMemory>().FirstOrDefault(x => ReferenceEquals(x.AI, this));
		if (memory?.Bell == true)
		{
			Follow(actor, memory);
			return;
		}

		var candidates = actor.Location.CharactersInSpatialVicinity(actor, false)
			.Where(x => CanAttack(actor, x)).ToArray();
		// Leave unengaged groups alone. A single nearby player can still be approached.
		if (candidates.Length > 0 && CrowdAllowsAttack(actor) && Constants.Random.Next(100) < AttackChance)
		{
			var target = preferred is not null && candidates.Contains(preferred)
				? preferred : candidates[Constants.Random.Next(candidates.Length)];
			actor.OutputHandler.Handle(new EmoteOutput(new Emote(
				"@ slowly turns towards $1, raising &0's hands.", actor, actor, target)));
			actor.AddEffect(new HollowIntent(actor, this, target), TimeSpan.FromSeconds(AttackDelaySeconds));
			return;
		}

		if (memory is not null) Follow(actor, memory);
	}

	private void Follow(ICharacter actor, HollowNoiseMemory memory)
	{
		if (ReferenceEquals(actor.Location, memory.Room))
		{
			if (!memory.Bell) actor.RemoveEffect(memory);
			return;
		}
		if (Constants.Random.Next(100) < MoveChance)
			actor.AddEffect(new HollowIntent(actor, this, null), TimeSpan.FromSeconds(MoveDelaySeconds));
	}

	internal void ResolveIntent(ICharacter actor, ICharacter? target)
	{
		if (!Active(actor) || actor is not INPC npc || !npc.AIs.Any(x => ReferenceEquals(x, this))) return;
		if (target is not null)
		{
			if (actor.EffectsOfType<HollowNoiseMemory>().Any(x => ReferenceEquals(x.AI, this) && x.Bell)) return;
			if (CanAttack(actor, target) && CrowdAllowsAttack(actor)) actor.Engage(target);
			return;
		}

		var memory = actor.EffectsOfType<HollowNoiseMemory>().FirstOrDefault(x => ReferenceEquals(x.AI, this));
		if (memory is null) return;
		if (ReferenceEquals(actor.Location, memory.Room))
		{
			if (!memory.Bell) actor.RemoveEffect(memory);
			return;
		}
		var step = FindStep(actor, memory.Room);
		if (step is not null && actor.CanMove(step).Result) actor.Move(step);
	}
}

internal sealed class HollowNoiseMemory(ICharacter owner, HollowAI ai, IRoom room, bool bell) : Effect(owner)
{
	internal HollowAI AI { get; } = ai;
	internal IRoom Room { get; } = room;
	internal bool Bell { get; } = bell;
	protected override string SpecificEffectType => "HollowNoiseMemory";
	public override string Describe(IPerceiver voyeur) => "An echo holds this creature's attention.";
}

internal sealed class HollowIntent(ICharacter owner, HollowAI ai, ICharacter? target) : Effect(owner), IRemoveOnStateChange
{
	internal HollowAI AI { get; } = ai;
	internal bool Attacking => target is not null;
	protected override string SpecificEffectType => "HollowIntent";
	public override string Describe(IPerceiver voyeur) => "This creature is slowly preparing to act.";
	public bool ShouldRemove(CharacterState state) => !state.IsAble();

	public override void ExpireEffect()
	{
		if (Owner is not ICharacter actor || !actor.Effects.Contains(this)) return;
		actor.RemoveEffect(this);
		AI.ResolveIntent(actor, target);
	}
}
