#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using CultureInfo = System.Globalization.CultureInfo;
using System.Linq;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Framework.Revision;
using MudSharp.GameItems;
using MudSharp.GameItems.Inventory.Plans;
using MudSharp.Models;
using MudSharp.RPG.Checks;

namespace DatabaseSeeder.Seeders;

/// <summary>Optional, additive market knowledge setup. Installed content becomes builder-owned.</summary>
public sealed class MarketKnowledgeSeeder : IFoundationSeeder
{
	internal const string Installed = "MarketKnowledgeSeedVersion";
	internal const string ReportInstalled = "MarketKnowledgeReportSeedVersion";
	internal const string ProjectName = "Scout a market";
	internal const string RecipeName = "Market Report";
	internal const string ReportComponentName = "Market Knowledge Report Surface";
	internal const string ReportItemName = "Market Knowledge Report";
	internal const string PencilItemName = "Market Knowledge Writing Pencil";

	public int SortOrder => 100020;
	public string Name => "Market Knowledge";
	public string Tagline => "Enable market scouting, reports and commercial opportunity discovery.";
	public string FullDescription => "Installs the market knowledge checks and a private scouting project using the configured Appraisal skill. " +
		"Where stock paper and writing implements are available it also installs a report prototype and recipe. " +
		"Builders still select which markets and commercial sites to publish.";
	public IEnumerable<(string Id, string Question, Func<FuturemudDatabaseContext, IReadOnlyDictionary<string, string>, bool> Filter,
		Func<string, FuturemudDatabaseContext, (bool Success, string error)> Validator)> SeederQuestions => [];

	internal static bool HasAppraisalSkill(FuturemudDatabaseContext context)
	{
		var binding = context.StaticConfigurations.FirstOrDefault(x => x.SettingName == "AppraiseCommandSkill")?.Definition;
		return long.TryParse(binding, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) && id > 0 &&
		       context.TraitDefinitions.Any(x => x.Id == id && x.Type == 0);
	}

	public ShouldSeedResult ShouldSeedData(FuturemudDatabaseContext context)
	{
		if (!HasAppraisalSkill(context) || !context.Accounts.Any() ||
		    !context.FutureProgs.Any(x => x.FunctionName == "AlwaysFalse") ||
		    !context.FutureProgs.Any(x => x.FunctionName == "AlwaysTrue"))
			return ShouldSeedResult.PrerequisitesNotMet;
		if (!context.StaticConfigurations.Any(x => x.SettingName == Installed))
			return ShouldSeedResult.ReadyToInstall;
		// A later installation of the stock paper catalogue can complete the optional recipe.
		return !context.StaticConfigurations.Any(x => x.SettingName == ReportInstalled) && ReportMaterials(context) is not null &&
		       !ReportNamesInUse(context)
			? ShouldSeedResult.ReadyToInstall : ShouldSeedResult.MayAlreadyBeInstalled;
	}

