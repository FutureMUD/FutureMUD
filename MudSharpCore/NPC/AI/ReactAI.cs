#nullable enable

using MudSharp.Events;
using MudSharp.GameItems;
using MudSharp.Models;

namespace MudSharp.NPC.AI;

public partial class ReactAI : ArtificialIntelligenceBase
{
	private sealed class Reaction(EventType type, params ProgVariableTypes[] parameters)
	{
		public EventType EventType { get; } = type;
		public ProgVariableTypes[] Parameters { get; } = parameters;
		public long ConditionId { get; set; }
		public long ActionId { get; set; }
		public string Emote { get; set; } = string.Empty;
	}

	private readonly AmbientEmotePolicy _pacing = new();
	private readonly Dictionary<string, Reaction> _reactions = new(StringComparer.OrdinalIgnoreCase)
	{
		["greet"] = new(EventType.CharacterEnterRoomFinishWitness, ProgVariableTypes.Character, ProgVariableTypes.Character),
		["farewell"] = new(EventType.CharacterLeaveRoomWitness, ProgVariableTypes.Character, ProgVariableTypes.Character),
		["weather"] = new(EventType.WeatherChanged, ProgVariableTypes.Character, ProgVariableTypes.WeatherEvent, ProgVariableTypes.WeatherEvent),
		["gift"] = new(EventType.CharacterGiveItemWitness, ProgVariableTypes.Character, ProgVariableTypes.Character, ProgVariableTypes.Character, ProgVariableTypes.Item),
		["receive"] = new(EventType.CharacterGiveItemReceiver, ProgVariableTypes.Character, ProgVariableTypes.Character, ProgVariableTypes.Item),
		["damage"] = new(EventType.CharacterDamagedWitness, ProgVariableTypes.Character, ProgVariableTypes.Character, ProgVariableTypes.Item, ProgVariableTypes.Character),
		["hide"] = new(EventType.CharacterHidesWitness, ProgVariableTypes.Character, ProgVariableTypes.Character)
	};

	public ReactAI(ArtificialIntelligence ai, IFuturemud gameworld) : base(ai, gameworld)
	{
		var root = XElement.Parse(ai.Definition);
		_pacing.Load(root);
		_replyId = (long?)root.Element("Reply") ?? 0;
		_replySeconds = (int?)root.Element("ReplySeconds") ?? DefaultReplySeconds;
		foreach (var element in root.Elements("Reaction"))
		{
			if (!_reactions.TryGetValue(element.Attribute("key")?.Value ?? string.Empty, out var reaction)) continue;
			reaction.ConditionId = (long?)element.Element("Prog") ?? 0;
			reaction.ActionId = (long?)element.Element("Action") ?? 0;
			reaction.Emote = element.Element("Emote")?.Value ?? string.Empty;
		}
	}

	private ReactAI() { }

	public ReactAI(IFuturemud gameworld, string name) : base(gameworld, name, "React")
	{
		DatabaseInitialise();
	}

	public static void RegisterLoader()
	{
		RegisterAIType("React", (ai, gameworld) => new ReactAI(ai, gameworld));
		RegisterAIBuilderInformation("react", (gameworld, name) => new ReactAI(gameworld, name), new ReactAI().HelpText);
	}

	protected override string SaveToXml() =>
		new XElement("Definition", _pacing.Save(), new XElement("Reply", _replyId),
			new XElement("ReplySeconds", _replySeconds),
			from pair in _reactions
			select new XElement("Reaction", new XAttribute("key", pair.Key),
				new XElement("Prog", pair.Value.ConditionId),
				new XElement("Action", pair.Value.ActionId),
				new XElement("Emote", new XCData(pair.Value.Emote)))).ToString();

	protected override string TypeHelpText => @"    #3emote <reaction> <emote|clear>#0 - sets a reaction, @ and $0 refer to this NPC
	#3prog <reaction> <prog|clear>#0 - tests a Boolean condition before emoting
	#3action <reaction> <prog|clear>#0 - runs a Void prog after the emote, with the same parameters
	#3reply <prog|clear>#0 - a Text prog taking NPC, player, spoken language and understood message
	#3replydelay <seconds>#0 - minimum time between this NPC's spoken replies
Greet, farewell and hide take the NPC and other character ($1). Gift takes NPC, giver ($1), recipient and item. Receive takes NPC, giver ($1) and item when given directly. Damage takes NPC, victim ($1), weapon and aggressor. Weather takes NPC, old weather and new weather.
Damage has its own cooldowns so an idle gesture cannot mask a disturbance." + AmbientEmotePolicy.Help;

