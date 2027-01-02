// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory08Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch055() =>
	[
		new("item", "preindustrial_food_flatbread_dough_stack", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c928c6604a754d40b4fdff6e46f047fbf96a1791016e6153fc1bab9aa84ae163"),
		new("item", "preindustrial_food_flower_shaped_steamed_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7750d49a25077eb7991d4126c5ff7c5989914890461517974755c3a1f6c7d1a6"),
		new("item", "preindustrial_food_fowl_and_nut_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "67c0a496fe1a77417e44b229f9731b1c0cafb9d1ac76e89a078c079869165111"),
		new("item", "preindustrial_food_fowl_meatloaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "16059e575f96d4560962a1212aa1431086426fd341dacf9785084b75981a381d"),
		new("item", "preindustrial_food_fresh_date_cluster", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "e8c857b0a22adfea4f976062ed8ce28bc7b921ea6e9a17564d47d89210d2cd8b"),
		new("item", "preindustrial_food_fresh_pomegranate_arils", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f8fe157d0e00776060a074d19adfe54a0091885b8a0ca0b166b10dfb65918434"),
		new("item", "preindustrial_food_fried_cheese_cakes", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "26b74d7da27ffb2becda3b13de8ae15c9b6c2155c82fc35593c402e75f077e73"),
		new("item", "preindustrial_food_fried_fruit_fritter", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5e6a5630c05ffab720e4a048eafb9a52f5e6525789ab47aad5809eaf48e0a7bd"),
		new("item", "preindustrial_food_fruit_glazed_roast", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "025b578a8c8926f5e5b8f153ebd16f254cb692a772e4934bd54a29b081df6585"),
		new("item", "preindustrial_food_fruit_stuffed_meat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0efdb92d7096d791910636ceb03f09e84732dc2ae65035d4702596487b43d28e"),
		new("item", "preindustrial_food_garlic_greens_pottage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "40a7aff3b3dc3a03d7e8688543dc751701b0f2e4a75c0baadb3e26f66e861607"),
		new("item", "preindustrial_food_garlic_herb_paste", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cf6149d99e1f49b46323cbf868b678a461e2925f2d3a2db1d9ba121e86b86156"),
		new("item", "preindustrial_food_grilled_cheese_wedge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "37f1324b6253d6424de71a14e878739ef846aedfc7651034cdfc6f4917c0e41d"),
		new("item", "preindustrial_food_herb_baked_shellfish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "69ab8cd56bccd7b1c7f3f60f63352ef9d5fe4a1f19a4b70165db30162788826b"),
		new("item", "preindustrial_food_herb_oil_toast", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9c6ef75c8f2fd8ae60a7d4da98e9ab50988ab38d1521d777490127191676c038"),
		new("item", "preindustrial_food_herb_scrambled_eggs", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a697c40803082fb948cdaea0474b485e751bfa83d6d0783e4e049f60d351c48d"),
		new("item", "preindustrial_food_herbed_cultured_cream", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8399546b381b59fc33cd9d81c674f37cad6565133e3fb5414138d142b5f763ad"),
		new("item", "preindustrial_food_honey_grain_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "210a461ce47fe7430d941280a2da165e8e21671cfe788cb950d2f209e448f0fc"),
		new("item", "preindustrial_food_honeyed_celebration_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2649ee46eb6d4dd2c7ba1a224890fdace972fa756b91e1b77311b7c831c0f0a3"),
		new("item", "preindustrial_food_jellied_game", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dc1e7da51cdc7f89406bf647aebd465328cf66695cd95e87f47fb30894e81399"),
		new("item", "preindustrial_food_jellied_pork", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2ebcc1bbe4216c241009ff1fcb0031e6ff0e63374645bb8b017219ebba41dad8"),
		new("item", "preindustrial_food_leek_and_greens_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "54274e4e5728e70b6eac43a5fc0a6417b7ad5f10ba840fea5dd48ea66b60cbef"),
		new("item", "preindustrial_food_leek_and_onion_pottage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f73ebc9126ccc0fff15317db95bb639630f7e410505a1c1a1442ceb7ee9e867b"),
		new("item", "preindustrial_food_leek_barley_potage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b51c59a24e579ac5604e2d4cc19a87abaa9efec1d2c6bf9bc1b0a3cfd09c8ddc"),
		new("item", "preindustrial_food_leek_braised_meat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "adef79e03c1e7f74bc82eadaeefc2966ec84aeb4e92ff58689f1fb190698c373"),
		new("item", "preindustrial_food_leek_filled_dumplings", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a30d61739758e7f13f75468e887b61a7f42ed49463a7730cec5567669a21fa7c"),
		new("item", "preindustrial_food_liver_paste", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bfbc55795a2da9b1690c1e0c2b8fcadc89e6e6f93a0de473af63f495899dba9d"),
		new("item", "preindustrial_food_maize_dumplings", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d266ae101510b5ce1a42206938502be0d8f333096695616f14a3eb31aa0e5c10"),
		new("item", "preindustrial_food_maize_wrapper_rounds", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "61453048e40cbe138f454feacf1111dede087aba2cc15d7b21f0e4ccaac8d5f1"),
		new("item", "preindustrial_food_malt_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cffa9f2fabe5ee7c7612a551943baa640cb0afc3412eba16f395aff8acacc587"),
		new("item", "preindustrial_food_mashed_winter_squash", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f56ba5ada72ef11d3a2e25a0f8ad52e3fc07afe77d8406489210f8d4c2f3f6fc"),
		new("item", "preindustrial_food_measured_campaign_ration_bundle", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "16b771896974bb4ab6e69b8b736fc962123d58bcc971a8a65741dfda3c3218f6"),
		new("item", "preindustrial_food_milk_braised_meat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a714cfe04d137525897209cd6c6ddfe58357132b454cc3c9ce751ff4351114df"),
		new("item", "preindustrial_food_mushroom_and_leek_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "07da6ea735549b55bc1675a1819756292ee3691dfb9185bb9a13cc321c88434f"),
		new("item", "preindustrial_food_mushroom_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2a193fa0cc4735320c35a2c9a21e4c6e127cb7a5766603a396badb65749ed901"),
		new("item", "preindustrial_food_mutton_garlic_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "86b1620d1834f1eb2bcd255e4836185df6bb4401af9537d4eaac34863349bd69"),
		new("item", "preindustrial_food_nut_braised_meat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "398707c5e80531c700f91d215ae04bdbb51dd6c592ff4d2e3b0a21008a57649b"),
		new("item", "preindustrial_food_nut_bread_pudding", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aecd244741be73899dcc997ddac2e06ada1e149f7fd79e85af57703e2cab0385"),
		new("item", "preindustrial_food_nut_fresh_curds", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "531647730f54e177178310190e82295457a174cd5f90b5ac199f3338e3cf141d"),
		new("item", "preindustrial_food_nut_milk_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "983ef209ddbcb3bdcb0e009af34e66491f27cac793009550e40ccab4753d6b0e"),
	];
}
