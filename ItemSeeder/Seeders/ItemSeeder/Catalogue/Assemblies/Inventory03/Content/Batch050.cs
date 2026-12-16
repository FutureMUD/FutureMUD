// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory03Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch050() =>
	[
		new("item", "medieval_locking_domestic_ironbound_safe_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "46bfe55acb3c63b3671c262c1ac2194d40be2403e2111a510a1bc441240445ed"),
		new("item", "medieval_locking_domestic_linen_strong_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4ceabeca1f3be69366d1aefe85872b374da39cf8a79a34fa7d04a97c7f4f8c8c"),
		new("item", "medieval_locking_domestic_northern_sea_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb443ba6009a39709e6746ef57a4fc9097b72375787fc4d5535e5be81f295f5f"),
		new("item", "medieval_locking_trade_market_rent_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "01e1701a513f7fe9b3749c7f056c91dad63a93bb3b65f70373465700d9a85d59"),
		new("item", "medieval_locking_trade_spice_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e99bbfdb43eb102db8bf0bef0a97419e4f64c0c054d043056e4490e569b84ef"),
		new("item", "medieval_magyar_bronze_mounted_belt_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "59b9081bd35d6c5d3460d31c99ffd9b0b6be6af3ed3c0bb49a76cb07a5f41a00"),
		new("item", "medieval_medical_garlic_salve_cloth", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c05d3757c6a122d48b0d158b3f9d2930bad6fa45901fe72c7aa6d0c1bed23cd"),
		new("item", "medieval_medical_monastic_dressing_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c865f06d693a651c6d0afcec70335496bdede18209326c4191418652924af81d"),
		new("item", "medieval_medical_right_ornamental_foot", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2f33ee4f95b2d413e424da0fe6661ee13b412ea337a43b33c51c48290f68744d"),
		new("item", "medieval_medical_vinegar_wash_kit", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6331710149a2637c3ae75fad11239e9f9adaabe10d25a162fdd2279432e4b39f"),
		new("item", "medieval_military_aventail_spangenhelm", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bf12605dbc34ee420026060ee7c343a83c05883319b0edebbdea4fe2b9a2d8a3"),
		new("item", "medieval_military_belly_plate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "af3da5470a522af341b8ccc59d8855d42fa74e2ff80a48718f82bb7921d082b5"),
		new("item", "medieval_military_bodkin_arrow", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e35f78146e9aacaa9a61ffeca3d992cbe424d26b63da92ff580a178f37bade9b"),
		new("item", "medieval_military_broad_weapon_baldric", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4bcfe3489558646e01f8a78deada369cb0b0bf0fcf7d986b8b706236a58c915f"),
		new("item", "medieval_military_coat_of_plates", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "51009c767bca452b534278910cb6b2859848dadba09e5b19c02d14f8ce67a792"),
		new("item", "medieval_military_fine_cord_sling", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6ab8f1990379dc9e0812a4298e730c6960af3f70a41cf3e84cf94b0f484ee12"),
		new("item", "medieval_military_fine_riveted_mail_hauberk", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bd0fa30644e62eba700427ca23d279b8c7d7e2d6d1caf487704d9772c6b7c87e"),
		new("item", "medieval_military_fine_short_sword", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f34e51a445403e6ef444b9bc8ac93064187ea9a41c9c8e2f61482115972a92eb"),
		new("item", "medieval_military_heavy_tower_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "575aaecbececfb63670fe73df577dbed2055d2cbc5862557835fd9e571ba77eb"),
		new("item", "medieval_military_kettle_style_helmet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0daa0c6be23a3b52b4aa32eff314f1a4d9c6ed0dd7b7096917c00d260b534000"),
		new("item", "medieval_military_leather_baldric", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8277d009a09a1f7d21f9ab5c28f0c3a2f086af7467bad80f73e1caecde3824bc"),
		new("item", "medieval_military_leather_peytral", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c992efb25659d4a1b599741b969aa1056383a62ba118fd1794011167abb4595"),
		new("item", "medieval_military_padded_horse_cloth", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f6ea40a54e0b465bb0ede38703e9dba28f243163a822281eaa7c646460d0ed11"),
		new("item", "medieval_military_padded_mittens", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "638eb941b27fa2ed5d64ca624a3deca50bb50ffb6303d1095ac6d43589dbae97"),
		new("item", "medieval_military_painted_kite_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e868254724a6cf96acf30fd4eccd265fe680b5d9e71ca4e412d4f85da709cee4"),
		new("item", "medieval_military_plain_adarga", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bc191e1c203e0a921d023895862ea7fe7ea7ba73528bc3927d41e92e2a344337"),
		new("item", "medieval_military_plain_steel_dagger", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a4cc5a272e34cbf3aadd642776a7b198df0c8bfcb348cf86a551a5113a323cc2"),
		new("item", "medieval_military_plain_steel_vambraces", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "64e9e507db1d25560e1de26b8ab45fc41d5ad5a54e3cd1e4be85bc141499aecb"),
		new("item", "medieval_military_pot_lid_shield", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2493d645b976f21ebca551d7a701250b8798670ad9026dd27808037349f31224"),
		new("item", "medieval_military_recurved_riders_shortbow", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7e528011640744458fcc04ecddb600b3b763f8acd609f777ca376e042112a1fe"),
		new("item", "medieval_military_riders_short_bowcase", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e2fbc84f826de4aca3b608ae7b6675f311dbe8e72f08bbdd3808257f45721ae3"),
		new("item", "medieval_military_simple_weapon_rack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cf0fec8e280ef80b9754112dead5fb2a03f21f86ce01fb9c2d248d6fac4763d2"),
		new("item", "medieval_military_sling_stone_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b00c4ca5497c3da48fbaddf073c7a7990a1586108a7d6d9e906bf265f3114c2f"),
		new("item", "medieval_military_small_latch_crossbow", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3cc0ca40995093e3bd13183b49b60dfd614b9c27513c64fe9c77ddde77b7a164"),
		new("item", "medieval_military_worn_buckler", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "39f9fc4fe2248856c3005ea7e3dcb630ab484b273f0370dd15cb843cc22ff40f"),
		new("item", "medieval_northern_ship_chest_lock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2f1040c491c8c0079c4ad60d15a696a79151d887882496b4cc799029b8513930"),
		new("item", "medieval_padded_silk_overrobe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "25e7c3b42576f029a70e469d030e5cae3ceb06776bb5ecd84b65316cec393f3b"),
		new("item", "medieval_pair_oval_brooches", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "844251b5447ba159b1df9cab84f4c08df7144c95a7eb5931efb8b13f1bd7a601"),
		new("item", "medieval_rectangular_wool_cloak", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4547f8e27508bbc5b988e4b654c8d7cd4d17b201227297bb8cd8f2edf1a70292"),
		new("item", "medieval_regional_goryeo_pine_merchant_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4e5f1fb8afb78b652ebf5d72b8055fd1d94744b3a37a1c08748c5886b26e5457"),
	];
}
