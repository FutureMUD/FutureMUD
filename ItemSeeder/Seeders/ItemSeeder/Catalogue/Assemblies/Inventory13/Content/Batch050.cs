// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory13Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch050() =>
	[
		new("item", "medieval_japanese_hakama", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b45ab7586d5c98977673afb5df3b99e1567b8ce49a1e8a2f2a723b28a9cb65a9"),
		new("item", "medieval_japanese_hemp_sandals", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "12e1613c7a985c26f280e0a85f999f83676a7a4039841bae5d6f598fd62be8df"),
		new("item", "medieval_jewellery_badge_niello_silver_badge", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a9bf0564acd100db25ad5526543d3ac8b16f8fdfa40b2f0b28d3cd764a853431"),
		new("item", "medieval_jewellery_common_rush_woven_finger_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1bcdc0dc444fa953bcd3a7de98ea11b941456fca52ea5397711bf19a29aaa850"),
		new("item", "medieval_jewellery_ear_pair_of_glass_ear_studs", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8dbfe333e992dd6a750d3d5a990ad04f74ddd5beb8e288b46ecd4bbf5e459092"),
		new("item", "medieval_jewellery_elite_gemstone_circlet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e62eff3b733de2dd383e77d2e8a57d3a4c34fd2301e9b40730703780d974707"),
		new("item", "medieval_jewellery_elite_ruby_coronet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e63e57c503d694844a0056f1f2fd3553b0bd377edc6f082d89d743f0efa80495"),
		new("item", "medieval_jewellery_garland_wilted_laurel_wreath", "medieval", ["medieval"], ["item:medieval_jewellery_garland_dried_laurel_wreath"], ItemSeederOwnershipPolicy.RequiredRelationship, "e55931acceb0b81842721e04471a908a02080dc6b8aa57207e545f704b56006a"),
		new("item", "medieval_jewellery_garland_wilted_marigold_garland", "medieval", ["medieval"], ["item:medieval_jewellery_garland_dried_marigold_garland"], ItemSeederOwnershipPolicy.RequiredRelationship, "725715b0eb9d30f50b924a33347a0e34d6634d8218334431dec9f9c1e986bdef"),
		new("item", "medieval_jewellery_head_bamboo_hairpin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4c4fce0c9a92357fa1c6bc3f4cc6b2e824094d438205f36386e8c9456570a383"),
		new("item", "medieval_jewellery_head_bronze_hairpin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fec72b14f98421bfcff9212880d60ef0ee86c23f0ab3b5a1212baefc2ad9e764"),
		new("item", "medieval_jewellery_head_gold_forehead_pendant", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9f95f2de9e5f7cb18610be52908d3a70bcfcee1d1ce37dff0690b7aef222fc31"),
		new("item", "medieval_jewellery_head_pearl_forehead_ornament", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c618e42778e1cfb1bc6dba8d7fae1583e3f7695ee7615ecdde7b64a140df599"),
		new("item", "medieval_jewellery_limb_bell_less_bronze_anklet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a97d16737c31707e0a69ffa3e7b35bc23ea110444a5615c8e774f155f84e5457"),
		new("item", "medieval_jewellery_limb_bronze_cuff_bracelet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f32972bf3d9de04ed67499ada7759a6f2a2ac1b0bf3252753a84a9e5dcc8dbb7"),
		new("item", "medieval_jewellery_limb_finish_silver_bracelet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a667daa8146e338ff00e9daa314c603c6c5acbf17f54aff652c92206a33176a"),
		new("item", "medieval_jewellery_limb_mother_of_pearl_bangle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3eb4e9cf4b9665c1843fd7bbc6836b753d27e5561089e2b87d71725fc2b5ff50"),
		new("item", "medieval_jewellery_neck_gilded_bronze_neck_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b635482adbf83b0af74a5ea71918800fe60105b4370672627caacedbc180316"),
		new("item", "medieval_jewellery_neck_horn_bead_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "95803e7a224f29fcf49894ef3dab8b37a201207522275766defe75252bbf9748"),
		new("item", "medieval_jewellery_neck_jade_pendant", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fc25270553cbb1f60fa2e623cfa9c787e387898d37e2aeaa9ab084919f4b5775"),
		new("item", "medieval_jewellery_neck_lapis_bead_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ac1b48bb5536b14b6fc6b6b16150af5be9610231134f186e0de089e8dd459dc"),
		new("item", "medieval_jewellery_neck_plain_bronze_chain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e67c65705f42b8feb41e18aa8b78b40b59f5890e9a75d89f2b1879f8acdf99e7"),
		new("item", "medieval_jewellery_ring_blackened_niello_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b965a5417e5cae31f72aee5ccd4d6b1b64b0e5d8f1863e6e6eda970997153c72"),
		new("item", "medieval_jewellery_ring_finish_silver_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3b6ac203ea2853ef89780974c6bec938186c8a5d4e18543707f6a159e13e46ea"),
		new("item", "medieval_jewish_wall_tablet_panel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "048412eb52cb11e14f76d0dc632b0eb3e4435abf4dea88d8241a43152475a822"),
		new("item", "medieval_latin_archbishop_pallium", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9debba69aadce7a39a3ff4f2a66e909fec2ec211950244fffb5c90b0dfbd405c"),
		new("item", "medieval_latin_processional_cope", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "67cdbfbae36f6d1e80c940073c81c7aacf30e0cfc07d6ffaa94debc96e712e35"),
		new("item", "medieval_latin_rope_cincture", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "622d13037e0cd9a8bb71f30ef339d52ca7543578c6c62da5768bca0e10c44ec7"),
		new("item", "medieval_light_islamicate_bronze_chain_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb8e4c65562ff69a71b0d86e0c1b2a1feea5b9804eb97e40e6f511bd47821587"),
		new("item", "medieval_light_lantern_carrying_hook", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "27044b0ed316576d6fda8ca072c849e08153b8be225ab850a5df86a39982f410"),
		new("item", "medieval_light_long_watch_candle", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1bd77ad8277d26dab3d006fdb269618f0f9dca0853d979abcd4ff7a284d4b6bf"),
		new("item", "medieval_light_mediterranean_bronze_hanging_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c48cc2352fa3adeb561b1761038c2fd33483d71765e78cb86d8a77f48d58c81"),
		new("item", "medieval_light_northern_iron_cresset_basket", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "56ef5a914a9f9dd704adf4b2a8d62b84187f5a79b28da85f8b9bf3865011a8a4"),
		new("item", "medieval_light_northern_pine_pitch_brand", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8f35366f51ea028fde87150f16adce949545a70414bab5cf53d124f063a61af4"),
		new("item", "medieval_light_south_asian_glass_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "625d6ff868868d5c84de9cfa0ad66a78d75346add54f6c6177e403f4a70c6e65"),
		new("item", "medieval_light_steppe_lamp_box", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e999110532ced7ba2f3bf1e234bb44c00f34e68e7a5bfb7ab03bf5503672935"),
		new("item", "medieval_locking_domestic_locking_footlocker", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "49f4dc9de77f233bba365ada2a60de6c297c135b6cac60fa700b07b6b722ebf3"),
		new("item", "medieval_locking_personal_keepsake_lockbox", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "63825db0eaab788411b0b44d00378e096a1773802077c1e9a423ba90ff97d5af"),
		new("item", "medieval_locking_trade_clerk_coin_lockbox", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b787e7352ae1dfbdfc4eba6e802027fb5ff128485ef86b1249dc500b47f7d9d"),
		new("item", "medieval_medical_aloe_burn_dressing", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6930ca6297d28c2aac565281eaee9f871a7cde25f1af44d1774932915b5719fb"),
	];
}
