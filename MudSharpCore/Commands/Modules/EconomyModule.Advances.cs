#nullable enable

using MudSharp.Economy.Advances;
using MudSharp.Economy.Lending;

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private const string AdvanceHelp = """
Account for cash entrusted to an employee. Use the issuing shop for changes. Quote amounts containing spaces.
#3advance#0 lists your open accounts and local terms. Managers also see the shop's accounts.
#3advance draw <purpose>#0 draws the standing sum for seven game days. Keep a hand free for the coins.
#3advance issue <employee> "<amount>" <days> <purpose>#0 offers a manager-approved advance for collection.
#3advance collect|cancel <id>#0 collects or cancels an uncollected offer.
#3advance show|history <id>#0 displays the statement or earlier submissions and reviews.
#3advance purchases <id>#0 lists your last 30 eligible purchases since collection.
#3advance receipt <id> <sale>#0 enters a supplier slip once. Deliver the goods separately.
#3advance expense <id> "<amount>" <details>#0 declares a cost without a slip.
#3advance amend <id> <line> "<amount>" <details>#0 corrects a declaration.
#3advance void|restore <id> <line>#0 withdraws an entry or restores the original slip.
#3advance alter <id> <line> "<amount>" <details>#0 falsifies a slip copy.
#3advance conceal <id> <line>#0 conceals a line. Reworking records can leave traces.
#3advance return <id> "<amount>"#0 returns actual coins. Leaving employment does not cancel a debt.
#3advance repay <id> "<amount>"#0 makes restitution after acceptance or a final order. See #3help casefile#0 for complaints.
#3advance submit <id>#0 submits a balanced statement. A query reopens it for correction.
#3advance assign <id> <employee|none>#0 lets management appoint or remove a reviewer.
#3advance audit <id>#0 examines a submitted account. Use #3advance verify <id> <line>#0 at the supplier to compare the counterfoil.
#3advance query|accept <id> <reason>#0 lets management question or close an account without further payment.
#3advance setup "<limit>" <skill> manual|standing#0 sets terms as proprietor. Standing permits any active employee to draw the limit without an offer. #3advance off#0 suspends new payments.
""";

	[PlayerCommand("Advance", "advance", "advances")]
	[HelpInfo("advance", AdvanceHelp, AutoHelp.HelpArg)]
	[RequiredCharacterState(CharacterState.Able)]
	protected static void Advance(ICharacter actor, string input)
	{
		try
		{
			var args = new StringStack(input.RemoveFirstWord());
			actor.OutputHandler.Send(new AdvanceDesk(actor, LocalShop(actor)).Run(args));
		}
		catch (Exception error) when (LoanService.IsDatabaseFailure(error) || error is InvalidOperationException or OverflowException)
		{
			actor.OutputHandler.Send("Could not confirm the operation. Check ADVANCE and its history before retrying.".ColourError());
		}
	}
}
