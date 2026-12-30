#nullable enable

using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using MudSharp.Framework.Units;
using MudSharp.Models;
using System;
using System.Linq;
using System.Reflection;

namespace MudSharp_Unit_Tests;

[TestClass]
public class CoreDataSeederUnitsTests
{
	private static FuturemudDatabaseContext BuildContext()
	{
		DbContextOptions<FuturemudDatabaseContext> options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString())
			.ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
			.Options;
		return new FuturemudDatabaseContext(options);
	}

	private static void SeedUnitsOfMeasure(FuturemudDatabaseContext context)
	{
		typeof(CoreDataSeeder)
			.GetMethod("SeedUnitsOfMeasure", BindingFlags.Static | BindingFlags.NonPublic)!
			.Invoke(null, [context]);
		context.SaveChanges();
	}

	[TestMethod]
	public void SeedUnitsOfMeasure_RerunReusesFixedIdentifiersAndRefreshesStockFields()
	{
		using FuturemudDatabaseContext context = BuildContext();
		SeedUnitsOfMeasure(context);
		var ids = context.UnitsOfMeasure.Select(x => x.Id).ToArray();
        var abbreviation = context.UnitsOfMeasure.Find(1L)!.PrimaryAbbreviation;
		context.UnitsOfMeasure.Find(1L)!.PrimaryAbbreviation = "broken";
		context.SaveChanges();

		SeedUnitsOfMeasure(context);

		CollectionAssert.AreEquivalent(ids, context.UnitsOfMeasure.Select(x => x.Id).ToArray());
		Assert.AreEqual(abbreviation, context.UnitsOfMeasure.Find(1L)!.PrimaryAbbreviation);
	}
}
