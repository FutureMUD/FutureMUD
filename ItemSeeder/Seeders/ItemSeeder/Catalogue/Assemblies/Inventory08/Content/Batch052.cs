// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory08Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch052() =>
	[
		new("item", "medieval_tableware_deep_eating_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "636b952907c6a0950944d933ea5374af2d692563ed502942159f13c48b79693f"),
		new("item", "medieval_tableware_drinking_horn", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e0218530145b3562b0657e95f3fc563133a8e25b44a15c6aee14feba36880ca5"),
		new("item", "medieval_tableware_leather_travel_flask", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "db07b58450954fa0e1c745029bc69990d09d6b343b80f05c1ba5fa8d41c71b56"),
		new("item", "medieval_tableware_linen_lined_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fb713c61f78a85128158948644e248db148b2980dc9577d300364264fd30012f"),
		new("item", "medieval_tableware_rimmed_wooden_plate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1906c39a33083a27bf0c090b0d6ba6a252e5de0154b94eae2b49afaef8e31cf6"),
		new("item", "medieval_tableware_serving_platter_earthenware", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "13dc4edfbbb3addb44887b438a5284b25e0482892013274ba0c081d69ee8f57d"),
		new("item", "medieval_tableware_shared_northern_north_sea_smoked_fish_platter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e5d56c6a19dd638a7885a0d076369d476d08721c83e7a182d7d37991df813b9"),
		new("item", "medieval_tableware_shared_south_asian_banana_leaf_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "35596494c1acd756966ea3e2e954767b5c318f2d6f8715bee1ccd46c2610e715"),
		new("item", "medieval_tableware_shared_south_asian_leaf_platter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fd8ecba86d5fc076ab71b911e50961217d67dbde482fc57697c979f49387d8e1"),
		new("item", "medieval_tableware_shared_south_asian_stone_grinding_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "657084d3192960e3200b6be445983f86267e2c733de23ac630ed9f7574c57079"),
		new("item", "medieval_tableware_shaving_basin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f7bb793a01c437b9fc91373159abb36d7ec0113af5874dda2ab02518ab1dfe75"),
		new("item", "medieval_tableware_small_laver_basin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e78087565982ad5f7f607b7e22dc0e3b2a1f4995ee2ffa1219b42141aaca517f"),
		new("item", "medieval_tableware_table_ewer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "716c198e12c1adff001b8c10bbd1a23e51de25d07730ac209dd1aeab7838a8ba"),
		new("item", "medieval_tableware_wooden_mug", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b9004820a01438650ccbb25199a952b693445fc55cd78c597b0c63a4f73070d0"),
		new("item", "medieval_tool_armourers_stake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "55d47a0f1d06b59b8a8a389a2bf1b899a7592efef863df8bf503b559c80fd561"),
		new("item", "medieval_tool_bookbinders_punch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2735b5ff1f98c07ca4caab810492d4bdd6e284f61c24d8a5835209d440eeb572"),
		new("item", "medieval_tool_currying_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e424a8d0c8bb620e75b6e70c22be4db7f8e6f5b601cfb8949b19f6374c47fb06"),
		new("item", "medieval_tool_grindstone", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d672d7ab4ff5fe0967da757d2d27d3100dbf5d9ad2e516eb0521d67e9c9d45f"),
		new("item", "medieval_tool_ointment_spatula", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b16b3b13d0b09f19b9ecdf89607ac9efdab1c63513b6c6d1a4d06f29fb3185a2"),
		new("item", "medieval_tool_potters_rib", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "59fea1b58a013d5b54ea69d3a4b7cdacb3a198e2e0bef5c0cb374cb2df2b531d"),
		new("item", "medieval_tool_surgical_probe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "51c512c5fc205224a57e8a2f4d21dad4fea345f71081d487f43aa2a6d02fde70"),
		new("item", "medieval_tool_threshing_flail", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9accde4cf720cd21f2c7ab97f3761eda88ac2b09197574b2d71d7024904b0a6c"),
		new("item", "medieval_trade_coin_counting_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "528ce5293c8f56010bbdf4c8989812302351cb0acc8c1e1813e63b37bed81a67"),
		new("item", "medieval_trade_leather_waste_sack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1ca6c4785a399d5005550325a194d59f1715f1cc8f9dffccde2cd1cf43d61796"),
		new("item", "medieval_trade_market_scales_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3a80a8e3ce24750648256a19ba1b3e575c64a4ac79d1a7b066b000b5f7cd31a9"),
		new("item", "medieval_trade_tanner_bark_bin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "94544957badebcb23acf9a2015f68c427563d4d55b5e6888059477a5f24b1c27"),
		new("item", "medieval_trade_wool_sorting_sack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9cf7bfa9502cc7507a33834810ff270b877e296ebcc507a14279dee1ced3529c"),
		new("item", "medieval_tucked_work_kirtle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3955c2c40e4c8e8a6a7eabb2105213d561f4ee2520b65b63941b1e833b1806cd"),
		new("item", "medieval_water_mediterranean_courtyard_fountain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0bdffe119d5c3ba5ba587a9d26cd1936e67f0103c49864d474678212afb99f54"),
		new("item", "medieval_water_northern_bogwater_trough", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b85f165cbaca75b8e528a15cf6e3792ef55e90673ad72fc547a3e61d5b547783"),
		new("item", "medieval_water_south_asian_brass_washing_basin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a0699f8856f3298fb8d8b2cf9e92431775482bf7c81f9741a51b0749f3bc0c0f"),
		new("item", "medieval_water_stone_wellhead", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f1df92b6b2a352c150924171343f7fd4d7c5285c5be337da9ec043e43066385d"),
		new("item", "medieval_wool_burnous", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d7655794adc9b09b1df23b5ca37d05394cf16830051e248e550046b080cf74b"),
		new("item", "medieval_writing_account_wax_tablet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "05402ac8b7e95c7a54182c246b7f6497b4dd663e540460f7deeaaf12f0d1b998"),
		new("item", "medieval_writing_blank_paper_seal_tags", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "45a41147a5aa8e28d2cb0f83e061047210e7acbf0ce57ba710a350753908438d"),
		new("item", "medieval_writing_book_press", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "86c476789646717947ec4eb4e4b1ddf352b94d18a38a60cd879f3dc3d519b19f"),
		new("item", "medieval_writing_bronze_stylus", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d68f2cfe7bfd43f10c6082b9b32aa8834bde2ee7cbd5c7cda90a03b56338e736"),
		new("item", "medieval_writing_calligrapher_tool_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb1e8a6f137a4288eab9813a9e27cf3fdc421041eb1b60c79c6d7721f4b023a0"),
		new("item", "medieval_writing_clay_sealable_document", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc70848e8bb5ae71fb6f5364a003d9aa78ee76ed2130299868d6093e80a8d7ec"),
		new("item", "medieval_writing_folded_rag_paper_letter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f2a13d7ac58ce062197ba09e280905e9b397a08169c48f8d7bf9132a13d889f6"),
	];
}
