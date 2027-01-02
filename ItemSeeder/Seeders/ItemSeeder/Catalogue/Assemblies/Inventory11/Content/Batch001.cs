// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory11Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch001() =>
	[
		new("commodity-spoilage", "Raw meat commodity spoilage", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e6549eebabf07f3eb8371e5ec8dcd9244f5d6be694efd104413c1a1bbb3970e2"),
		new("component", "PreparedFood_Antiquity_Fruit", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "50f568ffc5a25f2295eecdd2a42817f395ad209bec0de71383cb0cd8994b9397"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_british_cloth_boiled_plum_pudding", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f919f77e62468565b6f5435ecf5542a62ee4be2366d6e86dba3d5da511300ecd"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_british_steamed_suet_dumplings", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ceba4a47f6c7b9f016f8a87455978353298117badbd47f876a62a3de2a26f55"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_caribbean_enslaved_saltfish_cornmeal", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1cbf6b592666f0fe007a996467e1ce531cf83c8cc0222b2631ce2b15e54c9a62"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_caribbean_rum_fruit_pudding", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6ed615e131e8573b911a6cc8fa671df7441e46dbf2cd08a2f8250903a153be6"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_coffee_house_brioche", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "30496c836fec26a3a31995b77661121a3f28e5b849e1d560ff1b3429465dd512"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_ottoman_asure_palace_garnish", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c65f03a327a246bd0cf6ede22fa29dbaadca175ac03dcfc47ca815514c39580"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_ottoman_coffee_house_baklava", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0eef6fd17d6ed1a9c9bdf91c0ca75cc805b8cdd46c0262a9a10a0f3415ee9ee4"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_ottoman_coffee_house_lokma", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a31d2e004660472f48e3dcb767563a073d3026fcccd3d6c1f5d94594a089d13"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_ottoman_preserved_cherry_meat", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ecd58203848580730a8417d04826461cb0eea747cef2141eb309dc81c17fca7d"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_ottoman_ramadan_pide_loaf", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "febd346ae809901c9a8308de7449d63e99a2ccc34d4c3d046c60457434cb9691"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_qing_mooncake_salted_yolk", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "178c2b2fca4704371efd4d276a038c37f9d389aa08c673442a068670048e9a91"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_qing_osmanthus_like_rice_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1682f1e260b4847febe168905d15218ace4926a3b780ddc66cf1ba61c2b3fde9"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_safavid_sour_fruit_leather_soup", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1d19ff986f918d5712531718ba62aac343d372aa3333301ad5294f0669f6be2c"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_swahili_clove_meat_pilau", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8db167e27ebfa7c27bfe2173024667e817d20145218843e58ebad0799fecbe7"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_tokugawa_castella_tea_slice", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "869ee05b0a0b5e6a4062f8bd2e0569803cf48fb6200ed6b1c251fcbe64d80d51"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_west_african_rice_bean_feast", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "053f15ce899aa93fccb55a2baa3cc6ee68ef9deb0d131755a9f4ecbbd20cb14c"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_woodlands_maple_sugar_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "59b75036c4f8302bd2587b41cd9e431e788426fd941c6cbdfcfc959816cac04e"),
		new("component", "PreparedFood_Catalogue_medieval_food_buddhist_mock_duck_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b7618d9d210913270da6e8df7203254fe6d9973488bcfc5af019ed90dbc7456"),
		new("component", "PreparedFood_Catalogue_medieval_food_byzantine_honey_vinegar_fish", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "517a9bcdf7b01740799e40b1ba309504a590c6e442e82a2ca0e528849cdab2af"),
		new("component", "PreparedFood_Catalogue_medieval_food_ethiopian_spiced_meat_trencher", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "24a326d888b510746166407c5af1cd73f7ee5d46abd2f14276b910f0a5070ce7"),
		new("component", "PreparedFood_Catalogue_medieval_food_fasting_couscous_fruit_mound", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "81e2ec9d2a494b408ab9f05b017239b91fa84f6779bb903adf53d463000e028b"),
		new("component", "PreparedFood_Catalogue_medieval_food_fasting_mushroom_jiaozi", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc5c31616b87bb24dbd775c4be641c1a66b1ce5671cad3de9be40db17606bd91"),
		new("component", "PreparedFood_Catalogue_medieval_food_galantine_of_game", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a2a8808f01dfe0010e81f6de4a748cf55621286d2d6ac422df292060fb09f8bb"),
		new("component", "PreparedFood_Catalogue_medieval_food_khushkananaj_date_filling", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "73aef77177daf6cf2be6f0ac97a9dbb03668050846338b5734766dc608b32013"),
		new("component", "PreparedFood_Catalogue_medieval_food_korean_songpyeon_festival_cakes", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6fe216890db89031a69108282357f82b875c67b92bae0454aca02cfddef0d71d"),
		new("component", "PreparedFood_Catalogue_medieval_food_lenten_almond_fish_pottage", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9821912d85d83482e3b500f3b829e8182ae4d7ac8fbe11331878d1cf1261e0cf"),
		new("component", "PreparedFood_Catalogue_medieval_food_manti_yogurt_dumpling_platter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8c8f77babd876fae1fdc91abb3606095c13287d3603ae846b9481857f4a015f"),
		new("component", "PreparedFood_Catalogue_medieval_food_pistachio_like_nut_halwa", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "073c4425106bbb54b0c87c7b44aab088de0f56ca50030ebd246558033ae772c5"),
		new("component", "PreparedFood_Catalogue_medieval_food_royal_snow_cooling_sweet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a45cdcc63e3745713744776efed2aa1fb473a93a1ab2accab6c07c81ecdec37a"),
		new("component", "PreparedFood_Catalogue_medieval_food_saffroned_frumenty_with_meat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5f890f8bd857d79b60d46a8ad8f9bd40041c1634b9502b0c1eeadf738b01542"),
		new("component", "PreparedFood_Catalogue_medieval_food_sahel_market_meat_rice_paste", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "275b68f6fe017b069e796c0bcb027e4a010a229def7a4121b00329863d6949af"),
		new("component", "PreparedFood_Catalogue_medieval_food_small_hand_coffin_pie", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aac7edce6601a1278aae8b3b786f38f33dcbb3146ef76ad8cb218f074932902f"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_asparagus_and_leek_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a424c56f2ca1f2da99cb42314a0d26af652c47bdc2980f4d62194c99895643fe"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_bean_and_root_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c178ef1931128d80a4f3f6449ec7e4f52f107e499be5793adc8ebf077227c6e3"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_beef_and_lentil_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6bc24b202736346aebfdbf08eb0e08c050d92b83c5efb231d3f70a416ddfbc00"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_beetroot_and_mushroom_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9396ed6a7ad00c0fecbea29238565c937cd7bb13f9c032d835c6238ab86dc372"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_barley", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1511dcc165995dc81432e1d07af5a1cc18695b70cfbf16008e709e1a3f23c0b4"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_turnip_chunks", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c2e4bb49fcb36334b63404eb99cfa8196f22b5bdf276a7f9a0630fcd897db175"),
	];
}
