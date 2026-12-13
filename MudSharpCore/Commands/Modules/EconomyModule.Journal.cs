#nullable enable

using MudSharp.Economy;
using MudSharp.Economy.Currency;

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private static void EconomyIssuance(ICharacter actor, StringStack command)
	{
		var days = 7;
		long? zone = null, reference = null, before = null;
		string? referenceType = null;
		var details = false;
		while (!command.IsFinished)
		{
			var field = command.PopForSwitch();
			switch (field)
			{
				case "days" when int.TryParse(command.PopSpeech(), out var count) && count is >= 1 and <= 365:
					days = count;
					break;
				case "zone" when !command.IsFinished:
					if (!TryResolveAnalyticsZone(actor, command.PopSpeech(), true, out zone, true)) return;
					break;
				case "account" or "prog" when reference is null && long.TryParse(command.PopSpeech(), out var id) && id > 0:
					referenceType = field == "account" ? "Account" : "FutureProg";
					reference = id;
					break;
				case "details":
					details = true;
					break;
				case "before" when long.TryParse(command.PopSpeech(), out var cursor) && cursor > 0:
					details = true;
					before = cursor;
					break;
				default:
					actor.Send("Use economy issuance [days <1-365>] [zone <zone>] [account <id>|prog <id>] [details [before <row-id>]].");
					return;
			}
		}

		var report = actor.Gameworld.EconomyAnalytics.GetIssuance(DateTime.UtcNow.AddDays(-days), zone, referenceType, reference, details, before);
		actor.Send($"Saved currency issuance and retirement over {days} real days. Coverage began {report.CoverageStartUtc?.ToString("u") ?? "at deployment"}. Includes staff, FutureProg, junk and virtual shopper funding.");
		if (report.IncompleteBucketCoverage) actor.Send("Part of the requested range falls inside a compacted day or month. Totals include only complete buckets and available receipts.");
		if (report.AttributionUnavailable) actor.Send("Older monthly totals no longer identify the issuing account or prog. This filtered report covers the attributed history still available.");
		if (details)
		{
			ShowJournal(actor, report.Entries, report.NextBefore);
			return;
		}
		if (report.Totals.Count == 0) { actor.Send("There are no matching records."); return; }
		foreach (var row in report.Totals.OrderBy(x => x.CurrencyId))
		{
			var currency = actor.Gameworld.Currencies.Get(row.CurrencyId);
			string Money(decimal amount) => currency?.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal) ?? amount.ToString(actor);
			actor.Send($"{currency?.Name ?? $"Currency #{row.CurrencyId}"}: issued {Money(row.Issued)}, retired {Money(row.Retired)}, net {Money(row.Issued - row.Retired)} ({row.Entries.ToString("N0", actor)} entries).");
		}
	}

	private static void EconomyJournal(ICharacter actor, StringStack command)
	{
		long? zone = null, before = null;
		while (!command.IsFinished)
		{
			switch (command.PopForSwitch())
			{
				case "zone" when !command.IsFinished:
					if (!TryResolveAnalyticsZone(actor, command.PopSpeech(), true, out zone)) return;
					break;
				case "before" when long.TryParse(command.PopSpeech(), out var id) && id > 0:
					before = id;
					break;
				default:
					actor.Send("Use economy journal [zone <zone>] [before <row-id>].");
					return;
			}
		}
		var page = actor.Gameworld.EconomyAnalytics.BrowseJournal(DateTime.UtcNow.AddDays(-7), zone, before);
		ShowJournalPage(actor, page);
	}

	private static void EconomySettlement(ICharacter actor, StringStack command)
	{
		var type = command.PopSpeech();
		long? before = null;
		const string usage = "Use economy settlement <reference type> <id> [before <row-id>].";
		if (string.IsNullOrWhiteSpace(type) || !long.TryParse(command.PopSpeech(), out var id) || id <= 0)
		{
			actor.Send(usage);
			return;
		}

		if (!command.IsFinished)
		{
			if (command.PopForSwitch() != "before" || !long.TryParse(command.PopSpeech(), out var cursor) ||
			    cursor <= 0 || !command.IsFinished)
			{
				actor.Send(usage);
				return;
			}

			before = cursor;
		}

		var page = actor.Gameworld.EconomyAnalytics.GetSettlement(type, id, before);
		ShowJournalPage(actor, page);
	}

	private static void ShowJournalPage(ICharacter actor, IReadOnlyList<EconomicJournalLine> page)
	{
		const int size = MudSharp.Economy.Analytics.EconomyAnalyticsService.JournalPageSize;
		ShowJournal(actor, page.Take(size), page.Count > size ? page[size - 1].Id : null);
	}

	private static void ShowJournal(ICharacter actor, IEnumerable<EconomicJournalLine> rows, long? next)
	{
		string Party(string? type, long? id)
		{
			if (!id.HasValue) return "—";
			var name = type switch
			{
				"Account" => actor.Gameworld.Accounts.Get(id.Value)?.Name,
				"FutureProg" => actor.Gameworld.FutureProgs.Get(id.Value)?.Name,
				"Shopper" => actor.Gameworld.Shoppers.Get(id.Value)?.Name,
				_ => null
			};
			return $"{type} #{id}{(name is null ? "" : $" ({name})")}";
		}
		var output = new StringBuilder();
		foreach (var row in rows)
		{
			var currency = actor.Gameworld.Currencies.Get(row.CurrencyId);
			var value = currency?.Describe(row.Amount, CurrencyDescriptionPatternType.ShortDecimal) ?? row.Amount.ToString(actor);
			var flow = row.Classification.HasFlag(EconomicVolumeClassification.Source) ? " issued" :
				row.Classification.HasFlag(EconomicVolumeClassification.Sink) ? " retired" : "";
			output.AppendLine($"#{row.Id} {row.TimeUtc:u} {row.Operation.DescribeEnum()}{flow} {currency?.Name ?? $"#{row.CurrencyId}"} {value} | zone {row.ZoneId?.ToString() ?? "unknown"} | {Party(row.SourceType, row.SourceId)} → {Party(row.DestinationType, row.DestinationId)} | {Party(row.ReferenceType, row.ReferenceId)} {row.Description}");
		}
		if (output.Length == 0) output.AppendLine("There are no matching detailed receipts on this page. Older movements may be available as totals in economy history.");
		if (next.HasValue) output.AppendLine($"For the next page repeat the command with before {next.Value}.");
		actor.Send(output.ToString());
	}
}
