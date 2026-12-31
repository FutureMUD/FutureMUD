#nullable enable
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Models;
using MudSharp.RPG.Checks;

namespace DatabaseSeeder.Seeders;

/// <summary>Creates only missing market checks and templates. Existing builder settings are preserved.</summary>
public static class MarketKnowledgeCheckSeeder
{
	public static void EnsureChecks(FuturemudDatabaseContext context)
	{
		Ensure(CheckType.MarketAppraisalCheck, FailIfTraitMissingType.FailIfAnyMissing);
		Ensure(CheckType.MarketOutlookCheck, FailIfTraitMissingType.DoNotFail);
		context.SaveChanges();

		void Ensure(CheckType type, FailIfTraitMissingType missing)
		{
			if (context.Checks.Local.Any(x => x.Type == (int)type) || context.Checks.Any(x => x.Type == (int)type))
				return;

			var templateName = MarketCheckDefaults.TemplateName(type);
			var template = context.CheckTemplates.Local.FirstOrDefault(x => x.Name == templateName) ??
			               context.CheckTemplates.Include(x => x.CheckTemplateDifficulties).SingleOrDefault(x => x.Name == templateName);
			var expected = MarketCheckDefaults.CreateTemplate(type);
			if (template is not null &&
			    (template.CheckMethod != "Standard" || template.ImproveTraits || template.CanBranchIfTraitMissing ||
			     template.FailIfTraitMissingMode != (short)missing ||
			     !template.CheckTemplateDifficulties.OrderBy(x => x.Difficulty).Select(x => (x.Difficulty, x.Modifier))
				     .SequenceEqual(expected.CheckTemplateDifficulties.OrderBy(x => x.Difficulty).Select(x => (x.Difficulty, x.Modifier)))))
				throw new InvalidOperationException($"The {templateName} template is customised. Review its policy before installing missing market checks.");
			if (template is null)
			{
				template = expected;
				context.CheckTemplates.Add(template);
			}
			context.Checks.Add(new Check
			{
				Type = (int)type, CheckTemplate = template, MaximumDifficultyForImprovement = (int)Difficulty.Impossible,
				TraitExpression = new TraitExpression { Name = $"{templateName} Formula", Expression = MarketCheckDefaults.Formula(type) }
			});
		}
	}
}
