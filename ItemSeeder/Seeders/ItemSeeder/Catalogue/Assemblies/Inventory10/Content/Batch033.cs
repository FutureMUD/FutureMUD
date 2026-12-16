// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory10Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch033() =>
	[
		new("item", "earlymodern_jewellery_msea_signet_ring_422", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a1045da26ae4b48bceef5db35991a5e3fda27df627279c6050cd81b950d647e"),
		new("item", "earlymodern_jewellery_nl_signet_ring_22", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3b2c50e069c02b71c1404e12b6876e76050e6d08da959e59fa3d6aefb3312527"),
		new("item", "earlymodern_jewellery_ott_pin_191", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ee7619c3d85bb3635ce274ea4cdaf9d5f7aac61e286c385fbfa56f5f106d7949"),
		new("item", "earlymodern_jewellery_ott_signet_ring_182", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d943fba3d1eab125a517a93195091c96461c13e821e70e8436e4564ca5794cc"),
		new("item", "earlymodern_jewellery_rus_brooch_170", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e31824d75c75b578f1aad74e07eefa7a5d3d182e9923a70c4e4d5bc79d836359"),
		new("item", "earlymodern_jewellery_rus_hairpin_172", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "770eec4bbc0fb2dba7f33da97009c809b3afeae5bc99b14cb355a2e864a2db04"),
		new("item", "earlymodern_jewellery_rus_torc_179", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3b0781e04502a2b040508f5570ed2077b10561786ad463198e33668be18e1f35"),
		new("item", "earlymodern_jewellery_ryu_armlet_387", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c3603931dc7245b694ac9e6a99f5de5301dc61528a3327153dd00e8058a268c5"),
		new("item", "earlymodern_jewellery_saf_anklet_228", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "800443b484d6c58de0d05ce73d80c529fdc7b28b765a4054efb0d37faaa6445a"),
		new("item", "earlymodern_jewellery_saf_diadem_234", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c57c46d14d46332f9d53c62c93cc3a4ea2d6b1371d4214385287f820b3ecf26d"),
		new("item", "earlymodern_jewellery_saf_pin_231", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "98ed1fb95481150307a16dc0171d7fd320bd9c33dfd4609a8911ca28a4cc14f1"),
		new("item", "earlymodern_jewellery_saf_ring_221", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae9b23216e4c6975d9fd64fe97353e98aa19eda61d7ac06d049692ccc05df6c9"),
		new("item", "earlymodern_jewellery_saf_wreath_240", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c2db12b26aadfbd53acdd6ee088ba17a1fc9815acdd61ff27493c09168e39088"),
		new("item", "earlymodern_jewellery_sahel_pin_511", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "aec453104f3ff6baa1d9fc10fb6473ff5ebd837a44ad96441de5f185c751e829"),
		new("item", "earlymodern_jewellery_sahel_signet_ring_502", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4b5664eb89be904a245294b760f0bf955afe2e58091460c499ba6c5e3969c12"),
		new("item", "earlymodern_jewellery_scb_armlet_127", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d36b31fcee6d8906df779ed69f4d1382d1b96eaa7f082125d25204850f2d7e12"),
		new("item", "earlymodern_jewellery_sea_hairpin_412", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a16eec2787b7a0377896f9e9157bc60ef919f5330a4bc49f514287cedd9cd622"),
		new("item", "earlymodern_jewellery_spa_waist_chain_575", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "029c909e742e55036913106bc369902a71f96e3186b0d45f8e8b5ba9b1ca873a"),
		new("item", "earlymodern_jewellery_swa_pin_551", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4683427cdd722e85166d4264f6cb60bed4023872152e3b8f350cc94b6c8dd881"),
		new("item", "earlymodern_jewellery_swa_signet_ring_542", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d63d6e44f6ac39c43fb0806b40766c9ca53a1d91329a448a20804dd9a989fca"),
		new("item", "earlymodern_joseon_clothing_tied_headcloth", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b6bf2128d2523802d0126ede8cb14475a12b9935ca3001eada8dc237263da881"),
		new("item", "earlymodern_joseon_military_two_colour_robe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2a914efe200f1952db9742e81b22bfd9b72922fbd6f9e96fe0bb06658d70f946"),
		new("item", "earlymodern_joseon_noble_jewellery", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8388bd08b522d8de6e6028632ce60f571eac57b49951815b63255df9cae7e903"),
		new("item", "earlymodern_maghrebi_noble_female_court_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a72880f7f87fe6209f9e2f1e9c84b4068924fc6fe27e34b36759389450bc23d"),
		new("item", "earlymodern_mainlandseasia_naval_officer_river_coat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae7a4b41f69ebd56ea0f141bb30d22bb1fc768008b0f4a8721661d312f00a28f"),
		new("item", "earlymodern_mainlandseasia_noble_male_travel_outerwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0be2e082f6c22e7b4aa31a22cbdf74feb82dc0fe7a234b19084374369638ce4f"),
		new("item", "earlymodern_maritimeseasia_military_short_coat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "83c327ae5bbb09c0c1c1ab3cdd05827c1e0253c7b580de8d95f96314dd4e6034"),
		new("item", "earlymodern_medical_graduated_medicine_glass", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0e72bf1af5bf98bd1f54469ddff33374d8a1bc93faa5440b38641d4a0ec76b88"),
		new("item", "earlymodern_mesoamerican_noble_regalia", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "64818921a7225240144e368cd05a1b3b9e6c10fdda50b94e58ff91f7432e9438"),
		new("item", "earlymodern_military_accessory_breastplate_carrying_case_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "931b6734afabff258df60feeee3c359d8099dd561ad439c7a231e0b38d845ac5"),
		new("item", "earlymodern_military_accessory_kettle_drum_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3b5d63992b31b2cbeb53ecec96cac31e70609222f5a1a352f9854d9f64967136"),
		new("item", "earlymodern_military_accessory_kettle_drum_reinforced", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "be1b1e02ff0222cf8bfdd38321bfbecffd509d498d1cdf441761b6821bd46db6"),
		new("item", "earlymodern_military_accessory_paired_saddle_holsters_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ffb6f422f6dbd5dc3b91da467ea7c030acb5187b8eac916c261d004f3c60d588"),
		new("item", "earlymodern_military_accessory_repeating_crossbow_bolt_box_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c690debf7fbf765ae7dc812425ec9eabedd4e7bf48fcda1bb9ac4d1de2ee5380"),
		new("item", "earlymodern_military_accessory_sabre_scabbard_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f429399d8c74cbaea50f951cbcba54999daaa4cb388a045cd925984f0154c07"),
		new("item", "earlymodern_military_accessory_throwing_knife_roll_ornate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3b79b212d55bfcbbf3445ed9a889338713dce322d76709e2a1b46c4e768d45e9"),
		new("item", "earlymodern_military_accessory_throwing_knife_roll_reinforced", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ffd57f9ef0fc48d9a8c8ff3171c12564bde10d797dd022ed0d350f666c6ed2b2"),
		new("item", "earlymodern_military_accessory_wooden_cartridge_box_issue", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "23d63a09bb64cdf7f2265a3a016da775b7681976942899de4ff745094f3ac0c2"),
		new("item", "earlymodern_military_ammunition_blunt_drill_dart", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e5f6df96ca247da1c640922ccea554d35e7293b65af018e48380a72379fd5d8"),
		new("item", "earlymodern_military_ammunition_ottoman_flight_arrow", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a6464d81853980444fbb66d086d8d578b63447b9a961260ac92d27e36d6e467"),
	];
}
