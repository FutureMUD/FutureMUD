// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory00Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch001() =>
	[
		new("component", "Antiquity_Ink_Brush", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "fb5b45b78a35fe8afcf49e043bb4f07123e4a79d1d3be201aeba0f0c02c26bfd"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_british_chocolate_puff", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6e39dc7406c987e0dd0b9c786929c1b3f25a1802367d8012b37307305f643913"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_british_naval_duff_pudding", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "252ba2665588ce165db1b1456dab36cd798a3021f970f58cd950ab6272d51d5e"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_british_portable_soup_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "995be659406b962d3eb6c42839943b382c0c9d2b3430bf1f191940486b785a4a"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_caribbean_plantation_sugar_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e324ae00270bfcded26c96f04677150125efd76d9e9961160473a0a86de29fc9"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_glazed_root_entremet", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "21dd8ac6d0f75b9cdf6f5d66f15564a99af2c55d9094dcd08285792efd1b36f5"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_puff_pastry_game_pie", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "36effa5bb6860be285733e1143701c87264a69a1afb495789031d1a03cb4446e"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_ottoman_ramadan_gullac", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4ded7958c31fb0e27ab83d7f37fb68ccecda1ac402d31f0556328fe3ffd23f91"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_ottoman_tomato_lamb_dolma", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "bce01253923b4844417fedf2e6485d6a2a3bc1b831deb02472a9ef8a0738898e"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_punch_house_salted_meat_pie", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b277511a1a4d630e34baa5d6d011d4a812973402a2e9ac6d3f2ac480254fc590"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_qing_imperial_manhan_platter", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3787c764cd7976fa78269c3dbd2d1010d3a90a00a1686d32e29bf20984199150"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_qing_sweet_potato_famine_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b978aa37204283cacc1f2a0f6b21725ff162bfe18de53caf1222819bd62e45a1"),
		new("component", "PreparedFood_Catalogue_medieval_food_apricot_judhab_pudding", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0cfb0290623cbb064030e0a913903f374a4451e0703b25b2ff835b6fd60e228f"),
		new("component", "PreparedFood_Catalogue_medieval_food_byzantine_cheese_honey_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "11f25bf4df492aa94cca0d565587195a737c38711b803d6f2851753b403bdf72"),
		new("component", "PreparedFood_Catalogue_medieval_food_chaucerian_market_hot_pie", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "04e35267ad1a74a1a517bacdb6a23bba79bf197e89464afddae95874ac10a82b"),
		new("component", "PreparedFood_Catalogue_medieval_food_court_couscous_meat_pyramid", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e3f3b55912a7a19af326cf3533c44ef38ce28c160b3cc125f1e1a69add04377"),
		new("component", "PreparedFood_Catalogue_medieval_food_ethiopian_monastic_pulse_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fad511449ee991fb91bd58c934da01ee3b0734315d6065dd811c19cfce2b94ae"),
		new("component", "PreparedFood_Catalogue_medieval_food_green_herb_tansy", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e8816bd8d92bf3414ee745e2a433d25a67dddd6591076576cfa64060a1b90b2b"),
		new("component", "PreparedFood_Catalogue_medieval_food_korean_honey_yakgwa", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "89b17302ae486bb27c2d99def0312285ae5274ba6b4231e36976fcf715454ab8"),
		new("component", "PreparedFood_Catalogue_medieval_food_madira_fermented_milk_meat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe47b8c702ff7c4b858b9f4a032b217c8fe522263ec29f9832f86e92b8efec87"),
		new("component", "PreparedFood_Catalogue_medieval_food_qatayif_almond_pockets", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "804d4162418109ad09fb2213ed81d76e573e296ff396961bcc7d357978d11648"),
		new("component", "PreparedFood_Catalogue_medieval_food_sultanate_spiced_rice_pilaf", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0321f7290ce3bf4867516aeb99e3bf7603d950db92a549ae77d43c3a715f5c8a"),
		new("component", "PreparedFood_Catalogue_medieval_food_swahili_date_rice_sweet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ad9c7da5f2159cc1e6541f35130966582d7a788d1c2d2db2debbdd20eaaf310"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_aubergine_with_onions", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b27e78ba986e89b6ca157812222a075457dcea5f72a184e27b79946cecdb54fa"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_baked_berry_pudding", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a0d4ef4f922d336c0eb39748c8109849c8a1d4fb12e33b176e29592d578f9b71"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_baked_egg_dish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "395da434835dfe6ea586adccfc6ded178a67b60653999e55aff35e89c9a6b457"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_bean_and_carrot_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "abc12fad052c818d0f2ee3438eb1ad1508b9fa1f7884bbff651293a5b6140b61"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_bean_stuffed_cabbage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e44383739e0633ab4a067cb56efb72a8732040ffc457933d0d4511fab9f0f38"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_beef_root_potage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d8238bb20f98b7275e95bce5ce7b619d848ee619d1cb4424f94758a2decf27c"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_blood_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bbe7adb8a5824eea1e856f1a88cf910330f40ddf8db93a345e0ec49c8fa5fd68"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_garden_vegetables", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5e9345f448f38095fa0e1ed5dbb3eefbfd98b21c412758b6fd9a6c8f28f1596"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_hare", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1727b3bd8ef2f3b677f024aa2af7d0d2fe7ebef78e62a2587a816a44ea326aa1"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_then_baked_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d0a75ffcc19bd4373be9720662e36a1ee5c6237a6751d501e705e9119d54943"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_wheat_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d074d08f28c87208760acb9ed7c5c579a700ee5484d51e544e42cb50e9a1d64d"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_bread_and_leek_bake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "352dcdd7c08e01b9588f0b442e267d605bf2237afb6591b481d55ac4f75c0230"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_bread_egg_pudding", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d2d4e237bda1a4481f2dc0c3e83780cf2d72a2c9a1ca5890b084ea40b07458ec"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_browned_crumb_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "153051f8c786b5e501d14335346bfa0d89e6caef410bf49c160b3dd9c698ece2"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_burnt_smokehouse_meat_ends", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "95b68ecdc3d72ef81f5adeb48ecbfd1137282b815c6079e0f27e2cada64a470c"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_cabbage_and_mushroom_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1601dac0f6fc2536d93007a137a56eab8a1814f73b78b511296e182b45ff11b7"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_carrot_and_lentil_mash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "34da7dea8450c6ac9586f0a0bccff25b7b0649f5798a6e48de85ddfc686a9b9a"),
	];
}
