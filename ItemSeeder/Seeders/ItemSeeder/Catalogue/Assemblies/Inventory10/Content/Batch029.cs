// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory10Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch029() =>
	[
		new("item", "antiquity_wool_braccae", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "462a47f8dd7b21b80fc5b22ca80e0b55176fac8352b5248babff695c330b80a7"),
		new("item", "antiquity_wool_travel_leg_wraps", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd75628ec50266ab96c550cf62f08b391773e89527f17109536f2b4a1b9931e2"),
		new("item", "antiquity_woollen_bedroll", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "932075c681df4cae63b6ab729ba0213346433b287942abab1d0ca493cf9a3c38"),
		new("item", "earlymodern_andean_noble_female_formal_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c7d1d0c92f969bc7c280783afc3cbced8c081489c147ef62fbf72363ab91fbcb"),
		new("item", "earlymodern_brazil_noble_male_travel_outerwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ef6839e979f496299fb94f285fe629ebd68c3413edb6d5f867c58ab3fd7f6f89"),
		new("item", "earlymodern_british_clothing_linen_smock_frock", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f6b7649d099385b183039b2f911d4d17ef55f6422e84ab604fd248afb62f22c4"),
		new("item", "earlymodern_british_noble_female_travel_outerwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "81778b3ba4e04e4741c5633b2947a0acdf1c5205443045787cbead1d330b1ad3"),
		new("item", "earlymodern_caribbean_noble_female_travel_outerwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b5f470040a8acf7f4b66c2a2c086bc1f692af4b39f7fff5ed6e83e4e3dc37c8"),
		new("item", "earlymodern_colonial_clothing_broad_felt_sunhat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "abfcd10e23c346ce7592b7b022264337d1653688072237528874e54c0da13abb"),
		new("item", "earlymodern_container_and_travel_coffer_22", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "253e46291fb92d327ea2ed514b243868152caa938d9425dc0f23c4300e204df0"),
		new("item", "earlymodern_container_cna_account_box_22", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4d4a153a8d147f3fbd37ae42d26cd8a8769aadb794a262c474a16bbea71fd6c"),
		new("item", "earlymodern_container_dut_tankard_30", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a9675d7801878d0dd1e0e30ec75c3006e17076688d88765d7ab4dc937e257460"),
		new("item", "earlymodern_container_dut_tea_bowl_27", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac8640aab0b4dcfd5410fcf4a3386a83d58e400c1f67cdb41930856575a5ba59"),
		new("item", "earlymodern_container_eng_bottle_30", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "15958dba2be9de8c6fb04c4613d65ca2b005ed4f8732291fc520e2a43512d973"),
		new("item", "earlymodern_container_eth_tea_caddy_13", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "19c6a6774c2433bc7c79d5950cc5833ddac8b4ebc77c03a4c97e2bf167678626"),
		new("item", "earlymodern_container_ger_sample_case_22", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c8d9dcf6f10907485bb3da4fa8418a436f2f0ab36248f162ad3d6bf0ec0a6e38"),
		new("item", "earlymodern_container_ger_spice_basket_19", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa35b64020636e4fba1597eb15fe224ad986079b5fe596ba1fb97a2dfe470057"),
		new("item", "earlymodern_container_ibe_bottle_29", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6897647a95156160968b3bc80ac9212d8870f82d32e2dc8d677df80982ed4ff4"),
		new("item", "earlymodern_container_ibe_spice_basket_20", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "80148daa60cd21777f2b416870d2d713f30e3cd6ad4b8d57399b4d4b94ef81cc"),
		new("item", "earlymodern_container_ibe_storage_jar_31", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "aee6e20251ce4921560bb3850a93ce15f6698334ffdeae5746c76f4554434f4a"),
		new("item", "earlymodern_container_ibe_tankard_28", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d2a47dc5e70325736de11da3215e16c56fc8ae610409198dece5f0a54e0a1aa6"),
		new("item", "earlymodern_container_ita_ewer_28", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d696bd1e6a4a8ee180399fb5ba57778567a9a7dc8510574c6b5298922c46978a"),
		new("item", "earlymodern_container_mag_account_box_25", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3db9e8021b53bcc90b447394b52293b0ef60e84ff65267e0f99bfc60c9594778"),
		new("item", "earlymodern_container_mes_ewer_18", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "338838d581ff211f30595f066df8816b2637d39768ae9601938b209853f1f092"),
		new("item", "earlymodern_container_mrd_bottle_19", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5976f74cc613e74b0b2cd7537fdf2d15677d6ea1c76d2d392d95d019340d1248"),
		new("item", "earlymodern_container_mug_ewer_21", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6c02076b10ed5eb1250a5dc6434639698bb4b4f55013c22b0c3a0da2368a8a83"),
		new("item", "earlymodern_container_ott_linen_hamper_15", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d4cd50df7203e601ef8cdc74f768f678255b13c58fa14707e648906b1152609b"),
		new("item", "earlymodern_container_plh_sample_case_19", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8df8609f9fe93a7adb14454439690a71d37fdedc3ea15b5009d89a2cd40f0e51"),
		new("item", "earlymodern_container_qin_travel_coffer_23", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "85ca2759802b2fa17e9d2c5af56f3bbabb364ef868565db6eda001e7d7b4c984"),
		new("item", "earlymodern_container_rus_storage_jar_26", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c460cdf0c7b13bcdba2bba6fe1f0f71c6cc7ed9486bfd0a5d05b83eb0d3fe7f"),
		new("item", "earlymodern_container_saf_bottle_21", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf22c7c11ae3119f2e0c05079b7160aa3567b8ef54165b6a2e881ddf7d91ff68"),
		new("item", "earlymodern_container_saf_tankard_20", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "016843738b26680ca14d43ed621994c3451b16afad0581312e80631ac91342c7"),
		new("item", "earlymodern_container_sah_punch_bowl_22", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a2eb55d356280c019739938599aaf2534e49d6e5acf14aed9d1ddaa6c9d5df7"),
		new("item", "earlymodern_container_sah_tea_bowl_20", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b5c8b8cdf8e4f8bd3574c4cdbff56fb9bfc96fe9a202526aeea83ffe385a17b"),
		new("item", "earlymodern_container_spa_bottle_21", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c0e27d45bb39ac8b5c3e5aed596eb1387646ced5c492351a5215029681b64580"),
		new("item", "earlymodern_container_spa_tankard_20", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "28fd238d6533964e9950b22d6a6d334c287676a70a1e4ed485957d31f92638e4"),
		new("item", "earlymodern_container_waf_linen_hamper_18", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d019fa87b363c30103b06ff549b33471ddead2a95bddebbb6704e85b071c3220"),
		new("item", "earlymodern_deccan_noble_male_travel_outerwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5c04903e862d1296735f9a1cbe3d3088f431c71fb32ad6d76022fd32c0d88812"),
		new("item", "earlymodern_door_and_garden_gate_637", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3dd309eaed3599a14baf548381366048188b9c9864aa42b92d295ad32036a46a"),
		new("item", "earlymodern_door_car_hinge_pair_659", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "8a038f165db3f3edadea35b41f0b8b71d22a4f7e2e974ad22cc849f1945365d7"),
	];
}
