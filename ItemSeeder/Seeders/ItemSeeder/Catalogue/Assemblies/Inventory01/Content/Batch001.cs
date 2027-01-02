// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory01Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch001() =>
	[
		new("commodity-spoilage", "Dried meat commodity spoilage", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "54ddb329a2609b54fafc1788a585d3895ac76908c2682c611b5d3e99896f4454"),
		new("component", "Antiquity_Charcoal_Stick", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "cdcaff3cc0e6c86f6d4980a6f7df477bb1700d416ec8b65242d75bfe31354576"),
		new("component", "PreparedFood_Antiquity_Sweet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a5fc45576502361e00cf7040b49cec1d20e6e58536f2a7301a73b714f054839f"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_british_chelsea_currant_bun", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6c5958d46d414ebaeb4581cde03682114dca0ea40628cff62d5a14c1bf9c7c67"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_british_syllabub_cream", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ab176b91c30791d98b86a5e8c965183bfef6a136d6f7a6a11534d5599891677b"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_caribbean_cassava_bammy", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5070f8a61f1ba653791467d68153a50aa5c49b1f0d18c6638873c5302ff50607"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_dutch_shipboard_cheese_ration", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c40f3c14b2ba33147b663bdf456abd1abb1aa6b3d9770bff96c6830b69a735ad"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_german_apple_strudel", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "81687e856385fc592a7dc9d16de823950f49d9294d254ffc0bb61caa7fc5f75c"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_gold_coast_smoked_fish_maize", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0bc4ca9abca8b0a93df4f1830346977e37d826c22f57b67ae6f29331a6383ef0"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_iberian_cod_fritter_plate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1d04479ba22300194aaa4ac8cbfe6dd561dcc16d56009567e2af1f24ff3efd53"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mediterranean_tomato_aubergine_bake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "38c5e9876c471c731aa246ede4a3ac43bfd4299d6de872c06b04447847db319a"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mesoamerican_chocolate_pan_dulce", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "84fcefa67d77105919a41dae23275e952e592f67bcb5de08443adb2e67ed529c"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mughal_pistachio_like_kulfi", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0a50123a3856e421a8c2a6bc3e867b316c6afbd5437c628853a1b2d825eb3186"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_plantation_molasses_ship_biscuit", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "43f6c052ed47dc80ec0ffe2f7c3208f14d4aeed67ae03982ded686e726db7701"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_safavid_crisp_rice_crust_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "64beaed36cab697f76555eb7326e1333b1f3eeb5b6f3b65a45d9122e9ad7e1ed"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_safavid_pomegranate_nut_fowl", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6228c7f70c98a09de8c84addb4a37c6060dee701ebffe384fbecb9b63b6696c9"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_safavid_tea_almond_biscuit", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c342eba97813c80c5cb001c913235c9f9db25f165a7fd3644ade4ce24e528b57"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_woodlands_pemmican_berry_block", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6e586235266e548b0f306c495b16fd91817bdba8e381fb71afb29d87cee86077"),
		new("component", "PreparedFood_Catalogue_medieval_food_almond_frumenty_for_lent", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6a890cc19d4acb3c932139eda4717fb662a47469d27516cdefafe5760ffee70"),
		new("component", "PreparedFood_Catalogue_medieval_food_appam_fermented_bowl_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fc51ce90dd28b758aefc26fa6222778ac1d5bc87723bac90bc8f1d56e69ca62b"),
		new("component", "PreparedFood_Catalogue_medieval_food_bazmaward_fasting_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fc246f8ac9c6ae799a5ac25196e07b0573389cafbe1923cbf7a242f5bd3f14a4"),
		new("component", "PreparedFood_Catalogue_medieval_food_bread_trencher_meat_sops", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "27fff304e3401bdee5d6cec7be5f0ecda006ea844caa5fee259a8dfc2deaab6c"),
		new("component", "PreparedFood_Catalogue_medieval_food_buddhist_mock_fish_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ad3767d18c829deb6253c22c34322d70e76ddda16f1b3b5cad53d4ab0df4dbe1"),
		new("component", "PreparedFood_Catalogue_medieval_food_byzantine_fasting_stuffed_leaves", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c3ce598f3bf162296c6613d986b35bf1e3276f49f492c9945c393d60ce199786"),
		new("component", "PreparedFood_Catalogue_medieval_food_chicken_rice_blancmanger", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "154a1a91c742b59e6ef9b625f60bf8cc51ad017a2ca0460a8663965eea6ea3ab"),
		new("component", "PreparedFood_Catalogue_medieval_food_faludhaj_starch_confection", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3fbc5d9b0af4ae8e36355cfe76d910d5fc32eef38e1a701fcdebb396f8ca24a0"),
		new("component", "PreparedFood_Catalogue_medieval_food_gilded_marchpane_tablet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d506cc6587dd6b045922bd6b4bcdcb538c129f434c736888e5d864cccc06c3ff"),
		new("component", "PreparedFood_Catalogue_medieval_food_infirmary_bread_panada", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "60328a90d1269957a7a5902708fee37e1f63f5ac97a2fd65862390efb75006bc"),
		new("component", "PreparedFood_Catalogue_medieval_food_korean_royal_rice_cake_layers", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1a8ec3145060937ec1675fc629f9194dfc5734b1c0280c74d033d836c15f7fc4"),
		new("component", "PreparedFood_Catalogue_medieval_food_rose_lauzinaj_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d3bf914892fe35b5008ce0279a3c0c32326767364e56b9cacf51825eb410310"),
		new("component", "PreparedFood_Catalogue_medieval_food_saffron_milk_rice_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "741fd5949364ed5a35418a7adfbc5c04f8728d55fdc86eae0becf8fc1253cd7d"),
		new("component", "PreparedFood_Catalogue_medieval_food_sahel_sour_milk_millet_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b16623993021873bdbac6253c799d3602123916d7ec51b26724478e3058ddbff"),
		new("component", "PreparedFood_Catalogue_medieval_food_sanbusak_meat_triangles", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8170f2b75329942360906486989807584a7f08fb250d4202b9defa8f1c28eb0d"),
		new("component", "PreparedFood_Catalogue_medieval_food_sultanate_stuffed_samosa", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fedfc16783695923c1f517a2354e8b28d44d7fa91d7482ea22d7386badc0fe38"),
		new("component", "PreparedFood_Catalogue_medieval_food_swahili_coast_spiced_fish_rice", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe118798da90f924d82553d446884965108019ead12b063cc403801c32a98fa5"),
		new("component", "PreparedFood_Catalogue_medieval_food_temple_sweet_rice_payasa", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8d7200711804c32f6d79054e81350c80d892d84b8481e20711ef05800bd65621"),
		new("component", "PreparedFood_Catalogue_medieval_food_zalabiya_syrup_coils", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3f496f51c86446c54580b19404f222f605d1dbaabbd98a478f782a1506344bc3"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_acorn_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "66681c9012f77dd794977b16d49ae01cf5223bba64fd5109f1b4f0d447a9c5f8"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_barley_garden_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4dafedb4be8937e353c8240e01025553d382cd3e530a167a9e51e0c730c710f8"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_bean_and_beet_mash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "de724e32ace9891b0257ce5924ef936c0f6412a9b3f7731979d0a313de852868"),
	];
}
