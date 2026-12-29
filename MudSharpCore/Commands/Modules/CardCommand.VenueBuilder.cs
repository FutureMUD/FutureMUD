#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.GameItems.Cards;
using MudSharp.Models;

namespace MudSharp.Commands.Modules;

internal sealed partial class CardCommand
{
	private const string VenueHelp = @"#3game venue list|new <name>|show <id>#0
#3game venue hours <id> <calendar> <opening hour> <closing hour>#0 - use equal hours for all day
#3game venue keeper <id> <person here>#0
#3game venue work <id> <shop> <job listing id|none> <fee|off>#0 - shop-funded PC bookings
#3game venue lesson <id> <prompt>#0
#3game venue hook <id> <prog|none>#0 - void (host, guest, public action)
#3game venue table <id> <furniture> <lesson|public|private> <label>#0
#3game venue games <id> <furniture> <game ...|all>#0
#3game venue regular <id> <furniture> <person here|none> [scheduled]#0
#3game venue sponsors <id> <furniture> <clan|none> [regular]#0
#3game venue minimum <id> <furniture> <base units>#0
#3game venue remove <id> <furniture>#0
#3game venue enable|disable <id>#0
#3game venue audit <id>#0 - inspect active assignments and uncollected fees
#3game venue release <id> <booking key> confirm#0 - return an unearned booking to the house
New venues start disabled. Use game licence separately for money. A lesson table always uses practice counters.";

	private static string VenueText(StringStack input, int length)
	{
		var name = input.SafeRemainingArgument.Trim();
		while (!input.IsFinished) input.PopSpeech();
		Require(name.Length > 0 && name.Length <= length && !name.Any(char.IsControl) &&
		        name.All(x => x is not ('#' or '$')), "Supply plain text of an appropriate length.");
		return name;
	}

