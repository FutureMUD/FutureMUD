#nullable enable

using System.Runtime.CompilerServices;
using MudSharp.Construction;
using MudSharp.Effects.Concrete;
using MudSharp.Events;

namespace MudSharp.NPC.AI;

internal sealed class PendingAmbientAction(ICharacter actor, IArtificialIntelligence definition,
	Action<IPerceivable> action, string description) : DelayedAction(actor, action, description)
{
	public IArtificialIntelligence Definition { get; } = definition;
}

/// <summary>Transient pacing follows the receiving actor and the actual room, across shared AI definitions.</summary>
internal sealed class AmbientEmotePolicy
{
	private sealed class Times
	{
		public DateTime Ambient;
		public DateTime Damage;
		public DateTime Direct;
		public DateTime Reply;
		public string? LastIdle;

		public DateTime Next(EventType type) => type switch
		{
			EventType.CharacterDamagedWitness => Damage,
			EventType.CharacterGiveItemReceiver => Direct,
			_ => Ambient
		};

		public void SetNext(EventType type, DateTime until)
		{
			switch (type)
			{
				case EventType.CharacterDamagedWitness: Damage = until; break;
				case EventType.CharacterGiveItemReceiver: Direct = until; break;
				default: Ambient = until; break;
			}
		}
	}

	private static readonly ConditionalWeakTable<ICharacter, Times> People = new();
	private static readonly ConditionalWeakTable<IRoom, Times> Rooms = new();

	public int PersonalSeconds { get; private set; }
	public int RoomSeconds { get; private set; }
	public bool RequiresAudience { get; private set; }

	public void Load(XElement root)
	{
		var settings = root.Element("Pacing");
		PersonalSeconds = (int?)settings?.Attribute("personal") ?? 0;
		RoomSeconds = (int?)settings?.Attribute("room") ?? 0;
		RequiresAudience = (bool?)settings?.Attribute("audience") ?? false;
	}

	public XElement Save() => new("Pacing", new XAttribute("personal", PersonalSeconds),
		new XAttribute("room", RoomSeconds), new XAttribute("audience", RequiresAudience));

	public const string Help = @"
	#3cooldown <personal seconds> <room seconds>#0 - pace participating AIs, zero disables each limit
	#3audience#0 - toggle requiring a nearby player who can see this NPC";

	public string Describe(ICharacter actor) =>
		$"Personal cooldown {TimeSpan.FromSeconds(PersonalSeconds).Describe(actor).ColourValue()}, room cooldown {TimeSpan.FromSeconds(RoomSeconds).Describe(actor).ColourValue()}, require audience {RequiresAudience.ToColouredString()}";

	public bool SetCooldown(ICharacter actor, StringStack command)
	{
		if (!int.TryParse(command.PopSpeech(), out var personal) || personal < 0 ||
		    !int.TryParse(command.PopSpeech(), out var room) || room < 0 || !command.IsFinished)
		{
			actor.OutputHandler.Send("Specify two non-negative whole numbers of seconds for the NPC and the room.");
			return false;
		}

		PersonalSeconds = personal;
		RoomSeconds = room;
		actor.OutputHandler.Send(Describe(actor));
		return true;
	}

	public void ToggleAudience(ICharacter actor)
	{
		RequiresAudience = !RequiresAudience;
		actor.OutputHandler.Send(Describe(actor));
	}

	public static bool Available(ICharacter actor) =>
		actor.Location is not null && actor.State.IsAble() && !actor.State.IsInStatis() &&
		actor.Movement is null && actor.Combat is null && !actor.IsHelpless &&
		!actor.EffectsOfType<IPauseAIEffect>().Any() && !actor.EffectsOfType<PerformanceClaimEffect>().Any() &&
		!actor.Effects.Any(x => x.IsBlockingEffect("general"));

	public bool Ready(ICharacter actor, EventType type)
	{
		if (!Available(actor)) return false;
		var now = RuntimeClock.UtcNow;
		if (PersonalSeconds > 0 && People.TryGetValue(actor, out var person) && person.Next(type) > now ||
		    type != EventType.CharacterGiveItemReceiver && RoomSeconds > 0 &&
		    Rooms.TryGetValue(actor.Location, out var room) && room.Next(type) > now)
		{
			return false;
		}

		return !RequiresAudience || actor.Location.CharactersInSpatialVicinity(actor)
			.Any(x => x.IsPlayerCharacter && x.RoomLayer == actor.RoomLayer && x.State.IsAble() && x.CanSee(actor));
	}

	public static bool CanReply(ICharacter actor) =>
		!People.TryGetValue(actor, out var times) || times.Reply <= RuntimeClock.UtcNow;

	public static void DelayReply(ICharacter actor, int seconds) =>
		People.GetOrCreateValue(actor).Reply = RuntimeClock.UtcNow.AddSeconds(seconds);

	public static string? LastIdle(ICharacter actor) =>
		People.TryGetValue(actor, out var times) ? times.LastIdle : null;

	public bool TryEmit(ICharacter actor, EventType type, string text, ICharacter? target = null)
	{
		if (!Ready(actor, type) || target is not null && !actor.CanSee(target)) return false;
		var emote = target is null ? new Emote(text, actor, actor) : new Emote(text, actor, actor, target);
		if (!emote.Valid) return false;

		var now = RuntimeClock.UtcNow;
		var person = People.GetOrCreateValue(actor);
		if (type == EventType.TenSecondTick) person.LastIdle = text;
		if (PersonalSeconds > 0) person.SetNext(type, now.AddSeconds(PersonalSeconds));
		if (type != EventType.CharacterGiveItemReceiver && RoomSeconds > 0)
		{
			Rooms.GetOrCreateValue(actor.Location).SetNext(type, now.AddSeconds(RoomSeconds));
		}
		actor.OutputHandler.Handle(new EmoteOutput(emote, flags: OutputFlags.PurelyVisual | OutputFlags.SuppressObscured));
		return true;
	}
}
