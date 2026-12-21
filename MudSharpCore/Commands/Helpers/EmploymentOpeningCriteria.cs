using System.Globalization;
using MudSharp.Body.Traits;
using MudSharp.Body.Traits.Decorators;
using MudSharp.Economy.Employment;
using MudSharp.Work.Crafts;

#nullable enable

namespace MudSharp.Commands.Helpers;

internal static class EmploymentOpeningCriteria
{
	internal static IEnumerable<string> Names(ICharacter actor, string kind)
	{
		return kind switch
		{
			"skill" => actor.Gameworld.Traits
				.Where(x => !x.Hidden && x.TraitType is TraitType.Skill or TraitType.DerivedSkill or TraitType.TheoreticalSkill)
				.Select(x => x.Name),
			"knowledge" => actor.Knowledges.Select(x => x.Name),
			"craft" => actor.Gameworld.Crafts.Where(x => x.CraftIsValid && x.AppearInCraftsList(actor))
				.Select(x => x.Name),
			_ => Array.Empty<string>()
		};
	}

	private static IEnumerable<(double Minimum, string Label)> SkillLevels(ICharacter actor, string name)
	{
		var skill = actor.Gameworld?.Traits?.FirstOrDefault(x => !x.Hidden &&
			x.TraitType is TraitType.Skill or TraitType.DerivedSkill or TraitType.TheoreticalSkill &&
			x.Name.EqualTo(name));
		if (skill?.Decorator is not IRangeTraitValueDecorator ranges)
		{
			yield break;
		}

		// RankedRange gives a shared endpoint to the lower band. Store the first
		// representable value in the requested band so numeric and named tests agree.
		var first = true;
		foreach (var (value, label) in ranges.OrderedDescriptorsWithThresholds)
		{
			var minimum = first ? value : Math.BitIncrement(value);
			first = false;
			if (minimum >= 0 && double.IsFinite(minimum) && !string.IsNullOrWhiteSpace(label))
			{
				yield return (minimum, label);
			}
		}
	}

	internal static string DescribeLevels(ICharacter actor, string name)
	{
		var labels = SkillLevels(actor, name).Select(x => x.Label.ColourName()).ToList();
		return labels.Count == 0
			? $"Use a non-negative number for the minimum {name.ColourName()} skill."
			: $"For {name.ColourName()}, use a non-negative number or one of {labels.ListToString(conjunction: "or ")}. Put multi-word levels in quotes.";
	}

	internal static bool TryMinimum(ICharacter actor, string name, string text, out double minimum)
	{
		if (double.TryParse(text, NumberStyles.Float, actor, out minimum))
		{
			return double.IsFinite(minimum) && minimum >= 0;
		}

		var matches = SkillLevels(actor, name).Where(x => x.Label.EqualTo(text)).ToList();
		if (matches.Count != 1)
		{
			return false;
		}

		minimum = matches[0].Minimum;
		return true;
	}

	internal static string DescribeSkill(ICharacter actor, SkillRequirement skill)
	{
		var label = SkillLevels(actor, skill.SkillName)
			.FirstOrDefault(x => x.Minimum == skill.MinimumValue).Label;
		return $"skill {skill.SkillName} ({label ?? skill.MinimumValue.ToString("G", actor)})";
	}

	internal static bool TryResolve(ICharacter actor, string kind, string name, out string resolved, out string error)
	{
		resolved = string.Empty;
		if (string.IsNullOrWhiteSpace(name))
		{
			error = $"Which {kind} is required? Use openings criteria {kind} to list choices.";
			return false;
		}
		var names = Names(actor, kind).ToList();
		var matches = names.Where(x => x.Equals(name, StringComparison.InvariantCultureIgnoreCase)).ToList();
		if (matches.Count == 0)
		{
			matches = names.Where(x => x.StartsWith(name, StringComparison.InvariantCultureIgnoreCase)).ToList();
		}

		if (matches.Count != 1)
		{
			error = matches.Count == 0
				? $"No available {kind} matches that name. Use openings criteria {kind} to list choices."
				: $"That {kind} name is ambiguous. Use the full name: {string.Join(", ", matches.OrderBy(x => x))}.";
			return false;
		}

		resolved = matches[0];
		error = string.Empty;
		return true;
	}

	internal static bool TryCraftId(ICharacter actor, string name, out long id, out string error)
	{
		id = 0;
		if (string.IsNullOrWhiteSpace(name))
		{
			error = "Which available craft is required? Use openings criteria craft to list choices.";
			return false;
		}
		var visible = actor.Gameworld.Crafts.Where(x => x.CraftIsValid && x.AppearInCraftsList(actor)).ToList();
		var matches = visible.Where(x => x.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase)).ToList();
		if (matches.Count == 0)
		{
			matches = visible.Where(x => x.Name.StartsWith(name, StringComparison.InvariantCultureIgnoreCase)).ToList();
		}

		if (matches.Count != 1)
		{
			error = matches.Count == 0
				? "No available craft matches that name. Use openings criteria craft to list choices."
				: "That craft name is ambiguous. Choose a unique full name.";
			return false;
		}

		id = matches[0].Id;
		error = string.Empty;
		return true;
	}
}