	private void Venues(StringStack input)
	{
		Require(_actor.IsAdministrator(), "Only staff may configure an establishment.");
		var action = Word(input);
		if (action is "" or "help")
		{
			Send(VenueHelp.SubstituteANSIColour());
			return;
		}

		using var scope = FMDB.BeginIndependentScope(requireWrites: true);
		using var database = new FMDB();
		var db = FMDB.Context;
		if (action == "list")
		{
			End(input);
			var list = db.GamingVenues.AsNoTracking().OrderBy(x => x.Name).ToList();
			Send(list.Count == 0 ? "There are no gaming establishments." :
				list.Select(x => $"#{x.Id.ToString("0", _actor)} {x.Name.ColourName()} enabled {x.Enabled.ToColouredString()}").ListToLines());
			return;
		}

		if (action == "new")
		{
			var name = VenueText(input, 160);
			Require(!db.GamingVenues.Any(x => x.Name == name), "There is already a venue by that name.");
			var row = new GamingVenue { Name = name };
			db.GamingVenues.Add(row);
			db.SaveChanges();
			Send($"Created disabled venue #{row.Id.ToString("0", _actor)}. Use game venue help to continue.");
			return;
		}

		Require(long.TryParse(input.PopSpeech(), out var id), "Use the number from game venue list.");
		var venue = db.GamingVenues.Include(x => x.Tables).ThenInclude(x => x.Games).SingleOrDefault(x => x.Id == id);
		Require(venue is not null, "There is no such venue.");
		if (action == "show")
		{
			string Reference(long? number) => number is { } value ? $"#{value.ToString("0", _actor)}" : "none";
			var output = new StringBuilder($"{venue.Name.ColourName()} - enabled {venue.Enabled.ToColouredString()}\n");
			output.AppendLine($"Keeper {Reference(venue.KeeperId)}, calendar {Reference(venue.CalendarId)}, hours {Hours(venue, _actor)}");
			output.AppendLine($"Shop {Reference(venue.ShopId)}, Job {Reference(venue.JobListingId)}, fee {venue.Fee.ToString("G29", _actor)}, hook {Reference(venue.HostProgId)}");
			output.AppendLine($"Lesson prompt - {venue.LessonPrompt}");
			foreach (var place in venue.Tables)
			{
				output.AppendLine($"{place.Label.ColourName()} in room {Reference(place.RoomId)}, surface {Reference(place.SurfaceId)}, {place.Service}, regular {Reference(place.RegularId)} " +
				                  $"(scheduled {place.ScheduledRegular.ToColouredString()}), sponsor clan {Reference(place.SponsorClanId)}, regular sponsors {place.RegularSponsors.ToColouredString()}, " +
				                  $"minimum {place.MinimumUnit.ToString("G29", _actor)}, games " +
				                  (place.Games.Count == 0 ? "all" : place.Games.Select(x => x.RulesId.ToString("0", _actor)).ListToString()));
			}

			Send(output.ToString().TrimEnd());
			return;
		}

		if (action == "audit")
		{
			var rows = db.GamingBookings.AsNoTracking().Where(x => x.VenueId == id &&
				(x.ActiveHostId != null || x.EarnedAt != null && x.CollectedAt == null && x.Fee > 0)).ToList();
			Send(rows.Count == 0 ? "No open assignments or fees." :
				rows.Select(x => $"{x.Id} at #{x.SurfaceId}, host #{x.HostId}, {(x.EarnedAt is null ? "active" : "earned")}, " +
				                 $"fee {x.Fee.ToString("G29", _actor)} in currency #{x.CurrencyId}").ListToLines());
			return;
		}

		if (action == "release")
		{
			var key = input.PopSpeech();
			var task = db.GamingBookings.AsNoTracking().SingleOrDefault(x => x.Id == key && x.VenueId == id);
			Require(task is not null && Match(input, "confirm") && input.IsFinished &&
			        GamingWork.Release(_actor.Gameworld, task), "Choose an active booking and confirm the release.");
			Send("The unfinished booking has been released.");
			return;
		}

		Require(!db.GamingBookings.Any(x => x.VenueId == id && x.ActiveHostId != null),
			"Finish or release the active hosting work before changing this establishment.");
		switch (action)
		{
			case "hours":
				var calendar = _actor.Gameworld.Calendars.GetByIdOrName(input.PopSpeech());
				var open = input.PopSpeech();
				var close = input.PopSpeech();
				if (calendar is null || !int.TryParse(open, out var opens) || !int.TryParse(close, out var closes) ||
				    opens < 0 || closes < 0 || opens >= calendar.FeedClock.HoursPerDay || closes >= calendar.FeedClock.HoursPerDay)
				{
					throw new InvalidMove("Choose a valid calendar and two hours on its clock.");
				}

				venue.CalendarId = calendar.Id;
				venue.Opens = opens;
				venue.Closes = closes;
				break;
			case "keeper":
				var keeper = _actor.TargetActor(input.PopSpeech());
				Require(keeper is not null && GameLedger.Identity(keeper) > 0, "Choose a keeper here.");
				venue.KeeperId = GameLedger.Identity(keeper);
				break;
			case "work":
				var shop = _actor.Gameworld.Shops.GetByIdOrName(input.PopSpeech());
				Require(shop is not null, "Choose a shop to employ the hosts.");
				var job = input.PopSpeech();
				var listing = _actor.Gameworld.JobListings.GetByIdOrName(job);
				Require(job.EqualTo("none") || listing is { IsArchived: false }, "Choose a current Job or none.");
				var fee = input.PopSpeech();
				var amount = fee.EqualTo("off") ? 0M : ReadMoney(shop.Currency, fee);
				Require(amount is >= 0 && amount <= 1_000_000_000M, "Supply the fee in the shop's currency or off.");
				shop.Currency.FindCoinsForAmount(amount.Value, out var exact);
				Require(exact || amount == 0, "Choose an amount payable in exact coins.");
				venue.ShopId = shop.Id;
				venue.JobListingId = job.EqualTo("none") ? null : listing!.Id;
				venue.Fee = amount.Value;
				break;
			case "hook":
				var name = input.PopSpeech();
				if (name.EqualTo("none"))
				{
					venue.HostProgId = null;
					break;
				}

				var prog = new ProgLookupFromBuilderInput(_actor, name, ProgVariableTypes.Void,
					new[] { ProgVariableTypes.Character, ProgVariableTypes.Character, ProgVariableTypes.Text }).LookupProg();
				if (prog is null) return;
				venue.HostProgId = prog.Id;
				break;
			case "lesson":
				venue.LessonPrompt = VenueText(input, 1000);
				break;
			case "enable":
			case "disable":
				Require(action == "disable" || venue.CalendarId is not null && venue.Tables.Count > 0,
					"Set hours and attach a table first.");
				venue.Enabled = action == "enable";
				break;
			default:
				ConfigureTable(db, venue, action, input);
				break;
		}

		End(input);
		db.SaveChanges();
		Send($"You update {venue.Name.ColourName()}. Use {($"game venue show {id}").ColourCommand()} to check the settings.");
	}

