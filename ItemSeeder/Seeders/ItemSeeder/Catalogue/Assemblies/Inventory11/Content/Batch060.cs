// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory11Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch060() =>
	[
		new("item", "renaissance_furniture_jpn_writing_table_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d642cbc00085045eea715328057d996be0861419f21b24858b98ebadc2af8124"),
		new("item", "renaissance_furniture_mar_open_display_shelves_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b8fb2432292948b21ba34530e16a189b31e40ffef4032da396b4cf361a8d9f6"),
		new("item", "renaissance_furniture_mes_offering_stand_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ecb9523c805bf563ae96bc8fee2afd02c3f4893a245e2dfbdfe73f8b22a1005a"),
		new("item", "renaissance_furniture_msea_corner_table_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ea7277ea55a5f4e3b9d6b4571d673a6d57d137c35c489524075d182c1d3f2e14"),
		new("item", "renaissance_furniture_msea_large_storage_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2edb5068803489db99aeda9abe5cf4c81fcc02f6e5e918793b0514dc9cc19713"),
		new("item", "renaissance_furniture_msea_low_drawer_chest_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9ce7f63786fcaf36d040fa7db75fe99efe221d869ef80dbd8dec65e08e24c120"),
		new("item", "renaissance_furniture_nac_armour_plinth_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "03712928f820370339876fd6926064c9c5203f5d99016c00306244b10b347158"),
		new("item", "renaissance_furniture_nba_harness_stand_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "55c6a41a085fbc7fa19a8215463ef8a0dfc0b33d5156cb4421b010d955ee88dc"),
		new("item", "renaissance_furniture_nba_lock_fitted_nightstand_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b35d1953e2845c8b12bcb31783f6f668b583cf821919ac8c793fb270f30dc0c"),
		new("item", "renaissance_furniture_ott_nightstand_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9fc8a46bf7c535e0e20b33bccf56eaa1e35f14b106352627a17e57b3d572cf09"),
		new("item", "renaissance_furniture_ottoman_bazaar_counter", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e147cb0295941952014a98ab10f6ef07c2e074541ff890f0d9e0e18e0f403aac"),
		new("item", "renaissance_furniture_rse_large_storage_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4443c853703788bd646221f816520c83cbf5c5f48fbeb2a81c54bdbac43417c7"),
		new("item", "renaissance_furniture_rse_travelling_wardrobe_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "99364f4161f5b8e3d8d29fa07c9a3eacee2258424ee1c18136a7b7f7397e9114"),
		new("item", "renaissance_furniture_sas_secretary_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6084e5d14fba8cfb94680d75adcb3f46116475bf6cc65937e10f8507ef7b7510"),
		new("item", "renaissance_furniture_sas_textile_display_case_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "61ee879e60098d75d0d4131c28c4f2817657897186b0c7effb8274e6e5e6b54c"),
		new("item", "renaissance_furniture_sem_glass_front_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a047fe03fdab8351791b2eb298aadd14f4569f74efcc145aaad06fe6e7feb833"),
		new("item", "renaissance_furniture_sem_writing_table_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8a7742149ff2cb3c6c584d501ed9d85006cd69a67bc0c100af4111014edf980"),
		new("item", "renaissance_furniture_southeast_asian_port_bronze_vessel_rack", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "af46507eef78fb772f2ce180dac99f5cfb5f9e5c2a249b12d2344b5dc039abc2"),
		new("item", "renaissance_furniture_tavern_inn_bar_counter", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6549fa94ca4b7c06f4720e0fc4c59eaa67c8e405ab53fc8e1ed40f51b24dfdcf"),
		new("item", "renaissance_indopersian_sidefastened_jama", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "264bca6d64f060f78d4b27a1e7ad33d54560e4ac27dcc0cd0a342db64d11386f"),
		new("item", "renaissance_institution_chasuble", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aeb118630fe227580a4add11547262f10133e33705f11155e4c128f7d3a75b92"),
		new("item", "renaissance_institution_monastic_habit", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7c6735f09b19ba28a453c2840677e507cb42432c89734416318316dcbe6cf2a"),
		new("item", "renaissance_japanese_splittoe_socks", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "168b188cea1f0fcbd6321b7ba2161f57fb09de0daf941f36e60830b4d76368c9"),
		new("item", "renaissance_japanese_woven_strawcoat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f66dc8ce506c8ff803207af02af66b882fc3a86f5d400888426564d47ff9618"),
		new("item", "renaissance_jewellery_and_pendant_603", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e1cd60ee63f5f258b531a230a26d9a5d236484c566403956485ce39071de1b60"),
		new("item", "renaissance_jewellery_car_belt_ornament_646", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0350c258fa2a4cc4bfbd01f0e2fec03b849f7aeac9fdee7d6ebfed03959e5e2c"),
		new("item", "renaissance_jewellery_cef_devotional_medal_142", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f61e17a15368b9f173b9fed5d1084257eb52e68436d8657736e584987a8e7ae1"),
		new("item", "renaissance_jewellery_cef_portable_panel_149", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b755d17653a05b526b1703749bf3158f091e5ba2802a0e28f8337985dcb83440"),
		new("item", "renaissance_jewellery_cen_bracelet_66", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9713c882461d7d15a50bea947587de3d711b38ea64ce7bf04b27956464de991c"),
		new("item", "renaissance_jewellery_cen_brooch_70", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b1080b3bf51f4a6bb1ea4de4ec1cfbb5d42094149bf3dff9799c0fdb003c19c8"),
		new("item", "renaissance_jewellery_cen_hairpin_72", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "275b5a2db5017a81bc2baec48e9ce2bff59721220e2da9eed005df4e9e323f65"),
		new("item", "renaissance_jewellery_cen_prayer_cord_84", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ca2111f8a9371149a24b1766afbef785938da7a83af7ee1100bc8cd840e239d"),
		new("item", "renaissance_jewellery_col_incense_holder_718", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f30350dbf04458af2a2d713fcb75fb3a8f95517fc8007a447eb35fabcc6fca91"),
		new("item", "renaissance_jewellery_col_offering_bowl_717", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "53c88da6871ca48764057c6b381dbbff5216df91e4b04df63e6dcb2bd39f32aa"),
		new("item", "renaissance_jewellery_common_anklet_68", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec3d270f1f71fd2ff9602cb3fe3d96618594a2c57660a789937ecab988583c76"),
		new("item", "renaissance_jewellery_common_armlet_187", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f5b02b2a5d7b164c5a1f2803f9ac51693ed772a6afc230f3497d3c48ba017130"),
		new("item", "renaissance_jewellery_common_badge_77", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "35b79211d7db3bf5cb53d2d941494697d148e1b0b3f421f5bea9302ceb261169"),
		new("item", "renaissance_jewellery_common_bracelet_186", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c4dfbb19ceec860c1464925c29b8dec21334d679950dae97991e5d84b60c7ef1"),
		new("item", "renaissance_jewellery_common_bracelet_216", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b9cb59fcbdcc448f3749e0606387b890658aa699dcd043987a620dc58215427"),
		new("item", "renaissance_jewellery_common_devotional_badge_143", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ff9702a5eaad1cb83d8e740677c0b58dca18bb2a29ede1aac9aa150e612d9875"),
	];
}
