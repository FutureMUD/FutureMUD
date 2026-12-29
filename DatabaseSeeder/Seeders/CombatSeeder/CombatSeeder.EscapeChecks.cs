#nullable enable

using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MudSharp.Body.Traits;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.RPG.Checks;

namespace DatabaseSeeder.Seeders;

public partial class CombatSeeder
{
	private static string EscapeFormula(long runningId, long veterancyId) =>
		$"running:{runningId} + (0.5 * veterancy:{veterancyId})";

	// These are the two broken stock expressions. A different expression, a shared
	// definition or a custom parameter binding belongs to the builder.
	internal static int RepairLegacyEscapeChecks(FuturemudDatabaseContext context)
	{
		const string key = "CombatMovementSpeedExpression";
		var changes = 0;
		var timing = context.StaticConfigurations.FirstOrDefault(x => x.SettingName == key);
		if (timing?.Definition == "baseSpeed * (1 + (0.1 * degree))")
		{
			timing.Definition = DefaultStaticSettings.DefaultStaticConfigurations[key];
			changes++;
		}

		var skills = context.TraitDefinitions.Where(x => x.Type == (int)TraitType.Skill)
			.Select(x => new { x.Id, x.Name })
			.ToList();
		var veteran = skills.Where(x => x.Name.EqualTo("Veterancy")).ToList();
		if (veteran.Count != 1)
		{
			return changes;
		}

		var veterancyId = veteran[0].Id;
		var replacements = skills.Where(x => x.Name.EqualToAny("Running", "Run", "Athletics"))
			.ToDictionary(x => $"running:{x.Id} + (0.5 * {veterancyId})", x => EscapeFormula(x.Id, veterancyId));
		int[] types =
		[
			(int)CheckType.FleeMeleeCheck, (int)CheckType.OpposeFleeMeleeCheck,
			(int)CheckType.FleeMovementUnmountedCheck, (int)CheckType.FleeMovementMountedCheck,
			(int)CheckType.PursuitMovementUnmountedCheck, (int)CheckType.PursuitMovementMountedCheck
		];
		var checks = context.Checks.Include(x => x.TraitExpression)
			.Where(x => types.Contains(x.Type) && x.CheckTemplate.Name == "Skill Check")
			.Where(x => !x.TraitExpression.Checks.Any(other => other.Type != x.Type) &&
			            !x.TraitExpression.TraitExpressionParameters.Any() &&
			            !x.TraitExpression.TraitDefinitions.Any() &&
			            !context.MagicSpells.Any(spell => spell.EffectDurationExpressionId == x.TraitExpressionId) &&
			            !x.TraitExpression.WeaponAttacksDamageExpression.Any() &&
			            !x.TraitExpression.WeaponAttacksPainExpression.Any() &&
			            !x.TraitExpression.WeaponAttacksStunExpression.Any());
		foreach (var check in checks)
		{
			var expression = check.TraitExpression;
			if (expression.Name != $"{((CheckType)check.Type).DescribeEnum(true)} Formula" ||
			    !replacements.TryGetValue(expression.Expression, out var replacement))
			{
				continue;
			}

			expression.Expression = replacement;
			changes++;
		}

		return changes;
	}
}
