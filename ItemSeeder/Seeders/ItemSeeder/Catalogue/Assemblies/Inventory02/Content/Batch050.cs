// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory02Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch050() =>
	[
		new("item", "medieval_food_japanese_bean_yokan_block", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f2bd7f2efd3393f2b0f57156d91e93b66a88b85cd4151b6ee5ea0f4b5acb24e7"),
		new("item", "medieval_food_meat_rice_muhallabiya", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "05b54cb737dfc608c69c05232f5ce51f27d7d09f29db5ad6f492d87735cded8b"),
		new("item", "medieval_food_persianate_herb_kuku", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "87d96989f1f76aaf976577bbe2cde123e337968a780ad57ed7c8f924b4825b70"),
		new("item", "medieval_food_royal_heraldic_subtlety", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "59622317869cb5ce12e8bde31d174001e89bf353972895d7f826e8d376fa506d"),
		new("item", "medieval_food_sainted_figure_marchpane", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "31d9ac012675d3d5b537aba888672333e9b90a41e424213a9ed8fc053488f6df"),
		new("item", "medieval_food_samurai_miso_rice_ball", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1aa096cc5f18eaf0b952e0873d7b88cabf7346eee4b8b729f76ab21cff278b02"),
		new("item", "medieval_food_west_african_leaf_wrapped_grain_pudding", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "661a667beaaeedc46faa55d5b0ab873c2553039ba54756d4aa0e80bf7ff26c79"),
		new("item", "medieval_furniture_bakers_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f63f81b1ec40cf3043547a01433471f8fecd9e6ae23711efb01b0c2cbc42e27f"),
		new("item", "medieval_furniture_campaign_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "771224aefbda31e1e7cbe29397612ddcc437ada3795000407ace7c4f16db79ae"),
		new("item", "medieval_furniture_cushioned_bench", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c24f0c8c24b80ba447ae8b116d060ae626ecdff9cfaf0aeb4f06b30580042872"),
		new("item", "medieval_furniture_inn_round_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4205ff0d546a086e22b3ab96f395ed7236ac4505d1d6e0fdb248d479cae44450"),
		new("item", "medieval_furniture_kitchen_prep_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f30a3f1bde5d1e019a0f5267cea956d9e50ed87bfc47d58a9350613bbc98a415"),
		new("item", "medieval_furniture_northern_carved_chest_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "383534b55cd8ee1f5c6a7ff86c63d138f856705719807b8aef35fb5dafa50ccc"),
		new("item", "medieval_furniture_plain_high_seat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e98cd50b191f8dc8c637d6bd2166dd8cb752bb2f8ba0441e59e0be64608eed6"),
		new("item", "medieval_furniture_plain_small_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "19b7243e2c86ae277b48078ebc908107c0537035ce05cf92f66408286d14158e"),
		new("item", "medieval_furniture_stout_work_chair", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b75e23234644a75e3d04289ff3ebe4f9a2cef6cc25d7e1542d4afe8220e6deb6"),
		new("item", "medieval_furniture_work_stool", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc3ab07a4da3159fe2f86a4cec2c25f5ad416937ab72d4df23232e8c37847325"),
		new("item", "medieval_goryeo_headcloth", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a33f5a89f0c55e41b5268ddb582f21b0c97a311804c104ca12f7202026b4a87e"),
		new("item", "medieval_goryeo_work_baji", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd71068f4a54720bbb394a44ddd6ff7c1563eb9263e7b60646b6587987edff7c"),
		new("item", "medieval_heat_bronze_table_brazier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7d05ad6b4cdb3417b043c32bcaea177cfad2fc8c65a09ee9e95b548bdc582e0f"),
		new("item", "medieval_heat_east_asian_cast_iron_brazier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4c6036cc0b55fbcf7783bb87a4996ddd0aa10951198e5ea43b37d91ad72d04a0"),
		new("item", "medieval_heavy_wool_cloak", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "623484bff35e1d9e00327acf0b1727ff0c55ec386b236b78c17a2532c53bfaef"),
		new("item", "medieval_hindu_brass_offering_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c8099b52176bff2300fc2b8419c72f610b6c7141c6a59c8bdba34c032133b610"),
		new("item", "medieval_industry_stock_armour_scale_bundle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "22a52f89cfc5ab8c00a381bb3ad4d757f42c9905fa3dd96418603354031f4138"),
		new("item", "medieval_industry_stock_glass_pane_blank", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7aaa892a49f3ebc7499c79320b07be543ca0bbb55aed0cd757d99feea4b6c237"),
		new("item", "medieval_industry_stock_rope_coil", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3f68e9c855c1842218dad20353a53487b2f79841c88b408613a282a34604f6a2"),
		new("item", "medieval_islamic_taylasan", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1d311f077205102aa079048891e1d55de8e06f024a4e4f6269a10902feea3ac5"),
		new("item", "medieval_jain_white_shoulder_wrap", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2fdb518e5f3b3ec49e9a79c3d494c3454b5b203da28798160086b7eb368563d8"),
		new("item", "medieval_jewellery_brooch_coral_set_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "edb9541ab4c1e728867214a5f085c0a26bcf15c966a6a5f3277b0b85e136eee5"),
		new("item", "medieval_jewellery_brooch_lapis_set_court_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9623dcf6a910cf16799366261ccdc2a8b56eb7b1c1b6709a7789ca8110d7bb78"),
		new("item", "medieval_jewellery_brooch_shell_faced_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed6844143517912b978a7d5171643a6b651e72dd0ab192d306717190d1418eb7"),
		new("item", "medieval_jewellery_common_plain_bone_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9cc47ff9e72fa8a91247b64cb69142a9bf1a697784aaee224cedf3c6b79a1fa6"),
		new("item", "medieval_jewellery_common_shell_chip_bracelet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0a121b768bc536cdf4e81a0fc7edb790a800b44f23971aa12f3f948ba6d17fd7"),
		new("item", "medieval_jewellery_ear_pair_of_conch_shell_earrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "44665b8b8f84b9cfb263b889443ad5fc353f8a399785f216aa8a089d7980b1d6"),
		new("item", "medieval_jewellery_ear_pair_of_jade_earrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ab7893a315ca9923675fecd1ebe537e5b224530382ed0097db7b39384f06b234"),
		new("item", "medieval_jewellery_garland_dried_marigold_garland", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "56c63b0835f7a58c91e4f8cdbdeb5882b59da7eb958f66588ea513585dd800e1"),
		new("item", "medieval_jewellery_head_plain_brass_circlet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf59dafb524643ae60b9812cc46a0e1276a2f9b77ff6fd1f47c1ba40e7aeda30"),
		new("item", "medieval_jewellery_limb_coral_bead_bracelet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "36a3ccd87284f2fc11b6b719a1518fada0d0ff32aa452b783b3cd358e292338e"),
		new("item", "medieval_jewellery_limb_silk_knot_bracelet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d635408519fc803539025c170d6668b23861252bd8753f6a37611c4676d4e9ee"),
		new("item", "medieval_jewellery_limb_steppe_silver_arm_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "64e075f2ae362af98a9336620713c901f104bf9a04d1571822300921298b09e2"),
	];
}
