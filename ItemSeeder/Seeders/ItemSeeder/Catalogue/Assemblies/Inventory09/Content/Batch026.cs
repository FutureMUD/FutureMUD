// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch026() =>
	[
		new("craft", "Weapons, police and military/make workshop mild steel pouch for domestic security [craft_industrialised_weapons_police_military_0069_workshop_pouch]", "crafts", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0069_workshop_pouch"], ItemSeederOwnershipPolicy.StockAggregate, "98caa5b229af59f36815e407c48fd17785df18ee117a4435308bef57e6deaa3e"),
		new("craft", "Weaving/clean and comb cotton fibre", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f2385f9c0f3d0b42c46956113b8ab8606afd3efde3173b754c002641b1c0b484"),
		new("craft", "Weaving/full wool garment cloth", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ff6eed5b5162d2c4e41cea93b9639d2f555912bf7dcfa04a67a420342a81860"),
		new("craft", "Writing and Administration/make birch-bark practice strip", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_birch_bark_practice_strip"], ItemSeederOwnershipPolicy.StockAggregate, "211e1f08621333da5bfec7159bf77ffcac84cd67a77b8d110d48d47ed8166366"),
		new("craft", "Writing and Administration/make bundle of bamboo slips", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_bamboo_slip_bundle"], ItemSeederOwnershipPolicy.StockAggregate, "74dbe65909569860499cba43ef1263f1af7fa7a440ef2654d318143f0d07b91e"),
		new("craft", "Writing and Administration/make estate account roll", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_estate_roll"], ItemSeederOwnershipPolicy.StockAggregate, "5d133a093b538f0b9fe1c4ad2056d6b7701f28de666e5f9101f23e76f50a9aa2"),
		new("craft", "Writing and Administration/make fine calligraphy brush", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_fine_calligraphy_brush"], ItemSeederOwnershipPolicy.StockAggregate, "8b9b2860542ca8192284e5e23cb1c8c89fcc10a0ca76f346e7e2d8a73232e849"),
		new("craft", "Writing and Administration/make lacquered book box", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_lacquered_book_box"], ItemSeederOwnershipPolicy.StockAggregate, "904fb97b52b40db3788472956f1ec9f2be258edade2d06d7904b935aa5bc6146"),
		new("craft", "Writing and Administration/make lead seal matrix", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_lead_seal_matrix"], ItemSeederOwnershipPolicy.StockAggregate, "ae492ecb59f7a6fbbfe478fc5e7999427edcf406acb60aac32394c0fc12a6588"),
		new("craft", "Writing and Administration/make notary's document satchel", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_notary_satchel"], ItemSeederOwnershipPolicy.StockAggregate, "5c7a70dd7445ea21f4928ce58aec7adeeecba6e21fdb7a553fa09b3f4e849b56"),
		new("craft", "Writing and Administration/make parchment pounce bag", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_parchment_pounce_bag"], ItemSeederOwnershipPolicy.StockAggregate, "b6d34dcac89430c922f77f5e2a2c8a2e5bf4b14ba131ace62f54c7df6771f7bd"),
		new("craft", "Writing and Administration/make polished bone stylus", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_bone_stylus"], ItemSeederOwnershipPolicy.StockAggregate, "e3ca141b9d48ca508aef2a98db5fb0eaac769097ad7eb557195916cf2c6832d1"),
		new("craft", "Writing and Administration/make rag-paper account slip", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_rag_paper_account_slip"], ItemSeederOwnershipPolicy.StockAggregate, "619871a3e63dd16b35f233f53cd86718fcf404ad64acfba027d3230951585ded"),
		new("craft", "Writing and Administration/make scholastic parchment codex", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_scholastic_codex"], ItemSeederOwnershipPolicy.StockAggregate, "100cf0724823fc88cd25e4063ef5a3fc7d6f194a31c0743ada1702a4fc4986d2"),
		new("craft", "Writing and Administration/make set of sewing support cords", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_sewing_support_cords"], ItemSeederOwnershipPolicy.StockAggregate, "da044b0628dcf48cce8733a0beb541f5e95db8f60cd73a43f25460f494146dfb"),
		new("craft", "Writing and Administration/make small clay inkwell", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_small_clay_inkwell"], ItemSeederOwnershipPolicy.StockAggregate, "75795bc571d3c4749bf12ff585d4d3fe05c0e5c28b3a281df59e3f8fb93dad24"),
		new("craft", "Writing and administration/bind bound pilot book", "crafts", ["renaissance"], ["item:renaissance_writing_pilot_book"], ItemSeederOwnershipPolicy.StockAggregate, "e762a2b636a3996942fbea7cd141ddd393f569874553d03a7c4c6ec39fbd0827"),
		new("craft", "Writing and administration/bind massive slotted teak writing desk", "crafts", ["renaissance"], ["item:renaissance_furniture_mar_writing_desk_01"], ItemSeederOwnershipPolicy.StockAggregate, "fc7e66316feec8dfc4253d51fbf28444e4ccb4252fe2335b5afeb2dba1f19961"),
		new("craft", "Writing and administration/bind wax-sealable coastal document chest", "crafts", ["renaissance"], ["item:renaissance_trade_west_african_court_coastal_document_chest"], ItemSeederOwnershipPolicy.StockAggregate, "fdc9d43f7b2362b657c42552a1b143dcaf22a5340c3a4978c7ddee824dfd110a"),
		new("craft", "household/medieval_heat_bronze_table_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_bronze_table_brazier"], ItemSeederOwnershipPolicy.StockAggregate, "8667e6211d89df69ca476aebb8a2551495452cfeec90bf20a8a4f05d46169eeb"),
		new("craft", "household/medieval_heat_terracotta_fire_bowl", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_terracotta_fire_bowl"], ItemSeederOwnershipPolicy.StockAggregate, "5251dc961d714d7a06adae74f5f8b633f0c6c824a799ea42b05bcca364a84680"),
		new("craft", "household/medieval_heat_western_chamber_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_western_chamber_brazier"], ItemSeederOwnershipPolicy.StockAggregate, "5b3a172394072fee9695a4998349a8f80247ba4eb5e4d110fffc2ef51977a799"),
		new("craft", "household/preindustrial_household_alms_box", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_alms_box"], ItemSeederOwnershipPolicy.StockAggregate, "c67849e2c707b88a05f58b5e8a35e4b29d7d9f4555b1a4b8e761835b498be271"),
		new("craft", "maintenance/anvil", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "30b4652237e4701da4a544419aaf4a17a44fde62580765fdddccb8144affc8b8"),
		new("craft", "maintenance/satchel", "crafts", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9ebf3e1947b8d3402a54e938ce7bb28433246bac2eef8fbfe95f4ce71a22265f"),
		new("craft", "staples/barley_and_leek_soup", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_barley_and_leek_soup"], ItemSeederOwnershipPolicy.StockAggregate, "18903956eb63947c0f9cc2ca5d7f59bc31aaddc3082150cda645cc25f7db0cac"),
		new("craft", "staples/boiled_chickpeas", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_boiled_chickpeas"], ItemSeederOwnershipPolicy.StockAggregate, "f9f18bd869f83976e05da1e6449625e68bb28bcaa7a5eba868f0aff16ad5bf2d"),
		new("craft", "staples/brown_barley_loaf", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_brown_barley_loaf"], ItemSeederOwnershipPolicy.StockAggregate, "b70256043fdbfb22d87630d0aa6721da9b25e39e972f43715ed6e0c6ecb60e33"),
		new("craft", "staples/cabbage_and_onion_stew", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_cabbage_and_onion_stew"], ItemSeederOwnershipPolicy.StockAggregate, "5f4f2d4bc4e6740c1d26cae2a9c9a2eb40adbafe4cca2266cc6a6138fb614031"),
		new("craft", "staples/coarse_maslin_loaf", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_coarse_maslin_loaf"], ItemSeederOwnershipPolicy.StockAggregate, "c7e444c1f2ba86c99cc50232339ed3695f3cb4f2f314c6aacdb63f59459c75de"),
		new("craft", "staples/roasted_carrots_with_herbs", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_roasted_carrots_with_herbs"], ItemSeederOwnershipPolicy.StockAggregate, "0373cf412e76097e3d8c95ce3f1d67f2e33fb5e4f80917bf3aa6038e145d41e1"),
		new("craft", "staples/saffron_chicken", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_saffron_chicken"], ItemSeederOwnershipPolicy.StockAggregate, "b18afb928ee365d572375e6c3e121f274df48eb6f7b5296f50e18029c4184dc1"),
		new("item", "adjacent_antiquity_bordered_wool_tunic", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "13e761854f9cfe13750fe9e36998d843038404659d8eb0cf125d7c5484c1d81a"),
		new("item", "adjacent_antiquity_narrow_linen_kilt", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "35e27ac803bc789bbd9b9951b4241e3288936bca9592322698315d7e6f08cbce"),
		new("item", "adjacent_antiquity_riding_tunic", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "36fa530bc5f3bd065bc7355da7459c27a11c02832ced3c6d381641861bd81967"),
		new("item", "antiquity_accessory_celtic_broad_baldric", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0161ea0c0144362ac7340cfc1be331cf8893a149fa0890ab16a499ba49867a1a"),
		new("item", "antiquity_accessory_common_long_sword_scabbard", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a3b7b813d58899230e07afe7ed6ba307a915a0a04350f195d0f2e2f7b1e764e"),
		new("item", "antiquity_accessory_etruscan_spear_sling", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "cbc6b5e3d22abf116dbf7eb7f2262ed38e3eabebadec870cda335a7c343ee8bc"),
		new("item", "antiquity_accessory_hellenic_bolt_quiver", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "96e61b187e64a7b212bf5431ad833c16cf49418eeff05becf5cde17f124ea1a4"),
		new("item", "antiquity_ammo_common_lead_sling_bullet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "21a3519efbbf91fe01e223b7d8db3be770e1499ab55a0f67124258de60025277"),
	];
}
