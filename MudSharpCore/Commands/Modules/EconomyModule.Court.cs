#nullable enable
using System;
using System.Linq;
using System.Text;
using MudSharp.Character;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using MudSharp.GameItems;

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private const string CourtHelp = @"The court command records custody and orders at a configured civil court.

	#3court notices#0 - read public notices at the office or auction house
	#3court list#0 - list receipts available to an officer
	#3court show <receipt>#0 - view a receipt you may inspect
	#3court custody <crime-id> <item-id|held-item> <reason>#0 - receive an item at the office
	#3court attach <receipt> <crime> <reason>#0 - record another case's separate hold
	#3court return <receipt> <reason>#0 - order return to the recorded owner
	#3court restitute <receipt> <reason>#0 - order return to the identified victim
	#3court hold <receipt> <days> <reason>#0 - retain an exhibit for review
	#3court forfeit <receipt> own-gaming <reason>#0 - record the specific finding after conviction
	#3court object <receipt> <reason>#0 - lodge an objection at the office
	#3court resolve <receipt> <reason>#0 - resolve an objection
	#3court uphold <receipt> <content-ids|none> <reason>#0 - uphold an objector's claim to unmarked property
	#3court consign <receipt> <reserve>#0 - consign a cleared civic lot
	#3court recover <receipt>#0 - recover a withdrawn lot left at the auction house
	#3court collect <receipt>#0 - collect a return to you or your clan. A court clerk can send a deceased recipient’s goods to probate

