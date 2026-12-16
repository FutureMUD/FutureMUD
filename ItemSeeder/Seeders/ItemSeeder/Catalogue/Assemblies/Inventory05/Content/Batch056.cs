// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory05Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch056() =>
	[
		new("item", "preindustrial_food_spiced_breading_portion", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "600086a40e9e99dfd9c32dfd6a381418e62feedf2bbf9f143c6338a2c5f9902d"),
		new("item", "preindustrial_food_spiced_dried_fruit_packet", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "86161ac54933e23455d764ccbe2a5b6ccec210ffd793c58568e767bd559867e6"),
		new("item", "preindustrial_food_spiced_fish_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "835294cc41761ef873e88395df53a0ef8a7b3f3db7684a42227aec6d6f89f788"),
		new("item", "preindustrial_food_spiced_lentil_cakes", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "13c9213b5ce91294f12e3d2d315f4653380bc5143d47b7cc17ee4640d7d47122"),
		new("item", "preindustrial_food_spiced_yoghurt", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "be11d32e6a270774f1a5e1570f2fe78b027aec0d2386132687f38c36d7ea77a9"),
		new("item", "preindustrial_food_spit_roasted_meat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b36ee104e94cab5626767ed8164ab765e2c33dcbeca709a043e51679251981f2"),
		new("item", "preindustrial_food_sprouted_grain_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3cd1387094e25757a406a766206876797d47ded6a18fbb4c40c6ec14483bb634"),
		new("item", "preindustrial_food_stale_fish_crumb_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fddecfef4b2db298e72b5be8658a8a30a9d5b9c136b02a84a5783d6515dd3779"),
		new("item", "preindustrial_food_steamed_fish_fillet", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d9cb2b0b3c6bce58847956674c686e0d28d4da6390732d79ea239251c0d8fe1b"),
		new("item", "preindustrial_food_steamed_plain_buns", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d0dbf721cc071fab12a12ea27fda0495451cd27203e01e0c01c225a996352b95"),
		new("item", "preindustrial_food_stewed_berries", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7a811db930bd2b27124628d6bd258130f28920f192ad72cb39cf55dd289f682e"),
		new("item", "preindustrial_food_stuffed_cheese_flatbread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "da7a68647793c22d1be75fb48ea26756be41296982e99b83f5ff6dce817e2a8e"),
		new("item", "preindustrial_food_stuffed_stomach", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d63ce379f2d383e1c9ff6a34cf46a6f2d80c7ca37d520735577a8b13a99a953c"),
		new("item", "preindustrial_food_thick_lentil_pottage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9429007fc71a5e6e85272508f1b91074af1198513a9f2abb5c64784c57660afc"),
		new("item", "preindustrial_food_thin_fish_broth_bowl", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b67bc81e72cdeeccbc0ff9d492b20e729ec8ebb8730081df89a19f493dec2186"),
		new("item", "preindustrial_food_tongue_in_jelly", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5e81ca682749cbd477ef3c571eb6201e4f2098903e8351df94aceeb51f7ce96"),
		new("item", "preindustrial_food_warm_whey_cheese", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "186c9328473cc737d08ca5ced8de315c6a2aaf2e151cd8368eaa96ad13df3f93"),
		new("item", "preindustrial_food_whole_boiled_crustacean", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "14f3b816277da882a5611e88523a8245fe417c6af405c30bba5099c1a4a16bff"),
		new("item", "preindustrial_food_wine_stewed_fruit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a90d468baa0906cc3f78fb79f406f04015aed3f0ae0c4f231305b7c1fd92fd3f"),
		new("item", "preindustrial_food_yoghurt_and_greens_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "af800974c2dde78a1b32befeab98e934311c21540f1ce744159d074931d9537d"),
		new("item", "preindustrial_jewellery_diadem_34", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "30c65d19903fa4072e269453ae59850ab65f1491bfac7a5a4a26cef41c74651e"),
		new("item", "preindustrial_jewellery_ring_21", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "42c1f79bf1dca39379dfeaf5e667bd220e9e250e0e44e1ac4d59bf3f59dfae54"),
		new("item", "preindustrial_jewellery_signet_ring_22", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa971b67b78e6a55663f34762a9c0803ab98766c165854f6d9dee9154e89c934"),
		new("item", "preindustrial_kitchen_baking_tray", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "91068e5173f8919f3b6163eb274bff342bb515529ee344a9d0acf194c61c62be"),
		new("item", "preindustrial_kitchen_drying_rack", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e9f665ad287ec4bb7749ce6a0bd50233228829a88a100f968523092afa7a01a1"),
		new("item", "preindustrial_military_support_crossbow_rack", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "174189589af0613564d7af92f53a68d9560d9ca7c05b7e1db9f89e167003c835"),
		new("item", "preindustrial_military_support_rough_leather_arrow_quiver", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a979103d4127162d56684c47e719c75fcdc3af673d81c82387418d37561f3a53"),
		new("item", "preindustrial_military_support_spearhead_rawhide_cover", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7bd8afb0b2e34b2a3afa58b504b6b2896e2b1e99a83af3ba9c5d85f62a360147"),
		new("item", "preindustrial_navigation_pair_of_dividers", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1386de86f9991c2da2f1be17331d797839955b472c239e1e427cb0c1af582bd7"),
		new("item", "preindustrial_surveying_plane_table", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f968707f64ee288fce9840794485c125582c7a4f5d898f708d565d41c7e2a4d"),
		new("item", "preindustrial_tool_crossguard_fixture", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "25c8163bb0275c524f6dc68fe0dd37565ace05a92544c19574b2b08bf2886a6f"),
		new("item", "preindustrial_tool_hand_saw", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9ff2823ae706a8fc0cb1e09432a3cb74758d576b7e5a70160f49d72da3047b9b"),
		new("item", "preindustrial_tool_ore_crusher", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "54234a5afa6c08f6e0970fdb091c5c51878dc8baed728dd1c6386d55d934b9c3"),
		new("item", "preindustrial_trade_ash_fruit_crate", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7df592baace39d89b822407c65fe92ab90866c82749022cd8f4da15e0f24b79d"),
		new("item", "preindustrial_trade_hemp_grain_sack", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9310718ca641c713a4084728878879d6895c35e8a5b0a3a7627f922e92540999"),
		new("item", "preindustrial_trade_indigo_cake_box", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9cb8557f29e1e20ab486c52e7dca9b62b02dbc239cd26a20bfdfd9d6be4358ef"),
		new("item", "preindustrial_trade_slatted_pine_produce_crate", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "60142a17493df19f71ddd25cb6798e4e72b82eed2294165c53711abb6bbf02af"),
		new("item", "preindustrial_trade_small_dry_goods_barrel", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "765e54766c05485c1b1d07526df1be127d9093fa9f0d03f32b078bb6cdc52e3e"),
		new("item", "preindustrial_trade_ventilated_fish_crate", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "19f1dbf40edec4384063b58da310e183ebd05aa7bad56d28341099faac9ea934"),
		new("item", "preindustrial_trade_warehouse_strong_chest", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e58caed597775893cd0ed181d61586f2844be0fc66686ea654be12b93c097ad9"),
	];
}
