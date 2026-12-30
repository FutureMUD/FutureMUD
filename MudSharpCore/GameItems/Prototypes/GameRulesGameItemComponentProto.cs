#nullable enable

using MudSharp.Accounts;
using MudSharp.Framework.Revision;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Components;

namespace MudSharp.GameItems.Prototypes;

public sealed class GameRulesGameItemComponentProto : GameItemComponentProto, ITableGameRulesPrototype
{
	private const string Help = @"Publish a game through the normal component revision process. Current rules appear in #3game list#0. Play is free unless staff issue a licence and everyone agrees to stakes. Attach the component to a rule sheet if desired.
	#3template lastcup|flusso|zara#0 - start over from a working example
	#3handling " + SupervisedPlay.Syntax + @"#0 - replace the handling rules
	#3demonstration on|off#0 - allow a counters-only teaching game (one-card glimpses included)
	#3title <name>#0 - set the public game title
	#3players <min> <max>#0 - allow two to twelve seats
	#3seconds <number>#0 - allow 10 to 3600 seconds for a decision
	#3counters <ante> <bet>#0 - set the compulsory and optional counters, zero bet disables betting
	#3dice <count> <sides>#0 - require a matching set of fair numbered dice for an exact call
	#3printing italian|french#0 - reset card ranks and suits with ascending values
	#3ranks <name> <name> ...#0 - set ordered ranks, lowest first, with ascending values
	#3suits <name> <name> ...#0 - require one of each rank in each suit
	#3value <rank> <points>#0 - set a rank's value from 0 to 1000
	#3packs <number>#0 - require this many complete matching packs
	#3hand <size>#0 - deal this many cards per player
	#3score high|low|suit#0 - compare totals or each hand's best single suit
	#3direction clockwise|anticlockwise#0 - choose seating order
	#3lead rotate|fixed#0 - change the opening player on subsequent deals
Quote multi-word ranks and suits. Use a card template for card settings and a dice template for dice settings.";

	private GameRulesGameItemComponentProto(IFuturemud world, IAccount account) : base(world, account, "GameRules") { }
	private GameRulesGameItemComponentProto(Models.GameItemComponentProto model, IFuturemud world) : base(model, world) { }

	public TableGameRules Rules { get; private set; } = TableGameRules.LastCup();
	public override string TypeDescription => "GameRules";
	public override string ShowBuildingHelp => Help;

	public static void RegisterComponentInitialiser(GameItemComponentManager manager)
	{
		manager.AddBuilderLoader("gamerules", true, (world, account) => new GameRulesGameItemComponentProto(world, account));
		manager.AddDatabaseLoader("GameRules", (model, world) => new GameRulesGameItemComponentProto(model, world));
		manager.AddTypeHelpInfo("GameRules", "Publish rules for a game of cards or dice.", Help);
	}

	protected override void LoadFromXml(XElement root)
	{
		// An unsaved new component has an empty Definition until the first builder edit.
		if (root.HasAttributes)
		{
			Rules = TableGameRules.FromXml(root);
		}
	}

	protected override string SaveToXml() => Rules.ToXml().ToString(SaveOptions.DisableFormatting);
	public override IGameItemComponent CreateNew(IGameItem parent, ICharacter? loader = null, bool temporary = false) =>
		new GameRulesGameItemComponent(this, parent, temporary);

	public override IGameItemComponent LoadComponent(Models.GameItemComponent component, IGameItem parent) =>
		new GameRulesGameItemComponent(component, this, parent);

	public override IEditableRevisableItem CreateNewRevision(ICharacter initiator) =>
		CreateNewRevision(initiator, (model, world) => new GameRulesGameItemComponentProto(model, world));

	public override bool CanSubmit() => Rules.Error is null && base.CanSubmit();
	public override string WhyCannotSubmit() => Rules.Error ?? base.WhyCannotSubmit();
	public override string ComponentDescriptionOLC(ICharacter actor) => TableGameText.Guide(Rules, actor);

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		var option = command.PopSpeech().ToLowerInvariant();
		if (option is not ("template" or "title" or "players" or "seconds" or "counters" or "dice" or "printing" or
		    "ranks" or "suits" or "value" or "packs" or "hand" or "score" or "direction" or "lead" or "handling" or "demonstration"))
		{
			return base.BuildingCommand(actor, command);
		}

