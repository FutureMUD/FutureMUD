// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch050() =>
	[
		new("item", "medieval_domestic_folding_sewing_wallet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f171851a9660baa0533730809e4828dd35f523227044c476e390ee3bdbc57d11"),
		new("item", "medieval_domestic_foraging_shoulder_bag", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec1ab76b2e91e9eaf150115a923dfe7be522f333dd43460bf7d40570fd7648bb"),
		new("item", "medieval_domestic_hall_service_sideboard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "42387cafbd3e361f77795266745ede0184fb6ce379904a8a27ce7e3dce272304"),
		new("item", "medieval_domestic_larder_cupboard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d859870df26e80415a6b76b684356f323bd00acf85e58f11f7ac5d703e114ab0"),
		new("item", "medieval_domestic_large_armoire", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7f2684cf40357038bc80052fcbf552a2f276d3c1916d2f68caedb571a9fb1695"),
		new("item", "medieval_domestic_laundry_back_pack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4fd71ed7d1ef1bcbf551579a213e89552bd24f1c6cc23de4ef6048635e2ed6bd"),
		new("item", "medieval_domestic_market_tote", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8fad83dee8e1e11fe180399d7c70cba02df8de8519e2bdb7dbe47e4c84cc24e"),
		new("item", "medieval_domestic_moth_herb_sachet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7c09a7fc22a549f529ebb2c101e763d4d32b28996380a2cd16ade35a38cc294c"),
		new("item", "medieval_domestic_narrow_scroll_rack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6986a77e9362a75d5a0df987d90ee5767acdbab1eea6571f3fec5708e898cae7"),
		new("item", "medieval_domestic_plain_clothes_press", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5585e3456c3bb0db420f860d52faf1ad0dda736e52715ce54950140828dd9f11"),
		new("item", "medieval_domestic_seal_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "947937b29c4fe505c3bf1346902e8520b9adf9a1f3ced8aa136b446ab2636102"),
		new("item", "medieval_domestic_serving_cupboard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5004e4c5293db4285b956018eba82c44ae602040ce02d0db3564dde61404ee14"),
		new("item", "medieval_domestic_sewing_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0cc19d98c79181d453306e425da32c9869e3549b16f114879819567a714ac89d"),
		new("item", "medieval_domestic_shoulder_quiver", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "497c99d96e5eb90294e8018e1a4e4186eda3bbdd05cde7903f965fb3cc2206f8"),
		new("item", "medieval_domestic_shoulder_waterskin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a35885535d66920f5eab804a0f370a0d3a6868b88aca7a4f339ac2321853fb1d"),
		new("item", "medieval_domestic_small_pine_cupboard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c2db303dd25c25dbac4c8a3f99e53cc7a6da1c38c3d23091e4efa0c655a5048c"),
		new("item", "medieval_domestic_wall_pegs_shelf", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d083b003187372043678805b1b6e830aa54abb25245fd220a84236fb3ce018a9"),
		new("item", "medieval_domestic_wide_beech_dish_shelves", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "076344f4fba722379bb6d438c36cf6f3b8b3328f05b6db40f29269195b08377b"),
		new("item", "medieval_domestic_wide_pantry_shelf", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c6b4a6783c4c9903a4da4cb3879949d04b7bce75181d3ddc1b13b5fa0befb97"),
		new("item", "medieval_domestic_wide_pine_store_shelves", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8d320b1407abaa5a7965676ab94e09fc1058c711d35354549207b6b7b09ea4b4"),
		new("item", "medieval_door_northern_north_sea_northern_longhouse_hall_door", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "556acaac9727ec4247572b125c5ecb3917b2383faa067c4aaa5842edfab14964"),
		new("item", "medieval_door_shared_leather_strip_hanging", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "54afe914ed3e5cacdd20b8500043c3788ef51faa17ed0ddf567b1c8286dd6efc"),
		new("item", "medieval_door_shared_lockable_inn_chamber_door", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6f9d9435827dc2cbe526b61306a3b888d9f102a9dfbc7f844aec2f9b2570d068"),
		new("item", "medieval_door_shared_lockable_pantry_door", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3b7154f56e3dec79c6edaa11c613cdc3cc5f639fce39cf380fc9670921723bcf"),
		new("item", "medieval_door_shared_lockable_portcullis_grate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "25fd68cdded046538d943d9eb1bd6fda4d57433b81a20555f044261e9413dd99"),
		new("item", "medieval_door_shared_mill_door", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d5d81dfe73b8deb72b8edebfc2d6ff5125539d53f48e4bc2d8ea2afc31b9e1d"),
		new("item", "medieval_door_shared_postern_gate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d8290acd6a5d951cce647067d17b1798c1f1bf6c32c75f33192ee76f7b06e7c3"),
		new("item", "medieval_door_shared_wrought_iron_grate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6dab73993274436c4cff15df58784ae626b8d996680849d527f70df64c4dddc7"),
		new("item", "medieval_door_steppe_and_caravan_steppe_iron_barrier_grate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bad467769b86c3da5590484d95c5aabf980d308bc03e5c98490678fe23b2fb1b"),
		new("item", "medieval_door_western_european_western_lockable_manor_gate", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "093efb2b30849e1d73acb7d48d4de090369ff7e584e6ba33201c6d2ce5138abf"),
		new("item", "medieval_drab_dyers_apron", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "400920cf08b12f1edac51baa627d05416bdc99e5d80584a20366f40a8825a110"),
		new("item", "medieval_drug_alum_styptic_powder_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb479320056e2b6612f6a2b0ecb277f47f5dd55466ec31d24211f4dde8732a16"),
		new("item", "medieval_drug_bronchial_fumigation_censer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ba18f8620f998f9dbb2d7429e70a4d47ec5aedd8f279339a9bfc78208be4a6d3"),
		new("item", "medieval_drug_garlic_salve_herb_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "04c21b8a588cf5e67455383c221a37878b4da49d89daeaa2a660a1d87f1c243b"),
		new("item", "medieval_drug_mandrake_root_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6d6eb4364b0a5ae9fcd2e653b59424810bb7ddba255d01bea651fbe25965a92b"),
		new("item", "medieval_drug_theriac_spice_electuary_stock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6c3a46e6cc741b6fc14c1baabf2f29880f5b0e8b28ce345b4b54611cf7c30bb1"),
		new("item", "medieval_eastern_black_riassa", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "eba438fbbc44048262814f65f9179db1e2f744d0355d54566db4e73dd8156183"),
		new("item", "medieval_eastern_epitrachelion", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "40efff389e3d73c8db718041b8dfbe0027a502c11ad0a1d4972868fa866a3166"),
		new("item", "medieval_fine_steppe_caftan", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "26a35a3b8a4a76d84f3d2d087bb8eb5ba0920826903c4c31d457ec59c7acda86"),
		new("item", "medieval_fine_woven_girdle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d4d8a1f582c46c161f3e1db45a29cb7b2c872afdb650921e2585b6d11a574f3a"),
	];
}
