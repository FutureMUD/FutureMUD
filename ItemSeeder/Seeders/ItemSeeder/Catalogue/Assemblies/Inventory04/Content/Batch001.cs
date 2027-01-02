// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch001() =>
	[
		new("component", "Antiquity_Bronze_Stylus", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "47a00d5f946eb9104311ae4936b01393cfab9520445d1688cfbab3cf1a0753c7"),
		new("component", "Antiquity_Reed_Stylus", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "da7bf563ceba524a89933fbc16a95818a97f082dd1f2b943bf3b66823e216477"),
		new("component", "PreparedFood_Antiquity_Stew", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3153a6b24ebc1a7925d2454c1621d35e5237e270470b336d46a1643355c2c83"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_andean_chuno_egg_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d976c0ca9525b43d5d54b1b001076ba9c21aeb51222685d0ed0abdb47f2c33d2"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_british_tea_rusk", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4c98c7cdfbd9160f71c9d3bd1456101582fae711448022995e3ba514427be21c"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_caribbean_enslaved_cornmeal_ration", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3786eb8616fdec06db072568c804e8a6c19317d8d73155b3d22fcfd27b95ac41"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_dutch_poffertjes_plate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "99d5970e8096ce61c9b929662738340ad8d07ea3aa8ff6435073b972b8e55702"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_brown_ragout_meat", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e3cd8433a107b18bdd26668bd45ca66415652eb420a5654038ad5ea6f0f0db44"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_german_coffee_house_linzer_torte", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "34a9b4f16788033d50f0141f78ffcd732b678f449c0f6132aa86e1f4bb5d455c"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mesoamerican_pork_tamale", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c3caebcc30d1a132744ce39d03262e9799cdf4d0ff11565364144f4eadd399b9"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mexican_cacao_almond_marzipan", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "20165b540d0b35c8c9a1d9e02f78e728e5fa303795f3538222116673ef2cf147"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mughal_dum_pukht_meat_rice", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c8de89bfd1a1839dd296d822edb56b200a7809a4da5b493ce2a24ed580276eb"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_ottoman_quince_jam_cheese_plate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "670fbe2f3879b16f06c644c3510b4a960a673017a82129138df4d471eb3851a9"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_ottoman_starch_delight_roll", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "cde52c203d76ae089c6e4b84e41eb0853b7a935086e7e175aab30d683cca2692"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_woodlands_hominy_bean_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5cd62da8efc73d07140600e71e73a7a5cfa6711d0439b6375a2d94c552e51567"),
		new("component", "PreparedFood_Catalogue_medieval_food_almond_rice_muhallabiya", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6b30ef898e1a6b550f8dc9a008a82c2c6408b621154bc1a0b47e88095a7e5d23"),
		new("component", "PreparedFood_Catalogue_medieval_food_almond_thickened_fasting_sauce_fish", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0327a4bf519efc69421a055f7aaf1c0db59f34ded99ce74ddbf60e8e83caad78"),
		new("component", "PreparedFood_Catalogue_medieval_food_cheese_filled_rissoles", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "727ef05d5d3ee41e39ceb48bf71657c09d68430b03d89bc0dd442ef2deb6d33c"),
		new("component", "PreparedFood_Catalogue_medieval_food_herb_flower_omelette", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b0011da32680d690ddf4cfd868eb7c069ba761c6c82833f62a31fec416e6af6"),
		new("component", "PreparedFood_Catalogue_medieval_food_japanese_bean_yokan_block", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "edbeb516fefdcefd87ae99078c03ba01c6a16077bca21cff33a12b85e4c0e6db"),
		new("component", "PreparedFood_Catalogue_medieval_food_leaf_steamed_spiced_fish_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9f1cc993148008c67fc6d3c28d056f895228b9f57300b10ba17984a531af6410"),
		new("component", "PreparedFood_Catalogue_medieval_food_meat_rice_muhallabiya", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "808f317b84fb9642ff60b02814adb01084cb2cbe890be1cd188c998de98e4092"),
		new("component", "PreparedFood_Catalogue_medieval_food_sahel_honey_millet_feast_mound", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "78c35ead3b30f0340b7bff25c0238796b544a68e85639955afb7a8c9b9a94da2"),
		new("component", "PreparedFood_Catalogue_medieval_food_sainted_figure_marchpane", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c8ef943e95dd5e03d8d6b1ec3ea9572326b522a8e360242c9fa35d2ccfdf91b"),
		new("component", "PreparedFood_Catalogue_medieval_food_sanbusak_almond_sweet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9279c50686e5471b061bbb9b37b9e148c215d278ccc30d1e3636f643b7b8c071"),
		new("component", "PreparedFood_Catalogue_medieval_food_sanbusak_cheese_parcels", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a228daad8b0cc14159a9958c3c4b601af1af302b40e0254028373e3c607349a9"),
		new("component", "PreparedFood_Catalogue_medieval_food_sikbaj_sweet_sour_meat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e055373117b72cdc2778c217ebb6ba98bd68729fd4d56df0a580658f34a83bbf"),
		new("component", "PreparedFood_Catalogue_medieval_food_song_candied_fruit_skewer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8820885d979a9a353a19e13db0eced8ffcf477841c245176ae97d1be89749465"),
		new("component", "PreparedFood_Catalogue_medieval_food_steamed_jaggery_rice_dumplings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "05adfc03186330a295a9dab3b22b762206b0bb9797ccd8fdcd732f2f37eb6e5c"),
		new("component", "PreparedFood_Catalogue_medieval_food_sweet_bean_zongzi", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "820b7bfe5d90b86e623890fa99a243ca42b57183c3a7307f8cdc81582c598f58"),
		new("component", "PreparedFood_Catalogue_medieval_food_west_african_leaf_wrapped_grain_pudding", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca2365a47706962c824551135f14b40d4291bf58546e247342523ee44d2ccc20"),
		new("component", "PreparedFood_Catalogue_medieval_food_yuan_knife_cut_noodle_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e32abccffb9b1c9745a07fe523aeeb635b79f9de714fa7fd73a3fc58a6abc28"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_apple_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e4a81c1de5a6a7e73dbb8cd6d79e5f35312169bf97dbc9c0a54d26c4f9d655f"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_baked_onions", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1cfcdc7cc1076cd97c80953b8b771089bccf044ed1d2a9dd8b517034a77a947e"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_baked_stuffed_clams", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ef171b98c1114aaa7f68cd2a6bd56742572fdc689159151a404ee6abe8a84b8"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_beer_barm_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "334c992686fd649855eebe11a65532c80b9618b69a88d5bed66defd64cd846b3"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_beetroot_and_leek_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f1f08d3c008fed6e83ab056f6f45d1dee8384a18ffa19bac9d1d558909ee2def"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_beetroot_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0b26cf2351acf2eb4bd9b2f6e8eca5e41689a821958556f5a4112a7f8a476296"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_black_bean_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d90c25996c3611e2db2e6c781920cccd65cc2d965cdbdbea5daa9a245906fd3"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_grain_with_egg", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f327e018593047b44e8fa739d3bba114a12392c9e62d856235fe8f1207a3fc4b"),
	];
}