Administrators may configure a court with #3court configure#0, appoint temporary officers with #3court appoint#0 and revoke an appointment with #3court revoke#0. Type #3court configure help#0 for details.";

	[PlayerCommand("Court", "court")]
	[RequiredCharacterState(CharacterState.Able)]
	[NoCombatCommand]
	[HelpInfo("court", CourtHelp, AutoHelp.HelpArgOrNoArg)]
	protected static void Court(ICharacter actor, string input)
	{
		var args = new StringStack(input.RemoveFirstWord());
		var action = args.PopForSwitch();
		if (action == "configure") { CourtConfigure(actor, args); return; }
		if (action == "appoint")
		{
			if (!long.TryParse(args.PopSpeech(), out var zoneId) || !long.TryParse(args.PopSpeech(), out var characterId))
			{ actor.OutputHandler.Send("Use court appoint <zone> <character> <role> <days> <reason>."); return; }
			var role = args.PopForSwitch();
			if (!int.TryParse(args.PopSpeech(), out var days))
			{ actor.OutputHandler.Send("Specify a period in game days."); return; }
			CourtService.Appoint(actor, zoneId, characterId, role, days, args.SafeRemainingArgument, out var result);
			actor.OutputHandler.Send(result);
			return;
		}
		if (action == "revoke")
		{
			if (!long.TryParse(args.PopSpeech(), out var id))
			{ actor.OutputHandler.Send("Use court revoke <appointment> <reason>."); return; }
			CourtService.Revoke(actor, id, args.SafeRemainingArgument, out var result);
			actor.OutputHandler.Send(result);
			return;
		}
		var offices = CourtService.Offices(actor.Gameworld);
		if (action == "notices")
		{
			var zones = offices.Where(x => actor.Location?.Id == x.OfficeRoomId ||
				CourtService.House(actor.Gameworld, x)?.AuctionHouseRoom.Id == actor.Location?.Id)
				.Select(x => x.ZoneId).ToHashSet();
			if (zones.Count == 0) { actor.OutputHandler.Send("There is no public court notice board here."); return; }
			var text = new StringBuilder("Public civic sale notices\n");
			foreach (var notice in CourtService.Exhibits(actor.Gameworld).Where(x =>
				         zones.Contains(x.ZoneId) && x.State is "Notice" or "Listed" or "Unsold" or "Objected")
			         .OrderBy(x => x.Id))
				text.AppendLine($"Exhibit #{notice.Id}  {notice.Description}  {(notice.State == "Objected" ? "Suspended" : notice.State)}" +
				                (notice.NoticeEnds is null ? "" : $"  Notice ends {notice.NoticeEnds}"));
			actor.OutputHandler.Send(text.ToString());
			return;
		}
		var local = offices.Where(x => actor.Location?.Id == x.OfficeRoomId || actor.Location?.Id == x.CourtRoomId).ToArray();
		if (local.Length == 0) { actor.OutputHandler.Send("There is no court desk here."); return; }
		if (action == "list")
		{
			var available = local.Where(x => CanReadCourt(actor, x)).Select(x => x.ZoneId).ToHashSet();
			if (available.Count == 0) { actor.OutputHandler.Send("You are not authorised to inspect the court's files."); return; }
			var rows = CourtService.Exhibits(actor.Gameworld).Where(x => available.Contains(x.ZoneId)).OrderBy(x => x.Id);
			var text = new StringBuilder("Court receipts\n");
			foreach (var row in rows) text.AppendLine($"#{row.Id}  {row.Description}  {row.State}");
			actor.OutputHandler.Send(text.ToString());
			return;
		}
		if (action == "custody")
		{
			if (!long.TryParse(args.PopSpeech(), out var crimeId))
			{ actor.OutputHandler.Send("Use court custody <crime> <item> <reason>."); return; }
			var crime = actor.Gameworld.Crimes.Get(crimeId);
			var office = local.FirstOrDefault(x => x.AuthorityId == crime?.LegalAuthority.Id &&
				actor.Location?.Id == x.OfficeRoomId && CourtService.CanUse(actor, x, "seize"));
			if (crime is null || office is null)
			{ actor.OutputHandler.Send("You cannot receive an exhibit for that case here."); return; }
			var target = args.PopSpeech();
			var item = long.TryParse(target.TrimStart('#'), out var itemId)
				? actor.Gameworld.TryGetItem(itemId, true) : actor.TargetHeldItem(target);
			if (item is null) { actor.OutputHandler.Send("You cannot find that exhibit."); return; }
			CourtService.Receive(actor, office, crime, item, args.SafeRemainingArgument, out var result);
			actor.OutputHandler.Send(result);
			return;
		}
		if (!long.TryParse(args.PopSpeech().TrimStart('#'), out var exhibitId))
		{ actor.OutputHandler.Send(CourtHelp.SubstituteANSIColour()); return; }
		var exhibit = CourtService.Exhibit(actor.Gameworld, exhibitId);
		var current = exhibit is null ? null : local.FirstOrDefault(x => x.ZoneId == exhibit.ZoneId);
		if (exhibit is null || current is null)
		{ actor.OutputHandler.Send("There is no such receipt at this court."); return; }
		if (action == "show")
		{
			var reader = CanReadCourt(actor, current);
			var identity = CharacterInstanceIdentityComparer.IdentityId(actor);
			if (!reader && !(exhibit.OwnerType == "Character" && exhibit.OwnerId == identity) &&
			    !(exhibit.RecipientType == "Character" && exhibit.RecipientId == identity))
			{ actor.OutputHandler.Send("You are not authorised to inspect that receipt."); return; }
			var text = new StringBuilder($"Exhibit #{exhibit.Id}  {exhibit.Description}\nState: {exhibit.State}\n");
			if (reader)
			{
				text.AppendLine($"Case #{exhibit.CrimeId}, item #{exhibit.ItemId}, quantity {exhibit.Quantity}, source room #{exhibit.SourceRoomId}");
				text.AppendLine($"Recorded owner {exhibit.OwnerType ?? "unknown"} #{exhibit.OwnerId?.ToString() ?? "unknown"}");
				if (exhibit.NoticeEnds is not null) text.AppendLine($"Notice ends {exhibit.NoticeEnds}");
				if (exhibit.ReviewAfter is not null) text.AppendLine($"Review after {exhibit.ReviewAfter}");
				foreach (var entry in exhibit.Entries) text.AppendLine($"{entry.Date}  #{entry.ActorId}  {entry.Action}  {entry.Reason}");
			}
			actor.OutputHandler.Send(text.ToString());
			return;
		}
		string resultMessage;
		switch (action)
		{
			case "attach":
				if (!long.TryParse(args.PopSpeech(), out var crimeId) || actor.Gameworld.Crimes.Get(crimeId) is not { } crime)
				{ actor.OutputHandler.Send("Specify a valid case number."); return; }
				CourtService.Attach(actor, exhibit, crime, args.SafeRemainingArgument, out resultMessage);
				break;
			case "uphold":
				var contentText = args.PopSpeech();
				var contentIds = Array.Empty<long>();
				if (!contentText.Equals("none", StringComparison.OrdinalIgnoreCase))
				{
					var tokens = contentText.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
					contentIds = new long[tokens.Length];
					if (tokens.Length == 0) { actor.OutputHandler.Send("Specify comma-separated content IDs or none."); return; }
					for (var i = 0; i < tokens.Length; i++)
						if (!long.TryParse(tokens[i].TrimStart('#'), out contentIds[i]) || contentIds[i] <= 0)
						{ actor.OutputHandler.Send("Specify comma-separated content IDs or none."); return; }
				}
				CourtService.Uphold(actor, exhibit, contentIds, args.SafeRemainingArgument, out resultMessage);
				break;
			case "object":
				CourtService.Object(actor, exhibit, args.SafeRemainingArgument, out resultMessage);
				break;
			case "collect":
				CourtService.Collect(actor, exhibit, out resultMessage);
				break;
			case "consign":
				if (args.IsFinished)
				{ actor.OutputHandler.Send("Specify a positive reserve in local currency."); return; }
				var zone = actor.Gameworld.EconomicZones.Get(current.ZoneId);
				if (zone is null || !zone.Currency.TryGetBaseCurrency(args.PopSpeech(), out var reserve))
				{ actor.OutputHandler.Send("Specify a positive reserve in local currency."); return; }
				CourtService.Consign(actor, exhibit, reserve, out resultMessage);
				break;
			case "recover":
				CourtService.Recover(actor, exhibit, out resultMessage);
				break;
			case "return":
			case "restitute":
			case "hold":
			case "forfeit":
			case "resolve":
				var holdDays = 0;
				if (action == "hold" && !int.TryParse(args.PopSpeech(), out holdDays))
				{ actor.OutputHandler.Send("Specify the number of game days before review."); return; }
				if (action == "forfeit" && !args.PopSpeech().Equals("own-gaming", StringComparison.OrdinalIgnoreCase))
				{ actor.OutputHandler.Send("Use court forfeit <receipt> own-gaming <reason> to record the finding."); return; }
				CourtService.Order(actor, exhibit, action, args.SafeRemainingArgument, holdDays, out resultMessage);
				break;
			default:
				actor.OutputHandler.Send(CourtHelp.SubstituteANSIColour());
				return;
		}
		actor.OutputHandler.Send(resultMessage);
	}

	private static bool CanReadCourt(ICharacter actor, CourtOffice office) =>
		CourtService.CanUse(actor, office, "clerk") || CourtService.CanUse(actor, office, "seize") ||
		CourtService.CanUse(actor, office, "consign") || CourtService.CanUse(actor, office, "judge");

	private static void CourtConfigure(ICharacter actor, StringStack args)
	{
		if (!actor.IsAdministrator()) { actor.OutputHandler.Send("Only administrators can configure courts."); return; }
		var first = args.PopForSwitch();
		if (first == "help" || string.IsNullOrWhiteSpace(first))
		{
			actor.OutputHandler.Send(@"#3court configure <zone> <authority> <house> <office-room> <court-room> <store-room> <treasury> <law> <notice-days>#0
#3court configure ids <zone> <seize|consign|clerk|judge|senior|protected|restricted|gamingtag|gamingproto> <id> ...#0
Use #3none#0 in place of the IDs to clear a list.".SubstituteANSIColour());
			return;
		}
		if (first == "ids")
		{
			if (!long.TryParse(args.PopSpeech(), out var zoneId))
			{ actor.OutputHandler.Send("Specify the zone."); return; }
			var category = args.PopForSwitch();
			var values = args.PopSpeechAll().ToArray();
			if (values.Length == 1 && values[0].Equals("none", StringComparison.OrdinalIgnoreCase)) values = [];
			else if (values.Length == 0) { actor.OutputHandler.Send("Specify IDs or none."); return; }
			var ids = new long[values.Length];
			for (var i = 0; i < values.Length; i++)
				if (!long.TryParse(values[i], out ids[i])) { actor.OutputHandler.Send("All IDs must be numbers."); return; }
			CourtService.ConfigureIds(actor, zoneId, category, ids, out var result);
			actor.OutputHandler.Send(result);
			return;
		}
		var parts = new[] { first }.Concat(args.PopSpeechAll()).ToArray();
		if (parts.Length != 9 || parts.Any(x => !long.TryParse(x, out _)))
		{ actor.OutputHandler.Send("Use court configure help for the setup syntax."); return; }
		var numbers = parts.Select(x => long.Parse(x)).ToArray();
		if (numbers[8] is < 1 or > 365) { actor.OutputHandler.Send("Notice must be between one and 365 game days."); return; }
		CourtService.Configure(actor, numbers[0], numbers[1], numbers[2], numbers[3], numbers[4],
			numbers[5], numbers[6], numbers[7], (int)numbers[8], out var message);
		actor.OutputHandler.Send(message);
	}
}
