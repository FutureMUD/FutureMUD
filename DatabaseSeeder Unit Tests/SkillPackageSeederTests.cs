#nullable enable

using DatabaseSeeder.Seeders;
using ExpressionEngine;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Models;
using MudSharp.RPG.Checks;
using System.Linq;
using System.Text.RegularExpressions;

namespace MudSharp_Unit_Tests;

[TestClass]
public class SkillPackageSeederTests
{
	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void CraftChecks_UseTheRecipeSkillForOutcomeAndKeepQualityIndependent(bool useSkillPackage)
	{
		using var context = SkillCheckSeederFixture.CreateContext();
		SkillCheckSeederFixture.SeedChecks(context, useSkillPackage);
		context.ChangeTracker.Clear();
		var checks = context.Checks
			.Include(x => x.TraitExpression)
			.Include(x => x.CheckTemplate)
			.Where(x => x.Type == (int)CheckType.CraftOutcomeCheck || x.Type == (int)CheckType.CraftQualityCheck)
			.ToDictionary(x => (CheckType)x.Type);
		var outcome = checks[CheckType.CraftOutcomeCheck];
		var quality = checks[CheckType.CraftQualityCheck];
		Assert.AreNotEqual(outcome.TraitExpressionId, quality.TraitExpressionId);

		var target = new Expression(outcome.TraitExpression.Expression);
		var qualityTarget = new Expression(quality.TraitExpression.Expression);
		foreach (var skill in new[] { 20.0, 60.0, 85.0 })
		{
			Assert.AreEqual(1.5 * skill, target.EvaluateDoubleWith(("variable", skill)), 1e-8);
			Assert.AreEqual(useSkillPackage ? skill : 50.0, qualityTarget.EvaluateDoubleWith(("variable", skill)), 1e-8);
		}

		Assert.IsTrue(outcome.CheckTemplate.ImproveTraits);
		Assert.IsTrue(outcome.MaximumDifficultyForImprovement >= (int)Difficulty.Insane);
	}

	[TestMethod]
	[DataRow("Ride", "Riding", true)]
	[DataRow("Drive", "Driving", false)]
	[DataRow("Block", "Blocking", false)]
	[DataRow("Dodge", "Dodging", true)]
	[DataRow("Subdue", "Wrestling", false)]
	[DataRow("Ward", "Warding", false)]
	public void ResolveSeededSkillName_ChangedNamingPreference_ReusesTheExistingSkill(
		string imperative, string gerund, bool useGerund)
	{
		var existing = new TraitDefinition { Name = useGerund ? imperative : gerund, Type = 0 };
		SkillPackageSeeder.SkillDetails details = new(gerund, imperative, "Combat", "70", "General", "General", true, 1.0);

		Assert.AreEqual(existing.Name,
			SkillPackageSeeder.ResolveSeededSkillNameForTesting([existing], details, useGerund));
	}

	[TestMethod]
	[DataRow(true, "Dodging")]
	[DataRow(false, "Dodge")]
	public void ResolveSeededSkillName_BothSpellingsExist_PreservesTheSelectedIdentity(bool gerund, string name)
	{
		TraitDefinition[] existing = [new() { Name = "Dodge" }, new() { Name = "Dodging" }];
		SkillPackageSeeder.SkillDetails details = new("Dodging", "Dodge", "Combat", "70", "General", "General", true, 1.0);
		Assert.AreEqual(name, SkillPackageSeeder.ResolveSeededSkillNameForTesting(existing, details, gerund));
	}

	[TestMethod]
	public void ResolveSeededSkillName_NonGerundEndurance_PreservesArmAttribute()
	{
		TraitDefinition[] existing = [new TraitDefinition { Name = "Endurance", Type = 1 }];
		SkillPackageSeeder.SkillDetails details = new(
			"Enduring", "Endurance", "Athletic", "con", "General", "General", true, 1.0);

		string result = SkillPackageSeeder.ResolveSeededSkillNameForTesting(existing, details, useGerund: false);

		Assert.AreEqual("Enduring", result);
		Assert.AreEqual(1, existing[0].Type);
	}

	[TestMethod]
	public void ResolveSeededSkillName_WhenBothNamesCollide_UsesStableSkillSuffix()
	{
		TraitDefinition[] existing = [new TraitDefinition { Name = "Perception", Type = 1 }];
		SkillPackageSeeder.SkillDetails details = new(
			"Perception", "Perception", "Perception", "per", "General", "General", true, 1.0);

		string result = SkillPackageSeeder.ResolveSeededSkillNameForTesting(existing, details, useGerund: false);

		Assert.AreEqual("Perception Skill", result);
	}

	[TestMethod]
	public void ResolveSeededSkillName_RerunReusesAlternateSkill()
	{
		TraitDefinition[] existing =
		[
			new TraitDefinition { Name = "Endurance", Type = 1 },
			new TraitDefinition { Name = "Enduring", Type = 0 }
		];
		SkillPackageSeeder.SkillDetails details = new(
			"Enduring", "Endurance", "Athletic", "con", "General", "General", true, 1.0);

		string result = SkillPackageSeeder.ResolveSeededSkillNameForTesting(existing, details, useGerund: false);

		Assert.AreEqual("Enduring", result);
	}

	[TestMethod]
	public void SkillPackageChecks_DefersOnlyTrapCheckTypesToTrapSeeder()
	{
		string source = SeederSourceTestHelper.ReadSeederSource("SkillPackageSeeder.cs");
		var handledCheckTypes = Regex.Matches(source, @"case\s+CheckType\.(?<name>\w+)")
			.Select(x => x.Groups["name"].Value)
			.ToHashSet(System.StringComparer.Ordinal);
		var deferredTrapCheckTypes = new[]
		{
			CheckType.SetTrapCheck,
			CheckType.SpotTrapCheck,
			CheckType.SearchForTrapCheck,
			CheckType.AvoidTrapCheck,
			CheckType.DisarmTrapCheck,
			CheckType.DispelTrapCheck,
			CheckType.EscapeTrapCheck
		};

		foreach (CheckType checkType in System.Enum.GetValues<CheckType>())
		{
			Assert.IsTrue(handledCheckTypes.Contains(checkType.ToString()),
				$"SkillPackageSeeder must explicitly account for {checkType}.");
		}

		foreach (CheckType checkType in deferredTrapCheckTypes)
		{
			StringAssert.Contains(source, "TrapSeeder owns the optional trap skill and its check formulas.");
			Assert.IsTrue(handledCheckTypes.Contains(checkType.ToString()));
		}
	}
}
