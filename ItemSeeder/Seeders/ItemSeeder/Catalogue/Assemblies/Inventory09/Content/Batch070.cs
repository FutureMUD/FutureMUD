// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch070() =>
	[
		new("vehicle", "vehicle_medieval_market_cart", "vehicles", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "decdf9b3fcbc9f488b4d28f4d5574bdecfadb90fca0a5dff04e69ccba3d7b8dc"),
		new("vehicle", "vehicle_renaissance_galleon", "vehicles", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ca711bad48a4b5cc1843dc02a2e79821b2458cf271e54ecb0224bdedee8a532"),
		new("vehicle", "vehicle_revolution_coastal_sloop", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "027ee1a57c130ccd33c5a165db838633a56a7240d1113607407dc351f16870bb"),
	];
}
