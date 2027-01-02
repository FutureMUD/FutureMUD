// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory14Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch071() =>
	[
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Poultry", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "25d4637f3d16103956970da0e64d0ef9245f48765a0616282681b2e0d26d4e08"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Grain Cleaning Stock", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "163cfba4cf157750722b1bd98ddf333fc2b8dc73c971d543361bc6e244075571"),
		new("vehicle", "vehicle_earlymodern_ship_of_the_line", "vehicles", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "12c060abf5466b0826eef19ee320fadac32a22d0460e986fe07f5cf6b8ea45b7"),
		new("vehicle", "vehicle_renaissance_carrack", "vehicles", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "79da945564759b21df8eaed553e30b15411ec4475598d574ec392077f2a14146"),
		new("vehicle", "vehicle_revolution_coal_wagon", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "71c652b34faf7fc39d6be1d316422933d194df4fb3a90eecd0575af06b0bc72b"),
		new("vehicle", "vehicle_revolution_coastal_cargo_ketch", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "e93799e2e0ed08aee43896bd6a38bfeeba71af0e11fa4fc3c073d758a949c799"),
		new("vehicle", "vehicle_revolution_coastal_fishing_smack", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "3712e94b952f1c26fa514e2a8b478e2d1de78fb177af746bd74af8db9ecc7acc"),
		new("vehicle", "vehicle_revolution_packet_schooner", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "4274527da8bda67335411de12e77364828ffecd1d844b59c5859617198c02786"),
		new("vehicle", "vehicle_revolution_rail_livestock_wagon", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "f2848780720bcae14552bb1a3a37014fb4fc90b5c494e7f7a485780736aae1a2"),
		new("vehicle", "vehicle_revolution_river_workboat", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "c568d5c5208feaf9700fd99f79bc637badf59543a2f9aaaea4abe753ebb8d73d"),
		new("vehicle", "vehicle_revolution_survey_cutter", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "042136dbca90a409b760d43fac786e66559b75cece631064060138bad4c43381"),
	];
}
