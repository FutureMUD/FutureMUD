#nullable enable

using MudSharp.Effects.Concrete;
using MudSharp.Events;
using MudSharp.Models;

namespace MudSharp.NPC.AI;

public class IdleEmoterAI : ArtificialIntelligenceBase
{
	private sealed record Entry(string Text, int Weight, long? ConditionId);
	private readonly List<Entry> _emotes = [];
	private readonly AmbientEmotePolicy _pacing = new();
	public IEnumerable<string> Emotes => _emotes.Select(x => x.Text);
	public string EmoteDelayDiceExpression { get; set; } = "60+1d60";

	public IdleEmoterAI(ArtificialIntelligence ai, IFuturemud gameworld) : base(ai, gameworld)
	{
		var root = XElement.Parse(ai.Definition);
		EmoteDelayDiceExpression = root.Element("EmoteDelayDiceExpression")?.Value ?? EmoteDelayDiceExpression;
		_pacing.Load(root);
		foreach (var row in root.Elements("Emote"))
		{
			_emotes.Add(new Entry(row.Value, (int?)row.Attribute("weight") ?? 1, (long?)row.Attribute("prog")));
		}
	}

	private IdleEmoterAI() { }

	public IdleEmoterAI(IFuturemud gameworld, string name) : base(gameworld, name, "IdleEmoter")
	{
		DatabaseInitialise();
	}

	public static void RegisterLoader()
	{
		RegisterAIType("IdleEmoter", (ai, gameworld) => new IdleEmoterAI(ai, gameworld));
		RegisterAIBuilderInformation("idleemoter", (gameworld, name) => new IdleEmoterAI(gameworld, name), new IdleEmoterAI().HelpText);
	}

	protected override string SaveToXml() =>
		new XElement("Definition", new XElement("EmoteDelayDiceExpression", EmoteDelayDiceExpression), _pacing.Save(),
			_emotes.Select(x => new XElement("Emote", new XAttribute("weight", x.Weight),
				x.ConditionId is { } id ? new XAttribute("prog", id) : null, new XCData(x.Text)))).ToString();

	protected override string TypeHelpText => @"    #3delay <expression>#0 - sets the delay between checks in seconds
	#3addemote <emote>#0 - adds an emote, with @ or $0 for the NPC
	#3rememote <##>#0 - removes an emote
	#3weight <##> <number>#0 - sets a positive selection weight
	#3when <##> <prog|clear>#0 - sets an optional Boolean(character) condition" + AmbientEmotePolicy.Help;

