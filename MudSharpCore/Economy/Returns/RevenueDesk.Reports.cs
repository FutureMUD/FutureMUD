#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Models;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp.Economy.Returns;

internal sealed partial class RevenueDesk
{
	private string List(EconomicZone zone, IShop? shop, bool overdue)
	{
		zone.FileOverdueReturns();
		var office = zone.RevenueOffice!;
		var sb = new StringBuilder();
		sb.AppendLine($"{zone.Name.ColourName()} · lodge at {FilingRoom(office)}");
		if (shop is not null)
		{
			var policy = office.Shops[shop.Id];
			var next = zone.CurrentFinancialPeriod.FinancialPeriodEndMUD.ToString(CalendarDisplayMode.Short, TimeDisplayTypes.Short);
			sb.AppendLine($"{shop.Name.ColourName()} · {policy.Mode.ColourName()} · next close {next}");
			sb.AppendLine($"Current net tax balance {Money(shop, zone.OutstandingTaxesForShop(shop))}");
			if (shop.IsProprietor(actor))
				foreach (var (employee, grant) in policy.Grants)
					sb.AppendLine($"Employee #{employee} · contract #{grant.Contract} · {grant.Role.ColourName()}");
		}

		var now = Now(zone);
		var overdueShops = office.Instalments
			.Where(x => now >= new MudDateTime(x.Due, actor.Gameworld)).Select(x => x.Shop).Distinct().ToList();
		using (new FMDB())
		{
			var query = FMDB.Context.SalesTaxReturns.AsNoTracking().Where(x => x.EconomicZoneId == zone.Id);
			if (shop is not null) query = query.Where(x => x.ShopId == shop.Id);
			if (overdue) query = query.Where(x => !x.Filed || overdueShops.Contains(x.ShopId));
			var rows = query.OrderByDescending(x => x.Id);
			var count = 0;
			foreach (var row in (overdue ? rows.AsEnumerable() : rows.Take(50)))
			{
				if (actor.Gameworld.Shops.Get(row.ShopId) is not { } business) continue;
				var book = ReturnBook.Load(row);
				var owing = office.Outstanding(row.ShopId, row.FinancialPeriodId);
				var late = !row.Filed && now >= new MudDateTime(book.FileBy, actor.Gameworld) ||
				           owing > 0M && now >= new MudDateTime(book.PayBy, actor.Gameworld);
				if (overdue && !late) continue;
				var amount = row.Filed ? $" · outstanding {Money(business, owing)}" : $" · file by {Date(book.FileBy)}";
				sb.AppendLine($"#{row.Id} {business.Name} · {Date(book.End)} · {Status(book)}{amount}{(late ? " · overdue".ColourError() : "")}");
				count++;
			}
			if (count == 0) sb.AppendLine(overdue ? "No overdue balances." : "No periods on file yet.");
		}
		return sb.ToString();
	}

	private static string Status(ReturnBook book) => book switch
	{
		{ Latest: null } => "Unfiled",
		{ Queried: true } => "Queried",
		{ PendingDecision: true } => "Correction awaiting review",
		{ Decided: true } => "Assessed",
		_ => book.Latest.Lodgement.Event
	};

	private static string Totals(IShop shop, TaxTotals totals) =>
		$"Receipts {Money(shop, totals.Sales)} · taxable {Money(shop, totals.Taxable)} · exempt {Money(shop, totals.Exempt)}" +
		(totals.Unclassified == 0 ? "" : $" · unclassified {Money(shop, totals.Unclassified)}") +
		$" · refunds {Money(shop, totals.Refunds)}\nNet tax collected {Money(shop, totals.Tax)} · allowances {Money(shop, totals.Allowances)} · declared duty {Money(shop, totals.Due)}";

	private static string Settlement(IShop shop, SalesTaxReturn row, ReturnBook book)
	{
		var office = ((EconomicZone)shop.EconomicZone).RevenueOffice!;
		var totals = book.Settlement + office.Pending(shop.Id, row.FinancialPeriodId);
		return $"Payments {Money(shop, totals.Paid)} · credits applied {Money(shop, totals.Offset)}" +
		       $" · forgiven {Money(shop, totals.Forgiven)} · credits issued {Money(shop, totals.Credited)}";
	}

