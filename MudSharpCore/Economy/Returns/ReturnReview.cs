#nullable enable

using MudSharp.Models;

namespace MudSharp.Economy.Returns;

internal static class ReturnReview
{
	internal static string Examine(ReturnBook book, int strength, TaxTotals? prior)
	{
		var schedule = book.Latest!.Schedule;
		var totals = schedule.Totals(book.Books);
		var observations = new List<string>();
		if (schedule.Allowances.Count > 0)
			observations.Add("Ask for repayment records supporting the claimed allowances.");
		if (strength >= 20 && prior is { Sales: > 0M })
		{
			if (totals.Sales < prior.Sales / 2M)
				observations.Add("Receipts have more than halved since the last filing. Ask about changes in trade.");
			if (totals.Sales > 0M && totals.Exempt / totals.Sales > prior.Exempt / prior.Sales + 0.2M)
				observations.Add("The share of exempt sales has risen sharply. Check the classifications.");
		}
		if (strength >= 15 && schedule.Presented(book.Books).Any(x =>
		    schedule.Copies.TryGetValue(x.Sale, out var copy) && copy.Total != x.Net + x.Tax))
			observations.Add("A supporting copy does not add up to the scheduled amount.");
		if (schedule.Traces.Any(x => x.Value > 0 && x.Value <= strength))
			observations.Add("The schedule shows signs of reworking. Seek the original books or independent receipts.");
		return observations.Count > 0 ? string.Join(Environment.NewLine, observations) :
			"No obvious irregularities. A desk examination cannot establish completeness.";
	}

	internal static string Inspect(ReturnBook book) => Inspect(book, book.Latest!.Schedule);

	internal static string Inspect(ReturnBook book, TaxSchedule schedule)
	{
		var claims = schedule.Presented(book.Books).ToDictionary(x => x.Sale);
		var findings = new List<string>();
		foreach (var line in book.Books)
		{
			if (!claims.TryGetValue(line.Sale, out var claim))
				findings.Add($"Sale #{line.Sale} ({line.Goods}) is missing from the schedule.");
			else if (claim.Tax != line.Tax)
				findings.Add($"Sale #{line.Sale} ({line.Goods}) was taxed at checkout but claimed exempt.");
			if (schedule.Copies.TryGetValue(line.Sale, out var copy) &&
			    (copy.Goods != line.Goods || copy.Total != line.Net + line.Tax))
				findings.Add($"The supporting copy of sale #{line.Sale} differs from the shop record.");
		}
		if (schedule.Allowances.Count > 0)
			findings.Add("The additional allowances require separate evidence beyond the posted refunds.");
		return findings.Count > 0 ? string.Join(Environment.NewLine, findings) :
			"The schedule agrees with the recorded sales and refunds.";
	}

	internal static string Compare(ReturnBook book, CommercialCounterfoil foil)
	{
		var schedule = book.Latest!.Schedule;
		var claim = schedule.Presented(book.Books).FirstOrDefault(x => x.Sale == foil.SaleId);
		if (claim is null) return "The sale is absent from the submitted schedule.";
		if (schedule.Copies.TryGetValue(foil.SaleId, out var copy) &&
		    (copy.Total != foil.Amount || copy.Goods != foil.Description))
			return "The presented copy differs from the purchaser's counterfoil.";
		if (claim.Net + claim.Tax != foil.Amount || claim.Goods != foil.Description)
			return "The scheduled sale differs from the purchaser's counterfoil.";
		return "The sale and total agree. This alone does not establish its tax classification.";
	}
}
