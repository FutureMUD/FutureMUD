// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory01Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch027() =>
	[
		new("craft", "Writing and Administration/make large liturgical codex", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_liturgical_codex"], ItemSeederOwnershipPolicy.StockAggregate, "01c75b84aa463b0303d25f482602af60f548588b47b1f702ab653b244e4af736"),
		new("craft", "Writing and Administration/make locking deed chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_locking_deed_chest"], ItemSeederOwnershipPolicy.StockAggregate, "5bf29f07de924137c7f9a5090b4fe4ea3ea2c0f1440e89af164b7d5e00693891"),
		new("craft", "Writing and Administration/make mould and deckle", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_papermaker_mould_deckle"], ItemSeederOwnershipPolicy.StockAggregate, "8e89313ec438d5fa5d99e408738f3cb3d3e914a20bb3ec75f6daafbef2d732c4"),
		new("craft", "Writing and Administration/make rag-beating trough", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_rag_beating_trough"], ItemSeederOwnershipPolicy.StockAggregate, "34eb036a46df8faecf743f68f4b286a396e17f165aa97bcdc0f794bdc9600928"),
		new("craft", "Writing and Administration/make rag-sorting knife", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_rag_sorting_knife"], ItemSeederOwnershipPolicy.StockAggregate, "8d67b3db651d8e4ff0344447150d67b8bbb75e345675e529a40fd3303aa3631c"),
		new("craft", "Writing and Administration/make scroll roller rod", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_scroll_roller_rod"], ItemSeederOwnershipPolicy.StockAggregate, "bdf487a3fcf4e97f9d4da45b33562bd716742079c3d32d97270adcf82b84b22c"),
		new("craft", "Writing and Administration/make sealable palm-leaf bundle", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_sealable_palm_leaf_bundle"], ItemSeederOwnershipPolicy.StockAggregate, "a0d8fd4daa813e95d1e2315da841932958f6ad6dc4aa36f84d871c59ec1f9334"),
		new("craft", "Writing and Administration/make set of parchment pegs", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_parchment_pegs"], ItemSeederOwnershipPolicy.StockAggregate, "3504ea8e215e52a55a0f693ec4b29be594c6113d4041b02b788d9c24f375936e"),
		new("craft", "Writing and Administration/make wax writing tablet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_wax_tablet"], ItemSeederOwnershipPolicy.StockAggregate, "1afc2b0a9a8ac96ec650a3b1e7140971b0ff856c0b8d089916618076bef72825"),
		new("craft", "Writing and administration/bind cypress tribute-paper portable writing box", "crafts", ["renaissance"], ["item:renaissance_container_mea_personal_portable_writing_box_01"], ItemSeederOwnershipPolicy.StockAggregate, "b8db869d0a1fe3771d7f755e2ed151cd6d5443bcf806b4c1626a3f06deb19e5e"),
		new("craft", "household/medieval_heat_brass_warming_pan", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_brass_warming_pan"], ItemSeederOwnershipPolicy.StockAggregate, "f0269f2fdbf6d762fdf3da8ff4b924020c213c705e11355ac90b2bac802dd53d"),
		new("craft", "household/preindustrial_household_incense", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_incense"], ItemSeederOwnershipPolicy.StockAggregate, "3098224844ab34498d0ed5db472e1fc91a2e9c33034a916192b695db912beb91"),
		new("craft", "household/preindustrial_latin_monstrance", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_monstrance"], ItemSeederOwnershipPolicy.StockAggregate, "689cfe38c531250a07a4ec4e4f278b0e2813970d899827bc00950bcfc5b5bfc1"),
		new("craft", "household/preindustrial_latin_purificator", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_purificator"], ItemSeederOwnershipPolicy.StockAggregate, "aa623800e7b3e16b81a0b2e5891a9b12921660b4e7236e894806ffa1b191b7ba"),
		new("craft", "staples/dried_apple_rings", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_dried_apple_rings"], ItemSeederOwnershipPolicy.StockAggregate, "a8d0e9743263c84817c201b208a5a495e9c176e89dac742129ef32fa670a8c69"),
		new("craft", "staples/hearth_wheat_loaf", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_hearth_wheat_loaf"], ItemSeederOwnershipPolicy.StockAggregate, "bd752628f288578690c6715f7520b538e83bc62753be789b978ee8141bdfb44c"),
		new("craft", "staples/pressed_fresh_cheese", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_pressed_fresh_cheese"], ItemSeederOwnershipPolicy.StockAggregate, "1302adc484d0a7fd17f7f6ccabbe2842ca4f682e17f47b52e8affe65ebab76ab"),
		new("craft", "staples/roast_pork_joint", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_roast_pork_joint"], ItemSeederOwnershipPolicy.StockAggregate, "52be6e0aa78b10a236790b0e9a5f7df2493c9cb64d30b2b1162551460183714c"),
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
