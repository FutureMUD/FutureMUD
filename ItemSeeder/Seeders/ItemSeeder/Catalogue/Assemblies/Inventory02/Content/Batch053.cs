// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory02Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch053() =>
	[
		new("item", "medieval_tableware_glass_goblet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ea4a13309fc9314196797ab40855fbd7f9b57855a11603f90fbf50b38382810"),
		new("item", "medieval_tableware_large_hall_platter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ca7d7948497829a19a9446f31ef9d91ea2229789467b42f55c39f22b732e3ba"),
		new("item", "medieval_tableware_paired_table_cruet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "175ed02dc1b973b2b11c02044fafd7daa639ec86947e1a0777f60000b818a0cc"),
		new("item", "medieval_tableware_round_wooden_plate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f90f3db00dd54ae7fa6a485a1a166034cb07c835d877e8b2b2091c04402fac81"),
		new("item", "medieval_tableware_sealed_water_urn", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed757371c8e22caab1bff7ee9d9fc149340df993205f6e33c46fc7eac41e86da"),
		new("item", "medieval_tableware_serving_platter_stoneware", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "03a103e209912763f88a3031fcb3d2b126405b8eab47f35a1c01f4e83b5c624c"),
		new("item", "medieval_tableware_shared_south_asian_water_pot", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f1e87ee0b3d13daa466e07cf67d241ef97ede34471ca55df734f718cf6d1b637"),
		new("item", "medieval_tableware_shared_steppe_and_caravan_camp_drinking_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "987b036eec3fb7432db03d7b809b48f250f58de4e9e60c57b981a8312cf3be97"),
		new("item", "medieval_tableware_shared_steppe_and_caravan_wooden_saddle_cup", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2dab4073629aa3f57939f42239892560c6a7ebe83b99dc4ad3bf9f4f8ccf3975"),
		new("item", "medieval_tableware_silvered_goblet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "654776fe00810956fbf83098f5939971516518a200d33d9ba2a289aedde4bbd2"),
		new("item", "medieval_tableware_small_nut_dish", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a046f1fab9b98c806380de6f96c0960cc108a5613f8e7e8d62c5a41ab7c21a58"),
		new("item", "medieval_tableware_stoneware_washing_basin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7660cb8bb7b0b85616cd1c46d5f77afa8ae72d278dff3672a1f72d56221b1d00"),
		new("item", "medieval_tableware_wood_hooped_water_bucket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ecbfa543c593c6a7ecbb6614f8aadde73317b654c3dfcb5b300a9b9c2c42500"),
		new("item", "medieval_tool_crucible", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "711bb5d04d0a2f7628c02741725d56c297d1ad76971578f175b5818f8e771bdf"),
		new("item", "medieval_tool_mortar_and_pestle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a93c64c58965eeb6666fdfdbd3fd5d84a178da67b16ff602a174ee78a7e1626f"),
		new("item", "medieval_tool_point_chisel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b668bad4e43d698fdf295f1db08d2ed47245b65cabf2182cae5f79df1200c748"),
		new("item", "medieval_tool_rag_sorting_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b9f251a1d9895b9a526e63e92e33a960b6d3fcc0e405cb2a02d00cb56a463c4"),
		new("item", "medieval_tool_smithing_punch_set", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d846b0e24cd6422668b85fc741ff6fad80ad767b9c3c831b7a3cf1ac3ef2ba1a"),
		new("item", "medieval_tool_splitting_axe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "df220f75043573ca0502ef63bf94d7671a515c3148cf74bac5db25682b73f02f"),
		new("item", "medieval_trade_hemp_scrap_sack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c9766b72b90e2cff449cdc1e3e42b4f122bc849be14ee0445bc4b617208a2a9e"),
		new("item", "medieval_trade_merchant_counting_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0152f3e6d736a5a414e0a7dd23524d6f1f10a3baecfa7a502c8cd2a006c84de6"),
		new("item", "medieval_trade_slatted_pine_produce_crate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c23eabb62903f237e61ccc33fee3133843cd474284336c0442d3264f5b2e5242"),
		new("item", "medieval_trade_stoneware_lidded_jar", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ea0848397dd509d5b93aa06ae7a1a3e4b12fc95a30a08531452032adea1908d6"),
		new("item", "medieval_trade_terracotta_grain_jar", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d269160cfec32ad4b6994d921732b516e018d57c0055b0691706ba9101acacb3"),
		new("item", "medieval_trade_waxed_trade_barrel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "26938fbe33c70c5a96613d8e7d80dfc61261c7a7d271dd0607c2a3e98d5a4d30"),
		new("item", "medieval_tucked_wool_work_gown", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "320fbed55877151f2a1342970fe071ea428d076af37dfe596fb4eb878c2eafaa"),
		new("item", "medieval_water_east_asian_stone_garden_basin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "821e1a0931e18314c4a2c460d3d89f94f2a9b26f0a7dcf6f5f400b71aa2fdc53"),
		new("item", "medieval_water_iron_well_pump", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0df882a53d1b7a6ba8adff91e17f0f05475a7b9fc596b4855666c5fdf35443f8"),
		new("item", "medieval_water_mediterranean_terracotta_cistern", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9164239b54c68834ef9570137df8146930f98262d6fe34114f17851ef15744fd"),
		new("item", "medieval_water_public_stone_cistern", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b35c4f483485afce903a5a03b3fd82c45fa381193c9ae2f974d88006dbfffb05"),
		new("item", "medieval_water_refilling_oak_tub", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "26c91b517bef8ed01487581d6090284656614e89868ddddd3eb2b7d3e5306393"),
		new("item", "medieval_water_south_asian_stepwell_draw_basin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "10b8e3ddd362e755cf9a735416325c78d24b7654f367c6bc79393f93507e77ca"),
		new("item", "medieval_weavers_cotton_shouldercloth", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c811bbdd7351de272886565ccda496e992ed6b8fa00a4c30645a9c567314d9b"),
		new("item", "medieval_wool_jubba", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1ccd780c3189b0be8d5667980c84ca7aa6a20204b9ca486179daa3ace03a7159"),
		new("item", "medieval_workshop_bake_oven", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "15a040261453807c9fdd484cb5ce5595512180cb5aaa03a5ebdcbd4a9acc4978"),
		new("item", "medieval_workshop_lit_smelting_furnace", "medieval", ["medieval"], ["item:medieval_workshop_smelting_furnace"], ItemSeederOwnershipPolicy.RequiredRelationship, "049c8fb2be6d676293573fd87dbe65d3f522e33b879a7b7063752b5ac3925672"),
		new("item", "medieval_writing_bamboo_practice_panel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f738f28e9f587e18c06fd1c3ae952ecb1f7bae1d908d6138834850fa8b26f081"),
		new("item", "medieval_writing_bamboo_scroll_tube", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ba06e2063ffeb77eedf52ecdb2fcbb69463268890c4971e1463c64b5f21c4a6c"),
		new("item", "medieval_writing_blank_parchment_charter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b48f81857208dd97052d0b108ad303badb08b082f0418d567d95616f5f7a189"),
		new("item", "medieval_writing_cedar_book_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d4d1d0cba32864bbc4ab5ec1531002c6fdb4a02fb4b8a4f5708ebe0bd00b56be"),
	];
}
