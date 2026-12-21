// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch036() =>
	[
		new("item", "earlymodern_ming_military_brimmed_hat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b3de5e54b7c51a4270484fddab11631f01adaa65cf5b116ef5cb7e90451a3f70"),
		new("item", "earlymodern_ming_naval_officer_overrobe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "411e9a45d2cd45b44c03b4a1353df12f93d0ada4fa1398e1a4c8b03aa69c69d3"),
		new("item", "earlymodern_mughal_noble_male_court_garment", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6c813fa391636c0ecb80cca5971427cfa79e5e4375035e2fa00f4125976f2ad5"),
		new("item", "earlymodern_noble_jewellery_hair_ornament", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "84b363ec4082e766d7fda08b424d4996d8aff8317f11850b3930ccb61c8f33e1"),
		new("item", "earlymodern_noble_jewellery_pearl_necklace", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "18a046fbd569c8c568a5e9b99fd8db9e3d012dcb03094a842806f8402ed01afa"),
		new("item", "earlymodern_noble_shared_fine_leather_sandals", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9f3398a325c1eb584ed48754b128b326ba8aa4fed4088a45522340a5d8318ce4"),
		new("item", "earlymodern_northamerican_noble_male_travel_outerwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec2f493a91c5daf5066ec84380a70584d9a5bb6a68cb658285b785fc565393e9"),
		new("item", "earlymodern_ottoman_military_artillery_felt_cap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f84d2671ba4c8b6d2f42a4c29f5ee384fcead7118d35d3d7555b13dce6c0496"),
		new("item", "earlymodern_ottoman_naval_officer_command_kaftan", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "23631692f17e58164abeb22ef9510f4e2d03b3358fc780b6ceddcdcd7ec5756f"),
		new("item", "earlymodern_ottoman_noble_male_court_garment", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f50630e2c989b6f2a4bea36ca447752e767e2e0baa1fd9cf65f7843650f66bbf"),
		new("item", "earlymodern_persianate_military_flared_cavalry_coat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2421ea8e007ab9f57d5b293ef2e788ee04ccfafe7878bacdb78a8574e6a4816a"),
		new("item", "earlymodern_persianate_noble_female_formal_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "223cab7f25f8592e73b38f7a6e01905659f65a1da9bf35415c44c5ba42e68883"),
		new("item", "earlymodern_persianate_noble_female_travel_outerwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ce0d38f8cece1160b127dd461035ef908d986dae7f6aa48bc8589913c9969957"),
		new("item", "earlymodern_qing_clothing_short_riding_jacket", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e57f54ac616d36152f6bb1c23602024092974896210fd88e7123199319ad7fa"),
		new("item", "earlymodern_religious_ethiopian_priest_turban", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3cf3ef0f0a976acaadfb8a14d71c0cf7fce65ebf6daf9d727fd9c913628d365d"),
		new("item", "earlymodern_religious_iberian_confraternity_robe", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "59495e7470b5c220790fe53d80f54dd86c4cb8c731abb9d58f7af66adf6d4e5f"),
		new("item", "earlymodern_religious_reformed_clerical_ruff", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0fc8562683763c874b0d74c9408984f5c8a805dbd5905098129d4f7c731dbf87"),
		new("item", "earlymodern_russian_noble_jewellery", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b38e796100ff2997ae3d70b200ca86932e665f5a3c36493806a26e81fd9f3011"),
		new("item", "earlymodern_russian_noble_male_formal_mantle", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "79cda0f1633612ee1cc9c7ad99b7c0a1b044ae842cc18aa46b1ea82991e9f762"),
		new("item", "earlymodern_russian_noble_regalia", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d82090ba35b0abc8ba21b757e9122c00399fc0be01cf2d3dcd384dad6d59e44e"),
		new("item", "earlymodern_ryukyu_clothing_tied_headcloth", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "be54d18f83bcb32761c4a89291b3f0e8311d26c860456ae3a42624e0319c9990"),
		new("item", "earlymodern_ryukyu_clothing_woven_fibre_sandals", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "27cdfe2c2514e8552e709b401382b5f9b09f8208e866b3791f1be1da3dbc9b6d"),
		new("item", "earlymodern_ryukyu_noble_male_travel_outerwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0377afab5529d39769531856c4af27f5aea4b3e44a0f14659debad6e0a03a2cb"),
		new("item", "earlymodern_sahel_noble_male_travel_outerwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e4da8b7b585589d65786239096f19c3a829fd592887dc1e19b932138442d5049"),
		new("item", "earlymodern_science_insect_case", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed1b268a033c8db7047c41e3e8dbc3599576776600d1500b8498c404d2c79b32"),
		new("item", "earlymodern_seasia_clothing_light_shoulder_cloth", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e10727b0ad85f21b1e1bb9b97556b02af45042e55f7b7ebecff3d28eb48486e3"),
		new("item", "earlymodern_southindian_military_folded_command_turban", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6b176276c1259115f6088d2dfc4b499cb7e885bc06e9c6bbfab948b3b71a13fa"),
		new("item", "earlymodern_southindian_military_short_jacket", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2314b684a4fb1b05d3cb3438847e4766ad90eb967965367119b679a0bf4f9cce"),
		new("item", "earlymodern_southindian_noble_female_court_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4dc1f2d088e022c7387d209daf60574d5abd741ca0cc6bfb550d59f427c4b116"),
		new("item", "earlymodern_westafrican_noble_male_travel_outerwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cf9599bc22ff3b9bb86eb58b7815a774aaf305f429bc856040dec945f4bd052c"),
		new("item", "earlymodern_westcentralafrica_military_long_tradecloth_coat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "98625132f7029cd8abf14e21ff02ea332f866afb02fd86e12180c84c4bd08b74"),
		new("item", "earlymodern_western_clothing_linen_neckcloth", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "04f059f8beaf0ac8dca3b748cffdc689b35b35897de3b4557e98a4a50fbdda1a"),
		new("item", "earlymodern_western_naval_officer_dress_coat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f1b415f44bef4a01871971572a0ff812f0555d238131fe2550db8b96ed7213ed"),
		new("item", "earlymodern_writing_atlas", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "59c7d02b3ce740fa837f25eab1d5e289548cd3b0475e83b12a59d6717aacb5a4"),
		new("item", "earlymodern_writing_ship_log", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "ddccdd4667aaf7cd7f2460f7c817389388f2b4daa502ee0f09cf6a5677a92ffa"),
		new("item", "historic_drop_spindle", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fd9e9c0fb174a317c9e0135d0d9feb156acf6470015bb8f99ccf08f3405de6dd"),
		new("item", "historic_lit_updraft_kiln", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], ["item:historic_updraft_kiln"], ItemSeederOwnershipPolicy.RequiredRelationship, "e9e354aae76656e2ca73582e3315ad6670763a44871eb546707c3b3357eb3837"),
		new("item", "industrial_agriculture_forestry_fishing_0010_field_yoke", "industrial", ["industrial"], ["item:industrial_agriculture_forestry_fishing_0001_field_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "2b3295182ae8ff916fbcb09ce33e3ad64af9f433c877d8feb3ec496534550d17"),
		new("item", "industrial_automation_access_control_0005_precision_alarm", "industrial", ["industrial"], ["item:industrial_automation_access_control_0001_precision_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "8e36eca0793ee183bfbe400d3519a11c197807ab43f024752aac2defdb8e95eb"),
		new("item", "industrial_clothing_footwear_uniforms_0010_plain_scarf", "industrial", ["industrial"], ["item:industrial_clothing_footwear_uniforms_0001_plain_rag"], ItemSeederOwnershipPolicy.RequiredRelationship, "ad16ede16c7d6071a4e3e0a24da1959dfa51b9d7d4401ddf0bb93852b8d6c01f"),
	];
}
