// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory08Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch057() =>
	[
		new("item", "preindustrial_food_turnip_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fbcce6b7b9a101a283a8627fede2d40c1c28fb20fbbda43985eee655a473c945"),
		new("item", "preindustrial_food_vinegar_cabbage_salad", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "778bf36aa1ff91fbcce51bd0b34c6563793862dc319d2f07323979e705090f85"),
		new("item", "preindustrial_food_vinegar_onion_relish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c748624decc719ff1b68fa059ddd51f33821fb1118bd2a22d8c8fbd24d42ad5"),
		new("item", "preindustrial_food_wheat_mushroom_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "03ed540ac77c3a3eefcaa00e69691bc2c63b40b6836441fe3162de1e2b20254e"),
		new("item", "preindustrial_food_white_fish_herb_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e71b2c32afccfa4f954aa61001713372e7d2f11a90f0798151f288bdc36ced17"),
		new("item", "preindustrial_food_wine_must_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e0db51f563845ce345ee86982ef7aff8577c10d2d08e3aba0e5f9f9e71fadf43"),
		new("item", "preindustrial_food_wine_sopped_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b5be3b787e9b776dbc5c17fc8f858519f214a0e09648f9e0914887bec796ab0"),
		new("item", "preindustrial_household_winter_blanket", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a305260b9d359a08001060a5a9674497121fb5d0eb9971cf6b6361ee61bb26db"),
		new("item", "preindustrial_jewellery_bracelet_06", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "407c60c9131cff4c1301212ae3db53bd57c39acce1125fef9ec4be74b23182f4"),
		new("item", "preindustrial_jewellery_brooch_10", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d0eab0c675f332188058ad5811fc1af696fe5cdd4ba1fb8172acda2b39ea1008"),
		new("item", "preindustrial_jewellery_circlet_53", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "33552e2bf1ba65f26d3e3f0e5414a0782514f6e3bcb1b7ffa4ab4ae169b5e6b4"),
		new("item", "preindustrial_jewellery_torc_39", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "229927f94090b7dc88816eb6e44efadb64a6e7aa0f802a2f3e25911ef8b28c99"),
		new("item", "preindustrial_latin_altar_bell", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d65df626d7ae822e4d966a7fd3fe1b4c68eec52f15287987502b75e722ddca0d"),
		new("item", "preindustrial_latin_coral_rosary", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "beedbbfe7fdd0c2687c0290764cc4a287f52674f29fa7dd145c96dbbda45459b"),
		new("item", "preindustrial_latin_friar_girdle", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c21740f8044a10089ff9925301a2e71f19938dc081d09a8e42a22fd040cafc1f"),
		new("item", "preindustrial_military_support_archers_utility_belt", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0a41fcd74a24306c54d7d46828c0bf6972a41e93ba94047ee5a2df6a39f1de36"),
		new("item", "preindustrial_military_support_barding_trestle", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0524f97dd69dd54239533d348c0e5f4b4b7057398a65f5bcc6c9e74d50628de6"),
		new("item", "preindustrial_military_support_leather_baldric", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "658249975bac2f9c0068631d9c8845e6898ec39f6501a1b17a649fc8d9542040"),
		new("item", "preindustrial_military_support_sword_rack", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e78369da3509826f8d420c1242b525abf1eafc95acd3c7b9c6d67f080f8c851f"),
		new("item", "preindustrial_military_support_wooden_crossbow_bolt_box", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "645809ba02c576c976e88338493ea6760966f7edcd815d7b5a47e95e5459315a"),
		new("item", "preindustrial_tool_charging_bucket", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7727439221a49a4f7514b897de27f59b6e3bd094ef2b798e6d6aee307b32577f"),
		new("item", "preindustrial_tool_drill_bow", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a05f1cc45a631747ca5431924ec9f0c1997cdfd57646cd91117b72ac00fdc5c4"),
		new("item", "preindustrial_tool_lapidary_wheel", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "76142f8e386d33d41bcbd334f923e9da2fdd702d2151ba3e08a2ab32dc5d2744"),
		new("item", "preindustrial_trade_bamboo_tea_tube", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ec171446f75660fdf85df0459c68fa680abc3983b248c2b218f4e4d2c9602dd"),
		new("item", "preindustrial_trade_biscuit_barrel", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "318e27ca1156a576369dcfa906c5d1fb243c31843b4ed2b081e6931bf5e0f60a"),
		new("item", "preindustrial_trade_clay_lined_dyers_bin", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cbd2825d707a6554af67fc3287b0362b2eef12a0b4ab42e9dfc17f0ad6a17187"),
		new("item", "preindustrial_trade_cooper_stave_bin", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ab38ceaba31762ff8b04d8a468a63f4e4182d8973c1804721922cec3fa3f8ec8"),
		new("item", "preindustrial_trade_folded_cloth_bale", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6866d067b0df7b2852e8b731cfbfd5d4b1bdf7730501cce26912955b92d38a9d"),
		new("item", "preindustrial_trade_market_rent_chest", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d1ad93f14b1b73baed73f60f1bc3708ed24eb7bc99bf979eb25f8dc312ecbda"),
		new("item", "preindustrial_trade_nested_spice_boxes", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b0e5e34d2e1f40c75a03f7f320c3aa94f5d5e3063487e6e4a568592d1bbef28"),
		new("item", "preindustrial_trade_notary_document_lockbox", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "927a7d6892fff4c26ff04f492fed058a1fdffbcde8d58c3c1c31ca941e69e62f"),
		new("item", "preindustrial_trade_pitch_lined_dry_cask", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ab788f1a6e2dd52e7edf0d20eb8ec1f3a83baae55534c063b0b6a18191fa3628"),
		new("item", "preindustrial_trade_porcelain_tea_canister", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "89bb8c6d6644d7aa66d18032fef9acfb01d142a9801af2090d96fc7e11a269dc"),
		new("item", "preindustrial_trade_silk_bale", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c998a9df8b26cc40577e0fae92463e2bf6dc434848457a6c576be46ffb13f907"),
		new("item", "preindustrial_trade_spice_display_tray", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e2d6480e5100e388e1fe866c18f2671fddadfb4a67887de00ee13257316c1c23"),
		new("item", "preindustrial_trade_tanner_bark_barrel", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c219226f2993e4c9f7f74bff7662840c8785991f62fc037f87dbd461d8d13175"),
		new("item", "preindustrial_workshop_lit_forge", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:preindustrial_workshop_forge"], ItemSeederOwnershipPolicy.RequiredRelationship, "3b3caad17e53e6fca42f3bc2115c43c2bef2711ad141bd29e8f0211a9f7e77ea"),
		new("item", "preindustrial_writing_fine_quill_pen", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "18c6395ddafaa1540ac54fa2f1119098718f62e2aef744deb3d5c5d9bca3906a"),
		new("item", "preindustrial_writing_ruled_rag_paper_sheet", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "55e8e1d698f4159603e51e1e0eb19f7e6dc92a4547694ce1a009f62765f3d371"),
		new("item", "primary_production_charcoal_clamp_site", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c724caff4fd3e19447baf91f1fc5a1e757598b34702380cd94cf5181486ddd1"),
	];
}
