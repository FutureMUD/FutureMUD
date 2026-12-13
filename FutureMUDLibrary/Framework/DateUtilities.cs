using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.TimeAndDate;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using TimeSpanParserUtil;

namespace MudSharp.Framework;

public static partial class DateUtilities
{
    private static TimeSpan GetAbsoluteTimeSpan(TimeSpan source)
    {
        return source == TimeSpan.MinValue ? TimeSpan.MaxValue : source.Duration();
    }

    private static string WithTimeSpanSign(string description, bool isNegative, bool brief = false)
    {
        return isNegative ? $"{(brief ? "-" : "negative ")}{description}" : description;
    }

    /// <summary>
    ///     Changes a TimeSpan to a "wordy" string representation of the time passed
    /// </summary>
    /// <param name="source">The source timespan</param>
    /// <param name="format">An optional IFormatProvider for number formatting</param>
    public static string Describe(this TimeSpan source, IFormatProvider format = null)
    {
        format ??= CultureInfo.InvariantCulture;
        List<string> sb = new();
        bool isNegative = source.Ticks < 0;

        if (isNegative)
        {
            source = GetAbsoluteTimeSpan(source);
        }

        if (source.TotalSeconds == 0)
        {
            return "nil";
        }

        if (source.TotalSeconds < 1)
        {
            return WithTimeSpanSign("less than a second", isNegative);
        }

        if (source.Days > 365)
        {
            int days = source.Days;
            int years = days / 365;
            sb.Add(string.Format(format, "{0:N0} year{1}", years, years == 1 ? "" : "s"));
            if (source.Days % 365 > 0)
            {
                sb.Add(string.Format(format, "{0:N0} day{1}", source.Days % 365, source.Days % 365 == 1 ? "" : "s"));
            }
        }
        else
        {
            if (source.Days > 0)
            {
                sb.Add(string.Format(format, "{0:N0} day{1}", source.Days, source.Days == 1 ? "" : "s"));
            }
        }

        if (source.Hours % 24 > 0)
        {
            sb.Add(string.Format(format, "{0:N0} hour{1}", source.Hours % 24, source.Hours % 24 == 1 ? "" : "s"));
        }

        if ((sb.Count <= 2) && (source.Minutes % 60 > 0))
        {
            sb.Add(string.Format(format, "{0:N0} minute{1}", source.Minutes % 60, source.Minutes % 60 == 1 ? "" : "s"));
        }

        if ((sb.Count <= 2) && (source.Seconds % 60 > 0))
        {
            sb.Add(string.Format(format, "{0:N0} second{1}", source.Seconds % 60, source.Seconds % 60 == 1 ? "" : "s"));
        }

        return WithTimeSpanSign(sb.ListToString(), isNegative);
    }

    /// <summary>
    /// Describes a duration in words, selecting millisecond, microsecond or nanosecond units below one second. Zero returns nil; negative durations are prefixed with negative. Numbers default to invariant culture.
    /// </summary>
    public static string DescribePrecise(this TimeSpan source, IFormatProvider format = null)
    {
        format ??= CultureInfo.InvariantCulture;
        List<string> sb = new();
        bool isNegative = source.Ticks < 0;

        if (isNegative)
        {
            source = GetAbsoluteTimeSpan(source);
        }

        if (source.TotalSeconds == 0)
        {
            return "nil";
        }

        if (source.TotalSeconds < 1)
        {
            if (source.TotalMilliseconds < 1)
            {
                if (source.TotalMicroseconds < 1)
                {
                    return WithTimeSpanSign(
                        string.Format(format, "{0:N0} nanosecond{1}", source.TotalNanoseconds, source.Nanoseconds == 1 ? "" : "s"),
                        isNegative);
                }

                return WithTimeSpanSign(
                    string.Format(format, "{0:N0} microsecond{1}", source.TotalMicroseconds, source.Microseconds == 1 ? "" : "s"),
                    isNegative);
            }

            return WithTimeSpanSign(
                string.Format(format, "{0:N0} millisecond{1}", source.TotalMilliseconds, source.Milliseconds == 1 ? "" : "s"),
                isNegative);
        }

        if (source.Days > 365)
        {
            int days = source.Days;
            int years = days / 365;
            sb.Add(string.Format(format, "{0:N0} year{1}", years, years == 1 ? "" : "s"));
            if (source.Days % 365 > 0)
            {
                sb.Add(string.Format(format, "{0:N0} day{1}", source.Days % 365, source.Days % 365 == 1 ? "" : "s"));
            }
        }
        else
        {
            if (source.Days > 0)
            {
                sb.Add(string.Format(format, "{0:N0} day{1}", source.Days, source.Days == 1 ? "" : "s"));
            }
        }

        if (source.Hours % 24 > 0)
        {
            sb.Add(string.Format(format, "{0:N0} hour{1}", source.Hours % 24, source.Hours % 24 == 1 ? "" : "s"));
        }

        if ((sb.Count <= 2) && (source.Minutes % 60 > 0))
        {
            sb.Add(string.Format(format, "{0:N0} minute{1}", source.Minutes % 60, source.Minutes % 60 == 1 ? "" : "s"));
        }

        if ((sb.Count <= 2) && (source.Seconds % 60 > 0))
        {
            sb.Add(string.Format(format, "{0:N0} second{1}", source.Seconds % 60, source.Seconds % 60 == 1 ? "" : "s"));
        }

        return WithTimeSpanSign(sb.ListToString(), isNegative);
    }

