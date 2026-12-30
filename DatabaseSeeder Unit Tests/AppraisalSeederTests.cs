#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using DatabaseSeeder;
using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.Models;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class AppraisalSeederTests
{
	private static FuturemudDatabaseContext Context()
	{
		var context = new FuturemudDatabaseContext(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), x => x.EnableNullChecks(false)).Options);
		context.TraitDefinitions.AddRange(
			new TraitDefinition { Id = 3, Type = 1, Name = "Intelligence" },
			new TraitDefinition { Id = 4, Type = 0, Name = "Weaver", DecoratorId = 2, ImproverId = 3 });
		context.FutureProgs.AddRange(new FutureProg { Id = 1, FunctionName = "AlwaysTrue" },
			new FutureProg { Id = 2, FunctionName = "AlwaysFalse" });
		context.Checks.Add(new Check { Type = (int)CheckType.AppraiseItemCheck, CheckTemplateId = 22 });
		context.SaveChanges();
		return context;
	}

	[TestMethod]
	public void OptIn_InstallsOneProfessionalSkillAndOneInactiveExample_ThenHonoursBuilderChanges()
	{
		Assert.AreEqual("false", DefaultStaticSettings.DefaultStaticConfigurations["AppraisalEnabled"]);
		using var db = Context();
		db.Accounts.Add(new Account { Id = 1 });
		db.GameItemProtosGameItemComponentProtos.Add(new GameItemProtosGameItemComponentProtos
		{
			GameItemProto = new GameItemProto { Id = 9, ShortDescription = "a sheet of paper",
				EditableItem = new EditableItem { RevisionStatus = 4 } },
			GameItemComponent = new GameItemComponentProto { Id = 12, Name = "Paper_A4" }
		});
		db.SaveChanges();
		var seeder = new AppraisalSeeder();
		Assert.AreEqual(ShouldSeedResult.ReadyToInstall, seeder.ShouldSeedData(db));
		seeder.SeedData(db, new Dictionary<string, string>());
		db.ChangeTracker.Clear();
		var skill = db.TraitDefinitions.Single(x => x.Name == "Appraisal");
		Assert.AreEqual("Professional", skill.TraitGroup);
		Assert.AreEqual(2L, skill.TeachableProgId);
		Assert.AreEqual(2L, skill.AvailabilityProgId);
		Assert.AreEqual(skill.Id.ToString(), db.StaticConfigurations.Single(x => x.SettingName == "AppraiseCommandSkill").Definition);
		var commercial = db.Checks.Include(x => x.TraitExpression).Single(x => x.Type == (int)CheckType.CommercialAppraisalCheck);
		Assert.AreEqual(22L, commercial.CheckTemplateId);
		Assert.AreEqual(CommercialAppraisalDefaults.Formula, commercial.TraitExpression.Expression);
		var recipe = db.Crafts.Include(x => x.CraftInputs).Single();
		Assert.AreEqual(2L, recipe.CanUseProgId);
		Assert.AreEqual(2L, recipe.AppearInCraftsListProgId);
		var dressing = recipe.CraftInputs.Single();
		Assert.AreEqual("Dressing", dressing.InputType);
		var xml = XElement.Parse(dressing.Definition);
		Assert.AreEqual(9L, (long)xml.Element("Prototype")!);
		var finish = xml.Element("Counterfeit")!;
		CollectionAssert.AreEquivalent(new[] { (long)finish.Attribute("Skin")!, (long)finish.Attribute("Revealed")! },
			db.GameItemSkins.Where(x => x.ItemProtoId == 9 && x.Quality == null && !x.IsPublic).Select(x => x.Id).ToArray());
		var enable = db.StaticConfigurations.Single(x => x.SettingName == "AppraisalEnabled");
		Assert.AreEqual("true", enable.Definition);
		enable.Definition = "false";
		recipe.Name = "A builder's own craft";
		db.SaveChanges();
		Assert.AreEqual(ShouldSeedResult.MayAlreadyBeInstalled, seeder.ShouldSeedData(db));
		seeder.SeedData(db, new Dictionary<string, string>());
		Assert.AreEqual("false", enable.Definition);
		Assert.AreEqual(1, db.Crafts.Count());
		Assert.AreEqual(2, db.GameItemSkins.Count());
	}

	[TestMethod]
	public void ConfiguredSkillAndRules_ArePreservedWithoutKickstart()
	{
		using var db = Context();
		db.StaticConfigurations.AddRange(new StaticConfiguration { SettingName = "AppraiseCommandSkill", Definition = "4" },
			new StaticConfiguration { SettingName = "AppraisalRules", Definition = "<Appraisal hours='24' />" });
		db.SaveChanges();
		new AppraisalSeeder().SeedData(db, new Dictionary<string, string>());
		Assert.AreEqual(2, db.TraitDefinitions.Count());
		Assert.AreEqual("4", db.StaticConfigurations.Single(x => x.SettingName == "AppraiseCommandSkill").Definition);
		Assert.AreEqual("<Appraisal hours='24' />", db.StaticConfigurations.Single(x => x.SettingName == "AppraisalRules").Definition);
		Assert.IsFalse(db.Crafts.Any());
		Assert.IsFalse(db.GameItemSkins.Any());
	}

	[TestMethod]
	public void SimpleSkills_SeparateCommercialAndUnboundPhysicalChecks()
	{
		using var db = new FuturemudDatabaseContext(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), x => x.EnableNullChecks(false)).Options);
		typeof(SkillSeeder).GetMethod("SeedChecks", BindingFlags.Instance | BindingFlags.NonPublic)!
			.Invoke(new SkillSeeder(), [db, new Dictionary<string, string> { ["branching"] = "yes" }]);
		var check = db.Checks.Include(x => x.TraitExpression).Include(x => x.CheckTemplate)
			.Single(x => x.Type == (int)CheckType.CommercialAppraisalCheck);
		Assert.IsTrue(check.CheckTemplate.ImproveTraits);
		Assert.AreEqual(CommercialAppraisalDefaults.Formula, check.TraitExpression.Expression);
		Assert.AreEqual("50", db.Checks.Include(x => x.TraitExpression)
			.Single(x => x.Type == (int)CheckType.AppraiseItemCheck).TraitExpression.Expression);
		Assert.AreEqual("50", db.Checks.Include(x => x.TraitExpression)
			.Single(x => x.Type == (int)CheckType.StyleCharacteristicCheck).TraitExpression.Expression);
		check.TraitExpression.Expression = "variable + 17";
		db.SaveChanges();
		typeof(SkillSeeder).GetMethod("SeedChecks", BindingFlags.Instance | BindingFlags.NonPublic)!
			.Invoke(new SkillSeeder(), [db, new Dictionary<string, string> { ["branching"] = "yes" }]);
		Assert.AreEqual("variable + 17", check.TraitExpression.Expression);
		Assert.IsFalse(db.TraitDefinitions.Any());
	}
}
