// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory15Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch001() =>
	[
		new("component", "Antiquity_Parchment_Bifolium_Surface", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d55025d95ca82bbd5e0cf83751045e9149849e45491e93c49603ab26d1d4b5ea"),
		new("component", "Antiquity_Parchment_Sheet_Surface", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "91f1377bf0ad065dbaa3add3df7a35597f7692c2ab75893818ee9c49208a2365"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_andean_chile_cheese_potato", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ca9df9adb67d85617c6caa1f091c2577ea1f1477ce4637152163d2ff6fb2e62"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_british_pound_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c015c701b47e19e0938dab17e85ef21b3b9b1344bede7f16f8f0cfdd4556b50c"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_caribbean_festival_like_fried_dough", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f819299f5361eb825bd6181b02412ec478415e68691995bbb164b175c5938a5f"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_company_madras_curry_plate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd056ede1fc9594e7389da7d4fe91120f8b7a1afa0f203a5580de79a7d027605"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_chocolate_dipping_biscuit", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1aff2c392c9378d24a53f1d31a7bd668bd3aebcd285ebd83c585900c4eb74392"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_iberian_cacao_almond_turron", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a89831be14d0f66423de10379dd3c13c4ed7c870158f1205075470fa3b61552e"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_joseon_sinseollo_brazier", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb4cd9f8257f9e767c4537ce3e1a95c341a198667ce3fd72c360472317ab38e0"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_tea_table_cucumber_like_pickle_toast", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c83e0082b50b21228d5bc90e9a4891db54625f37b0a8e886b3f1965cba07562c"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_tokugawa_buckwheat_noodle_stall", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3912d45bf872c631eb2b8c83078ec36ee95a77ded83c57f4f038a4703a2d57a8"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_tokugawa_famine_sweet_potato", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f8ecaab893adc4bf3ced091bec8c549962793baa258f7d14df371363239e69d"),
		new("component", "PreparedFood_Catalogue_medieval_food_alms_house_bread_pottage", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f509701f725c35ee9a441019742610f0dde2efc1591c2e0bd6f66faacb33c2b0"),
		new("component", "PreparedFood_Catalogue_medieval_food_coloured_blancmanger_quarters", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd2bf9458f7f8369c5da248fad30700e6a1bac1febce8c8028974c1f214a6c51"),
		new("component", "PreparedFood_Catalogue_medieval_food_khushkananaj_filled_biscuit", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2762cfa4c32303f1adaa41f0aa693748634aa53e8e5c70d58fcc3b58b42a0cbd"),
		new("component", "PreparedFood_Catalogue_medieval_food_mali_court_rice_meat_platter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "779a2e837d5c3b26929b6910607d5a115e56d9d183b39333ac36dc3fca13b0ac"),
		new("component", "PreparedFood_Catalogue_medieval_food_medieval_fermented_dosa_scroll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7db81bac23f7cc0db81b72e71110b763908adbb92514e144abedc1819e42262f"),
		new("component", "PreparedFood_Catalogue_medieval_food_rosewater_almond_launde", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e29a2062f7c3c90eb6000f1cdfc1a8e30b9d8dd621c448d8d78cf42d671ba342"),
		new("component", "PreparedFood_Catalogue_medieval_food_stamped_spice_gingerbread", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b9a4eb05817e666c982123bcaf50097f5640e6f440ef1c0f19666eba506f3e45"),
		new("component", "PreparedFood_Catalogue_medieval_food_zirbaj_white_spiced_fowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f3b93d8aa870d2da9066d44ad09ead034546f58eb67c02f46c3637f84c41b36"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_aged_hard_cheese", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "096c25915e14e120898b9dd00a1ff110087c1a5d76ff7c77c9c86d2d4e479f01"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_apple_griddle_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "266352a3d84939c0c97829101b2786c1f64ea509deea0ba1b54cb72534ad97dd"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_barley_fish_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb6e4b9b8b2d8465002a347b4c826422e9aed147dbda1402a2a6044b8b94f061"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_barley_meal_biscuit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bbc5a20dffb8e903063b1a89af02d3a31908d3ed04c390a2d8c00669cbf78f21"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_beetroot_with_cabbage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe225e9bf15214500bcc702ce598f213ccded74be2bb0068d0a87fda5e3a47a8"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_berry_barley_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "82b29db4ebc16a9cf8576271166e33fb69d23c2fd55f6c667a30b91d1f0f503a"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_blood_and_onion_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f59bc311122930fb65b349c9088f92e809da48ac8ece2bcc5570f8520c707ee0"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_eel_coils", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d3889e4e6cd9d877f92a0d775c089f651e752c9b47300a62ea1cb7313c384f5"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_garlic_cloves", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7807e74c6ab2daf8c6d1a07d6d44a8fc469ee879a492843f27a4f9b9305c2fcd"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_grain_with_greens", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f71b761b69271599b8dd611901e574eb4fd03b65e4942c771a3b8d4aab65cb5"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_mushroom_pottage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "92e0c43bd9ee09f7482c4f4daf457dc1ae24a51b74eb13a09324f0bb24f179a6"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_oat_groats", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a9718cf2e250ce88ba2c3ac525bd275a52491c6c79119742b992f1f5056eefd6"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_sorghum", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "226e4ecabf392661e26a2e0dab5a2df42acd715636494ed6d95019c3bdcd2cd4"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_braised_kale_greens", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "434b601f3dd995adf8c79edf9a355fa48bceb8d392f4dae45ffb4cf0da1a63b2"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_bread_and_mushroom_bake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "97a67ebb067fc5251bc672de591cc05de50d2e50faf42c91e8910ef3cfbadeb9"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_buckwheat_noodles", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2be1373befba65a46e443d7f72bc016453be6cf07fba0514ab127a219be8a8b4"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_buttered_cabbage_ribbons", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d981493950cb973e1deecdba3ed70ae1b66eb41dcc745ce35d01521753a392b"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_buttered_oat_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1c8137a641cd7aeeffc38bb43cc9febe6cf2494de2f9836bad408149b7fc0beb"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_cabbage_relish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8d12f8ef86ed6b8a8de245757826e61aa12027e416820a4391944e60e8b591b3"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_carrot_and_cabbage_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b357937cdfcce5890fe8d6bbd21c18c5dd666c9609ca771fe784dd40e649b3d0"),
	];
}
