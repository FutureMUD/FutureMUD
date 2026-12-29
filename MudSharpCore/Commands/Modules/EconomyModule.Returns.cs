#nullable enable

using MudSharp.Economy.Lending;
using MudSharp.Economy.Returns;
using MudSharp.Server;

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private const string ReturnHelp = """
Use the shop counter for the books, the designated filing office for lodgement. Quote amounts containing spaces.
#3shop returns#0 lists recent returns, filing arrangements and the next close.
#3shop return grant <employee> books|sign|both|none#0 lets a proprietor assign duties for an active contract.
#3shop return mode standing|next|manual#0 files honestly at close, takes personal control of the next close, or takes continuing control.
#3shop return show|books|schedule|history <id>#0 compares the draft or latest filing with the original books and history.
#3shop return schedule <id> [page] [version]#0 shows a specific page or earlier filing.
#3shop return prepare <id>#0 opens the schedule for editing or amendment. A new version leaves earlier filings intact.
#3shop return omit <id> <sale>#0 suppresses a receipt in the draft.
#3shop return classify <id> <sale> exempt#0 claims an exemption.
#3shop return copy <id> <sale> "<total>" <description>#0 presents a reworked supporting copy.
#3shop return restore <id> <sale>#0 restores the sale and removes any reworked copy.
#3shop return allowance <id> "<duty>" <reason>#0 claims a reduction in tax. #3shop return remove <id> <number>#0 withdraws a claim.
#3shop return sign <id>#0 signs the current version. Any edit invalidates that signature.
#3shop return file <id>#0 lets a signatory lodge a signed statement at the office. A missed deadline triggers an assessment from the original books.
#3shop return disclose <id> yes|no#0 permits or withdraws voluntary inspection at this shop.
#3shop paytax all#0 pays assessed debt. Preparing a return never moves money.
""";

	private const string RevenueHelp = """
Work from your appointed office. Registration, inspection and assessment are distinct duties.
#3revenue returns|overdue [zone]#0 lists recent declarations or late filings and unpaid assessments.
#3revenue show|schedule|history <id>#0 displays the lodged return, supporting schedule or record of decisions.
#3revenue examine <id>#0 checks the filing at your desk. Repeating it does not reroll the result.
#3revenue request <id> books#0 requests disclosure. #3revenue inspect <id>#0 compares the original books at the shop with permission or inspection powers.
#3revenue compare <id> <sale>#0 compares a purchaser's counterfoil at the purchaser's business with inspection powers.
#3revenue refer <id> <grounds>#0 sends a personal filing and recorded findings to the court for investigation. See HELP CASEFILE.
#3revenue query <id> <reason>#0 invites a correction. #3revenue accept <id> <reason>#0 confirms the latest filing.
#3revenue assess <id> "<total duty>" <reason>#0 sets the new total. Use 0 to waive duty or #3books#0 after inspection to use the recorded duty. An increase above the filing requires inspection.
#3shop return help#0 covers merchants' commands. Discrepancies and arrears do not establish intent.
""";

	private const string RevenueAdminHelp = RevenueHelp + """

#3revenue setup <zone> <skill> <filing days> <payment days> <review months>#0 sets the filing room here and terms for new periods.
#3revenue post <zone> <appointment> register|audit|inspect|assess|senior|none#0 assigns a controlling clan appointment to this office or removes it.
#3revenue enrol <zone> <shop> standard|senior|off#0 changes participation. Senior requires senior assessment. Existing returns survive suspension.
#3revenue policy <zone>#0 shows the configuration. Supply IDs or quoted names.
""";

	[PlayerCommand("Revenue", "revenue")]
	[HelpInfo("revenue", RevenueHelp, AutoHelp.HelpArgOrNoArg, RevenueAdminHelp)]
	[RequiredCharacterState(CharacterState.Able)]
	protected static void Revenue(ICharacter actor, string input) =>
		DeclarationCommand(actor, new StringStack(input.RemoveFirstWord()), true);

	private static void DeclarationCommand(ICharacter actor, StringStack args, bool civic)
	{
		try
		{
			if (!civic && args.PeekSpeech().EqualTo("help"))
			{
				actor.OutputHandler.Send(ReturnHelp.SubstituteANSIColour());
				return;
			}
			actor.OutputHandler.Send(new RevenueDesk(actor, LocalShop(actor)).Run(args, civic));
		}
		catch (Exception error) when (LoanService.IsDatabaseFailure(error) ||
		                               error is InvalidOperationException or OverflowException or System.Text.Json.JsonException)
		{
			ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(error, "Sales tax return", false));
			actor.OutputHandler.Send("The operation could not be confirmed. Check the return history before trying again.".ColourError());
		}
	}
}
