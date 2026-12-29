#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body.Traits;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.Models;
using MudSharp.RPG.Checks;
using TraitDefinition = MudSharp.Models.TraitDefinition;
using TraitExpression = MudSharp.Models.TraitExpression;

namespace MudSharp_Unit_Tests;

[TestClass]
public class CombatEscapeCheckSeederTests
{
	private static double RollTarget(TraitExpression formula, params (long Id, double Score)[] skills)
	{
		var world = new Mock<IFuturemud>();
		var owner = new Mock<IHaveTraits>();
		foreach (var (id, value) in skills)
		{
			var trait = Mock.Of<ITraitDefinition>(x => x.Id == id);
			world.Setup(x => x.Traits.Get(id)).Returns(trait);
			owner.Setup(x => x.TraitValue(trait, TraitBonusContext.None)).Returns(value);
		}

		return new MudSharp.Body.Traits.TraitExpression(formula, world.Object).Evaluate(owner.Object);
	}

	private static Dictionary<CheckType, TraitExpression> ReadChecks(FuturemudDatabaseContext context)
	{
		context.ChangeTracker.Clear();
		return context.Checks.Include(x => x.TraitExpression)
			.ToDictionary(x => (CheckType)x.Type, x => x.TraitExpression);
	}

	[TestMethod]
	[DataRow("Running", "Wrestling")]
	[DataRow("Run", "Subdue")]
	[DataRow("Athletics", "Wrestle")]
	public void SeedChecks_EscapeRollsUseSkillValuesAndOnlyTheCaptiveGetsAFloor(string movement, string wrestling)
	{
		using var context = SkillCheckSeederFixture.CreateContext();
		foreach (var name in new[] { movement, wrestling, "Dodge", "Block", "Brawling", "Ward", "Throwing" })
		{
			if (name != "Athletics") context.TraitDefinitions.Add(new TraitDefinition { Name = name });
		}

		context.SaveChanges();
		var skills = context.TraitDefinitions.Where(x => x.Type == (int)TraitType.Skill)
			.ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);
		new CombatSeeder().SeedChecks(context, new Dictionary<string, string> { ["parryoption"] = "no" }, skills);
		var checks = ReadChecks(context);
		var run = skills[movement].Id;
		var veteran = skills["Veterancy"].Id;
		foreach (var type in new[] { CheckType.FleeMeleeCheck, CheckType.OpposeFleeMeleeCheck,
			         CheckType.FleeMovementMountedCheck, CheckType.FleeMovementUnmountedCheck,
			         CheckType.PursuitMovementMountedCheck, CheckType.PursuitMovementUnmountedCheck })
		{
			var formula = checks[type];
			Assert.AreEqual(0.0, RollTarget(formula, (run, 0), (veteran, 0)), type.ToString());
			Assert.AreEqual(20.0, RollTarget(formula, (run, 20), (veteran, 0)), type.ToString());
			Assert.AreEqual(35.0, RollTarget(formula, (run, 20), (veteran, 30)), type.ToString());
		}

		var skill = skills[wrestling].Id;
		foreach (var (escape, hold) in new[]
		         {
			         (CheckType.StruggleFreeFromGrapple, CheckType.OpposeStruggleFreeFromGrapple),
			         (CheckType.BreakoutCheck, CheckType.OpposeBreakoutCheck)
		         })
		{
			Assert.AreEqual(10.0, RollTarget(checks[escape], (skill, 0)));
			Assert.AreEqual(10.0, RollTarget(checks[escape], (skill, 7)));
			Assert.AreEqual(0.0, RollTarget(checks[hold], (skill, 0)));
			Assert.AreEqual(7.0, RollTarget(checks[hold], (skill, 7)));
			Assert.AreEqual(40.0, RollTarget(checks[escape], (skill, 40)));
		}

