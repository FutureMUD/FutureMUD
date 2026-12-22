using MudSharp.Character.Name;
using MudSharp.Commands.Helpers;
using MudSharp.Construction;
using MudSharp.Community;
using MudSharp.Economy;
using MudSharp.Economy.Banking;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Payment;
using MudSharp.Economy.Property;
using MudSharp.GameItems;
using MudSharp.GameItems.Prototypes;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;
using TimeSpanParserUtil;
using NativeBody = MudSharp.Body.Implementations.Body;

namespace MudSharp.Commands.Modules;

internal partial class PropertyModule
{
	public const string RoomRentHelp =
		@"The roomrent command manages short-term hotel-style room rentals inside properties.

Guest commands:

	#3roomrent list [property]#0 - lists hotel rooms available to rent
	#3roomrent rent <property> <room> <duration> [bankcode:account]#0 - rents a hotel room
	#3roomrent checkout [property] [room]#0 - ends your stay and returns your deposit balance
	#3roomrent claim [property]#0 - collects pending guest keys at the hotel, refunds and held lost property
	#3roomrent pay <property> [amount] [bankcode:account]#0 - pays an outstanding hotel balance

Hotel managers standing at their hotel property can use #3roomrent help#0 to see hotel management, employment, task, finance, and scheduled-rule commands.
Use #3roomrent tasks actions#0 and #3roomrent tasks conditions#0 for the full task action and condition catalogues when you have access.";

	public const string RoomRentManagerHelp =
		@"The roomrent command manages short-term hotel-style room rentals inside properties.

Guest commands:

	#3roomrent list [property]#0 - lists hotel rooms available to rent
	#3roomrent rent <property> <room> <duration> [bankcode:account]#0 - rents a hotel room
	#3roomrent checkout [property] [room]#0 - ends your stay and returns your deposit balance
	#3roomrent claim [property]#0 - collects pending guest keys at the hotel, refunds and held lost property
	#3roomrent pay <property> [amount] [bankcode:account]#0 - pays an outstanding hotel balance

Hotel manager commands:

	#3roomrent show <property>#0 - shows hotel setup and room state
	#3roomrent request <property>#0 - requests hotel approval from the economic zone
	#3roomrent surrender <property>#0 - surrenders hotel approval
	#3roomrent bank <property> <bankcode:account|none>#0 - sets the hotel bank account
	#3roomrent deposit <property> <amount>#0 - deposits held cash into the hotel cash balance
	#3roomrent withdraw <property> <amount>#0 - withdraws from the hotel cash balance and bank fallback
	#3roomrent expense <property> <amount> <bankcode:account> <reason>#0 - pays and records an eligible expense
	#3roomrent ledger <property> [count]#0 - reviews hotel cash ledger entries
	#3roomrent prog <property> <prog|none>#0 - sets who may rent rooms
	#3roomrent retention <property> <timespan>#0 - sets lost property retention
	#3roomrent taxes <property>#0 - pays outstanding hotel rental and profit taxes
	#3roomrent ban <property> <character>#0 - bans a patron
	#3roomrent unban <property> <character>#0 - removes a patron ban
	#3roomrent room list <property>#0 - lists hotel rooms
	#3roomrent room add <property> <price/day> <deposit> <min> <max>#0 - adds the current room as a hotel room
	#3roomrent room remove <property> <room>#0 - removes a hotel room
	#3roomrent room price <property> <room> <price/day>#0 - changes room price
	#3roomrent room deposit <property> <room> <deposit>#0 - changes security deposit
	#3roomrent room length <property> <room> <min> <max>#0 - changes min/max duration
	#3roomrent room name <property> <room> <name>#0 - renames a hotel room
	#3roomrent room listed <property> <room>#0 - toggles whether a room is listed
	#3roomrent key add <property> <room> <keyname>#0 - assigns an existing property key to a hotel room
	#3roomrent key remove <property> <room> <keyname>#0 - removes a key from a hotel room
	#3roomrent furnish list <property> <room>#0 - lists furnishings
	#3roomrent furnish add <property> <room> <item> [value]#0 - marks an item as furnishing
	#3roomrent furnish remove <property> <room> <item>#0 - removes a furnishing marker
	#3roomrent lost list <property>#0 - lists lost property
	#3roomrent lost extend <property> <#> <timespan>#0 - extends lost property retention
	#3roomrent lost release <property> <#>#0 - removes a bundle from lost property

Hotel employment records:

	#3roomrent status#0 - shows employment status for the current hotel
	#3roomrent contracts#0 - lists employment contracts
	#3roomrent contracts delegate <##> show|grant|revoke|set ...#0 - views or changes delegated authority
	#3roomrent openings#0 - lists employment openings
	#3roomrent openings create <role> <hourly rate> [positions]#0 - creates an NPC-facing opening
	#3roomrent applications#0 - lists employment applications
	#3roomrent applications accept|reject <##> [reason]#0 - accepts or rejects an application
	#3roomrent payroll#0 - lists wage payables and overdue days
	#3roomrent payroll run|settle|claim ...#0 - accrues, settles, or claims employment wage payables

Hotel employment tasks:

	#3roomrent tasks#0 - lists scheduled rules and active tasks
	#3roomrent tasks show <##|name>#0 - shows an active task with its step details
	#3roomrent tasks diagnose#0 - explains why active employees can or cannot claim tasks
	#3roomrent tasks approval show|revoke|replace|reconcile ...#0 - inspects or explicitly recovers task approvals
	#3roomrent tasks retry|requeue <task> <reason>#0 - explicitly requeues eligible work after recovery holds are resolved
	#3roomrent tasks cancel <##|name> [reason]#0 - cancels an active task
	#3roomrent tasks create <name> <action> [then <action> ...]#0 - creates and finalises a task in one command
	#3roomrent tasks draft new|show|rename|remove|discard|finalise ...#0 - drafts and finalises active tasks
	#3roomrent tasks step <action syntax>#0 - adds a catalogue action to your active-task draft
	#3roomrent tasks actions [all|category|action]#0 - lists task action catalogue entries, status, and syntax

Hotel scheduled rules:

	#3roomrent tasks rule show <##|name>#0 - shows a scheduled rule with conditions and planned steps
	#3roomrent tasks rule create <name> cooldown <timespan> when <condition> [and <condition> ...] do <action> [then <action> ...]#0 - creates a scheduled rule
	#3roomrent tasks rule draft new|copy|show|key|cooldown|removecondition|removestep|discard|finalise ...#0 - drafts and finalises scheduled rules
	#3roomrent tasks rule condition <condition>#0 - adds a condition to your scheduled-rule draft
	#3roomrent tasks rule step <action syntax>#0 - adds an action to your scheduled-rule draft
	#3roomrent tasks rule diagnose|evaluate|pause|resume|cancel <##|name|all> [manual <key>]#0 - diagnoses, manually evaluates, pauses, resumes, or cancels scheduled rules
	#3roomrent tasks conditions [all|category|condition]#0 - lists scheduled-rule condition syntax and authority

Hotel employment communication and audit:

	#3roomrent goals#0 - lists and manages manager goals
	#3roomrent register#0 - shows employment register entries
	#3roomrent employmentledger|empledger#0 - shows employment ledger entries
	#3roomrent board [read <##>|write <title>]#0 - uses the staff board

Use #3roomrent tasks actions#0 and #3roomrent tasks conditions#0 for the full action and condition catalogues.

Economic zone manager commands:

	#3roomrent approve <property>#0 - approves a requested hotel license";