	public string SeedData(FuturemudDatabaseContext context, IReadOnlyDictionary<string, string> questionAnswers)
	{
		var status = ShouldSeedData(context);
		if (status == ShouldSeedResult.MayAlreadyBeInstalled)
			return "Market Knowledge is already installed. Builder settings and content were preserved.";
		if (status != ShouldSeedResult.ReadyToInstall)
			throw new InvalidOperationException("Install Commercial Appraisal and the Core account and AlwaysFalse prog first.");

		var installed = context.StaticConfigurations.Any(x => x.SettingName == Installed);
		var skillId = long.Parse(context.StaticConfigurations.Single(x => x.SettingName == "AppraiseCommandSkill").Definition,
			CultureInfo.InvariantCulture);
		var projectSetting = context.StaticConfigurations.SingleOrDefault(x => x.SettingName == "MarketScoutingProjectId");
		var projectId = 0L;
		if (!installed && projectSetting is not null &&
		    (!long.TryParse(projectSetting.Definition, NumberStyles.Integer, CultureInfo.InvariantCulture, out projectId) ||
		     projectId < 0 || projectId > 0 && !context.Projects.Any(x => x.Id == projectId && x.Type == "personal" &&
		         x.EditableItem.RevisionStatus == (int)RevisionStatus.Current &&
		         x.ProjectPhases.Any(p => p.ProjectLabourRequirements.Any(l => l.ProjectLabourImpacts.Any(i => i.Type == "MarketScouting"))))))
			throw new InvalidOperationException("The configured MarketScoutingProjectId is invalid. Review it before installing.");
		if (!installed && projectId == 0 &&
		    context.Projects.Any(x => x.Name == ProjectName))
			throw new InvalidOperationException("A project named Scout a market already exists. Set MarketScoutingProjectId to the intended personal project before installing.");

		using var transaction = context.Database.IsRelational() && context.Database.CurrentTransaction is null
			? context.Database.BeginTransaction() : null;
		StaticConfiguration Setting(string name, string value)
		{
			var existing = context.StaticConfigurations.Local.FirstOrDefault(x => x.SettingName == name) ??
			               context.StaticConfigurations.SingleOrDefault(x => x.SettingName == name);
			if (existing is not null) return existing;
			var setting = new StaticConfiguration { SettingName = name, Definition = value };
			context.StaticConfigurations.Add(setting);
			return setting;
		}

		if (!installed)
		{
			MarketKnowledgeCheckSeeder.EnsureChecks(context);
			var configuredProject = Setting("MarketScoutingProjectId", "0");
			if (projectId == 0)
			{
				var project = SeedProject(context, skillId);
				context.SaveChanges();
				configuredProject.Definition = project.Id.ToString(CultureInfo.InvariantCulture);
			}
			Setting("MarketKnowledgeRules", "<MarketKnowledge version=\"1\" />");
			Setting("MarketKnowledgeDecayStagesPerDay", "1");
			Setting("MarketKnowledgeEnabled", "false").Definition = "true";
			Setting(Installed, "1");
			context.SaveChanges();
		}

		var report = false;
		if (!context.StaticConfigurations.Any(x => x.SettingName == ReportInstalled) &&
		    !ReportNamesInUse(context) && ReportMaterials(context) is { } materials)
		{
			SeedReport(context, skillId, materials);
			Setting(ReportInstalled, "1");
			context.SaveChanges();
			report = true;
		}
		transaction?.Commit();
		return "Market Knowledge is enabled. " + (report
			? "The market report prototype and recipe were installed."
			: "Report setup is pending or already present. Stock paper and writing tools are required, and existing names are preserved.") +
			" Configure markets and publication in the market editor.";
	}

	private static EditableItem Revision(long account, DateTime now) => new()
	{
		RevisionNumber = 0, RevisionStatus = (int)RevisionStatus.Current, BuilderAccountId = account,
		BuilderDate = now, BuilderComment = "Stock market knowledge setup", ReviewerAccountId = account,
		ReviewerDate = now, ReviewerComment = "Stock market knowledge setup"
	};

	private static Project SeedProject(FuturemudDatabaseContext context, long skill)
	{
		var account = context.Accounts.Min(x => x.Id);
		var no = context.FutureProgs.Single(x => x.FunctionName == "AlwaysFalse").Id;
		var yes = context.FutureProgs.Single(x => x.FunctionName == "AlwaysTrue").Id;
		var project = new Project
		{
			Id = (context.Projects.Max(x => (long?)x.Id) ?? 0) + 1, RevisionNumber = 0,
			EditableItem = Revision(account, DateTime.UtcNow), Type = "personal", Name = ProjectName,
			AppearInJobsList = false,
			Definition = new XElement("Project",
				new XElement("Tagline", "Survey a market through regular visits to its trading district."),
				new XElement("AppearInProjectListProg", no), new XElement("CanInitiateProg", yes),
				new XElement("WhyCannotInitiateProg", 0), new XElement("OnStartProg", 0),
				new XElement("OnFinishProg", 0), new XElement("OnCancelProg", 0),
				new XElement("CanCancelProg", 0), new XElement("WhyCannotCancelProg", 0)).ToString()
		};
		var phase = new ProjectPhase { Project = project, PhaseNumber = 1, Description = "Survey the market." };
		var labour = new ProjectLabourRequirement
		{
			ProjectPhase = phase, Name = "Market scouting", Type = "endless",
			Description = "Visit traders and assemble a current picture of the market.",
			TotalProgressRequired = 1, MaximumSimultaneousWorkers = 1,
			Definition = new XElement("Labour", new XElement("Mandatory", true), new XElement("IsQualifiedProg", 0),
				new XElement("RequiredTrait", skill), new XElement("MinimumTraitValue", 0.0001m),
				new XElement("TraitCheckDifficulty", (int)Difficulty.Automatic)).ToString()
		};
		labour.ProjectLabourImpacts.Add(new ProjectLabourImpact
		{
			Name = "Market scouting", Description = "Survey the selected market while working in its district.",
			Type = "MarketScouting", MinimumHoursForImpactToKickIn = 0, Definition = "<Impact />"
		});
		phase.ProjectLabourRequirements.Add(labour);
		project.ProjectPhases.Add(phase);
		context.Projects.Add(project);
		return project;
	}

