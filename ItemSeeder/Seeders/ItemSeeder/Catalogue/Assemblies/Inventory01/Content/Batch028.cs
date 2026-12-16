// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory01Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch028() =>
	[
		new("item", "antiquity_food_celtic_fish_sauce_relish", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "953615b68554bbe2a3ae4132a1fa0253c8524d60bc2d3f5a4725ca8258c96d89"),
		new("item", "antiquity_food_etruscan_stuffed_flatbread", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "92d1cc3ff54f08d97a5114796bcb32ff11bbe0b4cdbc0a560f6e8401d1684ba5"),
		new("item", "antiquity_food_fermenting_garum_amphora", "antiquity", ["antiquity"], ["item:antiquity_food_finished_garum_amphora"], ItemSeederOwnershipPolicy.RequiredRelationship, "b415531820e73090b4c031a3e99d600264f3522769e6da953fd48e1a01cc8ddf"),
		new("item", "antiquity_food_finished_spiced_beer_amphora", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a1d614b6e64bced95cba4eeb0d13a4ded78f481c827aa0ccdd3697a0a28b973"),
		new("item", "antiquity_food_germanic_meat_dish", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "15777a56ac43b5e1e75e6186dd5209e5ceca7ef3e544a5457a0489892c53c3fb"),
		new("item", "antiquity_food_germanic_preserved_meat", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7776227d14fc8080e73aebe70c50c96ba9d2cc5f9b3ee7cc983d51173766cb4"),
		new("item", "antiquity_food_hellenic_porridge", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "96a7e9ac484ab1c71b2445bd32bb5625037ce50b9a509f6dce1dd4c03884f7c6"),
		new("item", "antiquity_food_kushite_stuffed_flatbread", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "62c2d643bca5f1d5af122cf2d54b7a80805b786914317ae15ec10621ca313a20"),
		new("item", "antiquity_food_mortar", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "412b1d633b9ce6bd0646dc794b412263089e10724611970cd41519e9d3a5f074"),
		new("item", "antiquity_food_persian_fish_sauce_relish", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5eee92cf8171a22e9f371f9b8d79de3edb7f56631ca702cf14bbc7abe33ef37c"),
		new("item", "antiquity_food_punic_pulse_stew", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4dccffec0ed8f6550cc12feecfc91e7f467db28f89f0dfec2f3ec86c7864aa65"),
		new("item", "antiquity_food_roman_stuffed_flatbread", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3598467061c18ec22d4e63ebe5f431f5eb5543bdd0d184015b1a3306e285e2d6"),
		new("item", "antiquity_food_scythian_sarmatian_fish_sauce_relish", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a5e25afa03ebbd3dcff1f73e5d71cb9e342b7a23b2f719395aa8b378ea4bf257"),
		new("item", "antiquity_food_serving_amphora", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e1759ae48d2fc162175fe84d84558f9d06712479e3b32539fec01a03bad00a74"),
		new("item", "antiquity_glass_display_case", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "76e417ff33186fed172c53217038db882d899b33efca1abf38c4d822a41beeea"),
		new("item", "antiquity_grain_amphora_seal", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f9d04822db26f71940a0cebe9809631c77512e8a169f19bd53817fbe1a2dc99"),
		new("item", "antiquity_hellenic_bronze_muscle_cuirass", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2f51b04c40023612a3c477e388d7f12dd3d0bdde1cc8c7ee45b4cda40c679b2b"),
		new("item", "antiquity_hellenic_linen_linothorax", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ef85fff3b3644af111e0ede3052f33855679a2b512d38985a683b743066ca2d1"),
		new("item", "antiquity_irrigation_channel_outlet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf14d2ff219d5f35a0915efc5c79c8cff046e14760ca9aebbe18ee6b033188ac"),
		new("item", "antiquity_lacquer_spatula", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ad1883f90fcead080ecb52c96be5b9ea9bf209d8d78d3d5f17057724c12e2f8b"),
		new("item", "antiquity_latrunculi_board", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "fb72130df26e8d5c893af556bd8a10ae481ef33a78deab5b6330c86bc1076f2c"),
		new("item", "antiquity_leather_document_case", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "27bc2d85ac6cf6580f21d46ac2624753390455675b20fb6fa2be312a73f57df6"),
		new("item", "antiquity_linen_drawstring_purse", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e144f283d5a7cdfa32643d4657d34a094f28edc21fb1a85f1771f6757575c000"),
		new("item", "antiquity_linen_head_veil", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3357ccbbfca351a1b7fc5725836f109cd0b0bed370a14b5d00cd609199e8a00"),
		new("item", "antiquity_liquid_felt_covered_riding_canteen", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0608d3a52ad15e91afa21d88afbcd2fa3ef4cb915f7fcde8f1bb2f925f2cc497"),
		new("item", "antiquity_liquid_oak_wet_cask", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4f55b662b61a738512544b52d73b8adb7a3356e7e4da8efb0503b629ff1885d8"),
		new("item", "antiquity_liquid_red_slipped_anatolian_pitcher", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "37c32f4ba8b0b0b2e4bc707c826697e173061a6cafd82aae6b3a48fe79e17716"),
		new("item", "antiquity_lockable_city_gate_leaf", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "dfe2c8699bf610dc33e5f3332bfe3c6b8a3fac18520f7db7733a4eeda5b2615d"),
		new("item", "antiquity_marked_watch_candle", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ed471f1013f2ea2cf27093e850e5172be97f2588189504f63aff97b0d120aa7"),
		new("item", "antiquity_metal_repair_kit", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b83476d2958f6b6c2d034c1acb09d04ed671363f28ed07c33a21c42ecc3bf259"),
		new("item", "antiquity_oak_stitching_pony", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "cf9393e74ff90cb2b9a64f65c7f054e0a4799623c12677ea756581e0d59afff9"),
		new("item", "antiquity_papyrus_lidded_basket", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e69ddf001383167ab0870ed89f5c20591bad063aea3465541962f764abf15d1"),
		new("item", "antiquity_parchment_codex", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "941450d7431fd82b6c0c885889f06bfe8bc7d3063d2338f39f44441b9ee51b46"),
		new("item", "antiquity_plain_writing_table", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bde9911d0e3b01a934ab3bbb315de9bfc38b6abb6a13644a0c17b6854e056f3"),
		new("item", "antiquity_pleated_court_robe", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0a64542232f4eb37564555afdf0d675c523aaca924beb1acbaf134583cdda0b1"),
		new("item", "antiquity_roman_wool_focale", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "99399185b9b1b2f0dac1c011846c6568bc6a0404c068517d54ae0fb292f35786"),
		new("item", "antiquity_scroll_smoothing_stone", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "73e94dc15aba971b99741d108add9bd93aeb9ad9fef778ab580fe60de9e95d4a"),
		new("item", "antiquity_scythian_leather_scale_corselet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca7ae8865d1b4c4d0f61b69a822adf2f336fde555e529f891131c5d0b3902138"),
		new("item", "antiquity_shield_common_small_bossed_shield", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e2a9e2ffcdff42ec9b7f2e3bcb9a118eab81881298515dd7f7d650cd6666239b"),
		new("item", "antiquity_simple_partition_screen", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "16b5d622778e9fe0fc4902d783ce5564008990b1dce767d605391c2de144c8ad"),
	];
}
