// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory10Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch050() =>
	[
		new("item", "medieval_jewellery_limb_copper_anklet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "493cf7bf36e6541cf38b20aa99b7826c67592a2630a0ab510dbe51139be9d38e"),
		new("item", "medieval_jewellery_limb_leather_cord_bracelet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "353fce313881bb00445b042489df1a02fa227acbc177e2b6c8219fd2447d55f0"),
		new("item", "medieval_jewellery_limb_shell_set_toe_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f990359d1e6b0332ffda32ce4ec2524193b9d2a606fa56b0465260f9ca1b0b5d"),
		new("item", "medieval_jewellery_neck_bone_bead_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd537a5bc8a992de4e20bce18b0ffeba0dc19434bbfc7a514ec36318288ed57f"),
		new("item", "medieval_jewellery_neck_brass_merchant_chain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d40641caec2087428d36b0dff96d9a7abd1e96a913eca7fefd1a12068c1ec3e"),
		new("item", "medieval_jewellery_neck_quartz_bead_string", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5959f5f9d774262990673e0f04f2fe715ba1cc945a1e39cb34f9c46261240c9"),
		new("item", "medieval_jewellery_neck_silver_gilt_collar_chain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "547bfb35eafd5d99cf4703ffba69aa24ae2a4e92c0ec16c9b60fe06cc7e061bd"),
		new("item", "medieval_jewellery_neck_small_pendant_chain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1af4c4901614a393671a80e30ee312346716290b2b45e16f27ead018328bd8ca"),
		new("item", "medieval_jewellery_neck_turquoise_pendant", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0e8c38dcaccdce4764380844ea79af856970e308c8d4b44018eb2f2a97ee4181"),
		new("item", "medieval_jewellery_ring_onyx_silver_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c3485de61913cf7ab13f409688c01d10691bb56e296f01858dfe7db0bbb2360d"),
		new("item", "medieval_jewellery_ring_signet_of_silver_gilt", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fc9b735d1c02c41cf5e3baf605bc043a7f4ca13b48d5f1222fef2ad12c3ee308"),
		new("item", "medieval_jewellery_ring_small_gold_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f627debeba2f467f4669878adabf6315da7266ab51bbbe0753a9bbff0ddf60a1"),
		new("item", "medieval_jewellery_ring_stamped_brass_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d774489fe72355a3cc4a03452fc78445b351e4fb0a0285bc97ac2d84fb1a9b1"),
		new("item", "medieval_jewellery_waist_bronze_belt_ornament", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6bb72bd1ffc9be103d3aceaaffedcac98a1b5ec0c0de10f93afdaf02e7deaf34"),
		new("item", "medieval_jewellery_waist_bronze_waist_chain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0246ad3b40255c692c768f7f493a4d6b4fb8eee949518910ae0a956907a673b6"),
		new("item", "medieval_jewish_bronze_lampstand", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c44ae194dd4ce8699ee8f6c10d988396ded26db89a331c8c73aca655e36d9cdf"),
		new("item", "medieval_jewish_washing_ewer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bd7594b7da20b3cc4d5ce1a3feae1786620ad13fe1d7cf8010adcb358599e02"),
		new("item", "medieval_latin_black_cowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "71ee9b9bd4f26c31c7abde6b745fc3f1d6f9ff0f456d23e8ecb1ab8b5bba9988"),
		new("item", "medieval_latin_poor_clare_grey_habit", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8add51f67826d146e3c573b287af4dd801e55b6d2382332c7e6fd81add94ef58"),
		new("item", "medieval_latin_white_alb", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c4997fa981c128944424ce596142b1f754e606da191313d072ed2ee64ae660d"),
		new("item", "medieval_latin_white_carthusian_habit", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b6a0abd3726d742366c8f655b93af1f31bfa8fa97918459fdb00850f785ba396"),
		new("item", "medieval_leather_smith_apron", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "25139e46d505be00e8ad9555adf25e44b5989a63f60d2a23c437ba8995901923"),
		new("item", "medieval_leather_trader_belt", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "89662cd8536cb33a2ce9a03ed8c801544bc388a4d5a00e45ad6950b74108c003"),
		new("item", "medieval_light_double_wicked_candle", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4c297d1b6ae2e06bc7bcfac541117b2d2618c9ca4e62b5b2d880c644c5022519"),
		new("item", "medieval_light_hemp_rushlight", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb0b16658cb0d5767caca2d599d1917a78726212001ef07f2b07c3d8c8fa8f3d"),
		new("item", "medieval_light_mediterranean_ceramic_saucer_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3f2484733bd5f3fb2770289066ded33389c6e8b28c5542fa0ae8783aa6ac7bf8"),
		new("item", "medieval_light_oak_lamp_stand", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d13518464b0ac5cdab5f44f954d37201930c3ca702d3bf2577ceb0e8cf8f00f5"),
		new("item", "medieval_light_south_asian_bronze_wall_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f49c4d71a62d35776f10b84c4e9d9f11e58c4b713c0126aabc88e97dde4e8b7f"),
		new("item", "medieval_light_steppe_travel_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7d180fd45cfe82edf52654a64f24fcc03458289bca470439f86cb28b99a9d367"),
		new("item", "medieval_light_western_hall_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e14dd6d0db733e0914a22180c923ecc2c45f3866a771785761382f739e961514"),
		new("item", "medieval_linen_qamis", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7b8a429c4afe7f36641be9157b98846d50a8bc84359ec7af5a97284b1d2c1b2"),
		new("item", "medieval_locking_personal_ivory_inlaid_casket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d61ad454c81c824c5ca209725a4f72211ef8206888f1c20b903fa698dea62e56"),
		new("item", "medieval_locking_religious_donation_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a33b790c7b5d3549ae01b21d73d0436e4e1f2fc13ee41bb0c2651040f58d358e"),
		new("item", "medieval_medical_cautery_kit", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "620cda6f812cec229e6eb744eba2647ca65b19d0ccb9094aff4ab13ce1c315d5"),
		new("item", "medieval_medical_field_surgeon_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d8c55331e734eb65d4513c5dfbc62a8c30d883a508eda97ad096674837f6eb5"),
		new("item", "medieval_medical_wooden_peg_foot", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8fd961dea652eec5aa1437b390d85acc7705bbb1340eff6c8dee163bb5283a9d"),
		new("item", "medieval_military_broad_seax_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9ea87e85f0263ebea082261c91c52cc49540f8d2cfac451d6f90c3a298fa5d3b"),
		new("item", "medieval_military_bronze_fitted_sword_scabbard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe3862a110ef8ebf40f09c5a63fb26e594d14542a306134055a5a92a935b61d5"),
		new("item", "medieval_military_fine_greathelm", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eefb7955e2e83d29f4b8fac33ac51244b831afc1839c6923cbc5855159502814"),
		new("item", "medieval_military_fine_pointed_kite_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fdd646e69604150a9bd31efec5cacb3a606086ac7e0dac803bc21c67c1add8e2"),
	];
}
