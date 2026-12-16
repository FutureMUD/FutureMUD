// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory02Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch038() =>
	[
		new("item", "earlymodern_persianate_military_tall_turban", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd38276ab1af4c228b18d23801ccfb0d919aee3270b55164e7f8d5c9ec2121d7"),
		new("item", "earlymodern_qing_clothing_head_kerchief", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa2ec50dd551536619fb171d223f76c883614dc2c0f51b56bf64fac7ea054c81"),
		new("item", "earlymodern_qing_naval_officer_command_coat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "941ee8321c44ce5902ffb2f8564015f3c607cc9ff262b1c0f6b27ccde71a76bd"),
		new("item", "earlymodern_religious_capuchin_pointed_cowl", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7a6877e5929f90df380a0aebfdbab1a9bb67af91a1405a8190a1065f3d1889a8"),
		new("item", "earlymodern_religious_ethiopian_pectoral_cross", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d9d6623be7d4c64812b04fc34417330c5a2f52f85604715151fa1c53eb64751d"),
		new("item", "earlymodern_religious_sikh_kachera", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7515a725e44ee3ee6bade1a2743d68b2d84311532b4868168fd2c563e1f6cfb6"),
		new("item", "earlymodern_religious_western_rosary_beads", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d58435ca385cae7cd97824162506ac0e49a83b359c9c4aa9abd7675921365b6"),
		new("item", "earlymodern_russian_noble_male_court_garment", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b44f59fb09753bef88644f13576a87801725c8bfb5febfd4f60be0232654494a"),
		new("item", "earlymodern_ryukyu_clothing_broad_woven_sash", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9323ab4c68e08a66ddc6836fdf84df4762ee82c682cf781467ab67b466d21288"),
		new("item", "earlymodern_steppe_military_felt_campaign_cloak", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8345ac0017f88c8de30d3f0765ff081874bf89d89c5093c0eaa2447d87311502"),
		new("item", "earlymodern_western_clothing_plain_leather_mules", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "87ec0fc3cbcff8d3c73846483f6ef87b2483f4bbcba039b94b36482b4c69ffa9"),
		new("item", "earlymodern_western_clothing_plain_mantua_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "41f2232fa73f11bedb900d28da495a550cbe7490cf759fc7f2d80e04e4092b0c"),
		new("item", "earlymodern_western_military_canvas_gaiters", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "66f1cf4658e72739f73dfe844bf6b1f760b69fb4ae34385f7be6ee832de370e2"),
		new("item", "earlymodern_western_military_officer_frock_coat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a101fd0e8c5888379a91361da89f67c076eae645b7f199e318bc6572db1274f"),
		new("item", "earlymodern_western_naval_officer_tropical_coat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a89482ffc7b9049258515232debf0c5b18b8cd96e37ff1424d122309ce977166"),
		new("item", "industrial_agriculture_forestry_fishing_0002_field_hoe", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f8da2ecfcbd233cd1cbf93f8533371b36a51993ffd44ba7b06e7e338814b155"),
		new("item", "industrial_agriculture_forestry_fishing_0005_field_spade", "industrial", ["industrial"], ["item:industrial_agriculture_forestry_fishing_0001_field_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "7af6cb882445cf55b8e7d9fe9f01412c105438938e53d03ade53d4b3246ff242"),
		new("item", "industrial_agriculture_forestry_fishing_0011_countertop_scrap", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "1dd843628159432c2d7b976a104764a8cfb4e19addd4e605ac043d5e57e881bd"),
		new("item", "industrial_agriculture_forestry_fishing_0016_countertop_shears", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "d85ab22794e339b10d92fee7f9a6d3cbee99723ab3517014ebd00b80469b74c7"),
		new("item", "industrial_cleaning_personal_care_0008_wall_mounted_mop", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c6dfba8a908d33cdfea4803deac48ae1e9d571fc782c3ec104db82440343d2b"),
		new("item", "industrial_clothing_footwear_uniforms_0015_plain_smock", "industrial", ["industrial"], ["item:industrial_clothing_footwear_uniforms_0001_plain_rag"], ItemSeederOwnershipPolicy.RequiredRelationship, "f62678a4b66b2592d15351630be92fc3db0848320bd9d53199b9efd92b26b408"),
		new("item", "industrial_clothing_footwear_uniforms_0037_compact_jacket", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "330fc3df058d3afcf878903e126248ce045dd8944f73c145e911addbac81e521"),
		new("item", "industrial_construction_utilities_0007_reinforced_beam", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "798464a09809ec6b4d59a163feb261d314ff87870fbdaacc8dcb4e9348032156"),
		new("item", "industrial_construction_utilities_0021_heavy_duty_rubble", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d5626bb5a3807a69129cf1bf9c671bbee37511faff491f4084de0272ed049c0"),
		new("item", "industrial_electrical_power_lighting_0014_folding_switch", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "c19f22ec417a33df41c19579b13ca1d9a5ce8c248c9a86288dad65a4ca961b9f"),
		new("item", "industrial_food_drink_packaged_0017_field_pudding", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b29a59d1b08d55f1fcf2781b6d59b92d67ad5f3601775bbf3cc50888f33b830"),
		new("item", "industrial_food_drink_packaged_0028_countertop_cake", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "8920fbfe6ce278da04719d972b95667835db54d430a40a6dbe6a16341271c723"),
		new("item", "industrial_food_drink_packaged_0031_countertop_pickle", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "b02260a298011b34cde9c4c719fe1aa0cc189b2c8615992ac3193ccb52980fe1"),
		new("item", "industrial_kitchen_appliances_0017_weatherproof_whisk", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "090c527ab41a1692ace7123e0319e3d6f7d692ff5d2abe7bf34dbdb643d0afee"),
		new("item", "industrial_logistics_retail_hospitality_0006_compact_scale", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "8523df8f69e0d72528c2e23afb00eb0ff0991444c6e12fa8e6b1c48856185386"),
		new("item", "industrial_logistics_retail_hospitality_0018_heavy_duty_basket", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "abf12ccce163633b0758eeb87db3dbc0783a06ef103b692e096b05c680a3b2c6"),
		new("item", "industrial_logistics_retail_hospitality_0020_heavy_duty_sign", "industrial", ["industrial"], ["item:industrial_logistics_retail_hospitality_0001_compact_waste"], ItemSeederOwnershipPolicy.RequiredRelationship, "ac77e1be1a017b04fcc32375feb13bc64a76e9a4a8dd032935f3622d6b20e8b9"),
		new("item", "industrial_logistics_retail_hospitality_0030_folding_sign", "industrial", ["industrial"], ["item:industrial_logistics_retail_hospitality_0001_compact_waste"], ItemSeederOwnershipPolicy.RequiredRelationship, "dcf5c2b1f0c58f396773a57f16efea088938384f855f59217b60856ef5e23da3"),
		new("item", "industrial_logistics_retail_hospitality_0031_portable_waste", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b5414ba0a52d3a40089bd89473f066a6bf9643cd557e6e1bb502d1ad331eb50"),
		new("item", "industrial_medical_mobility_0007_service_forceps", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "12196c0b29f6a24ebe42b7dd8a3ac586d769eeb39c8dd4db2585ae22986f6bd2"),
		new("item", "industrial_medical_mobility_0014_precision_crutch", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "f52f58561df21c3d78d17beb166597fef4cf2255ccc533e40d1878aec5045d42"),
		new("item", "industrial_office_school_mail_payment_0003_travel_tray", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "d53d938a0061b17dd358ee485f96c3dd7a6c66b689607630cdd5870de8fc89b2"),
		new("item", "industrial_office_school_mail_payment_0016_utility_ruler", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "90ec6c5af81d37204df7ff83af824b10b11b2276ff705e7ed494e0dceb21f152"),
		new("item", "industrial_office_school_mail_payment_0026_plain_stamp", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "11ede99dc44e88d16f68f40779b20729719ec3f1f0a2bbd70fa66e05fd89f105"),
		new("item", "industrial_ppe_ballistic_0020_countertop_coat", "industrial", ["industrial"], ["item:industrial_ppe_ballistic_0001_field_liner"], ItemSeederOwnershipPolicy.RequiredRelationship, "3e8e45a92265853dbcc76162724e6fdf9bb30e7489da08563b90d9596d56f329"),
	];
}
