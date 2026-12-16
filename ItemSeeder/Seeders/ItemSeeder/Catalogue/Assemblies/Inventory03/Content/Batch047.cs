// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch047() =>
	[
		new("item", "jewellery_gold_scarab_dress_pin", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6ac6a7dba0508efa080169426580a085479dcea174343e8373c34f41e61f1e18"),
		new("item", "jewellery_gold_scarab_signet_ring", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1ca3c11fb1d9fc04930a9e958823fb490a9814b403eedde4e8332641fb7f60ec"),
		new("item", "jewellery_gold_turquoise_anklets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c30a9e307143bbcf0f93881581cc143838c1d19d006e22566b32b64defd33b56"),
		new("item", "jewellery_heavy_gold_torc", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1dcc3564824d2907f0a461494a67ba4192a959ab649771ee52f2b8325952cd49"),
		new("item", "jewellery_shell_laced_anklets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e890dc67dab621c7efcc55c07cd6966a4111b466ce26d9474cda8cf6f69f3cb3"),
		new("item", "medieval_apprentice_linen_cap", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "88a94332ac58b86b92c0721c845c3e0746502b1fa3c6fe30bfc47d6441771a3b"),
		new("item", "medieval_bazaar_merchant_jubba", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "50c83c2109b3889bcbf6692c166be9a6bcf688201b65cb2f54c11ce49834ca63"),
		new("item", "medieval_bronze_mounted_leather_belt", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "be4636b14dedbf33631cb2e8e37cadfca5653430d89df37e54a792b6bfbf58c9"),
		new("item", "medieval_checked_wool_mantle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed909f52fb1b0f795b6d92e104d967b1c8dcd3832e106b39f7a89e797feaf91c"),
		new("item", "medieval_child_leather_shoes", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4e448f2675a9e8332c884c9b37be44b00d28b13bc1adaf6cf08be726b05f291d"),
		new("item", "medieval_church_altar_table", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "43bc7878d3fc2e0a1616091643556bccf656fa114b1d013de6732c944e532871"),
		new("item", "medieval_church_candle_pricket_stand", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "66c83414413d37cfb616c1eb5e398cfc6c0e7965b16d3c48680a2ae82b6b60b6"),
		new("item", "medieval_cotton_waist_apron", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "695fb482c08a980a828adbf4dbd49f06123e03df7bad2909c2b39dd2e103196f"),
		new("item", "medieval_decor_east_asian_cypress_frame_screen", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb452214a66d1f22ae98b0e70cdc0ea848f3d0da2f01f039075bffe9752b6d29"),
		new("item", "medieval_decor_east_asian_silk_scroll_hanging", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6b9654472c8a1eb663485bedd65c0580f791bc63793689702046ee659618ff41"),
		new("item", "medieval_decor_painted_pine_panel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e8789d2c5f575a91898cce672677c94244ed69ec12cca7e4d0ec6317f3bdd33d"),
		new("item", "medieval_decor_small_bedside_mat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b49232de36af493799d0abb9b3e5ab304a74248e460d9352587a7e64fcc56912"),
		new("item", "medieval_decor_wooden_folding_screen", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e1b66b5a5192b475eb2dc375e566efa4681a8a1fc8bf65093157ed2b5963b9e"),
		new("item", "medieval_domestic_bead_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed56711417f2e8af17d7f4de75ffb998c95b3c01fb9e7516c636dc38ff5ac60b"),
		new("item", "medieval_domestic_bedding_shelf", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb7ec8beac8c484e14d3df15e31a2980d78deedf423906ec8c6ba50ff434da98"),
		new("item", "medieval_domestic_glass_display_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e5804f9743afa3d3d4d53532dd75868a3a7955e1a4b126490808bf79fadff0c"),
		new("item", "medieval_domestic_hemp_marketing_sack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a967d5a12b012c839dae93dc2029d678adcdd1a6995967d58d2c52df00fb6504"),
		new("item", "medieval_domestic_household_spending_purse", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6074dba1b83a7aa3c9d955f014ba229ef15e56bdb0739f761c21042109c04c82"),
		new("item", "medieval_domestic_hunting_quiver", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "89d6a2ecceeb24849ec51bea84494e8b812a175c1d5d787f2328e767dd572b2e"),
		new("item", "medieval_domestic_ink_and_pen_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "75df80578c4b5560b1c2e8209e02993845ff6c3b35050c7657b5db563eb67b17"),
		new("item", "medieval_domestic_laundry_carry_bag", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "106acd33288031daba654eb8d207b4877441081b7d80f0f654f39b3486faa15e"),
		new("item", "medieval_domestic_leather_writing_wallet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "46ac3f4d09d0aecda813025f7244055744af44964bda8c61e1d028007df86356"),
		new("item", "medieval_domestic_linen_armoire", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "97a668baab6443f0a1e2a95acae73c327871d1ccada7a3000bb732f322cb4a45"),
		new("item", "medieval_domestic_linen_laundry_hamper", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "68e9c887dc54c7290e95af56c79a2c8f5a5c37eaacc28afd0cff0bc63624f471"),
		new("item", "medieval_domestic_root_cellar_bin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "42e4c54bb59c26c0a0465226d720ececea307fe18d7d532f0b61e82ae76b8177"),
		new("item", "medieval_domestic_side_table_storage", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "224bc572444dd4125ef69c2df84e06fb74cb9b15260e88278009e43cff06de35"),
		new("item", "medieval_domestic_small_dresser", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c1e559bbe4cea2122c9ba43fdb46b847acae56bef96ae5e0638710478f3a3ec1"),
		new("item", "medieval_domestic_soft_cloth_bundle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b4dfc608f94e9992dcd6a34df2d5d7a93b0e7578c18a0fdc28e62a5b536eb296"),
		new("item", "medieval_domestic_table_drawer_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "477015e681d5130da8701c52da36a9faa78b149680c1c8b14c509965fa7c34e1"),
		new("item", "medieval_domestic_under_bed_blanket_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d80154a62626a94095f09a7df66e2033863d4d2c9274dd03bdce21598b0cd628"),
		new("item", "medieval_door_east_asian_lockable_panel_door", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c2e8f20cf09c5bbfb53d9ededa7dd7886a1c4f5064416216cf66957982e4da65"),
		new("item", "medieval_door_mediterranean_villa_gate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "80cfc351c9bebc50e4ddd1df14cccb9355578728a11c46eb6b32f071964036aa"),
		new("item", "medieval_door_shared_lockable_warehouse_door", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c879009ad2ae15b910efddb1e9e98737f6f55500f6bbe36d88ba77ed5e86da2c"),
		new("item", "medieval_door_shared_stable_door", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "94ae923152239620556a3881a4e0319c632d03add184a9074043542fe60f75a0"),
		new("item", "medieval_drug_ephedra_brew_flask", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "00da6d34f1bafc1e91f0b424c7364f2f30d6806745c17434f499a215ae9da285"),
	];
}