		var next = Edit(Rules, option, command);
		if (next is null || next.Error is not null)
		{
			actor.OutputHandler.Send(next?.Error ?? "That setting is not valid for this game.\n" + Help.SubstituteANSIColour());
			return false;
		}

		Rules = next;
		Changed = true;
		actor.OutputHandler.Send(ComponentDescriptionOLC(actor));
		return true;
	}

	internal static TableGameRules? Edit(TableGameRules rules, string option, StringStack command)
	{
		if (option == "handling")
		{
			return SupervisedPlay.Parse(command) is { } policy
				? rules with { Handling = policy, Demonstration = rules.Demonstration && policy.Mode != GameSupervision.Protected }
				: null;
		}

		if (option == "demonstration")
		{
			return command.SafeRemainingArgument.ToLowerInvariant() switch
			{
				"on" => rules with { Demonstration = true,
					Handling = rules.Handling.Mode == GameSupervision.Protected ? GameHandling.Observed : rules.Handling },
				"off" => rules with { Demonstration = false },
				_ => null
			};
		}

		var args = new List<string>();
		if (option == "title")
		{
			return rules with { Title = command.SafeRemainingArgument };
		}

		while (!command.IsFinished)
		{
			args.Add(command.PopSpeech());
		}

		if (args.Count == 0)
		{
			return null;
		}

		var first = args[0].ToLowerInvariant();
		if (option == "template" && args.Count == 1)
		{
			return first switch
			{
				"lastcup" => TableGameRules.LastCup(),
				"flusso" => TableGameRules.Flusso(),
				"zara" => TableGameRules.Zara(),
				_ => null
			};
		}

		if (args.Count == 2 && int.TryParse(args[0], out var a) && int.TryParse(args[1], out var b))
		{
			switch (option)
			{
				case "players": return rules with { MinimumPlayers = a, MaximumPlayers = b };
				case "counters": return rules with { Ante = a, Bet = b };
				case "dice" when rules.UsesDice: return rules with { Dice = a, Sides = b };
			}
		}

		if (option == "seconds" && args.Count == 1 && int.TryParse(first, out var seconds))
		{
			return rules with { Seconds = seconds };
		}

		if (rules.UsesDice)
		{
			return null;
		}

		switch (option)
		{
			case "suits": return rules with { Suits = args.ToArray() };
			case "ranks":
				return rules with { Ranks = args.Select((rank, i) => new GameRank(rank, i + 1)).ToArray() };
			case "value" when args.Count == 2 && int.TryParse(args[1], out var points) &&
			                  rules.Ranks.Any(r => r.Name.EqualTo(first)):
				return rules with
				{
					Ranks = rules.Ranks.Select(r => r.Name.EqualTo(first) ? r with { Points = points } : r).ToArray()
				};
		}

		if (args.Count != 1)
		{
			return null;
		}

		return (option, first) switch
		{
			("printing", "italian") => rules.WithPrinting(PlayingCardPattern.Italian()),
			("printing", "french") => rules.WithPrinting(PlayingCardPattern.French()),
			("packs", _) when int.TryParse(first, out var count) => rules with { Packs = count },
			("hand", _) when int.TryParse(first, out var size) => rules with { HandSize = size },
			("score", "high") => rules with { Scoring = TableGameScoring.HighTotal },
			("score", "low") => rules with { Scoring = TableGameScoring.LowTotal },
			("score", "suit") => rules with { Scoring = TableGameScoring.BestSuit },
			("direction", "clockwise" or "anticlockwise") => rules with { Clockwise = first == "clockwise" },
			("lead", "rotate" or "fixed") => rules with { RotateLead = first == "rotate" },
			_ => null
		};
	}
}
