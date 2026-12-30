#nullable enable

using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.GameItems.Cards;
using MudSharp.NPC.AI;

namespace MudSharp.Commands.Modules;

internal sealed partial class CardCommand
{
	// A stake must parse in full. The ordinary shopping parser allows surrounding words and truncates fractions.
	internal static decimal? ReadMoney(ICurrency currency, string input)
	{
		input = input.Trim();
		if (input.Length is 0 or > 100) return null;
		if (input.StartsWith('#'))
		{
			return decimal.TryParse(input.AsSpan(1), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture,
				out var raw) && raw > 0 ? raw : null;
		}

		foreach (var division in currency.CurrencyDivisions)
		{
			foreach (var pattern in division.Patterns)
			{
				var match = pattern.Match(input);
				if (!match.Success || match.Index != 0 || match.Length != input.Length || match.Groups.Count < 2 ||
				    !decimal.TryParse(match.Groups[1].Value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture,
					    out var value) || value <= 0 || division.BaseUnitConversionRate <= 0)
				{
					continue;
				}

				try
				{
					return checked(value * division.BaseUnitConversionRate);
				}
				catch (OverflowException)
				{
					return null;
				}
			}
		}

		return null;
	}

	private void Stakes(StringStack input)
	{
		var game = Table.Game!;
		if (input.IsFinished)
		{
			Send(_session.Status(_actor));
			return;
		}

		Require(!game.Demonstration, "Demonstrations use practice counters only.");
		Require(Dealer && game.Phase == PracticePhase.Forming, "Only the dealer can change the terms before play.");
		var edit = _session.Edit();
		if (Match(input, "house"))
		{
			End(input);
			OfferUnlicensed(game, null);
			return;
		}

		if (Match(input, "illicit"))
		{
			OfferUnlicensed(game, input.SafeRemainingArgument);
			return;
		}

		var amount = input.SafeRemainingArgument;
		if (amount.EqualToAny("off", "practice"))
		{
			edit.Layout.Game!.Quote(null, edit.Layout);
			Commit(edit);
			_session.Announce(_ => "Practice with free counters. Everyone must confirm again.");
			return;
		}

		var licence = GameLedger.Licence(Table, game);
		Require(licence is not null,
			"There is no open licence for this game at this spot. You can still play for free.");
		Require(!licence.InvitationOnly || Table.ByInvitation, "Use game lock first. This licence requires invitations.");
		var currency = _actor.Gameworld.Currencies.Get(licence.CurrencyId);
		Require(currency is not null, "Ask staff to check the currency for this game.");
		var unit = ReadMoney(currency, amount);
		var terms = new StakeTerms(licence.Id, currency.Id, unit ?? 0, GameLedger.SmallestCoin(currency), licence.Keeper);
		Require(terms.Valid(game.Rules.MaximumPlayers * game.Rules.Allowance) && terms.Unit <= licence.MaximumUnit,
			$"Quote one exact coin amount per counter up to {terms.Money(_actor.Gameworld, licence.MaximumUnit)}.");
		CheckVenue(game, terms.Unit);
		edit.Layout.Game!.Quote(terms, edit.Layout);
		foreach (var seat in Table.Seats)
		{
			var person = _session.Player(seat.Number);
			Require(person is not null && GameLedger.Admits(licence, person, terms.Unit),
				"The licence does not allow these stakes for everyone here at this time.");
			Require(person.IsPlayerCharacter || GamePlayerAI.Active(person) is { } ai &&
			        _session.Willing(ai, person, edit.Layout.Game) && GameLedger.CanFund(person, edit.Layout.Game, ai.Profile),
				"An opponent declines those stakes. You can still play for free.");
		}

		Commit(edit);
		_session.Announce(_ => "The proposed stake has changed. Everyone must confirm again.");
		_session.ShowOffer();
	}

