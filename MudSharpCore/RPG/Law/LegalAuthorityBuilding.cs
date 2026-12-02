using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Payment;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.RPG.Law;

public partial class LegalAuthority
{
    #region Building

    public string BuildingHelpText => @"The valid options for editing legal authorities are as follows:

	#3name <name>#0 - renames this legal authority
	#3currency <currency>#0 - changes the currency that fines and such will be issued in
	#3know#0 - toggles whether players know the crimes they have committed
	#3zone <zone>#0 - toggles a zone as in or out of the enforcement area of this legal authority
	#3class add <name> <prog>#0 - adds a new legal class
	#3class delete <name>#0 - deletes a legal class
	#3class <which> ...#0 - sets properties of a legal class
	#3enforcement add <name>#0 - adds a new enforcer authority
	#3enforcement delete <name>#0 - deletes an enforcement authority
	#3enforcement <which> ...#0 - sets the properties of an enforcement authority
	#3inflate <multiplier>#0 - changes all fines by th specified multiplier
	#3law add <name> <type>#0 - adds a new law of the specified type
	#3law delete <name>#0 - deletes a law
	#3law <which> ...#0 - sets properties of a law
	#3patrol add <name>#0 - creates a new patrol template
	#3patrol delete <name>#0 - deletes a patrol template
	#3patrol <which> ...#0 - sets properties of a patrol template
	#3prepare here|<room>#0 - sets the patrol preparation room (usually an armoury)
	#3marshalling here|<room>#0 - sets the patrol marshalling room (where patrols launch)
	#3stow here|<room>#0 - sets the stowing location for enforcers not on duty
	#3prison here|<room>#0 - sets the prison administration location for this authority
	#3release here|<room>#0 - sets the prison release location for this authority
	#3belongings here|<room>#0 - sets the prison belongings stowage location for this authority
	#3cell here|<room>#0 - toggles a location as a holding cell for this authority
	#3imprisonedprog <prog>#0 - sets the on-imprisoned prog (when convicted and sent to jail)
	#3imprisonedprog none#0 - clears the on-imprisoned prog
	#3heldprog <prog>#0 - sets the on-held prog (when arrested and held in a cell)
	#3heldprog none#0 - clears the on-held prog
	#3releasedprog <prog>#0 - sets the on-released prog
	#3releasedprog none#0 - clears the on-released prog
	#3jailentry here|<room>#0 - sets the entry to the custodial jail
	#3jail here|<room>#0 - toggles a location as a part of the custodial jail
	#3court here|<room>#0 - sets the courtroom location for this authority
	#3bankaccount <code>:<accn>|none#0 - sets or clears the bank account for fines paid
	#3revenue deposit|withdraw <amount>#0 - moves cash into or out of the authority revenue reserve
	#3revenue ledger [count]#0 - reviews authority revenue ledger entries
	#3autoconvict#0 - toggles automatic application of convictions
	#3autoconvicttime <timespan>#0 - sets the delay before applying auto conviction
	#3discord <channelid>|none#0 - sets or clears the discord announce channel
	#3bail <prog>#0 - sets the prog which determines the bail amount for a crime";

