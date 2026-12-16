// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory00Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch054() =>
	[
		new("item", "preindustrial_food_grilled_tripe", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a5d97e49c394ee6dc71c307fc97eb1ff34c987318fe9f14b4096d41511f45a7b"),
		new("item", "preindustrial_food_harvest_grain_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "536b416556bc0b8a9c74e48f3ae49ac1bbd73de43df34f22bc5347fc4a4bce03"),
		new("item", "preindustrial_food_heart_skewer", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4f6d5454d17ea6909cda6081a092c998be7f88c32ca340bcf3354ac615e0d51d"),
		new("item", "preindustrial_food_herbed_meat_paste", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "58a0aff6c9ae51b5a857a5c0eb4aac30a14e63368a38982dbc043b33102760fd"),
		new("item", "preindustrial_food_herbed_strained_yoghurt", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e28e15b301439b104164ca47f8c2833d5cca5925fe69b487a52761d2cebd5ee2"),
		new("item", "preindustrial_food_honey_custard", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "43925fe43cb7719a12eb994b012651a547eb069b9a6b658ca15fceab6aa1d814"),
		new("item", "preindustrial_food_honey_millet_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fe25fea1c734c2f6010f2284460fc9f4fc3a8b11ff7d6dbd2b40701c2619153d"),
		new("item", "preindustrial_food_honey_nut_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f967116988ec75c2a1ff79c2d1620ec3fb3b73414c3d916a4e67db7870db5e91"),
		new("item", "preindustrial_food_honey_nut_noodles", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "98a1784effd78c6191467c19b5f2ca6298404802decab97dc43ffdecfefaf23f"),
		new("item", "preindustrial_food_jellied_beef", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e3e9c2bacf551e493fa3f0d02b5bad6366b85f84f7a9134db481880e2a1be39b"),
		new("item", "preindustrial_food_knife_shaved_noodles", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3127fa0359deb656d9e0f4b59311b0caa7298d5349eea551d03227bb540da648"),
		new("item", "preindustrial_food_leaf_baked_river_fish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "555fbdc1b3c53cc05d1c60c1f9e5ab92c3335bf4cc9f1e0beafd7310050f5fc4"),
		new("item", "preindustrial_food_leaf_wrapped_pickled_greens", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "af8b22a12d98f0fa1818fcb8d4b3c415c6b4e2e913ada4d088565e9a0bad288b"),
		new("item", "preindustrial_food_leek_noodles", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a99ec6d12af843202682509f2e55025a4b2b96dd5c0df460dfc6dd43ec7037d5"),
		new("item", "preindustrial_food_lentil_herb_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e5d4a5a8c7e853cfb6e89bdf109c045dc1ddcc14f7bc6c4a8c8a4f9c453a282"),
		new("item", "preindustrial_food_marrow_dumplings", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "515ea81c761441c971ae67aefdd29767d1d54fd022dd3c4221a83b6a5f254311"),
		new("item", "preindustrial_food_mashed_turnips", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "18c51436b43141a2acd3ac02b7f1e4883e7db6237dbca0c5e859db30b66b7037"),
		new("item", "preindustrial_food_meagre_winter_store_bundle", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b7e24ae24a467ffe37c3cd1312548c84e73fc9c40b9179d88ac4d0aa62ea5846"),
		new("item", "preindustrial_food_meat_and_root_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c534f5cc192d1c89f62066bc5d713ddcc5b542e9143292eb1c9b1915b7e6281c"),
		new("item", "preindustrial_food_meat_filled_dumplings", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2245767bcc07c62c9d2bc5b819fbab05e920666aaac1854bb87b18153fc06011"),
		new("item", "preindustrial_food_milk_and_rice_pottage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3bc0c57ae20aae89b635037231ed3e64d350d83d71165175cd2ce618f5aa1090"),
		new("item", "preindustrial_food_millet_noodles", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b834f3b99513c9bfb9eb8289d2b03a7b920b6062d20cfa738c139ca69a05fc3a"),
		new("item", "preindustrial_food_mung_bean_mash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb93ebf3d30248e1740af852e89b819de212ef204aa58c634a5a1fcd5bd75813"),
		new("item", "preindustrial_food_mushroom_barley_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "982c873b508171ba0194be0aff481dd00c68195b149ae835823b7b68fdc9e9c6"),
		new("item", "preindustrial_food_mutton_mushroom_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8719af3978fb28893080e58ae2fcc76d5300cd2f19532f8801b94bb46023137e"),
		new("item", "preindustrial_food_nettle_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "44e3b9a701718cc38d2ac507cca2025382658221a8fec4cf4a7a0fc4eb84c165"),
		new("item", "preindustrial_food_nut_filled_pastry", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9e9012678eca858c438a53b11922e3a9edad80493d9a0f702367ba9009cc8a7c"),
		new("item", "preindustrial_food_nut_stuffed_apple", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "858aefb9a3bfe55689d81233c4faeee4c98101a179d3cb4d19a3b4f71d51a658"),
		new("item", "preindustrial_food_nut_yoghurt", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c1a069d4fcc9493b8e087df3f94decb951ce82571901361ad1d46583d1bb01db"),
		new("item", "preindustrial_food_offal_meatballs", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aec79858606d64fa32e6665c1d77b726d4c69df2c16624db020aeedf372dea63"),
		new("item", "preindustrial_food_pineapple_sugar_preserve", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "be031367e8192fb0c75824bd05c3d61afa05c57e88f97b74bfb9960417161de3"),
		new("item", "preindustrial_food_plain_roasted_nuts", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a15170802f92385dab93906f67d701cd21d70cc164e8fce9ccdea09782447145"),
		new("item", "preindustrial_food_plantain_grain_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fd401cd181461ce5eb43236ec49d044b4c2644b1194ceecedf3a030a8548dba2"),
		new("item", "preindustrial_food_poppy_crusted_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2d0ecdb7868733fe0a05b095f6a6e4f858b5a9096b505cdac76b8bda629a3477"),
		new("item", "preindustrial_food_pork_and_onion_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3643e7b3ea0bbff0cdaca8d80607d56b16242af06c8c93752643a3b042183245"),
		new("item", "preindustrial_food_potted_shredded_meat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e215ca6f6e27626e074511d222f06a1d7d377f88ec22c25bbeb2218e16686329"),
		new("item", "preindustrial_food_powdered_fish_ration_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c2f68192caef985ea992a2d5e147a8647e0e878a9447bc23cb668ad61c445ade"),
		new("item", "preindustrial_food_prepared_stuffed_eggs", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "663fbafccdf41f73e8df75ac17e1e03535df2bf4fdf0c647218b98692bd317a4"),
		new("item", "preindustrial_food_preserved_fish_seasoning_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6bf0c080c1ca1cc9a3d0e0a9d0e7ed803a982e5fa1a62acb3a23f4c8be4754c4"),
		new("item", "preindustrial_food_pressed_greens_drying_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b312e12831bc4369b406b02733078ffa304963f9a2adf169a6a2a1decb2de267"),
	];
}
