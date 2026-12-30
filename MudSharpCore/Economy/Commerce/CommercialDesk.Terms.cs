using System.Globalization;
using System.Text.Json;
using MudSharp.Body.Traits;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Framework.Units;
using MudSharp.FutureProg;

#nullable enable

namespace MudSharp.Economy.Commerce;

internal sealed partial class CommercialDesk
{
	private IReadOnlyList<CommercialTemplate> Templates() =>
		CommercialDocument.Decode<CommercialTemplate[]>(actor.Gameworld.GetStaticConfiguration("CommercialTemplates"))
			.Where(x => x.Standing == standing).ToArray();

	private string New(StringStack args)
	{
		var key = args.PopSpeech();
		var template = Templates().FirstOrDefault(x => x.Name.EqualTo(key)) ??
		               throw new CommercialRefusal($"Choose a template with {($"{Command} templates").ColourCommand()}.");
		var type = args.IsFinished ? "private" : args.PopSpeech().ToLowerInvariant();
		var shop = actor.Location.Shop;
		var zone = shop?.EconomicZone ?? actor.Gameworld.EconomicZones.FirstOrDefault(x =>
			x.ZoneForTimePurposes == actor.Location.Zone);
		var principal = CommercialPrincipal.Character;
		var id = _id;
		long? appointment = null;
		switch (type)
		{
			case "shop" when shop is IPermanentShop && (shop.IsManager(actor) || shop.IsProprietor(actor) || actor.IsAdministrator()):
				principal = CommercialPrincipal.Shop;
				id = shop.Id;
				break;
			case "clan" when actor.IsAdministrator():
				var clan = actor.Gameworld.Clans.GetByIdOrName(args.PopSpeech()) ??
				           throw new CommercialRefusal("Choose an existing organisation.");
				principal = CommercialPrincipal.Clan;
				id = clan.Id;
				if (!args.IsFinished)
				{
					var role = args.PopSpeech();
					appointment = clan.Appointments.FirstOrDefault(x => x.Name.EqualTo(role) || x.Id.ToString() == role)?.Id ??
					              throw new CommercialRefusal("Choose an authorised appointment in that organisation.");
				}
				break;
			case "private":
				break;
			default:
				throw new CommercialRefusal("Use private, a shop you manage here, or have staff establish an institutional policy.");
		}

		if (!args.IsFinished || zone == null) throw new CommercialRefusal("Check the principal and the local economic zone.");
		var now = CommercialTime.From(zone);
		var terms = new CommercialTerms
		{
			PrincipalType = principal, PrincipalId = id, CurrencyId = zone.Currency.Id, ZoneId = zone.Id,
			ClockId = now.Date.Clock.Id, CalendarId = now.Date.Calendar.Id,
			Pickup = actor.Location.Id, Destination = actor.Location.Id,
			AppointmentId = appointment, Work = template.Work, Pricing = template.Pricing, Funding = template.Funding,
			DurationDays = template.DurationDays, IntervalDays = template.IntervalDays,
			DeliveryMinutes = template.DeliveryMinutes, Allocation = template.Allocation
		};
		if (_board.Live.Count(x => x.Status == CommercialStatus.Draft && CommercialBoard.SamePrincipal(x.Terms, terms)) >= 30)
			throw new CommercialRefusal("Finish or cancel existing drafts before opening more.");
		var result = _board.Change(new CommercialBook { Terms = terms, Standing = standing,
			Status = CommercialStatus.Draft }, actor, "Draft", template.Name);
		return $"You open {Command} #{result.Id}. Use {($"{Command} set {result.Id} goods <shop> <line> <amount>").ColourCommand()} first.";
	}

	private static long Long(StringStack args) => long.TryParse(args.PopSpeech().TrimStart('#'), out var n) && n > 0
		? n : throw new CommercialRefusal("Specify a positive record number.");
	private static int Number(StringStack args) => int.TryParse(args.PopSpeech(), out var n) && n >= 0
		? n : throw new CommercialRefusal("Enter a whole number of zero or more.");
	private static bool Toggle(StringStack args) => args.PopSpeech().ToLowerInvariant() switch
	{
		"yes" or "true" or "on" => true,
		"no" or "false" or "off" => false,
		_ => throw new CommercialRefusal("Use yes or no.")
	};
	private static T Option<T>(StringStack args) where T : struct, Enum
	{
		var text = args.PopSpeech();
		if (Enum.TryParse<T>(text, true, out var result) && Enum.IsDefined(result) && text.EqualTo(result.ToString()))
			return result;
		throw new CommercialRefusal($"Choose {Enum.GetNames<T>().ListToString(conjunction: "or")}.");
	}

