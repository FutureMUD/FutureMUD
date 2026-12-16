// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory02Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch031() =>
	[
		new("item", "earlymodern_container_sah_lockbox_12", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "75fcd2ac22aa21fd17e9b25ee36e624caaffdfebf70e520745ef732bbbef3025"),
		new("item", "earlymodern_container_sah_tea_pot_21", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c6ebc0ce41d48e78733f892ed38b9ff08a74f85a32c8e1dc3e8765de7dddf6a3"),
		new("item", "earlymodern_container_spa_account_box_24", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3420821650668113dad27f334e23f876f0aa596325e80f2d4420ea59a37bb41"),
		new("item", "earlymodern_container_waf_tea_bowl_22", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "bce76e744c5d891db3dfbdc2e786ff9ad4b83c3eb3b00b3e39fd0826369c0a78"),
		new("item", "earlymodern_deccan_noble_jewellery", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5666339562742724843b2180529439c1998f9f278ac172503a44bf2f81969e77"),
		new("item", "earlymodern_door_bra_keyring_565", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d8f6e6e577aa64b4816b6b27bd0bf691a4ee368e8cf8e770babe08938b8ca650"),
		new("item", "earlymodern_door_bra_warded_lock_567", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5b1047bc22c7c53ad6f548c3a36d2662a90d2fa6bb44b4f2a3a125364208f774"),
		new("item", "earlymodern_door_car_courtyard_gate_654", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4a15d603b8d88b30a77c6d5242029381335c1cb47abdc03619e2f93ad9de6fc"),
		new("item", "earlymodern_door_car_good_warded_lock_663", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e8841f98492a11cc147ac82c73991534fdc586ae8a11c6eda41c8be23451b74b"),
		new("item", "earlymodern_door_edo_warehouse_gate_351", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9fc9b2e1cf16372f6672cf52b14c20afe337c933af228abeaf52acb36f1d9417"),
		new("item", "earlymodern_door_ena_keyring_584", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f9bc42f7310be157795742f91960479a95b225c5ad13828b2218d79a578b2a24"),
		new("item", "earlymodern_door_ena_secure_door_574", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9da8f65f54e293db52bab7305789831c050f5e8bc1c0cfba5985dda014244ad3"),
		new("item", "earlymodern_door_eth_escutcheon_509", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "15b947aa0e77902a20c3c2991ecabb357ec0a57751fddea81748bbb774f9b17a"),
		new("item", "earlymodern_door_eth_shutter_499", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d928f4ab8c9828d459adbd6adefc88fc4d312b9a10ed35ab3168f2205d831fc0"),
		new("item", "earlymodern_door_fr_braced_door_02", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "20d02274683c9541dac6f324bfd5fa648caa0d370f33b9e771ba9e3b00243e23"),
		new("item", "earlymodern_door_fr_shutter_05", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "77c19bfc50931f15e4079779a40faa87099fab779708dc432c11bb4ebb335ba3"),
		new("item", "earlymodern_door_hre_panel_door_77", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "112f9b9cd2379960602cc8b91636de5ee5d581e830466021ad8cff07cfe25ae4"),
		new("item", "earlymodern_door_ias_courtyard_gate_426", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1acf6b03ac2337862e206f51713381fdc819b9ea0426ed3d1aa27a5a681e8a67"),
		new("item", "earlymodern_door_ina_keyring_603", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1835097cfb7336f7eae0024704fe40c2a51168f3e4942b0f8a761cb9e8f40566"),
		new("item", "earlymodern_door_ina_strike_plate_601", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5c0eee233387a849d7894b078f922b192b4c0760dd18a82053348d1d556da111"),
		new("item", "earlymodern_door_ina_warded_lock_605", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "114781d4e52a6493e4b962728b7dfaebfcaf4da49afdc8a61ed7b09ecd5ebc45"),
		new("item", "earlymodern_door_it_garden_gate_105", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "715835107b80609678b6366f68379fa197a2a992861714b4acd93291f12ef18e"),
		new("item", "earlymodern_door_it_keyring_109", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "393450b05f7b9e694edc731ecdec5cce2e091afc7e2dd32c1f3d22b33d296fd5"),
		new("item", "earlymodern_door_it_master_warded_lock_113", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "574825b98bfa2d747af616f87a3f0e7f12833f5707edb7f12246959bdbd4649e"),
		new("item", "earlymodern_door_kongo_grille_467", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bfeb79a4d0b10b66784c775397ae3880e4e3c3db480c847ae18d01152cebb64"),
		new("item", "earlymodern_door_kongo_keyring_470", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd75d2db0eaff5b50ac640a353c4c1e32f0e75729cfb344441edcbcd24c864bc"),
		new("item", "earlymodern_door_kongo_lockable_door_459", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ac8d93c3751143a198eb4ff0cf6309baa81956287fe5f96baceed881a98ca2d"),
		new("item", "earlymodern_door_mag_garden_gate_200", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7e0935b2385706fb84032e7227b737c4ec5dedd41f3363ea4191969db9716890"),
		new("item", "earlymodern_door_mag_hinge_pair_203", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b75bf48fdece8aceba8cc393c4271659c592ea623735055eb1c7c61377bfeda1"),
		new("item", "earlymodern_door_mca_keyring_622", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5888938d35ab85ae8cb52c8c4242ba26d287d333c230211ff52c84d719b9e271"),
		new("item", "earlymodern_door_mca_secure_door_612", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8e6264712d91ee69f141f9aa634fc8ae20cba63d2777211e1e32c4e6bd5c9e6"),
		new("item", "earlymodern_door_ming_courtyard_gate_312", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c71061307b7e94ac30450e09a65d7279d2fbe8fa0ca09e6dc2eda1dabd79f4f"),
		new("item", "earlymodern_door_ming_keyring_318", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ca98932c509cbd8a8d28b9ded72c04d839d019812e33d365352a29b6837a5e9"),
		new("item", "earlymodern_door_nl_garden_gate_29", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "326e615437e54bbca1d136f367e3ecf5465f2cc400d524d0f6612f58a0e2d355"),
		new("item", "earlymodern_door_ott_panel_door_172", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "164b6635f88093f1508e79c7ec5f05fbfa78b0562bac6be0ce5b5087f9d81da5"),
		new("item", "earlymodern_door_ott_screen_177", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "51881f08f74ddd66dcba9fd84aef8e4e22dc3e1a26dd08555f5a58b398cdc7b2"),
		new("item", "earlymodern_door_ott_warded_key_190", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8aff3e55ed74661fd75a08a820686bc0dbc9f3a021ee59e20df4fe2b50787ce"),
		new("item", "earlymodern_door_ott_warded_lock_187", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8725250ddab317b2f91f68b7dee99be3a7d6e524925b99dee99a4e4b107aef7d"),
		new("item", "earlymodern_door_plh_warehouse_gate_142", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "31fd24b40f0a904f0be271691c5809fc74918fc0857246b7e9cd50a9947f7d15"),
		new("item", "earlymodern_door_qing_braced_door_287", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d07ea6c1dbcf6e7c6977b70de590ea64c95cdccbffee46c0c5cfabb735eb5d3a"),
	];
}
