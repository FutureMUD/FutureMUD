// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch062() =>
	[
		new("item", "renaissance_food_ottoman_quince_stuffed_meat", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ced4be5307c108feede4cda198e7595cbd47e220959e26aba3b90eba34025928"),
		new("item", "renaissance_food_rolled_sugar_plate_sheet", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "64b3f116d6127dea83c9e0cea720839df1ec4996e50c90898d0bf44fdee5fbd3"),
		new("item", "renaissance_food_safavid_spinach_plum_stew", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8bbda91a03662db79d7a28ebb5f6ee29ea15aafdfb1035dd30bfc12db270dd82"),
		new("item", "renaissance_food_unpainted_sugar_sculpture_parts", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4c060fa65b0bb0bc3afb79e59584b3a9a8cd153009d82826bb82f15ee18e0c8b"),
		new("item", "renaissance_frontier_tall_fur_hat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0b15d84fcf22f64fbcc672b31c2251ed1c5c4130b3f0e42d9a140fdb127af948"),
		new("item", "renaissance_furniture_and_campaign_armour_tree_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "660c44c65fdf3876ef5d59b14074d51379c3fbcccc45c3b4e9dabc4518003eec"),
		new("item", "renaissance_furniture_and_writing_table_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d72734b1db84683f79c67c5a2b6ba0c6c729e7ab3c44de67222dc925bfa9aa1d"),
		new("item", "renaissance_furniture_cef_specimen_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6df194478f37514d71ae35955fc6334e0ef48ebb6474494d398a4d69443a8e3f"),
		new("item", "renaissance_furniture_cef_textile_drawers_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "deaebea4b9163cf0943f3f521d24d7744b7763efb435b5c0d966887d7e66f42b"),
		new("item", "renaissance_furniture_cen_porcelain_display_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5799504d222ddea2e69545fafcf4ffd0600258e841daeefdf5c4ffae98a306c5"),
		new("item", "renaissance_furniture_cen_writing_desk_04", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "966191034bce28b6eeef57ee62c04e3bc9fc0c07252fe35bb70aff95cf13ab13"),
		new("item", "renaissance_furniture_col_bookcase_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d9cd180247090d879c19302186eafb2b2d4fdb42f39c5add937ef9f5bea3c33c"),
		new("item", "renaissance_furniture_col_glazed_display_case_01_lockable", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c640008bc1d92abef77818e1c27cafe09288cd852a653a6f066568205e444893"),
		new("item", "renaissance_furniture_eal_open_display_cabinet_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e1681d553f4d600c277ac8b4386472e5649d531a4cb8c386751f9584ff27ae1d"),
		new("item", "renaissance_furniture_eal_two_door_wardrobe_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aeed2dc9b37b19c1207b31989e0e0caf1e658e2efdf672d6518df11d1f611519"),
		new("item", "renaissance_furniture_east_asian_literati_display_shelf_stand", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5436c8d9a308d6072fc0ce5a0e36e805a242625dfb99da3c9d85a5258652f4d0"),
		new("item", "renaissance_furniture_elite_household_chamber_armoire", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "baa98e33c932131a16cd3b610c0ccb32330feeef6ab05cedd555fe03658019a3"),
		new("item", "renaissance_furniture_eon_secretary_cabinet_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d20958821c2e8cce16997e2f61c93f5a3732b23baee5e6046eb4419b249b39bd"),
		new("item", "renaissance_furniture_iba_lock_fitted_armoire_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a73a61c6a185d0a4b37f875ae2f817385be31a477d3bd93372b477a2bf7e134"),
		new("item", "renaissance_furniture_ind_display_plinth_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "775fa1b6af5817fb3bdbfa61b7ffb73c0ad14c97d036dd6b93876569b32839c9"),
		new("item", "renaissance_furniture_ind_statue_pedestal_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f80ab7fe260689272b09fde816df1a4ecf27f86d5ff11679732575eeb92eff15"),
		new("item", "renaissance_furniture_jpn_helmet_cuirass_stand_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6d192abafc428c372c8a9849ac2bdb11b582b12a5c538d624f13f068e456233d"),
		new("item", "renaissance_furniture_mar_apothecary_drawers_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ea9ba1000328f61dcc3dd380f5ddfab2d9c179b24f763d48ea681928a946848"),
		new("item", "renaissance_furniture_mar_large_storage_cabinet_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "36f0d433e6b2bf33bce6d466340f00d4447aaafba2144d24ef2621e9bf363f9a"),
		new("item", "renaissance_furniture_mea_coin_drawer_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8f12625461255e2d81f9ac5735430cdf120ed3d68692c9b43276ebc4ea449bdb"),
		new("item", "renaissance_furniture_msea_counting_desk_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6343c46ea1a67d5c16bae2a2246f91f22a6eaaf234b10b2996f5ea53ce23b364"),
		new("item", "renaissance_furniture_ott_coin_drawer_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eab87726150367cd741c24874eeffbd5c6378d3a3ab7ff58787b6208ac5fee09"),
		new("item", "renaissance_furniture_ott_folding_side_table_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d61c256c81f9c81f6f6177bca2816f4ef704bd9f730c1cb208fd188bf6374600"),
		new("item", "renaissance_furniture_ott_plate_display_cabinet_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dc3cf2f1a7e5a4d1c448ee028bc15f0bd3267aeb648b2f7bed5c674e9b1eee81"),
		new("item", "renaissance_furniture_ott_service_hutch_01_lockable", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c9f9b98f59fba240a0ca7935366592e7acbd6c464f029f14c4a6619b8275c250"),
		new("item", "renaissance_furniture_persianate_court_carpet_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "08eaee3856a1420dcea63ca53afe1e2d9071498b4273cb2e07bd4f1c136a3be1"),
		new("item", "renaissance_furniture_pip_stepped_display_shelves_04", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d89ec94edbdc86fc5fd19d346e0032008172454d1493aaa606f30315984784f9"),
		new("item", "renaissance_furniture_pip_writing_desk_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b6cf1d580023b7c0a016d2711e5f71096d473414c3c821b71b48678675c4a9f6"),
		new("item", "renaissance_furniture_sai_corner_table_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8316ca8dc79c518eaa035b33ba9698fa3464a500d24bb13116134a537e0b1602"),
		new("item", "renaissance_furniture_sem_chest_of_drawers_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e93a23040b8c5f9e69f8a0ac1ab2b39563141d7e341a846c2822f4dafcdbc872"),
		new("item", "renaissance_furniture_stp_lock_fitted_nightstand_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9db3f2518eb40a48e6fd8695cec48691321a9296df37e3b662cd83f8c500c2b8"),
		new("item", "renaissance_furniture_wer_coin_drawer_cabinet_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1da537a5b8fdf04ecf412be4785df587217020a69998d0148c77f8c9f44c1efc"),
		new("item", "renaissance_furniture_wer_stepped_plinth_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5fcc45d96d60ae8207016730dcc0c9900d842f10ecab5fa24deb9de3d670cb78"),
		new("item", "renaissance_furniture_west_african_court_palace_store_cupboard", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a99a2bba073762bf928cdf6d96721bab6f6ef40ac1af601864a8585f874af43"),
		new("item", "renaissance_furniture_west_african_court_regalia_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "de3995e05290759434d2852339a6a226826cc6a7aeae951646e94a19d82aac75"),
	];
}
