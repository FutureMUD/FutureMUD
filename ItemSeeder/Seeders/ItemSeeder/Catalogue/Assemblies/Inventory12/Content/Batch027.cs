// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory12Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch027() =>
	[
		new("craft", "Writing and Administration/make sizing pot", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_gelatine_sizing_pot"], ItemSeederOwnershipPolicy.StockAggregate, "a9d71e9af81095850667d3770536c67ac1b1d94db761912762390553f4d9c756"),
		new("craft", "Writing and Administration/make smoothed potsherd ostracon", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_potsherd_ostracon"], ItemSeederOwnershipPolicy.StockAggregate, "a450bc11caf9ae9ca5f1d65ccff308dc5a41b0acafc765d562a70435987a22b8"),
		new("craft", "Writing and Administration/make student wax tablet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_student_wax_tablet"], ItemSeederOwnershipPolicy.StockAggregate, "6d9f0525765a659f7068cbf71bba677e578be36b4f9586b32a3bbefbd8e46683"),
		new("craft", "Writing and Administration/make wax seal cake", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_wax_seal_cake"], ItemSeederOwnershipPolicy.StockAggregate, "cdc1ea6cf65bb54ecaf5a4adf3497a682bcc712165da81d3e6fbe54938701ca8"),
		new("craft", "Writing and Administration/make wax-sealable document", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_wax_sealable_document"], ItemSeederOwnershipPolicy.StockAggregate, "27fbdc60dd0426a16b5be27e566c29bd7e0d5ed6bd360209b658c77140e8d88b"),
		new("craft", "Writing and Administration/make wooden practice tablet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_wooden_practice_tablet"], ItemSeederOwnershipPolicy.StockAggregate, "71437de293fd052eca6c46a936a2aea1982de16ca9df2eaad83788eb0df555ac"),
		new("craft", "Writing and administration/bind clerk's beltable document pouch", "crafts", ["renaissance"], ["item:renaissance_personal_civic_guild_clerks_document_pouch"], ItemSeederOwnershipPolicy.StockAggregate, "8776ea381e56f90be19932b8cb556b12c81f7687b2d575e567f9368839d76c0d"),
		new("craft", "Writing and administration/bind low scholar's book chest", "crafts", ["renaissance"], ["item:renaissance_furniture_east_asian_literati_scholar_book_chest"], ItemSeederOwnershipPolicy.StockAggregate, "637ee965ba3b28d6b6eb3587b1fe528f9688806eb0f87da5d1d8bd41f5cabe0f"),
		new("craft", "Writing and administration/bind massive gabled linden writing desk", "crafts", ["renaissance"], ["item:renaissance_furniture_cen_writing_desk_04"], ItemSeederOwnershipPolicy.StockAggregate, "2261f4ccbcb32d8d1fe7ddf986654bb56ca0ed417e1cb07e6e0b72d8138e8cfa"),
		new("craft", "Writing and administration/bind rattan silk-pattern portable writing box", "crafts", ["renaissance"], ["item:renaissance_container_sem_personal_portable_writing_box_01"], ItemSeederOwnershipPolicy.StockAggregate, "1a115608aa72b918c65e5f80748b9cbb0962250de15fa2c29942a09c3f924001"),
		new("craft", "Writing and administration/bind stitched printed music book", "crafts", ["renaissance"], ["item:renaissance_writing_printed_music_book"], ItemSeederOwnershipPolicy.StockAggregate, "bba4b08893f6b2dea5e65850e9f5637554f106fed41227d40d5f740c2705a0c4"),
		new("craft", "Writing and administration/bind willow wax-seal portable writing box", "crafts", ["renaissance"], ["item:renaissance_container_cef_personal_portable_writing_box_01"], ItemSeederOwnershipPolicy.StockAggregate, "7e5a53f97ff78756d2ecf784e8145034e564a1ac134af090ec10549715b7df08"),
		new("craft", "household/medieval_heat_charcoal_hand_warmer", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_charcoal_hand_warmer"], ItemSeederOwnershipPolicy.StockAggregate, "93f653280577189c2fa7eef03db85134e2142ef74761df35b968ce8fa245f516"),
		new("craft", "household/medieval_heat_northern_winter_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_northern_winter_brazier"], ItemSeederOwnershipPolicy.StockAggregate, "035ff1ba34709493c5fe0b9cbf086c85ae37f2cb59ee4b94c2e315b3535fefa1"),
		new("craft", "household/preindustrial_kitchen_baking_tray", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_kitchen_baking_tray"], ItemSeederOwnershipPolicy.StockAggregate, "f38cfd5a92d975a46c173a6145af0e06e49bfa28d13b8c9b3b09ae3f0235c403"),
		new("craft", "household/preindustrial_kitchen_mortar", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_kitchen_mortar"], ItemSeederOwnershipPolicy.StockAggregate, "2e1eb3d493c2d5e1271bf5f62d24e7399a93ecb56def37b2e6d4147d4be0b63c"),
		new("craft", "household/preindustrial_latin_boxwood_rosary", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_boxwood_rosary"], ItemSeederOwnershipPolicy.StockAggregate, "f04af65492d6a96cf1bea32b7298088f2bc078769fd11f8a17ba00deb2f2f17e"),
		new("craft", "household/preindustrial_latin_chalice", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_chalice"], ItemSeederOwnershipPolicy.StockAggregate, "1e0012b23fd209a3c54aff86f795d06b1421acf93d186cb805d7fc5252dc521d"),
		new("craft", "staples/dried_figs", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_dried_figs"], ItemSeederOwnershipPolicy.StockAggregate, "cb550e56d50a5e299fef6e9c8e18b9dbc07ad3791851067a19345896592cb43b"),
		new("craft", "staples/roasted_chestnut_bowl", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_roasted_chestnut_bowl"], ItemSeederOwnershipPolicy.StockAggregate, "c4c55b3ac87fbe56619acc6af19b34298865a039e1cfdf8c893fd81d831ebaf7"),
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
		new("item", "antiquity_coarse_hemp_grain_sack", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0282af9fa2fd3aa11d173ee9acc8239a84c3809adc2d84b79a28fcff9971e304"),
		new("item", "antiquity_egyptian_leather_archer_bracer", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "dbb7b91aff05f3544c80f02e522d7a8d4ba5225791739b584252cc4dfc713465"),
	];
}
