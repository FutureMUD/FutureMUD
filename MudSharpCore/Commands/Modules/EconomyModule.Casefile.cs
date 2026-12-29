#nullable enable

using MudSharp.Economy.Civil;
using MudSharp.Economy.Lending;
using MudSharp.Server;

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private const string CasefileHelp = """
Use the complaints desk or court. Casefile numbers are complaint receipts, distinct from crime numbers.
#3casefile complaint <statement>#0 lodges a complaint. In a municipality this is the ordinary staffed intake.
#3casefile list#0 and #3casefile show <receipt> [exhibit]#0 show matters open to you.
#3casefile refer <receipt>#0 asks officers to investigate an oral complaint.
#3casefile attach <receipt> advance <id> [version]#0 submits an account from the issuing business.
#3casefile attach <receipt> till <advance>#0 discloses matching payments and returns from the business's cash ledger.
#3casefile attach <receipt> verification <advance> <line> [version]#0 supplies an existing supplier comparison.
#3casefile attach <receipt> return <id> [version] [sale]#0 submits a lodged statement or selected sale.
#3casefile attach <receipt> inspection|assessment <return> [version]#0 supplies a recorded finding.
#3casefile attach <receipt> comparison <return> <sale> [version]#0 supplies a purchaser comparison.
#3casefile challenge <receipt> <exhibit> <explanation>#0 records an objection. Attach contrary records separately.
#3casefile settle <receipt> <reason>#0 withdraws your complaint before any charge. Pay the business separately.
#3casefile decline <receipt> <reason>#0 records an investigator's decision against prosecution.
#3casefile order <receipt> <officer> <shop> advance|till|inspection <id> <version or 0> <days> <grounds>#0 orders one record.
#3casefile produce <zone> <receipt> <order>#0 executes the order once at the business.
#3casefile charge <receipt> <exhibit> <person or recorded ID> <law> <grounds>#0 brings one charge. Use separate complaints for other defendants.
#3casefile restitution <receipt> "<permitted expenses>" <grounds>#0 determines the allowable spend. Every sum paid back counts. Use 0 for no valid expenditure.
No discrepancy proves intent. Use #3advance repay#0 for accepted accounts or final orders and #3shop paytax#0 for assessed duty.

Administrators can use #3casefile setup <zone> <authority> <intake room> <advance law or 0> <return law or 0>#0, then
#3casefile enrol <zone> <shop> advance|return|both|none#0, #3casefile limits <zone> <years> <months>#0,
#3casefile related <zone> <law>#0 to toggle a related law, and #3casefile policy <zone>#0 to inspect the settings.
""";

	[PlayerCommand("Casefile", "casefile")]
	[HelpInfo("casefile", CasefileHelp, AutoHelp.HelpArg)]
	[RequiredCharacterState(CharacterState.Able)]
	[NoCombatCommand]
	protected static void Casefile(ICharacter actor, string input)
	{
		var args = new StringStack(input.RemoveFirstWord());
		var action = args.IsFinished ? "list" : args.PopSpeech().ToLowerInvariant();
		ProcessCasefile(actor, action, args);
	}

	internal static void ProcessCasefile(ICharacter actor, string action, StringStack args, long? zone = null)
	{
		try
		{
			var response = DocumentaryDesk.Run(actor, action, args, zone);
			if (!string.IsNullOrEmpty(response)) actor.OutputHandler.Send(response);
		}
		catch (Exception error) when (LoanService.IsDatabaseFailure(error) || error is InvalidOperationException or OverflowException)
		{
			ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(error, "Court documents", false));
			actor.OutputHandler.Send("The clerk could not confirm the entry. Check CASEFILE LIST and the receipt before trying again.");
		}
	}
}
