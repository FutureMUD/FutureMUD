// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory13Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch061() =>
	[
		new("item", "renaissance_furniture_rse_textile_display_case_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a6662ba4446e110f1b8c554981a036ae773ec4d21f3d9b83e67dd19cb499241b"),
		new("item", "renaissance_furniture_sahel_redsea_indianocean_covered_storage_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c2f2fd58d13c4bad615d8ea9ba3b09da871586442ab9c367b167dbd750252e16"),
		new("item", "renaissance_furniture_sai_helmet_cuirass_stand_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d5c0736e48232e94b44a00a5852f42e6426bb7b833453a92e70b84d1ecaebcb"),
		new("item", "renaissance_furniture_sai_nightstand_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cacfd45ea104b79ac0ce26348cb204ba96677e0d047b32e34e225d0f2871807c"),
		new("item", "renaissance_furniture_sas_folding_display_stand_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c9048df57ff9f0a555bba3d9a16e0dab88af57c88db89e874d5b7139f5ee8f25"),
		new("item", "renaissance_furniture_sas_tall_wardrobe_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8cb232b1bf4e2821d25f7c571808b8f7ffa95f94111efba5dbc6f857291b8da"),
		new("item", "renaissance_furniture_sas_textile_drawers_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7d3d90418fc0409cd86a985e5c666fab828153241a8ddb798cc281f8339fc153"),
		new("item", "renaissance_furniture_sem_armour_tree_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "37754bfd95d82ca1c1f204e5c7ab92387cb46e80771097b5b4f7b07710ab3f3d"),
		new("item", "renaissance_furniture_south_asian_merchant_dowry_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4b4e050f03ee876f2af3289674335c02a643b2afbb1564963ea8ad41b05c64e9"),
		new("item", "renaissance_furniture_southeast_asian_port_rattan_shelves", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fae297f1257cb3cfd383c6df7aabb3a64e5e6dbf25a89107117b00b3634b5c38"),
		new("item", "renaissance_furniture_urban_kitchen_pantry_cupboard", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a356331cfa7dfae5ba0dad2254e36b90516c6513219b16b2830a68ce54a5ea1a"),
		new("item", "renaissance_furniture_warehouse_dock_warehouse_bin_rack", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "267a2df1743a07c72aae560e79ba3e17e4f08c5e0f824d1ca27d4587cf44f5c0"),
		new("item", "renaissance_furniture_wer_campaign_armour_tree_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2acc39366fbcb8106cf6bcd406bfe004056818e9c90a39950bc578b0f367955e"),
		new("item", "renaissance_furniture_western_counting_house_ledger_bookcase", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "82b65d07205a2be2c7bbbae4e4936cd2fbaf858679e29b71b77fb3ac4af97f3a"),
		new("item", "renaissance_iberian_confraternity_robe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5b8a840e17faeb342a6280d6a7689734e416c700298eb9ef82c4e8eba0a13feb"),
		new("item", "renaissance_indianocean_port_turban", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "41e8bb1038af75c26f7b8e6ee0036373eeac53f3d3f3c7254eb176c101029ab8"),
		new("item", "renaissance_institution_academic_squarecap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b80757f73982fd740fcb4ec8ea7f3f49102059eec2b1ecba4379db0072174a48"),
		new("item", "renaissance_institution_linen_surplus", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "20bc1ce8081468bfd39538b8836f094ce506f7f0df4e5edbf5c9d70ba584f292"),
		new("item", "renaissance_japanese_field_trousers", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b572f485542d8972f0451716ba324eae061cbf9e350f68ae70044114cd5304ff"),
		new("item", "renaissance_japanese_shoulderwing_vest", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf9af9d252d42717962f04e9ed57efba4c4abad3c7c8fea42dc3801ee88999d7"),
		new("item", "renaissance_japanese_stiff_lacquered_eboshi", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1ca964c6a223804fef4e6ede6eb32fc62a7a9748c94b8fd30521b107f9dd9a0f"),
		new("item", "renaissance_jewellery_aca_votive_token_475", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b777804ae0c5b3eb2e81561ed6550787747fac12202c4a5377a72d9229bc40a"),
		new("item", "renaissance_jewellery_and_signet_ring_602", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e7df59b2fe73a01dcca015f4edd4bd96e49d620e18e36397cc341ec03e6fdb9"),
		new("item", "renaissance_jewellery_car_signet_ring_632", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f1a256dfbf42fcdaf28893acb0512146019fb4eeaf83f4a6477b6c88330caf2"),
		new("item", "renaissance_jewellery_car_wreath_650", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cf5a0e3c48635576f9d49734ea88f14bee6af5d6a836abfa2504b0fa257ad5eb"),
		new("item", "renaissance_jewellery_cef_bead_necklace_124", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b470ab85b03a137bc8f7f15cf8468ed06492aea56d53f4e2d87fbc1bcd4d4427"),
		new("item", "renaissance_jewellery_cen_circlet_73", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e7212eec1b261cecd754ec76328a372290bf0592488bf7fffe47919321e7423f"),
		new("item", "renaissance_jewellery_cen_torc_79", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d9245bc7e6b9cb281f39404fcfdbdd2f31c42f3354db4af886000e11c4dffdbd"),
		new("item", "renaissance_jewellery_common_anklet_08", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "42a0b5bbd9ca4b04cb7662da9d9d194f1b5678754df4c964e29c7ec5ecc69dc4"),
		new("item", "renaissance_jewellery_common_circlet_43", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0ed84adcfc251c35577f9a85944cf6eaf1cbd789a0414a9ce9971836804107c6"),
		new("item", "renaissance_jewellery_common_earrings_189", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "55cb3e60fc3ef8cec6545d64e6dc46ec4c4ed49711227950f394ec134a4d8953"),
		new("item", "renaissance_jewellery_common_portable_panel_119", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d8f28da7e3c8a06a650d0a445aa9172324c98e021b0bb736a05d2fec7e96a46a"),
		new("item", "renaissance_jewellery_common_portable_panel_29", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb3562c8c3f660aca02b9dfe87bc16e0ccd144e0398dd231cd07699820a7943f"),
		new("item", "renaissance_jewellery_common_processional_ornament_60", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "033a856173b89787e323cd2b7324e062c3b27936d44a58a035a8da002af49162"),
		new("item", "renaissance_jewellery_common_ring_151", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2bf54c8cb973c71be648a01c4392f61da48470ace8689601fc1c4e5f5412d304"),
		new("item", "renaissance_jewellery_common_signet_ring_62", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9113173c31b6bb107a19aa2c51c51cc6265a8467d9d440f206e6f287fe404ecb"),
		new("item", "renaissance_jewellery_common_temple_ring_168", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "78dce0ed6869b1dd67bf2176fd2a14fcfa733c7f55a712fb84fad95c6e8c56db"),
		new("item", "renaissance_jewellery_common_waist_chain_135", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6bbdcbbe9e6bbe83a7150fe6b9a1d3899ea7b03bf8c0241e46c04277bad95eae"),
		new("item", "renaissance_jewellery_eal_badge_287", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d94b870f8bd840686ae4d81bf3ce51d231e808c927c4d28727377b827454a1a6"),
		new("item", "renaissance_jewellery_eal_scripture_box_296", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b715c12f564659935f4c7e8d6f3c1861d955da652b9996e03dfa2426ccf12bdf"),
	];
}
