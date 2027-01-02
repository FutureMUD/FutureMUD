// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory10Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch027() =>
	[
		new("craft", "maintenance/planishing", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6fe2ef09aa42d3d4e7cac066efbd77f735ff7c0c90576f2ae5929af0654b6aab"),
		new("craft", "maintenance/scales", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb18e6d8e8ada25f97cb4e9f49a144a7b72fe227fb28dea66c5d9b338ec5dd70"),
		new("craft", "maintenance/square", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "01ea688e42894b041658b85e221d78dac4834abb82e7544efa31ff10b1c087c9"),
		new("craft", "staples/baked_fresh_cheese", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_baked_fresh_cheese"], ItemSeederOwnershipPolicy.StockAggregate, "ce0b22bc7365e1c31a129ae18c5051473b1d859ecf7599b8a954d1532dbed568"),
		new("craft", "staples/brined_white_cheese", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_brined_white_cheese"], ItemSeederOwnershipPolicy.StockAggregate, "62b12f97b8e422c9611fea46fa5c9ffb71b32bb8694dc77a012ac98ac0569aa4"),
		new("craft", "staples/cheese_curd_portion", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_cheese_curd_portion"], ItemSeederOwnershipPolicy.StockAggregate, "c5c520a8568136a9a8375b395aca02fdebe3060331ba89f708812ca70e09c1e1"),
		new("craft", "staples/salted_pork_pot", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_salted_pork_pot"], ItemSeederOwnershipPolicy.StockAggregate, "ab55a37e6401924096e0d9e4b167e204934416b38ebf790eddf17c75c59c97dc"),
		new("item", "adjacent_antiquity_cotton_draped_dress", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "227f8e47873e3537c46979b3dfd5fd984bea6f89fa939f817305db3dc6922850"),
		new("item", "adjacent_antiquity_pointed_leather_shoes", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "cdaa8557fe5bb01737934015e480c0c48899188fc28c57be18f46cbb707539a2"),
		new("item", "adjacent_antiquity_wrapped_linen_skirt", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "438dd0c069d7bad2eb7881c6e27fb5e8a4b14deb93333145ed81948a3de3f880"),
		new("item", "antiquity_acacia_courtyard_door", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd7674314c6c23cf54ba4e5917a45ea0b11b3ce93480991880bba9ce87bfea59"),
		new("item", "antiquity_accessory_germanic_seax_sheath", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8574daa66150e601ed9aa3b1d386889b4f90c7ef8cee3f688bba91996d1bd17"),
		new("item", "antiquity_accessory_roman_gladius_scabbard", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c368aba176b2f6041a73cea9e984abd55e02f4dad41b92c7b3ed25480c90e00c"),
		new("item", "antiquity_accessory_roman_pugio_sheath", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "cab4ae1bc9bb460d059aa92a511ce544ac52ccbace4dae247494373ae9544e42"),
		new("item", "antiquity_accessory_roman_spatha_scabbard", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "040fe99f08dfbb8c3614eb14113049e97874864d90406c09fb97dc4f34ce1c14"),
		new("item", "antiquity_accessory_scythian_akinakes_scabbard", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d87e0f6492158f58807b7169825292edf53560e54d1a16f8c80a4833e0b6e946"),
		new("item", "antiquity_birch_collapsible_rack", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "85e2c05c9d758f096c474959b128a02ce58f4c54b5be77cdeb13313affb70241"),
		new("item", "antiquity_bronze_forceps", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "263ceaf2bfdced8e55cba4e7e63d584ea3e8a320ed0a6bdf28c63187cfb4877d"),
		new("item", "antiquity_bronze_war_horn", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1a9bdb07e7e81c4ed9e468043fae7e05a960a90323b23ecc561d06aeab10d112"),
		new("item", "antiquity_bronze_wood_auger", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d48b7a22e45b8a201c032bc67df5f40401c06a00f68e65cc338187096c78a19"),
		new("item", "antiquity_carved_elite_bed", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ac7668476f4ae50a332e05857d31e05309de691f544bc419950831a4cf0e6a6"),
		new("item", "antiquity_checked_wool_scarf", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "02e02b15107b1f4c0f81e4f9b1439b1bce93752562dfd441af83e0bcff8de7c0"),
		new("item", "antiquity_city_sally_port_grate", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "756ee70b229b70e516a2331a450f162bd5816feeb40eef38d84af6d92d343d8b"),
		new("item", "antiquity_drop_spindle", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "197c7553788c2f869f999431bcbe6a91be65d7a7b722d4cc2b163b48618831b7"),
		new("item", "antiquity_egyptian_scale_kilt_guard", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "abdd1812c6d2b977085f1f5db338de939da3be29ba0c54f0820e801be82d68aa"),
		new("item", "antiquity_etruscan_anatomical_bronze_cuirass", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a75a9a66cb2a22ccde6e8240fb1d5a9acdc1beb7e78a9ba3de61f1a94cb2990"),
		new("item", "antiquity_felt_riding_pack", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "983984c3f17d094c1d80708baa886e383fdd7a92beddd65cedd171ae0b88a9f8"),
		new("item", "antiquity_food_anatolian_preserved_meat", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2cd6b5aa9ff0ff5d57be67a592c62cfa5fe0b6be178163dd017241f2dba005c6"),
		new("item", "antiquity_food_anatolian_spiced_meat_stew", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b013b1e9397bced37b9ec48f42be8b837039574feea2ab29e2f2e0673173269b"),
		new("item", "antiquity_food_cooking_knife", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe9c5eaa7f99a83047b132890a7cdc762cc1f2f2d1cfeaf6adfa0ffbef045016"),
		new("item", "antiquity_food_egyptian_sweet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "66b8d11f68e70efb195c20f4b71557fda238d39f3208dbf27005ffd2c38a7d3b"),
		new("item", "antiquity_food_etruscan_porridge", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "94e6b51818f373ed65e244f1507b6a26eea841ae98cd2e3a955289c77b1205e7"),
		new("item", "antiquity_food_fermenting_amphora", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e7752004c18140535cbd271124dfa83517225d0814ef5ace80db0d1e940fa531"),
		new("item", "antiquity_food_fermenting_white_wine_amphora", "antiquity", ["antiquity"], ["item:antiquity_food_finished_white_wine_amphora"], ItemSeederOwnershipPolicy.RequiredRelationship, "23b11133ebf58d875b9d91224f64dfde80270dc0c07d8f23646c3221aab2e7c4"),
		new("item", "antiquity_food_fruit_press", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "26081c41779da945654e854abca18f49f9ddb42591d73ab7b7b812ad127fa42c"),
		new("item", "antiquity_food_hellenic_fruit_platter", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e11e45edc0642ca2d72338f8173eb06ac2886e090c8cea58c46f7e6e937602fa"),
		new("item", "antiquity_food_kushite_porridge", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "38dfe90546b013685b88637b45f39d7148fcf169cd7ddce54b55787d188a757e"),
		new("item", "antiquity_food_punic_preserved_meat", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "576af7b4b03978f6af5512a311ec9235db7dc29c2a480a89b934ba05714d1506"),
		new("item", "antiquity_food_punic_spiced_meat_stew", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1c6a6a71baa0af71136a756c1e86af16c7f9dbae35a5f294a1b567b078ca1130"),
		new("item", "antiquity_food_roman_porridge", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "711fc01fb3d0d7c07bae5a1b34f8caefb8143ddad6ff88ef83d103a193139071"),
	];
}
