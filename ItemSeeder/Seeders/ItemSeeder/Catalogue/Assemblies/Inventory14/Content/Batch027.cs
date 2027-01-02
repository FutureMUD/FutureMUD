// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory14Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch027() =>
	[
		new("craft", "Writing and Administration/make soot-black ink cake", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_soot_ink_cake"], ItemSeederOwnershipPolicy.StockAggregate, "3f3641ac3a1e96bb56978c0e7f0b890b3a0290ee40cf90d3ae2d54aa35abd1c1"),
		new("craft", "Writing and Administration/make sutra printing block", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_sutra_printing_block"], ItemSeederOwnershipPolicy.StockAggregate, "462dbe4aed9906e4021f8a1e63bf876030d4c96cc48d3bc96a858758228ba461"),
		new("craft", "Writing and Administration/make watermark wire", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_watermark_wire"], ItemSeederOwnershipPolicy.StockAggregate, "65d0fbcc263688714c985e163e5fcad8e0484b4a522a5684ea441500ba8cae42"),
		new("craft", "Writing and administration/bind chestnut cacao-sample portable writing box", "crafts", ["renaissance"], ["item:renaissance_container_iba_personal_portable_writing_box_03"], ItemSeederOwnershipPolicy.StockAggregate, "023b540e5227d90ba6194fea3b12c298fafaa66b43e4bc55d9e4c4ff66eb5621"),
		new("craft", "Writing and administration/bind round-fronted woven-panel wood writing table", "crafts", ["renaissance"], ["item:renaissance_furniture_and_writing_table_03"], ItemSeederOwnershipPolicy.StockAggregate, "2e54fb08b6af0316d805de2a9a3a684e88d6752cc53a5905dbb7b8ba7ee46d1d"),
		new("craft", "Writing and administration/bind slender iron-bound oak writing desk", "crafts", ["renaissance"], ["item:renaissance_furniture_eon_writing_desk_04"], ItemSeederOwnershipPolicy.StockAggregate, "718502203b61a2ca6f993c094b3ba57a86111e19b2569ee4047eeabec88bdd1b"),
		new("craft", "household/medieval_heat_iron_ember_pan", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_iron_ember_pan"], ItemSeederOwnershipPolicy.StockAggregate, "185678086013c67897c2a709f3be1e03df22a11d2993f1a792b8dc5177ab37ad"),
		new("craft", "household/preindustrial_household_linen_towel", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_linen_towel"], ItemSeederOwnershipPolicy.StockAggregate, "258f56007eb0006a3af0812904ef56129408393d6b28c537839f9047d3979403"),
		new("craft", "household/preindustrial_kitchen_chopping_board", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_kitchen_chopping_board"], ItemSeederOwnershipPolicy.StockAggregate, "1aa937f33847ead80e6bf8246059e9dac64f3bf90b51199dfde13c9d5b913f12"),
		new("craft", "household/preindustrial_kitchen_rolling_pin", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_kitchen_rolling_pin"], ItemSeederOwnershipPolicy.StockAggregate, "f339ce55c92e9e1c236315530da6db64e2e039fc2b2fa3dd695e512749b58e3a"),
		new("craft", "household/preindustrial_latin_book_of_hours", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_book_of_hours"], ItemSeederOwnershipPolicy.StockAggregate, "1d951daf57ab8f528db23316c9cc5634173c58178f53ff880207a5493c611c76"),
		new("craft", "household/preindustrial_latin_missal", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_missal"], ItemSeederOwnershipPolicy.StockAggregate, "eebcf4e8e75ee38dcf9c70972114dd6b31a253d79dd2628af2af9dfeefff4a1b"),
		new("craft", "maintenance/saw", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a49747a8862f3e18b155d5d05aff65658e1f0e92adcd8b7e5767ac6f7ee196f2"),
		new("craft", "staples/boiled_chard_with_garlic", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_boiled_chard_with_garlic"], ItemSeederOwnershipPolicy.StockAggregate, "cff613ad8180e0c3aaf82fe2dda6006db173bc56d27c7c8359b74e19a9f4b171"),
		new("item", "adjacent_antiquity_felt_boot_liners", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1c48a0e14c4fb5c79f7ff1d3a2fa7a48400210e5cf0490b9b09f2ae074ca6bdd"),
		new("item", "adjacent_antiquity_fine_curved_tebenna", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2942102bcec37da4fbd3de7a3b63ee6e811e784a961191660f29bcab9d486996"),
		new("item", "adjacent_antiquity_rectangular_shoulder_cloak", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "73ace2c922d3b8dcd5550bae08c4e128ee9326b96e3eccc58c957ddcb9a4fd12"),
		new("item", "adjacent_antiquity_short_sleeved_linen_tunic", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "90b9b90eec5fa9ffe437b0473a6289acdd5491bbdb99bab2cba530662ca8842f"),
		new("item", "adjacent_antiquity_soft_riding_boots", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "39150ac87212fd7e5424319e94dd082fb02a7cc21cfee50116d99c564abe9fcb"),
		new("item", "adjacent_antiquity_wool_neck_wrap", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "14eb91ae0988b02276874f963867e0e04b32de610dce4ab973d64274adfe1afa"),
		new("item", "antiquity_accessory_kushite_tall_arrow_quiver", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7a2fd7ffbebc199260c1a6f6813945d974ed7e7924bdf165e00b5ba39fb02796"),
		new("item", "antiquity_accessory_persian_arrow_pouch", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa2d0f9d1fd8db709e460e11fe982542e552204350081f64c19948e7418efb50"),
		new("item", "antiquity_accessory_persian_bowcase_strap", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e70b60e734172850736998a8bc629f1cc3318b404930bd54587474be56af8d9d"),
		new("item", "antiquity_ammo_egyptian_reed_arrow", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "776d71fe22098611ce0198ffa836413f67d6f1cb070cd9167c0c9728ca3d39c9"),
		new("item", "antiquity_ammo_kushite_barbed_arrow", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5471840a8aed2c7804b96cec52cbf9f9b13a64ce342de4ef2a9afbfbebccb05a"),
		new("item", "antiquity_anatolian_bronze_chest_cuirass", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "429ea0d88300d414211ba64f48a5df50cb05ec28a514a0acc51f23ce4a5ced7c"),
		new("item", "antiquity_ankle_leather_boots", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca0a136d44ed9933e8ae830f79633afe48a0ece06d44693b0cb9814b813587a2"),
		new("item", "antiquity_bronze_buckled_leather_belt", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c8ac1fc6888e2ce616d8e253cdbd503761c1a894dd78ad0c33985313895731c0"),
		new("item", "antiquity_bronze_footed_table", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c6ecff5c07d9bbafb1c3d368b7104e0ef09e4227c8204f412f9c0efb9a22fbe"),
		new("item", "antiquity_bronze_shrine_latch", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c96c4f0ceac297f4705894cdf8ecd0c27025d092cf0f52b15e958e0c9a789cff"),
		new("item", "antiquity_bung_borer", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "22faff79b77ec12ad7679eea2d6a9350af9bccd30f455838d88de52b8a5d1d52"),
		new("item", "antiquity_camel_cargo_saddle", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f2c6e92dc29fec89bd5e4ede6d094467d836b171f0c0c9d684be85027d0032d5"),
		new("item", "antiquity_carved_prosthetic_hand", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "35a95401fa7e7308580a9310a74b7be85e1a832d7413ec1bce255bd36d2a0ca8"),
		new("item", "antiquity_chariot_harness", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "45d8f8a4ac0f95d960657bc8811d4cfda3092c77c73a93d026fddd9b7a69c42e"),
		new("item", "antiquity_coopers_croze", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3e3304adb610b0c0b38ffdb0dc87694d37d96576efc7844fcc42471985c7ad3a"),
		new("item", "antiquity_ebony_inlaid_casket", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1ea77a06183a956b674b6e49a85a71317596d0428466bfe07c7f4ded3b6f76f3"),
		new("item", "antiquity_fine_banded_wool_tunic", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6cd1638d86122e8e246ce2dbd913edcb2a1c2d9db836bf19d62650095b02e4e"),
		new("item", "antiquity_fine_leather_sandals", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "54ab047a2dabe37e52c423b295fe0416511753f7c66c153dff0c67a2a9eb4e14"),
		new("item", "antiquity_fine_linen_chiton", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4c5502c365776daff369bd6fa9f8dc5db8256d2a1e76d557c2eb48e3c02e2f49"),
		new("item", "antiquity_flat_wooden_carrying_tray", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1d66dd86b7bc93c7e36ffbc40046ff9bcc8d6ac733eab2ed7ce768becc8170bc"),
	];
}
