// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory01Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch057() =>
	[
		new("item", "preindustrial_trade_wool_fleece_sack", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ebbd06f719e8661ab81f507a96bca9be987629ad0b0b878b44dd136eab404cbc"),
		new("item", "preindustrial_water_irrigation_channel_outlet", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0fc21d1cd3312995af06ca09d1908c97286f99910fb7f1c2eb0391a09e0a681f"),
		new("item", "preindustrial_workshop_smelting_furnace", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "23738ad0423b58c7f5f5deb5c821d86f8179c523bf28f1af637a943b99e1a3a7"),
		new("item", "preindustrial_writing_bronze_stylus", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f8b3e7c3cf1bc5375fceb9511e95f18a52980bdace07c113eb11cbdc239756d6"),
		new("item", "preindustrial_writing_fine_parchment_sheet", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "75d7889880ee66d3d86c7da07a3d919e534f68431c1e114393cc38fe97e09490"),
		new("item", "preindustrial_writing_fine_qalam", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0ef1b2ebca8899b1283d5e7175d2c0fb59f68563ea45c3f7a9f858da980711c0"),
		new("item", "preindustrial_writing_reed_stylus", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0b440b2cf0d1bb8fd5a7d65fd760907eec0009f2736c863dc5122083f9e3168d"),
		new("item", "preindustrial_writing_scraped_parchment_bifolium", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8d99dde3170306635e0310a69727ae05e1b26a83b7209a7d05ea9fad839ed8a3"),
		new("item", "primary_production_evaporating_pan", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "49d5bf532a20affc357dee78caf604371fcfad777a303dac1b0ac9c55f0323eb"),
		new("item", "primary_production_gold_bearing_gravel_deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f8708fe4610a8cdcef8ffbfa742061daceb1808c8048245379c761a536a999d"),
		new("item", "primary_production_hematite_deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a978b82c4722d5ff1c9fd3faed3c8ed8689152b9f463e613088571ec54cd483"),
		new("item", "primary_production_limonite_deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7187c1ff20de4079c83551773d77dbf3e2fb69fe3a957d75471c5b491330b322"),
		new("item", "primary_production_masons_hammer", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4aaa6d8fcbb77c4f4d109bad9ccf98723ab6eff2f188574c5708ff635c727e28"),
		new("item", "primary_production_sulfur_deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a44e7c4940fab86c63ebf4bd3fcf89be829b5f9d35635c741ba4e0427e7dfb5d"),
		new("item", "renaissance_africancourt_barkcloth_wrapskirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9aebaa8763c965e50ffe470e9cff41489809e0d8e3b76e2ef57508cac5d4c90b"),
		new("item", "renaissance_africancourt_shortsleeve_tunic", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "00e5adc5d86f6f87405c2fec5fd6b22f03a7978e79c90258f722464dac1e0ff8"),
		new("item", "renaissance_andean_featherwork_tunic", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c3d3857132b3389a78bc65bf7d4419a12b4215b1e695e088d34b87969f9606a0"),
		new("item", "renaissance_art_wax_model", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2114af2ae7914090283c542e0d5d528960856adf1dada728763c2c58d7aaea10"),
		new("item", "renaissance_caribbean_feathered_headband", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a76880afc340efebe64270d555c01698673e4640ae7792c3eafc96305a590817"),
		new("item", "renaissance_contact_mission_catechistrobe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "188b95042f7f8b02685297468834b75a037d7240a55b26be73fba969e43f065a"),
		new("item", "renaissance_container_car_liquid_large_pitcher_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "07865212a8a66608cf43e9d53f68024e4c48e42e73aa15211919e78ea7b1d7a2"),
		new("item", "renaissance_container_cef_trade_lidded_trade_basket_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a087b13396ad6cbc0706cecad108f9b2f1331a5d7bdc9fae5889d8757a40ac1f"),
		new("item", "renaissance_container_cen_trade_large_trade_cask_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5601f6d2244b7a21d3660f83c32ea4968c83d3bac7f72166eea6756cd7a1bbb2"),
		new("item", "renaissance_container_eal_liquid_medium_storage_jar_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2501936e7beb1f662702af19ab44564c12982a9e758a0a684ea946615a568a0b"),
		new("item", "renaissance_container_eon_trade_large_trade_cask_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b4232cf0018e9c545ef8887c2788f9689e0368204dbbeebcc3ea74946fca51dd"),
		new("item", "renaissance_container_nac_liquid_household_pot_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e190b9eb2005e86c16dca1a66ebd856af98049a8bd19368554bba1dc3474981e"),
		new("item", "renaissance_container_pip_trade_sealable_archive_coffer_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9f44d5b76ab530d8a1a13f83962e751a6096fbf094a76b0fcc0b399b5a3de148"),
		new("item", "renaissance_container_sem_trade_deep_trade_hamper_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cdc6c0558f97a2f3fa2ad46bfa79afdf038234ab7d45f31012b902287aca96af"),
		new("item", "renaissance_container_stp_liquid_large_storage_jar_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "41ef7a717bc1c96c087777155d408ce6cc575522322518bba159335d77491a13"),
		new("item", "renaissance_container_wer_personal_scroll_case_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "960b39d28b18a9bb4ecb316b197c275b64fc3db32ce593938747e15bd8848e47"),
		new("item", "renaissance_domestic_atlantic_contact_cassava_tray", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "090dc190b27f85ad61d7bd8ccd1befe06584751f7676ce3f67797386b852f988"),
		new("item", "renaissance_domestic_japanese_ryukyuan_sake_flask", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9fe420498bd917983597b339ac5c80f8ea3fba4487c51f74e16e59494b4093d4"),
		new("item", "renaissance_domestic_mesoamerican_market_tripod_bowl", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "69b1631794b04f8cab651af10ef680d7b9bf2a6c1e51188e2c5e6167b7b2c64a"),
		new("item", "renaissance_domestic_persianate_court_rosewater_flask", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "53477733e0b5210bcddc7b21f0351edd2579f042316e4ccd41e0f661b90bcc8f"),
		new("item", "renaissance_domestic_south_asian_merchant_water_jar", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a0a65d0ba3cd043c8f97951e9f95e1e1167e405abb9ac331bfca8f02b0219b08"),
		new("item", "renaissance_domestic_southeast_asian_port_bronze_tray", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e1fec45d61411e7d9a46453f3500e910f0fae2a337c43f0780cb2a3c7efebd4"),
		new("item", "renaissance_domestic_southeast_asian_port_kendi", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3877c74cc5fd7a28c76c6e88011ff496c67593b5393f247546d337da9961001a"),
		new("item", "renaissance_domestic_tavern_inn_plate", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0b2a409cf7fd4c5cd727d47ab88e94ed90d2dc937c8d0adbf47a46384c799f91"),
		new("item", "renaissance_domestic_urban_kitchen_wooden_plate", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "83f69187c11607ac78da543677a844ecb965a0fa88098ad6bbbb9eb7fbc07027"),
		new("item", "renaissance_domestic_western_counting_house_venetian_beaker", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "80e7bdee46e2cc934317d9f9ed3d39358f8165b12da3cca9b2e3fdc9af622f1c"),
	];
}
