// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory10Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch063() =>
	[
		new("item", "renaissance_steppe_pointed_feltcap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d1a6f2bd4dadeb625606415f7e3d1c3d57235e38540b03671ac4f4575e6a0b9a"),
		new("item", "renaissance_trade_andean_storehouse_textile_bale_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "afa50ef94f2986c694deb5e5a19aaf0da85eb6301276e3c74c9643c9215e29e4"),
		new("item", "renaissance_trade_apothecary_perfumer_dispensary_till_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "10ad94c7f793ba3d47aeb1db33e595efc3055eeee3253271b87a059e88dd9b6b"),
		new("item", "renaissance_trade_elite_household_plate_transport_chest", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "baf134e4d34a840ce4331b915388d2f75925453986dad8036c764cda1935d80c"),
		new("item", "renaissance_trade_southeast_asian_port_betel_merchants_box", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa1b6d794a1145f2a35f183ff8b6c95525b89f93ff6ddda0b7c9f0dcf0714e83"),
		new("item", "renaissance_trade_southeast_asian_port_maritime_storage_jar", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3f54128dbed487d8e06604cb20a49d17408560d951d2bd41e8c20cb4df6381b0"),
		new("item", "renaissance_trade_steppe_caravan_double_pannier", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "30b6e098876c2e30c6887c9db90c7958f09e48cd10ec01fc3ef9d568d0b84587"),
		new("item", "renaissance_trade_tavern_inn_gaming_stakes_box", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4f958109f303e11d3ad939d7f781e832b2067188d1bcde0e5e18384076c80298"),
		new("item", "renaissance_trade_western_counting_house_cloth_sample_case", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "451d530a736dcd850996e076f5fc4dc3b7f742734a1b1700eb4273667d853ed9"),
		new("item", "renaissance_western_embroidered_linen_nightcap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca065830476f136969a6c833559f098579c4a21d5b43584e30ef00957125b49a"),
		new("item", "renaissance_western_fitted_court_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ebe40017f51ccd3bece771af076927e113c19049271dab3dd672ca278c26f203"),
		new("item", "renaissance_western_front_opening_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b9c0330b2d2e4764ad147aae317b9d97c49f1b55b6d75b649c2a9612fdaac7a2"),
		new("item", "renaissance_western_robe_style_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2adad9e278421e47d8ae06fd6c89591267d7b4adaa42d97f263aab5e700ff303"),
		new("item", "renaissance_western_round_gown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b413416fc43bc61e63859a8cdc973a4a644899bbb6ade0a0d31bd6af77b4da05"),
		new("item", "renaissance_writing_civic_warrant", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f7b61a9f12cde1a61fad5e9dcb988a3a1b56c353da8144f1494ce10825b30c9"),
		new("item", "renaissance_writing_portolan_chart", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "38f8c4c1520a661c9880e84192adbca0a613e284ab8080962d648fe034e9f3d7"),
		new("item", "vehicle_preindustrial_draft_harness", "vehicles", ["antiquity", "earlymodern", "medieval", "renaissance", "revolution"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8ca7a75f2e62ec5df660de0c38af613a405e70aef708f85cceb889ae1a4ff0c"),
		new("knowledge", "Ancient Jewellery Crafting", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e502480f0c6fdf7fa0929925d428af1c03a8e93c63a3c431497e8f9b8814d9ea"),
		new("knowledge", "Ancient Woodworking and Joinery", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ed250af2148fe25b686da51179b6fc1bfe0eda4667f0fe846f4ca8fec99f0c91"),
		new("knowledge", "East Asian Infusions", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8970101109bc45a91a0fa0f36b5b4ba547b3acedc4d5e931f73afc8050707d4e"),
		new("knowledge", "Germanic Household Crafting", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "858c7c3307998b2b9018b08138cab72a63c174bb4fc1a00665bfb9953b9cc9c8"),
		new("knowledge", "Germanic Textilecraft", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "520088c5e881a24cc70b07ae8e3fde10f1cf9586d195cbcf3a54aaad278c4173"),
		new("knowledge", "Hearth Supplies", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a2e6e3b6d25e26b8c1cf9c1266325b808a7298b3fcf2ab0d463d5c5852332add"),
		new("knowledge", "Household Joinery", "crafts", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f4276c78fbf39fa957f80f2f96162d66d43b71e5268405689e74064c15ff20b"),
		new("knowledge", "Punic Foodways", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "23528b04bbae36529736e7b87e9eb3160721c6e3f89cb226a8e7954dc34ba6e1"),
		new("knowledge", "Renaissance and Early Modern Joinery", "crafts", ["earlymodern", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae5ef6a81fa026935ff207402abdb8021cc0cb9b689d5221288eb20435a71286"),
		new("knowledge", "Scythian-Sarmatian Household Crafting", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2deb21ee2c3121f47028d590a9a55817311c4a7ae2627888f10975359de19c7b"),
		new("knowledge", "Scythian-Sarmatian Textilecraft", "crafts", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d1f5130fed4f67c36aa0cc90d8b528dee3ad2d27899af944ff3a50faf651f62b"),
		new("liquid", "Canary sack cooking wine", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1b8522bbdafdd30c0f3629c38d13bc51a2d9519fc271badf3219d86b5e14579e"),
		new("liquid", "Japanese iri-zake cooking liquor", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f37208acc7c8d61f3497724596d8a63bea6eba3f64169ce7b0c3d19f13d0cd4"),
		new("liquid", "Ming chrysanthemum tea liquor", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7fb57e33d06891988bf20ca7568dc5433aa61899e2b959310d766befec66d1a9"),
		new("liquid", "almond cooking oil", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "29f9dbd327276f2946d4d7ff85597765cb84decef6f67dc85ebc030fd48d8f7f"),
		new("liquid", "bread-thickened sickroom caudle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c44887b3a2dc75e6c53e7b262179b6b04cd04e99bcec92b1923335bfb5be8529"),
		new("liquid", "clarified court hippocras", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd143b517032d873d5e6b09b37ab89840e893be41f212a7c1173f1f1d1de88e4"),
		new("liquid", "colonial anise-quinoa chicha", "renaissance", ["renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "61a0847a2a90de6d2c3e6e757c96eb39272d420ddbd58739fd822d6faa133fc8"),
		new("liquid", "convent walnut milk", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f780764b061f1fb78dde93a7307cc30d6500570ee16d06a6040d3cd49c10d130"),
		new("liquid", "garlic cooking broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "116d288c178988e68341073a56107cfef49b747c2db1dccdceadef3bbc6d9a47"),
		new("liquid", "honeyed cacao drink", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dc8f2f220c425c0eb26fc7e13cd21182c550686f82fecffe887aece54784591b"),
		new("liquid", "infirmary barley water", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d75a48a5a258b3134c461791f97d91143d8db42624076b719c8e80ceafb25878"),
		new("liquid", "rose grape wine", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5091510b4a8004b61e085f19c22b4caf1f7bede51b7ad1f8e348c43c25b7491e"),
	];
}
