// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory11Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch037() =>
	[
		new("item", "industrial_medical_mobility_0018_precision_thermometer", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "d84a83d4dcd60c2ee0e426a71970b3e55a2ec0c8b730bf9f9d714b148853aa1b"),
		new("item", "industrial_office_school_mail_payment_0005_travel_pen", "industrial", ["industrial"], ["item:industrial_office_school_mail_payment_0001_travel_folder"], ItemSeederOwnershipPolicy.RequiredRelationship, "ef715388a6b21f3060280094627032705acf6dd3090f228f2a220e815e0cde36"),
		new("item", "industrial_office_school_mail_payment_0023_plain_notebook", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "b3852b3c236029003e7f86e85d3c45597c60f9c9b48170b097870e723ce76efc"),
		new("item", "industrial_ppe_ballistic_0007_field_mask", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "ff76ccb0dd45bfe6b9090e303351e9298ca43dc79acb955697f531e9d5147455"),
		new("item", "industrial_ppe_ballistic_0009_field_vest", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "b59ed0916d02423041b763bd3a1cabb5f8541fe9501c3f2ef5a2cfb46f8ce118"),
		new("item", "industrial_ppe_ballistic_0011_countertop_liner", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "7a257f8f9a0d521ac43fe0878a45234819be30257dc80dc892ae8a01cd1aaf00"),
		new("item", "industrial_raw_materials_chemicals_waste_0001_stackable_scrap", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "f9e7daaeb9f98aef197baca2cd0c2355f03cbda6c27ae3cfc558c367bd34ae6d"),
		new("item", "industrial_raw_materials_chemicals_waste_0005_stackable_rod", "industrial", ["industrial"], ["item:industrial_raw_materials_chemicals_waste_0001_stackable_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "6a6e0f60bef5e0260534528949de18a399b0be480bcbaec8a917a48977846504"),
		new("item", "industrial_raw_materials_chemicals_waste_0009_stackable_shavings", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f9090f0abb94f1e63890980877a6744051f100a5cc163d64dbbaf27f61518ce"),
		new("item", "industrial_raw_materials_chemicals_waste_0010_stackable_slag", "industrial", ["industrial"], ["item:industrial_raw_materials_chemicals_waste_0001_stackable_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "30fb2ea6a9c4f051515ec85b0d603b4a65002b3dcb9f72580bb3df8fc8581c40"),
		new("item", "industrial_raw_materials_chemicals_waste_0018_field_offcut", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "1e8a61890fa6713afb8eaa098129a55241c93b67d354133dcd4b8d928a5da244"),
		new("item", "industrial_religious_institutional_0005_weatherproof_screen", "industrial", ["industrial"], ["item:industrial_religious_institutional_0001_weatherproof_waste"], ItemSeederOwnershipPolicy.RequiredRelationship, "8b09cb246968797b033ed80721fd1c670b033c80691a9f4302cb650da5f86254"),
		new("item", "industrial_science_education_0012_field_specimen", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "006e17312189c40b04b56ef91dc536a619d4a757adbb3294e374157f30f70f01"),
		new("item", "industrial_sports_recreation_music_0007_heavy_duty_ball", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "567bd583c2316ffc927778b498ceee650f229b033ff07afee911ab094a69a7a7"),
		new("item", "industrial_telecom_media_photography_0014_heavy_duty_camera", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "7a8b9ed98af23c30707d2ae38b260ac165dd0e7a317752a8814094050ba533b4"),
		new("item", "industrial_telecom_media_photography_0015_heavy_duty_tripod", "industrial", ["industrial"], ["item:industrial_telecom_media_photography_0001_compact_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "d50b7414059bdb73741d8e82952db3ecd43b97b96715db08125b94777df4e7b3"),
		new("item", "industrial_tools_repair_machinery_0017_ventilated_anvil", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0fd4de3f7a2931c9dd1f4b0a7012409167508c278b41f40d8d0520f4e51b207"),
		new("item", "industrial_tools_repair_machinery_0036_field_vise", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f1412c5cf0beb7c8f67588db67212e7ed96b9eeec0d80813695b1647f604da5"),
		new("item", "industrial_transport_support_spares_0008_reinforced_jack", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d4bec438e18194cc6741325fd49fc07d2ade50dfcace968745aac9b73c2fcb9"),
		new("item", "industrial_transport_support_spares_0010_reinforced_tyre", "industrial", ["industrial"], ["item:industrial_transport_support_spares_0001_reinforced_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "3b80a82eabdfa947e89e56fb13dfdf25d4be279ac2e3a3b2ef007f8930d75a54"),
		new("item", "industrial_transport_support_spares_0026_heavy_duty_lamp", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c6910605c5b6f137069ff1e7c0a96ab57880f62b5b91dd374ce47297ff2f403"),
		new("item", "industrial_transport_support_spares_0036_folding_lamp", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "abf639db03809f807469a38a617c405d4aca72d3a325ccdebbd71791ee2b0254"),
		new("item", "industrial_weapons_police_military_0028_service_helmet", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "d7a2084277c4ccdbe589c022e128a1815b1608bb27809c065b54fbe53f647156"),
		new("item", "industrialised_agriculture_forestry_fishing_0002_plain_hoe", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "c5bd354316b648431c2430f7ae5877928a88ac88a5800f3af15f8db5fa0c423a"),
		new("item", "industrialised_agriculture_forestry_fishing_0007_plain_net", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "35f2b8105dd1cb07fa03799536067facabc6eaf6c66d8f84b92dd0d914102bfc"),
		new("item", "industrialised_agriculture_forestry_fishing_0013_reinforced_rake", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c49d3c67383ee46037a6f177944d3abfd93d54edfae1a3b45412bb49cf86fc0"),
		new("item", "industrialised_agriculture_forestry_fishing_0014_reinforced_fork", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "db6345459f5c5bc092f67eec0757079fac932bc029aea4ba67dd01bb8dea21a0"),
		new("item", "industrialised_agriculture_forestry_fishing_0038_heavy_duty_trap", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "c34f8a359e096e743467647f840999a1bd0808f33ce889ee736ae576ed7e1c06"),
		new("item", "industrialised_agriculture_forestry_fishing_0049_folding_basket", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a12396b9f114880fa0a527357642d0757a7dd498c224f7f3f344235068908d7"),
		new("item", "industrialised_agriculture_forestry_fishing_0052_portable_hoe", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "27c9e0d6e51e41d74f1f984ad5b13222a00bdae1a037b2438cc6b3766dd8c9ee"),
		new("item", "industrialised_agriculture_forestry_fishing_0053_portable_rake", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "0230b0f70a33760d49e795ee6670e2f47559c2e0f1429afae1ab131c6d62a79d"),
		new("item", "industrialised_agriculture_forestry_fishing_0072_institutional_hoe", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "5c2cc7fe5fc702b4efc0de305acae9bfab338cd3aaf79029b6e89638394c6565"),
		new("item", "industrialised_agriculture_forestry_fishing_0074_institutional_fork", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "0a2a0709206d6d7595c6248d1950733790f3d362675eb55af6386e19b0f7a961"),
		new("item", "industrialised_agriculture_forestry_fishing_0081_weatherproof_scrap", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "1068e8c30ec6af7008e1bfc6157aeedfabdd230d4122b763eb66a23ba11e8913"),
		new("item", "industrialised_agriculture_forestry_fishing_0100_service_yoke", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_agriculture_forestry_fishing_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "c8b29be9eef64f44fec0279c3a13f9534528b04bfa06400fec8623c493d9f243"),
		new("item", "industrialised_agriculture_forestry_fishing_0135_ventilated_spade", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_agriculture_forestry_fishing_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "7fcd506e73718212a12ee4c33b27186df4583095949dc0cbbfeb9afc3ada9f09"),
		new("item", "industrialised_automation_access_control_0012_reinforced_keycard", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "69deb9d41e5a7512d46e447cfe8ede103c6f08d4af90092ec0ce7942aaec1f98"),
		new("item", "industrialised_automation_access_control_0025_compact_alarm", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_automation_access_control_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "61a18aab8a6a4559d633443d4c67f07b6ae1949e03fb57108d628ecbb1c24a79"),
		new("item", "industrialised_automation_access_control_0026_compact_sensor", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "f65da3fe4214c8bffff74f071dcee8f8b16be06e1ed31f394a26d9cdce0b9fb3"),
		new("item", "industrialised_automation_access_control_0059_portable_panel", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "c7f4877d3ba48e450a83c6f34ab7646d88d23e1d4759b9d9020d8b7c3063401a"),
	];
}
