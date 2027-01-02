// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory02Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch051() =>
	[
		new("item", "medieval_jewellery_limb_steppe_silver_arm_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "64e075f2ae362af98a9336620713c901f104bf9a04d1571822300921298b09e2"),
		new("item", "medieval_jewellery_neck_beadpattern_glass_choker", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "27cd4311b454fe9e95e9646620405a9bc64dfc97394d205a4aac1c18af91ffeb"),
		new("item", "medieval_jewellery_pin_brass_ring_pin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d4eed2bd6f7226d97610fdf3746df870828976a94d1ae31e298cedc3be3a8ed0"),
		new("item", "medieval_jewellery_pin_rock_crystal_pin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "20d627f63cc1df3c78a5d6163a60a8e6d2ad84821727ab2ddb5062334d76833b"),
		new("item", "medieval_jewellery_ring_sapphire_court_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d31b259dd29fc51723e3ff5af957750a635bdd022ec96d190838d439a6c382e0"),
		new("item", "medieval_jewellery_ring_silver_gilt_finger_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "81775c78835f3ae19c9b88b843d07613ea95de1f9e84db748fb60e027524e008"),
		new("item", "medieval_jewish_washing_basin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3887cc57c7a15d8fecf444c7999438b00da7a013a9e756f83e4eebde6a2e9ef5"),
		new("item", "medieval_latin_bishop_mitre", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e28419a6d332ca3c2e8d162d129474988e28ccd13d4faf0e0343054fac5e5f01"),
		new("item", "medieval_latin_black_scapular", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "13c157e201680b1ced5f5365095a3f034cda5c2f079318615b3fc66e73ebbb52"),
		new("item", "medieval_leather_stable_apron", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "62f6c5ede5adf7e222cbd20b7523f485e96660de4bc5639c30dadf7b6a4cda22"),
		new("item", "medieval_light_bundle_of_brands", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e5d83d56503048fde5912907fcf4c234f486374ae026954a4a3f7c2fc12340c8"),
		new("item", "medieval_light_long_beeswax_taper", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9ca4565366654ab816e8e9a83007e705a4577e423bed2d7c38e26aaa6ca62a09"),
		new("item", "medieval_light_south_asian_terracotta_diya_lamp", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b27c335dc04d2874a2140e309435c1ad4a4923f6bdd6868dca7cb3b92e9226d0"),
		new("item", "medieval_linen_kamision", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "19e0c61d3437fe63a26eca221fd67c539905f041e33c0ea5a7737c7ff9be9ded"),
		new("item", "medieval_locking_church_reliquary_casket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "94161519cfc3e6a0cfdcc92083b07a983fed12e876f3d391ab8cc557b4473e58"),
		new("item", "medieval_locking_domestic_bedding_lock_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "65bd0498fd28b57ecc88ad2b6ba0d3dedc95058d24ecc061d1beb6b712a466eb"),
		new("item", "medieval_locking_islamic_quran_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5da839445ed16729403e1f2979b10922ba299f5c76751271f2ae52c87c236cf7"),
		new("item", "medieval_locking_trade_caravan_pay_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0a98ecfbab358746214644ae0c0d2bb0af9fb57b13b5bd58b60407f0b3f9662c"),
		new("item", "medieval_locking_trade_merchant_strongbox", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "474cbef263052d5438281d6746b9c67ba978b55856d2448ac7652578e91b94a6"),
		new("item", "medieval_locking_trade_tax_strong_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "114a76284d82c85f6d59ac84684e50f407bdcd96169bf90d5aa6c735ea3ac920"),
		new("item", "medieval_market_izar_wrap", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "11d9500dbfe8dcd0001c9c76924f4ad9cbf0e2ec1c0fa80dd12c221d52fcf153"),
		new("item", "medieval_medical_bronze_ointment_spatula", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "610ba05ebc714e550f01334cc86fe425afe1ba9ae0345ececa940e0df9a1f790"),
		new("item", "medieval_medical_field_bandage_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c5e1e4622fd619f09064e6b5895f36faaa5e5bbdebf9ef837a6408900f0b6336"),
		new("item", "medieval_medical_suturing_kit", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4dc6cbbe4c74ca00c2d84cf318894aecbac5e5d10da541fc54cc02766e7edcb1"),
		new("item", "medieval_medical_wrought_iron_surgical_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6985eb346564b24a6b5626c639dfb0c823402b301d2c212053d8f35be2fb6f8f"),
		new("item", "medieval_military_balanced_throwing_axe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3a98c52c038947096ee6eae8c5e1e084d5d732befb5f8bae663d795ba3bde653"),
		new("item", "medieval_military_belt_bolt_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "caf95006db480565d31d9943f3cdc6819cc2e9b46a8f0aa5a6eccbf5921e09bb"),
		new("item", "medieval_military_boar_spear", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "66d291ae57e32209bc814a4c3bfd39eb1aefb81ae123fc4d80cd07c9165b7950"),
		new("item", "medieval_military_boiled_leather_cuirass", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aec7b41292095f6bfc1da30b1d8ed0e8d016b36b746a3812c4998f2aaf9dd77c"),
		new("item", "medieval_military_buckler_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "00900bb40b0eb2cca706593ab4c36f7e82b831370efa5442bc5e94ff4c641b19"),
		new("item", "medieval_military_early_poleyns", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "956b1112a4d591f7cb031697b93725bd2a76243df0278312259f38b521b1fbd6"),
		new("item", "medieval_military_fine_steel_fitted_crossbow", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "33b21bccb746272b6067b52096132be987ea3c257e46ac47cbbcd2d4c7ee4cb7"),
		new("item", "medieval_military_heavy_oak_staff_sling", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "52c41f1961d1b919af4d7590adcfb1fce2392624c03e5307902a4f22e9518306"),
		new("item", "medieval_military_horn_lath_crossbow", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e5c8c22883ad97eea6587d0a927d71750551467924c787229fe2feae181b730d"),
		new("item", "medieval_military_iron_collar", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae7dc0fa0ad28699c265a007ae279d653863265b53f928c67a73d6b5deb87bd6"),
		new("item", "medieval_military_lamellar_spaulders", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f494038499485880452a758202431311784aa9e21bb329ec40b9be9c9cd7f44c"),
		new("item", "medieval_military_leather_flanchards", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0d200da2bb5eac44eaa858ec5e8b9480e28c78bc23c9e393421a585adfb29d9"),
		new("item", "medieval_military_metal_scale_corselet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "93b763cf012667f15fcd591d4eee75993a90840bb7a06f585f762f4c1bfccf06"),
		new("item", "medieval_military_padded_arming_cap", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "22054496d4645113d7be6c358d1cd1c429837534daf2e9de7cd862bf4e250193"),
		new("item", "medieval_military_painted_round_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b44004241d23f07f6168d371c9ddda45c1d40f0a0aab49a56d9c3fb8f582251"),
	];
}
