// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch037() =>
	[
		new("item", "earlymodern_steppe_noble_regalia", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a932a586b6df166335559c9540b41881e18eea9b05029ad09f0a538a18a61149"),
		new("item", "earlymodern_swahili_military_service_turban", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e038ae83bd146c31bacba917cea494e4980b55d1ed7a95d000004d32663dcb1f"),
		new("item", "earlymodern_westafrican_military_sleeveless_overrobe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0823b2660af686a4280b4b76ac67f73ccab6d0dbac4e964efa34c20690959cb9"),
		new("item", "earlymodern_westafrican_military_stripwoven_war_tunic", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e496aca6ef8bed9d590da8ce8e1b3a37bc70fb2bfd780af6fdaa4b1a2574de10"),
		new("item", "earlymodern_western_clothing_long_linen_shift", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c38567524ffa6d6574ff276630b47e03b3c90146f509d85c821f72050e978b2f"),
		new("item", "earlymodern_western_military_broad_service_bonnet", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2fa86758f59ea8b8fad047a1250dc3b5749390fa5ca6b48319c897ae7057c682"),
		new("item", "earlymodern_writing_bill_of_exchange", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d44ff795e516bec891ed1e76eb35cc1f2ebe893d9e037df28ccdee7dd8328af0"),
		new("item", "earlymodern_writing_port_register", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "cfb664b3bc85237e97b7af8a98357a24c97df8347fe8c846dfad3427b778f0fc"),
		new("item", "historic_oil_lamp", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1b30e0ca9df84e5c17477202b7e99fb361aff2de122f73b972e1748c5e61e6f7"),
		new("item", "historic_sewing_needle", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc61f35784dcc86a700945ba8031750f8033b2cebcb4881c546f98d6a43741ed"),
		new("item", "historic_updraft_kiln", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "401b305855274ccdd97e8cce075ec8674926dd425bc541719f05d1cd91acffb4"),
		new("item", "industrial_agriculture_forestry_fishing_0024_wall_mounted_fork", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "442f83e4f558ab54a830a6d3caf4393301b44dd65f4d8cf4504bd2ae9f3fd0b7"),
		new("item", "industrial_cleaning_personal_care_0001_wall_mounted_waste", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "f01c566e8b4dd6e35407ab2fed991a8c148c7849bd5059eddc4060f2c0ba97ea"),
		new("item", "industrial_clothing_footwear_uniforms_0014_plain_coat", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "a6775482068f30eda41915163f8238735ce32c67acde50486f0d460a41f18822"),
		new("item", "industrial_clothing_footwear_uniforms_0061_folding_rag", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bd01d27a2087d7c80c5e263fc53508a64e6ff4f7d3d85499d4c8e975c3d253e"),
		new("item", "industrial_clothing_footwear_uniforms_0067_folding_jacket", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f20112ccccb62a1cb2932483c95e95b01f28968494c49cc064da956db1ac81b"),
		new("item", "industrial_construction_utilities_0006_reinforced_fitting", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "8096714b2cd072000248e65642059386cb23ca14c218a6144c25ae92e0e35067"),
		new("item", "industrial_construction_utilities_0018_compact_panel", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "55b5c92f06ed71af700568babc5e5f3281d19288156e14765965b90fcbced43f"),
		new("item", "industrial_electrical_power_lighting_0030_portable_transformer", "industrial", ["industrial"], ["item:industrial_electrical_power_lighting_0001_heavy_duty_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "c0207b89af251a0877d4cff16273a031024a953a28330b9a44f3da1122e508ef"),
		new("item", "industrial_emergency_rescue_civic_0014_ventilated_barrier", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "32a4c7d83cb13598a79e4ad7c29090c535850b4b12d4b600722e7e7688c2c9b9"),
		new("item", "industrial_food_drink_packaged_0004_stackable_cake", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "c2e5efe1734883b29cc8aaf4d50ee3682aa8f003c251596ac23ce898d61e7af3"),
		new("item", "industrial_food_drink_packaged_0018_field_sausage", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "040e560961cb3855f1f6d5ce567d816b08d9700816f219e44ff87293ca52eff2"),
		new("item", "industrial_food_drink_packaged_0020_field_sweet", "industrial", ["industrial"], ["item:industrial_food_drink_packaged_0001_stackable_ration"], ItemSeederOwnershipPolicy.RequiredRelationship, "0bc199ca6225d1549a8f3fc75756792e8a73a3ade2a909a290ef820dbb1948ca"),
		new("item", "industrial_food_drink_packaged_0037_wall_mounted_ration", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f1620e5a895d1491c511fe3c49feb22b73170bce42d716ee85d703f1ac1b540"),
		new("item", "industrial_household_furniture_storage_0006_lined_bench", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "4faaa738249b0f895ddaa831ff2610052dc174603d2eeae775431879658d5d92"),
		new("item", "industrial_household_furniture_storage_0015_ventilated_screen", "industrial", ["industrial"], ["item:industrial_household_furniture_storage_0001_lined_bedstead"], ItemSeederOwnershipPolicy.RequiredRelationship, "12872242c07d458ce2366baf61ea9c6198e431ad89ff307bbbfdd3a6af3a79cc"),
		new("item", "industrial_household_furniture_storage_0021_stackable_stool", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a6be0abeb652ea1d22e8611bf79335316877043c023318175efd48e5a577a6c"),
		new("item", "industrial_household_furniture_storage_0024_stackable_shelf", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f2a776e94995f08e7514d34d12831660f13bd76f5719802fb7ef426e767ad3b"),
		new("item", "industrial_kitchen_appliances_0001_institutional_kettle", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed0f188ac8f9c41abbf352497260ac7557f602d9067f564efb4a097db4d2fa99"),
		new("item", "industrial_kitchen_appliances_0008_institutional_toaster", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "e6d0d333bdb9d454365a78ddf639d9e22a53a9ab52398d66385cd7f66060321c"),
		new("item", "industrial_kitchen_appliances_0013_weatherproof_kettle", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "45751eb47320126044034903210cf52e049dc081356ddf7e257ff1b0b3f06016"),
		new("item", "industrial_logistics_retail_hospitality_0012_heavy_duty_crate", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "8d3942a9ed91aab6288dac9e0251ce1fb2cb4e84289b299a9d36a6a12efd557f"),
		new("item", "industrial_logistics_retail_hospitality_0017_heavy_duty_ticket", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "2061ea04121d06f3d67ecfb2de86d921f56fe01f90246f71ce2dd7ed75e14e30"),
		new("item", "industrial_logistics_retail_hospitality_0022_folding_crate", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "34dc286d22ad757214af2afc941cd0e5008f2ed47145c0417bec8c89f65ade89"),
		new("item", "industrial_medical_mobility_0023_economy_splint", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "aab93b8df7f94e6af3dc7cdddae76459ecf216b5257b272d060348c59a4778d2"),
		new("item", "industrial_office_school_mail_payment_0015_utility_tray", "industrial", ["industrial"], ["item:industrial_office_school_mail_payment_0001_travel_folder"], ItemSeederOwnershipPolicy.RequiredRelationship, "4d855a332d2c329c505fde525d2b85d5d08b13fe6217f278e2deb00345672450"),
		new("item", "industrial_office_school_mail_payment_0018_utility_pencil", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e2f1c97afd51d698e796ebd8a1440722e556050e2dd3ae145903a52336c33f4"),
		new("item", "industrial_office_school_mail_payment_0032_plain_register", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "74925a1d1899b305812718032b7236dc62cd04e76a0927604d2ea07f830fcb80"),
		new("item", "industrial_ppe_ballistic_0013_countertop_gloves", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "039b4ed194ffa8587801acecdc1d846d31a33cfadc70dc5ce44bc978b5b4eb35"),
		new("item", "industrial_ppe_ballistic_0032_travel_apron", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "53f583bc202dd02842db5a63cdf2044ba34e58c5160bd50c1e60253e90160b09"),
	];
}
