using MudSharp.Character.Name;
using MudSharp.Commands.Helpers;
using MudSharp.Commands.Trees;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Banking;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Hospitals;
using MudSharp.Economy.Lending;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.GameItems.Prototypes;
using MudSharp.Health;

#nullable enable

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private const string HospitalPlayerHelp = @"You can use the following options with the hospital command:

	#3hospital#0 - shows the hospital at your current location
	#3hospital services#0 - lists available medical services
	#3hospital implants#0 - plan your own implant surgery, choose devices and review one price for the queue
	#3hospital i <number>|undo|checkout|confirm|status#0 - select, revise, book or track your implant visit
	#3hospital service <##|name>#0 - shows a service, your current blood service estimate or combined treatment rates
	#3hospital request <service> [target <bodypart>|params <procedure args>] [for <target>] [cash|debt|with <payment item>]#0 - queues treatment and returns a request number. Quote multiword service names. Use target to select the IV site for blood services. Use params <keyword> for a prosthetic held by the fitter.
	#3accept hospital#0 or #3decline hospital#0 - answer a treatment offer within two minutes. Use #3accept ?#0 to review the terms. Stay together here. Cash or a payment item comes from the requester. Debt and usage charges go to the patient.
	#3hospital cancel [<##>]#0 - cancels one of your active hospital service requests without refunding completed or partially completed work
	#3hospital debt [person]#0 - shows medical debt or prepaid credit for yourself or a patient you can see
	#3hospital debt pay <amount> [for <target>] [cash|with <payment item>]#0 - pays down debt or creates prepaid credit
	#3hospital tasks actions [all|category|action]#0 - lists hospital task action catalogue entries
	#3hospital tasks conditions [all|category|condition]#0 - lists scheduled-rule condition catalogue entries

Hospital managers and proprietors standing in the hospital can use #3hospital help#0 to see employment, task, room, service, and debt commands.";

	private const string HospitalHelp = @"You can use the following options with the hospital command:

	#3hospital#0 - shows the hospital at your current location
	#3hospital services#0 - lists available medical services
	#3hospital implants#0 - plan your own implant surgery, choose devices and review one price for the queue
	#3hospital i <number>|undo|checkout|confirm|status#0 - select, revise, book or track your implant visit
	#3hospital service <##|name>#0 - shows a service, your current blood service estimate or combined treatment rates
	#3hospital request <service> [target <bodypart>|params <procedure args>] [for <target>] [cash|debt|with <payment item>]#0 - queues treatment and returns a request number. Quote multiword service names. Use target to select the IV site for blood services. Use params <keyword> for a prosthetic held by the fitter.
	#3accept hospital#0 or #3decline hospital#0 - answer a treatment offer within two minutes. Use #3accept ?#0 to review the terms. Stay together here. Cash or a payment item comes from the requester. Debt and usage charges go to the patient.
	#3hospital cancel [<##>]#0 - cancels an active hospital service request without refunding completed or partially completed work
	#3hospital debt [person]#0 - shows medical debt or prepaid credit for yourself or a patient you can see
	#3hospital debt pay <amount> [for <target>] [cash|with <payment item>]#0 - pays down debt or creates prepaid credit
	#3hospital debt list#0 - lists all patient debt accounts with an owing balance
	#3hospital debt forgive <account ##|patient> <amount|all> [reason]#0 - forgives an owing debt account in whole or in part
	#3hospital requests#0 - lists hospital service requests
	#3hospital requestshow <##>#0 - shows a hospital service request
	#3hospital operations#0 - shows room, theatre, procedure, staff, blocker, and reserved-resource status
	#3hospital failures [count]#0 - reviews recent failed service requests and their recorded diagnostics
	#3hospital open|close#0 - opens or closes the hospital
	#3hospital maxdebt <amount>#0 - sets the default debt ceiling for new patients
	#3hospital room add|remove <waiting|theatre|supply|recovery|staff> [here|<direction>|<#>]#0 - flags hospital rooms
	#3hospital service add <type> <price> <name>#0 - creates a service
	#3hospital service set <service> price|active|debt|theatre|recovery|offering|consent|blood|equipment|procedure|implant|implantpower|implantinterface|anesthesia|cannulation|parameters|name|desc <value>#0 - edits a service; equipment add accepts optional consumable|reusable after quantity
	#3hospital service set <service> blood <litres>#0 - sets the maximum donation or transfusion volume
	#3hospital service set <service> anesthesia <drug> [<intensity>]|clear|show#0 - configures surgical anaesthesia
	#3hospital service set <service> anesthesiaintensity <intensity>#0 - changes the target only. The dose calculation limits it to 1.0 through 2.45
	#3hospital service set <service> cannulation <procedure|clear>#0 - selects the IV access procedure
	#3hospital bloodstock [show|set|clear] ...#0 - manages blood type target stock and donor prices per litre
	#3hospital deposit <amount>#0 - deposits held cash into the hospital's virtual cash balance
	#3hospital withdraw <amount>#0 - withdraws cash from the hospital's virtual cash balance
	#3hospital ledger [count]#0 - reviews hospital cash ledger entries
	#3hospital cash [balance|deposit|withdraw|ledger] ...#0 - reviews or manages hospital virtual cash
	#3hospital employ|orderly|fire|manager|proprietor <target|name>#0 - manages direct contracts

Hospital employment records:

	#3hospital status#0 - shows employment status
	#3hospital contracts#0 - lists employment contracts
	#3hospital contracts delegate <##> show|grant|revoke|set ...#0 - views or changes delegated authority
	#3hospital openings#0 - lists employment openings
	#3hospital openings create <MedicalWorker|HospitalOrderly> <hourly rate> [positions]#0 - creates an NPC-facing staff opening
	#3hospital applications#0 - lists employment applications
	#3hospital applications accept|reject <##> [reason]#0 - accepts or rejects an NPC application
	#3hospital payroll#0 - lists wage payables and overdue days

Hospital employment tasks:

	#3hospital tasks#0 - lists scheduled rules and active tasks
	#3hospital tasks show <##|name>#0 - shows an active task
	#3hospital tasks diagnose#0 - explains why active employees can or cannot auto-claim tasks
	#3hospital tasks approval show|revoke|replace|reconcile ...#0 - inspects or explicitly recovers task approvals
	#3hospital tasks retry|requeue <task> <reason>#0 - explicitly requeues eligible work after recovery holds are resolved
	#3hospital tasks cancel <##|name> [reason]#0 - cancels an active task and its linked visit if authorised
	#3hospital tasks rule show <##|name>#0 - shows a scheduled rule
	#3hospital tasks create <name> <action> [then <action> ...]#0 - creates and finalises a task
	#3hospital tasks draft new|show|rename|remove|discard|finalise ...#0 - drafts and finalises active tasks
	#3hospital tasks step <action syntax>#0 - adds a catalogue action to your active-task draft
	#3hospital tasks actions [all|category|action]#0 - lists task action catalogue entries
	#3hospital tasks conditions [all|category|condition]#0 - lists scheduled-rule condition catalogue entries

Hospital communication and audit:

	#3hospital register#0 - shows employment register entries
	#3hospital employmentledger|empledger#0 - shows employment ledger entries
	#3hospital board [read <##>|write <title>]#0 - uses the staff board

