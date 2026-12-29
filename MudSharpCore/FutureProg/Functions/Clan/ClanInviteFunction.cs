using MudSharp.Community;
using MudSharp.Database;
using MudSharp.FutureProg.Variables;

namespace MudSharp.FutureProg.Functions.Clan;

internal class ClanInviteFunction : BuiltInFunction
{
    private ClanInviteFunction(IList<IFunction> parameters)
        : base(parameters)
    {
    }

    public override ProgVariableTypes ReturnType
    {
        get => ProgVariableTypes.Boolean;
        protected set { }
    }

    public override StatementResult Execute(IVariableSpace variables)
    {
        if (base.Execute(variables) == StatementResult.Error)
        {
            return StatementResult.Error;
        }

        ICharacter character = (ICharacter)ParameterFunctions.ElementAt(0).Result;
        IClan clan = (IClan)ParameterFunctions.ElementAt(1).Result;
        IRank rank = ParameterFunctions.Count >= 3 ? (IRank)ParameterFunctions.ElementAt(2).Result : null;
        ICharacter manager = ParameterFunctions.Count == 4 ? (ICharacter)ParameterFunctions.ElementAt(3).Result : null;

        if (character == null || clan == null)
        {
            ErrorMessage = "Null character or clan in ClanInvite";
            return StatementResult.Error;
        }

        if (MudSharp.Economy.Civil.MunicipalService.ManagedClan(clan.Gameworld, clan.Id))
        {
            Result = new BooleanVariable(false);
            return StatementResult.Normal;
        }

        if (rank == null)
        {
            rank = clan.Ranks.Any() ? clan.Ranks.First() : null;
        }

        if (rank == null)
        {
            ErrorMessage = "Couldn't find a valid clan rank";
            return StatementResult.Error;
        }

        if (rank.Clan != clan)
        {
            ErrorMessage = $"Tried to add a rank from a non-matching clan";
            return StatementResult.Error;
        }

		var identityId = CharacterInstanceIdentityComparer.IdentityId(character);
		var existing = clan.Memberships.FirstOrDefault(x => x.MemberId == identityId);
		if (existing is not null)
		{
			var rejoin = existing.IsArchivedMembership;
			if (rejoin)
			{
				ClanMembership.Reactivate(existing, character, rank, rank.Paygrades.FirstOrDefault(),
					manager is null ? null : CharacterInstanceIdentityComparer.IdentityId(manager));
			}

			Result = new BooleanVariable(rejoin);
			return StatementResult.Normal;
		}

        using (new FMDB())
        {
            Models.ClanMembership dbitem = new()
            {
				CharacterId = identityId,
                ClanId = clan.Id,
                RankId = rank.Id,
                PaygradeId = rank.Paygrades.Any() ? rank.Paygrades.First().Id : (long?)null,
                PersonalName = character.CurrentName.SaveToXml().ToString(),
                JoinDate = clan.Calendar.CurrentDate.GetDateString(),
                ManagerId = manager is null ? null : CharacterInstanceIdentityComparer.IdentityId(manager)
            };
            FMDB.Context.ClanMemberships.Add(dbitem);
            FMDB.Context.SaveChanges();
            ClanMembership newMembership = new(dbitem, clan, character.Gameworld);
            character.AddMembership(newMembership);
            clan.Memberships.Add(newMembership);
        }

        Result = new BooleanVariable(true);
        return StatementResult.Normal;
    }

    public static void RegisterFunctionCompiler()
    {
        FutureProg.RegisterBuiltInFunctionCompiler(
            new FunctionCompilerInformation(
                "claninvite",
                new[]
                {
                    ProgVariableTypes.Character, ProgVariableTypes.Clan,
                    ProgVariableTypes.ClanRank, ProgVariableTypes.Character
                },
                (pars, gameworld) => new ClanInviteFunction(pars),
                new List<string>
                {
                    "Character",
                    "Clan",
                    "Rank",
                    "Manager"
                },
                new List<string>
                {
                    "The characer to be invited to the clan",
                    "The clan to invite them into",
                    "The rank for them to be set to",
                    "The manager (or person considered to have invited them)"
                },
                "This function adds a character to a clan. It returns false if the character was already in the clan.",
                "Clans",
                ProgVariableTypes.Boolean
            )
        );

        FutureProg.RegisterBuiltInFunctionCompiler(
            new FunctionCompilerInformation(
                "claninvite",
                new[]
                {
                    ProgVariableTypes.Character, ProgVariableTypes.Clan,
                    ProgVariableTypes.ClanRank
                },
                (pars, gameworld) => new ClanInviteFunction(pars),
                new List<string>
                {
                    "Character",
                    "Clan",
                    "Rank",
                },
                new List<string>
                {
                    "The characer to be invited to the clan",
                    "The clan to invite them into",
                    "The rank for them to be set to",
                },
                "This function adds a character to a clan. It returns false if the character was already in the clan.",
                "Clans",
                ProgVariableTypes.Boolean
            )
        );

        FutureProg.RegisterBuiltInFunctionCompiler(
            new FunctionCompilerInformation(
                "claninvite",
                new[] { ProgVariableTypes.Character, ProgVariableTypes.Clan },
                (pars, gameworld) => new ClanInviteFunction(pars),
                new List<string>
                {
                    "Character",
                    "Clan",
                },
                new List<string>
                {
                    "The characer to be invited to the clan",
                    "The clan to invite them into",
                },
                "This function adds a character to a clan at the default rank. It returns false if the character was already in the clan.",
                "Clans",
                ProgVariableTypes.Boolean
            )
        );
    }
}
