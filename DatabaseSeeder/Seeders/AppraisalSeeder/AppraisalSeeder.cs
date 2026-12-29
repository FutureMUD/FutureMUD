#nullable enable
using System;
using System.Collections.Generic;
using CultureInfo = System.Globalization.CultureInfo;
using System.Linq;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Framework.Revision;
using MudSharp.GameItems;
using MudSharp.Models;
using MudSharp.RPG.Checks;

namespace DatabaseSeeder.Seeders;

/// <summary>Opt-in once. After installation the world owns all settings, skins and recipes.</summary>
public sealed class AppraisalSeeder : IFoundationSeeder
{
	internal const string Installed = "AppraisalSeedVersion";
	private const string Sample = "Dress a sheet of paper";
	private const string Front = "Appraisal sample - polished paper";
	private const string Back = "Appraisal sample - exposed paper";
	public int SortOrder => 100010;
	public string Name => "Commercial Appraisal";
	public string Tagline => "Enable trained appraisal, disguised workmanship and optional purchase inspections.";
	public string FullDescription => "Enables commercial appraisal. Uses the configured skill or installs Appraisal, leaving skill grants and shop policies to builders. When a stock Kickstart sheet is available, adds two sample skins and a disabled dressing recipe. Existing settings and sample content become builder-owned after installation.";
	public IEnumerable<(string Id, string Question, Func<FuturemudDatabaseContext, IReadOnlyDictionary<string, string>, bool> Filter,
		Func<string, FuturemudDatabaseContext, (bool Success, string error)> Validator)> SeederQuestions => [];

	internal static bool HasSkills(FuturemudDatabaseContext context) =>
		context.Checks.Any(x => x.Type == (int)CheckType.AppraiseItemCheck) &&
		context.TraitDefinitions.Any(x => x.Type == 0 && x.ImproverId != null && x.DecoratorId > 0);

	public ShouldSeedResult ShouldSeedData(FuturemudDatabaseContext context)
	{
		if (context.StaticConfigurations.Any(x => x.SettingName == Installed)) return ShouldSeedResult.MayAlreadyBeInstalled;
		return HasSkills(context) && context.FutureProgs.Any(x => x.FunctionName == "AlwaysTrue") &&
		       context.FutureProgs.Any(x => x.FunctionName == "AlwaysFalse")
			? ShouldSeedResult.ReadyToInstall : ShouldSeedResult.PrerequisitesNotMet;
	}

	public string SeedData(FuturemudDatabaseContext context, IReadOnlyDictionary<string, string> questionAnswers)
	{
		if (ShouldSeedData(context) == ShouldSeedResult.MayAlreadyBeInstalled)
			return "Appraisal is already installed. No settings or records were changed.";
		if (ShouldSeedData(context) != ShouldSeedResult.ReadyToInstall)
			throw new InvalidOperationException("Install Core and a skill package before Commercial Appraisal.");

		using var transaction = context.Database.IsRelational() && context.Database.CurrentTransaction is null
			? context.Database.BeginTransaction() : null;
		StaticConfiguration Setting(string name, string fallback)
		{
			var existing = context.StaticConfigurations.SingleOrDefault(x => x.SettingName == name);
			if (existing is not null) return existing;
			var setting = new StaticConfiguration { SettingName = name, Definition = fallback };
			context.StaticConfigurations.Add(setting);
			return setting;
		}

		var yes = context.FutureProgs.First(x => x.FunctionName == "AlwaysTrue");
		var no = context.FutureProgs.First(x => x.FunctionName == "AlwaysFalse");
		var binding = Setting("AppraiseCommandSkill", "0");
		var skill = Bind(context, binding.Definition, yes, no);
		if (!context.Checks.Any(x => x.Type == (int)CheckType.CommercialAppraisalCheck))
		{
			var ordinary = context.Checks.Single(x => x.Type == (int)CheckType.AppraiseItemCheck);
			context.Checks.Add(new Check
			{
				Type = (int)CheckType.CommercialAppraisalCheck,
				CheckTemplateId = ordinary.CheckTemplateId,
				MaximumDifficultyForImprovement = (int)Difficulty.Impossible,
				TraitExpression = new TraitExpression
				{
					Name = "Commercial Appraisal Check Formula", Expression = CommercialAppraisalDefaults.Formula
				}
			});
		}

		context.SaveChanges();
		binding.Definition = skill.Id.ToString(CultureInfo.InvariantCulture);
		var rules = Setting("AppraisalRules", "<Appraisal />");
		if (rules.Definition == "<Appraisal />" &&
		    context.TraitDefinitions.FirstOrDefault(x => x.Type == 1 && x.Name == "Intelligence") is { } intelligence)
			rules.Definition = new XElement("Appraisal", new XAttribute("intelligence", intelligence.Id)).ToString();
		Setting("AppraisalDiscoveryProg", "0");
		Setting("AppraiseCommandRequiresSkill", "false");
		Setting("AppraisalEnabled", "false").Definition = "true";
		var example = SeedExample(context, yes.Id, no.Id, skill.Id);
		Setting(Installed, "1");
		context.SaveChanges();
		transaction?.Commit();
		return $"Enabled commercial appraisal with {skill.Name}. " + (example
			? "Two paper skins and a disabled dressing craft were installed." : "No unambiguous unclaimed Kickstart paper example was available.");
	}

