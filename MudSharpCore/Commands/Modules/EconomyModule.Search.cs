#nullable enable

using System.Globalization;
using System.Runtime.CompilerServices;
using MudSharp.Accounts;
using MudSharp.Economy.Analytics;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Framework;

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private static readonly ConditionalWeakTable<IFuturemud, EconomicSearchDispatcher> SearchDispatchers = new();

	internal sealed record SearchResult(string? Error, EconomicSearchRequest? Request = null,
		EconomicSearchReport? Detail = null, EconomicSearchArchiveReport? Archives = null);

	private static void EconomySearch(ICharacter actor, StringStack command)
	{
		var controller = actor.CharacterController as IPlayerController;
		var account = controller?.Account;
		if (account is null)
		{
			actor.Send("An active player connection is required for a transaction search.");
			return;
		}

		var error = SubmitEconomicSearch(actor.Gameworld, account.Id, command.RemainingArgument, result =>
		{
			if (!CanDeliverSearch(actor, controller!, account)) return;
			if (result.Error is { } message) actor.OutputHandler.Send(message.ColourError());
			else if (result.Archives is { } archive) SendArchiveReport(actor, archive, result.Request!.FromUtc, result.Request.ToUtc);
			else
			{
				var request = result.Request!;
				SendDetailedReport(actor, result.Detail!, request.FromUtc, request.ToUtc, request.Subject, request.With, request.Group);
			}
		});
		actor.OutputHandler.Send(error ?? "Searching economic records. You can keep playing while the report is prepared.");
	}

	internal static bool CanDeliverSearch(ICharacter actor, IPlayerController controller, IAccount account) =>
		!controller.Closing && controller.Actor == actor && actor.CharacterController == controller &&
		controller.Account == account && account.ControllingContext == controller &&
		account.AccountStatus == AccountStatus.Normal && account.Authority.Level >= PermissionLevel.Admin &&
		actor.PermissionLevel >= PermissionLevel.Admin;

	// The bridge checks its linked account and destination again before delivering the callback.
	internal static string? SubmitRemoteEconomicSearch(IFuturemud world, long accountId, string query, Action<bool, string> completed) =>
		SubmitEconomicSearch(world, accountId, query, result => completed(result.Error is null, FormatRemoteSearch(result)));

	private static string? SubmitEconomicSearch(IFuturemud world, long accountId, string query, Action<SearchResult> completed)
	{
		if (string.IsNullOrWhiteSpace(query)) return "Supply a subject such as character 42 or clan 7.";
		if (query.Length > 1024) return "A search may contain at most 1024 characters.";
		var dispatcher = SearchDispatchers.GetValue(world, w => new EconomicSearchDispatcher(w.HeartbeatManager));
		// Only immutable input crosses the thread boundary. Currency names retain the game's prefix matching.
		var currencies = world.Currencies.Select(x => (x.Id, x.Name)).ToArray();
		return dispatcher.TrySubmit(accountId, () => EconomyAnalyticsService.RunIsolatedSearch(db =>
		{
			if (!TryParseSearch(db, currencies, new StringStack(query), out var request, out var archives, out var error))
				return new SearchResult(error);
			return archives
				? new SearchResult(null, request, Archives: EconomyAnalyticsService.SearchTransactionArchives(db, request))
				: new SearchResult(null, request, Detail: EconomyAnalyticsService.SearchTransactions(db, request));
		}), completed);
	}

	internal static bool TryParseSearch(FuturemudDatabaseContext db, IReadOnlyList<(long Id, string Name)> currencies,
		StringStack command, out EconomicSearchRequest request, out bool archives, out string error)
	{
		request = null!;
		archives = false;
		if (!TryPopSubject(db, command, out var subject, out error)) return false;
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
		var seen = new HashSet<string>();
		while (!command.IsFinished)
		{
			var option = command.PopForSwitch();
			if (!seen.Add(option))
			{
				error = $"Specify {option} only once.";
				return false;
			}
			if (archives && option is not ("from" or "to" or "ledger" or "currency"))
			{
				error = "Archive filters are from, to, ledger and currency. Other filters need individual receipts.";
				return false;
			}
			if (command.IsFinished)
			{
				error = $"Supply a value after {option}.";
				return false;
			}
			switch (option)
			{
				case "with":
					if (!TryPopSubject(db, command, out var other, out error)) return false;
					with = other;
					break;
				case "from":
				case "to":
					if (!TryPopUtcDay(command, option, out var date, out error)) return false;
					if (option == "from") from = date;
					else to = date;
					break;
				case "ledger":
					if (!TryParseSearchLedger(command.PopSpeech(), out var parsedLedger))
					{
						error = "Choose journal, bank, shop or virtual.";
						return false;
					}
					ledger = parsedLedger;
					break;
				case "currency":
					var token = command.PopSpeech();
					var numeric = long.TryParse(token, out var currencyNumber);
					var match = numeric
						? currencies.FirstOrDefault(x => x.Id == currencyNumber)
						: currencies.FirstOrDefault(x => x.Name.EqualTo(token));
					if (match.Name is null && !numeric)
						match = currencies.FirstOrDefault(x => x.Name.StartsWith(token, StringComparison.InvariantCultureIgnoreCase));
					if (match.Name is null)
					{
						error = $"There is no currency identified by {token}.";
						return false;
					}
					currencyId = match.Id;
					break;
				case "min":
				case "max":
					if (!TryPopAmount(command, option, out var amount, out error)) return false;
					if (option == "min") minimum = amount;
					else maximum = amount;
					break;
				case "activity":
					activity = command.PopSpeech();
					break;
				case "by":
					if (!TryParseSearchGroup(command.PopSpeech(), out var grouping))
					{
						error = "Group by ledger, activity, counterparty, day or month.";
						return false;
					}
					group = grouping;
					break;
				case "before":
					if (!EconomicSearchCursor.TryParse(command.PopSpeech(), out before))
					{
						error = "Use the cursor printed on the previous page.";
						return false;
					}
					break;
				default:
					error = $"Unknown search option {option}. See help economy.";
					return false;
			}
		}

		if (group.HasValue && before is not null)
		{
			error = "A receipt cursor applies to detail pages. Remove before to group all matching receipts.";
			return false;
		}
		var currentDate = DateTime.UtcNow.Date;
		var end = to ?? currentDate.AddDays(1);
		DateTime start;
		try
		{
			start = from ?? (archives ? end.AddYears(-2) : end.AddDays(-30));
		}
		catch (ArgumentOutOfRangeException)
		{
			error = "That date is outside the supported calendar range.";
			return false;
		}
		if (start >= end)
		{
			error = "The UTC start day must be earlier than the exclusive end day.";
			return false;
		}
		if (archives)
		{
			if (end > currentDate.AddDays(1) || (end.Year > 20 && start < end.AddYears(-20)))
			{
				error = "Archive searches cover at most 20 years and cannot include future UTC days.";
				return false;
			}
			request = new EconomicSearchRequest(subject, start, end, Ledger: ledger, CurrencyId: currencyId);
			return true;
		}

		if ((end - start).TotalDays > 366.0 || end > currentDate.AddDays(1))
		{
			error = "Detailed searches cover at most 366 UTC days and cannot include future days. Use archives for older history.";
			return false;
		}
		if ((minimum.HasValue && minimum.Value < 0.0M) || (maximum.HasValue && maximum.Value < 0.0M) ||
		    (minimum.HasValue && maximum.HasValue && minimum.Value > maximum.Value))
		{
			error = "Amounts must be non-negative and the minimum cannot exceed the maximum.";
			return false;
		}
		if (activity is not null)
		{
			if (!ledger.HasValue)
			{
				error = "An activity filter requires an explicit ledger. Choose journal, bank, shop, or virtual first.";
				return false;
			}
			if (!EconomicSearchActivity.IsValid(ledger.Value, activity))
			{
				error = $"{activity} is not a valid activity for the {ledger.Value.ToString().ToLowerInvariant()} ledger. Use an activity name from that ledger; numeric values are not accepted.";
				return false;
			}
		}
		request = new EconomicSearchRequest(
			subject, start, end, with, ledger, currencyId, minimum, maximum, group, before, Activity: activity);
		return true;
	}

	private static bool TryPopSubject(FuturemudDatabaseContext db, StringStack command, out EconomicSearchSubject subject, out string error)
	{
		error = string.Empty;
		subject = null!;
		if (command.IsFinished)
		{
			error = "Supply a reference type and positive ID, such as character 42, clan 7, or FutureProg 12.";
			return false;
		}
		var type = command.PopSpeech();
		if (command.IsFinished)
		{
			error = "Supply a positive numeric ID or an exact quoted name for Character, Clan, Account, or FutureProg.";
			return false;
		}
		var identifier = command.PopSpeech();
		if (type.Length is < 1 or > 100)
		{
			error = "Reference types must be between 1 and 100 characters.";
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
			error = "Reference IDs must be positive integers.";
			return false;
		}
		if (!long.TryParse(identifier, NumberStyles.Integer, CultureInfo.InvariantCulture, out id))
		{
			if (!TryResolveSearchName(db, type, identifier, out id, out error)) return false;
		}
		if (id <= 0)
		{
			error = "Reference IDs must be positive integers. Historical searches do not require the referenced item to still exist.";
			return false;
		}
		subject = new EconomicSearchSubject(type, id);
		return true;
	}

	private static bool TryResolveSearchName(FuturemudDatabaseContext db, string type, string name, out long id, out string error)
	{
		error = string.Empty;
		id = 0;
		var matches = type switch
		{
			"Character" => db.Characters.Where(x => x.Name == name).Select(x => x.Id).Take(2).ToList(),
			"Clan" => db.Clans.Where(x => x.Name == name || x.Alias == name).Select(x => x.Id).Take(2).ToList(),
			"Account" => db.Accounts.Where(x => x.Name == name).Select(x => x.Id).Take(2).ToList(),
			"FutureProg" => db.FutureProgs.Where(x => x.FunctionName == name).Select(x => x.Id).Take(2).ToList(),
			_ => new List<long>()
		};
		if (matches.Count == 1)
		{
			id = matches[0];
			return true;
		}
		if (matches.Count > 1)
			error = $"More than one {type} has that name (including #{matches[0]} and #{matches[1]}). Use the intended ID.";
		else
			error = $"No exact {type} name matched {name}. Use the stored ID for historical records.";
		return false;
	}

	private static bool TryPopUtcDay(StringStack command, string option, out DateTime value, out string error)
	{
		error = string.Empty;
		if (!command.IsFinished && DateTime.TryParseExact(command.PopSpeech(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
			DateTimeStyles.None, out value))
		{
			value = DateTime.SpecifyKind(value.Date, DateTimeKind.Utc);
			return true;
		}
		value = default;
		error = $"{option} must be a UTC calendar day in yyyy-MM-dd format.";
		return false;
	}

	private static bool TryPopAmount(StringStack command, string label, out decimal amount, out string error)
	{
		error = string.Empty;
		if (!command.IsFinished && decimal.TryParse(command.PopSpeech(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out amount) && amount >= 0.0M)
		{
			return true;
		}
		amount = 0.0M;
		error = $"The {label} must be a non-negative decimal amount using a period as the decimal separator.";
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
		else if (report.Receipts.Count > 0)
		{
			foreach (var receipt in report.Receipts)
			{
				sb.AppendLine($"{receipt.TimeUtc.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)} {receipt.Ledger.ToString().ToLowerInvariant()}:{receipt.Id.ToString(CultureInfo.InvariantCulture)} — {receipt.Activity}");
				sb.AppendLine($"\t{SearchCurrency(actor, receipt.CurrencyId)}: {SearchValue(actor, receipt.CurrencyId, receipt.Amount)}; tax {SearchValue(actor, receipt.CurrencyId, receipt.Tax)}");
				sb.AppendLine($"\tParties: {receipt.Parties}");
				if (!string.IsNullOrEmpty(receipt.Description)) sb.AppendLine($"\t{receipt.Description}");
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
				x.Ledger.ToString().ToLowerInvariant(), SearchCurrency(actor, x.CurrencyId),
				x.BucketUtc?.ToString(group == EconomicSearchGroup.Month ? "yyyy-MM" : "yyyy-MM-dd", CultureInfo.InvariantCulture) ?? x.Activity,
				x.Count.ToString("N0", actor),
				SearchValue(actor, x.CurrencyId, x.Amount), SearchValue(actor, x.CurrencyId, x.Tax)
			});
			var groupHeading = group == EconomicSearchGroup.Counterparty ? "Counterparty" :
				group == EconomicSearchGroup.Activity ? "Activity" :
				group is EconomicSearchGroup.Day or EconomicSearchGroup.Month ? "UTC Bucket" : "Group";
			sb.AppendLine(StringUtilities.GetTextTable(rows, new[] { "Ledger", "Currency", groupHeading, "Count", "Amount", "Tax" },
				actor.LineFormatLength, colour: Telnet.Yellow, unicodeTable: actor.Account.UseUnicode));
		}
		if (report.Next is not null) sb.AppendLine($"Next page: repeat with before {report.Next}.");
		if (report.Truncated) sb.AppendLine("Totals are truncated at the service query bound; narrow the date range or filters for complete totals.".ColourError());
		sb.AppendLine("Amounts are receipt face values. Shop tax is shown separately. Bank statement ownership follows the account owner recorded at booking. Account references and BankAccount references are distinct. Deleted or offline parties may be shown only by their stored reference details. No totals combine different ledgers or currencies.");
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
				SearchCurrency(actor, x.CurrencyId), x.Count.ToString("N0", actor),
				SearchValue(actor, x.CurrencyId, x.Inflow), SearchValue(actor, x.CurrencyId, x.Outflow),
				SearchValue(actor, x.CurrencyId, x.Tax)
			});
			sb.AppendLine(StringUtilities.GetTextTable(rows, new[] { "Ledger", "UTC Bucket", "Currency", "Count", "Inflow", "Outflow", "Tax" },
				actor.LineFormatLength, colour: Telnet.Yellow, unicodeTable: actor.Account.UseUnicode));
		}
		if (report.Truncated) sb.AppendLine("Archive results reached the query bound. Narrow the date range or select a single ledger/currency.".ColourError());
		sb.AppendLine("Archive buckets are complete UTC days or months within the requested interval. Journal amounts represent issuance/retirement by attributed reference; bank, shop and virtual statements show owner totals, with shop tax separate. Use the bank account ID for archived bank statements. Monthly journal archives have no actor attribution. No totals combine ledgers or currencies.");
		actor.OutputHandler.Send(sb.ToString());
	}

	// Leave enough space in the bridge frame for a cursor or a narrowing hint. Never cut a row in half.
	internal static string FormatRemoteSearch(SearchResult result)
	{
		if (result.Error is { } error) return error;
		var request = result.Request!;
		var sb = new StringBuilder();
		sb.AppendLine($"Economic {(result.Archives is null ? "transactions" : "archives")} for {DescribeSearchSubject(request.Subject)}{(request.With is null ? "" : $" with {DescribeSearchSubject(request.With)}")}");
		sb.AppendLine($"UTC {request.FromUtc:yyyy-MM-dd} through {request.ToUtc.AddDays(-1):yyyy-MM-dd}. Amounts are in the stated currency; shop tax is separate.");
		bool AddRow(string line)
		{
			// JSON can escape a UTF-16 code unit to six bytes before base64 framing.
			if (sb.Length + line.Length > 7400) return false;
			sb.AppendLine(line);
			return true;
		}
		static string Currency(long? id) => id.HasValue ? $"currency #{id}" : "currency unrecorded";
		static string Preview(string value) => value.Length > 240 ? value[..240] + "…" : value;
		var truncated = false;
		if (result.Archives is { } archives)
		{
			foreach (var row in archives.Rows)
			{
				var bucket = row.BucketUtc.ToString(row.Monthly ? "yyyy-MM" : "yyyy-MM-dd", CultureInfo.InvariantCulture);
				if (AddRow(FormattableString.Invariant($"{bucket} {row.Ledger} {Currency(row.CurrencyId)}: {row.Count} receipts, in {row.Inflow}, out {row.Outflow}, tax {row.Tax}"))) continue;
				truncated = true;
				break;
			}
			if (archives.Rows.Count == 0) sb.AppendLine("No complete dated archive buckets matched.");
			truncated |= archives.Truncated;
		}
		else
		{
			var report = result.Detail!;
			EconomicSearchReceipt? previous = null;
			var cursor = report.Next;
			foreach (var row in report.Receipts)
			{
				if (!AddRow(FormattableString.Invariant($"{row.TimeUtc:yyyy-MM-dd HH:mm:ss} {row.Ledger}:{row.Id} {Preview(row.Activity)} {Currency(row.CurrencyId)}: {row.Amount}, tax {row.Tax} | {Preview(row.Parties)} | {Preview(row.Description)}")))
				{
					if (previous is not null) cursor = new EconomicSearchCursor(previous.TimeUtc, previous.Ledger, previous.Id);
					break;
				}
				previous = row;
			}
			foreach (var row in report.Totals)
			{
				var bucket = row.BucketUtc?.ToString(request.Group == EconomicSearchGroup.Month ? "yyyy-MM" : "yyyy-MM-dd", CultureInfo.InvariantCulture) ?? Preview(row.Activity);
				if (AddRow(FormattableString.Invariant($"{row.Ledger} {Currency(row.CurrencyId)} {bucket}: {row.Count} receipts, amount {row.Amount}, tax {row.Tax}"))) continue;
				truncated = true;
				break;
			}
			if (report.Totals.Count == 0 && report.Receipts.Count == 0) sb.AppendLine("No matching receipts.");
			if (cursor is not null) sb.AppendLine($"Next page: repeat with before {cursor}.");
			truncated |= report.Truncated;
		}
		if (truncated) sb.AppendLine("Only part of the grouped report fits. Narrow the date range or filters.");
		return sb.ToString();
	}

	private static string SearchCurrency(ICharacter actor, long? id) =>
		id.HasValue ? AnalyticsCurrencyName(actor, id.Value) : "Currency unrecorded";

	private static string SearchValue(ICharacter actor, long? id, decimal value) =>
		(id.HasValue ? actor.Gameworld.Currencies.Get(id.Value) : null)?.Describe(value, CurrencyDescriptionPatternType.ShortDecimal)
		?? value.ToString("G", actor);

	private static string DescribeSearchSubject(EconomicSearchSubject subject) => $"{subject.Type} #{subject.Id}";
}
