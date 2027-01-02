// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory15Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch052() =>
	[
		new("item", "medieval_song_work_shan_jacket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5c6d50d5398a362538b52bfcf4328ca53f0fd58e629d3cb297e391f1b41af12b"),
		new("item", "medieval_south_indian_chola_sandalwood_jewel_cabinet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ebd8de9ecea925b221c1ea6800e43c851cf23dcacf1003054a5622c677a2e9f"),
		new("item", "medieval_sufi_wool_sash", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eff3555cfcb80cb893875242ea9d3e20737350220ab24523621bacbbdd012d0e"),
		new("item", "medieval_tableware_beech_trencher", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6ceb5ce14c11e5a20a86b40423bbaa0e362c0c507084391caf5641a15ec6290d"),
		new("item", "medieval_tableware_brass_ewer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5916aa7c08eea5c6c589290350173957acae25d02a0683edcddea803097aa733"),
		new("item", "medieval_tableware_bread_platter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "46e6d735fe0a69437d5388917e2319fb02ad398ac925a1098bcc7dd5e013739f"),
		new("item", "medieval_tableware_ceramic_painted_plate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "522e6ca0d28145357ab90730d6a83ee2848d7b2d9d54a1b8501d5ea8e1c602a6"),
		new("item", "medieval_tableware_fish_platter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d1e58e63e1a9f7b71fae0db65394a1d6482bda62635c0280049ca923c377456"),
		new("item", "medieval_tableware_leather_jack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "80881498a320dde317ab51501740250146d7e987ff80d2d01a8bb00bfe5f6f7d"),
		new("item", "medieval_tableware_mounted_drinking_horn", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb184ce248bf69cfae580b0165e3ee385f339130b99d240b9309310c3f8fee45"),
		new("item", "medieval_tableware_pewter_tankard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "747b4c629c37e6da12f36bdd115b047cccc7f09edd6f032c490c4c06d6856b40"),
		new("item", "medieval_tableware_pottage_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3803a083e1fc1385bcb66e849d75ac3b14f07f7e7d8ba9796734ae2bcd293f91"),
		new("item", "medieval_tableware_shared_south_asian_curry_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4dfab6d5df9920487428a55b0df2586b4f7052905cff0255c84c814a620b0225"),
		new("item", "medieval_tableware_water_pitcher", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b06c55d0bcba73583c8bfbc0a4adb434c2381915c2ab0a468e448ffb158ceab"),
		new("item", "medieval_tableware_whiskey_sized_spirit_cup", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "890923808845093106facb374ac3a0b98aa8cc884aa038a294a090290f54bf87"),
		new("item", "medieval_thick_cotton_shawl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9fb8ad3cb9ae176141f369092a9b1b7dbde2c41f50904677ace83d88c6fe105e"),
		new("item", "medieval_tool_cautery_iron", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "af03db24b070a5b4e563a2320e8f9ca5e84f5be30387eda37dceca1386e27578"),
		new("item", "medieval_tool_coopers_adze", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a36253a0c973cc8a2e9cae4bd44f7ae7d35ee68cc83bacc9c16cea2a64a236b7"),
		new("item", "medieval_tool_drill_bow", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d35652d8e900ede0b160aa89f339f6d232a373ea0c6a53c24d304c65b563588e"),
		new("item", "medieval_tool_jewellers_anvil", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "272b8f384776c4538081a2809fdd3d91efdf63332f9ecfe7f8dbab59e6fd9fb3"),
		new("item", "medieval_tool_lapidary_saw", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "18d260ec2e81d797d6c4412b9c740cd48a6f7acf1a74c56ef0df4062fb106487"),
		new("item", "medieval_tool_parchment_pumice", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "99719a6a1b7f03b92eb6a74c0a856ac220e2b01c067f57095174b1fee8c658b0"),
		new("item", "medieval_tool_parchment_stretching_frame", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e3e1f3c7fbf107552a3535ed0ab3540913285cb5209a4800a04b9b3e796b3154"),
		new("item", "medieval_tool_saddlers_clamp", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ead4af6aa1162982f8208964152d9e46948d328707fae84e1b1237da4392baf"),
		new("item", "medieval_tool_scutching_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1363da4e7c99d98b93f248fed3d0255b1067e07d5748e97a4f79efa7ab0db5e1"),
		new("item", "medieval_tool_slag_hammer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5453290c60a8169614b64f03887e17c778244722606a04c46029491dd53e013c"),
		new("item", "medieval_tool_tenter_frame", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ef633c6aa8cd542c219fc7181755bbad74de101fade934d218000c3b05626ce6"),
		new("item", "medieval_trade_biscuit_barrel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe6fa17e055df248e817085bd8d77c375a2321a66979822bb594659a921d51a7"),
		new("item", "medieval_trade_canvas_flour_sack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e1fe6fd3e654c5b2d4932a7bf8440308bcb86d7e282cdb33320de50a23a3d7ef"),
		new("item", "medieval_trade_metalworker_filings_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "751b5dd6854a763317f62c4deded5e59847083e39bce10315c4a988c46f47502"),
		new("item", "medieval_trade_nested_spice_boxes", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bed2b647eada825b8495fdedfb7b40772eb918b832524abd0e8c5805d8785fc"),
		new("item", "medieval_trade_porcelain_tea_canister", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aafd2a03173383642f3f8778a1c5b3d535bf7e6bc67a97140a82c99e8e2ad371"),
		new("item", "medieval_trade_rope_maker_hemp_crate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e5deec239ecabb1ab751975583ec98c2c198faccf4488c4a41639237ae7019c5"),
		new("item", "medieval_trade_salted_meat_cask", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "77fd2cc44debcfe96fcb4acfc9f6a0f781a72ea82aa5bbac46a1bdd6fab0e3f6"),
		new("item", "medieval_trade_small_pine_packing_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b729f5a7a4dd4aed75da4a606c020ec1043f0f55934694ab824cc063ffea738"),
		new("item", "medieval_trade_wooden_powder_tub", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0bf5e97a74154c52fb603a16149497d027add43ba73e53d1d2e84a4b8676bee9"),
		new("item", "medieval_water_earthenware_laver_basin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "07ec2099b35400f3c5fd3c3fffaac003e683740f6ec6577982537d973c32ab89"),
		new("item", "medieval_water_steppe_caravan_cistern_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c6afc7428a47b1d6de0266488a6adbef64f0738f9c40117199f96aa9c7df6c8"),
		new("item", "medieval_waxed_skin_cape", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c551a8c47bb5c67863e302587459bca0cd92fd95b3713fc9597e0b0f1601b5b"),
		new("item", "medieval_wool_footwraps", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a6cd086c43da8ed7a4e6f20dc2e67255efc5ca53998d2e91b000811685d8f503"),
	];
}