    public bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "name":
                return BuildingCommandName(actor, command);
            case "currency":
                return BuildingCommandCurrency(actor, command);
            case "inflate":
                return BuildingCommandInflate(actor, command);
            case "zone":
                return BuildingCommandZone(actor, command);
            case "class":
                return BuildingCommandClass(actor, command);
            case "enforcement":
                return BuildingCommandEnforcement(actor, command);
            case "law":
                return BuildingCommandLaw(actor, command);
            case "patrol":
                return BuildingCommandPatrol(actor, command);
            case "laws":
                return BuildingCommandLaws(actor, command);
            case "prepare":
                return BuildingCommandPrepareLocation(actor, command);
            case "marshal":
            case "marshalling":
            case "marshall":
                return BuildingCommandMarshalLocation(actor, command);
            case "stow":
            case "stowing":
                return BuildingCommandEnforcerStowingLocation(actor, command);
            case "prison":
                return BuildingCommandPrisonLocation(actor, command);
            case "release":
                return BuildingCommandPrisonReleaseLocation(actor, command);
            case "belong":
            case "belongings":
                return BuildingCommandPrisonBelongingsLocation(actor, command);
            case "cell":
            case "prisoncell":
            case "holding":
            case "holdingcell":
                return BuildingCommandRoomLocation(actor, command);
            case "know":
                return BuildingCommandPlayersKnowCrimes(actor, command);
            case "imprisonedprog":
                return BuildingCommandImprisonedProg(actor, command);
            case "releasedprog":
                return BuildingCommandReleasedProg(actor, command);
            case "heldprog":
            case "arrestedprog":
            case "arrestprog":
                return BuildingCommandHeldProg(actor, command);
            case "gaolentry":
            case "jailentry":
                return BuildingCommandJailEntry(actor, command);
            case "jail":
            case "gaol":
                return BuildingCommandJail(actor, command);
            case "court":
            case "courtroom":
                return BuildingCommandCourtroom(actor, command);
            case "bankaccount":
            case "bank":
            case "account":
                return BuildingCommandBankAccount(actor, command);
            case "revenue":
            case "treasury":
                return BuildingCommandRevenue(actor, command);
            case "autoconvict":
                return BuildingCommandAutoConvict(actor, command);
            case "autoconvicttime":
                return BuildingCommandAutoConvictTime(actor, command);
            case "discord":
                return BuildingCommandDiscordChannel(actor, command);
            case "bail":
            case "bailprog":
                return BuildingCommandBailProg(actor, command);
        }

        actor.OutputHandler.Send(BuildingHelpText.SubstituteANSIColour());
        return false;
    }

    private bool BuildingCommandBailProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which prog do you set for calculating bail?");
            return false;
        }

        IFutureProg prog = new ProgLookupFromBuilderInput(Gameworld, actor, command.SafeRemainingArgument,
            ProgVariableTypes.Number,
            new[]
            {
                new[] { ProgVariableTypes.Character },
                new[] { ProgVariableTypes.Character, ProgVariableTypes.Crime }
            }).LookupProg();
        if (prog is null)
        {
            return false;
        }

        BailCalculationProg = prog;
        Changed = true;
        actor.OutputHandler.Send(
            $"This legal authority will now use the {BailCalculationProg.MXPClickableFunctionNameWithId()} prog for determining bail.");
        return true;
    }

    private bool BuildingCommandHeldProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which prog do you want to execute when a prisoner is arrested and thrown in a cell? You can also specify 'none' to have none.");
            return false;
        }

        if (command.PeekSpeech().EqualToAny("none", "clear", "remove"))
        {
            OnPrisonerHeld = null;
            Changed = true;
            actor.OutputHandler.Send($"The legal authority will no longer execute a prog when a prisoner is arrested.");
            return true;
        }

        IFutureProg prog = new ProgLookupFromBuilderInput(Gameworld, actor, command.SafeRemainingArgument,
            ProgVariableTypes.Void, new[] { ProgVariableTypes.Character }).LookupProg();
        if (prog is null)
        {
            return false;
        }

        OnPrisonerHeld = prog;
        Changed = true;
        actor.OutputHandler.Send(
            $"This legal authority will now execute the {prog.MXPClickableFunctionNameWithId()} prog when a prisoner is arrested.");
        return true;
    }

    private bool BuildingCommandDiscordChannel(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("You must either specify a discord channel ID or the keyword 'none'.");
            return false;
        }

        if (command.SafeRemainingArgument.EqualTo("none"))
        {
            DiscordChannelId = null;
            Changed = true;
            actor.OutputHandler.Send(
                "This legal authority will no longer broadcast enforcement actions to any discord channel.");
            return true;
        }

        if (!ulong.TryParse(command.SafeRemainingArgument, out ulong discordChannelId))
        {
            actor.OutputHandler.Send("That is not a valid discord channel ID.");
            return false;
        }

        DiscordChannelId = discordChannelId;
        Changed = true;
        actor.OutputHandler.Send(
            $"This enforcement authority will now broadcast enforcement actions to the discord channel {discordChannelId.ToString("F0", actor).ColourName()}.");
        return true;
    }

    private bool BuildingCommandAutoConvictTime(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "How long should this legal authority wait for a PC enforcer before automatically convicting criminals held in custody?");
            return false;
        }

        if (!TimeSpanParserUtil.TimeSpanParser.TryParse(command.SafeRemainingArgument, TimeSpanParserUtil.Units.Hours,
                TimeSpanParserUtil.Units.Days, out TimeSpan ts))
        {
            actor.OutputHandler.Send("That is not a valid timespan.");
            return false;
        }

        AutomaticConvictionTime = ts;
        Changed = true;
        actor.OutputHandler.Send(
            $"This legal authority will now automatically convict held criminals after {ts.Describe(actor).ColourValue()} in custody.");
        return true;
    }

    private bool BuildingCommandAutoConvict(ICharacter actor, StringStack command)
    {
        AutomaticallyConvict = !AutomaticallyConvict;
        Changed = true;
        actor.OutputHandler.Send(
            $"This legal authority will {(AutomaticallyConvict ? "now" : "no longer")} automatically convict imprisoned criminals.");
        return true;
    }

    private bool BuildingCommandBankAccount(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"You must specify a bank account in the form CODE:ACCN for fines to be paid into, or NONE.");
            return false;
        }

        if (command.SafeRemainingArgument.EqualToAny("none", "clear", "remove"))
        {
            BankAccount = null;
            Changed = true;
            actor.OutputHandler.Send("This legal authority no longer has a linked bank account. Fine and bail revenue will be held as virtual cash.");
            return true;
        }

        (Economy.IBankAccount account, string error) = Economy.Banking.Bank.FindBankAccount(command.SafeRemainingArgument, null, actor);
        if (account == null)
        {
            actor.OutputHandler.Send(error);
            return false;
        }

        BankAccount = account;
        Changed = true;
        actor.OutputHandler.Send(
            $"This legal authority will now pay its fine revenue into the bank account {BankAccount.AccountReference.ColourValue()}.");
        return true;
    }

    private bool BuildingCommandRevenue(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "deposit":
            case "add":
                return BuildingCommandRevenueDeposit(actor, command);
            case "withdraw":
            case "remove":
                return BuildingCommandRevenueWithdraw(actor, command);
            case "ledger":
            case "history":
                return BuildingCommandRevenueLedger(actor, command);
            default:
                actor.OutputHandler.Send("Use DEPOSIT <amount>, WITHDRAW <amount>, or LEDGER [count].");
                return false;
        }
    }

    private bool BuildingCommandRevenueDeposit(ICharacter actor, StringStack command)
    {
        if (command.IsFinished || !Currency.TryGetBaseCurrency(command.SafeRemainingArgument, out var amount) ||
            amount <= 0.0M)
        {
            actor.OutputHandler.Send($"How much {Currency.Name.ColourName()} do you want to deposit?");
            return false;
        }

        var payment = new OtherCashPayment(Currency, actor);
        var accessible = payment.AccessibleMoneyForPayment();
        if (accessible < amount)
        {
            actor.OutputHandler.Send(
                $"You only have {Currency.Describe(accessible, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} available.");
            return false;
        }

        if (!payment.TryTakePayment(amount)) return false;
        VirtualCashLedger.CreditBankOrVirtual(this, Currency, amount, actor, actor, "Cash",
            $"Manual legal authority revenue deposit for {Name}", BankAccount, null);
        actor.OutputHandler.Send(
            $"You deposit {Currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} into revenue for {Name.ColourName()}.");
        return true;
    }

    private bool BuildingCommandRevenueWithdraw(ICharacter actor, StringStack command)
    {
        if (command.IsFinished || !Currency.TryGetBaseCurrency(command.SafeRemainingArgument, out var amount) ||
            amount <= 0.0M)
        {
            actor.OutputHandler.Send($"How much {Currency.Name.ColourName()} do you want to withdraw?");
            return false;
        }

        if (!CashPayment.TryPrepareCoins(Currency, amount, actor, out var payoutCoins)) return false;
        if (!VirtualCashLedger.Debit(this, Currency, amount, actor, actor, "CashWithdrawal",
                $"Manual legal authority revenue withdrawal for {Name}", BankAccount, null, out var error))
        {
            actor.OutputHandler.Send(error);
            return false;
        }

        IGameItem cash = CurrencyGameItemComponentProto.CreateNewCurrencyPile(Currency,
            payoutCoins);
        if (actor.Body.CanGet(cash, 0))
        {
            actor.Body.Get(cash, silent: true);
        }
        else
        {
            cash.RoomLayer = actor.RoomLayer;
            cash.InsertAtSource(actor, true);
            actor.OutputHandler.Send("You couldn't hold the money, so it is on the ground.");
        }

        actor.OutputHandler.Send(
            $"You withdraw {Currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} from revenue for {Name.ColourName()}.");
        return true;
    }

    private bool BuildingCommandRevenueLedger(ICharacter actor, StringStack command)
    {
        var count = 25;
        if (!command.IsFinished && (!int.TryParse(command.SafeRemainingArgument, out count) || count <= 0))
        {
            actor.OutputHandler.Send("How many ledger entries do you want to review?");
            return false;
        }

        var entries = VirtualCashLedger.LedgerEntries(this, count).ToList();
		var summaries = VirtualCashLedger.StatementSummary(this, actor);
		if (!entries.Any() && string.IsNullOrEmpty(summaries))
        {
            actor.OutputHandler.Send($"{Name.ColourName()} does not have any revenue ledger entries.");
            return false;
        }

		var detailTable = entries.Any() ? StringUtilities.GetTextTable(
            entries.Select(x => new List<string>
            {
                x.RealDateTime.ToString("g", actor),
                x.ActorName ?? string.Empty,
                Currency.Describe(x.Amount, CurrencyDescriptionPatternType.ShortDecimal),
                Currency.Describe(x.BalanceAfter, CurrencyDescriptionPatternType.ShortDecimal),
                $"{x.SourceKind}->{x.DestinationKind}",
                x.Reason
            }),
            new List<string> { "When", "Actor", "Amount", "Balance", "Route", "Reason" },
            actor.LineFormatLength,
            colour: Telnet.Green,
			unicodeTable: actor.Account.UseUnicode) : string.Empty;
		actor.OutputHandler.Send(string.Join("\n\n", new[] { detailTable, summaries }.Where(x => !string.IsNullOrEmpty(x))));
        return true;
    }

    private bool BuildingCommandJail(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which location do you want to toggle as a part of the jail for custodial sentences for this legal authority?");
            return false;
        }

        IRoom location;
        if (command.PeekSpeech().EqualTo("here"))
        {
            location = actor.Location;
        }
        else
        {
            if (!long.TryParse(command.SafeRemainingArgument, out long value))
            {
                actor.OutputHandler.Send(
                    $"You must either use the keyword {"here".ColourCommand()} or specify the ID# of a room.");
                return false;
            }

            location = Gameworld.Rooms.Get(value);
            if (location == null)
            {
                actor.OutputHandler.Send("There is no such location.");
                return false;
            }
        }

        if (JailLocations.Contains(location))
        {
            _jailLocations.Remove(location);
            actor.OutputHandler.Send(
                $"The {Name.ColourName()} legal authority will no longer use the location {location.HowSeen(actor)} as a jail location for custodial sentences.");
        }
        else
        {
            _jailLocations.Add(location);
            actor.OutputHandler.Send(
                $"The {Name.ColourName()} legal authority will now use the location {location.HowSeen(actor)} as a jail location for custodial sentences.");
        }

        Changed = true;
        return true;
    }

    private bool BuildingCommandJailEntry(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which location do you want to set as the entry to the jail for this legal authority's area? This location must have an exit to a location that is not part of your jail.");
            return false;
        }

        if (command.PeekSpeech().EqualTo("here"))
        {
            JailLocation = actor.Location;
            Changed = true;
            actor.OutputHandler.Send(
                $"You set your current location as the entry to the jail for the {Name.ColourName()} legal authority.");
            return true;
        }

        if (!long.TryParse(command.SafeRemainingArgument, out long value))
        {
            actor.OutputHandler.Send(
                $"You must either use the keyword {"here".ColourCommand()} or specify the ID# of a room.");
            return false;
        }

        IRoom location = Gameworld.Rooms.Get(value);
        if (location == null)
        {
            actor.OutputHandler.Send("There is no such location.");
            return false;
        }

        JailLocation = location;
        Changed = true;
        actor.OutputHandler.Send(
            $"The {Name.ColourName()} legal authority will now use the location {location.HowSeen(actor)} as its entry to the jail.");
        return true;
    }

    private bool BuildingCommandCourtroom(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which location do you want to set as the entry to the courtroom for this legal authority's area?");
            return false;
        }

        if (command.PeekSpeech().EqualTo("here"))
        {
            CourtLocation = actor.Location;
            Changed = true;
            actor.OutputHandler.Send(
                $"You set your current location as the entry to the courtroom for the {Name.ColourName()} legal authority.");
            return true;
        }

        if (!long.TryParse(command.SafeRemainingArgument, out long value))
        {
            actor.OutputHandler.Send(
                $"You must either use the keyword {"here".ColourCommand()} or specify the ID# of a room.");
            return false;
        }

        IRoom location = Gameworld.Rooms.Get(value);
        if (location == null)
        {
            actor.OutputHandler.Send("There is no such location.");
            return false;
        }

        CourtLocation = location;
        Changed = true;
        actor.OutputHandler.Send(
            $"The {Name.ColourName()} legal authority will now use the location {location.HowSeen(actor)} as its courtroom.");
        return true;
    }

    private bool BuildingCommandLaws(ICharacter actor, StringStack command)
    {
        StringBuilder sb = new();
        sb.AppendLine("Laws on the books:");
        sb.AppendLine(StringUtilities.GetTextTable(
            from law in Laws
            select new List<string>
            {
                law.Name,
                law.CrimeType.DescribeEnum(),
                law.OffenderClasses.Select(x => x.Name).ListToString(),
                law.VictimClasses.Select(x => x.Name).ListToString(),
                law.EnforcementStrategy.DescribeEnum(true)
            },
            new List<string>
            {
                "Name",
                "Crime",
                "Offenders",
                "Victims",
                "Enforcement"
            },
            actor.LineFormatLength,
            unicodeTable: actor.Account.UseUnicode
        ));
        actor.OutputHandler.Send(sb.ToString());
        return true;
    }

    private bool BuildingCommandReleasedProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which prog do you want to execute when a prisoner is released? You can also specify 'none' to have none.");
            return false;
        }

        if (command.PeekSpeech().EqualToAny("none", "clear", "remove"))
        {
            OnPrisonerReleased = null;
            Changed = true;
            actor.OutputHandler.Send($"The legal authority will no longer execute a prog when a prisoner is released.");
            return true;
        }

        IFutureProg prog = Gameworld.FutureProgs.GetByIdOrName(command.SafeRemainingArgument);
        if (prog == null)
        {
            actor.OutputHandler.Send("There is no such prog.");
            return false;
        }

        if (!prog.MatchesParameters(new List<ProgVariableTypes> { ProgVariableTypes.Character }))
        {
            actor.OutputHandler.Send(
                $"You must specify a prog that accepts a single character as a parameter, whereas {prog.MXPClickableFunctionName()} does not.");
            return false;
        }

        OnPrisonerReleased = prog;
        Changed = true;
        actor.OutputHandler.Send(
            $"This legal authority will now execute the {OnPrisonerReleased.MXPClickableFunctionNameWithId()} prog when a prisoner is released.");
        return true;
    }

    private bool BuildingCommandImprisonedProg(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which prog do you want to execute when a prisoner is imprisoned? You can also specify 'none' to have none.");
            return false;
        }

        if (command.PeekSpeech().EqualToAny("none", "clear", "remove"))
        {
            OnPrisonerImprisoned = null;
            Changed = true;
            actor.OutputHandler.Send(
                $"The legal authority will no longer execute a prog when a prisoner is imprisoned.");
            return true;
        }

        IFutureProg prog = Gameworld.FutureProgs.GetByIdOrName(command.SafeRemainingArgument);
        if (prog == null)
        {
            actor.OutputHandler.Send("There is no such prog.");
            return false;
        }

        if (!prog.MatchesParameters(new List<ProgVariableTypes> { ProgVariableTypes.Character }))
        {
            actor.OutputHandler.Send(
                $"You must specify a prog that accepts a single character as a parameter, whereas {prog.MXPClickableFunctionName()} does not.");
            return false;
        }

        OnPrisonerImprisoned = prog;
        Changed = true;
        actor.OutputHandler.Send(
            $"This legal authority will now execute the {prog.MXPClickableFunctionNameWithId()} prog when a prisoner is imprisoned.");
        return true;
    }

    private bool BuildingCommandPatrol(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "You must either specify the ADD or DELETE keywords, or the name or ID of a patrol route to edit further.");
            return false;
        }

        if (command.PeekSpeech().EqualToAny("add", "new", "create"))
        {
            command.PopSpeech();
            if (command.IsFinished)
            {
                actor.OutputHandler.Send("What name do you want to give to your new patrol route?");
                return false;
            }

            string name = command.SafeRemainingArgument.TitleCase();
            if (_patrolRoutes.Any(x => x.Name.EqualTo(name)))
            {
                actor.OutputHandler.Send(
                    "There is already a patrol route for this legal authority with that name. Patrol route names must be unique.");
                return false;
            }

            PatrolRoute newRoute = new(this, name);
            _patrolRoutes.Add(newRoute);
            actor.OutputHandler.Send(
                $"You create a new patrol route called {name.ColourName()} with ID #{newRoute.Id.ToString("N0", actor)}.");
            return true;
        }

        if (command.PopSpeech().EqualToAny("delete", "del", "remove", "rem"))
        {
            command.PopSpeech();
            if (command.IsFinished)
            {
                actor.OutputHandler.Send("Which patrol route do you want to delete?");
                return false;
            }

            IPatrolRoute route = long.TryParse(command.PopSpeech(), out long value)
                ? _patrolRoutes.FirstOrDefault(x => x.Id == value)
                : _patrolRoutes.FirstOrDefault(x => x.Name.EqualTo(command.Last)) ??
                  _patrolRoutes.FirstOrDefault(x =>
                      x.Name.StartsWith(command.Last, StringComparison.InvariantCultureIgnoreCase));
            if (route == null)
            {
                actor.OutputHandler.Send("There is no such patrol route.");
                return false;
            }

            actor.OutputHandler.Send(
                $"Are you sure you want to delete patrol route #{route.Id.ToString("N0", actor)} ({route.Name.ColourName()})? This action is permanent and cannot be undone.\n\t{Accept.StandardAcceptPhrasing}");
            actor.AddEffect(new Accept(actor, new GenericProposal
            {
                AcceptAction = text =>
                {
                    _patrolRoutes.Remove(route);
                    route.Delete();
                    actor.OutputHandler.Send($"You delete the {route.Name.ColourName()} patrol route.");
                },
                RejectAction = text =>
                {
                    actor.OutputHandler.Send(
                        $"You decide not to delete the {route.Name.ColourName()} patrol route.");
                },
                ExpireAction = () =>
                {
                    actor.OutputHandler.Send(
                        $"You decide not to delete the {route.Name.ColourName()} patrol route.");
                },
                Keywords = new List<string> { "delete", "patrol", "route" },
                DescriptionString = $"Deleting the patrol route named {route.Name.ColourName()}."
            }), TimeSpan.FromSeconds(120));
        }

        IPatrolRoute which = long.TryParse(command.Last, out long id)
            ? _patrolRoutes.FirstOrDefault(x => x.Id == id)
            : _patrolRoutes.FirstOrDefault(x => x.Name.EqualTo(command.Last)) ??
              _patrolRoutes.FirstOrDefault(x =>
                  x.Name.StartsWith(command.Last, StringComparison.InvariantCultureIgnoreCase));
        if (which == null)
        {
            actor.OutputHandler.Send("There is no such patrol route as that.");
            return false;
        }

        return which.BuildingCommand(actor, command);
    }

    private bool BuildingCommandInflate(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"What percentage increase do you want to apply to all fines? e.g. {0.1.ToString("P0", actor).ColourValue()}");
            return false;
        }

        if (!command.SafeRemainingArgument.TryParsePercentage(out double value))
        {
            actor.OutputHandler.Send(
                $"You must enter a valid percentage to increase all fines by, for example, {0.1.ToString("P0", actor).ColourValue()}.");
            return false;
        }

        decimal dValue = Convert.ToDecimal(value);
        foreach (ILaw law in Laws)
        {
            law.ApplyInflation(dValue);
        }

        actor.OutputHandler.Send(
            $"You have successfully applied an inflation of {value.ToString("P2", actor).ColourValue()} to all fines.");
        return true;
    }

    private bool BuildingCommandCurrency(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which currency should this legal authority use for payment of fines and bonds?");
            return false;
        }

        ICurrency currency = long.TryParse(command.PopSpeech(), out long value)
            ? Gameworld.Currencies.Get(value)
            : Gameworld.Currencies.GetByName(command.Last);
        if (currency == null)
        {
            actor.OutputHandler.Send("There is no such currency.");
            return false;
        }

        if (Currency == currency)
        {
            actor.OutputHandler.Send(
                $"The currency for this legal authority is already set to {currency.Name.Colour(Telnet.Cyan)}.");
            return false;
        }

        StringBuilder sb = new();
        sb.AppendLine(
            $"You change the currency for this legal authority to {currency.Name.Colour(Telnet.Cyan)}.\nNote: Due to the currency change, you may find fines for laws are now completely wrong as the base values of these were not updated. If you know the conversion between these two currencies, you can bulk update the prices with the LEGAL SET INFLATE building subcommand for this authority.");
        Currency = currency;
        Changed = true;
        actor.OutputHandler.Send(sb.ToString().Wrap(actor.InnerLineFormatLength));
        return true;
    }

    private bool BuildingCommandLaw(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"You can either specify the {"new".ColourCommand()} or {"delete".ColourCommand()} keywords, or specify an ID to edit an existing law.");
            return false;
        }

        string cmd = command.PopSpeech();
        if (cmd.EqualToAny("new", "create", "add"))
        {
            if (command.IsFinished)
            {
                actor.OutputHandler.Send("What name do you want to give to this new law?");
                return false;
            }

            string newName = command.PopSpeech().TitleCase();
            if (_laws.Any(x => x.Name.EqualTo(newName)))
            {
                actor.OutputHandler.Send("There is already a law with that name. Law names must be unique.");
                return false;
            }

            if (command.IsFinished)
            {
                actor.OutputHandler.Send(
                    $"What crime type do you want your new law to apply to? Valid types are: {Enum.GetValues<CrimeTypes>().Select(x => x.DescribeEnum().ColourValue()).OrderBy(x => x).ListToCommaSeparatedValues(", ")}");
                return false;
            }

            if (!command.SafeRemainingArgument.TryParseEnum<CrimeTypes>(out CrimeTypes crime))
            {
                actor.OutputHandler.Send(
                    $"That is not a valid crime type. Valid types are: {Enum.GetValues<CrimeTypes>().Select(x => x.DescribeEnum().ColourValue()).OrderBy(x => x).ListToCommaSeparatedValues(", ")}");
                return false;
            }

            Law newLaw = new(newName, this, crime);
            AddLaw(newLaw);
            actor.OutputHandler.Send(
                $"You create a new crime called {newName.Colour(Telnet.Cyan)} (ID #{newLaw.Id.ToString("N0", actor)}) for the {crime.DescribeEnum().ColourValue()} crime type.");
            return true;
        }

        if (cmd.EqualToAny("delete", "del", "remove", "remove"))
        {
            if (command.IsFinished)
            {
                actor.OutputHandler.Send("Which law do you want to delete?");
                return false;
            }

            ILaw law = long.TryParse(command.PopSpeech(), out long lvalue)
                ? _laws.FirstOrDefault(x => x.Id == lvalue)
                : _laws.FirstOrDefault(x => x.Name.EqualTo(command.Last)) ?? _laws.FirstOrDefault(x =>
                    x.Name.StartsWith(command.Last, StringComparison.InvariantCultureIgnoreCase));
            if (law == null)
            {
                actor.OutputHandler.Send("There is no such law.");
                return false;
            }

            actor.OutputHandler.Send(
                $"Are you sure you want to delete the {law.Name.Colour(Telnet.Green)} law? This action is permanent, and will delete all associated crimes.");
            actor.AddEffect(new Accept(actor, new GenericProposal
            {
                AcceptAction = text =>
                {
                    actor.OutputHandler.Send($"You delete the {law.Name.Colour(Telnet.Green)} law.");
                    RemoveLaw(law);
                    law.Delete();
                },
                RejectAction = text =>
                {
                    actor.OutputHandler.Send($"You decide not to delete the {law.Name.Colour(Telnet.Green)} law.");
                },
                ExpireAction = () =>
                {
                    actor.OutputHandler.Send($"You decide not to delete the {law.Name.Colour(Telnet.Green)} law.");
                },
                DescriptionString = $"Deleting the {law.Name.Colour(Telnet.Green)} law.",
                Keywords = new List<string> { "delete", "enforcement", "law" }
            }), TimeSpan.FromSeconds(120));
            return true;
        }

        ILaw editingLaw = long.TryParse(cmd, out long value)
            ? _laws.FirstOrDefault(x => x.Id == value)
            : _laws.FirstOrDefault(x => x.Name.EqualTo(cmd)) ?? _laws.FirstOrDefault(x =>
                x.Name.StartsWith(cmd, StringComparison.InvariantCultureIgnoreCase));
        if (editingLaw == null)
        {
            actor.OutputHandler.Send("This legal authority has no such law.");
            return false;
        }

        return editingLaw.BuildingCommand(actor, command);
    }

    private bool BuildingCommandEnforcement(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"You can either specify the {"new".ColourCommand()} or {"delete".ColourCommand()} keywords, or specify an ID to edit an existing enforcement authority.");
            return false;
        }

        string cmd = command.PopSpeech();
        if (cmd.EqualToAny("new", "create", "add"))
        {
            if (command.IsFinished)
            {
                actor.OutputHandler.Send("What name do you want to give to the new enforcement authority?");
                return false;
            }

            string newName = command.SafeRemainingArgument.TitleCase();
            if (_enforcementAuthorities.Any(x => x.Name.EqualTo(newName)))
            {
                actor.OutputHandler.Send(
                    "There is already an enforcement authority with that name. Enforcement authorities must have unique names.");
                return false;
            }

            EnforcementAuthority newAuthority = new(newName, this);
            _enforcementAuthorities.Add(newAuthority);
            actor.OutputHandler.Send(
                $"You create a new enforcement authority called {newName.Colour(Telnet.Cyan)} with ID #{newAuthority.Id.ToString("N0", actor)}.");
            Changed = true;
            return true;
        }

        if (cmd.EqualToAny("delete", "del", "remove", "remove"))
        {
            if (command.IsFinished)
            {
                actor.OutputHandler.Send("Which enforcement authority do you want to delete?");
                return false;
            }

            IEnforcementAuthority enforcement = long.TryParse(command.PopSpeech(), out long lvalue)
                ? _enforcementAuthorities.FirstOrDefault(x => x.Id == lvalue)
                : _enforcementAuthorities.FirstOrDefault(x => x.Name.EqualTo(command.Last)) ??
                  _enforcementAuthorities.FirstOrDefault(x =>
                      x.Name.StartsWith(command.Last, StringComparison.InvariantCultureIgnoreCase));
            if (enforcement == null)
            {
                actor.OutputHandler.Send("There is no such enforcement authority.");
                return false;
            }

            actor.OutputHandler.Send(
                $"Are you sure you want to delete the {enforcement.Name.Colour(Telnet.Green)} enforcement authority? This action is permanent, and will delete all associated laws and crimes.");
            actor.AddEffect(new Accept(actor, new GenericProposal
            {
                AcceptAction = text =>
                {
                    actor.OutputHandler.Send(
                        $"You delete the {enforcement.Name.Colour(Telnet.Green)} enforcement authority.");
                    _enforcementAuthorities.Remove(enforcement);
                    enforcement.Delete();
                    // TODO - anything to do with stopping existing enforcers?
                },
                RejectAction = text =>
                {
                    actor.OutputHandler.Send(
                        $"You decide not to delete the {enforcement.Name.Colour(Telnet.Green)} enforcement authority.");
                },
                ExpireAction = () =>
                {
                    actor.OutputHandler.Send(
                        $"You decide not to delete the {enforcement.Name.Colour(Telnet.Green)} enforcement authority.");
                },
                DescriptionString = $"Deleting the {enforcement.Name.Colour(Telnet.Green)} enforcement authority.",
                Keywords = new List<string> { "delete", "enforcement", "authority", "enforcementauthority" }
            }), TimeSpan.FromSeconds(120));
            return true;
        }

        IEnforcementAuthority editingenforcement = long.TryParse(cmd, out long value)
            ? _enforcementAuthorities.FirstOrDefault(x => x.Id == value)
            : _enforcementAuthorities.FirstOrDefault(x => x.Name.EqualTo(cmd)) ??
              _enforcementAuthorities.FirstOrDefault(x =>
                  x.Name.StartsWith(cmd, StringComparison.InvariantCultureIgnoreCase));
        if (editingenforcement == null)
        {
            actor.OutputHandler.Send("This legal authority has no such enforcement authority.");
            return false;
        }

        return editingenforcement.BuildingCommand(actor, command);
    }

    private bool BuildingCommandClass(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"You can either specify the {"new".ColourCommand()} or {"delete".ColourCommand()} keywords, or specify an ID to edit an existing legal class.");
            return false;
        }

        string cmd = command.PopSpeech();
        if (cmd.EqualToAny("new", "create", "add"))
        {
            if (command.IsFinished)
            {
                actor.OutputHandler.Send("What name do you want to give to the new legal class?");
                return false;
            }

            string newName = command.PopSpeech().TitleCase();
            if (_legalClasses.Any(x => x.Name.EqualTo(newName)))
            {
                actor.OutputHandler.Send(
                    "There is already a legal class with that name. Legal classes must have unique names.");
                return false;
            }

            if (command.IsFinished)
            {
                actor.OutputHandler.Send("Which prog do you want to use to determine membership in this legal class?");
                return false;
            }

            IFutureProg prog = long.TryParse(command.PopSpeech(), out long progid)
                ? Gameworld.FutureProgs.Get(progid)
                : Gameworld.FutureProgs.GetByName(command.Last);
            if (prog == null)
            {
                actor.OutputHandler.Send("There is no such prog.");
                return false;
            }

            if (!prog.ReturnType.CompatibleWith(ProgVariableTypes.Boolean))
            {
                actor.OutputHandler.Send("You must supply a prog that returns a boolean.");
                return false;
            }

            if (!prog.MatchesParameters(new[] { ProgVariableTypes.Character }))
            {
                actor.OutputHandler.Send("You must supply a prog that accepts a single character parameter.");
                return false;
            }

            LegalClass newClass = new(newName, this, prog);
            AddLegalClass(newClass);
            actor.OutputHandler.Send(
                $"You create a new legal class called {newClass.Name.Colour(Telnet.Cyan)}, with ID #{newClass.Id.ToString("N0", actor)} that uses the {prog.MXPClickableFunctionNameWithId()} prog to determine membership.");
            return true;
        }

        if (cmd.EqualToAny("delete", "del", "remove", "remove"))
        {
            if (command.IsFinished)
            {
                actor.OutputHandler.Send("Which legal class do you want to delete?");
                return false;
            }

            ILegalClass legalClass = long.TryParse(command.PopSpeech(), out long lvalue)
                ? _legalClasses.FirstOrDefault(x => x.Id == lvalue)
                : _legalClasses.FirstOrDefault(x => x.Name.EqualTo(command.Last)) ?? _legalClasses.FirstOrDefault(x =>
                    x.Name.StartsWith(command.Last, StringComparison.InvariantCultureIgnoreCase));
            if (legalClass == null)
            {
                actor.OutputHandler.Send("There is no such legal class.");
                return false;
            }

            actor.OutputHandler.Send(
                $"Are you sure you want to delete the {legalClass.Name.Colour(Telnet.Green)} legal class? This action is permanent, and will delete all associated laws and crimes.");
            actor.AddEffect(new Accept(actor, new GenericProposal
            {
                AcceptAction = text =>
                {
                    actor.OutputHandler.Send($"You delete the {legalClass.Name.Colour(Telnet.Green)} legal class.");
                    RemoveLegalClass(legalClass);
                    legalClass.Delete();
                    foreach (ILaw law in _laws.ToList())
                    {
                        law.RemoveAllReferencesTo(legalClass);
                    }

                    foreach (IEnforcementAuthority enforcement in _enforcementAuthorities)
                    {
                        enforcement.RemoveAllReferencesTo(legalClass);
                    }
                },
                RejectAction = text =>
                {
                    actor.OutputHandler.Send(
                        $"You decide not to delete the {legalClass.Name.Colour(Telnet.Green)} legal class.");
                },
                ExpireAction = () =>
                {
                    actor.OutputHandler.Send(
                        $"You decide not to delete the {legalClass.Name.Colour(Telnet.Green)} legal class.");
                },
                DescriptionString = $"Deleting the {legalClass.Name.Colour(Telnet.Green)} legal class.",
                Keywords = new List<string> { "delete", "legal", "class", "legalclass" }
            }), TimeSpan.FromSeconds(120));
            return true;
        }

        ILegalClass legal = long.TryParse(cmd, out long value)
            ? _legalClasses.FirstOrDefault(x => x.Id == value)
            : _legalClasses.FirstOrDefault(x => x.Name.EqualTo(cmd)) ?? _legalClasses.FirstOrDefault(x =>
                x.Name.StartsWith(cmd, StringComparison.InvariantCultureIgnoreCase));
        if (legal == null)
        {
            actor.OutputHandler.Send("This legal authority has no such legal class.");
            return false;
        }

        return legal.BuildingCommand(actor, command);
    }

    private bool BuildingCommandZone(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which zone do you want to add or remove from this legal authority's enforcement area?");
            return false;
        }

        IZone zone = long.TryParse(command.PopSpeech(), out long value)
            ? Gameworld.Zones.Get(value)
            : Gameworld.Zones.GetByName(command.Last);
        if (zone == null)
        {
            actor.OutputHandler.Send("There is no such zone.");
            return false;
        }

        if (_enforcementZones.Contains(zone))
        {
            _enforcementZones.Remove(zone);
            actor.OutputHandler.Send(
                $"This legal authority will no longer enforce its laws in the {zone.Name.Colour(Telnet.Cyan)} zone.");
            Changed = true;
            return true;
        }

        _enforcementZones.Add(zone);
        actor.OutputHandler.Send(
            $"This legal authority will now enforce its laws in the {zone.Name.Colour(Telnet.Cyan)} zone.");
        Changed = true;
        return true;
    }

    private bool BuildingCommandName(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What did you want to rename this legal authority?");
            return false;
        }

        string name = command.PopSpeech().TitleCase();
        if (Gameworld.LegalAuthorities.Any(x => x.Name.EqualTo(name)))
        {
            actor.OutputHandler.Send(
                "There is already a legal authority so-named. Legal authority names must be unique.");
            return false;
        }

        _name = name;
        Changed = true;
        return true;
    }

    private bool BuildingCommandPrepareLocation(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which location do you want to set as the preparing location for enforcer patrols in this legal authority's area? This would typically be an armoury or somewhere they could find their equipment.");
            return false;
        }

        if (command.PeekSpeech().EqualTo("here"))
        {
            PreparingLocation = actor.Location;
            Changed = true;
            actor.OutputHandler.Send(
                $"You set your current location as the enforcer preparing location for patrols in the {Name.ColourName()} legal authority.");
            return true;
        }

        if (!long.TryParse(command.SafeRemainingArgument, out long value))
        {
            actor.OutputHandler.Send(
                $"You must either use the keyword {"here".ColourCommand()} or specify the ID# of a room.");
            return false;
        }

        IRoom location = Gameworld.Rooms.Get(value);
        if (location == null)
        {
            actor.OutputHandler.Send("There is no such location.");
            return false;
        }

        PreparingLocation = location;
        Changed = true;
        actor.OutputHandler.Send(
            $"The {Name.ColourName()} legal authority will now use the location {location.HowSeen(actor)} as its preparation location for enforcer patrols.");
        return true;
    }

    private bool BuildingCommandMarshalLocation(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which location do you want to set as the marshal location for enforcer patrols in this legal authority's area? This is where patrols launch from once ready.");
            return false;
        }

        if (command.PeekSpeech().EqualTo("here"))
        {
            MarshallingLocation = actor.Location;
            Changed = true;
            actor.OutputHandler.Send(
                $"You set your current location as the enforcer marshal location for patrols in the {Name.ColourName()} legal authority.");
            return true;
        }

        if (!long.TryParse(command.SafeRemainingArgument, out long value))
        {
            actor.OutputHandler.Send(
                $"You must either use the keyword {"here".ColourCommand()} or specify the ID# of a room.");
            return false;
        }

        IRoom location = Gameworld.Rooms.Get(value);
        if (location == null)
        {
            actor.OutputHandler.Send("There is no such location.");
            return false;
        }

        MarshallingLocation = location;
        Changed = true;
        actor.OutputHandler.Send(
            $"The {Name.ColourName()} legal authority will now use the location {location.HowSeen(actor)} as its marshal location for enforcer patrols.");
        return true;
    }

    private bool BuildingCommandEnforcerStowingLocation(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which location do you want to set as the stowing location for enforcers in this legal authority's area? This is where enforcers will go when they're not on a patrol.");
            return false;
        }

        if (command.PeekSpeech().EqualTo("here"))
        {
            EnforcerStowingLocation = actor.Location;
            Changed = true;
            actor.OutputHandler.Send(
                $"You set your current location as the enforcer stowing location for enforcers in the {Name.ColourName()} legal authority.");
            return true;
        }

        if (!long.TryParse(command.SafeRemainingArgument, out long value))
        {
            actor.OutputHandler.Send(
                $"You must either use the keyword {"here".ColourCommand()} or specify the ID# of a room.");
            return false;
        }

        IRoom location = Gameworld.Rooms.Get(value);
        if (location == null)
        {
            actor.OutputHandler.Send("There is no such location.");
            return false;
        }

        EnforcerStowingLocation = location;
        Changed = true;
        actor.OutputHandler.Send(
            $"The {Name.ColourName()} legal authority will now use the location {location.HowSeen(actor)} as its stowing location for enforcers.");
        return true;
    }

    private bool BuildingCommandPrisonLocation(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which location do you want to set as the prison location for this legal authority? This is where prisoners will be dragged to before being thrown in a cell.");
            return false;
        }

        if (command.PeekSpeech().EqualTo("here"))
        {
            PrisonLocation = actor.Location;
            Changed = true;
            actor.OutputHandler.Send(
                $"You set your current location as the prison location for patrols in the {Name.ColourName()} legal authority.");
            return true;
        }

        if (!long.TryParse(command.SafeRemainingArgument, out long value))
        {
            actor.OutputHandler.Send(
                $"You must either use the keyword {"here".ColourCommand()} or specify the ID# of a room.");
            return false;
        }

        IRoom location = Gameworld.Rooms.Get(value);
        if (location == null)
        {
            actor.OutputHandler.Send("There is no such location.");
            return false;
        }

        PrisonLocation = location;
        Changed = true;
        actor.OutputHandler.Send(
            $"The {Name.ColourName()} legal authority will now use the location {location.HowSeen(actor)} as its prison location.");
        return true;
    }

    private bool BuildingCommandPrisonBelongingsLocation(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which location do you want to set as the prison belongings storage location for this legal authority? This is where bundles of belongings for prisoners will be stored.");
            return false;
        }

        if (command.PeekSpeech().EqualTo("here"))
        {
            PrisonerBelongingsStorageLocation = actor.Location;
            Changed = true;
            actor.OutputHandler.Send(
                $"You set your current location as the prison belongings storage location for patrols in the {Name.ColourName()} legal authority.");
            return true;
        }

        if (!long.TryParse(command.SafeRemainingArgument, out long value))
        {
            actor.OutputHandler.Send(
                $"You must either use the keyword {"here".ColourCommand()} or specify the ID# of a room.");
            return false;
        }

        IRoom location = Gameworld.Rooms.Get(value);
        if (location == null)
        {
            actor.OutputHandler.Send("There is no such location.");
            return false;
        }

        PrisonerBelongingsStorageLocation = location;
        Changed = true;
        actor.OutputHandler.Send(
            $"The {Name.ColourName()} legal authority will now use the location {location.HowSeen(actor)} as its prison belongings storage location.");
        return true;
    }

    private bool BuildingCommandPrisonReleaseLocation(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which location do you want to set as the prison release location for this legal authority? This is where prisoners will be released from their cells.");
            return false;
        }

        if (command.PeekSpeech().EqualTo("here"))
        {
            PrisonReleaseLocation = actor.Location;
            Changed = true;
            actor.OutputHandler.Send(
                $"You set your current location as the prison release location for patrols in the {Name.ColourName()} legal authority.");
            return true;
        }

        if (!long.TryParse(command.SafeRemainingArgument, out long value))
        {
            actor.OutputHandler.Send(
                $"You must either use the keyword {"here".ColourCommand()} or specify the ID# of a room.");
            return false;
        }

        IRoom location = Gameworld.Rooms.Get(value);
        if (location == null)
        {
            actor.OutputHandler.Send("There is no such location.");
            return false;
        }

        PrisonReleaseLocation = location;
        Changed = true;
        actor.OutputHandler.Send(
            $"The {Name.ColourName()} legal authority will now use the location {location.HowSeen(actor)} as its prison release location.");
        return true;
    }

    private bool BuildingCommandRoomLocation(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                "Which location do you want to toggle as a holding room for this legal authority?");
            return false;
        }

        IRoom location;
        if (command.PeekSpeech().EqualTo("here"))
        {
            location = actor.Location;
        }
        else
        {
            if (!long.TryParse(command.SafeRemainingArgument, out long value))
            {
                actor.OutputHandler.Send(
                    $"You must either use the keyword {"here".ColourCommand()} or specify the ID# of a room.");
                return false;
            }

            location = Gameworld.Rooms.Get(value);
            if (location == null)
            {
                actor.OutputHandler.Send("There is no such location.");
                return false;
            }
        }

        if (RoomLocations.Contains(location))
        {
            _roomLocations.Remove(location);
            actor.OutputHandler.Send(
                $"The {Name.ColourName()} legal authority will no longer use the location {location.HowSeen(actor)} as a holding room.");
        }
        else
        {
            _roomLocations.Add(location);
            actor.OutputHandler.Send(
                $"The {Name.ColourName()} legal authority will now use the location {location.HowSeen(actor)} as a holding room.");
        }

        Changed = true;
        return true;
    }

    private bool BuildingCommandPlayersKnowCrimes(ICharacter actor, StringStack command)
    {
        PlayersKnowTheirCrimes = !PlayersKnowTheirCrimes;
        Changed = true;
        actor.OutputHandler.Send(
            $"Players will {(PlayersKnowTheirCrimes ? "now" : "no longer")} know what crimes they have committed.");
        return true;
    }

    public string Show(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Legal Authority #{Id.ToString("N0", actor)} - {Name.Colour(Telnet.Cyan)}");
        sb.AppendLine();
        sb.AppendLine($"Legal Classes:");
        if (_legalClasses.Any())
        {
            foreach (ILegalClass legal in _legalClasses)
            {
                sb.AppendLine($"\t#{legal.Id.ToString("N0", actor)}) {legal.Name.ColourName()}");
            }
        }
        else
        {
            sb.AppendLine("\tNone.");
        }

        sb.AppendLine();
        sb.AppendLine("Enforcement Authorities:");
        if (_enforcementAuthorities.Any())
        {
            foreach (IEnforcementAuthority authority in _enforcementAuthorities)
            {
                sb.AppendLine($"\t#{authority.Id.ToString("N0", actor)}) {authority.Name.ColourName()}");
            }
        }
        else
        {
            sb.AppendLine("\tNone.");
        }

        sb.AppendLine();
        sb.AppendLine($"Enforcement Zones:");
        if (_enforcementZones.Any())
        {
            foreach (IZone zone in _enforcementZones)
            {
                sb.AppendLine($"\t#{zone.Id.ToString("N0", actor)}) {zone.Name.ColourName()}");
            }
        }
        else
        {
            sb.AppendLine("\tNone.");
        }

        sb.AppendLine();
        sb.AppendLine("Patrol Routes:");
        if (_patrolRoutes.Any())
        {
            foreach (IPatrolRoute route in _patrolRoutes)
            {
                sb.AppendLine(
                    $"\t#{route.Id.ToString("N0", actor)}) {route.Name.ColourName()}{(Patrols.Any(x => x.PatrolRoute == route) ? " [active]".Colour(Telnet.BoldBlue) : "")}"); // TODO - show if active
            }
        }
        else
        {
            sb.AppendLine("\tNone.");
        }

        sb.AppendLine();

        sb.AppendLine($"Laws In Force: {_laws.Count.ToString("N0", actor).ColourValue()}");
        sb.AppendLine($"Known Crimes: {_knownCrimes.Count.ToString("N0", actor).ColourValue()}");
        sb.AppendLine($"Unknown Crimes: {_unknownCrimes.Count.ToString("N0", actor).ColourValue()}");
        sb.AppendLine($"Stale Crimes: {_staleCrimes.Count.ToString("N0", actor).ColourValue()}");
        sb.AppendLine($"Resolved Crimes: {_resolvedCrimes.Count.ToString("N0", actor).ColourValue()}");
        sb.AppendLine($"Players Know Their Crimes: {PlayersKnowTheirCrimes.ToColouredString()}");
        sb.AppendLine($"Auto Convict: {AutomaticallyConvict.ToColouredString()}");
        sb.AppendLine($"Auto Convict Timeframe: {AutomaticConvictionTime.Describe(actor).ColourValue()}");
        sb.AppendLine(
            $"Bail Calculation Prog: {BailCalculationProg?.MXPClickableFunctionName() ?? "None".Colour(Telnet.Red)}");
        sb.AppendLine($"Bank Account: {BankAccount?.AccountReference.ColourValue() ?? "None".Colour(Telnet.Red)}");
        sb.AppendLine($"Virtual Cash: {Currency.Describe(CashBalance, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
        sb.AppendLine(
            $"Discord Channel: {DiscordChannelId?.ToString("N", actor).ColourValue() ?? "None".ColourError()}");
        sb.AppendLine();
        sb.AppendLine($"On Arrest Prog: {OnPrisonerHeld?.MXPClickableFunctionName() ?? "None".Colour(Telnet.Red)}");
        sb.AppendLine(
            $"On Imprison Prog: {OnPrisonerImprisoned?.MXPClickableFunctionName() ?? "None".Colour(Telnet.Red)}");
        sb.AppendLine(
            $"On Release Prog: {OnPrisonerReleased?.MXPClickableFunctionName() ?? "None".Colour(Telnet.Red)}");
        sb.AppendLine();
        sb.AppendLine(
            $"Enforcer Stowing Location: {EnforcerStowingLocation?.GetFriendlyReference(actor) ?? "None".Colour(Telnet.Red)}");
        sb.AppendLine(
            $"Patrol Preparation Location: {PreparingLocation?.GetFriendlyReference(actor) ?? "None".Colour(Telnet.Red)}");
        sb.AppendLine(
            $"Patrol Marshalling Location: {MarshallingLocation?.GetFriendlyReference(actor) ?? "None".Colour(Telnet.Red)}");
        sb.AppendLine($"Prison Location: {PrisonLocation?.GetFriendlyReference(actor) ?? "None".Colour(Telnet.Red)}");
        sb.AppendLine(
            $"Prison Release Location: {PrisonReleaseLocation?.GetFriendlyReference(actor) ?? "None".Colour(Telnet.Red)}");
        sb.AppendLine(
            $"Prison Belongings Location: {PrisonerBelongingsStorageLocation?.GetFriendlyReference(actor) ?? "None".Colour(Telnet.Red)}");
        sb.AppendLine($"Courtroom: {CourtLocation?.GetFriendlyReference(actor) ?? "None".Colour(Telnet.Red)}");
        sb.AppendLine($"Jail Entry: {JailLocation?.GetFriendlyReference(actor) ?? "None".Colour(Telnet.Red)}");
        sb.AppendLine();
        sb.AppendLine($"Holding Rooms:");
        foreach (IRoom room in _roomLocations)
        {
            sb.AppendLine($"\t{room.GetFriendlyReference(actor)}");
        }

        sb.AppendLine();
        sb.AppendLine($"Jail Locations:");
        foreach (IRoom room in _jailLocations)
        {
            sb.AppendLine($"\t{room.GetFriendlyReference(actor)}");
        }

        return sb.ToString();
    }

    #endregion
}
