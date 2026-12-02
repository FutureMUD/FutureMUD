#nullable enable

using System.Globalization;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Framework;

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private static void EconomySearch(ICharacter actor, StringStack command)
	{
		if (!TryPopSubject(actor, command, out var subject)) return;
		var archives = false;
		if (!command.IsFinished && command.PeekSpeech().EqualTo("archives"))
		{
			command.PopSpeech();
			archives = true;
		}

		EconomicSearchSubject? with = null;
		DateTime? from = null;
		DateTime? to = null;
		EconomicSearchLedger? ledger = null;
		long? currencyId = null;
		decimal? minimum = null;
		decimal? maximum = null;
		EconomicSearchGroup? group = null;
		EconomicSearchCursor? before = null;
		while (!command.IsFinished)
		{
			var option = command.PopForSwitch();
			switch (option)
			{
				case "with":
					if (archives || with.HasValue || !TryPopSubject(actor, command, out var parsedWith)) return;
					with = parsedWith;
					break;
				case "from":
					if (from.HasValue || !TryPopUtcDay(actor, command, "from", out var parsedFrom)) return;
					from = parsedFrom;
					break;
				case "to":
					if (to.HasValue || !TryPopUtcDay(actor, command, "to", out var parsedTo)) return;
					to = parsedTo;
					break;
				case "ledger":
					if (ledger.HasValue || command.IsFinished || !TryParseSearchLedger(command.PopSpeech(), out var parsedLedger))
					{
						actor.OutputHandler.Send("Choose one ledger: journal, bank, shop, or virtual.".ColourError());
						return;
					}
					ledger = parsedLedger;
					break;
				case "currency":
					if (currencyId.HasValue || command.IsFinished || !TryResolveAnalyticsCurrency(actor, command.PopSpeech(), out currencyId)) return;
					break;
				case "min":
					if (archives || minimum.HasValue || !TryPopAmount(actor, command, "minimum", out var parsedMinimum)) return;
					minimum = parsedMinimum;
					break;
				case "max":
					if (archives || maximum.HasValue || !TryPopAmount(actor, command, "maximum", out var parsedMaximum)) return;
					maximum = parsedMaximum;
					break;
				case "by":
					if (archives || group.HasValue || command.IsFinished || !TryParseSearchGroup(command.PopSpeech(), out var parsedGroup))
					{
						actor.OutputHandler.Send("Choose a grouping of ledger, activity, day, or month.".ColourError());
						return;
					}
					group = parsedGroup;
					break;
				case "before":
					if (archives || before.HasValue || command.IsFinished ||
					    !EconomicSearchCursor.TryParse(command.PopSpeech(), out before))
					{
						actor.OutputHandler.Send("Use before <cursor returned by the previous search page>.".ColourError());
						return;
					}
					break;
				default:
					actor.OutputHandler.Send($"Unknown search option {option.ColourCommand()}. Use #3help economy#0 for syntax.");
					return;
			}
		}

		var end = to ?? DateTime.UtcNow.Date.AddDays(1);
		var start = from ?? (to.HasValue ? end.AddDays(archives ? -365 : -30) : end.AddDays(-30));
		if (start >= end)
		{
			actor.OutputHandler.Send("The UTC start day must be earlier than the exclusive end day.".ColourError());
			return;
		}
		if (archives)
		{
			if (minimum.HasValue || maximum.HasValue || group.HasValue || before.HasValue)
			{
				actor.OutputHandler.Send("Archive searches support date, ledger, and currency filters only; use detailed search for amount filters, grouping, or paging.");
				return;
			}
			if (end > DateTime.UtcNow.Date.AddDays(1) || start < end.AddYears(-20))
			{
				actor.OutputHandler.Send("Archive searches cover at most 20 years and cannot include future UTC days.".ColourError());
				return;
			}
			var report = actor.Gameworld.EconomyAnalytics.SearchTransactionArchives(
				new EconomicSearchRequest(subject, start, end, Ledger: ledger, CurrencyId: currencyId));
			SendArchiveReport(actor, report, start, end);
			return;
		}

		if ((end - start).TotalDays > 366.0 || end > DateTime.UtcNow.Date.AddDays(1))
		{
			actor.OutputHandler.Send("Detailed searches cover at most 366 UTC days and cannot include future days. Use archives for older history.".ColourError());
			return;
		}
		if (minimum < 0.0M || maximum < 0.0M || (minimum.HasValue && maximum.HasValue && minimum > maximum))
		{
			actor.OutputHandler.Send("Amounts must be non-negative and the minimum cannot exceed the maximum.".ColourError());
			return;
		}
		var detailed = actor.Gameworld.EconomyAnalytics.SearchTransactions(new EconomicSearchRequest(
			subject, start, end, with, ledger, currencyId, minimum, maximum, group, before));
		SendDetailedReport(actor, detailed, start, end, subject, with, group);
	}

	private static bool TryPopSubject(ICharacter actor, StringStack command, out EconomicSearchSubject subject)
	{
		subject = null!;
		if (command.IsFinished)
		{
			actor.OutputHandler.Send("Supply a reference type and positive ID, such as character 42, clan 7, or FutureProg 12.".ColourError());
			return false;
		}
		var type = command.PopSpeech();
		if (command.IsFinished || !long.TryParse(command.PopSpeech(), NumberStyles.None, CultureInfo.InvariantCulture, out var id) || id <= 0)
		{
			actor.OutputHandler.Send("Reference IDs must be positive integers. Historical searches do not require the referenced item to still exist.".ColourError());
			return false;
		}
		type = type.ToLowerInvariant() switch
		{
			"character" or "person" or "icharacter" => "Character",
			"clan" or "iclan" => "Clan",
			"account" or "iaccount" => "Account",
			"prog" or "futureprog" or "ifutureprog" => "FutureProg",
			"shop" or "ishop" => "Shop",
			"bankaccount" or "ibankaccount" => "BankAccount",
			"bank" or "banking" => "Bank",
			"item" or "gameitem" or "igameitem" => "GameItem",
			"room" or "iroom" => "Room",
			_ => type
		};
		subject = new EconomicSearchSubject(type, id);
		return true;
	}

	private static bool TryPopUtcDay(ICharacter actor, StringStack command, string option, out DateTime value)
	{
		if (!command.IsFinished && DateTime.TryParseExact(command.PopSpeech(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
			DateTimeStyles.None, out value))
		{
			value = DateTime.SpecifyKind(value.Date, DateTimeKind.Utc);
			return true;
		}
		value = default;
		actor.OutputHandler.Send($"{option} must be a UTC calendar day in yyyy-MM-dd format.".ColourError());
		return false;
	}

	private static bool TryPopAmount(ICharacter actor, StringStack command, string label, out decimal amount)
	{
		if (!command.IsFinished && decimal.TryParse(command.PopSpeech(), NumberStyles.Number, CultureInfo.InvariantCulture, out amount) && amount >= 0.0M)
		{
			return true;
		}
		amount = 0.0M;
		actor.OutputHandler.Send($"The {label} must be a non-negative decimal amount using a period as the decimal separator.".ColourError());
		return false;
	}

	private static bool TryParseSearchLedger(string value, out EconomicSearchLedger ledger)
	{
		ledger = value.ToLowerInvariant() switch
		{
			"journal" => EconomicSearchLedger.Journal,
			"bank" => EconomicSearchLedger.Bank,
			"shop" => EconomicSearchLedger.Shop,
			"virtual" => EconomicSearchLedger.Virtual,
			_ => (EconomicSearchLedger)(-1)
		};
		return Enum.IsDefined(ledger);
	}

	private static bool TryParseSearchGroup(string value, out EconomicSearchGroup group)
	{
		group = value.ToLowerInvariant() switch
		{
			"ledger" => EconomicSearchGroup.Ledger,
			"activity" => EconomicSearchGroup.Activity,
			"day" => EconomicSearchGroup.Day,
			"month" => EconomicSearchGroup.Month,
			_ => (EconomicSearchGroup)(-1)
		};
		return Enum.IsDefined(group);
	}

	private static void SendDetailedReport(ICharacter actor, EconomicSearchReport report, DateTime start, DateTime end,
		EconomicSearchSubject subject, EconomicSearchSubject? with, EconomicSearchGroup? group)
	{
		var sb = new StringBuilder();
		sb.AppendLine($"Economic transactions: {DescribeSearchSubject(subject)}{(with is null ? string.Empty : $" with {DescribeSearchSubject(with)}")}".ColourName());
		sb.AppendLine($"UTC interval: {start:yyyy-MM-dd} through {end.AddDays(-1):yyyy-MM-dd} (exclusive end {end:yyyy-MM-dd})");
		if (report.Receipts.Count == 0) sb.AppendLine("No matching transaction receipts were found.");
		else
		{
			var rows = report.Receipts.Select(x => new[]
			{
				x.TimeUtc.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
				$"{x.Ledger.ToString().ToLowerInvariant()}:{x.Id.ToString(CultureInfo.InvariantCulture)}",
				AnalyticsCurrencyName(actor, x.CurrencyId ?? 0), x.Activity,
				DescribeNativeValue(actor, x.CurrencyId ?? 0, x.Amount),
				DescribeNativeValue(actor, x.CurrencyId ?? 0, x.Tax), x.Parties, x.Description
			});
			sb.AppendLine(StringUtilities.GetTextTable(rows, new[] { "UTC", "Receipt", "Currency", "Activity", "Amount", "Tax", "Parties", "Details" },
				actor.LineFormatLength, colour: Telnet.Yellow, unicodeTable: actor.Account.UseUnicode));
		}
		if (report.Totals.Count > 0)
		{
			sb.AppendLine(group.HasValue ? $"Totals by {group.Value.ToString().ToLowerInvariant()} (kept separate by ledger and currency):" : "Totals by ledger and currency:");
			var rows = report.Totals.Select(x => new[]
			{
				x.Ledger.ToString().ToLowerInvariant(), AnalyticsCurrencyName(actor, x.CurrencyId ?? 0),
				x.BucketUtc?.ToString(group == EconomicSearchGroup.Month ? "yyyy-MM" : "yyyy-MM-dd", CultureInfo.InvariantCulture) ?? x.Activity,
				x.Activity, x.Count.ToString("N0", actor),
				DescribeNativeValue(actor, x.CurrencyId ?? 0, x.Amount), DescribeNativeValue(actor, x.CurrencyId ?? 0, x.Tax)
			});
			sb.AppendLine(StringUtilities.GetTextTable(rows, new[] { "Ledger", "Currency", "Bucket", "Activity", "Count", "Amount", "Tax" },
				actor.LineFormatLength, colour: Telnet.Yellow, unicodeTable: actor.Account.UseUnicode));
		}
		if (report.Next is not null) sb.AppendLine($"Next page: repeat with before {report.Next}.");
		if (report.Truncated) sb.AppendLine("Totals are truncated at the service query bound; narrow the date range or filters for complete totals.".ColourError());
		sb.AppendLine("Amounts are receipt face values; tax is shown separately. Account references and BankAccount references are distinct. Deleted or offline parties may be shown only by their stored reference details. No totals combine different ledgers or currencies.");
		actor.OutputHandler.Send(sb.ToString());
	}

	private static void SendArchiveReport(ICharacter actor, EconomicSearchArchiveReport report, DateTime start, DateTime end)
	{
		var sb = new StringBuilder();
		sb.AppendLine("Economic transaction archives".ColourName());
		sb.AppendLine($"UTC interval: {start:yyyy-MM-dd} through {end.AddDays(-1):yyyy-MM-dd} (exclusive end {end:yyyy-MM-dd})");
		if (report.Rows.Count == 0) sb.AppendLine("No dated archive buckets matched. Undated legacy balances are excluded.");
		else
		{
			var rows = report.Rows.Select(x => new[]
			{
				x.Ledger.ToString().ToLowerInvariant(), x.Monthly ? x.BucketUtc.ToString("yyyy-MM", CultureInfo.InvariantCulture) : x.BucketUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
				AnalyticsCurrencyName(actor, x.CurrencyId ?? 0), x.Count.ToString("N0", actor),
				DescribeNativeValue(actor, x.CurrencyId ?? 0, x.Inflow), DescribeNativeValue(actor, x.CurrencyId ?? 0, x.Outflow),
				DescribeNativeValue(actor, x.CurrencyId ?? 0, x.Tax)
			});
			sb.AppendLine(StringUtilities.GetTextTable(rows, new[] { "Ledger", "UTC Bucket", "Currency", "Count", "Inflow", "Outflow", "Tax" },
				actor.LineFormatLength, colour: Telnet.Yellow, unicodeTable: actor.Account.UseUnicode));
		}
		if (report.Truncated) sb.AppendLine("Archive results reached the query bound. Narrow the date range or select a single ledger/currency.".ColourError());
		sb.AppendLine("Archive buckets are complete UTC days or months within the requested interval. Journal amounts represent issuance/retirement by attributed reference; native bank/shop statements are owner-only credits/debits, with shop tax separate. Monthly journal archives have no actor attribution. No totals combine ledgers or currencies.");
		actor.OutputHandler.Send(sb.ToString());
	}

	private static string DescribeSearchSubject(EconomicSearchSubject subject) => $"{subject.Type} #{subject.Id}";
}
