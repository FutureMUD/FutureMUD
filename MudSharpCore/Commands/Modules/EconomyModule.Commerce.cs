using MudSharp.Commands.Trees;
using MudSharp.Economy.Commerce;
using MudSharp.Economy.Lending;

#nullable enable

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private const string TermsHelp = @"
	#3commission templates#0 - list available starting terms
	#3commission new <template> [private|shop|clan <name> [appointment]]#0 - open a draft. Staff establish clan authority
	#3commission set <id> freshness fresh|usable|off [minimum fresh hours] [minimum usable hours]#0
	#3commission set <id> goods <source shop> <merchandise name or id> <count or weight>#0
	#3commission set <id> price fixed|posted|market|costplus <price or limit> [premium%] [floor]#0
	#3commission set <id> fee <fixed> [cap] [per unit or kg] [net%] [share%] [benchmark]#0
	#3commission set <id> total <ceiling>#0 - limit spending including fees
	#3commission set <id> minutes <delivery window>#0 - game minutes
	#3commission set <id> pickup|destination here#0 - designate this room
	#3commission set <id> recipient <person>#0 - hand the goods to that person
	#3commission set <id> funding account|reimbursement|advance|independent#0
	#3commission set <id> partial|review yes|no#0 - partial consignments or manual review
	#3commission set <id> warrant <held item>#0 - require this document to buy
	#3commission set <id> limits <minimum completions> <concurrent jobs>#0
	#3commission set <id> eligible|completion <prog or 0>#0 - staff hooks
	#3commission publish <id>#0 or #3commission offer <id> <person>#0 - issue the terms and reserve funds
	#3commission cancel <id>#0 - cancel work you issued
	#3commission standing <id> [agent|person]#0 - show your record with this principal. Managers may check a supplier
	#3commission history [id]#0 - review your accounts or one journal

Quote prices and names containing spaces. Amounts use the agreed currency. Choose a reference shop in that currency. A private principal deposits coins. Shop managers use available working funds.";

	private const string AgreementTermsHelp = @"
	#3agreement templates#0 - list available starting terms
	#3agreement new <template> [private|shop|clan <name> [appointment]]#0 - open a draft. Staff establish clan authority
	#3agreement set <id> freshness fresh|usable|off [minimum fresh hours] [minimum usable hours]#0
	#3agreement set <id> goods <source shop> <merchandise name or id> <count or weight>#0
	#3agreement set <id> price fixed|posted|market|costplus <price or limit> [premium%] [floor]#0
	#3agreement set <id> fee <fixed> [cap] [per unit or kg] [net%] [share%] [benchmark]#0
	#3agreement set <id> total <ceiling>#0 - limit spending including fees
	#3agreement set <id> minutes <delivery window>#0 - game minutes
	#3agreement set <id> pickup|destination here#0 - designate this room
	#3agreement set <id> recipient <person>#0 - hand the goods to that person
	#3agreement set <id> funding account|reimbursement|advance|independent#0
	#3agreement set <id> partial|review yes|no#0 - partial consignments or manual review
	#3agreement set <id> warrant <held item>#0 - require this document to buy
	#3agreement set <id> limits <minimum completions> <concurrent jobs>#0
	#3agreement set <id> eligible|completion <prog or 0>#0 - staff hooks
	#3agreement publish <id>#0 or #3agreement offer <id> <person>#0 - issue the terms and reserve funds
	#3agreement cancel <id>#0 - cancel work you issued
	#3agreement standing <id> [agent|person]#0 - show your record with this principal. Managers may check a supplier
	#3agreement history [id]#0 - review your accounts or one journal

