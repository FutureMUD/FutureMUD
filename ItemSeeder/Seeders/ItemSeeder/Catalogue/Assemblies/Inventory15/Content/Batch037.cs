// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory15Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch037() =>
	[
		new("item", "earlymodern_writing_sand_shaker", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "73063e7fadadce09f14f1dd9ff7bb415f7df53fc182cad9a618f27ecd586fb62"),
		new("item", "historic_treadle_loom", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c8b59e7a7ff15c00a2926cc4a017d5a3901a3b73b5ac46c5115800f53863f66b"),
		new("item", "industrial_agriculture_forestry_fishing_0009_field_basket", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "e5ae97a64ebcda98dd86c2faa08fea7374909bfa808c607d9ed52609acdecfb4"),
		new("item", "industrial_automation_access_control_0003_precision_reader", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "377329a17158e7ebbf6483b7e5e37f01047698526edd17f437da97b04cf87291"),
		new("item", "industrial_cleaning_personal_care_0005_wall_mounted_sponge", "industrial", ["industrial"], ["item:industrial_cleaning_personal_care_0001_wall_mounted_waste"], ItemSeederOwnershipPolicy.RequiredRelationship, "8f28f12753b94b96230432953b7e5cd5a9dda7dc1f77c789b545c433dd92a584"),
		new("item", "industrial_clothing_footwear_uniforms_0043_compact_vest", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa443c01b634b34a0ea593a432f9079f98a128d91fbb94f8e1aae355e948c859"),
		new("item", "industrial_clothing_footwear_uniforms_0046_heavy_duty_rag", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "10f55ed39e167eb2ef591a1731370d0a01920f12d3ae7e08f19e8db74f06414b"),
		new("item", "industrial_construction_utilities_0024_heavy_duty_pipe", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "a2c962a5867d27dce22cc103452ef3cfdabd2033bc00e608a958de091755cb28"),
		new("item", "industrial_construction_utilities_0028_heavy_duty_panel", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "a804a0f14577ae5225ad9e601dc5170d89e0d347f0cb46c743fb036fd5a0546a"),
		new("item", "industrial_electrical_power_lighting_0022_portable_lamp", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "202ba4852ba9fd706945f079c86ed44ba8230c05b6d3ceeee16d117aae4d3151"),
		new("item", "industrial_electrical_power_lighting_0026_portable_lantern", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "932249602c7a975b3d80f58d0b3f185663196c353a038ff5117f0ab12d1fc02a"),
		new("item", "industrial_food_drink_packaged_0023_countertop_crumbs", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "29aa2eb260dba9a3f8a38424b7e359a815b118429e3e3fd20bc8b5ae594a98cf"),
		new("item", "industrial_kitchen_appliances_0003_institutional_pot", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "0fb07bfbe0c8c69233946419035ca369317c4312198a5254ae4160ffca602f07"),
		new("item", "industrial_kitchen_appliances_0018_weatherproof_ladle", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "648ad9e8767c295b30af1d1083902b356df6510659936499c9dfda9fc91cd84e"),
		new("item", "industrial_logistics_retail_hospitality_0002_compact_crate", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "bcc4674e8acc2ce010190098f5e620ad89b47413b8fdd6c315ea51841bc5611b"),
		new("item", "industrial_medical_mobility_0010_service_brace", "industrial", ["industrial"], ["item:industrial_medical_mobility_0001_service_waste"], ItemSeederOwnershipPolicy.RequiredRelationship, "3037b4a7ba3425ecf00f3dc3f905d2bf865956391ad7d7685a59532f32c4cbd0"),
		new("item", "industrial_medical_mobility_0020_precision_brace", "industrial", ["industrial"], ["item:industrial_medical_mobility_0001_service_waste"], ItemSeederOwnershipPolicy.RequiredRelationship, "fd477f2a6ef721c13d26b641cf471f1bd3308525416290e7a9420400dd0a43f6"),
		new("item", "industrial_office_school_mail_payment_0031_plain_satchel", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "2053b5e3315f02998e3616ab2a1d70e4ccdff268fcaf2c41467341f35055a2b4"),
		new("item", "industrial_office_school_mail_payment_0035_reinforced_notebook", "industrial", ["industrial"], ["item:industrial_office_school_mail_payment_0001_travel_folder"], ItemSeederOwnershipPolicy.RequiredRelationship, "5b0a541a6a989bcf95acafb83cb7ab3118dfeda86249347b0a6f38faf8ca0c06"),
		new("item", "industrial_ppe_ballistic_0001_field_liner", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b904db4253e43a1e44e6398192b985159da07f58331ad871782cd9356c127f8"),
		new("item", "industrial_ppe_ballistic_0014_countertop_boots", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "d93703d6686035a458d3a2ec03ad88e273c30f139ecaf5a5adf08ce013df00a2"),
		new("item", "industrial_ppe_ballistic_0017_countertop_mask", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "c3c02988b90e681fbf0e7e3f8518b91eec4f93e42788e2706f87b9c7402e958e"),
		new("item", "industrial_ppe_ballistic_0019_countertop_vest", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "0a63c76b608666936ddb87ee4926085a19175da7c4510593495234baeb4aac2a"),
		new("item", "industrial_ppe_ballistic_0025_wall_mounted_helmet", "industrial", ["industrial"], ["item:industrial_ppe_ballistic_0001_field_liner"], ItemSeederOwnershipPolicy.RequiredRelationship, "43a7ba1964de1844fd073a004643cf05057f45249c35a1b020aba4dea690abd2"),
		new("item", "industrial_printed_media_signage_0008_lined_notice", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "b1ed0dc0e8676b8b454758e03dc19d263be1ee15beb7a9e401b0647f3552b6d7"),
		new("item", "industrial_science_education_0006_stackable_model", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "3f1c9b3ca73386ab056a7c15c3a3e41be46386c7c71729b7027bbdb88eee0fd7"),
		new("item", "industrial_science_education_0009_stackable_balance", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae28c9500552a4817f0ea0246a87b1f3a39ace2ee780fff7969f52a8ffcdd102"),
		new("item", "industrial_telecom_media_photography_0005_compact_tripod", "industrial", ["industrial"], ["item:industrial_telecom_media_photography_0001_compact_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "5e156471060018f5fea9d788b6a07ad5ef5cc99653650682621ce47dca2f79f0"),
		new("item", "industrial_telecom_media_photography_0007_compact_recorder", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "a186554c2d73a581a66e6c40dd0ce31ac15d356238f5dd2aad8c38cccbf677aa"),
		new("item", "industrial_telecom_media_photography_0009_compact_microphone", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "064c5147149b82c8ad28167a0e5dbb4506c4666aee67bbeed0640146c72c741c"),
		new("item", "industrial_telecom_media_photography_0016_heavy_duty_speaker", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "5c0ec0c761c207722ce2c01b236051c9d4090ead9c4b12dde3816b133050b787"),
		new("item", "industrial_telecom_media_photography_0024_folding_camera", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e310462493d03a347dbc767618783560dd74c10049ace735cb86ad25dde4d27"),
		new("item", "industrial_telecom_media_photography_0026_folding_speaker", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "9dad08b29c53f504ed0cae2e42e9837ce2022ae5641ade1efd9917a35c1ae036"),
		new("item", "industrial_tools_repair_machinery_0007_ventilated_scrap", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "f981050b27a124b91de539d7a6d1502272989d3034936cec681dd37a99b264bf"),
		new("item", "industrial_tools_repair_machinery_0014_ventilated_saw", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "f8ff6eb90880fb0161b53ab59f706250173e7ee9dee2b48dbe4b1ed60a578c0a"),
		new("item", "industrial_tools_repair_machinery_0018_ventilated_grinder", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8d665126fc61d3c1eadaef6420623d1f11fb06cf6f6845004d1b2b29083cd5d"),
		new("item", "industrial_tools_repair_machinery_0021_stackable_wrench", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "263bf12516f45d64233c73cea567da4c28ec172b034e2ad84224c7324861b556"),
		new("item", "industrial_tools_repair_machinery_0027_stackable_press", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "24142df863d062ca63e85fad13f28ee34fa935e76db2a65594ae5b27719b28a0"),
		new("item", "industrial_tools_repair_machinery_0037_field_plane", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "b5b2a95b0fbdaaf711beb4c750ae28b82dd2b4d2f6144bde01c4538791d33975"),
		new("item", "industrial_tools_repair_machinery_0046_countertop_drill", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2455bdcf799c0f6889064799c30f672003151ab5d59584384274e81d3cb90cb"),
	];
}
