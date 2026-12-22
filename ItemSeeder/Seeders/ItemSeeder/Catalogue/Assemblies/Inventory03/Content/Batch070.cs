// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch070() =>
	[
		new("tag", "Functions / Vehicles / Vehicle Equipment / Propulsion Equipment", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance", "revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "57dd152cb8c64512b14edcb82593483d4bd0ab3fce3429cc7c3f86eea79506f7"),
		new("tag", "Market / Household Goods / Standard Furniture", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "589aa61b2daa5121a09cdf986b33991c33537a419cb361e2e955f84c878353af"),
		new("tag", "Market / Military Goods", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f6b183d7a43f0eed56246b1312d3712e09a82f2529027fd8d4cbbbffe710d14d"),
		new("tag", "Market / Transportation / Vehicles / Terrestrial Vehicles", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance", "revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "6276a3dbda0fbd77c00f45fe528b053e979d8f21f594fbad14f3811d772358bf"),
		new("tag", "Materials", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fee80dbc92d32fd857d5afeb54bc5e326134f90e6a8f61648e4d6dbfae326b95"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Dumpling", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c78835aedf0b643112f9a759bfb5a71726992603cc27463b1d62a5afc37f3c76"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Fruit Drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ff1653dfe0f45a150f662536c581adc0532d7e27de1e74113d3c96fd0f5d613b"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Offal", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "32620a38e283e9dee115f61b2e20c9439c1368e2441b7f19ed431c8c15da6d58"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Shellfish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "667259bd3539c5962aa4ff2a891b99b34161e92713cfdd063f936b9d31b1d593"),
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
