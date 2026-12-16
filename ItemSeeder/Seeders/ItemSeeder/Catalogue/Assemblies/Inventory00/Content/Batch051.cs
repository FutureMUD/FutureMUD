// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory00Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch051() =>
	[
		new("item", "medieval_tableware_large_ale_stein", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f72b0559f60d7245ba7cd86b1a8b5bbc6e63de8d80108a912971742c3b53c37d"),
		new("item", "medieval_tableware_narrow_neck_oil_jar", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "35cc60430a810c2ada31139845db972638a9ade8bbed312b0353af00892d3d15"),
		new("item", "medieval_tableware_oil_cruet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "54cbc827719bdbe4018f7ae5d8208996182ce91065eeeb0fa1690e048bcb6522"),
		new("item", "medieval_tableware_relish_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a1f9f23a257833cd9b88f394255d244d1d7ff2100c21d0184d4c24c90ae11fb"),
		new("item", "medieval_tableware_rush_bottomed_service_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6ab7502f61f97a7fc09ecd1d058ec81568a2482a74fa5e80d77dd45c51eb542f"),
		new("item", "medieval_tableware_shared_islamicate_urban_glazed_sherbet_cup", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c4ca0f470f6efb70b616992da2a530f863bdd1037c3d2b971b52a8e840cd49f"),
		new("item", "medieval_tableware_shared_steppe_and_caravan_leather_kumis_flask", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f53f6a1c59db1d0ee16850f1418739859891dc2c3997b68470ff35954e5f0eee"),
		new("item", "medieval_tableware_shared_steppe_and_caravan_small_fermenting_skin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9257387bdbb3fe6789a39c82b256d6e13114e57862c0647f56d59e8e782824b0"),
		new("item", "medieval_tableware_shared_steppe_and_caravan_travel_meat_board", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "05632b12ac84d9e7411b3959d320a75b7c6f6cc196112142691c2ffe3e491d93"),
		new("item", "medieval_tableware_wooden_ale_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b148ae266d077532a6b5b110ecee6a40f7671168abd419fb0f292009c03f36b"),
		new("item", "medieval_tool_charcoal_rake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0acb27ec052012387a85d1b45ca88a87ae2eb2ef272f1f6a77d9efe232381654"),
		new("item", "medieval_tool_crossguard_fixture", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "80d65d4f93fbaedbf1a2e8b982acab911b8c0481f4131328bc71dbf3e9ef3833"),
		new("item", "medieval_tool_cupping_vessel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "394b35af911dddc5957b516802c5c6d0ff87d6d0711a24d4977cb1b445822716"),
		new("item", "medieval_tool_fullers_mallet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c0d22d65b97129b3117c12462c0ee85fee95ed8ae6ec8cff553a3cd237ca7a6"),
		new("item", "medieval_tool_hand_saw", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1d1403058ef20f2d06a7476737f1775bd9028f741831aa1038184a4d7f6e5f4f"),
		new("item", "medieval_tool_hoop_driver", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e610f6637786cbeb81697fc0e232cb157de585ac82472c6a9f45184f0091611"),
		new("item", "medieval_tool_impression_spoon", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5657a7de2b63d3c78772285526ab0e05505a8edfaaa39b18b5c56524af83dbb0"),
		new("item", "medieval_tool_niddy_noddy", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ba9599696b980e4f386aa36a3c069c0b5e15ab4f0abc13a61a34a5595ad3568"),
		new("item", "medieval_town_leine", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8e003664009d9cc8c2443d3b268a87e308d5963c65a8e000cc80acf671b6069f"),
		new("item", "medieval_trade_ash_fruit_crate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b0c96ada94cc5818ac8501e1b2821fc20120b0bea7c361d567f2f8f006fa239"),
		new("item", "medieval_trade_bowyer_sinew_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "04d0d00b45bac1d97b557d476fd939c82b6a2189e6ae26daeb827bb00726729f"),
		new("item", "medieval_trade_elm_sealed_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "12adc432e6e7c5acf316b93f9767e7e8ded114ecd669dc2cfe0342b104918b69"),
		new("item", "medieval_trade_glassware_packing_crate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ade1ce542337fe04726afd01bde6008dfec1d458b5868ca5fb9ebf1dbd90d33"),
		new("item", "medieval_trade_jute_meal_sack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6ff28471e1f8fc510b2e091123c08764b4b694ed558ce381df9d33b0bef1f92"),
		new("item", "medieval_trade_medicine_trade_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1744815681067307a6379aa7ff2bbfc42fd20e28569c37683a44a3052b709107"),
		new("item", "medieval_trade_oak_ore_sample_bin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a35b2ada58aa0b0a4a99b3c62252cd9cea326e1500de8cb76e954f1315d903dc"),
		new("item", "medieval_trade_pine_flour_bin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d56437c36b5e95a8d62b34ec950c2a0551ca1d0d0c74ca2072876b635dbdf8e1"),
		new("item", "medieval_trade_pottery_packing_crate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "60dee9a1422bf11f04591343494ca265a3b12b99b58aeb1e81f53c1fe6ae8ac5"),
		new("item", "medieval_trade_pottery_shard_barrel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "484d9a1f6a051f7062c6e0497cb888b4a5095ea008050f8cee21e22ae6bd3ac0"),
		new("item", "medieval_trade_wagon_cargo_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae2b8aee19666544fa0ed5a6783a8bc196f3caf7d4dce675c6ac8a85e813f632"),
		new("item", "medieval_water_lake_draw_basin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ad1b3129866bd252a7624975ab6281e5bcab7203ba7aca4ca13a8182fa0fe245"),
		new("item", "medieval_wool_hood", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "55333185bfc5c96bb4abad38ce6372563cf6789dd7579f36f922fbf0a62c6ce5"),
		new("item", "medieval_wool_leg_ties", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0908599aa973d6a8f725950afc4367b7140733e0b763639faf04d9af92a073ac"),
		new("item", "medieval_wool_leg_wraps", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2304a0c8ec921b91aca574f400dc00185e009d0a200ac1a5b1a1876c13f744f0"),
		new("item", "medieval_writing_account_table_board", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "73846e8524d1c3eab38129460b6d0e603828ab42bfeffb4e66a3c48f1251bbf8"),
		new("item", "medieval_writing_bamboo_printing_board", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ba0e990d077f398570be49c29a83d2a51918f6fef30a2edd060b9e47973bb7a7"),
		new("item", "medieval_writing_bamboo_slip", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a84789fc805d1ea480835c13b15682501a3e1b00848d8f8701696819e41f7cf9"),
		new("item", "medieval_writing_blank_woodblock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c165cdd5966cd46dbf95a0a58f6796e28fdd6f1b0440a4360f7b91f99757edec"),
		new("item", "medieval_writing_block_rubbing_pad", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7e2ecd15d4305d3bb67c3299fdf0d15682e1a7ba92d8a50a2431952e2570c1c4"),
		new("item", "medieval_writing_broad_reed_pen", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c7b4cf4c7c6cb9d39f1c12277d875709faf18dd5c735a9d546f964371a4d095"),
	];
}
