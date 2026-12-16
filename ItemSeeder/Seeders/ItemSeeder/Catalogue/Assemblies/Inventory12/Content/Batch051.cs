// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory12Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch051() =>
	[
		new("item", "medieval_furniture_low_side_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "33dd9ac83437d3536b2d03742f93261f999f8deacf9ad79c0f48c3994556de19"),
		new("item", "medieval_furniture_low_writing_desk", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ddb3933eb8b74f06bb399e07a5e5114c358c01721eec175bb84b9712bb37f4e7"),
		new("item", "medieval_furniture_mediterranean_tripod_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ede9f8d5d000a1697a746b1e9430c27d115bcc559b03298ee964868944f74812"),
		new("item", "medieval_furniture_merchant_account_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "67034f012b64a8b7147bcaf2ab2a68b6c731b5de7f4bf92b9ea9d03f96f2d15b"),
		new("item", "medieval_furniture_northern_carved_high_seat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b2aa1af4c573ff00061ee266ec18dfbd6fc7b1c7527db797dfdeefee8f975728"),
		new("item", "medieval_furniture_plain_single_chair", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "56fff7c557ed1f4131c49db7097ac0eec88c74e13fc978199698f9ee6ab8ead2"),
		new("item", "medieval_furniture_round_floor_cushion", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9669a86657b1f6e583d8e3757007218b7925c437931a90a37a6258be704fecb1"),
		new("item", "medieval_furniture_secretarys_desk", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3dcaa001b3cd2c59024c96cbf5eb5aaf4cbe60d6c6331a2edf2319dcf5a4d6d"),
		new("item", "medieval_furniture_south_asian_charpoy_bed", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6ae5255a53b4c2e8a894709f021b898bdd3732636cd7277940ebd323a71ad689"),
		new("item", "medieval_furniture_stuffed_linen_pallet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e4ed9da576c2fcd78ead579d54f2fc09178d3ac3d95950f8d01588cf9ad41767"),
		new("item", "medieval_furniture_tavern_common_table", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2dc9165fad5aa7ed129787eb99ff9777020f3c48d02a0505432b7c4cb8a5b3fb"),
		new("item", "medieval_furniture_western_truckle_bed", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0ac067f8c5fb67889338d584ecfe6470ef7b086a657183c17e56acdcfdc1b9ef"),
		new("item", "medieval_heat_wrought_iron_brazier", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dc5f70f779594f046644e2d7e88057e4cc6a5d9fd106f14e29e85de3e51ac884"),
		new("item", "medieval_high_english_british_joined_oak_dresser", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f4c9de10cb7d3dfd96e1e69133e5f04559b77c5bf899fa10692de37b7a349e15"),
		new("item", "medieval_hindu_kalasha_pot", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ffc1842562b8f7837ff934a440acc5a8c4f17420d0ac99edcf6c446a03dd15a"),
		new("item", "medieval_hindu_ochre_ascetic_wrap", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "09388e12b2cca52927f1154bda3c04a9119ca3c56950928026b78de6c42b280a"),
		new("item", "medieval_iberian_pellote", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4fff56fa51d2b61a2120d0a0b2f5c06f2c848ba60366d13244762931d87da712"),
		new("item", "medieval_industry_stock_cabochon_blank", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe40fe3a629eb79dc3059ad1306d43d8efbbd4e284943ed397323064fdb52f97"),
		new("item", "medieval_industry_stock_hardened_leather_panel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "896e5ab0fc31effd97ba235d53a6521f3048b0a1b44d4072d36db68871ae4886"),
		new("item", "medieval_industry_stock_roof_tile_stack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d5613c15c504e4a28e6cf0181fa9b3b0197e41cd3716b583544b4f91fff6a673"),
		new("item", "medieval_industry_stock_sewing_thread", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a6b012951726a374d39088c050e1de232d0aa3d8abc8759b749901338a081d5"),
		new("item", "medieval_inn_workers_wool_hood", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "19c33d0e63ea45cb8eb79d9723df33213ff2b64340bb147810250c566bdf42c8"),
		new("item", "medieval_islamic_plain_imam_qamis", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "60f99b02630923fa36bffa2409288cbf91c6bf3e865732ca4b8291fb1ad576aa"),
		new("item", "medieval_jewellery_badge_copper_love_badge", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "309d51a1fb33ddf2293937b4c4053d6008f74723443ddd95d13214f4edacf1fc"),
		new("item", "medieval_jewellery_badge_mother_of_pearl_badge", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ecf166d1233c1996d6407e64c2a9be08ee712357bf76b8937078c7ed99f25c32"),
		new("item", "medieval_jewellery_brooch_enamel_disc_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bfb4748ce7ec7a78b1f095b83852338a249b2f58ff103c7165e6b66c09130b6b"),
		new("item", "medieval_jewellery_brooch_motif_bronze_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "558f918ff2a2a81d55abd759bdb26d1228378ad3e31fd512107e27271706bd7e"),
		new("item", "medieval_jewellery_brooch_penannular_silver_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0bc014f29f418347055c1eb7dd58fb551e009203247489b84f290b51b21bd661"),
		new("item", "medieval_jewellery_brooch_plain_bronze_ring_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ac35432f709f0179a7c0659209f8461db8bc5f7402b61024b1fd516605553604"),
		new("item", "medieval_jewellery_brooch_trefoil_like_bronze_brooch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "85f7af61b4233839a0a1fba97b5e45a9614e698b15c6770d65155d93a1eb0a19"),
		new("item", "medieval_jewellery_common_jet_bead_keepsake_string", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "78b36e4e21f042c1aefb49a856faa188a5747e48d4ae2111aa075a3a8ff64f2a"),
		new("item", "medieval_jewellery_ear_pair_of_amber_bead_earrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "51650e60a0bf21629c0b0c7f6351bac3158384f20a110e3cf5f837dd76c79b82"),
		new("item", "medieval_jewellery_ear_pair_of_copper_hoop_earrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "585b2a194d99ef8438f75c9c1418345fa4990075dbf50b5aa94e9647fef20cea"),
		new("item", "medieval_jewellery_ear_pair_of_rock_crystal_earrings", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3a3cf6e3e569a2e16ce1758effdd94f14d83567f06037676e9b8a47012e1be1b"),
		new("item", "medieval_jewellery_garland_dried_blossom_anklet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "991ffdb3d8c500700db457fa6a67a9a8b4586c8d25f32e0b3bfa093d88e1cba9"),
		new("item", "medieval_jewellery_garland_dried_violet_wrist_garland", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1944ce435d0adf621e18f0fa7246cd59611ce154c0a1089813c2f89abb1e9513"),
		new("item", "medieval_jewellery_garland_fresh_jasmine_garland", "medieval", ["medieval"], ["item:medieval_jewellery_garland_wilted_jasmine_garland"], ItemSeederOwnershipPolicy.RequiredRelationship, "6ce419b9a2d07bd39fb9113113d42444f17f84a26bb2b7cdf93f88f0936c52cf"),
		new("item", "medieval_jewellery_garland_fresh_rose_chaplet", "medieval", ["medieval"], ["item:medieval_jewellery_garland_wilted_rose_chaplet"], ItemSeederOwnershipPolicy.RequiredRelationship, "5507e229d22d755189d1c25ecc60ba78ec4827519f0a52342af462f23aa8a0a3"),
		new("item", "medieval_jewellery_garland_wilted_ivy_wreath", "medieval", ["medieval"], ["item:medieval_jewellery_garland_dried_ivy_wreath"], ItemSeederOwnershipPolicy.RequiredRelationship, "ee51ff61275eb5445eef732d3fb0a7481296707bc5ab6c9c61ab6fcedd122f8f"),
		new("item", "medieval_jewellery_head_court_crown", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "098cc0d8c4e42106731ffec60cf764e30c1fa512cf5cfdc5f0a7e43987830678"),
	];
}
