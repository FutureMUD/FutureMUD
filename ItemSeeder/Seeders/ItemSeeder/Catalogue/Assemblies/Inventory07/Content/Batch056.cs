// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory07Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch056() =>
	[
		new("item", "preindustrial_food_maize_dumpling_dough", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5ba02473a505aacbcd3388b04359f326aa293280b8e90d688115c1af2094787e"),
		new("item", "preindustrial_food_maize_honey_sweet", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7520a1242264b6abd40db9f979de3997042df5e2f539d421845e8a5b495051be"),
		new("item", "preindustrial_food_meat_and_onion_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "75df0dd45a698c7444cf17cf3ac46734032b665712dc5996e1e95318aa040466"),
		new("item", "preindustrial_food_meat_omelette", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dc127d908693b8fb9c0b0f35629897cd853f2c107a142aff55c25283b90c6839"),
		new("item", "preindustrial_food_meat_scrap_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6194cf5a7bc0b06f64a4c8f1d66d6d137f321163ca2233d4bb298b8909cc8f4e"),
		new("item", "preindustrial_food_mixed_meal_flatbread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "994a9465abaf548bd3fc21e010f42382d9aeb1507a5b01393a8ede00f80f1aad"),
		new("item", "preindustrial_food_mustard_greens_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a2b41637da8b471c28c1a0e5072154262923f98d2f5dfa65a7791a62fdec8214"),
		new("item", "preindustrial_food_mutton_and_barley_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "adf89d2fc1d3868a274141d278a867c48919853ebd4af5d96ad2b165a7177436"),
		new("item", "preindustrial_food_nut_grain_biscuit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c48848853d90fc2bcc6bfdec8a5ae848546e7cfdd67facc607f2e92294d8b093"),
		new("item", "preindustrial_food_nut_rice_pudding", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb1ee2bae2525e0fa54bbe09b6898997dbfd61a4b64a22cabbd163376781aefe"),
		new("item", "preindustrial_food_nut_stuffing_mix", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ea17bc8a76c838d75e9f2db7c3c0dabf5f27a2e51ed59bd04dd3f36c37ae95e5"),
		new("item", "preindustrial_food_okra_and_onion_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "03b88ec01e58732d080274de7c2e638ba9bfc43e77b2bb5e286e5aa720207a4c"),
		new("item", "preindustrial_food_onion_fried_liver", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "05b8ab83ee7eca2de859fb7de0f02e0ee349746ff01f218f30811dc85508c4ca"),
		new("item", "preindustrial_food_onion_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2e7aeec1c5701c83fa85ccf40286dd65670064f33ff6f3dbd0d23fffdc6aa24d"),
		new("item", "preindustrial_food_parched_sorghum_ration", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fed08b68d1cd48b98de47783e853984aad0ebda7453abccc96edf712993d3a82"),
		new("item", "preindustrial_food_pickled_tongue", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa1835f6b290843d159a017698bee589afc6e019773afc9c220882fe8714d884"),
		new("item", "preindustrial_food_plain_fried_egg", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "54cb09f00b08ee625d27abaf492c3c5d62690e539f93d9cd41895f8e6aae0582"),
		new("item", "preindustrial_food_plain_poached_egg", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa9718845dc2f3042fbc2127bedf4464f979e7e57dad922a41745bdf1ea278a9"),
		new("item", "preindustrial_food_plain_salted_beef", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4923b96aa617db613f193f821ae3de5c632035fac77162cb22504d28e9e929d4"),
		new("item", "preindustrial_food_potted_beef", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9eb0b51d477af3ef31feffc1dbad97e482ef8b2ad9cb39ccb3920dd006025821"),
		new("item", "preindustrial_food_pounded_fish_paste_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d456f6c878d714543825719d28f44b87f358d3a7df10895208614513d1ef551e"),
		new("item", "preindustrial_food_pressed_dried_berry_cake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "47ffd297654d59c6bef9342b4c5df572b0f9c396b0121b4da80f0a219634e205"),
		new("item", "preindustrial_food_pulse_rice", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2015f20cf81ebe44cc87a3376b85e42f88f6641319113f0f920060568a9593c7"),
		new("item", "preindustrial_food_rice_and_onion_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cb6f1028dd76d5e8643660a5ce0953a63d4583a9791c2e56ab53beb5618177f4"),
		new("item", "preindustrial_food_roast_guineafowl", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "33dca588e3a152be519e1b9871714a308984ced03541aa701cc4b84d0bace33d"),
		new("item", "preindustrial_food_roast_pork_joint", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6aab65c06423b5972543b9eb6b74a21f73f6848d5e35e1352502006345263ce7"),
		new("item", "preindustrial_food_rose_honey_biscuit", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5cce0faddbe245dcef5d07bdbf156ef976822edcf5ec2a9601ced1bdbf7f01fa"),
		new("item", "preindustrial_food_rose_nut_dumplings", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "700252c75851f1765da85ba486c2cd2ff9e446821d430b981900d561d02165a5"),
		new("item", "preindustrial_food_rye_batter_pancake", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "10106b4b5fac8633bb665f720acd93dbee27df4ab33b736a1409ede2b2e2fd86"),
		new("item", "preindustrial_food_rye_garlic_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "2edc3ddba1ad86377a1b338999410e9d23070e267d04d7c40161ec8bf9b8b59b"),
		new("item", "preindustrial_food_salted_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "10bbccd1b2e2804d451dcdf78d3a90315933ee5f6622b2348681127447a539b9"),
		new("item", "preindustrial_food_salted_meat_ration_cube", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4195b51edc614b7a5154209c3b9a442fb4cd56b2f913c255e39ede646971a908"),
		new("item", "preindustrial_food_scrambled_brains", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "062f8265cc7ff71d49abacb6f2c0dda0d1a0314944fc6fb26f6f2b00da6f1bcc"),
		new("item", "preindustrial_food_scrap_vegetable_broth", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bfac29179653b793278354f4c6d7b8e0bb02927847ce4e3f9cf66fb45be054bb"),
		new("item", "preindustrial_food_sesame_honey_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c3ea6ee19a1f868b83fd166e124b12be61a26b927fd030ac6897dbed924db0da"),
		new("item", "preindustrial_food_shipboard_grain_slab", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5346fd12fcc19110a8694def826105d82bec540ca506aa8ca1e38cc128ccd3eb"),
		new("item", "preindustrial_food_sieved_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b6a851585bd613d45b297b57d711461bbbc06e07472e520e77953c0cbf14b6d8"),
		new("item", "preindustrial_food_sliced_fresh_pears", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9546fb9fc89c2b81e38c4a7334a1aef1b2be26ae8b7e0aff7df26386adb730d2"),
		new("item", "preindustrial_food_small_table_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c81468cf3e9088059cbb15be36407d8b70fbc1253698823ab6791035d2621238"),
		new("item", "preindustrial_food_smoked_chicken", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "3eaa2fac65033882bc0a356c412b6193db76bfd22013ea598019660fa230b27a"),
	];
}
