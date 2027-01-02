// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory02Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch001() =>
	[
		new("commodity-spoilage", "Broth base commodity spoilage", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9855128b8c8b98a11e32573fee1766814a595cf7849129ed59f4f40934a8b2a1"),
		new("commodity-spoilage", "Prepared meat commodity spoilage", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1d0cc2cab29dd371a18677625adb6e10e21fa792140b7986ecdc11435a2b5eda"),
		new("component", "Antiquity_Bone_Stylus", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4ed732bae295de315d2203e770559e28472339e6d177296f33a394b6e997bb0c"),
		new("component", "PreIndustrial_Brazier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "29838c965d26151b4fcd5bb7bc08ed34d8a2fd5a8f35bcc1b266bf9cf242f449"),
		new("component", "PreparedFood_Antiquity_LuxurySweet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5dbbb77c2634d93da3bd45b178c66c99e2922894a2b70170069c551ac9f53192"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_british_hot_cross_bun", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "577c476dea51e4b2c51999e434a159888b37aec4b8c131047d578daa91e1c021"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_company_kedgeree_predecessor", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e7bccf1e99feea5ea84e7ff5feba325e01e4fec7983bcf369e373eaa70278d80"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_mushroom_ragout", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ea9d71cb582602ea61aff6dc07fe7f3c3e5605e0eec4e00919b3c9b4702ec15a"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_puff_pastry_cream_slice", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d2ce143cfec976ef1f58c3b7b78be2893a19f033346efce0359010a501fe320a"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_white_fricassee_chicken", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "aee45c480743939787b249da5f5601cf031428c9da2ed8c279068a0e3584a480"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_iberian_chocolate_churros", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c3f6de3fbffa9861ee4ea9ef17e2c1496cc188002c52cd01fe0a2587f3c5753"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mediterranean_stuffed_tomatoes", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "489800694cbb20ca1adcac0ae26136a9ede261a9533d8b4494f0087602ac39be"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mughal_silver_leaf_barfi", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "37d8ca7323bbf955e2b1217bf9b63b16062a80c14342fed2631bd9103337ea8d"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_ottoman_imperial_kebab_array", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0ed56c94eaaab9badd9467fdd3227095a2305bcbcc3cbc68b34c7cbe00f72b96"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_ottoman_shipboard_bulgur_pilav", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "07b7d45c81587dd8ffde9abcd3882f686feb5cca50711977c4cd00ce84fdfbba"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_plains_bison_maize_pouch", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "14bdf4ad6e07a2e5cead0418ca8393c1ad7faa2b4f6e0149edfe55cec335cfaf"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_safavid_stuffed_fruit_platter", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "378c25449027c78520bf4558bd0de41645fe95371217c7ca7712a59f37fa2b2c"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_tokugawa_grilled_eel_rice", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4c4aaa9a22cebbe0c6ffedc2e1ddfe09cdae77b2ce634d96262b51ea38c16910"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_tokugawa_miso_pickled_fish", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "88ed22d263ff79dd020d4e5da3b13992d747472bc79bff7d2775120ef5098b94"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_tokugawa_sushi_box", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac0db1a33a09d6b78706ba3a4326ff20d3b4fb99136b623846705446c789438b"),
		new("component", "PreparedFood_Catalogue_medieval_food_black_pepper_sauce_game", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d1fc0d06a3538e923419c9066321cb65807dcfc5216f458ea8364b19848a0012"),
		new("component", "PreparedFood_Catalogue_medieval_food_byzantine_wine_jellied_fowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa4fc240519d5864560b869793d9ca130d7c0590da1278ae5e478854d16e3b83"),
		new("component", "PreparedFood_Catalogue_medieval_food_chicken_harisa_feast_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "95dcefdb20dc2c8c256b467d6481a37fe3cce3abe8d6f3475b5ad02d396afc7c"),
		new("component", "PreparedFood_Catalogue_medieval_food_ethiopian_honey_bread_offering", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2733133a7f1e3e4fd3780345c98e7bce055d8aad47ebbf6619d4ef87d5a87c2"),
		new("component", "PreparedFood_Catalogue_medieval_food_green_sauce_cold_fowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6bb1afc773651255baaecf1b3767a0fffb0b8faf95550b8cfec2ee3eec5e3f28"),
		new("component", "PreparedFood_Catalogue_medieval_food_monastery_tofu_skin_parcel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1d9c8359aa4f45ba6f20404b4106611ba959f9371cf4d7105125fc42f9d2d21d"),
		new("component", "PreparedFood_Catalogue_medieval_food_new_year_crescent_jiaozi", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6e0d036f022272b98c1a0d65049187871a5ac528c623bd5ed2af1929bdf19e7d"),
		new("component", "PreparedFood_Catalogue_medieval_food_pottage_filled_trencher", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3dc0168d7c84f7dd3d7ab0e6fb2ea579393c80c285b9892a840c6b3584676897"),
		new("component", "PreparedFood_Catalogue_medieval_food_song_braised_gluten_mock_meat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "891dd6e904794ad92372eb7ca163c878410c54c98aaf15b04f84760b5af226e5"),
		new("component", "PreparedFood_Catalogue_medieval_food_song_sesame_honey_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "21e4a32b4a39bcf407e32d6d7c9465d7bb4a8689ef54c6b68cf0454f5d19bea5"),
		new("component", "PreparedFood_Catalogue_medieval_food_sweet_pulse_stuffed_poli", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "626e4b239fe2bdff2efc21e36fd3000a97c83d01140d9895f61f9d5ce6839ea3"),
		new("component", "PreparedFood_Catalogue_medieval_food_temple_sesame_sweet_ball", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "84b5f1e6709c50261ce3d69146a756766630594fac71eeceeee712b0c684e58e"),
		new("component", "PreparedFood_Catalogue_medieval_food_white_fasting_blaunche", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ffc23586358a73f964e6272e272b853fa4973e4041dfdfc35e5980e7b26693f"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_aged_cheese_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d4dba787493740b47a091f6614ac5ff3d21996137576c295a5b0f4591afd1500"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_apple_batter_fritter", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d39747ce48d1f8928f30182b2967d019d45f0149b0afa897cebe3dbdd3b5dcc8"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_ash_buried_flatbread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fed72ef1410ade9d06dfb78975b3f5ece2b16045e0d3ffcc20c9762fc33e5d79"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_asparagus_with_mushrooms", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f8bc5d9af6dab342f519c9007d2aad8b833b87da8619b9f7223a316cbc654c5d"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_baked_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a515188e35dc915d338925b64ec7ebe08271892d76661d97ae3ba680d0a58853"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_barley_batter_pancake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe7a976e92163ed22c0783494d4ae5f94f4de8a38d2a54f5dd648ad93aaf4432"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_bean_and_cabbage_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d7505a217e78c9b72b4674207d4e2738be9e079e238f4c2dcf7cad0ed0cb7eb2"),
	];
}
