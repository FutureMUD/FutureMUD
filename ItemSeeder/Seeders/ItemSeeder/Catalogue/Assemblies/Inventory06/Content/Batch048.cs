// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory06Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch048() =>
	[
		new("item", "medieval_east_asian_bronze_cabinet_lock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "299ed85e66404df2c89c46b27836a1f2af60a435e7d943272fbadd149249e190"),
		new("item", "medieval_eastern_christian_hanging_lamp", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "89f55643cc533ab938072aa56c0f67391f2c4b05f5648107a2e2b8e82e31236a"),
		new("item", "medieval_eastern_christian_wall_icon_panel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bff9df4c7d170e4e8a4df67b48bf0f6fd49af0081cf6d4813398194b74544e86"),
		new("item", "medieval_food_byzantine_cheese_honey_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0e28ca33bee40a404b3044c008eca15c380d618ebec2825e26fb8c227977d500"),
		new("item", "medieval_food_dosa_fermenting_batter_crock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bacce42fecd7d41cd3913a29ea2d500fe65d7ee9da51af27576f1be0060eac80"),
		new("item", "medieval_food_galantine_sauce_base", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b5f77542e53ddd9d5f23ad3636ed951d820998e8b00ab9f265ac71cc8ba88e13"),
		new("item", "medieval_food_japanese_sweet_bean_manju", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "556587d17e61b9bc5c5269750d935e972522bb049724e52094386867ba40f67e"),
		new("item", "medieval_food_lenten_fish_coffin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "106a4dce43a33e198b6fae7f2e30aee0e194a8e31c896388dee5b3bae83dd59c"),
		new("item", "medieval_food_smoked_meat_ration", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb304bae78209cf06f3fa0b39849c390dbca6d3c1c4c1353b9e584bc6799467a"),
		new("item", "medieval_food_stockfish_almond_pie", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "986f359e400dcd4fc770dc0e83211e605a3a27c1a08308979a7b578df4260858"),
		new("item", "medieval_food_swahili_date_rice_sweet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "63dcf313a0e0e018aa6522e9f8dfe6ef19255adea14620768bfa4d41fc702b84"),
		new("item", "medieval_food_sweet_fruit_tansy", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9229d876e1bf739e3a6f27377eb2f86f834ff566c910c1813ddcdbcd2e66b67e"),
		new("item", "medieval_food_yuan_knife_cut_noodle_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2035c4af46471283c73d987d24c94d3aa29bbb82377a2c918e6befff66c0370"),
		new("item", "medieval_furniture_account_desk", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ced70774ee19b93d6f7e69b140c031774427c1a9cd28a2effe1045e467dea9a3"),
		new("item", "medieval_furniture_bedside_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4975694421a3c141c32920ff0c016cb9ae800ba4f6bb20d924db2bee7d97e74b"),
		new("item", "medieval_furniture_guardroom_cot", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e258923fa9fe0c1e7672fffc9c65271e43a90d2e8b20cbe023c09c4c818abe9d"),
		new("item", "medieval_furniture_islamicate_merchant_desk", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d616fa229a3f347feb3e2b7edbabc5a34641cbf8b5631aab5988516cff03d863"),
		new("item", "medieval_furniture_ladderback_chair", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d196b2de3661b4690970c6e2f55b766f12fb96cdea9bb21013a80577e20d1053"),
		new("item", "medieval_furniture_leather_travel_bedroll", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "babc847cd6b081ca1b677449ccc367796ecb512055b00709e43ab7b536da2751"),
		new("item", "medieval_furniture_long_hall_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d2f42614c3c57962ac312d418b151a9bb85d4e802a963b3d46d44d52736b45ad"),
		new("item", "medieval_furniture_mediterranean_bench_couch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4c5182fb38ddbe86eeb8280086cd4a8f9b7d8c35d7dbce31ff4f56a3a32b0ac5"),
		new("item", "medieval_furniture_mediterranean_daybed", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3b95011391c624d1b12a56be2eaebd03ebc5985129c8b01c8b3f276986f37a2c"),
		new("item", "medieval_furniture_peddlers_display_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bca4391225030aa8f1e6215daf615489bad0b1b35dd0c889a07f4552b6553fa0"),
		new("item", "medieval_furniture_scribes_desk", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "28f776d239c1cd09ad5fa000ecbdc7fe92a9be4bb2911e7c261bfc941d379afe"),
		new("item", "medieval_glass_bead_necklace", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "103a9f9dbd186074847adfac2768be2ab52d0da16ad5898ce4e7bacd4838d376"),
		new("item", "medieval_heat_clay_charcoal_brazier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "312bdb66c0bac699800ca3fd6337808c5030c5411e78bb429abebe3fb38e67f5"),
		new("item", "medieval_heat_small_charcoal_brazier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d48fe0f0f3e2942ab55bac5aca4559fcecee49548cc4c278e14dd91e3cd45fcb"),
		new("item", "medieval_heat_terracotta_fire_bowl", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a02ffa3afb445bf5dbfb70c207db391261ac3a7374626e941fa2c7dc0dadfbfe"),
		new("item", "medieval_hindu_kaupina", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c73b6cc004d28f5e603e0013c8b4b09c612b6ab439b907ff9dd510a1a55f2963"),
		new("item", "medieval_hindu_ochre_shoulder_cloth", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d868553ca196a3836a7d6ff2d0b5eebf32b39dd9ad455e4aee9d82cebc00c91"),
		new("item", "medieval_hindu_white_uttariya", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "65231dea3b06edfc6df05bbd9bb1f5b34af6d7a1a32df304dfaa2319a7948c77"),
		new("item", "medieval_holy_roman_empire_german_iron_fitted_strong_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "713639cfcac8d3e32cf757255cfb155f04dc3b006e0aa4cf45170f3628fd8a68"),
		new("item", "medieval_iberian_manto", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "343a4985efda2817567d443aca795cd126aaf2cbf70588eedfc686a035024b23"),
		new("item", "medieval_industry_stock_bronze_bar", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "443472c20b34d78b31da66354f64f18a98fc94cd35147ec1c323f43897f24635"),
		new("item", "medieval_industry_stock_canvas_bolt", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c51b0335222d88d43d9b1e3bb8c24140f6d9b7e64ff3c0e936f96626066d6a8"),
		new("item", "medieval_industry_stock_glue_cake", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d17ddf31872eda7a9db7f17210f2ffe6d51d9e5671672909f3bc0e981fa93105"),
		new("item", "medieval_islamic_brass_hanging_lamp", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc6d8e1fef2537d070918615f88981f5018a41411fae212b0c9c383a50bbe6af"),
		new("item", "medieval_islamic_water_storage_jar", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6b9ec7ab1a9a87800a0346570af6c8c08fcf3ebb75e5307174c3c5db26c3ed59"),
		new("item", "medieval_japanese_hitatare", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb9f99c5f9e56041cd4dbe47a56cc6256f4deaff6e192c6b758a8e8740a5eabe"),
		new("item", "medieval_jewellery_brooch_horn_cloak_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ff8a1f8baf1d4e98117cf989253bd55810f237e4aabfdb755be502d86417385c"),
	];
}
