// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch070() =>
	[
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Fermented Drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2077339eb2171baeedd6836b3d99b5e556f3cbea77e149f5a2e5df691f15b160"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9ca2fc0e531ad84f1608f298334e9aac31ec758cf387efd81a728fe783b28a01"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Vinegar", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a6b5a757465f7f990adeb1f576580b46d1a28fda3f898d911b9fc71184d21aac"),
		new("vehicle", "vehicle_medieval_market_cart", "vehicles", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "decdf9b3fcbc9f488b4d28f4d5574bdecfadb90fca0a5dff04e69ccba3d7b8dc"),
		new("vehicle", "vehicle_renaissance_galleon", "vehicles", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ca711bad48a4b5cc1843dc02a2e79821b2458cf271e54ecb0224bdedee8a532"),
		new("vehicle", "vehicle_revolution_coastal_sloop", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "027ee1a57c130ccd33c5a165db838633a56a7240d1113607407dc351f16870bb"),
	];
}