	private void ConfigureTable(FuturemudDatabaseContext db, GamingVenue venue, string action, StringStack input)
	{
		var item = _actor.TargetLocalItem(input.PopSpeech());
		Require(item is not null && item.Location == _actor.Location && item.IsItemType<ITable>() &&
		        _actor.ColocatedWith(item) && !CardSession.IsSurface(item), "Choose an unused table here. Use game venue help for syntax.");
		var table = venue.Tables.FirstOrDefault(x => x.SurfaceId == item.Id);
		if (action == "table")
		{
			Require(!db.GamingOperations.Any(x => x.Enabled && x.SurfaceId == item.Id),
				"Disable the unlicensed operation on this table first.");
			var kind = Word(input);
			Require(kind is GameVenues.Lesson or GameVenues.Private or GameVenues.Public, "Use lesson, private or public.");
			var label = VenueText(input, 80);
			var room = _actor.Location.Id;
			Require(!db.GamingTables.Any(x => x.SurfaceId == item.Id && x.VenueId != venue.Id ||
				x.RoomId == room && x.Label == label && x.SurfaceId != item.Id), "This furniture or label is already assigned.");
			if (table is null)
			{
				table = new GamingTable { SurfaceId = item.Id, Venue = venue };
				venue.Tables.Add(table);
			}

			table.RoomId = room;
			table.Service = kind;
			table.Label = label;
			return;
		}

		Require(table is not null, "That table has not been assigned to this venue.");
		switch (action)
		{
			case "remove":
				db.GamingTables.Remove(table);
				break;
			case "games":
				var ids = new HashSet<long>();
				if (!Match(input, "all"))
				{
					do
					{
						ids.Add(ReadRules(input).Id);
					} while (!input.IsFinished);
				}

				foreach (var prior in table.Games.Where(x => !ids.Remove(x.RulesId)).ToList())
				{
					table.Games.Remove(prior);
				}
				foreach (var rule in ids)
				{
					table.Games.Add(new GamingTableGame { RulesId = rule, Table = table });
				}
				break;
			case "minimum":
				Require(decimal.TryParse(input.PopSpeech(), System.Globalization.NumberStyles.AllowDecimalPoint,
					_actor, out var minimum) && minimum >= 0, "Supply a minimum in base currency units, or zero.");
				table.MinimumUnit = minimum;
				break;
			case "regular":
				var target = input.PopSpeech();
				var regular = _actor.TargetActor(target);
				Require(target.EqualTo("none") || regular is { IsPlayerCharacter: false }, "Choose a nearby NPC or none.");
				table.RegularId = target.EqualTo("none") ? null : GameLedger.Identity(regular!);
				table.ScheduledRegular = Match(input, "scheduled");
				break;
			case "sponsors":
				var key = input.PopSpeech();
				var clan = _actor.Gameworld.Clans.GetByIdOrName(key);
				Require(key.EqualTo("none") || clan is not null, "Choose a clan or none.");
				table.SponsorClanId = key.EqualTo("none") ? null : clan!.Id;
				table.RegularSponsors = Match(input, "regular");
				break;
			default:
				throw new InvalidMove("Use game venue help for setup commands.");
		}
	}
}
