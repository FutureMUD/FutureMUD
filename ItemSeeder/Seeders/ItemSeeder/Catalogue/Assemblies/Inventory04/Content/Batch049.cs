// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch049() =>
	[
		new("item", "industrialised_weapons_police_military_0188_travel_helmet", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d0cd52351c5a212aba4fd2523d8f2af7b01e0c0d5d6b307480940ff23c4dcbb"),
		new("item", "industrialised_weapons_police_military_0194_utility_scabbard", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "e846af957506de33744df254a95647be9400d8b99a87a08fb2372ee98015259f"),
		new("item", "industrialised_weapons_police_military_0222_compact_holster", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "412dc054711371368f252bb9e7042d81b600ce816c47977a9bbdbff490af9b35"),
		new("item", "industrialised_weapons_police_military_0230_compact_signal", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "f13059fd815555c628d61a31e9485a0a735877d443eea6dfa89cfaaeb3fe4c31"),
		new("item", "industrialised_weapons_police_military_0240_heavy_duty_signal", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "547dce1ebd754e28626c103435456037d7f211741de208fb9f6452c85dcad0e1"),
		new("item", "industrialised_weapons_police_military_0243_folding_baton", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7a7ea3f85239feed44c8aac8f60bf271a64014532161da671409cfd6cd743bb"),
		new("item", "industrialised_weapons_police_military_0255_portable_cartridge", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "9bdfadb79a0c8f8f4cdbc589b02775a6ff2802fa66e37f41aca3827c203a145a"),
		new("item", "industrialised_weapons_police_military_0257_portable_shield", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], [], ItemSeederOwnershipPolicy.StockAggregate, "21d0c4ff497e9352f0c134df765cbaa4410e3e838d9e52484eb6fc34b7e9b015"),
		new("item", "industrialised_weapons_police_military_0270_workshop_signal", "shared-industrialised", ["industrial", "information", "modern", "nuclear"], ["item:industrialised_weapons_police_military_0001_plain_scrap"], ItemSeederOwnershipPolicy.RequiredRelationship, "7e0da0e4c1ca6634f60b1139e686edc955fb1cff888de2efeb15951668ce06f1"),
		new("item", "jewellery_bronze_ball_earrings", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "35580bbe1743bfbffff1950f52cb8915577b81eba440e0ace4a0c488fdda052d"),
		new("item", "jewellery_copper_bell_anklets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "257159c15fe95f2e2c99d9402a6ecab939dfe7fee5f2e292ee4677535441df6d"),
		new("item", "jewellery_gold_agate_necklace", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "42d6802266902f51e431d07d47336dd2d738a47dfc31afc43361a795d0a21f39"),
		new("item", "jewellery_gold_bird_drop_earrings", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "95e1999834f2efc1a49771af2012e691c99a18ecc1b96a126ada5291d8452125"),
		new("item", "jewellery_gold_glass_head_earrings", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3c97c0483ac16f6226942ee9f7b2b0b5e050e2e7654948ad82bf08879603cd2"),
		new("item", "jewellery_gold_lapis_bracelets", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "83f829410a3d817e4c2e9f633a6c5690e35b8fbab5136226bdeeea1dd0372e13"),
		new("item", "jewellery_gold_lapis_scarab_ring", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "73bb05b1a268d11623f6dccfd420f165555f8faa9d875798bdd8ccbfae0cf8d3"),
		new("item", "jewellery_plain_bronze_brow_band", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3ea2c4cc0e38cf1489962799b762c87169f833abc7be4e7a2f6c9e4cf7a9fe58"),
		new("item", "jewellery_simple_bronze_torc", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3cef8a82a7e6b1a3fe482000efc07e691cf9040f4ab2ce2f03319f1ed27960a"),
		new("item", "jewellery_turquoise_bead_headband", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "65ab445cf645eb65b4f83f8d45ad1af8584cafa526f80fe2d74a0865d65b27e3"),
		new("item", "medieval_barbette_veil", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "129ed4a5265941517b559f60eac342c3ee8a854334e21ec8566c9cd69b871981"),
		new("item", "medieval_cotton_wrap_skirt", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f20e03bd19e2c3daac63b01d0dda692491a40cd2a6286cf65c7d4fd74bb2d8a2"),
		new("item", "medieval_daoist_cloud_sleeved_robe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "83d0564d7763de6492ce889249059f51de6a0d2722eb3a875ee5ac04a12307d7"),
		new("item", "medieval_decor_embroidered_wall_hanging", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "809afbeb94f9ba49785f3a345e8d55bd64aa907ecc22aa9ac3c18fe6a4627b66"),
		new("item", "medieval_decor_islamicate_glazed_tile_panel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a30748d7d9750363cc7a10b83ee8bee417bb2cb7fb8263b707d55ac41a44fc4"),
		new("item", "medieval_decor_narrow_hall_runner", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f621e373ba41cda8b6ec94d2d5bf79de63b2d5d03bede0b8f4f2ef05e3ba88de"),
		new("item", "medieval_decor_plain_wool_wall_hanging", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7aa04eea748134e0d1ec1b346d72c1e82c14bd91749cedba96441338acf96b89"),
		new("item", "medieval_decor_small_chair_throw", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "32286cbbe5aa351148f123bf2de40c1d04cc9f41a4b9dfd2d6d40cf938a2124b"),
		new("item", "medieval_decor_steppe_leather_tent_liner", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a7b53be0ea52fba8f03f8dcfc1a7b21e843d15e0ea8a855c0c44d3a8e6879340"),
		new("item", "medieval_decor_wool_stair_mat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7eae90718855936894328c29d616bc887600b54d82be1745cebfb6b8f2ec6716"),
		new("item", "medieval_domestic_alms_purse", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c84105883f6c3ed22efd519c5ca149f9e582fdd6077c3f38ab615a5352cf0bb"),
		new("item", "medieval_domestic_beaded_purse", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1c7fb71c185bff87abe9097ee737e4e4cfd73427d1db3c6e71f693435a33372a"),
		new("item", "medieval_domestic_beadwork_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "59cf035b63c0dbd4ff97d2a9c12ad208ae4740ac1ca0d96a07bb31c93b3b5ccb"),
		new("item", "medieval_domestic_beeswax_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c34a9a2aa2d02a8492d6d547c61f86e80e71c3a60d0ca2c02f50602d0bb2ff94"),
		new("item", "medieval_domestic_charcoal_dust_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a043cafe90fc31e0f28a192513bd4bb5a2beb18a6b7df4fcf83f8cc9cc7a0fe3"),
		new("item", "medieval_domestic_charm_pouch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "71e1c21a2c2708820540f0cf41f67847eacff6c24b8925b93917de82c405447f"),
		new("item", "medieval_domestic_corner_cup_shelf", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8fddf06ab44706b4df356a03e9e364fc1b22ae56573ef6e2dd672184d081467"),
		new("item", "medieval_domestic_cosmetic_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fba0a6fbc52a9a37ae1c8be582d03fd96672cad721559f2c697cc23d508d13d3"),
		new("item", "medieval_domestic_desk_surface", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d34d87c00ecdf0ff3fbaa86622f0418399833c79b8bf3d31a240f4b8b96aca6f"),
		new("item", "medieval_domestic_drinking_vessel_sideboard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5f26b9d0ccc0243083a672e1cbf19b83ef6601fe09a3f24b90931783a3b7188f"),
		new("item", "medieval_domestic_firewood_niche_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d01527581cb110abd72b49efd58ce9f53e4e5654f0d31b3ddba988cc78f4709a"),
	];
}