	private void OfferUnlicensed(PracticeGame game, string? amount)
	{
		Require(Table.ByInvitation, "Use game lock before offering an unlicensed game.");
		Require(game.Lender == 0, "Use your own equipment for an unlicensed game.");
		var operation = GamingOperations.Find(Table, game);
		Require(operation?.CurrencyId is > 0 && operation.LawId is > 0 && operation.Professional == (amount is null),
			GamingOperations.Unavailable);
		var currency = _actor.Gameworld.Currencies.Get(operation.CurrencyId.Value);
		Require(currency is not null, GamingOperations.Unavailable);
		var offer = amount is null ? GamingOperations.HouseOffer(_session, operation) :
			new UnlicensedOffer(operation.Id, operation.Version, GameLedger.Identity(_actor), Table.Dealer, operation.LawId.Value);
		Require(offer is not null, "The house cannot supervise this game now. Check admission and the duty roster.");
		var terms = new StakeTerms(null, currency.Id, amount is null ? operation.MaximumUnit : ReadMoney(currency, amount) ?? 0,
			GameLedger.SmallestCoin(currency), "Unlicensed", offer);
		Require(terms.Valid(game.Rules.MaximumPlayers * game.Rules.Allowance),
			"Specify one exact coin amount per counter.");
		if (GamingOperations.Refusal(_session, game, terms) is { } denial) throw new InvalidMove(denial);

		var edit = _session.Edit();
		edit.Layout.Game!.Quote(terms, edit.Layout);
		foreach (var seat in Table.Seats)
		{
			var person = _session.Player(seat.Number);
			Require(person is not null && (person.IsPlayerCharacter || GamePlayerAI.Active(person) is { } ai &&
			        _session.Willing(ai, person, edit.Layout.Game) && GameLedger.CanFund(person, edit.Layout.Game, ai.Profile)),
				"An opponent declines those stakes. You can still play for free.");
		}

		Commit(edit);
		_session.Announce(_ => terms.Professional
			? "The house offers an unlicensed game for a fee. Everyone must confirm again."
			: "Unlicensed stakes proposed. Everyone must confirm again.");
		_session.ShowOffer();
	}

	private void Claims(string action, StringStack input)
	{
		End(input);
		Require(_actor.IsPlayerCharacter, "Only players may collect their winnings by command.");
		var claims = GameLedger.Outstanding(_actor);
		if (claims.Count == 0)
		{
			Send("You have no uncollected winnings or outstanding stakes.");
			return;
		}

		foreach (var claim in claims)
		{
			var currency = _actor.Gameworld.Currencies.Get(claim.CurrencyId);
			var amount = currency?.Describe(claim.Award ?? claim.Reserved, CurrencyDescriptionPatternType.ShortDecimal);
			if (claim.Award is null)
			{
				Send($"Round {claim.RoundKey.ColourValue()} still holds {amount} in reserve.");
			}
			else if (action == "winnings" || !GameLedger.Collect(_actor, claim))
			{
				Send($"Round {claim.RoundKey.ColourValue()} owes you {amount}. Free a hand and use {"game collect".ColourCommand()}.");
			}
		}
	}

