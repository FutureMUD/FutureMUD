#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy.Employment;
using MudSharp.GameItems.Cards;
using MudSharp.Models;

namespace MudSharp.Commands.Modules;

internal sealed partial class CardCommand
{
	private const string OperationHelp = @"#3game operation list|new <name>|show <id>#0
#3game operation table <id> <table> <game> <currency> <unit cap> <law id>#0
#3game operation hours <id> <calendar> <opening hour> <closing hour>#0 - equal hours mean all day
#3game operation keeper <id> <PC here|any>#0
#3game operation house <id> <security site> <fee>#0 - use the unit cap as the fixed stake and take a fee per guest
#3game operation circle <id>#0 - restore the participating keeper and remove the fee
#3game operation property <id> <property id|none>#0 - require the leaseholder or, while unleased, the owner
#3game operation qualify <id> <prog|none>#0 - boolean (keeper, stake per counter)
#3game operation admit <id> <prog|none>#0 - boolean for everyone (character, stake per counter[, player count])
#3game operation npcs <id> on|off#0 - invited guests also need a willing GamePlayer profile
#3game operation enable|disable <id>#0
#3game operation audit <id>#0 - most recent funded rounds
Use a separate operation for each game. Disable before editing. A house requires a staffed site and a keeper outside the game. Existing hands keep their terms.";

