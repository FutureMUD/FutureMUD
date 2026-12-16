// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch026() =>
	[
		new("craft", "Weaving/clean and comb cotton fibre", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e1eb58dc8c2cbe3a496dd51aedb456e52eab863b3c8ecfe55452751b557f2e54"),
		new("craft", "Weaving/full wool garment cloth", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "237e800a46a7e4a591201bd5f775241af3ba2b31719285a482fe21f7baf7f8ed"),
		new("craft", "Writing and Administration/make birch-bark practice strip", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_birch_bark_practice_strip"], ItemSeederOwnershipPolicy.StockAggregate, "4b3f27fc74863aa7f5ecb4e030399b23305b82a9d635b0cbaa63493f239cd263"),
		new("craft", "Writing and Administration/make bundle of bamboo slips", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_bamboo_slip_bundle"], ItemSeederOwnershipPolicy.StockAggregate, "d14d06f9c896546ab916330ec59094ee1e48f483d406d2e40c4e31e323bf672e"),
		new("craft", "Writing and Administration/make estate account roll", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_estate_roll"], ItemSeederOwnershipPolicy.StockAggregate, "c24c828fe05ca92942d98a43a75ace8fd74867a74c86dd84aa9bed3decea35ee"),
		new("craft", "Writing and Administration/make fine calligraphy brush", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_fine_calligraphy_brush"], ItemSeederOwnershipPolicy.StockAggregate, "d96b6989e877fc63b9ece6a7e897f1ec957e9dff8e85caee2900f1256a22335a"),
		new("craft", "Writing and Administration/make lacquered book box", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_lacquered_book_box"], ItemSeederOwnershipPolicy.StockAggregate, "16ac341f39aa597c2b4c436aa92f991ddcd6801e89118e70eff32bb0bc77b11e"),
		new("craft", "Writing and Administration/make lead seal matrix", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_lead_seal_matrix"], ItemSeederOwnershipPolicy.StockAggregate, "67ebe84c8759a1503df25b3950e30321449627fe28df68f7253f607d2b06d69d"),
		new("craft", "Writing and Administration/make notary's document satchel", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_notary_satchel"], ItemSeederOwnershipPolicy.StockAggregate, "6c9f7737d02fbb31e09774fba99756bd0be631978c1119db903fb6ea6a90b233"),
		new("craft", "Writing and Administration/make parchment pounce bag", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_parchment_pounce_bag"], ItemSeederOwnershipPolicy.StockAggregate, "5f0ecb6a2d116c8cc9acfed46862e5fa28ea7fd2789c735de1c4e4a932394573"),
		new("craft", "Writing and Administration/make polished bone stylus", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_bone_stylus"], ItemSeederOwnershipPolicy.StockAggregate, "cb08dad47b6f448bce3da509327c31443568383d9b30d3b8d5873e9c61fbd460"),
		new("craft", "Writing and Administration/make rag-paper account slip", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_rag_paper_account_slip"], ItemSeederOwnershipPolicy.StockAggregate, "8cf0675926f456623848ef2cc9ec0cf9b9b92d91210e92cefc12e83d707df7ad"),
		new("craft", "Writing and Administration/make scholastic parchment codex", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_scholastic_codex"], ItemSeederOwnershipPolicy.StockAggregate, "2fa72c7a8da3cc786557669b48d56dc3d74231d7975bd7990eae8250fbc90d16"),
		new("craft", "Writing and Administration/make set of sewing support cords", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_sewing_support_cords"], ItemSeederOwnershipPolicy.StockAggregate, "5cf8aeeb96a1ca348560ed440533427c40aeaa73099972e1d411c0fe0e4f2ae0"),
		new("craft", "Writing and Administration/make small clay inkwell", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_small_clay_inkwell"], ItemSeederOwnershipPolicy.StockAggregate, "bdc0b54e3f578a0c409454d7154b6c5f54be0b3285882af62c603699fc611bc4"),
		new("craft", "Writing and administration/bind bound pilot book", "crafts", ["renaissance"], ["item:renaissance_writing_pilot_book"], ItemSeederOwnershipPolicy.StockAggregate, "e8a62ff03d4fa099f5173051fb389f5a00dfd7580479efca2e2521efd217f089"),
		new("craft", "Writing and administration/bind massive slotted teak writing desk", "crafts", ["renaissance"], ["item:renaissance_furniture_mar_writing_desk_01"], ItemSeederOwnershipPolicy.StockAggregate, "44f89ff1fe9ba3bbc38682562cbb8b1a8f86975485655107788d379dbe81eb4c"),
		new("craft", "Writing and administration/bind wax-sealable coastal document chest", "crafts", ["renaissance"], ["item:renaissance_trade_west_african_court_coastal_document_chest"], ItemSeederOwnershipPolicy.StockAggregate, "5f5d5c7264f36f9a43e99032dd418b44fea9f610208b963f38acb4ca47dc777d"),
		new("craft", "household/medieval_heat_bronze_table_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_bronze_table_brazier"], ItemSeederOwnershipPolicy.StockAggregate, "00872bd44a9a5c0155d905338d06d59a1f279f0cced1406daf215c84ae92fe74"),
		new("craft", "household/medieval_heat_terracotta_fire_bowl", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_terracotta_fire_bowl"], ItemSeederOwnershipPolicy.StockAggregate, "2d3946372b8b90604575067062d1bc2f4a64e5716eb89d5205685a9806f89d62"),
		new("craft", "household/medieval_heat_western_chamber_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_western_chamber_brazier"], ItemSeederOwnershipPolicy.StockAggregate, "2f04a81a57ef4f78ba5b51c182f1cd6fb69aeb27699f1ff34e16dce317b28bd4"),
		new("craft", "household/preindustrial_household_alms_box", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_alms_box"], ItemSeederOwnershipPolicy.StockAggregate, "e05966ec03b67da6b187b48c4cad5ed4eb7e9706d526207b7d4988fa00257b7a"),
		new("craft", "staples/barley_and_leek_soup", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_barley_and_leek_soup"], ItemSeederOwnershipPolicy.StockAggregate, "470938f96ddaf095724d541b03ee130fac5e128b28cd445436af50517228d689"),
		new("craft", "staples/boiled_chickpeas", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_boiled_chickpeas"], ItemSeederOwnershipPolicy.StockAggregate, "2fdce61fe6d2a218bbc99326821edaf7b23481954f6cb4280bbec6bce4795ab2"),
		new("craft", "staples/brown_barley_loaf", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_brown_barley_loaf"], ItemSeederOwnershipPolicy.StockAggregate, "44af4b4bd38ac5c16aefa8fbf00ed089e7588532fc5ca60dccbe35140e203636"),
		new("craft", "staples/cabbage_and_onion_stew", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_cabbage_and_onion_stew"], ItemSeederOwnershipPolicy.StockAggregate, "71cc6a453c49228546093c52a5c337c5542a1599c7b5a57e0be8bc425940656b"),
		new("craft", "staples/coarse_maslin_loaf", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_coarse_maslin_loaf"], ItemSeederOwnershipPolicy.StockAggregate, "00c050adb02edd858c674744085d2646f6983197945bd9554a05be23c68b0797"),
		new("craft", "staples/roasted_carrots_with_herbs", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_roasted_carrots_with_herbs"], ItemSeederOwnershipPolicy.StockAggregate, "56154742754fc67bb7bcb7b0cc2c8bbe891f61c96b18a0bf87c8aaecdc4f6ed3"),
		new("craft", "staples/saffron_chicken", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_saffron_chicken"], ItemSeederOwnershipPolicy.StockAggregate, "4191a5682ee2dc5eef84340774697b9ac04bbaa054086a13984cfa28ba3301e0"),
		new("item", "adjacent_antiquity_bordered_wool_tunic", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "13e761854f9cfe13750fe9e36998d843038404659d8eb0cf125d7c5484c1d81a"),
		new("item", "adjacent_antiquity_narrow_linen_kilt", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "35e27ac803bc789bbd9b9951b4241e3288936bca9592322698315d7e6f08cbce"),
		new("item", "adjacent_antiquity_riding_tunic", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "36fa530bc5f3bd065bc7355da7459c27a11c02832ced3c6d381641861bd81967"),
		new("item", "antiquity_accessory_celtic_broad_baldric", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0161ea0c0144362ac7340cfc1be331cf8893a149fa0890ab16a499ba49867a1a"),
		new("item", "antiquity_accessory_common_long_sword_scabbard", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a3b7b813d58899230e07afe7ed6ba307a915a0a04350f195d0f2e2f7b1e764e"),
		new("item", "antiquity_accessory_etruscan_spear_sling", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "cbc6b5e3d22abf116dbf7eb7f2262ed38e3eabebadec870cda335a7c343ee8bc"),
		new("item", "antiquity_accessory_hellenic_bolt_quiver", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "96e61b187e64a7b212bf5431ad833c16cf49418eeff05becf5cde17f124ea1a4"),
		new("item", "antiquity_ammo_common_lead_sling_bullet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "21a3519efbbf91fe01e223b7d8db3be770e1499ab55a0f67124258de60025277"),
		new("item", "antiquity_anatolian_fine_winged_bronze_helmet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b29c4edd9a9d35d7686fc9beef8f9f4b2c43bc86100a964b59b88e4c0168e33a"),
		new("item", "antiquity_barracks_roster_board", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6155d4638150241969cac66d3654d6d4540b231d0955eb790252b65efa644a80"),
		new("item", "antiquity_beaded_kohl_pouch", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ef8d7c638c08a165307c55f2d6bd338c70d1927aeb31ca723e435a0c4b0b0f3b"),
	];
}
