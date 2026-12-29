#nullable enable

using MudSharp.FutureProg.Variables;

namespace MudSharp.FutureProg.Functions.Currency;

internal sealed class StartJobFunction(IList<IFunction> parameters) : BuiltInFunction(parameters)
{
	public override ProgVariableTypes ReturnType { get => ProgVariableTypes.Boolean; protected set { } }

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error)
		{
			return StatementResult.Error;
		}

		Result = new BooleanVariable(ParameterFunctions[0].Result?.GetObject is ICharacter employee &&
		                             ParameterFunctions[1].Result?.GetObject is decimal id &&
		                             id is > 0M and <= long.MaxValue && id == decimal.Truncate(id) &&
		                             TryStart(employee, (long)id));
		return StatementResult.Normal;
	}

	private static bool TryStart(ICharacter employee, long listingId)
	{
		var identity = CharacterInstanceIdentityComparer.IdentityId(employee);
		if (identity <= 0 || employee.Location is not { } location)
		{
			return false;
		}

		var listing = employee.Gameworld.JobListings.Get(listingId);
		if (listing is null || listing.IsArchived || !listing.IsReadyToBePosted ||
		    !listing.EconomicZone.JobFindingRooms.Contains(location) ||
		    listing.ActiveJobs.Any(x => !x.IsJobComplete && CharacterInstanceIdentityComparer.IdentityId(x.Character) == identity) ||
		    !listing.IsEligibleForJob(employee).Truth)
		{
			return false;
		}

		listing.ApplyForJob(employee);
		return true;
	}

	public static void RegisterFunctionCompiler()
	{
		FutureProg.RegisterBuiltInFunctionCompiler(new("startjob",
			[ProgVariableTypes.Character, ProgVariableTypes.Number],
			(args, _) => new StartJobFunction(args),
			["character", "listingid"],
			["The consenting character at a job finding location.", "The exact listing ID shown by jobs."],
			"Starts a posted job immediately after checking the location, eligibility, capacity and existing employment. Returns false if the hire is refused. Use only after the character has accepted the terms. There is no further prompt.",
			"Economy", ProgVariableTypes.Boolean));
	}
}
