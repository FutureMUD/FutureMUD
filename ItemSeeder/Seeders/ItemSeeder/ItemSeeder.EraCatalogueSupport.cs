#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using MudSharp.Framework;
using MudSharp.GameItems;

namespace DatabaseSeeder.Seeders;

public partial class ItemSeeder
{
	private void ValidateHistoricalMedicalPrerequisites(string eras)
	{
		var specifications = Enumerable.Empty<EraCatalogueItemSpec>();
		if (HasAnyEra(eras, "renaissance"))
		{
			specifications = specifications.Concat(EraMedicalRepairCatalogue.Renaissance.Select(x => x.ToItemSpec()));
		}

		if (HasAnyEra(eras, "earlymodern"))
		{
			specifications = specifications
				.Concat(EraMedicalRepairCatalogue.Renaissance.Select(x => x.ToItemSpec()))
				.Concat(EraMedicalRepairCatalogue.EarlyModern.Select(x => x.ToItemSpec()));
		}

		var missingComponents = specifications
			.Where(x => IncludesItem(x.StableReference))
			.SelectMany(x => x.Components)
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.Where(component => !IsHistoricalComponent(component) && !_components.ContainsKey(component))
			.OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
			.ToArray();
		if (missingComponents.Length == 0)
		{
			return;
		}

		var requiredHealthTier = HasAnyEra(eras, "earlymodern") ? "earlymodern" : "renaissance";
		throw new InvalidOperationException(
			$"The selected historical medical catalogue requires Health Seeder at the {requiredHealthTier} tier. " +
			$"Run the Health Seeder with the {requiredHealthTier} option before Items. Missing components: " +
			missingComponents.ListToString() + ".");
	}

	internal sealed record EraCatalogueItemSpec(
		string StableReference,
		string Noun,
		string ShortDescription,
		string FullDescription,
		SizeCategory Size,
		ItemQuality Quality,
		double WeightInGrams,
		decimal Cost,
		string Material,
		string[] Tags,
		string[] Components,
		string BuilderNotes,
		bool Skinnable = false,
		bool HideFromPlayers = false);

	private void SeedStraightforwardEraCatalogueItems(
		string catalogueName,
		IEnumerable<EraCatalogueItemSpec> specifications)
	{
		var specs = specifications.Where(x => IncludesItem(x.StableReference)).ToArray();
		var issues = specs
			.Where(x => !_materials.ContainsKey(x.Material))
			.Select(x => $"Missing material {x.Material} for {x.StableReference}")
			.Concat(specs.SelectMany(x => x.Tags
				.Where(tag => !_tagsByFullPath.ContainsKey(tag))
				.Select(tag => $"Missing tag {tag} for {x.StableReference}")))
			.Concat(specs.SelectMany(x => x.Components
				.Where(component => !IsHistoricalComponent(component) && !_components.ContainsKey(component))
				.Select(component => $"Missing component {component} for {x.StableReference}")))
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.ToArray();

		if (!_manifestCaptureOnly && issues.Length > 0)
		{
			throw new InvalidOperationException(
				$"{catalogueName} cannot be seeded because required dependencies are missing:{Environment.NewLine}" +
				string.Join(Environment.NewLine, issues.Select(x => $" - {x}")));
		}

		foreach (var spec in specs)
		{
			if (CompiledStockCatalogue.TryMedicalItem(spec.StableReference, out var compiled))
			{
				InstallCatalogueItem(compiled!);
				continue;
			}
			InstallCatalogueItem(CompiledAuthoredItemCatalogue.Get(spec.StableReference, "SeedStraightforwardEraCatalogueItems"));
		}
	}
}
