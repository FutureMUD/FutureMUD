// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch055() =>
	[
		new("item", "preindustrial_food_honeyed_fresh_curds", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a05c9d87b9c5e94637da056a3f59bb67e17373d423a49a5deaec8914c0a14de2"),
		new("item", "preindustrial_food_lamb_filled_dumplings", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3fe2f89334f76eefdb2cd3f809aa7c73a2c54a749619db3391ed00db51288d3"),
		new("item", "preindustrial_food_leaf_steamed_small_fish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ce41fe12ca6603aca8ff4f0f389ccd9ecf316b583d996b9f9c5d43435dc05bd"),
		new("item", "preindustrial_food_leaf_wrapped_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f9b4bf704d3e3652015f4deae0366f1488fb80f4b173278b4e72cc56453744c"),
		new("item", "preindustrial_food_leek_and_onion_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "82f340c31792b33e85ae70eea56b7d6a8b03b2bb59215c4b7db6bc97d96264c2"),
		new("item", "preindustrial_food_leek_batter_fritter", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c9d96ea5853d66093f28ecea1344ffc7d720c23fe650fa8ea207632874366ad2"),
		new("item", "preindustrial_food_leek_herb_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "70e3c4f2e874bb394acbbfe8ed0a79ecdf73c940e3c343f1d9739e8a2968a783"),
		new("item", "preindustrial_food_luxury_preserved_fruit_box", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca2f020bda34f0e263ea9b63b8be4da502a449a2ecd281acefc23b4827d2abe6"),
		new("item", "preindustrial_food_marrow_on_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "24557578128dce320b8a5a315ffa810f3c10cc369b83601d25d143df76aa8f8a"),
		new("item", "preindustrial_food_meat_fried_eggs", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3782523d8ecfc700bec217b4ed0078e6e234ac73ebc65720425a1275246f6356"),
		new("item", "preindustrial_food_millet_lace_cracker", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d006d1293d6117fba342b222226a221a6a161dafbd486343bb55b39238492c0a"),
		new("item", "preindustrial_food_millet_seed_biscuit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e76dc422232517847334a42c973c0a85cdc5bbb39c547d13112668fcd7741e9b"),
		new("item", "preindustrial_food_mixed_dried_fruit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c5f1e4d31928150719755960cec47e1ceb7b2a2712adf3d635be7d12cd898a20"),
		new("item", "preindustrial_food_nut_grain_pudding", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e6d74e6eebfc9193a863ef712245f7945ab1cf32986b61ad596ebc167d452732"),
		new("item", "preindustrial_food_nut_rice", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d40130cc803cfcdf68b263d176067964c893615353084299b2a51bdcb04d1071"),
		new("item", "preindustrial_food_oat_griddle_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ffdfbd8e3e0982ce7c9c5a806d46db4731b55006c5043f10014fc028b40ca2c5"),
		new("item", "preindustrial_food_okra_and_cowpea_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "733ab55d322b51fd33f4773d7b77cba8a65b57fa7fba30eb4efca0f3cc8449d3"),
		new("item", "preindustrial_food_onion_bread_sop", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "49ea52cfabe7a3a68f036362e4353a650635cb5e7cbd1d6119de0258f0d9ed26"),
		new("item", "preindustrial_food_parsnip_herb_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "301354c9162d49f7fadae641c3f4102631697b2b43558307d3391a1e4ee91dee"),
		new("item", "preindustrial_food_parsnip_herb_cakes", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb6a461473903b1a7bcb54c55afd622f13efd8ceaa93f87d2035a84d3b2247ca"),
		new("item", "preindustrial_food_pea_and_leek_pottage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d88951e7515c17f6da36ada7b94380750418c2e8d3a8319991d33029850e672a"),
		new("item", "preindustrial_food_pepper_crusted_cured_meat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f0f362f4b944d1fcca2a4ff540e98c6705eb2463df9258a324d94a6af1d225b2"),
		new("item", "preindustrial_food_pickled_eggs", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d0ecd9e9b233de3653bde5e4add9173a8f30683170d20be7591478be5ff0562"),
		new("item", "preindustrial_food_plain_boiled_beef", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7e1f8f0ca0db2e2c95af0727a3aabacf6a89280550d514d7bd2ad5bdf03d69a0"),
		new("item", "preindustrial_food_plain_lentil_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9484aec7ae8954accce6407e3fc5765f035d48fd2459e777af921285f52cb0a8"),
		new("item", "preindustrial_food_potted_meat_jelly", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8d236effe5225d301c506a06a0ba7c1bb106fec2e081874616eda5314c7f1eb0"),
		new("item", "preindustrial_food_poultry_stuffing_mix", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "38e24d2dafc0c504f1e258339756b274c88501b0207feea7e321ad79e76ceded"),
		new("item", "preindustrial_food_prepared_fruit_pie_filling", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "568bb97b73faddc0353f91b0d934ed0892412d0c2b604a2e326f5c339f1b41ea"),
		new("item", "preindustrial_food_prepared_nut_filling", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5c6cb1b345b40d336f453d97b479042d2c64e5a4c82d94107e692e0cff0fa012"),
		new("item", "preindustrial_food_preserved_feast_ham", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "937ee720d67bca1eb5eb3a680d08ca5c45c22dd6fba9e3fc9a48fb145f556eb8"),
		new("item", "preindustrial_food_preserved_feast_selection", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e1491c5b24ea898a4ed2afa9e5ca237aac9ba0b5fd5f23c61b6751df8eeb3119"),
		new("item", "preindustrial_food_radish_leaf_pottage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "159dc50ccd3e4af7627f09a974197216410b1f196027c9384cfc132acc4ffe3d"),
		new("item", "preindustrial_food_rennet_soaked_cloth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6204a1989f8f7c6731199e8c2c607541667b24b3d9a0b7908399fe795fee1d29"),
		new("item", "preindustrial_food_rice_fish_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d648923fbb3ca9b649caed496297a1740288fd1c855faa1a5561434761219084"),
		new("item", "preindustrial_food_ring_shaped_bread_dough", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ab4ceaa2133358cd0a359b5fd6265ce59718aa08dd8c0975c8fe3d45a9fa04c"),
		new("item", "preindustrial_food_roast_fowl_leg", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ff44decc861d922c16630b4919e08d0f309ce02495d67a4bf2825ca4263ffd4"),
		new("item", "preindustrial_food_roast_fowl_wings", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "add6e153810c8fc88542efe2270db44ecb90cb63d84a313b7e63149fe63dc7b2"),
		new("item", "preindustrial_food_roasted_dried_garlic_bulbs", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca45c9e1ba316e1c30f95e034f4936f353276289a6a144a95be62ce751be6543"),
		new("item", "preindustrial_food_roasted_grain_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "170fb2aa41f8bdac5d269a5f9868ab71c77daeb617adcd3afc03059973053b35"),
		new("item", "preindustrial_food_root_braised_meat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c944ba18d07430d47cf6f6a377087ead6f8448c750f1a7257343dafd7f0ef6d5"),
	];
}
