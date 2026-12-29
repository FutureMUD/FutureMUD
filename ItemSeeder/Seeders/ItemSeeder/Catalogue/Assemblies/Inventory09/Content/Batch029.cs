// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch029() =>
	[
		new("item", "earlymodern_container_ibe_coffee_pot_24", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1270323c3c0ece575a5bb2d2c50cfd8de5d7bd016c4d0c0a76d6c8b88b23893b"),
		new("item", "earlymodern_container_ibe_ewer_30", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7e2ba5ea19c00461cd5fd7821b250148146a8307b2ff5d339623f54dd843ef37"),
		new("item", "earlymodern_container_ibe_sample_case_23", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "146a3d97456e63a95e3bc9b660c59d433adc3c3626f7c66ed36bcae487f600a7"),
		new("item", "earlymodern_container_ina_account_box_21", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a56495e585974b2c4d19b6ec4a2514c49735e439005d32e5212232c95576d67"),
		new("item", "earlymodern_container_ina_document_case_22", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5e66c6841570228e11e4c3e35c71ae774108693d5d2f6827e8c2c3af8f20c42"),
		new("item", "earlymodern_container_ita_account_box_30", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d65661b71f7d8fa077f6a900bcb4d3ba810f79649d27d491486da9fcda441c5"),
		new("item", "earlymodern_container_jos_document_case_19", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b409ae41b5cdf25f6450ea81cee110b7504210f8942a92a691785d3219b5a3e7"),
		new("item", "earlymodern_container_jos_spice_basket_23", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "070e6db737bf8cc1b74485880615f99f2f12b1510fcb777ce6b412d74e40e401"),
		new("item", "earlymodern_container_lmg_travel_coffer_22", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e543771de19a3b3b2c43301589182c4a66e97caafbda2f7bcbba8f7376cacf8"),
		new("item", "earlymodern_container_mes_account_box_20", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "82e9541d845da7fc09876d4b06a0d38b4807935f04b51c9349153eeb5426c44f"),
		new("item", "earlymodern_container_mse_sample_case_22", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ff2aa85df3aa887ad71143e99d0296b8b703c9a451692422f77bf5d32bae3b3"),
		new("item", "earlymodern_container_mse_storage_jar_13", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e9c90a21fe5e2a996287b95a8b9f61dea582e5303990b4f099a6dea0667740d"),
		new("item", "earlymodern_container_ott_coffee_pot_18", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d7e3d5a429a0df5edfe7f03c38b0e8e9ecf31ac18636f4ee06d5b1d4264af72c"),
		new("item", "earlymodern_container_plh_linen_hamper_17", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ee5b84f4d934fc0d4f531f22a39f72ecbd43f39532172b7a6db71e675cf11df"),
		new("item", "earlymodern_container_plh_spice_basket_16", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "60b5b19e642ff7549bbbcbf2fb0064b092589991ef8d87c365bea408396e16c3"),
		new("item", "earlymodern_container_plh_tea_caddy_15", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "826ab97185dfe1c9d1af88cfaab569448be9f0a69cab807173e2ee32c2adb8d7"),
		new("item", "earlymodern_container_qin_bottle_17", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "79bc06acaa6e3c1c56b16531ecd760ef830dfb26cf45b42d4dbd4162e89bd482"),
		new("item", "earlymodern_container_ryu_tea_caddy_20", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4ebc75306985ea63e3475565338aca3796bc1f92803cb3f75689ee2c0d213940"),
		new("item", "earlymodern_container_sca_linen_hamper_18", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "680e41cd53b0ed81ead796cab9c7f4a782a1c0a22a7289d4db0ef2e87bd6aedc"),
		new("item", "earlymodern_container_sca_storage_jar_28", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "913c50e3b9f64fcf47a04df392b6691d34bb086c9bd99ba2e48c30af6c63018c"),
		new("item", "earlymodern_container_sea_travel_coffer_18", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e300953416c66659c67f44223d03c9f9de292b11510c606eba392c3ea983dd59"),
		new("item", "earlymodern_container_swa_linen_hamper_14", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "fb78ba143ea013d4271568780f2ce60bc405638fa8def54fecab9fd22249cc5f"),
		new("item", "earlymodern_deccan_noble_female_formal_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "18909d0890276474272e0d813e336155ee22ce10fbb88081cde8380126a83569"),
		new("item", "earlymodern_door_and_hinge_pair_640", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a70884ba11dd865327e5876ebb5abd6c0c295a6bb35011bb4a3acd81de203cb"),
		new("item", "earlymodern_door_and_shutter_632", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "119e7555c5e7154007d171728ed6403c1097a251e636b1329abadfcffda9eea3"),
		new("item", "earlymodern_door_bra_master_warded_lock_569", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8f2883a496c024b5e490184d410bd1cfc285edee2c5ce0dad76f475e79cb5b2"),
		new("item", "earlymodern_door_car_keyring_660", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c30127faebf99071bbd83c0b9c624ec34adb1c5ac6c64cccecff21cc560d3ab4"),
		new("item", "earlymodern_door_car_secure_door_650", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d96bc4a03ba5fbc50c6b26e6f3bbb0ea527e584d0bb50a45577ed211b6c4df8c"),
		new("item", "earlymodern_door_car_warehouse_gate_655", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "bd4c78b23371be548b4ebb0222921154813238850e928aa93f3a1c730eef6218"),
		new("item", "earlymodern_door_edo_hinge_pair_355", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e09b2f31390d7f0a31163f4683b2a05e17c918b6f8201823b949396080c1f9b6"),
		new("item", "earlymodern_door_edo_warded_key_361", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "38c9af05619e77c209092798f72e22566c626578d4dcaebd5720f3f260fbfc75"),
		new("item", "earlymodern_door_ena_lockable_door_573", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f561a6558959f504459cd0583a1bcc70be520bdd8e1946411ff4a51692bd1a04"),
		new("item", "earlymodern_door_eth_lattice_gate_501", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "35c77cc10e90a45f41c883343968b074e66730a7ebec12cc927e6692d9ce6449"),
		new("item", "earlymodern_door_eth_strike_plate_506", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "143e754bbf80114efa5bb677595d20455932ee8ac74629e6f3169489f02c51e1"),
		new("item", "earlymodern_door_fr_lattice_gate_07", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b0f4360e71fca70c27a1f18b61c1f0718e07355f14bda8b879e26d9552cc114"),
		new("item", "earlymodern_door_gb_keyring_52", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c5b81f00bde8db224c06fbf1dd110d1835da0ce79eb4f5ca844194a57d2bd939"),
		new("item", "earlymodern_door_gb_warded_lock_54", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e191aa3a896bbafcecc4cc1e6bf3cf98d5ad2822c92759ad69f1430676c27731"),
		new("item", "earlymodern_door_gmt_braced_door_667", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6392092b1864b88cf3b8932313135fa9d9769a5915b09d71445bade1acf88b93"),
		new("item", "earlymodern_door_gmt_good_warded_lock_682", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2a28b9c6d8bfce2291850ba007f5f633c2ce8055e70dceb04cd827c431b9ec22"),
		new("item", "earlymodern_door_gmt_master_warded_lock_683", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb87370ddad13b20972df9cdaadd73b6e84f1ef9e83c362c3e14ca4dc134c6ed"),
	];
}
