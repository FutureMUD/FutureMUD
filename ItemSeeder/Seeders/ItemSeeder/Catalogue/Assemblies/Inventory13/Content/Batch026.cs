// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory13Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch026() =>
	[
		new("craft", "Writing and Administration/make paper sizing brush", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_paper_sizing_brush"], ItemSeederOwnershipPolicy.StockAggregate, "e822f9d630c93fa518c32a788b04c4317df48e6d8a43b578c9dcd9aa9da1b8cd"),
		new("craft", "Writing and Administration/make papyrus account sheet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_papyrus_account_sheet"], ItemSeederOwnershipPolicy.StockAggregate, "41ce0465cba5bb0aa69f33f20bb1ce1969c505bfd317bddbaf3bb6d66279ceeb"),
		new("craft", "Writing and Administration/make parchment label tag", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_parchment_label_tag"], ItemSeederOwnershipPolicy.StockAggregate, "ee3a6bf18c19b6a6a61183673c6865ebbf0f5eaa64a887f18c5a2b4b0f751c27"),
		new("craft", "Writing and Administration/make plain quill pen", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_plain_quill_pen"], ItemSeederOwnershipPolicy.StockAggregate, "c28715d06013ea0b94964829fc732db332b0fca1090a0c478224dce3249ee665"),
		new("craft", "Writing and Administration/make polished stone inkstone", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_stone_inkstone"], ItemSeederOwnershipPolicy.StockAggregate, "af55688c5d862c710c327c39ff8d1d0f963eaae907838d2f3d94134826d6af2f"),
		new("craft", "Writing and Administration/make rag-paper codex", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_rag_paper_codex"], ItemSeederOwnershipPolicy.StockAggregate, "7b52f93ab294c76646df6c9f6f6255f9130ab2b3972d02a3f28c539210197ae5"),
		new("craft", "Writing and Administration/make school tablet case", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_school_tablet_case"], ItemSeederOwnershipPolicy.StockAggregate, "5c71c48e7eccf887330bf9bce9f80470d1a103682f2b7f5a1a59a9ef320ee2cd"),
		new("craft", "Writing and Administration/make scroll label tab", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_scroll_label_tab"], ItemSeederOwnershipPolicy.StockAggregate, "192b23d14daddf3ac229c320fb21e2b303aa203bfc2e81ce78216ec7f7b1e58f"),
		new("craft", "Writing and Administration/make small writing desk", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_desk_drawers"], ItemSeederOwnershipPolicy.StockAggregate, "5d65329f2c8647019eb23f547f5fa62ea3cce6780284224607e87f8bd30584fa"),
		new("craft", "Writing and Administration/make wax-sealable document box", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_wax_sealable_container"], ItemSeederOwnershipPolicy.StockAggregate, "05ba65988304244cf528744feba64fbff7b8cdad88b18d791c83520b86c05898"),
		new("craft", "Writing and Administration/make wax-tablet pouch", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_wax_tablet_pouch"], ItemSeederOwnershipPolicy.StockAggregate, "b01c435dd9e22825b506166f8d447459096c44a78bae81e2fd6fb7e17dd541d8"),
		new("craft", "Writing and Administration/make wooden writing tablet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_wooden_writing_tablet"], ItemSeederOwnershipPolicy.StockAggregate, "860efde20d1fa63b2ae46b2f4d56a56e0758303902101092871ae499c1a61dea"),
		new("craft", "Writing and administration/bind brass seal matrix", "crafts", ["renaissance"], ["item:renaissance_writing_seal_matrix"], ItemSeederOwnershipPolicy.StockAggregate, "be1268eb1deb9b9ca60a077b690dc96b27658c184dd1513db792ed2fb59364d3"),
		new("craft", "Writing and administration/bind broad lacquered household document chest", "crafts", ["renaissance"], ["item:renaissance_furniture_japanese_ryukyuan_document_chest"], ItemSeederOwnershipPolicy.StockAggregate, "8d95ef0bdc7a6769321f8a3b974a686989a85242c755e31b1edc19fa4911e521"),
		new("craft", "Writing and administration/bind chased brass cloth-bolt document coffer", "crafts", ["renaissance"], ["item:renaissance_container_eon_trade_document_coffer_01"], ItemSeederOwnershipPolicy.StockAggregate, "90b4264b3bb12274b10a31c6fdf9281be983655804e45d49cd65687ef571b65d"),
		new("craft", "Writing and administration/bind folded birch-bark document box", "crafts", ["renaissance"], ["item:renaissance_personal_atlantic_contact_birchbark_document_box"], ItemSeederOwnershipPolicy.StockAggregate, "c6c827676d2a16c7b369db87e6b71228de862405531cfdac166ee3a005671bb1"),
		new("craft", "Writing and administration/bind low East Asian writing table", "crafts", ["renaissance"], ["item:renaissance_furniture_east_asian_literati_writing_table"], ItemSeederOwnershipPolicy.StockAggregate, "ca1d8af3ec1084faa4e3af0e2d9c4d4b36ab414fb7939e67685d0ea066d18078"),
		new("craft", "Writing and administration/bind octagonal raised wood writing table", "crafts", ["renaissance"], ["item:renaissance_furniture_mes_writing_table_02"], ItemSeederOwnershipPolicy.StockAggregate, "9f37c9c5d46e5fce375438755c438fe9cc704e8a9671650d25a61ac241c952ae"),
		new("craft", "Writing and administration/bind shoulder-slung Red Sea document case", "crafts", ["renaissance"], ["item:renaissance_personal_sahel_redsea_indianocean_rolled_document_case"], ItemSeederOwnershipPolicy.StockAggregate, "b29243db787fc015038160f99b18e4c8a331b92cf47a3a6e85ee497ea064aeae"),
		new("craft", "household/medieval_heat_east_asian_cast_iron_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_east_asian_cast_iron_brazier"], ItemSeederOwnershipPolicy.StockAggregate, "8df042b589d7e978b3672a831d686e077cf7ac2a314e14e36ff7273b3f2e6831"),
		new("craft", "household/preindustrial_household_charcoal", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_charcoal"], ItemSeederOwnershipPolicy.StockAggregate, "9cc74963fbccf90a36270dce1c80789401d038ed7862d962e44e028f123ac1e4"),
		new("craft", "staples/coarse_barley_flatbread", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_coarse_barley_flatbread"], ItemSeederOwnershipPolicy.StockAggregate, "eca969a6a8e29af893fc616668ed18db34b9024c30ddfb62adb031969e714cfd"),
		new("craft", "staples/egg_glazed_festival_loaf", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_egg_glazed_festival_loaf"], ItemSeederOwnershipPolicy.StockAggregate, "cba92d8caba39eae6fbc3b415e624d64d66bddd320ea9fd309adcec36a32a935"),
		new("craft", "staples/fresh_churned_butter", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_fresh_churned_butter"], ItemSeederOwnershipPolicy.StockAggregate, "30f9bd015498709d458331b2e02184db5f8a01ba20171dbbb85d7bb413afa900"),
		new("craft", "staples/hard_boiled_egg", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_hard_boiled_egg"], ItemSeederOwnershipPolicy.StockAggregate, "4536036336aeb27f4af0524ea3615aa400e6ebb80956ba9ccecc461867c45329"),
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
		new("item", "antiquity_celtic_riveted_iron_mail_shirt", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "90bdd23251c99d430316c7964b3673b00e4d8e1e2bc72e816e5052cb09e119c5"),
	];
}
