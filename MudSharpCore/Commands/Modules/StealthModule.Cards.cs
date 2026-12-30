#nullable enable

using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Economy.Employment;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Prototypes;
using MudSharp.GameItems;
using MudSharp.RPG.Checks;
using MudSharp.RPG.Law;

namespace MudSharp.Commands.Modules;

public partial class StealthModule
{
	// Between two successful rolls the largest possible difference is two steps
	// (MinorPass versus MajorPass). A four-step Major opposed win requires a failed trick.
	internal static bool ClearCardObservation(Outcome attempt, Outcome observer) =>
		attempt == Outcome.MinorPass && observer == Outcome.MajorPass;

	internal static bool ClearManagedObservation(Outcome attempt, Outcome observer, bool focused) =>
		observer.IsPass() && (attempt.IsFail() || ClearCardObservation(attempt, observer) ||
			focused && observer.SuccessDegrees() > attempt.SuccessDegrees());

	internal static bool HasTraining(ICharacter actor, GameTrick kind)
	{
		if (kind == GameTrick.Glimpse) return PeekInspection.CanUse(actor);
		var check = kind == GameTrick.Favour ? CheckType.CheatAtDiceCheck : CheckType.PalmCheck;
		return actor.Gameworld.GetCheck(check)?.TargetNumberExpression?.Parameters.Values.Any(p =>
			p.Trait is { TraitType: TraitType.Skill, OwnerScope: TraitOwnerScope.Character } trait &&
			actor.HasTrait(trait) && actor.TraitRawValue(trait) > 0) == true;
	}

	internal sealed record HandlingResult(TrickResult Result, int Degrees,
		IReadOnlyList<ICharacter> Noticers, IReadOnlyList<ICharacter> Clear, Action? Report);

	// Never publish a result here. A whole deal, including all attempts, can still roll back.
	internal static HandlingResult ObserveHandling(ICharacter actor, ICharacter? target, IGameItem item,
		GameTrick kind, bool intervene, bool theft, Func<ICharacter, bool> eligible, Func<ICharacter, bool> focused)
	{
		var check = kind switch
		{
			GameTrick.Glimpse => CheckType.PeekCheck,
			GameTrick.Favour => CheckType.CheatAtDiceCheck,
			_ => CheckType.PalmCheck
		};
		var detection = ResolveStealthDetection(actor, target!, item, check, eligible, focused);
		var stopped = intervene && detection.ClearNoticers.Any(w => eligible(w) && focused(w));
		var result = !detection.ActorSucceeded ? TrickResult.Missed :
			stopped ? TrickResult.Stopped : TrickResult.Completed;
		Action? report = null;
		if (theft && result == TrickResult.Completed && detection.ClearNoticers.Count > 0)
		{
			report = () => CrimeExtensions.CheckPossibleCrimeAllAuthorities(actor, CrimeTypes.Theft, target!,
				item, string.Empty, detection.ClearNoticers, target is not null && detection.ClearNoticers.Contains(target));
		}

		return new HandlingResult(result, detection.ActorOutcome.Outcome.SuccessDegrees(), detection.Noticers,
			detection.ClearNoticers, report);
	}

	private const string CardsHelp = @"Play cards freely, with no enforced rules, turns or stakes. Open a single pack on the ground or a table. A fan uses a real grip. Your private hand stays at your seat when laid down, and folds face down if you leave. Only a card explicitly removed from play travels with you.

