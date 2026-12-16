// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory12Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch059() =>
	[
		new("item", "preindustrial_food_thick_chickpea_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2f2db61f479f2527ebcc79b36dafd920fd1b5f5f97b960e08f2f26827ac77176"),
		new("item", "preindustrial_food_thick_split_pea_pottage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd1f002faba6c89aaa2942bae32eff64c91240d6caad2675161d72e3f444790d"),
		new("item", "preindustrial_food_thin_iron_plate_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4253c03b94295393b0e5bd5519de34c7033c3d4949a14ea9252fbba06ffca423"),
		new("item", "preindustrial_food_toasted_wheat_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b715412599dcb91d4fb0807ba5bae54eeb5f8ce5109ccf2d30218e1c3d560ea9"),
		new("item", "preindustrial_food_turnip_and_leek_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "72bd5f5a59e76c7da14ca6a83be0429824cb36b05c8341746089da89e6ffc9fa"),
		new("item", "preindustrial_food_turnip_and_onion_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "332ed27919a4585ed3b1202367dba2ca777d09f078800adfaa373af66f394fda"),
		new("item", "preindustrial_food_turnip_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8506f5e9c36f3285384324abac5ccac867b95e53370375840d561efa2041fda8"),
		new("item", "preindustrial_food_twisted_sesame_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1dad3c379cf15f4b0b12deae41c3931f335c74ad4c009ef515d4e6b9ac4f1532"),
		new("item", "preindustrial_food_vinegar_dressed_leeks", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb438d03ee104b187edb318d9a6cceebe9814b923e9a092073afd0107b35a28d"),
		new("item", "preindustrial_food_wheat_and_greens_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8f7bf3f3bca29d6b99b396f5fdb711f9359814867b4fce2e7148bf60686d0fb0"),
		new("item", "preindustrial_food_wheat_bread_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0357be546cee069d0405e1a0890bf7988856c8298d90bd1b468135bf3043f8bf"),
		new("item", "preindustrial_food_yoghurt_herb_spread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "812e3f3e0da28de4424475cd1dd36b23388903f34127d1b67e09e71f9db71719"),
		new("item", "preindustrial_food_yoghurt_poached_eggs", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "97b1d54d521babd957265ad472123e88d569602a8364fcf740c29b05f940fdce"),
		new("item", "preindustrial_household_straw_tick", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd3cec543f403b3f6302d985dc63c2476547f01195881df53c44726e40bdc588"),
		new("item", "preindustrial_household_ward_cup", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f2b007f2c712d4a76441ba68e6d783229748389dc2987e5d74c0053916f9e7ab"),
		new("item", "preindustrial_household_washing_soap", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c856c0cc30d593d0a6ac3c7d2070f3b740edf8ff655adfb6b58fbafc73249b5d"),
		new("item", "preindustrial_jewellery_armlet_27", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "52e5f80b05f4ce02805140e6e6eb770e1a6831a4f613a8db885c12c57b3ff9d0"),
		new("item", "preindustrial_jewellery_brooch_50", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5d3c4bea1e9cc1ec53631ecde14116e817a546f95a38231551b0cb4eb3ff994"),
		new("item", "preindustrial_jewellery_circlet_13", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5b73fb409965b7dc06c8617c7d5dda25cc34f776da9555f6c0f9c65a0ddab967"),
		new("item", "preindustrial_latin_breviary", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e6f1568daf40da87972d5258748d97dfaee6bb7e7e206a482d326e34792bf0cf"),
		new("item", "preindustrial_latin_corporal", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7d969728d7ae5e4833f1958c26358ac71d3a279d89e0ac7dc104e7a55be35ff6"),
		new("item", "preindustrial_military_support_broad_weapon_belt", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ba6c27a4102af25596475303fd9ecae5144683a55c930a7e4107567baf44775e"),
		new("item", "preindustrial_military_support_lacquered_arrow_quiver", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "500ac93e147a76c7b54b731c985849548a0837d4a4f0bf551018624e8fd9973b"),
		new("item", "preindustrial_military_support_plain_bolt_case", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7e690e618817d5538f2460cda72232e3f2c470315c7fae9b91657ff432a15da0"),
		new("item", "preindustrial_military_support_worn_sword_scabbard", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1fd83442d74fb9fda165a3fee473de98ecfb2218d9b73803c460dd64592ee4f7"),
		new("item", "preindustrial_navigation_mariner_astrolabe", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7919cd7a1364225a70b05d737facee24a6c31cdeab62629a1d877855ab57215a"),
		new("item", "preindustrial_optics_magnifying_lens", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0dcc712116f30d4d9f0e8dbe98a27f9caeb977beca48bda39464e5492b0456a"),
		new("item", "preindustrial_printing_pamphlet", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a478a3ae2e0d018650001970923ff280c7b6528ed0c361d417a5a362a1f58479"),
		new("item", "preindustrial_tool_bow_saw", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "11be7ae956885ff111c6a6814991406217702b0221db1ada613b339168e322e4"),
		new("item", "preindustrial_tool_masons_hammer", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f16412381e29f28df3402f9f0bc8ac31ff04c39e1ce0303b9c9562efa80183e7"),
		new("item", "preindustrial_tool_slag_hammer", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a2d9a4c5ee4490c0d82b0cad697e62e308bc08d3db5ce51d3e3896d871e2c31"),
		new("item", "preindustrial_trade_apothecary_ingredient_box", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ddfe87d82d56bfb502d7af520dddc95a3cb6ed55c557035e5644b8d6f59b1376"),
		new("item", "preindustrial_trade_candle_stock_crate", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c946fd9b614861338ec026ab7de754d2b0a990513176b29fe902c09dbe89f8c"),
		new("item", "preindustrial_trade_canvas_salt_sack", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "586a3bdb11762d4fe6a307df34a90bfec5f3ab07391dd4b977f0ec9773b401ae"),
		new("item", "preindustrial_trade_dyers_pigment_box", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "07b6f02e62058ab4d77a3ccfe0dab62f9758730b6486f328890a3ecb8decf3ce"),
		new("item", "preindustrial_trade_elm_charcoal_bin", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d4cb2147fef961f1cb844b068823d8b55d50a3d1eb7d6ca93406771f9e82d37"),
		new("item", "preindustrial_trade_herb_packet", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1578e9b373429973b3dc52381a0594465e1cc1ecc3e15a3e05240853442607d7"),
		new("item", "preindustrial_trade_oak_salted_food_tub", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9510e36489655b0f95429ee860f6ef03af32c79e439e7d540c7dab9d9c7690e4"),
		new("item", "preindustrial_trade_salted_meat_cask", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bf261c61e909fae5baf1dd568b6583c360ba1e858e533a8dc38e765b9504168"),
		new("item", "preindustrial_trade_scribe_document_chest", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d1a2f88cd2ddd8341b9f32001b56d0c4c25f7edd0de0531739c6c2a78f04ec4"),
	];
}
