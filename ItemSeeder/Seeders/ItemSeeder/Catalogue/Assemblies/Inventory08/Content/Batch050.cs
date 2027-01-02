// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory08Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch050() =>
	[
		new("item", "medieval_japanese_kariginu", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "75fa01346b613d94d3f53e266db2873228308ed7282caaa2ed69f039206aedd5"),
		new("item", "medieval_jewellery_brooch_little_copper_dress_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aabea27bcc2243796fd3705cfcbc6b737d6e982785a8798795401fa385a2cf26"),
		new("item", "medieval_jewellery_common_wooden_bead_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa6ecb62762957ca97fb00c672658da58fec6c3a2e712b00d330698c8d43f15e"),
		new("item", "medieval_jewellery_ear_pair_of_pearl_drop_earrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e2d93d882ec1c47adde7d290e33ccc9efbd00404abaceec37b3128e4894228e5"),
		new("item", "medieval_jewellery_ear_pair_of_silver_ear_studs", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "26c60caa53c2e2fa3b3a07682601b3979f5c2be13c154b8f6ecb1cabf57d5a0d"),
		new("item", "medieval_jewellery_ear_pair_of_silver_hoop_earrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca06267624e79a365a30bcb297ff51ff3670656e378c389d074eca269a44b73c"),
		new("item", "medieval_jewellery_ear_single_silver_earring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "39067c443fe1a85980d327cceb291b4ec4ec530a9db2f5977c4e8aa150327e59"),
		new("item", "medieval_jewellery_ear_small_gold_nose_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f83f69d67471301dc8fd4d39a0f78fa4499b55a5ee5834e4858ea91893e24e5e"),
		new("item", "medieval_jewellery_elite_noble_gold_waist_chain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b827d2f793a8b48f32450bb21cea0bb8e20ee3f2ec0275d43f1af24a53dd4e0c"),
		new("item", "medieval_jewellery_garland_dried_rose_chaplet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3b828d17878859dd6a41871dd6aef9e8a8177fec2c734ad7368b282dd869021d"),
		new("item", "medieval_jewellery_garland_fresh_blossom_anklet", "medieval", ["medieval"], ["item:medieval_jewellery_garland_wilted_blossom_anklet"], ItemSeederOwnershipPolicy.RequiredRelationship, "219e93c28f748fd1682d8174b39ddfaf7130504f532c164788b658af0171677c"),
		new("item", "medieval_jewellery_garland_fresh_violet_wrist_garland", "medieval", ["medieval"], ["item:medieval_jewellery_garland_wilted_violet_wrist_garland"], ItemSeederOwnershipPolicy.RequiredRelationship, "28441b251f0498bba2a16ff50ee8677cd6bc6af1bb983312b5a9aefb45b42093"),
		new("item", "medieval_jewellery_garland_wilted_lily_chaplet", "medieval", ["medieval"], ["item:medieval_jewellery_garland_dried_lily_chaplet"], ItemSeederOwnershipPolicy.RequiredRelationship, "41618af3841a5d58e350cef0eaccd20d33a709beee08b6d57d209d980db43377"),
		new("item", "medieval_jewellery_head_fresh_blossom_head_garland", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "71efdb01f54c9ebaba5cf0832d52741f0542665c5456d4c08a6695383109b850"),
		new("item", "medieval_jewellery_head_garnet_set_diadem", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bbe59d2dc2ecaa0d32dea5163af557cdba5c30c08716c70ee9b828410adadbc"),
		new("item", "medieval_jewellery_head_pair_of_gilt_temple_rings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ba902e92a66bcb026034ee631ae6cf0035d7d4ffb506c3e479b52df48c9c6f4a"),
		new("item", "medieval_jewellery_head_pearl_circlet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b01eb4ffb3e1fccef59a23b96fd88534da9a6e991fcf6a28b8e13e9fb3d171b"),
		new("item", "medieval_jewellery_limb_faience_bead_bracelet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bac949628f90b1425d34d2ea1fefad7d26c12a50948da8320b5f1e2a3ec7494f"),
		new("item", "medieval_jewellery_limb_motif_toe_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "26f8aa557b406edd242be74768e576c096b681900b4775bdae338f77acae3c46"),
		new("item", "medieval_jewellery_limb_plain_gold_bangle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5202371b117f9c3455c358775eeb9f8f0313409572b2da067e9ecb24b158c6d"),
		new("item", "medieval_jewellery_limb_red_coral_bangle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "284c8aa8027ff1bc3b324a081c3d4e499706360faefe19d19a80f17d3800ca89"),
		new("item", "medieval_jewellery_limb_tiny_pearl_toe_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "85d40e1a7d70b74cb09a2468ce7ba502fa03795fd35c6d6a80af11a51a8163b8"),
		new("item", "medieval_jewellery_pin_iron_dress_pin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0e81f1e2078f3f948e9920ec3e90351c1dc44cfcbd66c6db375d034704e1175"),
		new("item", "medieval_jewellery_ring_cowrie_shell_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bfd90fff0d223af08aba9865e016ec6deaff218ac925715a7b2a006317d8dd10"),
		new("item", "medieval_jewellery_ring_motif_bronze_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e1020429e1e3ad024d7203503bb9d2ab890d82a7377674cd882a8f5173c1aef8"),
		new("item", "medieval_jewellery_waist_bell_less_silver_girdle_chain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e869c9a5b6474e1d5830c2717a4af0bc62e76a55338c6c6a84a1c186161e4973"),
		new("item", "medieval_jewellery_waist_brass_belt_jewel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6dfb9b29e71d94658e5b3f76fda58496b193b8fa4207d379117252717f1e71ec"),
		new("item", "medieval_jewellery_waist_brass_merchant_waist_chain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "155223d48e7984e3652da829dd4fa6248e43ceeeeb7c4b849bc4e3ea02c11043"),
		new("item", "medieval_jewellery_waist_gold_waist_chain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "156b2b392d285a42bad2204f6f61dfaae853db70326bde3a1f11c93d622b9097"),
		new("item", "medieval_light_islamicate_courtyard_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7334ae93be953e2e12506e5f9926520d718de68e7b33885b2a83fa53fc855789"),
		new("item", "medieval_light_linen_wick_night_light", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2583b533151953d4413d4527e2436a6080befa3e29d13099b1c13391153c725f"),
		new("item", "medieval_light_linen_work_camisa", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c90819143e50b08994597ebbdd4d70e2f72e2813e7d4e38d02bcb840736f54fb"),
		new("item", "medieval_light_mediterranean_marble_lamp_stand", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ddd150130efbf2c67e1b9adffebdf7ca00682a86b7fd3e81ee67fba8a5c05639"),
		new("item", "medieval_light_mediterranean_olivewood_torch", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "28ba12c56f7f49a1efb8928938b66882f3373b21e48e90e5f5b6f0ecd2597beb"),
		new("item", "medieval_light_northern_birch_splint_torch", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dbe5b8854060303db1ac87a2d9f49ffef7dc71f7b3e66ff18cef4299b7680ae5"),
		new("item", "medieval_light_northern_long_hemp_rushlight", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc9a9151d32c38b53200bf2f38f01be5ec9fd5933b285fec220724e60be89c88"),
		new("item", "medieval_light_thick_household_candle", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7a33f77c6f7f826f2fc71e7ecdcf5f5b9ed07ccc3ca6fcd963e4a6219cc24fcd"),
		new("item", "medieval_locking_domestic_heavy_safe_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d3b49d1c5fa7bceade363e59e107715b3e00f1606fc27214cb38bcb232c03b00"),
		new("item", "medieval_locking_personal_jewel_casket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e73b736ef6c9653daefa00ba42cef51fcca9b5495f12a00e6933677e526efd96"),
		new("item", "medieval_locking_trade_guild_strong_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "09e7a822c9d1f5431a6b3aabe5b633f9182040957611a829e57be2113099b4d0"),
	];
}
