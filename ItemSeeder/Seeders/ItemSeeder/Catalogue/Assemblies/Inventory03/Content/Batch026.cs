// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch026() =>
	[
		new("craft", "Writing and Administration/make piece of parchment pumice pattern 2", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_pumice_piece"], ItemSeederOwnershipPolicy.StockAggregate, "484c6d20fe55904c51900db69de1962f641a8e3153b42f7adc2ac0d49b333a38"),
		new("craft", "Writing and Administration/make rag-paper scroll", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_rag_paper_scroll"], ItemSeederOwnershipPolicy.StockAggregate, "2db9e7e4b36eddcab03b9df9840bba4a40ee89a54a38bd5035e060158724d280"),
		new("craft", "Writing and Administration/make ruled rag-paper sheet", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_ruled_rag_paper_sheet"], ItemSeederOwnershipPolicy.StockAggregate, "2f584488d65e506fd4cbde4c612e2252bac99adc057a5adf11c1c40718a28643"),
		new("craft", "Writing and Administration/make sealable archive chest", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_sealable_archive_chest"], ItemSeederOwnershipPolicy.StockAggregate, "bb91841ae927b34fb028772064bb1391f8a6a641be689781e4862d85feea47c7"),
		new("craft", "Writing and Administration/make silk manuscript wrapper", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_silk_manuscript_wrapper"], ItemSeederOwnershipPolicy.StockAggregate, "bad8f2866c2ccba243bb31be1166d145070152bb3ea740c707e5c3a16247a2c4"),
		new("craft", "Writing and Administration/make small archive box", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_small_archive_box"], ItemSeederOwnershipPolicy.StockAggregate, "96cf478d30fe00771888418edc35edcec71a4c9b48c0d17d80551a8b54e4f9de"),
		new("craft", "Writing and Administration/make stone pigment muller", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_stone_pigment_muller"], ItemSeederOwnershipPolicy.StockAggregate, "fc05cb804cc9e0a34ca2531e7bf254786b50023b2fefe4b052e09db9b5b59bcd"),
		new("craft", "Writing and administration/bind broad painted lacquer writing desk", "crafts", ["renaissance"], ["item:renaissance_furniture_pip_writing_desk_01"], ItemSeederOwnershipPolicy.StockAggregate, "ec04a72be27fc62c2368e85f1352dacc3ac830631446366595d77326b89fb0f7"),
		new("craft", "Writing and administration/bind buckled courier satchel", "crafts", ["renaissance"], ["item:renaissance_writing_courier_satchel"], ItemSeederOwnershipPolicy.StockAggregate, "4d9d713135a752d616514ffb89a66ba2c921b38e697a48329303fb0c48aeb959"),
		new("craft", "Writing and administration/bind folding paper document wallet", "crafts", ["renaissance"], ["item:renaissance_personal_east_asian_literati_document_wallet"], ItemSeederOwnershipPolicy.StockAggregate, "a69426a9c532ed60796d9b0ca810627e46d8045ed02f368d96663aa17845d039"),
		new("craft", "Writing and administration/bind low open-backed lacquer document drawers", "crafts", ["renaissance"], ["item:renaissance_furniture_eal_document_drawers_01"], ItemSeederOwnershipPolicy.StockAggregate, "43dc83d1b00070a735137bd5295a279d3a2c7e8b7b6a3db28a8eaf0fd7171136"),
		new("craft", "Writing and administration/bind plain-woven leather metal-ornament document wallet", "crafts", ["renaissance"], ["item:renaissance_container_and_personal_document_wallet_02"], ItemSeederOwnershipPolicy.StockAggregate, "26ee19a1d84e99d5d11047e1a4241b30d45c32ed0ea9aa399780ffa59f03f0e9"),
		new("craft", "Writing and administration/bind quilted cotton bead-lot document wallet", "crafts", ["renaissance"], ["item:renaissance_container_ind_personal_document_wallet_03"], ItemSeederOwnershipPolicy.StockAggregate, "bac08c03d1e11ac89367847d2f27c0dbfcebfd5e248339afc898145057f5eada"),
		new("craft", "Writing and administration/bind sealed notarial instrument", "crafts", ["renaissance"], ["item:renaissance_writing_notarial_instrument"], ItemSeederOwnershipPolicy.StockAggregate, "d16130f7c902eb9ea9c71fd2b9e0055063412cfc281571769df3bb93b0e0808f"),
		new("craft", "Writing and administration/bind small slatted bamboo writing desk", "crafts", ["renaissance"], ["item:renaissance_furniture_mea_writing_desk_01"], ItemSeederOwnershipPolicy.StockAggregate, "610422c3372b986d7092fc5024111189c9b84a1f3ceefc4e1c451f163e51a2ea"),
		new("craft", "household/medieval_heat_wrought_iron_brazier", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_wrought_iron_brazier"], ItemSeederOwnershipPolicy.StockAggregate, "37c30dfbfeccd0852d8022dad58c93c68e5e3c8de8d955c9ab72691f38f12949"),
		new("craft", "household/preindustrial_household_washing_soap", "crafts", ["medieval", "renaissance"], ["item:preindustrial_household_washing_soap"], ItemSeederOwnershipPolicy.StockAggregate, "44710f96856dd6cdcc345f8c2195608bbc3b716bb03517d29920de87245c5a1d"),
		new("craft", "household/preindustrial_latin_friar_girdle", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_friar_girdle"], ItemSeederOwnershipPolicy.StockAggregate, "082a49995400a34307daa4ab181dd8126d6f3028a397c3df126dd6037f4e75a1"),
		new("craft", "staples/boiled_cabbage_wedges", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_boiled_cabbage_wedges"], ItemSeederOwnershipPolicy.StockAggregate, "9c3437effa8a081926ab3c5037d2cb249e8a6347e052210cd11c4122f47fd4a9"),
		new("craft", "staples/boiled_eel_coils", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_boiled_eel_coils"], ItemSeederOwnershipPolicy.StockAggregate, "758927b6e9697190f36cedbbcf88d7f93df1f7c98f63ae88e75066ca27e3d9ff"),
		new("craft", "staples/chickpea_and_lentil_stew", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_chickpea_and_lentil_stew"], ItemSeederOwnershipPolicy.StockAggregate, "572f9aa23b951db0f1fe0b9f951957a8dd1a3c88af968ae204691e128fa974d8"),
		new("craft", "staples/dried_pear_slices", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_dried_pear_slices"], ItemSeederOwnershipPolicy.StockAggregate, "36a16425153278b39bb8035ae4cb78dfc4a52600a3971e7708df593cf6fa4638"),
		new("craft", "staples/onion_soup", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_onion_soup"], ItemSeederOwnershipPolicy.StockAggregate, "1778b63bb2df1135427bbaf1fa9f72cfa582194b8a556609cceefef0ba1420cd"),
		new("craft", "staples/pan_fried_whole_fish", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_pan_fried_whole_fish"], ItemSeederOwnershipPolicy.StockAggregate, "83e249c51fdefcfae75e962511e81cc6826e2850392d56bd250f4481d8fd1967"),
		new("craft", "staples/saffron_rice", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_saffron_rice"], ItemSeederOwnershipPolicy.StockAggregate, "7db42791ab80c88b13d169da9f5a79f66ea95556a982fa503a55f5756c806319"),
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
		new("item", "antiquity_felt_riding_mittens", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a14fffeff1d87508c2c1d99d91a2a77fc08a77da8bc5169f2bdc1e5ef21ccef3"),
		new("item", "antiquity_felt_tent_door_flap", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e7142fc61051848bdd0875be43c4762a0b3483041c553a44c64586d9bcc0d972"),
		new("item", "antiquity_fine_tapered_wool_trousers", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d254815834bb357ccb881e64f7dc925f527c4f74c43c41027f16cd5ebc80891"),
	];
}
