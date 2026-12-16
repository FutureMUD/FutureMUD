// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory01Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch027() =>
	[
		new("craft", "Writing and Administration/make large liturgical codex", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_liturgical_codex"], ItemSeederOwnershipPolicy.StockAggregate, "4760d579b9d06770f1f4d5e19a5f9da180e31821f09aa03bba77266dffd4653e"),
		new("craft", "Writing and Administration/make locking deed chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_locking_deed_chest"], ItemSeederOwnershipPolicy.StockAggregate, "23bdb97f6f7bf1dfe0ff6057e2294326e8edcc4a0d0ae2acbe771bb64901f6bd"),
		new("craft", "Writing and Administration/make mould and deckle", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_papermaker_mould_deckle"], ItemSeederOwnershipPolicy.StockAggregate, "2cfed04b9d0176c51f8b8d3dd0ac1cb0152a46d41c8127eea077acb38ba04c67"),
		new("craft", "Writing and Administration/make rag-beating trough", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_rag_beating_trough"], ItemSeederOwnershipPolicy.StockAggregate, "3042fba29d53497a2c79266ab8c7acf7c584ff02062efe50d32229042419787a"),
		new("craft", "Writing and Administration/make rag-sorting knife", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_rag_sorting_knife"], ItemSeederOwnershipPolicy.StockAggregate, "20b4e7c6c47c4caf3fe11e06d3a8fa71fb3728c59c734b5cb4ff6c853674dd4e"),
		new("craft", "Writing and Administration/make scroll roller rod", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_scroll_roller_rod"], ItemSeederOwnershipPolicy.StockAggregate, "b86f894d5a09269711fa81ebd930ce620664501f73dd75a448589a6940145863"),
		new("craft", "Writing and Administration/make sealable palm-leaf bundle", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_sealable_palm_leaf_bundle"], ItemSeederOwnershipPolicy.StockAggregate, "694a299fac0a2cdfb6650e6239752b9b966087e1a85c33958d0d835dc924b556"),
		new("craft", "Writing and Administration/make set of parchment pegs", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_parchment_pegs"], ItemSeederOwnershipPolicy.StockAggregate, "7b60beb255ab2e94f7daad84ef80d9206eef0866bf189cf8f8f0e2aa99d3a9fa"),
		new("craft", "Writing and Administration/make wax writing tablet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_wax_tablet"], ItemSeederOwnershipPolicy.StockAggregate, "208f3a6c1250bd57e1b73859b3f8c4f6036632e785b4da14dbed9637ecb053b5"),
		new("craft", "Writing and administration/bind cypress tribute-paper portable writing box", "crafts", ["renaissance"], ["item:renaissance_container_mea_personal_portable_writing_box_01"], ItemSeederOwnershipPolicy.StockAggregate, "19fb764cd5910056507ec0d3f8baf8c6b3dd2955d41e697bf03e78d8b3eb63f4"),
		new("craft", "household/medieval_heat_brass_warming_pan", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_brass_warming_pan"], ItemSeederOwnershipPolicy.StockAggregate, "4a5e1335f90ba678b448374b08b11c6b32c30da4b9190edc22085acc773e93a5"),
		new("craft", "household/preindustrial_household_incense", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_incense"], ItemSeederOwnershipPolicy.StockAggregate, "32bd06d0de3f7e5081fb5c099dbff03866671c4aa452e032a56d5d5448562ecb"),
		new("craft", "household/preindustrial_latin_monstrance", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_monstrance"], ItemSeederOwnershipPolicy.StockAggregate, "34a8ecec987b2780ee9491eff4a533d0aca86b9f76622bfd857c4c8c2e7ea2c4"),
		new("craft", "household/preindustrial_latin_purificator", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_purificator"], ItemSeederOwnershipPolicy.StockAggregate, "e573202fd6eff1254f4329b2214af1915ef4eed80f2c2229c161aa2e2becd359"),
		new("craft", "staples/dried_apple_rings", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_dried_apple_rings"], ItemSeederOwnershipPolicy.StockAggregate, "d0da618d891a7f734e35598365d5c8566f3cb98008764143f7a90c43bc358109"),
		new("craft", "staples/hearth_wheat_loaf", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_hearth_wheat_loaf"], ItemSeederOwnershipPolicy.StockAggregate, "70cda2e59a98ea04bb6c069dd8f0c2602b9d8483c1cb3a1a9fd30b430f818aaa"),
		new("craft", "staples/pressed_fresh_cheese", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_pressed_fresh_cheese"], ItemSeederOwnershipPolicy.StockAggregate, "728cb1ae395517be389182512a9577386f553735df68ffbe400fc57b2393ba26"),
		new("craft", "staples/roast_pork_joint", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_roast_pork_joint"], ItemSeederOwnershipPolicy.StockAggregate, "e554d5b9a4e6b9a0970a9037f1ce45c9d6704bfc918c36c9ec6bca060e6cfaf8"),
		new("item", "adjacent_antiquity_cotton_field_wrap", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c57292d1b43c6a3cfc48623bdca692b7dc0cd955f64d0618dc8cf7e4c2e43842"),
		new("item", "adjacent_antiquity_horseherder_wool_tunic", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a48fad2bbd52ef1731048233e5f3ec38e5e7a45aaae10fdd2200894ed8151c3"),
		new("item", "adjacent_antiquity_temple_linen_shift", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "999c6fac49c9ddd0b684bc052b35bb6014e216a8b0c945bd3d98bb051a04be67"),
		new("item", "adjacent_antiquity_wool_riding_trousers", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e707d677458276ad209e4dc797fc41576e63d1d070706bf4d44d1a4412e7f7c6"),
		new("item", "antiquity_accessory_common_broad_weapon_belt", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7732ced5092b727e8587aaa50267d32862572a585e6f42b41466a93645e7dc00"),
		new("item", "antiquity_accessory_common_straight_sword_scabbard", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1bcc1a7528f7f80b7742ea77d44aaea838870fef5a0886b9c071472939532ffe"),
		new("item", "antiquity_birchbark_storage_box", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "faa56a894802dd9fbf3354f85050b98e58ff47834027157670a1402be8339ff4"),
		new("item", "antiquity_bronze_display_stand", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "36156e80e27f43cc4b9d03dccff7d3b20cd123835de38464cd7fe973fac4a9a9"),
		new("item", "antiquity_bronze_leather_creaser", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f1b9475f79be01d6e0e657616bfeeb60b777bf45cb8132fa66dab827922ef057"),
		new("item", "antiquity_carved_household_bench", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d9fa6d79e576113849195bee22f1d71e6d7991cc35fa864741866cf50b1d7ba"),
		new("item", "antiquity_cedar_document_cabinet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed872f2286f8f0a1047f4ac7f0d5d2b6a66c60676f348b0571b12e127868bc30"),
		new("item", "antiquity_celtic_peaked_bronze_helmet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5665d490c7acdbea3954c51edaf94f781ac6d3c82f068844b62e814b9dcf6313"),
		new("item", "antiquity_cypress_shrine_door", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e3fa33f11b200bad2ffef9dbcd920758d93f75be9c40e6cd2a30115ebf9026a"),
		new("item", "antiquity_document_shelves", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ebf7bf62c9885cb0e62dfb38f4cf23c4619775d50dac1875b3199ef4204cea46"),
		new("item", "antiquity_egyptian_bronze_scale_cuirass", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d1e306baea0380f23ff6db3c51e9bc89513ae1150cc5b2d1254f6fb684db0703"),
		new("item", "antiquity_ephedra_brew_packets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "003d4ea7c9888af6151e0854075cfff7c57e400b313a1557425d9d57438ba722"),
		new("item", "antiquity_fine_bordered_wool_tunic", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d0fc64216f4af5aa1bb7d0fbf246ce29ee65fe5d3218c2220880c2f55e0f4dc6"),
		new("item", "antiquity_fine_front_knotted_girdle", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b4bb62953e16ddee657ece6efa8054b68fb8d285efd1e1dffc22ef357e735359"),
		new("item", "antiquity_fine_papyrus_sandals", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ecadf1c1565587a83c5f1e2de737b9378a03fb8560555b272e24b518e6ff9968"),
		new("item", "antiquity_fine_ritual_wool_mantle", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "823a952063c3b6f38185c464ea320ce1e85590d1d5b12143ab94974147bba676"),
		new("item", "antiquity_fine_wool_braccae", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "628ed514ee8088b15dacd1eed0a6ddd4492779fa5a96a76c21fad089b167d09e"),
		new("item", "antiquity_food_anatolian_pulse_stew", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "153445e6a9e3eac437ba2925ef8b0461250a227920ba8e4d8c3cc42eaa39e1e9"),
	];
}
