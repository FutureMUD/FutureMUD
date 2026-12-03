using MudSharp.Economy.Payment;
using MoreLinq.Extensions;
using MudSharp.Character.Name;
using MudSharp.Community;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Effects.Concrete;
using MudSharp.Framework.Save;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.Models;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp.Economy.Banking;

public partial class Bank : SaveableItem, IBank, ILazyLoadDuringIdleTime
{
#nullable enable
    public static (IBankAccount? Account, string Error) FindBankAccount(string accTarget, IBank? homeBank, ICharacter? character)
    {
        if (accTarget.Split(':').Length == 2)
        {
            string[] split = accTarget.Split(':');
            IBank? bankTarget = Futuremud.Games.First().Banks.GetByName(split[0]) ??
                             Futuremud.Games.First().Banks.FirstOrDefault(x =>
                                 x.Code.StartsWith(split[0], StringComparison.InvariantCultureIgnoreCase));
            if (bankTarget == null)
            {
                return (null, $"There is no bank with the name or bank code '{split[0].ColourValue()}'.");
            }

            if (!int.TryParse(split[1], out int accn) || accn <= 0)
            {
                return (null, "The account number to transfer money into must be a number greater than zero.");
            }

            IBankAccount? accountTarget = bankTarget.BankAccounts.FirstOrDefault(x =>
                x.AccountNumber == accn && x.AccountStatus == BankAccountStatus.Active);
            if (accountTarget == null)
            {
                return (null,
                    $"The supplied account number is not a valid account number for {bankTarget.Name.ColourName()}.");
            }

            return (accountTarget, string.Empty);
        }

        if (homeBank != null)
        {
            _ = int.TryParse(accTarget, out int accn);

            IBankAccount? accountTarget = homeBank.BankAccounts.FirstOrDefault(x =>
                (x.AccountNumber == accn || (x.Name.StartsWith(accTarget, StringComparison.InvariantCultureIgnoreCase) &&
                                             (character is null || x.IsAuthorisedAccountUser(character))))
                && x.AccountStatus == BankAccountStatus.Active);
            if (accountTarget == null)
            {
                return (null,
                    $"The supplied account number or alias is not a valid account number for {homeBank.Name.ColourName()}.");
            }

            return (accountTarget, string.Empty);
        }

        return (null, $"You must specify a bank account in the form {"bankcode:account#".Colour(Telnet.BoldCyan)} or the alias of a bank account you control.");
    }
#nullable restore

    public Bank(Models.Bank bank, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _id = bank.Id;
        _name = bank.Name;
        PrimaryCurrency = Gameworld.Currencies.Get(bank.PrimaryCurrencyId);
        EconomicZone = Gameworld.EconomicZones.Get(bank.EconomicZoneId);
        Code = bank.Code;
        MaximumBankAccountsPerCustomer = bank.MaximumBankAccountsPerCustomer;
        foreach (BankCurrencyReserve item in bank.BankCurrencyReserves)
        {
            CurrencyReserves[Gameworld.Currencies.Get(item.CurrencyId)] += item.Amount;
        }

        foreach (BankExchangeRate rate in bank.BankExchangeRates)
        {
            ExchangeRates
                    [(Gameworld.Currencies.Get(rate.FromCurrencyId), Gameworld.Currencies.Get(rate.ToCurrencyId))] =
                rate.ExchangeRate;
        }

        foreach (Models.BankAccountType type in bank.BankAccountTypes)
        {
            _bankAccountTypes.Add(new BankAccountType(type, this));
        }

        foreach (Models.BankAccount account in bank.BankAccounts)
        {
            _bankAccounts.Add(new BankAccount(account, this));
        }

        foreach (BankManager manager in bank.BankManagers)
        {
            _bankManagerIds.Add(manager.CharacterId);
        }

        foreach (BankBranch branch in bank.BankBranches)
        {
            _branchIds.Add(branch.RoomId);
        }

        Gameworld.SaveManager.AddLazyLoad(this);
    }

    public Bank(IFuturemud gameworld, string name, string code, IEconomicZone zone)
    {
        Gameworld = gameworld;
        _name = name;
        Code = code;
        EconomicZone = zone;
        PrimaryCurrency = zone.Currency;
        MaximumBankAccountsPerCustomer = Gameworld.GetStaticInt("DefaultMaximumBankAccountsPerCustomer");
        using (new FMDB())
        {
            Models.Bank dbitem = new()
            {
                Name = name,
                Code = code,
                PrimaryCurrencyId = PrimaryCurrency.Id,
                EconomicZoneId = EconomicZone.Id,
                MaximumBankAccountsPerCustomer = MaximumBankAccountsPerCustomer
            };
            FMDB.Context.Banks.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    public override string FrameworkItemType => "Bank";

    public override void Save()
    {
        Models.Bank dbitem = FMDB.Context.Banks.Find(Id);
        dbitem.Name = Name;
        dbitem.PrimaryCurrencyId = PrimaryCurrency.Id;
        dbitem.EconomicZoneId = EconomicZone.Id;
        dbitem.Code = Code;
        dbitem.MaximumBankAccountsPerCustomer = MaximumBankAccountsPerCustomer;

        FMDB.Context.BankCurrencyReserves.RemoveRange(dbitem.BankCurrencyReserves);
        foreach (KeyValuePair<ICurrency, decimal> item in CurrencyReserves)
        {
            dbitem.BankCurrencyReserves.Add(new BankCurrencyReserve
            {
                Bank = dbitem,
                CurrencyId = item.Key.Id,
                Amount = item.Value
            });
        }

        FMDB.Context.BankExchangeRates.RemoveRange(dbitem.BankExchangeRates);
        foreach (KeyValuePair<(ICurrency From, ICurrency To), decimal> item in ExchangeRates)
        {
            dbitem.BankExchangeRates.Add(new BankExchangeRate
            {
                Bank = dbitem,
                FromCurrencyId = item.Key.From.Id,
                ToCurrencyId = item.Key.To.Id,
                ExchangeRate = item.Value
            });
        }

        FMDB.Context.BankManagers.RemoveRange(dbitem.BankManagers);
        foreach (long item in _bankManagerIds)
        {
            dbitem.BankManagers.Add(new BankManager
            {
                Bank = dbitem,
                CharacterId = item
            });
        }

        FMDB.Context.BankBranches.RemoveRange(dbitem.BankBranches);
        foreach (long item in _branchIds)
        {
            dbitem.BankBranches.Add(new BankBranch
            {
                Bank = dbitem,
                RoomId = item
            });
        }

        Changed = false;
    }

    private const string BuildingCommandHelp = @"You can use the following options with this command:

	#3name <name>#0 - renames this bank
	#3code <code>#0 - changes the code for bank transactions
	#3zone <zone>#0 - changes the economic zone
	#3maximumaccounts <##>#0 - sets the max number of accounts per customer
	#3manager <who|id>#0 - toggles someone being a bank manager
	#3branch#0 - toggles your current location as a bank branch
	Use #3bank accounts#0 for accessible accounts, or #3bank manager accounts#0 and #3bank manager account <account>#0 with manager authority at a branch. These are operational commands, not #3bank set#0 options.
	#3type add <name>#0 - creates a new bank account type
	Account-type deletion is unsupported because existing accounts and transaction history retain references to their types.
	#3type view <which>#0 - views a bank account type
	#3type <which> <...>#0 - edits the properties of a bank account type";

    public bool BuildingCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "name":
                return BuildingCommandName(actor, command);
            case "code":
                return BuildingCommandCode(actor, command);
            case "zone":
                return BuildingCommandZone(actor, command);
            case "maxaccounts":
            case "maximumaccounts":
                return BuildingCommandMaximumAccounts(actor, command);
            case "type":
            case "accounttype":
                return BuildingCommandAccountType(actor, command);
            case "manager":
                return BuildingCommandManager(actor, command);
            case "branch":
                return BuildingCommandBranch(actor, command);
            default:
                actor.OutputHandler.Send(BuildingCommandHelp.SubstituteANSIColour());
                return false;
        }
    }

    private bool BuildingCommandBranch(ICharacter actor, StringStack command)
    {
        if (BranchLocations.Contains(actor.Location))
        {
            if (_branchLocations.Count == 1 && Lending.LoanService.NeedsServicing(EconomicZone, this))
            {
                actor.OutputHandler.Send("Open another branch first so borrowers can continue servicing their loans.");
                return false;
            }
            _branchLocations.Remove(actor.Location);
            _branchIds.Remove(actor.Location.Id);
            actor.Location.RoomRequestsDeletion -= Branch_RoomRequestsDeletion;
            actor.Location.RoomProposedForDeletion -= BranchDeletionProposed;
            Changed = true;
            actor.OutputHandler.Send($"Your current location is no longer a branch for {Name.ColourName()}.");
            return true;
        }

        _branchLocations.Add(actor.Location);
        _branchIds.Add(actor.Location.Id);
        actor.Location.RoomRequestsDeletion -= Branch_RoomRequestsDeletion;
        actor.Location.RoomRequestsDeletion += Branch_RoomRequestsDeletion;
        actor.Location.RoomProposedForDeletion += BranchDeletionProposed;
        Changed = true;
        actor.OutputHandler.Send($"Your current location is now a branch for {Name.ColourName()}.");
        return true;
    }

    private bool BuildingCommandManager(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Who would you like to toggle being a bank manager for this bank?");
            return false;
        }

        ICharacter target = actor.TargetActor(command.SafeRemainingArgument);
        if (target == null)
        {
            if (!long.TryParse(command.SafeRemainingArgument, out long id))
            {
                actor.OutputHandler.Send("You don't see anyone like that.");
                return false;
            }

            target = Gameworld.TryGetCharacter(id, true);
            if (target == null)
            {
                actor.OutputHandler.Send("There is no character with that Id.");
                return false;
            }
        }

        if (_bankManagerIds.Contains(CharacterInstanceIdentityComparer.IdentityId(target)))
        {
            RemoveManager(target);
            actor.OutputHandler.Send(
                $"{target.HowSeen(actor, true, flags: PerceiveIgnoreFlags.IgnoreSelf)} will no longer be a manager for {Name.ColourName()}.");
            return true;
        }

        AddManager(target);
        actor.OutputHandler.Send(
            $"{target.HowSeen(actor, true, flags: PerceiveIgnoreFlags.IgnoreSelf)} is now a manager for {Name.ColourName()}.");
        return true;
    }

