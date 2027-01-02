// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch001() =>
	[
		new("component", "Antiquity_Clay_Tablet_Surface", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "65b8da664cd7d0ce3179de215ee99ddba14f04d3f6c833789acc7cc8068bfad8"),
		new("component", "Antiquity_Parchment_Scroll_Surface", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e3f97e98f5870f1155772bdceda9e1e8cab4fa3bd770b7b7886da636f9b93f1"),
		new("component", "Dice_Pair_d6", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f44bb228cf1f948151eaad1cc8403b497dca45ccb791de9069346fe53663f2b"),
		new("component", "PreIndustrial_Censer", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "79506a467575b8e0a05774056a3d61ec96aab3cdb35ce9f78f378ae1adf84caf"),
		new("component", "PreparedFood_Antiquity_Preserved", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c18c9b88fc78d6a45e67b69e9e36fc1f9ffd762f06474404e1d720e87a8233b"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_benin_chile_pepper_soup", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5f18a437940f66b181f3846a6ae3d7341980e25bedd8a819fdb3172ff58a1e0d"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_brazilian_enslaved_bean_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3c8f5ff8d4f7dda0ab5b0f181976707ab01aff016cc480a1da7cf2a2b41cb3ca"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_british_steak_kidney_pudding", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1c714e94fb8a30db2ad94a775ac15d0269491bfb6c46ff71eb2800553533aac4"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_british_sussex_like_pond_pudding", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7be492f89c74bdc89a1683ca3d6d1ee4ede789f954364efe6effc1727526e348"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_company_mango_like_chutney_toast", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "92e8862658913e0fde1b977b91773ab4c37141083a28596dcf2ec113ebe55425"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_coffee_biscuit", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f39accf5769b61d9adaa68470b93f2e3636b9b0b22fa7a75ae19d41b7bd9355"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_fruit_sorbet", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "87c27f821a032823fccccab869163dfe00cd6805fb25bd8801461ecc84f7eb2b"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_iberian_cod_pil_pil", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "558a0dc3a69ac79fd039997da2071d79359d15a7fc7afa881ead44639c4b317c"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_iberian_new_world_tomato_fry", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "77f3f8e04447940151f5fbec1320001a231a2ba079de6e19968cc2c6d6c73019"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mughal_mango_like_ice", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ae86516790b3e9d7a23755565f2776669990863943a0adbbea4177e7bb226e5"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mughal_murgh_musallam", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d9d82c91615c0ab129a4a985db51f4f313b4a4062e80792be88435bebc49485"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_ottoman_green_pepper_dolma", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c58084711501b9209ba7b43ba8e83e3ff9ad4a9f73869f723d6214142b43a687"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_ottoman_imaret_meat_rice_ration", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4b3e3e17124175ae2e98db70c8b52b537765e5ae2a2ad36321100ebb1fc6af76"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_qing_candied_sweet_potato", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "48f860a5626c419694d3915c9be5e6a4608746ece1390424904584bb8bea1681"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_qing_eight_treasure_duck", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "68b7bf5be38cd68b57d9995eede57d8c6f29f0e244ed899c5272bdfa38750b44"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_qing_maize_millet_relief_porridge", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "38db6637b33efa5be1ea557f69ee3cc1da81ad54411de560c989463d72f999a9"),
		new("component", "PreparedFood_Catalogue_medieval_food_boars_head_ceremonial_service", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d35adaf5cad18b45e33f84198bef1ccddf8a704c4fc58560edbccaea5a8f2b42"),
		new("component", "PreparedFood_Catalogue_medieval_food_byzantine_fish_roe_spread", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "77e92aad8132cd748ac3bdac424066617845aeab598c75e5c5c3f81b6c1158d8"),
		new("component", "PreparedFood_Catalogue_medieval_food_byzantine_monastic_lentil_paste", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "070f372a749bfc16f59cc22bd78235f4799770ddf0b319855008c1a115a055c5"),
		new("component", "PreparedFood_Catalogue_medieval_food_court_spice_wafer_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9246265d7508b892935b489b7bc8569c803f1451da5d1ec42d6234242af433b8"),
		new("component", "PreparedFood_Catalogue_medieval_food_korean_mandu_broth", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8dda660f5ac60cf4415cf76e028990ba0325927ed3f9c9c04a5bb27c08045018"),
		new("component", "PreparedFood_Catalogue_medieval_food_lotus_like_seed_moon_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7162608b0751b72ec1c2ac677aa9f3b5224c8664a8f5ba382f456690e12ce9d5"),
		new("component", "PreparedFood_Catalogue_medieval_food_mande_leaf_sauce_rice", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2bf67c58a136cb08c517ab8926ab11a05fb9d788194efd51217ffb262055374f"),
		new("component", "PreparedFood_Catalogue_medieval_food_monastic_plain_khichri", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7089425db9bf6100dc815bb0bb4170818df6a9b9bf750e9ae5808b58f6831f4b"),
		new("component", "PreparedFood_Catalogue_medieval_food_shishbarak_meat_dumplings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "28e624604ac045b12f2655258d2feb3527eaf3178ad7e996a680ff0519d6706d"),
		new("component", "PreparedFood_Catalogue_medieval_food_spiced_wine_trencher_sops", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "abae166c5faca19049861decf9b22858c655b2a9905c1714b89247156f4e6c29"),
		new("component", "PreparedFood_Catalogue_medieval_food_yuan_mutton_wonton_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "166e26958b3e2cc185369c50f9badc067a17ad008b9d2bd7255fa1fa6a4be46b"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_ale_soaked_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4b68afc7eaa7f38a8b5f2b9d945b1cd142b530064f7dbe62099844b1f4d84798"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_army_grain_ration_disc", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5cad8d05b75e0f78085b333e632a54858bfc0645786d1910bab12baf2923a02f"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_aubergine_and_chickpea_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2138b853c7e6065862e43cdfd14a2f006f6f98acb96222d6e98754537a02b6ef"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_baked_squash_halves", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae380be506776ef8a583d937bdf6bdf6896d643e6f4da66325a1d55accc792b0"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_barley_and_onion_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d73251fc48112ffa4b7b3ac523e833fd1b88dfc8aa03b6ad0eca062437e929b"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_barley_batter_fritter", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "33a02fef74ab7653b447a8fed114ce48a47ab62461885ae85e8ed55dea165dba"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_bean_and_chickpea_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f91ba4f363e7ca5e032231e82060aaafd846cbf8544ab8f47252e62dfc444e2f"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_beetroot_and_lentil_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca79b843e99fe0f8e41470ed2959242f9e3ab4b3017a4a9bfd148aa8aa4e4ceb"),
	];
}
