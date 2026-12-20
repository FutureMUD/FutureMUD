// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory06Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch052() =>
	[
		new("item", "medieval_tableware_small_oil_flask", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f41cdc5093af59615a939491a2bdbb0def0a356a1c44f9096f865fb9ce54c1b"),
		new("item", "medieval_tableware_small_side_dish", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f7851984af1e72594b99f231d7d8172e7139d3e543ab7244cbc280bef83eef21"),
		new("item", "medieval_tableware_small_wine_cask", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc5ac19c0159d31d4686377ef1dcf8ac3466bd5db34f3240e2549f6ea17304e4"),
		new("item", "medieval_tableware_stoneware_mug", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ffa9571928543e5e793e57caa1b6f6ab2837bee61ca2417c648fb76b0058d3f"),
		new("item", "medieval_tableware_wide_mouthed_water_jar", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c8b0c0322859fe5dfd5fc67dc23801a426c6f547b80762aa6bdddaff1cc912d7"),
		new("item", "medieval_tablion_cloak", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "18e63976f1862e5edc42185796294059a18f8d839f8ed0f83cd4843fa92f4d08"),
		new("item", "medieval_tool_bung_borer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "32a14a6f5dc7b0d6cd277551cd6578fad4a3c42d9d78fda3aec1072e20940bb0"),
		new("item", "medieval_tool_dehairing_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed81b752c6a848bf0ddf9e1e35cae10bde10d2e3debbd52e957586aa3aa93b90"),
		new("item", "medieval_tool_fullers_trough", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "69249b667d1f9d514e4e70e6911ee05e2da9791dbc127aac737d4896ffdcf939"),
		new("item", "medieval_tool_glass_jacks", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "65523dd3ae4af2015d6a1c50e4059b94c1490c86f2bdaf661003bad39107b068"),
		new("item", "medieval_tool_leather_paring_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ad73b62d11a7a8fd0ac8079eb17d5a7226d6978cdfcfed192924d5b18c1dd2da"),
		new("item", "medieval_tool_ore_crusher", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "24f2ba8a628b174300195a91de452939222277ef4c827fc8c81e75a1abbeff94"),
		new("item", "medieval_tool_parchment_lunellum", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1a22d2ee8b64cf8484672d4e7a9c0b5cb4da75d497dfaa877bde14471d4c0347"),
		new("item", "medieval_tool_potters_wheel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "99d6e41555211991799a6809bddc7b95e8e9e2f12a065422f052de730c6aa88d"),
		new("item", "medieval_tool_quill_curing_sand", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b6f45ff4e06db0600a23bcfdb14d09421df813a0160c772ffb77d26d5fad15f5"),
		new("item", "medieval_tool_winnowing_basket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "19655ddcf48cfcab17a5d708db03312fb1c3574e329ab8bd072eb2fa1046006f"),
		new("item", "medieval_tool_wood_clamp", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0119e5a0c4edfba116e2a6790ab68bdcc2282223ba19438641d7966f4d51c86f"),
		new("item", "medieval_trade_ash_tool_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "31afa876f78e9ed8f407f65d96833b4ed67098509cbd96a21a6e4087ca234097"),
		new("item", "medieval_trade_fletcher_feather_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "da5bf4da05fd3d9e827dbf5373d1f00ab5f47cfa216a69437b8b288e07f0f7ed"),
		new("item", "medieval_trade_nested_packing_boxes", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa744ea9f8b90c4ed1ca592c714278838facbc90c4c9e0a545fc4b93da01bbeb"),
		new("item", "medieval_trade_packed_glassware_bundle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4e4cd91bdd903063faca2b31278079f4fa38e8c43b766af7fd08038d2d5789c8"),
		new("item", "medieval_trade_river_cargo_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec6cbc8b43c547eae53761e824591b7e8b794fbf45df3fb137730005accdd01b"),
		new("item", "medieval_trade_small_dry_goods_barrel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6dc3c15d69665b782985fd8ac39fff18eb8cae78b4e21824eb8bb260ea9e4034"),
		new("item", "medieval_trade_wool_fleece_sack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb62d25444718e7a5d8a30c4a156616ce8874cf659bed103126d2a53176bcec7"),
		new("item", "medieval_water_controlled_stone_basin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e625f878daea2559e2d5099d4502d7490fd01eac1e1aef3781a47c12297b64d"),
		new("item", "medieval_water_east_asian_cypress_bath_tub", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "759cf0d67e3e0df76cddf0342bb591cd02329e24475c7f6b3dd30e1a34e9af5f"),
		new("item", "medieval_water_oak_livestock_trough", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b3a523dd4ea70bec86d77cda1d4eca940ab4ff16165f9939a67b84f6c8931e5b"),
		new("item", "medieval_water_small_ceramic_hand_basin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d34d5f893d38e948527d4f950d787f7c5b151ddb74adc7e0e0eb927144bc892c"),
		new("item", "medieval_wool_paenula", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f21579a70f6fde8d214e808d75e5fd1358be9266a120522bf29585c720c62a62"),
		new("item", "medieval_workshop_lime_kiln", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "62acff1fc156b1a206c2e5f83b646f616b9b7af14cf8348253c55bd3c83a92f0"),
		new("item", "medieval_writing_bone_stylus", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fb5107625d41e856ca15f3385b217813cc5b38427d77ab96a9e51c16ebde5ce8"),
		new("item", "medieval_writing_bronze_signet_stamp", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc1776ce6a3f8943e71eaba8c009867244b53a6391c1488681c5726d3fb7c747"),
		new("item", "medieval_writing_copyists_board", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "588568d4ff6c97cd8a17ed26cca5f0630555998774d87050993e82a5ecbfa89d"),
		new("item", "medieval_writing_fine_parchment_sheet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6015cab3093c54685aa94a76837230c2aa6b3b9ee0067815982e59247032242f"),
		new("item", "medieval_writing_linen_scroll_wrap", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3de7079430b66a039c826f52ab981f62435a482e9dba6b3c47645eadf099e0dc"),
		new("item", "medieval_writing_monastic_rule_codex", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "297865c0811ad5f7203c20e38d3f4974e4470eb1bf05819ef79f6fb6eeb05265"),
		new("item", "medieval_writing_paper_dampening_brush", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b38898652cb6d7b9aa8d1edb48b9ed56c985f14ca55e3c61a6c61297e3eb9e38"),
		new("item", "medieval_writing_reusable_tally_board", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "03c1f821b2d3f5d95ea46adddf42573a2234808f2899638d262e9ed83be6023a"),
		new("item", "medieval_writing_scholastic_codex", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ff79a7b8e5fd1be7c8e93bbbf38648f441efbf2795262404af06f7a5ea49a4df"),
		new("item", "medieval_writing_scraped_parchment_bifolium", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d61193844bf257d1301cf426a850d770c25660d944e52d69da7f679d85909efe"),
	];
}
