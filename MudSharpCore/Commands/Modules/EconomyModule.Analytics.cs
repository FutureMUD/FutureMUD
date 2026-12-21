#nullable enable

using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Economy;
using MudSharp.Economy.Analytics;
using MudSharp.Economy.Currency;
using MudSharp.Framework;
using TimeSpanParserUtil;

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private const string EconomyAnalyticsHelp = @"The #3economy#0 command gives administrators a live view of money supply, exchange, movement, PC-controlled wealth, trends, and risks. Employment reports cover job openings, current shop work and shops needing review. Details include individual employers, postings and shops with work underway. Income reports count settled job/project pay and collected clan paydays to ordinary PCs. Income trends are rolling real-day totals, while employment trends are counts at capture time. New metrics have no backfill. Historical volume begins when the analytics ledger is deployed; old shop and bank histories are not treated as a complete backfill.

	#3economy issuance [days <1-365>] [zone <zone>] [account <id>|prog <id>] [details [before <row-id>]]#0
	#3economy history from <yyyy-MM-dd> to <yyyy-MM-dd> [zone <zone>] [currency <currency>]#0
	#3economy journal [zone <zone>] [before <row-id>]#0
	#3economy settlement <reference type> <id> [before <row-id>]#0
	#3economy search <type> <id|""exact name""> [with <type> <id|""exact name"">] [from <yyyy-MM-dd>] [to <yyyy-MM-dd>] [ledger journal|bank|shop|virtual] [currency <name/id>] [activity <operation>] [min <amount>] [max <amount>] [by ledger|activity|counterparty|day|month] [before <cursor>]#0
	#3economy search <type> <id|""exact name""> archives [from <yyyy-MM-dd>] [to <yyyy-MM-dd>] [ledger journal|bank|shop|virtual] [currency <name/id>]#0
	#3economy summary [<zone>|all]#0
	#3economy money [<zone>|all] [<currency>] [details]#0
	#3economy employment [<zone>|all] [details]#0
	#3economy income real <day|week|month> [<zone>|all] [<currency>]#0
	#3economy income mud <zone> <day|week|month|period> [<currency>]#0
	#3economy volume real <day|week|month> [<zone>|all] [<currency>]#0
	#3economy volume mud <zone> <day|week|month|period> [<currency>]#0
	#3economy trends <supply|exchange|movement|pcwealth|pcnetwealth|loans|reserves> [<zone>|all] [<currency>] [<count>]#0
	#3economy trends <jobincome|projectincome|clanincome> [<zone>|all] [<currency>] [<count>]#0
	#3economy trends <pcjobs|employed|free|vacancies|positions> [<zone>|all] [<count>]#0
	#3economy trends <doctors|managers|freedoctors|freemanagers> [<zone>|all] [<count>]#0
	#3economy wealth [<zone>|all] [<currency>] [top <count>]#0
	#3economy risks [<zone>|all]#0
	#3economy snapshot [<zone>|all]#0
	#3economy config#0
	#3economy config snapshots <on|off>#0
	#3economy config interval <timespan>#0
	#3economy config rollover <on|off>#0
	#3economy config currency <currency>#0
	#3economy config retention <detail days> <daily years> <monthly years|forever>#0

