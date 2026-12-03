#nullable enable

using System.Globalization;
using MudSharp.Database;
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
		string? activity = null;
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
					if (archives)
					{
						actor.OutputHandler.Send("Archive searches do not support a second subject; use detailed search with the with option.".ColourError());
						return;
					}
					if (with is not null)
					{
						actor.OutputHandler.Send("Specify with at most once.".ColourError());
						return;
					}
					if (!TryPopSubject(actor, command, out var parsedWith)) return;
					with = parsedWith;
					break;
				case "from":
					if (from.HasValue)
					{
						actor.OutputHandler.Send("Specify from at most once.".ColourError());
						return;
					}
					if (!TryPopUtcDay(actor, command, "from", out var parsedFrom)) return;
					from = parsedFrom;
					break;
				case "to":
					if (to.HasValue)
					{
						actor.OutputHandler.Send("Specify to at most once.".ColourError());
						return;
					}
					if (!TryPopUtcDay(actor, command, "to", out var parsedTo)) return;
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
					if (currencyId.HasValue)
					{
						actor.OutputHandler.Send("Specify currency at most once.".ColourError());
						return;
					}
					if (command.IsFinished)
					{
						actor.OutputHandler.Send("Specify a currency name or ID after currency.");
						return;
					}
					if (!TryResolveAnalyticsCurrency(actor, command.PopSpeech(), out currencyId)) return;
					break;
				case "activity":
					if (archives)
					{
						actor.OutputHandler.Send("Archive searches do not support an activity filter; use detailed search with activity.".ColourError());
						return;
					}
					if (activity is not null)
					{
						actor.OutputHandler.Send("Specify activity at most once.".ColourError());
						return;
					}
					if (command.IsFinished)
					{
						actor.OutputHandler.Send("Specify an activity name after activity.".ColourError());
						return;
					}
					activity = command.PopSpeech();
					break;
				case "min":
					if (archives)
					{
						actor.OutputHandler.Send("Archive searches do not support amount filters; use detailed search with min.".ColourError());
						return;
					}
					if (minimum.HasValue)
					{
						actor.OutputHandler.Send("Specify min at most once.".ColourError());
						return;
					}
					if (!TryPopAmount(actor, command, "minimum", out var parsedMinimum)) return;
					minimum = parsedMinimum;
					break;
				case "max":
					if (archives)
					{
						actor.OutputHandler.Send("Archive searches do not support amount filters; use detailed search with max.".ColourError());
						return;
					}
					if (maximum.HasValue)
					{
						actor.OutputHandler.Send("Specify max at most once.".ColourError());
						return;
					}
					if (!TryPopAmount(actor, command, "maximum", out var parsedMaximum)) return;
					maximum = parsedMaximum;
					break;
				case "by":
					if (group.HasValue || command.IsFinished || !TryParseSearchGroup(command.PopSpeech(), out var parsedGroup))
					{
						actor.OutputHandler.Send("Choose a grouping of ledger, activity, counterparty, day, or month.".ColourError());
						return;
					}
					if (archives)
					{
						actor.OutputHandler.Send("Archive searches do not support grouping; use detailed search with by.".ColourError());
						return;
					}
					group = parsedGroup;
					break;
				case "before":
					if (archives)
					{
						actor.OutputHandler.Send("Archive searches do not support paging; use detailed search with before.".ColourError());
						return;
					}
					if (before is not null)
					{
						actor.OutputHandler.Send("Specify before at most once.".ColourError());
						return;
					}
					if (command.IsFinished || !EconomicSearchCursor.TryParse(command.PopSpeech(), out before))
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

		var currentDate = DateTime.UtcNow.Date;
		var end = to ?? (archives ? new DateTime(currentDate.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc) : currentDate.AddDays(1));
		DateTime start;
		try
		{
			start = from ?? (archives ? end.AddYears(-2) : end.AddDays(-30));
		}
		catch (ArgumentOutOfRangeException)
		{
			actor.OutputHandler.Send("That date is outside the supported calendar range.".ColourError());
			return;
		}
		if (start >= end)
		{
			actor.OutputHandler.Send("The UTC start day must be earlier than the exclusive end day.".ColourError());
			return;
		}
		if (archives)
		{
			if (end > currentDate.AddDays(1) || end.Year < 21 || start < end.AddYears(-20))
			{
				actor.OutputHandler.Send("Archive searches cover at most 20 years and cannot include future UTC days.".ColourError());
				return;
			}
			var report = actor.Gameworld.EconomyAnalytics.SearchTransactionArchives(
				new EconomicSearchRequest(subject, start, end, Ledger: ledger, CurrencyId: currencyId));
			SendArchiveReport(actor, report, start, end);
			return;
		}

		if ((end - start).TotalDays > 366.0 || end > currentDate.AddDays(1))
		{
			actor.OutputHandler.Send("Detailed searches cover at most 366 UTC days and cannot include future days. Use archives for older history.".ColourError());
			return;
		}
		if ((minimum.HasValue && minimum.Value < 0.0M) || (maximum.HasValue && maximum.Value < 0.0M) ||
		    (minimum.HasValue && maximum.HasValue && minimum.Value > maximum.Value))
		{
			actor.OutputHandler.Send("Amounts must be non-negative and the minimum cannot exceed the maximum.".ColourError());
			return;
		}
		if (activity is not null)
		{
			if (!ledger.HasValue)
			{
				actor.OutputHandler.Send("An activity filter requires an explicit ledger. Choose journal, bank, shop, or virtual first.".ColourError());
				return;
			}
			if (!EconomicSearchActivity.IsValid(ledger.Value, activity))
			{
				actor.OutputHandler.Send($"{activity.ColourCommand()} is not a valid activity for the {ledger.Value.ToString().ToLowerInvariant()} ledger. Use an activity name from that ledger; numeric values are not accepted.".ColourError());
				return;
			}
		}
		var detailed = actor.Gameworld.EconomyAnalytics.SearchTransactions(new EconomicSearchRequest(
			subject, start, end, with, ledger, currencyId, minimum, maximum, group, before, Activity: activity));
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
		if (command.IsFinished)
		{
			actor.OutputHandler.Send("Supply a positive numeric ID or an exact quoted name for Character, Clan, Account, or FutureProg.".ColourError());
			return false;
		}
		var identifier = command.PopSpeech();
		if (type.Length is < 1 or > 100)
		{
			actor.OutputHandler.Send("Reference types must be between 1 and 100 characters.".ColourError());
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
			"economiczone" or "ieconomiczone" => "EconomicZone",
			"financialperiod" or "ifinancialperiod" => "FinancialPeriod",
			"merchandise" or "imerchandise" => "Merchandise",
			"shopper" or "ishopper" => "Shopper",
			"property" or "iproperty" => "Property",
			_ => type
		};
		if (long.TryParse(identifier, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) && id <= 0)
		{
			actor.OutputHandler.Send("Reference IDs must be positive integers.".ColourError());
			return false;
		}
		if (!long.TryParse(identifier, NumberStyles.Integer, CultureInfo.InvariantCulture, out id))
		{
			if (!TryResolveSearchName(actor, type, identifier, out id)) return false;
		}
		if (id <= 0)
		{
			actor.OutputHandler.Send("Reference IDs must be positive integers. Historical searches do not require the referenced item to still exist.".ColourError());
			return false;
		}
		subject = new EconomicSearchSubject(type, id);
		return true;
	}

	private static bool TryResolveSearchName(ICharacter actor, string type, string name, out long id)
	{
		id = 0;
		List<long> matches;
		using (new FMDB())
		{
			matches = type switch
			{
				"Character" => FMDB.Context.Characters.Where(x => x.Name == name).Select(x => x.Id).Take(2).ToList(),
				"Clan" => FMDB.Context.Clans.Where(x => x.Name == name || x.Alias == name).Select(x => x.Id).Distinct().Take(2).ToList(),
				"Account" => FMDB.Context.Accounts.Where(x => x.Name == name).Select(x => x.Id).Take(2).ToList(),
				"FutureProg" => FMDB.Context.FutureProgs.Where(x => x.FunctionName == name).Select(x => x.Id).Take(2).ToList(),
				_ => new List<long>()
			};
		}
		if (matches.Count == 1)
		{
			id = matches[0];
			return true;
		}
		var label = matches.Count > 1 ? "is ambiguous" : "was not found";
		actor.OutputHandler.Send($"The exact {type} name {name.ColourCommand()} {label}. Use its positive ID to search historical records.".ColourError());
		return false;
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
			"counterparty" => EconomicSearchGroup.Counterparty,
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
		if (report.Receipts.Count == 0 && report.Totals.Count == 0) sb.AppendLine("No matching transaction receipts were found.");
		else if (report.Receipts.Count == 0) sb.AppendLine("No receipt details on this page; matching totals are shown below.");
		else
		{
			foreach (var receipt in report.Receipts)
			{
				sb.AppendLine($"{receipt.TimeUtc.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)} {receipt.Ledger.ToString().ToLowerInvariant()}:{receipt.Id.ToString(CultureInfo.InvariantCulture)} — {receipt.Activity}");
				sb.AppendLine($"\t{AnalyticsCurrencyName(actor, receipt.CurrencyId ?? 0)}: {DescribeNativeValue(actor, receipt.CurrencyId ?? 0, receipt.Amount)}; tax {DescribeNativeValue(actor, receipt.CurrencyId ?? 0, receipt.Tax)}");
				sb.AppendLine($"\tParties: {receipt.Parties}");
				sb.AppendLine($"\t{receipt.Description}");
			}
		}
		if (report.Totals.Count > 0)
		{
			sb.AppendLine(group.HasValue
				? $"Totals by {group.Value.ToString().ToLowerInvariant()} (kept separate by ledger and currency):"
				: "Totals by ledger and currency:");
			if (group == EconomicSearchGroup.Counterparty)
			{
				sb.AppendLine("Counterparties are ranked by receipt face value within each book and currency; missing opposite-party attribution is shown as unknown.");
			}
			var rows = report.Totals.Select(x => new[]
			{
				x.Ledger.ToString().ToLowerInvariant(), AnalyticsCurrencyName(actor, x.CurrencyId ?? 0),
				x.BucketUtc?.ToString(group == EconomicSearchGroup.Month ? "yyyy-MM" : "yyyy-MM-dd", CultureInfo.InvariantCulture) ?? x.Activity,
				x.Count.ToString("N0", actor),
				DescribeNativeValue(actor, x.CurrencyId ?? 0, x.Amount), DescribeNativeValue(actor, x.CurrencyId ?? 0, x.Tax)
			});
			var groupHeading = group == EconomicSearchGroup.Counterparty ? "Counterparty" :
				group == EconomicSearchGroup.Activity ? "Activity" :
				group is EconomicSearchGroup.Day or EconomicSearchGroup.Month ? "UTC Bucket" : "Group";
			sb.AppendLine(StringUtilities.GetTextTable(rows, new[] { "Ledger", "Currency", groupHeading, "Count", "Amount", "Tax" },
				actor.LineFormatLength, colour: Telnet.Yellow, unicodeTable: actor.Account.UseUnicode));
		}
		if (report.Next is not null) sb.AppendLine($"Next page: repeat with before {report.Next}.");
		if (report.Truncated) sb.AppendLine("Totals are truncated at the service query bound; narrow the date range or filters for complete totals.".ColourError());
		sb.AppendLine("Amounts are receipt face values; tax is shown separately. Bank statement ownership follows the account owner recorded at booking. Account references and BankAccount references are distinct. Deleted or offline parties may be shown only by their stored reference details. No totals combine different ledgers or currencies.");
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
		sb.AppendLine("Archive buckets are complete UTC days or months within the requested interval. Journal amounts represent issuance/retirement by attributed reference; native bank/shop statements are owner-only credits/debits recorded for the account owner at booking, with shop tax separate. Monthly journal archives have no actor attribution. No totals combine ledgers or currencies.");
		actor.OutputHandler.Send(sb.ToString());
	}

	private static string DescribeSearchSubject(EconomicSearchSubject subject) => $"{subject.Type} #{subject.Id}";
}
