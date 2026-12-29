// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory01Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch054() =>
	[
		new("item", "preindustrial_food_fat_enriched_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "592ebd977a5a29aa234f765bc29b413981055c88abe10c5a1265c1ed5bd0e71a"),
		new("item", "preindustrial_food_fat_sealed_meat_joint", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "827d4d89a06ca3538fc66b8def9b605625e61b3a09c04034483a7d3fe0f22cef"),
		new("item", "preindustrial_food_fat_sealed_smoked_fish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "81d95c283ca75ce6325188877502254227bae645aa75e56f2bbca0234f4efd25"),
		new("item", "preindustrial_food_fish_and_greens_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "808f7c4102825d47a774fd7d677973f3400f2f4efd2954697007f1181fbc09a4"),
		new("item", "preindustrial_food_fish_and_rice_packet", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "bb8f261d3eb782c8ba098b3c8b64a27ef34b1f11e356c9c95b5faad732dbf035"),
		new("item", "preindustrial_food_fowl_broth_noodles", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cea90c002277ebef2cc82dad80dc5ca5ebed7e37231d278a9353c5fe2fd9ab71"),
		new("item", "preindustrial_food_fowl_filled_dumplings", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b0784758e8cc88e74f86f7e6965cf6ac78839905ec1dacee2458355e58d848b7"),
		new("item", "preindustrial_food_fresh_cheese_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "01250eaf2e40c8bdcaf0ed50ae6907a384594a053cc96608c90a5b5377aad9a1"),
		new("item", "preindustrial_food_fried_fish_tails", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a776a5a3a175f591453f9d1c0bf9aea3c1024e048a50cb8f9ec5805d8557efab"),
		new("item", "preindustrial_food_fried_millet_bread", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "adae4694c10c085d535c774846503ad14d34af1a871e0a54849757d10d976a68"),
		new("item", "preindustrial_food_fried_stuffed_eggs", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ff99821adc600348f4f78fb0da8344090eaaf8324ea856de9cf798699ebd4373"),
		new("item", "preindustrial_food_fried_udder", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8015e9685c3fbf452fe98b8f1bf407401ab103fd1202258ef56b93eb5527580b"),
		new("item", "preindustrial_food_fruit_custard", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "21de09c34c15f1f23215339c2602bb582778a93d39900914860ea7785d10f493"),
		new("item", "preindustrial_food_fruit_mixed_dried_meat", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "08ce468f8914a4590265189f7c40483389a1d426a112fb09cfda8790605738c9"),
		new("item", "preindustrial_food_fruit_sugar_candy", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "9a89c1a33ffbf9a2906f159ad7f3809a647f34a603858e747cf4a059df515837"),
		new("item", "preindustrial_food_fruit_sugar_tart", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "a58d52628dd5ececb89023da5fb1a22bb52b6f1b2ba33fe17e5d601d5218c81b"),
		new("item", "preindustrial_food_fruit_yoghurt", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "920c5d31a7693bdaf50a5a6c352d7e92ec0ff82699f73d760fbac3b7583e77e1"),
		new("item", "preindustrial_food_garden_vegetable_stew", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "932885c72fa6ae2598ac3f8243d5c1a6351369cb150a941f3220a1e4c074ea05"),
		new("item", "preindustrial_food_garlic_roast_fowl", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "8c1fb801c0b9d0bc8597326cfe90a169835e0ba76af824c1647ac03a9ca33ec0"),
		new("item", "preindustrial_food_grated_aged_cheese", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "0151623bd4f80b414901ecb9cc4f7e76b2e28f5cfc271935b88d99c4c1279f74"),
		new("item", "preindustrial_food_grilled_duck_breast", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cdacc9f9c385855232ce1caa7e67a8bcedcfae98d39efe8abf47c7f304f5ec02"),
		new("item", "preindustrial_food_grilled_fish_roe", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "7b96defebb26ba584573045f0ee96caf25f855f494142b2cd1be5b9ca35133c2"),
		new("item", "preindustrial_food_herbed_fresh_curds", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4baf57b42a9945ca60e0cdadb250757bb5ce7e6b003f2cc636bcbf059916b98d"),
		new("item", "preindustrial_food_herbed_garden_loaf", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c2ae3a6ea96cd27296869a689405dc723611b92a0c441ed2fbc728d888ae0251"),
		new("item", "preindustrial_food_honey_gruel", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "d12ae7dcaea5ae5193a9905d3fdbd435121e0b55684318e5af6ac12aee830045"),
		new("item", "preindustrial_food_honey_roasted_nuts", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "859d79a9183dde9c213497d89edf995315c6737ecc1e604f75709bbce1af9393"),
		new("item", "preindustrial_food_jellied_eel_bowl", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "c38c8051f2cbd52aec7fd2e3b63693d562787bbc16a4b76754f56bf62b0eafdc"),
		new("item", "preindustrial_food_lentil_greens_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "fa699dda9c70add090c8d856d52fd8341f47c4dbd49effc6016a0c1298f5dd26"),
		new("item", "preindustrial_food_maize_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "68206653e02191ff91a4fb0a555b24a464ed3940cb368195f1db42119db7a2fd"),
		new("item", "preindustrial_food_mixed_bean_pottage", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "28f2dbeb0714ab606b881c2bc17cd7a5b6fdb692ab78cc4490a10119b58b9d5b"),
		new("item", "preindustrial_food_mushroom_and_lentil_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb27d38a3b0cc928e1fe81ab6dffe44fd7917ad163ec70baf11041cd60514bf7"),
		new("item", "preindustrial_food_mushroom_herb_porridge", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "cc25eac947ad7959c48c3c37269d63c2f0c126c4e6aff90556afe9dfbe46bc42"),
		new("item", "preindustrial_food_mutton_onion_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "ca689afc087b13052383514611f2fa4f2e8cceefd0e6b5d1aad3ef242748ada9"),
		new("item", "preindustrial_food_neck_and_wing_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "aafd9b767473c1d5c703a15f85fbc74be5c74fedf0ce013a00f3fb9a22113da4"),
		new("item", "preindustrial_food_nut_crumb_fritters", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "5001fcd17ce54a290303db0a83d2f635e6d3766fbbcf21f3a5dc4a78cf3e315d"),
		new("item", "preindustrial_food_oil_preserved_yoghurt_balls", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "868f65d15d3018d3672590a6a8e8d851bd9aa9fc56a4697830663cecf3f6bc1b"),
		new("item", "preindustrial_food_onion_and_barley_pot", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "4324a3e393a37e67ced58dbe905bbb7eeefad6d8c411fa74de4ae12b6005df65"),
		new("item", "preindustrial_food_onion_bedded_baked_fish", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1327e7fdc638ab9404ff4fcb3e39e07d171db5264746c202b5e1c6fc8d74e8c7"),
		new("item", "preindustrial_food_onion_soup", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "f8ab3e46744d71ccb1a0aa24945d2885ba4bda7e25e4b50c05675be4055cdfe9"),
		new("item", "preindustrial_food_open_shellfish_tart", "shared-preindustrial", ["earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "b3a719cab01fea81e15588bfac861ed366c17e696da7fbfd604e3c3c090c0a04"),
	];
}
