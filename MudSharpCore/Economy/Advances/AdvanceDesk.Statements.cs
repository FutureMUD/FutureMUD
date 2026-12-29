#nullable enable
using MudSharp.Economy.Civil;

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy.Currency;
using MudSharp.Models;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp.Economy.Advances;

internal sealed partial class AdvanceDesk
{
	private IQueryable<ShopTransactionRecord> Eligible(FuturemudDatabaseContext db,
		CommercialAdvanceRecord row, AdvanceBook book) =>
		db.ShopTransactionRecords.AsNoTracking().Where(x => x.ThirdPartyId == _id &&
			x.TransactionType == (int)ShopTransactionType.Sale && x.ShopId != row.ShopId &&
			x.CurrencyId == row.CurrencyId && x.Id >= book.FirstSale && x.PretaxValue + x.Tax > 0 &&
			!db.CommercialCounterfoils.Any(y => y.SaleId == x.Id) &&
			!db.CommercialReceipts.Any(y => y.SaleId == x.Id && !db.CommercialContracts.Any(c => c.Id == y.ContractId && c.AdvanceId == row.Id)));

	internal string Goods(ShopTransactionRecord sale) =>
		sale.SalesTaxEvidence is not null ? Returns.CheckoutEvidence.Freeze(sale).Goods :
		actor.Gameworld.Shops.Get(sale.ShopId)?.Merchandises.FirstOrDefault(x => x.Id == sale.MerchandiseId)
			?.ListDescription ?? "Goods";

	private string Purchases(FuturemudDatabaseContext db, CommercialAdvanceRecord row, AdvanceBook book)
	{
		var sb = new StringBuilder();
		foreach (var sale in Eligible(db, row, book).OrderByDescending(x => x.Id).Take(30).ToList())
		{
			if (actor.Gameworld.Shops.Get(sale.ShopId) is { } seller)
				sb.AppendLine($"Sale #{sale.Id} · {seller.Name} · {Goods(sale)} · {Money(seller, sale.PretaxValue + sale.Tax)}");
		}
		return sb.Length == 0 ? "No eligible purchases since collection." : sb.ToString();
	}

	private string Verify(FuturemudDatabaseContext db, CommercialAdvanceRecord row, AdvanceBook book, StringStack args)
	{
		if (local is null || !int.TryParse(args.PopSpeech(), out var index) || index < 1 || index > book.Lines.Count ||
		    book.Lines[index - 1] is not { Sale: long sale } line || !book.CanVerify(index, line) || line.Supplier != local.Id ||
		    local.Currency.Id != row.CurrencyId || !book.Reviewing && !book.Closed)
			return "Verify a submitted slip at the supplier's counter. Specify its line number.";
		var foil = db.CommercialCounterfoils.AsNoTracking().SingleOrDefault(x =>
			x.AdvanceId == row.Id && x.SaleId == sale && x.SupplierId == local.Id);
		if (foil is null) return "The supplier cannot locate this counterfoil.";
		var note = $"Sale #{sale} · {foil.Description} · {Money(local, foil.Amount)}. {AdvanceBook.Compare(line, foil)}";
		if (!book.Journal.Skip(book.Journal.FindLastIndex(x => x.Action == "Submitted") + 1)
			.Any(x => x.Actor == _id && x.Action == "Verified" && x.Line == index && x.Version == line))
		{
			var date = Clock(local).GetDateTimeString();
			book.Journal.Add(new(_id, date, "Verified", note, line, index,
				Act: DocumentaryRegistry.Capture(actor, date, "Supplier comparison", actor.Gameworld.Shops.Get(row.ShopId))));
			book.Save(row);
			db.SaveChanges();
		}
		return note;
	}

	private string Detail(IShop shop, Expense line)
	{
		if (line.Removed) return "Entry withdrawn.";
		var slip = line.Sale is long sale && line.Supplier is long supplier && line.Face is decimal face
			? $" · slip #{sale} from {actor.Gameworld.Shops.Get(supplier)?.Name ?? "former supplier"} · {line.Receipt} · {Money(shop, face)}"
			: " · no slip";
		return $"{line.Details} · {Money(shop, line.Amount)}{slip}";
	}