	private static TraitDefinition Bind(FuturemudDatabaseContext context, string configured, FutureProg yes, FutureProg no)
	{
		if (!long.TryParse(configured, out var id) || id < 0)
			throw new InvalidOperationException("Correct the AppraiseCommandSkill setting before installation.");
		if (id > 0)
			return context.TraitDefinitions.SingleOrDefault(x => x.Id == id && x.Type == 0) ??
			       throw new InvalidOperationException("The configured appraisal skill could not be resolved.");

		var existing = context.TraitDefinitions.Where(x => x.Name == "Appraisal" || x.Name == "Appraise" || x.Name == "Appraising").ToList();
		if (existing.Count != 0)
			return existing.Count == 1 && existing[0].Type == 0 ? existing[0] :
				throw new InvalidOperationException("Set AppraiseCommandSkill explicitly to resolve conflicting appraisal traits.");

		var model = context.TraitDefinitions.Where(x => x.Type == 0 && x.ImproverId != null && x.DecoratorId > 0)
			.OrderByDescending(x => x.TraitGroup == "Professional")
			.ThenByDescending(x => x.TraitGroup == "General")
			.ThenBy(x => x.Id).First();
		var skill = new TraitDefinition
		{
			Name = "Appraisal", TraitGroup = "Professional", Type = 0, ImproverId = model.ImproverId,
			DecoratorId = model.DecoratorId, AvailabilityProg = no, LearnableProg = yes, TeachableProg = no,
			BranchMultiplier = 1, Hidden = false, ChargenBlurb = string.Empty, TeachDifficulty = 7, LearnDifficulty = 7,
			Expression = new TraitExpression { Name = "Commercial Appraisal Skill Cap", Expression = "99" }
		};
		context.TraitDefinitions.Add(skill);
		return skill;
	}

	private static bool SeedExample(FuturemudDatabaseContext context, long yes, long no, long skill)
	{
		var paper = context.GameItemProtosGameItemComponentProtos
			.Where(x => x.GameItemComponent.Name == "Paper_A4" && x.GameItemProto.ShortDescription == "a sheet of paper" &&
			            x.GameItemProto.EditableItem.RevisionStatus == (int)RevisionStatus.Current)
			.Select(x => x.GameItemProtoId).Distinct().Take(2).ToList();
		if (paper.Count != 1 || context.GameItemSkins.Any(x => x.Name == Front || x.Name == Back) ||
		    context.Crafts.Any(x => x.Name == Sample) || !context.Accounts.Any()) return false;

		var now = DateTime.UtcNow;
		var account = context.Accounts.Min(x => x.Id);
		EditableItem Revision() => new()
		{
			RevisionStatus = (int)RevisionStatus.Current, BuilderAccountId = account, ReviewerAccountId = account,
			BuilderDate = now, ReviewerDate = now, BuilderComment = "Commercial appraisal sample", ReviewerComment = "Stock example"
		};
		var front = (context.GameItemSkins.Max(x => (long?)x.Id) ?? 0) + 1;
		var revealed = front + 1;
		void Skin(long id, string name, string brief, string full) => context.GameItemSkins.Add(new GameItemSkin
		{
			Id = id, ItemProtoId = paper[0], Name = name, ShortDescription = brief, FullDescription = full,
			EditableItem = Revision(), IsPublic = false, CanUseSkinProgId = yes
		});
		Skin(front, Front, "a sheet of fine satin-finished paper",
			"The pale sheet has an even sheen. Light slides across its smooth surface and its edges are neatly squared.");
		Skin(revealed, Back, "a sheet of ordinary paper with a polished face",
			"The gloss stops just short of one corner. Beneath it the loose fibres and uneven thickness are easy to see.");
		var craft = new Craft
		{
			Id = (context.Crafts.Max(x => (long?)x.Id) ?? 0) + 1, EditableItem = Revision(), Name = Sample,
			Blurb = "Burnish a single sheet to give it the appearance of finer stock.",
			Category = "Paper", ActionDescription = "burnishing paper", ActiveCraftItemSdesc = "a partly burnished sheet",
			FailPhase = 1, CheckTraitId = context.TraitDefinitions.FirstOrDefault(x => x.Type == 0 && x.Name == "Scribe")?.Id ?? skill,
			CheckDifficulty = (int)Difficulty.Normal, FailThreshold = (int)Outcome.MinorFail,
			IsPracticalCheck = true, CheckQualityWeighting = 1, QualityFormula = "5 + (outcome/3) + (variable/20)",
			AppearInCraftsListProgId = no, CanUseProgId = no
		};
		craft.CraftInputs.Add(new CraftInput
		{
			InputType = "Dressing", OriginalAdditionTime = now, InputQualityWeight = 1,
			Definition = new XElement("Definition", new XElement("Prototype", paper[0]),
				new XElement("Counterfeit", new XAttribute("Quality", (int)ItemQuality.VeryGood),
					new XAttribute("Difficulty", (int)Difficulty.Normal), new XAttribute("Skin", front),
					new XAttribute("Revealed", revealed))).ToString()
		});
		craft.CraftPhases.Add(new CraftPhase
		{
			PhaseNumber = 1, PhaseLengthInSeconds = 12, Echo = "$0 burnish|burnishes $i1 to a soft sheen.",
			FailEcho = "$0 fail|fails to smooth $i1."
		});
		context.Crafts.Add(craft);
		return true;
	}
}
