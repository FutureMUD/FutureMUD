// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory08Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch001() =>
	[
		new("commodity-spoilage", "Smoked meat commodity spoilage", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f4c4767d92fecdadc345d4e178c5f82ab2497da4cb973d1f39bd35253ba83768"),
		new("component", "Antiquity_Ostracon_Surface", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a3eb133a578285939b063999abc8887fb5488c834b29f146ba39c349317dcb1a"),
		new("component", "Dressing_Bandage_Clean", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "24739b692267e229d0c518c5ab2964c7dcfcc3a0c95a6e46a63ec835433f3515"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_caribbean_callaloo_like_greens", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f4cf3291f2126adc3ec12417f018ac1fd9537e8a09f073d2889461d19aa69c26"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_chocolate_house_savory_meat_puff", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d4d12e338906d9141da02d5cfab0b6debadb80851507918d8a4900ff8160cd1d"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_dutch_company_spice_cake", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d2473716d0ef6bfc9c36c0e78bbdfd3da4f318260456a2230afe33c551c80dc9"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_candied_chestnut", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb9eac1e38493ceae443cd9e0148550d0c7b3f7f350973b393d2f6aa29c1aba2"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_french_cheese_gougere_puffs", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7aa7beaa3ebff1c955eca900d78857cf978292acdd3a1c847a95b5d195bf7e36"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_german_potato_dumplings", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "96a1018c9912bd170736270831cd5d40a27b88b4c5e6376f70134d7272ac2279"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_goan_coconut_like_fish_curry", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1fc6236b2d86ac0acc0611d9233161c503439f79f8656ddd60bef15eb291bcc7"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_iberian_crema_burnt_sugar", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ff15622e6f031eb2ce3ff3ff859bb4fcf59bc89511e064146f309a401b2e2990"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_joseon_royal_gujeolpan", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "99de9364e658985d7956c4524ad8bef145197f6d6481d2213a5a305a7365c4a3"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_joseon_royal_neobiani", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "20853659c199166aa22e365a794cf2e8b7f15705a14e4232d736488e3856e737"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mesoamerican_convent_mole", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "17942415decba5504002e2b59cdf93db1b6c6d124a743b3998e8a8522fdba368"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mexican_barbacoa_consomme_bowl", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd9fa706c03018a03a1125a5f6e65f9b30619b5c132fcabe1312e2721187d14b"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mughal_kofta_nut_sauce", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "82edc9d56158e84234125c4c2e2a757db2ea7fb4ce6cbf3a7ebf4e6b7f3ff1bb"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_mughal_tomato_meat_qorma", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e0842b9b245a38cec6cbe16be2a3116b7f274687e426aac566863a4e18699a82"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_naval_lobscouse_pot", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ab0d61d5095b687d81b08de0cbf461ea1f33150fe143b7ad9387017295720f69"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_qing_shark_fin_like_braise", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d9d772066d02b48fb0b8a484d847533b70b0bf8969c7fac9ebc40de851c73c9a"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_senegambian_tomato_fish_rice", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "060185bad44231fc6867d3afc24e38e48df0418ea4b9df683ad9ad6b4f50de06"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_tokugawa_bento_theatre_box", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8d84da28be4d47d0ebf2f5018cff0312022c352e2d49c70692f3ca8f6545541e"),
		new("component", "PreparedFood_Catalogue_earlymodern_food_tokugawa_nerikiri_sweet", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3db797a427846bd55734e34381e38597a9e5b158eba961fea7ee103841ed662c"),
		new("component", "PreparedFood_Catalogue_medieval_food_almond_lamb_harisa", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fd8277dae0c0c9d5f3773d99ef31eb84963542f3eef602b885ea14bcb0c5fd38"),
		new("component", "PreparedFood_Catalogue_medieval_food_infirmary_almond_rice", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "953c90481cd7eaa4cb3cdd651b118f10c37e086d5cd0c673894dc0b3a82272d3"),
		new("component", "PreparedFood_Catalogue_medieval_food_japanese_mochi_offering", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fb34f6aa1504de9648772879f3b9c3e43b8dca5e8fb5273c77556d5d3e4222ef"),
		new("component", "PreparedFood_Catalogue_medieval_food_longevity_noodle_feast", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8587e33d1f68d0c6bb3859e23bdff844ecbce3c8d8f8ed013af10b595d4f74c5"),
		new("component", "PreparedFood_Catalogue_medieval_food_persianate_herb_kuku", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4122659a645780e88d1e23ee59c0e27ad34ee5806c09519123d93d67394a9d25"),
		new("component", "PreparedFood_Catalogue_medieval_food_royal_heraldic_subtlety", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "20c42a9afc440386a8a0b44c6587b87e7f2802f4e92b6ef8175e4517c4a4b765"),
		new("component", "PreparedFood_Catalogue_medieval_food_song_market_filled_baozi", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fcda4c5046b8dc9dada0c31d3da480a1ce605f154604039c41301379f7488dba"),
		new("component", "PreparedFood_Catalogue_medieval_food_stockfish_almond_pie", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c63f13d8942fba22501a66a2a169fcdf08cc45e1f0b8e9deb485af1b297ca21"),
		new("component", "PreparedFood_Catalogue_medieval_food_swan_gilded_roast_service", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d0752eb1c487aa6a99b2dbd26c5c225c63c415dbcf8d60ec035249d7add0b277"),
		new("component", "PreparedFood_Catalogue_medieval_food_tutmaj_yogurt_noodles", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eadda0f91c083380073d7d0bbd9bb38130b5f0f059c2f8275fdc787f746f1d99"),
		new("component", "PreparedFood_Catalogue_medieval_food_yuan_mutton_baozi", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fce16ad035c2a82392184fb3f49834671985d74fb0c754df8aef63e24fc39134"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_bean_and_leek_mash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bbcf0a4550de438bc298d245e01d075dc488ed4970f0f3e281e1e9054a062d9"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_bean_maize_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "458aeeb4552e1d3989463263115d0953d2eac8fddc45bfe3e0a6925d8fee579c"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_beef_and_barley_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d122ac964870169f1129c2f7a5eca59de27d5d80d3df5719159aa197a4d6e76b"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_beef_and_cabbage_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ef15a7335f34ce522a7df223da79c223f1968f928f3755d64813b085c75ae207"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_berry_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "af11bf0a08d79942579e559e435ea30df6d017da922a003fd99133ff4f608561"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_black_eyed_pea_mash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6617cd50e86bfa2857f6f4000719d7081af413e20ec76cfac97252fbd8cb1f66"),
		new("component", "PreparedFood_Catalogue_preindustrial_food_blood_and_grain_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cf66001b3725c99d3ebb4186dc70b14acb4e0e1529d1df3dc24c57ce02868297"),
	];
}