	#3cards open <pack> [from <bag>] [here|on <table>]#0
	#3cards table [<pack>]#0, #3cards join [<pack>]#0, #3cards invite <person>#0, #3cards lock|unlock#0
	#3cards dealer <player>#0, #3cards add <pack> [from <bag>] as <name> [personal]#0
	#3cards hand [create <name>|<name>]#0, #3cards fan [<name>]#0, #3cards lay#0
	#3cards arrange <position> <new position>#0, #3cards show <position>|all [to <person>]#0
	#3cards pile create <name> [personal]#0, #3cards combine <pile> <pile> into <new pile>#0
	#3cards shuffle|reverse|flip|turn [<pile>]#0, #3cards cut <pile> <number>#0
	#3cards deal <number> each|to <player> [from <pile>]#0, #3cards draw [<number>] [from <pile>]#0
	#3cards move top <number> from <pile> to <pile>#0
	#3cards play <position> [up|down] [to <pile>]#0, #3cards pass <position> to <player>#0
	#3cards discard <position>|random [<number>] [to <pile>]#0, #3cards fold#0
	#3cards take random from <player>#0, #3cards swap hands with <player>#0
	#3cards count [<pile>|<player>|<pack>]#0, #3cards inspect <position>|<pile>|<loose card>#0
	#3cards remove <position>#0, #3cards return <loose card> to <pack or stock>#0
	#3cards palm out <position>#0, #3cards palm in <loose card> [to <stock>]#0
	#3cards switch <position> with <loose card>#0, #3cards mark <position> [nick|crease]#0
	#3cards glimpse <player>#0 - try to catch the next card dealt or drawn to that player
	#3cards gather#0, #3cards leave#0, #3cards close [<pack>]#0

Use the private numbers from cards hand to select a card. Common piles include stock, centre, waste and folded. Use my.waste or a seat number such as 2.waste for personal piles. A dealer can gather common piles without touching occupied hands. The dealer or any contributing custodian at the playing spot can close the deal. Only cards still present return to the packs.

Use the keyword loose for an actual detached card, e.g. #3put loose satchel#0. While holding it you can also select it by rank in card commands. To add a card secretly with several packs in play, specify the original stock name of the receiving pack. A trick can be noticed even if it succeeds.

Use #3game list#0 for games with enforced rules and practice counters. The dealer can propose a game on an open layout with #3game start <game>#0.";

	private const string GameHelp = @"Play cards or dice with other players or willing local opponents. Practice counters are free, reset every round and cannot be exchanged. You can also play freely with #3help cards#0.

	#3game list#0, #3game rules <game>#0 - find a game by keyword, title or number
	#3game tables#0 - see the visible gaming tables, regulars and hours in this room
	#3game request <regular> [table]#0 or #3game sponsor <guest> [table]#0 - ask for or offer private admission
	#3game host offers#0, #3game host help#0 - see local hosting work and the steps for a witnessed game
	#3game start <game> [practice] <pack or dice> [from <bag>] [here|on <table>]#0
	#3game start <game>#0 - propose a game on the open card layout you deal
	#3game challenge <opponent> <game>#0 - ask a regular to bring the pieces for a free game
	#3game invite <person>#0, #3accept game#0, #3decline game#0, #3game lock|unlock#0
	#3game join [<item>]#0, #3game ready#0 - take a seat, then confirm the round
	#3game stakes <amount>|off#0 - propose coin per counter on a licensed table or return to practice
	#3game ready <maximum loss>#0 - explicitly risk this amount in held coin for one hand
	#3game stakes illicit <amount>#0 - as the playing dealer, keep an unlicensed game at an authorised private table
	#3game ready illicit <maximum loss>#0 - knowingly accept one unlicensed round
	#3game stakes house#0 - ask the attending keeper for an unlicensed house quote at a locked table
	#3game ready house <maximum loss>#0 - agree to one unlicensed hand including the stated house fee
	#3game winnings#0, #3game collect#0 - check reserves or collect unpaid returns
	#3game rules#0, #3game status [<item>]#0, #3game actions#0 - review this table and your choices
	#3game watch|unwatch [<item>]#0 - follow public play nearby
	#3game focus <seat>#0 - watch one player before confirming, instead of trying a trick
	#3game trick glimpse <seat>#0 - plan to see the first card actually dealt to another seat
	#3game trick shuffle|second <first seat>#0 - a custodian may use known order before anyone confirms
	#3game cut#0 - another player can interrupt a prepared deal by cutting before confirming
	#3game trick mark <position> [nick|crease]#0 or #3game trick switch <position> with <loose card>#0
	#3game trick signal <seat> <position>#0 - secretly indicate one of your own cards
	#3game trick palm#0 and optionally #3game exchange <position>#0 - reserve a stock card until you decide
	#3game trick favour <face>#0 - as caster try to influence one die before locking your call
	#3game dispute <seat>#0 - raise a concern without stopping the clock or changing a result
	#3game inspect faces|backs|dice [stock or held item]#0 - request a specific examination between hands
	#3game hand#0, #3cards lay#0 - lift or lay down your cards using a free grip
	#3game check|bet|match|fold#0 - decide on your turn
	#3game guess <total>#0 - lock a secret dice call
	#3game rematch#0 - propose another round with fresh confirmations
	#3game leave#0 - concede and leave your seat
	#3game end [<item>]#0 - the dealer or custodian releases the dice or returns to free card play

Invite all players before confirming. The last confirmation funds and starts play. Changes to players or stakes clear confirmations. A timeout never places a bet. A disconnected seat is held briefly. You can cancel practice. Leaving a funded card hand concedes it. An unrolled dice game refunds all stakes on cancellation. Use #3cards close#0 to pack up your own cards after a game.

Some tables require invitations even for practice. A player can take a regular's seat before the deal if everyone is entitled to join. Use #3game invite <person>#0 to offer that seat at a private game.

Protected play excludes managed tricks. Other rules may allow a single attempt per seat per hand. You need the appropriate training. Use game actions to see your choices. Mark, switch, palm or signal before your first betting decision. A failed attempt costs the opportunity. Finish your turn normally. A witness to fraud for money may use #3report gaming fraud#0 where configured.

An unlicensed game requires your own equipment and #3game lock#0. The keeper risks a complaint even if nobody wins. Invitations only control seats. Other people may see the money change hands. Use #3report gaming#0 to recall a game you witnessed.

#9Staff#0 can use #3game handling help#0 for supervision, #3game venue help#0 to configure establishments, #3game operation help#0 for unlicensed tables, #3game licence#0 to list local permissions and #3game licence help#0 for setup and recovery.";