	public override string Show(ICharacter actor)
	{
		string Prog(long id) => id == 0 ? "None" : Gameworld.FutureProgs.Get(id)?.MXPClickableFunctionName()
			?? $"Missing prog #{id.ToString("N0", actor)}".ColourError();
		var sb = new StringBuilder();
		sb.AppendLine($"React #{Id.ToString("N0", actor)} - {Name}".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine(_pacing.Describe(actor));
		sb.AppendLine($"Direct reply {Prog(_replyId)}, cooldown {TimeSpan.FromSeconds(_replySeconds).Describe(actor).ColourValue()}");
		foreach (var (key, reaction) in _reactions)
		{
			sb.AppendLine($"{key.ColourName()} - condition {Prog(reaction.ConditionId)}, action {Prog(reaction.ActionId)}");
			sb.AppendLine($"  {(reaction.Emote.Length == 0 ? "Disabled" : reaction.Emote.ColourCommand())}");
		}
		return sb.ToString();
	}

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		var option = command.PopForSwitch();
		switch (option)
		{
			case "cooldown":
				if (!_pacing.SetCooldown(actor, command)) return false;
				break;
			case "audience":
				_pacing.ToggleAudience(actor);
				break;
			case "replydelay":
				if (!int.TryParse(command.SafeRemainingArgument, out var seconds) || seconds <= 0)
				{
					actor.OutputHandler.Send("Specify a positive whole number of seconds.");
					return false;
				}
				_replySeconds = seconds;
				actor.OutputHandler.Send($"The minimum wait between replies is now {TimeSpan.FromSeconds(seconds).Describe(actor).ColourValue()}.");
				break;
			case "reply":
				if (!SelectProg(actor, command, ProgVariableTypes.Text, ReplyParameters, out var reply)) return false;
				_replyId = reply;
				break;
			case "emote":
			case "prog":
			case "action":
				var key = command.PopSpeech();
				if (!_reactions.TryGetValue(key, out var reaction) || command.IsFinished)
				{
					actor.OutputHandler.Send($"Specify a reaction ({_reactions.Keys.ListToString()}) and a value or {"clear".ColourCommand()}.");
					return false;
				}
				if (option == "emote")
				{
					if (!SetEmote(actor, command, reaction)) return false;
					break;
				}
				var kind = option == "prog" ? ProgVariableTypes.Boolean : ProgVariableTypes.Void;
				if (!SelectProg(actor, command, kind, reaction.Parameters, out var id)) return false;
				if (option == "prog") reaction.ConditionId = id;
				else reaction.ActionId = id;
				break;
			default:
				return base.BuildingCommand(actor, command.GetUndo());
		}

		Changed = true;
		return true;
	}

	private bool SelectProg(ICharacter actor, StringStack command, ProgVariableTypes type,
		IEnumerable<ProgVariableTypes> parameters, out long id)
	{
		id = 0;
		if (command.SafeRemainingArgument.EqualTo("clear"))
		{
			actor.OutputHandler.Send("Cleared that prog.");
			return true;
		}

		var prog = new ProgLookupFromBuilderInput(Gameworld, actor, command.SafeRemainingArgument, type, parameters).LookupProg();
		if (prog is null) return false;
		id = prog.Id;
		actor.OutputHandler.Send($"Now using {prog.MXPClickableFunctionName()}.");
		return true;
	}

	private static bool SetEmote(ICharacter actor, StringStack command, Reaction reaction)
	{
		var text = command.SafeRemainingArgument;
		if (text.EqualToAny("clear", "delete", "remove", "none"))
		{
			reaction.Emote = string.Empty;
			actor.OutputHandler.Send("Disabled that reaction.");
			return true;
		}

		var test = reaction.EventType == EventType.WeatherChanged
			? new Emote(text, new DummyPerceiver(), new DummyPerceivable())
			: new Emote(text, new DummyPerceiver(), new DummyPerceivable(), new DummyPerceivable());
		if (!test.Valid)
		{
			actor.OutputHandler.Send(test.ErrorMessage);
			return false;
		}

		reaction.Emote = text;
		actor.OutputHandler.Send($"Set the reaction to {text.ColourCommand()}.");
		return true;
	}