	[RequiredCharacterState(CharacterState.Conscious)]
	[NoCombatCommand]
	[NoHideCommand]
	[PlayerCommand("RoomRent", "roomrent")]
	[HelpInfo("roomrent", RoomRentHelp, AutoHelp.HelpArg, RoomRentManagerHelp)]
	[ConditionalHelpInfo(nameof(CanSeeRoomRentManagerHelp), RoomRentManagerHelp)]
	[CustomModuleName("Economy")]
	protected static void RoomRent(ICharacter actor, string command)
	{
		var ss = new StringStack(command.RemoveFirstWord());
		var subcommand = ss.PopForSwitch();
		switch (subcommand)
		{
			case "list":
				RoomRentList(actor, ss);
				return;
			case "rent":
				RoomRentRent(actor, ss);
				return;
			case "checkout":
			case "check-out":
				RoomRentCheckout(actor, ss);
				return;
			case "claim":
				RoomRentClaim(actor, ss);
				return;
			case "pay":
				RoomRentPay(actor, ss);
				return;
			case "show":
				RoomRentShow(actor, ss);
				return;
			case "request":
				RoomRentRequest(actor, ss);
				return;
			case "surrender":
				RoomRentSurrender(actor, ss);
				return;
			case "approve":
				RoomRentApprove(actor, ss);
				return;
			case "bank":
				RoomRentBank(actor, ss);
				return;
			case "deposit":
				RoomRentDeposit(actor, ss);
				return;
			case "withdraw":
				RoomRentWithdraw(actor, ss);
				return;
			case "expense":
				RoomRentExpense(actor, ss);
				return;
			case "ledger":
				RoomRentLedger(actor, ss);
				return;
			case "prog":
				RoomRentProg(actor, ss);
				return;
			case "retention":
			case "lostretention":
				RoomRentRetention(actor, ss);
				return;
			case "tax":
			case "taxes":
				RoomRentTaxes(actor, ss);
				return;
			case "ban":
				RoomRentBan(actor, ss, true);
				return;
			case "unban":
			case "pardon":
				RoomRentBan(actor, ss, false);
				return;
			case "room":
				RoomRentRoom(actor, ss);
				return;
			case "key":
			case "keys":
				RoomRentKey(actor, ss);
				return;
			case "furnish":
			case "furnishing":
			case "furnishings":
				RoomRentFurnish(actor, ss);
				return;
			case "lost":
			case "lostproperty":
				RoomRentLost(actor, ss);
				return;
			default:
				if (EmploymentCommandService.IsEmploymentShortcut(subcommand))
				{
					var property = CurrentProperty(actor);
					new EmploymentCommandService().TryExecuteShortcut(actor, property?.Hotel, "hotel", subcommand, ss);
					return;
				}

				actor.OutputHandler.Send(RoomRentHelpFor(actor).SubstituteANSIColour());
				return;
		}
	}

	private static string RoomRentHelpFor(ICharacter actor)
	{
		return actor.IsAdministrator() || CanSeeRoomRentManagerHelp(actor) ? RoomRentManagerHelp : RoomRentHelp;
	}

	private static bool CanSeeRoomRentManagerHelp(ICharacter actor)
	{
		if (actor.Gameworld is null || actor.Location is null)
		{
			return false;
		}

		return EmploymentCommandService.CanViewManagerAliasHelp(actor, CurrentProperty(actor)?.Hotel);
	}

	private static IProperty CurrentProperty(ICharacter actor)
	{
		return actor.Gameworld.Properties.FirstOrDefault(x => x.PropertyLocations.Contains(actor.Location));
	}

	private static IProperty FindRoomRentProperty(ICharacter actor, StringStack ss, IEnumerable<IProperty> source,
		string prompt, string failure)
	{
		var properties = source.ToList();
		if (ss.IsFinished)
		{
			var current = CurrentProperty(actor);
			if (current != null && properties.Contains(current))
			{
				return current;
			}

			actor.OutputHandler.Send(prompt);
			return null;
		}

		var text = ss.PopSpeech();
		if (text.EqualTo("here"))
		{
			var current = CurrentProperty(actor);
			if (current != null && properties.Contains(current))
			{
				return current;
			}

			actor.OutputHandler.Send(failure);
			return null;
		}

		var property = properties.GetFromItemListByKeywordIncludingNames(text, actor);
		if (property == null)
		{
			actor.OutputHandler.Send(failure);
			return null;
		}

		return property;
	}

	private static IProperty FindOwnedHotelProperty(ICharacter actor, StringStack ss, string action)
	{
		return FindRoomRentProperty(actor, ss,
			actor.Gameworld.Properties.Where(x => x.IsAuthorisedOwner(actor)),
			$"Which property do you want to {action}? You can use {"here".ColourCommand()} if you are standing inside it.",
			"You do not manage such a property.");
	}

	private static IHotelRoom FindHotelRoom(ICharacter actor, IProperty property, StringStack ss, string action)
	{
		if (ss.IsFinished)
		{
			var currentRoom = property.HotelRoomForRoom(actor.Location);
			if (currentRoom != null)
			{
				return currentRoom;
			}

			actor.OutputHandler.Send($"Which hotel room do you want to {action}?");
			return null;
		}

		var text = ss.PopSpeech();
		if (text.EqualTo("here"))
		{
			var currentRoom = property.HotelRoomForRoom(actor.Location);
			if (currentRoom != null)
			{
				return currentRoom;
			}

			actor.OutputHandler.Send("Your current location is not a configured room for that hotel.");
			return null;
		}

		var room = property.HotelRooms.GetFromItemListByKeyword(text, actor) ??
				   property.HotelRooms.FirstOrDefault(x => x.Name.EqualTo(text));
		if (room == null)
		{
			actor.OutputHandler.Send($"The {property.Name.ColourName()} hotel does not have such a room.");
			return null;
		}

		return room;
	}

	private static ICharacter GetCharacterByIdOrName(ICharacter actor, string text)
	{
		if (long.TryParse(text, out var value))
		{
			return actor.Gameworld.TryGetCharacter(value, true);
		}

		return actor.TargetActor(text) ?? actor.Gameworld.Characters.GetByPersonalName(text);
	}

	private static bool CanManageEconomicZone(ICharacter actor, IEconomicZone zone)
	{
		return actor.IsAdministrator() ||
			   (zone.ControllingClan != null && actor.ClanMemberships.Any(x =>
				   x.Clan == zone.ControllingClan &&
				   x.NetPrivileges.HasFlag(ClanPrivilegeType.CanManageEconomicZones)));
	}

