// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory08Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch037() =>
	[
		new("item", "earlymodern_spanishcolonial_noble_female_formal_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "45894ed8fc5850837014e3410ad187b48d726a805c40adc62a9f053628d41d9d"),
		new("item", "earlymodern_steppe_noble_female_formal_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "03ac1cfcd75700f9758847602565dfc70f447d6e95ee76f22d63e5acb22617b1"),
		new("item", "earlymodern_swahili_noble_female_travel_outerwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "38d6812fc0cf7fe7d30ead3746b22552a6e4837a53a442f23475f9ef5b836995"),
		new("item", "earlymodern_western_clothing_cocked_felt_hat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2086c7b827ff82ec48f0a7aaaeac6d8d5c3e2ab7dd00301da5dc275dfffa307f"),
		new("item", "earlymodern_western_clothing_full_wool_petticoat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1ab02188a4efe37c2e49ce8a38b3bbe5c3d3244a0cd2139ae0c1caa9a9291da8"),
		new("item", "earlymodern_western_clothing_knee_breeches", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dca905334b5cff0458d612030d036e5ec7e8720630277f5fcf5c2d340878a100"),
		new("item", "earlymodern_western_clothing_linen_work_apron", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7581d498c5927e9222c41ca58d3769dd4ae12c8191f2a41755a1ddbdc274ae8c"),
		new("item", "historic_warp_weighted_loom", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "74af02fc8a923f59369b0c8f88d85761ed644a2d77f5870d91bcd4da82a52df5"),
		new("item", "industrial_agriculture_forestry_fishing_0006_field_shears", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "f1bab8d18cda16cb250e49c483e1153a93ce35685c0f73be13dd726a774fb05b"),
		new("item", "industrial_agriculture_forestry_fishing_0012_countertop_hoe", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "77a3b1371a40759263cb4cc64232cd9f2aa91b60e0808f35b124a53089bc918d"),
		new("item", "industrial_automation_access_control_0004_precision_relay", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "24923d95120ec3db321e66c0cc61e8ce97de51ea11cb2cbef2319895bce1f242"),
		new("item", "industrial_cleaning_personal_care_0007_wall_mounted_broom", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "d047c6fc1dbd667eb1f4af43c322ba2c6fe85414ab685fa39f8d275b574f8a78"),
		new("item", "industrial_cleaning_personal_care_0010_wall_mounted_soapdish", "industrial", ["industrial"], ["item:industrial_cleaning_personal_care_0001_wall_mounted_waste"], ItemSeederOwnershipPolicy.RequiredRelationship, "e9428fe2e16c559bf81299b48680447d817a328dfafd3a19872a34cd081ff45c"),
		new("item", "industrial_clothing_footwear_uniforms_0028_reinforced_vest", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "c5bbf503fb1f3be10c9a31679ae2ef038fd2ec67b90705cb4e294ad33f6492a0"),
		new("item", "industrial_clothing_footwear_uniforms_0038_compact_hat", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "a99c2df15b979d5bb5bb90f32a304b7cb2f08819b561d8fa60643991920bb2c8"),
		new("item", "industrial_clothing_footwear_uniforms_0070_folding_scarf", "industrial", ["industrial"], ["item:industrial_clothing_footwear_uniforms_0001_plain_rag"], ItemSeederOwnershipPolicy.RequiredRelationship, "fc590687474ba8e0654a700624cc3c9e2e25e7c3fb4333ced47c7122bd631d1f"),
		new("item", "industrial_construction_utilities_0004_reinforced_pipe", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "9897ab4a506ed71f50cb7e3673abbf97388b176b0308ccf9aa417202191654d9"),
		new("item", "industrial_electrical_power_lighting_0003_heavy_duty_socket", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "2a00b83d40378280b9094a5e30832796d375d6c4155e6dbd75c2f30a7237c339"),
		new("item", "industrial_electrical_power_lighting_0008_heavy_duty_junction", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "846c96e99e6410208b93335da2b527b9823320a6776288d3d6241d528bcfad88"),
		new("item", "industrial_electrical_power_lighting_0010_heavy_duty_transformer", "industrial", ["industrial"], ["item:industrial_electrical_power_lighting_0001_heavy_duty_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "c68a795eeecfd7f26b2a14e183aea26df7652dd1e99504079bd3164828d8f33d"),
		new("item", "industrial_electrical_power_lighting_0011_folding_scrap", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "5345afa336e36509b12fe48ec8731d7576d4871d66c8b852428cbfcd273eef76"),
		new("item", "industrial_electrical_power_lighting_0019_folding_meter", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "76c513e42fc4ab2132b929874aed4e90f2a34d2d3dc0614472723e44c93c9771"),
		new("item", "industrial_emergency_rescue_civic_0011_ventilated_helmet", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6d7be50f7607be86081673844ab87df4ca410523802fd89684f094f00b66f3c"),
		new("item", "industrial_emergency_rescue_civic_0015_ventilated_sign", "industrial", ["industrial"], ["item:industrial_emergency_rescue_civic_0001_lined_helmet"], ItemSeederOwnershipPolicy.RequiredRelationship, "57d568e99e7a1c3ef9f50350d6d898c4a5d56c22882c6c5136b32cae915ca79d"),
		new("item", "industrial_food_drink_packaged_0003_stackable_loaf", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "d64ef9376298644b71520772da26a7a3a282c73b6a00a17fb732c7c6a76d4890"),
		new("item", "industrial_food_drink_packaged_0035_wall_mounted_crumbs", "industrial", ["industrial"], ["item:industrial_food_drink_packaged_0001_stackable_ration"], ItemSeederOwnershipPolicy.RequiredRelationship, "3953530a3b7f8533cb74a699124683e1576ce69873f819f95fe84bce42ee1a4c"),
		new("item", "industrial_food_drink_packaged_0041_wall_mounted_pudding", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "2f2264d63c55575305de43521bc43ec007560b5b8c884319433984257e569289"),
		new("item", "industrial_food_drink_packaged_0050_travel_preserve", "industrial", ["industrial"], ["item:industrial_food_drink_packaged_0001_stackable_ration"], ItemSeederOwnershipPolicy.RequiredRelationship, "fef95d220d4b931f04c0ac99848176414f50f304e24f9252fd00e581688b4641"),
		new("item", "industrial_household_furniture_storage_0008_ventilated_chair", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "1370f040e7964c5f6e4b68a7a0ba8f6b1cd0296be4be5acfd675fc66d6e2e3d1"),
		new("item", "industrial_household_furniture_storage_0012_ventilated_shelf", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "0a785cfbd670961fa6335408d8c90b9faf05f4b544dde9e37683658c97d94015"),
		new("item", "industrial_logistics_retail_hospitality_0010_compact_sign", "industrial", ["industrial"], ["item:industrial_logistics_retail_hospitality_0001_compact_waste"], ItemSeederOwnershipPolicy.RequiredRelationship, "3587e0c6cdb6e19a29fa3f06e130b2c5ebb3342d1cfc683a4eca6d8932d27de2"),
		new("item", "industrial_logistics_retail_hospitality_0024_folding_tray", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "6fdab159a6b6c0e7d7893a5fed7052c71f95e5f772f6fb8cea6cb8f8a12e1d3d"),
		new("item", "industrial_medical_mobility_0001_service_waste", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "a53a9f95625c9e49d5044da4abddf1d7278c13db3df3ddd3ac0e23082cd59bd7"),
		new("item", "industrial_medical_mobility_0004_service_crutch", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a4ef68c997bd834d703c1109c3fd09b521926e7b787b0a96c8736cefe54f571"),
		new("item", "industrial_medical_mobility_0005_service_stretcher", "industrial", ["industrial"], ["item:industrial_medical_mobility_0001_service_waste"], ItemSeederOwnershipPolicy.RequiredRelationship, "0663318a1b7dc16eb498447d90247bedabf75e7bdc91d5c541d18b2d6521aa69"),
		new("item", "industrial_medical_mobility_0019_precision_case", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "18971b2e85575962418cbce9e984b36d4634aaf103deeddd9c6cc29e2db8bebb"),
		new("item", "industrial_office_school_mail_payment_0011_utility_notebook", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b5433e134ab67a9e3e8599f8b051668e3d7099d9928400ee8fb2071429515ae"),
		new("item", "industrial_office_school_mail_payment_0034_reinforced_ledger", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "44dbb05dab752f7f360ee97dc5e385f4efb486759f5d6b767f2d2ed9d8490d22"),
		new("item", "industrial_ppe_ballistic_0010_field_coat", "industrial", ["industrial"], ["item:industrial_ppe_ballistic_0001_field_liner"], ItemSeederOwnershipPolicy.RequiredRelationship, "e7eaed876679bb091970338322e848b5e46c889d3eeb39628b85f0892c9a1fb0"),
		new("item", "industrial_ppe_ballistic_0012_countertop_apron", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "61d84c7f5f531f43cbef3cc5fe8d4a341809543c415bea5e9eabbdd12108ebae"),
	];
}
