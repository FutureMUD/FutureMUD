// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch031() =>
	[
		new("item", "antiquity_weapon_scythian_light_javelin", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "17c5a51c0b7b3d35d3541f2e7ca6950850ed2de719363362fe049a22de95f069"),
		new("item", "antiquity_wooden_lyre", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3a5cf55d23b70a9c61dab98808ef83d3b09190bc10d4603c1b6420cb15f4f5da"),
		new("item", "antiquity_wool_footwraps", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "97a415690a51df50f76aae86bd159c3fad7e87dbf1967144761b12daecbb574f"),
		new("item", "antiquity_yarrow_styptic_pad", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "eabd6f8ec85041fd602bff4c4d80ea5e629f9a8331e4dada9256583d3a2d7573"),
		new("item", "earlymodern_africanatlantic_clothing_short_cotton_blouse", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc64650ec121738fe8a5e2761f2d42f72c75445f4a6103239985695cf9308d16"),
		new("item", "earlymodern_andeancolonial_clothing_wool_poncho", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8db9e8444ba0420a7d1eed3a7f6c1525367c036514ddf7aefa1038a101503289"),
		new("item", "earlymodern_brazil_noble_male_formal_mantle", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d549b678c04192fe9d0bfdf303aefe81add4ae0a2793aafcfd0b20c226ecabab"),
		new("item", "earlymodern_british_noble_male_court_garment", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d99880fe28642a3263a995a948d5f4339bff578190687188865cc88ba0dee39"),
		new("item", "earlymodern_caribbean_noble_male_court_garment", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6e419d99d7a692f870c43068c9fffbe98fd4363bf92672c9590853ee1f15f7e6"),
		new("item", "earlymodern_colonial_clothing_plain_linen_shirt", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "87345ccb1c4d8fe079ee7ef0616efd55b71f7da615e3b3a469e628e01c336f20"),
		new("item", "earlymodern_container_dut_coffee_pot_26", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2bd77aab1893e25e5b3f805cc21cf15b2e963ea0e456e9b052389f23e94d4c5d"),
		new("item", "earlymodern_container_edo_account_box_17", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "796f8fe73e351d1d4c3c0f00cc817f3a4d38d089c68982d6219baffb2658ddab"),
		new("item", "earlymodern_container_eng_ewer_31", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "da0ebfd4507df6a8fb77f5062f1201826146a192fd2a393da866701baf285564"),
		new("item", "earlymodern_container_eng_tea_pot_27", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3a5ab043fc9159e04e36bf26d9633d324735ead02359484e966b26e4fd3703ed"),
		new("item", "earlymodern_container_ger_punch_bowl_26", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3cac09ac1473c2fc29133412a5f1651b98d3b133fc54f0290817a1df5c542291"),
		new("item", "earlymodern_container_ger_tea_pot_25", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4feaa8d38f081a03550c9ed395c3845078a3ab65b71f44830d7c41f2db8867cd"),
		new("item", "earlymodern_container_ias_linen_hamper_19", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "235fbe17642b5e6fea10239f5750300f4d1dd57c7d091af5195c2de0fd2cc39d"),
		new("item", "earlymodern_container_ina_tankard_17", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "66f39be770b33a441eb13fbaff61c69e8e820b4997d0fc4e19b44e031a3c97fb"),
		new("item", "earlymodern_container_lmg_account_box_19", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e0597e9f7dde14658579258ead4a012053d3db94c499a67bb95042b581db3bf1"),
		new("item", "earlymodern_container_mag_tea_pot_19", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "dc526f83ff0b157207ce61915d601601b3ea0b41c96f6d0fadd32bdb500ec774"),
		new("item", "earlymodern_container_mes_lockbox_22", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2f96d38d9bc49b68308ed6cbd0a4a2ea29441a00fa35f09d7b9dd5aa0779e457"),
		new("item", "earlymodern_container_mes_spice_basket_25", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "10fd45f0830f6e0217fe07608281bdf4f2baa3462b3df31e3305916c86a47c3e"),
		new("item", "earlymodern_container_mrd_tankard_18", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a361f2cb544f07e447db1bad03875b32d199f4b3a8ba5b9c717ec9c29ce74ed0"),
		new("item", "earlymodern_container_mug_account_box_23", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "98f472995d58f038ab7b62b8a0a23e7f89f852dacf9fab9829fbb393444c1659"),
		new("item", "earlymodern_container_mug_coffee_pot_15", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "08c1608e11e80f45ced9e35d5c3bb5ab7619147fadcbe839719f64ccda329218"),
		new("item", "earlymodern_container_mug_tea_bowl_16", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "698e5588461c4ae3f7e67bdcc18c15478842f825ad923b6257660c134beb0b00"),
		new("item", "earlymodern_container_rus_tea_bowl_20", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "add0063435ad0170ec89ae29c4752ec63601b1bfc8eb6d283320ff5839394484"),
		new("item", "earlymodern_container_sea_storage_jar_14", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "89f394bab46ff326ceac1387fd27f06cad445a6b78764e8a4219df5f513e0ac7"),
		new("item", "earlymodern_container_sea_tea_caddy_19", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "dba29f7c3e13e4ee860c5676f8759f3e7ad7f563eb6f8571bdde816e921ecce3"),
		new("item", "earlymodern_container_sic_account_box_21", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ab8a0d77e055ce161a34e3068c169f8ee089cf14af77003ad6d9c633a9386b78"),
		new("item", "earlymodern_container_spa_linen_hamper_30", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "85669554b12f799d71b924c005aea480ec3c6e62947fd5ba1005baaf46a76967"),
		new("item", "earlymodern_container_swa_bottle_22", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4f4db839a36e8a881b7689f79449f0f1abbcfe7afc5fdbb7514daa40a15af0b7"),
		new("item", "earlymodern_deccan_noble_male_formal_mantle", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3c6cfb445297d6ee7ff7506b466d4faf63625357a43f763fc82734f6a7dd3fc8"),
		new("item", "earlymodern_door_bra_shutter_556", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "97783be8807fb648708bd764d0deeb77c57ee3da5c088c573c750f334e0bf7e4"),
		new("item", "earlymodern_door_edo_grille_353", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f59a0b37792d9a84eafd4796297ab84213c8a3677f28b6c761b14e2a96b27944"),
		new("item", "earlymodern_door_ena_screen_576", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3f1e79e60891ceda034ff08e0c79bb5067b4505afcb0030f56cdf3c8079304f4"),
		new("item", "earlymodern_door_fr_secure_door_04", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "80db7557898b961152b28b25edbd7cae8f00d8ec49523bb3e25b15b1c65b05a7"),
		new("item", "earlymodern_door_fr_warded_lock_16", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "74499b38cad98d7ef4a127f98b7f5d14c28b0de3d0bcd983711b9c3237655b3f"),
		new("item", "earlymodern_door_gb_master_warded_lock_56", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c4e9200e5d6a1b712db33abff0bf7951179e00d1922c720ee14bff6a1b959eca"),
		new("item", "earlymodern_door_ias_lattice_gate_425", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "092d53ba5ac79af80bc6b124f43342dd60fbcf6124e53e396a8d08c3d41a3dbc"),
	];
}
