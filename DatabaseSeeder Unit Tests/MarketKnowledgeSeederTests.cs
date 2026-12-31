#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using DatabaseSeeder;
using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using MudSharp.Framework.Revision;
using MudSharp.Models;
using MudSharp.RPG.Checks;
using EditableItem = MudSharp.Models.EditableItem;

namespace MudSharp_Unit_Tests;

[TestClass]
public class MarketKnowledgeSeederTests
{
	private static FuturemudDatabaseContext Context(bool paper = false)
	{
		var db = new FuturemudDatabaseContext(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), x => x.EnableNullChecks(false)).Options);
		db.Accounts.Add(new Account { Id = 1 });
		db.FutureProgs.AddRange(new FutureProg { Id = 1, FunctionName = "AlwaysTrue" },
			new FutureProg { Id = 2, FunctionName = "AlwaysFalse" });
		db.TraitDefinitions.Add(new TraitDefinition { Id = 7, Type = 0, Name = "Appraisal" });
		db.StaticConfigurations.Add(new StaticConfiguration { SettingName = "AppraiseCommandSkill", Definition = "7" });
		db.SaveChanges();
		if (paper) AddWritingSupplies(db);
		return db;
	}

	private static void AddWritingSupplies(FuturemudDatabaseContext db)
	{
		static EditableItem Current() => new() { RevisionStatus = (int)RevisionStatus.Current };
		var holdable = new GameItemComponentProto { Id = 10, Type = "Holdable", Name = "Holdable", EditableItem = Current() };
		var sheet = new GameItemComponentProto { Id = 11, Type = "PaperSheet", Name = "Paper_A4", EditableItem = Current() };
		var pencil = new GameItemComponentProto { Id = 12, Type = "Pencil", Name = "Pencil_Black", EditableItem = Current() };
		db.GameItemComponentProtos.AddRange(holdable, sheet, pencil);
		var paper = new GameItemProto { Id = 20, Name = "sheet", MaterialId = 30, EditableItem = Current() };
		paper.GameItemProtosGameItemComponentProtos.Add(new GameItemProtosGameItemComponentProtos { GameItemComponent = sheet });
		db.GameItemProtos.Add(paper);
		db.Materials.AddRange(new Material { Id = 30, Name = "paper" }, new Material { Id = 31, Name = "wood" });
		db.SaveChanges();
	}

	private static string Setting(FuturemudDatabaseContext db, string name) =>
		db.StaticConfigurations.Single(x => x.SettingName == name).Definition;

	[TestMethod]
	public void FreshInstall_CreatesPrivateScoutingAndUsableReport_WithSafeChecks()
	{
		using var db = Context(true);
		db.StaticConfigurations.AddRange(
			new StaticConfiguration { SettingName = "MarketKnowledgeDecayStagesPerDay", Definition = "0.5" },
			new StaticConfiguration { SettingName = "MarketKnowledgeRules", Definition = "<MarketKnowledge version='1' custom='yes' />" });
		db.SaveChanges();
		var seeder = new MarketKnowledgeSeeder();
		Assert.AreEqual(ShouldSeedResult.ReadyToInstall, seeder.ShouldSeedData(db));
		seeder.SeedData(db, new Dictionary<string, string>());
		db.ChangeTracker.Clear();

		Assert.AreEqual("true", Setting(db, "MarketKnowledgeEnabled"));
		Assert.AreEqual("0.5", Setting(db, "MarketKnowledgeDecayStagesPerDay"));
		Assert.AreEqual("<MarketKnowledge version='1' custom='yes' />", Setting(db, "MarketKnowledgeRules"));
		var project = db.Projects.Include(x => x.ProjectPhases).ThenInclude(x => x.ProjectLabourRequirements)
			.ThenInclude(x => x.ProjectLabourImpacts).Single(x => x.Name == "Scout a market");
		Assert.AreEqual(project.Id.ToString(), Setting(db, "MarketScoutingProjectId"));
		Assert.AreEqual("personal", project.Type);
		Assert.AreEqual("1", XElement.Parse(project.Definition).Element("CanInitiateProg")!.Value);
		var labour = project.ProjectPhases.Single().ProjectLabourRequirements.Single();
		Assert.AreEqual("endless", labour.Type);
		Assert.AreEqual(7L, (long)XElement.Parse(labour.Definition).Element("RequiredTrait")!);
		Assert.AreEqual("MarketScouting", labour.ProjectLabourImpacts.Single().Type);
		Assert.AreEqual(0.0, labour.ProjectLabourImpacts.Single().MinimumHoursForImpactToKickIn);

		var checks = db.Checks.Include(x => x.CheckTemplate).ThenInclude(x => x.CheckTemplateDifficulties)
			.Include(x => x.TraitExpression).ToList();
		foreach (var type in new[] { CheckType.MarketAppraisalCheck, CheckType.MarketOutlookCheck })
		{
			var check = checks.Single(x => x.Type == (int)type);
			Assert.AreEqual(MarketCheckDefaults.Formula(type), check.TraitExpression.Expression);
			Assert.AreEqual("Standard", check.CheckTemplate.CheckMethod);
			Assert.IsFalse(check.CheckTemplate.ImproveTraits);
			Assert.IsFalse(check.CheckTemplate.CanBranchIfTraitMissing);
			Assert.AreEqual(11, check.CheckTemplate.CheckTemplateDifficulties.Count);
			Assert.AreEqual((short)(type == CheckType.MarketAppraisalCheck ? FailIfTraitMissingType.FailIfAnyMissing :
				FailIfTraitMissingType.DoNotFail), check.CheckTemplate.FailIfTraitMissingMode);
		}
		var craft = db.Crafts.Include(x => x.CraftInputs).Include(x => x.CraftTools).Include(x => x.CraftProducts)
			.Include(x => x.CraftPhases).Single();
		Assert.AreEqual("Market Report", craft.Name);
		Assert.AreEqual(1L, craft.CanUseProgId);
		Assert.AreEqual("BlankPaper", craft.CraftInputs.Single().InputType);
		Assert.AreEqual(20L, (long)XElement.Parse(craft.CraftInputs.Single().Definition).Element("TargetItemId")!);
		Assert.AreEqual("WritingTool", craft.CraftTools.Single().ToolType);
		Assert.AreEqual(100, (int)XElement.Parse(craft.CraftTools.Single().Definition).Element("Uses")!);
		Assert.IsFalse(craft.CraftTools.Single().UseToolDuration);
		Assert.AreEqual("MarketReport", craft.CraftProducts.Single().ProductType);
		var reportId = (long)XElement.Parse(craft.CraftProducts.Single().Definition).Element("Prototype")!;
		var report = db.GameItemProtos.Include(x => x.GameItemProtosGameItemComponentProtos)
			.ThenInclude(x => x.GameItemComponent).Single(x => x.Id == reportId);
		CollectionAssert.AreEquivalent(new[] { "Holdable", "MarketReport" },
			report.GameItemProtosGameItemComponentProtos.Select(x => x.GameItemComponent.Type).ToArray());
		Assert.AreEqual(1, craft.CraftPhases.Count);
	}

	[TestMethod]
	public void Rerun_PreservesBuilderChangesAndCustomChecks()
	{
		using var db = Context(true);
		var seeder = new MarketKnowledgeSeeder();
		seeder.SeedData(db, new Dictionary<string, string>());
		var enabled = db.StaticConfigurations.Single(x => x.SettingName == "MarketKnowledgeEnabled");
		enabled.Definition = "false";
		var check = db.Checks.Include(x => x.TraitExpression).Single(x => x.Type == (int)CheckType.MarketAppraisalCheck);
		check.TraitExpression.Expression = "variable + 7";
		db.Crafts.Single().Name = "Builder's report";
		db.SaveChanges();
		Assert.AreEqual(ShouldSeedResult.MayAlreadyBeInstalled, seeder.ShouldSeedData(db));
		seeder.SeedData(db, new Dictionary<string, string>());
		MarketKnowledgeCheckSeeder.EnsureChecks(db);
		Assert.AreEqual("false", enabled.Definition);
		Assert.AreEqual("variable + 7", check.TraitExpression.Expression);
		Assert.AreEqual(1, db.Crafts.Count());
		Assert.AreEqual(1, db.Projects.Count());
	}

	[TestMethod]
	public void MissingSupplies_InstallsScoutingAndAllowsLaterReportWithoutReenabling()
	{
		using var db = Context();
		var seeder = new MarketKnowledgeSeeder();
		seeder.SeedData(db, new Dictionary<string, string>());
		Assert.IsFalse(db.Crafts.Any());
		Assert.IsTrue(db.Projects.Any());
		db.StaticConfigurations.Single(x => x.SettingName == "MarketKnowledgeEnabled").Definition = "false";
		db.SaveChanges();
		AddWritingSupplies(db);
		Assert.AreEqual(ShouldSeedResult.ReadyToInstall, seeder.ShouldSeedData(db));
		seeder.SeedData(db, new Dictionary<string, string>());
		Assert.AreEqual("false", Setting(db, "MarketKnowledgeEnabled"));
		Assert.AreEqual(1, db.Crafts.Count());
		Assert.AreEqual(1, db.Projects.Count());
	}

	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void SkillInstallers_CreateTheSameNonTrainingMarketChecks(bool useSkillPackage)
	{
		using var db = SkillCheckSeederFixture.CreateContext();
		SkillCheckSeederFixture.SeedChecks(db, useSkillPackage);
		db.ChangeTracker.Clear();
		foreach (var type in new[] { CheckType.MarketAppraisalCheck, CheckType.MarketOutlookCheck })
		{
			var check = db.Checks.Include(x => x.CheckTemplate).Include(x => x.TraitExpression).Single(x => x.Type == (int)type);
			Assert.AreEqual(MarketCheckDefaults.TemplateName(type), check.CheckTemplate.Name);
			Assert.AreEqual(MarketCheckDefaults.Formula(type), check.TraitExpression.Expression);
			Assert.IsFalse(check.CheckTemplate.ImproveTraits);
			Assert.IsFalse(check.CheckTemplate.CanBranchIfTraitMissing);
		}
	}

	[TestMethod]
	public void ConflictingProject_FailsBeforeChangingSettingsOrChecks()
	{
		using var db = Context();
		db.Projects.Add(new Project { Id = 9, RevisionNumber = 0, Name = "Scout a market", Type = "personal",
			EditableItem = new EditableItem { RevisionStatus = (int)RevisionStatus.Current } });
		db.SaveChanges();
		Assert.ThrowsExactly<InvalidOperationException>(() => new MarketKnowledgeSeeder().SeedData(db, new Dictionary<string, string>()));
		Assert.IsFalse(db.Checks.Any());
		Assert.IsFalse(db.StaticConfigurations.Any(x => x.SettingName == "MarketKnowledgeEnabled"));
	}
}
