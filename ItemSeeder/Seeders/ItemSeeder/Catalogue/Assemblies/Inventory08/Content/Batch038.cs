// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory08Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch038() =>
	[
		new("item", "industrial_ppe_ballistic_0028_wall_mounted_visor", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "08201e27029143afe902262c67b427422a63d68b0b4b7213c54772d41748967e"),
		new("item", "industrial_ppe_ballistic_0029_wall_mounted_vest", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4be8cf5009074c83f5ca50af69841a3ea204d14ca8814dd066c520def90e7f1"),
		new("item", "industrial_printed_media_signage_0005_economy_chart", "industrial", ["industrial"], ["item:industrial_printed_media_signage_0001_economy_manual"], ItemSeederOwnershipPolicy.RequiredRelationship, "7dbe48ad2682f38adabcc0d7aedf4cace6c4ab75775b75a474af76707e75f44b"),
		new("item", "industrial_raw_materials_chemicals_waste_0006_stackable_powder", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "193e2e5ed5bf0e3396379cdfdcfc935c353ed3b7cbb49f02cfe9835083ed72e1"),
		new("item", "industrial_science_education_0018_field_pointer", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "3f2c53b077da16a4a9f2eb90ba467b53efe1c96156bece7ea02a7fff34dbf14d"),
		new("item", "industrial_science_education_0021_countertop_waste", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "b5d41a3ad74f239341e466a6042f6ae07f314090ef3bfc5d9145017ba240c59a"),
		new("item", "industrial_sports_recreation_music_0002_compact_flute", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a18c16766ace487e00b2c08df858d639b67dcf558fdc221c1b4c9e1c9e45e5b"),
		new("item", "industrial_telecom_media_photography_0002_compact_telephone", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d30da89815007e266ceb5531288eb439693e8b80acdf880f7215382e10ddfae"),
		new("item", "industrial_telecom_media_photography_0028_folding_projector", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "68702e11f524df80b542b87d01902e1cb571dee7d39c66925e025a7809566681"),
		new("item", "industrial_tools_repair_machinery_0029_stackable_anvil", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "acffbe4d9a67e204997835af8ea110e88ff3582841263a9552a47c6207963ff1"),
		new("item", "industrial_tools_repair_machinery_0032_field_hammer", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "1eaa5479f9756bbee9af29cf9ff9ee70d0f439412627e5ff1515d7d27f39fd0e"),
		new("item", "industrial_transport_support_spares_0013_compact_axle", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a0e09c80a64afe206692734512ea70d3fe0c759a18d087aa09117d5558feccf"),
		new("item", "industrial_transport_support_spares_0028_heavy_duty_jack", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "88736f03235221d49c72a72b16e065df857e681cb4443fee78d519e7b6ce1796"),
		new("item", "industrial_transport_support_spares_0032_folding_wheel", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "f61edd97e096be10d4a1899924dd3d44ad9f66ad1882eee8088324e8a2492f1c"),
		new("item", "industrial_transport_support_spares_0038_folding_jack", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "d21640d77496de85937568f8f7b7c5498471a9bfb09f4b7720d48836f434f300"),
		new("item", "industrial_transport_support_spares_0040_folding_tyre", "industrial", ["industrial"], ["item:industrial_transport_support_spares_0001_reinforced_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "fb1b05c7d26df4d798ce509cbc4293a0d6616817fae864c983df83815a2a6401"),
		new("item", "industrial_weapons_police_military_0006_institutional_magazine", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "e591fc5a7705fe483fd3b9634a2bf241ce224ee94632d41628e5635b52b04d35"),
		new("item", "industrial_weapons_police_military_0024_service_scabbard", "industrial", ["industrial"], [], ItemSeederOwnershipPolicy.StockAggregate, "1e4e0ae819e73c224544c9252ff4b6f1ae8ec3a99bb8ba64349871bc0450535a"),
		new("item", "industrialised_agriculture_forestry_fishing_0009_plain_basket", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "5245ba8fbee0e9f6e878c7d18a8402123d05f2652a831c6825971ea43cb4a48c"),
		new("item", "industrialised_agriculture_forestry_fishing_0020_reinforced_yoke", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_agriculture_forestry_fishing_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "a063461fdf2e9e429347b15e0a5dd88c5ed330455a13ac14ec9887d20244e99e"),
		new("item", "industrialised_agriculture_forestry_fishing_0025_compact_spade", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_agriculture_forestry_fishing_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "bc087c2ef5127da0f28ecd8a31f6540011dffb67088b4dad335b9275c9c4cd30"),
		new("item", "industrialised_agriculture_forestry_fishing_0034_heavy_duty_fork", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "aaf70fa225d9808e2fbb9693d39e0b91fdf9459e815c2c40fdce71771d176e74"),
		new("item", "industrialised_agriculture_forestry_fishing_0036_heavy_duty_shears", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "e048085dbb2556977ad404f8b45f2cffc4307fa1764afbdb9730aeac6e1965bf"),
		new("item", "industrialised_agriculture_forestry_fishing_0044_folding_fork", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b6deb21d2c4d497c2cb99141948b5993d8ccfea17d37fee6735a7735b0f0f8e"),
		new("item", "industrialised_agriculture_forestry_fishing_0079_institutional_basket", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "225cba62cd3108b6cc709d5df52463e6ab1cfee91aaed1dea954f5b2d4b526ed"),
		new("item", "industrialised_agriculture_forestry_fishing_0107_precision_net", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d2766e0ae6adce7738308836714d55938724a726f96a49c9e9710203194b305"),
		new("item", "industrialised_agriculture_forestry_fishing_0120_economy_yoke", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_agriculture_forestry_fishing_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "25b40a4a6e85eabc59dc8419f42624a529e760f72a9816a61a647b17d7a0c197"),
		new("item", "industrialised_agriculture_forestry_fishing_0122_lined_hoe", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "c5837cbde2627aa8c560e0600aec1c9e353ba1e2b0bbbf3f11d7854720dd2eaa"),
		new("item", "industrialised_agriculture_forestry_fishing_0127_lined_net", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "db5cb6edfb494956123d3fe2452bdb705b289127e2179578950ce6b00525399e"),
		new("item", "industrialised_agriculture_forestry_fishing_0147_stackable_net", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "b871b88f9c1a848ceee9d79fe636249e6da574cd9e661b130a65506a6d615dfc"),
		new("item", "industrialised_automation_access_control_0016_reinforced_sensor", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "34ea172fc352583df2ab11ba40a03123bed667b6e90f8d42e3ac19e6f412e9fc"),
		new("item", "industrialised_automation_access_control_0028_compact_indicator", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "aaf5236b7384f4db5e18cd080f23659cfb2dbbe851d8f465e4ada816d2668b18"),
		new("item", "industrialised_automation_access_control_0037_heavy_duty_latch", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "305c79989ba02dfc9d85533d1f9fbcfd8e3a4f335acbecc6ff5e49d4cfd6b993"),
		new("item", "industrialised_automation_access_control_0042_folding_keycard", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "43c6ed8500f3e2a2f270d65af4d1d0e5371e6b7b38065c611c03ad14cff6f612"),
		new("item", "industrialised_automation_access_control_0051_portable_scrap", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "f1aff6960891f298801367588e7c21c722599feec0b0fd8f27edfcfddee51e29"),
		new("item", "industrialised_automation_access_control_0056_portable_sensor", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "b603ac5774a22a8592a0ff3477636db1f68210061ae7642766e123726f5f7ed0"),
		new("item", "industrialised_cleaning_personal_care_0017_reinforced_broom", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb9099d6d1ef233c92fcea88e1fe4ff624f256bb072afe90cdefd8071dca5814"),
		new("item", "industrialised_cleaning_personal_care_0049_folding_bucket", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "241fdfbf92a92705c354f1ac4beff968612ff1bcecf2090d4a97a89f0f8e45e3"),
		new("item", "industrialised_cleaning_personal_care_0084_weatherproof_razor", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "65d9b3019ea7bb69086bf9c6c6d152d618d7ab563297dc6d712883d02cf408e5"),
		new("item", "industrialised_cleaning_personal_care_0112_economy_brush", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "1c70e2687dd246478cc51349e58d87d2a61e22a47d88e052aa20cf7dbdff81fb"),
	];
}
