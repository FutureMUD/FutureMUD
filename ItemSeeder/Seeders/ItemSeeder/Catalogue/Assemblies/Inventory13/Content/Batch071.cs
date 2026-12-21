// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory13Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch071() =>
	[
		new("tag", "Materials / Liquids / Ritual Offerings / Libation", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a97b04e93bc1e2d80894374004e55f4b2653fd3bd2118edf164818b13b34a13b"),
		new("variable", "constructioncooldown", "foundations", [], [], ItemSeederOwnershipPolicy.StockAggregate, "6c8f04771398a7f5d800d2cfb5b5265f9a7aaf554d6a3d3fb3ee06440fe285f5"),
		new("vehicle", "vehicle_antiquity_heavy_ox_wagon", "vehicles", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c6bf13b1753aadbcebc7950a8d45bbf6c7e97727c5d82efc42726d00725af10c"),
		new("vehicle", "vehicle_antiquity_trireme", "vehicles", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc6f0a0a923ee49eaacbedb4c58d6b6f19a9a7aa61716714e7b80b6c3273331e"),
		new("vehicle", "vehicle_earlymodern_sailing_frigate", "vehicles", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "63369434245a51cf3e5937cdc8d1f71d5fdbf3abf8cf87cd787807086a25919f"),
		new("vehicle", "vehicle_preindustrial_farm_wain", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bdb12ba7ef48a61453e2a9b136426fe0b0dfd15ae2425e4956d85dfec628f021"),
		new("vehicle", "vehicle_preindustrial_lateen_dhow", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce8c651a4f6401b25dba583ad2345c688ad7244b47a3fd5b1cfd3d803e9c39d8"),
	];
}