	private static string HotelRoomAvailability(IHotelRoom room)
	{
		return room.ActiveRental == null
			? "Now"
			: room.ActiveRental.EndTime.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short);
	}

	private static void RoomRentList(ICharacter actor, StringStack ss)
	{
		var properties = actor.Gameworld.Properties
							  .Where(x => x.IsApprovedHotel && x.HotelRooms.Any(y => y.Listed))
							  .ToList();
		if (!ss.IsFinished)
		{
			var property = FindRoomRentProperty(actor, ss, properties,
				"Which hotel property do you want to list rooms for?",
				"There is no such approved hotel.");
			if (property == null)
			{
				return;
			}

			properties = new List<IProperty> { property };
		}

		var rows = properties
				   .SelectMany(property => property.HotelRooms
					   .Where(room => room.Listed)
					   .Select(room => new List<string>
					   {
						   property.Name,
						   room.Name,
						   property.EconomicZone.Currency.Describe(room.PricePerDay, CurrencyDescriptionPatternType.Short),
						   property.EconomicZone.Currency.Describe(room.SecurityDeposit, CurrencyDescriptionPatternType.Short),
						   $"{room.MinimumDuration.Describe(actor)} to {room.MaximumDuration.Describe(actor)}",
						   HotelRoomAvailability(room)
					   }))
				   .ToList();

		if (!rows.Any())
		{
			actor.OutputHandler.Send("There are no hotel rooms currently available to rent.");
			return;
		}

		actor.OutputHandler.Send(StringUtilities.GetTextTable(rows,
			new List<string> { "Property", "Room", "Daily", "Deposit", "Duration", "Available" },
			actor.LineFormatLength,
			colour: Telnet.Green,
			unicodeTable: actor.Account.UseUnicode));
	}

	private static (TimeSpan Duration, string BankReference)? ParseDurationAndOptionalBank(ICharacter actor,
		StringStack ss)
	{
		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("How long do you want to rent the room for?");
			return null;
		}

		var text = ss.SafeRemainingArgument;
		string bankReference = null;
		var lastSpace = text.LastIndexOf(' ');
		if (lastSpace > 0)
		{
			var possibleBank = text[(lastSpace + 1)..];
			if (possibleBank.Contains(':'))
			{
				bankReference = possibleBank;
				text = text[..lastSpace].Trim();
			}
		}

		if (!TimeSpanParser.TryParse(text, Units.Days, Units.Hours, out var duration))
		{
			actor.OutputHandler.Send(
				$"That was not a valid time span.\n{"Note: Years and Months are not supported, use Weeks or Days in that case".ColourCommand()}");
			return null;
		}

		return (duration, bankReference);
	}

	private static bool TryPayHotel(ICharacter actor, IProperty property, decimal amount, string bankReference,
		string reference)
	{
		if (amount <= 0.0M)
		{
			return true;
		}

		if (string.IsNullOrWhiteSpace(bankReference))
		{
			var payment = new OtherCashPayment(property.EconomicZone.Currency, actor);
			if (payment.AccessibleMoneyForPayment() < amount)
			{
				actor.OutputHandler.Send(
					$"You aren't holding enough money to pay {property.EconomicZone.Currency.Describe(amount, CurrencyDescriptionPatternType.Short).ColourValue()} to {property.Name.ColourName()}.\nYou are only holding {property.EconomicZone.Currency.Describe(payment.AccessibleMoneyForPayment(), CurrencyDescriptionPatternType.Short).ColourValue()}.");
				return false;
			}

			if (!payment.TryTakePayment(amount)) return false;
			VirtualCashLedger.Credit(property, property.EconomicZone.Currency, amount, actor, actor, "Cash", reference,
				property.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime);
		}
		else
		{
			(IBankAccount account, string error) = Bank.FindBankAccount(bankReference, null, actor);
			if (account == null)
			{
				actor.OutputHandler.Send(error);
				return false;
			}

			if (!account.IsAuthorisedAccountUser(actor))
			{
				actor.OutputHandler.Send("You are not an authorised user for that bank account.");
				return false;
			}

			(bool truth, string accountError) = account.CanPayFromReserves(property.EconomicZone.Currency, amount);
			if (!truth)
			{
				actor.OutputHandler.Send(accountError);
				return false;
			}

			account.WithdrawFromTransaction(amount, $"Hotel payment to {property.Name}");
			account.Bank.CurrencyReserves[property.EconomicZone.Currency] -= amount;
			account.Bank.Changed = true;
			VirtualCashLedger.CreditBankOrVirtual(property, property.EconomicZone.Currency, amount, actor, actor,
				"BankAccount", reference, property.HotelBankAccount,
				property.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime);
		}
		return true;
	}

	private static void GiveItemToActor(ICharacter actor, IGameItem item, string groundMessage)
	{
		item.RoomLayer = actor.RoomLayer;
		if (actor.Body.CanGet(item, 0))
		{
			actor.Body.Get(item, silent: true);
			return;
		}

		item.InsertAtSource(actor, true);
		actor.OutputHandler.Send(groundMessage);
	}

	private static void PayHotelBalance(ICharacter actor, IProperty property)
	{
		var balance = property.HotelBalanceFor(actor);
		if (balance <= 0.0M)
		{
			return;
		}

		var currency = property.EconomicZone.Currency;
		if (!CashPayment.TryPrepareCoins(currency, balance, actor, out var coins))
		{
			return;
		}

		var placement = (actor.Body as NativeBody)?.PrepareStartingCurrency(currency, coins);
		var amount = currency.Describe(balance, CurrencyDescriptionPatternType.Short).ColourValue();
		if (!TrySettleHotelRefund(actor, property, balance, placement, out var error))
		{
			actor.OutputHandler.Send(
				$"{property.Name.ColourName()} still owes you {amount}. {error} Use {"roomrent claim".ColourCommand()} to collect it.");
			return;
		}

		actor.Gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
			EconomicActivityType.Refund,
			EconomicVolumeClassification.GeneralTransfer | EconomicVolumeClassification.Refund,
			currency.Id, balance, property.EconomicZone.Id,
			property.Id, property.FrameworkItemType, actor.Id, actor.FrameworkItemType,
			null, null, $"Hotel balance refund from {property.Name}"));
		actor.OutputHandler.Send(
			$"You claim {amount} owed to you by {property.Name.ColourName()}. The money is {placement.Destination}.");
	}

	internal static bool TrySettleHotelRefund(ICharacter actor, IProperty property, decimal balance,
		NativeBody.StartingCurrencyPlacement placement, out string error)
	{
		if (placement is null)
		{
			error = "Free a hand, open a bag with room or lighten your load.";
			return false;
		}

		if (balance <= 0.0M || property.HotelBalanceFor(actor) != balance)
		{
			error = "The balance has changed.";
			return false;
		}

		// Apply the reversible coin placement without pickup callbacks. Only publish
		// the coins once the ledger has accepted the matching debit.
		var paid = false;
		try
		{
			placement.Apply();
			paid = VirtualCashLedger.Debit(property, property.EconomicZone.Currency, balance, actor, actor,
				"HotelRefund", $"Hotel balance paid to {actor.PersonalName.GetName(NameStyle.FullName)}",
				property.HotelBankAccount, property.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime,
				out error);
		}
		finally
		{
			if (!paid)
			{
				placement.Undo();
			}
		}

		if (!paid)
		{
			return false;
		}

		property.AdjustHotelBalance(actor, -balance);
		placement.Notify();
		return true;
	}

	internal static bool TryCollectHotelBelongings(ICharacter actor, IProperty property, IHotelLostProperty lost,
		bool managerRelease = false)
	{
		var bundle = lost.Bundle;
		if (bundle is null || lost.Status != HotelLostPropertyStatus.Held ||
		    !property.HotelLostProperties.Contains(lost) || !ComponentItemTransfer.IsDetached(bundle) ||
		    (!managerRelease && lost.OwnerId != CharacterInstanceIdentityComparer.IdentityId(actor) &&
		     !bundle.IsOwnedBy(actor)))
		{
			return false;
		}

		bundle.RoomLayer = actor.RoomLayer;
		if (actor.Body.GetWithoutMerge(bundle) != bundle)
		{
			return false;
		}

		property.ClaimHotelLostProperty(lost);
		if (!managerRelease)
		{
			bundle.SetOwner(actor);
		}

		bundle.Login();
		return true;
	}

	private static void ReturnHeldRoomKeys(ICharacter actor, IHotelRoom room)
	{
		foreach (var key in room.Keys.Where(x => actor.Body.AllItems.Contains(x.GameItem)).ToList())
		{
			key.GameItem.ContainedIn?.Take(key.GameItem);
			key.GameItem.InInventoryOf?.Take(key.GameItem);
			key.GameItem.Location?.Extract(key.GameItem);
			key.GameItem.Quit();
			key.IsReturned = true;
		}
	}

	private static void RoomRentRent(ICharacter actor, StringStack ss)
	{
		var property = FindRoomRentProperty(actor, ss,
			actor.Gameworld.Properties.Where(x => x.IsApprovedHotel && x.HotelRooms.Any(y => y.Listed)),
			"Which hotel property do you want to rent a room from?",
			"There is no such approved hotel with listed rooms.");
		if (property == null)
		{
			return;
		}

		var room = FindHotelRoom(actor, property, ss, "rent");
		if (room == null)
		{
			return;
		}

		var durationAndBank = ParseDurationAndOptionalBank(actor, ss);
		if (durationAndBank == null)
		{
			return;
		}

		var duration = durationAndBank.Value.Duration;
		if (!property.CanRentHotelRoom(actor, room, duration, out var reason))
		{
			actor.OutputHandler.Send(reason);
			return;
		}

		var billedDays = Math.Max(1, (int)Math.Ceiling(duration.TotalDays));
		var rentalCharge = billedDays * room.PricePerDay;
		var taxCharge = property.EconomicZone.CalculateHotelTax(property, actor, rentalCharge);
		var total = rentalCharge + room.SecurityDeposit + taxCharge;
		if (!TryPayHotel(actor, property, total, durationAndBank.Value.BankReference, $"Hotel stay at {property.Name}"))
		{
			return;
		}

		property.RentHotelRoom(actor, room, duration, rentalCharge, taxCharge);
		RecordHotelRentalAnalytics(property, actor, room, rentalCharge, taxCharge);
		GiveRoomKeys(actor, room);
		actor.OutputHandler.Send(
			$"You rent {room.Name.ColourName()} at {property.Name.ColourName()} for {duration.Describe(actor).ColourValue()}, paying {property.EconomicZone.Currency.Describe(rentalCharge, CurrencyDescriptionPatternType.Short).ColourValue()} rent, {property.EconomicZone.Currency.Describe(room.SecurityDeposit, CurrencyDescriptionPatternType.Short).ColourValue()} deposit and {property.EconomicZone.Currency.Describe(taxCharge, CurrencyDescriptionPatternType.Short).ColourValue()} tax.");
	}

	private static void RecordHotelRentalAnalytics(IProperty property, ICharacter actor, IHotelRoom room,
		decimal rentalCharge, decimal taxCharge)
	{
		var settlementGuid = Guid.NewGuid();
		var settlementId = BitConverter.ToInt64(settlementGuid.ToByteArray(), 0) & long.MaxValue;
		var settlementReference = $"Hotel-{settlementGuid:N}";
		var analytics = actor.Gameworld.EconomyAnalytics;
		analytics?.RecordActivity(new EconomicActivityEvent(
			EconomicActivityType.Rent, EconomicVolumeClassification.Exchange, property.EconomicZone.Currency.Id,
			rentalCharge, property.EconomicZone.Id, actor.Id, actor.FrameworkItemType, property.Id,
			property.FrameworkItemType, settlementId, "PropertyHotelSettlement", $"{settlementReference}; {room.Name}: prepaid hotel stay at {property.Name}"));
		if (room.SecurityDeposit > 0.0M)
		{
			analytics?.RecordActivity(new EconomicActivityEvent(
				EconomicActivityType.Property, EconomicVolumeClassification.GeneralTransfer,
				property.EconomicZone.Currency.Id, room.SecurityDeposit, property.EconomicZone.Id,
				actor.Id, actor.FrameworkItemType, property.Id, property.FrameworkItemType,
				settlementId, "PropertyHotelSettlement", $"{settlementReference}; refundable security deposit for {room.Name} at {property.Name}"));
		}
		if (taxCharge > 0.0M)
		{
			analytics?.RecordActivity(new EconomicActivityEvent(
				EconomicActivityType.Tax, EconomicVolumeClassification.GeneralTransfer,
				property.EconomicZone.Currency.Id, taxCharge, property.EconomicZone.Id,
				actor.Id, actor.FrameworkItemType, property.Id, property.FrameworkItemType,
				settlementId, "PropertyHotelSettlement", $"{settlementReference}; hotel tax for {property.Name}"));
		}
	}

	private static void RoomRentCheckout(ICharacter actor, StringStack ss)
	{
		var actorIdentityId = CharacterInstanceIdentityComparer.IdentityId(actor);
		IProperty property;
		IHotelRoom room;
		if (ss.IsFinished)
		{
			property = CurrentProperty(actor);
			room = property?.HotelRoomForRoom(actor.Location);
			if (room?.ActiveRental?.GuestId != actorIdentityId)
			{
				var rentals = actor.Gameworld.Properties
								   .SelectMany(x => x.HotelRooms)
								   .Where(x => x.ActiveRental?.GuestId == actorIdentityId)
								   .ToList();
				if (rentals.Count == 1)
				{
					room = rentals.Single();
					property = room.Property;
				}
				else
				{
					actor.OutputHandler.Send("Which rented room do you want to check out of?");
					return;
				}
			}
		}
		else
		{
			property = FindRoomRentProperty(actor, ss,
				actor.Gameworld.Properties.Where(x => x.HotelRooms.Any(y => y.ActiveRental?.GuestId == actorIdentityId)),
				"Which hotel property do you want to check out of?",
				"You are not renting a room at such a hotel.");
			if (property == null)
			{
				return;
			}

			room = FindHotelRoom(actor, property, ss, "check out of");
		}

		if (room?.ActiveRental?.GuestId != actorIdentityId)
		{
			actor.OutputHandler.Send("You are not currently renting that room.");
			return;
		}

		ReturnHeldRoomKeys(actor, room);
		var refund = property.CompleteHotelStay(room, actor, false);
		if (refund < 0.0M)
		{
			actor.OutputHandler.Send(
				$"Your deposit did not cover all deductions. You now owe {property.Name.ColourName()} {property.EconomicZone.Currency.Describe(refund.InvertSign(), CurrencyDescriptionPatternType.Short).ColourError()}.");
			return;
		}

		if (refund == 0.0M)
		{
			actor.OutputHandler.Send("You check out, but there is no deposit balance to return.");
			return;
		}

		PayHotelBalance(actor, property);
	}

	private static void RoomRentClaim(ICharacter actor, StringStack ss)
	{
		var actorIdentityId = CharacterInstanceIdentityComparer.IdentityId(actor);
		var properties = actor.Gameworld.Properties
							  .Where(x => x.HotelRooms.Any(room => CanCollectRoomKeys(room, actor)) ||
										  x.HotelBalanceFor(actor) > 0.0M ||
										  x.HotelLostProperties.Any(y =>
											  y.Status == HotelLostPropertyStatus.Held &&
											  (y.OwnerId == actorIdentityId || y.Bundle?.IsOwnedBy(actor) == true)))
							  .ToList();
		if (!ss.IsFinished)
		{
			var property = FindRoomRentProperty(actor, ss, properties,
				"Which hotel do you want to claim from?",
				"You do not have anything claimable at such a hotel.");
			if (property == null)
			{
				return;
			}

			properties = new List<IProperty> { property };
		}

		if (!properties.Any())
		{
			actor.OutputHandler.Send("You have no room keys to collect here, hotel balances or lost property to claim.");
			return;
		}

		var didAnything = false;
		foreach (var property in properties)
		{
			foreach (var room in property.HotelRooms.Where(x => CanCollectRoomKeys(x, actor)).ToList())
			{
				GiveRoomKeys(actor, room);
				didAnything = true;
			}

			if (property.HotelBalanceFor(actor) > 0.0M)
			{
				PayHotelBalance(actor, property);
				didAnything = true;
			}

			foreach (var lost in property.HotelLostProperties
										 .Where(x => x.Status == HotelLostPropertyStatus.Held &&
													 (x.OwnerId == actorIdentityId || x.Bundle?.IsOwnedBy(actor) == true))
										 .ToList())
			{
				if (!TryCollectHotelBelongings(actor, property, lost))
				{
					actor.OutputHandler.Send(
						$"{property.Name.ColourName()} still holds your belongings. Make room and use {"roomrent claim".ColourCommand()} again.");
					didAnything = true;
					continue;
				}

				actor.OutputHandler.Send(
					$"You claim {lost.Bundle.HowSeen(actor)} from {property.Name.ColourName()}'s lost property.");
				didAnything = true;
			}
		}

		if (!didAnything)
		{
			actor.OutputHandler.Send("Nothing was claimable right now.");
		}
	}

	private static void RoomRentPay(ICharacter actor, StringStack ss)
	{
		var property = FindRoomRentProperty(actor, ss,
			actor.Gameworld.Properties.Where(x => x.HotelBalanceFor(actor) < 0.0M || x.IsApprovedHotel),
			"Which hotel do you want to pay?",
			"There is no such hotel.");
		if (property == null)
		{
			return;
		}

		var owed = property.HotelBalanceFor(actor).InvertSign();
		if (owed <= 0.0M)
		{
			actor.OutputHandler.Send($"You do not owe {property.Name.ColourName()} anything.");
			return;
		}

		var amount = owed;
		string bankReference = null;
		if (!ss.IsFinished)
		{
			var amountText = ss.PopSpeech();
			if (amountText.Contains(':'))
			{
				bankReference = amountText;
			}
			else if (!property.EconomicZone.Currency.TryGetBaseCurrency(amountText, out amount))
			{
				actor.OutputHandler.Send(
					$"The text {amountText.ColourCommand()} is not a valid amount of {property.EconomicZone.Currency.Name.ColourName()}.");
				return;
			}

			if (!ss.IsFinished)
			{
				bankReference = ss.SafeRemainingArgument;
			}
		}

		if (amount <= 0.0M)
		{
			actor.OutputHandler.Send("You must pay a positive amount.");
			return;
		}

		if (!TryPayHotel(actor, property, amount, bankReference, $"Hotel debt payment to {property.Name}"))
		{
			return;
		}

		property.AdjustHotelBalance(actor, amount);
		actor.OutputHandler.Send(
			$"You pay {property.EconomicZone.Currency.Describe(amount, CurrencyDescriptionPatternType.Short).ColourValue()} to {property.Name.ColourName()}.");
	}

	private static void RoomRentShow(ICharacter actor, StringStack ss)
	{
		var property = FindRoomRentProperty(actor, ss,
			actor.Gameworld.Properties.Where(x => x.IsAuthorisedOwner(actor) || x.IsApprovedHotel),
			"Which hotel property do you want to show?",
			"There is no such hotel property that you can view.");
		if (property == null)
		{
			return;
		}

		var sb = new StringBuilder();
		sb.AppendLine($"Hotel Setup for {property.Name.ColourName()}".GetLineWithTitleInner(actor, Telnet.FunctionYellow, Telnet.BoldWhite));
		sb.AppendLine($"License: {property.HotelLicenseStatus.DescribeEnum().ColourValue()}");
		sb.AppendLine($"Bank: {property.HotelBankAccount?.AccountReference.ColourValue() ?? "None".ColourError()}");
		sb.AppendLine($"Virtual Cash: {property.EconomicZone.Currency.Describe(property.HotelCashBalance, CurrencyDescriptionPatternType.Short).ColourValue()}");
		sb.AppendLine($"Available Funds: {property.EconomicZone.Currency.Describe(property.HotelAvailableFunds, CurrencyDescriptionPatternType.Short).ColourValue()}");
		sb.AppendLine($"Can Rent Prog: {property.HotelCanRentProg?.MXPClickableFunctionNameWithId() ?? "None".ColourError()}");
		sb.AppendLine($"Lost Property Retention: {((TimeSpan)property.HotelLostPropertyRetention).Describe(actor).ColourValue()}");
		sb.AppendLine($"Earned Room Revenue Awaiting Assessment: {property.EconomicZone.Currency.Describe(property.UnassessedHotelRoomRevenue, CurrencyDescriptionPatternType.Short).ColourValue()}");
		sb.AppendLine($"Outstanding Taxes: {property.EconomicZone.Currency.Describe(property.HotelOutstandingTaxes, CurrencyDescriptionPatternType.Short).ColourValue()}");
		sb.AppendLine();
		sb.AppendLine(StringUtilities.GetTextTable(
			property.HotelRooms.Select(room => new List<string>
			{
				room.Name,
				room.Room.GetFriendlyReference(actor),
				room.Listed.ToColouredString(),
				property.EconomicZone.Currency.Describe(room.PricePerDay, CurrencyDescriptionPatternType.Short),
				property.EconomicZone.Currency.Describe(room.SecurityDeposit, CurrencyDescriptionPatternType.Short),
				$"{room.MinimumDuration.Describe(actor)} to {room.MaximumDuration.Describe(actor)}",
				HotelRoomAvailability(room)
			}),
			new List<string> { "Room", "Location", "Listed", "Daily", "Deposit", "Duration", "Available" },
			actor.LineFormatLength,
			colour: Telnet.Green,
			unicodeTable: actor.Account.UseUnicode));
		actor.OutputHandler.Send(sb.ToString());
	}

	private static void RoomRentRequest(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "request hotel approval for");
		if (property == null)
		{
			return;
		}

		if (property.HotelLicenseStatus == HotelLicenseStatus.Approved)
		{
			actor.OutputHandler.Send($"{property.Name.ColourName()} is already approved as a hotel.");
			return;
		}

		property.HotelLicenseStatus = HotelLicenseStatus.Requested;
		actor.OutputHandler.Send(
			$"You request hotel approval for {property.Name.ColourName()} from the {property.EconomicZone.Name.ColourName()} economic zone.");
	}

	private static void RoomRentSurrender(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "surrender hotel approval for");
		if (property == null)
		{
			return;
		}

		if (property.HotelRooms.Any(x => x.ActiveRental is not null))
		{
			actor.OutputHandler.Send("You cannot surrender a hotel license while rooms are actively rented.");
			return;
		}

		property.HotelLicenseStatus = HotelLicenseStatus.None;
		actor.OutputHandler.Send($"{property.Name.ColourName()} is no longer licensed as a hotel.");
	}

	private static void RoomRentApprove(ICharacter actor, StringStack ss)
	{
		var property = FindRoomRentProperty(actor, ss,
			actor.Gameworld.Properties.Where(x => x.HotelLicenseStatus == HotelLicenseStatus.Requested),
			"Which requested hotel license do you want to approve?",
			"There is no such property with a requested hotel license.");
		if (property == null)
		{
			return;
		}

		if (!CanManageEconomicZone(actor, property.EconomicZone))
		{
			actor.OutputHandler.Send(
				$"You do not have permission to approve hotel licenses for the {property.EconomicZone.Name.ColourName()} economic zone.");
			return;
		}

		property.HotelLicenseStatus = HotelLicenseStatus.Approved;
		actor.OutputHandler.Send(
			$"You approve {property.Name.ColourName()} as a hotel in the {property.EconomicZone.Name.ColourName()} economic zone.");
	}

	private static void RoomRentBank(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "set the hotel bank account for");
		if (property == null)
		{
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which bank account do you want this hotel to use, or NONE?");
			return;
		}

		if (ss.SafeRemainingArgument.EqualToAny("none", "clear", "remove"))
		{
			property.HotelBankAccount = null;
			actor.OutputHandler.Send($"{property.Name.ColourName()} no longer has a linked hotel bank account.");
			return;
		}

		(IBankAccount account, string error) = Bank.FindBankAccount(ss.SafeRemainingArgument, null, actor);
		if (account == null)
		{
			actor.OutputHandler.Send(error);
			return;
		}

		if (!account.IsAuthorisedAccountUser(actor))
		{
			actor.OutputHandler.Send("You are not an authorised user for that bank account.");
			return;
		}

		property.HotelBankAccount = account;
		actor.OutputHandler.Send(
			$"You set {property.Name.ColourName()}'s hotel bank account to {account.AccountReference.ColourValue()}.");
	}

	private static void RoomRentDeposit(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "deposit cash into");
		if (property == null)
		{
			return;
		}

		if (ss.IsFinished || !property.EconomicZone.Currency.TryGetBaseCurrency(ss.SafeRemainingArgument, out var amount) || amount <= 0.0M)
		{
			actor.OutputHandler.Send($"How much {property.EconomicZone.Currency.Name.ColourName()} do you want to deposit?");
			return;
		}

		var payment = new OtherCashPayment(property.EconomicZone.Currency, actor);
		if (payment.AccessibleMoneyForPayment() < amount)
		{
			actor.OutputHandler.Send(
				$"You are only holding {property.EconomicZone.Currency.Describe(payment.AccessibleMoneyForPayment(), CurrencyDescriptionPatternType.Short).ColourValue()}.");
			return;
		}

		if (!payment.TryTakePayment(amount)) return;
		VirtualCashLedger.Credit(property, property.EconomicZone.Currency, amount, actor, actor, "Cash",
			"Hotel manager cash deposit", property.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime);
		actor.OutputHandler.Send(
			$"You deposit {property.EconomicZone.Currency.Describe(amount, CurrencyDescriptionPatternType.Short).ColourValue()} into {property.Name.ColourName()}'s hotel cash balance.");
	}

	private static void RoomRentWithdraw(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "withdraw hotel cash from");
		if (property == null)
		{
			return;
		}

		if (ss.IsFinished || !property.EconomicZone.Currency.TryGetBaseCurrency(ss.SafeRemainingArgument, out var amount) || amount <= 0.0M)
		{
			actor.OutputHandler.Send($"How much {property.EconomicZone.Currency.Name.ColourName()} do you want to withdraw?");
			return;
		}

		if (!CashPayment.TryPrepareCoins(property.EconomicZone.Currency, amount, actor, out var coins)) return;
		if (!VirtualCashLedger.Debit(property, property.EconomicZone.Currency, amount, actor, actor, "CashWithdrawal",
			    "Hotel manager cash withdrawal", property.HotelBankAccount,
			    property.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime, out var error))
		{
			actor.OutputHandler.Send(error);
			return;
		}

		var cash = CurrencyGameItemComponentProto.CreateNewCurrencyPile(property.EconomicZone.Currency,
			coins);
		GiveItemToActor(actor, cash, "You couldn't hold the money, so it is on the ground.");
		actor.OutputHandler.Send(
			$"You withdraw {property.EconomicZone.Currency.Describe(amount, CurrencyDescriptionPatternType.Short).ColourValue()} from {property.Name.ColourName()}'s hotel cash balance.");
	}

	private static void RoomRentExpense(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "record an operating expense for");
		if (property is null) return;
		if (ss.IsFinished || !property.EconomicZone.Currency.TryGetBaseCurrency(ss.PopSpeech(), out var amount) || amount <= 0.0M)
		{
			actor.OutputHandler.Send("Specify a positive expense amount, a paid recipient, and a reason.");
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Who received the hotel operating payment, and why was it paid?");
			return;
		}

		var recipientReference = ss.PopSpeech();
		var reason = ss.SafeRemainingArgument;
		if (string.IsNullOrWhiteSpace(reason))
		{
			actor.OutputHandler.Send("Give a reason for the paid hotel operating expense.");
			return;
		}
		var (recipient, accountError) = Bank.FindBankAccount(recipientReference, null, actor);
		if (recipient is null)
		{
			actor.OutputHandler.Send(accountError);
			return;
		}

		if (!property.TryPayHotelOperatingExpense(amount, recipient, reason, actor, out var error))
		{
			actor.OutputHandler.Send(error);
			return;
		}

		actor.OutputHandler.Send($"You pay {property.EconomicZone.Currency.Describe(amount, CurrencyDescriptionPatternType.Short).ColourValue()} into {recipient.AccountReference.ColourValue()} for {reason.ColourCommand()}; this payment is recorded as an eligible hotel operating expense.");
	}

	private static void RoomRentLedger(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "review the hotel ledger for");
		if (property == null)
		{
			return;
		}

		var count = 25;
		if (!ss.IsFinished && (!int.TryParse(ss.SafeRemainingArgument, out count) || count <= 0))
		{
			actor.OutputHandler.Send("How many ledger entries do you want to review?");
			return;
		}

		count = VirtualCashLedger.ClampLedgerEntryCount(count);
		var entries = VirtualCashLedger.LedgerEntries(property, count).ToList();
		if (!entries.Any())
		{
			actor.OutputHandler.Send($"{property.Name.ColourName()} does not have any hotel cash ledger entries.");
			return;
		}

		actor.OutputHandler.Send(StringUtilities.GetTextTable(
			entries.Select(x => new List<string>
			{
				x.RealDateTime.ToString("g", actor),
				x.ActorName ?? string.Empty,
				property.EconomicZone.Currency.Describe(x.Amount, CurrencyDescriptionPatternType.Short),
				property.EconomicZone.Currency.Describe(x.BalanceAfter, CurrencyDescriptionPatternType.Short),
				$"{x.SourceKind}->{x.DestinationKind}",
				x.Reason
			}),
			new List<string> { "When", "Actor", "Amount", "Balance", "Route", "Reason" },
			actor.LineFormatLength,
			colour: Telnet.Green,
			unicodeTable: actor.Account.UseUnicode));
	}

	private static void RoomRentProg(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "set the hotel rental prog for");
		if (property == null)
		{
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which prog should control who may rent rooms, or NONE to clear it?");
			return;
		}

		if (ss.SafeRemainingArgument.EqualToAny("none", "clear", "remove"))
		{
			property.HotelCanRentProg = null;
			actor.OutputHandler.Send($"{property.Name.ColourName()} no longer uses a prog to control room rentals.");
			return;
		}

		var prog = long.TryParse(ss.SafeRemainingArgument, out var value)
			? actor.Gameworld.FutureProgs.Get(value)
			: actor.Gameworld.FutureProgs.GetByName(ss.SafeRemainingArgument);
		if (prog == null)
		{
			actor.OutputHandler.Send("There is no such prog.");
			return;
		}

		if (!prog.ReturnType.CompatibleWith(ProgVariableTypes.Boolean))
		{
			actor.OutputHandler.Send(
				$"The prog must return boolean, while {prog.MXPClickableFunctionName()} returns {prog.ReturnType.Describe().ColourValue()}.");
			return;
		}

		if (!prog.MatchesParameters(Enumerable.Empty<ProgVariableTypes>()) &&
			!prog.MatchesParameters(new[] { ProgVariableTypes.Character }))
		{
			actor.OutputHandler.Send("The prog must accept either no parameters or a single character parameter.");
			return;
		}

		property.HotelCanRentProg = prog;
		actor.OutputHandler.Send(
			$"{property.Name.ColourName()} now uses {prog.MXPClickableFunctionNameWithId()} to control who may rent rooms.");
	}

	private static void RoomRentRetention(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "set lost property retention for");
		if (property == null)
		{
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("How long should lost property be held before auction or liquidation?");
			return;
		}

		if (!TimeSpanParser.TryParse(ss.SafeRemainingArgument, Units.Days, Units.Hours, out var duration))
		{
			actor.OutputHandler.Send("That is not a valid time span.");
			return;
		}

		property.HotelLostPropertyRetention = duration;
		actor.OutputHandler.Send(
			$"{property.Name.ColourName()} will now hold lost property for {duration.Describe(actor).ColourValue()}.");
	}

	private static void RoomRentTaxes(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "pay hotel taxes for");
		if (property == null)
		{
			return;
		}

		var taxes = property.HotelOutstandingTaxes;
		if (taxes <= 0.0M)
		{
			actor.OutputHandler.Send($"{property.Name.ColourName()} does not owe any hotel taxes.");
			return;
		}

		if (!VirtualCashLedger.Debit(property, property.EconomicZone.Currency, taxes, actor, property.EconomicZone,
			    "TaxPayment", $"Hotel taxes for {property.Name}", property.HotelBankAccount,
			    property.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime, out var error))
		{
			actor.OutputHandler.Send(error);
			return;
		}

		property.EconomicZone.TryReceiveTaxRevenue(property.EconomicZone.Currency, taxes, actor, property, "HotelTax",
			$"Hotel rental and profit taxes for {property.Name}", property.Name);
		property.HotelOutstandingTaxes = 0.0M;
		actor.Gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
			EconomicActivityType.Tax, EconomicVolumeClassification.GeneralTransfer,
			property.EconomicZone.Currency.Id, taxes, property.EconomicZone.Id,
			property.Id, property.FrameworkItemType, property.EconomicZone.Id,
			property.EconomicZone.FrameworkItemType, property.Id, property.FrameworkItemType,
			$"Hotel taxes for {property.Name}"));
		actor.OutputHandler.Send(
			$"You pay {property.EconomicZone.Currency.Describe(taxes, CurrencyDescriptionPatternType.Short).ColourValue()} in hotel taxes for {property.Name.ColourName()}.");
	}

	private static void RoomRentBan(ICharacter actor, StringStack ss, bool ban)
	{
		var property = FindOwnedHotelProperty(actor, ss, ban ? "ban a patron from" : "unban a patron from");
		if (property == null)
		{
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send(ban ? "Who do you want to ban?" : "Who do you want to unban?");
			return;
		}

		var target = GetCharacterByIdOrName(actor, ss.SafeRemainingArgument);
		if (target == null)
		{
			actor.OutputHandler.Send("There is no such character.");
			return;
		}

		if (ban)
		{
			property.BanFromHotel(target);
			actor.OutputHandler.Send($"{target.PersonalName.GetName(NameStyle.FullName).ColourName()} is now banned from {property.Name.ColourName()}.");
			return;
		}

		property.UnbanFromHotel(target);
		actor.OutputHandler.Send($"{target.PersonalName.GetName(NameStyle.FullName).ColourName()} is no longer banned from {property.Name.ColourName()}.");
	}

	private static void RoomRentRoom(ICharacter actor, StringStack ss)
	{
		switch (ss.PopForSwitch())
		{
			case "list":
				RoomRentRoomList(actor, ss);
				return;
			case "add":
			case "create":
				RoomRentRoomAdd(actor, ss);
				return;
			case "remove":
			case "delete":
				RoomRentRoomRemove(actor, ss);
				return;
			case "price":
			case "rent":
				RoomRentRoomPrice(actor, ss);
				return;
			case "deposit":
				RoomRentRoomDeposit(actor, ss);
				return;
			case "length":
			case "duration":
				RoomRentRoomLength(actor, ss);
				return;
			case "name":
			case "rename":
				RoomRentRoomName(actor, ss);
				return;
			case "listed":
			case "listroom":
				RoomRentRoomListed(actor, ss);
				return;
			default:
				actor.OutputHandler.Send(RoomRentHelpFor(actor).SubstituteANSIColour());
				return;
		}
	}

	private static void RoomRentRoomList(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "list rooms for");
		if (property == null)
		{
			return;
		}

		actor.OutputHandler.Send(StringUtilities.GetTextTable(
			property.HotelRooms.Select(room => new List<string>
			{
				room.Name,
				room.Room.GetFriendlyReference(actor),
				room.Listed.ToColouredString(),
				property.EconomicZone.Currency.Describe(room.PricePerDay, CurrencyDescriptionPatternType.Short),
				property.EconomicZone.Currency.Describe(room.SecurityDeposit, CurrencyDescriptionPatternType.Short),
				$"{room.MinimumDuration.Describe(actor)} to {room.MaximumDuration.Describe(actor)}",
				room.Keys.Select(x => x.Name).ListToString(),
				room.Furnishings.Count().ToString("N0", actor)
			}),
			new List<string> { "Room", "Location", "Listed", "Daily", "Deposit", "Duration", "Keys", "Furnishings" },
			actor.LineFormatLength,
			colour: Telnet.Green,
			unicodeTable: actor.Account.UseUnicode));
	}

	private static void RoomRentRoomAdd(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "add a hotel room to");
		if (property == null)
		{
			return;
		}

		if (!property.PropertyLocations.Contains(actor.Location))
		{
			actor.OutputHandler.Send($"You must be standing in a room in the {property.Name.ColourName()} property.");
			return;
		}

		if (property.HotelRoomForRoom(actor.Location) != null)
		{
			actor.OutputHandler.Send("This room is already configured as a hotel room.");
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("What should the daily room price be?");
			return;
		}

		if (!property.EconomicZone.Currency.TryGetBaseCurrency(ss.PopSpeech(), out var price))
		{
			actor.OutputHandler.Send($"That is not a valid amount of {property.EconomicZone.Currency.Name.ColourName()}.");
			return;
		}

		if (price < 0.0M)
		{
			actor.OutputHandler.Send("Hotel room prices cannot be negative.");
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("What security deposit should this room require?");
			return;
		}

		if (!property.EconomicZone.Currency.TryGetBaseCurrency(ss.PopSpeech(), out var deposit))
		{
			actor.OutputHandler.Send($"That is not a valid amount of {property.EconomicZone.Currency.Name.ColourName()}.");
			return;
		}

		if (deposit < 0.0M)
		{
			actor.OutputHandler.Send("Hotel room deposits cannot be negative.");
			return;
		}

		if (ss.IsFinished || !TimeSpanParser.TryParse(ss.PopSpeech(), Units.Days, Units.Hours, out var minimum))
		{
			actor.OutputHandler.Send("What is the minimum rental duration?");
			return;
		}

		if (ss.IsFinished || !TimeSpanParser.TryParse(ss.PopSpeech(), Units.Days, Units.Hours, out var maximum))
		{
			actor.OutputHandler.Send("What is the maximum rental duration?");
			return;
		}

		if (minimum <= TimeSpan.Zero || maximum < minimum)
		{
			actor.OutputHandler.Send("The minimum duration must be positive and the maximum must be at least the minimum.");
			return;
		}

		var name = ss.IsFinished ? actor.Location.GetFriendlyReference(actor) : ss.SafeRemainingArgument;
		if (name.Length > HotelRoom.MaximumNameLength)
		{
			actor.OutputHandler.Send($"Hotel room names must be {HotelRoom.MaximumNameLength.ToString("N0", actor).ColourValue()} characters or fewer.");
			return;
		}

		property.AddHotelRoom(actor.Location, name, price, deposit, minimum, maximum);
		actor.OutputHandler.Send($"{name.ColourName()} is now a hotel room for {property.Name.ColourName()}.");
	}

	private static void RoomRentRoomRemove(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "remove a hotel room from");
		if (property == null)
		{
			return;
		}

		var room = FindHotelRoom(actor, property, ss, "remove");
		if (room == null)
		{
			return;
		}

		if (room.ActiveRental is not null)
		{
			actor.OutputHandler.Send("You cannot remove a hotel room while it is actively rented.");
			return;
		}

		property.RemoveHotelRoom(room);
		actor.OutputHandler.Send($"{room.Name.ColourName()} is no longer a hotel room for {property.Name.ColourName()}.");
	}

	private static void RoomRentRoomPrice(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "change a hotel room price for");
		if (property == null)
		{
			return;
		}

		var room = FindHotelRoom(actor, property, ss, "set a price for");
		if (room == null)
		{
			return;
		}

		if (ss.IsFinished || !property.EconomicZone.Currency.TryGetBaseCurrency(ss.SafeRemainingArgument, out var amount))
		{
			actor.OutputHandler.Send($"What should the daily price be, in {property.EconomicZone.Currency.Name.ColourName()}?");
			return;
		}

		if (amount < 0.0M)
		{
			actor.OutputHandler.Send("Hotel room prices cannot be negative.");
			return;
		}

		room.PricePerDay = amount;
		actor.OutputHandler.Send(
			$"{room.Name.ColourName()} now rents for {property.EconomicZone.Currency.Describe(amount, CurrencyDescriptionPatternType.Short).ColourValue()} per day.");
	}

	private static void RoomRentRoomDeposit(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "change a hotel room deposit for");
		if (property == null)
		{
			return;
		}

		var room = FindHotelRoom(actor, property, ss, "set a deposit for");
		if (room == null)
		{
			return;
		}

		if (ss.IsFinished || !property.EconomicZone.Currency.TryGetBaseCurrency(ss.SafeRemainingArgument, out var amount))
		{
			actor.OutputHandler.Send($"What should the security deposit be, in {property.EconomicZone.Currency.Name.ColourName()}?");
			return;
		}

		if (amount < 0.0M)
		{
			actor.OutputHandler.Send("Hotel room deposits cannot be negative.");
			return;
		}

		room.SecurityDeposit = amount;
		actor.OutputHandler.Send(
			$"{room.Name.ColourName()} now requires a {property.EconomicZone.Currency.Describe(amount, CurrencyDescriptionPatternType.Short).ColourValue()} security deposit.");
	}

	private static void RoomRentRoomLength(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "change hotel room rental lengths for");
		if (property == null)
		{
			return;
		}

		var room = FindHotelRoom(actor, property, ss, "set rental lengths for");
		if (room == null)
		{
			return;
		}

		if (ss.IsFinished || !TimeSpanParser.TryParse(ss.PopSpeech(), Units.Days, Units.Hours, out var minimum))
		{
			actor.OutputHandler.Send("What is the minimum rental duration?");
			return;
		}

		if (ss.IsFinished || !TimeSpanParser.TryParse(ss.PopSpeech(), Units.Days, Units.Hours, out var maximum))
		{
			actor.OutputHandler.Send("What is the maximum rental duration?");
			return;
		}

		if (minimum <= TimeSpan.Zero || maximum < minimum)
		{
			actor.OutputHandler.Send("The minimum duration must be positive and the maximum must be at least the minimum.");
			return;
		}

		room.MinimumDuration = minimum;
		room.MaximumDuration = maximum;
		actor.OutputHandler.Send(
			$"{room.Name.ColourName()} may now be rented for between {minimum.Describe(actor).ColourValue()} and {maximum.Describe(actor).ColourValue()}.");
	}

	private static void RoomRentRoomName(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "rename a hotel room for");
		if (property == null)
		{
			return;
		}

		var room = FindHotelRoom(actor, property, ss, "rename");
		if (room == null)
		{
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("What new name should this room have?");
			return;
		}

		var name = ss.SafeRemainingArgument;
		if (name.Length > HotelRoom.MaximumNameLength)
		{
			actor.OutputHandler.Send($"Hotel room names must be {HotelRoom.MaximumNameLength.ToString("N0", actor).ColourValue()} characters or fewer.");
			return;
		}

		room.Name = name;
		actor.OutputHandler.Send($"That hotel room is now named {name.ColourName()}.");
	}

	private static void RoomRentRoomListed(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "toggle listing for");
		if (property == null)
		{
			return;
		}

		var room = FindHotelRoom(actor, property, ss, "toggle listing for");
		if (room == null)
		{
			return;
		}

		room.Listed = !room.Listed;
		actor.OutputHandler.Send($"{room.Name.ColourName()} is {(room.Listed ? "now" : "no longer")} listed for hotel rental.");
	}

	private static void RoomRentKey(ICharacter actor, StringStack ss)
	{
		bool? add = ss.PopForSwitch() switch
		{
			"add" => true,
			"remove" or "rem" or "delete" => false,
			_ => null
		};
		if (add == null)
		{
			actor.OutputHandler.Send(RoomRentHelpFor(actor).SubstituteANSIColour());
			return;
		}

		var property = FindOwnedHotelProperty(actor, ss, add.Value ? "add a room key for" : "remove a room key from");
		if (property == null)
		{
			return;
		}

		var room = FindHotelRoom(actor, property, ss, add.Value ? "add a key to" : "remove a key from");
		if (room == null)
		{
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send(add.Value ? "Which property key do you want to assign?" : "Which room key do you want to remove?");
			return;
		}

		var key = property.PropertyKeys.GetByNameOrAbbreviation(ss.SafeRemainingArgument);
		if (key == null)
		{
			actor.OutputHandler.Send($"That is not a key for {property.Name.ColourName()}.");
			return;
		}

		if (add.Value)
		{
			room.AddKey(key);
			actor.OutputHandler.Send($"{key.Name.ColourName()} is now a key for {room.Name.ColourName()}.");
			return;
		}

		room.RemoveKey(key);
		actor.OutputHandler.Send($"{key.Name.ColourName()} is no longer a key for {room.Name.ColourName()}.");
	}

	private static void RoomRentFurnish(ICharacter actor, StringStack ss)
	{
		switch (ss.PopForSwitch())
		{
			case "list":
				RoomRentFurnishList(actor, ss);
				return;
			case "add":
				RoomRentFurnishAdd(actor, ss);
				return;
			case "remove":
			case "rem":
			case "delete":
				RoomRentFurnishRemove(actor, ss);
				return;
			default:
				actor.OutputHandler.Send(RoomRentHelpFor(actor).SubstituteANSIColour());
				return;
		}
	}

	private static void RoomRentFurnishList(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "list furnishings for");
		if (property == null)
		{
			return;
		}

		var room = FindHotelRoom(actor, property, ss, "list furnishings for");
		if (room == null)
		{
			return;
		}

		actor.OutputHandler.Send(StringUtilities.GetTextTable(
			room.Furnishings.Select(furnishing => new List<string>
			{
				furnishing.Description,
				furnishing.GameItem?.HowSeen(actor) ?? "Missing",
				property.EconomicZone.Currency.Describe(furnishing.ReplacementValue, CurrencyDescriptionPatternType.Short),
				property.EconomicZone.Currency.Describe(furnishing.CurrentDepositClaim(room), CurrencyDescriptionPatternType.Short)
			}),
			new List<string> { "Description", "Item", "Replacement", "Current Claim" },
			actor.LineFormatLength,
			colour: Telnet.Green,
			unicodeTable: actor.Account.UseUnicode));
	}

	private static void RoomRentFurnishAdd(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "add a furnishing to");
		if (property == null)
		{
			return;
		}

		var room = FindHotelRoom(actor, property, ss, "add a furnishing to");
		if (room == null)
		{
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which item do you want to mark as a furnishing?");
			return;
		}

		var itemText = ss.PopSpeech();
		var item = actor.TargetItem(itemText);
		if (item == null)
		{
			actor.OutputHandler.Send("You cannot see any such item.");
			return;
		}

		if (!item.TrueLocations.Contains(room.Room))
		{
			actor.OutputHandler.Send($"That item is not in {room.Name.ColourName()}.");
			return;
		}

		var value = item.Prototype.CostInBaseCurrency > 0.0M
			? item.Prototype.CostInBaseCurrency / property.EconomicZone.Currency.BaseCurrencyToGlobalBaseCurrencyConversion
			: 0.0M;
		if (!ss.IsFinished && !property.EconomicZone.Currency.TryGetBaseCurrency(ss.SafeRemainingArgument, out value))
		{
			actor.OutputHandler.Send($"That is not a valid amount of {property.EconomicZone.Currency.Name.ColourName()}.");
			return;
		}

		room.AddFurnishing(item, value);
		actor.OutputHandler.Send(
			$"{item.HowSeen(actor, true)} is now a furnishing for {room.Name.ColourName()} with a replacement value of {property.EconomicZone.Currency.Describe(value, CurrencyDescriptionPatternType.Short).ColourValue()}.");
	}

	private static void RoomRentFurnishRemove(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "remove a furnishing from");
		if (property == null)
		{
			return;
		}

		var room = FindHotelRoom(actor, property, ss, "remove a furnishing from");
		if (room == null)
		{
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which furnishing do you want to remove?");
			return;
		}

		var text = ss.SafeRemainingArgument;
		var furnishing = room.Furnishings.FirstOrDefault(x => x.GameItem?.HowSeen(actor).EqualTo(text) == true) ??
						 room.Furnishings.FirstOrDefault(x => x.Description.EqualTo(text)) ??
						 room.Furnishings.FirstOrDefault(x => x.Description.StartsWith(text, StringComparison.InvariantCultureIgnoreCase));
		if (furnishing == null)
		{
			actor.OutputHandler.Send("That is not a furnishing for this room.");
			return;
		}

		room.RemoveFurnishing(furnishing);
		actor.OutputHandler.Send($"{furnishing.Description.ColourName()} is no longer a furnishing for {room.Name.ColourName()}.");
	}

	private static void RoomRentLost(ICharacter actor, StringStack ss)
	{
		switch (ss.PopForSwitch())
		{
			case "list":
				RoomRentLostList(actor, ss);
				return;
			case "extend":
				RoomRentLostExtend(actor, ss);
				return;
			case "release":
			case "take":
				RoomRentLostRelease(actor, ss);
				return;
			default:
				actor.OutputHandler.Send(RoomRentHelpFor(actor).SubstituteANSIColour());
				return;
		}
	}

	private static void RoomRentLostList(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "list lost property for");
		if (property == null)
		{
			return;
		}

		var lost = property.HotelLostProperties.ToList();
		actor.OutputHandler.Send(StringUtilities.GetTextTable(
			lost.Select((item, index) => new List<string>
			{
				(index + 1).ToString("N0", actor),
				item.Room.Name,
				item.Owner?.PersonalName.GetName(NameStyle.FullName) ?? $"#{item.OwnerId.ToString("N0", actor)}",
				item.Description,
				item.Status.DescribeEnum(),
				item.StoredUntil.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short),
				property.EconomicZone.Currency.Describe(item.ReservePrice, CurrencyDescriptionPatternType.Short)
			}),
			new List<string> { "#", "Room", "Owner", "Bundle", "Status", "Held Until", "Reserve" },
			actor.LineFormatLength,
			colour: Telnet.Green,
			unicodeTable: actor.Account.UseUnicode));
	}

	private static IHotelLostProperty FindLostProperty(ICharacter actor, IProperty property, StringStack ss)
	{
		if (ss.IsFinished || !int.TryParse(ss.PopSpeech(), out var value) || value <= 0)
		{
			actor.OutputHandler.Send("Which lost property number do you mean?");
			return null;
		}

		var lost = property.HotelLostProperties.ElementAtOrDefault(value - 1);
		if (lost == null)
		{
			actor.OutputHandler.Send("There is no such lost property record.");
			return null;
		}

		return lost;
	}

	private static void RoomRentLostExtend(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "extend lost property for");
		if (property == null)
		{
			return;
		}

		var lost = FindLostProperty(actor, property, ss);
		if (lost == null)
		{
			return;
		}

		if (lost.Status != HotelLostPropertyStatus.Held)
		{
			actor.OutputHandler.Send("You can only extend lost property that is still being held.");
			return;
		}

		if (ss.IsFinished || !TimeSpanParser.TryParse(ss.SafeRemainingArgument, Units.Days, Units.Hours, out var duration))
		{
			actor.OutputHandler.Send("How much longer should this lost property be held?");
			return;
		}

		lost.StoredUntil += duration;
		actor.OutputHandler.Send(
			$"{lost.Description.ColourName()} will now be held until {lost.StoredUntil.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short).ColourValue()}.");
	}

	private static void RoomRentLostRelease(ICharacter actor, StringStack ss)
	{
		var property = FindOwnedHotelProperty(actor, ss, "release lost property for");
		if (property == null)
		{
			return;
		}

		var lost = FindLostProperty(actor, property, ss);
		if (lost == null)
		{
			return;
		}

		if (lost.Status != HotelLostPropertyStatus.Held)
		{
			actor.OutputHandler.Send("You can only release lost property that is still being held.");
			return;
		}

		if (!TryCollectHotelBelongings(actor, property, lost, managerRelease: true))
		{
			actor.OutputHandler.Send("Make room to carry the item. It remains in lost property.");
			return;
		}

		actor.OutputHandler.Send($"You remove {lost.Bundle.HowSeen(actor)} from {property.Name.ColourName()}'s lost property.");
	}
}