	public override string Show(ICharacter actor)
	{
		var sb = new StringBuilder();
		sb.AppendLine($"Idle Emoter #{Id.ToString("N0", actor)} - {Name}".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine($"Delay in seconds {EmoteDelayDiceExpression.ColourValue()}");
		sb.AppendLine(_pacing.Describe(actor));
		var index = 0;
		foreach (var entry in _emotes)
		{
			var condition = entry.ConditionId is { } id
				? Gameworld.FutureProgs.Get(id)?.MXPClickableFunctionName() ?? $"Missing prog #{id.ToString("N0", actor)}".ColourError()
				: "Always";
			sb.AppendLine($"{(++index).ToString("N0", actor)}. Weight {entry.Weight.ToString("N0", actor).ColourValue()}, {condition} - {entry.Text.ColourCommand()}");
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
			case "delay":
				if (command.IsFinished || !Dice.IsDiceExpression(command.SafeRemainingArgument))
				{
					actor.OutputHandler.Send("You must enter a valid dice expression for seconds between idle emotes.");
					return false;
				}
				EmoteDelayDiceExpression = command.SafeRemainingArgument;
				actor.OutputHandler.Send($"This AI will check after {EmoteDelayDiceExpression.ColourValue()} seconds of idleness.");
				break;
			case "addemote":
				if (command.IsFinished)
				{
					actor.OutputHandler.Send("What emote do you want to add?");
					return false;
				}
				var emote = new Emote(command.SafeRemainingArgument, new DummyPerceiver(), new DummyPerceivable());
				if (!emote.Valid)
				{
					actor.OutputHandler.Send(emote.ErrorMessage);
					return false;
				}
				_emotes.Add(new Entry(command.SafeRemainingArgument, 1, null));
				actor.OutputHandler.Send($"Added {command.SafeRemainingArgument.ColourCommand()} to the idle list.");
				break;
			case "when":
			case "weight":
			case "rememote":
			case "deleteemote":
			case "removeemote":
				if (!int.TryParse(command.PopSpeech(), out var index) || index < 1 || index > _emotes.Count)
				{
					actor.OutputHandler.Send("Which numbered emote do you want to change?");
					return false;
				}
				if (!EditEntry(actor, command, option, index - 1)) return false;
				break;
			default:
				return base.BuildingCommand(actor, command.GetUndo());
		}

		Changed = true;
		return true;
	}

	private bool EditEntry(ICharacter actor, StringStack command, string option, int index)
	{
		var entry = _emotes[index];
		switch (option)
		{
			case "when":
				long? id = null;
				if (!command.SafeRemainingArgument.EqualTo("clear"))
				{
					var prog = new ProgLookupFromBuilderInput(Gameworld, actor, command.SafeRemainingArgument,
						ProgVariableTypes.Boolean, new[] { ProgVariableTypes.Character }).LookupProg();
					if (prog is null) return false;
					id = prog.Id;
				}

				_emotes[index] = entry with { ConditionId = id };
				actor.OutputHandler.Send($"Updated the condition for {entry.Text.ColourCommand()}.");
				break;
			case "weight":
				if (!int.TryParse(command.SafeRemainingArgument, out var weight) || weight <= 0)
				{
					actor.OutputHandler.Send("Specify a positive whole number for the selection weight.");
					return false;
				}
				_emotes[index] = entry with { Weight = weight };
				actor.OutputHandler.Send($"Changed the weight of {entry.Text.ColourCommand()} to {weight.ToString("N0", actor).ColourValue()}.");
				break;
			default:
				if (!command.IsFinished)
				{
					actor.OutputHandler.Send("Only supply the number of the emote to remove.");
					return false;
				}
				_emotes.RemoveAt(index);
				actor.OutputHandler.Send($"Removed {entry.Text.ColourCommand()} from the idle list.");
				break;
		}
		return true;
	}

	public override bool HandleEvent(EventType type, params dynamic[] arguments)
	{
		if (type != EventType.TenSecondTick || arguments.Length == 0 ||
		    arguments[0] is not IArtificialIntelligenceControlledCharacter ch || !ch.AIs.Contains(this) ||
		    _emotes.Count == 0 || ch.EffectsOfType<DelayedAction>().Any(x => x is PendingAmbientAction wait && wait.Definition == this) ||
		    !_pacing.Ready(ch, type))
		{
			return false;
		}

		var room = ch.Location;
		var layer = ch.RoomLayer;
		ch.AddEffect(new PendingAmbientAction(ch, this, _ =>
		{
			if (ch.Location == room && ch.RoomLayer == layer)
			{
				PeriodicAiDecision.Delayed(this, ch, _ => Emit(ch));
			}
		}, "idle emote"), TimeSpan.FromSeconds(Math.Max(1, Dice.Roll(EmoteDelayDiceExpression))));
		return false;
	}

	private void Emit(IArtificialIntelligenceControlledCharacter actor)
	{
		if (!_pacing.Ready(actor, EventType.TenSecondTick)) return;
		var room = actor.Location;
		var layer = actor.RoomLayer;
		var candidates = new List<Entry>();
		foreach (var choice in _emotes)
		{
			if (choice.Weight <= 0 || string.IsNullOrWhiteSpace(choice.Text)) continue;
			if (choice.ConditionId is { } id)
			{
				var eligible = Eligible(id, actor);
				if (!actor.AIs.Contains(this) || actor.Location != room || actor.RoomLayer != layer) return;
				if (!eligible) continue;
			}
			candidates.Add(choice);
		}

		var previous = AmbientEmotePolicy.LastIdle(actor);
		if (candidates.Any(x => x.Text != previous)) candidates.RemoveAll(x => x.Text == previous);
		if (candidates.Count == 0) return;
		var entry = candidates.GetWeightedRandom(x => (double)x.Weight);
		_pacing.TryEmit(actor, EventType.TenSecondTick, entry.Text);
	}

	private bool Eligible(long id, ICharacter actor)
	{
		var prog = Gameworld.FutureProgs.Get(id);
		return prog is not null && prog.ReturnType.CompatibleWith(ProgVariableTypes.Boolean) &&
		       (prog.AcceptsAnyParameters || prog.MatchesParameters([ProgVariableTypes.Character])) &&
		       prog.ExecuteDecision(false, actor);
	}

	public override bool HandlesEvent(params EventType[] types) => types.Contains(EventType.TenSecondTick);
}
