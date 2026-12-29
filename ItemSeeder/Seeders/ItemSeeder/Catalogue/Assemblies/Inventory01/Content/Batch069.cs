// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory01Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch069() =>
	[
		new("prog", "ItemSeederPreIndustrialFood_Shared_Intermediate_Intermediate_preindustrial_food_cultured_milk_clabber", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "35d55170043c7bc153b6526a0d839523e7d4b8ccf200aaa0aa23887b7f2ccce3"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Condiment_preindustrial_food_cacao_spice_relish", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "617ea5171510e07e378bec9da7b694f33591f8cccf825a4c3fff1787be32a042"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Fruit_preindustrial_food_baked_quince", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6732a2281a7e5c4b0e14c53e23336824c35d317ece0287023006b6875e5ea920"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Soup_preindustrial_food_famine_husk_gruel", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb3787f03c9a2a9a3072f786f402d72c08f5d95bba4c7af8af282245407ee4bc"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Sweet_preindustrial_food_honey_yoghurt_sweet", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f72f364e3cc212d30779f5156be4387fd28ff284fc26c48dab8b57d7ff4b340a"),
		new("tag", "Era / Information Age Era", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance", "revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e38bf24fdce8d01748ac574d00306313f03ad45ad0bfa1c03cdd15e23e39449"),
		new("tag", "Food and Drink / Antiquity Food", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7d49879b2d2a65ec7714afd8bf7bb98ec998f2649213d5b71bb9dee3c1743e3c"),
		new("tag", "Food and Drink / Food Liquids / Pre-Industrial Catalogue / Family / Chocolate", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "42cc7f9eaf17d204034cf0cfef4bf76ee63cadfa406e4757d23154c5bf3e1b8e"),
		new("tag", "Food and Drink / Food Liquids / Pre-Industrial Catalogue / Family / Tea", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f2c060f6e17c424ba08228da1794f0f52c1fd9e53f9718de5044dd05a5c74a95"),
		new("tag", "Food and Drink / Food Liquids / Pre-Industrial Catalogue / Scope / Renaissance", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "581e3019b868083233722f836c2a2b84a0c4e1940132f76240415a31c86c60fb"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Family / Grain", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "46968886d692fba9a58a6b016829a81728840f5bfe9444c337703b0b59149af2"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Family / Meat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "013e0bd6c63de12186986cbf3e3b69d83bc1190ef3cb6dc83411cb5c2796771a"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Family / Noodle", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3dacd64ac7a0a7afcd1c1043dc76ceed2525ff6db04445edf5efe0b1f87995ea"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Family / Nut", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "60f1e94549737cb3c61e93a2e717a99bc8477684acfc856bbb81b43129a5eee1"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Family / Vegetable", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2a90fb5dfbf834a59d21b4662825174a3bdc7e080379241183b5597873940bda"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Scope", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "159b198cfe590420723aeea0d355a7cd0958394819a0f1b54ff0d09520bb2ff7"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Social Register / Bleak", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e8238c5f242c5aac06a27ee13c700f9c709f324f6114065317694a15513fd1f6"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Brine Spring Resource", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "71d30dbb5beab28607d8cc66b92357b653be69dd4d937eea5883f8e7d04035c0"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Rock Salt Resource", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "07374a2208071c5de08a4a8ac30c1637cefab627ee46fce579cb40a988d91119"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Sulfur Deposit Resource", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "37d85666e00222bb21a1c257427dfa8708a08d5f1cfa86baf74032b8e7771eb0"),
		new("tag", "Functions / Musical Instruments", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a29cd6333e07566b62d85809d4f288cdd4c50277d999b8d4abf84c155279c81e"),
		new("tag", "Functions / Tools / Metalworking Tools / Bellows", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1c4c16495c3ca3369599c0e0433b93be87271bf4b4fa00bf0a1e3eecad4450b2"),
		new("tag", "Functions / Tools / Pottery Tools", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b7f46ba4e7f89ba9a14ab80cfba201f5571e0a1cfa495a9311d86bdb740856c1"),
		new("tag", "Market / Construction Materials", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b437764cae6405e72d71386b738a0f5cfc64a54e47ed8a697f54c60673190fcb"),
		new("tag", "Market / Transportation / Horse Tack", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "24fc9c426ca2c96edc641bb77b53992d56c28374ad72c8d28315721c6f5bba4c"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Dried Fish Commodity", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3dbd0a80116692ae63cfb6c19ab7ab8ac4b85d874d2ceb88c0b3cbcce2c72802"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d052713de07bb66172604061bd2b4dd48fa25f8652e6577bbad8591ecffedaa"),
		new("tag", "Materials / Natural Materials / Food / Vegetable Prep Crop", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4511ddea83f62e291db43c9c19dacc939757c490442ac9b300da8ac4ce6f4ea0"),
		new("vehicle", "vehicle_antiquity_light_war_chariot", "vehicles", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e60f51d7bdea0ddd6aea737660f0dcf73e0b89a6889ae76e57d383e5ae876317"),
		new("vehicle", "vehicle_antiquity_reed_coracle", "vehicles", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "72961782e6037317d171ff9af84ccc1a4a3cdcd7bbb8e058e83d3b4caa98e2c4"),
		new("vehicle", "vehicle_revolution_farm_tractor_wagon", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "34176bf2bcd1be792575b85c05a3d83715b5cbbca628f4ca0be863ece1d4bfb6"),
		new("vehicle", "vehicle_revolution_fire_engine", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "3f30b71a54fcfcc20d64d00cb2d6667dc1095549ad40a30048c8b03145f5f554"),
		new("vehicle", "vehicle_revolution_fishing_dory", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "e0f5126be5015d98ac19ef9807549b65c9fee0c5c7a039a960deaf35f96f4971"),
		new("vehicle", "vehicle_revolution_harbour_launch", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "17e0c2a8a1f33e14f89588bb53d604108afa5c4e7a7b93aade44eef94b3d1653"),
		new("vehicle", "vehicle_revolution_mine_tram_wagon", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "58e6c4bc9585621d867b38fb50d2c78bfebb22871590c79ac95db6c552036a6d"),
		new("vehicle", "vehicle_revolution_rail_open_goods_wagon", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "90875360d1f2656fcf08a9312d2cca5f980e90a81cfb4808b52cfcb60c01820a"),
	];
}
