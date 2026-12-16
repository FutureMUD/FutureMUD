// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory02Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch060() =>
	[
		new("item", "renaissance_door_msea_door_bar_387", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0e60d74469a59adf8fe7405d5b43da25f882af5fb67f674ac3aea08568cb05e4"),
		new("item", "renaissance_door_msea_hook_latch_390", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dc091204ba88a6a4066e9542ed68d72309f543e71c24bcc4fd59203f1cbdf596"),
		new("item", "renaissance_door_ott_master_warded_lock_186", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f1e8a37b9a4cd84a2f36156fefe4a40701ff5facbaf7c0c9f12b31d3c97baa56"),
		new("item", "renaissance_door_pip_ring_key_216", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b80152a09ef720200bd7158287b275958ffd3265cd47bf2f702f85a05cfd3dec"),
		new("item", "renaissance_door_rse_lockable_door_493", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "abbac80428f565de5564c2b960658d27126959d839aed41ea8e5c53b89bccb2f"),
		new("item", "renaissance_door_rse_screen_482", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cac2f59c1520009cefc23d58470b8941e2cf0d12d4a573a73d53d5aa95d5408b"),
		new("item", "renaissance_door_sai_portcullis_pawl_472", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f06ced2ff873c9fa1309be273ed6708eae0fefaaebde7ceb5c0a2171e2297d42"),
		new("item", "renaissance_door_sai_screen_454", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3acd8624cec0ce779d0d0d65970522392e4388763dcb091ea94573ab81517f6d"),
		new("item", "renaissance_door_sai_shutter_453", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "abc157a4c4f4c311e6305e3a35add14ff3faaa64c4808ec47d46a4ffe7db4e5f"),
		new("item", "renaissance_door_sas_warehouse_gate_233", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b301025cb946eef8e05936c2dd43d7fafc365240760b6a6038369b02d2e9174f"),
		new("item", "renaissance_door_sem_lockable_door_353", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e57f898468aa3dbbf8e8203649cbf7c3ccd9dec42621d3fa643ef3914062cd1"),
		new("item", "renaissance_door_stp_barrier_404", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "89c12b48d01f4fa251d248247a5de3d93711d2a5a612b39ab12177e2a31d5aaf"),
		new("item", "renaissance_door_stp_lattice_gate_399", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb3a2864f6873ca2ae751d5624c9b2eb0e85a6cf89f1e49ec7d5a3f6c339bec1"),
		new("item", "renaissance_door_stp_lockable_door_395", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "08239a67b4e7eb53b1cfb16036343b87face460ffef668cf3fb9eb7a0dd30719"),
		new("item", "renaissance_door_stp_strike_plate_419", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "18cd642c1b17a8257a718fe374829b4717a93df1641a389645882d66c0cc4f3e"),
		new("item", "renaissance_door_wer_hook_latch_26", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec66c090425ef7d245bbb05fa38ee0128b006846a874683df9cbc8c58ee99475"),
		new("item", "renaissance_door_wer_screen_06", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "19366099431a8124dd9e862c59f7e70df5e8c96f08ac57870d8c77b433022450"),
		new("item", "renaissance_drug_antimony_wine_bottle", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bd5cd78a0b326b3f20eef42ab52e6a175bda5c4540554be7b78c036cba5fbb11"),
		new("item", "renaissance_drug_opium_tincture_bottle", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a584d92b4cc0faf11385c54a25165405e6f4b0bfeeb361342a5cb7bec6dfad2"),
		new("item", "renaissance_drug_sarsaparilla_syrup_bottle", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac54dd303af443573e7e4447e7d71ae245026ef109c353700273adede2f2c53c"),
		new("item", "renaissance_food_andean_quinoa_like_grain_cake", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "808c567ee178c908e14c9e35a2b62e6ff037fa4f1fc9a901566117ed95fefd8c"),
		new("item", "renaissance_food_aztec_market_insect_seed_cake", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a5fd7e17cf440737a6c12daaeedc8f5f312781069477ad9c7252c397de0eb850"),
		new("item", "renaissance_food_clarifying_meat_jelly_bag", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ccbac6c555fe4ef619ffbe1fb633864b53544670f6969aeb289618b45cbf55bc"),
		new("item", "renaissance_food_italian_vermicelli_almond_fast", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "921da3d7f1cf0bc0a6882412eb0f13a9f7d0fd47af78422433af5ea5b52054c9"),
		new("item", "renaissance_food_japanese_miso_pickled_tofu", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce65339fc402746083d3563f26bacaf1f969c0b499ec1c5933441526d56d5073"),
		new("item", "renaissance_food_joseon_new_chile_preserve", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "08a4861b8da3aa21ab1cfd176ef8d115b88284bc6f93e947496bc093eab0dfeb"),
		new("item", "renaissance_food_mande_ground_seed_leaf_sauce", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f54ea6209b35d097dcefbb698d0ebab7f1403c47de9460329451bd9daebd0bef"),
		new("item", "renaissance_food_maya_achiote_turkey_pit_packet", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e511df3d8cfd2b46585a352efe6ac793ec919960ac94f4e56754f90a5b7aa4c1"),
		new("item", "renaissance_food_ming_dragon_whisker_sweet", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "983cd9b5612eb60df339da61176fc14a948f2255386ef94e6914c243c6af327e"),
		new("item", "renaissance_food_ming_sweet_potato_ration", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d3f64c5ee3bcce4af496a7cf79d3c113a5e0d34af28e809ed9316d79c531be7"),
		new("item", "renaissance_food_nixtamal_wet_maize_dough", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ab2fe196f23abd2ed469c52a6cc75bbb097fc4787fb7acee1ffbaf7a44703509"),
		new("item", "renaissance_food_ottoman_cabbage_sarma_rolls", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b4024de1d4f8a077080112d22a97f0c94e95ab83eee3cae8d30c5e0331950de"),
		new("item", "renaissance_food_swahili_sugar_almond_pastry", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb6bfb061703244adbf4ef4203ab04e0beda0c20a795c8b422df30d4ebced7b2"),
		new("item", "renaissance_frontier_split_sleeve_noblecoat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a87fa856ee25c7517a6bdbdcd7751046caf56ffe780b87684c3805f0b1eaa4a7"),
		new("item", "renaissance_furniture_aca_corner_table_01_lockable", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "50a05ce6767d67223cd471eb9779cd0740dbb4a02a47802520356138cf9d724a"),
		new("item", "renaissance_furniture_cen_side_table_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8687f57f546c83e323b6c562b080734ca002d43686412fc0245e593e42d0dc8c"),
		new("item", "renaissance_furniture_col_garment_armoire_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "836b6d83adc2f197e571069d095934d745a6227cc69549266d13c156bb48017f"),
		new("item", "renaissance_furniture_col_lock_fitted_wardrobe_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a6f279a62268dbc83a8fefe5ce515f18b9f0763d5d3eec4cdd7a535e315109c0"),
		new("item", "renaissance_furniture_col_low_drawer_chest_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "262080056def31bb4a3df7d4a9299dada4a5deb72be117d116e535785f81ae48"),
		new("item", "renaissance_furniture_eal_hanging_cabinet_01_lockable", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b73a5d79b545d982b5460167b57c6748020125e9e40fb5e14e7011ef2675c19"),
	];
}
