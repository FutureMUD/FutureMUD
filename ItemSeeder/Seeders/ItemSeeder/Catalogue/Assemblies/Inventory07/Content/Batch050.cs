// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory07Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch050() =>
	[
		new("item", "medieval_furniture_hallboard_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bfdf2bda77234b5a1f5a62e737a46e8a9aa9809df67e015c4091c3766e3f0ab9"),
		new("item", "medieval_furniture_islamicate_low_feast_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "43dfdc79576ac926fcfe42d7873bc6fe4e0ccf51729b2cc10403a855b8be5da2"),
		new("item", "medieval_furniture_laundry_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "72346ac212ef58f22ac36a2132c65657d67e88f0afd487742b7557f02a0d24b7"),
		new("item", "medieval_furniture_portable_book_stand", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "570da6eaca409e04e0a6aa143c7c9eb44f2b1f12600b0fc2f7958df67e1af703"),
		new("item", "medieval_furniture_sloped_writing_desk", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "99b6901ed14f84234936a5cffe28e36109d57ae121647235da2531d80c894015"),
		new("item", "medieval_furniture_south_asian_low_cot", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "696618fe1a9bb7289786cd1463e62afe1d1b2e28048174a4a22053ee0e85536a"),
		new("item", "medieval_furniture_steppe_felt_sleeping_mat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6aedd5ab37635ec74badd47627cd4c49b62923d47e666acb0aa605b5ed002259"),
		new("item", "medieval_furniture_steppe_folding_camp_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f1d149a4820e8b34af3fbc1151cf09b7742c6daec2b3bce569c978e1a8540974"),
		new("item", "medieval_furniture_steppe_tent_chest_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "073c3b41a0ed3c7039d4e8896c78fefd32f8b80c12b6fecc5486fbbf8ee79a7e"),
		new("item", "medieval_goryeo_felt_hat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e2a27adf0ad60c2a208f0e8ceb7f702ff715d3edd281242483408fb9186908f0"),
		new("item", "medieval_goryeo_korea_silk_lined_jewel_purse", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a9a9a37fda7a22a5c4c28fb6ae323618bc3a374a975bbb72c8910f2d4dc2c92"),
		new("item", "medieval_hindu_carved_shrine_screen", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "be932692d8149e27ad4c8dc25bdc684ba74a678bf07a91e9296bb68ccad902e3"),
		new("item", "medieval_hindu_temple_supply_cupboard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3396062b6649947b033dfc0b047d541c47709cf6dc87644d2b14852a5e7ee92c"),
		new("item", "medieval_household_work_sash", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9087b54348ec887d1ec98c3e8344271a9e76bb82664c5e6259123bd5affb4214"),
		new("item", "medieval_industry_stock_blade_blank", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fea41b1b16a15a6208fa87bb8949f1e62da5fd2372b1aa802e851d81c767a7aa"),
		new("item", "medieval_industry_stock_jewellery_setting_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ca50be0de05faf0a953200d0a2e3793bfc1157aa727e26134b6d3163be952af"),
		new("item", "medieval_industry_stock_plain_cloth_bolt", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "54bee8c19a4e9a8a745e209286c3e1abe44ab69babab7fe94630723d375152b0"),
		new("item", "medieval_industry_stock_rag_paper_sheet", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "56f8c77fba6d9c4781f7e6fe908a49f100d68b8742a903f5752114e832c23d82"),
		new("item", "medieval_industry_stock_suture_thread", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5819714da97f8f02ce8699ad69d6740730ba89179e4a5b9bcd14301bc0a0af6e"),
		new("item", "medieval_islamic_madrasa_text_shelves", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "09a70a7ab6ce75b66b91d69fb8bae46f30d31b8be276d07d3315afdd485e846e"),
		new("item", "medieval_islamic_scholars_jubba", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e05c578077745b3aaa25ddfa290dd38977c197a062ae8302ece6052d570f27c"),
		new("item", "medieval_japanese_suikan", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8080cadc108a33d0516e6a263ce8614260186dad20ac254ca160662f4f9f755e"),
		new("item", "medieval_jewellery_elite_court_girdle_jewel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb4c020b8533847b3a69996c5a08e834617580265153692017e80258903969b6"),
		new("item", "medieval_jewellery_garland_fresh_ivy_wreath", "medieval", ["medieval"], ["item:medieval_jewellery_garland_wilted_ivy_wreath"], ItemSeederOwnershipPolicy.RequiredRelationship, "6e067beb24981ba441aab27f98b8ee4425621e432ec0a036880e56852e3459ab"),
		new("item", "medieval_jewellery_garland_wilted_blossom_anklet", "medieval", ["medieval"], ["item:medieval_jewellery_garland_dried_blossom_anklet"], ItemSeederOwnershipPolicy.RequiredRelationship, "70ab4aa41dbf40110eacbc73ef423c8604c3ffefc0f3e6fe3b0d4aa1951a8a5c"),
		new("item", "medieval_jewellery_garland_wilted_chamomile_wrist_garland", "medieval", ["medieval"], ["item:medieval_jewellery_garland_dried_chamomile_wrist_garland"], ItemSeederOwnershipPolicy.RequiredRelationship, "36edbd4a9d753e78b4c4ab61bb33005eb8ff39fc451cbca9af7b8e23c2689f03"),
		new("item", "medieval_jewellery_head_fresh_flower_chaplet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0599c4074a1e99458a53a98e324d26a65f2fd73537c74073aa35f3332026c78e"),
		new("item", "medieval_jewellery_head_jade_hairpin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce000c139d18dc6486578b2afc57c2f99092dc44e6692e3584dd884f6de274e8"),
		new("item", "medieval_jewellery_limb_bone_bead_bracelet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f99e7d6e67ad2db772de11a0dad7b9af02df2bebcce0f62d0c667327d3d47048"),
		new("item", "medieval_jewellery_limb_plain_silver_toe_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6fc9366c3cbcea6a21d14f3e183365a5dd8d9612443a7fc720b8fe1c333a362c"),
		new("item", "medieval_jewellery_limb_silver_bracelet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e5665852ce8ab1c79c1dfda7bfc33c5d6898d4f1bdfdf4437df249bf818825d1"),
		new("item", "medieval_jewellery_neck_blue_glass_bead_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "444cd6149c088e8857f3236b83080a4ed97df604023b4e7a8fe7dcb414e9877a"),
		new("item", "medieval_jewellery_neck_gold_link_chain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "804151a173caab7163b75b9c58847faa983e6e517fa6b6980e8d356e44059d71"),
		new("item", "medieval_jewellery_neck_rock_crystal_pendant", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7596f11245e9fa5f530ef10f809f2e1db6ce4eedeb7a2fddeedcc259ce56b3a1"),
		new("item", "medieval_jewellery_neck_twisted_silver_torc", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f6208666b808190076551b0ebfb246761aa76de8f21ec98aeeb2ede19f7cbe1b"),
		new("item", "medieval_jewellery_pin_copper_fastening_pin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ecf6661a4fd0205be1cb896b4a5f89275a13ca677a10aa8c66c012344676a9fc"),
		new("item", "medieval_jewellery_pin_motif_silver_pin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aea9d388c1e271d650d1bee45762619751e3476ae95d40513c9f3964410c53a8"),
		new("item", "medieval_jewellery_ring_amber_set_bronze_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d16ccdf80fd24354fdb6b15fd186c0d9771f412dbdd6559d12ed85eab795a7b"),
		new("item", "medieval_jewellery_ring_brass_trade_signet_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2aa60851576e9935373e73cde1bfb18f6e0a3a86e3981d8dbf9831757c42f9ca"),
		new("item", "medieval_jewellery_ring_heavy_gold_thumb_ring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d070ea9db9f06e9b60614fc560e54115051f2818f605749553d2ea08d59540a8"),
	];
}
