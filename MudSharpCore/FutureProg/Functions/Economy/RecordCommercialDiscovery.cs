using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Commerce;
using MudSharp.Economy.Lending;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;

#nullable enable

namespace MudSharp.FutureProg.Functions.Economy;

/// <summary>Optional, idempotent handoff from a shop's confirmed discovery of an undisclosed misrepresentation.</summary>
internal sealed class RecordCommercialDiscovery(IList<IFunction> parameters, IFuturemud world) : BuiltInFunction(parameters)
{
	public override ProgVariableTypes ReturnType => ProgVariableTypes.Boolean;

	public override StatementResult Execute(IVariableSpace variables)
	{
		if (base.Execute(variables) == StatementResult.Error) return StatementResult.Error;
		Result = new BooleanVariable(false);
		if (ParameterFunctions[0].Result?.GetObject is not string reference ||
		    ParameterFunctions[1].Result?.GetObject is not ICharacter seller ||
		    ParameterFunctions[2].Result?.GetObject is not IShop buyer ||
		    ParameterFunctions[3].Result?.GetObject is not IGameItem item ||
		    ParameterFunctions[4].Result?.GetObject is not decimal represented ||
		    ParameterFunctions[5].Result?.GetObject is not decimal actual ||
		    ParameterFunctions[6].Result?.GetObject is not bool knew) return StatementResult.Normal;
		Result = new BooleanVariable(Record(world, reference, seller, buyer, item, represented, actual, knew));
		return StatementResult.Normal;
	}

	internal static bool Record(IFuturemud world, string reference, ICharacter seller, IShop buyer, IGameItem item,
		decimal represented, decimal actual, bool knew)
	{
		var id = CharacterInstanceIdentityComparer.IdentityId(seller);
		if (string.IsNullOrWhiteSpace(reference) || reference.Length > 512 || id <= 0 || item.Id <= 0 ||
		    buyer.Id <= 0 || represented <= actual || !CommercialBoard.Enabled(world) || LoanService.GuardingSettlement)
			return false;
		var key = $"discovery:{buyer.Id}:" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(reference)));
		try
		{
			using (new FMDB())
			{
				if (FMDB.Context.CommercialContracts.AsNoTracking().SingleOrDefault(x => x.Reference == key) is { } prior)
					return prior.AgentId == id && prior.PrincipalId == buyer.Id;
			}

			var board = CommercialBoard.For(world);
			var now = CommercialTime.From(buyer.EconomicZone);
			var terms = new CommercialTerms { PrincipalType = CommercialPrincipal.Shop, PrincipalId = buyer.Id,
				CurrencyId = buyer.Currency.Id, ZoneId = buyer.EconomicZone.Id, ClockId = now.Date.Clock.Id,
				CalendarId = now.Date.Calendar.Id, Description = "Quality discrepancy" };
			return board.Post(seller, p =>
			{
				CommercialBoard.Review(terms, id, s => knew ? s with { Deliberate = s.Deliberate + 1 } :
					s with { Unwitting = s.Unwitting + 1 });
				p.Save(new CommercialBook { Reference = key, Terms = terms, AgentId = id,
					Status = CommercialStatus.Completed, KnowingMisrepresentation = knew },
					knew ? "Knowing misrepresentation" : "Unwitting misrepresentation",
					$"Item #{item.Id}, represented {represented}, actual {actual}.", now.Now);
				return true;
			});
		}
		catch (Exception ex) when (ex is CommercialRefusal || LoanService.IsDatabaseFailure(ex))
		{
			return false;
		}
	}

	public static void RegisterFunctionCompiler()
	{
		FutureProg.RegisterBuiltInFunctionCompiler(new FunctionCompilerInformation(
			"recordcommercialdiscovery",
			[ProgVariableTypes.Text, ProgVariableTypes.Character, ProgVariableTypes.Shop, ProgVariableTypes.Item,
				ProgVariableTypes.Number, ProgVariableTypes.Number, ProgVariableTypes.Boolean],
			(args, gameworld) => new RecordCommercialDiscovery(args, gameworld),
			["saleReference", "seller", "buyer", "sold", "represented", "actual", "knew"],
			["Stable sale reference", "Seller", "Purchasing shop", "Sold item", "Apparent quality",
				"Actual quality", "Whether the seller knew"],
			"Record confirmed undisclosed false quality with this shop. Returns true for recorded or already acknowledged evidence. Never call for disclosed imitations.",
			"Economy", ProgVariableTypes.Boolean));
	}
}
