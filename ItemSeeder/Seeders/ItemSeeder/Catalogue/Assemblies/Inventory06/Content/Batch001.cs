// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory06Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch001() =>
	[
		new("component", "Antiquity_Quill_Pen", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "84db0ec9dd5656473012bb59b3e3bfe8fd74592e0ccb48398e78b488a2271dc3"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_british_bath_sugar_bun", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c6140002197814421b025d04c1da39c784306223db1994c3670ac78bfc80d957"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_british_potted_shrimp_toast", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "64cb54f7c1aed0ffae755b87e563d1edf03851f23bc06e174e92a414ba7fefba"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_company_mulligatawny_like_soup", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "efaa5f0ebe2f73787ebb5ef5b6582518d10c21b3f7401610439183e412e4f866"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_dutch_oliebol_currant_fritter", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "da9a4ff4b5038626489a0780cc3361f4cb2907fbfff2f1843caed7d5d8fed041"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_hors_doeuvre_anchovy_toasts", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb298e487b9459b8b2ab6816c5f31152b5fdf9775082ca9dc648f7d65afe5799"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_service_royal_poultry", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a74bc5f1667449afda3c404ac0665e7ce4192ea2c2a7a1238af655bd6b8a997d"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_gold_coast_maize_kenkey_like", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9369e8cdf737ad9b98ddb220f34cd6dddf172ad8f134ee61eb864d4d4f8fe22b"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_joseon_chile_cabbage_kimchi", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5cd8263687d1c561d84826b4558bb7ba3f9948e4a8f9683eda72a590743dafb6"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mughal_chile_lamb_skewers", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "727bf4bf4fde835fd783fede7cbac70f55b84c3f8a77c6d1a0193fbe0fad6408"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mughal_eggplant_nut_korma", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0162654981f204db9161b92bc1f85407e96d5b1ed9bd2db42f43b603feb83e14"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_qing_tea_smoked_duck", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a35826a852d7c0b0b2fe99d3aacf7b16e05dad7e42fe5f5a5f0262c8c80048d9"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_safavid_jeweled_fowl_rice", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f9c3afcc1a46603afc8ccf8beacb0a4b2185e3aeb7bf5371f35dbae395331c2f"),
		new("component", "PreparedFood_Catalogue_medieval_food_almond_milk_mortrews", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e666ebc7a2fc361bdfb78550f14b253906747ced4a06fa167fe0ff52d277347c"),
		new("component", "PreparedFood_Catalogue_medieval_food_buddhist_mushroom_noodle_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "059736c74afa105aacc28ebefbfdd3678aa6eca704fd5baa3d0299f57dc2be95"),
		new("component", "PreparedFood_Catalogue_medieval_food_byzantine_court_stuffed_fowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8af0314027e7eda1485d138450420c25c4befe22a6db1a2b3f3c11980aa9661d"),
		new("component", "PreparedFood_Catalogue_medieval_food_byzantine_spiced_meat_paste", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca0b7c28788a34dde7e59d4af9eeea31ed4af9e22395a0fba98486699e3961f3"),
		new("component", "PreparedFood_Catalogue_medieval_food_ethiopian_christian_fast_platter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c06b6fec01b3c10e9420e2b83fd290abf64eeeff92d580aee97e13f130b04865"),
		new("component", "PreparedFood_Catalogue_medieval_food_itriyya_almond_fast_noodles", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "54836d050aadbcc371ec6e0ccc9b784b124f13763b6f6ef945871687c802025c"),
		new("component", "PreparedFood_Catalogue_medieval_food_japanese_zen_sesame_tofu", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec9d7648531b8fb6dd0a4d7b98518fd7a15dc01bf8ee59822d0e3b4575f162f9"),
		new("component", "PreparedFood_Catalogue_medieval_food_malt_sugar_animal_figure", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0a2c4895631f38a09eaf911bc7b0aaf66083187b6c70e6f380de3d7055fa9ace"),
		new("component", "PreparedFood_Catalogue_medieval_food_peacock_revested_feast", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4e9b8959af67cd18abf1f8c638e9d607a996eb09927daf99319401493c8968c2"),
		new("component", "PreparedFood_Catalogue_medieval_food_persianate_fruit_meatballs", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d433896a93b9941ae8f1ee78698b538f4bf18dbc7d4135932dbce132ec421bae"),
		new("component", "PreparedFood_Catalogue_medieval_food_persianate_rice_crust_platter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "10e1acce1413cf48bb75dc61b681bccb3db828c48dc34497b00d83c1944a1e92"),
		new("component", "PreparedFood_Catalogue_medieval_food_south_asian_market_kachori", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c367dae87d69cb9ec49d88dc8ce3a5bff887fba60e00d7fe920bf2514f773204"),
		new("component", "PreparedFood_Catalogue_medieval_food_sultanate_almond_meat_halwa", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae80878aa55dafa146eb91fd0b18f54784dc13086eaf713ff8b78fe1d3c14f50"),
		new("component", "PreparedFood_Catalogue_medieval_food_swahili_coconut_like_fish_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e0ad33c9bfa0c1db157132ee4d9a63ec45c5604f3aced09f5276f939dcd348d6"),
		new("component", "PreparedFood_Catalogue_medieval_food_sweet_spiced_egg_tart", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "80a7c0ad772c8f1f0af64658dd2f0153b930f4bc59cec555b4a15fa7e79c8911"),
		new("component", "PreparedFood_Catalogue_medieval_food_temple_coconut_like_modaka", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "70a3622a0b2c46bc1e0da0187ca34ad1e914748ba7fbc960c87f7c59033a71c0"),
		new("component", "PreparedFood_Catalogue_medieval_food_trans_saharan_date_millet_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "afce79c3c6e932ff934d2ec2c565b1a6f55a275514759c2f61b95eeeca7d73a7"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_apple_oat_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "00456e9eea8a455983374aaf6ed6c375ed38ee8765a9a4c9c23db0aa6177e23d"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_baked_fresh_cheese", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c240e51045f02450068d791bdef36da1a4a2f0122500170f2e43d279143d6b19"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_barley_crusted_fried_fish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e15e343f707c1ce71c636f2d18f0e0d913f4b0d57956855881e0d8a6e5a629f"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_beetroot_and_cabbage_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "80e7a436ebe93ab4ed4f446a695630581aacddd0823f133df016f00df4225ec0"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_beetroot_herb_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4449539809f614a4b825e3514c938cfe200ec3c3629110f43449a98f68057e31"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_beetroot_onion_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e5235e54b71d360b1e24621a3fe65580cf1b816833a3e99574d3b41e20312f5e"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_berry_honey_ration_bar", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c8bde9538bf71ae2b9388b3a421c79834474ba437f24a0d2b0859ea6dd7ed4ac"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_bread_pudding", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b6ed4a5cc4600a75ba6c6da5506d92cfab63f50e614f9c35c4d9a0859bb1a86f"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_grain_with_mushrooms", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c40be6bd8bfa0af51c29abd5897629d14653a576f40d0c15ff3d322753ee986f"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_head_meat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "940fa6f28882ed04909261cc73a0923bc825c28b898940a7e490d19d0c43d746"),
	];
}