	private string Show(IShop shop, CommercialAdvanceRecord row, AdvanceBook book)
	{
		var due = new MudDateTime(book.Due, actor.Gameworld);
		var sb = new StringBuilder();
		sb.AppendLine($"Advance #{row.Id} · {shop.Name} · {book.Employee} · {book.State}");
		sb.AppendLine($"{book.Purpose} · {Money(shop, book.Amount)} due {due.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short)}");
		if (!row.Closed && Clock(shop) >= due) sb.AppendLine("Past the agreed date.".ColourError());
		if (book.State is "Offered" or "Cancelled") return sb.ToString();
		for (var i = 0; i < book.Lines.Count; i++)
		{
			var line = book.Lines[i];
			if (!line.Removed || line.Concealment == 0)
				sb.AppendLine($"{i + 1}. {Detail(shop, line)}");
		}
		sb.AppendLine($"Returned {Money(shop, book.Returned)}" +
			(book.Closed ? "" : book.Difference < 0 ? $" · overstated by {Money(shop, -book.Difference)}" : $" · to explain {Money(shop, book.Difference)}"));
		if (DocumentaryRegistry.FinalOrder(actor.Gameworld, shop.EconomicZone.Id, row.Id) is { } order)
		{
			var outstanding = order.Due(book.Amount, book.Returned);
			sb.AppendLine(outstanding == 0 ? "Restitution paid in full." :
				$"Outstanding restitution {Money(shop, outstanding)} · use ADVANCE REPAY.");
		}
		if (book.Journal.LastOrDefault(x => x.Action == "Query") is { } query)
			sb.AppendLine($"Last query — {query.Note}");
		return sb.ToString();
	}

	private string History(AdvanceBook book, IShop shop, bool staff)
	{
		var sb = new StringBuilder();
		foreach (var entry in book.Journal.Where(x => staff || !x.Private))
		{
			var date = new MudDateTime(entry.Date, actor.Gameworld);
			var by = staff ? $" #{entry.Actor}" : "";
			sb.AppendLine($"{date.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short)} · {entry.Action}{by} {entry.Note}");
			if (entry.Version is { } line) sb.AppendLine($"{entry.Line}. {Detail(shop, line)}");
		}
		return sb.ToString();
	}

