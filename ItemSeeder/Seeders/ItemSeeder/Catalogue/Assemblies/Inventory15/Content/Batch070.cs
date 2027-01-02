// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory15Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch070() =>
	[
		new("tag", "Functions / Tools / Primary Production Tools", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "321ee40117c9f9ea32b158fb8e46a325377bcb12af9f60267407829237c6e71c"),
		new("tag", "Functions / Tools / Primary Production Tools / Tatara Furnace", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9f9565304435cca18b5165f8444ac24b8a85451a52c9636f78ef7c6e2cc5d923"),
		new("tag", "Functions / Tools / Textilecraft Tools / Dyeing Tools", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a78f838f2900f9f396bceb155c39ef9d1aa90a486de6311d3a1e8965c703da8e"),
		new("tag", "Functions / Tools / Textilecraft Tools / Loom", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "94fe3d46c635710669373237a96ec85ac22bdec381b504735c1a6a1c75e1fea9"),
		new("tag", "Functions / Tools / Textilecraft Tools / Spinning Tools", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "868249b742efe9f742281638733650da3fb9f062bfe813e080ebd8d711aeda8f"),
		new("tag", "Market", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f0e9fbb5dca44960946a93aa68578a6095bc8963c481a1f4d56035adaad36b83"),
		new("tag", "Market / Religious Goods", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "cfebcfa1f9c93c80ae90f2eb192ffc3a60f986170286f58cacc1deff6e7c906b"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Fish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e272263a8b5cebddd0c685e887b570a0579fa9d5eeba301ceaed37072271a46b"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Salted Meat Commodity", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ffd2694dbf7c374fb42db006f229d5f7d14c0c2f121e69bb14190bb51f05a21"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Scope / Early Modern", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "96c533b165b7d8ad53f2a396a7d073afc6b87f2526f83948d5d9e4ffd4ade7b2"),
		new("tag", "Materials / Liquids", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "14d822bdf0a641f7eae4210d8a3760420c2425c92cbc6e5962ee3b4531e5d90d"),
		new("vehicle", "vehicle_antiquity_coastal_sailing_boat", "vehicles", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7860fe54b4d26b14c6e3e48259e083cc17ec9fa8d3d650a840a2c1a078f92bff"),
		new("vehicle", "vehicle_earlymodern_post_chaise", "vehicles", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b29bebf1286f263e26628c68903d275199611d066ffa75c9c1caf6055d5cd135"),
		new("vehicle", "vehicle_earlymodern_stagecoach", "vehicles", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e62cfdc23b14c7e5daf46524566f9957201f105c53cf31e7606845961e1ecfbb"),
		new("vehicle", "vehicle_medieval_covered_wagon", "vehicles", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c2c7aa6a2221bb78e6b53c27a443f7823e93159f12dee26a5e61c15730970e86"),
		new("vehicle", "vehicle_revolution_street_omnibus", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "9080dc9b386f436cc073232a3775cd27ee259cee54d8fdd36ed8b429cbc683df"),
	];
}