	private void Licences(StringStack input)
	{
		Require(_actor.IsAdministrator(), "Only staff can manage gaming licences or inspect reserves.");
		var verb = Word(input);
		if (verb == "audit")
		{
			End(input);
			var open = GameLedger.OpenRounds();
			Send(open.Count == 0 ? "No open reserves." :
				open.Select(x => $"{x.RoundKey} component #{x.ComponentId} seat {x.Seat}, character #{x.CharacterId}, " +
				                  $"{x.Reserved.ToString("G29", _actor)} held in currency #{x.CurrencyId} since {x.FundedAt:u}").ListToLines());
			return;
		}

		if (verb == "refund")
		{
			Require(Guid.TryParseExact(input.PopSpeech(), "N", out var key) && Match(input, "confirm") && input.IsFinished,
				"Use game licence refund <orphan round key> confirm.");
			Send(GameLedger.RefundOrphan(key.ToString("N"), GameLedger.Identity(_actor))
				? "The orphaned reserves are now collectible." : "That round is active, already settled or unknown.");
			return;
		}

		using var scope = FMDB.BeginIndependentScope(requireWrites: true);
		using var database = new FMDB();
		var db = FMDB.Context;
		var room = _actor.Location.Id;
		if (verb is "" or "list")
		{
			var list = db.TableGameLicences.AsNoTracking().Where(x => x.RoomId == room).ToList();
			Send(list.Count == 0 ? "There are no gaming licences here." :
				list.Select(x => $"#{x.Id} {x.Keeper.ColourName()}, game #{x.RulesId}r{x.Revision}, surface #{x.SurfaceId}, " +
				                 $"currency #{x.CurrencyId}, cap {x.MaximumUnit.ToString("G29", _actor)}, eligibility #{x.EligibilityProgId ?? 0}, " +
				                 (x.InvitationOnly ? "invitation only" : "open seating")).ListToLines());
			return;
		}

		if (verb == "revoke")
		{
			Require(long.TryParse(input.PopSpeech(), out var id), "Supply the local licence number.");
			End(input);
			var found = db.TableGameLicences.Find(id);
			Require(found is not null && found.RoomId == room, "No such local licence.");
			db.TableGameLicences.Remove(found);
			db.SaveChanges();
			Send("Licence revoked. Already funded hands will settle on their agreed terms.");
			return;
		}

		const string syntax = "Use game licence add <game> <table|here> <currency> <unit cap> <prog|always> [inviteonly] <keeper>, list, revoke <id>, audit or refund <key> confirm. The eligibility prog takes a character and stake per counter in base units and returns a boolean.";
		Require(verb == "add", syntax);
		var rules = ReadRules(input);
		var target = input.PopSpeech();
		var surface = target.EqualTo("here") ? null : _actor.TargetLocalItem(target);
		Require(target.EqualTo("here") || surface is not null && surface.Location == _actor.Location &&
		        surface.IsItemType<ITable>() && surface.ColocatedWith(_actor), "Choose a table in this room or here for ground play.");
		var currency = _actor.Gameworld.Currencies.GetByIdOrName(input.PopSpeech());
		Require(currency is not null, syntax);
		var cap = ReadMoney(currency, input.PopSpeech()) ?? 0;
		var eligibility = input.PopSpeech();
		long? progId = null;
		if (!eligibility.EqualTo("always"))
		{
			var prog = new ProgLookupFromBuilderInput(_actor, eligibility, ProgVariableTypes.Boolean,
				new[] { ProgVariableTypes.Character, ProgVariableTypes.Number }).LookupProg();
			if (prog is null) return;
			progId = prog.Id;
		}

		var privateTable = Match(input, "inviteonly");
		var keeper = input.SafeRemainingArgument.Trim();
		Require(keeper.All(c => char.IsLetterOrDigit(c) || " .,'-".Contains(c)) &&
		        new StakeTerms(1, currency.Id, cap, GameLedger.SmallestCoin(currency), keeper)
			        .Valid(rules.Rules.MaximumPlayers * rules.Rules.Allowance), syntax);
		var itemId = surface?.Id ?? 0;
		Require(!db.GamingOperations.Any(x => x.Enabled && x.SurfaceId == itemId),
			"Disable the unlicensed operation on this table first.");
		Require(!db.TableGameLicences.Any(x => x.RoomId == room && x.SurfaceId == itemId && x.RulesId == rules.Id),
			"Revoke the previous licence for this game and surface first.");
		var row = new Models.TableGameLicence
		{
			CurrencyId = currency.Id, MaximumUnit = cap, EligibilityProgId = progId, RoomId = room, SurfaceId = itemId,
			Keeper = keeper, RulesId = rules.Id, Revision = rules.RevisionNumber, InvitationOnly = privateTable
		};
		db.TableGameLicences.Add(row);
		db.SaveChanges();
		Send($"Gaming licence #{row.Id.ToString("0", _actor)} issued to {keeper.ColourName()} for {rules.Rules.Title.ColourName()}.");
	}
}
