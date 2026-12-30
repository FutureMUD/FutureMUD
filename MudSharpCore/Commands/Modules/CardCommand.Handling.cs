#nullable enable

using MudSharp.Database;
using MudSharp.GameItems;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Prototypes;
using MudSharp.NPC.AI;
using MudSharp.RPG.Law;

namespace MudSharp.Commands.Modules;

internal sealed partial class CardCommand
{
	private const string HandlingHelp = "Use game handling table <surface id>|licence <id>|operation <id> " +
		"to see a limit. To replace it, add " + SupervisedPlay.Syntax + " [fraud <manual law id>]. " +
		"Use passive for observation without intervention. Combine shuffle or second with deal, " +
		"and favour with cast. Loaded and favour are mutually exclusive.";

	private void Handling(StringStack input)
	{
		Require(_actor.IsAdministrator(), "Only staff can configure handling.");
		if (input.IsFinished || Match(input, "help"))
		{
			Send(HandlingHelp);
			return;
		}
		var type = Word(input);
		Require(long.TryParse(input.PopSpeech().TrimStart('#'), out var id) && id > 0, HandlingHelp);
		var change = !input.IsFinished;
		var policy = change ? SupervisedPlay.Parse(input, true) : null;
		Require(!change || policy is not null, HandlingHelp);
		if (policy?.FraudLaw is > 0)
		{
			Require(_actor.Gameworld.Laws.Get(policy.FraudLaw) is { CrimeType: CrimeTypes.Fraud, CanBeAppliedAutomatically: false },
				"Select an existing manual fraud law.");
		}

		using var scope = FMDB.BeginIndependentScope(requireWrites: change);
		using var database = new FMDB();
		var db = FMDB.Context;
		string? current;
		var xml = policy?.ToXml().ToString(SaveOptions.DisableFormatting);
		switch (type)
		{
			case "table" when db.GamingTables.Find(id) is { } table:
				if (change) table.Handling = xml;
				current = table.Handling;
				break;
			case "licence" or "license" when db.TableGameLicences.Find(id) is { } licence:
				if (change) licence.Handling = xml;
				current = licence.Handling;
				break;
			case "operation" when db.GamingOperations.Find(id) is { } operation:
				if (change && operation.Handling != xml)
				{
					operation.Handling = xml;
					operation.Version++;
				}
				current = operation.Handling;
				break;
			default:
				throw new InvalidMove("No such table, licence or operation. " + HandlingHelp);
		}

		if (change) db.SaveChanges();
		var limit = SupervisedPlay.Decode(current);
		Send($"{type.Proper()} #{id.ToString("N0", _actor)}. {limit.Mode.DescribeEnum().ColourName()}. " +
		     $"Actions {limit.Tricks.DescribeEnum()}. Intervention {limit.Intervene.ToColouredString()}. " +
		     $"Marks {limit.Marked.ToColouredString()}, mixed packs {limit.Mixed.ToColouredString()}, " +
		     $"weighted dice {limit.Loaded.ToColouredString()}, dealing {limit.Deal.ToColouredString()}, " +
		     $"casting {limit.Cast.ToColouredString()}, fraud law {limit.FraudLaw.ToString("N0", _actor)}.");
	}

	private static void Complete(string? error)
	{
		if (error is not null) throw new InvalidMove(error);
	}