    private bool BuildingCommandAccountType(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "add":
            case "new":
            case "create":
                return BuildingCommandAccounTypeNew(actor, command);
            case "delete":
            case "remove":
            case "rem":
            case "del":
                return BuildingCommandAccountTypeDelete(actor, command);
            case "view":
            case "show":
                return BuildingCommandAccountTypeShow(actor, command);
        }

        IBankAccountType type = BankAccountTypes.GetByNameOrAbbreviation(command.Last);
        if (type == null)
        {
            actor.OutputHandler.Send(
                @$"You must either use the {"add".ColourCommand()}, {"remove".ColourCommand()} or {"view".ColourCommand()} keywords, or specify the name of an existing account to edit.");
            return false;
        }

        return type.BuildingCommand(actor, command);
    }

    private bool BuildingCommandAccountTypeShow(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which account type would you like to view?");
            return false;
        }

        IBankAccountType type = BankAccountTypes.GetByNameOrAbbreviation(command.SafeRemainingArgument);
        if (type == null)
        {
            actor.OutputHandler.Send("There is no such account type to view.");
            return false;
        }

        actor.OutputHandler.Send(type.Show(actor));
        return true;
    }

    private bool BuildingCommandAccountTypeDelete(ICharacter actor, StringStack command)
    {
        actor.OutputHandler.Send("Bank account types cannot currently be deleted: existing accounts and transaction history retain references to them. Edit the existing type with bank set type <name> <setting> instead.");
        return false;
    }

    private bool BuildingCommandAccounTypeNew(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What name do you want to give to the new bank account type?");
            return false;
        }

        string name = command.PopSpeech().TitleCase();
        if (BankAccountTypes.Any(x => x.Name.EqualTo(name)))
        {
            actor.OutputHandler.Send(
                $"The {Name.ColourName()} bank already has a bank account type with that name. Names must be unique.");
            return false;
        }

        BankAccountType newAccount = new(this, name);
        _bankAccountTypes.Add(newAccount);
        actor.OutputHandler.Send($"You create a new bank account type called {name.ColourName()}.");
        return true;
    }

    private bool BuildingCommandMaximumAccounts(ICharacter actor, StringStack command)
    {
        if (command.IsFinished || !int.TryParse(command.SafeRemainingArgument, out int value) || value <= 0)
        {
            actor.OutputHandler.Send(
                "You must enter a valid number greater than zero for the maximum number of bank accounts per customer.");
            return false;
        }

        MaximumBankAccountsPerCustomer = value;
        Changed = true;
        actor.OutputHandler.Send(
            $"Each customer will now have a limit of {value.ToString("N0", actor).ColourValue()} {"account".Pluralise(value != 1)}.");
        return true;
    }

    private bool BuildingCommandZone(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which economic zone do you want to set as the linked zone for this bank?");
            return false;
        }

        IEconomicZone zone = Gameworld.EconomicZones.GetByIdOrName(command.SafeRemainingArgument);
        if (zone == null)
        {
            actor.OutputHandler.Send("There is no such economic zone.");
            return false;
        }

        if (EconomicZone == zone)
        {
            actor.OutputHandler.Send(
                $"The {EconomicZone.Name.ColourName()} economic zone is already the zone for this bank.");
            return false;
        }

        if (Lending.LoanService.NeedsServicing(EconomicZone, this))
        {
            actor.OutputHandler.Send("Settle outstanding lending business before changing the bank's economic zone.");
            return false;
        }
        EconomicZone = zone;
        PrimaryCurrency = zone.Currency;
        actor.OutputHandler.Send(
            $"The {Name.ColourName()} bank will now belong to the {EconomicZone.Name.ColourName()} economic zone. This may have also updated its currency.");
        Changed = true;
        return true;
    }

    private bool BuildingCommandCode(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What code do you want to give this bank for use in transactions?");
            return false;
        }

        string code = command.SafeRemainingArgument;
        if (Gameworld.Banks.Any(x => x.Code.EqualTo(code)))
        {
            actor.OutputHandler.Send("There is already a bank with that code. Codes must be unique.");
            return false;
        }

        Code = code;
        Changed = true;
        actor.OutputHandler.Send(
            $"The bank {Name.ColourName()} will now use the code {Code.ColourCommand()} in transactions.");
        return true;
    }

    private bool BuildingCommandName(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("What new name do you want to give to this bank?");
            return false;
        }

        string name = command.SafeRemainingArgument.TitleCase();
        if (Gameworld.Banks.Any(x => x.Name.EqualTo(name)))
        {
            actor.OutputHandler.Send("There is already a bank with that name. Names must be unique.");
            return false;
        }

        actor.OutputHandler.Send($"You rename the bank {_name.ColourName()} to {name.ColourName()}.");
        _name = name;
        Changed = true;
        return true;
    }

    public void ManagerCommand(ICharacter actor, StringStack command)
    {
        switch (command.PopForSwitch())
        {
            case "account":
                ManagerCommandAccount(actor, command);
                return;
            case "accounts":
                ManagerCommandAccounts(actor, command);
                return;
            case "balance":
                ManagerCommandBalance(actor, command);
                return;
            case "audit":
            case "logs":
            case "auditlogs":
            case "log":
            case "auditlog":
                ManagerCommandAuditLogs(actor, command);
                return;
            case "status":
                ManagerCommandStatus(actor, command);
                return;
            case "close":
                ManagerCommandClose(actor, command);
                return;
            case "credit":
                ManagerCommandCredit(actor, command);
                return;
            case "rollover":
                ManagerCommandRollover(actor, command);
                return;
            case "withdraw":
                ManagerCommandWithdrawal(actor, command);
                return;
            case "deposit":
                ManagerCommandDeposit(actor, command);
                return;
            case "exchange":
                ManagerCommandExchange(actor, command);
                return;
            default:
                actor.OutputHandler.Send(@"You can use the following options with the manager command:

	bank manager balance - shows information about the banks funds and liabilities
	bank manager audit [<who>] - shows audit logs (optionally for a specific person)
	bank manager status <account> <active|suspended|locked> - changes the status of a bank account
	bank manager close <account> - permanently closes an account (can get around restrictions)
	bank manager credit <account> <amount> <comment> - credits an existing account
	bank manager rollover <account> <newaccount> - closes an account and rolls balance into a new one
	bank manager withdraw <amount> - withdraws money from the cash reserves
	bank manager deposit <amount> - deposits money into the cash reserves
	bank manager exchange <from> <to> <rate> - sets the currency exchange rate");
                return;
        }
    }

    private void ManagerCommandAccounts(ICharacter actor, StringStack command)
    {
        List<IBankAccount> accounts = BankAccounts.ToList();
        while (!command.IsFinished)
        {
            string cmd = command.PopSpeech();
            if (cmd.Length > 1 && cmd[0] == '*')
            {
                cmd = cmd[1..];
                IBankAccountType type = BankAccountTypes.GetByNameOrAbbreviation(cmd);
                if (type is null)
                {
                    actor.OutputHandler.Send($"There is no such bank account type as {cmd.ColourCommand()}.");
                    return;
                }

                accounts = accounts.Where(x => x.BankAccountType == type).ToList();
                continue;
            }

            accounts = accounts.Where(x =>
                x.AccountOwner.Name.EqualTo(cmd) ||
                x.AccountOwner.Name.Contains(cmd, StringComparison.InvariantCultureIgnoreCase)).ToList();
        }

        actor.OutputHandler.Send(StringUtilities.GetTextTable(
            from account in accounts
            select new List<string>
            {
                account.AccountNumber.ToString("F0", actor),
                account.BankAccountType.Name,
                account.AccountOwner switch
                {
                    ICharacter ch => ch.PersonalName.GetName(NameStyle.FullName),
                    IClan clan => clan.FullName,
                    IShop shop => shop.Name,
                    _ => "Unknown"
                },
                account.AccountStatus.DescribeEnum(),
                account.Currency.Describe(account.CurrentBalance, CurrencyDescriptionPatternType.ShortDecimal),
                account.Currency.Describe(account.CurrentMonthInterest - account.CurrentMonthFees,
                    CurrencyDescriptionPatternType.ShortDecimal)
            },
            new List<string>
            {
                "Accn",
                "Type",
                "Owner",
                "Status",
                "Balance",
                "Pending"
            },
            actor,
            Telnet.BoldYellow
        ));
    }

    private void ManagerCommandAccount(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which bank account do you want to view?");
            return;
        }

        if (!int.TryParse(command.SafeRemainingArgument, out int accn) || accn <= 0)
        {
            actor.OutputHandler.Send("The account number you specify must be a number greater than zero.");
            return;
        }

        IBankAccount account = BankAccounts.FirstOrDefault(x => x.AccountNumber == accn);
        if (account is null)
        {
            actor.OutputHandler.Send("There is no such bank account.");
            return;
        }

        actor.OutputHandler.Send(account.Show(actor));
    }

    /// <inheritdoc />
    public void ReferenceDateOnDateChanged()
    {
        bool newMonth = EconomicZone.FinancialPeriodReferenceCalendar.CurrentDate.Day == 1 &&
                       !EconomicZone.FinancialPeriodReferenceCalendar.CurrentDate.IsIntercalaryDay()
            ;
        foreach (IBankAccount account in _bankAccounts)
        {
            if (account.AccountStatus != BankAccountStatus.Active)
            {
                continue;
            }

            account.BankAccountType.DoDailyAccountFees(account);
            if (newMonth)
            {
                account.FinaliseMonth();
            }
        }
    }

    private void ManagerCommandDeposit(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"How much money do you want to deposit into the currency reserves of {Name.ColourName()}?");
            return;
        }

        if (!actor.Currency.TryGetBaseCurrency(command.SafeRemainingArgument, out decimal amount) || amount <= 0M)
        {
            actor.OutputHandler.Send(
                $"The amount {command.SafeRemainingArgument.ColourCommand()} is not a valid amount of {actor.Currency.Name.ColourValue()}.");
            return;
        }

        if (!actor.IsAdministrator())
        {
            Dictionary<ICurrencyPile, Dictionary<ICoin, int>> targetCoins = actor.Currency.FindCurrency(
                actor.Body.HeldItems.SelectNotNull(x => x.GetItemType<ICurrencyPile>()),
                amount);
            if (!targetCoins.Any())
            {
                actor.OutputHandler.Send("You aren't holding any currency of that type.");
                return;
            }

            decimal coinValue = targetCoins.TotalValue();
            if (coinValue < amount)
            {
                actor.OutputHandler.Send(
                    $"You aren't holding enough money to make a deposit of that size.\nThe largest deposit that you could make is {actor.Currency.Describe(coinValue, CurrencyDescriptionPatternType.Short).ColourValue()}.");
                return;
            }

            decimal change = 0.0M;
            if (coinValue > amount)
            {
                change = coinValue - amount;
            }

            if (!CashPayment.TryPrepareCoins(actor.Currency, change, actor, out var coins)) return;

            foreach (KeyValuePair<ICurrencyPile, Dictionary<ICoin, int>> item in targetCoins)
            {
                if (!item.Key.RemoveCoins(item.Value.Select(x => Tuple.Create(x.Key, x.Value))))
                {
                    actor.Body.Take(item.Key.Parent);
                    item.Key.Parent.Delete();
                }
            }

            if (change > 0.0M)
            {
                IGameItem changeItem =
                    GameItems.Prototypes.CurrencyGameItemComponentProto.CreateNewCurrencyPile(actor.Currency,
                        coins);
                if (actor.Body.CanGet(changeItem, 0))
                {
                    actor.Body.Get(changeItem, silent: true);
                }
                else
                {
                    changeItem.InsertAtSource(actor, true);
                    actor.OutputHandler.Send("You couldn't hold your change, so it is on the ground.");
                }
            }
        }

        string moneyDescription = actor.Currency.Describe(amount, CurrencyDescriptionPatternType.Short)
                                    .ColourValue();
        actor.OutputHandler.Send($"You deposit {moneyDescription} into the currency reserves of {Name.ColourName()}.");
        actor.OutputHandler.Handle(new EmoteOutput(
            new Emote($"@ deposits {moneyDescription} into the currency reserves of {Name.ColourName()}.", actor,
                actor), flags: OutputFlags.SuppressSource | OutputFlags.SuppressObscured));
        CurrencyReserves[actor.Currency] += amount;
        InitialiseAuditLogs();
        _auditLogs.Add(new BankManagerAuditLog(this, actor,
            EconomicZone.ZoneForTimePurposes.DateTime(EconomicZone.FinancialPeriodReferenceCalendar),
            $"Deposited {moneyDescription} of {actor.Currency.Name.ColourName()}"));
        Changed = true;
    }

    private void ManagerCommandWithdrawal(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send(
                $"How much money do you want to withdraw from the currency reserves of {Name.ColourName()}?");
            return;
        }

        if (!actor.Currency.TryGetBaseCurrency(command.SafeRemainingArgument, out decimal amount) || amount <= 0M)
        {
            actor.OutputHandler.Send(
                $"The amount {command.SafeRemainingArgument.ColourCommand()} is not a valid amount of {actor.Currency.Name.ColourValue()}.");
            return;
        }

        if (CurrencyReserves[actor.Currency] < amount)
        {
            actor.OutputHandler.Send(
                $"There are insufficient reserves of {actor.Currency.Name.ColourValue()} to withdraw that much.\nThe maximum that you could withdraw is {actor.Currency.Describe(CurrencyReserves[actor.Currency], CurrencyDescriptionPatternType.ShortDecimal)}.");
            return;
        }

        if (!CashPayment.TryPrepareCoins(actor.Currency, amount, actor, out var coins)) return;

        string moneyDescription = actor.Currency.Describe(amount, CurrencyDescriptionPatternType.Short)
                                    .ColourValue();
        actor.OutputHandler.Send($"You withdraw {moneyDescription} from the currency reserves of {Name.ColourName()}.");
        actor.OutputHandler.Handle(new EmoteOutput(
            new Emote($"@ withdraws {moneyDescription} from the currency reserves of {Name.ColourName()}.", actor,
                actor), flags: OutputFlags.SuppressSource | OutputFlags.SuppressObscured));
        CurrencyReserves[actor.Currency] -= amount;
        InitialiseAuditLogs();
        _auditLogs.Add(new BankManagerAuditLog(this, actor,
            EconomicZone.ZoneForTimePurposes.DateTime(EconomicZone.FinancialPeriodReferenceCalendar),
            $"Withdrew {moneyDescription} of {actor.Currency.Name.ColourName()}"));

        IGameItem currencyItem =
            GameItems.Prototypes.CurrencyGameItemComponentProto.CreateNewCurrencyPile(actor.Currency,
                coins);
        if (actor.Body.CanGet(currencyItem, 0))
        {
            actor.Body.Get(currencyItem, silent: true);
        }
        else
        {
            currencyItem.InsertAtSource(actor, true);
            actor.OutputHandler.Send("You couldn't hold your money, so it is on the ground.");
        }

        Changed = true;
    }

    private void ManagerCommandRollover(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which bank account do you want to rollover?");
            return;
        }

        if (!int.TryParse(command.PopSpeech(), out int accn) || !_bankAccounts.Any(x => x.AccountNumber == accn))
        {
            actor.OutputHandler.Send("That is not a valid account number.");
            return;
        }

        IBankAccount account = _bankAccounts.First(x => x.AccountNumber == accn);
        if (account.AccountStatus != BankAccountStatus.Active)
        {
            actor.OutputHandler.Send(
                $"That account is currently {account.AccountStatus.DescribeEnum().ColourValue()}.");
            return;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which account do you want to rollover that account into?");
            return;
        }

        if (!int.TryParse(command.PopSpeech(), out int accn2) || !_bankAccounts.Any(x => x.AccountNumber == accn2))
        {
            actor.OutputHandler.Send("The rolled-over to account is not a valid account number.");
            return;
        }

        IBankAccount account2 = _bankAccounts.First(x => x.AccountNumber == accn2);
        if (account2.AccountStatus != BankAccountStatus.Active)
        {
            actor.OutputHandler.Send(
                $"The rolled-over to account is currently {account2.AccountStatus.DescribeEnum().ColourValue()}.");
            return;
        }

        actor.OutputHandler.Send(
            $"Are you sure you want to rollover account {account.AccountNumber.ToString("F0", actor).ColourValue()} into {account2.AccountNumber.ToString("F0", actor).ColourValue()}?\n{Accept.StandardAcceptPhrasing}");
        actor.AddEffect(new Accept(actor, new GenericProposal
        {
            AcceptAction = text =>
            {
                account2.DoAccountCredit(
                    account.CurrentBalance + account.CurrentMonthInterest - account.CurrentMonthFees,
                    $"Account rollover from {account.AccountNumber.ToString("F0", actor).ColourValue()}");
                account.AccountRolledOver();
                actor.OutputHandler.Send(
                    $"You roll over bank account {account.AccountNumber.ToString("F0", actor).ColourValue()} into {account2.AccountNumber.ToString("F0", actor).ColourValue()}.");
                InitialiseAuditLogs();
                _auditLogs.Add(new BankManagerAuditLog(this, actor,
                    EconomicZone.ZoneForTimePurposes.DateTime(EconomicZone.FinancialPeriodReferenceCalendar),
                    $"Rolled over account {account.AccountNumber.ToString("F0").ColourValue()} into {account2.AccountNumber.ToString("F0", actor).ColourValue()}"));
            },
            RejectAction = text =>
            {
                actor.OutputHandler.Send(
                    $"You decide not to close bank account {account.AccountNumber.ToString("F0", actor).ColourValue()}.");
            },
            ExpireAction = () =>
            {
                actor.OutputHandler.Send(
                    $"You decide not to close bank account {account.AccountNumber.ToString("F0", actor).ColourValue()}.");
            },
            DescriptionString = "Closing a bank account",
            Keywords = new List<string> { "close", "account", "bank" }
        }), TimeSpan.FromSeconds(120));
    }

    private void ManagerCommandCredit(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which account do you want to credit?");
            return;
        }

        if (!int.TryParse(command.PopSpeech(), out int accn) || !_bankAccounts.Any(x => x.AccountNumber == accn))
        {
            actor.OutputHandler.Send("That is not a valid account number.");
            return;
        }

        IBankAccount account = _bankAccounts.First(x => x.AccountNumber == accn);
        if (account.AccountStatus != BankAccountStatus.Active)
        {
            actor.OutputHandler.Send(
                $"That account is currently {account.AccountStatus.DescribeEnum().ColourValue()}.");
            return;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("How much money do you want to deposit into that account?");
            return;
        }

        if (!PrimaryCurrency.TryGetBaseCurrency(command.PopSpeech(), out decimal amount))
        {
            actor.OutputHandler.Send($"That is not a valid amount of {PrimaryCurrency.Name.ColourName()}.");
            return;
        }

        if (amount <= 0.0M)
        {
            actor.OutputHandler.Send("The credit amount must be greater than zero.");
            return;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"You must supply a reason for the credit.");
            return;
        }

        account.DoAccountCredit(amount, command.SafeRemainingArgument);
        string moneyDescription = actor.Currency.Describe(amount, CurrencyDescriptionPatternType.Short)
                                    .ColourValue();
        InitialiseAuditLogs();
        _auditLogs.Add(new BankManagerAuditLog(this, actor,
            EconomicZone.ZoneForTimePurposes.DateTime(EconomicZone.FinancialPeriodReferenceCalendar),
            $"Credited {moneyDescription} to account {account.AccountNumber.ToString("F0").ColourValue()} - {command.SafeRemainingArgument.ColourCommand()}"));
        actor.OutputHandler.Send(
            $"You credit {moneyDescription} to account {account.AccountNumber.ToString("F0", actor).ColourValue()} with the reason listed as \"{command.SafeRemainingArgument}\":.");
    }

    private void ManagerCommandClose(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which account do you want to close?");
            return;
        }

        if (!int.TryParse(command.PopSpeech(), out int accn) || !_bankAccounts.Any(x => x.AccountNumber == accn))
        {
            actor.OutputHandler.Send("That is not a valid account number.");
            return;
        }

        IBankAccount account = _bankAccounts.First(x => x.AccountNumber == accn);
        if (account.AccountStatus == BankAccountStatus.Closed)
        {
            actor.OutputHandler.Send($"That account is already {account.AccountStatus.DescribeEnum().ColourValue()}.");
            return;
        }

        actor.OutputHandler.Send(
            $"Are you sure you want to close account {account.AccountNumber.ToString("F0", actor).ColourValue()}?\n{Accept.StandardAcceptPhrasing}");
        actor.AddEffect(new Accept(actor, new GenericProposal
        {
            AcceptAction = text =>
            {
                account.SetStatus(BankAccountStatus.Closed);
                actor.OutputHandler.Send(
                    $"You close bank account {account.AccountNumber.ToString("F0", actor).ColourValue()}.");
                InitialiseAuditLogs();
                _auditLogs.Add(new BankManagerAuditLog(this, actor,
                    EconomicZone.ZoneForTimePurposes.DateTime(EconomicZone.FinancialPeriodReferenceCalendar),
                    $"Manually closed account {account.AccountNumber.ToString("F0").ColourValue()}"));
            },
            RejectAction = text =>
            {
                actor.OutputHandler.Send(
                    $"You decide not to close bank account {account.AccountNumber.ToString("F0", actor).ColourValue()}.");
            },
            ExpireAction = () =>
            {
                actor.OutputHandler.Send(
                    $"You decide not to close bank account {account.AccountNumber.ToString("F0", actor).ColourValue()}.");
            },
            DescriptionString = "Closing a bank account",
            Keywords = new List<string> { "close", "account", "bank" }
        }), TimeSpan.FromSeconds(120));
    }

    private void ManagerCommandStatus(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which account do you want to change the status of?");
            return;
        }

        if (!int.TryParse(command.PopSpeech(), out int accn) || !_bankAccounts.Any(x => x.AccountNumber == accn))
        {
            actor.OutputHandler.Send("That is not a valid account number.");
            return;
        }

        IBankAccount account = _bankAccounts.First(x => x.AccountNumber == accn);

        BankAccountStatus status;
        switch (command.SafeRemainingArgument)
        {
            case "active":
                status = BankAccountStatus.Active;
                break;
            case "suspended":
                status = BankAccountStatus.Suspended;
                break;
            case "locked":
                status = BankAccountStatus.Locked;
                break;
            default:
                actor.OutputHandler.Send(
                    $"You must specify either {new[] { "active", "suspended", "locked" }.Select(x => x.ColourValue()).ListToString(conjunction: "or ")} for the status.");
                return;
        }

        if (account.AccountStatus == status)
        {
            actor.OutputHandler.Send($"That account is already {status.DescribeEnum().ColourValue()}.");
            return;
        }

        account.SetStatus(status);
        actor.OutputHandler.Send(
            $"You change the status of account {account.AccountNumber.ToString("F0", actor).ColourValue()} to {status.DescribeEnum().ColourValue()}.");
        InitialiseAuditLogs();
        _auditLogs.Add(new BankManagerAuditLog(this, actor,
            EconomicZone.ZoneForTimePurposes.DateTime(EconomicZone.FinancialPeriodReferenceCalendar),
            $"Changed status of account {account.AccountNumber.ToString("F0").ColourValue()} to {status.DescribeEnum().ColourValue()}"));
    }

    private void ManagerCommandAuditLogs(ICharacter actor, StringStack command)
    {
        InitialiseAuditLogs();
        StringBuilder sb = new();
        sb.AppendLine($"Audit Logs for {Name.ColourName()}");
        sb.AppendLine();
        foreach (IBankManagerAuditLog item in AuditLogs.OrderByDescending(x => x.DateTime))
        {
            if (actor.IsAdministrator())
            {
                sb.AppendLine(
                    $"[{item.DateTime.Date.Display(CalendarDisplayMode.Short)} {item.DateTime.Time.Display(TimeDisplayTypes.Short)}] {item.Detail} - {item.Character.PersonalName.GetName(NameStyle.FullName).ColourName()} (#{item.Character.Id.ToString("N0", actor)})");
            }
            else
            {
                sb.AppendLine(
                    $"[{item.DateTime.Date.Display(CalendarDisplayMode.Short)} {item.DateTime.Time.Display(TimeDisplayTypes.Short)}] {item.Detail} - {item.Character.PersonalName.GetName(NameStyle.FullName).ColourName()}");
            }
        }

        actor.OutputHandler.Send(sb.ToString());
    }

    private void ManagerCommandBalance(ICharacter actor, StringStack command)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Balance Sheet for {Name.ColourName()}");
        var loanBook = Lending.LoanService.Balances(Gameworld, EconomicZone.Id, null)
            .Where(x => x.LenderType == FrameworkItemType && x.LenderId == Id).ToList();
        var loanAssets = loanBook.Where(x => x.CurrencyId == PrimaryCurrency.Id).Sum(x => x.Principal + x.Interest);
        var retainedGoods = Lending.LoanService.RetainedPawns(Gameworld, EconomicZone.Id, PrimaryCurrency.Id, this)
            .Sum(x => x.Value);
        if (retainedGoods > 0)
            sb.AppendLine($"Retained goods at settlement value: {PrimaryCurrency.Describe(retainedGoods, CurrencyDescriptionPatternType.ShortDecimal)}.");
        var ownedProperty = Gameworld.Properties.Where(x => x.EconomicZone == EconomicZone &&
                x.PropertyOwners.Any(y => y.OwnerId == Id && y.OwnerFrameworkItemType == FrameworkItemType))
            .Where(x => !loanBook.Any(y => y.SecurityKey == $"Property:{x.Id}"))
            .Sum(x => x.LastSaleValue * x.PropertyOwners.Where(y => y.OwnerId == Id && y.OwnerFrameworkItemType == FrameworkItemType).Sum(y => y.ShareOfOwnership));
        foreach (var book in loanBook.GroupBy(x => x.CurrencyId))
        {
            var currency = Gameworld.Currencies.Get(book.Key);
            sb.AppendLine($"Loan principal: {currency.Describe(book.Sum(x => x.Principal), CurrencyDescriptionPatternType.ShortDecimal)}. Interest receivable: {currency.Describe(book.Sum(x => x.Interest), CurrencyDescriptionPatternType.ShortDecimal)}. Surplus owed: {currency.Describe(book.Sum(x => x.Surplus), CurrencyDescriptionPatternType.ShortDecimal)}.");
        }
        if (ownedProperty != 0)
            sb.AppendLine($"Owned property at last transfer value: {EconomicZone.Currency.Describe(ownedProperty, CurrencyDescriptionPatternType.ShortDecimal)}.");
        sb.AppendLine();
        sb.AppendLine(
            $"Total Account Balance: {PrimaryCurrency.Describe(_bankAccounts.Sum(x => x.CurrentBalance), CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
        sb.AppendLine(
            $"Uncredited Interest: {PrimaryCurrency.Describe(_bankAccounts.Sum(x => x.CurrentMonthInterest), CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
        sb.AppendLine(
            $"Pending Fees: {PrimaryCurrency.Describe(_bankAccounts.Sum(x => x.CurrentMonthFees), CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
        sb.AppendLine($"Currency Reserves:");
        foreach (KeyValuePair<ICurrency, decimal> currency in CurrencyReserves)
        {
            sb.AppendLine(
                $"\t{currency.Key.Name.ColourName()}: {currency.Key.Describe(currency.Value, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
        }

        sb.AppendLine();
        sb.AppendLine(
            $"Net Position: {PrimaryCurrency.Describe(CurrencyReserves[PrimaryCurrency] + loanAssets + retainedGoods + (EconomicZone.Currency == PrimaryCurrency ? ownedProperty : 0M) - _bankAccounts.Where(x => x.Currency == PrimaryCurrency).Sum(x => x.CurrentBalance + x.CurrentMonthInterest - x.CurrentMonthFees), CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
        actor.OutputHandler.Send(sb.ToString());
    }

    private void ManagerCommandExchange(ICharacter actor, StringStack command)
    {
        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which currency do you want to set the conversion rate from?");
            return;
        }

        ICurrency from = Gameworld.Currencies.GetByIdOrName(command.PopSpeech());
        if (from == null)
        {
            actor.OutputHandler.Send($"There is no such currency as {command.Last.ColourCommand()}.");
            return;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send("Which currency do you want to set the conversion rate to?");
            return;
        }

        ICurrency to = Gameworld.Currencies.GetByIdOrName(command.PopSpeech());
        if (to == null)
        {
            actor.OutputHandler.Send($"There is no such currency as {command.Last.ColourCommand()}.");
            return;
        }

        if (from == to)
        {
            actor.OutputHandler.Send("You cannot set an exchange rate for a currency to itself.");
            return;
        }

        if (command.IsFinished)
        {
            actor.OutputHandler.Send($"What do you want the rate of conversion between those two currencies to be?");
            return;
        }

        if (!decimal.TryParse(command.SafeRemainingArgument, out decimal rate))
        {
            actor.OutputHandler.Send("That is not a valid conversion rate.");
            return;
        }

        ExchangeRates[(from, to)] = rate;
        Changed = true;
        actor.OutputHandler.Send(
            $"The exchange rate between {from.Name.ColourName()} and {to.Name.ColourName()} will now be {rate.ToString("N", actor).ColourValue()}.");
    }

    public string Show(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Bank #{Id.ToString("N0", actor)} - {Name.ColourName()}");
        sb.AppendLine($"Economic Zone: {EconomicZone.Name.ColourValue()}");
        sb.AppendLine($"Currency: {PrimaryCurrency.Name.ColourValue()}");
        sb.AppendLine($"Maximum Accounts p.p.: {MaximumBankAccountsPerCustomer.ToString("N0", actor).ColourValue()}");
        sb.AppendLine($"Code (for transactions): {Code.ColourCommand()}");
        sb.AppendLine();
        sb.AppendLine($"Currency Reserves:");
        foreach (KeyValuePair<ICurrency, decimal> currency in CurrencyReserves)
        {
            sb.AppendLine(
                $"\t{currency.Key.Name.ColourName()}: {currency.Key.Describe(currency.Value, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}");
        }

        sb.AppendLine();
        sb.AppendLine($"Exchange Rates:");
        foreach (KeyValuePair<(ICurrency From, ICurrency To), decimal> currency in ExchangeRates)
        {
            sb.AppendLine(
                $"\t{currency.Key.From.Name.ColourName()} -> {currency.Key.To.Name.ColourName()}: {currency.Value.ToString("N6", actor).ColourValue()}");
        }

        sb.AppendLine();
        sb.AppendLine($"Account Types:");
        foreach (IBankAccountType type in _bankAccountTypes)
        {
            int count = _bankAccounts.Count(x => x.BankAccountType == type);
            sb.AppendLine(
                $"\t#{type.Id.ToString("N0", actor)} - {type.Name.ColourName()} - {$"{count.ToString("N0", actor)} {"account".Pluralise(count != 1)}".ColourValue()}");
        }

        return sb.ToString();
    }

    #region FutureProgs

    public ProgVariableTypes Type => ProgVariableTypes.Bank;
    public object GetObject => this;

    public IProgVariable GetProperty(string property)
    {
        switch (property.ToLowerInvariant())
        {
            case "id":
                return new NumberVariable(Id);
            case "name":
                return new TextVariable(Name);
            case "code":
                return new TextVariable(Code);
            case "accounttypes":
                return new CollectionVariable(BankAccountTypes.ToList(), ProgVariableTypes.BankAccountType);
            case "accounts":
                return new CollectionVariable(BankAccounts.ToList(), ProgVariableTypes.BankAccount);
            case "branches":
                return new CollectionVariable(BranchLocations.ToList(), ProgVariableTypes.Location);
            case "currency":
                return PrimaryCurrency;
            default:
                throw new ApplicationException($"Invalid property {property} requested in Bank.GetProperty");
        }
    }

    private static IReadOnlyDictionary<string, ProgVariableTypes> DotReferenceHandler()
    {
        return new Dictionary<string, ProgVariableTypes>(StringComparer.InvariantCultureIgnoreCase)
        {
            { "id", ProgVariableTypes.Number },
            { "name", ProgVariableTypes.Text },
            { "code", ProgVariableTypes.Text },
            { "accounttypes", ProgVariableTypes.BankAccountType | ProgVariableTypes.Collection },
            { "accounts", ProgVariableTypes.BankAccount | ProgVariableTypes.Collection },
            { "branches", ProgVariableTypes.Location | ProgVariableTypes.Collection },
            { "currency", ProgVariableTypes.Currency }
        };
    }

    private static IReadOnlyDictionary<string, string> DotReferenceHelp()
    {
        return new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
        {
            { "id", "The ID of the bank" },
            { "name", "The name of the bank" },
            { "code", "The code the bank uses in transfers" },
            { "accounttypes", "A collection of all the bank account types" },
            { "accounts", "A collection of all the bank accounts" },
            { "branches", "A collection of the locations that this bank uses as branches" },
            { "currency", "The currency in which the bank operates" }
        };
    }

    public static void RegisterFutureProgCompiler()
    {
        ProgVariable.RegisterDotReferenceCompileInfo(ProgVariableTypes.Bank, DotReferenceHandler(),
            DotReferenceHelp());
    }

    #endregion

    public string Code { get; set; }
    public IEconomicZone EconomicZone { get; set; }
    public ICurrency PrimaryCurrency { get; set; }
    public int MaximumBankAccountsPerCustomer { get; set; }

    private readonly List<IBankAccount> _bankAccounts = new();
    public IEnumerable<IBankAccount> BankAccounts => _bankAccounts;

    public DecimalCounter<ICurrency> CurrencyReserves { get; } = new();
    public DecimalCounter<(ICurrency From, ICurrency To)> ExchangeRates { get; } = new();

    private readonly List<IBankAccountType> _bankAccountTypes = new();
    public IEnumerable<IBankAccountType> BankAccountTypes => _bankAccountTypes;

    private readonly List<long> _branchIds = new();
    private List<IRoom> _branchLocations;

    public IEnumerable<IRoom> BranchLocations
    {
        get
        {
            if (_branchLocations == null)
            {
                _branchLocations = _branchIds.SelectNotNull(x => Gameworld.Rooms.Get(x)).ToList();
                foreach (IRoom branch in _branchLocations)
                {
                    branch.RoomRequestsDeletion -= Branch_RoomRequestsDeletion;
                    branch.RoomRequestsDeletion += Branch_RoomRequestsDeletion;
                    branch.RoomProposedForDeletion -= BranchDeletionProposed;
                    branch.RoomProposedForDeletion += BranchDeletionProposed;
                }
            }

            return _branchLocations;
        }
    }

    private void BranchDeletionProposed(IRoom room, ProposalRejectionResponse response)
    {
        if (_branchLocations.Count == 1 && Lending.LoanService.NeedsServicing(EconomicZone, this))
            response.RejectWithReason($"Borrowers still need the last branch of {Name.ColourName()}.");
    }

    private void Branch_RoomRequestsDeletion(object sender, EventArgs e)
    {
        IRoom room = (IRoom)sender;
        _branchLocations.Remove(room);
        _branchIds.Remove(room.Id);
        Changed = true;
    }

    private readonly List<long> _bankManagerIds = new();
    private List<ICharacter> _bankManagers;

    public IEnumerable<ICharacter> BankManagers
    {
        get
        {
            if (_bankManagers == null)
            {
                _bankManagers = _bankManagerIds.Select(x => Gameworld.TryGetCharacter(x, true)).ToList();
            }

            return _bankManagers;
        }
    }

    public bool IsManager(ICharacter actor)
    {
        return actor.IsAdministrator() || BankManagers.Any(x => CharacterInstanceIdentityComparer.SameIdentity(x, actor));
    }

    public void AddManager(ICharacter manager)
    {
        _bankManagerIds.Add(CharacterInstanceIdentityComparer.IdentityId(manager));
        _bankManagers?.Add(manager);
        Changed = true;
    }

    public void RemoveManager(ICharacter manager)
    {
        _bankManagerIds.Remove(CharacterInstanceIdentityComparer.IdentityId(manager));
        _bankManagers?.Remove(manager);
        Changed = true;
    }

    private List<IBankManagerAuditLog> _auditLogs;

    private void InitialiseAuditLogs()
    {
        if (_auditLogs != null)
        {
            return;
        }

        _auditLogs = new List<IBankManagerAuditLog>();
        using (new FMDB())
        {
            Models.Bank dbbank = FMDB.Context.Banks.Find(Id);
            foreach (Models.BankManagerAuditLog item in dbbank.BankManagerAuditLogs.AsEnumerable())
            {
                _auditLogs.Add(new BankManagerAuditLog(item, this));
            }
        }
    }

    public IEnumerable<IBankManagerAuditLog> AuditLogs
    {
        get
        {
            if (_auditLogs == null)
            {
                InitialiseAuditLogs();
            }

            return _auditLogs;
        }
    }

    public void RecordManagerAuditLog(ICharacter manager, string detail)
    {
        InitialiseAuditLogs();
        _auditLogs.Add(new BankManagerAuditLog(this, manager,
            EconomicZone.ZoneForTimePurposes.DateTime(EconomicZone.FinancialPeriodReferenceCalendar),
            detail));
    }

    public void AddAccount(IBankAccount newAccount)
    {
        _bankAccounts.Add(newAccount);
    }

    public (bool Truth, string Error) CanOpenAccount(ICharacter actor, IBankAccountType type)
    {
        (bool baseTruth, string baseError) = CanOpenNewBankAccounts(actor);
        if (!baseTruth)
        {
            return (baseTruth, baseError);
        }

        return type.CanOpenAccount(actor);
    }

    public (bool Truth, string Error) CanOpenNewBankAccounts(ICharacter character)
    {
        if (BankAccounts.Count(x => x.AccountStatus != BankAccountStatus.Closed && x.IsAccountOwner(character)) >=
            MaximumBankAccountsPerCustomer)
        {
            return (false,
                $"Customers may only have a maximum of {MaximumBankAccountsPerCustomer.ToString("N0", character)} open accounts at one time.");
        }

        return (true, string.Empty);
    }

    public void DoLoad()
    {
        InitialiseAuditLogs();
    }
}
