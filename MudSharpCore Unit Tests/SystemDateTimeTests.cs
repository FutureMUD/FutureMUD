using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class SystemDateTimeTests
{
    /// <summary>
    /// Tests cultures with ambiguous or uncommon date patterns.
    /// </summary>
    [TestMethod]
    public void GetDateOrder_AmbiguousOrUncommonPatterns_ReturnsExpected()
    {
        // Arrange
        // Custom culture with unique pattern
        CultureInfo customCulture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        customCulture.DateTimeFormat.ShortDatePattern = "yyyyMMdd"; // YearFirst without separators
        customCulture.DateTimeFormat.MonthDayPattern = "MMdd"; // MonthFirst without separators
        customCulture.DateTimeFormat.YearMonthPattern = "yyMM";
        DateUtilities.DateOrder resultCustom = DateUtilities.GetDateOrder(customCulture);
        Assert.AreEqual(DateUtilities.DateOrder.YearFirst, resultCustom, "CustomCulture with 'MMdd' in MonthDayPattern should be YearFirst.");

        // Culture with only month and day in MonthDayPattern
        CultureInfo monthDayOnlyCulture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        monthDayOnlyCulture.DateTimeFormat.MonthDayPattern = "MM/dd";
        monthDayOnlyCulture.DateTimeFormat.YearMonthPattern = "MM/yy";
        DateUtilities.DateOrder resultMonthDayOnly = DateUtilities.GetDateOrder(monthDayOnlyCulture);
        Assert.AreEqual(DateUtilities.DateOrder.MonthFirst, resultMonthDayOnly, "CustomCulture with 'MM/dd' in MonthDayPattern should be MonthFirst.");

        // Culture with only day and month in MonthDayPattern
        CultureInfo dayMonthOnlyCulture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        dayMonthOnlyCulture.DateTimeFormat.MonthDayPattern = "dd/MM";
        dayMonthOnlyCulture.DateTimeFormat.YearMonthPattern = "MM/yy";
        DateUtilities.DateOrder resultDayMonthOnly = DateUtilities.GetDateOrder(dayMonthOnlyCulture);
        Assert.AreEqual(DateUtilities.DateOrder.DayFirst, resultDayMonthOnly, "CustomCulture with 'dd/MM' in MonthDayPattern should be DayFirst.");
    }

    /// <summary>
    /// Tests cultures with invalid date patterns.
    /// </summary>
    [TestMethod]
    public void GetDateOrder_InvalidPattern_ThrowsException()
    {
        // Arrange
        CultureInfo invalidCulture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        invalidCulture.DateTimeFormat.ShortDatePattern = "HH:mm:ss"; // Time pattern without date components
        invalidCulture.DateTimeFormat.MonthDayPattern = "HH:mm"; // Time pattern without date components
        invalidCulture.DateTimeFormat.YearMonthPattern = "HH:mm"; // Time pattern without date components

        Assert.ThrowsExactly<InvalidOperationException>(() => DateUtilities.GetDateOrder(invalidCulture));
    }

    /// <summary>
    /// Helper method to determine if a culture is expected to be MonthFirst.
    /// Adjust this method based on known MonthFirst cultures.
    /// </summary>
    /// <param name="cultureName">Culture name string.</param>
    /// <returns>True if MonthFirst, else False.</returns>
    private bool IsCultureExpectedToBeMonthFirst(string cultureName)
    {
        // List of cultures that use MonthFirst ordering based on MonthDayPattern
        string[] monthFirstCultures = new[]
        {
                "en-US",
                "en-CA"
				// Add more if necessary
			};

        return Array.Exists(monthFirstCultures, c => c.Equals(cultureName, StringComparison.OrdinalIgnoreCase));
    }
}
