#nullable enable

using MudSharp.Community;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.FutureProg.Variables;

namespace MudSharp.FutureProg.Functions.Currency;

internal sealed class BackpayFunction(IList<IFunction> parameters, BackpayFunction.Operation operation)
	: BuiltInFunction(parameters)
{
	internal enum Operation
	{
		Clan,
		Job,
		HasJob
	}

	public override ProgVariableTypes ReturnType { get => ProgVariableTypes.Boolean; protected set { } }

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error)
		{
			return StatementResult.Error;
		}

		Result = new BooleanVariable(ParameterFunctions[0].Result?.GetObject is ICharacter employee &&
		                            Apply(employee));
		return StatementResult.Normal;
	}

	private bool Apply(ICharacter employee)
	{
		var employer = ParameterFunctions[1].Result?.GetObject;
		var id = CharacterInstanceIdentityComparer.IdentityId(employee);
		if (id <= 0) return false;
		if (operation == Operation.Clan)
		{
			if (employer is not IClan clan || ParameterFunctions[2].Result?.GetObject is not ICurrency currency ||
			    ParameterFunctions[3].Result?.GetObject is not decimal amount || amount <= 0M)
			{
				return false;
			}

			var member = employee.ClanMemberships.FirstOrDefault(x => x.Clan == clan && x.MemberId == id && !x.IsArchivedMembership);
			return member?.TryAddBackpay(currency, amount) == true;
		}

		if (employer is not decimal listingId || listingId is <= 0M or > long.MaxValue || listingId != decimal.Truncate(listingId))
		{
			return false;
		}

		IActiveJob? found = null;
		foreach (var job in employee.ActiveJobs)
		{
			if (job.IsJobComplete || job.Listing.Id != (long)listingId || job.Listing.IsArchived ||
			    job.JobDueToEnd is not null && job.JobDueToEnd <= job.Listing.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime)
			{
				continue;
			}

			if (found is not null || CharacterInstanceIdentityComparer.IdentityId(job.Character) != id)
			{
				return false;
			}

			found = job;
		}

		return found is not null && (operation == Operation.HasJob ||
		       ParameterFunctions[2].Result?.GetObject is decimal pay && pay > 0M && found.TryAddBackpay(pay));
	}

	public static void RegisterFunctionCompiler()
	{
		const string who = "The character whose current employment or membership to check.";
		const string listing = "The exact job listing ID shown by job show, shared by hires on that listing.";
		const string amount = "A positive amount in base currency units payable in exact coins.";
		FutureProg.RegisterBuiltInFunctionCompiler(new("addclanbackpay",
			[ProgVariableTypes.Character, ProgVariableTypes.Clan, ProgVariableTypes.Currency, ProgVariableTypes.Number],
			(args, _) => new BackpayFunction(args, Operation.Clan),
			["character", "clan", "currency", "amount"], [who, "The clan that owes the pay.", "The payment currency.", amount],
			"Credits the full amount to a current member for collection with payday and records it in clan payroll history. Returns false without credit if the membership, amount or backpay cap prevents the award. Each successful call adds another award.",
			"Clans", ProgVariableTypes.Boolean));
		FutureProg.RegisterBuiltInFunctionCompiler(new("addjobbackpay",
			[ProgVariableTypes.Character, ProgVariableTypes.Number, ProgVariableTypes.Number],
			(args, _) => new BackpayFunction(args, Operation.Job),
			["character", "listingid", "amount"], [who, listing, amount],
			"Adds a debt in the listing's pay currency to one current job. Returns true when recorded. Job funds and a compatible payroll account cover the debt before collection with job payday. Each successful call adds another award.",
			"Economy", ProgVariableTypes.Boolean));
		FutureProg.RegisterBuiltInFunctionCompiler(new("hasjob",
			[ProgVariableTypes.Character, ProgVariableTypes.Number],
			(args, _) => new BackpayFunction(args, Operation.HasJob),
			["character", "listingid"], [who, listing],
			"Returns true if this character has exactly one current job on the specified listing. Completed jobs with unclaimed pay do not qualify.",
			"Economy", ProgVariableTypes.Boolean));
	}
}