	private string Show(IShop shop, SalesTaxReturn row, ReturnBook book, bool civic)
	{
		var zone = (EconomicZone)shop.EconomicZone;
		var sb = new StringBuilder();
		sb.AppendLine($"Return #{row.Id} · {shop.Name.ColourName()} · {Status(book).ColourName()}");
		sb.AppendLine($"{Date(book.Start)} – {Date(book.End)} · file by {Date(book.FileBy)}");
		sb.AppendLine($"Pay by {Date(book.PayBy)} · review until {Date(book.ReviewUntil)}");
		if (book.SeniorReview) sb.AppendLine("A senior officer must decide this return.");
		if (book.Latest is { } filed)
		{
			sb.AppendLine($"Version {book.Filings.Count} · prepared by {filed.Schedule.Prepared?.Name} · signed by {filed.Signature.Name} · lodged by {filed.Lodgement.Name}");
			sb.AppendLine(Totals(shop, filed.Schedule.Totals(book.Books)));
			sb.AppendLine(Settlement(shop, row, book));
			sb.AppendLine($"Assessment {Money(shop, row.Assessment)} · outstanding {Money(shop, zone.RevenueOffice!.Outstanding(shop.Id, row.FinancialPeriodId))}");
		}
		if (!civic)
		{
			sb.AppendLine("Original books");
			sb.AppendLine(Totals(shop, new TaxSchedule().Totals(book.Books)));
			if (book.Draft is { } draft)
			{
				sb.AppendLine($"Draft · prepared by {draft.Prepared?.Name ?? "nobody"} · signed by {draft.Signed?.Name ?? "nobody"}");
				sb.AppendLine(Totals(shop, draft.Totals(book.Books)));
			}
		}
		if (book.Journal.LastOrDefault(x => x.Event is "Query" or "Request for books") is { } query)
			sb.AppendLine($"Last request from {query.Name} · {query.Detail}");
		if (book.Disclosed) sb.AppendLine("The business has allowed inspection.");
		return sb.ToString();
	}

	private string History(IShop shop, SalesTaxReturn row, ReturnBook book, bool civic)
	{
		var sb = new StringBuilder();
		for (var i = 0; i < book.Filings.Count; i++)
		{
			var filing = book.Filings[i];
			sb.AppendLine($"Version {i + 1} · prepared by {filing.Schedule.Prepared?.Name} · signed by {filing.Signature.Name} · lodged by {filing.Lodgement.Name} · {Date(filing.Lodgement.Date)}");
			sb.AppendLine(Totals(shop, filing.Schedule.Totals(book.Books)));
		}
		if (book.Latest is not null) sb.AppendLine(Settlement(shop, row, book));
		foreach (var note in book.Journal.Where(x => Staff || !x.Private))
		{
			var identity = Staff ? $" #{note.Actor}" : "";
			var sale = note.Sale is long id ? $" sale #{id}" : "";
			sb.AppendLine($"{Date(note.Date)} · {note.Name}{identity} · {note.Event}{sale} {note.Detail}");
		}
		if (civic || Staff)
			foreach (var test in book.Examinations)
				sb.AppendLine($"Examination of version {test.Filing} · {test.Report}");
		return sb.Length == 0 ? "No submissions yet." : sb.ToString();
	}

	private string Schedule(IShop shop, ReturnBook book, bool original, bool civic, StringStack args)
	{
		const int pageSize = 25;
		var page = 1;
		if (!args.IsFinished && (!int.TryParse(args.PopSpeech(), out page) || page is < 1 or > 1_000_000))
			return "Choose a positive page number.";
		var schedule = original ? new TaxSchedule() : civic ? book.Latest?.Schedule : book.Draft ?? book.Latest?.Schedule;
		if (!args.IsFinished && !original)
		{
			if (!int.TryParse(args.PopSpeech(), out var version) || version < 1 || version > book.Filings.Count)
				return "Give a page followed by a lodged version number.";
			schedule = book.Filings[version - 1].Schedule;
		}
		if (schedule is null) return "Nothing has been lodged.";
		var sb = new StringBuilder();
		var presented = schedule.Presented(book.Books).ToList();
		sb.AppendLine($"{(original ? "Books" : "Schedule")} · page {page} of {Math.Max(1, (presented.Count + pageSize - 1) / pageSize)}");
		foreach (var item in presented.Skip((page - 1) * pageSize).Take(pageSize))
		{
			var kind = item.Refund ? "refund" : item.Taxable switch { true => "taxable", false => "exempt", _ => "unclassified" };
			sb.AppendLine($"#{item.Sale} {kind} · {item.Goods} · net {Money(shop, item.Net)} · duty {Money(shop, item.Tax)}");
			if (schedule.Copies.TryGetValue(item.Sale, out var copy))
				sb.AppendLine($"  Supporting copy · {copy.Goods} · {Money(shop, copy.Total)}");
		}
		for (var i = 0; i < schedule.Allowances.Count; i++)
			sb.AppendLine($"Allowance {i + 1} · {Money(shop, schedule.Allowances[i].Tax)} · {schedule.Allowances[i].Reason}");
		return sb.ToString();
	}
}
