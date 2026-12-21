#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using MudSharp.Body.Traits;
using MudSharp.Database;
using MudSharp.Models;
using TraitDefinition = MudSharp.Models.TraitDefinition;
using TraitExpression = MudSharp.Models.TraitExpression;

namespace MudSharp_Unit_Tests;

internal static class SkillCheckSeederFixture
{
	internal static FuturemudDatabaseContext CreateContext()
	{
		var context = new FuturemudDatabaseContext(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), x => x.EnableNullChecks(false)).Options);
		context.AddRange(new TraitDefinition { Name = "Body", Alias = "body", Type = (int)TraitType.Attribute },
			new TraitDefinition { Name = "Intellect", Alias = "intellect", Type = (int)TraitType.Attribute },
			new TraitDefinition { Name = "Spirit", Alias = "spirit", Type = (int)TraitType.Attribute });
		foreach (var name in new[]
		         {
			         "Medicine", "Perception", "Stealth", "Security", "Athletics", "Survival", "Armour Use",
			         "Riding", "Driving", "Seafaring", "Veterancy", "Poisoning", "Meteorology", "Groom",
			         "Literacy", "Handwriting", "Tattoo", "Law"
		         })
		{
			context.TraitDefinitions.Add(new TraitDefinition
			{
				Name = name,
				Type = (int)TraitType.Skill,
				Expression = new TraitExpression { Name = $"{name} Skill Cap", Expression = "70" }
			});
		}
		context.AddRange(new FutureProg { FunctionName = "AlwaysTrue" }, new FutureProg { FunctionName = "AlwaysFalse" },
			new Improver { Name = "Skill Improver" }, new TraitDecorator { Name = "General Skill" },
			new TraitDecorator { Name = "Veterancy Skill" });
		context.SaveChanges();
		SeedTemplates(context);
		return context;
	}

	private static IReadOnlyDictionary<string, CheckTemplate> SeedTemplates(FuturemudDatabaseContext context) =>
		(IReadOnlyDictionary<string, CheckTemplate>)typeof(SkillSeederBase)
			.GetMethod("SeedCheckTemplates", BindingFlags.NonPublic | BindingFlags.Static)!
			.Invoke(null, [context, true])!;

	internal static void SeedChecks(FuturemudDatabaseContext context, bool useSkillPackage)
	{
		var answers = new Dictionary<string, string> { ["branching"] = "yes" };
		if (useSkillPackage)
		{
			var skills = context.TraitDefinitions.Where(x => x.Type == (int)TraitType.Skill)
				.ToDictionary(x => x.Name, StringComparer.OrdinalIgnoreCase);
			typeof(SkillPackageSeeder).GetMethod("SeedChecks", BindingFlags.NonPublic | BindingFlags.Instance)!
				.Invoke(new SkillPackageSeeder(), [context, answers, SeedTemplates(context), skills]);
			return;
		}

		typeof(SkillSeeder).GetMethod("SeedChecks", BindingFlags.NonPublic | BindingFlags.Instance)!
			.Invoke(new SkillSeeder(), [context, answers]);
	}
}
