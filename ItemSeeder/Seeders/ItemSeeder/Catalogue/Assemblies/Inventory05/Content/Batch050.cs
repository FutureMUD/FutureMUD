// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory05Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch050() =>
	[
		new("item", "medieval_medical_cautery_dressing_pad", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b9a9d7e501be722004899f847da87ea63179b88e9e45f6eb6c0b12c143f1a79"),
		new("item", "medieval_medical_fine_suturing_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "928871cfb5640c26a301b49389b9b95bf3223711686f0d81a6295e0e72805eda"),
		new("item", "medieval_medical_narrow_linen_bandage_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8a748c713fea8061b55a186a89d34fa50061b6df4642bdfa7391e4ab20ffdfa5"),
		new("item", "medieval_medical_padded_willow_splints", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "10387c7afc156880994fe4672844a0f3639ae6fc0479f314b56fc6040fab7c54"),
		new("item", "medieval_medical_wounded_harness", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "77866533cd803ab77e5c529cbd35b23a1d95ff32f198a900a7146f98309f1fc7"),
		new("item", "medieval_military_archers_utility_belt", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ba146b3ee73d86b2a26635712f7531ebf54d461d63e2322f97b2d9866257f95"),
		new("item", "medieval_military_balanced_arming_sword", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "412b3cf24bfc6e8a5d394e14c054059a088c9a0b2038556eb8961a05fa6fc862"),
		new("item", "medieval_military_bronze_headed_mace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4cee527b191fe7be6153faa8161ad521db91194397618419906c3b22e43ee5bc"),
		new("item", "medieval_military_campaign_pavise", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7e124d904da36a55a3fcdab122d7ae35a93595054b765df84a2d787cccac942"),
		new("item", "medieval_military_crossbow_carrying_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3fdcdd1a5a08183fd5f3fef7d6a4e74b5bd5ba005d4776942838488a983b1ca0"),
		new("item", "medieval_military_early_metal_couters", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "902b46b7b9d63b1b5b6b21bd3cbab8f30db368b4ceb11e9b2e6b1cddaa0a4956"),
		new("item", "medieval_military_fine_balanced_javelin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "90fbf24904ac000aba1326e2e58a467dda9dff10695f8f2ac0dff26842136c62"),
		new("item", "medieval_military_fine_display_armour_stand", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "93240e7120f80bc32e9802c61f59adcc24aa87d7bd75f81d8712bb87558742a2"),
		new("item", "medieval_military_fine_leather_adarga", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "76bdb7018aa8609a6763cdc526777fb812ad6bb65d00bcf5cd2a42711ae68d69"),
		new("item", "medieval_military_fine_long_war_axe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "97a092564261b564ae39e5212dddb03fd2302e58a2332915acd0245b998c580f"),
		new("item", "medieval_military_hardwood_cudgel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "85018b3d2e5de097305280f6623349ca156f5d7b8eb7af8610f952100a738cc9"),
		new("item", "medieval_military_hooked_polearm", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "71a584f3e9902ef8fbe2fffcf633895bc218ad2403e5db16a748acd813720b11"),
		new("item", "medieval_military_iron_rimmed_tower_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "14d62c507aff22e3b4327219596da69d5ab4824737047e8229f0b545ab27841e"),
		new("item", "medieval_military_kite_shield_cover", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "67b86093a75f3b7ea16d090d68c106b9dfaa7a4f4c9474e47e9d9fd1607c7a99"),
		new("item", "medieval_military_leather_faced_targe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c7f0e395f619bbdaea28cf5a4b795bef2016e288a1699624b69e3b11db568217"),
		new("item", "medieval_military_linen_armour_cover", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "49d119e2bbb121dc8ce3e85c05fdaa84182cac54bc4deb30c070a0a7f613b7c0"),
		new("item", "medieval_military_mail_coif", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f9ac874e034b79672c961d2613cea3c57b058416a82fe17ecc39fad5124938af"),
		new("item", "medieval_military_mail_pixane", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3146fbd7e12ae126cdfefc48b042fc8ae93a34ebb284d15034e745b883dc19ac"),
		new("item", "medieval_military_plain_fighting_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "984fdc42489bc6ef21ea60e4710ddc21220e0eecac9d92e20b4faa8d47be987e"),
		new("item", "medieval_military_rough_javelin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb7fdcdf790edb745252524b0bdbdbbafd8909c7f8e494cf603e5ab88d5c50f4"),
		new("item", "medieval_military_rugged_hide_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "93fb4f91873ef98bf493576125d520b5e50cb46375417fb9797fd66d7d392c63"),
		new("item", "medieval_military_sturdy_armour_tree", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "976a4b55159be649b7b5f89174b43725a4c9d3d02b8b843c30305972c1be1f27"),
		new("item", "medieval_military_training_flail", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a42469a599f4623eb9350a725d330458ef87bf207cadd711c657c925e603c8f6"),
		new("item", "medieval_military_wooden_practice_dagger", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6011c70a7aab7f0fbedfd555f03da4055d16ec5175aeb04cd87b828581fc845d"),
		new("item", "medieval_military_worn_short_sword", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd6a90cf9750b6c7d05f7fcb381328d10d2f0e764c6cf640dcee2d079782dc2e"),
		new("item", "medieval_military_worn_throwing_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b1b0f91d706139fe7312f3b6522c4acc1bbb9bb4b3dc0a39e12db61739a8def"),
		new("item", "medieval_northern_shrine_bench", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bd47116e25b7641bbf23b2acdeb78413757da0fcddfeeacd2874f9bb48d1122"),
		new("item", "medieval_oiled_linen_rain_cape", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b06046b087885b21fed5647986f4649f750a701c2edd8e247d66f8a174fa254"),
		new("item", "medieval_plain_leather_sandals", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4e101c042f627d00d925e8adf2d77ffaaece478a1b6a0e29b6795660510ff56d"),
		new("item", "medieval_regional_carolingian_banded_beech_goods_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ecd08de606dad679ba1d735342ee76827cf2c2f56a396ce962008582b4128085"),
		new("item", "medieval_regional_steppe_felt_wrapped_cargo_bundle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "65db61bf0475f877490c7ff76a7681a989c80b65be73dff50dbd598ce01f918a"),
		new("item", "medieval_religious_angled_scripture_lectern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "efbceeda3e0ba453c204949aa35b93cf3c3c919928d1c689894363f4cfc88908"),
		new("item", "medieval_religious_glass_relic_case", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6dada94b459f5a5824600040af4e880e8b8229d76cc08eb77e67bb7e933a3781"),
		new("item", "medieval_religious_hanging_censer", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b0ac45b7e2d1eeb46a9a5222d5d53e5106cc334d34d51870ad9c49221ac4f93"),
		new("item", "medieval_religious_open_devotional_shelves", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8cc7814ce718b42cb759d124eafe223760ec67a8a3dd7bafb511de70587dbb5"),
	];
}
