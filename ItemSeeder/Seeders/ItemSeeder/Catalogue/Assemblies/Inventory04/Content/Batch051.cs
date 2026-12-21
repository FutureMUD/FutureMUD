// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch051() =>
	[
		new("item", "medieval_food_buddhist_mushroom_noodle_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a1e91f12da249cf5abee2b4563bfb17bd5ace82bbddb4af93eff4daf09cf13c9"),
		new("item", "medieval_food_buddhist_vegetable_baozi", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e02f3fd20d7db82cdf6a7d48a9b200d77f4d625a64c038e3f1954a72e7d554de"),
		new("item", "medieval_food_byzantine_court_stuffed_fowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0bc23919f9827e8e790e2bade845977957ef22b1f1389da826b26ec31058d27b"),
		new("item", "medieval_food_chicken_harisa_feast_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "271b26d0c036dd072d8f1bbc5a5136fea920f3afd28790c83efa97066ba57d02"),
		new("item", "medieval_food_curd_rice_temple_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f9a6671f3e07a87669d759c45567d0848f1066028816a34d0d33a6245be5d211"),
		new("item", "medieval_food_dried_fish_ration", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "98f5d90e33603579dcbe964f2b717fca5d53fa6d0d18793e869c3715a98c0810"),
		new("item", "medieval_food_ethiopian_christian_fast_platter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "640e0ed103ce2ee6d38b8661237bdb55d1d72d7f929f95439bcf9f17663e09af"),
		new("item", "medieval_food_ethiopian_honey_bread_offering", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "43904cd8733be4f1c966fdf26841c9a6e809c294996a21587868bb858e0ef06d"),
		new("item", "medieval_food_flatbread", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "13d09755f52844e4c439417cdae0732076226314891fd200ba4f8a419f5edda2"),
		new("item", "medieval_food_herb_cheese_tart_de_bry", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "212e2c0bd3c9635cf0bedeef0225cf1e54051c1a2954b58c94e5515c33a037ab"),
		new("item", "medieval_food_jaggery_like_millet_payasa", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "48b20bc3731c81ca0a456a2e96cdb624545bfff6723c9bc74bc5177f6b2ab159"),
		new("item", "medieval_food_japanese_shojin_mock_eel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9d0bb25a7b6a30c456d246e6aece87c14101030bd8e86b87ca4f267ea791192b"),
		new("item", "medieval_food_japanese_zen_sesame_tofu", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "57180cb56bd96f914355d1a1f76347aebeefbdeb83264fd1a40d7b216c4fe669"),
		new("item", "medieval_food_malt_sugar_animal_figure", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d63ef88ac6a884cfa88e7487f6190c4c13df6254a36722fa5779a66d2936f760"),
		new("item", "medieval_food_medieval_pulse_flour_noodle_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "724b9e5afda10bbecb228f59d000235c8e0d8ca0908b56e5e0304d07478b2831"),
		new("item", "medieval_food_qatayif_cheese_pockets", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a3a6aeee61a2c4f50a51deb0425dfb6c0675203860250929069e8f5597957420"),
		new("item", "medieval_food_royal_filled_porcupine_meatball", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f1a23c88e683e7997b13a4a2d9da332f195e0dad0db75179ecde9e1af88a3976"),
		new("item", "medieval_food_saffron_cheese_tart", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1e0759e617f598cc1b9613554ed731f9aecd8ba200d7d1ccfdaacc0ad8498e91"),
		new("item", "medieval_food_song_braised_gluten_mock_meat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d17a390b1532ecf4471223f5ac84c8c42f02ff62ce41ea5accd9cbd0aeec760"),
		new("item", "medieval_food_sour_tamarind_rice_offering", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eeb21e046673ccda2f10aafd436cfe62195e9dd3d7d28d668c41a436a951ed4b"),
		new("item", "medieval_food_swahili_coconut_like_fish_cake", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c19a813d5a737ecc0c870a60c60a0953737f843a2cc3e2d53c103ef15b2efcae"),
		new("item", "medieval_furniture_backless_bench", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "81d4c4bd3e254d757a8004e1a6ec1bbad78d864fba54aa472200096a2ee0bfbe"),
		new("item", "medieval_furniture_carved_armchair", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ece00652cf375c786adcf55c730884d58fb4e5374b6a21dd9aafb45ad777b44"),
		new("item", "medieval_furniture_clerk_stool", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "22af4fc496bde4ff47b9639bab20522aed953dc9944a9de8e44fb6a50f7e0c0e"),
		new("item", "medieval_furniture_copyists_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6b72c7a6d92e01c028dc73e68fdd8ee02e27a4d37c458fbe708b75c8f69f64c2"),
		new("item", "medieval_furniture_islamicate_divan_platform", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "318b0870856b5d2b675adeae81811a5cc933ba311d9a08e15d0c2eb812d7dc70"),
		new("item", "medieval_furniture_low_wooden_chair", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "924d6816adf987675795b6a07d78911faca50789b9932860b44bdc99889936b3"),
		new("item", "medieval_furniture_northern_long_fire_bench", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "25249b896907980812860f27f5003580c59a5cb2e621dee3f3caebc4f8329561"),
		new("item", "medieval_furniture_northern_narrow_bunk", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a10fc49230524e005f027323c836f1dd5a637919b76516ff115418bd1de73df7"),
		new("item", "medieval_furniture_northern_trestle_feast_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "28449d738402b54143f4eeea75a9dba22ff03a633db207adef2d8ddcd1d8c4c8"),
		new("item", "medieval_furniture_padded_floor_cushion", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "781d05053e17bad776a982fdbff0cae20e7cd74a5aae47791cec89dea026d75a"),
		new("item", "medieval_furniture_plain_wooden_bed", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ea57cc4e93fe30aeee6c21e612d865a0588a4955f0a3b34b4b1272a9811f4015"),
		new("item", "medieval_furniture_simple_hall_bench", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d66a3f98c54200984025bc5a890757829c921b1c4c0a3e91845b915c15ee3128"),
		new("item", "medieval_furniture_simple_sideboard_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "01114ff93a2cb7c037762ea54661974fd87aaba0b1f7f69118cb9c7e353cc8f7"),
		new("item", "medieval_furniture_steppe_wagon_bench", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "195eb36025d912f3e5f7b89cdb664251c8aa7e78153bd5b82cc4cf859d228277"),
		new("item", "medieval_furniture_tally_table_desk", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6d819a127d38276038b930f56abfc10a9233edb3841a78d3e1527c90fcd407d6"),
		new("item", "medieval_goryeo_baji", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ffd0754796b183c1518e88be26505817b5070e3bdcc82a03ee2bd8687a2d76d"),
		new("item", "medieval_goryeo_po_robe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "808dbdca1712379584b3361403f9fca9c959c2467f901e888f96f97cdde9be5e"),
		new("item", "medieval_goryeo_shop_po", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "56c04c44d7800d90a93cf83853efc9df4f2f0ec135ca7deb0919b6ca41392b2c"),
		new("item", "medieval_heat_bedchamber_ember_pot", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb0f66f6693e3a2aa01fa6cdc13e3618d88d576dcdfbf0196425f8d08acf22d5"),
	];
}