Quote prices and names containing spaces. Amounts use the agreed currency. Choose a reference shop in that currency. A private principal deposits coins. Shop managers use available working funds.";

	private const string CommissionHelp = @"Take paid work for a principal. Check ORDERS for local demand. A purchase commission grants authority only for its exact lot, supplier, budget and time. Fees are earned on delivery or sale. Keep entrusted goods intact.

	#3commission [open]#0 - your current work or public offers
	#3commission show <id>#0 - review terms
	#3commission accept <id or order reference>#0 - take work
	#3commission decline|surrender <id>#0 - turn down an offer or give up accepted work
	#3commission buy <id>#0 - buy the agreed lot at the authorised supplier
	#3commission receipt <id> <sale>#0 - submit a witnessed cash purchase
	#3commission advance <id>#0 - draw the authorised employee advance. Use ADVANCE to account for it
	#3commission lodge <id> <items>#0 - deposit existing goods at pickup before issuing a sale or delivery
	#3commission collect <id>#0 - pick up an entrusted item
	#3commission deliver|return <id> <held items>#0 - hand over the actual goods
	#3commission sell <id> <item> [disclosed]#0 - sell to a shop, optionally declaring an imitation when appraisal is enabled
	#3commission bid <id> <buyer> <price> <items>#0 - offer a private sale
	#3commission propose <id> <supplier> <price>#0 - introduce a supplier on a brokerage commission
	#3commission agree <id>#0 - pay for a private sale or undertake a brokered delivery
	#3commission dispute|reject <id> <reason>#0 - record a problem
	#3commission resolve <incident id> <reason>#0 - as a manager, resolve a known quality incident
	#3commission approve|settle <id> [reason for loss]#0 - approve delivery or reconcile a lost lot
	#3commission withdraw <id>#0 - collect money at pickup or delivery

Issuing work" + TermsHelp;

	private const string AgreementHelp = @"A standing agreement governs future commissions. First refusal reserves the opportunity for a time. Scheduled obligations continue when offline. Review the price basis and limits before signing.

	#3agreement [open]#0 - your agreements or local opportunities
	#3agreement show <id>#0 - see terms, limits and timing
	#3agreement propose <id> <premium%> <days>#0 - request a term and premium
	#3agreement counter <id> <premium%> <days>#0 - respond to a proposal as principal
	#3agreement sign|decline <id>#0 - sign or decline the terms on display
	#3agreement renew <id>#0 - offer or accept renewal
	#3agreement surrender <id>#0 - end future participation
	#3agreement fund|withdraw <id> [amount]#0 - fund private calls or withdraw a refund
	#3agreement call <id>#0 - issue a funded requisition within the agreed limits
	#3agreement set <id> schedule <term days> <interval days or 0 for shop demand> <budget days> <quantity> <budget>#0
	#3agreement set <id> allocation open|preferred|allocated|exclusive online|always <priority minutes> <public minutes> <share 1-100> <emergency yes|no>#0
	#3agreement set <id> policy <automatic yes|no> <renewable yes|no> <places> <maximum premium%> [skill]#0
	#3agreement set <id> disposition physical|consume|reserve|divide <virtual funding yes|no> [physical amount]#0 - staff only

Issuing agreements" + AgreementTermsHelp;

	[PlayerCommand("Commission", "commission")]
	[DelayBlock("general", "You must first stop {0} before handling commissions.")]
	[RequiredCharacterState(CharacterState.Conscious)]
	[NoCombatCommand]
	[NoHideCommand]
	[HelpInfo("commission", CommissionHelp, AutoHelp.HelpArg)]
	protected static void Commission(ICharacter actor, string command) =>
		CommercialCommand(actor, new StringStack(command.RemoveFirstWord()), false);

	[PlayerCommand("Agreement", "agreement")]
	[DelayBlock("general", "You must first stop {0} before handling agreements.")]
	[RequiredCharacterState(CharacterState.Conscious)]
	[NoCombatCommand]
	[NoHideCommand]
	[HelpInfo("agreement", AgreementHelp, AutoHelp.HelpArg)]
	protected static void Agreement(ICharacter actor, string command) =>
		CommercialCommand(actor, new StringStack(command.RemoveFirstWord()), true);

	private static void CommercialCommand(ICharacter actor, StringStack args, bool agreement)
	{
		if (!CommercialBoard.Enabled(actor.Gameworld))
		{
			actor.OutputHandler.Send("Commercial contracting is unavailable here.");
			return;
		}

		try { actor.OutputHandler.Send(new CommercialDesk(actor, agreement).Run(args)); }
		catch (CommercialRefusal refusal) { actor.OutputHandler.Send(refusal.Message.ColourError()); }
		catch (Exception error) when (LoanService.IsDatabaseFailure(error))
		{
			actor.OutputHandler.Send("The account could not be updated. Check the journal before retrying.".ColourError());
		}
	}
}