	private void Manoeuvre(string action, StringStack input)
	{
		if (action == "cut")
		{
			End(input);
			var edit = _session.Edit();
			Require(edit.Layout.Game!.Cut(Seat.Number), "Only another player may cut once before confirming a guest deal.");
			Commit(edit);
			_session.Announce(v => $"Seat {Seat.Number.ToString("N0", v)} cuts the pack.");
			return;
		}

		if (action != "trick")
		{
			var number = Number(input);
			End(input);
			Complete(action switch
			{
				"focus" => _session.TryFocus(_actor, number),
				"exchange" => _session.Exchange(_actor, number),
				"dispute" => _session.Dispute(_actor, number),
				_ => throw new InvalidMove("Use game actions.")
			});
			return;
		}

		if (input.IsFinished)
		{
			Send(_session.Status(_actor, true));
			return;
		}

		var kind = Word(input) switch
		{
			"glimpse" => GameTrick.Glimpse,
			"mark" => GameTrick.Mark,
			"switch" => GameTrick.Switch,
			"favour" or "favor" => GameTrick.Favour,
			"signal" => GameTrick.Signal,
			"shuffle" => GameTrick.FalseShuffle,
			"second" => GameTrick.SecondDeal,
			"palm" => GameTrick.Palm,
			_ => throw new InvalidMove("Use game actions to see your opportunities.")
		};
		var target = kind is GameTrick.Glimpse or GameTrick.Signal or GameTrick.SecondDeal ? Number(input) : 0;
		var position = kind is GameTrick.Mark or GameTrick.Switch or GameTrick.Signal or GameTrick.Favour
			? Number(input) : 0;
		var detail = kind == GameTrick.Mark && !input.IsFinished ? Word(input) : null;
		PlayingCardGameItemComponent? loose = null;
		if (kind == GameTrick.Switch)
		{
			Require(Match(input, "with") && !input.IsFinished, "Use game trick switch <position> with <loose card>.");
			loose = Loose(input.PopSpeech());
		}

		End(input);
		Complete(_session.TryTrick(_actor, kind, target, position, detail, loose));
	}

	private void InspectEquipment(StringStack input)
	{
		var part = Word(input);
		Require(part is "faces" or "backs" or "dice", "Use game inspect faces|backs|dice [pack or dice].");
		var name = input.PopSpeech();
		End(input);
		var held = name.Length == 0 ? null : _actor.TargetHeldItem(name);
		if (held is not null)
		{
			Require(_actor.CanSee(held) && _actor.CanManipulateItem(held).Truth, "You cannot examine that here.");
			if (part == "dice")
			{
				var dice = held.GetItemType<DiceGameItemComponent>();
				Require(dice is { InPlay: false }, "Hold a closed set of dice.");
				Send(dice.ExamineBalance(_actor, out _));
				return;
			}

			var pack = held.GetItemType<PlayingCardPackGameItemComponent>();
			Require(pack is { InPlay: false } && pack.Prototype is IPlayingCardPackPrototype, "Hold a closed pack.");
			if (part == "faces" && pack.State.Review)
			{
				var next = pack.State.Copy();
				next.Review = false;
				Require(CardPersistence.Commit([CardPersistence.Update(pack, next)]), CouldNotSave);
			}

			CardSession.ShowInspection(_actor, held, pack.State, ((IPlayingCardPackPrototype)pack.Prototype).Pattern, part == "faces");
			return;
		}

		SelectTable(new StringStack(""), false);
		Require(_session.Available(_actor) && Table.Game is { InProgress: false },
			"Examine the equipment between hands or name a closed pack you hold.");
		var item = part == "dice" && _session.Dice is not null ? _session.Anchor :
			Table.Packs.Count == 1 && name.Length == 0 ? _session.Anchor :
			Table.Packs.Find(x => x.Stock.EqualTo(name)) is { } link ? _session.Pack(link) : null;
		Require(item is not null && (part == "dice") == (_session.Dice is not null),
			"Name the stock of the pack you want examined or a closed item you hold.");
		var owner = _session.Custodian(item);
		Require(owner is not null && _session.Available(owner) && CanObserve(_actor, owner, item),
			"The custodian must be here to agree.");
		void Examine() => Complete(_session.Inspect(owner, item, part, _actor));
		if (owner == _actor || GamePlayerAI.Active(owner) is not null)
		{
			Examine();
			return;
		}

		Offer(owner, $"examine the {part} of {item.HowSeen(owner)} between hands", Examine);
	}
}
