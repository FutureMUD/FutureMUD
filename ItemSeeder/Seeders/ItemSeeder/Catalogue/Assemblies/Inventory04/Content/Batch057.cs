// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch057() =>
	[
		new("item", "preindustrial_food_dried_mutton_strips", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "76f7282a615981919d6110ba57afb9ef902bc365a5d7e4529147a8c5c41cf126"),
		new("item", "preindustrial_food_egg_and_bread_sops", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e15ae55771ada9ba9d1d7594caa1c3150a7c50054e3ef5fee9066f5180bd2e7b"),
		new("item", "preindustrial_food_egg_barley_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a6e357d90b0fd677fffd0675e3b141632a5ee3488c825889b3f57770c42a397a"),
		new("item", "preindustrial_food_egg_glazed_feast_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca60c2811df414dad08183b02498eda610313d16d46313cd738d0d41aeb16b2b"),
		new("item", "preindustrial_food_famine_husk_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "219545197ea502689bba5bfe98c260c000560097db64bd2f7990428c526ae317"),
		new("item", "preindustrial_food_feast_grain_platter", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a721a97c44f02253431a84280323ab4aaf997ef5e1e12275bbb7a9bc98e38b6"),
		new("item", "preindustrial_food_fig_grain_pudding", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "01b8c9717577153db9b9444653df15f9c39b5f1d61c8a725da240864133f546e"),
		new("item", "preindustrial_food_fish_mushroom_potage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d0d98662acb6b047ae410f01e5a2486f753867eab9de579bf1f71371ad7a5a3"),
		new("item", "preindustrial_food_fish_omelette", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c75b1156ae4c3a8bab735e85a62be7dec7fdc6b910d1c0296970907149c9b19"),
		new("item", "preindustrial_food_fish_rice_congee", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "308fab069507644ff5de5c62c2730ffdc0317c51e197343823eeed147e6a7e94"),
		new("item", "preindustrial_food_flattened_dried_sausage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8140b62a06f25af32467a7a86a216c3364c75dfb7a2a9d96958dd7e83af24f34"),
		new("item", "preindustrial_food_flour_dusted_fried_fish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f6210ceab7d7165cbfee006b9a9b51fbf753aa8f29589871a65078f342b4418"),
		new("item", "preindustrial_food_fowl_meatballs", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "37e6bc9f287d575ed74128e83823b2e3c94049e3704909783d08d9cdb4df3090"),
		new("item", "preindustrial_food_fresh_berry_bowl", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7dc369b6f7331c4d74f85abb54248dbef98334f1eb2ebe2f98a97d50f46c52c0"),
		new("item", "preindustrial_food_fruit_filled_bread_roll", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "267da27adb81167eb33e542471ed4f698f81f8eda7daba2612c1d323450524c8"),
		new("item", "preindustrial_food_fruit_stuffing_mix", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bab68548e959b8e903056d108ff758821664cd953a540699f9d494fc534a934"),
		new("item", "preindustrial_food_gristle_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0b9f1bdf5041de7e2176bf456d331038e632d7765e3987cab82fb6e122544cdd"),
		new("item", "preindustrial_food_gristly_salt_meat_scraps", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1425eb64b707ae977c6a36e6818e2f792a26987d7b8c75ff0454a50a4fda896e"),
		new("item", "preindustrial_food_herb_noodles", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0fd3f4d7800223e480d2ab3ab3c37f7fbafefc1ae969c33480ffb68c6d1ac9ba"),
		new("item", "preindustrial_food_herbed_broad_bean_mash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f60636f98de548e9d65730578c337d9221f46bbfd46269e3622cc19197390f44"),
		new("item", "preindustrial_food_jellied_fish_portion", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "94527c509905511d3afb1c9e34e8171306c5acf9c2c1da2f318a9b1ac376128e"),
		new("item", "preindustrial_food_kidney_and_onion_skewer", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "717c0099690b4540a3e3620ffc629f053bdb2712a1789528b48894a531621201"),
		new("item", "preindustrial_food_leaf_wrapped_corn_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6cd35d7f8359ce2d44c9f68b9bc4934db9128018ed08d5107cce2da5d7040719"),
		new("item", "preindustrial_food_leek_and_mushroom_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1631959c9c90a9ff28bfe06f81d30198d1c679e49e934fff0979881c899da47a"),
		new("item", "preindustrial_food_leek_and_pea_mash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "44a61b89b7ea5826fca5ed4c370a0b56c834b3cbd6a8832e7a22d6319168d4d9"),
		new("item", "preindustrial_food_leek_garlic_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6d9d1720c563502847c2687701af31766593b6f011451583a4ffe25cc5ad7326"),
		new("item", "preindustrial_food_lentil_stuffed_mushrooms", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c523b4fbd74efd3b6f17418340f390a0a05c1ca423c0ce00b6bc5335975aa19c"),
		new("item", "preindustrial_food_luxury_spiced_cured_meat_box", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb6af7cad4cae4cdb65ebf22f6d6b9c5de1e96bc3a3cf7f0b9e804fedc3246b7"),
		new("item", "preindustrial_food_meat_dripping_grain_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2a7ecc33c1477a2a6df395d0b075dd2a61b51209c3ef9ec8e4cbf993596213c9"),
		new("item", "preindustrial_food_meat_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "817cec105027478ac5123cc7091a9880f6ebc3af9220de4e867b60b3b905c0a8"),
		new("item", "preindustrial_food_meat_sauce_noodles", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "44f0c56dfeceea02b64a61b2d95b95d1e7120cc63c6dd2adbcea238a6f99f7a0"),
		new("item", "preindustrial_food_milk_bread_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4e168b13aa050612eed408de802365b54c1661b1489aa36cf38bbb43b1583488"),
		new("item", "preindustrial_food_millet_fritter", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "76d231377779b19c452e7ca6dd4cb11067456841a677dcf9a05142c281d87594"),
		new("item", "preindustrial_food_mixed_mushroom_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c7a4406725d5a99524f8061c066c9884a76915971801bd57dd811e322966848e"),
		new("item", "preindustrial_food_mixed_vegetable_hash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "167fd99f9b17b9aab11c99d998fa96cfcb37c65337bd09cfa4e6dadfad37789a"),
		new("item", "preindustrial_food_moulded_banquet_grain_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "31fd2fc72f420d255ba00bd9b4ab6617c4080d8918b0e348e50624e900a2a13b"),
		new("item", "preindustrial_food_mushroom_cabbage_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6b1ec08647a169c91241c8904779f264793d7e3f1221373e635c532f2f7528fd"),
		new("item", "preindustrial_food_mushroom_omelette", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "20d30101fa09d62c2e2fae10f841824774e7e5800bce5a9a5ae029e86d13d028"),
		new("item", "preindustrial_food_mushroom_savoury_spread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bc812fabbdfc325076b3e09df69a018d313e85e36334448ba994b92413e7cb4"),
		new("item", "preindustrial_food_mutton_and_lentil_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4b72fdeab915c7d3b08a4ce7d1b42230a94e401f7cc9069fe8e9b1ffbf5f4539"),
	];
}
