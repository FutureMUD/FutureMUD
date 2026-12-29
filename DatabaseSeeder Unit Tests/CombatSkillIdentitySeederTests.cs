#nullable enable

using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Models;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class CombatSkillIdentitySeederTests
{
	[TestMethod]
	[DataRow(false, false)]
	[DataRow(true, true)]
	[DataRow(true, false)]
	[DataRow(false, true)]
	public void SeedUniversalSkills_TrackingInBothPackages_ReusesEachSkillAndCapAcrossPasses(
		bool combatGerunds, bool travelGerunds)
	{
		using var context = SkillCheckSeederFixture.CreateContext();
		context.TraitDefinitions.Add(new TraitDefinition { Name = "Tracking" });
		context.TraitDefinitions.Add(new TraitDefinition { Name = "Run" });
		foreach (var name in combatGerunds
			         ? new[] { "Blocking", "Dodging", "Wrestling", "Warding" }
			         : new[] { "Block", "Dodge", "Subdue", "Ward" })
		{
			context.TraitDefinitions.Add(new TraitDefinition { Name = name, Expression = new TraitExpression
			{
				Name = $"{name} Skill Cap", Expression = "62"
			} });
		}

		var riding = context.TraitDefinitions.Single(x => x.Name == "Riding");
		var driving = context.TraitDefinitions.Single(x => x.Name == "Driving");
		if (travelGerunds)
		{
			context.TraitDefinitions.Single(x => x.Name == "Armour Use").Name = "Carrying";
		}

		if (!travelGerunds)
		{
			riding.Name = "Ride";
			driving.Name = "Drive";
		}

		riding.TraitGroup = "Athletic";
		driving.TraitGroup = "Professional";
		context.SaveChanges();
		var pairs = new (string First, string Second, CheckType Check)[]
		{
			("Block", "Blocking", CheckType.BlockCheck),
			("Dodge", "Dodging", CheckType.DodgeCheck),
			("Subdue", "Wrestling", CheckType.StruggleFreeFromGrapple),
			("Ward", "Warding", CheckType.Ward),
			("Ride", "Riding", CheckType.MountControlCheck),
			("Drive", "Driving", CheckType.VehicleChargeCheck)
		};
		var initial = context.TraitDefinitions.ToDictionary(x => x.Name);
		var answers = new Dictionary<string, string> { ["parryoption"] = "yes" };
		var seeder = new CombatSeeder();
		for (var pass = 0; pass < 2; pass++)
		{
			var skills = seeder.SeedUniversalSkills(context, answers);
			seeder.SeedChecks(context, answers, skills);
			context.ChangeTracker.Clear();
			var traits = context.TraitDefinitions.Include(x => x.Expression).ToList();
			var checks = context.Checks.Include(x => x.TraitExpression)
				.ToDictionary(x => (CheckType)x.Type, x => x.TraitExpression.Expression);
			foreach (var (first, second, check) in pairs)
			{
				var original = initial.GetValueOrDefault(first) ?? initial[second];
				var current = traits.Single(x => x.Name == first || x.Name == second);
				Assert.AreEqual(original.Id, current.Id);
				Assert.AreEqual(original.ExpressionId, current.ExpressionId);
				Assert.AreEqual(original.TraitGroup, current.TraitGroup);
				Assert.AreEqual(original.Id, skills[original.Name].Id);
				StringAssert.Matches(checks[check], new Regex($@":{original.Id}\b"));
			}

			Assert.AreEqual("70", traits.Single(x => x.Name is "Dual-Wielding" or "Dual-Wield").Expression.Expression);
			Assert.AreEqual("70", traits.Single(x => x.Name is "Parrying" or "Parry").Expression.Expression);
			Assert.IsFalse(traits.Any(x => x.Name == "Small-Blade"));
		}
	}
}
