#nullable enable

using DatabaseSeeder;
using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp_Unit_Tests;

[TestClass]
public class SeederDependencyRegistryTests
{
	[TestMethod]
	public void DependencyPlan_ForAllSeeders_IsCompleteAndAcyclic()
	{
		var seeders = GetSeeders();

		SeederDependencyPlan plan = SeederMetadataRegistry.GetDependencyPlan(seeders);

		Assert.AreEqual(0, plan.Errors.Count, string.Join(Environment.NewLine, plan.Errors));
		Assert.AreEqual(seeders.Count, plan.OrderedSeeders.Count);
		Assert.AreEqual(seeders.Count, plan.OrderedSeeders.Select(x => x.GetType()).Distinct().Count());
	}

	[TestMethod]
	public void DependencyPlan_PlacesSharedFoundationsBeforeTheirConsumers()
	{
		SeederDependencyPlan plan = SeederMetadataRegistry.GetDependencyPlan(GetSeeders());
		Dictionary<Type, int> positions = plan.OrderedSeeders
			.Select((seeder, index) => new { SeederType = seeder.GetType(), Index = index })
			.ToDictionary(x => x.SeederType, x => x.Index);

		Assert.IsTrue(positions[typeof(UsefulSeeder)] < positions[typeof(CombatSeeder)]);
		Assert.IsTrue(positions[typeof(CoreDataSeeder)] < positions[typeof(EconomySeeder)]);
		CollectionAssert.DoesNotContain(SeederMetadataRegistry.GetMetadata(new EconomySeeder()).RequiredSeederTypes.ToList(), typeof(UsefulSeeder));
		Assert.IsTrue(positions[typeof(AnimalSeeder)] < positions[typeof(MythicalAnimalSeeder)]);
		Assert.IsTrue(positions[typeof(MythicalAnimalSeeder)] < positions[typeof(SupernaturalSeeder)]);
	}

	[TestMethod]
	public void CombatMetadata_ReportsItsSharedSkillAndCoreTagRequirements()
	{
		SeederMetadata metadata = SeederMetadataRegistry.GetMetadata(new CombatSeeder());
		using var context = SkillCheckSeederFixture.CreateContext();
		var before = metadata.Prerequisites.Select(x => x.IsSatisfied(context)).ToArray();
		CoreTagCatalogue.Ensure(context);
		var newlySatisfied = metadata.Prerequisites.Where((x, i) => !before[i] && x.IsSatisfied(context)).ToArray();
		Assert.AreEqual(1, newlySatisfied.Length);
		var satisfied = metadata.Prerequisites.Where(x => x.IsSatisfied(context)).ToArray();
		context.Improvers.Single(x => x.Name == "Skill Improver").Name = "Other Improver";
		context.SaveChanges();
		Assert.IsTrue(satisfied.Any(x => !x.IsSatisfied(context)));
		CollectionAssert.DoesNotContain(metadata.RequiredSeederTypes.ToList(), typeof(UsefulSeeder));
		CollectionAssert.Contains(metadata.RequiredSeederTypes.ToList(), typeof(CoreDataSeeder));
	}

	[TestMethod]
	public void CombatSeeder_RefusesDirectExecutionWhenItsMetadataPrerequisitesAreMissing()
	{
		DbContextOptions<FuturemudDatabaseContext> options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString())
			.Options;
		using var context = new FuturemudDatabaseContext(options);

		string result = new CombatSeeder().SeedData(context, new Dictionary<string, string>());

		Assert.IsFalse(string.IsNullOrWhiteSpace(result));
		Assert.IsFalse(context.Checks.Any());
		Assert.IsFalse(context.RacesWeaponAttacks.Any());
	}

	private static List<IDatabaseSeeder> GetSeeders()
	{
		Type seederInterface = typeof(IDatabaseSeeder);
		return typeof(CoreDataSeeder).Assembly
			.GetTypes()
			.Where(x => !x.IsAbstract && seederInterface.IsAssignableFrom(x))
			.Select(Activator.CreateInstance)
			.OfType<IDatabaseSeeder>()
			.ToList();
	}
}
