// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory15Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch054() =>
	[
		new("item", "preindustrial_food_catalogue_liquid_amphora", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c02e7508e1a5baa4e6d366524dfa309a070caa8f9b27d992a75f7a5400808599"),
		new("item", "preindustrial_food_cheese_lace_cracker", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "df4cb5c9b6ddfd75b4f7869ba5b8237efabcab28fd8102964564912c21f30b74"),
		new("item", "preindustrial_food_chickpea_and_garlic_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8dc9a418eeca50f092506a43a3003a749e2995b6ccd23b4208f57602ff2177a4"),
		new("item", "preindustrial_food_chickpeas_with_onions", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "01cb61bfe319d0498333bfe0578d08abd1a61af1086281ed812eebc8a8b383cc"),
		new("item", "preindustrial_food_chili_maize_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "80c6b23345e1a694955367c9f34251694c5d58816e917d95767a56e90a4ff555"),
		new("item", "preindustrial_food_churning_cream", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e37738107dcb62d5754e8eb1f3059761ad15133eb8e14ed7e18b39da9c342388"),
		new("item", "preindustrial_food_clay_oven_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d136366a940fe635ac18d888be989a324b67859884e98d3275a1e10995bec9a"),
		new("item", "preindustrial_food_cream_enriched_pancake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f09050176fcb7fcd836607c1c5a83d148cea8f380235b24ae5078d359e81dd7"),
		new("item", "preindustrial_food_cream_scrambled_eggs", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d3e32730eae8bd5e3089fee805e8bd25f8963bd9fac36bd9b5683991938a0f06"),
		new("item", "preindustrial_food_crisp_wheat_rusk", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2091beac25b563d4239bf7ccb70572c9cb67d78baf45e73b576238019957f318"),
		new("item", "preindustrial_food_crustacean_cakes", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "45f3b169d1fd97b4e67f16308af65969123d4f8bdc4d2d3722d490a69c77a0da"),
		new("item", "preindustrial_food_cured_meat_rind", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8d0095fef0183dd1bb0909f032dc7279480062b5a87d43716ae582e0a5329d38"),
		new("item", "preindustrial_food_dark_rye_rusk", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0cb8f1df81ff32e98a7d3d31dfd80b345522e154f613b0b5bc0dbf47be31e9df"),
		new("item", "preindustrial_food_dressed_fresh_oysters", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0b91213c942f301bc5ef7900ae469c600028606e1067c78c6d96b823536e9a6c"),
		new("item", "preindustrial_food_dumpling_wrappers", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c9d2fad8d6efc86ee6a6c552c41ea44292e3ba0d4b96cd6e4aed7d2caede187"),
		new("item", "preindustrial_food_egg_glazed_festival_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1d9168675861db469d86f77110a1e20d2f2e92991de9b4ad46b31a4a6259cf8c"),
		new("item", "preindustrial_food_ember_roasted_limpets", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb522630fdf23f2600bd965372f17ca9607b0d9ed1862c219ab7a20bcc90417c"),
		new("item", "preindustrial_food_famine_chaff_biscuit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2173ec65945fad12fbf895c43f5e8e3d9bd79e6a20311ee7087f8e8b73687977"),
		new("item", "preindustrial_food_famine_grain_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dcf66655ea44ff5294457fbcc82b47669910d983df344a60af7de665642d3682"),
		new("item", "preindustrial_food_fig_grain_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "088d2bed85bc6d902e9c51933ee81f1a0b69cf2f2dc5b6dbeccde8a18a829ff2"),
		new("item", "preindustrial_food_fish_and_onion_pie", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d6c54513a39b499edd04cab2b4ad1ad3b1df9cec441460573b6c9e204cf8d70"),
		new("item", "preindustrial_food_fish_and_shellfish_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "732755a3b22edaa45586279cb4ebbd0e633b5a99aa0e0baaab78651a647e6a67"),
		new("item", "preindustrial_food_fish_bone_sucking_plate", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9167b97f502844252f2f9a62f3404aa0b40d2060a844c2875e7c9d66df81dedd"),
		new("item", "preindustrial_food_fish_crumb_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b761f772ef812a2d84079da11609414c878ffad6affa76e81533030618efa5c5"),
		new("item", "preindustrial_food_fish_rice_journey_block", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fd9adb3aa5ab28ff3043fbe8fec9e7abe14e343b38b035e46e1624fecec5517a"),
		new("item", "preindustrial_food_folded_travellers_flatbread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d2137f93ea259850d23317cd0e13925624041b271f342549b0a3adfaa8419910"),
		new("item", "preindustrial_food_fresh_churned_butter", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f5d31e41b0bec6c7a70012d2d2dd0c9e73dbd15c009cbd1f659cfbbc70012305"),
		new("item", "preindustrial_food_fresh_guava_wedges", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5753a32ea5bdf973cdb7a3e488dfc601d7d89413296918d5e4521fb82e69b0ec"),
		new("item", "preindustrial_food_fresh_papaya_slices", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ded1b6d38105966a0de8b1ba027e6f5f883e3e02b92685fb5068c24c73a78f86"),
		new("item", "preindustrial_food_fresh_roe_on_toast", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8029ffb2b95c98813404b4d779cbc603183e4baff92a71b023d21768fc48ba3"),
		new("item", "preindustrial_food_fresh_tropical_fruit_plate", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e6228b07561c0fe71b1c5eae9e203f715f76f4aab30293162b6ad6cc5fd68ab6"),
		new("item", "preindustrial_food_fried_barley_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "75dacdeb48c4386d4702ce48f569d13aa0a778f3082f01b8811397f849d0cacf"),
		new("item", "preindustrial_food_grain_fermentation_starter_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "af7f2bbf14c73a3282df102d92d3af8c40fe2c70f43b692acd2fc78d4a606ea8"),
		new("item", "preindustrial_food_grain_studded_roll", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9bf0490c4140decf3c0305036f6eeef5c74141b43bdc48ef617115c64d998112"),
		new("item", "preindustrial_food_grain_stuffing_mix", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "df32998a45c4088dc80bac96b03a30b8b0774e53fe3578d9d338dccdf64e82db"),
		new("item", "preindustrial_food_greens_noodles", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6fb222513c179c65529d98b49ad5e9bc46d861917c8f04e221532e3f80ee80ca"),
		new("item", "preindustrial_food_grilled_meat_skewer", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cda5060d0f96dcaefbf4d143be14fb6b91240a83f2f1668dd0910324b1dda2ae"),
		new("item", "preindustrial_food_hearth_wheat_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6275db3cd9587e1274e598781a90cd7ce0c44a88535060ee34b8b7d024bb80dd"),
		new("item", "preindustrial_food_herbed_boiled_eggs", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3753dff7f832164f824f9be58a7d013824b3116ee4c210af90c68076b7baeef2"),
		new("item", "preindustrial_food_herbed_chickpea_cakes", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "43b11979de0d4eb6bf0164774fe2dfd80a332933d4b4f96c999a6865da17003c"),
	];
}
