// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory08Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch062() =>
	[
		new("item", "renaissance_jewellery_msea_processional_ornament_420", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "518d53133a11d2052e361e99c9f7f7579770d2cb43c27edd56325604b2ca3f0f"),
		new("item", "renaissance_jewellery_nac_bead_necklace_664", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "77e013d1733d4ace6703af4d721aeace6a0b417dbdc49de14d4869d23dd76e15"),
		new("item", "renaissance_jewellery_nac_scripture_box_686", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "711366b3feb8c92ff5d875b5024199200d4674536323c9483b67e1cd34bd7150"),
		new("item", "renaissance_jewellery_nac_wreath_680", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2cc822b2c5c1c9fced9dae162a41e23698491a2887ee761f30d5ede3d76f88af"),
		new("item", "renaissance_jewellery_nba_anklet_98", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ebdbb627e67442bd82016bd9f9d2cdd9be54a7bc7fd66862e35fd4dba5929f80"),
		new("item", "renaissance_jewellery_nba_brooch_100", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "340a60ec0d38139649fdb0cc6ede934c86bce99d07360f87ad9c2c52fb1796fb"),
		new("item", "renaissance_jewellery_nba_offering_bowl_117", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec7236a03518f46d9b960c8d0948dec988b28ff34a47b3226547bb4c2f5b383f"),
		new("item", "renaissance_jewellery_nba_torc_109", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "faa4a05ae097b8551a02a24312b07193c0208510795c8ef0bd68c98d23e4d57d"),
		new("item", "renaissance_jewellery_ott_incense_holder_208", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "19dbd7961b4067060f789cc66799a1e0ac83979ff636030b25bb69d7cbc01d47"),
		new("item", "renaissance_jewellery_ott_signet_ring_182", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "91d8786a6d298de1ed0cb497b15d943482a35655bb511dd7df1074bf220f3e17"),
		new("item", "renaissance_jewellery_rse_devotional_medal_532", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1459002100875f81f24614a2b8675b0312f98a0286880381a533f3377e7a9b18"),
		new("item", "renaissance_jewellery_rse_diadem_524", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e52ae37356841b52b0fce6010cfc32c1d142d8dc07571832a2fbe267e754c2d1"),
		new("item", "renaissance_jewellery_sai_hairpin_492", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0534a566b7108e4eff3b53707ce0ac4f87653f15e0b49e7fb161f8cf257e2836"),
		new("item", "renaissance_jewellery_sai_portable_panel_509", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "017b432ea279e5bb48d90e718c5d04897079a457dd87200a732ebb2e4e42c3dc"),
		new("item", "renaissance_jewellery_sai_scripture_box_506", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "25284d1faec7b51254fb24be1d9d38dfe9c34d0b63cc96b248349f45376c4785"),
		new("item", "renaissance_jewellery_sem_anklet_368", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "08d8a5d229bdb557e8c4ca01f3aeb3610ecd9488e8ead5f56f84ce0ea49bcf3a"),
		new("item", "renaissance_jewellery_stp_votive_token_445", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6c0a2b95dcfcf125cc94656a47e54d8fc611214bdda25fd59a71f56cf5b9b32f"),
		new("item", "renaissance_maritime_sleeveless_decksmock", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "36f721cfa3660d93bfa903b2881dba3609ca93f56010d63949892ea78639bcee"),
		new("item", "renaissance_maritime_tarred_brimhat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fedf8801ddb8d13e98a421be11e146abf9cd3d46c9775646fdc209bbcab167cb"),
		new("item", "renaissance_medical_albarello_drug_jar", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2281888aa5f6c5f8b597c35d534f5f9406cbac0b61e94f7b8d1ac5663fa6723e"),
		new("item", "renaissance_medical_cattle_lancet", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c7850fee7249981d0645e4fd74296d0099ed293e4aa46b9a08510538fe848b4a"),
		new("item", "renaissance_medical_field_stretcher", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6b340e515c6e832433f11cce055eb19cebdcd6355fad1c8367aff0ac0093faa"),
		new("item", "renaissance_medical_folding_lancet", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d9c0759b37d94d5b8094b0ad871617f99f4e93ad9f420ff3bf534b3997f3e61"),
		new("item", "renaissance_medical_herb_drying_rack", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf994e57bbac4a122b1983cf45fa92443ba93ee7a7979045139868118109aca0"),
		new("item", "renaissance_medical_myrrh_resin_stock", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ba9f7871cfc5f5c0743b8fb9cfa3dd4265fed98e8826c4f5436885152f66df78"),
		new("item", "renaissance_medical_ointment_spatula", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "649b9ddfc5b4be865224ba556b3a8bf3462c92e5175149064c5da165f94d7db4"),
		new("item", "renaissance_medical_plague_pomander", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "31a1eb701c7de4115c8bc31eb35cef76ecfe6502fde6da6b29a183b32ac8b118"),
		new("item", "renaissance_medical_turpentine_resin_stock", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "882ea57a0e928466134135fbd42dbbc0832557fdf97ef5d927aadcf73dd962da"),
		new("item", "renaissance_medical_veterinary_drench_bottle", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f77ccb1d915be319ec22780aa3febaa92c5df2a9fff7901b0c9cbe96213d92f"),
		new("item", "renaissance_medical_worming_ball", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "501fca5c3099cbd566ecb5cb9aee771fcd272835cd07d082bc522c85e2098d1c"),
		new("item", "renaissance_mesoamerican_full_ceremonialtunic", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5f61e0bda3bff64c36d4f5318aacf9a88bfbad690cfcf53dc22dca97f7a1b76e"),
		new("item", "renaissance_military_artillery_shot_six_pound", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "791662bfa991f547abcbe7cb75ff28b6f004cef78447151bc47797644f7b80bc"),
		new("item", "renaissance_military_corselet_breast_and_back", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "463d31557ed467b2f8f8bd3479943ed79a80ad18a24c93de0ef0a6806734c05f"),
		new("item", "renaissance_military_jousting_grandguard", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "06db027e2baf82a6f6fde2bbda024c65c525e72feabeb22cef157fe13cd902b9"),
		new("item", "renaissance_military_kuyak_muscovite", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "afb6bcc81dbb89ade48459b4d3906c1ea58d905711e3a5718069bd47f9d9915f"),
		new("item", "renaissance_military_lead_ball_060", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ee2d6cf3d765c251881d42847de3f8e244e392199bd677ebbbfaf647da6a1242"),
		new("item", "renaissance_military_leather_sling", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca0b7c1310e04b76c19cbc16a4a6306e61278a96d2743e8c27e72c339a8fafa7"),
		new("item", "renaissance_military_macuahuitl_obsidian_edge", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c312b5993fa5602524ac8de43c9678e569c99722263c864a78788a0aa1bfc4d5"),
		new("item", "renaissance_military_mail_standard_riveted", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4eaa931dd710f757b4e72d9a60c4351c18414e2276763c068e46015dad646bf0"),
		new("item", "renaissance_military_matchlock_tanegashima", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "59da2ce3c99b528f442ccf01ef1ab3d88e20723b768bfc064e51d93ac5856719"),
	];
}
