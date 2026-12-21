// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory04Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch029() =>
	[
		new("craft", "household/preindustrial_kitchen_alembic", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_kitchen_alembic"], ItemSeederOwnershipPolicy.StockAggregate, "bee845db2130d02f91017e302bfab428cb43205665085b4c13dbb7c8f12014be"),
		new("craft", "household/preindustrial_kitchen_frying_pan", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_kitchen_frying_pan"], ItemSeederOwnershipPolicy.StockAggregate, "e8fd6ee1b651cc27109650b260579de97a1663aa9df6a38275f3d5fa3c9eff79"),
		new("craft", "household/preindustrial_latin_antiphonary", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_antiphonary"], ItemSeederOwnershipPolicy.StockAggregate, "afcba34c167fa3da60fec3e2df8f054ebb55ba995b9f591e2ecac0d8ecf118f9"),
		new("craft", "household/preindustrial_latin_cruet", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_cruet"], ItemSeederOwnershipPolicy.StockAggregate, "6ce495ebe2a8772e170dcbeb522d06a1084d463b2e824f83e9216c8d6b854b40"),
		new("craft", "household/preindustrial_latin_pyx", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_pyx"], ItemSeederOwnershipPolicy.StockAggregate, "eb647bece286b099de79578bc4d7e569c2119e30dcc4b3043718c2c1bf15fb33"),
		new("craft", "maintenance/drawknife", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d2f5c877c2a4463fc1e0f0b171feb34791c4bbf69fdb790819e34b40364c0309"),
		new("craft", "maintenance/tongs", "crafts", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "defe3334869f47fb38077363e89efb695c375ab7ef2b5d5999ee023574ec36b1"),
		new("craft", "staples/braided_bread_dough", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_braided_bread_dough"], ItemSeederOwnershipPolicy.StockAggregate, "2cc3ec9b0e91bdae454ddb6880a7bac0f8de2bd0fa82575220f9f89cf3ec96a8"),
		new("craft", "staples/pan_fried_bread_scraps", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_pan_fried_bread_scraps"], ItemSeederOwnershipPolicy.StockAggregate, "caf7c93bf0f5579eef1eeda36079b6cabe0d54e46621400e6fc741af215a8add"),
		new("craft", "staples/rice_porridge", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_rice_porridge"], ItemSeederOwnershipPolicy.StockAggregate, "5c539f7dbacd2c341620f0b5dc4271fbafad192f1da5f2a55da209ab27fdbc6d"),
		new("item", "adjacent_antiquity_cotton_wrap_skirt", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f7707f8611480f618ee98520c0982dd740d9ae5a8868009ef3b91e7766d996c"),
		new("item", "adjacent_antiquity_felt_riding_cap", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1d41a13416077e11a8b0f0f041071c9c517f7afbdf255cdfe79fc7b66042275a"),
		new("item", "adjacent_antiquity_fur_trimmed_caftan", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "517b7ead3b5666ea69c14ae721112e04a1b821ffd3f66ca3ae21319b7aa54e42"),
		new("item", "adjacent_antiquity_linen_scribe_kilt", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb8ac2e2843ed57bd0d6becbdbbfcd78e7b7c43f8c5dd69896763b6d1de29250"),
		new("item", "adjacent_antiquity_long_felt_coat", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9b9e89a8aedc9043cf59a7755861cd3d8ffa7c29f6c7b1782f9d2223610b685d"),
		new("item", "adjacent_antiquity_open_riding_caftan", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "84a7140890186861d033d8227a03dede9e9acda57f7063a08a5fe2eba8e36aca"),
		new("item", "adjacent_antiquity_tasseled_linen_shawl", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c55f53dd38e8bf08bb813336e8b640d9025ef462963b680f3361f049ac6b6978"),
		new("item", "antiquity_accessory_common_dagger_sheath", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d6de0068d142c635a9b8ffb0cfd3f56b4db734d0922f2457c2bedd0c71a75c45"),
		new("item", "antiquity_accessory_common_sling_bullet_pouch", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b8830e95f33266806ce1b5a570f1bac2f2c62de9c42cb0b79c4a490a2492b20c"),
		new("item", "antiquity_ammo_common_broadhead_arrow", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "837ac3d3eafb27a3354589271f9797cb189b1eee8c1cd09eb777e20e17181053"),
		new("item", "antiquity_ammo_common_stone_sling_bullet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "737771c85c83c6e0c0dfcdee64f1629df885d5464e9d0e7dde9eb8b6c12728c1"),
		new("item", "antiquity_anatolian_linen_arrow_cuirass", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9f166f708e09b56696acd4ea90252879b6d810cb146e387c1330a5bc2b66102d"),
		new("item", "antiquity_bone_stylus", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "ffb85fec7f0ae9f862a0905866e188b811697a936dab706d1ce90d55968eb230"),
		new("item", "antiquity_bronze_adze", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f4910fbe8a3ba2ae881cdf3dee5886474a77a6232e07a448699dd3f4e2d97984"),
		new("item", "antiquity_bronze_cista_box", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "a0a132a81aa6a310fffe6ab05648f978dfdf70aebf01b57189eacc014bc37c13"),
		new("item", "antiquity_bronze_portable_gnomon", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d8641a960906100992a32de2fe58c027c4e1199bb4be90b926525b41d01cc12e"),
		new("item", "antiquity_bronze_scalpel", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "1155723319111234dc07441634b7a2974dd2f2f974d09d953a02e321c02df6a9"),
		new("item", "antiquity_cargo_sled", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "839ed0eda53af451f7ce7f5b9aba15a539ad5749b291c3534330e75db5ff2759"),
		new("item", "antiquity_carved_animal_legged_stool", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d27a7153601f63c718b10a82348c3cdbf0eee4a22f6b2daca8f082fe54b1720d"),
		new("item", "antiquity_celtic_dyed_leather_scale_vest", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "dfb9896a8cf7d371552467a5ab8ca225f0a19073a14ec10cc153512f3d1b2a41"),
		new("item", "antiquity_clay_knife", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "22189b17148d54b43a166380f56fd2879d3f76ba638ab304f24e02e69d41bac0"),
		new("item", "antiquity_clay_tablet_envelope", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f035d9d41e89c1e8fc7aa1837121a94cf49af80d4721d3a6c085052b572c2886"),
		new("item", "antiquity_egyptian_padded_linen_war_cap", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "32a5d4aa96699c4a723f5509b5e89eb5dd2360de6c706e8c83bee256e4bee41c"),
		new("item", "antiquity_felt_mirror_pouch", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "bd5068b59ecd98ac6917ada3729b9953c865cc48886a70902d96d445ab1a8eaf"),
		new("item", "antiquity_felt_tent_carpet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "d3c5a234d64049a8e58f09357b840e78b74f401866598428e00f5edbb4a79ac8"),
		new("item", "antiquity_fine_bronze_lift_key", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc8a59dcac22528512b51d3513fe325e7be4e1b1b3430983f86134545f74f97c"),
		new("item", "antiquity_fine_patterned_coverlet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa9d192f14baff8535e52a1c7ca4f0c12a48abb70af54ef24dc408b697bc9b1d"),
		new("item", "antiquity_fine_wool_palla", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "37e530cad9a63fd556d56b89fccfd734116f333ebc64193b88831c7814a0267b"),
		new("item", "antiquity_food_anatolian_porridge", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "191e804761ed6d5c2b78a8079d13be5e6f95b84933e53a0efe063d3b0785674d"),
		new("item", "antiquity_food_celtic_flatbread", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "f4a3bd48008b2fa029b6bc2c46761970eb999353b4fb2295465c15cc04eab46f"),
	];
}
