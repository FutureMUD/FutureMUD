#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy.Civil;
using MudSharp.Models;

namespace MudSharp.Economy.Returns;

internal sealed partial class RevenueDesk
{
	private (bool Save, string Message) Review(EconomicZone zone, IShop shop, SalesTaxReturn row,
		ReturnBook book, string verb, StringStack args)
	{
		if (book.Latest is not { } filing) return (false, "There is no lodged declaration to review.");
		if (!Staff && (shop.IsEmployee(actor) || book.Filings.Any(x => x.Signature.Actor == _id ||
		    x.Lodgement.Actor == _id || x.Schedule.Prepared?.Actor == _id) ||
		    book.Journal.Any(x => x.Actor == _id && x.Private)))
			return (false, "Ask an independent officer to deal with this business.");

		var roles = Duties(zone, verb is "inspect" or "compare").ToHashSet();
		var senior = roles.Contains("senior");
		var inspect = senior || roles.Contains("inspect");
		if (!inspect && !roles.Contains("audit") && !roles.Contains("assess"))
			return (false, "Registration authority does not include examination or assessment.");

		var schedule = filing.Schedule;
		var version = book.Filings.Count;
		var declared = schedule.Totals(book.Books);
		switch (verb)
		{
			case "refer":
				return (false, DocumentaryDesk.Refer(actor, zone, shop, row, book, args.SafeRemainingArgument));
			case "examine":
				var earlier = book.Examinations.FirstOrDefault(x => x.Actor == _id && x.Filing == version);
				if (earlier is not null) return (false, earlier.Report);
				var strength = CommercialChecks.Strength(actor, book.Skill, false);
				var prior = Previous(shop, row);
				var report = ReturnReview.Examine(book, strength, prior);
				book.Examinations.Add(new(_id, version, strength, report));
				book.Journal.Add(Note(zone, "Examined", $"Version {version}"));
				return (true, report);
			case "request":
				if (!args.PopSpeech().EqualTo("books")) return (false, "Use REVENUE REQUEST <id> BOOKS.");
				book.Journal.Add(Note(zone, "Request for books", "Please make the original books available for inspection."));
				return (true, "Request recorded on the shop's return.");
			case "inspect":
				if (local != shop) return (false, $"Visit {shop.Name.ColourName()} to inspect the books.");
				if (!inspect && !book.Disclosed) return (false, "Obtain permission to inspect these books.");
				var findings = ReturnReview.Inspect(book);
				var result = $"Version {version} · {Totals(shop, new TaxSchedule().Totals(book.Books))}\n{findings}";
				book.Journal.Add(Note(zone, "Inspected", result));
				book.InspectedVersion = version;
				return (true, result);
			case "compare":
				if (!inspect || local is null || local.EconomicZone != zone || local == shop ||
				    !long.TryParse(args.PopSpeech(), out var sale))
					return (false, "Visit the purchasing business with inspection powers and specify the sale.");
				return Compare(zone, shop, book, sale, local);
			case "query":
				if (!Valid(args.SafeRemainingArgument)) return (false, "State the question in up to 200 characters.");
				book.Queried = true;
				book.Journal.Add(Note(zone, "Query", args.SafeRemainingArgument));
				return (true, "Query recorded. A revised return will require a decision.");
			case "assess":
			case "accept":
				if (!senior && (!roles.Contains("assess") || book.SeniorReview))
					return (false, book.SeniorReview ? "This return requires senior review." : "You cannot set assessments.");
				var amount = declared.Due;
				if (verb == "assess")
				{
					var token = args.PopSpeech();
					if (token == "0") amount = 0M;
					else if (token.EqualTo("books") && book.InspectedVersion == version)
						amount = book.Books.Sum(x => x.Tax);
					else if (!Price(shop, token, out amount))
						return (false, "Give the new total duty, 0, or BOOKS after inspection.");
					if (amount > declared.Due && (book.InspectedVersion != version || amount > book.Books.Sum(x => x.Tax)))
						return (false, "An increase needs the inspected books for this version and cannot exceed their duty.");
				}
				if (!Valid(args.SafeRemainingArgument))
					return (false, "Give the reason for the decision in up to 200 characters.");
				var reason = $"{Money(shop, book.Assessment)} to {Money(shop, amount)} · {args.SafeRemainingArgument}";
				book.Decide(amount, Note(zone, verb == "assess" ? "Reassessed" : "Accepted", reason));
				return (true, $"Assessment recorded at {Money(shop, amount)}. Only the difference affects the balance.");
			default:
				return (false, "See HELP REVENUE for available actions.");
		}
	}

	private static TaxTotals? Previous(IShop shop, SalesTaxReturn row)
	{
		using (new FMDB())
		{
			var prior = FMDB.Context.SalesTaxReturns.AsNoTracking()
				.Where(x => x.ShopId == shop.Id && x.EconomicZoneId == row.EconomicZoneId && x.Id < row.Id && x.Filed)
				.OrderByDescending(x => x.Id).FirstOrDefault();
			if (prior is null) return null;
			var book = ReturnBook.Load(prior);
			return book.Latest?.Schedule.Totals(book.Books);
		}
	}

	private (bool, string) Compare(EconomicZone zone, IShop supplier, ReturnBook book, long sale, IShop buyer)
	{
		CommercialCounterfoil? foil;
		using (new FMDB())
		{
			var db = FMDB.Context;
			foil = db.CommercialCounterfoils.AsNoTracking().SingleOrDefault(x =>
				x.SaleId == sale && x.SupplierId == supplier.Id &&
				db.CommercialAdvances.Any(y => y.Id == x.AdvanceId && y.ShopId == buyer.Id));
		}
		if (foil is null || !book.Books.Any(x => x.Sale == sale))
			return (false, "There is no matching counterfoil here for that return.");
		var result = $"{buyer.Name} · {foil.Description} · {Money(supplier, foil.Amount)} · {ReturnReview.Compare(book, foil)}";
		book.Journal.Add(Note(zone, "Compared counterfoil", result, sale: sale));
		return (true, result);
	}
}