    /// <summary>
    /// Describes a duration with abbreviated units (y/d/h/m/s or ms/us/ns below one second). Zero returns nil; negative durations receive a minus sign. Numbers default to invariant culture.
    /// </summary>
    public static string DescribePreciseBrief(this TimeSpan source, IFormatProvider format = null)
    {
        format ??= CultureInfo.InvariantCulture;
        List<string> sb = new();
        bool isNegative = source.Ticks < 0;

        if (isNegative)
        {
            source = GetAbsoluteTimeSpan(source);
        }

        if (source.TotalSeconds == 0)
        {
            return "nil";
        }

        if (source.TotalSeconds < 1)
        {
            if (source.TotalMilliseconds < 1)
            {
                if (source.TotalMicroseconds < 1)
                {
                    return WithTimeSpanSign(string.Format(format, "{0:N0}ns", source.TotalNanoseconds), isNegative, true);
                }

                return WithTimeSpanSign(string.Format(format, "{0:N0}us", source.TotalMicroseconds), isNegative, true);
            }

            return WithTimeSpanSign(string.Format(format, "{0:N0}ms", source.TotalMilliseconds), isNegative, true);
        }

        if (source.Days > 365)
        {
            int days = source.Days;
            sb.Add(string.Format(format, "{0:N0}y", days / 365));
            if (source.Days % 365 > 0)
            {
                sb.Add($"{source.Days % 365:N0}d");
            }
        }
        else
        {
            if (source.Days > 0)
            {
                sb.Add(string.Format(format, "{0:N0}d", source.Days));
            }
        }

        if (source.Hours % 24 > 0)
        {
            sb.Add(string.Format(format, "{0:N0}h", source.Hours % 24));
        }

        if ((sb.Count <= 2) && (source.Minutes % 60 > 0))
        {
            sb.Add(string.Format(format, "{0:N0}m", source.Minutes % 60));
        }

        if ((sb.Count <= 2) && (source.Seconds % 60 > 0))
        {
            sb.Add(string.Format(format, "{0:N0}s", source.Seconds % 60));
        }

        return WithTimeSpanSign(sb.ListToString(), isNegative, true);
    }

    /// <summary>
    /// Describes calendar-aware year/month/week/day/hour/minute/second components in words with the supplied number format. Zero and subsecond values return less than a second; negative durations are prefixed with negative.
    /// </summary>
    public static string Describe(this MudTimeSpan source, IFormatProvider format = null)
    {
        format ??= CultureInfo.InvariantCulture;
        List<string> sb = new();
        bool isNegative = source.Milliseconds < 0;

        if (isNegative)
        {
            source = source.Inverse();
        }

        if (source.TotalSeconds == 0)
        {
            return "less than a second";
        }

        if (source.TotalSeconds < 1)
        {
            return WithTimeSpanSign("less than a second", isNegative);
        }

        if (source.Years > 0)
        {
            sb.Add(string.Format(format, "{0:N0} year{1}", source.Years, source.Years == 1 ? "" : "s"));
        }

        if (source.Months > 0)
        {
            sb.Add(string.Format(format, "{0:N0} month{1}", source.Months, source.Months == 1 ? "" : "s"));
        }

        if (source.Weeks > 0)
        {
            sb.Add(string.Format(format, "{0:N0} week{1}", source.Weeks, source.Weeks == 1 ? "" : "s"));
        }

        if (source.DayComponentOnly > 0)
        {
            sb.Add(string.Format(format, "{0:N0} day{1}", source.DayComponentOnly, source.DayComponentOnly == 1 ? "" : "s"));
        }

        if (source.HourComponentOnly > 0)
        {
            sb.Add(string.Format(format, "{0:N0} hour{1}", source.HourComponentOnly, source.HourComponentOnly == 1 ? "" : "s"));
        }

        if (source.MinuteComponentOnly > 0)
        {
            sb.Add(string.Format(format, "{0:N0} minute{1}", source.MinuteComponentOnly, source.MinuteComponentOnly == 1 ? "" : "s"));
        }

        if (source.SecondComponentOnly > 0)
        {
            sb.Add(string.Format(format, "{0:N0} second{1}", source.SecondComponentOnly, source.SecondComponentOnly == 1 ? "" : "s"));
        }

        return WithTimeSpanSign(sb.ListToString(), isNegative);
    }

