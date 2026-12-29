#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using MudSharp.GameItems;

namespace DatabaseSeeder.Seeders;

public partial class ItemSeeder
{
	private static readonly IReadOnlySet<string> EarlyModernBlackPowderSupportStableReferences =
		new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"earlymodern_military_naval_cannon_sponge",
			"earlymodern_military_naval_artillery_linstock",
			"earlymodern_military_firearm_gunflint_packet",
			"earlymodern_military_firearm_pyrite_packet",
			"earlymodern_military_naval_peterero_chamber"
		};



	internal sealed record EarlyModernMilitaryItemSpecTestData(
		string StableReference,
		string Material,
		string FullDescription,
		IReadOnlyCollection<string> Tags,
		IReadOnlyCollection<string> Components);

	internal static IReadOnlyCollection<string> EarlyModernStandardsAndSignalsStableReferencesForTesting =>
		EarlyModernSupportedMilitaryItemSpecs
			.Where(x => x.Components.Any(component => component.StartsWith("MilitaryStandard_", StringComparison.Ordinal) ||
			                                           component.StartsWith("SignalInstrument_", StringComparison.Ordinal)))
			.Select(x => x.Metadata.StableKey)
			.ToArray();

	internal static IReadOnlyCollection<EarlyModernMilitaryItemSpecTestData> EarlyModernSupportedMilitaryItemSpecsForTesting =>
		EarlyModernSupportedMilitaryItemSpecs
			.Select(x => new EarlyModernMilitaryItemSpecTestData(
				x.Metadata.StableKey,
				x.Material,
				x.FullDescription,
				x.Tags,
				x.Components))
			.ToArray();

	internal static IReadOnlySet<string> EarlyModernBlackPowderSupportStableReferencesForTesting =>
		EarlyModernBlackPowderSupportStableReferences;

	private void SeedEarlyModernMilitaryFirearmsUniformsAndNaval()
	{
		var dependencyIssues = ValidateEarlyModernMilitaryDependencies(EarlyModernSupportedMilitaryItemSpecs);
		if (!_manifestCaptureOnly && dependencyIssues.Count > 0)
		{
			throw new InvalidOperationException(
				"Supported Early Modern military catalogue cannot be seeded because required dependencies are missing:" +
				Environment.NewLine + string.Join(Environment.NewLine, dependencyIssues.Select(x => $" - {x}")));
		}

		foreach (var spec in EarlyModernSupportedMilitaryItemSpecs)
		{
			InstallCatalogueItem(spec);
		}

		SeedCrossbowSpanningTools("earlymodern");
	}

	private void SeedEarlyModernBlackPowderSupportItems()
	{
		foreach (var spec in EarlyModernSupportedMilitaryItemSpecs.Where(x =>
			         EarlyModernBlackPowderSupportStableReferences.Contains(x.Metadata.StableKey)))
		{
			InstallCatalogueItem(spec);
		}
	}

	private static IEnumerable<CatalogueItemDefinition> CrossbowSpanningToolsForEra(string era)
	{
		string[] keys =
		[
			"earlymodern_military_tool_cranequin",
			"earlymodern_military_tool_goats_foot",
			"earlymodern_military_tool_spanning_lever",
			"earlymodern_military_tool_spanning_hook",
			"earlymodern_military_tool_windlass"
		];
		return keys.Select(key => CompiledAuthoredItemCatalogue.Get(key))
			.Where(item => item.Metadata.EraAdmissions.Contains(era, StringComparer.OrdinalIgnoreCase));
	}

	private void SeedCrossbowSpanningTools(string era)
	{
		foreach (var tool in CrossbowSpanningToolsForEra(era))
		{
			using var module = UseManifestModule(tool.Metadata.Module, tool.Metadata.EraAdmissions.ToArray());
			InstallCatalogueItem(tool);
		}
	}

	private IReadOnlyList<string> ValidateEarlyModernMilitaryDependencies(
		IEnumerable<CatalogueItemDefinition> specs)
	{
		var issues = new List<string>();
		foreach (var spec in specs)
		{
			if (!_materials.ContainsKey(spec.Material))
			{
				issues.Add($"Missing material {spec.Material} for {spec.Metadata.StableKey}");
			}

			issues.AddRange(spec.Tags
				.Where(x => !_tagsByFullPath.ContainsKey(x))
				.Select(x => $"Missing tag {x} for {spec.Metadata.StableKey}"));
			issues.AddRange(spec.Components
				.Where(x => !_components.ContainsKey(x))
				.Select(x => $"Missing component {x} for {spec.Metadata.StableKey}"));
		}

		return issues
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.ToArray();
	}
}