	internal static string? ReactionKey(EventType type) => type switch
	{
		EventType.CharacterEnterRoomFinishWitness => "greet",
		EventType.CharacterLeaveRoomWitness => "farewell",
		EventType.WeatherChanged => "weather",
		EventType.CharacterGiveItemWitness => "gift",
		EventType.CharacterGiveItemReceiver => "receive",
		EventType.CharacterDamagedWitness => "damage",
		EventType.CharacterHidesWitness => "hide",
		_ => null
	};

	private Reaction? ForEvent(EventType type) => ReactionKey(type) is { } key ? _reactions[key] : null;

	public override bool HandlesEvent(params EventType[] types) =>
		types.Any(type => !string.IsNullOrWhiteSpace(ForEvent(type)?.Emote));

	public override bool HandleEvent(EventType type, params dynamic[] arguments)
	{
		var reaction = ForEvent(type);
		if (reaction is null || string.IsNullOrWhiteSpace(reaction.Emote)) return false;

		// The receiver is supplied by the event. Its character ID is unrelated to this shared definition.
		object[] args = arguments;
		var index = type switch
		{
			EventType.WeatherChanged => 0,
			EventType.CharacterHidesWitness or EventType.CharacterGiveItemReceiver => 1,
			_ => 3
		};
		if (args.Length <= index || args[index] is not IArtificialIntelligenceControlledCharacter witness ||
		    !witness.AIs.Contains(this)) return false;
		if (!_pacing.Ready(witness, type)) return false;
		var room = witness.Location;
		var layer = witness.RoomLayer;
		var other = type == EventType.WeatherChanged ? null : args[0] as ICharacter;
		if (type != EventType.WeatherChanged && (other is null || witness.IsSelf(other) || !witness.CanSee(other))) return false;

		object?[] values;
		switch (type)
		{
			case EventType.WeatherChanged:
				if (args.Length < 3) return false;
				values = [witness, args[1], args[2]];
				break;
			case EventType.CharacterGiveItemWitness:
				if (args[1] is not ICharacter receiver || args[2] is not IGameItem item ||
				    witness.IsSelf(receiver) || !witness.CanSee(receiver) || !witness.CanSee(item)) return false;
				values = [witness, other, receiver, item];
				break;
			case EventType.CharacterGiveItemReceiver:
				if (args.Length < 3 || args[2] is not IGameItem gift || !witness.CanSee(gift)) return false;
				values = [witness, other, gift];
				break;
			case EventType.CharacterDamagedWitness:
				values = [witness, other, args[1] as IGameItem, args[2] as ICharacter];
				break;
			default:
				values = [witness, other];
				break;
		}

		if (reaction.ConditionId != 0)
		{
			var prog = Gameworld.FutureProgs.Get(reaction.ConditionId);
			if (prog is null || !prog.ReturnType.CompatibleWith(ProgVariableTypes.Boolean)) return false;
			if (prog.AcceptsAnyParameters || prog.MatchesParameters(reaction.Parameters))
			{
				if (!prog.ExecuteBool(false, values)) return false;
			}
			else
			{
				// Old builders accepted the event order for gift and damage. Honour those saved predicates.
				if (type is not (EventType.CharacterGiveItemWitness or EventType.CharacterDamagedWitness) ||
				    !prog.MatchesParameters(reaction.Parameters.Skip(1).Append(ProgVariableTypes.Character)) ||
				    !prog.ExecuteBool(false, values[1], values[2], values[3], witness)) return false;
			}
		}

		if (witness.Location != room || witness.RoomLayer != layer || !witness.AIs.Contains(this) ||
		    !_pacing.TryEmit(witness, type, reaction.Emote, other)) return false;
		if (reaction.ActionId != 0 && witness.AIs.Contains(this) && Gameworld.FutureProgs.Get(reaction.ActionId) is { } action &&
		    action.ReturnType == ProgVariableTypes.Void && action.MatchesParameters(reaction.Parameters))
		{
			action.Execute(values);
		}
		return true;
	}
}
