// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory07Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch054() =>
	[
		new("item", "medieval_writing_papermaker_vat", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f173ee5670a9bbbed36b84837ee53c9946038a32001c90afa6b6c810346523c6"),
		new("item", "medieval_writing_papyrus_scroll", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6438d834022f72d9ac1888cab0ac95fce1095a223f429616e45aa7fdd191ac48"),
		new("item", "medieval_writing_sealable_archive_box", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "6c7166bdb7064e0003cedf852e5c33d93cb00c9c32fafdd55b2702a275f6b53b"),
		new("item", "medieval_writing_slate_tablet", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "0f968b0cbf50f9100dea960cb63eab9c81cf7bd75213a94a0e5c12295e3a742d"),
		new("item", "medieval_writing_wax_tablet_stand", "medieval", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "f7afb365d79c3e4794f2a8e5ba83b80e3914b3eaf04892837e826b22b4c4470b"),
		new("item", "preindustrial_artillery_linstock", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "95d66f17a45213e4f17f42807d792910c1a3019de8b6d3ef73c3aca8489d62f7"),
		new("item", "preindustrial_door_braced_door_44", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e834f288c3d954070d51cedaf6b7ef37477de5a9d56da343ee9560c391a83afb"),
		new("item", "preindustrial_door_garden_gate_10", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "be47678c8ad309e1123540c08644bb5280bd01d4588b055f18fdf7d2efca8d4c"),
		new("item", "preindustrial_door_hasp_55", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e080cb1b646ae6b8a16112fe55ca1362820afed6b8484ac9ae5fd866bb2b31b"),
		new("item", "preindustrial_door_lockable_wicket_gate", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6fe4fca0877763128f12ed1ee141a793943b1d679b1066c6db4add3768d337c4"),
		new("item", "preindustrial_door_screen_06", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "26cfa6666964e984924b78207a94be0ef95099e29bd3576c698e61e463f11cc1"),
		new("item", "preindustrial_door_warehouse_gate_09", "shared-preindustrial", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc325e19cd66012805f7456f20f8eb7ee36c3e33277d999ca89f0b389d6b4d61"),
		new("item", "preindustrial_food_acorn_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0c50e83879b7335f726630abc31b0beb4f2e63a3a0139640178e105f3fa99733"),
		new("item", "preindustrial_food_anise_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1df408e2eca52fa8b8db484af99dff15b38da17133f0f68f5f2cbdd1ddb2f7b6"),
		new("item", "preindustrial_food_army_grain_ration_disc", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8636e704edb05e34a1c33a78bf5d84e4c58eeba73438ce9694133ff516fd03a5"),
		new("item", "preindustrial_food_ash_baked_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a44e0a5e6cd2699705c64c7f12cfd03740c943f2e812e5e4cd1d634c859e9093"),
		new("item", "preindustrial_food_aubergine_and_chickpea_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5869354c08e9a73eb74e5a792a0eac846ccfd5a32358b82cd773aef5597ad742"),
		new("item", "preindustrial_food_aubergine_and_lentil_mash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "449a7ff6a5c50a780645d60226ddd490f5de7851ca644baefaca2694600087e9"),
		new("item", "preindustrial_food_barley_batter_fritter", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fae43881c6cad9f124e3ab931da76d295392d7a3dcc4413d432f4596a1b31372"),
		new("item", "preindustrial_food_barley_gruel_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "420ce2cee6e18240c6b101c41d30edb5db2c31ab02b0aa0fb2177695489597ca"),
		new("item", "preindustrial_food_beef_marrow_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f76a9879f02cc67ab3a15b61ccbe101bc7433ebd8cf6fbadea812dead69273cf"),
		new("item", "preindustrial_food_beetroot_garlic_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f6408e3cebc1f81215cc13d934a9c7cfb7a78f481d196b5aa5c1d249fbc7826e"),
		new("item", "preindustrial_food_boiled_snout", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "52339244095a711f31f1c4be376638763d109bd87d28168295081225e53bc8d1"),
		new("item", "preindustrial_food_braised_radish_greens", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "116d36334e7c997d2feec5d5ffd5a135848e05cdac2e6d9e71af1cc3298ebd4e"),
		new("item", "preindustrial_food_bread_and_herb_torte", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a409bbdfd2ac86b1671bf9c20c33051ebe504d684eeebe8c1e1691fa291f6e88"),
		new("item", "preindustrial_food_bread_stuffed_fowl", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fdf596fe07119ab669e959785a0a0f2d3c5b77c990f53d1e6c19020c400be63f"),
		new("item", "preindustrial_food_broth_poached_eggs", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "941a6bfa3ea425413bc632547ed337ed0f6df6cb203730294827b894dc8bd690"),
		new("item", "preindustrial_food_buttered_grain", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "04a6215c27f2ea194fba898e90c09029d205281666c5a031ce8f17fea52b4c1f"),
		new("item", "preindustrial_food_cabbage_herb_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb9d7d2a52da19d09fb3364e0e2734e66b4eb28befe8f2c1804c6a3fbedd11e1"),
		new("item", "preindustrial_food_caraway_rye_biscuit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4cc8bb821a0ad6af6b2426db396c9f6fbd26a992ad7f36151c8fe8a8c6cf6bcf"),
		new("item", "preindustrial_food_carrot_and_onion_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2800787ad1212e5bd764b575fd1c8efebc94d373207d676ee6766ba261c1ae46"),
		new("item", "preindustrial_food_charred_fish_steak", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b82cc0361f9075a53c9fde7a4baa282ae190c13d7750ac79d0f459b352d9bc9e"),
		new("item", "preindustrial_food_cheese_and_onion_bake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0276fbde602cf9652fa6361dc1282f9b78c8030b41e0761eef2545e88286c821"),
		new("item", "preindustrial_food_cheese_fritters", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e4a9af8524b29feaaf3b77b2a7f1b2b4c12a01fbaa26d9a5379cd85f06848991"),
		new("item", "preindustrial_food_chicken_herb_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "03a442aba6a511555e85ab135d716c5843ef36f973af68bde48836e2a9663a8f"),
		new("item", "preindustrial_food_chickpea_filled_dumplings", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e35ccd74d26a69e42b9ec524e2c061ceb0179bc990cb86d095a20005e3dbb530"),
		new("item", "preindustrial_food_chickpea_herb_potage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "87a5e868e4e2d9fb15fa3aaa4849d3cce061533d38997b04758862aa9c0ba6f9"),
		new("item", "preindustrial_food_chickpea_root_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f3757071a5d05d277c7a614ff5df916911f3859c82a25512e6e53634c1f74278"),
		new("item", "preindustrial_food_clam_fritters", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "43643420f8d2050c4dc5671a478a69f794898784b484670038af9b0882ba351f"),
		new("item", "preindustrial_food_clarified_butter_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a90b280eb490d9a7652d5f14a2af2e447c215228c623e2cb86dd6cbf1e4d29e9"),
	];
}
