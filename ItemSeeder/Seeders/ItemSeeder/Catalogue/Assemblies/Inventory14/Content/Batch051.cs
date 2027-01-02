// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory14Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch051() =>
	[
		new("item", "medieval_jewellery_brooch_inlay_gold_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "70882788a51e6c01971131549e19290818e37e95944a5159526756ff51f655aa"),
		new("item", "medieval_jewellery_brooch_mother_of_pearl_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f5ef0fc1008adcec1fc434babb697bf939c62333657814755b5d552c41a00a3d"),
		new("item", "medieval_jewellery_common_small_wooden_child_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5074a3fed8fe56365c4b64bc5dbba9356797e70ff32aa678af36768f474b1286"),
		new("item", "medieval_jewellery_ear_pair_of_gilded_bronze_earrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "00bb5ac8df7fd357f4277d4d25feb57e51dc7f84fd1ee8c5e02baf3ea0b77900"),
		new("item", "medieval_jewellery_ear_pair_of_lapis_bead_earrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4f1f607b9513ccf993817e945b23a30ea9376e5df659892dd5d17f9c3d9add62"),
		new("item", "medieval_jewellery_elite_great_pearl_court_chain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e206a7b7a9fa08413b955ad4f7ea87f231e53817d2829a55f994fd046d1defa1"),
		new("item", "medieval_jewellery_elite_heavy_silver_torc", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d3f01720b4798e0f982c06cd1889b77d18a2ee1202f950d145a22965a8628ebe"),
		new("item", "medieval_jewellery_garland_dried_daisy_head_garland", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a381f491d55e0eb85d54c3b7fd28e597d100777789ae87879f26c6868c0a3ca6"),
		new("item", "medieval_jewellery_garland_fresh_flower_neck_garland", "medieval", ["medieval"], ["item:medieval_jewellery_garland_wilted_flower_neck_garland"], ItemSeederOwnershipPolicy.RequiredRelationship, "f68418cc04a5fe8ed4d5ae4cd01a04ad276c5305914ec208c0d4d5831be6c053"),
		new("item", "medieval_jewellery_garland_fresh_lotus_garland", "medieval", ["medieval"], ["item:medieval_jewellery_garland_wilted_lotus_garland"], ItemSeederOwnershipPolicy.RequiredRelationship, "8eeb35312c4ffb14ba712a9da4722902a66f176771a49ef26744cb77d846a20e"),
		new("item", "medieval_jewellery_head_ivy_head_wreath", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c55c1a2f351b5e3bf6f8ac97de048684af376c2ae2b45159d33500eb4e767d5d"),
		new("item", "medieval_jewellery_limb_gilded_copper_bangle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e31cc2faf81be9d305b01dc8bc5aa075b4b73113b205190cf0508ab1f14467c"),
		new("item", "medieval_jewellery_neck_coral_choker", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4cbb320423e54eca11ecb0bdd752020288845c740ca3fb6ea09774980e4c27aa"),
		new("item", "medieval_jewellery_neck_gold_pendant_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "08f3e24b5d2ce0447ae63b35c9c45da22ee6616353aaa318af1ec186a89a4b68"),
		new("item", "medieval_jewellery_neck_jade_bead_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "547d565b2f9fce4757506861c888a9f0f48ae9d9e61c9a0bc7508ca12cb5bfc9"),
		new("item", "medieval_jewellery_neck_leather_token_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c1ea65b35ab7eb0985ad9b9ce2e589c24e2e0e92b28ee3a8edcafd60e3c8e457"),
		new("item", "medieval_jewellery_neck_red_silk_choker", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "33cc6f74161e5a0e2b20ecba6d81c5081d397d1352835128cb40fb292fc23392"),
		new("item", "medieval_jewellery_pin_finish_bronze_pin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a9f2eb7c25ab554cbf83776a93ae750afd52787eac05b5c3bcdc5f1938564aa4"),
		new("item", "medieval_jewellery_pin_gold_headed_pin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "85a27b7a5d52cebbbfe9f71384e3d2a40168787a3ad743384b991115a4bf5b89"),
		new("item", "medieval_jewellery_ring_carved_bone_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7eec7c6ae3782b43484ba1cf203a9fbbd46988c70f37786809e2fcebe69d6d2c"),
		new("item", "medieval_jewellery_ring_plain_pewter_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6ddd64fd20d8a48822abc1d7b99638cf188368a2d008c7b8e29257cb62d97713"),
		new("item", "medieval_jewish_synagogue_bench", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e5a5442affeaf918e591670a16f7b0311a8281d520a8d6cf2380feb3cdd8e10"),
		new("item", "medieval_latin_stole", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "edc0984ec24435ca7ab99adfdbecdc4eb63b5383104a76f7548e6238e8ef3fce"),
		new("item", "medieval_leather_winter_mittens", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9136bce6c1353c508ddcfc9d886e82c1fd404f4e844d9e0cf3bbd817abd4785d"),
		new("item", "medieval_light_glazed_ceramic_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "04b19b098abf2a1ee8b06ebb1098748ee638a52586e331130af996d7fc795d7d"),
		new("item", "medieval_light_hall_hanging_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "97aee678b497526fb0790aa3d313dace4f2c9d3a38d2cc2a5b3364bef7199d19"),
		new("item", "medieval_light_northern_oak_hearth_lamp_stand", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "98118d231afed9edf015242092f3f160a82d949ff7d4e823d41d12ff8b622921"),
		new("item", "medieval_light_two_spout_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "04d3f218cefde1f5862b98d738b235ce65b6d7323ee888b76c2de28514e525cf"),
		new("item", "medieval_lined_leather_boots", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "76a2fc664d06ed6b50c9681d1c47615e1f76b85c6374536398bc443d7961e97d"),
		new("item", "medieval_linen_market_veil", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8069030386d05f5c0558409c728ab49c2f3cf4c859a562bf44f4240a9ac8292a"),
		new("item", "medieval_linen_shop_turban", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8cccc299e171436fd4be7d4b7f17e8bf5563fb3f97cd06ea45d8eb221e933725"),
		new("item", "medieval_locking_domestic_heirloom_coffer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ece0c816ddceb2f0ed03cb11dc9543beedab9750802bb74688eee4cc1ed0c2e0"),
		new("item", "medieval_locking_domestic_wall_niche_lockbox", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "448bd48e147f0a5e5352aa67f851dff4a2ec1efc5f98fb361ef651afc530bca7"),
		new("item", "medieval_locking_trade_money_changer_cash_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "629b288153af4ddcebb19ba8576f395c010eb13304d475e67a7f56b020e38a8a"),
		new("item", "medieval_locking_trade_toll_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a608282c38fca67b14cde612e1f7cda7a1df501ac0dc0723b5a541424e9328e2"),
		new("item", "medieval_medical_honeyed_poultice_cloth_stock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e4d100ac8eaa47287ac9af030d2c7a02764558992cda54e2792440fedf8ede67"),
		new("item", "medieval_medical_horn_dosing_spoon", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b58651ea849afae2328de3b6ee27c6d37ff37d7ff7816984a42aa16c064091c1"),
		new("item", "medieval_medical_plain_tending_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dc53c0b96b6bb9d42901a5e004b9f29ee68e2841388fea4ec88adf603592bd0b"),
		new("item", "medieval_medical_wool_pressure_compress", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "88a858fa9c5a6dc0f4a100416fe801c35e93fe6c61fd75bac8f9a7d204383e83"),
		new("item", "medieval_merchants_wool_hood", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eec7580a21bbc14ec947d0cb60f457aee8411e5ffe64912245349770865be180"),
	];
}
