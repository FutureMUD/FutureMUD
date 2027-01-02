// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory14Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch059() =>
	[
		new("item", "primary_production_hand_barrow", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7d17b608c49fbef1a7f3dc6e62ded0e9dc054b7629e6ba274c45c2a7e330ea31"),
		new("item", "primary_production_leaching_tub", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6703b35e8307e955cfbdaf26ef5672611a91576ccf9ab802f71bf94033076a77"),
		new("item", "primary_production_ore_basket", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "32f2a9264ae67bd618f4b3af00140a504119457c4d59a21275562fcafef06fb8"),
		new("item", "primary_production_pozzolana_deposit", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0243282f5d08fe45110a00ec9233ef4c9695f33f0a5156e1a2a11b49c4c178a5"),
		new("item", "primary_production_sample_bag", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "88126f54a8efbd7d1524ccfc0b8439201ac345ed43cef1bef3a47a958dacf680"),
		new("item", "renaissance_container_aca_liquid_pouring_ewer_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "baeddc377ddf0f5707c6ec20405020752b6e083cacd8ae6945355cc40d31308a"),
		new("item", "renaissance_container_aca_personal_waist_purse_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "048b2c01f751e422623120a030d9489aeb6fd200d9ccf929e0478a96c111ac36"),
		new("item", "renaissance_container_cef_trade_strong_trade_chest_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe7b664e52b5e6bae471c88a68c2a50ca1c94e4c2436b8aa5c5a40c53c04e9ec"),
		new("item", "renaissance_container_iba_liquid_washing_basin_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "530120b0bdb12e4e50ad90311a394a4f706328052f8ab81436a42dd407d5b9fe"),
		new("item", "renaissance_container_mar_trade_lidded_trade_basket_04", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d2eebca8da8c60f62a1a24c1b28b63eb3a67677d30d5e4814c68116a5ebc179f"),
		new("item", "renaissance_container_pip_trade_transit_trunk_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a139346271f864922164b10f69771685ff7abc51ac33fb5fc940e417fb24fab"),
		new("item", "renaissance_container_sas_trade_transit_trunk_01", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9682295fb33f3bb2ca65918beac1a170cfdd2e80bebc762914994b1df66526d6"),
		new("item", "renaissance_container_stp_liquid_small_drinking_cup_02", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f1e8427044883bb120ce1860f0941f3eeb4678c82b0c65e0c71a9f13a22412fd"),
		new("item", "renaissance_domestic_andean_storehouse_woven_basket", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e97fe29823be79942b57e396253ddd220c2acb23e2eaaab9aea20b66bddee830"),
		new("item", "renaissance_domestic_civic_guild_communal_bowl", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c266dfb3da45bb090fcfb9d7ed9e01114266f775dee2066abbd6ba0f29729e96"),
		new("item", "renaissance_domestic_ottoman_bazaar_coffee_cup", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8753e7c01bd6306d0e7ea0fbb546ed1deaf840456275a3f6a8fb43d1856c9b91"),
		new("item", "renaissance_domestic_south_asian_merchant_rice_bowl", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c3d101e31dd145081ec976ba00f88414f001f80a0b127e8f4cf6572ae202e04"),
		new("item", "renaissance_domestic_west_african_court_copper_ewer", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f6c8d2f6b10bdfd53b8f5f2dd65f17b009b674bb1487707f91d284a6317b88f"),
		new("item", "renaissance_door_aca_courtyard_gate_428", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f85be12c86f6f4844094ded5b4fee7ed45eee87f0cbe9181b6c91f1c5e1c333c"),
		new("item", "renaissance_door_aca_master_warded_lock_438", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "23db5b1398c858898d274c4c5e1816c54aa3408e61f99c55d21bd60d00d629cc"),
		new("item", "renaissance_door_and_wicket_574", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "196e2d96f81e6a1206c668034a6eb48c779b761079b1cac544f6f0fe3779d477"),
		new("item", "renaissance_door_cef_courtyard_gate_120", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9706f9cfbd93a4f4528c5fed92701cee277c6e8438f685cfb3aed50ad1ce1046"),
		new("item", "renaissance_door_cen_grille_67", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a1bfb7871e00c44e0aad6f64fe2a29fb94ae3b029a2d6c152fc0680a6312e4c"),
		new("item", "renaissance_door_cen_secure_door_60", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b89056872c635682627782daa66caca6e4ee9588a68c4f515d6cd038162af2d5"),
		new("item", "renaissance_door_cen_wicket_70", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c2288272aff59f80b13be5bfec4c73378fdf9ff25eae7bfbbb13786d907d1833"),
		new("item", "renaissance_door_col_courtyard_gate_652", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c0e9d8bb1b0676a7df1f606697fd660dfbad431a9bd29c1cfdda99f247c81f19"),
		new("item", "renaissance_door_col_panel_door_645", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "336a4bd1d4160c1de85a710cb7f5ef7acbe131fbf08236ede791d9ef90dea171"),
		new("item", "renaissance_door_col_portcullis_pawl_668", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4dd506c0ef4b5caeedae1a1c205afc00fe10073e70ad364799ce7ae1ab1a2a92"),
		new("item", "renaissance_door_col_ring_key_664", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "13bb8dcdfa0645f3cdb657f50efafe467f29e754f2375236052e94e92cac2372"),
		new("item", "renaissance_door_common_barrier_40", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0426fe32be6aef8d5e98ebd9879f838c6257b3a5e8dca794061a0873124e441e"),
		new("item", "renaissance_door_common_door_latch_231", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fb97e3df622bbee2615bd57e6c7a9e523a0b4f2e366e4773540cd9026e4d68eb"),
		new("item", "renaissance_door_common_garden_gate_24", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c58e44558184f74b0c5d1aa8f0b396ed30bcb7fdd15cb1204539d0ece7b4bd3"),
		new("item", "renaissance_door_common_lattice_gate_21", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2bc3ace12ff6918beec3eab46e46dede0eda894990cc371aa75145932445c206"),
		new("item", "renaissance_door_common_lockable_door_87", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4ee8df43c40017a7c9ea742fdfce8bb751d1aab0bed39b4fa5ec75adc7050301"),
		new("item", "renaissance_door_common_ring_key_155", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "709a44e2c3bc4df719ab6c13f3c236812a76d744ac519b35f5cae82a0286d85b"),
		new("item", "renaissance_door_common_strike_plate_222", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a5eeed78cc9438781e66d0cebc6370704afbf13620971ec4323d984b739a1d4"),
		new("item", "renaissance_door_common_warded_lock_181", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ab49c38c925f28856c1db328b89e42ca80d4113474c62c43afaf6ff647c9f0cc"),
		new("item", "renaissance_door_common_warded_lock_211", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "88e38be266caa0468d5a4b499cf4c0031cb7642f5d39b45472bd6d0aa54788be"),
		new("item", "renaissance_door_common_warehouse_gate_79", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "58531523eefb16796f8e7c2308ca817e42f40cab48f502902c28df96fd806296"),
		new("item", "renaissance_door_eal_hinge_pair_280", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4561c8d45a1dabde4703ac3e581ab4cabbf78494f17f0f541514d19b4b6a600a"),
	];
}
