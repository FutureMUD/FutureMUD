// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch026() =>
	[
		new("craft", "Writing and Administration/make piece of parchment pumice pattern 2", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_pumice_piece"], ItemSeederOwnershipPolicy.StockAggregate, "15b0c69b8efbb59b9e8146410a8849bf90ae36853523d004f8da808b44b8ce9f"),
		new("craft", "Writing and Administration/make rag-paper scroll", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_rag_paper_scroll"], ItemSeederOwnershipPolicy.StockAggregate, "8767553095251fc7537099a3f87643f238d3a43b044238dc2b3ad1aaf0cd854a"),
		new("craft", "Writing and Administration/make ruled rag-paper sheet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_ruled_rag_paper_sheet"], ItemSeederOwnershipPolicy.StockAggregate, "969cd3b4cc08407fccef3b94be1906a3eb5489e15765078163c1e98f6e73456c"),
		new("craft", "Writing and Administration/make sealable archive chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_sealable_archive_chest"], ItemSeederOwnershipPolicy.StockAggregate, "4af3a437008fa8c7a2a0e86eae925de35aee3e94d28b8f07c9aac18814e8940a"),
		new("craft", "Writing and Administration/make silk manuscript wrapper", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_silk_manuscript_wrapper"], ItemSeederOwnershipPolicy.StockAggregate, "0a0db8dd26e994a5f3905820eb5aaec39269ed04665f68379b680dd70189482d"),
		new("craft", "Writing and Administration/make small archive box", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_small_archive_box"], ItemSeederOwnershipPolicy.StockAggregate, "dd9af65a3ac4e5664d2a616baacab0f8d214312fcda9c12f3e16695831470614"),
		new("craft", "Writing and Administration/make stone pigment muller", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_stone_pigment_muller"], ItemSeederOwnershipPolicy.StockAggregate, "1962b4adc1f46f1993f278973c34905e9d049f8e563add9148c7991d143998fb"),
		new("craft", "Writing and administration/bind broad painted lacquer writing desk", "crafts", ["renaissance"], ["item:renaissance_furniture_pip_writing_desk_01"], ItemSeederOwnershipPolicy.StockAggregate, "d4b1f908bc4e4149f422ef87584b9e48259c49938de3cc00b4e33f4ff3a1607f"),
		new("craft", "Writing and administration/bind buckled courier satchel", "crafts", ["renaissance"], ["item:renaissance_writing_courier_satchel"], ItemSeederOwnershipPolicy.StockAggregate, "5d86c6cd27b1c36a4d39922fbfa3577882183b392bde33b845d8690a64f18f8c"),
		new("craft", "Writing and administration/bind folding paper document wallet", "crafts", ["renaissance"], ["item:renaissance_personal_east_asian_literati_document_wallet"], ItemSeederOwnershipPolicy.StockAggregate, "91cb50ca838ce3a7f423daa4f34a1da1e4c1bb4464b44e7a4dc1f643ccc22d6b"),
		new("craft", "Writing and administration/bind low open-backed lacquer document drawers", "crafts", ["renaissance"], ["item:renaissance_furniture_eal_document_drawers_01"], ItemSeederOwnershipPolicy.StockAggregate, "b9d7ecaa6916ef49b01c63bd412618a1bc83df86f45cc9d26f8385a70ed9306c"),
		new("craft", "Writing and administration/bind plain-woven leather metal-ornament document wallet", "crafts", ["renaissance"], ["item:renaissance_container_and_personal_document_wallet_02"], ItemSeederOwnershipPolicy.StockAggregate, "6c4220a572ae42f6ef46a7591b101b6ad0ea774021749346995f56618bb0d515"),
		new("craft", "Writing and administration/bind quilted cotton bead-lot document wallet", "crafts", ["renaissance"], ["item:renaissance_container_ind_personal_document_wallet_03"], ItemSeederOwnershipPolicy.StockAggregate, "2f7c5835d4c37abf6c4770208761f494ccc0a264ef397e634f0ce151f9faa42a"),
		new("craft", "Writing and administration/bind sealed notarial instrument", "crafts", ["renaissance"], ["item:renaissance_writing_notarial_instrument"], ItemSeederOwnershipPolicy.StockAggregate, "125ef35d5152a64b537de860382ff71a5121f1d42a5c5348960c30d5ba990cf7"),
		new("craft", "Writing and administration/bind small slatted bamboo writing desk", "crafts", ["renaissance"], ["item:renaissance_furniture_mea_writing_desk_01"], ItemSeederOwnershipPolicy.StockAggregate, "02337d3b2b23a53fe054245b5f8a9aab2e784a1283f48bccd7370d57c2b4c273"),
		new("craft", "household/medieval_heat_wrought_iron_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_wrought_iron_brazier"], ItemSeederOwnershipPolicy.StockAggregate, "0028676230aa278d61753bffd7918f36bebdaffa5bd31d78a125b63a168503a4"),
		new("craft", "household/preindustrial_household_washing_soap", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_washing_soap"], ItemSeederOwnershipPolicy.StockAggregate, "7a8c75ad73298e9c5e5cab4737e38418d4ee04798ffd69663a4d7f345b2f16b3"),
		new("craft", "household/preindustrial_latin_friar_girdle", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_friar_girdle"], ItemSeederOwnershipPolicy.StockAggregate, "c4861545d1433fd219df488740a6e569a85f9aac5956b74b837b4d1d5a2ee3a7"),
		new("craft", "maintenance/awl", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "54eb532c13098d4fa6169552119aaeb3eb04321591ef3b8b6d9c18993d403c07"),
		new("craft", "maintenance/bellows", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "768d4064e5107fdff1389b02f8504d6d991be03834a2365368eac954ae9f4c38"),
		new("craft", "maintenance/hammer", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7d57f6b5f58f4bb3335b9aca9b393a58ea0596a96af472c3f578d94c81ac5c7"),
		new("craft", "staples/boiled_cabbage_wedges", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_boiled_cabbage_wedges"], ItemSeederOwnershipPolicy.StockAggregate, "5eacc25b63d0a2fc5a8731d921b8604d280f8361763dd1304edd3689d1f06c44"),
		new("craft", "staples/boiled_eel_coils", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_boiled_eel_coils"], ItemSeederOwnershipPolicy.StockAggregate, "a15abf28cfd7db127df2a65c3b717804f16e1540e949d8257b2a22d3470e4606"),
		new("craft", "staples/chickpea_and_lentil_stew", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_chickpea_and_lentil_stew"], ItemSeederOwnershipPolicy.StockAggregate, "4148fbb2ca8eeb91a3a1a23efc8e2f49ee36c7a45b8a1a1b1a6cf5d3cf729fb9"),
		new("craft", "staples/dried_pear_slices", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_dried_pear_slices"], ItemSeederOwnershipPolicy.StockAggregate, "95cf99d23a52142c41de008d7cc8ed2a9ac7924ec3ba8f9df150239290895ffa"),
		new("craft", "staples/onion_soup", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_onion_soup"], ItemSeederOwnershipPolicy.StockAggregate, "dcfb4ed5d403d252a4f09dc2d872a4c6483b7e6fb93288a0c19082b3540c2620"),
		new("craft", "staples/pan_fried_whole_fish", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_pan_fried_whole_fish"], ItemSeederOwnershipPolicy.StockAggregate, "34e8e7afa0b0636b5294d88e9b8c17c20d961c53558a588bdc7dc5a540224f74"),
		new("craft", "staples/saffron_rice", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_saffron_rice"], ItemSeederOwnershipPolicy.StockAggregate, "45aca3b4025ba1c3867dec1e7af0c24fec37b0088dfe86d591633bc6e8d25a19"),
		new("item", "adjacent_antiquity_felt_hand_mitts", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "49e3c7ef092101c0bb305d241218272fba4afcabd9d793a03a9acaf15c821da5"),
		new("item", "adjacent_antiquity_fringed_wool_mantle", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d009934cfc52c090ad8f7399baf8fe2fbc2750d2d4587b2d8ee80341a846790"),
		new("item", "adjacent_antiquity_plain_cotton_headcloth", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "07377acad8b0d6a6d96fb925cc90e505a37daee7ddd97033616ec9dc469fd0bd"),
		new("item", "antiquity_accessory_egyptian_linen_arrow_quiver", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "85c1e9b4e7cbee0f7f3f47c55a25807ea643db3ae08acd3ed232c7da53cac580"),
		new("item", "antiquity_accessory_hellenic_kopis_sheath", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7bc67d1c8fd117f000c99990dc93c1a81a6791d5ab38e2050e9b657eedc14831"),
		new("item", "antiquity_anatolian_bronze_greaves", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f46aa456b5cba2ed7b9af5162ac801b3db58e41c0620c9f0d2b2018cae980b58"),
		new("item", "antiquity_armoury_supply_counter", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e45976c6887e52d5eee583eec4b5860ccb5ff069dfa6766511a67afaf1a3fe7"),
		new("item", "antiquity_bee_smoke_pot", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ee0a2eca6cac070762efc3fca36e76bb6fd8fbf3350a01b2eb58cda6a816bb6"),
		new("item", "antiquity_bronze_forge_tongs", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "7aeae0a2f0031ee8e441529b0d2fe474e538b437fa92930e587fd0050d8a1182"),
		new("item", "antiquity_bronze_surgical_probe", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2ff16751f205d8acc38339ebd3fcbc84a9baa693e696246496606b5231e78bd"),
		new("item", "antiquity_celtic_fine_riveted_mail_shirt", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d1c7f54b501bb3fcd7c957da6ff4f16175922710faf04b6e65afc0f7b0c481f"),
		new("item", "antiquity_dye_vat", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f44350398990b47fed467ddae15491b835d8c6e632befd77c6bf1cfc17481521"),
	];
}
