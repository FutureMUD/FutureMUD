// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory01Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch063() =>
	[
		new("item", "renaissance_seasia_palmleaf_conicalhat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bd6c13395ec83fc6862e7acd6aafcbab2d34724b8a4faa26cc1ae17d423fa93b"),
		new("item", "renaissance_seasia_pleated_courtwaistcloth", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "31a7620beafc2c38d4f713a666e8b76f5f172cd013e77f79c43261e7a95c6fa1"),
		new("item", "renaissance_shared_clothing_folding_hand_fan", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7faa578c93169e240b670be1dac274542a2878c57056fbfc9540b03fbac9e5d3"),
		new("item", "renaissance_shared_clothing_frontlaced_ankleboots", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c4e3ddd96b9a3c7d99743f7fc3ef826b3fd84519dc39c762370ed5b557acdcd7"),
		new("item", "renaissance_shared_clothing_narrow_trousers", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0477d55ca25add2f2147f0f96e4a6506eb19eb99a44fb5506be7127642691e1a"),
		new("item", "renaissance_southasian_quilted_cotton_longcoat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c3ade669cfae0ea4e7dd14ebdbacfe9616430e9f490e0bf03d3b80d482c5c43c"),
		new("item", "renaissance_southasian_sleeveless_courtovercoat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6790f8e6d14658fa9bd1b106eb4f94b13d97360a32c93d2e160752fea9553d80"),
		new("item", "renaissance_trade_andean_storehouse_maize_store_basket", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0367d254c26746e39f27af1b6aeec5b63af435989885860ba8fea039b98412c2"),
		new("item", "renaissance_trade_apothecary_perfumer_prescription_archive", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa1faba3dd81a067844a4839b135e801de6122341c35ccce0955ca56e7777a26"),
		new("item", "renaissance_trade_atlantic_contact_iron_tool_exchange_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e33e6ff7d8581febe8bb12b8ebdc1e0e2e47d5e6cfcb8ef21453f4dc7ddd3b94"),
		new("item", "renaissance_trade_civic_guild_standard_weight_box", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "202a813ad095db136aaac6e6d93c6cdcb6565040ab143220993b28f1ae1c59d9"),
		new("item", "renaissance_trade_mesoamerican_market_cacao_market_basket", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f336c58f7003970da01081a573dc0c66bbd150f0f7af97608ba41bdd801db60d"),
		new("item", "renaissance_western_pattens", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb343d3ec1fd01c114de65872183a6203a1076ad7f8c4f722579550e612f9012"),
		new("item", "renaissance_western_short_cloak", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b6afb7ea884d6e0beaa0479ff87674e0fd2f687eb9d059e894f42bc260e8d71d"),
		new("item", "vehicle_preindustrial_wooden_oar", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance", "revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "e46508415bf84ee0bc5a3116241101c34799052edad93a3766341b80a93fb5f8"),
		new("knowledge", "Ancient Medical Treatment Supplies", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5584ab99a4c99f9836ebbd500cdc381cdd281b685eda70ab71c17b46ecdf8e8"),
		new("knowledge", "Binding Service Books", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "018be0caa42583ea06ddce4e88cf6e57dcddec198f7fcdd7876e4fb0be769d7d"),
		new("knowledge", "Book and Ledger Binding", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2b69e37433788363f3d719639b80534cdc003564e79613af2e43892e15445753"),
		new("knowledge", "Candles and Wicks", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f656e67faf4178d9762d239f62a76b75a7eb795c4863134372a77df741802937"),
		new("knowledge", "Clerks' Supplies", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "25310b88caeed4866758f5e1da74bffd72abc594c54e1d7b569814bedb5da879"),
		new("knowledge", "European Preserves and Drinks", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a121d4677d1b25cc55e94d8c28e159f539dc117e34f29246981610e0e4fffd67"),
		new("knowledge", "Harvest Preserves", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d36bdf8f85ac4d5db69d51592d0322cd9242ae552ad7c22a9504c684164e6716"),
		new("knowledge", "Indian Ocean Spices", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8906c58f8bc4ad06de114c3e8470a29df8c602720baf701da8174c7f955929a4"),
		new("knowledge", "Kitchen Infusions", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec1c6aac83a1a1f868cf3812c8bf156b9b089a21434e2f1e4a31ac0664e71a5f"),
		new("knowledge", "Kongo Cookery", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "71302327f5e4db1ce8c7e71e1c6de60aeddf4c52ae073111e7d009a7a150167c"),
		new("knowledge", "Korean Cookery", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ef46d468ac5243a5aecd58e26143e5430e3e4c70ab6dd3a7daeaff6bc133d72e"),
		new("knowledge", "Medieval Writing and Administration", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1d160fecf93903cc81f037af3254940f04140dd5fe2029582040974cf297b5bf"),
		new("knowledge", "Roman Textilecraft", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "35b0e79112650720edff3c3dcaee0b1571996824cdfd1b71217017e07d7543ae"),
		new("knowledge", "Shoes and Pattens", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4de3c4b863756e11c0e0c516f7ab7dd1c672c663a8f908b42600563a12411c57"),
		new("liquid", "coffeehouse orgeat concentrate", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "45319616d2debdf4d57e86f27bca267344c052ede38d2ed7d4bb4c75f01a466b"),
		new("liquid", "cultured sheep dairy drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "457f3e98e5f9693286dd27bf19e8606fb3fde33ebc2b3d69457aaacdbae01768"),
		new("liquid", "fermented plum drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "28d599ddea03495a007d404fc537ac5a9017433b60daa6f553b35b1fca832b2b"),
		new("liquid", "fish cooking stock", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a642b9d68e7c248eebcae858dabc8946b4118fc280c19490878e37e85da58a1"),
		new("liquid", "grape spirit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "058c537bf69c10a0b469730d5158c7588c862605021ea5de4da6bd1b74f417ce"),
		new("liquid", "herbed vinegar", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b6e24216c88c37c197d0545937c1e8e32d0d2d5b4fcb315a3e4d017c918c8824"),
		new("liquid", "honey ferment", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a3277a226eaa8c7fd539708389683fbca740c36a8d720c83b907f142b56b94ea"),
		new("liquid", "juniper-coriander cordial spirit", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "5d733e9492a21fe00e3c9d958ee9a93a69d3a43e204239163b78cde85ea90521"),
		new("liquid", "plum vinegar", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4bb0f3431075eae03dd713c0b2400cfb5044658d1e8658965f4491951ddc25c0"),
		new("liquid", "pressed guava drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b3f33c44cfa3b0f9879f724fa80b96de603e3c906f7209fcc742564dea7039f3"),
		new("liquid", "quince-and-honey electuary syrup", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "027d15ff5c1e04028616c6afe81d2023144eeaa28e4b6c4df24d32146e3f4371"),
	];
}
