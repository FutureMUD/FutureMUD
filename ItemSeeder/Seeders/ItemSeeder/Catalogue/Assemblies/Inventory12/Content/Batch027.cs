// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory12Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch027() =>
	[
		new("craft", "Writing and Administration/make red pigment ink cake", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_red_ink_cake"], ItemSeederOwnershipPolicy.StockAggregate, "b8a92891f36bf71c65f0aa27b074c53c9fead7276062c5393e2b97eae96d6df4"),
		new("craft", "Writing and Administration/make sizing pot", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_gelatine_sizing_pot"], ItemSeederOwnershipPolicy.StockAggregate, "c832dc6065e19435cde2760a35bb6199c2ab41b453c3698d58f0ec1e0ee541cc"),
		new("craft", "Writing and Administration/make smoothed potsherd ostracon", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_potsherd_ostracon"], ItemSeederOwnershipPolicy.StockAggregate, "3f4b5452ed21d8a10041968b9d3d689ae8a223f095f72c50e49a9e5b6aefc4f9"),
		new("craft", "Writing and Administration/make student wax tablet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_student_wax_tablet"], ItemSeederOwnershipPolicy.StockAggregate, "5af216ecdd9ef60fbe1aee98309769666ea8524d0be833fbee8786ac8ec00bab"),
		new("craft", "Writing and Administration/make wax seal cake", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_wax_seal_cake"], ItemSeederOwnershipPolicy.StockAggregate, "19da317ede049aa1e9b9ab6266ea31382e8e5226bf2da56b33cc0c527cba7db5"),
		new("craft", "Writing and Administration/make wax-sealable document", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_wax_sealable_document"], ItemSeederOwnershipPolicy.StockAggregate, "4313af4cda486b1e43458cec1d35e1a246c5aa100a657b5a6ebb8b364d3e3161"),
		new("craft", "Writing and Administration/make wooden practice tablet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_wooden_practice_tablet"], ItemSeederOwnershipPolicy.StockAggregate, "4417944ab849158d82afef834cac893aa4a7c1cff1219aa928fab36c66ef6dd9"),
		new("craft", "Writing and administration/bind clerk's beltable document pouch", "crafts", ["renaissance"], ["item:renaissance_personal_civic_guild_clerks_document_pouch"], ItemSeederOwnershipPolicy.StockAggregate, "df23ac817665250fb234654f63c96dc0fae9f559dfb347fd715ca5d6107f2406"),
		new("craft", "Writing and administration/bind low scholar's book chest", "crafts", ["renaissance"], ["item:renaissance_furniture_east_asian_literati_scholar_book_chest"], ItemSeederOwnershipPolicy.StockAggregate, "8f9cc92d33f630fd80b5465dc9f662add6f162d8a3a4f8c4bc644486edb8d76e"),
		new("craft", "Writing and administration/bind massive gabled linden writing desk", "crafts", ["renaissance"], ["item:renaissance_furniture_cen_writing_desk_04"], ItemSeederOwnershipPolicy.StockAggregate, "0cce24d3c41b1ac29c272f6c4f38610aa1e98b3905c53e19670d9449a3fe5069"),
		new("craft", "Writing and administration/bind rattan silk-pattern portable writing box", "crafts", ["renaissance"], ["item:renaissance_container_sem_personal_portable_writing_box_01"], ItemSeederOwnershipPolicy.StockAggregate, "4d2906420084418a929af971005ab55fe7ef5f89a516196910ca3a9a176222cf"),
		new("craft", "Writing and administration/bind stitched printed music book", "crafts", ["renaissance"], ["item:renaissance_writing_printed_music_book"], ItemSeederOwnershipPolicy.StockAggregate, "68fd8977dc5a32c72e4b447d277c1de523ede16455b84f184545a859571e249e"),
		new("craft", "Writing and administration/bind willow wax-seal portable writing box", "crafts", ["renaissance"], ["item:renaissance_container_cef_personal_portable_writing_box_01"], ItemSeederOwnershipPolicy.StockAggregate, "6bacb3b44ee110da418c089bf937f1b03ad269ab8b07b3602e9283f3f07c8db1"),
		new("craft", "household/medieval_heat_charcoal_hand_warmer", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_charcoal_hand_warmer"], ItemSeederOwnershipPolicy.StockAggregate, "a20e2239999ef9dedc68170bf9632ee6861e82d6fd0bf1fc9eb4ba71f017638e"),
		new("craft", "household/medieval_heat_northern_winter_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_northern_winter_brazier"], ItemSeederOwnershipPolicy.StockAggregate, "68242b801ab67b3fabdc6a640efaed3705c20e9a8b47b5ae56167bf1694bab54"),
		new("craft", "household/preindustrial_kitchen_baking_tray", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_kitchen_baking_tray"], ItemSeederOwnershipPolicy.StockAggregate, "a7b0ff8385b20890d8c221accd08a4ace247b1693ca28785f19a37ecb759a443"),
		new("craft", "household/preindustrial_kitchen_mortar", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_kitchen_mortar"], ItemSeederOwnershipPolicy.StockAggregate, "45508cc05384f558a3ac6468c35bde072229c9fab13914f06bb1889145702c86"),
		new("craft", "household/preindustrial_latin_boxwood_rosary", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_boxwood_rosary"], ItemSeederOwnershipPolicy.StockAggregate, "e0ff1e6a6a975c80fc44713422d113a06b25e0e447266aa01364541274e9ec9b"),
		new("craft", "household/preindustrial_latin_chalice", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_chalice"], ItemSeederOwnershipPolicy.StockAggregate, "b4760e5d79df1af6467d457d2da4fe8b6bd575717473fb9ef797f9f49f73ced8"),
		new("craft", "maintenance/whetstone", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "74b2547a5667df022fa9b27ea946539253ae22782c8e9e40e8e9bd1f5bf906df"),
		new("craft", "staples/dried_figs", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_dried_figs"], ItemSeederOwnershipPolicy.StockAggregate, "8dd93c3b1ef5549361c3aaa08a80f49542f546ffa45cc2e71dee783536196f72"),
		new("craft", "staples/roasted_chestnut_bowl", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_roasted_chestnut_bowl"], ItemSeederOwnershipPolicy.StockAggregate, "535fe8a3047de297c7ff3fa26aeb2e659372dc9f8dd1e4ac8493a3caa5df85f3"),
		new("item", "adjacent_antiquity_felt_mittens", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4495afc317913514dfa1a5b76cc43824300848bbcd7408d0dbf7b967a50976fc"),
		new("item", "adjacent_antiquity_fine_linen_sandals", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6ff3869d59dc09f35fface4dd13f8427018615a75733bb5c8f1c03c4f168e261"),
		new("item", "adjacent_antiquity_split_riding_skirt", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6e82a7cdf739d667e4df0c6a1dd9e83f7dfd12e1763e62dc92a682cc5bd596f"),
		new("item", "antiquity_accessory_anatolian_arrow_quiver", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c09b588c969c687d69170c9d7f6b70acd3bc78ffe635329994677a76e0a254d3"),
		new("item", "antiquity_accessory_common_javelin_quiver", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "76526664d4ff4f32bdec98a890ca4688d9add18286263ad65649844bec843a53"),
		new("item", "antiquity_accessory_common_leather_arrow_quiver", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "90bf890c7d19c5a4904ed6c5ff69adf24ca568cbaf785c51b3533faa5433264f"),
		new("item", "antiquity_accessory_punic_short_sword_sheath", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce07a762cee8d527f5b9d0827e6a8067e12c018c67c38baff1383506344c0736"),
		new("item", "antiquity_accessory_roman_pilum_carrying_sleeve", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d57d51ff51469db0a301afbdbaa0f76448253a1af83ad72bb4775dd66cb835b1"),
		new("item", "antiquity_annealing_lehr", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "38057e2b85aa3efe0b5a95e92f9a3290e9762f50b2581e0dcf1eb7cd4fa436e1"),
		new("item", "antiquity_bronze_clad_civic_door", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "62a4fba06a389afca8c5c3ced460f56ae771fbc2252bc98b3aa07cefac3803d4"),
		new("item", "antiquity_bronze_cooking_pot", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a85cb54ce5130d01752e96a3231e516abc8857c634d2069d2b1ab187dcf89a56"),
		new("item", "antiquity_bronze_incense_censer", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b4a99f374ebefbdd539a99bc36982759f28a842e95460f15d7277159cc2e86c0"),
		new("item", "antiquity_bronze_latticed_gate", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "96cbb5707e68a31cc76b65547de44b62b928eec10293a50ce64af72f0c96a4c9"),
		new("item", "antiquity_bronze_scraper_knife", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0feead49084f26032959e0855c1aa2e750ed3096873a282155470a030a26b399"),
		new("item", "antiquity_bronze_textile_shears", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6b99130951449e561717aa4d6010f87a14a84870946956e412a986a41347c094"),
		new("item", "antiquity_bronze_workshop_chisel", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bd0cf213200e18787a37d60bc78ed6022f5545a40ab9cfa3faae98832706a4e"),
		new("item", "antiquity_canvas_travel_pack", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c99814a37849917fec55a83f83031672ee9e04ca5c16703502a9fcdd19122759"),
		new("item", "antiquity_cedar_panel_door", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc7901ed0c2d1c27066bf1ead76c5ee83ac711969dd0bc92827b9649f896756a"),
	];
}
