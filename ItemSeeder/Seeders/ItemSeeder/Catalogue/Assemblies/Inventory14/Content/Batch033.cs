// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory14Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch033() =>
	[
		new("item", "earlymodern_furniture_mrd_archive_wall_06", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b529dc446b295c8965c8f1ea9bc8fb3f7122fa8684a5b015168a6e5c4d74bcc9"),
		new("item", "earlymodern_furniture_mse_dining_table_12", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "cacd67d421194e953311ccbca5b55198ddf7b04ac6283f7dbaecc84269386767"),
		new("item", "earlymodern_furniture_mse_weapon_rack_09", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "975ac20c9839c3ba515c70cacb77145dbf3e2cd3045b5624f4bd2a06492bb011"),
		new("item", "earlymodern_furniture_plh_archive_wall_12", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "739066ff88157d3a8ade7af546c2caac1ba615421dd7cebca7030dc888f5d4ad"),
		new("item", "earlymodern_furniture_plh_side_table_06", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e20b53621d02cb7708686918b06aed789b146946f1948bc454e35bd79f8a27d2"),
		new("item", "earlymodern_furniture_rus_bookcase_16", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c3dda77dde3e7182f172e4ca89fb5a86366a8b19a253e30782de4ec51dc4b99b"),
		new("item", "earlymodern_furniture_saf_bench_04", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b4c74849c136232f42e7745425e87c1ba1dd9394b7338b6fc41f448dfba5ed93"),
		new("item", "earlymodern_furniture_saf_mirror_case_06", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "96e310c147f3629a6038907149f727c3ec73e35c0e74e522f51fd1000632261b"),
		new("item", "earlymodern_furniture_sah_writing_desk_02", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e8121adfd17a209098f0ed81676ac9781b911c92db8d687c8e880c16aa5f160d"),
		new("item", "earlymodern_furniture_sca_armoire_15", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "856fe8ba5292f29700065e8a97484a7ac1734d411c0753e8d2b91c11e1757f35"),
		new("item", "earlymodern_furniture_swa_side_table_05", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3c581fa29ae6910785e9d2180b39f86d5bd83dab60d8c0af33420ca59d775456"),
		new("item", "earlymodern_headwear_chintied_riding_turban", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6df2e08c2d9b87b65a04838b3121c7d5387fbb8f4eacf5ef5d92ae76f2206a1"),
		new("item", "earlymodern_headwear_edo_flat_woven_kasa", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a8d2b19ccc7682c7a7bdd5f45f374382cb4e6262720233d96cceea84ab21333"),
		new("item", "earlymodern_headwear_iberian_silk_hair_caul", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8883a6b7fb8c39707043c6908bebd64f6788300813d80d6c1ac94cbfaa1e926e"),
		new("item", "earlymodern_headwear_quilted_sleeping_cap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e9809fcd05660d47d3a6fd1e22070470d73fc52157cedee1a97351b3b1d75b0d"),
		new("item", "earlymodern_headwear_tasselled_silk_house_cap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "564c976b11fa5c8518ba53e5c6f241dd595c3e7bb9d45a0fddbcfd9dc3ee8e39"),
		new("item", "earlymodern_household_framed_mirror", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "65f55c37f55c674c3fb53a9b2283cfa25fe4332bcbef6e9aa8132c81f19877ff"),
		new("item", "earlymodern_iberian_noble_jewellery", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "01fb582c9588658faa45a109da1f6b2ec0041e87f4b57bbd01c5f1dede1e444e"),
		new("item", "earlymodern_iberian_noble_male_travel_outerwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f9b44309bcd1c96562011714712d6257bf504ae10d6cd3ed6c8346e79ab0922"),
		new("item", "earlymodern_italian_noble_jewellery", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e0dcdc3e46e41a40f74323f8b60df7c4bade43bb79e46215b6f33680f1701e91"),
		new("item", "earlymodern_italian_noble_male_travel_outerwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "09c048cdd404ba1a46e392213963201d1aed4cd153c12e4e3611419891e683ca"),
		new("item", "earlymodern_jewellery_and_earrings_669", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "450cf946d177523f39f957607c56f4afe36c86b5f7504d965108f98865c9d5f2"),
		new("item", "earlymodern_jewellery_bra_chain_necklace_585", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b33b23dd37545935f504ce3cdc488333efbabeac9b64db0a6ecc3f2e2937104a"),
		new("item", "earlymodern_jewellery_car_pendant_683", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "f999eaac371b64df972da2f264dd07960943dfc680961fcf4ab4010c5ba5941e"),
		new("item", "earlymodern_jewellery_ena_badge_617", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc76608cac7bd908907af7763481277883838eadd65df449e9d9291f6891ac23"),
		new("item", "earlymodern_jewellery_fr_pendant_03", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "bea9103261884d5a4d1aec29c761a5fb6ba62d42eae2d295f1185db4b12dd597"),
		new("item", "earlymodern_jewellery_fr_pin_11", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "90a00b335990d69aeb02e45d6f5b1091f0dd4b024437daaebbf332619000b67f"),
		new("item", "earlymodern_jewellery_gb_brooch_50", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "caec0fe213d237944b7f85beda18eb7fb0d67900c089d0710a0e04b1666c4048"),
		new("item", "earlymodern_jewellery_gmt_bracelet_706", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d0a501ca7d8647013e2e2a102446655dbd1686ebe15d9302eac52126c9cef04"),
		new("item", "earlymodern_jewellery_hre_hairpin_92", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d7272e6d2b1ba2ee004980bb7c0643da755edc403b8761f05b7cf812022e90c"),
		new("item", "earlymodern_jewellery_hre_wreath_100", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d6c4bee25672c6967c437f0c8c3fd40b3d95ee4b3b88cd86dff4c5a45c38846"),
		new("item", "earlymodern_jewellery_ias_armlet_447", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "41775a903894e347d25ad802cd71d64b59dca9751e8def8d680ecf9405c451ff"),
		new("item", "earlymodern_jewellery_ias_bracelet_446", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "c5c71b7e00114bf83595a7c2e2ae08e811758b835b64cdd12ad9024bce5ce784"),
		new("item", "earlymodern_jewellery_ib_bracelet_66", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0d84d3d7cdf187a8cc470916fe23b8be8bcb823e91cc41f1ab7b81eba9511c1"),
		new("item", "earlymodern_jewellery_ib_circlet_73", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "dc6f78689e6b3fb9167abca13d06a5ba4df4c432bb9208c2d6a393bf69785570"),
		new("item", "earlymodern_jewellery_ina_chain_necklace_625", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb70223761c712ae3dc08f1a0d13fe1c6141499e3d0ca7e3a7a6070ad3a94d8d"),
		new("item", "earlymodern_jewellery_it_anklet_108", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "7d3b62e6daad11bb126e4d07f66efca65328055cde7794897725050d089394a7"),
		new("item", "earlymodern_jewellery_it_wreath_120", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b8d3a37dd8e08f36d5b4a1ed80f0699e05995684e0c65654c30014a91d8325c"),
		new("item", "earlymodern_jewellery_jos_bracelet_346", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4274d1b7e28b1432f147e7800cbc3d9dc59ecb2cc93ea890b19b2f6f3be44d75"),
		new("item", "earlymodern_jewellery_kongo_belt_ornament_496", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "640fff1adfec5956f13bef7b12cb4151d77a6423f6d214d601e9aebb5fa57a63"),
	];
}
