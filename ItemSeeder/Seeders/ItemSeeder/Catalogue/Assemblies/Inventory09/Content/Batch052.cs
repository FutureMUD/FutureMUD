// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch052() =>
	[
		new("item", "medieval_plain_wool_shop_gown", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1eac96b8649ef336f9fcae1177a90e0788b1e8ff0a0943bbcbcd50e4932a8d3e"),
		new("item", "medieval_regional_christian_iberian_olivewood_saffron_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8e9d28db991c512d87f62a8d570fa96a8a0441f1f817406fa49139682e1acc1"),
		new("item", "medieval_regional_early_anglo_saxon_ash_tally_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1b383a82fb0c49dbe7aab9602fb27d9263a22c8a9e3974c078b20509d9946f09"),
		new("item", "medieval_regional_irish_hide_bound_provision_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8d2014df2bd1be77f5eca8cd1d8b0721419ca64b24eceac9fdad3284e666ead"),
		new("item", "medieval_religious_incense_box", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b31a7317effcb1c353db3b2019d11638c03ce43c98d2e0b47c69be8c63794f3"),
		new("item", "medieval_repair_weapon_mending_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ef5f993eab6b93e5dde34cfe93108f4a59203273e56aadbda02a0ac95ef2c769"),
		new("item", "medieval_sagion", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e17bf7bc46e7e37e937fa03d3ffbbbc9428232e23ed1281cac93b2f1582cb7d4"),
		new("item", "medieval_shared_crude_one_sided_latch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "16f68c44981b36a2c37eb1c92040bc4097ad39f105e39a31328222b3f86265a2"),
		new("item", "medieval_shared_heavy_gate_lock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d11ccfc8d0cd6068bae9b45f39729d444fdb50307c9e83687980aa530f7e253f"),
		new("item", "medieval_shared_iron_hasp_lock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6406790877c1042e94a0213118a08419bb75e71e129974e3e4b7ed1adbeed27d"),
		new("item", "medieval_shared_loop_bow_brass_key", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b57f0b4c28b2e55b807973dab3e5675d06ab08f3d63214431a73d06261cd9ff2"),
		new("item", "medieval_shared_yard_gate_latch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5026ea13a73cb434736173a46faf9d1df23a56b280e4cc3bce19df548bbd61e6"),
		new("item", "medieval_shepherds_hooded_cloak", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dbcba5a64664d13029e7ad40a8f15c1dafa07c240e4cae5f1ebc0c2f3f7bdd27"),
		new("item", "medieval_shinto_purification_basin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1ba07d566fad27b2ca5d3c0e0d85345ba345ed13ccc38063f1de6e39e06ce588"),
		new("item", "medieval_short_cotton_work_dhoti", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3c73589623fb9605ca4ca759ea49c28dda7aa73e5594a399d1665901d3efddc2"),
		new("item", "medieval_skaramangion", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "23636f34296cd959e355203bec41487676d934c1872d3878b0cea46eb37f477e"),
		new("item", "medieval_soft_leather_slippers", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7acba4874fd5c5259ed75670e17235fff557c1ae29eb84fdd0efdea068e564b1"),
		new("item", "medieval_song_cloth_shoes", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9023d30963e66fad34876dc3f202c061b74a0c31bc5eb7bbb726087476dc361f"),
		new("item", "medieval_song_round_collar_robe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5daec481014793f74b98407e47eaf96a8d0576120ee7827752749c584fafe098"),
		new("item", "medieval_south_indian_work_veshti", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cfba6084754ff427d4a150589fd955681c06067035b688c1c3056f9f9366abee"),
		new("item", "medieval_steppe_felt_boots", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ecd275b3d7a7f59732e8ac9adf2a1389ca6acd7685e61e505d62b7e9142f8c69"),
		new("item", "medieval_tableware_brass_goblet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a376394597a428a308da1196e301285c4bdb6c2ce16c741146221360978d40f6"),
		new("item", "medieval_tableware_ceramic_decanter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e5c13b8344ee849371b10085a1e60d9e70e8b25909eecdd94734119368146313"),
		new("item", "medieval_tableware_corded_wooden_platter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "999081c891097b78e55d8917501c5cb2c7450c484ae16c58d0f8df7300ad8645"),
		new("item", "medieval_tableware_fruit_dish", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eea6e7e2f66498258604cc620dfc2a49edf3348ec381237987b90a0927465f2d"),
		new("item", "medieval_tableware_honey_flask", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4086d7870aa23f34bf70465c1ec4f53a4df2bac128edb7eb52c8a5c945961137"),
		new("item", "medieval_tableware_pewter_ewer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "daf071da15dbfd9481f7a9d8c16415b47135ac7b57f66f09028d180772856732"),
		new("item", "medieval_tableware_shared_east_asian_bamboo_serving_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce4367eef4923e1eb728fd71a049b88381bb94f49b70832ae213048562f63eba"),
		new("item", "medieval_tableware_shared_east_asian_low_lacquered_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d99a3c05be1f32e95e7344c15e5151c850d20e7b98788b711008f7debb80fb7"),
		new("item", "medieval_tableware_shared_western_european_monastic_refectory_trencher", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7185bbda09e90d3d825bcb8f02ca90d87236f4afec0ece734c9932df85eafaee"),
		new("item", "medieval_tableware_shared_western_european_pewter_salt_cellar", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "77d0c7687df76c01510b972401bd3f1b20cfcfc5a0a4a94d61935eaccd540d14"),
		new("item", "medieval_tableware_stoneware_beaker", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dfdb8ef6cb464569b4758188f48629cda6441860443498b4e35c31051225b448"),
		new("item", "medieval_tableware_wooden_canteen", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a015328975e30e0e2a7f93557d4fd9a9330726f475cc4c9deefab35b0410aa6"),
		new("item", "medieval_tool_block_carving_knife", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7729834d6331c29461826177cd5b5988a783ad54557a0103610bb23c14174796"),
		new("item", "medieval_tool_felling_axe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "736e7ef61670c43ecfa15b5c2863482279140c4bd5419b368c946c278ea26087"),
		new("item", "medieval_tool_fine_saw", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4721b3a848fa54a508e0a43dce1c3e38b16b15f085fbf5732bcd7b834209280b"),
		new("item", "medieval_tool_locksmithing_installation_kit", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "40719e84ca256e329989a0ba4e04131ca0198a4d32099db245e34f839cd67766"),
		new("item", "medieval_tool_raising_hammer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8d12337199d84db2482943a3b7126597034f0bcdeda1e12fd26df750a4d6aa28"),
		new("item", "medieval_tool_ruling_board", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "df0084cb15cb3deb750f0c038e2b17443e3889fc44dc59864ef6d13cb0bdff32"),
		new("item", "medieval_tool_suture_needle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "72e8dcbafd730041d3965d982dcdcdd83cfd67371772f493d047f07e99fff65f"),
	];
}
