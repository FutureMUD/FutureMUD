// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory14Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch030() =>
	[
		new("item", "earlymodern_colonial_clothing_cotton_headwrap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb2264ae9c8bee3acf384ce3f146504f90d20606dc3e649c4869649b66b13d70"),
		new("item", "earlymodern_container_car_bottle_32", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c44a9f4c56dd7662f5af3427eb94fb7a0be5462b9fbd2bec41463924dcc80060"),
		new("item", "earlymodern_container_car_sample_case_26", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5dc7653a296c01a23c447b7dec5b51e3ff09198d05ba90e9bfc0072681059943"),
		new("item", "earlymodern_container_edo_bottle_14", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6bfbea570b0366b6b65f681acfc1d1be9f63b5ec3d1ffd13a9eec8660f4b0cdf"),
		new("item", "earlymodern_container_eth_purse_16", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a419926b3819036a01a7e6943d1b5a301932178600333546b1e0b8e9dba3dad3"),
		new("item", "earlymodern_container_frb_bottle_32", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "843c52fcd676547ee1225b8c6e9dd660a86bac452d5af9305913ccdc87d183a2"),
		new("item", "earlymodern_container_frb_sample_case_26", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f1367bba42ff9710bf448421043cf4f50cc8568580cf4cbed348d711bdc4e4f"),
		new("item", "earlymodern_container_gmt_linen_hamper_23", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e7d39f5e5f4ef7fc0d796b0cd4b0aa58888a39e6abb4adfad49a1fdb710918d"),
		new("item", "earlymodern_container_ibe_purse_22", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "beb4654b198f5a752cd3aa82d3d77cb2122cb64f876b2dee49dfdda082fa8b24"),
		new("item", "earlymodern_container_ina_bottle_18", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f46c4258f7287f152dec4841a767e082b0dc2afa45b4663dd54b90451683e131"),
		new("item", "earlymodern_container_ita_bottle_27", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "27cbb0f73727d55d946e0155f6c64645bc2b186686bef2adb3913d368d0a1d75"),
		new("item", "earlymodern_container_ita_purse_20", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "bdb4a2f3b06713792a4f113e3152ba18bc429c97c8fd2cbfefde2245206f96be"),
		new("item", "earlymodern_container_mag_coffee_pot_17", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f7e3bd0c518a76c90180cd5a6b0c6dabbf7eca761ba8ddd1b723559743e94f2d"),
		new("item", "earlymodern_container_ryu_storage_jar_15", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f6550a0df1f2f4454db31bdc1233db9cdd5e8100d0dcc79986219ae3e7c04703"),
		new("item", "earlymodern_container_saf_ewer_22", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4c5cc293b02f793f11913fb46d03e81d095fdcf2cefb5d2449e88c620520f284"),
		new("item", "earlymodern_container_saf_punch_bowl_19", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "acd400d82346f37255e531e03c52e6a6baa33c9a73251d31c1b9e8f1aa01c8bf"),
		new("item", "earlymodern_container_sah_linen_hamper_16", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "91039ea716cc5438104164832d9e2471a41d9cce9716f2def37b615e4d575d78"),
		new("item", "earlymodern_container_sah_tea_caddy_14", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "184e5361638be54bef19852cc66ba8a8a73887e3d9d97eb0098bcc555578fbda"),
		new("item", "earlymodern_container_sca_lockbox_31", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ffd3d5956fcd1362d76c23e07eca1ceed80a00b5e4bf62e3c3ea857accb24877"),
		new("item", "earlymodern_container_sea_sample_case_23", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d9ecccd33c540ab781275278f198643c93abea8f7b96ee593107b31c10c11a6"),
		new("item", "earlymodern_container_sic_tea_pot_15", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d2e1f7e4283008c8b6f48ebd961416b2bd35bb84b23de7bd43ad6352f23ff12"),
		new("item", "earlymodern_container_spa_ewer_22", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a08c174f674fec6781699dadc2513247968571611e70d0518655b8fa2e6315d"),
		new("item", "earlymodern_container_spa_punch_bowl_19", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf24daec9099934b350454acfa519b39e67ce00d701bd11b24ecd229d1c8aa7e"),
		new("item", "earlymodern_container_swa_tea_pot_19", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c1b7fc615f1064def1e9a8bf6f8e8289108b04195fd16274341275ac6895e738"),
		new("item", "earlymodern_container_waf_coffee_pot_21", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "9ef063600451375e9932c0e0e3d0a0b62106a88910e7d52e8906e32cca4a94c0"),
		new("item", "earlymodern_door_and_lockable_door_630", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "19e5ae0b284479e7728467c85783573b05669207a5e5f718fe2ab9929181229e"),
		new("item", "earlymodern_door_bra_screen_557", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "62d6dfe26a322e3ba492abe4b16f0dabf01c24e45dc257a6c3d95f6ed935baef"),
		new("item", "earlymodern_door_bra_secure_door_555", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "21917be521f66905ae09257350ebcdd4542b03a19f93dec50e27395bec116f28"),
		new("item", "earlymodern_door_car_escutcheon_661", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "bcac5cd4fb3b276b1fa600b356df59fafed19bd74f521905f6e014ed333afe75"),
		new("item", "earlymodern_door_ena_garden_gate_580", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ea71ed7ea09e91a313ff580ab8449d976c216442543fed69a67eaa75f4d85815"),
		new("item", "earlymodern_door_ena_warded_lock_586", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "1cf93d14a8643498da0a4dd15b5c1fe63e921719c7241ea01ec136da935969bc"),
		new("item", "earlymodern_door_ena_warehouse_gate_579", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "467af891e962dca90e1d2b75e89cbc5e025bfcfbf9bd1fd17b2948758259bd69"),
		new("item", "earlymodern_door_eth_screen_500", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f648f500379dd0837844089dc34887ab671437f32dc503e1b9fc099bc9a13239"),
		new("item", "earlymodern_door_eth_secure_door_498", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "46a7ce6b27a33ae0480e9f2ec2141e87dfdf00dfb9f6209bc6cc0bc7a47c6e17"),
		new("item", "earlymodern_door_fr_panel_door_01", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "14c75f87b80b6fe5dcc17d1d5734f9a0b1e850faeee064ab5a087d0b6a6e7490"),
		new("item", "earlymodern_door_gb_courtyard_gate_46", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "cda887966bdad831af2bfd6b3a501626f597c8492151fd85e53a9ed28355e338"),
		new("item", "earlymodern_door_gb_garden_gate_48", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "303c8d90f1cdd8a8ba67a9bc933a0ef37c3a4cf14432f13625e22edffb0ef15f"),
		new("item", "earlymodern_door_gb_lattice_gate_45", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f623797d41a653a2ebdb8f3956fda2c6b1b2617da2e8759988318725bf0f9cde"),
		new("item", "earlymodern_door_hre_escutcheon_91", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e4c139a769bdc3a24f5fb39385b57b36f3f476147b0ece3cb5c5bfd8b1a0b7a1"),
		new("item", "earlymodern_door_hre_hinge_pair_89", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "28b4769bee278214e65b821ef73a32bb912b8493dff5d1247a5b92e165efee01"),
	];
}