	private sealed record Materials(long Paper, long PaperMaterial, GameItemComponentProto Holdable, long? Pen,
		GameItemComponentProto? PencilComponent, long? Wood);

	private static bool ReportNamesInUse(FuturemudDatabaseContext context) =>
		context.Crafts.Any(x => x.Name == RecipeName) ||
		context.GameItemComponentProtos.Any(x => x.Name == ReportComponentName) ||
		context.GameItemProtos.Any(x => x.UniqueName == ReportItemName);

	private static Materials? ReportMaterials(FuturemudDatabaseContext context)
	{
		var paper = context.GameItemProtosGameItemComponentProtos
			.Where(x => x.GameItemComponent.Name == "Paper_A4" && x.GameItemComponent.Type == "PaperSheet" &&
			            x.GameItemComponent.EditableItem.RevisionStatus == (int)RevisionStatus.Current &&
			            x.GameItemProto.EditableItem.RevisionStatus == (int)RevisionStatus.Current)
			.Select(x => new { x.GameItemProto.Id, x.GameItemProto.MaterialId }).Distinct().Take(2).ToList();
		var holdable = context.GameItemComponentProtos.Where(x => x.Type == "Holdable" &&
			x.EditableItem.RevisionStatus == (int)RevisionStatus.Current).OrderBy(x => x.Id).FirstOrDefault();
		if (paper.Count != 1 || holdable is null) return null;
		var pen = context.GameItemProtosGameItemComponentProtos
			.Where(x => (x.GameItemComponent.Type == "Biro" || x.GameItemComponent.Type == "Pencil") &&
			            x.GameItemComponent.EditableItem.RevisionStatus == (int)RevisionStatus.Current &&
			            x.GameItemProto.GameItemProtosGameItemComponentProtos.Any(y => y.GameItemComponent.Type == "Holdable") &&
			            x.GameItemProto.EditableItem.RevisionStatus == (int)RevisionStatus.Current)
			.Select(x => x.GameItemProtoId).OrderBy(x => x).FirstOrDefault();
		if (pen > 0) return new Materials(paper[0].Id, paper[0].MaterialId, holdable, pen, null, null);
		var pencil = context.GameItemComponentProtos.Where(x => x.Type == "Pencil" && x.Name == "Pencil_Black" &&
			x.EditableItem.RevisionStatus == (int)RevisionStatus.Current).Take(2).ToList();
		var wood = context.Materials.Where(x => x.Name == "wood" || x.Name == "pine" || x.Name == "oak")
			.OrderBy(x => x.Id).Select(x => x.Id).FirstOrDefault();
		if (pencil.Count != 1 || wood == 0 || context.GameItemProtos.Any(x => x.UniqueName == PencilItemName))
			return null;
		return new Materials(paper[0].Id, paper[0].MaterialId, holdable, null, pencil[0], wood);
	}

