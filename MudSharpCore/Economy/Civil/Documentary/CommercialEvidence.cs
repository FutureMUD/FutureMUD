#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy.Advances;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Returns;
using MudSharp.Models;
using MudSharp.RPG.Law;

namespace MudSharp.Economy.Civil;

/// <summary>Project only signed statements, disclosed slips and actual observations. No staff journal is copied.</summary>
internal sealed class CommercialEvidence(DocumentaryPolicy policy) : IDocumentaryEvidenceSource
{
	private static string Money(IShop shop, decimal amount) =>
		shop.Currency.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal).StripANSIColour();

	private static long[] Owners(IShop shop) => shop.EmployeeRecords.Where(x => x.IsProprietor)
		.Select(x => x.EmployeeCharacterId).Distinct().ToArray();

	// A warrant for the latest filing fixes its version when issued. Resolve only its identity here.
	internal static DocumentaryRequest? PinOrder(IShop shop, DocumentaryRequest request)
	{
		using (new FMDB())
		{
			var db = FMDB.Context;
			int latest;
			if (request.Source == "inspection")
			{
				var row = db.SalesTaxReturns.AsNoTracking().SingleOrDefault(x => x.Id == request.RecordId &&
					x.EconomicZoneId == shop.EconomicZone.Id && x.ShopId == shop.Id && x.CurrencyId == shop.Currency.Id && x.Filed);
				if (row is null) return null;
				latest = ReturnBook.Load(row).Filings.Count;
				if (latest == 0) return null;
			}
			else
			{
				var row = db.CommercialAdvances.AsNoTracking().SingleOrDefault(x => x.Id == request.RecordId &&
					x.ShopId == shop.Id && x.CurrencyId == shop.Currency.Id);
				if (row is null) return null;
				var book = AdvanceBook.Load(row);
				if (!book.Journal.Any(x => x.Action == "Collected")) return null;
				latest = request.Source == "till" ? 0 : book.Journal.Count(x => x.Action == "Submitted");
			}
			if (request.Version > latest) return null;
			return request.Version == 0 ? request with { Version = latest } : request;
		}
	}

	public DocumentaryRecord? Extract(ICharacter actor, DocumentaryRequest request, long? orderedShopId = null)
	{
		if (request.RecordId <= 0 || request.Version < 0 || request.Line < 0) return null;
		var id = DocumentaryRegistry.Identity(actor);
		using (new FMDB())
		{
			var db = FMDB.Context;
			if (request.Source is "advance" or "verification" or "till")
			{
				var row = db.CommercialAdvances.AsNoTracking().SingleOrDefault(x => x.Id == request.RecordId);
				if (row is null || !policy.Accepts(request.Source, row.ShopId) ||
				    actor.Gameworld.Shops.Get(row.ShopId) is not { } business ||
				    business.EconomicZone.Id != policy.ZoneId || business.Currency.Id != row.CurrencyId ||
				    orderedShopId.HasValue && orderedShopId != row.ShopId) return null;
				var account = AdvanceBook.Load(row);
				if (orderedShopId.HasValue && request.Source == "advance" && request.Version == 0 &&
				    account.Journal.Any(x => x.Action == "Submitted")) return null;
				var reviewer = business.IsManager(actor) || business.IsProprietor(actor) ||
				               account.Auditor == id && business.IsEmployee(actor);
				if (orderedShopId is null && !reviewer && (id != row.EmployeeId || request.Source == "till"))
					return null;
				if (request.Source == "till")
					return Till(actor, business, row, account);
				return Advance(business, row, account, request);
			}

			var tax = db.SalesTaxReturns.AsNoTracking().SingleOrDefault(x => x.Id == request.RecordId);
			if (tax is null || !tax.Filed || tax.EconomicZoneId != policy.ZoneId ||
			    !policy.Accepts(request.Source, tax.ShopId) ||
			    actor.Gameworld.Shops.Get(tax.ShopId) is not { } shop ||
			    shop.EconomicZone is not EconomicZone zone || zone.Id != policy.ZoneId ||
			    tax.CurrencyId != shop.Currency.Id || orderedShopId.HasValue && orderedShopId != shop.Id) return null;
			var book = ReturnBook.Load(tax);
			var desk = new RevenueDesk(actor, null);
			if (orderedShopId is null && !desk.CanDisclose(zone, shop, request.Source)) return null;
			return Declaration(shop, tax, book, request, orderedShopId is not null ? actor : null);
		}
	}

	private static DocumentaryRecord? Till(ICharacter reader, IShop shop, CommercialAdvanceRecord row, AdvanceBook book)
	{
		var id = DocumentaryRegistry.Identity(reader);
		if (id == row.EmployeeId || book.Journal.FirstOrDefault(x => x.Action == "Collected")?.Act is not { } paid)
			return null;
		var reference = $"advance/{row.Id}";
		var entries = FMDB.Context.VirtualCashLedgerEntries.AsNoTracking()
			.Where(x => x.OwnerType == shop.FrameworkItemType && x.OwnerId == row.ShopId &&
			            x.CurrencyId == row.CurrencyId && x.ActorId == row.EmployeeId && x.Reference == reference &&
			            (x.DestinationKind == "CommercialAdvance" || x.SourceKind == "AdvanceReturn" ||
			             x.SourceKind == "AdvanceRestitution"))
			.OrderBy(x => x.Id)
			.ToList();
		if (entries.Count == 0 || entries[0].Amount != -book.Amount ||
		    entries.Skip(1).Any(x => x.Amount <= 0) || entries.Skip(1).Sum(x => x.Amount) != book.Returned)
			return null;
		var author = DocumentaryRegistry.Capture(reader,
			shop.EconomicZone.ZoneForTimePurposes.DateTime().GetDateTimeString(), "Examined the cash ledger", shop);
		var lines = entries.Select(x => $"Cash entry #{x.Id} · {(x.Amount < 0 ? "paid out" : "received")} " +
			Money(shop, Math.Abs(x.Amount))).ToArray();
		return new("till", row.Id, 0, shop.Id, row.CurrencyId, $"{shop.Name} · cash movements on advance #{row.Id}",
			author, lines, [], [author, paid], Owners(shop), book.Amount, Independent: true,
			Revision: entries[^1].Id, FirstStatement: paid.Date);
	}

	internal static BookEntry[] SubmittedLines(AdvanceBook book, int version)
	{
		var lines = new List<BookEntry>();
		foreach (var entry in book.Journal.Where(x => !x.Private))
		{
			if (entry.Action == "Statement" && entry.Version is { Removed: false }) lines.Add(entry);
			if (entry.Action != "Submitted") continue;
			if (--version == 0) return lines.ToArray();
			lines.Clear();
		}
		return [];
	}

	internal static BookEntry? VerifiedLine(AdvanceBook book, int version, long line)
	{
		BookEntry? member = null;
		BookEntry? verification = null;
		var submitted = 0;
		foreach (var entry in book.Journal)
		{
			if (entry.Action == "Submitted")
			{
				if (++submitted > version) break;
				continue;
			}
			if (entry.Line != line || entry.Version is not { } expense) continue;
			if (entry.Action == "Statement" && submitted == version - 1) member = entry;
			if (entry.Action == "Verified" && !entry.Private && submitted == version &&
			    member?.Version == expense && book.CanVerify(entry.Line, expense)) verification = entry;
		}
		return verification;
	}

	private static DocumentaryRecord? Advance(IShop shop, CommercialAdvanceRecord row, AdvanceBook book,
		DocumentaryRequest request)
	{
		var journal = book.Journal.Where(x => !x.Private).ToArray();
		var collection = journal.FirstOrDefault(x => x.Action == "Collected");
		if (collection is null) return null;
		var submissions = journal.Where(x => x.Action == "Submitted").ToArray();
		var first = submissions.FirstOrDefault()?.Date ?? collection.Date;
		var version = request.Version == 0 ? submissions.Length : request.Version;
		if (version > submissions.Length) return null;
		var entries = SubmittedLines(book, version);
		var subject = collection.Act ?? new(row.EmployeeId, book.Employee, "Collected", null, 0, collection.Date, null);
		var act = version == 0 ? subject : submissions[version - 1].Act ??
			new(row.EmployeeId, book.Employee, "Submitted", null, 0, submissions[version - 1].Date, null);
		var parties = new List<DocumentaryAct> { subject };
		if (journal.FirstOrDefault(x => x.Action == "Offer")?.Act is { } manager) parties.Add(manager);
		if (version > 0) parties.Add(act);
		if (request.Source == "verification")
		{
			if (version == 0) return null;
			var checkedLine = VerifiedLine(book, version, request.Line);
			if (checkedLine?.Version is not { Sale: long sale } || checkedLine.Act is not { } checker) return null;
			return new("verification", row.Id, version, shop.Id, row.CurrencyId,
				$"{shop.Name} · supplier comparison on line {request.Line}", checker, [checkedLine.Note.StripANSIColour()],
				[sale], [checker], Owners(shop), Independent: true, Line: request.Line,
				FirstStatement: first, Withdrawn: checkedLine.Version.Removed);
		}

		var lines = new List<string>
		{
			$"Entrusted to {book.Employee} for {book.Purpose} · {Money(shop, book.Amount)}",
			$"Paid back to date · {Money(shop, book.Returned)}"
		};
		foreach (var entry in entries)
		{
			var expense = entry.Version!;
			lines.Add($"Line {entry.Line}: {expense.Details} · {Money(shop, expense.Amount)}" +
				(expense.Sale is long sale && expense.Face is decimal face
					? $" · slip #{sale} · {expense.Receipt} · {Money(shop, face)}" : " · no slip"));
		}
		foreach (var entry in journal.Where(x => x.Action is "Returned" or "Restitution" or "Accepted" or "Query"))
		{
			if (entry.Act is { } signer) parties.Add(signer);
			var description = entry.Action is "Returned" or "Restitution" &&
				decimal.TryParse(entry.Note, System.Globalization.NumberStyles.Number,
					System.Globalization.CultureInfo.InvariantCulture, out var amount)
				? Money(shop, amount) : entry.Note;
			lines.Add($"{entry.Action} · {description}");
		}
		if (version == 0) lines.Add("No expense statement has been submitted.");
		return new("advance", row.Id, version, shop.Id, row.CurrencyId,
			$"{shop.Name} · advance #{row.Id}", act, lines.ToArray(),
			entries.Where(x => x.Version!.Sale.HasValue).Select(x => x.Version!.Sale!.Value).Distinct().ToArray(),
			parties.ToArray(), Owners(shop), book.Amount, Revision: journal.Count(x =>
				x.Action is "Returned" or "Restitution" or "Query" or "Accepted"), FirstStatement: first);
	}

	internal static DocumentaryRecord? Declaration(IShop shop, SalesTaxReturn row, ReturnBook book,
		DocumentaryRequest request, ICharacter? ordered = null)
	{
		var version = request.Version == 0 ? book.Filings.Count : request.Version;
		if (version <= 0 || version > book.Filings.Count) return null;
		var filing = book.Filings[version - 1];
		var schedule = filing.Schedule;
		var due = schedule.Totals(book.Books);
		var title = $"{shop.Name} · return #{row.Id} · filing {version}";
		if (request.Source == "return")
		{
			var lodged = filing.Lodgement;
			var act = lodged.Act ?? new(lodged.Actor, lodged.Name, lodged.Event, null, 0, lodged.Date, null);
			var participants = new[] { schedule.Prepared, filing.Signature, lodged }
				.OfType<TaxNote>().Where(x => x.Actor > 0)
				.Select(x => x.Act ?? new(x.Actor, x.Name, x.Event, null, 0, x.Date, null)).ToArray();
			var lines = new List<string>
			{
				$"Signed by {filing.Signature.Name} · filed by {lodged.Name}",
				$"Declared sales {Money(shop, due.Sales)} · claimed exempt {Money(shop, due.Exempt)} · duty {Money(shop, due.Due)}"
			};
			lines.AddRange(schedule.Allowances.Select(x => $"Allowance · {x.Reason} · {Money(shop, x.Tax)}"));
			var sales = schedule.Presented(book.Books).Where(x => request.Line == 0 || x.Sale == request.Line).ToList();
			if (request.Line != 0)
			{
				if (sales.Count == 0) lines.Add($"Sale #{request.Line} does not appear in this filing.");
				foreach (var sale in sales)
				{
					lines.Add($"Sale #{sale.Sale} · {sale.Goods} · duty {Money(shop, sale.Tax)}");
					if (schedule.Copies.TryGetValue(sale.Sale, out var copy))
						lines.Add($"Presented copy · {copy.Goods} · {Money(shop, copy.Total)}");
				}
			}
			return new("return", row.Id, version, shop.Id, row.CurrencyId, title, act, lines.ToArray(),
				request.Line == 0 ? [] : sales.Select(x => x.Sale).ToArray(), participants, Owners(shop), due.Due,
				book.End, book.ReviewUntil, Line: request.Line);
		}

		if (request.Source == "inspection" && ordered is not null)
		{
			var inspection = DocumentaryRegistry.Capture(ordered,
				shop.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime.GetDateTimeString(), "Ordered inspection");
			return new("inspection", row.Id, version, shop.Id, row.CurrencyId, title, inspection,
				[$"Recorded duty {Money(shop, book.Books.Sum(x => x.Tax))}", ReturnReview.Inspect(book, schedule)],
				DisputedSales(book, schedule), [inspection], Owners(shop), PeriodEnd: book.End, Independent: true);
		}
		var observation = book.Journal.LastOrDefault(x => !x.Private && x.Version == version &&
			(request.Source switch
			{
				"inspection" => x.Event == "Inspected",
				"comparison" => x.Event == "Compared counterfoil" && x.Sale == request.Line,
				"assessment" => x.Event is "Accepted" or "Reassessed",
				_ => false
			}));
		if (observation?.Act is not { } officer) return null;
		return new(request.Source, row.Id, version, shop.Id, row.CurrencyId, $"{title} · {observation.Event}",
			officer, [observation.Detail.StripANSIColour()], observation.Sale is long saleId ? [saleId] :
				request.Source == "inspection" ? DisputedSales(book, schedule) : [], [officer], Owners(shop), PeriodEnd: book.End,
			Independent: request.Source is "inspection" or "comparison", Line: request.Line,
			Revision: book.Journal.IndexOf(observation) + 1);
	}

	private static long[] DisputedSales(ReturnBook book, TaxSchedule schedule) =>
		book.Books.Where(x => schedule.Omitted.Contains(x.Sale) || schedule.Exempt.Contains(x.Sale) ||
			schedule.Copies.ContainsKey(x.Sale)).Select(x => x.Sale).ToArray();
}
