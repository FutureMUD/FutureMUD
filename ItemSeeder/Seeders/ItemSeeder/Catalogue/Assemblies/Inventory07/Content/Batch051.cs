// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory07Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch051() =>
	[
		new("item", "medieval_jewellery_ring_heavy_gold_thumb_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d070ea9db9f06e9b60614fc560e54115051f2818f605749553d2ea08d59540a8"),
		new("item", "medieval_jewellery_ring_moonstone_gold_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "149195b0108abc48cd200178d89c97770325b116a635b4d4b7e9434a40680329"),
		new("item", "medieval_jewellery_waist_motif_girdle_ornament", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "51425de9e9623d9db9795d22359d2465bdb69b9fab9ded432b2e009f7bde504d"),
		new("item", "medieval_jewellery_waist_silver_waist_chain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1182d93a44741750fb57a54c0ace05e5d46000845ed771e5bce31b4d00e0068c"),
		new("item", "medieval_jewish_memorial_candle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "849d4df83403282a7441c5e30fcdecda7b10259d205cf931b802286acba3a0cc"),
		new("item", "medieval_latin_black_over_scapular", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ab5ce7163eeb57515b5390b2b7cafba628c825015d9f67290a51440d54ce8cbc"),
		new("item", "medieval_latin_brown_friar_habit", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2715f52d4f2930b30bf499de762fd05d36307f8e8dd6bc5208961a49ba9e2aa2"),
		new("item", "medieval_latin_linen_cincture", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e3c9374ce9bec212475fd7186fe7024ca0096fad3887fa49ddfa0a915b27fe7d"),
		new("item", "medieval_latin_maniple", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ed9ddbeb3bb5eb2a8b11e7c3119eae2d86eb854b2607152db9ec26714447ee9"),
		new("item", "medieval_light_brass_wall_sconce", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3b915f88869acb8a293955bf3ac013f091a35da6d517aed3df267638c78648ed"),
		new("item", "medieval_light_cedar_resin_torch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d51b6251d09d9832d480126ca1bad4812a857908c3c822f01a105cd741b6157c"),
		new("item", "medieval_light_covered_boat_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e2e9744604cbb140a66445d3fd42354f512d8acf2069b0d7f07b7a4bd8ea628"),
		new("item", "medieval_light_desk_lantern", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c8fc9f3dc6c443240d88c280c60b44b5c2eeb0c87d1835f081a60f216f8111a5"),
		new("item", "medieval_light_earthenware_wick_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b4f505d7dc4e3a0f9b7d2e5f18bbaee5fef52e4af684aecf5a4829914a3c73c9"),
		new("item", "medieval_light_pine_lantern_pole", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "54846980302159a688c41d2f63d8d7184da9196863711ee10034c7a045a84680"),
		new("item", "medieval_light_pine_spill_taper", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "81d50a662bc39ed0124476f99ad84005967ec02629ccf0d44f7fc7af27a00548"),
		new("item", "medieval_light_ring_chandelier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f53d2ae5f3bb0f1d8a113bb9c9844225b4f21eb22e5fc6d8070ad9f967099b3"),
		new("item", "medieval_light_shipboard_signal_fire", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "42017130641ffd77f5c974ebde3b3fe12e2927114f0697139fd3727c8076be24"),
		new("item", "medieval_light_steppe_cedar_resin_torch", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "01f472c44a5157ddf769be2751f5eb7c7ac7ccff7c2ea9e3ebc5c6f8fb6d22a0"),
		new("item", "medieval_linen_shop_maforion", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4c36528c8a21d138a14c112c9cc8e07d5fe5cf78b01224ccaf914540c59a1112"),
		new("item", "medieval_linen_work_sirwal", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b9fa7bd30d14ccb99befc6bde57c5f7130ad60cf4ea3dc0aa0da0b446ea92a25"),
		new("item", "medieval_locking_church_sacristy_strongbox", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ed8ea5c14de4f7adfc89819f35ba8b57df546937da8a07d51afa18d0e4d10d3"),
		new("item", "medieval_locking_domestic_small_bronze_casket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8d954a28e8c7c973b3d39472bda805d64b0dd3d572988b51d78f1694c853b85e"),
		new("item", "medieval_locking_hindu_temple_donation_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e115beed546eac018894a7a9a29e24f5eda9c6ee9ff5b2e53053e80d385454f"),
		new("item", "medieval_locking_trade_notary_document_lockbox", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "88336191137295cf2d05c599bb422b8536d5f1b45dc091cf2e8d6b6f266b014a"),
		new("item", "medieval_locking_trade_spice_sample_lockbox", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "efc322a8206eb0ab379f6c5743a996e0094cbbbbefa05277b658130c27723fa1"),
		new("item", "medieval_magyar_riding_coat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "40830306ce7f6e8a48659831823c324e35a1a5c06702a62e47a0800ed9ec3f9f"),
		new("item", "medieval_medical_bronze_scalpel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a71f0eb3ef3dafbe21001ade7b6c68f514c46546fd28c3ddef30bfebd8414f95"),
		new("item", "medieval_medical_caravan_medicine_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c70a7216336c280871cf7024a7eda27fb77d1d1fd483fcbfae62434c970dbb8d"),
		new("item", "medieval_medical_clean_linen_bandage", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "257072b766d1d25044d823483e524dbabf938293f3cb1b3121f1557541b0ff71"),
		new("item", "medieval_medical_forked_oak_crutch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "315204d990476e9709b95e590b70c11ea1ff4e34ce8733ac57861976bf1d36aa"),
		new("item", "medieval_medical_fracture_care_bundle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "35192f4d0780c0a3bc87f6c8632953e9548c2f348692489ab32576d4c41730b0"),
		new("item", "medieval_medical_leech_jar", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "867dd1f09a52cfb26a5c0fd20aa5ed7f0e52975d959fcea4b6e48f603637c959"),
		new("item", "medieval_medical_linen_arm_sling", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c1204576fbb3996584dcc098dec9bbc30de824c0a533377eb0bedaf5212532d2"),
		new("item", "medieval_military_balanced_steel_dagger", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "79a13b937dd7d214e54a706eb4872b1037c73f2e8ab9f493ac3a76738ed483c1"),
		new("item", "medieval_military_barding_trestle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e249f7b6f1a2955ca2aaa772b24d839432f4e77f3475d01d5c4bce51bbc6739f"),
		new("item", "medieval_military_broad_throwing_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1194b63b524cf10473973df28ae2e1f0b127b058a9908fcf24fb9ae379b0e06b"),
		new("item", "medieval_military_chipped_sling_stone", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c195f2a6550dc142b1293da7cd41a7b413748a09158ef76f0701aec997a513b6"),
		new("item", "medieval_military_fine_knightly_heater_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "06490c5581275051ae4e7e7a1dab989f87ff72f2effa49b710c126f55e0243ff"),
		new("item", "medieval_military_fine_livery_caparison", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f63a7ec930ff20ea751463495249188065b53837c664d5b73886cfadbbf1c0b5"),
	];
}
