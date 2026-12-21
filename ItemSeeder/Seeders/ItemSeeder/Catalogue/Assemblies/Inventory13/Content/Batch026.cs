// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory13Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch026() =>
	[
		new("craft", "Writing and Administration/make paper sizing brush", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_paper_sizing_brush"], ItemSeederOwnershipPolicy.StockAggregate, "403d254d84a2616a093520e8d7cb0d1cae0ffb3f7ed0e53ac706ff0c3e677985"),
		new("craft", "Writing and Administration/make papyrus account sheet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_papyrus_account_sheet"], ItemSeederOwnershipPolicy.StockAggregate, "ee5febc1369a998d3c0be8f33961c6aea5b6bd439c253475f3387f18995fd095"),
		new("craft", "Writing and Administration/make parchment label tag", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_parchment_label_tag"], ItemSeederOwnershipPolicy.StockAggregate, "627fa621e1a5af2f9b07fada46d4d83313938749a4eb0706b0732e603191d68b"),
		new("craft", "Writing and Administration/make plain quill pen", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_plain_quill_pen"], ItemSeederOwnershipPolicy.StockAggregate, "f52c06fbed3a3b624a55a41ad8db279006bb077b8bd6d1a5c45140d569ed7702"),
		new("craft", "Writing and Administration/make polished stone inkstone", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_stone_inkstone"], ItemSeederOwnershipPolicy.StockAggregate, "1b5918fb5da315f66ef1d035199a1815e83a1e94300ca44e3daff86bbd098d88"),
		new("craft", "Writing and Administration/make rag-paper codex", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_rag_paper_codex"], ItemSeederOwnershipPolicy.StockAggregate, "c569b6df3f806312e28352b1f59a8f050f31319cf43a6a60fb755a75f96606f4"),
		new("craft", "Writing and Administration/make school tablet case", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_school_tablet_case"], ItemSeederOwnershipPolicy.StockAggregate, "e8621179d1038572a83413bdc1fc6d560fb75caee3b2f3da41f0f14110dd92e4"),
		new("craft", "Writing and Administration/make scroll label tab", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_scroll_label_tab"], ItemSeederOwnershipPolicy.StockAggregate, "aa386f51a173e9c64fb50ca122727eb7af1ed5cb3d98def8171dbad79a89bf16"),
		new("craft", "Writing and Administration/make small writing desk", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_desk_drawers"], ItemSeederOwnershipPolicy.StockAggregate, "30b045e3e0145fb210134e469be823573c448cfb8fe3e36f57d9227c25f8be46"),
		new("craft", "Writing and Administration/make wax-sealable document box", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_wax_sealable_container"], ItemSeederOwnershipPolicy.StockAggregate, "11292f59655cbcb8624bf75740869cc89a9385d0aa8e0a010a5324d18ba4a356"),
		new("craft", "Writing and Administration/make wax-tablet pouch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_wax_tablet_pouch"], ItemSeederOwnershipPolicy.StockAggregate, "bdf4edbf4c940cf75007174c5661660950e16077c0f3b1a4efc9e4373e233bde"),
		new("craft", "Writing and Administration/make wooden writing tablet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_wooden_writing_tablet"], ItemSeederOwnershipPolicy.StockAggregate, "37fc6a069bae7df630d91394117d2c3d9bdfa1dd2c97da7cc0c47924549fe539"),
		new("craft", "Writing and administration/bind brass seal matrix", "crafts", ["renaissance"], ["item:renaissance_writing_seal_matrix"], ItemSeederOwnershipPolicy.StockAggregate, "2e381b40026dfc14eb400d1d068e247c7cf0d33261148ac7619f94041ac1f24f"),
		new("craft", "Writing and administration/bind broad lacquered household document chest", "crafts", ["renaissance"], ["item:renaissance_furniture_japanese_ryukyuan_document_chest"], ItemSeederOwnershipPolicy.StockAggregate, "1815a6242cd2acffa55d3c35be495cd33c581c448934d9441c51b50c5870752e"),
		new("craft", "Writing and administration/bind chased brass cloth-bolt document coffer", "crafts", ["renaissance"], ["item:renaissance_container_eon_trade_document_coffer_01"], ItemSeederOwnershipPolicy.StockAggregate, "aecee20e6cf4b17e6ba1cae46f4a7d8610bce52c8c0bd7b4ccd37b5a0f544723"),
		new("craft", "Writing and administration/bind folded birch-bark document box", "crafts", ["renaissance"], ["item:renaissance_personal_atlantic_contact_birchbark_document_box"], ItemSeederOwnershipPolicy.StockAggregate, "1b2d96e874faad03168c07261ad37b05f39159a7e3a56ccf1d6e9f6114a45d60"),
		new("craft", "Writing and administration/bind low East Asian writing table", "crafts", ["renaissance"], ["item:renaissance_furniture_east_asian_literati_writing_table"], ItemSeederOwnershipPolicy.StockAggregate, "09bebe9212487b1b2a9cdfbf98e7eabdaba335a19e2220514c61406e5a737230"),
		new("craft", "Writing and administration/bind octagonal raised wood writing table", "crafts", ["renaissance"], ["item:renaissance_furniture_mes_writing_table_02"], ItemSeederOwnershipPolicy.StockAggregate, "f759ed203172947bea17714e69ba0b1fb7025618fc714d1532e3af559b80c5c8"),
		new("craft", "Writing and administration/bind shoulder-slung Red Sea document case", "crafts", ["renaissance"], ["item:renaissance_personal_sahel_redsea_indianocean_rolled_document_case"], ItemSeederOwnershipPolicy.StockAggregate, "ba5df6976329f3ea7308a4d583131dd7c2d998e37fbb9d7f1fd1b3fc9ae6307c"),
		new("craft", "household/medieval_heat_east_asian_cast_iron_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_east_asian_cast_iron_brazier"], ItemSeederOwnershipPolicy.StockAggregate, "af31142599939b04183c6546e8b235c9c1a1ceacf15b74b581cccc18d63ec6e3"),
		new("craft", "household/preindustrial_household_charcoal", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_charcoal"], ItemSeederOwnershipPolicy.StockAggregate, "c1d202b7e101efc245a7bf9f6d4a4c3d73be3705a07373d2fa07a3455ce077fa"),
		new("craft", "maintenance/hammer_haft", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c6c76eb254ee7f281608c86a842bffd797a65ad6b807a87318f2f6fb6b789f97"),
		new("craft", "staples/coarse_barley_flatbread", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_coarse_barley_flatbread"], ItemSeederOwnershipPolicy.StockAggregate, "52994df1a74ea46713066eaa198a9ecab93764820bdbd3267a9509d839d0e8e9"),
		new("craft", "staples/egg_glazed_festival_loaf", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_egg_glazed_festival_loaf"], ItemSeederOwnershipPolicy.StockAggregate, "6b80893b27445370370518642ce480caceb1944a18d714d2d6c99d719baf43ed"),
		new("craft", "staples/fresh_churned_butter", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_fresh_churned_butter"], ItemSeederOwnershipPolicy.StockAggregate, "18f8f7f3fc6d3824551faba589080ad1a01e5885760e25ec98c02fc1d025ed3a"),
		new("craft", "staples/hard_boiled_egg", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_hard_boiled_egg"], ItemSeederOwnershipPolicy.StockAggregate, "d7beec38eaeabe9fe6033e6774672b7848d360056adf876232d503e211dd3855"),
		new("item", "antiquity_acacia_linen_stand", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3fef209cba971744bc80e4b45f16413ab2af40aaa7faa9bce03c442487c87c5c"),
		new("item", "antiquity_accessory_anatolian_curved_sword_sheath", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "27a8682b4c90b59ef8c2a30b4e9760de237f86377bd8715351cb8c5a29f7ddeb"),
		new("item", "antiquity_accessory_common_lead_bullet_pouch", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "13ecb1bba15652a978b4f613be93d138bd0fecb9c857542470f73eda8531b13a"),
		new("item", "antiquity_accessory_persian_akinakes_scabbard", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "40d56db8999b454000ef4b2c0fa06ef5549813b4a07e6b66ac780586f4bc075d"),
		new("item", "antiquity_alabaster_kohl_box", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a6ea9c06fc14b025b9d96eab73b7bddfd96a6bd3a91d4fa45e5d9999850d487"),
		new("item", "antiquity_ammo_common_field_point_bolt", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f99ca77d1caae692c59fdc3ebbf482f35414158198e91467c6c6b2ff61877f20"),
		new("item", "antiquity_ammo_persian_reed_arrow", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b30104a055068c32f26b9ff180afd529273866fb71cddeb42953e83ccb7ae5a"),
		new("item", "antiquity_anatolian_fine_painted_linen_cuirass", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2518f2c708969cf65eaea93e84579cb83a550330d1274b868203830ff5eea65b"),
		new("item", "antiquity_ash_armour_stand", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ce1fd92c486aabe962fa2b04c1c39787b818d1bd1125bf116da7e4f12bfcbcb"),
		new("item", "antiquity_bright_linen_trade_pouch", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a931129e6ddfc6b81789a371c68f68b724b31a1361bcf959e094622da9db671b"),
		new("item", "antiquity_bronze_hook_hand", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1e10cf3540521b43399b7f47ecfc5f3303efd1759d5d8cbd43bf6f1c3b12be90"),
		new("item", "antiquity_bronze_lever_door_lock", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d18f6059669a5eefab08d6c5f076f3ce6845f2034d3ef30b5209a446429fb26"),
		new("item", "antiquity_bronze_plaster_trowel", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d7f8be9ca2d74a15616043bc98bab087bcdab2448dc7e2b5b3254fad7944f9ed"),
		new("item", "antiquity_bronze_standard_weight_set", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4324386e007d1d637110a1aa6b4faa8a83e9b588c91f432502e8cae89e3de1e4"),
	];
}