	private void Operations(StringStack input)
	{
		Require(_actor.IsAdministrator(), "Only staff can configure unlicensed games.");
		var verb = Word(input);
		if (verb is "" or "help")
		{
			Send(OperationHelp.SubstituteANSIColour());
			return;
		}

		using var scope = FMDB.BeginIndependentScope(requireWrites: true);
		using var database = new FMDB();
		var db = FMDB.Context;
		var operations = db.GamingOperations;
		string N(long? number) => number?.ToString("0", _actor).ColourValue() ?? "none";
		if (verb == "list")
		{
			End(input);
			var entries = operations.AsNoTracking().OrderBy(x => x.Id).ToList();
			Send(entries.Count == 0 ? "No operations configured." : entries.Select(x =>
				$"#{N(x.Id)} {x.Name.ColourName()} enabled {x.Enabled.ToColouredString()}, room {N(x.RoomId)}, table {N(x.SurfaceId)}").ListToLines());
			return;
		}

		if (verb == "new")
		{
			var name = VenueText(input, 160);
			Require(!operations.Any(x => x.Name == name), "That name is in use.");
			var created = new GamingOperation { Name = name };
			operations.Add(created);
			db.SaveChanges();
			Send($"You create disabled operation #{N(created.Id)}. Use {"game operation help".ColourCommand()} to configure it.");
			return;
		}

		Require(long.TryParse(input.PopSpeech(), out var id), "Which operation? Use game operation list.");
		var op = operations.Find(id);
		Require(op is not null, "No such operation.");
		if (verb == "show")
		{
			End(input);
			Send($"Operation #{N(op.Id)} {op.Name.ColourName()} v{N(op.Version)}, enabled {op.Enabled.ToColouredString()}\n" +
			     $"Room {N(op.RoomId)}, furniture {N(op.SurfaceId)}, rules {N(op.RulesId)}r{N(op.Revision)}, law {N(op.LawId)}\n" +
			     $"Currency {N(op.CurrencyId)}, unit cap {op.MaximumUnit.ToString("G29", _actor).ColourValue()} base units\n" +
			     $"Calendar {N(op.CalendarId)}, hours {op.Opens.ToString("00", _actor)}:00 to {op.Closes.ToString("00", _actor)}:00, open now {GamingOperations.OnSchedule(op, _actor.Gameworld).ToColouredString()}\n" +
			     $"Keeper {(op.KeeperId is null ? op.Professional ? "on duty" : "any eligible PC" : N(op.KeeperId))}, property {N(op.PropertyId)}, NPC guests {op.AllowNpcs.ToColouredString()}\n" +
			     $"Professional {op.Professional.ToColouredString()}, security site {N(op.SecuritySiteId)}, fee per guest {op.HouseFee.ToString("G29", _actor).ColourValue()} base units\n" +
			     $"Keeper prog {N(op.KeeperProgId)}, admission prog {N(op.AdmissionProgId)}. Invitations required.");
			return;
		}

		if (verb == "audit")
		{
			End(input);
			var rounds = db.GamingRounds.AsNoTracking().Where(x => x.OperationId == id)
				.OrderByDescending(x => x.FundedAt).Take(25).ToList();
			Send(rounds.Count == 0 ? "No funded rounds." : rounds.Select(x =>
				$"{x.RoundKey} {x.Title.ColourName()} v{N(x.OperationVersion)} at {x.GameTime}, keeper #{N(x.KeeperId)}, " +
			$"law #{N(x.LawId)}, table #{N(x.SurfaceId)}, pieces {x.Equipment}" +
			(x.HouseEarnings is { } earned ? $", earned {earned.ToString("G29", _actor)} base units" : "")).ListToLines());
			return;
		}

		Require(!op.Enabled || verb == "disable", "Disable the operation before editing it.");
		switch (verb)
		{
			case "table":
				var table = _actor.TargetLocalItem(input.PopSpeech());
				Require(table is not null && table.IsItemType<ITable>() && table.Location == _actor.Location &&
				        _actor.ColocatedWith(table) && !CardSession.IsSurface(table) && !GamingOperations.Reserved(db, table.Id),
					"Choose an unused table here without a licence, booking or venue.");
				var rules = ReadRules(input);
				Require(!operations.Any(x => x.Id != id && x.RulesId == rules.Id && x.SurfaceId == table.Id),
					"That combination is already configured. Edit the existing operation.");
				var currency = _actor.Gameworld.Currencies.GetByIdOrName(input.PopSpeech());
				Require(currency is not null, "Which currency?");
				var cap = ReadMoney(currency, input.PopSpeech()) ?? 0;
				Require(StakeTerms.ValidAmount(cap, GameLedger.SmallestCoin(currency),
					rules.Rules.MaximumPlayers * rules.Rules.Allowance), "Supply a valid unit cap in that currency.");
				Require(long.TryParse(input.PopSpeech(), out var law) && GamingOperations.LocalLaw(_actor, law) is not null,
					"Choose a manual Gambling law in force here.");
				op.RoomId = _actor.Location.Id;
				op.SurfaceId = table.Id;
				op.RulesId = rules.Id;
				op.Revision = rules.RevisionNumber;
				op.CurrencyId = currency.Id;
				op.MaximumUnit = cap;
				op.LawId = law;
				break;
			case "hours":
				var calendar = _actor.Gameworld.Calendars.GetByIdOrName(input.PopSpeech());
				var opening = input.PopSpeech();
				var closing = input.PopSpeech();
				if (calendar is null || !int.TryParse(opening, out var opens) || !int.TryParse(closing, out var closes) ||
				    opens < 0 || closes < 0 || opens >= calendar.FeedClock.HoursPerDay || closes >= calendar.FeedClock.HoursPerDay)
				{
					throw new InvalidMove("Choose a calendar and two valid hours.");
				}
				op.CalendarId = calendar.Id;
				op.Opens = opens;
				op.Closes = closes;
				break;
			case "keeper":
				if (Match(input, "any"))
				{
					op.KeeperId = null;
					break;
				}
				var keeper = _actor.TargetActor(input.PopSpeech());
				Require(keeper is not null && (op.Professional || keeper.IsPlayerCharacter) && GameLedger.Identity(keeper) > 0,
					"Choose an eligible keeper here or any. Only houses may employ NPC keepers.");
				op.KeeperId = GameLedger.Identity(keeper);
				break;
			case "house":
				Require(long.TryParse(input.PopSpeech(), out var facilityId) && db.SecuritySites.Any(x => x.Id == facilityId),
					"Which security site?");
				var money = _actor.Gameworld.Currencies.Get(op.CurrencyId ?? 0);
				Require(money is not null, "Configure the table and currency first.");
				var fee = ReadMoney(money, input.PopSpeech()) ?? 0;
				Require(StakeTerms.ValidAmount(fee, GameLedger.SmallestCoin(money), 1),
					"Choose a positive whole-coin fee in the table currency.");
				op.Professional = true;
				op.SecuritySiteId = facilityId;
				op.HouseFee = fee;
				op.KeeperId = null;
				break;
			case "circle":
				op.Professional = false;
				op.SecuritySiteId = null;
				op.HouseFee = 0;
				op.KeeperId = null;
				break;
			case "property":
				if (Match(input, "none"))
				{
					op.PropertyId = null;
					break;
				}
				Require(long.TryParse(input.PopSpeech(), out var property) &&
				        _actor.Gameworld.Properties.Get(property)?.PropertyLocations.Any(x => x.Id == op.RoomId) == true,
					"Supply a property containing the configured table.");
				op.PropertyId = property;
				break;
			case "qualify":
			case "admit":
				long? progId = null;
				if (!Match(input, "none"))
				{
					List<ProgVariableTypes[]> signatures = [[ProgVariableTypes.Character, ProgVariableTypes.Number]];
					if (verb == "admit")
					{
						signatures.Add([ProgVariableTypes.Character, ProgVariableTypes.Number, ProgVariableTypes.Number]);
					}

					var prog = new ProgLookupFromBuilderInput(_actor, input.PopSpeech(), ProgVariableTypes.Boolean,
						signatures).LookupProg();
					if (prog is null) return;
					progId = prog.Id;
				}
				if (verb == "qualify") op.KeeperProgId = progId;
				else op.AdmissionProgId = progId;
				break;
			case "npcs":
				var option = Word(input);
				Require(option is "on" or "off", "Specify on or off.");
				op.AllowNpcs = option == "on";
				break;
			case "enable":
				Require(!op.Professional || FacilitySecurity.For(_actor.Gameworld).CanOperate(op),
					"Enable a matching site with an active employer, supervision and a valid fee first.");
				Require(!operations.Any(x => x.Enabled && x.Id != id && x.SurfaceId == op.SurfaceId &&
					(x.Professional != op.Professional || x.SecuritySiteId != op.SecuritySiteId)),
					"Another operation reserves this table for a different site or type of game.");
				Require(op.SurfaceId is > 0 && op.RoomId == _actor.Location.Id &&
				        _actor.Location.LayerGameItems(_actor.RoomLayer).Any(x => x.Id == op.SurfaceId &&
					        x.IsItemType<ITable>() && _actor.ColocatedWith(x) && !CardSession.IsSurface(x)) &&
				        !GamingOperations.Reserved(db, op.SurfaceId.Value) && GamingOperations.CurrentRule(_actor.Gameworld, op) &&
				        op.LawId is > 0 && GamingOperations.LocalLaw(_actor, op.LawId.Value) is not null &&
				        op.MaximumUnit > 0 && op.CurrencyId is > 0 && _actor.Gameworld.Currencies.Get(op.CurrencyId.Value) is not null &&
				        op.CalendarId is > 0 && _actor.Gameworld.Calendars.Get(op.CalendarId.Value) is not null &&
				        (op.PropertyId is null || _actor.Gameworld.Properties.Get(op.PropertyId.Value)?.PropertyLocations.Contains(_actor.Location) == true),
					"Stand by the idle table and check the rules, property, currency, hours, law and conflicts first.");
				op.Enabled = true;
				break;
			case "disable":
				op.Enabled = false;
				break;
			default:
				throw new InvalidMove(OperationHelp.SubstituteANSIColour());
		}

		End(input);
		op.Version++;
		db.SaveChanges();
		Send($"You update {op.Name.ColourName()}. Enabled {op.Enabled.ToColouredString()}. Earlier offers must be renewed.");
	}
}
