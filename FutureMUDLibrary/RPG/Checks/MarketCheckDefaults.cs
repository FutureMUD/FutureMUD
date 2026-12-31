#nullable enable
using System;
using MudSharp.Models;

namespace MudSharp.RPG.Checks;

/// <summary>Shared by stock skill installers and missing-check recovery in existing worlds.</summary>
public static class MarketCheckDefaults
{
	public static string TemplateName(CheckType type) => type switch
	{
		CheckType.MarketAppraisalCheck => "Market Appraisal Check",
		CheckType.MarketOutlookCheck => "Market Outlook Check",
		_ => throw new ArgumentOutOfRangeException(nameof(type))
	};

	public static string Formula(CheckType type) => type switch
	{
		CheckType.MarketAppraisalCheck => CommercialAppraisalDefaults.Formula,
		CheckType.MarketOutlookCheck => "20",
		_ => throw new ArgumentOutOfRangeException(nameof(type))
	};

	public static CheckTemplate CreateTemplate(CheckType type)
	{
		var template = new CheckTemplate
		{
			Name = TemplateName(type),
			Definition = "<Definition />",
			CheckMethod = "Standard",
			ImproveTraits = false,
			CanBranchIfTraitMissing = false,
			FailIfTraitMissingMode = (short)(type == CheckType.MarketAppraisalCheck
				? FailIfTraitMissingType.FailIfAnyMissing
				: FailIfTraitMissingType.DoNotFail)
		};
		int[] modifiers = [100, 75, 50, 33, 15, 0, -10, -20, -33, -50, -100];
		foreach (var difficulty in Enum.GetValues<Difficulty>())
		{
			template.CheckTemplateDifficulties.Add(new CheckTemplateDifficulty
			{
				Difficulty = (int)difficulty,
				Modifier = modifiers[(int)difficulty]
			});
		}

		return template;
	}
}
