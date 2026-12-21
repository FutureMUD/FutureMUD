// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory07Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch071() =>
	[
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Turquoise Resource", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1a217e46bec39f00b27123b68695c5a982003227bcce6082aafbb2734cf60200"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Visible Resource Deposit / Azurite Deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e25586f848c544ba205878a307076392d065877e33f71be203c3eaa0e94d9a9d"),
		new("tag", "Functions / Tools / Agricultural Tools / Beekeeping Tools / Bee Smoke Pot", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "71d966248f76562a9890b9f6e6bdb547c3b938f61b87bf11dc6668c3b6be910a"),
		new("tag", "Functions / Tools / Foodmaking Tools", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "82edfdad696589f4ca7baf3fb41a3a1fe0b4a41d2fca4d6d60115a3c6c3958b9"),
		new("tag", "Functions / Tools / Foodmaking Tools / Fermentation Tools", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "11525a008ffe0026d61c148a6773b7876befa43f0b23d08accd2cf9a077fd3a5"),
		new("tag", "Functions / Tools / Foodmaking Tools / Fruit Press", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1454a25d147a013a0f4d29640b719bab2fcd0a47706222fb1039da3d1b5af32e"),
		new("tag", "Functions / Tools / Foodmaking Tools / Grain Processing Tools", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ab8fa68e3ee6b5afd109342dcee4cac45a4988cdf71561a76d8a71894031605"),
		new("tag", "Functions / Tools / Foodmaking Tools / Smoking Rack", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "301934ff175b4ebc1e17a98e95ef0a555f3a3274f43ab3da757e2e71b7f74ead"),
		new("tag", "Functions / Tools / Metalworking Tools / Anvil", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "889229f97955ad9489d9fca9e24087910a0d086209a368277463f132dcc69af8"),
		new("tag", "Functions / Tools / Primary Production Tools / Evaporating Pan", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5dfc46db121caccbec9e5978c189f573d6a94dfd21153575764d0bf03e993457"),
		new("tag", "Functions / Tools / Quarrying Tool", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4ab45dba78d4accd49f678a582827975760705ac56f9139fb28513b906be6c3"),
		new("tag", "Functions / Tools / Tar Burning Tool", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bfa54c91af97403fe1ef8fd5d2f1807d9c1c5eec475692ea7b26a773584f10e6"),
		new("tag", "Functions / Tools / Textilecraft Tools", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3eff5bb83b30a52bcb7fa301063a6f84ea43e3546e33659eaa4759ba541deeb"),
		new("tag", "Functions / Vehicles / Terrestrial Vehicles", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance", "revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac4ed8a144b64966f50acccfab0d8d6d8f814fad6db91d6f7c64d79f9b8470ce"),
		new("tag", "Materials / Food Products / Antiquity Food Commodities / Fermenting Food Commodity", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "717d977bb4e57d3e15e8582daea08e56897a94a4115a0694a44f868ee76a911a"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Oil", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a21c79851284cb9db54964f6e3140b737110d591374c1a91f4dd65c9cf04c661"),
		new("tag", "Materials / Liquids / Ritual Offerings / Blood Offering", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "88ea1e2c8aa277fc9967738e2a6ac0701a6ebc97b6a768e6ae04f983362c4ea6"),
		new("vehicle", "vehicle_earlymodern_freight_dray", "vehicles", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3caa5b4d0b54b302e740e79cf1dde178eca08fed22c8f29f2eb84e7d7c2eb1b2"),
		new("vehicle", "vehicle_earlymodern_hackney_coach", "vehicles", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "dc4025ee87c8a876d67e30e04c48671413b939fce017f13b3da4b9369e8ec853"),
		new("vehicle", "vehicle_preindustrial_fishing_skiff", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "716c5ec8f41b8ad6b36ec05d6f3f8f5132cbeee8d16532f0afe54969764d579e"),
		new("vehicle", "vehicle_preindustrial_winter_sledge", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "78f6af5976fe5e584a395e21341cf03418144663047a59f9b553d02b77feed2c"),
		new("vehicle", "vehicle_revolution_fishing_lugger", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "eccd589a609911e19059391b80501e0b516baf4e063bcb4950d849750de5c8a8"),
		new("vehicle", "vehicle_revolution_rail_flat_wagon", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "93ec6a4b8b3db748fec1b498721fe60b8a94a5068eb4aebe8ba6abe97efa0c06"),
		new("vehicle", "vehicle_revolution_rail_luggage_van", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "e5b6574e8c52fa9fbac065ca58cca1757be368836e1b34ee1f12337745bab08a"),
	];
}
