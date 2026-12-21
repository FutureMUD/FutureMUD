// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch051() =>
	[
		new("item", "medieval_pair_oval_brooches", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "844251b5447ba159b1df9cab84f4c08df7144c95a7eb5931efb8b13f1bd7a601"),
		new("item", "medieval_rectangular_wool_cloak", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4547f8e27508bbc5b988e4b654c8d7cd4d17b201227297bb8cd8f2edf1a70292"),
		new("item", "medieval_regional_goryeo_pine_merchant_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4e5f1fb8afb78b652ebf5d72b8055fd1d94744b3a37a1c08748c5886b26e5457"),
		new("item", "medieval_regional_magyar_bronze_mounted_saddle_crate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "11522af41594584d3f00a1442701d417bd14e228f25156a1720048cc8e372986"),
		new("item", "medieval_religious_painted_screen_panel", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b60b2add8057651639ba1baeaae45190d588e8616dcf75f06dc63035149af61"),
		new("item", "medieval_religious_water_ewer", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ba214fabf0ccaf3c41e732fd5bc5e05296fb4d6a14ffd9e74b0b16f71f781d42"),
		new("item", "medieval_repair_glass_poor_lead_patch_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "19e878197208e20896c390c9868e6a919ca8837e15990f312096efb64a6acd17"),
		new("item", "medieval_shared_cupboard_latch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8afc2e19b421935e4e5b04e5e5f11f978959c15c5f746617d25a73b98c90b40d"),
		new("item", "medieval_shared_door_latch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "924825f6733fa105eb683faa0a04aa2bbf1123ea6c57b05fd31fd8f4c0514f33"),
		new("item", "medieval_shared_sliding_bolt_latch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2c972ef2344096629895b1f132fad464054c0528f78238dfc521b284648d4ed"),
		new("item", "medieval_shared_small_chest_key", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "76cd77adc22f213247ce3d06815e684e409736b505d60579aae380d545f05e9b"),
		new("item", "medieval_shared_tag_holed_warded_key", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "54e5885b4b116233034eb2f01c953e7134714a9a45b569615e7456bbc5458eb8"),
		new("item", "medieval_shinto_offering_stand", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0553b148f81e4841f5df46c0a21b8831ac35def7009c8839a848078d5b22a486"),
		new("item", "medieval_shinto_priest_hakama", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b2a70ec6037bf3358afd50b9c713ea5f52bf52defe646e7f94b894e7932cce6"),
		new("item", "medieval_shinto_shrine_screen_panel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a3e225d1d198a73c3b072ab560626804345ae51da95d1bd32757872ad5ba718"),
		new("item", "medieval_song_china_cypress_brush_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd6e8aaeb9530f2d4e625d5e3d92e60ef668e55e6507074c5b87e04ffb4d5d40"),
		new("item", "medieval_steppe_ritual_felt_coat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a17aaebe10e11f258f0de7d642e1fb32cd896a298e4dc2718edef6b2cdebdaf2"),
		new("item", "medieval_steppe_turkic_mongol_felt_lined_travel_coffer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2f5404d34fcd1dac688cc985ce5579f01ea662b3f1fe99dae3cfcea93e7ac795"),
		new("item", "medieval_tableware_ale_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "969bcd036b0093a05d80c122bcb0db1cfc60ce2162c7ceb4c4e259a271191fd5"),
		new("item", "medieval_tableware_brass_serving_platter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "423a06254261fa75cbf9fc31de5c787d2c926c01de71c223f0a0a664afb95302"),
		new("item", "medieval_tableware_earthenware_beaker", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1d20e2365281dcf880d8bddfe09713103bbfc4555bc8a1d1662ee0e2cc12d846"),
		new("item", "medieval_tableware_fruit_platter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "af0a763ca826dd1680afa1aa8e290ae76cfc354617a24790bd8a1de2c189dde7"),
		new("item", "medieval_tableware_salt_dish", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e20f052db913e7a881b58c16dee769b8f27932739970c49cee858c22779fd48a"),
		new("item", "medieval_tableware_shallow_beech_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c79c0402c295d268a068b74e8f0c0a6d4c662f3bf5edf5c207f2dfe368fc8c0b"),
		new("item", "medieval_tableware_shared_islamicate_urban_wide_couscous_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ac573e852e6bb9b3c0095bad4265cb1589f194fc9fa29608aa1102904326f04"),
		new("item", "medieval_tableware_small_bread_plate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6ea062fde8de7a757801ce51a7e93a11bf1b3c8d317746e4d34e5361f6fd5cb0"),
		new("item", "medieval_tableware_small_wine_flagon", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fae1b6cc606f7e77ede1f6bbb2dadf510305338d5281226ea64f7261398515e9"),
		new("item", "medieval_tableware_table_olive_dish", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "334bff2f3f3b89fc8843d95b3d61d6aed27c513b6d0f4a9a8b954e9862165449"),
		new("item", "medieval_tableware_wooden_porringer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6c483e58f7fbe60b3e6fdab83262f02cd4039698b86dfa0af986ff8572e2151b"),
		new("item", "medieval_tool_ball_stake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d64e2066a3e9de84f8f85777efec03296abb202c4363c56d3d7948aea00046ed"),
		new("item", "medieval_tool_beater_batten", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5989b62c9d3b735a8ee9c17c6f01b0f8568b952610c14a8d0d6e3b1376f048b9"),
		new("item", "medieval_tool_bone_saw", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "90fc982f656d7ec6c984e58b4e44c3b2918218eb6a20a9185e840b68d7d31b54"),
		new("item", "medieval_tool_charging_bucket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ab793fbfc0426084bcd1957ca9575ef43e3abe8bef5a651c0e83bfac36790e3"),
		new("item", "medieval_tool_forceps", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ba113ee715ab79a9a1afe00c97fe25d46d9d9f2c61e458d6f9c402fe4231c8e2"),
		new("item", "medieval_tool_mashing_paddle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b021a9306f94d22aad1cef59c5fb2e6a94bddd636ffbb1a1731bcfbcd378f13c"),
		new("item", "medieval_tool_masons_hammer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "90a912b529c368f70b06f1dcde3c5399018146f9449896f4082f0d9ee6831c2a"),
		new("item", "medieval_tool_masons_line", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "338b67b0cec55cccc2ca95c5fcb5bd610f0cf7ad410a791e600ca54df5b22d50"),
		new("item", "medieval_tool_planishing_hammer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bec1eab5f53a54191f7c940f8de4ecc1c7152e9c910ee67ddff683be62783327"),
		new("item", "medieval_tool_plate_snips", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "241d16b0d122e69ecb6babde97f1744eed92e341e84cafee9c97732d8d30157c"),
		new("item", "medieval_tool_rope_hook", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d07878d888ebec5593d824138a8b3e78c1ce1d3691ee9511a03fc8e7969ece52"),
	];
}
