// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory10Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch037() =>
	[
		new("item", "earlymodern_westcentralafrica_military_service_cap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e6d8aabe10a8df9dc3325fbd7648fb3bba1aabdc4b86f52a0698482dd511d5c4"),
		new("item", "earlymodern_western_military_fitted_waistcoat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6ed6ff2681bf1ace78f6f642b9c5b1239448727e7b157986809239e97e5b766d"),
		new("item", "earlymodern_western_military_fur_grenadier_cap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7ed063229909a9e28acd46227917bc3766e7114badfe369d2cb9da3bf1e9a02"),
		new("item", "earlymodern_western_military_leather_neck_stock", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c02a882266ed4caed4ca5c49888f2b7b4480d1f88785f82ce09f4cc6d7bd44bb"),
		new("item", "earlymodern_western_military_short_service_coat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "67391c216a6b347663b9f994e0b4c0d9a1cb5d0b9f210429516313cd5ca82151"),
		new("item", "industrial_agriculture_forestry_fishing_0003_field_rake", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "4dcdf3d80f219c90bce07169d05885d71dcac2a391c77702f370f96442c3c6be"),
		new("item", "industrial_agriculture_forestry_fishing_0014_countertop_fork", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "9896692c6f047b60d2b3ff7bf83a2580b81e2378811d741ecb1295940a3ef4f0"),
		new("item", "industrial_agriculture_forestry_fishing_0017_countertop_net", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "edd82ed112368ed5afad23e62d6a63dfd57f0f7c2fb64290e47006f0f6322fa5"),
		new("item", "industrial_clothing_footwear_uniforms_0001_plain_rag", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "1e7d01f9f65f8e3375902ea89e24ee72cae845abe2b6709db61e1a80ad840444"),
		new("item", "industrial_clothing_footwear_uniforms_0009_plain_gloves", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "fd536823822f86e4e3cd4d5fef0d4bcaa4bf7c1a9f6e2b4148b5241540f142c2"),
		new("item", "industrial_clothing_footwear_uniforms_0022_reinforced_jacket", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "05e629c7e200c3acfe9b3fa918fd02a28410489c98da97f61106d899dfef96c3"),
		new("item", "industrial_clothing_footwear_uniforms_0045_compact_smock", "industrial", ["industrial"], ["item:industrial_clothing_footwear_uniforms_0001_plain_rag"], ItemSeederOwnershipPolicy.RequiredRelationship, "9e9811f5d475ff2d7929cd4d4a2571e843341c279fb7f642a59c0a7d96176a11"),
		new("item", "industrial_clothing_footwear_uniforms_0051_heavy_duty_dress", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ee51f2874e55a5bdfdbe745875351c0c362b5c7582596c88f4f26131f7863a7"),
		new("item", "industrial_clothing_footwear_uniforms_0057_heavy_duty_socks", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "e9047850c71f3cec98bbbcd9e65f86382bd89098e5c4e5207ad1067ee71b55e2"),
		new("item", "industrial_clothing_footwear_uniforms_0062_folding_apron", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "206a253428fc1224faab490b423ca874d9d451a30e10e3f594bf10601537503d"),
		new("item", "industrial_construction_utilities_0016_compact_fitting", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4726a2f288a170561bc20282457309c8d1ae9b9f19611f359acfd864a8b12bc"),
		new("item", "industrial_construction_utilities_0023_heavy_duty_tile", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e110450d2507e33abbf46c5a51ea710dcedcaa3bebb4b4ecfee7c5783617865"),
		new("item", "industrial_construction_utilities_0025_heavy_duty_valve", "industrial", ["industrial"], ["item:industrial_construction_utilities_0001_reinforced_rubble"], ItemSeederOwnershipPolicy.RequiredRelationship, "c309fc4dbd4402209143a0f7d5c2f68c7326382473b1f94f79e51eabf7f4d7d9"),
		new("item", "industrial_electrical_power_lighting_0006_heavy_duty_lantern", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a27c905e127e941240b964011499fc26507b35e76928b3d5f78935cfe03d00c"),
		new("item", "industrial_electrical_power_lighting_0012_folding_lamp", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ea89a149b882ccd36faf1c875776251988c79d22bd0354c09613c52f6d7a60f"),
		new("item", "industrial_electrical_power_lighting_0015_folding_fuse", "industrial", ["industrial"], ["item:industrial_electrical_power_lighting_0001_heavy_duty_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "dd5c3740e370e4db5aff2f3eeb18557d83e8e8993437ab049bea312a1788a2e9"),
		new("item", "industrial_emergency_rescue_civic_0004_lined_barrier", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "35051cd97a4a7e07fd5a50e2874a0e1ce70cc0daa81d332d48a484fa9fa7b5fa"),
		new("item", "industrial_emergency_rescue_civic_0006_ventilated_scrap", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "427f1cd41269e70c4fd9e8a0f6890e46a1e5aa39ecb7d20b0f72be8cb32f5167"),
		new("item", "industrial_food_drink_packaged_0010_stackable_packet", "industrial", ["industrial"], ["item:industrial_food_drink_packaged_0001_stackable_ration"], ItemSeederOwnershipPolicy.RequiredRelationship, "c6b6552e8dc893b7cd0d6e9e9d5b741ab4fded183b5f87984967d133e85237f9"),
		new("item", "industrial_food_drink_packaged_0013_field_ration", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "829879e0215041d676f7bf40e7231a0bbb4721373c4c9c560b240ebd0e74019f"),
		new("item", "industrial_food_drink_packaged_0046_wall_mounted_packet", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "20b185a84b8f82c09c809efd002a4ab3bca80f873010af713a4c171d27e9a411"),
		new("item", "industrial_kitchen_appliances_0005_institutional_whisk", "industrial", ["industrial"], ["item:industrial_kitchen_appliances_0001_institutional_kettle"], ItemSeederOwnershipPolicy.RequiredRelationship, "93ff1700cfa7d15e8049a1f3621fb5b9d8825956a2f6fd6e85c1c540febc68e8"),
		new("item", "industrial_kitchen_appliances_0012_weatherproof_scrap", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "612e0f8edd2322a760f76bbee59890a423ecf0fb2f0a676d40fc57ad43968a52"),
		new("item", "industrial_kitchen_appliances_0014_weatherproof_pan", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "06b6d36bc0e19f9981d55d24ba25208e43dad9f073df1c0af8075fb0e7425c35"),
		new("item", "industrial_office_school_mail_payment_0008_travel_register", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "fc2d3c3959741ac8d729c0ab73643a950a1338e91fc6589fbc0e03d762503df2"),
		new("item", "industrial_office_school_mail_payment_0027_plain_tray", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "e47468906a6ee6d0e899271a96710adb388e137b9183c43c7adcd2680fb4f478"),
		new("item", "industrial_ppe_ballistic_0002_field_apron", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ab6352b90a193e6ca8937b199f90a614ff431cd68d1062ef9fc1838f07c6a41"),
		new("item", "industrial_ppe_ballistic_0021_wall_mounted_liner", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "a1ab85c1bdd4602da864d4332ce431bda9996af963a2563de277132b14e4d48c"),
		new("item", "industrial_printed_media_signage_0001_economy_manual", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "9088aa5d397794eb5ead770d42b04afc332cdc1c5563be503228a12df7bfb7a8"),
		new("item", "industrial_raw_materials_chemicals_waste_0004_stackable_wire", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "6dbd2394d469ba7c23f9dde908cfe0387f5b54a3edc4553cd2f3101f585356b0"),
		new("item", "industrial_raw_materials_chemicals_waste_0015_field_rod", "industrial", ["industrial"], ["item:industrial_raw_materials_chemicals_waste_0001_stackable_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "962799b32ab992daa07640a19ed0fb9d5a29ed0d2c3f83ae082704eb82d4fa41"),
		new("item", "industrial_raw_materials_chemicals_waste_0020_field_slag", "industrial", ["industrial"], ["item:industrial_raw_materials_chemicals_waste_0001_stackable_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "ce4b0441c15075920086a05670c921e2336460b4bf0946c9522ccc57b08f9e1f"),
		new("item", "industrial_religious_institutional_0004_weatherproof_vessel", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "c8912b88796ec23b75e4aee5ff74bcfc198cf9f9be928ac00a310acb04fa752f"),
		new("item", "industrial_science_education_0019_field_balance", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "021e01562308ad1567dfc5bfdde77f23bfdc149c6aa75d3aeef46a7560a0d9a2"),
		new("item", "industrial_sports_recreation_music_0006_heavy_duty_scrap", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "57127447bf2e85a4fdf20517f41eea308435f31b273151eb95afac189580e970"),
	];
}
