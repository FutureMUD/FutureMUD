// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory10Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch053() =>
	[
		new("item", "preindustrial_door_lockable_store_room_door", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ef5ee8f182fa99ffd27c5b794ca0758ff85a0c2d0edf272dc7ee3eeeed976fa"),
		new("item", "preindustrial_firearms_touchhole_pick", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4b9d7ab5f5f3b6273e3b9f73d04055f71d18ed0b4738a2714fe3dc66039e1ccc"),
		new("item", "preindustrial_food_ash_preserved_eggs", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "785de22c3b9eab7b71726daf1c90514db63204f4fb7d4d3044936c3097197671"),
		new("item", "preindustrial_food_barley_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "60cb1e8465731692d9fd7abadf9d0b9f24d66894184d800805b63e98a63e9320"),
		new("item", "preindustrial_food_bean_stuffed_cabbage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1c351bf73bacd1163b9b371fb96b75d6c8ca29bb0aaf8b1f104768f9adff61b2"),
		new("item", "preindustrial_food_beef_root_potage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "da33171e028bd40469196ebd052db2760ba8b02542bcbc751fc3d41db5eb5771"),
		new("item", "preindustrial_food_beer_barm_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "185f97a158daf926c810e15057a3432243083e20cf5d28c4c37d0f129c56f03b"),
		new("item", "preindustrial_food_beetroot_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0739e7e42a93a70face5a1fbf810ea86cafbbc8f16bcbead6007cd1cdf6e0c5b"),
		new("item", "preindustrial_food_black_rice_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "73a7908ea4445280b288ab375ec17b11f25bac5ac1084f061f7ba0a9ec407156"),
		new("item", "preindustrial_food_boiled_fish_livers", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "668d80805f9b887884240adac8087ac11a245c425218b92761f13e82eaa25586"),
		new("item", "preindustrial_food_boiled_garden_vegetables", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "00e13f63d50244f4f75de53ed03d8249f84163535dead044660ee59ff0535fa0"),
		new("item", "preindustrial_food_bone_broth_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "190225b9d7375ef2d793e00aa41d2fe5b1e2e20430a50010ceba8a98feff77aa"),
		new("item", "preindustrial_food_braised_sweetbreads", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1acb2916d7ed8b7c6f84b115dec74577594dcd8873d9c87b8a55e59abdd35415"),
		new("item", "preindustrial_food_braised_trotters", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b9eb2b426df8e5df9e7a61fe6512b370542cc1f8ba60d7306433eb50510bf5a"),
		new("item", "preindustrial_food_braised_young_gourds", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d483d1499ec357d4756b1b0f5dccfd42cad6598e0c27398330e9348921eef080"),
		new("item", "preindustrial_food_bread_egg_pudding", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b7269c14c7b8f6aed8151457a897f936fbfb5dd4f29ad2d941a803d70472e935"),
		new("item", "preindustrial_food_broth_soaked_grain_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6fbb6b638eba675cf718e4518916bc660c852154b014c6944ff2375b23d69c4f"),
		new("item", "preindustrial_food_cabbage_leaf_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ae8935444ab1747c4c25f4149fe2e78bf270e5ad3ac3734e8dda7aa03f3515a9"),
		new("item", "preindustrial_food_cacao_confection_base", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0949c588ea7bc9d8ecd863d09d881c683966e6c4491f4da87d52259dc04fa303"),
		new("item", "preindustrial_food_charred_asparagus_tips", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "be70d5246804e906f9b7779028defcbcb9dd4c26f9799cfe8e90764117b1effa"),
		new("item", "preindustrial_food_chestnut_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ac86d9c5aa2249b3eeb2dfb2e9d609cebbc1849da3a154d34053c6fdd1679d9"),
		new("item", "preindustrial_food_clay_baked_fowl", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "654102bfab1549ffe5c010e32c47a6b3e52d45287994ab2276c33eee4a1d4c04"),
		new("item", "preindustrial_food_cleaned_fish_for_stuffing", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fbad881df5b162aa5387cb610d2d7c55b7f909d4ba6445e56def5fd2ad5cab49"),
		new("item", "preindustrial_food_cold_smoked_fish_slice", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a862ce6ae2af7f93551ab596f7d02d1907e03c9bcfd97517338ea27b7ecf2637"),
		new("item", "preindustrial_food_creamy_fish_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d21996ab1d8dea001721813eb25f9e05709a4aaf73442f67d83a320aeddcbd3"),
		new("item", "preindustrial_food_crisped_ears", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3260f925e03e5164aecc0ec28de99531c0a8f215897ae57533740dee3a2f4ede"),
		new("item", "preindustrial_food_cultured_milk_clabber", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c6f8ffa0075599c03bf4a216056faf227943e16933ef22eaf886ebe316c12a25"),
		new("item", "preindustrial_food_cured_meat_ends", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "664959fd39279f0fe727e53d281fbfd6469448129d1081961a14c44672c388dd"),
		new("item", "preindustrial_food_date_braised_lamb", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8ee4902dde1e474dc44f69bb3b6738d8343abc76b2159172d7c2258f7f9a637a"),
		new("item", "preindustrial_food_dried_gourd_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "af8f0caf8fee91a567e5583da055a74b803bdd83229d75769f464aff96cd7664"),
		new("item", "preindustrial_food_dried_rice_cake_slab", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3da6f39052aee9b64a190f4f5dd07ff0b91e2e25ff2dab88142c289fcad8e9b6"),
		new("item", "preindustrial_food_dripping_short_biscuit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e8020e6ae2c709639d7f10060fb3a576cb95a34958440626aea9434993a7d711"),
		new("item", "preindustrial_food_egg_stuffed_fowl", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "85b204bbd24419014dc3a6930253234e5f060668e6a2f466119482704bb46c3e"),
		new("item", "preindustrial_food_extra_aged_cheese", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a9d4043bba7ba575c8654b6689b356dffa2fac7e71692a3efd120c2b6ba30628"),
		new("item", "preindustrial_food_famine_hide_meat_strip", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b95d4e6d00a9788c8fa91314066d262d4bb6d2ebee23cc9454d77cf8b914eb00"),
		new("item", "preindustrial_food_fat_bound_toasted_grain_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3e9fae045672f8eeb6464ae71f3f292f245f3daa47eac8bdf150c2756734237b"),
		new("item", "preindustrial_food_fermented_millet_flatbread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "215ea050dae81d9d92825502a882b5f9b265f49891f4faa01cb6379b3652f63c"),
		new("item", "preindustrial_food_fish_leek_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "12077f41f168c1382d4b655dd1bfa2057242922c62270e38fdbac95c0e0b6535"),
		new("item", "preindustrial_food_fowl_skin_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5b4b5e164d11a401578a722aa5c657efb89552bee55f40607396155dcfc48832"),
		new("item", "preindustrial_food_fresh_citrus_segments", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "acdc0640fe19cb0ded5540f890fd202d8442e1431bba4831383a04edb823b626"),
	];
}