	private (bool Success, string Text) Change(FuturemudDatabaseContext db, IShop shop,
		CommercialAdvanceRecord row, AdvanceBook book, string verb, StringStack args, bool employee, bool manager, bool reviewer)
	{
		var date = Clock(shop).GetDateTimeString();
		(bool, string) Record(string action, string note, string reply)
		{
			book.Journal.Add(new(_id, date, action, note, Act: DocumentaryRegistry.Capture(actor, date, action, shop)));
			return (true, reply);
		}

		if (verb == "cancel" && book.State == "Offered" && (employee || manager))
		{
			book.State = "Cancelled";
			return Record("Cancelled", "", "Offer cancelled without moving any funds.");
		}
		if (verb == "assign" && manager)
		{
			var name = args.PopSpeech();
			var who = actor.TargetActor(name);
			if (name.EqualTo("none")) book.Auditor = 0;
			else if (who is null || !shop.IsEmployee(who) || CharacterInstanceIdentityComparer.IdentityId(who) == row.EmployeeId)
				return (false, "Choose a different employee here, or NONE.");
			else book.Auditor = CharacterInstanceIdentityComparer.IdentityId(who);
			return Record("Reviewer changed", name, "Updated the designated reviewer.");
		}
		if (verb == "audit" && reviewer && (book.Reviewing || book.State == "Accepted"))
		{
			var previous = book.Journal
				.Skip(book.Journal.FindLastIndex(x => x.Action == "Submitted") + 1)
				.LastOrDefault(x => x.Action == "Examination" && x.Actor == _id);
			if (previous is not null) return (false, previous.Note);
			var skill = CommercialChecks.Strength(actor, row.AuditTraitId, false);
			var observations = book.Examine(skill).ToList();
			for (var i = 0; i < book.Lines.Count; i++)
			{
				var item = book.Lines[i];
				if (!item.Removed || item.Concealment <= 0 || item.Concealment > skill || item.Supplier is not long supplier)
					continue;
				var note = $"Check line {i + 1} at {actor.Gameworld.Shops.Get(supplier)?.Name ?? "the former supplier"}.";
				observations.Add(note);
				if (!book.CanVerify(i + 1, item))
					book.Journal.Add(new(_id, date, "Discovered", note, item, i + 1));
			}
			if (observations.Count == 0) observations.Add("No obvious inconsistencies. This does not establish delivery.");
			var report = string.Join(Environment.NewLine, observations);
			return Record("Examination", report, report);
		}
		if (verb is "accept" or "query" && manager)
		{
			var reason = args.SafeRemainingArgument;
			if (!Valid(reason)) return (false, "Give a reason or reference, up to 200 characters.");
			if (!book.Decide(verb == "accept", row.EmployeeId, _id))
				return (false, "Only a balanced, submitted statement can be decided.");
			return verb == "accept"
				? Record("Accepted", reason, "Accepted. No further payment was made.")
				: Record("Query", reason, "Returned for correction. Earlier statements remain on file.");
		}
		if (!employee || !book.Editable) return (false, "You cannot do that on this account.");
		if (verb == "submit")
		{
			if (!book.Submit()) return (false, "The account must balance before submission.");
			for (var i = 0; i < book.Lines.Count; i++)
			{
				var submittedLine = book.Lines[i];
				// Preserve membership for later comparison, even for a slip removed before submission.
				book.Journal.Add(new(_id, date, "Statement", "", submittedLine, i + 1, Private: submittedLine.Removed));
			}
			return Record("Submitted", "", "Submitted for independent review.");
		}
		if (book.Lines.Count >= 50 && verb is "receipt" or "expense") return (false, "Fifty entries already recorded.");
		var index = book.Lines.Count;
		Expense line;
		if (verb == "receipt")
		{
			if (!long.TryParse(args.PopSpeech(), out var saleId) ||
			    Eligible(db, row, book).SingleOrDefault(x => x.Id == saleId) is not { } sale)
				return (false, "Choose an unused sale from ADVANCE PURCHASES for this account.");
			var goods = Goods(sale);
			var price = sale.PretaxValue + sale.Tax;
			db.CommercialCounterfoils.Add(new CommercialCounterfoil { AdvanceId = row.Id, SaleId = sale.Id,
				SupplierId = sale.ShopId, Amount = price, Description = goods });
			line = new(price, goods, sale.Id, sale.ShopId, goods, price);
		}
		else
		{
			if (verb is not ("expense" or "amend" or "void" or "alter" or "conceal" or "restore"))
				return (false, "See HELP ADVANCE for the available actions.");
			if (verb != "expense" && (!int.TryParse(args.PopSpeech(), out index) || --index < 0 || index >= book.Lines.Count))
				return (false, "Specify a line number from ADVANCE SHOW.");
			var old = index < book.Lines.Count ? book.Lines[index] : null;
			if (verb is "alter" or "conceal" && (Skill(row.AuditTraitId) <= 0 || !shop.IsEmployee(actor)))
				return (false, "Reworking the books requires current employment and training in accounts.");
			int Difficulty() => book.Journal.FirstOrDefault(x => x.Line == index + 1 && x.Actor == _id &&
				x.Version?.Concealment > 0)?.Version?.Concealment ?? CommercialChecks.Strength(actor, row.AuditTraitId, true);
			if (verb is "void" or "conceal")
			{
				if (old is null || old.Removed) return (false, "That entry is already withdrawn.");
				line = old with { Removed = true, Concealment = verb == "conceal" ? Difficulty() : 0 };
			}
			else if (verb == "restore")
			{
				if (old is null) return (false, "Specify the original entry.");
				line = old with { Removed = false, Concealment = 0 };
				if (old.Sale is long sale)
				{
					var original = db.CommercialCounterfoils.Single(x => x.AdvanceId == row.Id && x.SaleId == sale);
					line = line with { Amount = original.Amount, Face = original.Amount, Details = original.Description,
						Receipt = original.Description };
				}
			}
			else
			{
				if (!Price(shop, args.PopSpeech(), out var cost) || cost > book.Amount || !Valid(args.SafeRemainingArgument))
					return (false, "Give a positive amount within the advance and a description up to 200 characters.");
				var details = args.SafeRemainingArgument;
				if (old?.Removed == true) return (false, "Restore that entry first.");
				if (verb == "alter")
				{
					if (old?.Sale is null) return (false, "Choose an attached supplier slip.");
					line = old with { Amount = cost, Details = details, Face = cost, Receipt = details, Concealment = Difficulty() };
				}
				else line = old is null ? new(cost, details) : old with { Amount = cost, Details = details };
			}
		}
		if (index == book.Lines.Count) book.Lines.Add(line);
		else book.Lines[index] = line;
		book.Journal.Add(new(_id, date, verb, "", line, index + 1, true,
			DocumentaryRegistry.Capture(actor, date, "Bookkeeping", shop)));
		return (true, $"Recorded line {index + 1}. Check ADVANCE SHOW {row.Id} before submitting.");
	}
}
