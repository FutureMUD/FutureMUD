// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory05Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch049() =>
	[
		new("item", "medieval_jewellery_brooch_small_pewter_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca1f1fcfacf2d012574898dbf0204961d32c8f97fe4adc9cf179bd380832aae8"),
		new("item", "medieval_jewellery_ear_pair_of_bronze_hoop_earrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4c07033c559f548a22decd1df51366cb3b5067045ae2e0e3750a5caa4bbddb6a"),
		new("item", "medieval_jewellery_ear_pair_of_coral_drop_earrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "739a6556cf77c44e16287556ab80e835dd1466c25863c9465c1c2b6ec434d376"),
		new("item", "medieval_jewellery_ear_pair_of_silver_wire_earrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "72f2a479659e4bc18dd45cf11cb00686b71e5c4d55053ef9783ea345e96bfc38"),
		new("item", "medieval_jewellery_ear_single_bronze_earring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf94143dafab76a1bca1936e57412d2edb9b5617649b6e912fac84aeaab83bdc"),
		new("item", "medieval_jewellery_garland_wilted_daisy_head_garland", "medieval", ["medieval"], ["item:medieval_jewellery_garland_dried_daisy_head_garland"], ItemSeederOwnershipPolicy.RequiredRelationship, "362dee97cf0cf21fcd018c90b60dfc1213985bf9404c154b609bdac6905c8b3f"),
		new("item", "medieval_jewellery_garland_wilted_jasmine_garland", "medieval", ["medieval"], ["item:medieval_jewellery_garland_dried_jasmine_garland"], ItemSeederOwnershipPolicy.RequiredRelationship, "12798109f57731cf93989ec6a764625e0a7792a48c03bb3ec601f0139d790633"),
		new("item", "medieval_jewellery_head_silk_ribbon_chaplet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a4ec2219acf80d1c277efa38c94d242041ab71718c8f67dd114cfc4da88ead4"),
		new("item", "medieval_jewellery_limb_conch_shell_bangle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "969b07c9b132f7fd19bf6303290009b388df380efc7de34cac8e2208e8ad5b56"),
		new("item", "medieval_jewellery_limb_gold_armlet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7e2639076320c1efabd54961045d58cfe7acb551a90ededc794f54f25261fb1d"),
		new("item", "medieval_jewellery_limb_paired_silver_anklet_set", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "54a61a3f90ec21ed271d869c410afbeead8560be20b37ae27c5a6c244e346d33"),
		new("item", "medieval_jewellery_limb_shell_bead_bracelet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3000169d37dec442d7705c1db6d391f9d0613dd64e4be023cac4265784987624"),
		new("item", "medieval_jewellery_limb_silver_gilt_bangle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "857d38b25fa1026cd0398eeb92096320ce1d17a88bfc8cc2849976704a2e140b"),
		new("item", "medieval_jewellery_neck_amber_ended_silver_torc", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "28adc15087f168b45adda622218b6f656afb3a5a520182261b29227bd8f4be43"),
		new("item", "medieval_jewellery_neck_coral_bead_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "caf054f49955509dcf0f8cc9681fc6da5a7684bade023eebe58d12091883c2b3"),
		new("item", "medieval_jewellery_neck_iron_neck_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd28cce940e3cdc407ba640c1db77e224c92cb633f9ff019f7d2cce0f46009a9"),
		new("item", "medieval_jewellery_neck_mother_of_pearl_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb98164ae6b69cfc00a6b37a8f470750c8815ad7a9aebdbc77c12557545b2a2e"),
		new("item", "medieval_jewellery_neck_narrow_silver_chain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "46420d7eb9df3c90f88ec6a7ff7352d47cb4634a897a2aba09c015e9831b1a0e"),
		new("item", "medieval_jewellery_neck_pearl_court_choker", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6e65bc939c80796ab38d0ae8d7868b242b8c5ed27bea9cf48f595b214125a55b"),
		new("item", "medieval_jewellery_neck_plain_copper_torc", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7000cbe69149c9e86f83a8c2d539ea2cba22df43028d14ecb30af7f4f29470e2"),
		new("item", "medieval_jewellery_neck_silk_cord_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "db327c5987f02db5f4e9fdc7e029927d9493daeb0bfdf04379d00a6f66634e06"),
		new("item", "medieval_jewellery_ring_brass_twist_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e7c393e3937b8eaf5d3d8b4858fa06cf481bf6ea05eb24d8aa90f61b3277bea9"),
		new("item", "medieval_jewellery_ring_carnelisilver_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d74f888bb0b155279653299d00cbf99c48e7b13eab2fbb01d8f74f4009b7bf5f"),
		new("item", "medieval_jewellery_waist_coral_girdle_ornament", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "56d34f06881abcc074e669f224ed63f25e38f10ef257a39f3e14c0ab483c24aa"),
		new("item", "medieval_jewellery_waist_set_of_silver_belt_plaques", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f9383a820016e5acfa50e5d45c7af90fc1be8209f4562a45213fb9391aa6b03f"),
		new("item", "medieval_jewish_scroll_cabinet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c1e557334207321a35c145b2c04c6212fa336c1a1333fe74b3ac3ca07d247ea3"),
		new("item", "medieval_kitchen_sleeve_ties", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "50c1c47ae03fa37103b6f8f3a6e732cbf46f00b687ac6a35e3748df601af703d"),
		new("item", "medieval_light_east_asian_bamboo_hand_torch", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b10b175f6787c020e98d97dbfafdf2869fe98a6d1ff7f5f43690504f12ac6e05"),
		new("item", "medieval_light_iron_torch_bracket", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa7679ef0d278ac3bedb36f31365f6a7d3c2c447f15cb04654cf9cd6809c284b"),
		new("item", "medieval_light_islamicate_glazed_oil_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3cf37e0e4f6553b9c74f5a2dff0d7a2687a1e2cc8caf80f43d9c8c5fb0d69d73"),
		new("item", "medieval_light_islamicate_pierced_brass_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "863dfe35dc379da387fc43ad628572bca8d4d60ad60c7b908e71c459fe15c0fb"),
		new("item", "medieval_light_lamp_mending_tray", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0847c27874a08eee3e0d231143c99c2aba8dc37a420800bd02c24c278d9ffe8b"),
		new("item", "medieval_light_stable_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ddde3d978f6eb4cc1661c198a52dee8c45fabdd06661c2ff3f09db3c72a10744"),
		new("item", "medieval_light_walnut_candle_stand", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bedc658570e7737fc0fe44c87ca85f7b5ee6dc477244a18bccaa0add31ea346d"),
		new("item", "medieval_light_willow_yard_torch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3cdc0ef1e40c5f5b4fa2415b2adce13cf32ec7bcab3d51fbdbf11c916760e11a"),
		new("item", "medieval_light_wrought_iron_wall_sconce", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe47b903decc2b3aa2d353e10274d9166c60bc1f9770ab81760a0b5ae5a40ee1"),
		new("item", "medieval_locking_jewish_tzedakah_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d063d1a247a0b39056c05a2150ae23f42c0b066a4ca66f5154e8ee01b1b1cbfb"),
		new("item", "medieval_locking_religious_alms_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "78f93b889b7372187919a787f49d65c3b9c5a2b7bc8bfa6e3a05be20a3a20c34"),
		new("item", "medieval_maforion", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae611f94ac609e2c0e9eb458aa7f53b594d50ed67863958263a2d2dbde31ec42"),
		new("item", "medieval_medical_bone_suture_needle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce9fd42a6e1835724b2a4ec8b9e6420bf54b9061b5ddbf082ce05ad74e7fe553"),
	];
}