    /// <summary>
    /// Converts a UTC date and time to the time zone associated with the character or account.
    /// </summary>
    public static DateTime GetLocalDate(this DateTime date, ICharacter character)
    {
        return TimeZoneInfo.ConvertTimeFromUtc(date, character.Account.TimeZone);
    }

    /// <summary>
    /// Converts a UTC date and time to the time zone associated with the character or account.
    /// </summary>
    public static DateTime GetLocalDate(this DateTime date, IAccount account)
    {
        return TimeZoneInfo.ConvertTimeFromUtc(date, account.TimeZone);
    }

    /// <summary>
    /// Formats a date in the character or account time zone, using the selected short or full date/time pattern.
    /// </summary>
    public static string GetLocalDateString(this DateTime date, ICharacter character, bool shortForm = false)
    {
        if (date == default)
        {
            return "Never";
        }

        if (date.Kind != DateTimeKind.Utc)
        {
            date = date.ToUniversalTime();
        }

        return date.GetLocalDate(character).ToString(shortForm ? "g" : "G", character);
    }

    /// <summary>
    /// Formats a date in the character or account time zone, using the selected short or full date/time pattern.
    /// </summary>
    public static string GetLocalDateString(this DateTime date, IAccount account, bool shortForm = false)
    {
        if (date == default)
        {
            return "Never";
        }
        if (date.Kind != DateTimeKind.Utc)
        {
            date = date.ToUniversalTime();
        }
        return date.GetLocalDate(account).ToString(shortForm ? "g" : "G", account);
    }

    public static bool TryParseDateTimeOrRelative(string text, IAccount account, bool allowRelative, out DateTime utcDateTime)
    {
        utcDateTime = default;
        if (string.IsNullOrWhiteSpace(text) || account is null)
        {
            return false;
        }

        if (DateTime.TryParse(text, account.Culture, DateTimeStyles.None, out DateTime parsed))
        {
            try
            {
                utcDateTime = parsed.Kind == DateTimeKind.Unspecified
                    ? TimeZoneInfo.ConvertTimeToUtc(parsed, account.TimeZone)
                    : parsed.ToUniversalTime();
                return true;
            }
            catch (ArgumentException)
            {
                utcDateTime = default;
                return false;
            }
        }

        if (!allowRelative)
        {
            return false;
        }

        try
        {
            if (!TimeSpanParser.TryParse(text, TimeSpanParserUtil.Units.Seconds, TimeSpanParserUtil.Units.Weeks, out TimeSpan timespan))
            {
                return false;
            }

            utcDateTime = DateTime.UtcNow + timespan;
            return true;
        }
        catch (Exception ex) when (ex is OverflowException or ArgumentOutOfRangeException)
        {
            return false;
        }
    }

    /// <summary>
    /// Returns a date that was the last Monday prior to or on this date
    /// </summary>
    /// <param name="date">The date in question</param>
    /// <returns>The last monday prior to this date, or the date if monday</returns>
    public static DateTime GetStartOfWeek(this DateTime date)
    {
        switch (date.DayOfWeek)
        {
            case DayOfWeek.Sunday:
                return date.Date.AddDays(-6);
            case DayOfWeek.Monday:
                return date.Date;
            case DayOfWeek.Tuesday:
                return date.Date.AddDays(-1);
            case DayOfWeek.Wednesday:
                return date.Date.AddDays(-2);
            case DayOfWeek.Thursday:
                return date.Date.AddDays(-3);
            case DayOfWeek.Friday:
                return date.Date.AddDays(-4);
            case DayOfWeek.Saturday:
                return date.Date.AddDays(-5);
            default:
                throw new ArgumentOutOfRangeException(nameof(date));
        }
    }

    /// <summary>
    /// Determines the date ordering for the given CultureInfo.
    /// Returns:
    /// - 1 if Year comes first (e.g., yyyy/MM/dd)
    /// - 2 if Month comes first (e.g., MM/dd/yyyy)
    /// - 3 if Day comes first (e.g., dd/MM/yyyy)
    /// </summary>
    public enum DateOrder
    {
        YearFirst = 1,
        MonthFirst,
        DayFirst
    }

