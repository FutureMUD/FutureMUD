// Derived ownership index. Refresh with --export-compiled-item-inventory; edit catalogue definitions instead.
#nullable enable

using System.Collections.Generic;

namespace DatabaseSeeder;

public static partial class Inventory08Stock
{
	public static IReadOnlyList<ItemSeederManifestEntry> Batch032() =>
	[
		new("item", "earlymodern_furniture_jos_cupboard_08", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "dcc96beddfa71b8af837aa07848fba8d2792e2f37990bb4b224ebeb6deed3bdb"),
		new("item", "earlymodern_furniture_mrd_dining_table_01", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "3a0c277008158667b66a908c7ed6277d98aae73498294beddc3ccd7b8e12587b"),
		new("item", "earlymodern_furniture_mug_clock_case_06", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2fbeac84f2d58e2a67249b555cf5089ff82dd5410a709ed028eeab034529a0b5"),
		new("item", "earlymodern_furniture_ott_dining_table_05", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "43ea858021a3cd763554c1106608a2c4a2c2482302e18c7e911a128487e9be70"),
		new("item", "earlymodern_furniture_plh_weapon_rack_04", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a5ab9eef03b63ff914270aa104c2b4ac353ba687874112df8eaa7ece0659b370"),
		new("item", "earlymodern_furniture_qin_bookcase_09", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "41aac5ee995c97f264b5dfbb21ef8cd17886f687a7415385fcc9d7006ba46e18"),
		new("item", "earlymodern_furniture_rus_display_plinth_02", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "aa458e090660905cfc4b5913f021a26f269ffd124de6c0c9181e9d340f7cd7f1"),
		new("item", "earlymodern_furniture_ryu_drawer_chest_07", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "2bf01e408e737534b299546f3a167dfb87d228bc18d249b95073fd762d4ad78d"),
		new("item", "earlymodern_furniture_saf_armour_stand_01", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "e774b6fedd76e05e1e2fc5a10eef8584fe9ae38cab8aa5c84d42c97696f0a62f"),
		new("item", "earlymodern_furniture_sea_armour_stand_11", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d2ec96b60c7e86c36a04989c8afb13cc137ec773424771a022ed129726339a2d"),
		new("item", "earlymodern_furniture_sea_display_plinth_09", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d46b58f90de456d02d794d4a87aea5eadae7b7c465c224c516682cb95ac61cbb"),
		new("item", "earlymodern_german_noble_court_headwear", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "1055a796b6fed3946d262bd617ce63fdc6804d4e4511a3cf40ddb4d557e9de8a"),
		new("item", "earlymodern_globalmaritime_noble_male_court_garment", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "40c3063d6f1e94f07fa2076ad292e13efc830b20b5707a27d203c53401f6b8d2"),
		new("item", "earlymodern_globalmaritime_officer_shipboard_waistcoat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "07b11d4702bf71795863ce3b4902067f4b7f392ec59848f2c7b90de0425a1bdf"),
		new("item", "earlymodern_headwear_joseon_padded_winterhood", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "dd09a0fc441519b06c2de761bca81c4be0af018921334eac5ad189036ed0a1b9"),
		new("item", "earlymodern_headwear_long_tasselled_nightcap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "19a748e87586e7167c400f4c34f4fd9849928fb090b0ad0fbffd38169fa40114"),
		new("item", "earlymodern_headwear_qing_broad_conical_workhat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "70616c022e5ae1ef20f0d81891d6d95102937c16adb5ba41155a897ffc6ab114"),
		new("item", "earlymodern_headwear_sahel_embroidered_scholarcap", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "96fc46214092714b0b49aa567d9cbafb81d7130da3fa738f56b0d9b9d1a57412"),
		new("item", "earlymodern_headwear_seasia_lacquered_court_crown", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "be29479e19a327093c4d8d31ef59c7c44c6c2fbe7c15b33d71e68c6f38b41de9"),
		new("item", "earlymodern_household_coffeehouse_bench", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4ad74f24d2e25ac4a504e704f46bfb4770f8a64c06acaaaf09e123ca20df92b2"),
		new("item", "earlymodern_iberian_noble_male_formal_mantle", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "6bcfbd3fa87951333c1dc530132729335b1f3b2de463a79f3d2be0b3d351c0a0"),
		new("item", "earlymodern_italian_clothing_light_short_coat", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "354333e2df83cf865fb8721ae9f0cdb4960026b55156462d1998879f03012597"),
		new("item", "earlymodern_italian_noble_male_formal_mantle", "outfits", ["antiquity", "earlymodern", "medieval", "renaissance"], [], ItemSeederOwnershipPolicy.StockAggregate, "60b41f46aecb8215ceae0acdf03255db9ad8f1dc3442dc8e35c3713d5e376226"),
		new("item", "earlymodern_jewellery_and_bracelet_666", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "cf569286d046e8be1c0e62b112d62bbefe1ff54747fb92d1da9f127120e7937c"),
		new("item", "earlymodern_jewellery_bra_signet_ring_582", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0969e132bfdbe020dc1b8ebe9ad8365314ce92f1e4cc83eb1dbab3c5cc1acb5a"),
		new("item", "earlymodern_jewellery_car_bead_necklace_684", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "eb74c252d7667058cc0d265d7051590c3bd0c41f9703083aa4f04e0275c8ae8c"),
		new("item", "earlymodern_jewellery_car_chain_necklace_685", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "621f3ac4b20b3c3cd6bdd652b37f6f35090a72a055ec65d9279834f6d93f129d"),
		new("item", "earlymodern_jewellery_edo_earrings_369", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "96246a49fed1da628b393cf7f3614c24155820d06c3665c007096d424a9c3f3b"),
		new("item", "earlymodern_jewellery_edo_waist_chain_375", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "4bc1b8f8732343393021d12d2ad9e30b1d97dde65d023ca87f4443b6c32d7a65"),
		new("item", "earlymodern_jewellery_ena_pin_611", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d86a990704add649e3e6bd44fd9c2adc4dba9d2442a71d7eef96989715cc9c31"),
		new("item", "earlymodern_jewellery_ena_signet_ring_602", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "91c916447265bd30e1297d4c48b145f660ac6335d13621c860025d5f05415b25"),
		new("item", "earlymodern_jewellery_ena_temple_ring_618", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "466cb75804442610f2cf5fbc0201bcaaad42cecfe6aa6f79814a7c119d8171cd"),
		new("item", "earlymodern_jewellery_ena_wreath_620", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "6cd4df4e9ebb847549f7afd56e3d25c1b4df72980ea9c9306ed1d62cc60ffcaf"),
		new("item", "earlymodern_jewellery_eth_anklet_528", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a20864d14e9ea54b78635ff0c93f537c6d5fe7060720313cc0999a0b381daba9"),
		new("item", "earlymodern_jewellery_eth_badge_537", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "d93d0b816f79bc2a81200f38807ee3b80e0c21db760e97e1d76ab95c162cbfe1"),
		new("item", "earlymodern_jewellery_eth_ring_521", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "399367f328eae9f00cd18cf7b91fda6a9e8051b57528e1a044b1152fc9f14600"),
		new("item", "earlymodern_jewellery_fr_badge_17", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "910b1e7bd1db369164183fc13b470af96d3a1316024da7cb0a8a95e479791c45"),
		new("item", "earlymodern_jewellery_fr_belt_ornament_16", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "a2315a5e64afdcfbaed9d6f2de03b93dd4ebb7d46a84f22aee38fc5df7a022ad"),
		new("item", "earlymodern_jewellery_fr_chain_necklace_05", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "091e8b95539dc2c4a17950a4d0060d3a9284742a14b89dc890f6f5a1a4e9bdf1"),
		new("item", "earlymodern_jewellery_fr_diadem_14", "earlymodern", ["earlymodern"], [], ItemSeederOwnershipPolicy.StockAggregate, "0dac8cee7e24bdba690e4fdaad719487e5203f23fc81e2fa649b8c4426ae975f"),
	];
}
