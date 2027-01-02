// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch001() =>
	[
		new("component", "Antiquity_Wax_Triptych_Surface", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "34ed7288469966a72663ad9625c7c8a7deb2efb46c496d0643bb014ef25ee1b3"),
		new("component", "PreparedFood_Antiquity_Porridge", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6ef0f0d9e7b627fa2fb8c482afc09698f035fe3bb1d3cbbd73da7e81961cf4ea"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_benin_plantain_like_meat_pottage", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d09023a9dc02e4b7b132c2cad0edb5c88a6d85d58711a253bb1387d5f8666f1"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_british_layered_trifle", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "aeaf3cbdd84fd288074cddd23051beba4c4aff7b9f3273eb31f3add5bf3910da"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_dutch_spiced_speculaas", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "11b449fb166f7818b4c1cd6a3cb6328ea7c4ad5baecf5df906ca3e9a422c7ca6"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_chocolate_almond_dragees", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8efd49e4c69e674472bdc1e636f702324cfea8244b99aeffce20ac6cb43e5d18"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_kongo_cassava_leaf_packet", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "afe16acdb0e0a309637cf4016c3e58df0712b3cdb95fa5bfc296d3b119e15f46"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mesoamerican_cheese_chile_tamale", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "519e5e06111e279d54134aceef66ad58e89e2df73a0400cc6c451c5d9c7ee7bc"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_punch_house_spiced_seed_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2be539f10c5ebd9b150e50f9345decdd70c0b06a08af7c9bad3c54359b6ff252"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_safavid_coffee_house_saffron_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ac5094bd055d7b673f5cf4d393a84106d98098826b7ddb5e7f2234cee4ba655"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_senegambian_groundnut_meat_stew", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e2f6a602bcf4d54d6550422bdff16896b324823120d324c27bff82674bd7304f"),
		new("component", "PreparedFood_Catalogue_medieval_food_heraldic_jellied_meat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "66ada2a4882a8029f0c20b2e81b45e41be9a955b29dbf838d1a4211be539c54b"),
		new("component", "PreparedFood_Catalogue_medieval_food_lamprey_spice_pie", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "898c78bf0b3e8d55801cd4e1a380ff8969aa82d39a9da115c7b8e196f000c40d"),
		new("component", "PreparedFood_Catalogue_medieval_food_lauzinaj_almond_lozenges", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c5b3858b52ffab48789be7d8eeef95e022d4d08eee32fcc07799e184dc0beec9"),
		new("component", "PreparedFood_Catalogue_medieval_food_mid_autumn_moon_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "620795419290dfb176d676dcf9dbc921ec9dcf027c00323f9908821ca50573fc"),
		new("component", "PreparedFood_Catalogue_medieval_food_monastery_honey_wafer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4ffb835b56fe417f69beafade095c31d211a9e0fdca665eae1d4240d3f761bc4"),
		new("component", "PreparedFood_Catalogue_medieval_food_sahel_court_millet_couscous", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "860f65d98cca03e324f47bbab516a949d2b46047f4fb8c63093396f5c422dd1e"),
		new("component", "PreparedFood_Catalogue_medieval_food_sesame_honey_halva_slab", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6808505ec63f35e3bedb605c86fc5f2ad25a228a232b89d250acd091dacb676"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_barley_cabbage_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4eb5d7e8274ad189275a007a153ec566447098fd9d1b0a0e5d99e06e0023bd92"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_barley_supper_roll", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d6083ce66ae53b9e06d3944e3e0fadd9a8fccb94c6362ceaf534162c3c5c6cb"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_barley_toast", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "66a5d3262ed752894ae1df1f28349d87ff44c137466a5b1be7c6721e44925011"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_berry_filled_dumplings", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8bff6ce63a7d4240913a0acd737b01be429ec3d38395e30123eb965443df5f3"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_berry_griddle_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b4729bf0ec38f95be5bdd577cc645dab4ce8cae3724246696a981070a5aa5529"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_carrot_rounds", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2a2ce097f6d586632d3345a9afad35100b0c700c46f3a0f181bba8f870da9bf0"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_fish_dumpling", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "25ebff3a5e138eabe22e2a8623cea770ae952e6b8587ffdae3944e380d09dfaa"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_boiled_lungs", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a42f40459aa4d0b2952df6e10edb9082ac56ef00c946e8931f45c69007af137"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_broth_dumplings", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ee249f459b553e06eba288c0d2ccd1f651634ef1b3f0e6135b702301b6cd684"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_buttered_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "259697fc51dc57db35e31fa82d35479afecd761d01eb8a2539585b4a37edc012"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_cabbage_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "73584d5dd7360de3a4e356ff8c4b074daa615204cc95075ec595c9166fb8ddf8"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_candied_whole_fruit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f82b2ef653862a995b24b49b5ba82e75651ba9f7e8d65851a66b79444347f204"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_caravan_date_meat_block", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8440158b28fe289db069851296d8c4316165ff6dad369c75a6c3701b5ddd045"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_carrot_and_onion_mash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "84db5aeabb0ef321826d40b1b1ae056d3116a444f14b25a5141dfeb1cf8d1094"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_cassava_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac881e0efb96a7a37ee423e00397fa7c1734f876b1f2727986fa9d9382c5684a"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_cheese_baked_biscuit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "88525b3689f4cda764a79e05cce05223d40b142f9e5dacc61fa5c7af1852e563"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_cheese_omelette", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4872adb8e80b07de254717549e60cb0723dce1aa2abf1099f17fb67619e62557"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_chicken_and_cabbage_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "54c9d259efb22d90238573c3a9bf1148263f315464ce8c22ef9dae738dd7187f"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_chicken_leek_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "faf27b60318fdd0a75cd1311c4cbc4628d4f94d9ee248c75ac98fa253a573d61"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_coarse_meat_paste", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1bb7a80421e56b2137e75cc08fba67d1b31e91ad830bd3792fb2fbbaf21ee38f"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_crisp_fried_shellfish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7cddeefd56b46d6d36cfca8a950ad9ebdd7b749feb956483c5d19a27abf7374f"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_crumb_baked_oysters", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c9a81e03a47722c7dec6bb38c8f921030f6cf34c030b478d68750c4d16271ca7"),
	];
}
