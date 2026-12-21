// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory07Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch055() =>
	[
		new("item", "preindustrial_food_clarified_butter_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a90b280eb490d9a7652d5f14a2af2e447c215228c623e2cb86dd6cbf1e4d29e9"),
		new("item", "preindustrial_food_cleaned_roe_sac", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ac868e852869760835b5c47120df58a537df1ff44847648c269086e968143eb"),
		new("item", "preindustrial_food_coarse_barley_flatbread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8f73b52981b2091566fd8c58309d5a55a70d549e6a42c6772eed454e1b690b9e"),
		new("item", "preindustrial_food_crustacean_skewer", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc3df00242ffb8ea424a0bbe4c71a15d038b5a5e31611bed049191818fd4eada"),
		new("item", "preindustrial_food_cured_meat_sops", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b00e4ca44bec1d8e73d5e3d5c587ad6ebaffbe6697652035a2b3efcb30df5f76"),
		new("item", "preindustrial_food_date_paste_travel_bar", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a6d0a0efb37da5490f16c83f84b9c6b0fc0165f1a78fbae3b88eb03d1f8836d8"),
		new("item", "preindustrial_food_dried_berries", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed6a042d2e33920c7b5186be7de8e20991430bc950e15fc8858abdd2f1fa4d04"),
		new("item", "preindustrial_food_dried_fruit_leather", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d14302719f4850b4a651f3e04c617960aea6abbf2bceacc72941df7a82554613"),
		new("item", "preindustrial_food_dripping_toast", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cf6d5513dad1743c0437070e728ffe5299254773bf287e0b68e0ae663aee4827"),
		new("item", "preindustrial_food_egg_baked_bread_custard", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c66dee081db06e3b82903db711a3c7daadb4ea28677f9ddeeb97126f8900df54"),
		new("item", "preindustrial_food_egg_ribbon_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "34ad7837c1e680274c3589fcd727e5a748f578bb1cb7501304cc876208e4598c"),
		new("item", "preindustrial_food_fermented_fish_and_rice", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c0aa2748e56d99bd21e50306c76da5f872530be2f14ac6d50c53aef0d68869d"),
		new("item", "preindustrial_food_fish_belly_roast", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a8db877ff0cf481390cbaf9fbf3e2470708bc293f2aefd19746408847cfa1a6"),
		new("item", "preindustrial_food_fish_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1553523f964d8b29d14f201f129d753d030282357e22cb0eea4a572d3dc725a1"),
		new("item", "preindustrial_food_fish_scrap_pottage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce218cef7ea14bfc48e1e549d0beedeb3f971a0dfa9a46527e0c929ed180dc1c"),
		new("item", "preindustrial_food_fish_stuffed_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "57932ef15a97763aee4688653769c005942c5e89e0eadcc0b22c2d29a1db6d77"),
		new("item", "preindustrial_food_fowl_and_root_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b33f8120e24f1d70a17dec2168bd19b647a5f7fcb73ff1ee7af0f608ee92f927"),
		new("item", "preindustrial_food_fresh_cactus_fruit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ba4a66737a255fac73f72bb3c86da708090b405d44bffe642c772b4e4e9935e5"),
		new("item", "preindustrial_food_fresh_noodle_bundle", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0b2a436fe3c7a802c7a65bc147d385a0ab70d5e2ce1249dffae011f432b72ea7"),
		new("item", "preindustrial_food_fresh_stonefruit_plate", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e7e79d0613121ffef3adf388dbbeeeb8fd46f43087f984c54bb763c6ac74b09"),
		new("item", "preindustrial_food_fried_blood_pudding", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e9da6fb6e0cc6d7e29ce0d700f635d9bd7ebe35b1d3def2733d05f497b1a8a0"),
		new("item", "preindustrial_food_fried_fish_ball", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "86c387e37de290ef981173013c7d96dc0c6e2536d43e1a39766b85bd0807dc20"),
		new("item", "preindustrial_food_fruit_nut_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c76676e66e776989a3bac27138814f856e33f9b68565d724c7599eb374d26993"),
		new("item", "preindustrial_food_grain_dumplings", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "decd86c866b72f48ecbed3e0e3e37e1543995ca8f6362ab13a9de1e479f717a2"),
		new("item", "preindustrial_food_grain_egg_pudding", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a12f9323130720628cbe596d85d7649c8e18f7abb18076636de9f34936648581"),
		new("item", "preindustrial_food_grilled_kidneys", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "69d5346120344944bd47fb31fe21d13276fe7c98de19d9b6bc1375a642cfc185"),
		new("item", "preindustrial_food_hand_pulled_noodles", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2f5983c88ab07e26a67f6c156ee8a5305765dbdd14b9f6f5b6fb1606922c2358"),
		new("item", "preindustrial_food_hard_boiled_egg", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "db8f9b3cc6df04a1a0342cafa88b32dc19642d7833ede47608c7d7efac5a8371"),
		new("item", "preindustrial_food_hard_wheat_tack", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2b1630f4a5526f76c17cb6039ed05d7a415756aec6c0e33c04656242c0ecd18"),
		new("item", "preindustrial_food_herb_crust_meat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "af423e6c10df13b0219f9aefaf003eb6816555da8e9d71ea65ab3e554de3c544"),
		new("item", "preindustrial_food_honey_cheese_fritters", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d57b8403b7a7d86977582bd2d46e4951b0e8f090f644837fd7d7f95bc6a4ced"),
		new("item", "preindustrial_food_honey_glazed_roast", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "03c050c1d7dd47c19d6db56a49a579336900165c1aa9c997560072794ab62d67"),
		new("item", "preindustrial_food_honey_nut_paste", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3199802963f701114ddaf8154454a60eaea7a37a0c87ba3f9e32320e2f8fc1c"),
		new("item", "preindustrial_food_honey_toast", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4bb025c9223f4dc22b72ce85c455ad4d3fd6348471f7ce547d837f0d15b40073"),
		new("item", "preindustrial_food_honeyed_cream", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "29eb3a46c833315f00876a7d5e06a6b97f30f81aba14f30caf9ca8359417e158"),
		new("item", "preindustrial_food_layered_steamed_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "67c1f3d4b16f73852b89a9be78a0f9e6ee5699a79f243be1115a259eecd4441d"),
		new("item", "preindustrial_food_leek_and_cabbage_mash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fcac2e460ac34b03c97c847445dd98064db05d8f3f9a07dc04dfa8ce3a6c0d56"),
		new("item", "preindustrial_food_leek_cabbage_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "18fa324b994625a62ffe846e7ef3b62020268e4c76c9f124d1ec5ed830e3cc64"),
		new("item", "preindustrial_food_lentil_stuffed_onions", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ea31f4298a8a1a839367ff2898de4c5483b209118dcda3836440c1361bb47d8"),
		new("item", "preindustrial_food_lentils_with_wilted_greens", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9de10cc0e0e0a5100be2ae5cc87a0fcd73f82ff1bac7f0cb5c97870ae617ff94"),
	];
}
