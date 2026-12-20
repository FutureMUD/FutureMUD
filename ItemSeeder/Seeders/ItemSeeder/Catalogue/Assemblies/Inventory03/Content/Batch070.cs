// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch070() =>
	[
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Malted Grain Commodity", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "04bd6f995cf9a7b4983667b2de4c642e220372214d86fb992fe31ee5179f9cc0"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Wort Commodity", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e908a11b25e192ee656cc7172d84023f9ee343199bceb94b2a4c89fec14a9327"),
		new("tag", "Materials / Liquids / Ritual Offerings / Lamp Oil", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "88f08d6073e30f8cc9363c570ebad42aaa16f514e9a563148228a7949d5a4c49"),
		new("vehicle", "vehicle_medieval_trading_cog", "vehicles", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6634e5b843e824103b2f6a9dbff3c8aa817fd03e69d447326b0de36684516347"),
		new("vehicle", "vehicle_preindustrial_river_punt", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5841dc40a4fe895d9137d41e54116b97d5c9077a8093553af94ac032c1fb010"),
		new("vehicle", "vehicle_renaissance_lateen_pinnace", "vehicles", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e69768fe1aceeca1dd60e8b5fc8ce5cd38164dc4086bd1c8ab9c4309738e0553"),
		new("vehicle", "vehicle_renaissance_ship_launch", "vehicles", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "693543f1b18bdc27e945126c7216a9765249f2faa34781628582046989d2eb2d"),
		new("vehicle", "vehicle_revolution_canal_narrowboat", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "52bde0d241e4fd35c2a226bef1f4b3f2fd3528fc3b2b87831e2363fba1cf642d"),
		new("vehicle", "vehicle_revolution_canal_skiff", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "e2b23196a178f87d5705901131b631802df96825bd9e82b17cdbd6723d78473c"),
	];
}
