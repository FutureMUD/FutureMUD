// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory07Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch062() =>
	[
		new("item", "renaissance_furniture_sas_folding_display_stand_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a3c1c366dadbb9e3fc5c01e496671745f3c3740aa8935de10a628b33253da414"),
		new("item", "renaissance_furniture_sem_campaign_weapon_rack_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d3e724aa208ccfe34f3d0c57402bb050cb1b1979d20f5bcde4d74e1359244cae"),
		new("item", "renaissance_furniture_southeast_asian_port_market_counter", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f2d12be020b32c0a1e0aa00fe1ae61b77915eb725e55f8534e5f1a9487aea942"),
		new("item", "renaissance_furniture_stp_freestanding_weapon_rack_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5f0b973502f0f590db5691b8f5472a3dfa3aef6e7d034591f48d7df2a747e663"),
		new("item", "renaissance_furniture_stp_lock_fitted_weapon_cabinet_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e6bc63df1515f8175dc5d27e730f7c36d08199a531d49b2f8a1c46d1db22d02"),
		new("item", "renaissance_furniture_warehouse_dock_cask_rinsing_vat", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "60611235f7804513b12a8f756f288b62e0856903e637f7941b90a69313a75c09"),
		new("item", "renaissance_furniture_warehouse_dock_dockside_counter", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c33efc660f821f7b4bae0d3474fc3d12739cee305598f72ae5103dbe0c779c99"),
		new("item", "renaissance_furniture_wer_tall_drawer_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a13b4b166d846ea5fc28857de1587b9ab1063b327877b5bf4dc3acaeb2a30563"),
		new("item", "renaissance_institution_full_cowl", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f18a6c45d5286cde6e97211eda64e8da03c92cf67eff83e0566af97d34cb544"),
		new("item", "renaissance_japanese_quilted_sleevelessvest", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "342b4df95d413c90bb56ec1476e9d1ccf1cb95dc7bd7ed5194281004a128b45c"),
		new("item", "renaissance_jewellery_aca_circlet_463", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d31dc6b8ac1afac3b022ec2ba9e76c2e7b6020f78632b4359cd19fefb52f2a84"),
		new("item", "renaissance_jewellery_aca_prayer_beads_471", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "81f3177c9d1ae10f217fa365e609148442ec534b0eed423ceeedd98f88115edb"),
		new("item", "renaissance_jewellery_aca_waist_chain_465", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "87dd087e5fc85a0f428e5254ebb88e40739af82fdf892869631252a0c0c5c644"),
		new("item", "renaissance_jewellery_car_devotional_medal_652", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a864073b1d69f4bc7ca5be6a056e91b6da057bbabf2064c8fb4586471c36264e"),
		new("item", "renaissance_jewellery_car_diadem_644", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d0c6a562d748c90bdeaa2dac73851dac86d8f37ec6702f127a417077b08769aa"),
		new("item", "renaissance_jewellery_car_pendant_633", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6973171ab546d1cc0ad028e4ed5dfe21186c83c481da749592819ff43be03710"),
		new("item", "renaissance_jewellery_car_pin_641", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3c3627f9847dea7bb7a16e9fbc39e16d2b82673ecddf13a34a86e2819e576551"),
		new("item", "renaissance_jewellery_car_portable_panel_659", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9ac26623363c2377320bf3405b432da276a2ecf7ea5f3c68bd3b4a75c62b754d"),
		new("item", "renaissance_jewellery_car_temple_ring_648", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a331bd6a1813c794acfa16457d7505a3369e396bde64e18cd470bae72e34ec5a"),
		new("item", "renaissance_jewellery_cef_badge_137", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a7e7b16b8694066b8b06b06e430c636bd465bac572a787a7d8bc267d5b59d85"),
		new("item", "renaissance_jewellery_cen_prayer_beads_81", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "12cd6ad031e932cd9f407b54b6665e224352056da8da379629a551b17b594750"),
		new("item", "renaissance_jewellery_col_devotional_badge_713", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c99cdf8f4b9d37aec62551eaa115dd18b2a501bd0005ba3ceb823affbc205b0a"),
		new("item", "renaissance_jewellery_col_processional_ornament_720", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bda42b8d492be5256edd1585deeb085e6c13929a7c8e7fc92abd9527d3ad61e5"),
		new("item", "renaissance_jewellery_col_ring_691", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "95684394fe6c207a665227c6d89cdff0cf0f983941c26ec4a80b19beb2559c89"),
		new("item", "renaissance_jewellery_col_signet_ring_692", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "666487a524b2f9494ae42606700f0da994616089a6d4b3eb9f5a2d3513aceda6"),
		new("item", "renaissance_jewellery_common_armlet_217", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "953c844bf6b856167d0d8f8ab7b7fb05bab44834040e2f9905a501e32a4458ab"),
		new("item", "renaissance_jewellery_common_armlet_97", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2795a3b31b1749856f93b70620df3ffce1e5f46d2dd84f027d0a8bfcaea076e1"),
		new("item", "renaissance_jewellery_common_belt_ornament_76", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae37ea8010b9fd174788611333d63b89522be968713e098510f01c0f7d6b3bd7"),
		new("item", "renaissance_jewellery_common_brooch_220", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "db7cd05703310402f815d49fb77658646597d464662a65faca08ee8447c437b7"),
		new("item", "renaissance_jewellery_common_circlet_193", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "29a290ca3036af6e4c2676efb903f027c006cd4709d57e3337913d028e3c17de"),
		new("item", "renaissance_jewellery_common_devotional_badge_53", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6d29ab594fe2e7b341b4b2ed7422d81c2d8f420e392bb75369274224f3a63a01"),
		new("item", "renaissance_jewellery_common_diadem_164", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e9973417d555aa51d767a32fe39498104d65d6a772863bc5b72f57a4c54d5ed"),
		new("item", "renaissance_jewellery_common_earrings_39", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "95ad87ebefa79dcba49e08a2dd55f5ab6b0ac7552a716b98093242ff3b12b39b"),
		new("item", "renaissance_jewellery_common_ring_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f74d3efa0c01d2208a01d62462f64db430db5d14d8142a72cfb117f5d06a523d"),
		new("item", "renaissance_jewellery_eon_devotional_badge_173", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "642210ef0674e7877842f7f549844d55e258f74c81167cd4c618d427a19269df"),
		new("item", "renaissance_jewellery_ind_brooch_550", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd598d00bc582254ab191e0a0bea8b18fc1c22f9021c6303024556d3aa7cab9d"),
		new("item", "renaissance_jewellery_ind_earrings_549", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e9ec43854d8043a5a93a1a7cf2951fa8db065ad45376b832591eee8664f116d3"),
		new("item", "renaissance_jewellery_ind_prayer_beads_561", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "446c4d812e397ae102d64548175f42424c84ea07016cefcae59e4f47a4ed2b0e"),
		new("item", "renaissance_jewellery_jpn_ring_301", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b4cfb220ecbc9bb5140d4635d2da16898abf986db3002c60d1b33b949f4b51ee"),
		new("item", "renaissance_jewellery_mea_ring_331", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "80cfc135b70e92e36b274459688149fdd77d9ae0ceee314f3ebc9bf35318d805"),
	];
}
