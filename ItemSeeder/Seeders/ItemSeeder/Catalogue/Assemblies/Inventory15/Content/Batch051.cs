// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory15Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch051() =>
	[
		new("item", "medieval_military_broad_war_sword", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d6b2bf14941943c6ce74f3d1a00f3a40cdad2ccebd59d83b6af562aeea73d46"),
		new("item", "medieval_military_fine_bolt_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac26fa9bd45fdb5bcac0f1c9fabb88347d321503931ba3c5d1db3e4016e3261c"),
		new("item", "medieval_military_fine_broadhead_arrow", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ab0a0ca698563589fe2045be4dd9cc110a58828f857c997fb07d37595a84a6d6"),
		new("item", "medieval_military_fine_polished_dhal", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c1821e4fa56a54815af471a7779d426c68a2913863e8481a8abd50fc29a2719c"),
		new("item", "medieval_military_fine_riding_mace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e312f5b608663d86f73313dbee2e39abd131114390937baf44ee363035dbc052"),
		new("item", "medieval_military_heavy_war_longbow", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ad51480aadeab796daff92fda5811cd1949a5650c7f532e8f8fe5dd1e2084bb0"),
		new("item", "medieval_military_leather_dhal", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cbff9aa5d07ae8ff1ead7364447ad231070ec63ae92b2ab9da57b20b3a22aa1a"),
		new("item", "medieval_military_leather_faced_kite_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "413e8e0c2d220371d7261c20dbf1de2b77d692bce2f053722c55eca064cef448"),
		new("item", "medieval_military_leather_scale_vest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb0ad2e2fc23fc987761d828718b4fc9fcad6f2ac734affa303358f99b92ec08"),
		new("item", "medieval_military_leather_war_cap", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e6df37703c065fbca9b9731313159505e7fb8950522a82c73db49f07820db908"),
		new("item", "medieval_military_mail_armour_stand", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b36bab3e33af3674fe029962fc657a9c99639b16cc55699f085166b95b9a42e9"),
		new("item", "medieval_military_mail_chausses", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a750efcde59125b25015445835f032527eb3270f2aa3d00d6a45b82466637ee9"),
		new("item", "medieval_military_mail_upper_arm_defences", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5120220bb5aa7de21b8d33bf587d5c06ebc6117a0f0fd0b8156f20ab602b21fa"),
		new("item", "medieval_military_plain_short_spear", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1ca46cdac8dcd7e81b148cf6c016178b59c945a32a15b3b71d47b5a5ba9c42d6"),
		new("item", "medieval_military_plain_staff_sling", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6e794cc29fcdd83348c488b6347c618f4bb32a93a0f1a2e593adff74e5dedf09"),
		new("item", "medieval_military_rough_wooden_bludgeon", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "52d04c39791f2558213b067839064499661e8c4657ac34bd45a9d9c8cfc59d08"),
		new("item", "medieval_military_splinted_greaves", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dedb13811f35b50d9cdfaea803d26275d4aea96ba1ee97e26df8ad2cd1fe3ef9"),
		new("item", "medieval_military_staff_sling_ammunition_satchel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d29f69e8352ffbc6ef668e76516f87f714ba281946eb91e544aff4741d489c42"),
		new("item", "medieval_military_worn_fighting_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8da0a7b86d96a74ed271d34e56c12de732e433c70501dd92400192eede51307d"),
		new("item", "medieval_military_worn_levy_spear", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1628b7f08ae8c7632bae26af3105e39d00a64da65cb8fada94cddb7cf4c7e3a4"),
		new("item", "medieval_northern_sacred_post_panel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "511dc7a2a4c8ed4e06dc13cfd6ee1f4b3023359cc6d39f606603839a8cb87dfa"),
		new("item", "medieval_penannular_bronze_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "07c6e7e5496c2df28f8732a5e8bfb8d973b72f1e9fde2984f55b0c944b80cf65"),
		new("item", "medieval_religious_bronze_incense_burner", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0861da1078e3a603081e46d5023f488c45ed39cb6b462ff99785609a03e8d201"),
		new("item", "medieval_religious_lamp_tray", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6d0fa1e3d0a3f210e0faed43771ff9f05ac86c5b51d504ec15ea037466198730"),
		new("item", "medieval_religious_long_altar_candle", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b58008a42867fbf1c9c3dcb290b636801867a07ecacb06ee47320aa7b003fe39"),
		new("item", "medieval_repair_fine_ceramic_mending_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "df7df671e583100313fa588bdade761345dbe95bbb9c27d764aba13b57992791"),
		new("item", "medieval_repair_fine_cloth_mending_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b96e01639a6ea095715b14fc66eb7ee9e1e89156e3189b6a6b29d4d5d6fd9b32"),
		new("item", "medieval_repair_fine_glass_menders_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8adc9bcf729326fb654def480768e4b2b7a798c498e30d3db68c432fb65059a"),
		new("item", "medieval_repair_rough_leather_repair_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a631316bbceeb1def20a3514c262fcf48aecf261695ba4ea2fed56361577f109"),
		new("item", "medieval_rough_wool_gaiters", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b5d663e0c4b1ec9a493beefdb708016d0a4439023ce346f1940158a6fcf9818e"),
		new("item", "medieval_shared_hatch_hook_latch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "38c3e950d9410f10ce50f03cb23402ce6e1b5d5284e44dbcc1add3feb86f4248"),
		new("item", "medieval_shared_keyhole_escutcheon", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e9b163cff286ac39dc65bfcd2b600141bfe684f28b1c2cba9938d13686e26047"),
		new("item", "medieval_shared_master_cut_warded_lock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b5c8b8682f3bd182205786c56056f5edec2e9f673633c572383b40c7719045d8"),
		new("item", "medieval_shared_stable_door_latch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "db791b52170ae54ef60c759e1142b50f6870f758dd1e3d09c86be669e16fa2e1"),
		new("item", "medieval_silk_dalmatic", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ab160352bca41f6ca0706d9e0dd06f70a60ccd850dd5b2168fdbe97a587174c0"),
		new("item", "medieval_silk_hair_ribbon", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "af2c298afa23c1f536d642763e3b6b500773aafae34aa508f3a7c1ea9b835518"),
		new("item", "medieval_song_shopkeeper_robe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9550bf507636ba3bf1fa40f5154d88729193b384803ca10177e0a99dccf25184"),
		new("item", "medieval_song_trousers", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "80f90182f5175a17c09b0502aebdb583b2d096351327259d7a51a5c845dfb775"),
		new("item", "medieval_song_work_shan_jacket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5c6d50d5398a362538b52bfcf4328ca53f0fd58e629d3cb297e391f1b41af12b"),
		new("item", "medieval_south_indian_chola_sandalwood_jewel_cabinet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ebd8de9ecea925b221c1ea6800e43c851cf23dcacf1003054a5622c677a2e9f"),
	];
}
