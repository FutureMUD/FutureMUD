// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory07Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch061() =>
	[
		new("item", "renaissance_door_sas_hatch_237", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e5e89c0997307f4f21084443aea207cd3d0530da137a8400d2bb636dcb7b8d68"),
		new("item", "renaissance_door_stp_grille_403", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "43a11bdf2bdde775669dde02f14e8eb95f36762e1092386e72ab4061499c94b8"),
		new("item", "renaissance_drug_camphorated_balm_pot", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d446f1ba82caa3547685c91adee7728d0923152f74280fd1e6a51db3cc1cb166"),
		new("item", "renaissance_food_andean_army_charqui_ration", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f822fa441986f582fe0289bc2e53b83f4237f2475f16b91f830582e4b2c8b07"),
		new("item", "renaissance_food_andean_royal_maize_tamale", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3e90db2d827aed69c7c559e7553e2df6c2cb5eecd6af0f82c01214dac5dead4c"),
		new("item", "renaissance_food_escabeche_uncooked_marinade_fish", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "66b33f9063d15bc88fca4468c4bcab5df284d676879aaa52ee082b4f4854f03d"),
		new("item", "renaissance_food_french_raised_pate_en_croute", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c455999a5f3c3b2882b28334cdc82e463e41cea88e7891b827494486de0f7fdb"),
		new("item", "renaissance_food_italian_capon_tortellini", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dad21ba803311081f876dd652ec873c461f5353783433eef628ad57f11fa7850"),
		new("item", "renaissance_food_italian_fried_ravioli_sweet", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "94bcc1935991ac6c8e5333d08d64e3c779d7f42993801e5dcb052ea59c60f506"),
		new("item", "renaissance_food_italian_herb_cheese_ravioli", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fb5369abfc89386063ddb9da1f50d5708f884bed971523ffb90c875ff5c79411"),
		new("item", "renaissance_food_italian_turkey_capon_style", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6960ad983256ec91449a3e630fddc9f5812f55fc919538a98bc2a78a96483190"),
		new("item", "renaissance_food_ming_mock_goose_uncooked_roll", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0aed44cc544d7cf801b6f7bdd6216584e248243df72a9f972018c0e6441d9d0b"),
		new("item", "renaissance_food_mughal_yakhni_rice", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "26d505dcb4e025980256c7e23dae35c13ce3d61eb615dee2215b203408143a8d"),
		new("item", "renaissance_food_ottoman_vine_leaf_sarma", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8eb4992a3ac2c489a4b6df649b2e855a7c76475449a0f8be31c6ae8b808a082d"),
		new("item", "renaissance_frontier_felted_winter_boots", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0da7324356b33c79ec6b15e2814b67da31670fcd03398aa1f08e60df2983dce6"),
		new("item", "renaissance_furniture_aca_compact_garment_cabinet_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4758d49a070f0751e1d2d71f682abdafffdb9f757e4b59624654f7f8991ec976"),
		new("item", "renaissance_furniture_aca_linen_press_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dbbcca935bce274b162954b2fe9bb294ce1427ae75e01e85d0bf06b71e4bf5c1"),
		new("item", "renaissance_furniture_aca_statue_pedestal_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3a2ff27fab14434c9bbc716db9c4c7183e528f5ed436cd2be2cb5298b50f1da9"),
		new("item", "renaissance_furniture_aca_writing_desk_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0009508f1c41c664a28f02c6df7b5553fe570d66244167288f25f7315e2a6c02"),
		new("item", "renaissance_furniture_and_writing_table_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1865719619b3ef3848c768a99b184829be56266ebfb52d151b986ffc40ba5eb1"),
		new("item", "renaissance_furniture_cef_glazed_display_case_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "337df1fa876bdfbee87fb70d939bcd14293126745a48ed552a3c9accaa389954"),
		new("item", "renaissance_furniture_cen_campaign_desk_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3b837fcc06ef98ba6812ea49127d936991b81a2262730479836fc4bde0542ef8"),
		new("item", "renaissance_furniture_cen_lock_fitted_armoire_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4190284f4eb70d32cde45879631c9c88d6c44a784cf4e42c86c9a03b59416fed"),
		new("item", "renaissance_furniture_cen_nightstand_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "739c97585bc578a1e00ad3276aa055527812e13b49279c68371ea038d3c2f4af"),
		new("item", "renaissance_furniture_civic_guild_charter_cupboard", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "78f9255258c6ed3cdab6d41c6d8e1e709a8f03ee387fd3c6f02f7e4a405c3def"),
		new("item", "renaissance_furniture_col_chest_of_drawers_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf59108970a6ea8e9affd8b4a71512ef6743e0ed94849566a0cd95ee35350d0a"),
		new("item", "renaissance_furniture_eal_document_drawers_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "afe23a3f91e1f39d218736a5a017096861ce9247ce66b70e3120407827319a79"),
		new("item", "renaissance_furniture_east_asian_literati_garment_cabinet", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fc329e61c6edbd5cd09aa4b307056d9b73431dab659c7651901b709e4111ed3d"),
		new("item", "renaissance_furniture_elite_household_display_credenza", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9dc3b6ef13b29e80d3db886763af8663cddf439fa6e97a807b7b5896c4d3c4b8"),
		new("item", "renaissance_furniture_eon_slant_front_desk_05_lockable", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cfd7523a0384b8cecc3774e649820fbb10a24b56e2d80a3225977ebadf72a8d9"),
		new("item", "renaissance_furniture_iba_wall_cupboard_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5daf126a1de5453f47212f3f136cbb6c4a49c969a61fb95709f1b54dee8d1715"),
		new("item", "renaissance_furniture_jpn_lamp_table_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "df5b815b8505cfc64698d59e9e216fa4ff58a70906f4ac72cca9e92c02185e02"),
		new("item", "renaissance_furniture_mar_apothecary_drawers_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6162acdf8ae751c5fa72e08916dd0841acb2f94defb44e045d031b9225b03dc2"),
		new("item", "renaissance_furniture_mes_writing_table_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3186f8387d8f5ed05996a023494095db8099ce57d62601411dfa2e107c8c611b"),
		new("item", "renaissance_furniture_mesoamerican_market_platform", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec9fe137e1fb72a2cd4a3141aa23d628517762d854049c57bf444b8ad654fe41"),
		new("item", "renaissance_furniture_nba_bow_rack_04", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca43214384e4af07deb85b4e7fef3cab83ba1de63537cda9c239b5f9b4ba58a0"),
		new("item", "renaissance_furniture_persianate_court_garden_service_table", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e79f0d12bb39a0817962da5a71799291474d0c5a177c52c350c09537042ff4ab"),
		new("item", "renaissance_furniture_pip_metal_armour_display_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8512af8ec968515db166aedd63e5a067ab968ede5937823662c021d1574cb777"),
		new("item", "renaissance_furniture_rse_matchlock_rack_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ef53866b2e2e9947454b339396a28f70a046b1e51f98fe52bbea0c87801073ba"),
		new("item", "renaissance_furniture_sas_folding_display_stand_03", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a3c1c366dadbb9e3fc5c01e496671745f3c3740aa8935de10a628b33253da414"),
	];
}
