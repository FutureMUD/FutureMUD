// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory12Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch060() =>
	[
		new("item", "preindustrial_trade_salted_meat_cask", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bf261c61e909fae5baf1dd568b6583c360ba1e858e533a8dc38e765b9504168"),
		new("item", "preindustrial_trade_scribe_document_chest", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d1a2f88cd2ddd8341b9f32001b56d0c4c25f7edd0de0531739c6c2a78f04ec4"),
		new("item", "preindustrial_trade_small_pine_packing_box", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5c450a157faa0f0d4d3031abaf0108500c169168559bf9a1280a65d31c145d49"),
		new("item", "preindustrial_trade_tea_chest", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fbf5da99c3520904622d02f28cfacd641ad47221b0f42aa917b37a70b0baf897"),
		new("item", "preindustrial_workshop_pole_lathe", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "033e4f6f38b087dafa763cd205bf870d1f03b634fa98a50b0ce3ee1a60114674"),
		new("item", "preindustrial_workshop_rag_beating_trough", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8d5588247b626445ee6cd0bdf2623dfb07c2fa362a9b36b6f4704fd2d7dcbffe"),
		new("item", "preindustrial_writing_blank_parchment_writ", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf5d3dc6eb5794cf4e80937f7f0301fa009baad2ace3f587013f3a8dff8d3c58"),
		new("item", "primary_production_crucible_mould", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "03972e7e25da1e4b78b2d12b90c347c61d741a6c477e62b1e395f4c38665dca5"),
		new("item", "primary_production_crucible_tongs", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8fc756bacba937e280fe745858d7f878cf96c975f298d0361da3636e0c27b0e"),
		new("item", "primary_production_greenstone_deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8af6be704d1c1a66f70e9068bdb3621594318e2de9bad2ce659113210cc7a441"),
		new("item", "primary_production_magnetite_sands_deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f36f35fbfbfb7794eac74c60a961d90edfa7f186f26b0c0e411f16b9cfd1e25"),
		new("item", "primary_production_mortar_and_pestle", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d323950dba9fea1d77ab97fd5dfd09d18f92019684d1b748b9f529e37ca55b34"),
		new("item", "primary_production_salt_pan_deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "81a2314dc6cc7a2f1096e9474d75cb4423c8e658c88b752d0980d9ecc7134729"),
		new("item", "renaissance_africancourt_indigo_worksmock", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aacb9e88f04c32570c669320b58d62cdb0e7151cf9b894e5b0841287e02d3e23"),
		new("item", "renaissance_africancourt_narrow_waistwrapper", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b5a0b78f3bed4e958ce80de891a7509b750e7b964e6ea84c88d41b5b9d35fe58"),
		new("item", "renaissance_andean_fourcorner_wovencap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "924d3ecc72402dec8f7acecac7101de028d5df868f011845357f390712affcb9"),
		new("item", "renaissance_contact_tradecloth_panelskirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "86c22701774151e26e47ab1225b76499fdc2318ad946f13742c5428a01808e93"),
		new("item", "renaissance_container_and_liquid_pouring_ewer_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e0e54b478cfe346ef4fd5211ec5405420f7204eaad46d1b3675e6b2b77a528db"),
		new("item", "renaissance_container_and_personal_document_wallet_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "20d0b6fc427c120e5964ef89962a5c1ead0290430ecc16d4b0114e99ef268948"),
		new("item", "renaissance_container_and_trade_large_transport_jar_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c2630071dec0a39a5a9dbe3691839e91627878ce05de7e8d3d00d2dc550044f6"),
		new("item", "renaissance_container_car_liquid_medium_storage_jar_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d07f942b9ffce76672d7ce6f0c44b8ec8028c744460c81eace664a566c7ae4f"),
		new("item", "renaissance_container_cen_trade_deep_trade_hamper_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "256bf85a901b413d991b64ded187c7603248c993ca643793f938d5cbface0760"),
		new("item", "renaissance_container_col_trade_marked_commodity_sack_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e85dd7e084f26b16255735379162ee867f56e62713400f01cc5e74e7e19081f"),
		new("item", "renaissance_container_eal_personal_shoulder_basket_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "40e2daf80d798c40c7f48bd7547b573747af1e8b41673a8eccc35a759b9a4944"),
		new("item", "renaissance_container_ind_personal_waterskin_sling_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2a8e7658d0367ea084d2e621c0886e6320dd0f5c6a9b17dc3dcbf3b1b4b9f16"),
		new("item", "renaissance_container_mar_trade_fitted_sample_case_06", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "08b57dec1f54c1864bcbc3e7155ee29717564aa6e22d53528068201b81d7c214"),
		new("item", "renaissance_container_mea_liquid_great_storage_vat_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f5b2dc9f78b143011f871c924cd7cd80c1d1186c11e366142b727d160d3bcdaf"),
		new("item", "renaissance_container_nac_trade_segmented_packing_crate_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bad85256e2983e538c8816a24dcafa28f03b8aa3c7c9000e96d4f8d54238dc58"),
		new("item", "renaissance_container_ott_liquid_medium_storage_jar_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "df7f2fd578269a954e1b3112ddb85ed86b7fb965d364f4c22ab6c228a3dbdc35"),
		new("item", "renaissance_container_pip_personal_waist_purse_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6ab42b4b100a1ac6b5ca07e35a50ae7e39fad3ed611b426d89b8342fe925da1a"),
		new("item", "renaissance_container_sas_liquid_small_footed_cup_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e72ab2bb0d4f58b6f333cb41b695224cc2ac393d214fac9cf8ac9faeb663936b"),
		new("item", "renaissance_container_stp_personal_shoulder_basket_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ab6bf6ff43f37188e907759649e77fbe33f5f9d6897fe771f6cb84835ae40566"),
		new("item", "renaissance_container_stp_trade_locking_trade_coffer_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "adec74f143686382ae8e72a4e27f05abc330c65671f8ba3060cfb50ad1b217d8"),
		new("item", "renaissance_domestic_andean_storehouse_flared_drinking_cup", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9ca963ce6c74e805d4f786a8a686f21ffaf97d0d2021d7c0b769a10f17bbf9a3"),
		new("item", "renaissance_domestic_east_asian_literati_stem_cup", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3c16e6e2e1fa80efb3526220d856c1a1ebc152a531c88427e12065a50532a81d"),
		new("item", "renaissance_domestic_elite_household_inlaid_tray", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7241690ff80882ebd39f7e16856c2340b2b05132c4e46d8295f87708d9bfd180"),
		new("item", "renaissance_domestic_japanese_ryukyuan_serving_dish", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "28014a288aecea109bf2dede1e682877f6de97e4a4d9259f42f66a9688ac433f"),
		new("item", "renaissance_domestic_ottoman_bazaar_storage_jar", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "de31b1bafd0b3daf4df70ee911702bf101a5537fbd06cf17184e773d400a5dd5"),
		new("item", "renaissance_domestic_steppe_caravan_serving_tray", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0160ce658ba28fd3e46eccb35b3c6965c2b448a3240bf0c0ffcc802b66183cb4"),
		new("item", "renaissance_domestic_warehouse_dock_dockside_mug", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "67c89241dbcd500672bddb676a241a9468020a3457998dbf1a81e15ea8d30183"),
	];
}
