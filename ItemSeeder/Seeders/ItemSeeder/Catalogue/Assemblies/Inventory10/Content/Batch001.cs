// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory10Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch001() =>
	[
		new("commodity-spoilage", "Salted meat commodity spoilage", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "708f35df5821ad494c4e95f1761baaf306b6f1ac1552e63a8264dbd31f62c582"),
		new("component", "Dressing_Bandage_Tend", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ceb35ebc48d0e153ef0be0688019f5f9acba9bbcc7d1cee78a07252493a4768f"),
		new("component", "PreparedFood_Antiquity_Condiment", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "44ad971ed5e9dd117266bd8c3be53877728a989711059f7364e8acf97dfa63ef"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_brazilian_sugar_egg_convent_sweet", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c18dcc1155028ebcfeb841816d4e03f50648af125e5c2933e0afec6dabb81bf"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_cape_malay_spiced_meat_pie", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "77b7dfed83c63bf5565c392dfedb9c2cb35c3f13553fd339e7f04d28574bfc2f"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_meringue_kisses", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d0d608535db266a880a68ed5af684a9e31b76d698dbafee8b1345e8048ea363"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_pistachio_like_ice_cream", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "44d4dfb55fe45be091f25bae64be3e576dccf2f262ceb88b659a852712affb84"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_kongo_cassava_fufu", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c9a659f9a5616bf1d3012d47e2d857acbe44503abb23b34efb10606d29745c2d"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_ottoman_tea_sesame_biscuit", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3cb79db95f9e810e56c52fb8a97c2595efd0cbb9299cc397b5f5d37d79f1e377"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_tokugawa_sakura_like_mochi", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4beb3eac344654f1e536daa0f27c8a724e2d2bebd1a4540f48b1c897269d2195"),
		new("component", "PreparedFood_Catalogue_medieval_food_banana_judhab_court_dish", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "54df92cb8b871b600f78d17713b99747201332dbbd91c36641686b97011e01cd"),
		new("component", "PreparedFood_Catalogue_medieval_food_curd_rice_temple_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "01d01eaffd49868449f7f195ee60a31f2a23aa5334c7b80da4b5770a5fad07eb"),
		new("component", "PreparedFood_Catalogue_medieval_food_dragon_boat_zongzi_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cca346d6e9b80758ce195c1f16b5e9ebf2bb2859526f31615898d5a80bfc85f6"),
		new("component", "PreparedFood_Catalogue_medieval_food_fasting_trencher_fish_sops", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c02cf6a515211bf93ccc31106b19aaf75d7b83a1da5f1d7241aee0531900e8f6"),
		new("component", "PreparedFood_Catalogue_medieval_food_funeral_frumenty_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d2aeb0c048ac0979fd6fe40ec019d2cc9761e39588d9a9e3f0b4ed61f193b88"),
		new("component", "PreparedFood_Catalogue_medieval_food_honeyed_ginger_bread_mass", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ddc6f27b7e75c2c1c205eea487ded9c0b15398e83891771d92cdb98b22d8082"),
		new("component", "PreparedFood_Catalogue_medieval_food_jaggery_like_millet_payasa", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1bae85d958231a1bd444e3291cd9d8bde2081d7af5fbead3e9013f1b80b4ba47"),
		new("component", "PreparedFood_Catalogue_medieval_food_japanese_shojin_mock_eel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a11e955b4af2363bf7a714e94a9fd843ad516958ea7e842c025ac368a71d2488"),
		new("component", "PreparedFood_Catalogue_medieval_food_ma_muniyya_sweet_meat_dish", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb83ca702c905427fbcb067faab50288f7b426144edefb62559d1b856a5c277b"),
		new("component", "PreparedFood_Catalogue_medieval_food_mande_smoked_fish_grain_balls", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "65ea2d86547d9ccedf715f185413c6301e655863f3c0970596e0c29553a5fdde"),
		new("component", "PreparedFood_Catalogue_medieval_food_medieval_pulse_flour_noodle_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec5336f1b2c6662fc1bc497c22b7029545acf6b87fef06419a95e5b1627269a9"),
		new("component", "PreparedFood_Catalogue_medieval_food_qatayif_cheese_pockets", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c92bec515aee7f972e3ac343ad26e1a6bf0fce05dedc7889dc356b14e47deb12"),
		new("component", "PreparedFood_Catalogue_medieval_food_song_clear_wonton_soup", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "642bf2c968e7c140414f77c24399846d3a0edd495ecd76be05c7fe6249ca233e"),
		new("component", "PreparedFood_Catalogue_medieval_food_sour_tamarind_rice_offering", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7df7533f15fcd90c19ffb16f08d889a27fe3dc042faf6cefd67149fdcce64dbd"),
		new("component", "PreparedFood_Catalogue_medieval_food_sultanate_almond_chicken_rice", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d8b1c88c45001f8e7c9fe244372c56d41f6f7e9303e91a74b448103cd1d3586d"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_ale_braised_beef", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "106aa4a1bfdc0c7727bc7601d7a4f1d80122ee2400634fc42a4d307e5f8e71a0"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_barley_and_mushroom_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bda711d7d4b65b7665406b2f49a955304d2487808b54f5ff030badb6c8a3fa33"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_barley_root_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1d4b557f602a2fc1a801846ea455e5831b127e0c4d1e92dd7fc4c045655ff0e7"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_bean_and_leek_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "58bd8490edd2a9b89fc9aeb86074104e3ec540b8f9de0f9a7f0c5815f4eca96c"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_bitter_fisher_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc5897d9a524a14fe621738d67a279646d0be1f7c02e013108e0fe5de8ddf695"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_black_bean_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3a786ad4d45b2e08910ffe6fbb000bfd4cbc2934dcb4491ef1a34d12df001e1c"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_blackened_crust_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "481cc2f309db98a5f0926bc0cbb9e5388650c6aad6a821fac04a025dc6588f14"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_boar", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f65feb58b66546d00740b020b2d2535bd69113a00fd763b223a0db6f599884f"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_onions_with_herbs", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "937ee502351448ea08b5abdad799d5f86ebd834d8cc7dece26e912737d4cde21"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_tongue", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "48f390d7848b6383c3d81926eb71de19ab8a13a9509594e4e0604ae995972177"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_whelk_bowl", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "65f778cacc73e759cb1f1dbd61de972bbb5f77681856128fd9f69370fe0844ef"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_brain_fritters", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "20163210b2635a82d8dff32763cd46a372b70ea76ea1b4c2183840fbde01dc3e"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_branded_bread_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4ba319f43e4f02edc275837d7b0aee90f5c127170b2445a35ffb9a49dfc05420"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_broad_cut_noodles", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5b1b97f735d3bf4d9271b22268a91718a6a37b2bd1be9700b9b6080498f2b537"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_broth_sopped_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "383ca5696173e5d67d94d8a7570beb4fc9f0fcf8b6bc50829c9b31bc3a397c47"),
	];
}
