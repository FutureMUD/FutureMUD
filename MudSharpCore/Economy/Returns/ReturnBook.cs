#nullable enable

using System.Text.Json;
using System.Text.Json.Serialization;
using MudSharp.Models;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Returns;

internal sealed record CheckoutEvidence(string Goods, bool? Taxable)
{
	internal static string Capture(string? goods, decimal tax, bool? taxable) =>
		JsonSerializer.Serialize(new CheckoutEvidence(goods ?? "Goods", tax != 0M ? true : taxable));

	internal static Receipt Freeze(ShopTransactionRecord sale)
	{
		var evidence = JsonSerializer.Deserialize<CheckoutEvidence>(sale.SalesTaxEvidence!) ??
		               throw new InvalidOperationException("Missing checkout evidence.");
		return new Receipt(sale.Id, evidence.Goods, sale.PretaxValue, sale.Tax, evidence.Taxable,
			sale.TransactionType == (int)ShopTransactionType.Refund);
	}
}

internal sealed record Receipt(long Sale, string Goods, decimal Net, decimal Tax, bool? Taxable, bool Refund);
internal sealed record PresentedCopy(long Sale, string Goods, decimal Total);
internal sealed record Allowance(decimal Tax, string Reason);
internal sealed record TaxNote(long Actor, string Name, string Date, string Event, string Detail,
	bool Private = false, long? Sale = null, MudSharp.RPG.Law.DocumentaryAct? Act = null, int Version = 0);
internal sealed record Filing(TaxSchedule Schedule, TaxNote Signature, TaxNote Lodgement);
internal sealed record Examination(long Actor, int Filing, int Strength, string Report);

internal sealed class TaxSchedule
{
	public List<long> Omitted { get; init; } = [];
	public List<long> Exempt { get; init; } = [];
	public List<Allowance> Allowances { get; init; } = [];
	public Dictionary<long, PresentedCopy> Copies { get; init; } = [];
	public Dictionary<long, int> Traces { get; init; } = [];
	public TaxNote? Prepared { get; set; }
	public TaxNote? Signed { get; set; }
	public long? Contract { get; set; }

	internal TaxSchedule Copy() => JsonSerializer.Deserialize<TaxSchedule>(JsonSerializer.Serialize(this))!;

	internal IEnumerable<Receipt> Presented(IEnumerable<Receipt> books)
	{
		var omitted = Omitted.ToHashSet();
		var exempt = Exempt.ToHashSet();
		foreach (var line in books)
		{
			if (omitted.Contains(line.Sale)) continue;
			yield return exempt.Contains(line.Sale) ? line with { Taxable = false, Tax = 0M } : line;
		}
	}

	internal TaxTotals Totals(IReadOnlyList<Receipt> books)
	{
		var lines = Presented(books).ToList();
		var sales = lines.Where(x => !x.Refund).ToList();
		var tax = lines.Sum(x => x.Tax);
		var allowances = Allowances.Sum(x => x.Tax);
		// Only a recorded net refund can generate a negative return.
		var due = Math.Max(Math.Min(books.Sum(x => x.Tax), 0M), tax - allowances);
		return new TaxTotals(sales.Sum(x => x.Net), sales.Where(x => x.Taxable == true).Sum(x => x.Net),
			sales.Where(x => x.Taxable == false).Sum(x => x.Net), -lines.Where(x => x.Refund).Sum(x => x.Net),
			tax, allowances, due);
	}
}

internal sealed record TaxTotals(decimal Sales, decimal Taxable, decimal Exempt, decimal Refunds, decimal Tax,
	decimal Allowances, decimal Due)
{
	internal decimal Unclassified => Sales - Taxable - Exempt;
}

internal sealed class ReturnBook
{
	public string Start { get; init; } = "";
	public string End { get; init; } = "";
	public string FileBy { get; init; } = "";
	public string PayBy { get; init; } = "";
	public string ReviewUntil { get; init; } = "";
	public long Skill { get; init; }
	public bool SeniorReview { get; init; }
	public List<Receipt> Books { get; init; } = [];
	public List<Filing> Filings { get; init; } = [];
	public TaxSchedule? Draft { get; set; } = new();
	public List<TaxNote> Journal { get; init; } = [];
	public Dictionary<long, int> Concealment { get; init; } = [];
	public List<Examination> Examinations { get; init; } = [];
	public int InspectedVersion { get; set; }
	public bool Disclosed { get; set; }
	public bool Queried { get; set; }
	public bool Decided { get; set; }
	public bool PendingDecision { get; set; }
	public decimal Assessment { get; set; }
	public TaxSettlement Settlement { get; set; }

	[JsonIgnore] internal Filing? Latest => Filings.LastOrDefault();
	internal static ReturnBook Load(SalesTaxReturn row) => JsonSerializer.Deserialize<ReturnBook>(row.Definition) ??
		throw new InvalidOperationException("Cannot read this return.");

	internal void Save(SalesTaxReturn row)
	{
		row.Definition = JsonSerializer.Serialize(this);
		row.Filed = Latest is not null;
		row.Assessment = Assessment;
		row.Revision++;
	}

	internal void FileStanding(string date, bool late)
	{
		if (Latest is not null) throw new InvalidOperationException("Already filed.");
		var note = new TaxNote(0, "Revenue office", date, late ? "Default assessment" : "Standing return", "");
		Draft = new TaxSchedule { Prepared = note, Signed = note };
		Lodge(note, false);
	}

	internal void Lodge(TaxNote note, bool pending)
	{
		if (Draft?.Signed is null) throw new InvalidOperationException("Missing signature.");
		Filings.Add(new(Draft, Draft.Signed, note));
		if (!pending) Assessment = Draft.Totals(Books).Due;
		PendingDecision = pending;
		Draft = null;
		Queried = false;
		Journal.Add(note);
	}

	internal void Decide(decimal amount, TaxNote note)
	{
		Assessment = amount;
		Decided = true;
		PendingDecision = false;
		Queried = false;
		Draft = null;
		Journal.Add(note);
	}

	internal static ReturnBook Create(SalesTaxOffice office, FilingPolicy policy, MudDateTime start, MudDateTime end,
		List<Receipt> books)
	{
		var result = new ReturnBook
		{
			Start = start.GetDateTimeString(),
			End = end.GetDateTimeString(),
			FileBy = (end + MudTimeSpan.FromDays(office.FilingDays)).GetDateTimeString(),
			PayBy = (end + MudTimeSpan.FromDays(office.PaymentDays)).GetDateTimeString(),
			ReviewUntil = (end + MudTimeSpan.FromMonths(office.ReviewMonths)).GetDateTimeString(),
			Skill = office.Skill,
			SeniorReview = policy.SeniorReview,
			Books = books
		};
		if (policy.Mode is "standing" or "off") result.FileStanding(result.End, false);
		if (policy.Mode == "next") policy.Mode = "standing";
		return result;
	}
}