		Assert.AreEqual(0.0, RollTarget(checks[CheckType.InitiateGrapple], (skill, 0)));
	}

	[TestMethod]
	public void RepairLegacyEscapeChecks_OnlyCorrectsUnmodifiedStockAndPreservesIdentityOnRerun()
	{
		using var context = SkillCheckSeederFixture.CreateContext();
		var run = context.TraitDefinitions.Single(x => x.Name == "Athletics").Id;
		var veteran = context.TraitDefinitions.Single(x => x.Name == "Veterancy").Id;
		var old = $"running:{run} + (0.5 * {veteran})";
		var template = context.CheckTemplates.Single(x => x.Name == "Skill Check");
		Check Add(CheckType type, string expression)
		{
			var check = new Check
			{
				Type = (int)type, CheckTemplate = template,
				TraitExpression = new TraitExpression { Name = $"{type.DescribeEnum(true)} Formula", Expression = expression }
			};
			context.Checks.Add(check);
			return check;
		}

		var fix = Add(CheckType.FleeMeleeCheck, old);
		Add(CheckType.OpposeFleeMeleeCheck, old + " + 5");
		var shared = Add(CheckType.FleeMovementMountedCheck, old);
		context.Checks.Add(new Check { Type = (int)CheckType.GenericSkillCheck, CheckTemplate = template,
			TraitExpression = shared.TraitExpression });
		var duration = Add(CheckType.FleeMovementUnmountedCheck, old);
		context.MagicSpells.Add(new MagicSpell
		{
			Name = "Wind at Your Back", EffectDurationExpression = duration.TraitExpression
		});
		Add(CheckType.PursuitMovementMountedCheck, old).TraitExpression.Name = "My own formula";
		const string key = "CombatMovementSpeedExpression";
		context.StaticConfigurations.Add(new StaticConfiguration { SettingName = key, Definition = "baseSpeed * (1 + (0.1 * degree))" });
		context.SaveChanges();
		var identity = fix.TraitExpressionId;
		context.ChangeTracker.Clear();
		Assert.AreEqual(2, CombatSeeder.RepairLegacyEscapeChecks(context));
		context.SaveChanges();
		var checks = ReadChecks(context);
		Assert.AreEqual(identity, checks[CheckType.FleeMeleeCheck].Id);
		Assert.AreEqual(0.0, RollTarget(checks[CheckType.FleeMeleeCheck], (run, 0), (veteran, 0)));
		Assert.AreEqual(old + " + 5", checks[CheckType.OpposeFleeMeleeCheck].Expression);
		Assert.AreEqual(old, checks[CheckType.FleeMovementMountedCheck].Expression);
		Assert.AreEqual(old, checks[CheckType.FleeMovementUnmountedCheck].Expression);
		Assert.AreEqual(context.MagicSpells.Single().EffectDurationExpressionId, checks[CheckType.FleeMovementUnmountedCheck].Id);
		Assert.AreEqual(old, checks[CheckType.PursuitMovementMountedCheck].Expression);
		var timing = context.StaticConfigurations.Single(x => x.SettingName == key);
		Assert.AreEqual(DefaultStaticSettings.DefaultStaticConfigurations[key], timing.Definition);
		timing.Definition = "baseSpeed";
		context.SaveChanges();
		Assert.AreEqual(0, CombatSeeder.RepairLegacyEscapeChecks(context));
		Assert.AreEqual("baseSpeed", timing.Definition);
	}

	[TestMethod]
	public void SkillPackage_WritingBindingsRespectExistingSettingsAndFootingUsesBetterSkill()
	{
		using var context = SkillCheckSeederFixture.CreateContext();
		context.TraitDefinitions.AddRange(new TraitDefinition { Name = "Climb" }, new TraitDefinition { Name = "Balance" });
		context.StaticConfigurations.Add(new StaticConfiguration { SettingName = "LiteracySkillId", Definition = "0" });
		context.SaveChanges();
		var skills = context.TraitDefinitions.Where(x => x.Type == (int)TraitType.Skill).ToDictionary(x => x.Name);
		SkillPackageSeeder.BindWritingSkills(context, skills);
		SkillCheckSeederFixture.SeedChecks(context, true);
		var checks = ReadChecks(context);
		var settings = context.StaticConfigurations.ToDictionary(x => x.SettingName);
		Assert.AreEqual(skills["Literacy"].Id.ToString(), settings["LiteracySkillId"].Definition);
		Assert.AreEqual(skills["Handwriting"].Id.ToString(), settings["HandwritingSkillId"].Definition);
		settings["LiteracySkillId"].Definition = "723";
		context.SaveChanges();
		SkillPackageSeeder.BindWritingSkills(context, skills);
		Assert.AreEqual("723", settings["LiteracySkillId"].Definition);

		var climb = skills["Climb"].Id;
		var balance = skills["Balance"].Id;
		var footing = checks[CheckType.AvoidFallDueToWind];
		Assert.AreEqual(5.0, RollTarget(footing, (climb, 0), (balance, 0)));
		Assert.AreEqual(35.0, RollTarget(footing, (climb, 30), (balance, 0)));
		Assert.AreEqual(35.0, RollTarget(footing, (climb, 0), (balance, 30)));
		Assert.AreEqual(35.0, RollTarget(footing, (climb, 30), (balance, 30)));
	}
}
