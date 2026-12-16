// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory00Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch056() =>
	[
		new("item", "preindustrial_food_vinegar_asparagus_salad", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "feb43966627e68e7eaeb9418cf255bbd277ffc59045d08555237a2117a267100"),
		new("item", "preindustrial_food_walnut_noodles", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6575f58553abc62f655e8638c64178e2e17afa449916a9a587eafd50efee2073"),
		new("item", "preindustrial_food_wine_washed_cheese", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c089ec422c6005876f219a36fe600eb327791cff1cf451b5c0c969e30766297c"),
		new("item", "preindustrial_food_winter_stored_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "520cd5c2b49d2372cd7aef7caf1a1af585dc852f8b867fc422fdd29be8f1b8c9"),
		new("item", "preindustrial_food_yoghurt_herb_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d4cdba1fde11e2f5efcb2c68ac7dea60a17a06eee749fe73f7324964e98efb8f"),
		new("item", "preindustrial_household_incense", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "365514147ca160b90d004ac04de7fe6b68a5d77bc9b3c00ea38301f06a1aa743"),
		new("item", "preindustrial_jewellery_earrings_09", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b3434bab78b2bc91fbf0bd84148b59d1edaffb989cd034e6c35c4bf2f4feb9f5"),
		new("item", "preindustrial_jewellery_waist_chain_55", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "71f74ac7bcaf26a0176d135b6afc1ca3270d8a5fe6854ec987f8e83265ff1d68"),
		new("item", "preindustrial_latin_ciborium", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "07fe8cbc77487a4b1322fead8586aed314bef9a9fd9f4eed5c7d55d8e8482e76"),
		new("item", "preindustrial_military_support_double_hanger_sword_belt", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b299591aaaf9c7fc8ba23aabfe694043447cf8ad90bade215a943918120345b"),
		new("item", "preindustrial_military_support_long_sword_scabbard", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2bf539c0df511452c7ff3d4a1065f715d976d5a3ec9b5d0239904434c0c13131"),
		new("item", "preindustrial_military_support_mail_armour_stand", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2fff726380a2b0969c7570fc0bfa34b1625d3792b2fdcc81d1dc976913b1e5c"),
		new("item", "preindustrial_military_support_sturdy_armour_tree", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9786b6b5aa707ea53e849cd4237ee35cb7c457754f7441fc31a610315c37bdca"),
		new("item", "preindustrial_tool_fine_saw", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a8882de1a1bbfe1ca55d13a6136bd93c700e2614da8c0ef6aeb4ac2a54a5131"),
		new("item", "preindustrial_tool_jewellers_anvil", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "90306208b0be2780a888cb8451a413bc7c1e207d34c32671212563e920d5fe54"),
		new("item", "preindustrial_tool_masons_line", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "702d8e974240ad791bb4aacb2c85d6c4507cd5199a17c606bdca08754c1b0fb5"),
		new("item", "preindustrial_tool_planishing_hammer", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa825a1d4f6490f21be86551a6557ace3c781729e0b3f031245ff6f629d99e9b"),
		new("item", "preindustrial_tool_wood_auger", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "89f5363f622e9ba0ea3ae381396e9c1457ce8de30682390dfae983c8ee0767da"),
		new("item", "preindustrial_trade_lime_cask", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "30457eb4c65d1d9e978b96d390e937281042060be09da6c5ed3cad4b0a598104"),
		new("item", "preindustrial_trade_linen_tally_sack", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a33a24c279fa2387a2cfcc2d6eb4193049e21901ae8f2ff24179d7c7e78df052"),
		new("item", "preindustrial_trade_rope_tied_bundle", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aadf082a375fede032e2fe67b3845916d1cfb2a541c8e595b5444868cfd00be3"),
		new("item", "preindustrial_trade_small_sample_casket", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8250ac0dd0c6038c574ed9cbb44072da330804ae1de836487a3051518183bde1"),
		new("item", "preindustrial_workshop_fulling_stocks", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "29dc569a37d149e75cd294c42ed3f65b9e71a900ee7b80479475e6862d9c7152"),
		new("item", "preindustrial_workshop_lying_press", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c550e24e2fca85e3a756eb4b2d453b018e446ccde4fe10375fa895cd14f6370f"),
		new("item", "preindustrial_writing_parchment_label_tag", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f9395828422c16ad6bf989d6b0333ce0d6c3659722f408a0cdab41b93bfe865"),
		new("item", "preindustrial_writing_rag_paper_account_slip", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e1478d90679886886a09f42a0a33f6317e67599efea311d85edc10e11d8c5c1a"),
		new("item", "primary_production_malachite_deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9f6f58891d7440a4a6a93688052a7aa34b54dad67ce113dd3993b8a63f3dd668"),
		new("item", "primary_production_saltpeter_deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e9da0868eef11048e04cefd2fe170d5e1872e6e4696466530dc45058d48aaef"),
		new("item", "primary_production_wedge_set", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b5858789a90fd6591ed851855407790973421670a30b22cdba1f18411e24db41"),
		new("item", "renaissance_africancourt_raffia_fringe_skirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5eb41ff50c35f886c99e3a8e37d7aa4af7aafe21b0c11ef1305084a285e5e5c4"),
		new("item", "renaissance_andean_ceremonial_broadmantle", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "20570029c462b47961849de4b6d8467979a90f84a288ea7309053b59bd21d901"),
		new("item", "renaissance_andean_rawhide_roadsandals", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "21f7893b443e2a1e188b0af648e79f33aa02fd4840414740e54c6cc633779092"),
		new("item", "renaissance_caribbean_woven_shouldercape", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ccb98169d74ea66146ad84eae77f7b8dbf9497be78b70cb059d3700ed5c67eb"),
		new("item", "renaissance_container_and_personal_scroll_case_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "23e517a567116c76e63daed5606bead4fd16333b68a4c06efd210d24d19ee86c"),
		new("item", "renaissance_container_col_domestic_condiment_box_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aec168c5bcaf12f46c563772da034b8d18a239d8cb3118b8918f8dc3b083b1b2"),
		new("item", "renaissance_container_eal_trade_liquid_transport_rundlet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c2caa5409358131f8e3ea1f52b18554204098fcd6c2930f670c5983821b6da5f"),
		new("item", "renaissance_container_eon_trade_document_coffer_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7e398ad23916ed3eb7ee0b2b620c4ecc80bfecb488ad48acfaf63896af69f625"),
		new("item", "renaissance_container_mar_trade_transit_trunk_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "763140ba89f8f7512e6ae97d885f4ef382fb0fbe1d1cab7cee7b8c37e897360a"),
		new("item", "renaissance_container_mes_domestic_household_platter_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "53062ad5e60491ed0b3c723ab0d48cd4898400d8ef94360c27f32bb6b1b67b30"),
		new("item", "renaissance_container_mes_liquid_small_footed_cup_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b145b8d1cc714445f96b3bbce7eaca42cabdfca37a2c8241c23c83e27e308cb"),
	];
}
