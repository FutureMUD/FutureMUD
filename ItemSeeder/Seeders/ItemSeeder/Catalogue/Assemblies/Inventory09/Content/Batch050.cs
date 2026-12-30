// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch050() =>
	[
		new("item", "medieval_furniture_islamicate_low_writing_desk", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9ff1b2945888a4deea14d672e9760bf8dd20f0f593823a8256763e810edbab67"),
		new("item", "medieval_furniture_low_sleeping_platform", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "35a6fc55705ed6f91ac6b0fcef07ba89d70738c804caa09964861cadd4152f4d"),
		new("item", "medieval_furniture_mediterranean_cypress_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "24668df31d17c1d451cbaebb4837344a8264542a6e1d2ed2918eaee7e75598bf"),
		new("item", "medieval_furniture_narrow_side_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a0b4dd6f6f9e9d7bb54ecdc94a886eeb19549104e3eecd21b1d6d7f399cf0539"),
		new("item", "medieval_furniture_school_desk", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0531179d7e519a471fe0749084f70bae2762ba43e4b5a60dcc45f3c123204576"),
		new("item", "medieval_furniture_shallow_counter_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "baf300a6210bb8f8fd1b79841c6cc18d2b1e8efb2ffe4682cb41b61cc4923740"),
		new("item", "medieval_furniture_south_asian_daybed", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6937cae0b2ed6b07fdeb7ab27568b42474a2ca71a34814dee2bbeee69c00fb50"),
		new("item", "medieval_furniture_south_asian_low_platform_bench", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5b4319f70c201986a1876c6ec5a52660ba315787f2deadc5fd2f88669275a28a"),
		new("item", "medieval_furniture_wooden_daybed_seat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e194d88cc016e922a16955e6039e7077bd40221947c0cfe5f58dcc9353e4980"),
		new("item", "medieval_furniture_wool_sleeping_pallet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fdc1b50a908362c41e6fb8f782d60d813047cb585edf0b466a24614848ebdae3"),
		new("item", "medieval_gaelic_leine", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0378c53f8d4aeb2a6d1e501071dd93a88cf25e0cbbdf656005b030c108df37bd"),
		new("item", "medieval_heat_courtyard_fire_basin", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fcc4be36074fdceecfc5e6ca444fbfd23b52fd5950e3bb6b6dbfe805227bd7a9"),
		new("item", "medieval_hindu_image_pedestal", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "880a4bea1b90cdbe251953b752f2cd07060f6899fd2fc51a4e329bf1bba777f2"),
		new("item", "medieval_hindu_white_priest_dhoti", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "df926311fed51a9701b11e1e249c23cce67bb659d5591d1a2e83661021fe2941"),
		new("item", "medieval_industry_stock_ink_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "103b925c4245e319182b16aae17c51488fac31af3a39ad975cc4068861a097a1"),
		new("item", "medieval_industry_stock_wire_coil", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "357ffe23e1c03bd66acd380d027c1aaedcc3e52fdda4c1778ff0f9e9146e3a93"),
		new("item", "medieval_irish_gaelic_hide_bound_shoulder_satchel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2970940e9d71036b19e90769a2f1d936da2326b24e76f71b575c7db80986c0f7"),
		new("item", "medieval_islamic_mosque_glass_lamp", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "15da3c399beab92948ce96168fbad28d434ed46f0d87b2feba2cb96305c592e2"),
		new("item", "medieval_islamic_qibla_direction_panel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a22f50cf8b63234916f75c37d0389b97ebef60d35378706cfc7a25d0495368f1"),
		new("item", "medieval_japanese_hemp_work_apron", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e3dd66ed9c8867c733510d061a3a0d3492aeda2709cd794cc6ec2bcb3c9ebdf1"),
		new("item", "medieval_jewellery_brooch_amber_faced_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "09dcb9bec686a9a2b278e5a4e29cb2d4e173f54f190954ccf2b2a1299357e1c9"),
		new("item", "medieval_jewellery_brooch_paired_oval_brooch_set", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a2ffda3faf34caad16de98e0fd0b562ac9df5ac59c0815fb7f08d474be75af73"),
		new("item", "medieval_jewellery_ear_pair_of_carneliearrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5795e31d67382b259fbb54dc9e0a4c96e1916aefaf5fac44312f054fdc1424c0"),
		new("item", "medieval_jewellery_head_gold_hair_ornament", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c4bbdb78769fcd39829efccb08c3c12918d8b9cb9b44160276b4fb4944520cbe"),
		new("item", "medieval_jewellery_head_jade_forehead_ornament", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "44e7b66516cc35d7fb7fc1a24c9adbf443da95e9b01d2014b235f7bc6752487c"),
		new("item", "medieval_jewellery_head_jasmine_head_garland", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c8b34c518c881f238f7ed851de7d349a472e5596c720cb851e332bb06e9d8146"),
		new("item", "medieval_jewellery_head_silk_tied_hair_ornament", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc007cf1762e954f21b05a7917a1617b21004f2ec4f2d66508e3aaec31a9179f"),
		new("item", "medieval_jewellery_limb_blue_faience_bangle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8bfdc8eeae5115cd7c44a543f5f0b74ac931ff08479682c4d258e2fe68dfb068"),
		new("item", "medieval_jewellery_limb_gold_toe_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "73d4dc1155631d76f4e43b3a643192a0284e2d7c8c8a99b625d3a6bfa1e0ec08"),
		new("item", "medieval_jewellery_neck_conch_shell_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "57c4561dcb039e489f3accbdafaa7756b004d422e82c83fa2d8a8d11d9c87182"),
		new("item", "medieval_jewellery_neck_cowrie_shell_choker", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "36389dc6d959aef10fa230f6c6854c6ef4261b7d59d9be53a0b84cb4a76eff74"),
		new("item", "medieval_jewellery_neck_turquoise_bead_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d3fed1d608ff7b1d4e79077711d61e95fbc6565906935ae8f213e372a142e853"),
		new("item", "medieval_jewellery_pin_bronze_cloak_pin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b1e7add81c80170bd2329e8a6366f880925e3b0fd9940cf762a1335a9ca62e3"),
		new("item", "medieval_jewellery_pin_carved_horn_pin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0345e68021e2411d58371a25a18bc5bed9545e0e2af59562ea30045975136584"),
		new("item", "medieval_jewellery_ring_garnet_set_gold_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0cbe324bc613db0c11c0f70a16f92d9c3bcf831e7575f8301fe940f6e2188f08"),
		new("item", "medieval_jewellery_ring_motif_brass_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4eb3a60657f67a1d41b167952d608e0a7a80d8d64acf7689c8c2b5fccc5e1676"),
		new("item", "medieval_jewellery_ring_shape_gem_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0d2e9a52f991d6a2bc008da07626f61a0bc032c94c8320faace96c1652c52cf"),
		new("item", "medieval_jewellery_ring_thin_copper_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8edb53e4e1863642b39706c16f35551c9719fddf00c1f292f137065163b6616e"),
		new("item", "medieval_jewellery_waist_silver_gilt_girdle_jewel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ec5b5e1baaf45bdb51b2a0908e71f950f1002ae2ff0e2084ed7c2b16f7b3e08"),
		new("item", "medieval_jewish_reading_lectern", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e1525207fa007617a704b8d69fb66bd846dc0d33b0984420879c3861870269c3"),
	];
}