	private decimal Rate(StringStack args)
	{
		var text = args.PopSpeech().TrimEnd('%');
		if (decimal.TryParse(text, NumberStyles.Number, actor, out var value) && value is >= -100 and <= 1000)
			return value / 100M;
		throw new CommercialRefusal("Enter a percentage such as 12%.");
	}

	private decimal Money(CommercialTerms t, StringStack args)
	{
		var text = args.PopSpeech();
		if (text == "0") return 0M;
		if (_board.Currency(t).TryGetExactPrice(text, out var amount) && amount is > 0M and <= 1_000_000_000_000M)
			return amount;
		throw new CommercialRefusal("Enter an amount in the agreed currency. Quote amounts containing spaces.");
	}

	private double Units(StringStack args, bool weight)
	{
		if (!weight) return Number(args);
		if (actor.Gameworld.UnitManager.TryGetBaseUnits(args.PopSpeech(), UnitType.Mass, actor, out var amount) &&
		    amount is > 0.0 and <= 1e13) return amount;
		throw new CommercialRefusal("Give a positive weight with its unit.");
	}

	private long Location(StringStack args)
	{
		var place = args.PopSpeech();
		if (place.EqualTo("here")) return actor.Location.Id;
		if (actor.IsAdministrator() && long.TryParse(place, out var id) && actor.Gameworld.Rooms.Get(id) != null) return id;
		throw new CommercialRefusal("Visit the location and use HERE. Staff may also specify a room number.");
	}

	private CommercialTerms Goods(CommercialTerms t, StringStack args)
	{
		var source = args.PopSpeech();
		var shop = source.EqualTo("here") ? actor.Location.Shop : actor.Gameworld.Shops.GetByIdOrName(source);
		if (shop is not IPermanentShop permanent || shop.Currency.Id != t.CurrencyId)
			throw new CommercialRefusal("Specify a permanent shop in the same currency as a reference for the goods.");
		var target = args.PopSpeech().TrimStart('#');
		var line = shop.Merchandises.FirstOrDefault(x => x.Id.ToString() == target || x.Name.EqualTo(target)) ??
		           throw new CommercialRefusal("Specify an exact merchandise name or line number at the source shop.");
		var weight = line.MerchandiseType == MerchandiseType.Commodity;
		var amount = Units(args, weight);
		return t with { SupplierId = shop.Id, MerchandiseId = line.Id, Specification = PublicSupply.Specification(line),
			Description = line.Name, Quantity = amount, ByWeight = weight,
			Pickup = t.Work == CommercialWork.Purchase ? permanent.ShopfrontRooms.First().Id : t.Pickup };
	}

	private CommercialTerms Price(CommercialTerms t, StringStack args)
	{
		var kind = Option<CommercialPricing>(args);
		var amount = Money(t, args);
		var premium = args.IsFinished ? 0 : Rate(args);
		var floor = args.IsFinished ? 0 : Money(t, args);
		return t with { Pricing = kind, Price = kind == CommercialPricing.Fixed ? amount : 0, SpendingLimit = amount,
			Premium = premium, Floor = floor, TotalLimit = amount + t.MaximumFee, Benchmark = amount };
	}

	private CommercialTerms Fee(CommercialTerms t, StringStack args)
	{
		var fee = Money(t, args);
		var limit = args.IsFinished ? fee : Money(t, args);
		return t with
		{
			Fee = fee, MaximumFee = limit, TotalLimit = t.SpendingLimit + limit,
			PerUnit = args.IsFinished ? 0 : Money(t, args), Percentage = args.IsFinished ? 0 : Rate(args),
			Share = args.IsFinished ? 0 : Rate(args), Benchmark = args.IsFinished ? t.SpendingLimit : Money(t, args)
		};
	}

