#nullable enable

using MudSharp.RPG.Law;

namespace MudSharp.Economy.Civil;

internal sealed partial class DocumentaryDesk
{
	internal static bool Related(CrimeTypes type) => type is CrimeTypes.Aiding or CrimeTypes.Abetting or
		CrimeTypes.Accessory or CrimeTypes.Bribery or CrimeTypes.Negligence or CrimeTypes.ObstructionOfJustice or
		CrimeTypes.Forgery or CrimeTypes.UnauthorisedDealing or CrimeTypes.Fraud;

	private static long[] Update(long[] ids, long value, bool enabled) =>
		enabled ? ids.Append(value).Distinct().Order().ToArray() : ids.Where(x => x != value).ToArray();

	private static string Configure(ICharacter builder, string action, StringStack args)
	{
		if (!builder.IsAdministrator()) return "Only administrators may configure documentary justice.";
		var world = builder.Gameworld;
		if (world.EconomicZones.GetByIdOrName(args.PopSpeech()) is not { } zone) return "Specify the economic zone.";
		var current = DocumentaryRegistry.Policy(world, zone.Id);
		if (action == "setup")
		{
			if (current is not null) return "This zone already has a court. Use CASEFILE POLICY to inspect its terms.";
			if (world.LegalAuthorities.GetByIdOrName(args.PopSpeech()) is not { CourtLocation: { } court } authority ||
			    !long.TryParse(args.PopSpeech(), out var intake) || world.Rooms.Get(intake) is not { } desk ||
			    !authority.EnforcementZones.Contains(desk.Zone) || !authority.EnforcementZones.Contains(court.Zone) ||
			    !long.TryParse(args.PopSpeech(), out var advance) || !long.TryParse(args.PopSpeech(), out var tax) ||
			    !args.IsFinished || advance < 0 || tax < 0 || advance == 0 && tax == 0 ||
			    advance != 0 && !authority.Laws.Any(x => x.Id == advance && !x.CanBeAppliedAutomatically && x.CrimeType == CrimeTypes.Embezzlement) ||
			    tax != 0 && !authority.Laws.Any(x => x.Id == tax && !x.CanBeAppliedAutomatically && x.CrimeType == CrimeTypes.TaxEvasion))
				return "Specify a court authority and intake in its jurisdiction, then its manual embezzlement and tax evasion laws (0 to omit one).";
			if (DocumentaryRegistry.Policies(world).Any(x => x.AuthorityId == authority.Id ||
			    x.Court == court.Id || x.Intake == desk.Id || x.Court == desk.Id || x.Intake == court.Id))
				return "Use distinct desks and an authority without an existing documentary office.";
			current = new(zone.Id, authority.Id, desk.Id, court.Id, advance, tax);
			if (!MunicipalService.DocumentaryCompatible(world, current))
				return "The authority has an existing municipal court. Use its zone, intake and courtroom.";
		}
		if (current is null) return "Configure this economic zone first.";
		switch (action)
		{
			case "enrol":
				if (!long.TryParse(args.PopSpeech(), out var shopId) || world.Shops.Get(shopId) is not IPermanentShop shop ||
				    shop.EconomicZone.Id != zone.Id) return "Specify a permanent business in this economic zone.";
				var participation = args.PopSpeech().ToLowerInvariant();
				if (participation is not ("advance" or "return" or "both" or "none") || !args.IsFinished)
					return "Choose advance, return, both or none.";
				var advances = participation is "both" or "advance";
				var returns = participation is "both" or "return";
				if (advances && current.AdvanceLaw == 0 || returns && current.ReturnLaw == 0)
					return "The corresponding law is not configured.";
				current = current with
				{
					AdvanceShops = Update(current.AdvanceShops, shopId, advances),
					ReturnShops = Update(current.ReturnShops, shopId, returns)
				};
				break;
			case "related":
				if (!long.TryParse(args.PopSpeech(), out var lawId) ||
				    world.LegalAuthorities.Get(current.AuthorityId)?.Laws.SingleOrDefault(x => x.Id == lawId) is not { } law ||
				    !Related(law.CrimeType) || !args.IsFinished) return "Specify a related fraud, assistance or public integrity law.";
				current = current with { RelatedLaws = Update(current.RelatedLaws, lawId, !current.RelatedLaws.Contains(lawId)) };
				break;
			case "limits":
				if (!int.TryParse(args.PopSpeech(), out var years) || years is < 1 or > 20 ||
				    !int.TryParse(args.PopSpeech(), out var months) || months is < 1 or > 120 || !args.IsFinished)
					return "Specify 1–20 game years for advances and 1–120 game months for returns.";
				current = current with { AdvanceYears = years, ReturnMonths = months };
				break;
		}
		if (action != "policy")
			CivilRegistry.For(world).Put(zone.Id, DocumentaryRegistry.OfficeKind, DocumentaryRegistry.OfficeKey, current);
		return $"{zone.Name.ColourName()} · authority #{current.AuthorityId} · intake #{current.Intake} · court #{current.Court}\n" +
			$"Advances · law #{current.AdvanceLaw} · {current.AdvanceYears} years · shops {string.Join(", ", current.AdvanceShops)}\n" +
			$"Returns · law #{current.ReturnLaw} · {current.ReturnMonths} months · shops {string.Join(", ", current.ReturnShops)}\n" +
			$"Related laws · {string.Join(", ", current.RelatedLaws)}";
	}
}
