// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory14Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch064() =>
	[
		new("item", "renaissance_personal_civic_guild_tally_satchel", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "28ac9d0dae655b599775e7fa2942ec2d229205dd956cc2d1677a078640d590c1"),
		new("item", "renaissance_personal_elite_household_scent_case", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "69eda3c8eeca1d6d02a8eb309f1705ae9949278a2006e5d3d9e76f26b2097f27"),
		new("item", "renaissance_personal_mesoamerican_market_bag", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ffe4d6ae4c393bc4bd0a8f4b20c2ac7a0e98da73652a79251867bd16784e03ad"),
		new("item", "renaissance_personal_mesoamerican_market_codex_satchel", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f19370e6b6f198d2976279346358f67c09d7c79c4590144336907fcd22ccfbed"),
		new("item", "renaissance_personal_persianate_court_manuscript_case", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "798450fa6fd8cb13f929659b37cc71f9c24fc6e6e7a2b9e406b19ba896ab9eef"),
		new("item", "renaissance_personal_sahel_redsea_indianocean_water_gourd_sling", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "504b7093e9b0cfa6f45c26c8ac71b87c8d09eda70e03967c2756c342e519f9b5"),
		new("item", "renaissance_personal_south_asian_merchant_spice_pouch", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e50a4d1451b1ccbf04af3634d75c299c8e7e1bfbbd004d89d64c7c3a17e4b4fe"),
		new("item", "renaissance_personal_southeast_asian_port_gourd_bottle_sling", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e35e989605a2a7a199280570c3088b50f95ee352b0b1241cc9900d0d580c8d3a"),
		new("item", "renaissance_personal_west_african_court_calabash_sling", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "17dca859582aeda848a48d272651c489fc44f9fd8e2a22a175285f6c286097b9"),
		new("item", "renaissance_redsea_quilted_white_ridinghood", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fbe5c41c5ef8582c8813f35ce08d6e8c8101c628ce1f7ba9c5f114e2b9590c4b"),
		new("item", "renaissance_repair_rough_printing_equipment_repair_kit", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e33afe9cab27307cac404c2cece7690cc95ce493f6882b778f5f208e3ae968b9"),
		new("item", "renaissance_shared_clothing_crossfront_jacket", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "152e13e3dd36bb49e1e23b50c946fdcff35b23a52074c76195a0bfcb300bbbec"),
		new("item", "renaissance_shared_clothing_fur_lined_coat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2a844bbae1f61c00dd0e1f65d29524a889d8b11abfec11f54b04bfb180b102d6"),
		new("item", "renaissance_shared_clothing_leather_sandals", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e56f92852ba93a98469640ef974c9d76714d1f96482784343775eef22e4b942c"),
		new("item", "renaissance_shared_clothing_short_head_veil", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8f2131125c684f45fc53050bb8ad01efbc1097b7d82bc0ab8d8ed80d46bf0fd2"),
		new("item", "renaissance_shared_clothing_sleeveless_overvest", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "110af29c7ee7ffc82bdb2fe0aebe8e5231362d7feadf7ee8dc2f912a4c93a81c"),
		new("item", "renaissance_shared_clothing_straw_brimmed_hat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a2f97afd5d76e939e522a3ca80c681783cdc2f9032c8a66c4ae70c4087eeae3f"),
		new("item", "renaissance_shared_clothing_textile_sandals", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "76629517e8337d1152751139b8b0fc94e3c9ce840041c1b5cd7a72e4fdb0331d"),
		new("item", "renaissance_southasian_shoulderdraped_garment", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "44ba556d27dc23c74d9516baeb64ba36bc01ae69eae78f2b4bd4328dc9779094"),
		new("item", "renaissance_southasian_split_riding_waistcloth", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "065fd1864a617accd7ff85766672ae87a8439339079eee3f4ebd67fa25c269f8"),
		new("item", "renaissance_trade_andean_storehouse_metal_ornament_casket", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "681e57078eb8dd51ddf82882d430d63fa0614f0745573317460923245684c2d8"),
		new("item", "renaissance_trade_japanese_ryukyuan_tea_utensil_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d81559c523e373eb84ab7424700e727267387566c5f0b1bdf9ad3f9d95ec7838"),
		new("item", "renaissance_trade_japanese_ryukyuan_tribute_document_box", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8feaf4fa1b56d9e4ed8d75f23d70e835bac23e344f3ae00cdb5fafee229f7f0"),
		new("item", "renaissance_trade_steppe_caravan_courier_dispatch_tube", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e6cfa00eaddec6c79f2a0323148042c5b3ce0136883703f1cfb85b50ee47b0a"),
		new("item", "renaissance_trade_western_counting_house_correspondence_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ef7358cd884b537c0a97949041b1a96848e629b5d52c7b2943ccd8ad16bb8e7"),
		new("item", "renaissance_western_front_laced_bodice", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c41a065da686a547ec3742c1a6a1c2590e6a71b588eb1c8c5779b2604587ccf"),
		new("item", "renaissance_western_rolled_velvet_balzo", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6fed76f44e9512a648233dbc3cb24e9db574ae63b43cc717e6bb7300e40fad97"),
		new("item", "renaissance_writing_commonplace_book", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aadc72201bf3d2311e0175b758eb3821fd2adfb762da2ece7bbf3ba85b882ad4"),
		new("item", "renaissance_writing_etching_needle", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6cd6e816a4025b61b4ecad9ce35bb4a31ef880421257bbb45ac3c3d0491880f8"),
		new("item-skin", "antiquity_skin_vestal_white_priestly_veil", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:adjacent_antiquity_priestly_linen_veil"], ItemSeederOwnershipPolicy.StockAggregate, "82c08cc27fe46039f48cad94972394e84acfa459a3cddd5bd3261c9849b40373"),
		new("item-skin", "earlymodern_skin_judicial_full_sleeved_robe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:renaissance_institution_academic_robe"], ItemSeederOwnershipPolicy.StockAggregate, "46aa34b3dad8f608994fe4c84e842e2b8f1c260e66eeb6e4de5c6900c9135656"),
		new("knowledge", "Anatolian Foodways", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8be29af24007e5bff75fa16a0ba2b5328e8e439ba7205204eddce4e91460a489"),
		new("knowledge", "Etruscan Foodways", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7808c147bd92dd678fe2a27f3d3473cd67c513225601eb025138b57cac4ff9cc"),
		new("knowledge", "Medieval Equipment Crafting", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4e550c97be8ca399ba37d96190cb01e6c411d94c6103e141934595d12ce9947d"),
		new("knowledge", "Parchment Dressing", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "48d79f21e405f521e2c232ef91d308bcfd3d6942b41e93f16c8e1c45b1121cac"),
		new("knowledge", "Persian Textilecraft", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "254d005d5abefa6edc436243fda0ef7be0654e3784f4d0b7c0e17e493ec98f98"),
		new("knowledge", "Renaissance and Early Modern Locksmithing", "crafts", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c5baee8ff4c8053ce956ffacf221e75e876da8833b7e31dfa8d06c3ab5f0256"),
		new("knowledge", "Sahelian Cookery", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e2b1159dbabcb5ce4e05ffed1fa8b83d8fc32a06d717d6ef84630c4653e096ba"),
		new("knowledge", "Swahili Cookery", "crafts", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "48fdf890b0bd22e532d9cf01b1ebea6a7856029409fce6e241fba6fc661a1776"),
		new("liquid", "French court vanilla milk chocolate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c3763b34e0aab07efd092f8238e7510cc26780a3f77e063ad6f05093b2b06573"),
	];
}