    /// <summary>
    /// Determines the date ordering for the given CultureInfo based on MonthDayPattern, YearMonthPattern, and ShortDatePattern.
    /// Returns:
    /// - DateOrder.MonthFirst if the month appears before the day.
    /// - DateOrder.DayFirst if the day appears before the month.
    /// </summary>

    public static DateOrder GetDateOrder(CultureInfo culture)
    {
        if (culture == null)
        {
            throw new ArgumentNullException(nameof(culture));
        }

        // Attempt to determine order using MonthDayPattern
        string monthDayPattern = culture.DateTimeFormat.MonthDayPattern;
        DateOrder mdOrder = DateOrder.DayFirst;
        if (!string.IsNullOrWhiteSpace(monthDayPattern))
        {
            DateOrder? order = DetermineMonthDayOrder(monthDayPattern);
            if (order.HasValue)
            {
                mdOrder = order.Value;
            }
        }

        // Attempt to determine order using YearMonthPattern
        string yearMonthPattern = culture.DateTimeFormat.YearMonthPattern;
        DateOrder ymOrder = DateOrder.DayFirst;
        if (!string.IsNullOrWhiteSpace(yearMonthPattern))
        {
            DateOrder? order = DetermineMonthDayOrder(yearMonthPattern);
            if (order.HasValue)
            {
                ymOrder = order.Value;
            }
        }

        switch ((mdOrder, ymOrder))
        {
            // Nonsense values
            case (DateOrder.YearFirst, DateOrder.YearFirst):
            case (DateOrder.YearFirst, DateOrder.MonthFirst):
            case (DateOrder.YearFirst, DateOrder.DayFirst):
            case (DateOrder.MonthFirst, DateOrder.DayFirst):
            case (DateOrder.DayFirst, DateOrder.DayFirst):
            case (DateOrder.DayFirst, DateOrder.YearFirst):
                break;
            case (DateOrder.MonthFirst, DateOrder.YearFirst):
                return DateOrder.YearFirst;
            case (DateOrder.MonthFirst, DateOrder.MonthFirst):
                return DateOrder.MonthFirst;
            case (DateOrder.DayFirst, DateOrder.MonthFirst):
                return DateOrder.DayFirst;
        }

        // Fallback to ShortDatePattern
        string shortDatePattern = culture.DateTimeFormat.ShortDatePattern;
        if (!string.IsNullOrWhiteSpace(shortDatePattern))
        {
            DateOrder? order = DetermineMonthDayOrder(shortDatePattern);
            if (order.HasValue)
            {
                return order.Value;
            }
        }

        throw new InvalidOperationException("Unable to determine the date order for the provided culture.");
    }

    /// <summary>
    /// Determines the order of month and day in the given date pattern.
    /// Returns:
    /// - DateOrder.MonthFirst if month appears before day.
    /// - DateOrder.DayFirst if day appears before month.
    /// - null if unable to determine.
    /// </summary>
    private static DateOrder? DetermineMonthDayOrder(string pattern)
    {
        // Define a regex to match individual specifiers (e.g., "yyyy", "MM", "dd")
        Regex regex = new(@"(?<specifier>d+|M+|y+)", RegexOptions.IgnoreCase);
        MatchCollection matches = regex.Matches(pattern);

        // List to hold the sequence of month and day specifiers
        List<string> orderList = new();

        foreach (Match match in matches)
        {
            string spec = match.Groups["specifier"].Value.ToUpperInvariant();
            if (spec.StartsWith("M"))
            {
                if (!orderList.Contains("M"))
                {
                    orderList.Add("M");
                }
            }
            else if (spec.StartsWith("D"))
            {
                if (!orderList.Contains("D"))
                {
                    orderList.Add("D");
                }
            }
            else if (spec.StartsWith("Y"))
            {
                if (!orderList.Contains("Y"))
                {
                    orderList.Add("Y");
                }
            }
        }

        // Determine the order based on the first occurrence
        if (orderList.Count < 2)
        {
            // Not enough information to determine order
            return null;
        }

        if (orderList[0] == "Y" && orderList[1] == "M")
        {
            return DateOrder.YearFirst;
        }
        else if (orderList[0] == "M" && orderList[1] == "Y")
        {
            return DateOrder.MonthFirst;
        }
        else if (orderList[0] == "M" && orderList[1] == "D")
        {
            return DateOrder.MonthFirst;
        }
        else if (orderList[0] == "D" && orderList[1] == "M")
        {
            return DateOrder.DayFirst;
        }

        // If the order cannot be determined from the first two specifiers
        return null;
    }
}
