// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch070() =>
	[
		new("vehicle", "vehicle_preindustrial_river_punt", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5841dc40a4fe895d9137d41e54116b97d5c9077a8093553af94ac032c1fb010"),
		new("vehicle", "vehicle_renaissance_lateen_pinnace", "vehicles", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e69768fe1aceeca1dd60e8b5fc8ce5cd38164dc4086bd1c8ab9c4309738e0553"),
		new("vehicle", "vehicle_renaissance_ship_launch", "vehicles", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "693543f1b18bdc27e945126c7216a9765249f2faa34781628582046989d2eb2d"),
		new("vehicle", "vehicle_revolution_canal_narrowboat", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "52bde0d241e4fd35c2a226bef1f4b3f2fd3528fc3b2b87831e2363fba1cf642d"),
		new("vehicle", "vehicle_revolution_canal_skiff", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "e2b23196a178f87d5705901131b631802df96825bd9e82b17cdbd6723d78473c"),
	];
}
