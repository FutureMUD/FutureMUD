#nullable enable

using System.Text.Json;
using MudSharp.Models;

namespace MudSharp.Economy.Advances;

// Statements are representations. Only disbursement and repayment move money.
internal sealed record Expense(decimal Amount, string Details, long? Sale = null, long? Supplier = null,
	string? Receipt = null, decimal? Face = null, int Concealment = 0, bool Removed = false);

internal sealed record BookEntry(long Actor, string Date, string Action, string Note,
	Expense? Version = null, int Line = 0, bool Private = false,
	MudSharp.RPG.Law.DocumentaryAct? Act = null);

internal sealed class AdvanceBook
{
	public string Employee { get; init; } = "";
	public string Purpose { get; init; } = "";
	public decimal Amount { get; init; }
	public long Author { get; init; }
	public string Due { get; init; } = "";
	public long FirstSale { get; set; }
	public long Auditor { get; set; }
	public decimal Returned { get; set; }
	public string State { get; set; } = "Offered";
	public List<Expense> Lines { get; init; } = [];
	public List<BookEntry> Journal { get; init; } = [];

	[System.Text.Json.Serialization.JsonIgnore]
	public decimal Difference => Amount - Returned - Lines.Where(x => !x.Removed).Sum(x => x.Amount);

	internal bool Editable => State is "Open" or "Queried";
	internal bool Reviewing => State is "Submitted" or "Queried";
	internal bool Closed => State is "Accepted" or "Cancelled" or "Restored";
	internal static AdvanceBook Load(CommercialAdvanceRecord row) =>
		JsonSerializer.Deserialize<AdvanceBook>(row.Definition) ?? throw new InvalidOperationException("Unreadable advance.");

	internal void Save(CommercialAdvanceRecord row)
	{
		row.Definition = JsonSerializer.Serialize(this);
		row.Closed = Closed;
		row.Revision++;
	}

	internal bool CanReturn(decimal amount) => Editable && amount > 0 && amount <= Amount - Returned;

	internal bool CanRepay(decimal amount, bool ordered) =>
		(State == "Accepted" || ordered && (Editable || Reviewing)) && amount > 0M && amount <= Amount - Returned;

	internal bool Submit()
	{
		if (!Editable || Difference != 0) return false;
		State = "Submitted";
		return true;
	}

	internal bool Decide(bool accept, long employee, long reviewer)
	{
		if (reviewer == employee || State != "Submitted" || accept && Difference != 0) return false;
		State = accept ? "Accepted" : "Queried";
		return true;
	}

	internal static string Compare(Expense line, CommercialCounterfoil foil)
	{
		if (line.Sale != foil.SaleId || line.Supplier != foil.SupplierId)
			return "The reference does not match this counterfoil.";
		if (line.Face != foil.Amount || line.Receipt != foil.Description)
			return "The presented copy differs from the supplier's record.";
		if (line.Amount != foil.Amount)
			return "The declared amount differs from the supplier's record.";
		return "The slip and declared amount agree with the supplier's record. Delivery and purpose remain unverified.";
	}

	internal bool CanVerify(int index, Expense line) => !line.Removed ||
		Journal.Any(x => x.Action == "Discovered" && x.Line == index && x.Version == line);

	internal IEnumerable<string> Examine(double skill)
	{
		var seen = new HashSet<(decimal, string)>();
		for (var i = 0; i < Lines.Count; i++)
		{
			var line = Lines[i];
			var label = $"Line {i + 1}";
			if (line.Concealment > 0 && skill >= line.Concealment)
				yield return $"{label} shows signs of reworking. Seek another copy.";
			if (line.Removed) continue;
			if (line.Sale is null) yield return $"{label} has no supplier slip.";
			else if (line.Amount != line.Face) yield return $"{label} disagrees with the amount on the slip.";
			if (skill >= 15 && !seen.Add((line.Amount, line.Details.Trim().ToUpperInvariant())))
				yield return $"{label} resembles another entry. Check for a second delivery.";
			if (skill >= 25 && line.Receipt is not null && !line.Details.EqualTo(line.Receipt))
				yield return $"{label} describes the expense differently from its slip.";
		}
	}
}
