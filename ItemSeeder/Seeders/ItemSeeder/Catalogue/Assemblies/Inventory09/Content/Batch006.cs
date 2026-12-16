// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory09Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch006() =>
	[
		new("craft", "Blacksmithing/make bronze hoop earrings", "crafts", ["antiquity"], ["item:jewellery_bronze_hoop_earrings"], ItemSeederOwnershipPolicy.StockAggregate, "5df10078408cc80a3217a675fb4b67de620b6d88e3c60168a710b08362eb329d"),
		new("craft", "Blacksmithing/make bronze incense censer", "crafts", ["antiquity"], ["item:antiquity_bronze_incense_censer"], ItemSeederOwnershipPolicy.StockAggregate, "95015bbf6d1928e2b8ab3325f43e9084e478a80a812b24db68be6f9767b7197f"),
		new("craft", "Blacksmithing/make bronze leather awl punch", "crafts", ["antiquity"], ["item:antiquity_leather_awl_punch"], ItemSeederOwnershipPolicy.StockAggregate, "2fc6083be5460bccf30760b540619627fa33545d1468963429c1e2fba1f8ab07"),
		new("craft", "Blacksmithing/make bronze papyrus strip knife", "crafts", ["antiquity"], ["item:antiquity_papyrus_strip_knife"], ItemSeederOwnershipPolicy.StockAggregate, "711fb08c5633e5dd832a3cef52a75b3a9ec699a0735be713899946efc76a7c70"),
		new("craft", "Blacksmithing/make bronze textile shears", "crafts", ["antiquity"], ["item:antiquity_bronze_textile_shears"], ItemSeederOwnershipPolicy.StockAggregate, "afd4e42f4ea3fbd4352194a1da73c48d00265802217aec891eba865959dc90f8"),
		new("craft", "Blacksmithing/make bronze wood chisel", "crafts", ["antiquity"], ["item:antiquity_bronze_wood_chisel"], ItemSeederOwnershipPolicy.StockAggregate, "871f1a0a5db34c24744b099e38f2127d3290bf3b160e5146ca8d0b43b6f2934d"),
		new("craft", "Blacksmithing/make copper ankle rings pattern 2", "crafts", ["antiquity"], ["item:jewellery_copper_ankle_rings_valley"], ItemSeederOwnershipPolicy.StockAggregate, "0f431a4170b59800af8f65a4211bb58bce5d9c7ba1a299d17b8511587b2206bc"),
		new("craft", "Blacksmithing/make curule-style bronze stool", "crafts", ["antiquity"], ["item:antiquity_folding_curule_stool"], ItemSeederOwnershipPolicy.StockAggregate, "cb603701207ddf3c8f112f4701071e3faca29424002e306605eac02d8ed8c320"),
		new("craft", "Blacksmithing/make false weight set", "crafts", ["antiquity"], ["item:antiquity_false_weight_set"], ItemSeederOwnershipPolicy.StockAggregate, "02afceeaa178db637a27493380c18b0dea60baea2915d359b1b93a2e0aa072be"),
		new("craft", "Blacksmithing/make iron wire bracelet", "crafts", ["antiquity"], ["item:jewellery_iron_wire_bracelet"], ItemSeederOwnershipPolicy.StockAggregate, "c77da1b3d150802d37636780ef6eaa511b4a7924227623946b49e91afe25f8fc"),
		new("craft", "Blacksmithing/make low bronze workshop anvil", "crafts", ["antiquity"], ["item:antiquity_bronze_anvil"], ItemSeederOwnershipPolicy.StockAggregate, "48f949695d8364f670102632858390401bc12490123cf4fd56135143865daf98"),
		new("craft", "Blacksmithing/make shallow bronze phiale", "crafts", ["antiquity"], ["item:antiquity_tableware_hellenic_phiale"], ItemSeederOwnershipPolicy.StockAggregate, "3cf7f8094123122cf96e4144a43c09b1cfd69bc552fe4ca43c0db3d9feacac89"),
		new("craft", "Blacksmithing/make small bronze belt flask", "crafts", ["antiquity"], ["item:antiquity_liquid_bronze_belt_flask"], ItemSeederOwnershipPolicy.StockAggregate, "a829a40f6f8d490db2340db94a769f89d2f225c34ff088bb3ffb164707f56a1d"),
		new("craft", "Blacksmithing/make tall bronze lamp stand", "crafts", ["antiquity"], ["item:antiquity_tall_lamp_stand"], ItemSeederOwnershipPolicy.StockAggregate, "49c369c114e6f46f5ca38648cb64a600c959abe24317f2bb48376b6bbc4e11a5"),
		new("craft", "Blacksmithing/make wine measure cup", "crafts", ["antiquity"], ["item:antiquity_wine_measure_cup"], ItemSeederOwnershipPolicy.StockAggregate, "894b61a37568a64bbcc8cebdaecb040bd48275603872207b075208e274f743ec"),
		new("craft", "Bonecarving/make carved ivory bangle", "crafts", ["antiquity"], ["item:jewellery_carved_ivory_bangle"], ItemSeederOwnershipPolicy.StockAggregate, "75910d7403d05171ae99604cfae3a375e48732c67fe14c587c3a2763d9da7433"),
		new("craft", "Bookbinding/prepare codex binding stock", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c92a75992cf87023220ecf0c83ae49f532e5741b62b28c543556c2a700a5321"),
		new("craft", "Carpentry and joinery/build $colour strapped pattens", "crafts", ["renaissance"], ["item:renaissance_western_pattens"], ItemSeederOwnershipPolicy.StockAggregate, "623dc0609321b4cb94d2e577fe8260ff4d5f7f94720fab0bf775d13dbca2694f"),
		new("craft", "Carpentry and joinery/build $colour wooden-soled overshoes", "crafts", ["renaissance"], ["item:renaissance_shared_clothing_wooden_soled_overshoes"], ItemSeederOwnershipPolicy.StockAggregate, "9ed255de0ccc9e37f5420e97a5077c4d032b353903407b046dc5c716e789d7ed"),
		new("craft", "Carpentry and joinery/build bird bronze lattice gate", "crafts", ["earlymodern", "renaissance"], ["item:preindustrial_door_lattice_gate_21"], ItemSeederOwnershipPolicy.StockAggregate, "0bad5829c9f124d2994f2218c41a46b9d1a8fd211d1b0368f3e32b2cf3bdc21a"),
		new("craft", "Carpentry and joinery/build bird oak garden gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_ib_garden_gate_67"], ItemSeederOwnershipPolicy.StockAggregate, "f40e613a942f5ebdfb0086613df2db9da173105198678d2293a5018402c42703"),
		new("craft", "Carpentry and joinery/build bird pine secure door pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_kongo_secure_door_460"], ItemSeederOwnershipPolicy.StockAggregate, "38367bc3b0e2f6ae55c77f2e554e0f218eded1df49fbe149f25a5d898be74847"),
		new("craft", "Carpentry and joinery/build bolted ship's mess table", "crafts", ["renaissance"], ["item:renaissance_furniture_shipboard_purser_mess_table"], ItemSeederOwnershipPolicy.StockAggregate, "0ce6941494e5a367ac964cd1fc20eb27cb125b93875877ae8b3c257d6fd7a022"),
		new("craft", "Carpentry and joinery/build braided teak courtyard gate", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_mca_courtyard_gate_616"], ItemSeederOwnershipPolicy.StockAggregate, "f991b5abae92adcd07bb3febc2e6d3259caca566de578c3438c7980408948e2c"),
		new("craft", "Carpentry and joinery/build braided teak screen door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_ming_screen_310"], ItemSeederOwnershipPolicy.StockAggregate, "c1e20aea6b178e0f87c3ed905321fcf26ebee41b2b82cf5b8ddfede5696d7ca1"),
		new("craft", "Carpentry and joinery/build brass-faced bazaar till chest", "crafts", ["renaissance"], ["item:renaissance_trade_ottoman_bazaar_till_chest"], ItemSeederOwnershipPolicy.StockAggregate, "95b86cc0ffd5b3369fb14c450878b485a43df53a9fe2c7ba8d010b594ffe09c0"),
		new("craft", "Carpentry and joinery/build broad slotted cedar large storage cabinet", "crafts", ["renaissance"], ["item:renaissance_furniture_mar_large_storage_cabinet_02"], ItemSeederOwnershipPolicy.StockAggregate, "e9f5cc77d5dc000cdc859b4d67da8e5d806bf9b14659363121d64226e5e9a275"),
		new("craft", "Carpentry and joinery/build broad slotted oak nightstand", "crafts", ["renaissance"], ["item:renaissance_furniture_mar_nightstand_02"], ItemSeederOwnershipPolicy.StockAggregate, "5f9d3beff6cd3e3e5de379d67c00b983e02786f0dcbaaf04ff737721e863d408"),
		new("craft", "Carpentry and joinery/build checker cedar courtyard gate", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_courtyard_gate_22"], ItemSeederOwnershipPolicy.StockAggregate, "99ff14c4339e41b27350ebfd0461e255c4915af271eca0326f2ad56f81c17f53"),
		new("craft", "Carpentry and joinery/build checker cedar screen door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_gb_screen_44"], ItemSeederOwnershipPolicy.StockAggregate, "2bd861f74df0c2ec639583fb3000cfe2660270d2a5954a0a37e9df97778996dc"),
		new("craft", "Carpentry and joinery/build checker pine lockable door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_gmt_lockable_door_668"], ItemSeederOwnershipPolicy.StockAggregate, "765b01ac3dc58f7733d3cef60d37e5dd6fde237de67c4558cd58a42e20005a14"),
		new("craft", "Carpentry and joinery/build cloud pine secure door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_bra_secure_door_555"], ItemSeederOwnershipPolicy.StockAggregate, "14836fcabfa29c05b8dea597da340b2f34b65896c7b4a3aa5cdbc21b85bfb2c9"),
		new("craft", "Carpentry and joinery/build cloud teak wicket gate pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_pip_wicket_210"], ItemSeederOwnershipPolicy.StockAggregate, "638c06fe2e7a5f86ff9cfa692ea0ac35682640dd01a7717d924c4878ac130b07"),
		new("craft", "Carpentry and joinery/build cloud wood secure door pattern 3", "crafts", ["earlymodern", "renaissance"], ["item:renaissance_door_common_secure_door_60"], ItemSeederOwnershipPolicy.StockAggregate, "e59b9cd1a42818a9394ef4e027e02cf44ebe9e937575a46e4e236c4fdf07e00f"),
		new("craft", "Carpentry and joinery/build cloud wood shuttered opening", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_saf_shutter_214"], ItemSeederOwnershipPolicy.StockAggregate, "91c468e12babe2d0d0337c0d9f8413902a58255b1e2c3bf17395d2b33d9f1fc7"),
		new("craft", "Carpentry and joinery/build deep brass-vessel shelf stand", "crafts", ["renaissance"], ["item:renaissance_furniture_south_asian_merchant_vessel_shelf"], ItemSeederOwnershipPolicy.StockAggregate, "1943ce63a799317ec35a5f79a8cd5aefa5ecd1fb497aa143b35d405578529139"),
		new("craft", "Carpentry and joinery/build fitted brassweight trader's box", "crafts", ["renaissance"], ["item:renaissance_trade_west_african_court_brassweight_box"], ItemSeederOwnershipPolicy.StockAggregate, "fe7bad943b4e33be5b21b7e720507719b0027172399c1eb4e9f304459fec9bcf"),
		new("craft", "Carpentry and joinery/build fixed tankard-washing vat", "crafts", ["renaissance"], ["item:renaissance_furniture_tavern_inn_tankard_washing_vat"], ItemSeederOwnershipPolicy.StockAggregate, "c7246739b11e898fa905d61e956117d445771d92a846f591e0aaed54d8e3681e"),
		new("craft", "Carpentry and joinery/build flower-head cedar secure door", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_plh_secure_door_137"], ItemSeederOwnershipPolicy.StockAggregate, "54e15fa6195f9b21e3a8ebfc05c2e45112042eed13564ba5b6f6f5d3a88d5b25"),
		new("craft", "Carpentry and joinery/build flower-head oak lockable door pattern 2", "crafts", ["earlymodern", "renaissance"], ["item:earlymodern_door_kongo_lockable_door_459"], ItemSeederOwnershipPolicy.StockAggregate, "b96fe3cd92949872772d9dae52e2e86b95f07c92b4b69814486f793ed2a73d96"),
	];
}