Running #3economy#0 without a subcommand only displays this help. Transaction search runs in the background and delivers results to the requesting session. Each account can run one search at a time, and the game and Discord share two search slots. Search accepts positive stable IDs for current, offline, or deleted subjects. Character, Clan, Account, and FutureProg also accept exact quoted names; character lookup uses the persisted given name, and ambiguous names must be resolved with an ID. Activity filters require an explicit ledger. Counterparty groups are ranked by receipt face value within each ledger and currency. Archive searches default to the preceding two years through today (UTC). Detailed search defaults to the latest 30 UTC days; to is exclusive. Receipt face values and tax are separate, and totals stay separate by ledger and currency. Live census reports include persisted offline holdings and may take noticeable time on very large worlds, so they must be requested explicitly. Native values use their own currency descriptions; cross-currency global values use the configured display currency, or the first currency when none is configured. Reports and manual snapshots require Admin. Configuration changes require High Admin. The minimum periodic interval is one hour; disabling snapshots preserves existing history and leaves live reports and the activity ledger running.";

	[PlayerCommand("EconomyAnalytics", "economy")]
	[CommandPermission(PermissionLevel.Admin)]
	[HelpInfo("economy", EconomyAnalyticsHelp, AutoHelp.HelpArgOrNoArg)]
	protected static void EconomyAnalytics(ICharacter actor, string input)
	{
		var command = new StringStack(input.RemoveFirstWord());
		if (command.IsFinished)
		{
			actor.OutputHandler.Send(EconomyAnalyticsHelp.SubstituteANSIColour());
			return;
		}

		var verb = command.PopForSwitch();
		switch (verb)
		{
			case "issuance":
				EconomyIssuance(actor, command);
				return;
			case "journal":
				EconomyJournal(actor, command);
				return;
			case "settlement":
				EconomySettlement(actor, command);
				return;
			case "search":
				EconomySearch(actor, command);
				return;
			case "summary":
				EconomyAnalyticsSummary(actor, command);
				return;
			case "money":
				EconomyAnalyticsMoney(actor, command);
				return;
			case "volume":
				EconomyAnalyticsVolume(actor, command);
				return;
			case "income":
				EconomyAnalyticsVolume(actor, command, true);
				return;
			case "employment":
			case "jobs":
				EconomyAnalyticsEmployment(actor, command);
				return;
			case "trends":
			case "trend":
				EconomyAnalyticsTrends(actor, command);
				return;
			case "wealth":
				EconomyAnalyticsWealth(actor, command);
				return;
			case "risks":
			case "risk":
				EconomyAnalyticsRisks(actor, command);
				return;
			case "snapshot":
				EconomyAnalyticsSnapshot(actor, command);
				return;
			case "history":
				EconomyHistory(actor, command);
				return;
			case "config":
				EconomyAnalyticsConfig(actor, command);
				return;
			default:
				actor.OutputHandler.Send(EconomyAnalyticsHelp.SubstituteANSIColour());
				return;
		}
	}

	private static void EconomyAnalyticsSummary(ICharacter actor, StringStack command)
	{
		if (!TryParseAnalyticsZone(actor, command, true, out var zoneId))
		{
			return;
		}

		var service = actor.Gameworld.EconomyAnalytics;
		var globalDisplayCurrency = service.GlobalDisplayCurrency;
		var holdings = service.GetCurrentHoldings(zoneId);
		var volume = service.GetVolume(EconomyQueryWindowKind.RealDay, zoneId);
		var employment = service.GetEmploymentMarket(zoneId);
		var supply = holdings
			.Where(x => x.Metric is EconomyHoldingMetric.PhysicalCash or EconomyHoldingMetric.BankDeposits or
				EconomyHoldingMetric.VirtualBalance)
			.Sum(x => x.GlobalBaseValue);
		var pcWealth = holdings
			.Where(x => (x.ControlBucket is EconomicControlBucket.DirectPc or EconomicControlBucket.SharedPcControlled) &&
			            x.Metric is not EconomyHoldingMetric.BankDebt and not EconomyHoldingMetric.BankReserves and not EconomyHoldingMetric.LoanDebt)
			.Sum(x => x.GlobalBaseValue);
		var pcControlledLiquid = holdings
			.Where(x => (x.ControlBucket is EconomicControlBucket.DirectPc or EconomicControlBucket.SharedPcControlled) &&
			            (x.Metric is EconomyHoldingMetric.PhysicalCash or EconomyHoldingMetric.BankDeposits or
				            EconomyHoldingMetric.VirtualBalance))
			.Sum(x => x.GlobalBaseValue);
		var deposits = holdings.Where(x => x.Metric == EconomyHoldingMetric.BankDeposits).Sum(x => x.GlobalBaseValue);
		var reserves = holdings.Where(x => x.Metric == EconomyHoldingMetric.BankReserves).Sum(x => x.GlobalBaseValue);
		var risks = IncludeShopWarnings(actor, service.GetRisks(holdings, zoneId), zoneId);
		var trends = service.GetTrends(EconomyHoldingMetric.BroadMoneySupply, null, zoneId, count: 2);
		var direction = trends.Count < 2
			? "insufficient history"
			: trends[0].GlobalBaseValue > trends[1].GlobalBaseValue
				? "rising"
				: trends[0].GlobalBaseValue < trends[1].GlobalBaseValue ? "falling" : "flat";
		var sb = new StringBuilder();
		sb.AppendLine("Economy Summary".ColourName());
		sb.AppendLine($"Broad liquid supply: {DescribeGlobalValue(globalDisplayCurrency, supply).ColourValue()}");
		sb.AppendLine($"PC-controlled liquid share: {(supply > 0.0M ? pcControlledLiquid / supply : 0.0M).ToString("P1", actor).ColourValue()}");
		sb.AppendLine($"PC-controlled wealth including property: {DescribeGlobalValue(globalDisplayCurrency, pcWealth).ColourValue()}");
		var net = holdings.Where(x => x.ControlBucket is EconomicControlBucket.DirectPc or EconomicControlBucket.SharedPcControlled).Sum(x => x.NetWealthValue);
		sb.AppendLine($"PC-controlled wealth after debt: {DescribeGlobalValue(globalDisplayCurrency, net).ColourValue()}");
		sb.AppendLine($"Bank reserve coverage: {(deposits > 0.0M ? reserves / deposits : 1.0M).ToString("P1", actor).ColourValue()}");
		sb.AppendLine($"Last 24h exchange: {DescribeGlobalValue(globalDisplayCurrency, volume.ExchangeGlobalBaseValue).ColourValue()}");
		sb.AppendLine($"Last 24h gross movement: {DescribeGlobalValue(globalDisplayCurrency, volume.MovementGlobalBaseValue).ColourValue()}");
		sb.AppendLine($"Supply trend: {direction.ColourName()}");
		sb.AppendLine($"PC-accessible job postings: {employment.Openings.Count(x => x.AcceptsPcs).ToString("N0", actor).ColourValue()}");
		sb.AppendLine($"NPC workers employed / free: {employment.EmployedNpcs.ToString("N0", actor).ColourValue()} / {employment.FreeNpcs.ToString("N0", actor).ColourValue()}");
		sb.AppendLine($"Last 24h PC job, project and clan income: {DescribeGlobalValue(globalDisplayCurrency, volume.PcIncome.Values.Sum()).ColourValue()}");
		if (volume.IncompleteBucketCoverage) sb.AppendLine("Movement and income cover only complete retained time buckets and available receipts.".ColourError());
		sb.AppendLine($"Snapshot collection: {service.SnapshotsEnabled.ToColouredString()}");
		sb.AppendLine($"Latest snapshot: {(service.LastSnapshotUtc?.ToString("g", actor) ?? "never").ColourValue()}");
		sb.AppendLine($"Ledger coverage begins: {(service.ActivityCoverageStartUtc?.ToString("g", actor) ?? "no events recorded").ColourValue()}");
		sb.AppendLine($"Active warnings: {risks.Count.ToString("N0", actor).Colour(risks.Count > 0 ? Telnet.Red : Telnet.Green)}");
		actor.OutputHandler.Send(sb.ToString());
	}

	private static void EconomyAnalyticsMoney(ICharacter actor, StringStack command)
	{
		if (!TryParseAnalyticsFilters(actor, command, out var zoneId, out var currencyId, out var details))
		{
			return;
		}

		var service = actor.Gameworld.EconomyAnalytics;
		var holdings = service.GetCurrentHoldings(zoneId, currencyId);
		var globalDisplayCurrency = service.GlobalDisplayCurrency;
		var rows = holdings
			.GroupBy(x => new { x.CurrencyId, x.Metric, x.ControlBucket })
			.OrderBy(x => x.Key.CurrencyId)
			.ThenBy(x => x.Key.Metric)
			.ThenBy(x => x.Key.ControlBucket)
			.Select(x => new[]
			{
				AnalyticsCurrencyName(actor, x.Key.CurrencyId),
				x.Key.Metric.DescribeEnum(),
				x.Key.ControlBucket.DescribeEnum(),
				DescribeNativeValue(actor, x.Key.CurrencyId, x.Sum(y => y.Amount)),
				DescribeGlobalValue(globalDisplayCurrency, x.Sum(y => y.GlobalBaseValue)),
				x.Count().ToString("N0", actor)
			});
		var sb = new StringBuilder();
		sb.AppendLine("Current Money Holdings".ColourName());
		sb.AppendLine(StringUtilities.GetTextTable(rows,
			new[] { "Currency", "Layer", "Control", "Native Value", "Global Value", "Records" },
			actor.LineFormatLength, colour: Telnet.Yellow, unicodeTable: actor.Account.UseUnicode));
		if (details)
		{
			sb.AppendLine();
			sb.AppendLine(StringUtilities.GetTextTable(holdings
				.OrderByDescending(x => x.GlobalBaseValue)
				.Take(100)
				.Select(x => new[]
				{
					AnalyticsCurrencyName(actor, x.CurrencyId), x.Metric.DescribeEnum(),
					x.ControlBucket.DescribeEnum(), DescribeNativeValue(actor, x.CurrencyId, x.Amount),
					x.Description ?? string.Empty
				}), new[] { "Currency", "Layer", "Control", "Native Value", "Custody" },
				actor.LineFormatLength, colour: Telnet.Yellow, unicodeTable: actor.Account.UseUnicode));
		}

		actor.OutputHandler.Send(sb.ToString());
	}

	private static void EconomyAnalyticsVolume(ICharacter actor, StringStack command, bool incomeOnly = false)
	{
		if (command.IsFinished)
		{
			actor.OutputHandler.Send("Do you want a real-time or MUD-time volume window?");
			return;
		}

		var clock = command.PopForSwitch();
		long? zoneId = null;
		long? currencyId = null;
		long? periodId = null;
		EconomyQueryWindowKind window;
		if (clock == "real")
		{
			if (command.IsFinished)
			{
				actor.OutputHandler.Send("Choose day, week, or month for the real-time window.");
				return;
			}

			window = command.PopForSwitch() switch
			{
				"day" => EconomyQueryWindowKind.RealDay,
				"week" => EconomyQueryWindowKind.RealWeek,
				"month" => EconomyQueryWindowKind.RealMonth,
				_ => (EconomyQueryWindowKind)(-1)
			};
			if ((int)window < 0 || !TryParseAnalyticsFilters(actor, command, out zoneId, out currencyId, out _))
			{
				actor.OutputHandler.Send("Choose day, week, or month for the real-time window.");
				return;
			}
		}
		else if (clock == "mud")
		{
			if (command.IsFinished || !TryResolveAnalyticsZone(actor, command.PopSpeech(), false, out zoneId))
			{
				return;
			}

			if (command.IsFinished)
			{
				actor.OutputHandler.Send("Choose day, week, month, or period for the MUD-time window.");
				return;
			}

			window = command.PopForSwitch() switch
			{
				"day" => EconomyQueryWindowKind.MudDay,
				"week" => EconomyQueryWindowKind.MudWeek,
				"month" => EconomyQueryWindowKind.MudMonth,
				"period" => EconomyQueryWindowKind.FinancialPeriod,
				_ => (EconomyQueryWindowKind)(-1)
			};
			if ((int)window < 0)
			{
				actor.OutputHandler.Send("Choose day, week, month, or period for the MUD-time window.");
				return;
			}

			var zone = actor.Gameworld.EconomicZones.First(x => x.Id == zoneId);
			periodId = window == EconomyQueryWindowKind.FinancialPeriod ? zone.CurrentFinancialPeriod.Id : null;
			if (!command.IsFinished && !TryResolveAnalyticsCurrency(actor, command.PopSpeech(), out currencyId))
			{
				return;
			}
		}
		else
		{
			actor.OutputHandler.Send("Do you want a real-time or MUD-time volume window?");
			return;
		}

		var service = actor.Gameworld.EconomyAnalytics;
		var result = service.GetVolume(window, zoneId, currencyId, periodId);
		if (incomeOnly)
		{
			EconomyAnalyticsIncome(actor, result, window, zoneId);
			return;
		}
		var globalDisplayCurrency = service.GlobalDisplayCurrency;
		var sb = new StringBuilder();
		sb.AppendLine("Economic Volume".ColourName());
		sb.AppendLine($"Events: {result.EventCount.ToString("N0", actor).ColourValue()}");
		sb.AppendLine($"Exchange: {DescribeGlobalValue(globalDisplayCurrency, result.ExchangeGlobalBaseValue).ColourValue()}");
		sb.AppendLine($"Gross movement: {DescribeGlobalValue(globalDisplayCurrency, result.MovementGlobalBaseValue).ColourValue()}");
		if (result.IncompleteBucketCoverage) sb.AppendLine("This range cuts through a retained time bucket. Totals cover only complete buckets and available receipts.".ColourError());
		sb.AppendLine($"Coverage begins: {result.CoverageStartUtc.ToString("g", actor).ColourValue()}");
		if (result.ByActivity.Count > 0)
		{
			sb.AppendLine(StringUtilities.GetTextTable(result.ByActivity
				.OrderByDescending(x => x.Value)
				.Select(x => new[] { x.Key.DescribeEnum(), DescribeGlobalValue(globalDisplayCurrency, x.Value) }),
				new[] { "Activity", "Global Value" }, actor.LineFormatLength,
				colour: Telnet.Yellow, unicodeTable: actor.Account.UseUnicode));
		}
		if (result.ByPcInvolvement.Count > 0)
		{
			sb.AppendLine(StringUtilities.GetTextTable(result.ByPcInvolvement
				.OrderByDescending(x => x.Value)
				.Select(x => new[]
				{
					x.Key == EconomicControlBucket.SharedPcControlled ? "PC involved" : "Other",
					DescribeGlobalValue(globalDisplayCurrency, x.Value)
				}), new[] { "Participation", "Global Value" }, actor.LineFormatLength,
				colour: Telnet.Yellow, unicodeTable: actor.Account.UseUnicode));
		}

		actor.OutputHandler.Send(sb.ToString());
	}

	private static void EconomyAnalyticsTrends(ICharacter actor, StringStack command)
	{
		if (command.IsFinished)
		{
			actor.OutputHandler.Send("Choose supply, exchange, movement, pcwealth, pcnetwealth, loans, reserves, jobincome, projectincome, clanincome, pcjobs, employed, free, vacancies, positions, doctors, managers, freedoctors, or freemanagers.");
			return;
		}

		var requested = command.PopForSwitch();
		var metric = requested switch
		{
			"supply" => EconomyHoldingMetric.BroadMoneySupply,
			"exchange" => EconomyHoldingMetric.ExchangeVolume,
			"movement" => EconomyHoldingMetric.GrossMovement,
			"pcwealth" => EconomyHoldingMetric.PcControlledWealth,
			"pcnetwealth" => EconomyHoldingMetric.PcNetWealth,
			"loans" => EconomyHoldingMetric.LoanReceivable,
			"reserves" => EconomyHoldingMetric.BankReserves,
			"jobincome" => EconomyHoldingMetric.PcJobIncome,
			"projectincome" => EconomyHoldingMetric.PcProjectIncome,
			"clanincome" => EconomyHoldingMetric.PcClanIncome,
			"pcjobs" => EconomyHoldingMetric.PcOpenJobPostings,
			"employed" => EconomyHoldingMetric.NpcEmployed,
			"free" => EconomyHoldingMetric.NpcFree,
			"vacancies" => EconomyHoldingMetric.HostVacantPostings,
			"positions" => EconomyHoldingMetric.HostVacantPositions,
			"doctors" => EconomyHoldingMetric.NpcMedicalWorkers,
			"managers" => EconomyHoldingMetric.NpcManagers,
			"freedoctors" => EconomyHoldingMetric.FreeMedicalWorkers,
			"freemanagers" => EconomyHoldingMetric.FreeManagers,
			_ => (EconomyHoldingMetric)(-1)
		};
		if ((int)metric < 0)
		{
			actor.OutputHandler.Send("Choose supply, exchange, movement, pcwealth, pcnetwealth, loans, reserves, jobincome, projectincome, clanincome, pcjobs, employed, free, vacancies, positions, doctors, managers, freedoctors, or freemanagers.");
			return;
		}

		long? zoneId = null;
		long? currencyId = null;
		var count = 30;
		while (!command.IsFinished)
		{
			var token = command.PopSpeech();
			if (int.TryParse(token, out var parsedCount))
			{
				count = Math.Clamp(parsedCount, 1, 100);
				continue;
			}

			if (token.EqualTo("all"))
			{
				continue;
			}

			if (!zoneId.HasValue && TryResolveAnalyticsZone(actor, token, true, out var parsedZone, false))
			{
				zoneId = parsedZone;
				continue;
			}

			if (!currencyId.HasValue && TryResolveAnalyticsCurrency(actor, token, out var parsedCurrency))
			{
				currencyId = parsedCurrency;
				continue;
			}

			return;
		}

		var service = actor.Gameworld.EconomyAnalytics;
		var countMetric = metric >= EconomyHoldingMetric.PcOpenJobPostings;
		if (countMetric && currencyId.HasValue)
		{
			actor.OutputHandler.Send("Employment counts do not take a currency filter.");
			return;
		}
		var points = service.GetTrends(metric, null, zoneId, currencyId, count);
		var globalDisplayCurrency = service.GlobalDisplayCurrency;
		var sb = new StringBuilder();
		sb.AppendLine($"{requested.TitleCase()} Trend".ColourName());
		sb.AppendLine($"Snapshot collection: {service.SnapshotsEnabled.ToColouredString()}");
		if (points.Count == 0)
		{
			sb.AppendLine("There is no matching snapshot history.");
		}
		else
		{
			sb.AppendLine(StringUtilities.GetTextTable(points.Select(x => new[]
			{
				x.RealDateTimeUtc.ToString("g", actor), x.Reason.DescribeEnum(),
				x.EconomicZoneId?.ToString("N0", actor) ?? "All",
				DescribeTrendValues(x, countMetric, globalDisplayCurrency, actor)
			}), new[] { "Captured", "Reason", "Zone", countMetric ? "Count / Low–High" : "Close / Low–High" }, actor.LineFormatLength,
				colour: Telnet.Yellow, unicodeTable: actor.Account.UseUnicode));
		}

		actor.OutputHandler.Send(sb.ToString());
	}

	private static string DescribeTrendValues(EconomySnapshotPoint point, bool countMetric,
		ICurrency displayCurrency, ICharacter voyeur)
	{
		string Format(decimal value) => countMetric
			? value.ToString("N0", voyeur)
			: DescribeGlobalValue(displayCurrency, value);
		var close = Format(point.GlobalBaseValue);
		return point.LowGlobalBaseValue is { } low && point.HighGlobalBaseValue is { } high
			? $"{close} / {Format(low)}–{Format(high)}"
			: close;
	}

	private static void EconomyAnalyticsWealth(ICharacter actor, StringStack command)
	{
		long? zoneId = null;
		long? currencyId = null;
		var top = 10;
		while (!command.IsFinished)
		{
			var token = command.PopSpeech();
			if (token.EqualTo("top"))
			{
				if (command.IsFinished || !int.TryParse(command.PopSpeech(), out top))
				{
					actor.OutputHandler.Send("How many top controllers should be shown?");
					return;
				}

				top = Math.Clamp(top, 1, 100);
				continue;
			}

			if (token.EqualTo("all"))
			{
				continue;
			}

			if (!zoneId.HasValue && TryResolveAnalyticsZone(actor, token, true, out var parsedZone, false))
			{
				zoneId = parsedZone;
				continue;
			}

			if (!currencyId.HasValue && TryResolveAnalyticsCurrency(actor, token, out var parsedCurrency))
			{
				currencyId = parsedCurrency;
				continue;
			}

			return;
		}

		var service = actor.Gameworld.EconomyAnalytics;
		var globalDisplayCurrency = service.GlobalDisplayCurrency;
		var holdings = service.GetCurrentHoldings(zoneId, currencyId)
			.Where(x => x.Metric is not EconomyHoldingMetric.BankDebt and not EconomyHoldingMetric.BankReserves and not EconomyHoldingMetric.LoanDebt)
			.ToList();
		var direct = holdings
			.Where(x => x.ControlBucket == EconomicControlBucket.DirectPc && x.ControllerId.HasValue)
			.GroupBy(x => x.ControllerId!.Value)
			.Select(x => (Id: x.Key, Wealth: x.Sum(y => y.GlobalBaseValue)))
			.OrderByDescending(x => x.Wealth)
			.ToList();
		var shared = holdings
			.Where(x => x.ControlBucket == EconomicControlBucket.SharedPcControlled)
			.Sum(x => x.GlobalBaseValue);
		var orderedWealth = direct.Select(x => x.Wealth).OrderBy(x => x).ToList();
		var median = orderedWealth.Count == 0
			? 0.0M
			: orderedWealth.Count % 2 == 1
				? orderedWealth[orderedWealth.Count / 2]
				: (orderedWealth[orderedWealth.Count / 2 - 1] + orderedWealth[orderedWealth.Count / 2]) / 2.0M;
		var totalDirect = direct.Sum(x => x.Wealth);
		var topDecileCount = Math.Max(1, (int)Math.Ceiling(direct.Count * 0.1));
		var topDecileShare = totalDirect <= 0.0M ? 0.0M : direct.Take(topDecileCount).Sum(x => x.Wealth) / totalDirect;
		var sb = new StringBuilder();
		sb.AppendLine("PC-Controlled Wealth".ColourName());
		sb.AppendLine($"Direct PC wealth: {DescribeGlobalValue(globalDisplayCurrency, totalDirect).ColourValue()}");
		sb.AppendLine($"Shared institutions/property: {DescribeGlobalValue(globalDisplayCurrency, shared).ColourValue()}");
		sb.AppendLine($"Median direct wealth: {DescribeGlobalValue(globalDisplayCurrency, median).ColourValue()}");
		sb.AppendLine($"Top-decile share: {topDecileShare.ToString("P1", actor).ColourValue()}");
		sb.AppendLine($"Gini coefficient: {EconomyAnalyticsMath.Gini(direct.Select(x => x.Wealth)).ToString("N3", actor).ColourValue()}");
		if (direct.Count > 0)
		{
			sb.AppendLine(StringUtilities.GetTextTable(direct.Take(top).Select((x, index) => new[]
			{
				(index + 1).ToString("N0", actor), x.Id.ToString("N0", actor),
				DescribeGlobalValue(globalDisplayCurrency, x.Wealth)
			}), new[] { "Rank", "PC ID", "Global Wealth" }, actor.LineFormatLength,
				colour: Telnet.Yellow, unicodeTable: actor.Account.UseUnicode));
		}

		actor.OutputHandler.Send(sb.ToString());
	}

	private static IReadOnlyList<EconomyRisk> IncludeShopWarnings(ICharacter actor,
		IReadOnlyList<EconomyRisk> risks, long? zoneId)
	{
		var review = ShopWorkReport.Capture(actor.Gameworld.Shops, zoneId).Count(x => x.NeedsReview);
		if (review == 0) return risks;

		return [.. risks, new EconomyRisk("shop-work",
			$"{review.ToString("N0", actor)} shop(s) need review. See economy employment.",
			EconomicZoneId: zoneId)];
	}

	private static void EconomyAnalyticsRisks(ICharacter actor, StringStack command)
	{
		if (!TryParseAnalyticsZone(actor, command, true, out var zoneId))
		{
			return;
		}

		var service = actor.Gameworld.EconomyAnalytics;
		var globalDisplayCurrency = service.GlobalDisplayCurrency;
		var risks = IncludeShopWarnings(actor, service.GetRisks(zoneId), zoneId);
		if (risks.Count == 0)
		{
			actor.OutputHandler.Send("No economy analytics risks are currently detected.".Colour(Telnet.Green));
			return;
		}

		actor.OutputHandler.Send(StringUtilities.GetTextTable(risks.Select(x => new[]
		{
			x.Code, x.Description, x.CurrencyId is { } id ? AnalyticsCurrencyName(actor, id) : string.Empty,
			x.GlobalBaseValue.HasValue
				? DescribeGlobalValue(globalDisplayCurrency, x.GlobalBaseValue.Value)
				: string.Empty,
			x.EconomicZoneId?.ToString("N0", actor) ?? "All"
		}), new[] { "Risk", "Description", "Currency", "Global Value", "Zone" }, actor.LineFormatLength,
			colour: Telnet.Red, unicodeTable: actor.Account.UseUnicode));
	}

	private static void EconomyAnalyticsSnapshot(ICharacter actor, StringStack command)
	{
		if (!actor.Gameworld.EconomyAnalytics.SnapshotsEnabled)
		{
			actor.OutputHandler.Send("Snapshot collection is disabled. Enable it before taking manual snapshots.".ColourError());
			return;
		}

		if (!TryParseAnalyticsZone(actor, command, true, out var zoneId))
		{
			return;
		}

		var id = actor.Gameworld.EconomyAnalytics.TakeSnapshot(EconomySnapshotReason.Manual, zoneId);
		actor.OutputHandler.Send(id.HasValue
			? $"Captured economy snapshot #{id.Value.ToString("N0", actor).ColourValue()}."
			: "A snapshot could not be captured because another capture is already running.");
	}

	private static void EconomyAnalyticsConfig(ICharacter actor, StringStack command)
	{
		var service = actor.Gameworld.EconomyAnalytics;
		if (command.IsFinished)
		{
			var sb = new StringBuilder();
			sb.AppendLine("Economy Analytics Configuration".ColourName());
			sb.AppendLine($"History retention (detail days / daily years / monthly years): {service.RetentionConfiguration.ColourValue()}");
			sb.AppendLine($"History maintenance: {service.RetentionStatus}");
			sb.AppendLine($"Snapshots enabled: {service.SnapshotsEnabled.ToColouredString()}");
			sb.AppendLine($"Periodic interval: {service.SnapshotInterval.Describe(actor).ColourValue()}");
			sb.AppendLine($"Rollover snapshots: {service.RolloverSnapshotsEnabled.ToColouredString()}");
			sb.AppendLine($"Global display currency: {service.GlobalDisplayCurrency.Name.ColourName()}");
			sb.AppendLine($"Last snapshot: {(service.LastSnapshotUtc?.ToString("g", actor) ?? "never").ColourValue()}");
			sb.AppendLine($"Next periodic snapshot: {(service.NextPeriodicSnapshotUtc?.ToString("g", actor) ?? "disabled").ColourValue()}");
			sb.AppendLine($"Ledger coverage begins: {(service.ActivityCoverageStartUtc?.ToString("g", actor) ?? "no events recorded").ColourValue()}");
			actor.OutputHandler.Send(sb.ToString());
			return;
		}

		if (!actor.IsAdministrator(PermissionLevel.HighAdmin))
		{
			actor.OutputHandler.Send("Only a High Admin may change economy analytics configuration.".ColourError());
			return;
		}

		var option = command.PopForSwitch();
		if (command.IsFinished)
		{
			actor.OutputHandler.Send("What value do you want to set?");
			return;
		}

		switch (option)
		{
			case "retention":
				if (!MudSharp.Economy.Analytics.EconomyRetentionPolicy.TryParse(command.SafeRemainingArgument, out var policy))
				{
					actor.Send("Use economy config retention <positive detail days> <daily years> <monthly years|forever>. Each horizon must extend at least as far as the preceding tier.".ColourError());
					return;
				}

				service.SetRetentionPolicy(policy);
				actor.Send($"History retention is now {policy.ToSetting().ColourValue()} (detail days / daily years / monthly years). The next maintenance pass applies it. Increasing a horizon preserves the history still available.");
				return;
			case "snapshots":
				if (!TryParseOnOff(command.PopForSwitch(), out var enabled))
				{
					actor.OutputHandler.Send("Specify either on or off.");
					return;
				}

				service.SetSnapshotsEnabled(enabled);
				actor.OutputHandler.Send($"Economy snapshots are now {enabled.ToColouredString()}.");
				return;
			case "rollover":
				if (!TryParseOnOff(command.PopForSwitch(), out var rollover))
				{
					actor.OutputHandler.Send("Specify either on or off.");
					return;
				}

				service.SetRolloverSnapshotsEnabled(rollover);
				actor.OutputHandler.Send($"Financial-period rollover snapshots are now {rollover.ToColouredString()}.");
				return;
			case "interval":
				var error = string.Empty;
				if (!TimeSpanParser.TryParse(command.SafeRemainingArgument, Units.Days, Units.Minutes, out var interval) ||
				    !service.TrySetSnapshotInterval(interval, out error))
				{
					actor.OutputHandler.Send((string.IsNullOrEmpty(error)
						? "That is not a valid snapshot interval."
						: error).ColourError());
					return;
				}

				actor.OutputHandler.Send($"Periodic economy snapshots will now be taken every {interval.Describe(actor).ColourValue()}.");
				return;
			case "currency":
			case "displaycurrency":
			case "globalcurrency":
				if (!TryResolveAnalyticsCurrency(actor, command.SafeRemainingArgument, out var currencyId))
				{
					return;
				}

				var currency = actor.Gameworld.Currencies.Get(currencyId!.Value)!;
				if (!service.TrySetGlobalDisplayCurrency(currency, out var currencyError))
				{
					actor.OutputHandler.Send(currencyError.ColourError());
					return;
				}

				actor.OutputHandler.Send(
					$"Global economy values will now be displayed as {currency.Name.ColourName()}.");
				return;
			default:
				actor.OutputHandler.Send("You can configure snapshots, interval, rollover, or currency.");
				return;
		}
	}

	private static bool TryParseOnOff(string text, out bool value)
	{
		if (text is "on" or "yes" or "true")
		{
			value = true;
			return true;
		}

		if (text is "off" or "no" or "false")
		{
			value = false;
			return true;
		}

		value = false;
		return false;
	}

	private static bool TryParseAnalyticsFilters(ICharacter actor, StringStack command, out long? zoneId,
		out long? currencyId, out bool details)
	{
		zoneId = null;
		currencyId = null;
		details = false;
		while (!command.IsFinished)
		{
			var token = command.PopSpeech();
			if (token.EqualTo("details"))
			{
				details = true;
				continue;
			}

			if (token.EqualTo("all"))
			{
				continue;
			}

			if (!zoneId.HasValue && TryResolveAnalyticsZone(actor, token, true, out var parsedZone, false))
			{
				zoneId = parsedZone;
				continue;
			}

			if (!currencyId.HasValue && TryResolveAnalyticsCurrency(actor, token, out var parsedCurrency))
			{
				currencyId = parsedCurrency;
				continue;
			}

			return false;
		}

		return true;
	}

	private static bool TryParseAnalyticsZone(ICharacter actor, StringStack command, bool allowAll,
		out long? zoneId)
	{
		if (command.IsFinished)
		{
			zoneId = null;
			return true;
		}

		return TryResolveAnalyticsZone(actor, command.SafeRemainingArgument, allowAll, out zoneId);
	}

	private static bool TryResolveAnalyticsZone(ICharacter actor, string text, bool allowAll, out long? zoneId,
		bool reportError = true)
	{
		if (allowAll && text.EqualTo("all"))
		{
			zoneId = null;
			return true;
		}

		var zone = long.TryParse(text, out var id)
			? actor.Gameworld.EconomicZones.FirstOrDefault(x => x.Id == id)
			: actor.Gameworld.EconomicZones.FirstOrDefault(x => x.Name.EqualTo(text)) ??
			  actor.Gameworld.EconomicZones.FirstOrDefault(x => x.Name.StartsWith(text,
				  StringComparison.InvariantCultureIgnoreCase));
		if (zone is null)
		{
			if (reportError)
			{
				actor.OutputHandler.Send($"There is no economic zone identified by {text.ColourCommand()}.");
			}
			zoneId = null;
			return false;
		}

		zoneId = zone.Id;
		return true;
	}

	private static bool TryResolveAnalyticsCurrency(ICharacter actor, string text, out long? currencyId)
	{
		var currency = long.TryParse(text, out var id)
			? actor.Gameworld.Currencies.FirstOrDefault(x => x.Id == id)
			: actor.Gameworld.Currencies.FirstOrDefault(x => x.Name.EqualTo(text)) ??
			  actor.Gameworld.Currencies.FirstOrDefault(x => x.Name.StartsWith(text,
				  StringComparison.InvariantCultureIgnoreCase));
		if (currency is null)
		{
			actor.OutputHandler.Send($"There is no currency identified by {text.ColourCommand()}.");
			currencyId = null;
			return false;
		}

		currencyId = currency.Id;
		return true;
	}

	private static string AnalyticsCurrencyName(ICharacter actor, long currencyId)
	{
		return actor.Gameworld.Currencies.FirstOrDefault(x => x.Id == currencyId)?.Name ??
		       (currencyId == 0 ? "Unknown" : $"#{currencyId:N0}");
	}

	private static string DescribeNativeValue(ICharacter actor, long currencyId, decimal amount)
	{
		return actor.Gameworld.Currencies.Get(currencyId)?
			.Describe(amount, CurrencyDescriptionPatternType.ShortDecimal) ?? "Unknown currency";
	}

	internal static string DescribeGlobalValue(ICurrency currency, decimal globalBaseValue)
	{
		return currency.Describe(
			EconomyAnalyticsMath.ConvertGlobalBaseValue(globalBaseValue,
				currency.BaseCurrencyToGlobalBaseCurrencyConversion),
			CurrencyDescriptionPatternType.ShortDecimal);
	}
}
