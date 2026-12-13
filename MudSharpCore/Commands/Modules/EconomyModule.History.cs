#nullable enable

using System.Globalization;
using System.Text;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Framework;

namespace MudSharp.Commands.Modules;

internal partial class EconomyModule
{
	private static void EconomyHistory(ICharacter actor, StringStack command)
	{
		const string usage = "Use economy history from <yyyy-MM-dd> to <yyyy-MM-dd> [zone <zone>] [currency <currency>]. The end date is exclusive.";
		DateTime? since = null;
		DateTime? until = null;
		long? zoneId = null;
		long? currencyId = null;
		while (!command.IsFinished)
		{
			var field = command.PopForSwitch();
			switch (field)
			{
				case "from" when !command.IsFinished && DateTime.TryParseExact(command.PopSpeech(), "yyyy-MM-dd",
					CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var start):
					since = start;
					break;
				case "to" when !command.IsFinished && DateTime.TryParseExact(command.PopSpeech(), "yyyy-MM-dd",
					CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var end):
					until = end;
					break;
				case "zone" when !command.IsFinished:
					if (!TryResolveAnalyticsZone(actor, command.PopSpeech(), true, out zoneId)) return;
					break;
				case "currency" when !command.IsFinished:
					if (!TryResolveAnalyticsCurrency(actor, command.PopSpeech(), out currencyId)) return;
					break;
				default:
					actor.Send(usage);
					return;
			}
		}

		if (since is null || until is null || since.Value >= until.Value || until.Value - since.Value > TimeSpan.FromDays(365.25 * 20))
		{
			actor.Send(usage + " The range must be valid and no longer than 20 years.");
			return;
		}

		var report = actor.Gameworld.EconomyAnalytics.BrowseJournalHistory(since.Value, until.Value, zoneId,
			currencyId, 500);
		if (report.Rows.Count == 0)
		{
			actor.Send("No retained economic history exists for that range. Partial daily or monthly edge buckets are excluded when the request cuts through them.");
			return;
		}

		var output = new StringBuilder();
		foreach (var row in report.Rows)
		{
			var currency = actor.Gameworld.Currencies.Get(row.CurrencyId);
			var granularity = row.Granularity switch
			{
				EconomicJournalBucketGranularity.Detail => "daily detail",
				EconomicJournalBucketGranularity.Day => "daily aggregate",
				_ => "monthly aggregate"
			};
			var native = currency?.Describe(row.Amount, CurrencyDescriptionPatternType.ShortDecimal) ?? row.Amount.ToString(actor);
			var global = row.GlobalBaseValue.ToString("N2", actor);
			output.AppendLine($"{row.BucketUtc:yyyy-MM-dd} {granularity} | {row.Activity.DescribeEnum()} ({row.Classification}) | {currency?.Name ?? $"Currency #{row.CurrencyId}"} {native} | global base {global} | {row.Entries.ToString("N0", actor)} entries{(row.PcInvolved ? " | PC-involved" : "")}{(row.AttributionType is null ? " | attribution unavailable" : $" | {row.AttributionType} #{row.AttributionId}")}");
		}
		if (report.Truncated) output.AppendLine("Results are capped at 500 rows. Narrow the date range or add a zone/currency filter.");
		output.AppendLine("Daily and monthly rows are complete UTC buckets; partial edge buckets are omitted. Monthly history no longer contains account or FutureProg attribution.");
		actor.Send(output.ToString());
	}
}
