#nullable enable
using MudSharp.Economy.Civil;

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private const string MunicipalHelp = """
		Use #3municipal#0 to find the public counters, their hours and the clerk on duty.

		#3municipal notices#0 - consult the public board
		#3municipal read#0 - ask the clerk to read the roll and current notices aloud
		#3municipal posts#0 - see public offices, vacancies and qualifying exercises
		#3municipal practice <trade> [answer]#0 - practise with an examiner
		#3municipal work#0 - find errands and standing public orders
		#3municipal council#0 - applications, the roll, elections and motions
		#3municipal finance#0 - appropriations and collection of earned pay
		#3municipal justice#0 - cases, evidence and judicial review
		#3municipal watch#0 - public patrol and reception status
		#3municipal watch inspect <report>#0 - a bailiff's duty report at the Chief's receiving office
		#3municipal watch muster <report>#0 - a militia captain's return at the communal deputy's desk

		""" + MunicipalService.WorkHelp + "\n\n" + MunicipalService.DutyHelp + "\n\n" + MunicipalService.CouncilHelp + "\n\n" +
		MunicipalService.FinanceHelp + "\n\n" + MunicipalService.JusticeHelp;

	[PlayerCommand("Municipal", "municipal")]
	[RequiredCharacterState(CharacterState.Able)]
	[NoCombatCommand]
	[HelpInfo("municipal", MunicipalHelp, AutoHelp.HelpArg)]
	protected static void Municipal(ICharacter actor, string input)
	{
		MunicipalService.Command(actor, new StringStack(input.RemoveFirstWord()));
	}
}
