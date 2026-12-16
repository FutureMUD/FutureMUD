// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory02Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch054() =>
	[
		new("item", "medieval_writing_iron_stylus", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c4ab54809e7a6fd44129d95b2d122845f9b89cc6bab864f13b628c98fdad48fb"),
		new("item", "medieval_writing_long_papyrus_scroll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "87fc31c4b90821c4f90f49ee6d07a392055ec712e4bb3f8de00870ea32149b4b"),
		new("item", "medieval_writing_miniature_detail_brush", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "e92b7dd727b08715b6a5ba8307f15d36276a7c8859ab122a7a5489d17c1b7fba"),
		new("item", "medieval_writing_palm_leaf_wrapper", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "16d98ea9a292a2583dc08e78c6a9a618d6fc0fc8037ae952cda6104352b1621c"),
		new("item", "medieval_writing_papyrus_archive_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a186e76f992e624a3a7b95bb7236497725ab114437ac4d849f7cd81660f61e8"),
		new("item", "medieval_writing_print_registration_frame", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "1536c15c000b4b3c73464881daf2f7350323667352b3bd103579c84a9fa458bb"),
		new("item", "medieval_writing_reed_pen_bundle", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a75754ff0472fb3a3f44dc3409a756b64033660c75a9c7ac805e8d8574e063eb"),
		new("item", "medieval_writing_seal_matrix_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "da7b82cc82c9a5d7dc9bf069bcb45b6cb01bd6e6524f9ff337734fb17d7c4a1a"),
		new("item", "medieval_writing_silver_leaf_packet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ab55b3ef942a4663bfead8aef337e0e4a5f4f34bf17508a73971a95110a8d7a6"),
		new("item", "preindustrial_artillery_sponge", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "66817a14e09b79e2907399440c7184ec463cb5f9209f0b248d06f7f8f3a67702"),
		new("item", "preindustrial_door_bamboo_screen_hanging", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3146ee725788c04add52e5d6e34116b8c266221e6e95c2e816726f0c298eff2c"),
		new("item", "preindustrial_door_door_bar_83", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3908082f93993d097f304400c8c4b485260aaeb9b40a6166c421ce24c97e554a"),
		new("item", "preindustrial_door_door_latch_66", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9581e6da86934595582611128873da0da37112c9f3e7ef81ed30a0606123911c"),
		new("item", "preindustrial_door_secure_door_18", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a07e30ed2d5b20e7588b185d6a520cc2f01f15fff3b472deaf0738087f328ebd"),
		new("item", "preindustrial_food_apple_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e10ea722f8d2abec1ed7609903ab16c2eb405f4ab6c845172fa276329b425a9d"),
		new("item", "preindustrial_food_aubergine_with_onions", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "98c92bdd4e856a7d3d615fc8c4c2ee20028f26f5c906319d1b6864f17e0ce50e"),
		new("item", "preindustrial_food_baked_egg_dish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "99cc2aabe9e10fa9bba8c1e6a8c6cf4e36996fe711714fc41f925db4dabcdcf2"),
		new("item", "preindustrial_food_baked_onions", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "82b11a89e5aaa7aac8d51a95cfe36476780b138d1eab9711c3d08b7396cbe061"),
		new("item", "preindustrial_food_baked_stuffed_clams", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a831f1800a933582f0e2a45c6a0e888d4aec54e05ebdc0e38045d1afc8a84741"),
		new("item", "preindustrial_food_beef_and_cabbage_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1ba9650fbd82bc234592d517da1bfe5d847c264f9a5e1f2dfb60cd2943c4bd38"),
		new("item", "preindustrial_food_beef_herb_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eaae49223b23a7232ae4b2c469a32af3b39c8bdc6b3fc67a0ad0cf31a025b6ee"),
		new("item", "preindustrial_food_berry_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a25ff46d36e6e33fd8e52d61809640c99f54ee53fb97205f5964313541e8abc2"),
		new("item", "preindustrial_food_black_bean_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c02e1e3d14301e7c1ac67cf4911e3b04c89fec943680ce7fb1f07bfc243c6b1f"),
		new("item", "preindustrial_food_blood_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cd0685a1870363a3589392455bd248a9147a606d5b14991c1c4d727c64cb0b7f"),
		new("item", "preindustrial_food_blood_pudding", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "78f79aec6e7d62d3f3c72bbb6a7edf33ad2f61ca60daad8d66c00fd3f763b8e5"),
		new("item", "preindustrial_food_boiled_asparagus_spears", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b214879eb94329efe8341869ddbde4ee9bba84875618fb6b070206cf381aeafc"),
		new("item", "preindustrial_food_boiled_grain_with_egg", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4c3585e39675065970fd2a30104f71d057e255a10fbf558590f88f73c9423cda"),
		new("item", "preindustrial_food_boiled_hare", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "360cb15401e58baf0e29836cd7504b6b665daef5f65abca250a080118c7addad"),
		new("item", "preindustrial_food_boiled_millet_bread_ball", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "247908ef3e0655f3fd3bd6fff0a603615b12a4af8fea96342c4c9c33ff6d642e"),
		new("item", "preindustrial_food_boiled_tripe", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "53ca1ffba003f5ceca479c7e088e5a035081951d4c70ac492b62a84b67a0591b"),
		new("item", "preindustrial_food_boiled_wheat_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3e66d8e3096251a22e824ed1a3fc33be0b11c4e08263d3983a9eec614dc385e0"),
		new("item", "preindustrial_food_braided_bread_dough", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1b6a8be6286129e44b441770ba2faa428bb4d870833ee1bfaad6594e5da0f4d5"),
		new("item", "preindustrial_food_bread_dumplings", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f8529b869b0705e3b23309796c4cf296d5c3e86c911b14a281a3123d666082ff"),
		new("item", "preindustrial_food_bread_meat_sops", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ee3a78519499015183bfec5f544e537cc04d31da41a02c0dbf7c133c84c56750"),
		new("item", "preindustrial_food_brined_meat_slices", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c0277e4c87ae46677b3ed9e3964989467dbcd48ab595c6a8cce5917aa7966732"),
		new("item", "preindustrial_food_broad_bean_herb_patties", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "43356d1876da1c34dda09bf20487a1a0148c0256ee3a7cfd30d7f109a6936bd0"),
		new("item", "preindustrial_food_brown_lentil_pottage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "638d68dfebaa25cd5f1979b27c2cdce3267c6890cefc7d7316fa6e1007996455"),
		new("item", "preindustrial_food_burnt_smokehouse_meat_ends", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0d3f731a3725894523085147fc404f3875e06f13d6d5ad3fb62ab0fd92467ae4"),
		new("item", "preindustrial_food_butter_fried_eggs", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "668945b31d63f70f921985c485345614211fe8b6799fefcda232bb0fd46a34f4"),
		new("item", "preindustrial_food_buttered_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3aa6761023b3a839830b5586f7ceb2e18b183a29e064cfa072e2b7bf532f45c0"),
	];
}
