#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.GameItems.Cards;
using MudSharp.Models;
using MudSharp.NPC.AI;

namespace MudSharp.Commands.Modules;

internal sealed partial class CardCommand
{
	private static GamingInvitation? Admission(ICharacter guest, GamingTable? place, PracticeGame? game)
	{
		Require(!FacilitySecurity.OnWatch(guest), "Finish your watch before taking a seat.");
		if (place is null)
		{
			return null;
		}

		Require(GameVenues.Permitted(place, guest.Location.Id, game?.Definition) &&
		        GameVenues.Furniture(guest, place) is not null, "The establishment does not offer that game at this table.");
		Require(GameVenues.RegularAvailable(guest, place), "That regular is not playing here at this hour.");
		if (place.Service != GameVenues.Private || !guest.IsPlayerCharacter)
		{
			return null;
		}

		return GameVenues.Invitation(guest, place) ??
		       throw new InvalidMove("A sponsor here must offer the guest a seat first. Try game request <regular>.");
	}

	private void CheckVenue(PracticeGame game, decimal? unit)
	{
		if (GameVenues.Refusal(_session, game, unit) is { } message)
		{
			throw new InvalidMove(message);
		}
	}

	private static string Hours(GamingVenue venue, IPerceiver viewer) => venue.Opens == venue.Closes
		? "all hours"
		: $"{venue.Opens.ToString("00", viewer)}:00 to {venue.Closes.ToString("00", viewer)}:00";

	private ICharacter? Regular(GamingTable table) =>
		_actor.Location.LayerCharacters(_actor.RoomLayer).FirstOrDefault(x =>
			GameLedger.Identity(x) == table.RegularId && _actor.ColocatedWith(x) && _actor.CanSee(x) &&
			GamePlayerAI.Active(x) is not null && GameVenues.RegularAvailable(x, table));

	// Do not print an unseen personal name or suggest a keyword that would address somebody else.
	private string RegularKey(ICharacter regular) => regular.GetKeywordsFor(_actor)
		.Where(key => key.Length > 0 && key.All(char.IsLetterOrDigit))
		.FirstOrDefault(key => _actor.TargetActor(key) == regular)?.ToLowerInvariant() ?? "<regular>";

	private static GamingTable SelectPlace(IEnumerable<GamingTable> choices, string key)
	{
		var matches = choices.Where(x => key.Length == 0 || x.Label.EqualTo(key) ||
			x.SurfaceId.ToString().EqualTo(key.TrimStart('#'))).Take(2).ToList();
		Require(matches.Count != 0, "There is no matching table here. Use game tables.");
		Require(matches.Count == 1, "Specify the table label or surface number from game tables.");
		return matches[0];
	}

	private void Sponsor(string action, StringStack input)
	{
		var other = _actor.TargetActor(input.PopSpeech());
		Require(other is not null && other != _actor && _actor.ColocatedWith(other) && _actor.CanSee(other) &&
		        other.CanSee(_actor) && other.State.IsAble(), "Choose someone else present here.");
		var asking = action == "request";
		var sponsor = asking ? other : _actor;
		var guest = asking ? _actor : other;
		var table = SelectPlace(GameVenues.Nearby(_actor).Where(x => x.Service == GameVenues.Private &&
			(!asking || x.RegularSponsors && x.RegularId == GameLedger.Identity(other))), input.SafeRemainingArgument);
		Require(guest.IsPlayerCharacter && GameVenues.Furniture(other, table) is not null &&
		        GameVenues.CanSponsor(sponsor, table), "Only an authorised sponsor here can offer a guest a seat.");
		if (asking)
		{
			Require(GamePlayerAI.Active(other) is { } ai && Catalogue().Any(x =>
				GameVenues.Permitted(table, table.RoomId, x.Id) &&
				ai.Accepts(other, _actor, new PracticeGame(x.Id, x.RevisionNumber, x.Rules))),
				"They are not offering invitations at present.");
		}

		GameVenues.Invite(guest, table, sponsor);
		if (!asking)
		{
			Send($"You offer {other.HowSeen(_actor)} a seat at {table.Label.ColourName()}.");
		}
	}

	private void ShowGamingTables(StringStack input)
	{
		End(input);
		var places = GameVenues.Nearby(_actor);
		Require(places.Count > 0, "No gaming tables are advertised here. Use game list for games you can arrange yourself.");
		var games = Catalogue().ToList();
		var output = new StringBuilder();
		using var db = new FMDB();
		var room = _actor.Location.Id;
		var licences = FMDB.Context.TableGameLicences.AsNoTracking().Where(x => x.RoomId == room).ToList();
		foreach (var table in places)
		{
			var shift = GamingShift.Current(_actor.Gameworld, table.Venue);
			var regular = Regular(table);
			var surface = GameVenues.Furniture(_actor, table)!;
			var allowed = games.Where(g => GameVenues.Permitted(table, room, g.Id)).ToList();
			output.AppendLine($"{table.Venue.Name.ColourName()} - {table.Label.ColourName()} #{table.SurfaceId.ToString("0", _actor)} ({surface.HowSeen(_actor)})");
			output.AppendLine($"  {allowed.Select(x => x.Rules.Title.ColourName()).ListToString()}. Practice is free.");
			if (table.Service == GameVenues.Private && GameVenues.Invitation(_actor, table) is null)
			{
				output.AppendLine("  By invitation only. " + (regular is not null && table.RegularSponsors
					? $"Ask {regular.HowSeen(_actor)} with {("game request " + RegularKey(regular)).ColourCommand()}."
					: "Ask a sponsor here to offer you a seat."));
			}
			else if (CardSession.IsSurface(surface))
			{
				output.AppendLine("  In use. Try game watch <table> for public play.");
			}
			else if (regular is not null && GamePlayerAI.Active(regular) is { } ai && CanMeet(regular) &&
			         allowed.Where(g => ai.Profile.Allows(g.Id))
				         .OrderBy(g => Array.IndexOf(ai.Profile.Games, g.Id))
				         .ThenBy(g => g.Rules.MaximumPlayers)
				         .FirstOrDefault(g => Equipment(regular, g.Rules) is not null) is { } offered)
			{
				output.AppendLine($"  {regular.HowSeen(_actor, true)} has the pieces. Try {($"game challenge {RegularKey(regular)} {Keyword(offered.Rules.Title)}").ColourCommand()}.");
			}
			else
			{
				output.AppendLine("  Bring the right pieces to start a game here.");
			}

			if (table.Service == GameVenues.Lesson)
			{
				output.AppendLine("  Teaching table. Counters only.");
			}
			else
			{
				foreach (var licence in licences.Where(x => x.SurfaceId == table.SurfaceId))
				{
					var rules = allowed.Find(g => g.Id == licence.RulesId && g.RevisionNumber == licence.Revision);
					if (rules is null || _actor.Gameworld.Currencies.Get(licence.CurrencyId) is not { } currency) continue;
					var cap = currency.Describe(licence.MaximumUnit, CurrencyDescriptionPatternType.ShortDecimal);
					output.AppendLine($"  {rules.Rules.Title} - {(shift.Open ? "licensed hours" : "closed for coin")} {Hours(table.Venue, _actor)}, " +
					                  $"{(table.MinimumUnit == licence.MaximumUnit ? "" : "up to ")}{cap.ColourValue()} per counter.");
				}
			}
		}

		if (places.Any(x => x.Venue.ShopId is not null))
		{
			output.AppendLine("Use game host offers for hosting work.");
		}

		Send(output.ToString().TrimEnd());
	}
}
