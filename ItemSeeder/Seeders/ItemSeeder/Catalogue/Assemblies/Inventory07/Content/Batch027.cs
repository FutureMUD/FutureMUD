// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory07Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch027() =>
	[
		new("craft", "Writing and Administration/make stone palette slab", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:medieval_writing_palette_slab"], ItemSeederOwnershipPolicy.StockAggregate, "603b27fcadd0131ebd930886ea79ee17b3af12c853b46e6bd6e6fa3ebb977808"),
		new("craft", "Writing and administration/bind deep low wood writing table", "crafts", ["renaissance"], ["item:renaissance_furniture_and_writing_table_01"], ItemSeederOwnershipPolicy.StockAggregate, "6c93b04feb90080e194f02decfe12ab155353bccfa3e1bcba948f19b65ce7095"),
		new("craft", "Writing and administration/bind fitted palm-leaf document chest", "crafts", ["renaissance"], ["item:renaissance_trade_southeast_asian_port_palm_leaf_document_chest"], ItemSeederOwnershipPolicy.StockAggregate, "f11e44628a1058fad7b26c935b43f08574e48eb20cf3d913248ff6178f16dcda"),
		new("craft", "Writing and administration/bind folded civic warrant", "crafts", ["renaissance"], ["item:renaissance_writing_civic_warrant"], ItemSeederOwnershipPolicy.StockAggregate, "6d04755786e26785ce6edbff0c0bc3c877f65186a5ac2851b4d49061b5af66a4"),
		new("craft", "Writing and administration/bind plain-framed wood writing table", "crafts", ["renaissance"], ["item:renaissance_furniture_mes_writing_table_01"], ItemSeederOwnershipPolicy.StockAggregate, "f902861816abe26ecd8611c9b557b57144df2744ecd0344c603c6d1d63f18673"),
		new("craft", "Writing and administration/bind rattan medicine-packet portable writing box", "crafts", ["renaissance"], ["item:renaissance_container_eal_personal_portable_writing_box_02"], ItemSeederOwnershipPolicy.StockAggregate, "5c45253df55989658813cef8f08f473f0f164269a7befcc8af8d4e3cad258915"),
		new("craft", "Writing and administration/bind tooled leather document satchel", "crafts", ["renaissance"], ["item:renaissance_personal_ottoman_bazaar_document_satchel"], ItemSeederOwnershipPolicy.StockAggregate, "5a7009d99e4dbae1244d9b60f682c26e3e908c53dee6718bd5bb7edad7434121"),
		new("craft", "household/medieval_church_bronze_thurible", "crafts", ["medieval", "renaissance"], ["item:medieval_church_bronze_thurible"], ItemSeederOwnershipPolicy.StockAggregate, "b467bec2534758b4f0f3a7c3ee4ac33a7bcb11e86ee429c94e8327b4f06b0681"),
		new("craft", "household/medieval_heat_bedchamber_ember_pot", "crafts", ["medieval", "renaissance"], ["item:medieval_heat_bedchamber_ember_pot"], ItemSeederOwnershipPolicy.StockAggregate, "bbe7b5dad55efe46d607f2528a30e03ca9de080611e4dc369d4dbaf4414876a6"),
		new("craft", "household/preindustrial_kitchen_screw_press", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_kitchen_screw_press"], ItemSeederOwnershipPolicy.StockAggregate, "687e724a189471a70f77af1302a5232852f515a8a38a9d33bc5e5423556c2b08"),
		new("craft", "household/preindustrial_latin_breviary", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_breviary"], ItemSeederOwnershipPolicy.StockAggregate, "c9ea913ac86b36718a750bd290a5d25b373b08d7d5ed59a4d571b63deb760175"),
		new("craft", "household/preindustrial_latin_ciborium", "crafts", ["medieval", "renaissance"], ["item:preindustrial_latin_ciborium"], ItemSeederOwnershipPolicy.StockAggregate, "4c3a76c51921e5dca752714c9aff4e68e971c99dbdc0ad1b93512d0e6ac6298c"),
		new("craft", "maintenance/basket", "crafts", ["medieval"], [], ItemSeederOwnershipPolicy.StockAggregate, "53baae37226ef1321166fc1cc6ec539a50cbd19218bc07f1bde2757f69ffc20e"),
		new("craft", "staples/cheese_omelette", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_cheese_omelette"], ItemSeederOwnershipPolicy.StockAggregate, "c8d8c9be68b95bef15e7eb5e162aad6dda01b0e3c8b3238dc09cf7d10aefe41b"),
		new("craft", "staples/fruit_and_fresh_cheese", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_fruit_and_fresh_cheese"], ItemSeederOwnershipPolicy.StockAggregate, "ce144cd718bd426b4f0812c6e26036003c3edbfd1328c0fad7e471791f218692"),
		new("craft", "staples/pickled_onions", "crafts", ["earlymodern", "medieval", "renaissance"], ["item:preindustrial_food_pickled_onions"], ItemSeederOwnershipPolicy.StockAggregate, "4f9aafaea0923ff685d41e4dc1e05635b9c24a3b087ab0b1e166b08d824f3c09"),
		new("item", "adjacent_antiquity_curved_tebenna", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "edad496ef01e508e5efc4d7ea9d407d1cdc2238c823c9dbfa489354d34e52653"),
		new("item", "adjacent_antiquity_fitted_linen_gown", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a94f3bd5b352a6e679bc2e8e1f0c724de4dd85f779ed30a696cf4aad4c10fe4"),
		new("item", "adjacent_antiquity_linen_head_mantle", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "298f9a3c0699951d166353fa253734a42201ba4240b922a8711546d672e6c393"),
		new("item", "antiquity_accessory_scythian_gorytos", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "9613d1a6fb024839c2a83d2846ba5816f358aa56bda7319a84d723dacf447982"),
		new("item", "antiquity_ammo_common_field_point_arrow", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "dc15016fbcd9c17ea278c7eec5fee4a25dece76804087a991b2a60c9c126f0bd"),
		new("item", "antiquity_anatolian_forward_curved_bronze_helmet", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "66d9c261af049250eaf25ba451373e80ebe802a5090aa5655a3c71a3790f512d"),
		new("item", "antiquity_anatolian_leather_cavalry_boots", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "15e4a9a9d06d5116803fe13d9f3e02940568406bbbfa0ae14f9419a7ca101b7f"),
		new("item", "antiquity_bathhouse_plunge_pool", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "96a3366426d78fc8ebeabcb25770f6f955aaa8961f4a9ed66465019c7ba63372"),
		new("item", "antiquity_bead_door_hanging", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "c88b455f187f43e1e4d27150d522a9e1dfb58fd86d2f6258cb71e5a32028eb84"),
		new("item", "antiquity_broad_wool_mantle", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "dfd58c57ebf64ee75415bb5d5c67687ee94707417bbfa06b843512b252ab977f"),
		new("item", "antiquity_bronze_awl_punch", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "82b9e86876e54ff1813f9716bb4d0f43943e20f5444cee309637b2f481fa7845"),
		new("item", "antiquity_bronze_hand_saw", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "8f2bb8eef2a72a4176c11b5bf77f7ea452fe1af7d638b5b5d57647c2091a3cc6"),
		new("item", "antiquity_bronze_oil_lamp", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2f5ba69f096696f02fa37d233ff6ab3be7592609312e624bfcadce34e094af0d"),
		new("item", "antiquity_bronze_shrine_grille", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "3e0aa2dc524d0327c46f40495f27d33ac460944cc995e88b238be3a6a0986a0e"),
		new("item", "antiquity_bronze_signet_ring", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "006fbddae2e507b82c0eca80c64e6c449c07b57f0e9522246370593236ae91b4"),
		new("item", "antiquity_bronze_tripod_stand", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "b7e078173288115103f91e1a7fb33a90c65fe418004f91f6995317dd5614a1b2"),
		new("item", "antiquity_bronze_warded_key", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "2a6d342cbf8dfa23748b53de2162934a8a03989b38aea85b1662c8dac56da2bf"),
		new("item", "antiquity_city_gate_leaf", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "78f811a21cc15e899a4651776cc333610aad00b0516a01d92903518682fbf113"),
		new("item", "antiquity_clay_loom_weight", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "752d933c355d7ceba234510afe01eada0b9a00219283b8362d9dbb529a229448"),
		new("item", "antiquity_coopers_adze", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6a9f68bc5c845ee772f17b12d4e263e4c5a834947c290771b8592c029d56200a"),
		new("item", "antiquity_etruscan_round_bronze_pectoral", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "86fb54f5711d696f373fba2a2c19967608ce69f211ae748d2a52118614831de1"),
		new("item", "antiquity_fine_linen_shoulder_shawl", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "44377a40ebfc8659af1757618a4cf7525df10a3fb7ed38e3cfef7c86744328f2"),
		new("item", "antiquity_fine_linen_tunica", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "6fa2b73d6c5929460a821c9761e46649b5ecde344a677c72b8f832adc9284f33"),
		new("item", "antiquity_fine_steel_lockpick_case", "antiquity", ["antiquity"], [], ItemSeederOwnershipPolicy.StockAggregate, "4573df81f551f059d03033b6ebde78120a86e33f00f527a4ca08d44725e5d534"),
	];
}
