// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory08Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch053() =>
	[
		new("item", "medieval_writing_gesso_pot", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7ad1f1e0f66eb25174796c2e1e08e6948a28f20c757b6a76aafb7929abdba476"),
		new("item", "medieval_writing_inked_printing_pad", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "d9294e981808fffb930663df46fe20ad4134afac0499f0709bbd394ce8104739"),
		new("item", "medieval_writing_leather_paring_knife", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb1a479ef19c41c31c99612784458eb1fe2a720408adc0b77a62bcf4b1e9a175"),
		new("item", "medieval_writing_manuscript_rest", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "b1043b2d7301a4ab2e4f253536427d4493e3d69c69f9abe7bcd9a03df6fad679"),
		new("item", "medieval_writing_parchment_lunellum", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "4d9e02ab950d254dbbe88d6e21b0aa71df47212c094c14df86927e360ade48bb"),
		new("item", "medieval_writing_pierced_palm_leaf_strip", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d32dabb23d5d01f6185c097fc4de2432789258a3dc3b990934b5d9917ba2393"),
		new("item", "medieval_writing_plain_parchment_sheet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "39202d5c72015c544069997ab4ab7d2c1121baaf91582c0af04e6b623e7ebea6"),
		new("item", "medieval_writing_portable_scroll_rack", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ad08822af676007ba97506148657450b561dbf268f0ad8427817879c51ca7d8a"),
		new("item", "medieval_writing_printing_paste_pot", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "c5e414fdee3f0ba4f1d4c40d6f55268427c01e104a3db3287d9253fbc5a2b02c"),
		new("item", "medieval_writing_reed_stylus", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "174d85a81ce29578ef22f920638db2ad6da4da55782d39283b6fdc42938b3820"),
		new("item", "medieval_writing_sealable_scroll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ec30ab8260b10a8c06b7f41d665d36342e6155b578628918e531ff594969d242"),
		new("item", "medieval_writing_sealed_parchment_roll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e746fbe9d82436ea3613b8d0dbd1d4fe83c247cba0cbf42fc17fcc3f113f85d"),
		new("item", "medieval_writing_sewing_support_cords", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "131794a5a3175172710ae5de51888d9cb5200505542b013c1704c3b5d177be6b"),
		new("item", "medieval_writing_silk_scroll_wrapper", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "ecc96e4b71f4d554b8778e7f283d66fd3951bf8c1862cd74108ae71dd4e238be"),
		new("item", "medieval_writing_standing_copy_board", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "694877fc773665afe5cae5059527b34fbf46dbb49d44b80968088f7710e6ee91"),
		new("item", "medieval_writing_sutra_printing_block", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "2abd28b09bc14985a251fc0837e98ceb7fada323a41bd4340570f35471693397"),
		new("item", "medieval_writing_woodblock_ink_dauber", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "7a9e32703b6081c82bc2e606988072dc316e744e71721e64ab3c4a53153020fa"),
		new("item", "medieval_writing_woodblock_proof_sheet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "a07b191dfa3c725b350e37e48ab8a9d6463cdc34b5334a984167abe47db77b7f"),
		new("item", "preindustrial_clothing_simple_woven_sash", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c2144d43ecc85684c17812c08aeb6be0a10248038f41811204030553cf6638da"),
		new("item", "preindustrial_door_barrier_40", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b37af289d97e18e3ca75997dae08983dce537a7fdf44f12d3096c8d792d74112"),
		new("item", "preindustrial_door_lattice_gate_07", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "950ff35864dc909d297cd7c524b1036d2b753939d78d931ad69b49cf8d8645b0"),
		new("item", "preindustrial_door_lockable_stable_door", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e1dd04182dcf33a427e78df3e9d2bab6adf9b930b534fe9d76d900d8d95581ac"),
		new("item", "preindustrial_door_master_warded_lock_78", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2c36c5c69011b71241e2616dacfabd8410ba54fc79af20e79f8db9ad096d6923"),
		new("item", "preindustrial_firearms_musket_wadding_packet", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6196b43c30d7c75e59ca971f143944c38ac183c6e9a981192409f78873d6465d"),
		new("item", "preindustrial_firearms_powder_flask", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3d10f48a4d3a124b33232987068268b6aece72c2138ac1ee7f6cbbe9f04e5070"),
		new("item", "preindustrial_firearms_powder_horn", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2cc07d6a9d9bec2d570170be14b2b280dd1a46b25e09f1562f9fee80b1799280"),
		new("item", "preindustrial_food_apple_oat_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "73f98e8591fdfd376a0a4667410785a7b80b67e3ee3f736614da749b70612969"),
		new("item", "preindustrial_food_asparagus_with_mushrooms", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ef7f122ba90a7268637a67ddddb263d61ba7cafa12baa837e7546b7121d96453"),
		new("item", "preindustrial_food_barley_and_mushroom_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1d519610208b74ce04b8fbdd27a6af02b37dfdf859807bf9f2e8f101bba112ac"),
		new("item", "preindustrial_food_barley_batter_pancake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ee04bfae2066eb95db44355103b909717dc78d429c122ccb336cbfc9654d4816"),
		new("item", "preindustrial_food_barley_crusted_fried_fish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "15b7c4ec6d3a4e0015d87ec81019426791d2f8ccb91dcc4892f47a475def30d9"),
		new("item", "preindustrial_food_bean_filled_maize_dumplings", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5a820520749317c510eec997a983b6a1a036193b0dc32ccb4be9c16d99cefa83"),
		new("item", "preindustrial_food_beetroot_and_onion_mash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e7f2f34a989dd84f819314b8f042627f84d180e0ceb7581dd7cbbfb8d0b15c55"),
		new("item", "preindustrial_food_beetroot_onion_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9ef77fe0a986da0b7afdeac211b584c1e0a1941ba4a22858c6a5aab6fc4379d1"),
		new("item", "preindustrial_food_berry_honey_ration_bar", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "58d4eeaf7eb1e4f19ff9b4ac390f00f9376b7b057fb148cbf5e030d2f2bf2187"),
		new("item", "preindustrial_food_berry_meat_travel_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2eb99912a66816ae652ec65f6b7ec259f9736da96293c7dd6bfa9630c0831a54"),
		new("item", "preindustrial_food_bitter_fisher_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dec1501a5422c3fe28e6765fc9bc44f7925ed4ea8fde4618f96f4d1a8821a411"),
		new("item", "preindustrial_food_black_bean_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f7dc8de431b503be467c15c24f32924dcea9d0a505cd15faefd70cf91c112b58"),
		new("item", "preindustrial_food_boiled_bone_meat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9915b68798ea17a2ff368e2947b5e75eea7701076f36cef145b5e79fcf50f3a9"),
		new("item", "preindustrial_food_boiled_grain_with_mushrooms", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f5c651da5435c28a81435004e0e787c82cadb09b16029eaa9760640ccfabc66a"),
	];
}