	private CommercialTerms Prog(CommercialTerms t, StringStack args, bool eligible)
	{
		var name = args.PopSpeech();
		var prog = actor.Gameworld.FutureProgs.GetByIdOrName(name);
		if (name != "0" && (prog == null || (eligible
			    ? prog.ReturnType != ProgVariableTypes.Boolean || !prog.MatchesParameters([ProgVariableTypes.Character])
			    : !prog.MatchesParameters([ProgVariableTypes.Character, ProgVariableTypes.Number]))))
			throw new CommercialRefusal("Use a boolean prog taking a character for admission, or a character and commission number for completion.");
		return eligible ? t with { EligibleProgId = prog?.Id } : t with { CompletionProgId = prog?.Id };
	}

	private string Set(CommercialBook b, StringStack args)
	{
		var t = b.Terms;
		if (!_board.Manager(actor, t) || t.Virtual && !actor.IsAdministrator() ||
		    b.Status != CommercialStatus.Draft || b.Items.Length > 0 || b.AgreementId.HasValue)
			throw new CommercialRefusal("Edit your own draft before lodging goods or issuing the terms.");
		var field = args.PopSpeech().ToLowerInvariant();
		var updated = field switch
		{
			"goods" => Goods(t, args),
			"freshness" => PerishableStock.TryRequirement(actor, args, out var freshness)
				? t with { Freshness = freshness }
				: throw new CommercialRefusal("Use freshness fresh|usable|off [fresh hours] [usable hours]."),
			"price" => Price(t, args),
			"fee" => Fee(t, args),
			"total" => t with { TotalLimit = Money(t, args) },
			"funding" => t with { Funding = Option<CommercialFunding>(args) },
			"minutes" => t with { DeliveryMinutes = Number(args) },
			"pickup" => t with { Pickup = Location(args) },
			"destination" => t with { Destination = Location(args) },
			"recipient" => t with { RecipientId = CommercialBoard.Identity(Other(args)) },
			"partial" => t with { Partial = Toggle(args) },
			"review" => t with { Review = Toggle(args) },
			"warrant" => t with { WarrantId = actor.TargetHeldItem(args.PopSpeech())?.Id ??
				throw new CommercialRefusal("Hold the specific letter of authority first.") },
			"limits" => t with { MinimumCompleted = Number(args), MaxOutstanding = Number(args) },
			"schedule" when standing => t with { DurationDays = Number(args), IntervalDays = Number(args),
				PeriodDays = Number(args), PeriodQuantity = Units(args, t.ByWeight), PeriodBudget = Money(t, args) },
			"allocation" when standing => t with { Allocation = Option<CommercialAllocation>(args),
				Availability = Option<CommercialAvailability>(args), PriorityMinutes = Number(args),
				PublicMinutes = Number(args), AllocationPercent = Number(args), Emergency = Toggle(args) },
			"policy" when standing => Policy(t, args),
			"disposition" when standing && t.PrincipalType == CommercialPrincipal.Clan && actor.IsAdministrator() =>
				t with { Disposition = Option<CommercialDisposition>(args), Virtual = Toggle(args),
					Keep = args.IsFinished ? 0 : Units(args, t.ByWeight) },
			"eligible" or "completion" when actor.IsAdministrator() => Prog(t, args, field == "eligible"),
			_ => throw new CommercialRefusal($"Check HELP {Command.ToUpperInvariant()} for permitted settings.")
		};
		if (!args.IsFinished) throw new CommercialRefusal("There are extra arguments. Check the setting syntax.");
		_board.Change(b with { Terms = updated }, actor, "Terms updated", field);
		return $"You update {field.ColourName()} on {Command} #{b.Id}.";
	}

	private CommercialTerms Policy(CommercialTerms t, StringStack args)
	{
		var value = t with { Automatic = Toggle(args), Renewable = Toggle(args), MaxSuppliers = Number(args), MaxPremium = Rate(args) };
		if (args.IsFinished) return value;
		var skill = actor.Gameworld.Traits.GetByIdOrName(args.PopSpeech());
		if (skill?.TraitType != TraitType.Skill) throw new CommercialRefusal("Specify a valid negotiation skill.");
		return value with { HaggleId = skill.Id };
	}
}