	private static void SeedReport(FuturemudDatabaseContext context, long skill, Materials materials)
	{
		var account = context.Accounts.Min(x => x.Id);
		var now = DateTime.UtcNow;
		var nextItem = (context.GameItemProtos.Max(x => (long?)x.Id) ?? 0) + 1;
		var component = new GameItemComponentProto
		{
			Id = (context.GameItemComponentProtos.Max(x => (long?)x.Id) ?? 0) + 1,
			RevisionNumber = 0, EditableItem = Revision(account, now), Name = ReportComponentName,
			Type = "MarketReport", Description = "A written market report with a dated survey.", Definition = "<Definition />"
		};
		context.GameItemComponentProtos.Add(component);
		var report = Item(nextItem++, ReportItemName, "a market report", "A sheet prepared for a written market report.",
			materials.PaperMaterial, component);
		context.GameItemProtos.Add(report);
		if (materials.Pen is null)
		{
			var pencil = Item(nextItem, PencilItemName, "a black pencil", "A simple black writing pencil.",
				materials.Wood!.Value, null);
			pencil.GameItemProtosGameItemComponentProtos.Add(new GameItemProtosGameItemComponentProtos
			{
				GameItemProto = pencil, GameItemComponent = materials.PencilComponent!
			});
			context.GameItemProtos.Add(pencil);
		}
		var yes = context.FutureProgs.Single(x => x.FunctionName == "AlwaysTrue").Id;
		var craft = new Craft
		{
			Id = (context.Crafts.Max(x => (long?)x.Id) ?? 0) + 1, RevisionNumber = 0,
			EditableItem = Revision(account, now), Name = RecipeName,
			Blurb = "Write a dated copy of your market survey.", Category = "Paper", ActionDescription = "writing a market report",
			ActiveCraftItemSdesc = "a partly written market report", Interruptable = true, FailPhase = 1,
			CheckTraitId = skill, CheckDifficulty = (int)Difficulty.Normal, FailThreshold = (int)Outcome.MinorFail,
			IsPracticalCheck = true, CheckQualityWeighting = 1, InputQualityWeighting = 1, ToolQualityWeighting = 1,
			QualityFormula = "5 + (outcome/3) + (variable/20)", AppearInCraftsListProgId = yes, CanUseProgId = yes
		};
		craft.CraftInputs.Add(new CraftInput
		{
			InputType = "BlankPaper", OriginalAdditionTime = now, InputQualityWeight = 1,
			Definition = new XElement("Definition", new XElement("TargetItemId", materials.Paper),
				new XElement("Quantity", 1), new XElement("RequireEmptyLiquidContainer", false)).ToString()
		});
		craft.CraftTools.Add(new CraftTool
		{
			ToolType = "WritingTool", OriginalAdditionTime = now, ToolQualityWeight = 1,
			DesiredState = (int)DesiredItemState.Held, UseToolDuration = false,
			Definition = new XElement("Definition", new XElement("Uses", 100)).ToString()
		});
		craft.CraftPhases.Add(new CraftPhase
		{
			PhaseNumber = 1, PhaseLengthInSeconds = 30,
			Echo = "$0 write|writes the market figures on $i1.", FailEcho = "$0 smudge|smudges the figures on $i1."
		});
		craft.CraftProducts.Add(new CraftProduct
		{
			ProductType = "MarketReport", OriginalAdditionTime = now, IsFailProduct = false,
			Definition = new XElement("Definition", new XElement("Prototype", report.Id)).ToString()
		});
		context.Crafts.Add(craft);

		GameItemProto Item(long id, string uniqueName, string brief, string full, long material, GameItemComponentProto? surface)
		{
			var item = new GameItemProto
			{
				Id = id, RevisionNumber = 0, Name = uniqueName == ReportItemName ? "report" : "pencil",
				UniqueName = uniqueName, Keywords = uniqueName == ReportItemName ? "market report paper" : "black pencil writing",
				MaterialId = material, EditableItem = Revision(account, now), Size = (int)SizeCategory.Tiny,
				Weight = 1, ReadOnly = false, BaseItemQuality = (int)ItemQuality.Standard,
				ShortDescription = brief, FullDescription = full, LongDescription = brief + " lies here."
			};
			item.GameItemProtosGameItemComponentProtos.Add(new GameItemProtosGameItemComponentProtos
			{
				GameItemProto = item, GameItemComponent = materials.Holdable
			});
			if (surface is not null)
				item.GameItemProtosGameItemComponentProtos.Add(new GameItemProtosGameItemComponentProtos
				{
					GameItemProto = item, GameItemComponent = surface
				});
			return item;
		}
	}
}
