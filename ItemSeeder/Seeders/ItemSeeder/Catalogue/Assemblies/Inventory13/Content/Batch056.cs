// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory13Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch056() =>
	[
		new("item", "preindustrial_food_plain_boiled_field_peas", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca4f0324df378d29117145f7d748986c106a27f8bb0370f562ec58aaeacdd2ab"),
		new("item", "preindustrial_food_plain_smoked_beef", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "06b680352e8410cecec0c28a639d2e48d760dafca0e75c1ed5a34f0f41378caa"),
		new("item", "preindustrial_food_plain_stewed_apples", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6b45f3a8adec08fcc565ade45ace0e264efc88796b66ab45795561b70bf2488b"),
		new("item", "preindustrial_food_poppyseed_dumplings", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8622efbcdb261eb59bca9060e22e8bd70d18e1336a09522b39df015110e2691"),
		new("item", "preindustrial_food_pork_barley_potage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b561adc0e6f72127c736142d50ab7850e19985851a9d996a949e18b05d8e3b78"),
		new("item", "preindustrial_food_pork_mushroom_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "efe933e5bfc397aae40b74972b7e65927a1f7ce6c36cbcfc99b9da30d7d08475"),
		new("item", "preindustrial_food_potted_fowl", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2cbce757ce5dc07da810e3296cc9fb13aa9d2c83db2244aa62ef148674844df6"),
		new("item", "preindustrial_food_pounded_grain_ball", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "593fe3d2e8c492c86768bc31b5896dad4d9df4f6420902c3d9759b25efd8beaa"),
		new("item", "preindustrial_food_pressed_head_meat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa2551860283a55ce4b05081be98838c7d747210bcba237470f0db254c365cda"),
		new("item", "preindustrial_food_pressed_orchard_fruit_block", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f34b5102758d3a106b3014bf9e96258db838fff6a0a1a4f37ab6012d0c16d7df"),
		new("item", "preindustrial_food_rice_fermentation_starter_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b05fe10968a70876f35613990b6a7db9128c0195e64817ea162468a49ebf6f4f"),
		new("item", "preindustrial_food_rice_mushroom_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "40f3a9ee7a6ecc99d21813842393a40ed7d20d9415a3b669c7e02ced858a7d74"),
		new("item", "preindustrial_food_ring_pasta_dough_shapes", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "99f5fa4de2e8aaeb3899852ae57aa95deed5235a078cc871a27c63ec4ced04a6"),
		new("item", "preindustrial_food_roasted_squash_cubes", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "26c485ece814630fdacae4eb7896b03918ca6973f207e9de29e1c156ef0a6fb5"),
		new("item", "preindustrial_food_root_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8b33cba283b053821fca1312faf6237e04ad7da908746754042aaf5830f5073"),
		new("item", "preindustrial_food_rustic_shellfish_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "409b8f201729f52493e6b8694f20aca359597d723feb67081813671f11416e31"),
		new("item", "preindustrial_food_rye_bread_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dcfb710ac8015251f1edcb934488dfc53fa09ffa840d19e63c7b930587cda0ef"),
		new("item", "preindustrial_food_rye_cavities_cracker", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7d04efd241fc660781a2843f9963b1fda1b13760793dd54900fb5324e33b68c7"),
		new("item", "preindustrial_food_rye_grain_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "852925e26f65d08f9cc4e07b81d4f41a22319ee4e317d6eef5ea59a6ef3ceb27"),
		new("item", "preindustrial_food_rye_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "60127474fcada87366193cf74f944c5e13a9420071e5249bf1a155c68bab4b09"),
		new("item", "preindustrial_food_salted_goat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1bc48e640bfe45636eef9bb8f52c9c48394165c5364c78eafbb3936004b1ad34"),
		new("item", "preindustrial_food_savoury_pulse_filling_portion", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "deec7682b45052f52bd8f5ce22439a3717550bdcce8f95695a8d5937552c89ab"),
		new("item", "preindustrial_food_scorched_milk_curds", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d2926b61d817dfeb4b50bdd4dccbc1b2e087f4f51f9cc744535e234dc01c511"),
		new("item", "preindustrial_food_scrap_batter_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b043f492e883664a59959fc13957acda5182ddac1495c23abc9a7cb70c90ca55"),
		new("item", "preindustrial_food_shellfish_festival_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4df2d4c80d1973ec6bf57db8dcbe2f32db3d2a1332568362d4daa2f3892cf6d3"),
		new("item", "preindustrial_food_smoked_fish_and_barley_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "35d64bdf8dae57219eab8600e86b2a32655c20ce1fdd29ee8f7fbf1b603b325b"),
		new("item", "preindustrial_food_sorghum_pancake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "25f944358b3a94337addf8801649c4d9f7c071e63b6b36fae2610405f2a91f44"),
		new("item", "preindustrial_food_sour_fruit_seasoning_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "28d6e91eb6bcd7758f2a3462b026f3d3bf228eb5c4a9b4fa438761be1352f261"),
		new("item", "preindustrial_food_soured_garlic_relish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ab9fe4d6c6b0f6e7753de4e37ae36dff9d68d1ad0cb4272c08d2c7b8a2b9170"),
		new("item", "preindustrial_food_spice_crusted_cheese", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5105add47722f068f90151391c906eda50ec57e3d18d434fbc1777f762fbb745"),
		new("item", "preindustrial_food_spiced_butter", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "80ae8e3d7cdffd0d4b98407616ec0c0f823e555ddcd2a7eb9bfa116c60b59edf"),
		new("item", "preindustrial_food_spiced_custard", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7c31d0a3ea37e51cc1391eb8ed06f9b4ae7391aaa4f17f2bccf9a18a02f30df"),
		new("item", "preindustrial_food_spiced_fish_kofta", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8cfd6b3e7aa55817c4330169c1262aa185a0273f1daf63ee7a8ff0ec6b2149b6"),
		new("item", "preindustrial_food_spiced_liver_paste", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "85d7e80bb4f36910ebdef69f8a41ed77a628452b67c8b757a2a14e0bc452bdd6"),
		new("item", "preindustrial_food_spiced_sugar_candy", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "41375b6945a57428dae661d1a2ceb96d1bd6542749712e9f2dbe155dce051a66"),
		new("item", "preindustrial_food_spiced_sweet_curds", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "89897d9bed954e842342a3e25569bff2aafdbca883c08ed72d947454910a5edd"),
		new("item", "preindustrial_food_steamed_fruit_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "37d217ff28a5d5ebc252610c1ed4d5b5fd7a80505dd0c84747d53e4b9cd9b0ef"),
		new("item", "preindustrial_food_stewed_okra_pods", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae8b5e3f0bcefc1fd9a09558d0d4a084cc85d39f4b6fdaa5c51078dc8d6b6e65"),
		new("item", "preindustrial_food_thick_parsnip_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e2343e19957372966cf69ab3a5e6f31135bb2d8edd27d97c777c6b297c990873"),
		new("item", "preindustrial_food_thin_grilled_meat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "064bf9333282ac70e3e8ee179594f5910b0efc5710b63fdf435acb38dd7114a5"),
	];
}