	[PlayerCommand("Game", "game")]
	[RequiredCharacterState(CharacterState.Able)]
	[DelayBlock("general", "You must stop {0} before playing a game.")]
	[NoCombatCommand]
	[NoMovementCommand]
	[HelpInfo("game", GameHelp, AutoHelp.HelpArg)]
	protected static void Game(ICharacter actor, string command) =>
		new CardCommand(actor).Run(new StringStack(command.RemoveFirstWord()), true);

	[PlayerCommand("Cards", "cards")]
	[RequiredCharacterState(CharacterState.Able)]
	[DelayBlock("general", "You must stop {0} before handling cards.")]
	[NoCombatCommand]
	[NoMovementCommand]
	[HelpInfo("cards", CardsHelp, AutoHelp.HelpArg)]
	protected static void Cards(ICharacter actor, string command) =>
		new CardCommand(actor).Run(new StringStack(command.RemoveFirstWord()));

	internal static bool ResolveCardTrick(ICharacter actor, ICharacter? target, IGameItem focus, bool glimpse,
		bool theft, out Action? report, string? manipulation = null)
	{
		report = null;
		if (theft && WouldStopLawfulAction(actor, CrimeTypes.Theft, target, focus))
		{
			return false;
		}

		var check = glimpse ? CheckType.PeekCheck : CheckType.PalmCheck;
		var detection = ResolveStealthDetection(actor, target, focus, check,
			observer => CardCommand.CanObserve(observer, actor, focus));
		var tell = glimpse ? "leaning to catch sight of a card" : "making a quick, furtive movement among the cards";
		NotifyNoticers(actor, detection, witness => $"You notice {actor.HowSeen(witness)} {tell}.");
		// The existing opposed roll is the only chance to see the movement. Even a very good
		// observer sees no completed switch if the attempt is stopped or the write fails.
		FacilitySecurity.ObserveCards(actor, focus, detection.Noticers, null);
		if (target is not null && (detection.VictimStopped || detection.ClearNoticers.Contains(target)))
		{
			actor.OutputHandler.Send($"{target.HowSeen(actor, true)} spots what you are doing and stops you.");
			return false;
		}

		if (!detection.ActorSucceeded)
		{
			actor.OutputHandler.Send(glimpse ? "You fail to make out the face of the card." :
				"You fumble the manoeuvre. The cards remain as they were.");
			return false;
		}

		report = () =>
		{
			if (theft) RecordStealthCrime(actor, CrimeTypes.Theft, target, focus, detection);
			if (manipulation is not null)
				FacilitySecurity.ObserveCards(actor, focus, detection.ClearNoticers, manipulation);
		};

		return true;
	}
}
