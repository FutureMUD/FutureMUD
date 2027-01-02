// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory05Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch051() =>
	[
		new("item", "medieval_religious_open_devotional_shelves", "shared-preindustrial", ["medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a8cc7814ce718b42cb759d124eafe223760ec67a8a3dd7bafb511de70587dbb5"),
		new("item", "medieval_repair_joiner_repair_chest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "401c6923d9998b15024e9b8925245c319db153984e80eaa4c6c92c2dd0755909"),
		new("item", "medieval_rus_novgorod_winter_fur_purse", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3c21d1ebb5aec987287927a1d384156b268a540a14649b4f605a7b81c646e13d"),
		new("item", "medieval_shared_brass_keyring", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0e2e004a5cf98b5b5c63dea6033d7feaa40bb68cd14f4376e67b14baabf0064a"),
		new("item", "medieval_shared_coffer_hasp_latch", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f4dd7ae7620bceb47a793637a656a9191736a34438d7cab3259acb17fbdf004a"),
		new("item", "medieval_shared_compact_box_lock", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f18e7c2a5d70c00d06457c5515adc59ca219428a86b8d4425506dada98b5a448"),
		new("item", "medieval_shared_heavy_gate_key", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "fb60c2d1f67a6d784b8df34711dfd148312d64ba38c9a72de8a25fa8700042d3"),
		new("item", "medieval_shared_iron_hasp", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6e7c856f0b2800938947daa7ef71634aa4eb857543180ad1aed13c0195db70f3"),
		new("item", "medieval_shared_linked_key_chain", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aefb5a7a7daf63689754651dea63efdf4c266f3fea7260ac91d6e6cb8bcd2651"),
		new("item", "medieval_shinto_white_joe_robe", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb3aed6e8dbbb7945714d5d8936f1efa9645b3f20f8acef65999274ff7eff929"),
		new("item", "medieval_soft_leather_shoes", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d8997ce1a29e790ba4ce4d00f20659eb6dff7535d1a679c852fe1d3ccd7ddf7"),
		new("item", "medieval_steppe_pack_chest_key", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3464c30871e395e2616f5e73dc03d4d4db1f96e7bcfe88d0eaba551ce130e6ec"),
		new("item", "medieval_tableware_brass_drinking_cup", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0cb6b9a8dd0ca28e516f7ad4e0d80664d49cab593cf7c4cdf83122b00f334baa"),
		new("item", "medieval_tableware_brass_tankard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "043f01756cfa94cd6fd0ab0e41f666bbee78558699b51e286621c4d4668805c5"),
		new("item", "medieval_tableware_covered_waterskin", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1400efa0dd3b0c3399b2f313bb49420a71c77db511bf43c59c28917922ae33dd"),
		new("item", "medieval_tableware_earthenware_bottle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "184fc5861b7bcba8fc098919f34cdba23d36c42f574c2b3e334a347bfd172e07"),
		new("item", "medieval_tableware_glass_beaker", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7041a8d6f02fd42f40dc75454978e18e70cbb5920548d0b7166f86165f1afb73"),
		new("item", "medieval_tableware_lidded_stoneware_stein", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7cd3ae05b88b79bf7867f668fba8ee859cf5502eb4650b406798d1d6101575eb"),
		new("item", "medieval_tableware_oak_tankard", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "361b8868ea37741544c8941ed16e69b66894f0460b323ddf963e4a2a2762346d"),
		new("item", "medieval_tableware_pewter_serving_platter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "dfb25fef67415de6b39f9c625592f35651076359b3c4ae738257d5a6538a9fbe"),
		new("item", "medieval_tableware_porcelain_serving_dish", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ca45bd151a5d38330d40628a99fa7ff18dfaf5e45adb4c7ae6a3d64c8ccd22e"),
		new("item", "medieval_tableware_rinsing_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b32da4146058ce01a6d626f35088986d619ef653d72152a689ff6bb83d2c8d87"),
		new("item", "medieval_tableware_shared_east_asian_bamboo_steaming_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "de2fef7bb256697b1ca1bc91f3f410b1679521b82014f03b78bfb9d75605cb61"),
		new("item", "medieval_tableware_shared_east_asian_covered_food_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4a79d9b5073fe19b061286157167a128b789257592d5d8e17a5ac9033e79e04a"),
		new("item", "medieval_tableware_shared_east_asian_porcelain_rice_bowl", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc78648b9da09c6a2d4103194c72dec9485a8eb286933ef96fc4dd9259248508"),
		new("item", "medieval_tableware_shared_steppe_and_caravan_portable_cheese_tray", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0b4b2a72384c717d549a1f7d029d4a7344cce0a9bcf522db1557b3c54acb64bd"),
		new("item", "medieval_tableware_stoneware_porringer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c3d865dbc5f8fcb23547d20566ba3a6cf5406f0486a744555f0e39f767d9474d"),
		new("item", "medieval_tableware_tall_ale_beaker", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca28290b89ae07b1461d3c84f07e42416177fd8ff65191afd9489f757dd47001"),
		new("item", "medieval_tableware_terracotta_serving_platter", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "21987cc2e4e6ffad75140c348f17e2861a1c033446e29d6a56768a69e1b61b4d"),
		new("item", "medieval_tableware_wash_ewer", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a6a88edef6178e4033be03f03f54a7d17dc8d17139197535b60e3481760243a"),
		new("item", "medieval_tool_block_clearing_chisel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a10f99f198ff0eecff773765ecb50d810d59baf463f104c16d5304fe99b9666"),
		new("item", "medieval_tool_butchers_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c78cc49569ea788ef48c6607ce49314e1fd0c37393f58a77db283732bcab1326"),
		new("item", "medieval_tool_dye_stirring_pole", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "87dfb639bc89330dfcae33d97e8a894c2d2c123c76fb877390725a1a460cefbb"),
		new("item", "medieval_tool_ink_dauber", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6db08c963cd12d6246b7be2345813b39aaee677c6004faf34fcd3a90048fd2d6"),
		new("item", "medieval_tool_jewellers_burnisher", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "649115398e8954981c12fe984008e8e0faa81153aeb2c4b09bc1da503be6ebc4"),
		new("item", "medieval_tool_mordant_cauldron", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "af164b643a57a46a7f6919984427909c9e21014fd2c1efe5055348b50d0e1e5d"),
		new("item", "medieval_tool_quenching_trough", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "18a304cb47d27c9b36f23fa18fdd8de68241b1f1957f36dae4a8021d55dc33e3"),
		new("item", "medieval_tool_tanning_paddle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "649f80804a922e7049a15bff0ab389eb8e318b299b38f17c359d840d92d1139e"),
		new("item", "medieval_tool_wood_chisel", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4142fc26fcbdd8726a294b2c273b8ab81148548768c6dcd0ba30fdc7eeb49c91"),
		new("item", "medieval_trade_apothecary_ingredient_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "aff12484d2663f7511c32061d5f4fd9cbf31adbc03448441d4c9e35f5c2e1b6c"),
	];
}