Administrators can also use:
	#3hospital create <name> <economic zone> <bank account|none>#0 - creates a hospital at your current location
	#3hospital delete#0 - deletes the hospital at your current location
	#3hospital list all#0 - lists all hospitals";

	[PlayerCommand("Hospital", "hospital", "clinic", "infirmary")]
	[RequiredCharacterState(CharacterState.Conscious)]
	[NoCombatCommand]
	[NoHideCommand]
	[HelpInfo("hospital", HospitalPlayerHelp, AutoHelp.HelpArg, HospitalHelp)]
	[ConditionalHelpInfo(nameof(CanSeeHospitalManagerHelp), HospitalHelp)]
	protected static void Hospital(ICharacter actor, string command)
	{
		var ss = new StringStack(command.RemoveFirstWord());
		var subcommand = ss.PopSpeech().CollapseString().ToLowerInvariant();
		switch (subcommand)
		{
			case "":
			case "info":
				HospitalInfo(actor);
				return;
			case "help":
				actor.OutputHandler.Send(HospitalHelpFor(actor).SubstituteANSIColour());
				return;
			case "services":
			case "listservices":
				HospitalServices(actor);
				return;
			case "service":
				HospitalServiceCommand(actor, ss);
				return;
			case "i":
			case "implant":
			case "implants":
				HospitalImplants(actor, ss);
				return;
			case "request":
			case "procure":
			case "buy":
				HospitalRequest(actor, ss);
				return;
			case "cancel":
			case "cancelrequest":
			case "requestcancel":
				HospitalCancel(actor, ss);
				return;
			case "requestshow":
			case "showrequest":
				HospitalShowRequest(actor, ss);
				return;
			case "requests":
			case "queue":
				HospitalRequests(actor, ss);
				return;
			case "operations":
			case "ops":
				HospitalOperations(actor);
				return;
			case "failures":
			case "failurelog":
			case "failedservices":
				HospitalFailures(actor, ss);
				return;
			case "debt":
			case "account":
				HospitalDebt(actor, ss);
				return;
			case "cash":
			case "finance":
				HospitalCash(actor, ss);
				return;
			case "deposit":
				HospitalCashDeposit(actor, ss);
				return;
			case "withdraw":
				HospitalCashWithdraw(actor, ss);
				return;
			case "ledger":
			case "cashledger":
				HospitalCashLedger(actor, ss);
				return;
			case "bloodstock":
			case "bloodstocks":
			case "bloodpolicy":
				HospitalBloodStock(actor, ss);
				return;
			case "open":
				HospitalOpen(actor);
				return;
			case "close":
				HospitalClose(actor);
				return;
			case "maxdebt":
			case "debtlimit":
				HospitalMaxDebt(actor, ss);
				return;
			case "room":
			case "rooms":
				HospitalRoom(actor, ss);
				return;
			case "employ":
				HospitalDirectHire(actor, ss, EmploymentRole.MedicalWorker);
				return;
			case "orderly":
			case "nurse":
				HospitalDirectHire(actor, ss, EmploymentRole.HospitalOrderly);
				return;
			case "fire":
				HospitalFire(actor, ss);
				return;
			case "manager":
				HospitalDirectRoleToggle(actor, ss, EmploymentRole.Manager);
				return;
			case "proprietor":
				HospitalDirectRoleToggle(actor, ss, EmploymentRole.Proprietor);
				return;
			case "create" when actor.IsAdministrator():
				HospitalCreate(actor, ss);
				return;
			case "delete" when actor.IsAdministrator():
				HospitalDelete(actor);
				return;
			case "list" when ss.PeekSpeech().EqualTo("all") && actor.IsAdministrator():
				ss.PopSpeech();
				HospitalListAll(actor);
				return;
		}

		var hospital = CurrentHospital(actor);
		if (new EmploymentCommandService().TryExecuteShortcut(actor, hospital, "hospital", subcommand, ss))
		{
			return;
		}

		actor.OutputHandler.Send(HospitalHelpFor(actor).SubstituteANSIColour());
	}

	private static string HospitalHelpFor(ICharacter actor)
	{
		return actor.IsAdministrator() || CanSeeHospitalManagerHelp(actor) ? HospitalHelp : HospitalPlayerHelp;
	}

	private static bool CanSeeHospitalManagerHelp(ICharacter actor)
	{
		var hospital = CurrentHospital(actor);
		return EmploymentCommandService.CanViewManagerAliasHelp(actor, hospital,
			hospital?.IsManager(actor) == true || hospital?.IsProprietor(actor) == true);
	}

	private static IHospital? CurrentHospital(ICharacter actor)
	{
		var location = actor.Location;
		return location is null
			? null
			: actor.Gameworld.Hospitals.FirstOrDefault(x => x.Locations.Any(y => y.Id == location.Id));
	}

	private static bool DoHospitalCommandFindHospital(ICharacter actor, out IHospital hospital)
	{
		hospital = CurrentHospital(actor)!;
		if (hospital is not null)
		{
			return true;
		}

		actor.OutputHandler.Send("You are not currently at a hospital.");
		return false;
	}

	private static bool HasHospitalManagementAccess(ICharacter actor, IHospital hospital) =>
		actor.IsAdministrator() || hospital.IsManager(actor) || hospital.IsProprietor(actor);

	private static bool RequireHospitalManager(ICharacter actor, IHospital hospital)
	{
		if (HasHospitalManagementAccess(actor, hospital))
		{
			return true;
		}

		actor.OutputHandler.Send("Only hospital managers, proprietors, and administrators can do that.");
		return false;
	}

	private static void HospitalInfo(ICharacter actor)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital))
		{
			return;
		}

		actor.OutputHandler.Send(hospital.IsManager(actor) || hospital.IsProprietor(actor) || actor.IsAdministrator()
			? hospital.Show(actor)
			: hospital.ShowToNonEmployee(actor));
	}

	private static void HospitalServices(ICharacter actor)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital))
		{
			return;
		}

		var canManage = actor.IsAdministrator() || hospital.IsManager(actor) || hospital.IsProprietor(actor);
		var services = hospital.ActiveServices
		                       .Where(x => canManage || HospitalMedicalServiceRunner.CanBeRequestedStandalone(x))
		                       .OrderBy(x => x.SortOrder)
		                       .ThenBy(x => x.Name)
		                       .ToList();
		if (!services.Any())
		{
			actor.OutputHandler.Send($"{hospital.Name.ColourName()} is not offering any services right now.");
			return;
		}

		if (!canManage)
		{
			var table = new StringBuilder();
			table.AppendLine($"Hospital Services - {hospital.Name}".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
			table.AppendLine(StringUtilities.GetTextTable(
				services.Select(service =>
				{
					var availability = HospitalServiceAvailability.Evaluate(hospital, service, actor,
						HospitalBloodSupplies.IsBloodService(service) ? actor : null);
					return new List<string>
					{
						service.Id.ToString("N0", actor),
						service.Name,
						availability.Available ? "Available".ColourValue() : "Unavailable".ColourError(),
						HospitalServiceBilling.DescribePrice(hospital, service, actor).ColourValue(),
						HospitalServiceBilling.IsDonorPaidServiceType(service.ServiceType)
							? "not applicable".ColourValue()
							: service.AllowDebt.ToColouredString()
					};
				}),
				new List<string> { "#", "Service", "Availability", "Price", "Permits Debt" },
				actor,
				Telnet.Cyan,
				2));
			if (services.Any(HospitalProstheticPlan.AppliesTo))
			{
				table.AppendLine($"For a fitting, add {"params <keyword>".ColourCommand()} to your request to choose the prosthetic in the fitter's hands.");
			}

			if (services.Any(HospitalImplantCatalogue.AppliesTo))
			{
				table.AppendLine($"Use {"hospital implants".ColourCommand()} to plan several implant procedures in one visit.");
			}

			actor.OutputHandler.Send(table.ToString());
			return;
		}

		var sb = new StringBuilder();
		sb.AppendLine($"Hospital Services - {hospital.Name}".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
		foreach (var service in services)
		{
			AppendHospitalBlock(sb, actor, $"Service #{service.Id.ToString("N0", actor)} - {service.Name}",
				("Type", service.ServiceType.DescribeEnum().ColourName()),
				("Offering", service.OfferingMode.DescribeEnum().ColourName()),
				("Price", HospitalServiceBilling.DescribePrice(hospital, service, actor).ColourValue()),
				("Debt", HospitalServiceBilling.IsDonorPaidServiceType(service.ServiceType)
					? "not applicable".ColourValue()
					: service.AllowDebt.ToColouredString()),
				("Status", HospitalServiceAvailability.Evaluate(hospital, service, actor).DescribeColoured()));
		}

		actor.OutputHandler.Send(sb.ToString());
	}

	private static void AppendHospitalBlock(StringBuilder sb, ICharacter actor, string title,
		params (string Heading, string Content)[] fields)
	{
		sb.AppendLine();
		sb.AppendLine(title.GetLineWithTitleInner(actor, Telnet.Green, Telnet.BoldWhite));
		foreach (var (heading, content) in fields)
		{
			sb.AppendLine($"\t{heading.ColourName()}: {(string.IsNullOrWhiteSpace(content) ? "none".ColourValue() : content)}");
		}
	}

	private static void HospitalServiceCommand(ICharacter actor, StringStack ss)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital))
		{
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which hospital service do you want to show or edit?");
			return;
		}

		var selector = ss.PopSpeech();
		if (selector.EqualTo("add"))
		{
			HospitalServiceAdd(actor, hospital, ss);
			return;
		}

		if (selector.EqualTo("set"))
		{
			HospitalServiceSet(actor, hospital, ss);
			return;
		}

		var service = hospital.ServiceByIdOrName(selector);
		if (service is null)
		{
			actor.OutputHandler.Send($"There is no hospital service matching {selector.ColourCommand()}.");
			return;
		}

		actor.OutputHandler.Send(service.Show(actor));
	}

	private static void HospitalServiceAdd(ICharacter actor, IHospital hospital, StringStack ss)
	{
		if (!RequireHospitalManager(actor, hospital))
		{
			return;
		}

		if (ss.IsFinished || !TryParseHospitalServiceType(ss.PopSpeech(), out var serviceType))
		{
			actor.OutputHandler.Send($"What kind of hospital service do you want to add? Valid types are {Enum.GetValues<HospitalServiceType>().Select(x => x.DescribeEnum().ColourValue()).ListToString()}.");
			return;
		}

		if (ss.IsFinished || !hospital.Currency.TryGetBaseCurrency(ss.PopSpeech(), out var price) || price < 0.0M)
		{
			actor.OutputHandler.Send($"What non-negative price should this service have in {hospital.Currency.Name.ColourName()}?");
			return;
		}

		if (HospitalServiceBilling.IsUsageBilledServiceType(serviceType))
		{
			actor.OutputHandler.Send($"{serviceType.DescribeEnum().ColourName()} is automatically available and is billed from the individual treatments performed. Edit the automatic service rather than adding another one.");
			return;
		}

		var name = ss.SafeRemainingArgument.TitleCase();
		if (string.IsNullOrWhiteSpace(name))
		{
			actor.OutputHandler.Send("What name should this service have?");
			return;
		}

		var service = new HospitalService(hospital, name, serviceType, price);
		hospital.AddService(service);
		actor.OutputHandler.Send(HospitalServiceBilling.IsDonorPaidServiceType(serviceType)
			? $"You add the hospital service {service.Name.ColourName()} with a default successful-donation payout of {hospital.Currency.Describe(service.Price, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}. Blood-stock policy prices override this default for matching blood types."
			: $"You add the hospital service {service.Name.ColourName()} for {hospital.Currency.Describe(service.Price, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}.");
	}

	private static void HospitalServiceSet(ICharacter actor, IHospital hospital, StringStack ss)
	{
		if (!RequireHospitalManager(actor, hospital))
		{
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which hospital service do you want to edit?");
			return;
		}

		var service = hospital.ServiceByIdOrName(ss.PopSpeech());
		if (service is null)
		{
			actor.OutputHandler.Send("There is no such hospital service.");
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which property do you want to set? Options are price, active, debt, theatre, recovery, offering, consent, blood, equipment, procedure, implant, implantpower, implantinterface, anesthesia, anesthesiaintensity, cannulation, parameters, name, and desc.");
			return;
		}

		switch (ss.PopSpeech().CollapseString().ToLowerInvariant())
		{
			case "price":
				if (HospitalServiceBilling.IsUsageBilledServiceType(service.ServiceType))
				{
					actor.OutputHandler.Send($"{service.Name.ColourName()} is usage-billed from the individual treatments performed; set the prices on those component services instead.");
					return;
				}

				if (ss.IsFinished || !hospital.Currency.TryGetBaseCurrency(ss.SafeRemainingArgument, out var price) || price < 0.0M)
				{
					actor.OutputHandler.Send("What non-negative price should this service have?");
					return;
				}
				service.Price = price;
				service.Changed = true;
				actor.OutputHandler.Send(HospitalServiceBilling.IsDonorPaidServiceType(service.ServiceType)
					? $"{service.Name.ColourName()} now pays {hospital.Currency.Describe(price, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} after a successful donation when no matching blood-stock policy overrides it."
					: $"{service.Name.ColourName()} now costs {hospital.Currency.Describe(price, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}.");
				return;
			case "active":
				service.IsActive = !service.IsActive;
				service.Changed = true;
				actor.OutputHandler.Send($"{service.Name.ColourName()} active status is now {service.IsActive.ToColouredString()}.");
				return;
			case "debt":
			case "allowdebt":
				if (HospitalServiceBilling.IsDonorPaidServiceType(service.ServiceType))
				{
					service.AllowDebt = false;
					service.Changed = true;
					actor.OutputHandler.Send($"{service.Name.ColourName()} pays the donor and never creates patient debt.");
					return;
				}

				if (HospitalServiceBilling.IsUsageBilledServiceType(service.ServiceType))
				{
					service.AllowDebt = true;
					service.Changed = true;
					actor.OutputHandler.Send($"{service.Name.ColourName()} is usage-billed and must remain debt-capable.");
					return;
				}

				service.AllowDebt = !service.AllowDebt;
				service.Changed = true;
				actor.OutputHandler.Send($"{service.Name.ColourName()} debt status is now {service.AllowDebt.ToColouredString()}.");
				return;
			case "theatre":
			case "theater":
				service.PreferOperatingTheatre = !service.PreferOperatingTheatre;
				service.Changed = true;
				actor.OutputHandler.Send($"{service.Name.ColourName()} operating-theatre preference is now {service.PreferOperatingTheatre.ToColouredString()}.");
				return;
			case "recovery":
				service.RequiresRecovery = !service.RequiresRecovery;
				service.Changed = true;
				actor.OutputHandler.Send($"{service.Name.ColourName()} recovery routing is now {service.RequiresRecovery.ToColouredString()}.");
				return;
			case "offering":
			case "mode":
			case "visibility":
				HospitalServiceSetOfferingMode(actor, service, ss);
				return;
			case "consent":
			case "consentpolicy":
				HospitalServiceSetConsentPolicy(actor, service, ss);
				return;
			case "blood":
			case "bloodvolume":
				HospitalServiceSetBlood(actor, service, ss);
				return;
			case "equipment":
			case "equip":
				HospitalServiceSetEquipment(actor, service, ss);
				return;
			case "procedure":
				HospitalServiceSetProcedure(actor, service, ss);
				return;
			case "implant":
				HospitalServiceSetImplant(actor, service, ss);
				return;
			case "implantpower":
			case "powerprocedure":
			case "power":
				HospitalServiceSetImplantPowerProcedure(actor, service, ss);
				return;
			case "implantinterface":
			case "interfaceprocedure":
			case "interface":
				HospitalServiceSetImplantInterfaceProcedure(actor, service, ss);
				return;
			case "anesthesia":
			case "anaesthesia":
			case "anesthetic":
			case "anaesthetic":
				HospitalServiceSetAnesthesia(actor, service, ss);
				return;
			case "cannulation":
			case "anesthesiacannulation":
			case "anaesthesiacannulation":
			case "anesthesiadrip":
			case "anaesthesiadrip":
				HospitalServiceSetAnesthesiaCannulationProcedure(actor, service, ss);
				return;
			case "anesthesiaintensity":
			case "anaesthesiaintensity":
			case "anesthesiadose":
			case "anaesthesiadose":
				HospitalServiceSetAnesthesiaIntensity(actor, service, ss);
				return;
			case "parameters":
			case "params":
				service.ProcedureParameters = ss.SafeRemainingArgument;
				service.Changed = true;
				actor.OutputHandler.Send($"{service.Name.ColourName()} procedure parameters are now {service.ProcedureParameters.ColourCommand()}.");
				return;
			case "name":
				var name = ss.SafeRemainingArgument.TitleCase();
				if (string.IsNullOrWhiteSpace(name))
				{
					actor.OutputHandler.Send("What new name should this service have?");
					return;
				}
				service.Rename(name);
				actor.OutputHandler.Send($"The service is now named {service.Name.ColourName()}.");
				return;
			case "desc":
			case "description":
				service.Description = ss.SafeRemainingArgument;
				service.Changed = true;
				actor.OutputHandler.Send($"{service.Name.ColourName()} now has description:\n{service.Description}");
				return;
			default:
				actor.OutputHandler.Send("Unknown hospital service setting.");
				return;
		}
	}

	private static void HospitalServiceSetBlood(ICharacter actor, IHospitalService service, StringStack ss)
	{
		if (ss.IsFinished || !double.TryParse(ss.PopSpeech(), System.Globalization.NumberStyles.Any, actor, out var amount) || !double.IsFinite(amount) || amount <= HospitalBloodSupplies.EpsilonLitres)
		{
			actor.OutputHandler.Send("What positive blood volume in litres should this service use?");
			return;
		}

		service.BloodVolumeLitres = amount;
		service.Changed = true;
		actor.OutputHandler.Send($"{service.Name.ColourName()} will transfer up to {amount.ToString("0.000######", actor).ColourValue()}L per request.");
	}

	private static void HospitalServiceSetConsentPolicy(ICharacter actor, IHospitalService service, StringStack ss)
	{
		if (ss.IsFinished || !TryParseHospitalServiceConsentPolicy(ss.PopSpeech(), out var policy))
		{
			actor.OutputHandler.Send("Which consent policy should this service use? Valid policies are informed and emergency.");
			return;
		}

		service.ConsentPolicy = policy;
		actor.OutputHandler.Send($"{service.Name.ColourName()} now uses the {policy.DescribeEnum().ColourName()} policy.");
	}

	private static bool TryParseHospitalServiceConsentPolicy(string text, out HospitalServiceConsentPolicy policy)
	{
		switch (text.CollapseString().ToLowerInvariant())
		{
			case "informed":
			case "consent":
			case "required":
				policy = HospitalServiceConsentPolicy.InformedConsentRequired;
				return true;
			case "emergency":
			case "presumed":
				policy = HospitalServiceConsentPolicy.EmergencyPresumedConsent;
				return true;
		}

		return text.TryParseEnum(out policy);
	}

	private static void HospitalServiceSetOfferingMode(ICharacter actor, IHospitalService service, StringStack ss)
	{
		if (ss.IsFinished || !TryParseHospitalServiceOfferingMode(ss.PopSpeech(), out var mode))
		{
			actor.OutputHandler.Send("Which offering mode should this service use? Valid modes are standalone, combined, and both.");
			return;
		}

		service.OfferingMode = mode;
		service.Changed = true;
		actor.OutputHandler.Send($"{service.Name.ColourName()} is now offered as {mode.DescribeEnum().ColourName()}.");
	}

	private static bool TryParseHospitalServiceOfferingMode(string text, out HospitalServiceOfferingMode mode)
	{
		switch (text.CollapseString().ToLowerInvariant())
		{
			case "standalone":
			case "standaloneonly":
			case "player":
			case "public":
			case "explicit":
				mode = HospitalServiceOfferingMode.StandaloneOnly;
				return true;
			case "combined":
			case "combinedonly":
			case "component":
			case "hidden":
			case "internal":
				mode = HospitalServiceOfferingMode.CombinedOnly;
				return true;
			case "both":
			case "all":
			case "standaloneandcombined":
			case "standalonecombined":
				mode = HospitalServiceOfferingMode.StandaloneAndCombined;
				return true;
		}

		return text.TryParseEnum(out mode);
	}

	private static void HospitalServiceSetEquipment(ICharacter actor, IHospitalService service, StringStack ss)
	{
		if (ss.IsFinished || ss.PeekSpeech().EqualToAny("show", "list"))
		{
			if (!ss.IsFinished)
			{
				ss.PopSpeech();
			}

			ShowServiceEquipment(actor, service);
			return;
		}

		switch (ss.PopSpeech().CollapseString().ToLowerInvariant())
		{
			case "clear":
			case "none":
				if (!CanEditHospitalServiceEquipment(actor, service,
				        service.RequiredEquipment.Select(x => x.ItemType), out var clearMessage))
				{
					actor.OutputHandler.Send(clearMessage);
					return;
				}

				service.ClearRequiredEquipment();
				actor.OutputHandler.Send($"{service.Name.ColourName()} no longer requires prepared equipment.");
				return;
			case "remove":
			case "delete":
				if (ss.IsFinished || !int.TryParse(ss.PopSpeech(), out var index) || index < 1 || index > service.RequiredEquipment.Count)
				{
					actor.OutputHandler.Send("Which equipment requirement number do you want to remove?");
					return;
				}

				if (!CanEditHospitalServiceEquipment(actor, service,
				        [service.RequiredEquipment[index - 1].ItemType], out var removeMessage))
				{
					actor.OutputHandler.Send(removeMessage);
					return;
				}

				service.RemoveRequiredEquipmentAt(index - 1);
				actor.OutputHandler.Send($"You remove equipment requirement #{index.ToString("N0", actor).ColourValue()} from {service.Name.ColourName()}.");
				return;
			case "add":
				if (ss.IsFinished || !int.TryParse(ss.PopSpeech(), out var quantity) || quantity < 1)
				{
					actor.OutputHandler.Send("How many matching items should be prepared?");
					return;
				}

				var itemType = HospitalServiceSupplyItemType.ReusableTool;
				if (!ss.IsFinished && TryParseHospitalServiceSupplyItemType(ss.PeekSpeech(), out var parsedItemType))
				{
					ss.PopSpeech();
					itemType = parsedItemType;
				}

				if (!EmploymentTaskAuthoringService.TryParseItemSelector(actor, ss, "hospital service equipment", out var selector, out var message) || selector is null)
				{
					actor.OutputHandler.Send(message);
					return;
				}

				if (itemType == HospitalServiceSupplyItemType.Consumable &&
				    !HospitalSupplyStockGoalPlanner.IsGenericStockSelector(selector))
				{
					actor.OutputHandler.Send("Consumable stock requirements must use a reusable selector such as a prototype id or tag rather than one specific live item.");
					return;
				}

				if (!CanEditHospitalServiceEquipment(actor, service, [itemType], out var addMessage))
				{
					actor.OutputHandler.Send(addMessage);
					return;
				}

				service.AddRequiredEquipment(new HospitalServiceEquipmentRequirement(quantity, selector, itemType));
				actor.OutputHandler.Send($"{service.Name.ColourName()} now requires {quantity.ToString("N0", actor).ColourValue()}x {EmploymentItemSelectorResolver.Describe(selector).ColourCommand()} as {itemType.DescribeEnum().ColourName()} to be prepared.");
				return;
			default:
				actor.OutputHandler.Send("Hospital service equipment syntax is equipment show|clear|remove <#>|add <quantity> [consumable|reusable] <prototype id|*item id|&tag|keyword>.");
				return;
		}
	}

	private static bool CanEditHospitalServiceEquipment(ICharacter actor, IHospitalService service,
		IEnumerable<HospitalServiceSupplyItemType> itemTypes, out string message)
	{
		message = string.Empty;
		if (actor.IsAdministrator())
		{
			return true;
		}

		var affectedItemTypes = itemTypes.Distinct().ToHashSet();
		if (!affectedItemTypes.Any())
		{
			return true;
		}

		var goals = service.Hospital.ManagerGoalBoard.Goals
			.Where(x => x.Status is ManagerGoalStatus.Active or ManagerGoalStatus.Satisfied)
			.Where(x => HospitalSupplyStockGoalPlanner.IsHospitalStockGoal(x.GoalType))
			.Where(x => affectedItemTypes.Contains(HospitalSupplyStockGoalPlanner.ItemTypeForGoal(x.GoalType)))
			.OrderBy(x => x.Id)
			.ToList();
		foreach (var goal in goals)
		{
			if (service.Hospital.HasAuthority(actor, goal.RequiredAuthority.Authorities))
			{
				continue;
			}

			message = $"You cannot change equipment used by active hospital stock goal #{goal.Id.ToString("N0", actor).ColourValue()} without its delegated {goal.RequiredAuthority.Authorities.DescribeEnum().ColourName()} authority.";
			return false;
		}

		return true;
	}

	private static void ShowServiceEquipment(ICharacter actor, IHospitalService service)
	{
		if (!service.RequiredEquipment.Any())
		{
			actor.OutputHandler.Send($"{service.Name.ColourName()} has no required equipment.");
			return;
		}

		var sb = new StringBuilder();
		sb.AppendLine($"{service.Name.TitleCase()} Required Supplies".GetLineWithTitleInner(actor, Telnet.Green, Telnet.BoldWhite));
		for (var i = 0; i < service.RequiredEquipment.Count; i++)
		{
			var requirement = service.RequiredEquipment[i];
			sb.AppendLine($"Requirement #{(i + 1).ToString("N0", actor)}".GetLineWithTitleInner(actor, Telnet.Green, Telnet.BoldWhite));
			sb.AppendLine($"Quantity: {requirement.Quantity.ToString("N0", actor).ColourValue()}");
			sb.AppendLine($"Type: {requirement.ItemType.DescribeEnum().ColourName()}");
			sb.AppendLine($"Selector: {EmploymentItemSelectorResolver.Describe(requirement.Selector).ColourCommand()}");
		}

		actor.OutputHandler.Send(sb.ToString());
	}

	private static bool TryParseHospitalServiceSupplyItemType(string text, out HospitalServiceSupplyItemType itemType)
	{
		switch (text.CollapseString().ToLowerInvariant())
		{
			case "consumable":
			case "consumables":
			case "disposable":
			case "disposables":
				itemType = HospitalServiceSupplyItemType.Consumable;
				return true;
			case "reusable":
			case "reusables":
			case "reuse":
				itemType = HospitalServiceSupplyItemType.ReusableTool;
				return true;
			default:
				itemType = HospitalServiceSupplyItemType.ReusableTool;
				return false;
		}
	}

	private static void HospitalServiceSetProcedure(ICharacter actor, IHospitalService service, StringStack ss)
	{
		if (ss.IsFinished || ss.SafeRemainingArgument.EqualToAny("none", "clear", "remove"))
		{
			service.SurgicalProcedure = null;
			service.Changed = true;
			actor.OutputHandler.Send($"{service.Name.ColourName()} no longer has a surgical procedure configured.");
			return;
		}

		var procedure = actor.Gameworld.SurgicalProcedures.GetByIdOrName(ss.SafeRemainingArgument);
		if (procedure is null)
		{
			actor.OutputHandler.Send("There is no such surgical procedure.");
			return;
		}

		if (HospitalSurgicalPlan.BindingError(service, procedure) is { } error)
		{
			actor.OutputHandler.Send(error.ColourError());
			return;
		}

		service.SurgicalProcedure = procedure;
		service.Changed = true;
		actor.OutputHandler.Send($"{service.Name.ColourName()} now uses surgical procedure {procedure.ProcedureName.ColourName()}.");
	}

	private static void HospitalServiceSetImplant(ICharacter actor, IHospitalService service, StringStack ss)
	{
		if (ss.IsFinished || ss.SafeRemainingArgument.EqualToAny("none", "clear", "remove"))
		{
			service.ImplantItemPrototype = null;
			service.Changed = true;
			actor.OutputHandler.Send($"{service.Name.ColourName()} no longer supplies an implant item.");
			return;
		}

		var proto = actor.Gameworld.ItemProtos.GetByIdOrName(ss.SafeRemainingArgument);
		if (proto is null)
		{
			actor.OutputHandler.Send("There is no such item prototype.");
			return;
		}

		if (!HospitalImplantCatalogue.CanSupplyImplant(service))
		{
			actor.Send("Choose an implant installation service before attaching a supplied item.");
			return;
		}

		if (HospitalImplantCatalogue.Placement(proto) is null)
		{
			actor.Send("Choose a current, holdable implant prototype with a body and a single placement component. Cannulae use IV services.");
			return;
		}

		service.ImplantItemPrototype = proto;
		service.Changed = true;
		actor.OutputHandler.Send($"{service.Name.ColourName()} now supplies {proto.Name.ColourName()} for implant procedures.");
	}

	private static void HospitalServiceSetImplantPowerProcedure(ICharacter actor, IHospitalService service, StringStack ss)
	{
		HospitalServiceSetImplantFollowup(actor, service, ss, SurgicalProcedureType.ConfigureImplantPower,
			"implant power", procedure => service.ImplantPowerProcedure = procedure);
	}

	private static void HospitalServiceSetImplantInterfaceProcedure(ICharacter actor, IHospitalService service, StringStack ss)
	{
		HospitalServiceSetImplantFollowup(actor, service, ss, SurgicalProcedureType.ConfigureImplantInterface,
			"implant interface", procedure => service.ImplantInterfaceProcedure = procedure);
	}

	private static void HospitalServiceSetImplantFollowup(ICharacter actor, IHospitalService service, StringStack ss,
		SurgicalProcedureType procedureType, string description, Action<ISurgicalProcedure?> setter)
	{
		if (ss.IsFinished || ss.SafeRemainingArgument.EqualToAny("none", "clear", "remove"))
		{
			setter(null);
			service.Changed = true;
			actor.OutputHandler.Send($"{service.Name.ColourName()} no longer has an {description} follow-up procedure configured.");
			return;
		}

		var procedure = actor.Gameworld.SurgicalProcedures.GetByIdOrName(ss.SafeRemainingArgument);
		if (procedure is null)
		{
			actor.OutputHandler.Send("There is no such surgical procedure.");
			return;
		}

		if (procedure.Procedure != procedureType)
		{
			actor.OutputHandler.Send($"{procedure.ProcedureName.ColourName()} is {procedure.Procedure.DescribeEnum().ColourValue()}, not {procedureType.DescribeEnum().ColourValue()}.");
			return;
		}

		if (!HospitalImplantCatalogue.CanSupplyImplant(service))
		{
			actor.Send("Choose an implant installation service before adding an included connection.");
			return;
		}

		setter(procedure);
		service.Changed = true;
		actor.OutputHandler.Send($"{service.Name.ColourName()} now uses {procedure.ProcedureName.ColourName()} as its {description} follow-up procedure.");
	}

	private static void HospitalServiceSetAnesthesia(ICharacter actor, IHospitalService service, StringStack ss)
	{
		if (ss.IsFinished || ss.PeekSpeech().EqualToAny("show", "list"))
		{
			actor.OutputHandler.Send(service.AnesthesiaDrug is null
				? $"{service.Name.ColourName()} has no anesthesia drug configured. Cannulation: {(service.AnesthesiaCannulationProcedure is null ? "none".ColourError() : service.AnesthesiaCannulationProcedure.ProcedureName.ColourName())}."
				: $"{service.Name.ColourName()} uses {service.AnesthesiaDrug.Name.ColourName()} at intensity {service.AnesthesiaIntensity.ToString("N2", actor).ColourValue()}. Cannulation: {(service.AnesthesiaCannulationProcedure is null ? "none".ColourError() : service.AnesthesiaCannulationProcedure.ProcedureName.ColourName())}.");
			return;
		}

		var token = ss.PopSpeech();
		if (token.EqualToAny("none", "clear", "remove"))
		{
			service.AnesthesiaDrug = null;
			service.Changed = true;
			actor.OutputHandler.Send($"{service.Name.ColourName()} no longer has an anesthesia drug configured.");
			return;
		}

		var drug = actor.Gameworld.Drugs.GetByIdOrName(token);
		if (drug is null)
		{
			actor.OutputHandler.Send("There is no such drug.");
			return;
		}

		if (!drug.DrugTypes.Contains(DrugType.Anesthesia) || !drug.DrugVectors.HasFlag(DrugVector.Injected))
		{
			actor.OutputHandler.Send($"{drug.Name.ColourName()} must have the {DrugType.Anesthesia.DescribeEnum().ColourValue()} effect and the {DrugVector.Injected.Describe().ColourValue()} vector.");
			return;
		}

		if (!double.IsFinite(drug.IntensityForType(DrugType.Anesthesia)) ||
		    drug.IntensityForType(DrugType.Anesthesia) <= 0.0)
		{
			actor.OutputHandler.Send("That drug has no usable anaesthesia intensity.");
			return;
		}

		if (!ss.IsFinished)
		{
			if (!double.TryParse(ss.PopSpeech(), System.Globalization.NumberStyles.Any, actor, out var intensity) ||
			    !double.IsFinite(intensity) || intensity <= 0.0 || intensity >= 2.5 || !ss.IsFinished)
			{
				actor.OutputHandler.Send("What anesthesia intensity should be targeted? Use a value greater than 0 and less than 2.5.");
				return;
			}

			service.AnesthesiaIntensity = intensity;
		}

		service.AnesthesiaDrug = drug;
		service.Changed = true;
		actor.OutputHandler.Send($"{service.Name.ColourName()} will use {drug.Name.ColourName()} for surgery anesthesia at intensity {service.AnesthesiaIntensity.ToString("N2", actor).ColourValue()}.");
	}

	private static void HospitalServiceSetAnesthesiaCannulationProcedure(ICharacter actor, IHospitalService service, StringStack ss)
	{
		if (ss.IsFinished || ss.SafeRemainingArgument.EqualToAny("none", "clear", "remove"))
		{
			service.AnesthesiaCannulationProcedure = null;
			service.Changed = true;
			actor.OutputHandler.Send(HospitalBloodSupplies.IsBloodService(service)
				? $"{service.Name.ColourName()} will select a suitable IV access procedure automatically."
				: $"{service.Name.ColourName()} will use direct injected anesthesia.");
			return;
		}

		var procedure = actor.Gameworld.SurgicalProcedures.GetByIdOrName(ss.SafeRemainingArgument);
		if (procedure is null)
		{
			actor.OutputHandler.Send("There is no such surgical procedure.");
			return;
		}

		if (procedure.Procedure != SurgicalProcedureType.Cannulation)
		{
			actor.OutputHandler.Send($"{procedure.ProcedureName.ColourName()} is {procedure.Procedure.DescribeEnum().ColourValue()}, not {SurgicalProcedureType.Cannulation.DescribeEnum().ColourValue()}.");
			return;
		}

		service.AnesthesiaCannulationProcedure = procedure;
		service.Changed = true;
		actor.OutputHandler.Send(HospitalBloodSupplies.IsBloodService(service)
			? $"{service.Name.ColourName()} will use {procedure.ProcedureName.ColourName()} when IV access is needed."
			: $"{service.Name.ColourName()} will cannulate patients with {procedure.ProcedureName.ColourName()} before starting IV anesthesia.");
	}

	private static void HospitalServiceSetAnesthesiaIntensity(ICharacter actor, IHospitalService service, StringStack ss)
	{
		if (ss.IsFinished || !double.TryParse(ss.PopSpeech(), System.Globalization.NumberStyles.Any, actor, out var intensity) ||
		    !double.IsFinite(intensity) || intensity <= 0.0 || intensity >= 2.5 || !ss.IsFinished)
		{
			actor.OutputHandler.Send("What anesthesia intensity should be targeted? Use a value greater than 0 and less than 2.5.");
			return;
		}

		service.AnesthesiaIntensity = intensity;
		service.Changed = true;
		actor.OutputHandler.Send($"{service.Name.ColourName()} will target anesthesia intensity {intensity.ToString("N2", actor).ColourValue()}.");
	}

	private static void HospitalBloodStock(ICharacter actor, StringStack ss)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital) || !RequireHospitalManager(actor, hospital))
		{
			return;
		}

		if (ss.IsFinished || ss.PeekSpeech().EqualToAny("show", "list"))
		{
			if (!ss.IsFinished)
			{
				ss.PopSpeech();
			}

			if (ss.IsFinished)
			{
				ShowHospitalBloodStocks(actor, hospital);
				return;
			}

			if (!TryGetHospitalBloodtype(actor, ss.SafeRemainingArgument, out var bloodtype))
			{
				return;
			}

			var policy = hospital.BloodStockPolicyFor(bloodtype, false);
			actor.OutputHandler.Send(policy?.Show(actor) ??
				$"{hospital.Name.ColourName()} has no blood stock policy for {bloodtype.Name.ColourName()}. Current stock is {HospitalMedicalServiceRunner.CurrentBloodStockLitres(hospital, bloodtype).ToString("N3", actor).ColourValue()}L.");
			return;
		}

		switch (ss.PopSpeech().CollapseString().ToLowerInvariant())
		{
			case "clear":
			case "remove":
			case "delete":
				HospitalBloodStockClear(actor, hospital, ss);
				return;
			case "set":
				HospitalBloodStockSet(actor, hospital, ss);
				return;
			default:
				actor.OutputHandler.Send("Hospital bloodstock syntax is bloodstock show [bloodtype], bloodstock set <bloodtype|all> target <litres>, bloodstock set <bloodtype|all> price <amount>, or bloodstock clear <bloodtype|all>.");
				return;
		}
	}

	private static void ShowHospitalBloodStocks(ICharacter actor, IHospital hospital)
	{
		actor.OutputHandler.Send(StringUtilities.GetTextTable(
			actor.Gameworld.Bloodtypes.OrderBy(x => x.Name).Select(x =>
			{
				var policy = hospital.BloodStockPolicyFor(x, false);
				return new List<string>
				{
					x.Name,
					HospitalMedicalServiceRunner.CurrentBloodStockLitres(hospital, x).ToString("N3", actor) + "L",
					policy is null ? "-" : policy.TargetLitres.ToString("0.000######", actor) + "L",
					policy is null ? "Default" : hospital.Currency.Describe(policy.PricePerLitre, CurrencyDescriptionPatternType.ShortDecimal)
				};
			}),
			new List<string> { "Blood", "Stock", "Target", "Price/L" },
			actor,
			Telnet.Green,
			2));
	}

	private static void HospitalBloodStockSet(ICharacter actor, IHospital hospital, StringStack ss)
	{
		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which blood type policy do you want to set?");
			return;
		}

		var targetText = ss.PopSpeech();
		var bloodtypes = new List<IBloodtype>();
		if (targetText.EqualTo("all"))
		{
			bloodtypes.AddRange(actor.Gameworld.Bloodtypes);
		}
		else if (TryGetHospitalBloodtype(actor, targetText, out var bloodtype))
		{
			bloodtypes.Add(bloodtype);
		}
		else
		{
			return;
		}

		if (!bloodtypes.Any())
		{
			actor.OutputHandler.Send("There are no blood types configured.");
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Do you want to set target or price?");
			return;
		}

		switch (ss.PopSpeech().CollapseString().ToLowerInvariant())
		{
			case "target":
			case "stock":
			case "level":
				if (ss.IsFinished || !double.TryParse(ss.PopSpeech(), System.Globalization.NumberStyles.Any, actor, out var litres) || !double.IsFinite(litres) || litres < 0.0)
				{
					actor.OutputHandler.Send("What non-negative target stock in litres should this blood type have?");
					return;
				}

				foreach (var type in bloodtypes)
				{
					hospital.BloodStockPolicyFor(type, true)!.TargetLitres = litres;
				}

				actor.OutputHandler.Send(targetText.EqualTo("all")
					? $"{hospital.Name.ColourName()} will target {litres.ToString("N3", actor).ColourValue()}L of every blood type."
					: $"{hospital.Name.ColourName()} will target {litres.ToString("N3", actor).ColourValue()}L of {bloodtypes[0].Name.ColourName()} blood.");
				return;
			case "price":
			case "pay":
			case "rate":
				if (ss.IsFinished || !hospital.Currency.TryGetBaseCurrency(ss.SafeRemainingArgument, out var price) || price < 0.0M)
				{
					actor.OutputHandler.Send("What non-negative donor price per litre should this blood type have?");
					return;
				}

				foreach (var type in bloodtypes)
				{
					hospital.BloodStockPolicyFor(type, true)!.PricePerLitre = price;
				}

				actor.OutputHandler.Send(targetText.EqualTo("all")
					? $"{hospital.Name.ColourName()} will pay {hospital.Currency.Describe(price, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} per litre for every blood type while below target."
					: $"{hospital.Name.ColourName()} will pay {hospital.Currency.Describe(price, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} per litre for {bloodtypes[0].Name.ColourName()} blood while below target.");
				return;
			default:
				actor.OutputHandler.Send("Do you want to set target or price?");
				return;
		}
	}

	private static void HospitalBloodStockClear(ICharacter actor, IHospital hospital, StringStack ss)
	{
		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which blood type policy do you want to clear?");
			return;
		}

		var targetText = ss.SafeRemainingArgument;
		if (targetText.EqualTo("all"))
		{
			var policies = hospital.BloodStockPolicies.ToList();
			foreach (var bloodPolicy in policies)
			{
				hospital.RemoveBloodStockPolicy(bloodPolicy);
			}

			actor.OutputHandler.Send($"You clear all blood stock policies at {hospital.Name.ColourName()}.");
			return;
		}

		if (!TryGetHospitalBloodtype(actor, targetText, out var bloodtype))
		{
			return;
		}

		var policy = hospital.BloodStockPolicyFor(bloodtype, false);
		if (policy is null)
		{
			actor.OutputHandler.Send($"{hospital.Name.ColourName()} has no blood stock policy for {bloodtype.Name.ColourName()}.");
			return;
		}

		hospital.RemoveBloodStockPolicy(policy);
		actor.OutputHandler.Send($"You clear the blood stock policy for {bloodtype.Name.ColourName()} at {hospital.Name.ColourName()}.");
	}

	private static bool TryGetHospitalBloodtype(ICharacter actor, string text, out IBloodtype bloodtype)
	{
		bloodtype = actor.Gameworld.Bloodtypes.GetByIdOrName(text)!;
		if (bloodtype is not null)
		{
			return true;
		}

		actor.OutputHandler.Send("There is no such blood type.");
		return false;
	}
	private static void HospitalCash(ICharacter actor, StringStack ss)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital) || !RequireHospitalManager(actor, hospital))
		{
			return;
		}

		if (ss.IsFinished)
		{
			HospitalCashBalance(actor, hospital);
			return;
		}

		switch (ss.PopSpeech().CollapseString().ToLowerInvariant())
		{
			case "balance":
			case "bal":
			case "show":
				HospitalCashBalance(actor, hospital);
				return;
			case "deposit":
			case "dep":
				HospitalCashDeposit(actor, ss);
				return;
			case "withdraw":
			case "with":
				HospitalCashWithdraw(actor, ss);
				return;
			case "ledger":
			case "history":
				HospitalCashLedger(actor, ss);
				return;
			default:
				actor.OutputHandler.Send("Hospital cash syntax is cash [balance|deposit <amount>|withdraw <amount>|ledger [count]].");
				return;
		}
	}

	private static void HospitalCashBalance(ICharacter actor, IHospital hospital)
	{
		actor.OutputHandler.Send(
			$"{hospital.Name.ColourName()} has {hospital.Currency.Describe(hospital.CashBalance, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} in virtual cash and {hospital.Currency.Describe(hospital.AvailableFunds, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} total available funds.");
	}

	private static void HospitalCashDeposit(ICharacter actor, StringStack ss)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital) || !RequireHospitalManager(actor, hospital))
		{
			return;
		}

		if (ss.IsFinished || !hospital.Currency.TryGetBaseCurrency(ss.SafeRemainingArgument, out var amount) || amount <= 0.0M)
		{
			actor.OutputHandler.Send($"How much {hospital.Currency.Name.ColourName()} do you want to deposit?");
			return;
		}

		if (!TryPrepareHospitalCash(actor, hospital, amount, "Hospital manager cash deposit", out var deposit, out var error))
		{
			actor.OutputHandler.Send(error);
			return;
		}

		deposit.Settle();
		actor.OutputHandler.Send(
			$"You deposit {hospital.Currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} into {hospital.Name.ColourName()}'s virtual cash balance.");
	}

	private static void HospitalCashWithdraw(ICharacter actor, StringStack ss)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital) || !RequireHospitalManager(actor, hospital))
		{
			return;
		}

		if (ss.IsFinished || !hospital.Currency.TryGetBaseCurrency(ss.SafeRemainingArgument, out var amount) || amount <= 0.0M)
		{
			actor.OutputHandler.Send($"How much {hospital.Currency.Name.ColourName()} do you want to withdraw?");
			return;
		}

		if (!VirtualCashLedger.Debit(hospital, hospital.Currency, amount, actor, actor, "CashWithdrawal",
			    "Hospital manager cash withdrawal", null,
			    hospital.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime, out var error))
		{
			actor.OutputHandler.Send(error);
			return;
		}

		var cash = CurrencyGameItemComponentProto.CreateNewCurrencyPile(hospital.Currency,
			hospital.Currency.FindCoinsForAmount(amount, out _));
		cash.SetOwner(actor);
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
			$"You withdraw {hospital.Currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} from {hospital.Name.ColourName()}'s virtual cash balance.");
	}

	private static void HospitalCashLedger(ICharacter actor, StringStack ss)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital) || !RequireHospitalManager(actor, hospital))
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
		var entries = VirtualCashLedger.LedgerEntries(hospital, count).ToList();
		var summaries = VirtualCashLedger.StatementSummary(hospital, actor);
		if (!entries.Any() && string.IsNullOrEmpty(summaries))
		{
			actor.OutputHandler.Send($"{hospital.Name.ColourName()} does not have any cash ledger entries.");
			return;
		}

		var sb = new StringBuilder();
		sb.AppendLine($"Hospital Cash Ledger - {hospital.Name}".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
		foreach (var entry in entries)
		{
			AppendHospitalBlock(sb, actor, entry.RealDateTime.ToString("g", actor),
				("Actor", entry.ActorName ?? string.Empty),
				("Amount", hospital.Currency.Describe(entry.Amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()),
				("Balance", hospital.Currency.Describe(entry.BalanceAfter, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()),
				("Route", $"{entry.SourceKind}->{entry.DestinationKind}".ColourCommand()),
				("Reason", entry.Reason));
		}
		if (!string.IsNullOrEmpty(summaries))
		{
			sb.AppendLine();
			sb.Append(summaries);
		}

		actor.OutputHandler.Send(sb.ToString());
	}

	internal sealed class HospitalPaymentSelection
	{
		public HospitalPaymentMethod Method { get; set; }
		public IBankPaymentItem? PaymentItem { get; init; }
		public HospitalBankQuote? BankQuote { get; set; }
	}

	private static void HospitalRequest(ICharacter actor, StringStack ss)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital))
		{
			return;
		}

		if (!hospital.IsTrading)
		{
			actor.OutputHandler.Send($"{hospital.Name.ColourName()} is not presently accepting patients.");
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which hospital service do you want to request?");
			return;
		}

		var service = hospital.ServiceByIdOrName(ss.PopSpeech());
		if (service is null || !service.IsActive)
		{
			actor.OutputHandler.Send("There is no active hospital service like that.");
			return;
		}

		if (!HospitalMedicalServiceRunner.CanBeRequestedStandalone(service))
		{
			actor.OutputHandler.Send($"{service.Name.ColourName()} is an internal hospital care component and cannot be requested directly.");
			return;
		}

		var patient = actor;
		var payment = new HospitalPaymentSelection
		{
			Method = HospitalServiceBilling.NormalisePaymentMethod(service, HospitalPaymentMethod.Cash)
		};
		var procedureParameters = string.Empty;

		while (!ss.IsFinished)
		{
			var token = ss.PopSpeech();
			if (token.EqualTo("for"))
			{
				if (ss.IsFinished)
				{
					actor.OutputHandler.Send("Who is the patient?");
					return;
				}

				patient = actor.TargetActor(ss.PopSpeech());
				if (patient is null)
				{
					actor.OutputHandler.Send("You do not see that patient here.");
					return;
				}

				continue;
			}

			if (token.EqualToAny("params", "parameters", "parameter", "target", "targets"))
			{
				if (ss.IsFinished)
				{
					actor.OutputHandler.Send("What procedure parameter or target should be passed to the hospital service?");
					return;
				}

				var parameters = new List<string>();
				while (!ss.IsFinished && !IsHospitalRequestOption(ss.PeekSpeech()))
				{
					parameters.Add(ss.PopSpeech());
				}

				if (!parameters.Any())
				{
					actor.OutputHandler.Send("What procedure parameter or target should be passed to the hospital service?");
					return;
				}

				var parameter = parameters.ListToString(separator: " ");
				procedureParameters = string.IsNullOrWhiteSpace(procedureParameters)
					? parameter
					: $"{procedureParameters} {parameter}";
				continue;
			}

			if (token.EqualToAny("debt", "account"))
			{
				payment = new HospitalPaymentSelection { Method = HospitalPaymentMethod.Debt };
				continue;
			}

			if (token.EqualTo("cash"))
			{
				payment = new HospitalPaymentSelection { Method = HospitalPaymentMethod.Cash };
				continue;
			}

			if (token.EqualTo("with"))
			{
				if (ss.IsFinished)
				{
					actor.OutputHandler.Send("Which payment item do you want to use?");
					return;
				}

				var item = actor.TargetItem(ss.SafeRemainingArgument);
				var paymentItem = item?.GetItemType<IBankPaymentItem>();
				if (paymentItem is null)
				{
					actor.OutputHandler.Send("You do not have any such bank payment item.");
					return;
				}

				payment = new HospitalPaymentSelection { Method = HospitalPaymentMethod.BankPaymentItem, PaymentItem = paymentItem };
				break;
			}

			if (token.EqualToAny("waive", "free"))
			{
				if (!RequireHospitalManager(actor, hospital))
				{
					return;
				}

				payment = new HospitalPaymentSelection { Method = HospitalPaymentMethod.Waived };
				continue;
			}

			actor.OutputHandler.Send($"Unknown hospital request option {token.ColourCommand()}.");
			return;
		}

		payment.Method = HospitalServiceBilling.NormalisePaymentMethod(service, payment.Method);

		if (payment.Method == HospitalPaymentMethod.Debt && !service.AllowDebt)
		{
			actor.OutputHandler.Send($"{service.Name.ColourName()} cannot be charged to medical debt.");
			return;
		}

		if (!CharacterInstanceIdentityComparer.SamePhysicalInstance(actor, patient))
		{
			if (!HospitalParticipantsPresent(actor, patient, actor.Location))
			{
				actor.OutputHandler.Send("You must be here with a visible patient to request treatment.");
				return;
			}

			if (patient.IsHelpless || !patient.State.IsConscious())
			{
				if (service.ConsentPolicy != HospitalServiceConsentPolicy.EmergencyPresumedConsent)
				{
					actor.OutputHandler.Send($"{service.Name.ColourName()} requires the patient's informed consent and cannot be requested for a helpless patient by another person.");
					return;
				}
			}
			else
			{
				if (patient.EffectsOfType<Accept>().Any(x => x.Proposal is HospitalConsentProposal))
				{
					actor.OutputHandler.Send("That patient already has a pending hospital offer. Wait for it to be resolved before making another.");
					return;
				}

				if (HasActiveHospitalRequest(actor, hospital, patient, out var active))
				{
					actor.OutputHandler.Send(active);
					return;
				}

				if (payment.Method == HospitalPaymentMethod.BankPaymentItem && service.Price > 0M &&
				    !TryQuoteHospitalCard(actor, hospital, payment, service.Price, out var error))
				{
					actor.OutputHandler.Send(error);
					return;
				}

				HospitalSurgicalPlan? surgery = null;
				HospitalImplantPlan? implants = null;
				HospitalProstheticPlan? fitting = null;
				if (HospitalSurgicalPlan.AppliesTo(service) || HospitalImplantCatalogue.UsesPlanner(service) ||
				    HospitalProstheticPlan.AppliesTo(service))
				{
					var availability = HospitalServiceAvailability.Evaluate(hospital, service, actor, patient, procedureParameters);
					if (!availability.Available)
					{
						actor.OutputHandler.Send($"{service.Name.ColourName()} is currently unavailable: {availability.Reason.Fullstop()}");
						return;
					}

					surgery = availability.Surgery;
					implants = availability.Implants;
					fitting = availability.Fitting;
				}

				new HospitalConsentProposal(actor, patient, hospital, service, payment, procedureParameters, surgery, implants, fitting).Offer();
				return;
			}
		}

		TryCreateHospitalRequest(actor, hospital, service, patient, payment, procedureParameters, out _, out var message);
		actor.OutputHandler.Send(message);
	}

	private static bool IsHospitalRequestOption(string token)
	{
		return token.EqualToAny(
			"for",
			"params",
			"parameters",
			"parameter",
			"target",
			"targets",
			"debt",
			"account",
			"cash",
			"with",
			"waive",
			"free");
	}

	private static void HospitalCancel(ICharacter actor, StringStack ss)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital))
		{
			return;
		}

		string? selectorMessage = null;
		var request = ss.IsFinished
			? ActiveCancellableHospitalRequestFor(actor, hospital, out selectorMessage)
			: hospital.RequestById(ss.PopSpeech());
		if (request is null)
		{
			actor.OutputHandler.Send(selectorMessage ?? "There is no such hospital service request.");
			return;
		}

		TryCancelHospitalRequest(actor, hospital, request, out var message);
		actor.OutputHandler.Send(message);
	}

	private static IHospitalServiceRequest? ActiveCancellableHospitalRequestFor(ICharacter actor, IHospital hospital,
		out string? message)
	{
		var actorId = CharacterInstanceIdentityComparer.IdentityId(actor);
		var requests = hospital.ActiveServiceRequests
		                       .Where(x => x.RequesterId == actorId || x.PatientId == actorId ||
		                                   actor.IsAdministrator() || hospital.IsManager(actor) ||
		                                   hospital.IsProprietor(actor))
		                       .OrderBy(x => x.CreatedAt)
		                       .ToList();
		if (!requests.Any())
		{
			message = "You do not have any active hospital service requests here.";
			return null;
		}

		if (requests.Count == 1)
		{
			message = null;
			return requests.Single();
		}

		message = $"Which hospital service request do you want to cancel? Your active requests are {requests.Select(x => $"#{x.Id.ToString("N0", actor)} {x.Service.Name.ColourName()}").ListToString()}.";
		return null;
	}

	private static bool CanCancelHospitalRequest(ICharacter actor, IHospital hospital, IHospitalServiceRequest request)
	{
		if (actor.IsAdministrator() || hospital.IsManager(actor) || hospital.IsProprietor(actor))
		{
			return true;
		}

		var actorId = CharacterInstanceIdentityComparer.IdentityId(actor);
		return request.RequesterId == actorId || request.PatientId == actorId;
	}

	internal static bool TryCancelHospitalRequest(ICharacter actor, IHospital hospital, IHospitalServiceRequest request,
		out string message, string? taskReason = null)
	{
		if (!CanCancelHospitalRequest(actor, hospital, request))
		{
			message = "Only the requester, patient, hospital managers, proprietors, and administrators can cancel that hospital service request.";
			return false;
		}

		if (request.Status is HospitalServiceRequestStatus.Completed or HospitalServiceRequestStatus.Cancelled or
		    HospitalServiceRequestStatus.Declined or HospitalServiceRequestStatus.Failed)
		{
			message = $"Hospital request #{request.Id.ToString("N0", actor).ColourValue()} is already {request.Status.DescribeEnum().ColourName()}.";
			return false;
		}

		var task = HospitalTaskForRequest(hospital, request);
		var doctor = task?.AssignedEmployee;
		var inTreatment = request.Status is HospitalServiceRequestStatus.Assigned or HospitalServiceRequestStatus.InProgress;
		if (!HospitalMedicalServiceRunner.TrySettleCollectedDonation(request, task, out message))
		{
			return false;
		}

		var (abortedProcedures, stoppedActions) = CancelHospitalMedicalEffects(hospital, request, task);
		if (HospitalMedicalServiceRunner.TryFinishInterruptedIvRemoval(request, task, actor, out message))
		{
			return true;
		}

		if (!HospitalMedicalServiceRunner.TryReleasePendingUsage(hospital, request, task, out var released))
		{
			message = HospitalMedicalServiceRunner.AwaitingUsageRelease;
			return false;
		}

		var cleanedIvWorkflow = HospitalMedicalServiceRunner.CleanupIvWorkflowForTerminalRequest(hospital, request,
			task);
		var reason = $"Cancelled by {actor.HowSeen(actor, colour: false)}.";
		var siteStatus = HospitalSurgicalPlan.SiteStatus(request);
		request.MarkStatus(HospitalServiceRequestStatus.Cancelled,
			$"{reason} Amounts already paid or charged remain on the request. Cancellation does not refund completed or partially completed work. {siteStatus}".TrimEnd());
		if ((cleanedIvWorkflow || HospitalImplantPlan.For(request) is not null ||
		     HospitalProstheticPlan.IsEncoded(request.ProcedureParameters) ||
		     HospitalSurgicalPlan.AppliesTo(request.Service) || HospitalBloodSupplies.IsBloodService(request.Service) ||
		     HospitalMedicalServiceRunner.UsesCommandRoutedWoundCare(request.Service)) &&
		    (inTreatment || abortedProcedures > 0 || stoppedActions > 0))
		{
			if (siteStatus.Length > 0 && request.Patient is { } patient &&
			    !CharacterInstanceIdentityComparer.SamePhysicalInstance(actor, patient))
			{
				patient.OutputHandler.Send(siteStatus);
			}

			if (!HospitalPatientFlow.DeferRecoveryIfOffline(request))
			{
				HospitalPatientFlow.TransferAfterFailedTreatment(hospital, request, doctor,
					"Hospital cancellation recovery routing");
			}
		}

		if (task is not null &&
		    task.Status is not (EmploymentTaskStatus.Completed or EmploymentTaskStatus.Cancelled or EmploymentTaskStatus.Failed))
		{
			if (!hospital.TaskBoard.CancelActiveTask(task, taskReason is null ? null : actor,
			        string.IsNullOrWhiteSpace(taskReason) ? reason : taskReason))
			{
				message = $"Hospital request #{request.Id.ToString("N0", actor).ColourValue()} was cancelled, but its linked employment task could not be cancelled.";
				return false;
			}
		}

		message = $"You cancel hospital request #{request.Id.ToString("N0", actor).ColourValue()} ({request.Service.Name.ColourName()}).";
		if (HospitalServiceBilling.IsUsageBilledServiceType(request.Service.ServiceType))
		{
			if (request.Patient is { } patient && CharacterInstanceIdentityComparer.SamePhysicalInstance(actor, patient))
			{
				message += $" {HospitalServiceBilling.DescribePatientReceipt(request, actor)}";
			}
			else
			{
				message += " Charges for treatment already started stay on the patient's account.";
				if (request.Patient is { } recipient && !recipient.State.HasFlag(CharacterState.Stasis))
				{
					recipient.OutputHandler.Send($"Your hospital request was cancelled. {HospitalServiceBilling.DescribePatientReceipt(request, recipient)}");
				}
			}
		}
		else if (request.Service.ServiceType == HospitalServiceType.BloodDonation)
		{
			message += " No patient fee was charged. Incomplete donations earn no payout.";
		}
		else
		{
			message += " There is no refund for cancelling this service.";
		}

		if (released)
		{
			message += " The reservation for treatment that never started was released.";
		}

		if (stoppedActions > 0)
		{
			message += " The current wound care was stopped.";
		}

		if (abortedProcedures > 0)
		{
			message += $" {abortedProcedures.ToString("N0", actor).ColourValue()} staged surgical procedure{(abortedProcedures == 1 ? " was" : "s were")} aborted.";
		}

		if (siteStatus.Length > 0)
		{
			message += $" {siteStatus}";
		}

		if (cleanedIvWorkflow)
		{
			message += " Active IV gear was neutralised and disconnected where possible.";
		}

		return true;
	}

	private static (int Procedures, int WoundActions) CancelHospitalMedicalEffects(IHospital hospital,
		IHospitalServiceRequest request,
		IEmploymentActiveTask? task)
	{
		var employees = hospital.ActiveEmploymentContracts()
		                        .Select(x => x.Employee)
		                        .Concat(task?.AssignedEmployee is null ? [] : [task.AssignedEmployee])
		                        .Where(x => x is not null)
		                        .DistinctPhysicalInstances()
		                        .ToList();
		var count = 0;
		var stopped = 0;
		foreach (var employee in employees)
		{
			stopped += HospitalMedicalServiceRunner.StopWoundCare(employee, request);
			var effects = (employee.CombinedEffectsOfType<SurgicalProcedureEffect>() ?? [])
			              .Where(x => x.HospitalRequestId == request.Id)
			              .ToList();
			foreach (var effect in effects)
			{
				effect.OnProcedureResolved = null;
				employee.RemoveEffect(effect, true);
				count++;
			}
		}

		return (count, stopped);
	}

	private static bool HasActiveHospitalRequest(ICharacter requester, IHospital hospital, ICharacter patient,
		out string message)
	{
		var patientId = CharacterInstanceIdentityComparer.IdentityId(patient);
		var activeRequest = hospital.ActiveServiceRequests
		                            .FirstOrDefault(x => x.PatientId == patientId);
		if (activeRequest is not null)
		{
			var activePatientDescription = CharacterInstanceIdentityComparer.SamePhysicalInstance(requester, patient)
				? "you"
				: patient.HowSeen(requester);
			message = $"There is already an active {activeRequest.Service.Name.ColourName()} request " +
			          $"(#{activeRequest.Id.ToString("N0", requester).ColourValue()}) for {activePatientDescription} at this hospital. " +
			          "Cancel or complete it before requesting another service.";
			return true;
		}

		message = string.Empty;
		return false;
	}

	private static bool TryCreateHospitalRequest(ICharacter requester, IHospital hospital, IHospitalService service,
		ICharacter patient, HospitalPaymentSelection payment, string procedureParameters,
		out IHospitalServiceRequest? bookedRequest, out string message, HospitalSurgicalPlan? offer = null,
		HospitalImplantPlan? implantOffer = null, HospitalProstheticPlan? fittingOffer = null)
	{
		bookedRequest = null;
		if (HasActiveHospitalRequest(requester, hospital, patient, out message))
		{
			return false;
		}

		var availability = HospitalServiceAvailability.Evaluate(hospital, service, requester, patient, procedureParameters);
		if (!availability.Available)
		{
			message = $"{service.Name.ColourName()} is currently unavailable: {availability.Reason.Fullstop()}";
			return false;
		}

		if (offer is not null && availability.Surgery?.Parameters != offer.Parameters ||
		    implantOffer is not null && availability.Implants?.Save() != implantOffer.Save() ||
		    fittingOffer is not null && availability.Fitting != fittingOffer)
		{
			message = "The selected procedure or target has changed. Make a new request to review the current terms.";
			return false;
		}

		if (availability.Implants is { } visit && service is not HospitalService { ImplantPlan: not null })
		{
			service = new HospitalService(hospital, visit);
		}

		if (!TryPrepareHospitalCharge(requester, hospital, service, payment, patient, out var charge, out message))
		{
			return false;
		}

		HospitalServiceRequest request;
		try
		{
			request = LoanService.GuardedTransaction(hospital.Gameworld, () =>
			{
				var booking = new HospitalServiceRequest(hospital, service, requester, patient, payment.Method);
				LoanService.OnRollback(() => hospital.Gameworld.SaveManager.Abort(booking));
				booking.ProcedureParameters = HospitalImplantPlan.For(booking)?.Save() ??
				                              availability.Fitting?.Save() ?? availability.Surgery?.Parameters ?? procedureParameters;
				booking.OperatingTheatreRoomId = availability.TreatmentRoom?.Id;
				if (availability.Surgery is { } surgery && HospitalMedicalServiceRunner.ShouldUseTreatmentTheatre(service))
				{
					booking.OperatingTheatreRoomId = surgery.Location.Id;
				}

				booking.MarkCharged(charge.AmountPaid, charge.DebtCharged,
					HospitalServiceBilling.IsDonorPaidServiceType(service.ServiceType) ? 0M : null);
				charge.Settle();
				var task = hospital.TaskBoard.CreateActiveTask(
					$"treat {booking.PatientName}: {service.Name}",
					new EmploymentActionPlan(ServiceRequestActionSteps(hospital, booking)),
					null,
					idempotencyKey: $"hospital-request:{booking.Id.ToString("F0", requester)}",
					priority: 10);
				booking.EmploymentTaskId = task.Id;
				booking.MarkStatus(HospitalServiceRequestStatus.Queued,
					$"Queued as employment task {task.CorrelationId:D}.");
				LoanService.PublishOnCommit(() => hospital.AddServiceRequest(booking));
				if (charge.AmountPaid + charge.DebtCharged > 0M)
				{
					LoanService.AfterCommit(() => requester.Gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
						EconomicActivityType.Service, EconomicVolumeClassification.Exchange, hospital.Currency.Id,
						charge.AmountPaid + charge.DebtCharged, hospital.EconomicZone.Id, requester.Id, requester.FrameworkItemType,
						hospital.Id, hospital.FrameworkItemType, service.Id, service.FrameworkItemType, service.Name)));
				}

				return booking;
			}, booking => booking.IsBookingCommitted());
		}
		catch (Exception failure) when (LoanService.IsDatabaseFailure(failure))
		{
			message = "The hospital could not save the booking. No payment was taken. Please try again.";
			return false;
		}

		bookedRequest = request;
		var amountPaid = charge.AmountPaid;
		var debtCharged = charge.DebtCharged;
		var patientDescription = CharacterInstanceIdentityComparer.SamePhysicalInstance(requester, patient)
			? "you"
			: patient.HowSeen(requester);
		message = $"Hospital request #{request.Id.ToString("F0", requester).ColourValue()} for {service.Name.ColourName()} is queued for {patientDescription}.";
		if (HospitalImplantPlan.For(request) is { } implants)
		{
			if (implants.Steps.Length > 1)
			{
				message += $" All {implants.Steps.Length.ToString("N0", requester).ColourValue()} procedures are on this request.";
			}

			if (CharacterInstanceIdentityComparer.SamePhysicalInstance(requester, patient))
			{
				message += $" Use {$"hospital i status {request.Id.ToString("F0", requester)}".ColourCommand()} to check each line.";
			}
		}

		if (availability.Fitting is { } fitting)
		{
			message += $" Booked a fitting for {fitting.Describe(requester)}.";
			if (amountPaid + debtCharged > 0M) message += $" {HospitalProstheticPlan.FeeTerms}";
		}

		if (availability.Surgery is { } selected)
		{
			message += $" Booked {selected.Description.ColourName()}.";
		}

		if (amountPaid > 0.0M)
		{
			message += $" You paid {hospital.Currency.Describe(amountPaid, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}.{HospitalBankFee(hospital, payment)}";
		}
		else if (debtCharged > 0.0M)
		{
			message += $" The hospital charged {hospital.Currency.Describe(debtCharged, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} to the patient's account.";
		}

		if (HospitalServiceBilling.IsUsageBilledServiceType(service.ServiceType) && payment.Method != HospitalPaymentMethod.Waived)
		{
			message += CharacterInstanceIdentityComparer.SamePhysicalInstance(requester, patient)
				? "\nEach phase is charged to your hospital account when it starts."
				: "\nEach phase is charged to the patient's hospital account when it starts.";
			message += " Prepaid credit is used first. Cancelling keeps charges for work already started. " +
			           HospitalServiceBilling.DescribeComponentRates(hospital, service.ServiceType);
		}
		else if (HospitalServiceBilling.IsDonorPaidServiceType(service.ServiceType))
		{
			message += "\nThere is no patient charge. Any donor payout is issued after a successful collection.";
		}

		if (availability.BloodEstimate is not null &&
		    CharacterInstanceIdentityComparer.SamePhysicalInstance(requester, patient))
		{
			message += $"\n{availability.DescribeBloodEstimate(hospital, requester)}";
		}

		return true;
	}

	private static IEnumerable<IEmploymentActionStep> ServiceRequestActionSteps(IHospital hospital, IHospitalServiceRequest request)
	{
		if (HospitalMedicalServiceRunner.ShouldUseTreatmentTheatre(request.Service))
		{
			yield return new HospitalPatientPreparationActionStep(hospital, request);
		}

		if (HospitalSupplyPreparationActionStep.HasPreparatorySupplyWork(hospital, request))
		{
			yield return new HospitalSupplyPreparationActionStep(hospital, request);
		}

		yield return new HospitalServiceActionStep(hospital, request);
	}

	private static void HospitalDebt(ICharacter actor, StringStack ss)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital))
		{
			return;
		}

		if (!ss.IsFinished && ss.PeekSpeech().EqualToAny("pay", "prepay", "deposit"))
		{
			ss.PopSpeech();
			HospitalDebtPay(actor, hospital, ss);
			return;
		}

		if (!ss.IsFinished && ss.PeekSpeech().EqualToAny("list", "accounts", "owing", "owed"))
		{
			ss.PopSpeech();
			HospitalDebtList(actor, hospital);
			return;
		}

		if (!ss.IsFinished && ss.PeekSpeech().EqualToAny("forgive", "waive", "writeoff", "write-off"))
		{
			ss.PopSpeech();
			HospitalDebtForgive(actor, hospital, ss);
			return;
		}

		var patient = ss.IsFinished ? actor : actor.TargetActor(ss.SafeRemainingArgument);
		if (patient is null)
		{
			actor.OutputHandler.Send("You do not see that patient here.");
			return;
		}

		var account = hospital.DebtAccountFor(patient, false);
		actor.OutputHandler.Send(account?.Show(actor) ??
			(CharacterInstanceIdentityComparer.SamePhysicalInstance(actor, patient)
				? $"You have no debt account at {hospital.Name.ColourName()}."
				: $"{patient.HowSeen(actor, true)} has no debt account at {hospital.Name.ColourName()}."));
	}

	private static void HospitalDebtPay(ICharacter actor, IHospital hospital, StringStack ss)
	{
		if (ss.IsFinished || !hospital.Currency.TryGetBaseCurrency(ss.PopSpeech(), out var amount) || amount <= 0.0M)
		{
			actor.OutputHandler.Send("What positive amount do you want to pay to the hospital account?");
			return;
		}

		var patient = actor;
		var payment = new HospitalPaymentSelection { Method = HospitalPaymentMethod.Cash };
		while (!ss.IsFinished)
		{
			var token = ss.PopSpeech();
			if (token.EqualTo("for"))
			{
				if (ss.IsFinished)
				{
					actor.OutputHandler.Send("Whose hospital account do you want to pay?");
					return;
				}

				patient = actor.TargetActor(ss.PopSpeech());
				if (patient is null)
				{
					actor.OutputHandler.Send("You do not see that patient here.");
					return;
				}

				continue;
			}

			if (token.EqualTo("cash"))
			{
				payment = new HospitalPaymentSelection { Method = HospitalPaymentMethod.Cash };
				continue;
			}

			if (token.EqualTo("with"))
			{
				if (ss.IsFinished)
				{
					actor.OutputHandler.Send("Which payment item do you want to use?");
					return;
				}

				var item = actor.TargetItem(ss.SafeRemainingArgument);
				var paymentItem = item?.GetItemType<IBankPaymentItem>();
				if (paymentItem is null)
				{
					actor.OutputHandler.Send("You do not have any such bank payment item.");
					return;
				}

				payment = new HospitalPaymentSelection { Method = HospitalPaymentMethod.BankPaymentItem, PaymentItem = paymentItem };
				break;
			}

			actor.OutputHandler.Send($"Unknown hospital account payment option {token.ColourCommand()}.");
			return;
		}

		var account = hospital.DebtAccountFor(patient, false);
		var reference = $"Hospital account payment for {account?.PatientName ?? patient.PersonalName.GetName(NameStyle.FullName)}";
		if (!TryPrepareHospitalTender(actor, hospital, amount, payment, reference, out var charge, out var error))
		{
			actor.OutputHandler.Send(error);
			return;
		}

		account ??= hospital.DebtAccountFor(patient, true)!;
		charge.Settle();
		account.Pay(amount, reference);
		var status = account.Balance > 0.0M
			? $"remaining balance {hospital.Currency.Describe(account.Balance, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}"
			: account.Balance < 0.0M
				? $"prepaid credit {hospital.Currency.Describe(-account.Balance, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}"
				: "the account settled".ColourValue();
		actor.OutputHandler.Send($"You pay {hospital.Currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} to {hospital.Name.ColourName()} for {account.PatientName.ColourName()}, leaving {status}.{HospitalBankFee(hospital, payment)}");
	}

	private static void HospitalDebtList(ICharacter actor, IHospital hospital)
	{
		if (!RequireHospitalManager(actor, hospital))
		{
			return;
		}

		var accounts = hospital.PatientDebtAccounts
		                       .Where(x => x.Balance > 0.0M)
		                       .OrderByDescending(x => x.Balance)
		                       .ThenBy(x => x.PatientName)
		                       .ToList();
		if (!accounts.Any())
		{
			actor.OutputHandler.Send($"{hospital.Name.ColourName()} has no patient debt accounts with an owing balance.");
			return;
		}

		actor.OutputHandler.Send(StringUtilities.GetTextTable(
			accounts.Select(x => new List<string>
			{
				x.Id.ToString("N0", actor),
				x.PatientName,
				hospital.Currency.Describe(x.Balance, CurrencyDescriptionPatternType.ShortDecimal).ColourValue(),
				hospital.Currency.Describe(x.MaximumDebt, CurrencyDescriptionPatternType.ShortDecimal).ColourValue(),
				hospital.Currency.Describe(x.AvailableCredit, CurrencyDescriptionPatternType.ShortDecimal).ColourValue(),
				x.IsSuspended.ToColouredString(),
				x.LastUpdatedAt.ToString("g", actor)
			}),
			new List<string> { "#", "Patient", "Owing", "Limit", "Available", "Suspended", "Updated" },
			actor,
			Telnet.Cyan,
			2));
	}

	private static void HospitalDebtForgive(ICharacter actor, IHospital hospital, StringStack ss)
	{
		if (!RequireHospitalManager(actor, hospital))
		{
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which hospital debt account do you want to forgive?");
			return;
		}

		var accountText = ss.PopSpeech();
		var account = ResolveHospitalDebtAccount(actor, hospital, accountText);
		if (account is null)
		{
			actor.OutputHandler.Send($"There is no hospital debt account matching {accountText.ColourCommand()}.");
			return;
		}

		if (account.Balance <= 0.0M)
		{
			actor.OutputHandler.Send($"{account.PatientName.ColourName()} does not currently owe any debt to {hospital.Name.ColourName()}.");
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("How much debt do you want to forgive? Use ALL to forgive the whole balance.");
			return;
		}

		var amountText = ss.PopSpeech();
		decimal amount;
		if (amountText.EqualToAny("all", "full", "everything"))
		{
			amount = account.Balance;
		}
		else if (!hospital.Currency.TryGetBaseCurrency(amountText, out amount) || amount <= 0.0M)
		{
			actor.OutputHandler.Send($"What positive {hospital.Currency.Name.ColourName()} amount do you want to forgive, or ALL?");
			return;
		}

		var forgiven = Math.Min(account.Balance, amount);
		var reason = ss.SafeRemainingArgument;
		account.Forgive(forgiven, string.IsNullOrWhiteSpace(reason) ? "Hospital debt forgiveness" : reason);
		var status = account.Balance > 0.0M
			? $"remaining balance {hospital.Currency.Describe(account.Balance, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}"
			: "the account settled".ColourValue();
		actor.OutputHandler.Send(
			$"You forgive {hospital.Currency.Describe(forgiven, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} of {account.PatientName.ColourName()}'s debt to {hospital.Name.ColourName()}, leaving {status}.");
	}

	private static IHospitalPatientDebtAccount? ResolveHospitalDebtAccount(ICharacter actor, IHospital hospital,
		string text)
	{
		var cleaned = text.TrimStart('#');
		if (long.TryParse(cleaned, out var id))
		{
			return hospital.PatientDebtAccounts.FirstOrDefault(x => x.Id == id) ??
			       hospital.DebtAccountFor(id);
		}

		if (actor.TargetActor(text) is { } patient)
		{
			return hospital.DebtAccountFor(patient, false);
		}

		return hospital.PatientDebtAccounts.FirstOrDefault(x => x.PatientName.EqualTo(text)) ??
		       hospital.PatientDebtAccounts.FirstOrDefault(x =>
			       x.PatientName.StartsWith(text, StringComparison.InvariantCultureIgnoreCase));
	}

	private static void HospitalRequests(ICharacter actor, StringStack ss)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital) || !RequireHospitalManager(actor, hospital))
		{
			return;
		}

		var requests = hospital.ServiceRequests
		                       .OrderByDescending(x => x.Status is HospitalServiceRequestStatus.Queued or HospitalServiceRequestStatus.Assigned or HospitalServiceRequestStatus.InProgress)
		                       .ThenByDescending(x => x.CreatedAt)
		                       .Take(50)
		                       .ToList();
		if (!requests.Any())
		{
			actor.OutputHandler.Send($"{hospital.Name.ColourName()} has no service requests.");
			return;
		}

		var sb = new StringBuilder();
		sb.AppendLine($"Hospital Requests - {hospital.Name}".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
		foreach (var request in requests)
		{
			AppendHospitalBlock(sb, actor, $"Request #{request.Id.ToString("N0", actor)}",
				("Patient", request.PatientName.ColourName()),
				("Service", request.Service.Name.ColourName()),
				("Status", request.Status.DescribeEnum().ColourName()),
				("Price", hospital.Currency.Describe(request.Price, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()),
				("Created", request.CreatedAt.ToString("g", actor).ColourValue()));
		}

		actor.OutputHandler.Send(sb.ToString());
	}

	private static void HospitalOperations(ICharacter actor)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital) || !RequireHospitalManager(actor, hospital))
		{
			return;
		}

		var requests = HospitalOperationalRequests(hospital).ToList();
		var activeTasks = hospital.TaskBoard.ActiveTasks
		                          .Where(x => x.Status is EmploymentTaskStatus.Pending or EmploymentTaskStatus.Assigned or
			                          EmploymentTaskStatus.InProgress or EmploymentTaskStatus.Blocked)
		                          .ToList();
		var recentFailures = RecentHospitalFailures(hospital, 5).ToList();
		var theatres = hospital.OperatingTheatres
		                       .OrderBy(x => x.Id)
		                       .ToList();
		var rooms = HospitalOperationsRooms(hospital)
		            .Where(x => theatres.All(y => y.Id != x.Id))
		            .OrderBy(x => x.Id)
		            .ToList();

		var sb = new StringBuilder();
		sb.AppendLine($"Hospital Operations - {hospital.Name}".GetLineWithTitle(actor, Telnet.Cyan, Telnet.BoldWhite));
		sb.AppendLine($"Open: {hospital.IsTrading.ToColouredString()} | Active Requests: {requests.Count.ToString("N0", actor).ColourValue()} | Active Tasks: {activeTasks.Count.ToString("N0", actor).ColourValue()} | Recent Failures: {recentFailures.Count.ToString("N0", actor).ColourValue()}");
		sb.AppendLine();
		sb.AppendLine("Operating Theatres".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
		if (!theatres.Any())
		{
			sb.AppendLine("\tNone configured.".ColourError());
		}
		else
		{
			foreach (var theatre in theatres)
			{
				var theatreRequests = requests
				                      .Where(x => x.OperatingTheatreRoomId == theatre.Id)
				                      .OrderBy(x => x.Id)
				                      .ToList();
				AppendHospitalBlock(sb, actor, $"Theatre - {theatre.GetFriendlyReference(actor)}",
					("State", DescribeHospitalTheatreState(hospital, theatre, theatreRequests)),
					("Requests", DescribeHospitalTheatreRequests(actor, hospital, theatreRequests)),
					("Patients", DescribeHospitalTheatrePatients(actor, hospital, theatre, theatreRequests)),
					("Staff", DescribeHospitalTheatreStaff(actor, hospital, theatre, theatreRequests)),
					("Action", DescribeHospitalTheatreAction(actor, hospital, theatreRequests)),
					("Issues", DescribeHospitalTheatreIssues(actor, hospital, theatre, theatreRequests)));
			}
		}

		sb.AppendLine();
		sb.AppendLine("Other Hospital Rooms".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
		if (!rooms.Any())
		{
			sb.AppendLine("\tNone configured.".ColourError());
		}
		else
		{
			foreach (var room in rooms)
			{
				AppendHospitalBlock(sb, actor, $"Room - {room.GetFriendlyReference(actor)}",
					("Roles", DescribeHospitalRoomRoles(hospital, room)),
					("Staff", DescribeHospitalRoomStaff(actor, hospital, room)),
					("Patients/Requests", DescribeHospitalRoomPatients(actor, requests, room)),
					("Inventory", DescribeHospitalRoomInventory(actor, room)));
			}
		}

		sb.AppendLine();
		sb.AppendLine("Active Procedures".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
		if (!requests.Any())
		{
			sb.AppendLine("\tNone.".ColourValue());
		}
		else
		{
			foreach (var request in requests.OrderBy(x => x.CreatedAt))
			{
				var task = HospitalTaskForRequest(hospital, request);
				AppendHospitalBlock(sb, actor, $"Request #{request.Id.ToString("N0", actor)} - {request.Service.Name}",
					("Status", request.Status.DescribeEnum().ColourName()),
					("Patient", DescribeHospitalRequestPatient(actor, request)),
					("Location", DescribeHospitalRequestLocation(actor, hospital, request)),
					("Staff", DescribeHospitalTaskEmployee(actor, task, request)),
					("Action", DescribeHospitalTaskAction(actor, task)),
					("Issues", DescribeHospitalTaskIssues(request, task)),
					("Reserved/Resources", DescribeHospitalTaskResources(task)));
			}
		}

		sb.AppendLine();
		sb.AppendLine("Recent Service Failures".GetLineWithTitleInner(actor, Telnet.Red, Telnet.BoldWhite));
		if (!recentFailures.Any())
		{
			sb.AppendLine("\tNone.".ColourValue());
		}
		else
		{
			foreach (var request in recentFailures)
			{
				AppendHospitalFailureBlock(sb, actor, hospital, request, false);
			}
		}

		actor.OutputHandler.Send(sb.ToString());
	}

	private static void HospitalFailures(ICharacter actor, StringStack ss)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital) || !RequireHospitalManager(actor, hospital))
		{
			return;
		}

		var count = 10;
		if (!ss.IsFinished && (!int.TryParse(ss.SafeRemainingArgument, out count) || count <= 0))
		{
			actor.OutputHandler.Send("How many recent hospital service failures do you want to review?");
			return;
		}

		count = Math.Clamp(count, 1, 50);
		var failures = RecentHospitalFailures(hospital, count).ToList();
		if (!failures.Any())
		{
			actor.OutputHandler.Send($"{hospital.Name.ColourName()} has no recorded failed service requests.");
			return;
		}

		var sb = new StringBuilder();
		sb.AppendLine($"Hospital Service Failures - {hospital.Name}".GetLineWithTitle(actor, Telnet.Red, Telnet.BoldWhite));
		foreach (var request in failures)
		{
			AppendHospitalFailureBlock(sb, actor, hospital, request, true);
		}

		actor.OutputHandler.Send(sb.ToString());
	}

	private static IEnumerable<IHospitalServiceRequest> RecentHospitalFailures(IHospital hospital, int count)
	{
		return hospital.ServiceRequests
		               .Where(x => x.Status == HospitalServiceRequestStatus.Failed)
		               .OrderByDescending(x => x.CompletedAt ?? x.LastUpdatedAt)
		               .ThenByDescending(x => x.Id)
		               .Take(count);
	}

	private static void AppendHospitalFailureBlock(StringBuilder sb, ICharacter actor, IHospital hospital,
		IHospitalServiceRequest request, bool includeHistory)
	{
		var task = HospitalTaskForRequest(hospital, request);
		var fields = new List<(string Heading, string Content)>
		{
			("Failed", (request.CompletedAt ?? request.LastUpdatedAt).ToString("g", actor).ColourValue()),
			("Patient", DescribeHospitalRequestPatient(actor, request)),
			("Location", DescribeHospitalRequestLocation(actor, hospital, request)),
			("Staff", DescribeHospitalTaskEmployee(actor, task, request)),
			("Reason", LatestHospitalFailureReason(request, task).ColourError()),
			("Task Diagnostics", DescribeHospitalTaskIssues(request, task))
		};
		if (includeHistory)
		{
			fields.Add(("Request History", string.IsNullOrWhiteSpace(request.OperationalNotes)
				? "none"
				: request.OperationalNotes));
		}

		AppendHospitalBlock(sb, actor,
			$"Failure #{request.Id.ToString("N0", actor)} - {request.Service.Name}", fields.ToArray());
	}

	private static string LatestHospitalFailureReason(IHospitalServiceRequest request, IEmploymentActiveTask? task)
	{
		if (HospitalMedicalServiceRunner.StagedFailureReason(request) is { } failure)
		{
			return failure;
		}

		var taskDiagnostic = task?.StepOperationalStates
		                          .Reverse()
		                          .Select(x => x.FailureDiagnostic)
		                          .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));
		if (!string.IsNullOrWhiteSpace(taskDiagnostic))
		{
			return taskDiagnostic;
		}

		var latestRequestNote = request.OperationalNotes
		                               .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
		                               .LastOrDefault();
		return string.IsNullOrWhiteSpace(latestRequestNote) ? "No failure reason was recorded." : latestRequestNote;
	}

	private static IEnumerable<IHospitalServiceRequest> HospitalOperationalRequests(IHospital hospital)
	{
		return hospital.ServiceRequests
		               .Where(x => x.Status is not (HospitalServiceRequestStatus.Completed or
			               HospitalServiceRequestStatus.Failed or HospitalServiceRequestStatus.Cancelled or
			               HospitalServiceRequestStatus.Declined));
	}

	private static IEnumerable<IRoom> HospitalOperationsRooms(IHospital hospital)
	{
		return hospital.Locations
		               .Concat(hospital.WaitingRooms)
		               .Concat(hospital.OperatingTheatres)
		               .Concat(hospital.SupplyRooms)
		               .Concat(hospital.RecoveryRooms)
		               .Concat(hospital.StaffRooms)
		               .Where(x => x is not null)
		               .DistinctBy(x => x.Id);
	}

	private static IEmploymentActiveTask? HospitalTaskForRequest(IHospital hospital, IHospitalServiceRequest request)
	{
		var tasks = hospital.TaskBoard.ActiveTasks;
		if (request.EmploymentTaskId is { } taskId)
		{
			var task = tasks.FirstOrDefault(x => x.Id == taskId);
			if (task is not null)
			{
				return task;
			}
		}

		return tasks.FirstOrDefault(x => x.ActionPlan.Steps.Any(step => step switch
		{
			HospitalPatientPreparationActionStep hospitalPrep =>
				hospitalPrep.Hospital.Id == hospital.Id && hospitalPrep.Request.Id == request.Id,
			HospitalServiceActionStep hospitalService =>
				hospitalService.Hospital.Id == hospital.Id && hospitalService.Request.Id == request.Id,
			HospitalSupplyPreparationActionStep hospitalSupply =>
				hospitalSupply.Hospital.Id == hospital.Id && hospitalSupply.Request.Id == request.Id,
			_ => false
		}));
	}

	private static string DescribeHospitalTheatreState(IHospital hospital, IRoom theatre,
		IReadOnlyCollection<IHospitalServiceRequest> requests)
	{
		if (requests.Any())
		{
			return "Reserved".ColourValue();
		}

		return HospitalRoomCharacters(theatre).Any(x => !hospital.IsEmployee(x))
			? "Occupied".ColourCommand()
			: "Available".ColourValue();
	}

	private static string DescribeHospitalTheatreRequests(ICharacter actor, IHospital hospital,
		IReadOnlyCollection<IHospitalServiceRequest> requests)
	{
		if (!requests.Any())
		{
			return "none".ColourValue();
		}

		return requests
		       .Select(x =>
		       {
			       var task = HospitalTaskForRequest(hospital, x);
			       return $"#{x.Id.ToString("N0", actor)} {x.Service.Name} ({x.Status.DescribeEnum()}{(task is null ? string.Empty : $"/{task.Status.DescribeEnum()}")})";
		       })
		       .ListToString();
	}

	private static string DescribeHospitalTheatrePatients(ICharacter actor, IHospital hospital, IRoom theatre,
		IReadOnlyCollection<IHospitalServiceRequest> requests)
	{
		var patients = requests
		               .Select(x => DescribeHospitalRequestPatient(actor, x))
		               .Where(x => !string.IsNullOrWhiteSpace(x))
		               .ToList();
		var requestPatientIds = requests
		                        .Select(x => x.Patient)
		                        .Where(x => x is not null)
		                        .Select(CharacterInstanceIdentityComparer.PhysicalInstanceKey)
		                        .ToHashSet();
		patients.AddRange(HospitalRoomCharacters(theatre)
		                  .Where(x => !hospital.IsEmployee(x))
		                  .Where(x => !requestPatientIds.Contains(CharacterInstanceIdentityComparer.PhysicalInstanceKey(x)))
		                  .Select(x => x.HowSeen(actor, colour: false)));
		return HospitalListToStringOrNone(patients.Distinct(StringComparer.InvariantCultureIgnoreCase));
	}

	private static string DescribeHospitalTheatreStaff(ICharacter actor, IHospital hospital, IRoom theatre,
		IReadOnlyCollection<IHospitalServiceRequest> requests)
	{
		var staff = HospitalRoomCharacters(theatre)
		            .Where(hospital.IsEmployee)
		            .Select(x => x.HowSeen(actor, colour: false))
		            .ToList();
		staff.AddRange(requests.Select(x => DescribeHospitalTaskEmployee(actor, HospitalTaskForRequest(hospital, x), x))
		                       .Where(x => !string.IsNullOrWhiteSpace(x) && !x.EqualTo("none")));
		return HospitalListToStringOrNone(staff.Distinct(StringComparer.InvariantCultureIgnoreCase));
	}

	private static string DescribeHospitalTheatreAction(ICharacter actor, IHospital hospital,
		IReadOnlyCollection<IHospitalServiceRequest> requests)
	{
		var actions = requests
		              .Select(x => DescribeHospitalTaskAction(actor, HospitalTaskForRequest(hospital, x)))
		              .Where(x => !x.EqualTo("none"))
		              .Distinct()
		              .ToList();
		return HospitalListToStringOrNone(actions);
	}

	private static string DescribeHospitalTheatreIssues(ICharacter actor, IHospital hospital, IRoom theatre,
		IReadOnlyCollection<IHospitalServiceRequest> requests)
	{
		var issues = new List<string>();
		var requestPatientIds = requests
		                        .Select(x => x.Patient)
		                        .Where(x => x is not null)
		                        .Select(CharacterInstanceIdentityComparer.PhysicalInstanceKey)
		                        .ToHashSet();
		var unrelatedOccupants = HospitalRoomCharacters(theatre)
		                         .Where(x => !hospital.IsEmployee(x))
		                         .Where(x => !requestPatientIds.Contains(CharacterInstanceIdentityComparer.PhysicalInstanceKey(x)))
		                         .Select(x => x.HowSeen(actor, colour: false))
		                         .ToList();
		if (unrelatedOccupants.Any())
		{
			issues.Add($"unrelated occupant: {unrelatedOccupants.ListToString()}");
		}

		issues.AddRange(requests
		                .Select(x => DescribeHospitalTaskIssues(x, HospitalTaskForRequest(hospital, x)))
		                .Where(x => !x.EqualTo("none")));

		return HospitalListToStringOrNone(issues.Distinct(StringComparer.InvariantCultureIgnoreCase));
	}

	private static string DescribeHospitalRoomRoles(IHospital hospital, IRoom room)
	{
		var roles = new List<HospitalLocationRole>();
		if (hospital.WaitingRooms.Any(x => x.Id == room.Id))
		{
			roles.Add(HospitalLocationRole.WaitingRoom);
		}

		if (hospital.SupplyRooms.Any(x => x.Id == room.Id))
		{
			roles.Add(HospitalLocationRole.SupplyArea);
		}

		if (hospital.RecoveryRooms.Any(x => x.Id == room.Id))
		{
			roles.Add(HospitalLocationRole.RecoveryRoom);
		}

		if (hospital.StaffRooms.Any(x => x.Id == room.Id))
		{
			roles.Add(HospitalLocationRole.StaffRoom);
		}

		if (hospital.OperatingTheatres.Any(x => x.Id == room.Id))
		{
			roles.Add(HospitalLocationRole.OperatingTheatre);
		}

		return roles.Any()
			? roles.Select(x => x.DescribeEnum()).ListToString()
			: "none".ColourError();
	}

	private static string DescribeHospitalRoomStaff(ICharacter actor, IHospital hospital, IRoom room)
	{
		return HospitalListToStringOrNone(HospitalRoomCharacters(room)
		                                  .Where(hospital.IsEmployee)
		                                  .Select(x => x.HowSeen(actor, colour: false))
		                                  .Distinct(StringComparer.InvariantCultureIgnoreCase));
	}

	private static string DescribeHospitalRoomPatients(ICharacter actor, IReadOnlyCollection<IHospitalServiceRequest> requests,
		IRoom room)
	{
		var patients = requests
		               .Where(x => x.Patient?.Location?.Id == room.Id || x.OperatingTheatreRoomId == room.Id)
		               .Select(x => $"#{x.Id.ToString("N0", actor)} {DescribeHospitalRequestPatient(actor, x)}")
		               .Distinct(StringComparer.InvariantCultureIgnoreCase)
		               .ToList();
		return HospitalListToStringOrNone(patients);
	}

	private static string DescribeHospitalRoomInventory(ICharacter actor, IRoom room)
	{
		var itemCount = (room.GameItems ?? []).Count();
		return itemCount == 0
			? "none".ColourValue()
			: $"{itemCount.ToString("N0", actor)} item{(itemCount == 1 ? string.Empty : "s")}".ColourValue();
	}

	private static string DescribeHospitalRequestPatient(ICharacter actor, IHospitalServiceRequest request)
	{
		return request.Patient?.HowSeen(actor, colour: false) ?? request.PatientName;
	}

	private static string DescribeHospitalRequestLocation(ICharacter actor, IHospital hospital,
		IHospitalServiceRequest request)
	{
		if (request.OperatingTheatreRoomId is { } theatreId)
		{
			var theatre = DescribeHospitalRoomById(actor, hospital, theatreId);
			return request.Patient?.Location is { } patientLocation && patientLocation.Id != theatreId
				? $"{theatre} (patient at {patientLocation.GetFriendlyReference(actor)})"
				: theatre;
		}

		if (request.UsedInPlaceFallback)
		{
			return "in-place fallback".ColourCommand();
		}

		return request.Patient?.Location is { } location
			? location.GetFriendlyReference(actor)
			: "unknown".ColourError();
	}

	private static string DescribeHospitalTaskEmployee(ICharacter actor, IEmploymentActiveTask? task,
		IHospitalServiceRequest request)
	{
		if (task?.AssignedEmployee is not null)
		{
			return task.AssignedEmployee.HowSeen(actor, colour: false);
		}

		return request.AssignedEmployeeId is { } employeeId
			? $"#{employeeId.ToString("N0", actor)}"
			: "none";
	}

	private static string DescribeHospitalTaskAction(ICharacter actor, IEmploymentActiveTask? task)
	{
		if (task is null)
		{
			return "none";
		}

		var index = NextHospitalTaskStepIndex(task);
		if (index < 0 || index >= task.ActionPlan.Steps.Count || index >= task.StepStates.Count)
		{
			return task.Status.DescribeEnum();
		}

		return $"#{(index + 1).ToString("N0", actor)} {task.StepStates[index].DescribeEnum()} - {EmploymentTaskAuthoringService.DescribeStep(task.ActionPlan.Steps[index], actor)}";
	}

	private static string DescribeHospitalTaskIssues(IHospitalServiceRequest request, IEmploymentActiveTask? task)
	{
		var issues = new List<string>();
		if (request.Patient is null)
		{
			issues.Add("patient unavailable");
		}

		if (request.Service.RequiredEquipment.Any() && !request.SupplyPrepared)
		{
			issues.Add("supplies not prepared");
		}

		if (request.Service.PreferOperatingTheatre && request.Status is HospitalServiceRequestStatus.Assigned or HospitalServiceRequestStatus.InProgress &&
		    request.OperatingTheatreRoomId is null)
		{
			issues.Add("no theatre reserved");
		}

		if (task is null)
		{
			issues.Add("no employment task");
		}
		else
		{
			if (task.Status == EmploymentTaskStatus.Blocked)
			{
				issues.Add(string.IsNullOrWhiteSpace(task.BlockedReason) ? "task blocked" : task.BlockedReason);
			}
			else if (task.Status == EmploymentTaskStatus.Failed)
			{
				issues.Add("task failed");
			}

			issues.AddRange(task.StepOperationalStates
			                    .Where(x => !string.IsNullOrWhiteSpace(x.FailureDiagnostic))
			                    .Select(x => x.FailureDiagnostic!));
		}

		if (request.Status == HospitalServiceRequestStatus.PendingConsent)
		{
			issues.Add("awaiting patient consent");
		}

		return HospitalListToStringOrNone(issues.Distinct(StringComparer.InvariantCultureIgnoreCase));
	}

	private static string DescribeHospitalTaskResources(IEmploymentActiveTask? task)
	{
		if (task is null)
		{
			return "none";
		}

		var resources = new List<string>();
		foreach (var state in task.StepOperationalStates.Where(x => !x.IsEmpty))
		{
			if (!string.IsNullOrWhiteSpace(state.ReservationReference))
			{
				resources.Add($"Reserved: {state.ReservationReference}");
			}

			if (!string.IsNullOrWhiteSpace(state.SelectedResources))
			{
				resources.Add($"Selection: {state.SelectedResources}");
			}

			if (!string.IsNullOrWhiteSpace(state.LoadedAssets))
			{
				resources.Add($"Loaded: {state.LoadedAssets}");
			}
		}

		return HospitalListToStringOrNone(resources.Distinct(StringComparer.InvariantCultureIgnoreCase).Take(4));
	}

	private static int NextHospitalTaskStepIndex(IEmploymentActiveTask task)
	{
		for (var i = 0; i < task.StepStates.Count; i++)
		{
			if (task.StepStates[i] is EmploymentActionStepStatus.Pending or EmploymentActionStepStatus.InProgress or
			    EmploymentActionStepStatus.Blocked or EmploymentActionStepStatus.Failed)
			{
				return i;
			}
		}

		return -1;
	}

	private static string DescribeHospitalRoomById(ICharacter actor, IHospital hospital, long id)
	{
		var room = HospitalOperationsRooms(hospital).FirstOrDefault(x => x.Id == id);
		return room?.GetFriendlyReference(actor) ?? $"#{id.ToString("N0", actor)}";
	}

	private static IEnumerable<ICharacter> HospitalRoomCharacters(IRoom room)
	{
		return room.Characters ?? [];
	}

	private static string HospitalListToStringOrNone(IEnumerable<string> values)
	{
		var text = values
		           .Where(x => !string.IsNullOrWhiteSpace(x))
		           .ToList()
		           .ListToString();
		return string.IsNullOrWhiteSpace(text) ? "none" : text;
	}

	private static void HospitalShowRequest(ICharacter actor, StringStack ss)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital) || !RequireHospitalManager(actor, hospital))
		{
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which request do you want to show?");
			return;
		}

		var request = hospital.RequestById(ss.PopSpeech());
		actor.OutputHandler.Send(request?.Show(actor) ?? "There is no such hospital request.");
	}

	private static void HospitalOpen(ICharacter actor)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital) || !RequireHospitalManager(actor, hospital))
		{
			return;
		}

		if (hospital.IsTrading)
		{
			actor.OutputHandler.Send($"{hospital.Name.ColourName()} is already open.");
			return;
		}

		hospital.IsTrading = true;
		hospital.Changed = true;
		actor.OutputHandler.Send($"You open {hospital.Name.ColourName()} for patients.");
	}

	private static void HospitalClose(ICharacter actor)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital) || !RequireHospitalManager(actor, hospital))
		{
			return;
		}

		if (!hospital.IsTrading)
		{
			actor.OutputHandler.Send($"{hospital.Name.ColourName()} is already closed.");
			return;
		}

		hospital.IsTrading = false;
		hospital.Changed = true;
		actor.OutputHandler.Send($"You close {hospital.Name.ColourName()} to new patients.");
	}

	private static void HospitalMaxDebt(ICharacter actor, StringStack ss)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital) || !RequireHospitalManager(actor, hospital))
		{
			return;
		}

		if (ss.IsFinished || !hospital.Currency.TryGetBaseCurrency(ss.SafeRemainingArgument, out var amount) || amount < 0.0M)
		{
			actor.OutputHandler.Send("What non-negative default debt limit should new patients have?");
			return;
		}

		hospital.DefaultMaximumDebt = amount;
		hospital.Changed = true;
		actor.OutputHandler.Send($"New hospital debt accounts will default to {hospital.Currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}.");
	}

	private static void HospitalRoom(ICharacter actor, StringStack ss)
	{
		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Do you want to add or remove a hospital room role?");
			return;
		}

		var action = ss.PopSpeech().CollapseString().ToLowerInvariant();
		if (!action.EqualToAny("add", "remove", "delete"))
		{
			actor.OutputHandler.Send("Hospital room syntax is room add|remove <waiting|theatre|supply|recovery|staff> [here|<direction>|<#>].");
			return;
		}

		if (ss.IsFinished || !TryParseHospitalLocationRole(ss.PopSpeech(), out var role))
		{
			actor.OutputHandler.Send("Which hospital room role? Valid roles are waiting, theatre, supply, recovery, and staff.");
			return;
		}

		if (!TryResolveHospitalRoomTarget(actor, ss.SafeRemainingArgument, out var room, out var error))
		{
			actor.OutputHandler.Send(error);
			return;
		}

		var hospital = CurrentHospital(actor);
		var hospitalError = string.Empty;
		hospital ??= FindHospitalForRoomTarget(actor, room, out hospitalError);
		if (hospital is null)
		{
			actor.OutputHandler.Send(hospitalError);
			return;
		}

		if (!RequireHospitalManager(actor, hospital))
		{
			return;
		}

		if (action.EqualTo("add"))
		{
			hospital.AddLocation(room, role);
			actor.OutputHandler.Send($"You flag {room.GetFriendlyReference(actor).ColourName()} as a {role.DescribeEnum().ColourValue()} for {hospital.Name.ColourName()}.");
			return;
		}

		hospital.RemoveLocation(room, role);
		actor.OutputHandler.Send($"You remove {room.GetFriendlyReference(actor).ColourName()}'s {role.DescribeEnum().ColourValue()} role for {hospital.Name.ColourName()}.");
	}

	private static IHospital? FindHospitalForRoomTarget(ICharacter actor, IRoom targetRoom, out string error)
	{
		error = string.Empty;
		var hospitals = actor.Gameworld.Hospitals
		                     .Where(x => x.Locations.Any(y => RoomsAreSameOrAdjacent(y, targetRoom)))
		                     .GroupBy(x => x.Id)
		                     .Select(x => x.First())
		                     .ToList();
		if (hospitals.Count == 1)
		{
			return hospitals[0];
		}

		if (hospitals.Count > 1)
		{
			error = $"The selected room is adjacent to multiple hospitals ({hospitals.Select(x => x.Name.ColourName()).ListToString()}). Stand in one of that hospital's existing rooms or pick a less ambiguous room.";
			return null;
		}

		error = "You are not currently at a hospital, and the selected room is not adjacent to a hospital.";
		return null;
	}

	private static bool RoomsAreSameOrAdjacent(IRoom first, IRoom second)
	{
		return first.Id == second.Id ||
		       first.Surrounds.Any(x => x.Id == second.Id) ||
		       second.Surrounds.Any(x => x.Id == first.Id);
	}

	private static bool TryResolveHospitalRoomTarget(ICharacter actor, string target, out IRoom room, out string error)
	{
		room = null!;
		error = string.Empty;
		var location = actor.Location;
		var targetText = target.Trim();
		if (string.IsNullOrWhiteSpace(targetText) || targetText.EqualTo("here"))
		{
			if (location is null)
			{
				error = "You are nowhere.";
				return false;
			}

			room = location;
			return true;
		}

		if (location is not null)
		{
			var directionText = targetText.ToLowerInvariant();
			if (Constants.CardinalDirectionStringToDirection.TryGetValue(directionText, out var direction) ||
			    Constants.CardinalDirectionStringToDirection.TryGetValue(directionText.CollapseString(), out direction))
			{
				var exit = location.GetExit(direction, actor);
				if (exit is null)
				{
					error = $"There is no visible exit {targetText.ColourCommand()} from here.";
					return false;
				}

				room = exit.Destination;
				return true;
			}

			var keywordExit = location.GetExitKeyword(targetText, actor);
			if (keywordExit is not null)
			{
				room = keywordExit.Destination;
				return true;
			}
		}

		var idOrName = targetText.TrimStart('#');
		var targetRoom = actor.Gameworld.Rooms.GetByIdOrUniqueNameOrName(idOrName);
		if (targetRoom is null)
		{
			error = $"There is no room matching {targetText.ColourCommand()}.";
			return false;
		}

		room = targetRoom;
		return true;
	}

	private static void HospitalCreate(ICharacter actor, StringStack ss)
	{
		if (CurrentHospital(actor) is not null)
		{
			actor.OutputHandler.Send("There is already a hospital at this location.");
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("What name should this hospital have?");
			return;
		}

		var name = ss.PopSpeech().TitleCase();
		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which economic zone should this hospital belong to?");
			return;
		}

		var zone = actor.Gameworld.EconomicZones.GetByIdOrName(ss.PopSpeech());
		if (zone is null)
		{
			actor.OutputHandler.Send("There is no such economic zone.");
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Which bank account should receive hospital income, or NONE?");
			return;
		}

		IBankAccount? account = null;
		if (!ss.SafeRemainingArgument.EqualToAny("none", "clear", "remove"))
		{
			var (foundAccount, error) = MudSharp.Economy.Banking.Bank.FindBankAccount(ss.SafeRemainingArgument, null, actor);
			account = foundAccount;
			if (account is null)
			{
				actor.OutputHandler.Send(error);
				return;
			}

			if (account.Currency != zone.Currency)
			{
				actor.OutputHandler.Send($"That bank account is not in {zone.Currency.Name.ColourName()}.");
				return;
			}
		}

		var hospital = new Hospital(zone, account, name);
		hospital.AddLocation(actor.Location, HospitalLocationRole.WaitingRoom);
		actor.Gameworld.Add(hospital);
		actor.OutputHandler.Send($"You create the {hospital.Name.ColourName()} hospital at this location.");
	}

	private static void HospitalDelete(ICharacter actor)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital))
		{
			return;
		}

		if (hospital.ActiveServiceRequests.Any())
		{
			actor.OutputHandler.Send("You cannot delete a hospital with active service requests.");
			return;
		}

		hospital.Delete();
		actor.Gameworld.Destroy(hospital);
		actor.OutputHandler.Send($"You delete the {hospital.Name.ColourName()} hospital.");
	}

	private static void HospitalListAll(ICharacter actor)
	{
		var hospitals = actor.Gameworld.Hospitals.OrderBy(x => x.Name).ToList();
		actor.OutputHandler.Send(StringUtilities.GetTextTable(
			hospitals.Select(x => new List<string>
			{
				x.Id.ToString("N0", actor),
				x.Name,
				x.EconomicZone.Name,
				x.IsTrading.ToColouredString(),
				x.Services.Count().ToString("N0", actor),
				x.ActiveServiceRequests.Count().ToString("N0", actor)
			}),
			new List<string> { "Id", "Name", "Zone", "Open", "Services", "Active" },
			actor,
			Telnet.Green,
			2));
	}

	private static void HospitalFire(ICharacter actor, StringStack ss)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital))
		{
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send("Who do you want to fire?");
			return;
		}

		var text = ss.SafeRemainingArgument;
		var target = actor.TargetActor(text);
		var service = new EmploymentCommandService();
		if (target is not null)
		{
			service.TryTerminateContractsForEmployee(actor, hospital, target, out var message);
			actor.OutputHandler.Send(message);
			return;
		}

		service.TryTerminateContractsForEmployee(actor, hospital, text, out var nameMessage);
		actor.OutputHandler.Send(nameMessage);
	}

	private static void HospitalDirectHire(ICharacter actor, StringStack ss, EmploymentRole role)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital))
		{
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send($"Who do you want to employ as a {role.DescribeEnum()}?");
			return;
		}

		var target = actor.TargetActor(ss.SafeRemainingArgument);
		if (target is null)
		{
			actor.OutputHandler.Send("You do not see them here.");
			return;
		}

		new EmploymentCommandService().TryHireDirectContract(actor, hospital, target, role, out _, out var message);
		actor.OutputHandler.Send(message);
	}

	private static void HospitalDirectRoleToggle(ICharacter actor, StringStack ss, EmploymentRole role)
	{
		if (!DoHospitalCommandFindHospital(actor, out var hospital))
		{
			return;
		}

		if (ss.IsFinished)
		{
			actor.OutputHandler.Send($"Who do you want to toggle as a {role.DescribeEnum()}?");
			return;
		}

		var target = actor.TargetActor(ss.SafeRemainingArgument);
		if (target is null)
		{
			actor.OutputHandler.Send("You do not see them here.");
			return;
		}

		new EmploymentCommandService().TryToggleRoleContract(actor, hospital, target, role, out var message);
		actor.OutputHandler.Send(message);
	}

	private static bool TryParseHospitalServiceType(string text, out HospitalServiceType serviceType)
	{
		switch (text.CollapseString().ToLowerInvariant())
		{
			case "bind":
			case "binding":
				serviceType = HospitalServiceType.Binding;
				return true;
			case "clean":
			case "cleaning":
			case "woundcleaning":
				serviceType = HospitalServiceType.WoundCleaning;
				return true;
			case "close":
			case "suture":
			case "closing":
			case "woundclosing":
				serviceType = HospitalServiceType.WoundClosing;
				return true;
			case "tend":
			case "tending":
				serviceType = HospitalServiceType.WoundTending;
				return true;
			case "relocate":
			case "relocation":
			case "bonerelocation":
				serviceType = HospitalServiceType.BoneRelocation;
				return true;
			case "set":
			case "setting":
			case "bonesetting":
				serviceType = HospitalServiceType.BoneSetting;
				return true;
			case "triage":
				serviceType = HospitalServiceType.Triage;
				return true;
			case "detailed":
			case "detailedexam":
			case "detailedexamination":
			case "exam":
			case "examination":
				serviceType = HospitalServiceType.DetailedExamination;
				return true;
			case "explore":
			case "exploratory":
			case "exploratorysurgery":
				serviceType = HospitalServiceType.ExploratorySurgery;
				return true;
			case "trauma":
			case "traumacontrol":
			case "controltrauma":
				serviceType = HospitalServiceType.TraumaControl;
				return true;
			case "organstabilise":
			case "organstabilize":
			case "organstabilisation":
			case "organstabilization":
				serviceType = HospitalServiceType.OrganStabilisation;
				return true;
			case "organextraction":
			case "extractorgan":
				serviceType = HospitalServiceType.OrganExtraction;
				return true;
			case "organtransplant":
			case "transplant":
				serviceType = HospitalServiceType.OrganTransplant;
				return true;
			case "amputate":
			case "amputation":
				serviceType = HospitalServiceType.Amputation;
				return true;
			case "replant":
			case "replantation":
				serviceType = HospitalServiceType.Replantation;
				return true;
			case "surgicalset":
			case "surgicalsetting":
			case "surgicalbonesetting":
				serviceType = HospitalServiceType.SurgicalBoneSetting;
				return true;
			case "cannulate":
			case "cannulation":
				serviceType = HospitalServiceType.Cannulation;
				return true;
			case "decannulate":
			case "decannulation":
				serviceType = HospitalServiceType.Decannulation;
				return true;
			case "finalise":
			case "finalize":
			case "surgeryfinalisation":
			case "surgeryfinalization":
			case "invasivefinalisation":
			case "invasivefinalization":
				serviceType = HospitalServiceType.InvasiveProcedureFinalisation;
				return true;
			case "installimplant":
				serviceType = HospitalServiceType.InstallImplant;
				return true;
			case "removeimplant":
				serviceType = HospitalServiceType.RemoveImplant;
				return true;
			case "implantpower":
			case "configureimplantpower":
				serviceType = HospitalServiceType.ConfigureImplantPower;
				return true;
			case "implantinterface":
			case "configureimplantinterface":
				serviceType = HospitalServiceType.ConfigureImplantInterface;
				return true;
			case "prosthetic":
			case "prosthesis":
			case "installprosthetic":
				serviceType = HospitalServiceType.InstallProsthetic;
				return true;
			case "surgery":
			case "surgical":
			case "procedure":
				serviceType = HospitalServiceType.SurgicalProcedure;
				return true;
			case "implant":
			case "implants":
				serviceType = HospitalServiceType.ImplantProcedure;
				return true;
			case "donateblood":
			case "blooddonation":
			case "donation":
				serviceType = HospitalServiceType.BloodDonation;
				return true;
			case "transfuse":
			case "transfusion":
			case "bloodtransfusion":
				serviceType = HospitalServiceType.BloodTransfusion;
				return true;
			case "stabilise":
			case "stabilize":
			case "stabilisation":
			case "stabilization":
				serviceType = HospitalServiceType.Stabilisation;
				return true;
			case "full":
			case "fulltreatment":
			case "comprehensive":
				serviceType = HospitalServiceType.FullTreatment;
				return true;
		}

		return text.TryParseEnum(out serviceType);
	}

	private static bool TryParseHospitalLocationRole(string text, out HospitalLocationRole role)
	{
		switch (text.CollapseString().ToLowerInvariant())
		{
			case "waiting":
			case "waitingroom":
			case "wait":
				role = HospitalLocationRole.WaitingRoom;
				return true;
			case "theatre":
			case "theater":
			case "operating":
			case "operatingtheatre":
			case "operatingtheater":
				role = HospitalLocationRole.OperatingTheatre;
				return true;
			case "supply":
			case "supplies":
			case "supplyroom":
				role = HospitalLocationRole.SupplyArea;
				return true;
			case "recovery":
			case "recoveryroom":
			case "recover":
				role = HospitalLocationRole.RecoveryRoom;
				return true;
			case "staff":
			case "staffroom":
			case "breakroom":
			case "break":
				role = HospitalLocationRole.StaffRoom;
				return true;
		}

		return text.TryParseEnum(out role);
	}
}
