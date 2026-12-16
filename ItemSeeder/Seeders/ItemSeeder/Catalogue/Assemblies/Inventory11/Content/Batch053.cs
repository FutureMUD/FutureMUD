// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory11Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch053() =>
	[
		new("item", "medieval_trade_elm_charcoal_bin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4ed6a0b782f31f446a28da6a358365a2d377c01a7d92fd3ec38038ee0fdc17c4"),
		new("item", "medieval_trade_open_oak_grain_bin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3ccfb5a8083c414481aead9c49318b1a8412f2db97ea2f7dfb997241f3d1f67"),
		new("item", "medieval_trade_pitch_lined_dry_cask", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e9fcf5e3e50c52febf40e8615187cf75d389245a3ea8b0af81ea885027e4985d"),
		new("item", "medieval_trade_rivet_keg", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "53e0b60f7b16a885b002427255c92182eed89bea46c8c405f615d505bca680cf"),
		new("item", "medieval_trade_rope_coil_crate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "213558e9e49e5b1011f3d008202d5304a6d686906c03ccf91d59890a03513157"),
		new("item", "medieval_trade_rope_tied_bundle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e1039a99e3f5c925976e6b88c968cd5ccbe432cb2715676b552fe837f43f9bce"),
		new("item", "medieval_trade_seal_and_weight_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3691b986370dfed512384f8799470efd390212093b63548f9b5c0f205935665e"),
		new("item", "medieval_trade_tanner_bark_barrel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "29b8d1636b08ccc7dfda0cc23681ff2526bc36c9d2d30bee0f54287c5f57799b"),
		new("item", "medieval_trade_walnut_merchant_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d427f08ee8320fe0d1f717d45b4add9d273139d3ced7f99535d6ca209867bde"),
		new("item", "medieval_trade_wax_tablet_shipping_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1bd8220312d5e4280f7ffc1c3d45d1be15c2b02bbbb94a289be6a36528fafdff"),
		new("item", "medieval_trade_waxed_canvas_spice_sack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c21af0099b738d3691aa89dc0d44b88d840b34aa84778d254257d9ef3f3d0876"),
		new("item", "medieval_water_butcher_wash_sink", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8820ac98021d8e4548a4770485487bebf9e887ba88ba7966690921b2491fcfa"),
		new("item", "medieval_water_stone_scullery_sink", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "94d5fb3efac19281d01fdde46b3200c1a9b9db6a4de8ae9c8c8cafca995150d3"),
		new("item", "medieval_wool_izar_wrap", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "44ba53cde1f71650beac2f4d936f1f0d1cdfc624df5b1d02fb28acd2b29e424f"),
		new("item", "medieval_wool_kirtle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "36b16b4e2ba897cc18988d88efac8c7d3a56c885e1790f0569aafc7b4836cbd1"),
		new("item", "medieval_wool_market_headcloth", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "67595bbcdf1028695dd7f9d0fab8e5de91fad46a26b43ab9bd1c0c8b63b3daac"),
		new("item", "medieval_wool_shawl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f4ee99da496c1f040412e581a86f5a834f65192e90781157e0738981261ee0fa"),
		new("item", "medieval_workshop_book_press", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fcd88f04411533cabd4b22fa3ca34d7e09fea8ee1692f7f7b22a2b391ad6de6a"),
		new("item", "medieval_workshop_glass_glory_hole", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "09e0fba6a6367841dd9dbb783e2f173baba7e4d466460d618fbff75c2969cc74"),
		new("item", "medieval_workshop_lauter_tun", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3be7af72354cce65c6845fdf88e7b2e8a86d217a92d5adffdcc704b8c0df3d28"),
		new("item", "medieval_workshop_lit_forge", "medieval", ["medieval"], ["item:medieval_workshop_forge"], ItemSeederOwnershipPolicy.RequiredRelationship, "194f14e2cb93ff3c71ee93d64aa91a4d56968e5faae134ff6766cb29dcb24540"),
		new("item", "medieval_workshop_lying_press", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b08fa3fea544393954b34fd4bba6e6c8ec0fb5d2d5b3beff28b4f3dc1a44ff95"),
		new("item", "medieval_workshop_mash_tun", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f33564e1cc379f4b39eee4e71da070aa56a8303054db5e61c9f86f1c0e5e5cb"),
		new("item", "medieval_workshop_ropewalk", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fd59f675c17a0914d1f2ea32b2bdab6ab075260145a168923cc3e48166a0b66e"),
		new("item", "medieval_woven_kosode_sash", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "29c054beb9ac358c0f6d8091845edf24a984b8afdc270063772bd6f06ee6d42b"),
		new("item", "medieval_writing_block_carving_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7fc8900c27970ae9d10ec5b1ca21d28fa666a24d4145f7d62b9b74dd80105f48"),
		new("item", "medieval_writing_bronze_framed_wax_tablet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f54ee502b9e91153b6ae9ca0ef78ac4164390292809f74c886319e6080e9f346"),
		new("item", "medieval_writing_cedar_scroll_tube", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9f74d9b4a8c77769a0796004d37312f39102e684e08d4e1303d20377a32a7861"),
		new("item", "medieval_writing_clay_sealing_lump", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4e0d6b143c5d8c62a2a7980664fc0e50cfae5fff29108304ff759e88f7e3eba5"),
		new("item", "medieval_writing_fine_quill_pen", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f4da3b892b35ac0e3eee4660400ca6742922124917dc4914d8814dc8fa6143f1"),
		new("item", "medieval_writing_lead_seal_matrix", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d843e80119e0796afda0a68ddcf0915815f7bb8cb7e8589f3eec2d21bd81a086"),
		new("item", "medieval_writing_palm_leaf_strip", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ca7b946e6205847ba6996f6f80e6ff2223c95e7e34cc4abfbffc9b428a1937c"),
		new("item", "medieval_writing_paper_sizing_brush", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f03525e6986479f70ea03669c41b02a18e2f07d8a17fdd5cc0e197fa8d9c80ac"),
		new("item", "medieval_writing_parchment_whitening_chalk", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6c3654d47f195aabba7f6a7142b0278b5236dc9114595b4b6c1f4c7c4a5b3cc"),
		new("item", "medieval_writing_pen_rest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4b917be837de11baf673cc5f18d3d21615515876dd3e62e6782bf99f9d67a2ba"),
		new("item", "medieval_writing_school_tablet_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "071212b75fae996598add14723db19e97d8bce4b20230fb3348670fbc03fb87c"),
		new("item", "medieval_writing_scribing_chisel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "22776e4cb4ebb306f98708940ea4821bb0e3d47cf6a6dadfc73336005e4bcfd2"),
		new("item", "medieval_writing_scroll_end_knob", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "abe0cc7c26386e7e218591d727dccee0718623ad050de1839c4fb8b74787d80f"),
		new("item", "medieval_writing_scroll_roller_rod", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "876e4c0fd9f29fdaa332f0cb7094a3f82c74c8752c29cddca6ac263ad3230540"),
		new("item", "medieval_writing_stone_pigment_muller", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6810745bfb631e27529e6feed907613f1c6e2c9c35cecb906e03c2515b125b41"),
	];
}
