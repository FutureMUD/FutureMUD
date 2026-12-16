#nullable enable

using ExpressionEngine;
using Microsoft.EntityFrameworkCore;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.Models;
using MudSharp.RPG.Checks;
using MudSharp.Vehicles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace DatabaseSeeder.Seeders;


public partial class ItemSeeder
{
	private const string VehicleDomainTerrestrial = "Terrestrial";
	private const string VehicleDomainAquatic = "Aquatic";
	private const string VehicleOutboardMountType = "outboard_motor";
	private const string VehiclePropulsionRole = "propulsion";

	private static readonly IReadOnlyDictionary<string, string> VehicleEraTags =
		new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			["antiquity"] = "Era / Antiquity Era",
			["medieval"] = "Era / Medieval Era",
			["renaissance"] = "Era / Renaissance Era",
			["earlymodern"] = "Era / Early Modern Era",
			["revolution"] = "Era / Industrial Era",
			["modern"] = "Era / Modern Era",
			["atomic"] = "Era / Nuclear Era",
			["computer"] = "Era / Information Age Era"
		};


	internal sealed record VehicleExampleSummaryForTesting(
		string StableReference,
		string EraKey,
		IReadOnlyCollection<string> SupportedEraKeys,
		string Domain,
		string Archetype,
		VehicleScale Scale,
		int CompartmentCount,
		int OccupantSlotCount,
		int PrimaryControlStationCount,
		int MovementProfileCount,
		bool HasDriverSlot,
		bool HasSurfaceWaterMovement,
		bool HasRouteMovement,
		bool HasExplicitPropulsion,
		IReadOnlyCollection<VehiclePropulsionType> PropulsionTypes,
		double MinimumEnginePowerInWatts,
		bool HasMotorInstallation,
		bool HasCargoProjection,
		bool HasAccessProjection);

	internal static IReadOnlyList<VehicleExampleSummaryForTesting> VehicleExamplesForTesting =>
		VehicleExampleSpecs.Select(x => new VehicleExampleSummaryForTesting(
			x.StableReference,
			x.EraKey,
			x.SupportedEraKeys,
			x.Domain,
			x.Archetype,
			x.Scale,
			x.Compartments.Count,
			x.OccupantSlots.Count,
			x.ControlStations.Count(station => station.IsPrimary),
			x.MovementProfiles.Count,
			x.OccupantSlots.Any(slot => slot.SlotType == VehicleOccupantSlotType.Driver),
			x.MovementProfiles.Any(profile => profile.Environment == VehicleMovementEnvironment.SurfaceWater),
			x.MovementProfiles.Any(profile => profile.MovementType == VehicleMovementProfileType.Route),
			x.MovementProfiles.SelectMany(profile => profile.PropulsionProfiles).Any(),
			x.MovementProfiles
				.SelectMany(profile => profile.PropulsionProfiles)
				.Select(profile => profile.PropulsionType)
				.Distinct()
				.ToArray(),
			x.MovementProfiles.Max(profile => profile.MinimumEnginePowerInWatts),
			x.InstallationPoints.Any(point =>
				point.MountType.Equals(VehicleOutboardMountType, StringComparison.OrdinalIgnoreCase)),
			x.CargoSpaces.Any(),
			x.AccessPoints.Any())).ToList();

	internal static IReadOnlyCollection<string> ParseVehicleEraTokensForTesting(string? eras)
	{
		return ParseVehicleEraTokens(eras);
	}

	internal static void ValidateVehicleExamplesForTesting()
	{
		foreach (var spec in VehicleExampleSpecs)
		{
			ValidateVehicleSeedSpec(spec);
		}
	}

	private static IReadOnlyCollection<string> ParseVehicleEraTokens(string? eras)
	{
		return string.IsNullOrWhiteSpace(eras)
			? []
			: eras.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
				.Select(x => GetVehicleEraToken(x.ToLowerInvariant()))
				.Where(x => x is not null && VehicleEraTags.ContainsKey(x))
				.Select(x => x!)
				.ToHashSet(StringComparer.OrdinalIgnoreCase);
	}

	private void SeedVehicleItemsAndPrototypes(string eras)
	{
		var selectedEras = ParseVehicleEraTokens(eras);
		if (selectedEras.Count == 0) return;

		var selected = VehicleStock.Select(selectedEras.ToHashSet(StringComparer.OrdinalIgnoreCase))
			.Where(spec => _collection is null || _collection.Vehicles.Contains(spec.StableReference))
			.ToArray();
		const string oar = "vehicle_preindustrial_wooden_oar";
		const string harness = "vehicle_preindustrial_draft_harness";
		const string heavyHarness = "vehicle_preindustrial_heavy_team_harness";
		if (selected.Length == 0 && _collection is not null &&
		    !IncludesItem(oar) && !IncludesItem(harness) && !IncludesItem(heavyHarness)) return;

		// Equipment is shared by all compatible vehicles. Resolve it once, before
		// capture and installation diverge for the database-specific vehicle graph.
		var towPoints = selected.SelectMany(x => x.TowPoints).ToArray();
		var draft = towPoints.Where(x => x.TowType.Equals("draft", StringComparison.OrdinalIgnoreCase)).ToArray();
		var heavy = draft.Any(x => x.MaximumTowedWeight > 5000000.0);
		if (_collection is not null)
		{
			if (draft.Any(x => x.MaximumTowedWeight <= 5000000.0)) RequireEquipment(harness);
			if (heavy) RequireEquipment(heavyHarness);
			if (selected.SelectMany(x => x.MovementProfiles).SelectMany(x => x.PropulsionProfiles)
			    .Any(x => x.PropulsionType == VehiclePropulsionType.Rowed)) RequireEquipment(oar);
		}

		EnsureVehicleSeederTags();
		SeedVehicleSupportItems(selectedEras);
		if (heavy || _collection?.Items.Contains(heavyHarness) == true) SeedHeavyTeamHarness();
		if (towPoints.Any(x => x.TowType.Equals("road", StringComparison.OrdinalIgnoreCase) &&
		                      x.MaximumTowedWeight > 3500000.0)) SeedHeavyTowBar();
		foreach (var spec in selected)
		{
			ValidateVehicleSeedSpec(spec);
			UpsertVehiclePrototype(spec);
		}

		void RequireEquipment(string key)
		{
			if (!IncludesItem(key))
				throw new System.IO.InvalidDataException($"Selected vehicles require equipment '{key}'.");
		}
	}

	private void EnsureVehicleSeederTags()
	{
		string[] tags =
		[
			"Functions / Vehicles",
			"Functions / Vehicles / Terrestrial Vehicles",
			"Functions / Vehicles / Aquatic Vehicles",
			"Functions / Vehicles / Projection Items",
			"Functions / Vehicles / Vehicle Equipment",
			"Functions / Vehicles / Vehicle Equipment / Propulsion Equipment",
			"Functions / Vehicles / Vehicle Equipment / Hitching Equipment",
			"Market / Transportation / Vehicles",
			"Market / Transportation / Vehicles / Terrestrial Vehicles",
			"Market / Transportation / Vehicles / Aquatic Vehicles",
			"Market / Transportation / Vehicle Equipment",
			"Market / Transportation / Cargo Transportation",
			"Market / Transportation / Passenger Transportation"
		];

		foreach (var tag in tags.Concat(VehicleEraTags.Values))
		{
			EnsureAntiquityTagPath(tag);
		}
	}

}
