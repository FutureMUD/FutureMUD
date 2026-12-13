#nullable enable

using System;
using System.Globalization;
using System.Collections.Generic;

namespace MudSharp.Economy.Analytics;

public sealed record EconomyRetentionWindow(long ZoneId, long? FinancialPeriodId, long? CalendarId, int? MudYear, int? MudMonth, int? MudWeek, DateTime? PeriodStartUtc);

/// <summary>Retention horizons measured from the original event in real UTC time.</summary>
public sealed record EconomyRetentionPolicy(int DetailDays, int DailyYears, int? MonthlyYears)
{
	public IReadOnlyList<EconomyRetentionWindow> OpenWindows { get; init; } = [];

	public const string Setting = "EconomyHistoryRetention";
	public const string DefaultSetting = "90 2 10";

	public DateTime DetailCutoff(DateTime utc) => utc.Date.AddDays(-Math.Min(DetailDays, (utc.Date - DateTime.MinValue).Days));

	// Promote and expire only complete calendar months.
	private static DateTime MonthCutoff(DateTime utc, int years) =>
		new(Math.Max(1, utc.Year - years), utc.Year <= years ? 1 : utc.Month, 1, 0, 0, 0, DateTimeKind.Utc);

	public DateTime DailyCutoff(DateTime utc) => MonthCutoff(utc, DailyYears);
	public DateTime? MonthlyCutoff(DateTime utc) => MonthlyYears.HasValue ? MonthCutoff(utc, MonthlyYears.Value) : null;

	public static bool TryParse(string? value, out EconomyRetentionPolicy policy)
	{
		policy = null!;
		var parts = (value ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);
		if (parts.Length != 3 || !Positive(parts[0], out var days) || !Positive(parts[1], out var years) ||
		    days > 365L * years) return false;
		int? monthly = null;
		if (!string.Equals(parts[2], "forever", StringComparison.OrdinalIgnoreCase))
		{
			if (!Positive(parts[2], out var limit) || limit < years) return false;
			monthly = limit;
		}

		policy = new EconomyRetentionPolicy(days, years, monthly);
		return true;
	}

	private static bool Positive(string text, out int number) =>
		int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out number) && number > 0;

	public string ToSetting() => FormattableString.Invariant($"{DetailDays} {DailyYears} {MonthlyYears?.ToString(CultureInfo.InvariantCulture) ?? "forever"}");
}
