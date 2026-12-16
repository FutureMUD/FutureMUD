// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory00Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch046() =>
	[
		new("item", "industrialised_weapons_police_military_0136_ventilated_magazine", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "5dc32aee5511abba568874fcf7622163ea9a8ae7ec159100a003583e25ad7edf"),
		new("item", "industrialised_weapons_police_military_0137_ventilated_shield", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "72c138618b1c1504e5a630f78d9ecf47729671c10384aa631e586f735e8e59ec"),
		new("item", "industrialised_weapons_police_military_0157_field_shield", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "17ae20a40635145be60e1277ddba1a499c8b5480b012a5305c1ce53e88fc8e2f"),
		new("item", "industrialised_weapons_police_military_0169_countertop_pouch", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "7d843ec5e25f46ae1fe3424a1f398dad8f2ae48d477f7dfd731869c5fac21c7c"),
		new("item", "industrialised_weapons_police_military_0173_wall_mounted_baton", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "fcbb588384d3fdf0d7ab060b38b2341c270ed0d6b9e3b7875981be90d6adbd1c"),
		new("item", "industrialised_weapons_police_military_0191_utility_scrap", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "04da2deebe0d2254190a55c90d21198ffa0d07e97f6dfd95f99b5dd957a9ded1"),
		new("item", "industrialised_weapons_police_military_0205_plain_cartridge", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "2beaa73dceb941e9ab17c403f096188fd10b9942c35e83e222f9dca57383d52b"),
		new("item", "industrialised_weapons_police_military_0207_plain_shield", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd4ebefab26c0244dd475376a1828b8c5af3208aedc1b8a1677f765e0e7d6e81"),
		new("item", "industrialised_weapons_police_military_0215_reinforced_cartridge", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "94ee22476491dac88981b663779ff4bb8da1faf92d0b08b249cfd1eb2824d2b3"),
		new("item", "industrialised_weapons_police_military_0216_reinforced_magazine", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "b6edc773dbb0421d30467297d234e3c02783fa75ec34499d4b6276194f7d250e"),
		new("item", "industrialised_weapons_police_military_0233_heavy_duty_baton", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "4ef55c659d50bd67750ed4106800fa723ad04ded75029e04df0bb4b7cda85662"),
		new("item", "industrialised_weapons_police_military_0256_portable_magazine", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "66fbbd8e43e70a38ea6572e8a34ac347071d3ea1b08e0270afa2848ae42dcda9"),
		new("item", "jewellery_bone_dress_pin", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d2888de55f6c2f1c452e01d3e7c3ea8f635fb3dddf8b54203e12d197b482b20e"),
		new("item", "jewellery_glass_pendant_necklace", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "5bc7d23b456e99fcf06d68e2f826e09a72348bd48e695946019f23facc8b44f3"),
		new("item", "jewellery_gold_boat_pendant_earrings", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "161756b47488de37ea8dee231c195ae47352afefa58605fd61870e623894aed2"),
		new("item", "jewellery_gold_carnelian_signet_ring", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "e36ba75ef7da506b44d15ea5ec58f0cc4ac649bba231ddd975cdb9aa95e94c5c"),
		new("item", "jewellery_gold_filigrane_glass_necklace", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a66c7083c319d153d678455c92099a77e213fa60846ef1ae8a466f904c0aa63d"),
		new("item", "jewellery_gold_foil_amber_necklace", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "019964975f5ed878d014b410146fa0bafaf02c82955d53855fa2174851b7f1b0"),
		new("item", "jewellery_gold_lion_seal_ring", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "521fad66f24db63e23a53412fea67d475193505fd9bf4117c099a603123c1d21"),
		new("item", "jewellery_gold_quartz_disc_earrings", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6270fc4503eb1f7c5ffdb5a532ea56de281a622da0ecc3c22e96a5e00b1b1249"),
		new("item", "jewellery_iron_signet_ring", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9ded773c08945ae76ef6764613798064f8d842439ff54bbde5877df3ff6c3777"),
		new("item", "medieval_buddhist_sutra_cabinet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "643498a27038dea40f5bd8c3fbd6d20587bea33cfe36887d6c443b99c6f17d9c"),
		new("item", "medieval_christian_iberian_olivewood_document_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e12fda46e648d48fef5a6bb7402a0358b076751a07b95b992647d3b1212daa9e"),
		new("item", "medieval_christian_iberian_olivewood_linen_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "84323b79315b8eed96ed2c08673173a98129b05d2818ea2438b307443915f659"),
		new("item", "medieval_church_holy_water_stoup", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "70bbf6e4517af4544b1078cbe0619d7cdef9be88f7aa86048bbd00cee16c3450"),
		new("item", "medieval_church_rood_screen_panel", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e08fba09567a836caaaec780a5888ae47898e516e89dc7af7a341ec6cba8e602"),
		new("item", "medieval_cotton_turban", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "72da4489dcffd3560b843de4d14a964d7d6df400b396b4cce291ca0fdffbfa90"),
		new("item", "medieval_decor_east_asian_paper_folding_screen", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3275b1beee81c74b4d2d16dd6e4db86c27c96feebc584bf946d61f877329cc3e"),
		new("item", "medieval_decor_felt_floor_pad", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "681286468f71c66f3dd29fe2ebb3acbd3af0b59d8e68379812bcbf2ed62f815b"),
		new("item", "medieval_decor_hearthside_rug", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fc5487620921b46dc8645900b398f8e3979b2977035d46e6323465c9ae3fc5f3"),
		new("item", "medieval_decor_islamicate_geometric_carpet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb7cefa9e7ead4432374e25fa7080508835da58211d2c00c652dee7bd1485359"),
		new("item", "medieval_decor_islamicate_silk_room_divider", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1f58fde359ab2d819842ea3694f0fa95e76839115d76301bd883a2d847fd6d3f"),
		new("item", "medieval_decor_steppe_travel_room_divider", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c0740299d4ee5cf496a2c32737db737a41f43ba9e73757a0ed4e99a4db95a47a"),
		new("item", "medieval_decor_western_wool_dais_carpet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e82154b9c4ea18eb8e68e64ecfbc35556e3668b5b9fa26cde43edab9c0b2a002"),
		new("item", "medieval_domestic_bamboo_back_basket", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "18cd8f701aa31eac8180c87d807ca04249a8e26187fe556f5fa2edb8e6421f5b"),
		new("item", "medieval_domestic_bamboo_quiver", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8de1c2ab5eb2df5b1edb41c85c8b9a2647407b327a7bc6c1c711dc387e8b040"),
		new("item", "medieval_domestic_bead_sachet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "49c80e8c9f1be75169f8773a566b58a5edfbd941222f34aae698c5ee25f70286"),
		new("item", "medieval_domestic_bedside_night_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2235eb7b6d9166d7f4135e920145fec9eac2c935550e659d8a5220e6db58201c"),
		new("item", "medieval_domestic_belted_ring_purse", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "8b435ca7d080e2f8d72d172d36cc54e597f5e254cfbb70e950743fbba96c9e95"),
		new("item", "medieval_domestic_bone_lace_case", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5c02466cc53da747199071f1a0dc4644a4824148f6edb11b4c6155f55fe5a36a"),
	];
}
