// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory05Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch069() =>
	[
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Dairy_preindustrial_food_browned_butter_spread", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "620667bc540a3af35120b897766d5f01c8426c08b69fb5247f28530a5589fa8b"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Grain_preindustrial_food_corn_ash_cake", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "60ffcfc3c66f1b30d0b20d961a628f08645b95ed39efcb09800a7c4c67b913bc"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Offal_preindustrial_food_scrambled_brains", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "03a5a722b6e6046400814368325e0d07b5e8d54e887a66cc3fb54bdd598f6e21"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Porridge_preindustrial_food_oat_porridge", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4173606a13d107f49f6ea5da6727d0e959c1599a47d5d6d738adfa09893abeae"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Preserved_preindustrial_food_clarified_butter_cake", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4470be5be1d52770073c1795dac2199ef86867310dfd61e9cd6972081badb906"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Preserved_preindustrial_food_cured_meat_sops", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b448b69363c19e1dd35a5e9bd465a96a090cc60e71a7fab7a1cdb6c5723b6d5a"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Preserved_preindustrial_food_fermented_fish_and_rice", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d955bb6c3c84819d23a4d11dc6352d30b99f9dab232a69589b778b996a200e2"),
		new("prog", "ItemSeederPreIndustrialFood_Shared_Prepared_Stew_preindustrial_food_beef_and_barley_stew", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "809245013ef249ef7768e3c8c487fa6d2b398dad7d9f4850a6746adb9d0654df"),
		new("tag", "Food and Drink / Food Liquids / Pre-Industrial Catalogue / Family / Fermented Drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5da4cb689fac13e978c255d46c6ea2f270d428537532f3fb943c4192670baa49"),
		new("tag", "Food and Drink / Food Liquids / Pre-Industrial Catalogue / Family / Vinegar", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "50ce545e918e0bc9923f3185171d0fb40614b939cc3312b22c3603806c133fa3"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Family / Sauce", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c813c80120bf966644e14e4ed57a681dc5b42a7b888ed4634a37e82d757fc23"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Family / Soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4444baffe41e28aac46e61aed952c44afd0eb5f9d100ce404f8c4b528648022c"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Family / Syrup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "41dae7d5851326fe6e819ca851ff28a4e427f572ddb58b761beafed91b2be063"),
		new("tag", "Food and Drink / Prepared Foods / Pre-Industrial Catalogue / Social Register", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bd978270e6c9380df8751c65b803d6ef1425001e98357ab73d932dd4ddedbd77"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Alum Resource", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ebd92bf7466d667006f0d8c9146f0ec230507b38bee15b3befb50170de8cbe07"),
		new("tag", "Functions / Material Functions / Primary Production / Primary Production Resource / Salt Pan Resource", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3238a50391b60241cb6741f31e639bf3a1cb06fa9a34abdce403a1d3ad974638"),
		new("tag", "Functions / Military Equipment / Military Signals", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "275f62fc285370ef5690d565d01ee999dd8c7fa75de568b029b9d7b1f4332127"),
		new("tag", "Functions / Tools / Agricultural Tools / Beekeeping Tools / Bee Hive", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "86a29360e6b1e47a3a1a4a2002d68d9d5a0d75e52616bf7c0c8ba4c792402373"),
		new("tag", "Functions / Tools / Agricultural Tools / Beekeeping Tools / Hive Stand", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9f6189a3f7cc68cb2aafffa5cb9daa3dda083cfaa2d2896918e66e99f50c18e3"),
		new("tag", "Functions / Tools / Agricultural Tools / Beekeeping Tools / Honey Press", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ebcf3509063a1d688be3bef91124d659522055682b65961a52a31df3f29a3576"),
		new("tag", "Functions / Tools / Milling Tools / Rotary Quern", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "42cfb88054905b6dfc04b3935fc69dd145382163955467b4fe6568d3ffb09a80"),
		new("tag", "Functions / Tools / Mining Tool", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "358f5f90072d95c8085bc95a52c22149ba08a9bd92f3a4c5af723a0152dc2058"),
		new("tag", "Functions / Tools / Smelting Tools / Slag Skimmer", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a2a63806a06af39c5db9e4c49495390ced237715f0378c183a2344d5a2dd0e19"),
		new("tag", "Functions / Tools / Surveying Tool", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0941275a4dd96d4bfa401640ad9423dd8bebe84beef2dca827137b4adaefd67f"),
		new("tag", "Market / Household Goods", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca05d677f449293c0c29223c1aa515d2653fe9c6eaed8abb2e9be3004eac7f9b"),
		new("tag", "Market / Transportation / Passenger Transportation", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance", "revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "175ae70d609406a7704c46c0a56dd540ea3ea6845e5ade1bd10fd9d59ff46cb7"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Fruit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce27ba76f1130df6e2706aa51f531c593f7d22fc653d65dfc9f9c8b6cc2227a1"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Family / Tea", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "470107f6a53010d02bba588043479f26b605e798cdd953c4133ef19d04b8dc4d"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Oilseed Mash Commodity", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "de5d7ba3541577acf43348e4a4a16d50e3ab8a432031c48ce67dc6fb2ce5d833"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Scope / Renaissance", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b3e98c77a7da83bf7e295ada56eaf4c959085e14f0a822267efe2c262ec7e4e8"),
		new("tag", "Materials / Food Products / Pre-Industrial Food Commodities / Smoked Meat Commodity", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3241ece6f41559ed69296129604628091b2756975c24d89e8ff60412736bc644"),
		new("tag", "Materials / Natural Materials", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "47fb25b2c88b2d781ca0370816fefdafccd309f9f426ddf598581361cdc6b8b8"),
		new("vehicle", "vehicle_medieval_clinker_rowboat", "vehicles", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "75ea05986fec87d2a22cb8fbebb680cb124b78d803f57a08d7a2a637a6ea0aa7"),
		new("vehicle", "vehicle_preindustrial_ferry_barge", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6985fd985710f91f6f00368bb9f31d263f80381e2590e04539d867ca5951601a"),
		new("vehicle", "vehicle_renaissance_artillery_limber", "vehicles", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa9c8aa3a51a31e7568401128482f3b19f360813f86c7ac32efb77cbcd0dfba6"),
		new("vehicle", "vehicle_renaissance_city_carriage", "vehicles", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9008a90e28650c48c0808e1c1c58f434d3f34584ffee2fa4c63e8bdf490bc54b"),
		new("vehicle", "vehicle_revolution_brewery_dray", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe186f7d9fc7198085e029cc28a5b881d3840d74b465767c4c6d9e934a4461f1"),
		new("vehicle", "vehicle_revolution_canal_cargo_boat", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "de732022c0c9560b16c8cc64185af68d73c405313265cb6d07f8747ddbb81b85"),
		new("vehicle", "vehicle_revolution_sailing_cutter", "vehicles", ["revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "a1ae5ee21da489bb01941331737c570526d5ade132ec27b83b2ba2f1f88d6265"),
	];
}
