#nullable enable
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;

namespace MudSharp.Economy.Appraisal;

/// <summary>Only an undisclosed overstatement in a completed purchase can be reported to the buying shop.</summary>
internal static class CommercialDiscovery
{
	internal static readonly ProgVariableTypes[] Signature =
	[
		ProgVariableTypes.Text, ProgVariableTypes.Character, ProgVariableTypes.Shop, ProgVariableTypes.Item,
		ProgVariableTypes.Number, ProgVariableTypes.Number, ProgVariableTypes.Boolean
	];

	internal static bool Represents(ICharacter actor, IShop shop) =>
		shop.IsManager(actor) || shop.IsProprietor(actor) ||
		shop.EmployeesOnDuty.Any(x => CharacterInstanceIdentityComparer.IdentityId(x) == CharacterInstanceIdentityComparer.IdentityId(actor));

	internal static bool Eligible(PurchaseEvidence sale, long inspector, long shop) =>
		!sale.Reported && !sale.Disclosed && sale.Represented > sale.Actual &&
		sale.Shop == shop && sale.Seller != inspector && sale.Seller > 0;

	internal static void Inspect(ICharacter actor, IGameItem item, FalseQuality claim, StringBuilder output)
	{
		if (claim.Sale is not { } sale || !claim.RecognisedBy(actor) ||
		    item.EffectsOfType<ItemOnDisplayInShop>().FirstOrDefault()?.Shop is not { } shop ||
		    !Eligible(sale, CharacterInstanceIdentityComparer.IdentityId(actor), shop.Id) ||
		    !item.IsOwnedBy(shop) || !Represents(actor, shop)) return;

		var world = actor.Gameworld;
		var progId = world.GetStaticLong("AppraisalDiscoveryProg");
		if (progId <= 0) return;
		var prog = world.FutureProgs.Get(progId);
		if (prog is null || prog.ReturnType != ProgVariableTypes.Boolean || !prog.MatchesParameters(Signature) ||
		    world.TryGetCharacter(sale.Seller, true) is not { } seller) return;

		// Sale id is stable across splits and retries. Only the receiving system can acknowledge a delivery.
		if (prog.ExecuteBool(sale.Reference.ToString("N"), seller, shop, item,
			    (decimal)sale.Represented, (decimal)sale.Actual, sale.Knew))
		{
			claim.Acknowledge();
			output.AppendLine("The discrepancy has been recorded against the original purchase.");
		}
	}

	internal static (bool Accepted, decimal Multiplier, bool Informed) InspectOffer(IGameItem item, long shop,
		PurchasingRule rule, bool disclosed)
	{
		var claim = item.EffectsOfType<FalseQuality>().FirstOrDefault();
		var quality = item.Quality;
		var informed = disclosed;
		if (claim is not null && !informed)
		{
			var gap = Math.Abs((int)claim.RepresentedQuality - (int)quality);
			informed = claim.Sale is { } sale && sale.Shop == shop && (sale.Disclosed || sale.Reported) ||
			           rule.Detects(claim.Impression, shop, claim.DetectionDifficulty, gap);
			if (informed && rule.Refuse && claim.RepresentedQuality > quality) return (false, 0m, true);
			if (!informed) quality = claim.RepresentedQuality;
		}

		return (quality >= rule.Minimum, rule.Multiplier(quality), informed);
	}
}
